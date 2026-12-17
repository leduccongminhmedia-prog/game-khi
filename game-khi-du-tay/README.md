# Khỉ Đu Tay (vòng 5)

Game khỉ đu tay chạy trốn Quái Khỉ, chạy offline trên Windows.

- Tải bản chơi: `KhiDuTay_Windows.zip` (giải nén, chạy `KhiDuTay.exe`).
- Mã nguồn: `src/` (three.js), `exe/` (Go, nhúng web vào file .exe).
- Dựng lại: cài Node 22 và Go, chạy `npm i three three-mesh-bvh esbuild` rồi `sh build.sh`.
- Hướng dẫn chơi: `package/HUONG_DAN.txt`.

## Vòng 5 có gì mới

- Chuột trái là đánh (chém, hoặc xé xác khi đang cầm khỉ), chuột phải là tóm.
- Hết khựng khi đánh trúng khỉ con: tính mảnh xác nhanh gấp 3 và làm nóng sẵn đầu ván.
- Tiếng gầm phát ngay khi bấm, tiếng hét cắt lại cho đúng đoạn.
- Khỉ và quái chạy nhanh, nhảy xa hơn; quái vẫn nhanh hơn khỉ.
- Map "Tầng 0" dùng model `Map_Backrooms` trong repo, đặt hai lần quay lưng vào nhau cho rộng
  khoảng 97 x 148 m (`src/level0.js`, model nén lại trong `src/models/level0.glb`).
- Chạy thẳng vào thùng gỗ hay bậc thấp là phốc lên luôn, không phải leo.
- Cứ 30 giây chuông kêu 5 giây (ngẫu nhiên một trong hai tiếng chuông): quái thấy viền trắng
  của khỉ xuyên tường. Khỉ lúc nào cũng thấy bóng đỏ mờ của quái xuyên tường (`src/xray.js`).
- Thử không cần màn hình: `node test/sim_test.mjs` (18 ván bot), `node test/vault_test.mjs`.
