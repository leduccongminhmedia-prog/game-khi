# tao_map_kho: map 2 "Kho Chứa" (bản 31)

Dựng từ "Lethal Ape Ape Storage" (laov dev, Sketchfab, CC BY 4.0). 1 đơn vị gốc = 0,48 m.
- Giữ tầng chính, cắt phần dưới cùng (hố, dốc, tầng khác) và nhánh dốc đông nam, bỏ các cánh cửa trượt (vật liệu Part1Mtl).
- Va chạm đo từ hình trên lưới 0,25 m: ô không có sàn tầng chính hoặc có vách đứng là tường; sàn nâng 0,58 m là bục; trần đo từng ô.
- Hai lối ra ở chỗ cắt (cuối hành lang nam, đầu nhánh đông khu kho bắc), chỗ hở còn lại được bịt bằng vách.
- Chỗ đặt trạm, ná, đồ, giàn xà, đèn trần chọn theo khoảng trống.

Chạy (cần numpy, trimesh, Pillow; vài giây):

    python3 tao_map.py <lethal_ape_ape_storage.glb> <thư mục TheDeadlyMonkey> [so_do.png]

Ra: Assets/StreamingAssets/models/level1.glb và Assets/TheDeadlyMonkey/Core/Level1Data.cs. Core/Level1.cs dựng MapSource từ dữ liệu đó.
