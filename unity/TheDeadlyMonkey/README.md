# The Deadly Monkey – bản Unity (C#)

Dự án Unity của The Deadly Monkey, chuyển từ bản JavaScript vòng 10.

## Mở dự án
1. Mở **Unity Hub** → **Add** → **Add project from disk** → chọn thư mục `TheDeadlyMonkey` này.
2. Mở bằng **Unity 6** (6000.0 trở lên). Nếu Hub báo khác phiên bản, chọn bản Unity 6 đã cài trong máy rồi bấm mở tiếp.
3. Lần mở đầu Unity nạp tài nguyên vài phút. Xong, game tự tạo cảnh `Assets/Scenes/Main.unity` và mở nó.
   Nếu Unity hỏi khởi động lại vì Input Manager, bấm Yes.
4. Bấm nút **Play** ở giữa phía trên để chơi thử ngay trong Unity.
5. Đóng gói bản .exe: menu **The Deadly Monkey → Build bản Windows**. Bản build nằm ở `Build/TheDeadlyMonkey/`.

Không thấy cảnh hoặc màn hình xanh trống: menu **The Deadly Monkey → Dựng lại cảnh Main**.

## Cấu trúc
- `Assets/TheDeadlyMonkey/Core/` – luật chơi bằng C# thuần (không dùng Unity): di chuyển, leo tường, bắt, giết một đòn,
  ba chế độ, bot, thưởng. Dùng chung cho máy chủ online sau này, nên máy chủ quyết mọi thứ, máy khách chỉ gửi phím.
- `Assets/TheDeadlyMonkey/Core/Tuning.cs` – mọi con số tốc độ, nhảy, thời gian hồi chiêu. Muốn nhanh chậm hơn thì sửa ở đây.
- `Assets/TheDeadlyMonkey/Scripts/Client/` – phần hình ảnh, âm thanh, giao diện, máy quay, điều khiển.
  `GameRunner.cs` là vòng lặp chính; `Screens.cs` và `Hud.cs` là các màn hình; `I18n.cs` là chữ tiếng Anh.
- `Assets/TheDeadlyMonkey/Scripts/Rig/` – xương và hoạt ảnh tự sinh cho khỉ và quái.
- `Assets/StreamingAssets/models/` – mô hình .glb có sẵn. `Assets/StreamingAssets/ui/` – ảnh nút, logo, ảnh tủ đồ.
- `Assets/TheDeadlyMonkey/Resources/snd/` – các tiếng bạn gửi (gầm, hét, chuông…). Tiếng còn lại sinh bằng code.

## Model của bạn
Bỏ `monkey.glb` hoặc `monster.glb` vào thư mục `models` cạnh file .exe (trong Unity: thư mục `models` cạnh `Assets`).

## Chưa có trong bản Unity này
- Chơi online (tài khoản, máy chủ, chat, bạn bè): đang chuyển sang máy chủ C#, sẽ có ở bản sau.
- Map riêng `map.glb` của bạn: bản này chỉ chạy map Tầng 0.
- Không lưu tiến trình trên máy (đúng luật: dữ liệu sẽ nằm trên máy chủ). Cài đặt giữ trong lúc mở game.

## Phím
Shift chạy · Space nhảy, trên tường nhìn vào tường để leo, nhìn ra ngoài để bật đi · Chuột trái đánh/giết · Chuột phải tóm (quái) hoặc bắn ná (khỉ) ·
E nhặt, sửa · C lướt · Z vỏ chuối · R gầm · G nhổ tay khỉ · Q vẫy · V đổi góc nhìn · M nhạc · F3 FPS · F11 toàn màn hình · Esc tạm dừng.
