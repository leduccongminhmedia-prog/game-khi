# Giao thức online – The Deadly Monkey (bản giao thức 1)

Dùng chung cho bản Windows và bản điện thoại sau này. Hằng số và hàm làm sạch nằm ở `src/net/proto.js`.

## Kết nối
- WebSocket tại `/ws` (ví dụ `ws://127.0.0.1:8787/ws`, khi có chứng chỉ thì `wss://ten-mien/ws`).
- Tin nhắn chữ là JSON `{ t, rid?, ... }`. Yêu cầu có `rid` được trả lời bằng `{ t: 'res', rid, ok, err?, ...kết quả }`.
- Tin nhắn nhị phân chỉ dùng cho giọng nói: byte đầu `1`, sau đó 320 byte μ-law 8 kHz (40 ms). Máy chủ chuyển tiếp thành `[1][uid u32 LE][320 byte]`.
- HTTP: `GET /health`, `GET /avatar/<id>`, `POST /avatar` và `DELETE /avatar` (kèm `Authorization: Bearer <mã phiên>`, ảnh webp/png/jpeg tối đa 256 KB).

## Máy người chơi gửi
| t | Trường | Ghi chú |
|---|---|---|
| hello | proto, token? | luôn gửi đầu tiên; có mã phiên thì đăng nhập lại |
| register | username, display, password, dob | dob `YYYY-MM-DD`, dưới 13 tuổi bị từ chối; ngày sinh không bao giờ gửi cho người khác |
| login / logout | username, password | trả về mã phiên 30 ngày; máy chủ chỉ giữ bản băm sha256 của mã |
| password | oldPassword, newPassword | đăng xuất mọi nơi khác |
| save | save | đồ đang mặc, cài đặt, danh sách tắt tiếng; máy chủ lọc lại bằng `cleanSave` |
| profile | display | đổi tên hiển thị |
| me, friends, blocks | | đọc lại |
| friend.add | username hoặc id | |
| friend.accept / friend.remove | id | |
| block / unblock | id | |
| report | id, reason, note? | reason: chat, voice, name, avatar, cheat, other; máy chủ đính kèm vài câu chat gần nhất |
| dm | to, text | chỉ giữa bạn bè |
| chat | text hoặc quick | dưới 18 tuổi chỉ gửi được câu chat nhanh (`quick` là số thứ tự trong `QUICK`) |
| room.quick / room.create / room.join(code) / room.leave | | |
| room.vote(mode) / room.start / room.invite(id) | | |
| in | x, z, ly, lp, các nút | phím 30 lần/giây, không có `rid`; xem `sanitizeInput` |
| ping | | |

## Máy chủ gửi
`me`, `kicked`, `room`, `chat`, `dm`, `friends`, `friendReq`, `invite`, `init` (bắt đầu ván), `s` (ảnh chụp 20 lần/giây), `end` (kết quả và chuối nhận được), `pong`.

Ảnh chụp `s`: `gt` giờ ván, `c` mảng nhân vật đã nén (`packChar`, thứ tự trường `CH`), `me` trạng thái riêng (`packMe`), `g` trạng thái chung (thời gian, cửa, trạm, chuối trên sàn…), `e` sự kiện (tiếng, máu, thông báo). Quái chỉ nhận vị trí khỉ nó nhìn thấy (trừ lúc chuông reo).

## Chống gian lận
Máy chủ chạy toàn bộ luật chơi. Máy người chơi chỉ gửi phím; vị trí, vận tốc, đòn đánh, chuối, đồ trong tủ đều do máy chủ tính. Phím bị làm sạch, giới hạn ~40 gói/giây, bấm vùng vẫy tối đa 14 lần/giây; vi phạm nhiều lần bị ngắt (mã 4008).
