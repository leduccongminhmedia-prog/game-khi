# Hướng dẫn mở rộng The Deadly Monkey (bản 14)

Tài liệu ngắn cho người làm game: thêm đồ, đổi giá, thêm map, thêm chế độ, nâng cấp máy chủ mà không làm hỏng bản cũ.

## 1. Đổi giá, tên, màu, thêm đồ mới: chỉ sửa tệp, không sửa mã

- Máy chủ đọc `data/content.json` (cạnh `TdmServer.exe`, trong thư mục `data`). Lần đầu chạy, máy chủ tự ghi bản mẫu có sẵn mọi món hiện tại.
- Sửa xong thì **khởi động lại máy chủ**. Người chơi vào là nhận nội dung mới (máy chủ gửi khi kết nối), không cần phát bản game mới.
- Mỗi món một dòng, ví dụ thêm lông hồng giá 900 chuối:

```json
{"id": "pink", "name": "Hồng phấn", "nameEn": "Pink", "color": "#e58fb0", "price": 900}
```

- `award`: `"bac"`, `"vang"` hoặc `"kc"` = quà cuối mùa xếp hạng (không bán, ai đạt hạng đó trở lên thì được tặng khi quản trị bấm Kết thúc mùa).
- `"remove": true` để ẩn một món (món đầu danh sách là món mặc định, không xoá được).
- Lông mới chưa có model riêng: game tự phủ màu lên model lông trắng ngà. Muốn model riêng thì đặt `cub-<id>.glb` vào `Assets/StreamingAssets/models/`.
- Thân quái mới cần model `monster-<id>.glb`; vũ khí mới dùng `parts` là các model `weap-<tên>.glb` đã có (`saw`, `cleaver`, `talons`).
- `modes`: đổi thời gian ván (`time`, giây) và lúc cửa tự mở (`door`, giây còn lại), tên, mô tả. Không thêm được chế độ mới chỉ bằng tệp (xem mục 4).
- `perks`: chữ mô tả kỹ năng thân quái. Hiệu ứng thật của kỹ năng nằm trong mã (`Core/Tuning.cs`, phần "mỗi thân quái một kỹ năng riêng").
- `botNames`: tên ngẫu nhiên cho bot.
- Tệp sai cú pháp thì máy chủ báo LỖI trong cửa sổ và dùng nội dung mặc định, game vẫn chạy.

## 2. Chỉnh cảm giác chơi

Mọi con số nằm ở `Assets/TheDeadlyMonkey/Core/Tuning.cs`: tốc độ, nhảy, thể lực, đu xà, tiếng động, cửa sập, căng thẳng cuối ván, độ khó bot.
Luật của Thắng: **quái luôn nhanh hơn khỉ con**. Khỉ chạy tối đa 11,4 m/s, thả xà tối đa 12 m/s (`SwingMax`), quái người chơi 13,2 m/s. Đổi số nào thì giữ luật này.

## 3. Thêm map (bản 36)

Map dựng từ dữ liệu, không viết tay từng map nữa.
1. Giải nén gói map (có `.glb` và tệp `.json` bố cục `blocks` / `decks` / `stairs`, hoặc hộp `COL_Box` trong `.glb`) vào một thư mục.
2. Thêm một dòng vào danh sách `MAPS` trong `Tools/tao_map_moi/tao_map.py` (mã, tên, tên tiếng Anh, đường dẫn `.glb` và `.json`).
3. Chạy `python3 Tools/tao_map_moi/tao_map.py <thư mục gói> .` (cần numpy). Công cụ sinh `Core/MapData.cs` (va chạm, trần, cầu thang, ban công, điểm xuất phát, trạm, lối ra) và chép mô hình sang `StreamingAssets/models/map-<mã>.glb`.
4. Máy chủ, chọn map ở phòng riêng, chơi offline và màn bắt đầu tự đọc danh sách từ `MapData.All`, không cần sửa thêm.
5. Chạy `Tools/chay_50_van` để bot chơi thử trên mọi map.

## 4. Thêm chế độ chơi

1. Thêm một dòng `ModeDef` trong `Core/Catalog.cs` (`id`, tên, thời gian).
2. Viết luật thắng / thua trong `Core/Game.cs` (`CheckEnd`) và mục tiêu riêng (xem cách làm `thoat` và `nhiem`).
3. Dạy bot: `Core/GameAi.cs` (`AiMonkey`, `AiHunter`).
4. Chữ mục tiêu trên màn hình: `Scripts/Client/Hud.cs`.
5. Chế độ chính của phòng công khai là `song`; chế độ khác chỉ chọn được trong phòng riêng (chủ phòng chọn).

## 5. Phiên bản giao thức (máy chủ và game phải cùng bản)

- `Core/Net/Proto.cs`: `PROTO = 14` (theo số bản). Mỗi lần đổi tin nhắn giữa game và máy chủ thì tăng số này ở cả hai (cùng một tệp, nên chỉ cần đóng gói lại cả hai).
- Lệch bản: game báo rõ bên nào cũ ("Bản game cũ…" hoặc "Máy chủ đang chạy bản cũ…").

## 6. Cơ sở dữ liệu (nâng cấp không mất tài khoản)

- `Server/Db.cs`: các bước nâng cấp chạy lại được nhiều lần (thêm cột / bảng nếu chưa có). Số `SCHEMA` lưu trong bảng `meta`.
- Thêm cột mới: thêm một dòng `ALTER TABLE … ADD COLUMN …` có kiểm tra cột đã có chưa (xem cách thêm `rp`, `rp_peak`), tăng `SCHEMA`.
- Không bao giờ xoá cột hay đổi nghĩa cột cũ: tài khoản người chơi nằm ở đó.

## 7. Quản trị

- Trong game (tài khoản admin): cộng chuối, mời ra, khoá, thống kê, báo cáo, **đăng thông báo ở sảnh**, **sự kiện chuối x2 / x1,5**, **kết thúc mùa xếp hạng**.
- Trên máy chủ: `TdmServer admin announce <nội dung>`, `TdmServer admin event 2 48` (x2 trong 48 giờ), `TdmServer admin season`.

## 8. Mức hình

`Scripts/Client/Platform.cs` (độ phân giải, khử răng cưa, tầm nhìn) và `Scripts/Client/LookFx.cs` (vũng sáng đèn trần, hậu kỳ, bụi).
Thêm hiệu ứng mới thì gắn vào mức Cao / Rất cao trước, giữ mức Thấp thật nhẹ cho điện thoại yếu.
