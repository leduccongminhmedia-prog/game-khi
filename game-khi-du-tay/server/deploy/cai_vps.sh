#!/usr/bin/env bash
# Cài máy chủ online The Deadly Monkey lên VPS Ubuntu 22.04/24.04 (hoặc Debian 12) mới thuê.
# Chạy bằng tài khoản root:   bash cai_vps.sh
# Chạy lại lần nữa để cập nhật máy chủ lên bản mới nhất (dữ liệu người chơi giữ nguyên).
#
# Tuỳ chọn (đặt trước lệnh):
#   DOMAIN=game.ten-mien.com   dùng tên miền riêng (đã trỏ về IP VPS). Bỏ trống thì dùng tên miễn phí <ip>.sslip.io
#   SERVER_URL=...             tải tdm-server.mjs từ địa chỉ khác
#   SERVER_FILE=/root/tdm-server.mjs   dùng tệp đã chép lên VPS thay vì tải
set -euo pipefail

BRANCH="${BRANCH:-khi-du-tay-vong9-online}"
RAW="https://raw.githubusercontent.com/leduccongminhmedia-prog/game-khi/$BRANCH/game-khi-du-tay/server/release"
SERVER_URL="${SERVER_URL:-$RAW/tdm-server.mjs}"
ADMIN_URL="${ADMIN_URL:-$RAW/tdm-admin.mjs}"
APP=/opt/tdm
say() { printf '\n==> %s\n' "$*"; }
die() { printf '\nLỖI: %s\n' "$*" >&2; exit 1; }

[ "$(id -u)" = 0 ] || die "Hãy chạy bằng root (gõ: sudo -i rồi chạy lại)."
command -v apt-get >/dev/null || die "Tệp này chỉ dành cho Ubuntu hoặc Debian."

# ---------- gói cần thiết
say "Cập nhật và cài gói cần thiết"
export DEBIAN_FRONTEND=noninteractive
apt-get update -y
apt-get install -y curl ca-certificates xz-utils gnupg debian-keyring debian-archive-keyring apt-transport-https ufw sqlite3 iproute2

# ---------- tên máy chủ
if [ -z "${DOMAIN:-}" ]; then
  IP=$(ip -4 route get 1.1.1.1 2>/dev/null | awk '{for (i = 1; i < NF; i++) if ($i == "src") print $(i + 1)}' | head -1)
  case "$IP" in
    ''|10.*|192.168.*|172.1[6-9].*|172.2[0-9].*|172.3[01].*|100.6[4-9].*|100.[7-9][0-9].*|100.1[01][0-9].*|100.12[0-7].*)
      die "VPS này không có IP công cộng gắn trực tiếp ($IP). Chạy lại kèm DOMAIN=<tên miền trỏ về VPS> hoặc hỏi nhà cung cấp IP công cộng." ;;
  esac
  DOMAIN="${IP//./-}.sslip.io"
fi
say "Tên máy chủ: $DOMAIN"

# ---------- Node.js 22 (bản chính thức từ nodejs.org, có kiểm tra mã băm)
need_node=1
if command -v node >/dev/null; then
  v=$(node -p 'process.versions.node')
  IFS=. read -r a b _ <<<"$v"
  if [ "$a" -gt 22 ] || { [ "$a" -eq 22 ] && [ "$b" -ge 13 ]; }; then need_node=0; fi
fi
if [ $need_node = 1 ]; then
  say "Cài Node.js 22"
  case "$(uname -m)" in x86_64) arch=x64 ;; aarch64) arch=arm64 ;; *) die "Kiến trúc máy $(uname -m) chưa hỗ trợ." ;; esac
  tmp=$(mktemp -d)
  base=https://nodejs.org/dist/latest-v22.x
  curl -fsSL "$base/SHASUMS256.txt" -o "$tmp/SHASUMS256.txt"
  file=$(grep -o "node-v22[0-9.]*-linux-$arch.tar.xz" "$tmp/SHASUMS256.txt" | head -1)
  [ -n "$file" ] || die "Không tìm thấy bản Node.js 22 cho $arch."
  curl -fsSL "$base/$file" -o "$tmp/$file"
  (cd "$tmp" && grep " $file\$" SHASUMS256.txt | sha256sum -c -) || die "Mã băm Node.js không khớp."
  tar -xJf "$tmp/$file" -C /usr/local --strip-components=1 --no-same-owner
  rm -rf "$tmp"
fi
node -v

# ---------- Caddy (lo chứng chỉ https/wss tự động)
if ! command -v caddy >/dev/null; then
  say "Cài Caddy"
  curl -1sLf 'https://dl.cloudsmith.io/public/caddy/stable/gpg.key' | gpg --dearmor --yes -o /usr/share/keyrings/caddy-stable-archive-keyring.gpg
  curl -1sLf 'https://dl.cloudsmith.io/public/caddy/stable/debian.deb.txt' > /etc/apt/sources.list.d/caddy-stable.list
  chmod o+r /usr/share/keyrings/caddy-stable-archive-keyring.gpg /etc/apt/sources.list.d/caddy-stable.list
  apt-get update -y
  apt-get install -y caddy
fi

# ---------- máy chủ game
say "Cài máy chủ game vào $APP"
id tdm >/dev/null 2>&1 || useradd --system --home "$APP" --shell /usr/sbin/nologin tdm
mkdir -p "$APP/data" "$APP/backup"
if [ -n "${SERVER_FILE:-}" ]; then cp "$SERVER_FILE" "$APP/tdm-server.mjs.new"
else curl -fsSL "$SERVER_URL" -o "$APP/tdm-server.mjs.new"; fi
grep -q "The Deadly Monkey server" "$APP/tdm-server.mjs.new" || die "Tệp máy chủ tải về không đúng."
mv "$APP/tdm-server.mjs.new" "$APP/tdm-server.mjs"
if [ -z "${SERVER_FILE:-}" ]; then curl -fsSL "$ADMIN_URL" -o "$APP/tdm-admin.mjs" || echo "(không tải được công cụ quản trị, bỏ qua)"; fi
cat > /usr/local/bin/tdm-admin <<ADM
#!/bin/sh
exec sudo -u tdm env DATA_DIR=$APP/data /usr/local/bin/node --no-warnings $APP/tdm-admin.mjs "\$@"
ADM
chmod 755 /usr/local/bin/tdm-admin
chown -R tdm:tdm "$APP"
chmod 700 "$APP/data" "$APP/backup"

cat > /etc/systemd/system/tdm.service <<UNIT
[Unit]
Description=The Deadly Monkey online server
After=network-online.target
Wants=network-online.target

[Service]
User=tdm
Group=tdm
WorkingDirectory=$APP
Environment=PORT=8787 HOST=127.0.0.1 DATA_DIR=$APP/data TRUST_PROXY=1 NODE_ENV=production
ExecStart=/usr/local/bin/node --no-warnings $APP/tdm-server.mjs
Restart=always
RestartSec=3
NoNewPrivileges=true
ProtectSystem=strict
ProtectHome=true
ReadWritePaths=$APP/data
PrivateTmp=true

[Install]
WantedBy=multi-user.target
UNIT
systemctl daemon-reload
systemctl enable tdm >/dev/null 2>&1
systemctl restart tdm

cat > /etc/caddy/Caddyfile <<CADDY
$DOMAIN {
	encode gzip
	reverse_proxy 127.0.0.1:8787
}
CADDY
systemctl enable caddy >/dev/null 2>&1
systemctl restart caddy

# ---------- sao lưu hằng ngày (giữ 14 bản)
cat > /etc/cron.daily/tdm-backup <<'BAK'
#!/bin/sh
set -e
f=/opt/tdm/backup/tdm-$(date +%Y%m%d).sqlite
[ -f /opt/tdm/data/tdm.sqlite ] || exit 0
sqlite3 -readonly /opt/tdm/data/tdm.sqlite ".backup '$f'" && chown tdm:tdm "$f"
ls -1t /opt/tdm/backup/tdm-*.sqlite | tail -n +15 | xargs -r rm -f
BAK
chmod 755 /etc/cron.daily/tdm-backup

# ---------- tường lửa: chỉ mở SSH, 80, 443 (cổng 8787 chỉ dùng trong máy)
say "Mở tường lửa cho SSH, 80, 443"
ssh_ports=$(ss -tlnpH 2>/dev/null | awk '/sshd/ {n = split($4, a, ":"); print a[n]}' | sort -u)
[ -n "$ssh_ports" ] || ssh_ports=22
for p in $ssh_ports; do ufw allow "$p/tcp" >/dev/null; done
ufw allow 80/tcp >/dev/null
ufw allow 443/tcp >/dev/null
ufw --force enable >/dev/null

# ---------- kiểm tra
say "Kiểm tra máy chủ"
ok=0
for _ in $(seq 1 30); do
  if curl -fsS "http://127.0.0.1:8787/health" >/dev/null 2>&1; then ok=1; break; fi
  sleep 2
done
[ $ok = 1 ] || { journalctl -u tdm -n 30 --no-pager; die "Máy chủ game chưa chạy (xem nhật ký phía trên)."; }
tls=0
for _ in $(seq 1 45); do
  if curl -fsS "https://$DOMAIN/health" >/dev/null 2>&1; then tls=1; break; fi
  sleep 4
done

echo
echo "================================================================"
if [ $tls = 1 ]; then
  echo " XONG. Máy chủ chạy tại: wss://$DOMAIN"
else
  echo " Máy chủ game đã chạy, nhưng chứng chỉ https cho $DOMAIN chưa xong."
  echo " Đợi vài phút rồi mở https://$DOMAIN/health trên trình duyệt."
  echo " Vẫn lỗi: xem 'journalctl -u caddy -n 50', hoặc dùng tên miền riêng (DOMAIN=...)."
fi
echo
echo " Trên máy chơi: mở tệp server.txt cạnh TheDeadlyMonkey.exe,"
echo " thay dòng ws://127.0.0.1:8787 bằng:"
echo "     wss://$DOMAIN"
echo " (hoặc nhập địa chỉ đó ở màn hình đăng nhập trong game)."
echo
echo " Báo cáo người chơi:      tdm-admin reports   (khoá nick: tdm-admin ban <tên> [lý do])"
echo " Nhật ký máy chủ:         journalctl -u tdm -f"
echo " Cập nhật bản mới:        chạy lại tệp này"
echo "================================================================"
