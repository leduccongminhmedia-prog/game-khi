# The Deadly Monkey (vòng 7, trước đây là Khỉ Đu Tay)

Game khỉ đu tay chạy trốn Quái Khỉ, chạy offline trên Windows. Có tiếng Việt và tiếng Anh.

- Tải bản chơi: `TheDeadlyMonkey_Windows.zip` (giải nén, chạy `TheDeadlyMonkey.exe`).
  Đồ đã lưu từ bản Khỉ Đu Tay vẫn giữ nguyên.
- Mã nguồn: `src/` (three.js), `exe/` (Go, nhúng web vào file .exe; biểu tượng ở
  `exe/rsrc_windows_amd64.syso`).
- Dựng lại: cài Node 22 và Go, chạy `npm i three three-mesh-bvh esbuild` rồi `sh build.sh`.
- Hướng dẫn chơi: `package/HUONG_DAN.txt`.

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
