# The Deadly Monkey – bản Unity (C#)

Dự án Unity của The Deadly Monkey, chuyển từ bản JavaScript vòng 10.

## Mở dự án
1. Mở **Unity Hub** → **Add** → **Add project from disk** → chọn thư mục `TheDeadlyMonkey` này.
2. Mở bằng **Unity 6** (6000.0 trở lên). Nếu Hub báo khác phiên bản, chọn bản Unity 6 đã cài trong máy rồi bấm mở tiếp.
3. Lần mở đầu Unity nạp tài nguyên vài phút. Xong, game tự tạo cảnh `Assets/Scenes/Main.unity` và mở nó.
   Nếu Unity hỏi khởi động lại vì Input Manager, bấm Yes.
4. Bấm nút **Play** ở giữa phía trên để chơi thử ngay trong Unity.
5. Đóng gói bản .exe: menu **The Deadly Monkey → Build bản Windows**. Bản build nằm ở `Build/TheDeadlyMonkey/`.

Không thấy cảnh hoặc màn hình xanh trống: menu **The Deadly Monkey → Dựng lại cảnh Main**.

## Cập nhật từ bản cũ (bản Unity 9 trở về trước)
Các bản mới **xoá và đổi tên nhiều file**, nên đừng chép đè lên thư mục cũ:
1. Đóng Unity. Xoá thư mục `Assets` cũ trong dự án của bạn.
2. Chép thư mục `Assets` mới từ zip vào. `Packages` và `ProjectSettings` chép đè cũng được.
3. Mở lại bằng Unity Hub. Unity tự nạp lại.
Máy chủ: thay cả thư mục `MayChu_Windows` (giữ lại thư mục `data` cũ nếu muốn giữ tài khoản; máy chủ tự thêm cột mới vào cơ sở dữ liệu).

## Bản 35
- **Điều khiển điện thoại:** bỏ nút Chạy: kéo cần gạt nhẹ là đi chậm, kéo hết cỡ (từ 90%) là chạy nhanh. Nút trong ván to hơn 20%, hàng nút nhỏ trên cùng to hơn. Giữ nút Tấn công (kể cả vừa giữ vừa kéo xoay màn hình) thì tự đánh liên tục. Nhãn 18+ trong ván kéo thẳng để dời chỗ, thả tay là lưu.
- **Lưu cài đặt trên máy:** vị trí / cỡ nút, máu me, âm lượng... lưu cả trên máy (PlayerPrefs), thoát game vào lại không mất, kể cả khi chơi offline. Có tài khoản thì máy chủ vẫn giữ bản chính.
- **Máu me:** mặc định máu trắng (Giảm máu me bật). Tắt trong Cài đặt mới thấy máu đỏ. Khoá lưu đổi thành `gore2` để tài khoản cũ cũng về mặc định mới.
- **Góc nhìn thứ nhất:** chỉ giấu phần thân mình ở hai bên và phía sau máy quay; tay vung ra trước mặt không còn bị khuyết.
- **Quái cầm xác / tay:** vẫn còn nút Tóm (chạm nhanh = ném, giữ = giơ lên, có khỉ trong tầm = bỏ xác tóm khỉ) và vẫn chém được bằng nút Tấn công.
- **Đánh hơi:** khỉ trong 35 m hiện bóng trắng xuyên tường trong lúc đánh hơi.
- **Khỉ con:** bỏ vạch đỏ chỉ hướng bước chân quái và viền đỏ khi quái ở gần. Khi chuông kêu, khỉ con cũng thấy quái màu đỏ xuyên tường (máy chủ gửi vị trí quái trong lúc chuông kêu).
- **Bò ngang trên tường:** sang trái / phải khi đang leo nhanh bằng 85% tốc độ leo (trước chỉ 1,8 m/s), cả khỉ con lẫn quái. Chỉnh ở `Tuning.CrawlSide`.
- **Tủ đồ:** nút, tab và ô to hơn. Tab Vũ khí chia hai ô **Vũ khí** và **Găng tay**: mặc dao / cưa không còn bắt buộc kèm găng. Lưu chung trong `weap` dạng `"vũ khí+găng"` (mã cũ không có `+` vẫn đọc được, găng mặc định ba móng).
- **Admin khi máy chủ tắt:** đăng nhập được bằng tài khoản admin để thử offline (mở mọi món). Máy chỉ giữ mã băm mật khẩu: lần đăng nhập admin online thành công gần nhất, hoặc dòng trong `Assets/TheDeadlyMonkey/Resources/admin_offline.txt` tạo bằng `TdmServer admin offline-hash <tên> <mật khẩu>`.
- **Giao diện:** bỏ chữ phiên bản "Bản Unity" và dòng "Đu bằng hai tay…" ở menu.
- **Dọn code:** bỏ hẳn code bò trần (đã tắt từ bản 32), giàn xà (tắt từ bản 33), giấy dán tường thử nghiệm và danh sách ảnh nút cũ không dùng.

## Bản 15: tài khoản, pháp lý, vận hành, map thứ hai và giữ chân người chơi
Cách chép vào: **xoá thư mục `Assets` cũ** rồi chép `Assets` mới. Chạy `MayChu_Windows\Chay_may_chu.bat` bản mới (máy chủ và game phải cùng bản 15), rồi bấm Play.
- **Mở game:** màn tải → Tài khoản (đăng nhập / tạo tài khoản / chơi bằng tài khoản khách) → Điều khoản và Chính sách riêng tư (phải tick đồng ý) → menu. Khách vẫn khai ngày sinh (dưới 13 bị chặn), thoát game là mất, nâng cấp lên tài khoản thường giữ nguyên tiến trình.
- **Pháp lý (bản nháp, cần bạn đọc lại, không phải tư vấn pháp lý):** `Assets/TheDeadlyMonkey/Resources/legal/` (privacy_vi, terms_vi, privacy_en, terms_en). Điền chỗ trong ngoặc vuông: tên người vận hành, email liên hệ. Đọc lại trong Cài đặt > Điều khoản và quyền riêng tư. Đổi nội dung thì tăng `Proto.TERMS_VER` để mọi người đồng ý lại.
- **Tài khoản:** quên mật khẩu bằng mã 6 số qua email (cần cài SMTP trên máy chủ), email không bắt buộc, tự xoá tài khoản trong Cài đặt.
- **Vận hành:** trang quản trị trên trình duyệt `/admin`; báo lỗi tự động khi game gặp lỗi (tắt được); sao lưu dữ liệu mỗi ngày; chặn tạo tài khoản hàng loạt, chặn spam chat (lặp lại, gửi link, nhắn dồn thì tắt chat 30 giây, tăng dần); bảo trì có đếm ngược.
- **Theo vùng phát hành** (`data/region.json`, `REGION=vn`): nhãn tuổi luôn hiện góc trên (18+/16+/12+/00+), dưới 18 tuổi chơi tối đa 180 phút mỗi ngày (cảnh báo khi còn 15 và 5 phút), chế độ ít máu (không máu, không xé đôi, không nhổ tay).
- **Lối chơi:** map thứ hai **Kho tối** (kệ sắt leo lên chạy trên cao, khe hở lách qua, văn phòng giữa kho, đèn treo lẻ loi; chủ phòng riêng chọn, phòng công khai 35%); sự kiện ngẫu nhiên trong ván (mất điện: quái chỉ thấy khỉ gần; sương dày; quái nổi điên chạy nhanh hơn 18 giây); kỹ năng riêng của mặt quái bấm **K** (Mõm Quỷ, Thợ Mỏ lưu huỳnh/bạc: đánh hơi thấy khỉ xuyên tường; Quỷ Rỗng: tàng hình; Thợ Mỏ đen/nâu: đặt bẫy kẹp); khởi động **1 chọi 1** 3 phút với bot.
- **Giữ chân:** nhiệm vụ hằng ngày (3 việc/ngày), quà đăng nhập 7 ngày (ngày 7 lông Huyền thoại), danh hiệu hiện cạnh tên, nút Rủ chơi (tạo phòng riêng và mời bạn), xem trận khi đã chết (chuột trái/phải đổi người), 5 biểu cảm (phím 1–5, bán trong tab Biểu cảm của cửa hàng).
- **Kinh doanh:** skin mở bằng quảng cáo có thưởng (Xanh đầm 5 lượt, Băng giá 3 lượt; tối đa 10 quảng cáo/ngày; chỉ bản điện thoại; **chưa gắn SDK AdMob**, xem `Scripts/Client/Ads.cs`), gói khởi đầu (giao diện mẫu, chưa thu tiền), mã quà tặng (tạo ở trang /admin), giới thiệu bạn bè (bạn mới nhập tên đăng nhập người mời; đủ 3 ván thì cả hai +300 chuối và lông Bạn thân; khác máy mới tính).

## Bản 14: gọn hơn, nhiều tính năng online, lối chơi mới, đẹp hơn
Cách chép vào: **xoá thư mục `Assets` cũ** rồi chép `Assets` mới (không gộp đè). Chạy `MayChu_Windows\Chay_may_chu.bat` bản mới trước (máy chủ và game phải cùng bản 14), rồi bấm Play.
- **Gọn lại:** Tủ đồ gộp với cửa hàng (có rồi thì Mặc, chưa có thì hiện giá); không khoá đồ theo cấp nữa; một chế độ chính Sống sót cho phòng công khai (bật đủ 3 cầu dao là cửa mở ngay); đang cầm khỉ: chuột trái đòn theo góc nhìn, G xé đôi; tính năng mở dần theo cấp (vật phẩm cấp 3, cứu bạn cấp 4, đu xà cấp 5).
- **Online:** hạng mùa giải Đồng → Kim cương, ghép trận theo điểm hạng, lông thưởng cuối mùa; phòng riêng có mật khẩu và luật của chủ phòng (thời gian, bản đồ, 1–2 quái, chế độ); bảng xếp hạng tuần (bắt khỉ, cứu bạn, điểm hạng); quản trị đăng thông báo và sự kiện chuối x2; 2 quái khi phòng có 8–10 người thật; máy chủ chống bơm phím và ghi nhật ký chuyển động bất thường.
- **Lối chơi:** đu xà giữ đà, thể lực cho chạy / leo / lướt / bám xà (hết thì Mệt), tiếng động hiện chấm trên bản đồ của quái, 60 giây cuối đèn chập chờn và quái nhanh dần, cửa sập khỉ đóng được còn quái phải phá 3 giây. Bot cũng dùng những thứ này.
- **Đồ hoạ:** vũng sáng dưới đèn trần, khu mất điện cuối ván, hậu kỳ tự viết cho Built-in (chỉnh màu ấm kiểu Backrooms, bloom, viền tối, hạt phim), bụi lơ lửng. Tất cả theo mức hình: Thấp tắt hết cho điện thoại yếu, Vừa chỉnh màu + viền tối, Cao thêm bloom và bụi, Rất cao bloom kỹ hơn và nhiều đèn hơn.
- **Mô hình Sketchfab bạn gửi:** đèn pin, bom khói, ná cao su (đồ nhặt), tủ sắt (chỗ trốn), tủ điện (cầu dao / trạm điện), cửa gỗ hai cánh (cửa sập), thùng gỗ (thay thùng các-tông), đèn huỳnh quang (treo ở đèn trần gần bạn, mức Cao / Rất cao), chìa khoá cổ (chế độ Chạy trốn). Ảnh texture đã thu nhỏ (512–1024 px). Danh sách tác giả và giấy phép: `MO_HINH_SKETCHFAB.txt`.
- **Mở rộng:** giá, đồ mới, thời gian chế độ sửa trong `data/content.json` của máy chủ (không cần sửa mã). Xem `HUONG_DAN_MO_RONG.md`.

## Bản 13: chỉ chơi online
Game giờ **chỉ chơi online**: mọi ván chạy trên máy chủ, thiếu người thì máy chủ cho bot vào chỗ trống. Chưa thuê VPS thì chạy máy chủ ngay trên máy mình:
1. Mở thư mục `MayChu_Windows` trong zip, bấm đúp `Chay_may_chu.bat` (để cửa sổ đen đó chạy).
2. Mở Unity, bấm **Play** → **Chơi online** → tạo tài khoản (lần đầu) → vào sảnh.
3. Chơi một mình: **Tạo phòng riêng** → **Bắt đầu**: bot lấp đủ chỗ. Hoặc **Vào phòng công khai**: đợi đếm ngược (bỏ phiếu xong thì 5 giây).
Địa chỉ máy chủ mặc định `ws://127.0.0.1:8787` (chính máy đó); đổi ở tệp `Assets/TheDeadlyMonkey/Resources/server_address.txt` (bản 18) rồi build lại.
- Bot theo trình người chơi: cấp trung bình 1–4 thì bot Dễ, 5–11 Vừa, từ 12 Khó. Bot nhặt vật phẩm, chạy về phía tủ trống để trốn, quái gầm khi khỉ bỏ chạy, tới chỗ khỉ vừa biến mất để lục tủ, dùng cả ba đòn đập, bóp, ném.
- Menu gọn: Chơi online, Tủ đồ, Cách chơi, Cài đặt (và Quản trị nếu là admin). Cột menu tự co cho vừa màn hình điện thoại.
- Font mới: Saira Stencil One cho tiêu đề và nút, Barlow cho chữ thường (đều OFL, đủ dấu tiếng Việt).
- Cài đặt: chất lượng hình Thấp / Vừa / Cao / Rất cao (lần đầu tự chọn theo máy) và khung hình Tự động / 30 / 60 / 90 / 120 / Tối đa.
- Cửa hàng: bảng nằm nửa trái, nhân vật mặc thử hiện ở nửa phải.
- Quái và khỉ chỉ lướt / vồ được khi đang đứng trên mặt đất.
- Cân bằng Sống sót: mỗi cầu dao làm cửa mở sớm 15 giây (trước 25), ít khỉ còn sống thì cửa mở sớm tới 1,5 lần (trước 2 lần).

## Có gì mới (bản Unity 10, 11, 12)
**Bản 10**
- Khỉ không còn thấy quái xuyên tường. Quái vẫn thấy khỉ xuyên tường lúc chuông kêu.
- Cầm khỉ: chuột trái theo góc nhìn: cúi hẳn xuống = đập sàn, ngẩng hẳn lên = bóp nát, nhìn ngang = ném.
- Cửa hàng + ví chuối trên máy chủ (mua lông, mặt quái, vũ khí, phụ kiện, vệt lướt). Màn hình Nạp chỉ là giao diện mẫu, bấm không trừ tiền.
- Quái và khỉ to hơn. Giao diện làm lại theo các zip bạn gửi (sảnh, cài đặt, thua/thắng, bạn là quái/bạn là khỉ, HUD).
- Chữ số kiểu công nghiệp làm bằng chữ uGUI (font Anton và Barlow Condensed, giấy phép OFL, không dùng TextMeshPro).
- Tài khoản admin, màn hình Quản trị, mời bạn vào phòng, nút ▶ CHƠI NGAY, hỗ trợ nhắm trên điện thoại, nhặt và bỏ ná.

**Bản 11**
- Vật phẩm rải ngẫu nhiên: đèn pin (làm quái loá), bom khói (che mắt quái), băng gạc (mọc lại tay). Phím Z dùng.
- Tủ trốn (E): trốn tối đa 15 giây, quái mở tủ được.
- Báo hiệu "Quái ở đây" (H hoặc nút giữa chuột).
- Mất mạng giữa ván: game hiện "Đang kết nối lại…" và vào lại đúng ván.
- Ít khỉ còn sống: cửa thoát mở sớm hơn (Sống sót), cần ít trạm điện hơn (Chạy trốn).

**Bản 12**
- Cài đặt **Giảm máu me** (thay máu bằng bông trắng); tài khoản dưới 18 tuổi luôn bật.
- Âm thanh 3D: bước chân quái nghe theo hướng trái/phải và nghẹt đi khi có tường chắn.
- Mỗi mặt quái một kỹ năng riêng (ghi trên thẻ trong cửa hàng và màn hình đầu ván).
- Treo máy online: 30 giây bị nhắc, 45 giây thì bot chơi thay, người đó về phòng chờ và không nhận chuối ván đó.
- Hồ sơ online: số ván, tỉ lệ thắng, cứu bạn, thoát, làm quái, bắt khỉ.
- Map **Tầng 0 nhỏ** (một phòng, khoảng 125 × 94 m, 4 trạm điện, tối đa 5 người): chọn trong sảnh offline; online máy chủ tự dùng khi phòng có 3–5 người thật.
- Trang Cách chơi viết lại, có bản riêng cho điện thoại, và thêm chữ tiếng Anh cho các phần mới.

## Cấu trúc
- `Assets/TheDeadlyMonkey/Core/` – luật chơi bằng C# thuần (không dùng Unity): di chuyển, leo tường, bắt, giết một đòn,
  ba chế độ, bot, thưởng. Dùng chung cho máy chủ online sau này, nên máy chủ quyết mọi thứ, máy khách chỉ gửi phím.
- `Assets/TheDeadlyMonkey/Core/Tuning.cs` – mọi con số tốc độ, nhảy, thời gian hồi chiêu. Muốn nhanh chậm hơn thì sửa ở đây.
- `Assets/TheDeadlyMonkey/Scripts/Client/` – phần hình ảnh, âm thanh, giao diện, máy quay, điều khiển.
  `GameRunner.cs` là vòng lặp chính; `Screens.cs` và `Hud.cs` là các màn hình; `I18n.cs` là chữ tiếng Anh.
- `Assets/TheDeadlyMonkey/Scripts/Rig/` – xương và hoạt ảnh tự sinh cho khỉ và quái.
- `Assets/StreamingAssets/models/` – mô hình .glb có sẵn. `Assets/StreamingAssets/ui/` – ảnh nút, logo, ảnh tủ đồ.
- `Assets/TheDeadlyMonkey/Resources/snd/` – các tiếng bạn gửi (gầm, hét, chuông…). Tiếng còn lại sinh bằng code.

## Model của bạn
Bỏ `monkey.glb` hoặc `monster.glb` vào thư mục `models` cạnh file .exe (trong Unity: thư mục `models` cạnh `Assets`).

## Chơi online
Bấm **Chơi online** ở menu. Lần đầu tạo tài khoản (cần ngày sinh, dưới 13 tuổi không tạo được; 13–17 tuổi không voice, trong phòng chỉ chat nhanh).
Máy chủ chạy luật chơi và quyết định mọi thứ; game chỉ gửi phím lên 30 lần mỗi giây và vẽ lại ảnh chụp máy chủ gửi về 20 lần mỗi giây.
Máy không lưu gì xuống ổ đĩa: mã đăng nhập chỉ nằm trong bộ nhớ, mở game lại thì đăng nhập lại. Đồ đang mặc, cài đặt và danh sách tắt tiếng nằm trên máy chủ.

- Sảnh online: Vào nhanh, Tạo phòng riêng, Vào phòng bằng mã, đổi tên hiển thị, đổi mật khẩu, bạn bè (kết bạn, nhắn tin, mời vào phòng, xoá).
- Phòng chờ: bỏ phiếu chế độ, chủ phòng riêng bấm Bắt đầu, chat (câu nhanh và chữ), nút ⋯ cạnh tên để kết bạn, tắt tiếng, chặn, báo cáo.
- Trong ván: **T** hoặc **Enter** mở chat, **giữ B** để nói (voice, từ 18 tuổi). Hết ván: Về phòng chờ hoặc Rời phòng.
- Địa chỉ máy chủ (bản 18): chỉ một chỗ, tệp `Assets/TheDeadlyMonkey/Resources/server_address.txt` (ví dụ `ws://192.168.1.10:8787` hay `wss://ten-mien`), sửa rồi build lại.
  Không có thì game dùng `ws://127.0.0.1:8787` (máy chủ chạy trên chính máy đó).

## Máy chủ online (thư mục `Server` cạnh `TheDeadlyMonkey`)
Máy chủ viết bằng C# (.NET 8) và dùng chung thư mục `Core` với game, nên luật chơi online và offline là một.
- Cách nhanh trên Windows: chạy `MayChu_Windows/Chay_may_chu.bat` trong tệp zip (không cần cài gì). Windows hỏi tường lửa thì cho phép mạng riêng (Private).
  Dữ liệu tài khoản nằm trong `MayChu_Windows/data`. Bạn bè cùng mạng nhà gõ `ws://<IP máy bạn>:8787` vào ô địa chỉ máy chủ.
- Từ mã nguồn (cần .NET 8 SDK): trong thư mục `Server` gõ `dotnet run -c Release`.
- Đóng gói lại: `dotnet publish -c Release -r win-x64 --self-contained true -p:PublishSingleFile=true -p:IncludeNativeLibrariesForSelfExtract=true`
  (thay `win-x64` bằng `linux-x64` cho VPS Linux).
- Biến môi trường: `PORT` (mặc định 8787), `HOST` (0.0.0.0), `DATA_DIR` (./data), `TRUST_PROXY=1` khi chạy sau Caddy/nginx,
  `ADMIN_USER` / `ADMIN_PASS` (tài khoản admin tạo ở lần chạy đầu; không đặt `ADMIN_PASS` thì máy chủ tự sinh mật khẩu, in ra một lần và ghi vào `data/admin_lan_dau.txt`, đọc xong nên xoá tệp này).
  `TDM_AFK="4,8"` chỉ dùng khi thử máy chủ (giây nhắc, giây đuổi người treo máy; mặc định 30 và 45).
- Quản trị: `TdmServer admin stats | reports | done <mã> | user <tên> | ban <tên> [lý do] | unban <tên> | clear-avatar <tên> | give <tên> <chuối> | set-pass <tên> <mk> | make-admin <tên> | remove-admin <tên>`.
- Cơ sở dữ liệu mới (SQLite, mật khẩu băm PBKDF2), không đọc được tài khoản của máy chủ Node cũ ở vòng 9–10. Giao thức giữ nguyên, nên bản web vòng 10 cũng vào được máy chủ này.
- Tệp cài VPS `cai_vps.sh` cũ là cho máy chủ Node; khi thuê VPS sẽ làm bản cho máy chủ C#.

## Chưa có trong bản Unity này
- Map riêng `map.glb` của bạn: bản này chạy map Tầng 0 và Tầng 0 nhỏ.
- Đổi ảnh đại diện ngay trong game (ảnh đổi ở bản web vẫn hiện cho người khác).
- Nạp chuối bằng tiền thật: cần tài khoản Google Play Console / Apple Developer, gắn Unity IAP, máy chủ kiểm tra hoá đơn; trên PC cần cổng thanh toán riêng.

## Phím
Shift chạy · Space nhảy, trên tường nhìn vào tường để leo, nhìn ra ngoài để bật đi · Chuột trái đánh/giết · Chuột phải tóm (quái) hoặc bắn ná (khỉ) ·
E nhặt, sửa, chui vào / ra khỏi tủ, mở tủ (quái) · Z dùng vật phẩm · H hoặc nút giữa chuột báo "Quái ở đây" · C lướt / vồ · R gầm (làm khỉ gần đó hoảng sợ, chạy chậm, bị lộ; hồi 12 giây) · G nhổ tay khỉ, bỏ ná · Q vẫy hoặc thả khỉ đang cầm · V đổi góc nhìn · M nhạc · F3 FPS · F11 toàn màn hình · Esc tạm dừng.
Đang cầm khỉ: chuột trái theo góc nhìn (cúi xuống đập sàn, ngẩng lên bóp nát, nhìn ngang ném; ném chỉ nát khi đập thẳng vào tường cao), chuột phải đổi cầm 1 tay / 2 tay, G nhổ tay (cầm 2 tay thì xé đôi), Q thả ra. Đang cầm khỉ thì không gầm được.

## Bản điện thoại (Android, iOS)
Nút cảm ứng chỉ hiện ở bản điện thoại; bản máy tính vẫn dùng phím và chuột.
- Chạm vào nửa trái màn hình: cần gạt hiện ngay dưới ngón tay để đi. Kéo ở phần còn lại để xoay máy quay.
- Nút góc phải dưới: Tấn công, Nhảy (khi bị tóm thì bấm liên tục để giãy), Tóm / Bắn / Cầm 1-2 tay, Lao hoặc Lướt, Gầm (chỉ quái), Nhổ tay.
- Bên trái: Chạy (bấm để bật, bấm lại để tắt), Nhặt · Sửa (đổi thành Trốn / Ra ngoài / Mở tủ khi đứng cạnh tủ), Quái ở đây.
- Nút vật phẩm (đèn pin, bom khói, băng) hiện khi đang cầm vật phẩm.
- Hàng trên phải: Tạm dừng, Góc nhìn, Vẫy tay, Chat và Nói (khi chơi online).
- Ảnh nút ở `Assets/StreamingAssets/ui/touch`. Thay ảnh cùng tên là đổi nút; ảnh `en_*.png` dùng khi chọn tiếng Anh.
- Thử trên máy tính: Window > General > Device Simulator, chọn một điện thoại rồi bấm Play.
- Xuất bản: File > Build Profiles, chọn Android, Switch Platform, Build.

## Bản 16 (sửa theo lần chạy thử bản 15)
- Sửa lỗi 628 dòng ArgumentOutOfRange ở LookFx.cs:73 (danh sách đèn của map trước còn sót khi đổi map).
- Màn hình gần như đen: Kho tối sáng hơn, mất điện vẫn tối nhưng nhìn được; có ánh sáng nhẹ quanh máy quay để luôn thấy nhân vật gần mình. Bớt hạt nhiễu, bớt bụi.
- Khỉ con chỉ lướt (C) khi đã đứng chắc trên đất; không lướt được khi đang nhảy, đang bay hay vừa chạm mép tường. Quái cũng không vồ trên không.
- Chọn vai trước ván: Ngẫu nhiên / Làm quái / Làm khỉ con (trong sảnh và trong phòng chờ). Nhiều người chọn quái thì bốc thăm.
- CHƠI THỬ OFFLINE (tạm thời): nút ở menu chính, chọn vai, bản đồ, chế độ; không cần máy chủ, không cộng chuối. Tắt bằng GameRunner.OFFLINE_TEST = false.
- Giao diện: màn đăng nhập gọn (ô nhập to, địa chỉ máy chủ ẩn vào nút Máy chủ, email + mã mời ẩn vào dòng không bắt buộc), sảnh chỉ còn nút CHƠI NGAY to, hàng chọn vai, một hàng phòng, một hàng 4 nút; Hồ sơ và Thêm là bảng riêng. Tin trong ván tối đa 3 dòng.
- Điện thoại: bảng người chơi chuyển sang trái dưới bản đồ nhỏ, thu gọn sẵn (chạm để mở), không còn đè nút.
- Máy quay gần hơn nên nhân vật to hơn trên màn hình. Mặt trên vách và thảm bớt rối mắt. Phòng riêng chọn được Kho tối (bản 15 máy chủ bỏ qua).

## Bản 17 (sảnh Chơi online theo mẫu của bạn)
- Dùng bộ hình the_deadly_monkey_online_ui_pack: nút đỏ, nút thép, ô vuông thanh dưới, tiêu đề CHƠI ONLINE, 7 biểu tượng. Đã thu nhỏ (21 MB còn khoảng 0,8 MB) và bỏ dấu lấp lánh ở góc. Ảnh nằm ở Assets/StreamingAssets/ui/lobby.
- Bố cục giống ảnh mẫu, PC và điện thoại dùng chung: MENU, Đăng xuất | tên (bấm mở Hồ sơ), chuối, hạng, Nâng cấp (khách) hoặc Nạp; cột trái tiêu đề, thống kê một dòng, VÀO PHÒNG CÔNG KHAI, TẠO PHÒNG RIÊNG, mã phòng + VÀO, hàng nhỏ VAI (bấm để đổi) + 1 CHỌI 1; thanh dưới 6 ô Nhiệm vụ, Quà ngày (chấm vàng khi có quà), Danh hiệu, Hộp mù, Xếp hạng, Bạn bè (số lời mời / tin chưa đọc).
- Biểu tượng trắng xương, chuyển vàng hổ phách #EAB308 khi rê chuột.
- Nền là hành lang 3D của menu, chỉ có dải tối bên trái. Bạn bè mở thành bảng bên phải.
- Hộp mù CHƯA có trong game: ô chỉ báo "Sắp có", không có mua bán.
- Nhập mã quà và Mời bạn chuyển vào bảng Hồ sơ. Đăng xuất tài khoản khách sẽ hỏi lại vì sẽ mất tài khoản.
- Chơi thử offline vẫn ở menu chính.

## Bản 34

- Tầng 0 sáng cả hai mặt vách: ảnh giấy dán tường trong mô hình là ảnh đã nướng bóng tối theo cách xếp phòng gốc (ghép 2 x 2 thì nhiều mặt đen kịt). Vách giờ dùng `l0-wallpaper.jpg` lát lặp theo toạ độ thế giới; ảnh thảm và trần trong `level0.glb` đã bỏ bóng nướng (`Tools/sang_map`).
- Quái đánh hỏng được tủ trốn: 3 đòn chém / vồ thì tủ vỡ, khỉ trong tủ bị hất ra và choáng 1 giây; tủ vỡ không trốn được, 45 giây sau dựng lại. Khỉ trong tủ thấy rung và thông báo khi quái đập. Máy chủ quyết định, sự kiện `lockhit`.
- Cầm xác / cánh tay: chuột trái và nút Tấn công không ném nữa. Giữ chuột phải (giữ Tóm trên điện thoại) = giơ theo hướng nhìn; nhấn nhanh dưới 0,22 giây = ném (lệnh `toss`, gửi lên máy chủ là `tq`).
- Tủ đồ: hết nháy khi bấm (UiKit.Clear tách ô cũ khỏi bố cục ngay; ảnh món đã chụp gắn lại tức thì), ảnh phụ kiện chụp nối tiếp nên không còn ô cam trống.
- Góc nhìn thứ nhất: phần lưới của chính mình trong bán kính 0,42 x chiều cao quanh mắt không vẽ (shader `_FpClip`), không còn thân / bướu lông che màn hình; góc nhìn 78 → 88 độ.
- Khỉ con nhỏ hơn quái (cao 1,8 thay 2,0; lông ngoài lost / deadape / gtag x0,84). Sức khỉ con bền gấp 3,5 (chạy, leo, lướt tốn ít hơn 3,5 lần).
- Chặn lỗi "Index and length must refer to a location within the string": xoá ô nhập chữ an toàn (`InputField.Clear()`), các chỗ cắt chuỗi có kiểm tra độ dài.
- Bài thử mới `Tools/thu_ban34` (phá tủ, ném xác, sức). `Tools/thu_nut_cham` 37/37.

## Bản 33 (Tủ đồ mới, vòng chọn hành động, sửa map Tầng 0, chân thật cho quái có chân)

- Tủ đồ: mô hình xem trước nhỏ lại, kéo ngang (chuột / ngón tay) hoặc nút < > để xoay 360 độ. Bấm một món chưa có: mặc thử lên mô hình, thanh dưới bảng hiện ảnh, giá và nút Mua ngay (không bật thông báo). Món đã có: bấm là mặc.
- Phụ kiện chia nhánh Đầu / Mặt / Cổ / Lưng & ngực / Ná, mỗi nhánh một món, các nhánh đeo cùng lúc (lưu trên máy chủ dạng "id1,id2"; Core/AccSlots.cs). Mũ thợ mỏ ở nhánh Đầu, khăn sao ở nhánh Cổ.
- Ô "Tay không" (vũ khí) và "Không đeo" (mỗi nhánh phụ kiện) có biểu tượng vòng tròn dấu X. Ảnh từng phụ kiện, ná chụp riêng món đó (Avatars.ItemShot).
- Vòng chọn hành động trong ván: Q (máy tính) hoặc nút Vẫy tay (điện thoại). Phím 1-5 vẫn dùng thẳng. Đang cầm khỉ / xác thì Q vẫn là thả.
- Quái cầm xác / cánh tay: giữ chuột phải (hoặc giữ nút Tóm) giơ món đang cầm theo hướng nhìn, bấm nhanh mới ném. Tóm khỉ khác khi đang cầm xác: phím F.
- Tầng 0: bỏ tấm nền gần đen nằm dưới thảm 3 cm (ở xa độ sâu không phân biệt được nên thành mảng đen, chớp nháy) và tấm thảm / trần trùng mặt ở vách giữa x = 0.
- Góc nhìn thứ nhất của quái đang cầm khỉ: khỉ vẽ xa và thấp hơn.
- Quái có chân (Cá Mập Khỉ, Thợ Mỏ Cuốc Gilla, Khổng Lồ Máu, Lão Tay Đen): thêm xương đùi, cẳng chân, bàn chân (Tools/khi_lethal build.py); chân bước bằng IK, chéo nhịp với tay. Leo tường: mọi mô hình dựng sống lưng thẳng áp vào tường, đẩy thân ra cho khỏi lún, tay chân bám xen kẽ.
- Khỉ con hồi sức nhanh hơn (16 → 56 mỗi giây khi không chạy). Khỉ con và quái chạy cùng tốc độ 13,6.
- Bot khỉ con mặc cả lông xịn và đeo phụ kiện nhiều nhánh.
- Bỏ giàn xà đu (Game.BARS_ON = false).
- Xác khỉ nằm hẳn trên sàn. Tools/chay_50_van thêm kiểm tra điểm xuất phát, khỉ lún sàn, khỉ đứng im quá 40 giây.

## Bản 32 (sửa đăng nhập trang quản trị, admin có sẵn mọi thứ, bỏ bò trên trần)

- **Trang quản trị /admin không đăng nhập được:** nguyên nhân hay gặp là mật khẩu admin. Trước đây ADMIN_PASS chỉ có tác dụng ở lần chạy máy chủ đầu tiên;
  chạy lần đầu không đặt thì máy chủ tự sinh mật khẩu (ghi vào data/admin_lan_dau.txt), đặt ADMIN_PASS về sau cũng không đổi được.
  Giờ ADMIN_PASS luôn là mật khẩu admin mỗi lần chạy. Thêm MayChu_Windows/Doi_mat_khau_admin.bat để đặt lại mật khẩu (tắt máy chủ trước).
  Cửa sổ máy chủ in địa chỉ trang quản trị và chỗ lấy mật khẩu mỗi lần chạy.
- **Tài khoản admin mở hết để thử:** có sẵn mọi lông, thân quái, vũ khí, hiệu ứng, biểu cảm, phụ kiện, ná (không ghi vào CSDL), hiện cấp tối đa, ví luôn còn ít nhất 99.999 chuối.
- **Bỏ quái bò trên trần** (bản 27) theo ý Thắng, kể cả dòng gợi ý "Đang bò trên trần…" và "bám lên trần". Mã vẫn còn, bật lại bằng Game.CEIL_ON = true.

## Bản 31 (làm lại mô hình, Tầng 0 cũ mở rộng gấp đôi, map 2 Kho Chứa, phụ kiện và ná)

- **Tầng 0 trở về map cũ (bản 28) và mở rộng gấp đôi:** ghép 2 x 2 bản (250 x 192 m), cột phải đảo hướng cho khác cảnh. Hai vách giữa (ngang, dọc) có 14 cửa rộng 9 m tự dò chỗ thoáng, 4 cửa sập, 2 lối ra ở góc bắc-tây và nam-đông.
  Map Original Backrooms của bản 29 đã gỡ (vẫn trong lịch sử GitHub).
- **Sáng hơn, không còn góc tối:** ánh sáng nền mạnh hơn, sương vàng nhạt và xa hơn (26–140 m), đèn hỏng và lúc mất điện không còn tối đen.
- **Map 2 "Kho Chứa"** từ mô hình "Lethal Ape Ape Storage" (laov dev, CC BY 4.0): khu kho tầng chính khoảng 240 x 335 m, trần 5,6 m, bê tông xám sáng, 252 đèn trần.
  Cắt bỏ phần hố, dốc và tầng khác; bỏ các cánh cửa trượt khổng lồ đóng kín hành lang. Hai lối ra: cuối hành lang phía nam và đầu nhánh đông khu kho phía bắc.
  Quái xuất phát ở phòng lớn phía tây, khỉ con ở ngã tư khu kho phía bắc. Va chạm đo từ chính hình (Tools/tao_map_kho).
  Phòng riêng: chủ phòng chọn Bản đồ (Ngẫu nhiên / Tầng 0 / Kho Chứa). Phòng công khai: ngẫu nhiên nửa nọ nửa kia. Chơi thử offline: chọn bản đồ trong bảng.
- **5 thân quái mới** (gói Gilla): Kẻ Nhe Răng, Búa Nghiền, Thợ Cuốc, Khỉ Máy Cưa, Cá Mập Khỉ. Búa Nghiền, Thợ Cuốc, Khỉ Máy Cưa cầm sẵn vũ khí của mô hình nên không gắn cưa / dao. Chỉ khác ngoại hình.
- **3 bộ lông khỉ con mới** (gói Gorilla tag playermodel): Khỉ Xám Gorilla, Gorilla Dung Nham, Gorilla Bầu Trời. Bộ lông cũ giữ nguyên.
- **Mục Phụ kiện mới trong Tủ đồ:** 45 phụ kiện (mũ, kính, mặt nạ, khăn, dây chuyền, cánh, ba lô, đàn…) và 2 ná, mua bằng chuối, máy chủ lưu. Phụ kiện chỉ đeo trên khỉ con, đi theo đầu / thân,
  tự khớp cỡ với từng bộ lông. Ảnh trong tủ đồ chụp từ mô hình thật (từng món một cho khỏi giật). Bot đeo phụ kiện ngẫu nhiên khoảng 1/3. Góc nhìn thứ nhất thì giấu phụ kiện của mình.
- Không dùng: các da BludApe trong gói Gilla (không có ảnh màu, chỉ trắng trơn) và kính "OG glasses" (hình lỗi).
- Bot quái tìm đường xa hơn trên map lớn (hành lang dài, đường vòng).
- Ghi công 11 mô hình mới trong Cài đặt > Giấy phép mô hình (danh sách cuộn được).
- Đã kiểm (ngoài Unity): biên dịch, 18 ván luật trên mỗi map, 50 ván bot xen kẽ hai map ổn định, 36 nút cảm ứng, kiểm tra máy chủ (mua và đeo phụ kiện, đăng nhập lại còn nguyên).
  Chưa chạy trong Unity và chưa thử trên điện thoại.

## Bản 30 (4 mô hình khỉ mới)

- Thêm 4 mô hình Thắng gửi (Sketchfab, CC BY 4.0): lông khỉ con **Tím Lạc Lối** (cub-lost, cấp 6, 700 chuối) và **Xác Trắng** (cub-deadape, cấp 8, 1000 chuối);
  thân quái **Khổng Lồ Máu** (monster-ogdus, cấp 9, 1200 chuối) và **Lão Tay Đen** (monster-olddus, cấp 10, 1400 chuối). Thân quái mới chỉ khác ngoại hình.
- Mô hình gốc ở tư thế chữ T hoặc đang bước, có loại không có xương: công cụ Tools/khi_lethal chỉnh tư thế (tay chống sàn, quái khom lưng co gối)
  và gắn vào đúng bộ xương khỉ con / quái của game. Đã chạy thử đứng, đi, chạy, leo, nhảy bằng mã cử động của game (ngoài Unity), vũ khí cầm đúng tay.
- Quái có chân: thêm khớp Feet đứng yên dưới sàn, chân co duỗi theo thân (lúc nằm bụng thì ngồi xổm).
- Ghi công 4 tác giả trong Cài đặt > Giấy phép mô hình; khung ghi công rộng hơn, dòng dài xuống hai dòng không đè nhau.
- Sửa lỗi: lông quà, lông thử thách tuần và món thêm trong content.json bị trả về đồ mặc định mỗi lần đăng nhập lại (máy chủ chỉ nhận danh sách cố định). Giờ nhận mọi món có trong danh mục; món chưa sở hữu vẫn bị trả về mặc định.
- Lông mới không có mũ bảo hộ và khăn ngôi sao (mô hình gốc không có), bật hay tắt hai món đó không đổi gì.
- Chưa chạy trong Unity và chưa thử trên điện thoại.

## Bản 29 (map Tầng 0 mới từ mô hình Original Backrooms: rộng hơn, trần cao, tường tới trần)

- **Map mới dựng từ mô hình "Original Backrooms" (Huuxloc, CC BY 4.0) bạn gửi.** Phòng gốc 25 x 25 m, trần 2,7 m được phóng to (ngang x2,4, cao x2,8): mỗi phòng 60 x 60 m, **trần 7,6 m, tường cao tới trần**.
- **Rộng hơn:** ghép 2 x 3 phòng thành map 121 x 180 m (bản lật / xoay 180 độ cho đỡ giống nhau), 14 cửa nối rộng 7 m giữa các phòng, 2 lối ra ở hai đầu (bắc bên trái, nam bên phải), 2 cửa sập đóng mở được ở hàng giữa.
- **Không lỗi:** hộp va chạm được đo lại từ chính hình sau khi ghép và khoét cửa nên hình và va chạm khớp nhau; mép cửa được ốp lại (tường trong mô hình là hai mặt mỏng). Đã kiểm: khỉ tới được 97% sàn (phần còn lại là ruột các khối tường đặc), tới được cả hai lối ra và 4 trạm điện; không điểm xuất phát, trạm hay súng nào nằm trong tường; 18 ván luật và 50 ván bot không ai kẹt trong tường hay rơi khỏi map.
- Giữ đồ để leo như trước (bục, gác, tháp, chồng thùng, 10 giàn xà), thang máy, nắp cống, thùng gỗ, vũng nước, tủ trốn.
- Hình: level0.glb mới (3,7 MB, ảnh 1024 x 1024 cho nhẹ điện thoại, bỏ lưới trần riêng vì ảnh tấm trần đã có lưới), đèn trần của mô hình làm vũng sáng.
- Công cụ: Tools/tao_map_backrooms/tao_map.py dựng lại map từ mô hình (đổi tỉ lệ, số phòng, độ rộng cửa ở đầu file). Sơ đồ map: game-khi-du-tay/ban29/so_do_map_tang0.png.
- Map Tầng 0 cũ (bản 1–28) vẫn trong lịch sử GitHub.
- Ghi công trong Cài đặt > Giấy phép mô hình 3D.

Chưa kiểm được nếu không có Unity: hình thật trong game (đã xem thử bằng ảnh dựng ngoài Unity), FPS trên máy yếu với map mới.

## Bản 28 (chỉ giữ map gốc, cầm 1 tay / 2 tay, rơi tay và xác, bảng chơi offline gọn, màn Hồ sơ mới)

Bản đồ:
- **Chỉ còn map gốc Tầng 0** (map Backrooms của bạn, ghép hai bản như từ đầu). Đã bỏ Tầng 0 nhỏ, Kho tối, Mê cung ngẫu nhiên, màn tự xếp bản đồ và mã map TDM1, cùng mọi chỗ chọn map (chơi thử offline, phòng riêng, máy chủ tự chọn, thử thách tuần, 1 chọi 1). Phòng 3–5 người giờ cũng chơi Tầng 0, bot lấp đủ chỗ.
- Vẫn còn trên Tầng 0: thùng gỗ, thang máy cần thẻ, nắp cống, vũng nước, khỉ phản bội, 2 quái, bộ đàm, sổ tay, bẫy dán.
- Phải bỏ theo map: tường mỏng phá được và lỗ thông gió (chỉ Mê cung có), phòng khói, quầng sáng đèn trần và nẹp chân tường của bản 27 (đồ hoạ riêng của Mê cung).
- Mã cũ vẫn nằm trong lịch sử GitHub (bản 27, commit a4b7809) nếu muốn lấy lại.

Quái cầm khỉ:
- **Cầm 1 tay / 2 tay trở lại:** đang cầm khỉ, bấm chuột phải (điện thoại: nút "Cầm 2 tay" / "Cầm 1 tay" ở chỗ nút Tóm) để đổi. 1 tay đi nhanh hơn (70% tốc độ, leo 80%); 2 tay chậm hơn (55%, leo 60%) và Tấn công thành xé. Dứt tay vẫn bỏ.
- **Giết khỉ kiểu nào cũng rơi hai cánh tay và để lại xác** (chế độ ít máu: chỉ có xác). Quái nhặt một trong hai bằng Tóm, Tấn công để ném, Thả để đặt xuống. Khi có cả xác và tay ở gần, nhặt cái gần nhất ngay trước hướng nhìn; chữ trên nút luôn đúng với thứ sẽ nhặt.

Giao diện:
- **Bảng Chơi thử offline gọn lại:** mỗi lựa chọn một thanh chọn (Vai, Chế độ), phần "Tuỳ chọn thêm" (khỉ phản bội, số quái, luật thử thách) thu gọn sẵn và hiện tóm tắt; nút Bắt đầu to, Đóng nhỏ.
- **Màn Hồ sơ mới** (bấm ảnh / tên ở góc trên phải sảnh): ảnh đại diện to, tên + nút Sửa tên, cấp và thanh kinh nghiệm, hạng, danh hiệu, 6 thẻ thống kê có biểu tượng, đồ đang mặc (chân dung khỉ con và quái), phần Tài khoản thu gọn ở cuối (đổi mật khẩu hoặc nâng cấp khách, email, mã quà, mời bạn, đăng xuất, xoá tài khoản).
- **Ảnh đại diện:** chọn chân dung chụp từ bộ lông khỉ con hoặc da quái bạn có; ảnh gửi lên máy chủ (JPEG, tối đa 256 KB) nên máy khác cũng thấy. Chưa chọn thì hiện chân dung khỉ con đang mặc.
- **Sảnh:** góc trên phải chỉ còn ảnh, tên và cấp; bỏ dải thống kê.

Đã kiểm tra: biên dịch, luật chơi trên Tầng 0 (cả khỉ phản bội và ít máu), 50 ván bot ổn định, máy chủ và các bài thử mạng (có thử đổi tên, gửi / tải / xoá ảnh đại diện), 36 bài thử nút chạm (có 3 bài mới cho cầm 1 tay / 2 tay và xé), bố cục.

Chưa kiểm được nếu không có Unity hay điện thoại: hình thật của chân dung ảnh đại diện (chụp lúc chạy), bố cục màn Hồ sơ và bảng chơi offline, cảm giác cầm 2 tay.

## Bản 27 (10 tính năng mới, ván dài hơn, map rộng hơn, sửa lỗi bản 26)

Sửa lỗi từ ảnh chụp bản 26:
- **Bản PC không còn nút điện thoại:** bản Windows / Mac không bao giờ hiện nút chạm. Trong Unity mặc định cũng là giao diện PC; muốn thử giao diện điện thoại thì bật menu "The Deadly Monkey > Thử giao diện điện thoại trong Unity". Bản Android / iOS vẫn có nút.
- **Biển chữ bị ngược, rối (THANG MÁY…):** nền biển giờ đặc, che chữ in ngược ở mặt sau. Áp dụng cho mọi biển trong map: LỐI RA, CẦU DAO, TRẠM ĐIỆN, THANG MÁY, ĐÃ BỊ KHOÁ, PHẢN BỘI.
- **Lỗi đỏ "ETC compression requires mip resolutions to be a multiple of 4":** ảnh trong mô hình chỉ được nén khi kích thước là luỹ thừa của 2 (từ 4 trở lên), ảnh lẻ giữ nguyên, hết lỗi.
- **2 quái:** quái này chém được khỉ đang bị quái kia cầm (khỉ chết như bình thường); bấm Tóm cạnh quái đồng đội khi không có khỉ tự do gần đó là lấy khỉ từ tay nó (chuyền khỉ).

10 tính năng mới:
- **Tiếng bước chân có hướng:** âm trái / phải rõ hơn, tiếng phía sau nhỏ lại; khỉ con thấy vạch đỏ ở rìa màn hình chỉ hướng tiếng bước chân quái.
- **Nhịp tim và rung:** quái càng gần (dưới 14 m) tim đập càng nhanh, điện thoại rung theo (tắt được bằng tuỳ chọn rung cũ).
- **Quái giả giọng:** nút Báo hiệu của quái là "Giả giọng": phát câu "Cứu tôi!" giả của một khỉ ngay chỗ quái đứng, 30 giây một lần. Bot quái cũng dùng.
- **Cõng đồng đội:** khỉ yếu (thể lực dưới 30, kiệt sức, đang hoảng hoặc đang choáng) được bạn cõng bằng Dùng; người cõng đi chậm còn 72%, người được cõng hồi thể lực; tối đa 15 giây, bấm Nhảy để xuống, bị đánh choáng thì rơi xuống.
- **Đánh dấu cho đồng đội:** bấm Báo hiệu khi nhìn vào chìa khoá, thẻ, đồ, tủ (có người / trống), cầu dao, nắp cống, thang máy, thùng, lối ra là đội thấy nhãn màu xanh kèm khoảng cách. Khỉ yếu hoặc đang bị tóm bấm thì thành "Cứu tôi!" màu vàng.
- **Bộ đàm:** 2 bộ đàm nằm trong map. Không có bộ đàm thì chat và nói chỉ nghe trong 30 m; hai người cùng có bộ đàm nghe nhau ở mọi khoảng cách.
- **Bẫy dán:** kỹ năng bẫy của quái thành bẫy dán: khỉ dính đứng im 2 giây và hét to (quái nghe thấy từ xa).
- **Bò trần:** quái đang trèo gần trần bấm Nhảy để bám trần, bò ngược trên trần (80% tốc độ), bấm Nhảy lần nữa là rơi xuống; rơi trúng khỉ thì tóm luôn.
- **Sổ tay trang nhật ký:** 12 trang kể chuyện toà nhà; mỗi ván rải 2 trang, đi qua là nhặt. Máy chủ lưu trang đã có; xem ở nút "SỔ TAY" trong sảnh.
- **Thử thách tuần:** mỗi tuần một luật (Không đèn, Quái siêu tốc, Sương mù dày, Tay không). Nút "THỬ THÁCH TUẦN" trong sảnh vào hàng chờ riêng; khỉ thắng ván thử thách nhận lông riêng của tuần đó (Bóng đêm, Tia chớp, Sương mù, Tay không). Ván thử thách không tính điểm hạng. Chơi thử offline cũng chọn được luật.

Ván dài hơn, map rộng hơn:
- Sinh tồn 300 giây (cửa mở ở 100 giây), Nhiễm 240 giây, Thoát 360 giây; quái được thả sau 12 giây thay vì 7.
- Mê cung ngẫu nhiên lớn hơn: lưới 9 x 6 phòng (trước 7 x 5), 4 trạm điện. Phòng công khai vào Mê cung 60% số ván. Mã map tự xếp vẫn là 7 x 5 (mã TDM1), máy chủ đọc được cả mã map lớn TDM2.
- Tầng 0 (map của bạn) giữ nguyên kích thước.

Đồ hoạ và tối ưu:
- Quầng sáng mềm quanh mỗi đèn trần ở Mê cung (một lớp lưới, một lệnh vẽ; mức Thấp tắt).
- Nẹp gỗ sẫm ở chân tường Mê cung.
- Bụi lơ lửng có cả ở mức Vừa (ít hạt hơn Cao).
- Khói và bụi dùng lại từ một kho (tối đa 60 cái cùng lúc) thay vì tạo mới; âm thanh tổng hợp được nhớ lại, không dựng lại mỗi lần phát.

Đã kiểm tra: biên dịch, luật chơi trên Tầng 0, map nhỏ, Mê cung lớn và map mã (có khỉ phản bội), 50 ván bot ổn định, máy chủ và các bài thử mạng (có thử thách tuần), 33 bài thử nút chạm, bố cục.

Chưa kiểm được nếu không có Unity hay điện thoại: hình thật của biển chữ, quầng đèn, bò trần, cõng; cảm giác rung; FPS thật trên máy yếu.

## Bản 26 (14 tính năng mới, đồ hoạ đẹp mà máy yếu vẫn mượt)

Bản đồ và đồ vật:
- **Mê cung ngẫu nhiên:** mỗi ván ghép một bản đồ Backrooms mới từ lưới 7 x 5 phòng (phòng rộng, phòng cột, mê vách, văn phòng, kho thùng, phòng dột, phòng xà, bục cao, phòng khói…). Phòng công khai có 45% ván vào Mê cung; phòng riêng và chơi thử chọn được.
- **Thùng gỗ đa dụng:** khỉ bê thùng (Dùng), đặt xuống để chặn cửa hoặc chồng lên để trèo, ném (Tấn công) trúng quái thì quái choáng 1,3 giây và buông khỉ đang cầm. Quái chém hoặc húc vào thùng là vỡ; thùng tự về chỗ cũ sau 45 giây.
- **Tường mỏng và lỗ thông gió:** quái chém hoặc lao vào tường mỏng là sập; lỗ thông gió 1,4 x 1,9 m chỉ khỉ con chui lọt.
- **Lối thoát phụ:** thang máy cần thẻ (thẻ nằm đâu đó trong toà nhà, chở 2 khỉ, đóng sau 15 giây), nắp cống phải giữ Dùng 10 giây để cạy (mỗi lần mở lọt 1 khỉ rồi đóng sập). Hai lối này chỉ dùng được khi điện gần đủ (còn thiếu 1 cầu dao hoặc trạm), cửa chính đã mở, hoặc còn dưới 60 giây; chế độ Nhiễm không có.
- **Vệt mùi:** khỉ đi để lại mùi 25 giây, chỉ quái thấy (đốm xanh); lội nước hoặc trốn tủ là mất mùi. Bot quái biết lần theo mùi.
- **Thời tiết trong nhà:** phòng dột có vũng nước trơn (khó dừng, khó đổi hướng; quái ít trượt hơn), phòng khói thỉnh thoảng phun khói che tầm nhìn; sự kiện mới "Khói tràn".
- **Tự xếp bản đồ:** màn 7 x 5 ô chọn loại phòng, kiểm tra chơi được hay chưa, ra mã TDM1-… để chép / dán / gửi bạn; lưu tối đa 8 map trên máy chủ; chủ phòng riêng dán mã để cả phòng chơi map đó.

Chế độ và người chơi:
- **Khỉ phản bội** (tuỳ chọn phòng riêng và chơi thử): một khỉ bí mật theo phe quái, giữ Dùng 2,5 giây để khoá lối thoát 15 giây hoặc phá tường mỏng (40 giây một lần). Quái biết ai là kẻ phản bội.
- **2 quái** khi phòng có từ 10 người thật; phòng tối đa 12 người.
- **Xem lại ván từ góc nhìn quái:** nút "Xem lại góc quái" ở màn kết quả; có dừng / chạy, x1 / x2 / x4, thanh thời gian. Máy chủ giữ bản ghi 30 phút.
- **Chống kẹt:** kẹt trong tường hoặc đứng im ở chỗ không có lối đi quá 3 giây thì tự được đưa ra chỗ trống.
- **Mạng yếu:** độ trễ hiển thị tự tăng giảm theo độ giật của mạng, dự đoán xa hơn; hiện nhãn "Mạng yếu · … ms" khi ping cao.
- **Bản chơi thử kín:** admin bật trong trang web /admin (thẻ "Chơi thử kín · FPS"), tạo mã mời; tài khoản mới phải nhập mã. Trò chơi gửi FPS, ping, máy, chất lượng đồ hoạ 1 phút một lần; trang admin có bảng FPS theo từng loại máy. Lỗi văng vẫn tự gửi như bản 15.

Đồ hoạ cho máy yếu:
- Mê cung dùng ánh sáng nướng sẵn vào màu đỉnh (đèn trần, đèn hỏng chập chờn, tối dần ở góc và chân tường) thay cho đèn thật, nên không tốn thêm đèn hay bóng đổ.
- Thùng, vũng nước, giọt dột, khói, vệt mùi dùng chung vật liệu (MaterialPropertyBlock) và được dựng sẵn một lần; số giọt dột giảm theo mức đồ hoạ.
- Đã kiểm tra: 50 ván bot liên tiếp chạy ổn định, mô phỏng chậm nhất 0,2 ms mỗi bước (khung 60 Hz có 16,7 ms), bộ nhớ không tăng.

Công cụ mới: Tools/chay_50_van (chạy 50 ván bot kiểm tra độ ổn định, cần .NET 8: `dotnet run -c Release`).

Chưa kiểm được nếu không có Unity hay điện thoại: hình thật của Mê cung và ánh sáng nướng, cảm giác chạm, FPS thật trên máy yếu, build APK/iOS thật.

## Bản 25 (kiểm tra lại toàn bộ, không thêm tính năng)

Đã sửa:
- Ký hiệu không có trong font chữ (▲ ✓ ★ ☀ ☁ ✚) hiện thành ô vuông: dùng font DejaVu cho ký hiệu; emoji (🔊 👻 ⚠ ⚡ ♪ ⋯) trong phòng chờ, danh sách người chơi, biển trạm điện được thay bằng chữ; tên người chơi lọc hết emoji.
- Chữ còn nói "phím" trên điện thoại: hướng dẫn nhặt xác, nhãn điệu bộ trong cửa hàng, thông báo điệu bộ.
- Bản tiếng Anh thiếu 12 dòng thông báo trong ván (cầm xác, băng bó, thả khỉ…), sót câu cũ về "dứt tay".
- Cài đặt iOS: khai chạy toàn màn hình (iPad chỉ màn ngang mà không khai thì App Store từ chối), ẩn thanh trạng thái; số bản 0.25 / mã 25. Các mục cài đặt chỉ có ở Unity 6 được đặt an toàn để Unity khác bản không báo lỗi cả thư mục Editor.

Đã chạy: quét code bị chú thích che (0), lõi luật (ALL OK), thử 33 nút chạm (33/33), kiểm tra 18 nút đi tới lệnh, bố cục nút 16:9–21:9 (0 chồng), máy chủ: admin, khách, quên mật khẩu, xoá tài khoản, chống spam, nhiệm vụ, quà ngày, mã quà, giới thiệu bạn, cửa hàng, gói khởi đầu (giữ chỗ), web admin, bảo trì, chọn vai, phòng riêng, xếp hạng (0 lỗi trong nhật ký máy chủ).
Chưa kiểm được nếu không có Unity hay điện thoại: hình hiển thị thật, cảm giác chạm, FPS thật, build APK/iOS thật.

## Bản 24 (bỏ dứt tay, nhặt xác, sửa nút chạm, tối ưu điện thoại, màn Nạp chuối mới)
- Bỏ hẳn dứt tay: không còn nút Nhổ tay / XÉ, phím G, đổi cầm 1 tay / 2 tay; khỉ không bao giờ mất tay. Băng gạc giờ hồi một nửa thể lực. Thoát khỏi tay quái thì hụt hơi và choáng 3,5 giây.
- Khỉ bị giết để lại xác nguyên vẹn (và 1–2 cánh tay văng ra nếu không bật Giảm máu me). Quái bấm Tóm để nhặt xác / cánh tay, Thả để đặt xuống, Tấn công để ném. Máy chủ giữ vị trí, vật lý (rơi, nảy, trượt, nằm yên), tối đa 14 vật trên map. Bóp nát trên tay thì quái cầm luôn xác. Chơi online gửi trong gói "bd"; xác quái đang cầm sau tường không gửi cho khỉ (không lộ vị trí). PROTO lên 16.
- Nút chạm: Tấn công, Chạy, Quái ở đây trước không làm gì (lệnh bấm nằm sau dấu //), đã sửa. Kéo ngón đang giữ nút lớn thì vẫn xoay máy quay. Nút hiện theo tình huống: Tóm đổi chữ thành Nhặt xác / Nhặt tay, Thả thành Đặt xuống, Tấn công thành Ném; bị tóm thì ẩn Nhảy / Đấm / Lướt; trốn tủ thì ẩn nút đi lại; Mở tủ chỉ hiện cạnh tủ.
- Lỗi gốc giao diện điện thoại: từ bản 19 lệnh cho khung giao diện "vừa màn" nằm sau dấu // nên máy 20:9 bị co theo bề ngang, chữ và bảng tràn trên dưới. Đã sửa, cùng thanh dưới HUD, hàng nút sảnh, chữ màn giới thiệu vai.
- Nhãn 18+: nhãn nhỏ góc trên trước luôn hiện (đè lên nhãn của menu và nhãn trong ván), giờ chỉ hiện ở màn không có nhãn riêng; sảnh Chơi online có nhãn 18+ to bên nút MENU.
- Tối ưu điện thoại: hậu kỳ (chỉnh màu, viền tối, loá sáng) chỉ chạy ở mức Cao trở lên và là thành phần riêng tắt hẳn khi không dùng; loá sáng ở 1/4 độ phân giải; ảnh vân mô hình nén trên máy, ảnh giao diện bỏ bản sao trong RAM; gộp tĩnh vật của map; máu / thịt vụn / vệt máu theo mức hình (35% / 60% / 85%); HUD và lớp nút có Canvas riêng; sắp đèn không tạo rác; gói Android nén ASTC. Mức hình Tự chọn: khung hình dưới 80% mục tiêu 6 giây thì tự hạ một mức.
- Cài đặt: "Hiện FPS và thời gian khung hình" (F3 trên PC): FPS, ms trung bình, ms chậm nhất mỗi nửa giây, mức hình đang dùng.
- Nạp chuối dựng lại theo bộ hình UI_Nap_Chuoi (StreamingAssets/ui/nap, đã xoá dấu lấp lánh, nén): khung chính, 5 thẻ (xám / cam / vàng), thanh đếm chuối, nút X, nút Xong. Vẫn chưa thu tiền: bấm giá chỉ báo "Sắp có". Thanh đếm chuối (bấm "+" mở Nạp) ở menu, sảnh, cửa hàng; hình chuối ở màn kết thúc. Sảnh hiện ví tiêu được.

## Bản 23 (giao diện trong ván gọn hơn, bụng quái chạm sàn)
- Nút chạm nhỏ hơn khoảng 30%: cần gạt 230 sát góc trái dưới, Chạy ngay cạnh cần gạt, Nhặt/Sửa dưới Chạy; "Quái ở đây" lên hàng nút nhỏ góc phải trên (cùng Tạm dừng, Góc nhìn, Vẫy, Trò chuyện, Nói); cụm Tấn công, Nhảy, Tóm, Lao/Lướt, Gầm, Kỹ năng, Đèn/Nhổ tay, Thả xếp sát góc phải dưới.
- Bản đồ nhỏ thu 22%, bảng người chơi thu gọn ngay dưới, tin tức tối đa 2 dòng không đè bảng; ô thời gian thu nhỏ và thanh nhiệm vụ nằm sát dưới; thanh vai/sức/chuối mỏng hơn; dòng gợi ý nhỏ và tự co chữ.
- Cài đặt > Điều khiển: thanh "Cỡ nút và chữ trong ván" 70–130% (máy chủ lưu); màn "Chỉnh vị trí, cỡ nút" vẽ đúng theo cỡ này.
- Đã đo bằng hình khung ở 1920x1080, 2340x1080, 2400x1080, 2520x1080 (trừ tai thỏ), cả vai quái và khỉ, ở cỡ 70%, 100%, 130%: không mục nào đè nhau (hình trong game-khi-du-tay/ban23).
- Núm thanh trượt: một hàm Knob dùng chung cho Cài đặt và màn chỉnh nút, núm tròn đúng tỉ lệ.
- Nhãn tuổi: dùng ảnh 18+ trong gói menu của bạn; trong ván trên điện thoại là một mục dời được, đổi cỡ được (thấp nhất 80%), không tắt được.
- Quái: đứng yên thì bụng nằm sát sàn, đi thì hai tay chống đẩy người lên theo từng bước, chạy nhanh nâng cao nhất (chỉ là hình, vị trí và va chạm do máy chủ giữ như cũ). Khỉ con giữ dáng cũ.
- Màn giới thiệu vai: tiêu đề và băng rôn nhỏ lại, hiệu ứng phóng 1,25 thay vì 1,6, không tràn mép phải.
- Sửa lỗi bản 22: máy chủ chưa biết "gaunt" nên mặc Ma Đói bị trả về Mõm Quỷ.

## Bản 22 (quái mới "Ma Đói")
- Mặt quái mới "Ma Đói" (Hungry Ghost), dựng từ model Mõm Quỷ: tay dài hơn (cẳng tay +20%, ngón tay dài gần gấp rưỡi), thân gầy và bụng hóp, đầu chúi về trước, răng dài hơn, lông bết có mảng lở và vết máu, ngực nhạt có vệt sườn, da tay và mặt xám tái, mắt xanh bệnh. Màu lông không để đen tuyệt đối nên phòng tối vẫn thấy rõ dáng.
- Giữ nguyên khung xương 25 xương và số tam giác như Mõm Quỷ (khoảng 40 nghìn) nên tóm, leo, gầm, chém dùng chung. Đã nạp thử bằng trình đọc glb và khung xương của game (dotnet): đọc được, tạo khung, tạo dáng 120 khung không lỗi.
- Cửa hàng: cấp 7, 900 chuối, có hình biểu tượng riêng; chỉ khác ngoại hình. Bot cũng có thể mang mặt này.
- Tệp: StreamingAssets/models/monster-gaunt.glb, ui/shop/skin_gaunt.png. Công cụ dựng lại: Tools/ma_doi/make.py (Python + numpy, đọc monster-maw.glb, ghi monster-gaunt.glb).

## Bản 21 (sửa theo lần thử bản 20)
- Quái đang cầm khỉ vẫn leo tường: cầm 1 tay leo bằng 80% tốc độ, cầm 2 tay 60%. Đang ra đòn kết liễu thì không leo; đang leo mà cầm khỉ thì không gầm.
- Quái hết đen thui: lông của Mõm Quỷ và quái đen trong model gần như màu đen tuyệt đối (khoảng 1,5%), nên dưới đèn vẫn đen. Lông Tufts/Fur/Leather của hai mặt quái này được nâng lên nâu sẫm, viền sáng không còn phụ thuộc màu lông. Các mặt quái khác giữ nguyên.
- Lao / lướt mượt hơn: 25% cuối cú lao giảm tốc dần (trước giữ nguyên rồi khựng lại); góc nhìn nở ra rồi thu lại êm thay vì bật +9° ngay lập tức; chơi trực tuyến, nhân vật của mình trễ 75 ms (trước 50 ms, bằng nhịp gói nên hay đứng rồi nhảy) và tự đi tiếp theo vận tốc khi gói sau chưa tới. Mô phỏng chạy cố định 60 nhịp/giây và hình vẽ nội suy giữa hai nhịp, nên 30, 60 hay 120 khung hình đều đi cùng một đường.

## Bản 20 (sửa theo lần thử bản 19)
- Trong ván trên điện thoại: giao diện về cỡ bản 18 (khung 1920x1080), chữ và bảng 1,15 lần. Xếp lại nút: Chạy cạnh phải cần gạt, Nhặt/Sửa dưới Chạy, Ping trên Chạy, Đánh hơi lên cao hơn; thanh nhiệm vụ hẹp lại; chữ báo giữa màn và chữ nhiệm vụ tự nhỏ lại khi dài; hướng dẫn nằm dưới thanh nhiệm vụ; thông báo hiện giữa trên. Đã đo bằng hình khung (không chạy Unity) ở 1920x1080, 2340x1080, 2400x1080, 2520x1080 (có trừ tai thỏ): không nút nào đè nhau.
- Cài đặt: núm thanh trượt tròn đúng tỉ lệ, nằm giữa thanh.
- Lao trên không: khỉ con lướt và quái vồ đều dùng được khi đang nhảy, mỗi lần nhảy một lần, vẫn rơi tự nhiên. Sửa luôn lỗi bản 18: tiếng vồ, vệt vồ và tàng hình của Quỷ Rỗng khi vồ bị tắt mất.
- Biển "CẦU DAO", "LỐI RA": vẽ bằng chữ giao diện trong thế giới (như chữ menu) thay cho TextMesh, hết lỗi sai dấu.
- Máy quay: dừng cách tường xa hơn khi đi sát góc, quái đứng gần hơn một chút (5,6 → 5,0).
- Nhân vật có viền sáng nhẹ (quái lông sẫm không còn thành bóng đen).

## Bản 19 (giao diện dễ đọc, sáng hơn, lóa mắt mới, đủ âm thanh)
- Điện thoại: cả giao diện to hơn khoảng 1,2 lần (khung 1600x900), chữ nhỏ nhất 17, bảng hiện lên chỉ phóng thêm 1,05 lần; màn nào quá rộng thì tự thu lại cho vừa (không tràn), màn nhỏ phóng tối đa 1,35 lần. HUD trong ván 1,2 lần.
- Đăng nhập: nút Máy chủ nằm góc phải trên, trạng thái kết nối hiện trong khung (không còn dải đè góc), có "Chơi thử offline" ngay dưới; Tên đăng nhập và Tên hiển thị chung một hàng.
- Menu chính và sảnh: cột nút gọn lại, dải ô dưới sảnh neo góc phải dưới.
- Cách chơi: nền tối đặc sau mỗi mục, chữ 22, tiêu đề 27.
- Map: góc xa đèn sáng hơn (nền 0,56 → 0,74), đèn quanh máy quay 0,32 (kho 0,45, mất điện 1,1).
- Biển "CẦU DAO" / "LỐI RA": hết lỗi vẽ sai chữ (font động đổi bảng ký tự thì vẽ lại).
- Hướng dẫn: có nút chạm thì chữ nói về nút chạm; dự án đặt nền tảng Android/iOS thì cửa sổ Game trong Unity cũng hiện kiểu điện thoại.
- Lóa mắt: chớp trắng mềm hình tròn + tia sáng ngang, mờ dần 1,3 giây, không còn khối trắng phẳng.
- Âm thanh mới (tự tạo bằng code, không dùng tệp ngoài): lướt, tiếp đất, đặt bẫy, dính bẫy, đánh hơi, tàng hình, bị lóa, nhặt chìa, cứu được bạn, mất điện, có điện lại, sương dày, quái cuồng nộ, đếm ngược 3-2-1, bắt đầu, báo lỗi, gạt công tắc, đổi tay. Âm thanh của bạn giữ nguyên.

## Bản 18 (sửa theo lần thử bản 17 trên điện thoại)
- Map Kho tối tạm tắt (máy chủ: Room.KHO_ON = false; bỏ khỏi luật phòng riêng và chơi thử offline) vì hình bị đen, sọc đỏ trên điện thoại.
- Map Tầng 0 trở lại giấy dán tường gốc như bản cũ.
- Nút Kỹ năng trên điện thoại có hình theo kỹ năng (Đánh hơi, Tàng hình, Đặt bẫy) và vòng hồi chiêu.
- Đang cầm khỉ: nút "Cầm 1 tay / Cầm 2 tay" (điện thoại) hoặc chuột phải (PC) đổi cách cầm. 2 tay đi chậm hơn và đòn đánh thành xé đôi (vùng ít máu: đập sàn).
- Quái: vồ sát đất hơn, đang vồ không nhảy được, nên không còn trông như lướt trên không.
- Màn Đăng nhập và Cài đặt theo ảnh mẫu (bộ hình login + settings). Các mục cài đặt khác (FPS, toàn màn hình, giảm máu me, ngôn ngữ, giấy phép, điều khoản, tài khoản, báo lỗi) nằm ở phần Khác cuối bảng.
- Menu chính theo bộ hình main_menu (logo 2 dòng, CHƠI ONLINE, CHƠI THỬ OFFLINE, 3 ô, nhãn 18+, + Nạp).
- Bỏ ô nhập máy chủ; nút Máy chủ ở màn đăng nhập chỉ báo trạng thái (chấm xanh / đỏ). Địa chỉ ở Resources/server_address.txt.
- Android + iOS đặt sẵn, xem HUONG_DAN_BUILD_DIEN_THOAI.md.
