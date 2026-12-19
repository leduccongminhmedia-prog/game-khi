# sang_map (bản 34)

Ảnh thảm và trần trong `level0.glb` là ảnh đã "nướng" sẵn bóng tối theo cách xếp phòng gốc, nên khi ghép map 2 x 2 nhiều chỗ bị đen.
`delit_glb.py` chia mỗi ảnh cho độ sáng đã làm mờ của chính nó (bỏ bóng nướng), đưa về độ sáng đều rồi ghi lại vào glb.

    python3 delit_glb.py level0_goc.glb level0.glb

Giấy dán tường (paper0 / paper1) không dùng ảnh trong glb nữa: LevelView thay bằng `l0-wallpaper.jpg` lát lặp theo toạ độ thế giới.
