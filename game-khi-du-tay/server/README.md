# Máy chủ online – The Deadly Monkey

Máy chủ quyết định mọi thứ trong ván (di chuyển, đòn đánh, bắt khỉ, chuối, đồ trong tủ, điểm lưu). Bản Windows chỉ gửi phím và hiển thị.
Không có mật khẩu hay khoá bí mật nào nằm trong mã. Dữ liệu (tài khoản, mật khẩu đã băm, phiên, bạn bè, báo cáo, ảnh đại diện) nằm trong `data/tdm.sqlite` (SQLite).

## Chạy thử trên máy mình
Cần Node.js 22.13 trở lên (bản LTS miễn phí trên nodejs.org).

```
npm install
npm run server
```

Máy chủ nghe ở cổng 8787. Mở game, bấm "Chơi online": mặc định game kết nối `ws://127.0.0.1:8787`.
Bản zip Windows có sẵn thư mục `MayChu`: bấm đúp `chay_may_chu.bat` là chạy (vẫn cần cài Node.js).

Biến môi trường: `PORT` (8787), `HOST` (0.0.0.0), `DATA_DIR` (./data), `TRUST_PROXY=1` khi đứng sau Caddy/nginx, `WEB_DIR` (tuỳ chọn, thư mục `dist` để chơi bằng trình duyệt).

Gói thành một tệp để chép đi: `npm run build:server` → `server/dist/tdm-server.mjs` (chạy bằng `node tdm-server.mjs`, không cần `npm install`).

## Đưa lên mạng: các cách chọn
1. **Máy nhà, chơi cùng mạng LAN**: chạy máy chủ trên một máy, các máy khác sửa `server.txt` cạnh game thành `ws://<IP-LAN-máy-đó>:8787`. Cho phép Node qua tường lửa Windows. Miễn phí, chỉ chơi trong nhà.
2. **Máy nhà, mở ra Internet**: mở cổng 8787 trên modem (port forwarding) và dùng IP công cộng hoặc tên miền động. Miễn phí nhưng máy phải bật liên tục, lộ IP nhà, không có `wss` nếu không thêm chứng chỉ.
3. **Thuê VPS** (Linux, 1 vCPU / 1 GB RAM đủ cho vài phòng): cài Node 22, chạy máy chủ bằng systemd, đặt Caddy phía trước để có `wss://` tự động. Cần một tên miền trỏ về VPS.

Mỗi phòng 10 người tốn khoảng 9 KB/giây mỗi người (chưa tính giọng nói, ~8 KB/giây mỗi người đang nói).

### Cài tự động lên VPS (Ubuntu 22.04/24.04 hoặc Debian 12)
Đăng nhập VPS bằng tài khoản root (SSH), rồi dán một dòng:
```
curl -fsSL https://raw.githubusercontent.com/leduccongminhmedia-prog/game-khi/khi-du-tay-vong9-online/game-khi-du-tay/server/deploy/cai_vps.sh -o cai_vps.sh && bash cai_vps.sh
```
Tệp này cài Node.js 22 và Caddy, chạy máy chủ game như một dịch vụ tự khởi động lại, lấy chứng chỉ `wss://` miễn phí
cho tên `<ip>.sslip.io` (hoặc tên miền riêng nếu chạy kèm `DOMAIN=ten-mien.com`), mở tường lửa SSH/80/443,
sao lưu dữ liệu mỗi ngày (giữ 14 bản trong /opt/tdm/backup) và in ra địa chỉ để ghi vào `server.txt`.
Chạy lại cùng lệnh để cập nhật máy chủ, dữ liệu giữ nguyên. Quản trị trên VPS: `tdm-admin reports`, `tdm-admin ban <tên>`.

### Tự cài bằng tay trên VPS
`/etc/systemd/system/tdm.service`:
```
[Unit]
Description=The Deadly Monkey server
After=network.target
[Service]
User=tdm
WorkingDirectory=/opt/tdm
Environment=PORT=8787 HOST=127.0.0.1 DATA_DIR=/opt/tdm/data TRUST_PROXY=1
ExecStart=/usr/bin/node /opt/tdm/tdm-server.mjs
Restart=always
[Install]
WantedBy=multi-user.target
```
`/etc/caddy/Caddyfile`:
```
game.ten-mien-cua-ban.com {
  reverse_proxy 127.0.0.1:8787
}
```
Rồi sửa `server.txt` cạnh game thành `wss://game.ten-mien-cua-ban.com`.
Tường lửa chỉ cần mở 80 và 443. Sao lưu thư mục `data/` định kỳ (dừng máy chủ hoặc dùng `sqlite3 tdm.sqlite ".backup bak.sqlite"`).

## Quản trị
```
node server/admin.mjs reports          # báo cáo chưa xử lý (kèm vài câu chat gần nhất)
node server/admin.mjs ban <tên> [lý do]
node server/admin.mjs unban <tên>
node server/admin.mjs clear-avatar <tên>
node server/admin.mjs stats
```

## Tuổi
Tạo tài khoản phải nhập ngày sinh (chỉ máy chủ giữ, không ai khác thấy). Dưới 13 tuổi không tạo được. 13–17 tuổi: không có giọng nói, trong phòng chỉ dùng câu chat nhanh, chỉ thấy chữ của bạn bè. Đủ 18 tuổi: dùng đầy đủ.

## Kiểm thử
`npm test` chạy mô phỏng luật chơi, 79 kiểm tra bằng bot (đăng ký, đăng nhập, phòng, chat, giọng nói, chặn, báo cáo, gian lận tốc độ) và một ván đấu đầy đủ.
Giao thức: `PROTOCOL.md`.
