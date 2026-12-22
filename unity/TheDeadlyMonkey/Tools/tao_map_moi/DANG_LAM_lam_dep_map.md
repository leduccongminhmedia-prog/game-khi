# Làm đẹp map: trạng thái khi tạm dừng (22/12/2026)

- CHƯA gộp vào main. Mất Điện bản mới đo trên PC: 43-46 FPS so với 82-89 FPS của 48e (GPU 21-22 ms so với 10-11 ms). Phải giảm tải trước.
- Nghi vấn chính, chưa tắt thử từng phần: tam giác và số lưới tăng nhiều (232 lên 976 lưới), decal trong suốt. Hướng thử: tắt decal; chẻ lưới thưa hơn (EDGE trong nuong_sang.py); chia mảnh lớn hơn (CHUNK_M trong LevelView.cs).
- Cần chỉnh thêm ở Mất Điện: tường gắt và loang quanh cổng, chữ SECTOR / số phòng chìm vào tường, tủ quá tối, tấm trắng lơ lửng ở sảnh dưới gần cầu thang (chưa rõ là gì; decal giấy là một khả năng), thanh đè chữ STAFF ONLY.
- Noel: nuong_sang_noel.py chạy được, bản thứ hai 910.000 tam giác (bản đang chơi 571.000), cũng phải giảm. Chưa nối vào LevelView / LookFx (cờ baked hiện chỉ bật cho map own; cần nhận thêm vật liệu N_decal). Chưa thay map-xmas.glb.
- Nguồn: Blackout-V2.zip, Xmas-Hall.zip. nuong_sang.py dùng raise 10,11.3,2.
