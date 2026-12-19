# phu_kien: phụ kiện và ná cho khỉ con (bản 31)

Tách từng món từ các gói mô hình Thắng gửi (Sketchfab, CC BY 4.0, ghi công trong Cài đặt > Giấy phép mô hình):
All GILLA Cosmetics (Gilla AssetRipper), Gorilla Tag Main City Cosmetics, Gorilla Tag Music Cosmetics, Gorilla Tag Slingshots (KPMisParrot).

- build_acc.py: danh sách ACC (45 phụ kiện) và SLING (2 ná) ở đầu tệp: id, gói, lưới, chỗ đeo, cỡ, độ lún, tên Việt / Anh, giá.
  Mỗi món ghi thành acc-<id>.glb / sling-<id>.glb (tĩnh, gốc toạ độ = điểm gắn, bề ngang = 1), đo đầu / thân từng bộ lông khỉ con ở tư thế nghỉ
  và sinh Scripts/Client/AccFit.cs. Chỗ đeo: top (đội đầu), face / faceB (trên mặt), neck / neckF (cổ, trước ngực), back / backH (lưng).
- gen_catalog.py: sinh Core/CatalogPhuKien.cs (danh mục cửa hàng) từ cùng danh sách.

Chạy lại (khoảng 90 giây):

    python3 build_acc.py <thư mục tải về> ../../Assets/StreamingAssets/models ../../Assets/TheDeadlyMonkey/Scripts/Client [ảnh_xem.png gtag,cocoa]
    python3 gen_catalog.py ../../Assets/TheDeadlyMonkey/Core

Trong game (CharView.WearAcc) phụ kiện gắn vào xương Head hoặc Spine theo đúng công thức của build_acc.py.
