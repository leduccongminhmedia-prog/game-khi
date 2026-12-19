# The Deadly Monkey (vòng 10, trước đây là Khỉ Đu Tay)

Game khỉ đu tay chạy trốn Quái Khỉ trên Windows, chơi với máy hoặc online. Có tiếng Việt và tiếng Anh.

- Tải bản chơi: `TheDeadlyMonkey_Windows.zip` (giải nén, chạy `TheDeadlyMonkey.exe`).
- Mã nguồn: `src/` (three.js), `src/net/` (giao thức và phần online của máy người chơi),
  `server/` (máy chủ online, Node 22.13+), `exe/` (Go, nhúng web vào file .exe).
- Dựng lại: cài Node 22.13+ và Go, chạy `npm install` rồi `sh build.sh`.
- Máy chủ: `npm run server`; cách đưa lên mạng ở `server/README.md`, giao thức ở `server/PROTOCOL.md`.
- Hướng dẫn chơi: `package/HUONG_DAN.txt`.

## Vòng 10 có gì mới

- Quái Khỉ đang cầm khỉ con: chuột phải đổi cầm 1 tay / 2 tay; chuột trái để giết.
  Cầm 1 tay: ngẩng lên bóp nát, nhìn xuống đập xuống sàn, nhìn thẳng ném vào tường. Cầm 2 tay: xé đôi.
- G lúc cầm khỉ: nhổ tay khỉ con, quái cầm luôn cánh tay đó làm vũ khí; G lúc tay không thì vứt xuống.
- Tất cả do máy chủ quyết định như vòng 9 (máy người chơi chỉ gửi phím và hướng nhìn).
- Giao diện làm lại toàn bộ: tông tối đỏ máu, bảng "có gì mới" ở menu, bảng chọn kiểu giết khi cầm khỉ,
  trang Cách chơi dạng thẻ, màn online cùng phong cách.
- Bản vòng 9 vẫn giữ trong thư mục dự án dưới tên `TheDeadlyMonkey_Windows_ban_vong9.zip`.

## Vòng 9 (online) có gì mới

- Tài khoản: đăng ký, đăng nhập, đổi mật khẩu, đăng xuất. Mật khẩu băm bằng scrypt, mã phiên 30 ngày
  (máy chủ chỉ giữ bản băm). Máy người chơi chỉ giữ mã phiên và địa chỉ máy chủ, không lưu gì khác.
- Hỏi ngày sinh khi tạo nick: dưới 13 tuổi không tạo được; 13–17 tuổi không có giọng nói, trong phòng
  chỉ dùng câu chat nhanh và chỉ thấy chữ của bạn bè. Ngày sinh không gửi cho người chơi khác.
- Chuối, đồ đang mặc, cài đặt và danh sách tắt tiếng lưu trên máy chủ.
- Phòng: chơi nhanh, tạo phòng có mã, vào bằng mã, bỏ phiếu chế độ, mời bạn; thiếu người thì bot vào.
- Máy chủ chạy toàn bộ luật chơi 60 bước/giây, gửi ảnh chụp 20 lần/giây; máy người chơi chỉ gửi phím.
  Chống gian lận: làm sạch phím, giới hạn tần suất, quái chỉ nhận vị trí khỉ nó thấy, giọng nói chỉ tới
  người trong 35 m, ma chỉ nói với ma.
- Chat chữ (T/Enter), giọng nói giữ B, bạn bè, nhắn riêng, ảnh đại diện, tên hiển thị,
  tắt tiếng, chặn, báo cáo (có công cụ `server/admin.mjs` để xem báo cáo và khoá nick).
- Kiểm thử: `server/test/bots.mjs` (79 kiểm tra), `server/test/match_test.mjs` (một ván đầy đủ).

## Vòng 9 có gì mới

- Leo vọt khi nhìn vào tường được hãm lại (mỗi lần bấm khoảng 2,5 m), qua mép trên trèo qua nhẹ,
  không bắn vọt khỏi tường nữa.
- Bật xa giữa hai tường hãm lại, ở giữa vòng 7 và vòng 8.
- `test/leap_test.mjs` kiểm thêm: không vọt quá mép tường, không bay quá nhanh.

## Vòng 8 có gì mới

- Bám tường: nhìn vào tường rồi bấm Space là vọt lên tường thật nhanh; quay màn hình ra chỗ khác rồi
  bấm Space là bật xa theo hướng nhìn, bay nhanh hơn vòng 7. Áp dụng cho cả khỉ con và Quái Khỉ.
- Quái Khỉ cầm khỉ con bằng một tay, giơ lên cao và đưa ra xa theo hướng nhìn, tay kia vẫn cầm vũ khí.
- Camera không còn nhìn xuyên tường khi xoay sát tường hay góc phòng (dò nhiều tia và đẩy camera ra
  khỏi khối đặc, cả góc nhìn thứ nhất).
- Nút R và C ở ô kỹ năng không bị che; dòng phím tắt tự xuống dòng và ẩn khi cửa sổ hẹp.
- Tủ đồ có ô Trang phục: bật/tắt riêng Mũ thợ mỏ và Khăn quàng sao, ảnh theo màu lông
  (`src/ui/shop/fur_*_hat.webp`, `fur_*_scarf.webp`).
- Thân Quái Khỉ mới "Quỷ Rỗng" (`src/models/monster-hollow.glb`) từ model Hollow trong Hollow-Pack:
  gắn bộ xương 25 khớp giống Mõm Quỷ, gộp vật liệu và giảm lưới (164 nghìn còn 53 nghìn tam giác),
  nên dùng chung mọi chuyển động và vũ khí.
- Thử: `node test/leap_test.mjs` giờ kiểm cả leo vọt và bật xa.

## Vòng 7 có gì mới

- Bám tường rồi bấm Space: bay thật xa theo hướng màn hình đang nhìn, cho cả khỉ con và Quái Khỉ
  (ngẩng lên bay cao, cúi xuống bay thấp), trúng tường khác thì tự bám. Đã bám thì dính trên tường:
  W trèo, S tụt, A/D bò ngang, xoay màn hình thoải mái. Nhìn thẳng vào tường thì bật ra sau như cũ.
- Khỉ con chạy về phía quái rồi nhảy là lộn qua đầu quái (quái không tóm được lúc đang lộn qua),
  rơi trúng đầu quái thì nảy lên lại.
- Giao diện lúc chơi làm lại: bảng giờ có biểu tượng chế độ, bảng người chơi, ô kỹ năng có phím và
  vạch hồi chiêu, thanh sức chia vạch, thông báo và gợi ý gọn hơn.
- Ảnh giao diện mới trong `src/ui/art/` (đã xoá sao Gemini, bỏ nền): SẢNH CHỜ / LOBBY, TẠM DỪNG / PAUSED,
  CHIẾN THẮNG, DEFEAT và 3 biểu tượng chế độ. Ảnh có chữ đổi theo ngôn ngữ.
- Sửa: khỉ lún vào tường khi bám, đỉnh vách là nẹp gỗ sẫm thay cho dải vàng trơn, tên nhân vật
  không còn hiện xuyên tường.
- Thử thêm: `node test/leap_test.mjs` (nhảy theo hướng nhìn và lộn qua đầu quái).

## Vòng 6 có gì mới

- Tên mới The Deadly Monkey, logo mới ở menu, màn tải, biểu tượng .exe và tab (đã bỏ ngôi sao Gemini).
- Cài đặt > Ngôn ngữ: Tiếng Việt hoặc English, đổi ngay cả chữ lẫn nút (`src/i18n.js`, nút `src/ui/btn/en_*`).
- Bỏ trần: đứng, chạy và nhảy trên đỉnh tường.
- Hết khựng khi chuông reo và khi chém khỉ con. Game tự hạ độ phân giải khi máy chạy dưới 50 khung
  hình/giây rồi nâng lại khi mượt.
- Quái Khỉ chạy nhanh hơn, phốc xa hơn. Khỉ con có lướt né (C) và thả vỏ chuối (Z) làm quái trượt ngã.
- Tay quái nắm chặt dao, cưa. Ná không còn che góc nhìn thứ nhất. Khỉ chết sát tường không kẹt vào tường.
- Ảnh 4 kiểu Thợ Mỏ trong Tủ đồ bỏ nền trắng. Bỏ skin Mặt Cười (`smiler.glb`).
- Bỏ thanh cuộn trắng, sửa nút "Thấp" bị tràn chữ.
- Thử không cần màn hình: `node test/sim_test.mjs` (18 ván bot), `node test/vault_test.mjs`,
  `node tools/mapcheck.mjs`.
