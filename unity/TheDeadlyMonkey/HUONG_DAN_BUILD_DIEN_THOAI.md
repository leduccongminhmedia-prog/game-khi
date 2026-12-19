# Build bản điện thoại (Android, iOS)

Dự án đã đặt sẵn: tên app, mã app `com.thang.thedeadlymonkey`, biểu tượng từ logo, chỉ màn ngang, IL2CPP + ARM64,
Android 8.0 trở lên, iOS 15 trở lên, quyền mạng, lời xin dùng micro (voice). Các mục này nằm trong
`Assets/TheDeadlyMonkey/Editor/TdmSetup.cs` (hàm `Mobile()`), Unity tự áp mỗi lần mở dự án.

## 1. Địa chỉ máy chủ (chỉ một chỗ)
Sửa tệp `Assets/TheDeadlyMonkey/Resources/server_address.txt`, rồi build lại.
- Thử trên một máy tính: `ws://127.0.0.1:8787`
- Thử bằng điện thoại: chạy máy chủ trên máy tính (MayChu_Windows), máy tính và điện thoại cùng Wi-Fi.
  Xem IP máy tính bằng `ipconfig` (ví dụ 192.168.1.23), ghi `ws://192.168.1.23:8787`, cho phép cổng 8787 trong tường lửa Windows.
- Khi thuê VPS: ghi `wss://tên-miền-của-bạn`.

## 2. Android (làm được trên máy Windows)
1. Unity Hub > Installs > Unity 6000.7.1f1 > Add modules > tích **Android Build Support** (kèm OpenJDK, Android SDK & NDK).
2. Mở dự án, menu **The Deadly Monkey > Build bản Android (APK)**. Lần đầu Unity đổi nền tảng sang Android, hơi lâu.
3. Tệp ra ở `Build/Android/TheDeadlyMonkey.apk`. Chép vào điện thoại và cài (cho phép cài từ nguồn ngoài).
4. Đưa lên Google Play sau này: cần tài khoản nhà phát triển Google Play, tệp .aab và khoá ký riêng.

## 3. iOS (cần máy Mac)
1. Unity Hub > Add modules > **iOS Build Support** (có thể cài trên Windows để xuất dự án).
2. Menu **The Deadly Monkey > Xuất dự án iOS (Xcode)**: ra thư mục `Build/iOS`.
3. Chép thư mục đó sang máy Mac có Xcode, mở `Unity-iPhone.xcodeproj`, chọn tài khoản Apple ở Signing & Capabilities,
   cắm iPhone và bấm Run. Cài lên máy mình chỉ cần Apple ID miễn phí (app hết hạn sau 7 ngày);
   phát hành App Store cần Apple Developer Program (trả phí hằng năm).

## Ghi chú
- Máy chủ thử dùng `ws://` (không mã hoá) nên dự án cho phép kết nối không mã hoá. Khi lên VPS dùng `wss://`.
- Nút cảm ứng chỉ hiện trên bản điện thoại.
