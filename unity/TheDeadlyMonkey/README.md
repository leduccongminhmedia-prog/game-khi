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

## Cập nhật từ bản cũ (bản Unity 9)
Bản 9 **xoá bớt file** (vỏ chuối, ảnh nút cũ), nên đừng chép đè lên thư mục cũ:
1. Đóng Unity. Xoá thư mục `Assets` cũ trong dự án của bạn.
2. Chép thư mục `Assets` mới từ zip vào. `Packages` và `ProjectSettings` chép đè cũng được.
3. Mở lại bằng Unity Hub. Unity tự nạp lại.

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

## Chơi online
Bấm **Chơi online** ở menu. Lần đầu tạo tài khoản (cần ngày sinh, dưới 13 tuổi không tạo được; 13–17 tuổi không voice, trong phòng chỉ chat nhanh).
Máy chủ chạy luật chơi và quyết định mọi thứ; game chỉ gửi phím lên 30 lần mỗi giây và vẽ lại ảnh chụp máy chủ gửi về 20 lần mỗi giây.
Máy không lưu gì xuống ổ đĩa: mã đăng nhập chỉ nằm trong bộ nhớ, mở game lại thì đăng nhập lại. Đồ đang mặc, cài đặt và danh sách tắt tiếng nằm trên máy chủ.

- Sảnh online: Vào nhanh, Tạo phòng riêng, Vào phòng bằng mã, đổi tên hiển thị, đổi mật khẩu, bạn bè (kết bạn, nhắn tin, mời vào phòng, xoá).
- Phòng chờ: bỏ phiếu chế độ, chủ phòng riêng bấm Bắt đầu, chat (câu nhanh và chữ), nút ⋯ cạnh tên để kết bạn, tắt tiếng, chặn, báo cáo.
- Trong ván: **T** hoặc **Enter** mở chat, **giữ B** để nói (voice, từ 18 tuổi). Hết ván: Về phòng chờ hoặc Rời phòng.
- Địa chỉ máy chủ: gõ ở màn hình đăng nhập, hoặc đặt tệp `server.txt` (một dòng, ví dụ `ws://192.168.1.10:8787` hay `wss://ten-mien`) cạnh `TheDeadlyMonkey.exe`.
  Không có thì game dùng `ws://127.0.0.1:8787` (máy chủ chạy trên chính máy đó).

## Máy chủ online (thư mục `Server` cạnh `TheDeadlyMonkey`)
Máy chủ viết bằng C# (.NET 8) và dùng chung thư mục `Core` với game, nên luật chơi online và offline là một.
- Cách nhanh trên Windows: chạy `MayChu_Windows/Chay_may_chu.bat` trong tệp zip (không cần cài gì). Windows hỏi tường lửa thì cho phép mạng riêng (Private).
  Dữ liệu tài khoản nằm trong `MayChu_Windows/data`. Bạn bè cùng mạng nhà gõ `ws://<IP máy bạn>:8787` vào ô địa chỉ máy chủ.
- Từ mã nguồn (cần .NET 8 SDK): trong thư mục `Server` gõ `dotnet run -c Release`.
- Đóng gói lại: `dotnet publish -c Release -r win-x64 --self-contained true -p:PublishSingleFile=true -p:IncludeNativeLibrariesForSelfExtract=true`
  (thay `win-x64` bằng `linux-x64` cho VPS Linux).
- Biến môi trường: `PORT` (mặc định 8787), `HOST` (0.0.0.0), `DATA_DIR` (./data), `TRUST_PROXY=1` khi chạy sau Caddy/nginx.
- Quản trị: `TdmServer admin stats | reports | done <mã> | user <tên> | ban <tên> [lý do] | unban <tên> | clear-avatar <tên>`.
- Cơ sở dữ liệu mới (SQLite, mật khẩu băm PBKDF2), không đọc được tài khoản của máy chủ Node cũ ở vòng 9–10. Giao thức giữ nguyên, nên bản web vòng 10 cũng vào được máy chủ này.
- Tệp cài VPS `cai_vps.sh` cũ là cho máy chủ Node; khi thuê VPS sẽ làm bản cho máy chủ C#.

## Chưa có trong bản Unity này
- Map riêng `map.glb` của bạn: bản này chỉ chạy map Tầng 0.
- Đổi ảnh đại diện ngay trong game (ảnh đổi ở bản web vẫn hiện cho người khác).
- Mất mạng giữa ván: máy chủ cho máy tự chơi thay, game tự kết nối lại và nhận lại nhân vật. Phần này chưa chạy thử.

## Phím
Shift chạy · Space nhảy, trên tường nhìn vào tường để leo, nhìn ra ngoài để bật đi · Chuột trái đánh/giết · Chuột phải tóm (quái) hoặc bắn ná (khỉ) ·
E nhặt, sửa · C lướt · R gầm (làm khỉ gần đó hoảng sợ, chạy chậm, bị lộ; hồi 12 giây) · G nhổ tay khỉ · Q vẫy hoặc thả khỉ đang cầm · V đổi góc nhìn · M nhạc · F3 FPS · F11 toàn màn hình · Esc tạm dừng.
Đang cầm khỉ: chuột trái ném (chỉ nát khi đập thẳng vào tường cao, rơi xuống sàn thì khỉ sống và choáng), chuột phải đổi cầm 1 tay / 2 tay, G nhổ tay (cầm 2 tay thì xé đôi), Q thả ra. Đang cầm khỉ thì không gầm được.

## Bản điện thoại (Android, iOS)
Nút cảm ứng chỉ hiện ở bản điện thoại; bản máy tính vẫn dùng phím và chuột.
- Chạm vào nửa trái màn hình: cần gạt hiện ngay dưới ngón tay để đi. Kéo ở phần còn lại để xoay máy quay.
- Nút góc phải dưới: Tấn công, Nhảy (khi bị tóm thì bấm liên tục để giãy), Tóm / Bắn / Cầm 1-2 tay, Lao hoặc Lướt, Gầm (chỉ quái), Nhổ tay.
- Bên trái: Chạy (bấm để bật, bấm lại để tắt), Nhặt · Sửa (hiện khi đứng cạnh súng ná hoặc trạm điện, giữ để làm).
- Hàng trên phải: Tạm dừng, Góc nhìn, Vẫy tay, Chat và Nói (khi chơi online).
- Ảnh nút ở `Assets/StreamingAssets/ui/touch`. Thay ảnh cùng tên là đổi nút; ảnh `en_*.png` dùng khi chọn tiếng Anh.
- Thử trên máy tính: Window > General > Device Simulator, chọn một điện thoại rồi bấm Play.
- Xuất bản: File > Build Profiles, chọn Android, Switch Platform, Build.
