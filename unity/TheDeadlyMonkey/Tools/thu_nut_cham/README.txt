Bài thử nút cảm ứng (bản 24), chạy không cần Unity:
  dotnet run -c Release        -> bấm từng nút của vai Quái và vai Khỉ con trong ván offline, in bảng ĐẠT / LỖI
  python3 kiem_tra_lenh_bam.py -> kiểm tra mỗi nút trong TouchUi.cs đều có lệnh bấm (không nằm trong chú thích) và lệnh đó được Controls đọc
Thư mục Tools nằm ngoài Assets nên Unity không biên dịch các tệp này.
