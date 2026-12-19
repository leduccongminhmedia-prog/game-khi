# khi_lethal: đưa mô hình khỉ ngoài vào bộ xương của game (bản 30)

Dựng 4 tệp trong `Assets/StreamingAssets/models/` từ 4 mô hình Sketchfab Thắng gửi (CC BY 4.0, ghi công trong Cài đặt > Giấy phép mô hình):

| Tệp game | Mô hình gốc | Tác giả |
|---|---|---|
| cub-lost.glb (lông Tím Lạc Lối) | LOST from lethal ape | purgatorvr.mp3 |
| cub-deadape.glb (lông Xác Trắng) | Lethal ape Dead ape | GTMonkey |
| monster-ogdus.glb (thân Khổng Lồ Máu) | lethal ape roblox OG Dus | KaijuGamerPro |
| monster-olddus.glb (thân Lão Tay Đen) | Lethal ape old dus | idk what to put |

Cách làm (make.py, build.py):
1. Nạp lưới và ảnh. Mô hình có xương (Lost, Old Dus) lấy trọng số từ xương gốc; mô hình không có xương (Dead Ape, OG Dus) gán trọng số theo hình chữ T.
2. Chỉnh tư thế: hạ tay chữ T xuống chống sàn (IK hai đoạn, khuỷu chĩa ra ngoài), xoay bàn tay úp xuống, ngón chỉ ra trước.
   OG Dus khom lưng 57° và co gối; Old Dus đưa hai tay hai chân từ tư thế đang bước về đối xứng.
3. Ghi glb mới với đúng bộ xương của cub-cocoa.glb / monster-maw.glb (cùng tên, cùng hướng xương, vị trí khớp theo mô hình mới).
   Quái có chân thêm khớp "Feet" đứng yên dưới sàn: chân co duỗi theo thân, bàn chân không trôi khi thân nhún.

Chạy lại (mất khoảng 10 giây):

    python3 build.py <thư mục có 4 tệp tải về> ../../Assets/StreamingAssets/models <thư mục ghi>

Tên tệp tải về đúng như trong CFG của build.py. Ảnh xem trước ghi vào /tmp/b30/w/.
Kiểm tra cử động thật: nạp glb bằng TDM.Rig.Rigged (mã của game, chạy được bằng dotnet) rồi cho đi, chạy, leo, nhảy.

## Bản 31: 5 quái Gilla, 3 lông Gorilla

build.py thêm cấu hình crush, grinner, robot, pickaxe, mako (gói Monster_ … Gilla: Gilla AssetRipper, gaber123s) và gtag, gtag_lava, gtag_sky
(Gorilla tag playermodel pack, gtagisfunfrfr; hai bản sau đổi màu bằng "tint"). Mô hình Gilla đứng trục Z nên xoay trước ("pre"), khớp thiếu thì lấy đối xứng.
