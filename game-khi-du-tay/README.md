# The Deadly Monkey (vòng 6, trước đây là Khỉ Đu Tay)

Game khỉ đu tay chạy trốn Quái Khỉ, chạy offline trên Windows. Có tiếng Việt và tiếng Anh.

- Tải bản chơi: `TheDeadlyMonkey_Windows.zip` (giải nén, chạy `TheDeadlyMonkey.exe`).
  Đồ đã lưu từ bản Khỉ Đu Tay vẫn giữ nguyên.
- Mã nguồn: `src/` (three.js), `exe/` (Go, nhúng web vào file .exe; biểu tượng ở
  `exe/rsrc_windows_amd64.syso`).
- Dựng lại: cài Node 22 và Go, chạy `npm i three three-mesh-bvh esbuild` rồi `sh build.sh`.
- Hướng dẫn chơi: `package/HUONG_DAN.txt`.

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
