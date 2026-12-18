// Ngôn ngữ: tiếng Việt (gốc) hoặc tiếng Anh.
// Mọi chữ trong game được viết bằng tiếng Việt. Khi chọn tiếng Anh, chữ hiện trên màn hình
// được dịch lúc hiển thị: từ điển cho câu cố định, mẫu (regex) cho câu có tên hoặc số.
// Một MutationObserver dịch chữ mới mỗi khi giao diện đổi chữ, nên mã game không phải sửa từng chỗ.

const MON = 'Deadly Monkey';
const D = {
  // menu, sảnh
  'Đang tải…': 'Loading…',
  'Đu bằng hai tay, trốn khỏi Quái Khỉ, tìm cửa thoát.': 'Swing on your hands, escape the Deadly Monkey, find the exit.',
  '▶ Chơi': '▶ Play', 'Tủ đồ': 'Wardrobe', 'Cách chơi': 'How to Play', 'Cài đặt': 'Settings', 'Thoát': 'Quit',
  'Chơi một mình với máy, không cần mạng.': 'Play alone against bots, no internet needed.',
  'Chơi một mình với máy, không cần mạng. Bấm M để bật hoặc tắt nhạc. Bỏ model của bạn vào thư mục models để thay hình.': 'Play alone against bots, no internet needed. Press M to turn music on or off. Put your own models in the models folder to change the look.',
  'bản 9': 'version 9', 'bản 10': 'version 10',
  'Bản 10 · có gì mới': 'Version 10 · what’s new', 'Chuột phải': 'Right click', 'Chuột trái': 'Left click',
  'Đang cầm khỉ: đổi cầm 1 tay / 2 tay': 'Holding a cub: switch one hand / two hands',
  'Cầm 1 tay: bóp nát, đập xuống sàn hoặc ném vào tường, tùy hướng nhìn': 'One hand: crush, slam into the floor or throw into a wall, by where you look',
  'Cầm 2 tay: xé đôi khỉ con': 'Two hands: tear the cub in half',
  'Nhổ tay khỉ con rồi cầm tay đó làm vũ khí': 'Rip off a cub’s arm and use it as a weapon',
  'ĐANG CẦM KHỈ': 'HOLDING A CUB', '1 tay': 'one hand', '2 tay': 'two hands',
  'Bóp nát': 'Crush', 'ngẩng lên': 'look up', 'Ném vào tường': 'Throw at a wall', 'nhìn thẳng': 'look straight',
  'Đập xuống sàn': 'Slam to the floor', 'nhìn xuống': 'look down', 'Xé đôi': 'Tear in half', 'cầm 2 tay': 'two hands', 'cầm 1 tay': 'one hand',
  'giết': 'kill', 'nhổ tay': 'rip arm', 'Phòng': 'Room',
  'SẢNH CHỜ': 'LOBBY', 'Người chơi': 'Players', 'Vai của bạn': 'Your role', 'Ngẫu nhiên': 'Random',
  'Khỉ': 'Monkey', 'Quái Khỉ': MON, 'Độ khó máy': 'Bot difficulty', 'Dễ': 'Easy', 'Vừa': 'Normal', 'Khó': 'Hard',
  'Số người': 'Players', 'Map': 'Map', 'Tầng 0': 'Level 0',
  'Map Backrooms của bạn, nhân đôi: khoảng 97 × 148 m, 2 cổng': 'Your Backrooms map, doubled: about 97 × 148 m, 2 gates',
  'Map của bạn': 'Your map', 'Chưa thấy models/map.glb': 'models/map.glb not found', 'Đã thấy models/map.glb': 'Found models/map.glb',
  'Rời sảnh': 'Leave lobby', 'Vào ván ngay': 'Start now', 'đang chọn…': 'choosing…', 'Bạn': 'You',
  'Sống sót': 'Survival', 'Lây nhiễm': 'Infection', 'Chạy trốn': 'Escape',
  'Trốn Quái Khỉ cho tới khi cửa thoát mở, rồi chạy ra cửa. Bị bắt là bị loại.': 'Hide from the Deadly Monkey until the exit opens, then run out. Get caught and you are out.',
  'Khỉ bị bắt hoá thành quái và đi săn cùng. Còn một con sống đến hết giờ là thắng.': 'Caught monkeys turn into monsters and join the hunt. Monkeys win if one survives until time runs out.',
  'Cùng nhau sửa 4 trạm điện để mở 2 cổng, rồi chạy ra ngoài.': 'Work together to fix 4 power stations, open the 2 gates, then run out.',
  'Hành lang vàng': 'Yellow halls', 'Bãi xưởng bỏ hoang': 'Abandoned yard',
  // tủ đồ
  'Tủ đồ · tất cả miễn phí': 'Wardrobe · everything is free', 'Vũ khí quái': 'Monster weapons',
  'Trang phục': 'Outfit', 'Mũ thợ mỏ': 'Miner helmet', 'Khăn quàng sao': 'Star scarf', 'Xong': 'Done',
  'Đang đội · bấm để tháo': 'Wearing · click to take off', 'Không đội · bấm để đội': 'Off · click to wear',
  'Đang quàng · bấm để tháo': 'Wearing · click to take off', 'Không quàng · bấm để quàng': 'Off · click to wear',
  'Đang dùng': 'Equipped', 'Miễn phí · bấm để dùng': 'Free · click to equip',
  'Nâu ca cao': 'Cocoa brown', 'Đen than': 'Charcoal', 'Vàng mật ong': 'Honey gold', 'Trắng ngà': 'Ivory', 'Xanh đầm': 'Lagoon green',
  'Mõm Quỷ': 'Demon Maw', 'Quỷ Rỗng': 'Hollow', 'Thợ Mỏ đen': 'Black Miner', 'Thợ Mỏ nâu': 'Umber Miner', 'Thợ Mỏ lưu huỳnh': 'Sulfur Miner', 'Thợ Mỏ bạc': 'Silver Miner',
  'Cưa đĩa': 'Buzz saw', 'Dao phay': 'Cleaver', 'Găng ba móng': 'Claw gauntlet', 'Tay không': 'Bare hands',
  // hướng dẫn
  'Ba chế độ (cả sảnh bỏ phiếu trước mỗi ván)': 'Three modes (the lobby votes before each round)',
  'Làm khỉ': 'Playing a monkey', 'Làm Quái Khỉ': 'Playing the Deadly Monkey', 'Tiếng chuông': 'The bell', 'Khác': 'Other', 'Quay lại': 'Back',
  // cài đặt
  'Âm lượng': 'Volume', 'Nhạc nền (M)': 'Music (M)', 'Độ nhạy chuột': 'Mouse sensitivity', 'Đảo chuột lên xuống': 'Invert mouse Y',
  'Góc nhìn thứ nhất (V)': 'First-person view (V)', 'Chất lượng hình': 'Graphics quality', 'Thấp': 'Low', 'Cao': 'High',
  'Toàn màn hình (F11)': 'Fullscreen (F11)', 'Ngôn ngữ': 'Language',
  // tạm dừng, kết thúc
  'TẠM DỪNG': 'PAUSED', 'Chơi tiếp': 'Resume', 'Về menu': 'Main menu', 'KẾT THÚC': 'GAME OVER', 'Chơi lại': 'Play again',
  'THẮNG RỒI!': 'YOU WIN!', 'THUA RỒI': 'YOU LOSE', 'Tên': 'Name', 'Vai': 'Role', 'Kết quả': 'Result', 'Thời gian sống': 'Time alive',
  'Còn sống': 'Survived',   'Đã thoát': 'Escaped', 'Bị nhiễm': 'Infected', 'Bị bắt': 'Caught', 'Khỉ nhiễm': 'Infected monkey',
  'Chạy thoát ra ngoài: +15 🍌': 'Escaped: +15 🍌', 'Sống sót đến cuối: +10 🍌': 'Survived to the end: +10 🍌',
  'SỐNG LÂU NHẤT! +3 🍌': 'LONGEST SURVIVOR! +3 🍌', 'Phe bạn thắng: +5 🍌': 'Your team won: +5 🍌',
  'Quái đứng yên quá lâu nên ngủ gật': 'The monster stood still too long and fell asleep',
  'Tất cả khỉ đã bị bắt': 'Every monkey was caught', 'Hết giờ mà chưa con khỉ nào thoát được': 'Time ran out and no monkey escaped',
  // HUD
  'tay': 'hands', 'Sức': 'Stamina', 'Quái': 'Monster', 'đạn': 'ammo', 'lao': 'lunge', 'gầm': 'roar', 'lướt né': 'dash',
  'Z vỏ chuối': 'Z peel', 'vỏ chuối': 'peel', 'NGƯỜI CHƠI': 'PLAYERS', 'chuối': 'bananas', 'Bấm chuột vào màn hình để điều khiển': 'Click the screen to take control',
  'đã thoát': 'escaped', 'bị bắt': 'caught', 'nhiễm': 'infected', 'quái': 'monster', 'bị tóm!': 'grabbed!',
  'sống': 'alive', 'một tay': 'one hand', 'hết tay': 'no hands',
  'Bạn đã bị bắt. Đang xem người khác chơi.': 'You were caught. Watching the others.',
  'Bạn đã thoát! Đang xem người khác chơi.': 'You escaped! Watching the others.',
  'Cổng đã mở! Chặn khỉ ở lối ra.': 'The gates are open! Guard the exits.',
  'Cổng đã mở! Chạy ra lối ra có đèn xanh.': 'The gates are open! Run to the exit with the green light.',
  'Cửa thoát đã mở! Chạy theo mũi tên xanh.': 'The exit is open! Follow the green arrow.',
  'Giữ E để nhặt súng cao su': 'Hold E to pick up the slingshot',
  'Hết tay nên không leo được': 'No hands left, you can’t climb',
  'Xoay màn hình về hướng muốn bay rồi Space: bay thật xa, trúng tường khác sẽ tự bám': 'Turn the camera where you want to go, then Space: you fly far and grab the next wall',
  'Chuột trái để xé xác!': 'Left click to tear it apart!', 'Chuột trái để chém!': 'Left click to slash!',
  'Chuột trái để cắn lây nhiễm! · G: nhổ tay': 'Left click to bite and infect! · G: rip an arm off',
  'Chuột trái: xé đôi · Chuột phải: về cầm 1 tay · G: nhổ tay': 'Left click: tear in half · Right click: back to one hand · G: rip an arm off',
  'Chuột trái: bóp nát (đang ngẩng lên) · Chuột phải: cầm 2 tay · G: nhổ tay': 'Left click: crush (looking up) · Right click: two hands · G: rip an arm off',
  'Chuột trái: đập xuống sàn (đang nhìn xuống) · Chuột phải: cầm 2 tay · G: nhổ tay': 'Left click: smash into the floor (looking down) · Right click: two hands · G: rip an arm off',
  'Chuột trái: ném vào tường (nhìn thẳng) · Chuột phải: cầm 2 tay · G: nhổ tay': 'Left click: throw into a wall (looking ahead) · Right click: two hands · G: rip an arm off',
  'Đang cầm tay khỉ làm vũ khí · G: vứt xuống': 'Holding a monkey arm as a weapon · G: drop it',
  'Đợi được thả…': 'Waiting to be released…',
  'Đang bám tường. Xoay màn hình về hướng muốn bay rồi Space để phóng tới tường khác': 'On the wall. Turn the camera where you want to go, then Space to fly to another wall',
  'Đi thẳng vào tường để trèo lên như khỉ': 'Walk into a wall to climb it like a monkey',
  'Góc nhìn thứ nhất (V để đổi)': 'First-person view (V to switch)', 'Góc nhìn thứ ba (V để đổi)': 'Third-person view (V to switch)',
  'Nhạc: bật (M để tắt)': 'Music: on (M to turn off)', 'Nhạc: tắt (M để bật)': 'Music: off (M to turn on)',
  'Quái Khỉ đã di chuyển trở lại': 'The Deadly Monkey is moving again',
  'BẠN LÀ QUÁI KHỈ': 'YOU ARE THE DEADLY MONKEY', 'BẠN LÀ KHỈ': 'YOU ARE A MONKEY',
  'Bắt hết khỉ trước khi chúng chạy ra. Mũi tên chỉ chỗ cửa thoát sẽ mở, hãy canh nó.': 'Catch every monkey before they get out. The arrow shows where the exit will open, so guard it.',
  'Bắt khỉ để biến chúng thành quái đi săn cùng bạn.': 'Catch monkeys to turn them into monsters that hunt with you.',
  'Canh 4 trạm điện. Đừng để khỉ sửa xong và chạy ra cổng.': 'Guard the 4 power stations. Don’t let the monkeys fix them and run out the gates.',
  'Trốn đi. Khi còn 75 giây, cửa thoát mở, chạy ra theo mũi tên xanh.': 'Hide. With 75 seconds left the exit opens; follow the green arrow out.',
  'Đừng để bị bắt, khỉ bị bắt sẽ hoá quái.': 'Don’t get caught: caught monkeys turn into monsters.',
  'Cùng bạn bè sửa 4 trạm điện (giữ E) để mở cổng.': 'Fix the 4 power stations with your friends (hold E) to open the gates.',
  'KHỈ ĐANG TRỐN… ĐI SĂN THÔI!': 'THE MONKEYS ARE HIDING… GO HUNT!', 'TRỐN ĐI, QUÁI KHỈ SẮP ĐƯỢC THẢ': 'HIDE! THE DEADLY MONKEY IS COMING',
  'QUÁI KHỈ ĐÃ ĐƯỢC THẢ!': 'THE DEADLY MONKEY IS LOOSE!',
  'CHUÔNG! THẤY KHỈ XUYÊN TƯỜNG': 'BELL! YOU SEE MONKEYS THROUGH WALLS', 'CHUÔNG! QUÁI ĐANG THẤY BẠN': 'BELL! THE MONSTER CAN SEE YOU',
  'BẠN ĐÃ BỊ CHÉM NÁT': 'YOU WERE SHREDDED', 'BẠN BỊ BÓP NÁT': 'YOU WERE CRUSHED', 'BẠN BỊ ĐẬP NÁT XUỐNG SÀN': 'YOU WERE SMASHED INTO THE FLOOR', 'BẠN BỊ NÉM NÁT VÀO TƯỜNG': 'YOU WERE THROWN INTO A WALL', 'KHỈ NÀY HẾT TAY ĐỂ NHỔ RỒI': 'NO ARMS LEFT TO RIP OFF', 'BỊ NHỔ MẤT TAY TRÁI': 'YOUR LEFT ARM WAS RIPPED OFF', 'BỊ NHỔ MẤT CẢ HAI TAY': 'BOTH ARMS RIPPED OFF',
 'BỊ TÓM RỒI, KHÔNG THOÁT ĐƯỢC NỮA!': 'GRABBED! THERE’S NO ESCAPE!',
  'BỊ TÓM RỒI, KHÔNG THOÁT ĐƯỢC NỮA…': 'GRABBED! THERE’S NO ESCAPE…',
  'THOÁT! MẤT TAY TRÁI': 'FREE! LOST YOUR LEFT HAND', 'THOÁT! HẾT TAY RỒI': 'FREE! NO HANDS LEFT',
  'BẠN BỊ NHIỄM! GIỜ ĐI BẮT KHỈ': 'YOU’RE INFECTED! NOW HUNT THE MONKEYS', 'BẠN ĐÃ BỊ XÉ XÁC': 'YOU WERE TORN APART',
  'QUÁI ĐANG CẦM KHỈ, BẮN KHÔNG ĂN THUA': 'THE MONSTER IS HOLDING A MONKEY, SHOTS DO NOTHING', 'QUÁI CÒN ĐANG LỲ ĐÒN': 'THE MONSTER IS STILL STUN-PROOF',
  'SÚNG HẾT ĐẠN, GÃY RỒI': 'OUT OF AMMO, THE SLINGSHOT BROKE', 'BẠN ĐÃ THOÁT!': 'YOU ESCAPED!',
  'CỔNG ĐÃ MỞ! CHẠY RA NGOÀI!': 'THE GATES ARE OPEN! RUN!', 'CỬA THOÁT ĐÃ MỞ! CHẠY RA CỬA!': 'THE EXIT IS OPEN! RUN FOR IT!',
  'Hai cổng đã mở.': 'Both gates are open.', 'Cửa thoát đã mở. Theo mũi tên xanh để chạy ra.': 'The exit is open. Follow the green arrow out.',
  'Đang dựng map của bạn và đường đi cho bot…': 'Building your map and bot paths…', 'Đang dựng hành lang…': 'Building the halls…',
  'Không dựng được map của bạn, đang dùng map tạm.': 'Couldn’t build your map, using the built-in one.',
  'LỐI RA': 'EXIT', '⚡ TRẠM ĐIỆN': '⚡ POWER STATION',
  'khỉ': 'monkey', 'map': 'map',
  // online
  "🌐 Chơi online": "🌐 Play online",
  "Chơi online": "Play online",
  "Đăng nhập": "Log in",
  "Tạo tài khoản": "Create account",
  "Tên đăng nhập": "Username",
  "Mật khẩu": "Password",
  "Tên đăng nhập (3-16 ký tự: chữ thường không dấu, số, dấu _)": "Username (3-16 characters: lowercase letters, numbers, _)",
  "Tên hiển thị trong game": "Display name in game",
  "Mật khẩu (ít nhất 8 ký tự)": "Password (at least 8 characters)",
  "Nhập lại mật khẩu": "Repeat password",
  "Ngày sinh": "Date of birth",
  "Ngày sinh chỉ dùng để xác nhận tuổi một lần và không ai khác thấy. Dưới 13 tuổi không tạo được tài khoản. Từ 13 đến 17 tuổi: không dùng voice, trong phòng chỉ dùng câu chat nhanh, nhắn chữ tự do với bạn bè.": "Your date of birth is only used once to check your age, and no one else sees it. Under 13 can’t create an account. Ages 13 to 17: no voice chat, quick-chat phrases only in rooms, free text with friends.",
  "Địa chỉ máy chủ": "Server address",
  "Lưu": "Save",
  "Chơi": "Play",
  "Bạn bè": "Friends",
  "Hồ sơ": "Profile",
  "Vào nhanh": "Quick play",
  "Tạo phòng riêng": "Create private room",
  "Vào phòng": "Join room",
  "Mỗi phòng tối đa 10 người, thiếu thì máy tự thêm khỉ bot. Máy chủ chạy luật chơi và tính chuối, nên chuối kiếm được ở đây được cộng vào tài khoản của bạn.": "Up to 10 people per room; bots fill the empty spots. The server runs the game and counts bananas, so bananas you earn here go to your account.",
  "Kết bạn": "Add friend",
  "Gửi": "Send",
  "Đóng": "Close",
  "Đổi ảnh đại diện": "Change avatar",
  "Xoá ảnh": "Remove picture",
  "Tên hiển thị": "Display name",
  "Lưu tên": "Save name",
  "Đổi mật khẩu": "Change password",
  "Đổi": "Change",
  "Người bạn đã chặn": "People you blocked",
  "Đăng xuất": "Log out",
  "Bắt đầu": "Start",
  "Mời bạn": "Invite",
  "Rời phòng": "Leave room",
  "Về phòng chờ": "Back to room",
  "Người chơi trong phòng": "Players in this room",
  "Ván online vẫn đang chạy trong lúc bạn mở menu này.": "The online round keeps running while this menu is open.",
  "Đồng ý": "Accept",
  "Nhắn tin": "Message",
  "Nhắn tin •": "Message •",
  "Mời": "Invite",
  "Bỏ chặn": "Unblock",
  "Tắt tiếng": "Mute",
  "Bật tiếng": "Unmute",
  "Tắt tiếng (chat và voice)": "Mute (chat and voice)",
  "Bật tiếng (chat và voice)": "Unmute (chat and voice)",
  "Chặn người này": "Block this player",
  "Báo cáo": "Report",
  "Xoá bạn": "Remove friend",
  "Gửi báo cáo": "Send report",
  "Huỷ": "Cancel",
  "Tin nhắn xúc phạm hoặc quấy rối": "Abusive or harassing messages",
  "Nói xúc phạm qua voice": "Abusive voice chat",
  "Tên không phù hợp": "Inappropriate name",
  "Ảnh đại diện không phù hợp": "Inappropriate avatar",
  "Gian lận": "Cheating",
  "Lý do khác": "Other reason",
  "Máy chủ lưu kèm vài tin nhắn gần đây giữa hai bạn để người quản lý xem lại.": "The server keeps a few recent messages between you two so a moderator can review them.",
  "Chưa có bạn bè. Nhập tên đăng nhập của bạn ấy ở trên để gửi lời mời.": "No friends yet. Type their username above to send a request.",
  "Bạn chưa chặn ai.": "You haven’t blocked anyone.",
  "Chỉ có bạn và bot.": "Only you and bots.",
  "Chưa có bạn bè online": "No friends online",
  "muốn kết bạn với bạn": "wants to be your friend",
  "đã gửi lời mời": "request sent",
  "đang trong phòng": "in a room",
  "đang online": "online",
  "offline": "offline",
  "Ván đang chơi": "Round in progress",
  "Bấm Bắt đầu khi đủ người": "Press Start when everyone is here",
  "Đợi chủ phòng bắt đầu": "Waiting for the host to start",
  "🎙 Bạn đang nói": "🎙 You are talking",
  "Chơi offline nên chuối không được cộng vào tài khoản.": "Offline round, so bananas are not added to your account.",
  "Chạy đi!": "Run!",
  "Quái ở đây!": "Monster here!",
  "Theo tôi!": "Follow me!",
  "Cứu với!": "Help!",
  "Cảm ơn!": "Thanks!",
  "Hay lắm!": "Nice!",
  "Sửa trạm này đi!": "Fix this station!",
  "Cửa mở rồi!": "Exit is open!",
  "Xin lỗi!": "Sorry!",
  "T: chat · giữ B: nói": "T: chat · hold B: talk",
  "giữ B: nói": "hold B: talk",
  "Đã gửi lời mời kết bạn.": "Friend request sent.",
  "Đã kết bạn.": "You are now friends.",
  "Đã đổi ảnh đại diện.": "Avatar changed.",
  "Đã xoá ảnh đại diện.": "Avatar removed.",
  "Đã đổi tên.": "Name changed.",
  "Đã đổi mật khẩu. Các máy khác đã bị đăng xuất.": "Password changed. Other devices were logged out.",
  "Đã gửi báo cáo. Cảm ơn bạn.": "Report sent. Thank you.",
  "Đã gửi lời mời.": "Invite sent.",
  "Sai tên đăng nhập hoặc mật khẩu.": "Wrong username or password.",
  "Chưa kết nối được máy chủ.": "Not connected to the server.",
  "Mất kết nối tới máy chủ.": "Lost connection to the server.",
  "Hai lần nhập mật khẩu không khớp.": "The two passwords don’t match.",
  "Hãy nhập ngày sinh.": "Please enter your date of birth.",
  "Bạn cần từ 13 tuổi trở lên để tạo tài khoản chơi online. Bạn vẫn chơi offline với máy được.": "You need to be 13 or older to create an online account. You can still play offline against bots.",
  "Tên đăng nhập này đã có người dùng.": "This username is taken.",
  "Mật khẩu cần ít nhất 8 ký tự.": "Password needs at least 8 characters.",
  "Tài khoản dưới 18 tuổi không dùng được voice.": "Accounts under 18 can’t use voice chat.",
  "Không mở được micro. Hãy cho phép game dùng micro rồi thử lại.": "Couldn’t open the microphone. Allow the game to use it and try again.",
  "Mất kết nối tới máy chủ, đang thử lại…": "Lost connection to the server, retrying…",
  "Tài khoản vừa đăng nhập ở nơi khác.": "This account just logged in somewhere else.",
  "Không có phòng với mã này.": "No room with this code.",
  "Không tìm thấy người chơi này.": "Player not found.",
  "Chỉ nhắn được cho bạn bè.": "You can only message friends.",
  "Tài khoản dưới 18 tuổi chỉ dùng được câu chat nhanh trong phòng.": "Accounts under 18 can only use quick-chat phrases in rooms.",
  "Bạn nhắn nhanh quá.": "You’re sending messages too fast.",
};
const nm = s => s === 'Bạn' ? 'You' : s === 'Quái Khỉ' ? 'The ' + MON : s;
const nmO = s => s === 'Bạn' ? 'you' : s === 'Quái Khỉ' ? 'the ' + MON : s;
const n1 = (n, a, b) => +n === 1 ? a : b;
const R = [
  [/^Đã kết nối (.+)$/, (m, a) => 'Connected to ' + a],
  [/^Đang kết nối (.+)…$/, (m, a) => 'Connecting to ' + a + '…'],
  [/^Phòng riêng · (\d+)\/(\d+) người(.*)$/, (m, a, b, c) => 'Private room · ' + a + '/' + b + ' players' + (c ? ' · round in progress, wait for the next one' : '')],
  [/^Phòng công khai · (\d+)\/(\d+) người(.*)$/, (m, a, b, c) => 'Public room · ' + a + '/' + b + ' players' + (c ? ' · round in progress, wait for the next one' : '')],
  [/^Bắt đầu sau (\d+) giây$/, (m, a) => 'Starting in ' + a + ' s'],
  [/^Chọn: (.+)$/, (m, a) => 'Vote: ' + T(a)],
  [/^(.+) · (\d+) phiếu$/, (m, a, b) => T(a) + ' · ' + b + n1(b, ' vote', ' votes')],
  [/^(.+) muốn kết bạn với bạn\.$/, (m, a) => a + ' wants to be your friend.'],
  [/^(.+) mời bạn vào phòng (\w+)\.$/, (m, a, b) => a + ' invited you to room ' + b + '.'],
  [/^(.+) đã vào phòng\.$/, (m, a) => a + ' joined the room.'],
  [/^(.+) đã rời phòng\.$/, (m, a) => a + ' left the room.'],
  [/^Báo cáo (.+)$/, (m, a) => 'Report ' + a],
  [/^Đã mời (.+)\.$/, (m, a) => 'Invited ' + a + '.'],
  [/^🔊 (.+)$/, (m, a) => '🔊 ' + a],
  [/^(.+) được chọn làm Quái Khỉ\. (.*)$/, (m, a, b) => nm(a) + ' was picked as the ' + MON + '. ' + T(b)],
  [/^CHẾ ĐỘ (.+)$/, (m, a) => 'MODE: ' + T(a)],
  [/^Người chơi (\d+)\/(\d+)$/, (m, a, b) => 'Players ' + a + '/' + b],
  [/^(.+) (\d+(?:\.\d+)?) phút\.$/, (m, a, b) => T(a) + ' ' + b + ' min.'],
  [/^(\d+) phiếu$/, (m, a) => a + n1(a, ' vote', ' votes')],
  [/^(\S+) (Sống sót|Lây nhiễm|Chạy trốn)$/, (m, a, b) => a + ' ' + T(b)],
  [/^(Sống sót|Lây nhiễm|Chạy trốn): (.+)$/, (m, a, b) => T(a) + ': ' + T(b)],
  [/^(.+) · (.+)$/, (m, a, b) => T(a) + ' · ' + T(b)],
  [/^HÃY DI CHUYỂN, KHÔNG VÁN SẼ KẾT THÚC! (\d+)$/, (m, a) => 'MOVE, OR THE ROUND ENDS! ' + a],
  [/^Quái Khỉ đứng yên quá lâu… (\d+)$/, (m, a) => 'The ' + MON + ' has stood still too long… ' + a],
  [/^Quái Khỉ ra sau (\d+)$/, (m, a) => MON + ' in ' + a],
  [/^Canh trạm điện, bắt khỉ trước khi cổng mở\. Đã sửa (\d+)\/4\.$/, (m, a) => 'Guard the stations, catch monkeys before the gates open. Fixed ' + a + '/4.'],
  [/^Sửa trạm điện: (\d+)\/4 xong\. Còn (\d+) khỉ\.$/, (m, a, b) => 'Power stations: ' + a + '/4 fixed. ' + b + n1(b, ' monkey', ' monkeys') + ' left.'],
  [/^Bắt khỉ để lây nhiễm\. Còn (\d+) khỉ\.$/, (m, a) => 'Catch monkeys to infect them. ' + a + n1(a, ' monkey', ' monkeys') + ' left.'],
  [/^Đừng để bị bắt\. (\d+) khỉ, (\d+) quái\.$/, (m, a, b) => 'Don’t get caught. ' + a + n1(a, ' monkey, ', ' monkeys, ') + b + n1(b, ' monster.', ' monsters.')],
  [/^Cửa thoát đã mở! Chặn khỉ ở cửa\. Còn (\d+) khỉ\.$/, (m, a) => 'The exit is open! Guard it. ' + a + n1(a, ' monkey', ' monkeys') + ' left.'],
  [/^Bắt khỉ trước khi cửa thoát mở\. Còn (\d+) khỉ\.$/, (m, a) => 'Catch the monkeys before the exit opens. ' + a + n1(a, ' monkey', ' monkeys') + ' left.'],
  [/^Trốn đi\. Cửa thoát mở sau (.+)\. Còn (\d+) khỉ\.$/, (m, a, b) => 'Hide. The exit opens in ' + a + '. ' + b + n1(b, ' monkey', ' monkeys') + ' left.'],
  [/^Đang sửa… (\d+)%$/, (m, a) => 'Fixing… ' + a + '%'],
  [/^Giữ E để sửa trạm điện (\d+)%$/, (m, a) => 'Hold E to fix the station ' + a + '%'],
  [/^Đang mang (\d+) chuối: .*$/, (m, a) => 'Carrying ' + a + ' bananas: take them to a drop bin (green light beam) to keep them. Die and you lose them all'],
  [/^Đang xem: (.+)\. Bấm chuột để đổi người\.$/, (m, a) => 'Watching: ' + nm(a) + '. Click to switch player.'],
  [/^Cửa thoát (\d+) m$/, (m, a) => 'Exit ' + a + ' m'],
  [/^Cửa ra (\d+) m$/, (m, a) => 'Exit ' + a + ' m'],
  [/^Sống được: (.+)$/, (m, a) => 'Time alive: ' + a],
  [/^Giãy thoát khỏi Quái Khỉ: (\d+) lần, \+(\d+) 🍌$/, (m, a, b) => 'Broke free from the ' + MON + ': ' + a + n1(a, ' time', ' times') + ', +' + b + ' 🍌'],
  [/^Bắn trúng Quái Khỉ: (\d+) lần, \+(\d+) 🍌$/, (m, a, b) => 'Hit the ' + MON + ': ' + a + n1(a, ' time', ' times') + ', +' + b + ' 🍌'],
  [/^Thời gian sửa trạm: (\d+) giây$/, (m, a) => 'Time spent fixing: ' + a + ' s'],
  [/^Bắt được khỉ: (\d+) con, \+(\d+) 🍌$/, (m, a, b) => 'Monkeys caught: ' + a + ', +' + b + ' 🍌'],
  [/^Chuối giữ được trong ván: (\d+) 🍌$/, (m, a) => 'Bananas kept this round: ' + a + ' 🍌'],
  [/^Tổng chuối nhận: (\d+) 🍌$/, (m, a) => 'Total bananas earned: ' + a + ' 🍌'],
  [/^Bắt (\d+) con$/, (m, a) => 'Caught ' + a],
  [/^(\d+) khỉ đã thoát ra ngoài$/, (m, a) => a + n1(a, ' monkey', ' monkeys') + ' escaped'],
  [/^Hết giờ, (\d+) khỉ đã thoát$/, (m, a) => 'Time’s up, ' + a + n1(a, ' monkey', ' monkeys') + ' escaped'],
  [/^Hết giờ, còn (\d+) khỉ sống sót(?:, (\d+) khỉ đã thoát)?$/, (m, a, b) => 'Time’s up, ' + a + n1(a, ' monkey', ' monkeys') + ' survived' + (b ? ', ' + b + ' escaped' : '')],
  [/^Đã nạp model của bạn: (.+)\.$/, (m, a) => 'Loaded your models: ' + a.split(', ').map(T).join(', ') + '.'],
  [/^Thiếu (\d+) 🍌$/, (m, a) => 'Need ' + a + ' more 🍌'],
  [/^(.+) chém nát (.+)!$/, (m, a, b) => nm(a) + ' shredded ' + nmO(b) + '!'],
  [/^(.+) giẫm vỏ chuối(?: của (.+))?, trượt ngã!$/, (m, a, b) => nm(a) + ' stepped on ' + (b ? (b === 'Bạn' ? 'your' : b + '’s') : 'a') + ' banana peel and slipped!'],
  [/^(.+) lộn qua đầu (.+), trêu tức quái!$/, (m, a, b) => nm(a) + ' flipped over ' + (b === 'Bạn' ? 'your' : nmO(b) + '’s') + ' head. Nice taunt!'],
  [/^(.+) nhảy lên đầu (.+) rồi bật đi!$/, (m, a, b) => nm(a) + ' bounced off ' + (b === 'Bạn' ? 'your' : nmO(b) + '’s') + ' head!'],
  [/^(.+) tóm được (.+)!$/, (m, a, b) => nm(a) + ' grabbed ' + nmO(b) + '!'],
  [/^(.+) thoát được! Mất tay trái!$/, (m, a) => nm(a) + ' broke free! Lost the left hand!'],
  [/^(.+) thoát được! Mất cả hai tay!$/, (m, a) => nm(a) + ' broke free! Lost both hands!'],
  [/^Mất (\d+) chuối đang mang vì chưa kịp cất vào thùng\.$/, (m, a) => 'Lost ' + a + ' carried bananas that weren’t banked yet.'],
  [/^(.+) cắn (.+), (.+) bị nhiễm và thành quái!$/, (m, a, b) => nm(a) + ' bit ' + nmO(b) + ', who turned into a monster!'],
  [/^(.+) đã xé xác (.+)!$/, (m, a, b) => nm(a) + ' tore ' + nmO(b) + ' apart!'],
  [/^(.+) bóp nát (.+) trong tay!$/, (m, a, b) => nm(a) + ' crushed ' + nmO(b) + ' in one hand!'],
  [/^(.+) đập (.+) xuống sàn nát bấy!$/, (m, a, b) => nm(a) + ' smashed ' + nmO(b) + ' into the floor!'],
  [/^(.+) ném (.+) nát bét vào tường!$/, (m, a, b) => nm(a) + ' threw ' + nmO(b) + ' into a wall!'],
  [/^(.+) nhổ phăng tay (trái|phải) của (.+)!$/, (m, a, s2, b) => nm(a) + ' ripped off ' + (b === 'Bạn' ? 'your' : nmO(b) + '’s') + (s2 === 'trái' ? ' left' : ' right') + ' arm!'],
  [/^(.+) gầm lên, khỉ trên cao rơi xuống!$/, (m, a) => nm(a) + ' roared and the climbing monkeys fell!'],
  [/^(.+) bắn trúng (.+), quái khựng lại!$/, (m, a, b) => nm(a) + ' hit ' + nmO(b) + ', the monster is stunned!'],
  [/^Sửa xong một trạm điện\. Còn (\d+) trạm\.$/, (m, a) => 'A power station is fixed. ' + a + ' to go.'],
  [/^(.+) đã chạy thoát ra ngoài!$/, (m, a) => nm(a) + ' escaped!'],
  [/^NHẶT SÚNG CAO SU \((\d+) VIÊN\)$/, (m, a) => 'PICKED UP A SLINGSHOT (' + a + ' SHOTS)'],
  [/^ĐÃ CẤT (\d+) CHUỐI VÀO THÙNG$/, (m, a) => 'BANKED ' + a + ' BANANAS'],
];

export let LANG = 'vi';
const cache = new Map();
// dịch một câu (giữ khoảng trắng hai đầu); câu không có trong từ điển thì giữ nguyên
export function T(s) {
  if (LANG !== 'en' || !s) return s;
  const hit = cache.get(s); if (hit !== undefined) return hit;
  const m = /^(\s*)([\s\S]*?)(\s*)$/.exec(s), core = m[2];
  let out = D[core];
  if (out === undefined) for (const [re, f] of R) { const r = re.exec(core); if (r) { out = f(...r); break; } }
  if (out === undefined && core.endsWith('.')) { const c = core.slice(0, -1), t = T(c); if (t !== c) out = t + '.'; }
  if (out === undefined) { const k = Object.keys(D).find(k => k.toUpperCase() === core); if (k) out = D[k].toUpperCase(); }
  out = out === undefined ? s : m[1] + out + m[3];
  if (cache.size > 4000) cache.clear();
  cache.set(s, out); return out;
}

// đoạn hướng dẫn có phím bấm xen giữa câu: thay cả khối HTML, theo thứ tự các dòng trong #help
const HELP_EN = [
  '<b>Survival:</b> hide from the Deadly Monkey. With 75 seconds left an exit opens somewhere random. The Deadly Monkey knows where it will be; monkeys see a green arrow once it is open. Run out the exit or survive to the end to win.',
  '<b>Infection:</b> caught monkeys turn into monsters and join the hunt. If one monkey lives until time runs out, the monkeys win.',
  '<b>Escape:</b> stand next to a power station and hold <kbd>E</kbd> to fix it. Fix all 4 and the 2 gates open, then run out.',
  'Monkeys have no legs and walk on their hands. <kbd>W A S D</kbd> pushes you along in strides; keep a steady rhythm to build speed. Hold <kbd>Shift</kbd> to sprint (uses stamina). The Deadly Monkey is faster than you, so climb and cut corners to shake it off.',
  'Push into a wall to climb it, and you vault over the top edge. Once you grab a wall you stay on it: <kbd>W</kbd> climbs, <kbd>S</kbd> slides down, <kbd>A</kbd>/<kbd>D</kbd> crawl sideways. Look at the wall and press <kbd>Space</kbd> to scramble up a big stretch (tap it again and again to climb fast). Turn the camera away and press <kbd>Space</kbd> to rocket far that way (look up to fly higher, down to fly lower); hit another wall and you grab it, then press again to jump between walls.',
  'Run straight into a crate or low ledge (up to about 1.7 m) and you hop right on top, no climbing needed. On stair-stacked crates you hop two steps at once.',
  '<kbd>Space</kbd> jumps far. If you touch a wall in the air, press <kbd>Space</kbd> again to kick off it. Run at the Deadly Monkey up close and jump to flip right over its head (it can’t grab you mid-flip); land on its head and you bounce off.',
  'Bananas you pick up are only carried, not yours yet. Take them to a <b>banana bin</b> (a crate with a green light beam, 3 on the map) to bank them. Get caught and you lose everything you carry. Escaping through the exit counts what you carry too.',
  '<b>Once the Deadly Monkey grabs you, it’s over: you can’t struggle free.</b> A teammate’s slingshot can’t save you either, so stay out of its reach.',
  'Slingshot: only 3 on the whole map, 3 shots each, and a new one appears 60 seconds after one is picked up. Stand next to it and hold <kbd>E</kbd> to pick it up, <kbd>right click</kbd> or <kbd>F</kbd> to shoot (one shot per second). A hit stuns the Deadly Monkey for 1.8 seconds, then it is stun-proof for 9 seconds; shots do nothing while it holds a monkey. <kbd>G</kbd> drops the slingshot.',
  '<kbd>C</kbd> <b>dash</b>: a quick burst in the direction you are moving; during that instant the monster can’t grab you (5 second cooldown). Use it when the monster is about to pounce.',
  '<kbd>Z</kbd> <b>drop a banana peel</b> behind you: if the Deadly Monkey steps on it, it slips and lies stunned for almost 2 seconds. Carry up to 2 peels; you get 1 back every 16 seconds.',
  '<kbd>Left click</kbd> or <kbd>X</kbd> punches the air. <kbd>Q</kbd> waves. Everything in the Wardrobe is free.',
  '<kbd>W A S D</kbd> to walk, <kbd>Shift</kbd> to run, faster than monkeys. Walk into a wall to climb it like a monkey, but you can’t climb while holding a monkey. On a wall: look at it and press <kbd>Space</kbd> to scramble up; turn the camera away and press <kbd>Space</kbd> to rocket to another wall and grab it. Crates and low ledges (up to about 2 m) you hop straight onto.',
  '<kbd>Right click</kbd> or <kbd>F</kbd> grabs the monkey in front of you. A grabbed monkey can’t get away. While holding it, <kbd>right click</kbd> again switches between a one-hand and a two-hand hold. <kbd>Left click</kbd> kills: with one hand, <b>look up to crush it</b> in your fist, <b>look down to slam it into the floor</b>, <b>look straight to throw it into a wall</b> and splatter it; with two hands you <b>tear the cub in half</b>. A panel on the right shows which kill is picked.',
  '<kbd>G</kbd> while holding a monkey: <b>rip one of its arms off</b> (press again for the other arm). The ripped arm stays in your hand and you slash with it. With your hand free, <kbd>G</kbd> drops the arm on the ground.',
  '<kbd>Left click</kbd> or <kbd>X</kbd> slashes the air with the weapon in your hand. Slash a monkey and its body bursts into bloody pieces.',
  '<kbd>C</kbd> lunges forward (5 second cooldown). <kbd>R</kbd> roars, making nearby monkeys up high fall down.',
  'The Deadly Monkey is released 7 seconds into the round. In Survival, a red arrow shows where the exit will be so you can guard it. Stand still for more than 25 seconds and you fall asleep, and the monkeys win.',
  'Every 30 seconds a bell rings for about 5 seconds. While it rings, the Deadly Monkey sees a white outline of every monkey through walls.',
  'Monkeys always see a faint red shadow of the Deadly Monkey through walls.',
  '<kbd>V</kbd> switches first and third person. <kbd>M</kbd> toggles music. <kbd>Esc</kbd> pauses. <kbd>F3</kbd> shows the frame rate. After you are out, click to switch which player you watch.',
];
const KEYS_EN = '<kbd>Shift</kbd> run · <kbd>Space</kbd> jump; on a wall: look at it to scramble up, look away to rocket off · <kbd>E</kbd> pick up, fix · <kbd>C</kbd> dash · <kbd>Z</kbd> banana peel · <kbd>Q</kbd> wave · <kbd>V</kbd> view · <kbd>Esc</kbd> pause';
// nút hình có chữ tiếng Việt in sẵn: tiếng Anh dùng bộ hình en_*
const BTN_EN = { mPlay: 'Play', mShop: 'Wardrobe', mHelp: 'Help', mSet: 'Settings', mQuit: 'Quit', shBack: 'Done', oBack: 'Done' };
const QUAL_EN = ['Low', 'Medium', 'High'];

const orig = new WeakMap();   // nút chữ -> { vi: chữ gốc, out: chữ đã ghi }
let blocks = null, obs = null, busy = false;
const skip = n => { const p = n.parentNode; return !p || p.nodeName === 'SCRIPT' || p.nodeName === 'STYLE' || (p.closest && p.closest('[data-noi18n]')); };
function doText(n) {
  if (skip(n)) return;
  let r = orig.get(n);
  if (!r || n.nodeValue !== r.out) { r = { vi: n.nodeValue, out: n.nodeValue }; orig.set(n, r); }
  const want = LANG === 'en' ? T(r.vi) : r.vi;
  if (n.nodeValue !== want) n.nodeValue = want;
  r.out = want;
}
function walk(root) {
  if (root.nodeType === 3) { doText(root); return; }
  if (root.nodeType !== 1 || root.nodeName === 'SCRIPT' || root.nodeName === 'STYLE') return;
  const it = document.createTreeWalker(root, NodeFilter.SHOW_TEXT);
  for (let n = it.nextNode(); n; n = it.nextNode()) doText(n);
}
function swapBlocks() {
  if (!blocks) {
    blocks = [];
    const li = [...document.querySelectorAll('#help li')];
    if (li.length === HELP_EN.length) li.forEach((e, i) => blocks.push([e, e.innerHTML, HELP_EN[i]]));
    const k = document.getElementById('hKeys'); if (k) blocks.push([k, k.innerHTML, KEYS_EN]);
  }
  for (const [e, vi, en] of blocks) e.innerHTML = LANG === 'en' ? en : vi;
}
function swapButtons() {
  const url = (n, s) => 'url(ui/btn/en_' + n + '_' + s + '.webp)';
  const set = (b, n) => {
    if (!b) return;
    if (!b.dataset.vn) { b.dataset.vn = b.style.getPropertyValue('--n'); b.dataset.vh = b.style.getPropertyValue('--h'); b.dataset.vp = b.style.getPropertyValue('--p'); }
    const en = LANG === 'en';
    b.style.setProperty('--n', en ? url(n, 'normal') : b.dataset.vn);
    b.style.setProperty('--h', en ? url(n, 'hover') : b.dataset.vh);
    b.style.setProperty('--p', en ? url(n, 'pressed') : b.dataset.vp);
  };
  for (const id in BTN_EN) set(document.getElementById(id), BTN_EN[id]);
  document.querySelectorAll('#oQual .opt.img').forEach(b => set(b, QUAL_EN[+b.dataset.v] || 'Low'));
  // ảnh tiêu đề có chữ in sẵn: đổi theo ngôn ngữ (data-en là bản tiếng Anh)
  document.querySelectorAll('img[data-en]').forEach(im => { if (!im.dataset.vi) im.dataset.vi = im.getAttribute('src'); const w = LANG === 'en' ? im.dataset.en : im.dataset.vi; if (im.getAttribute('src') !== w) im.setAttribute('src', w); });
  document.querySelectorAll('[aria-label]').forEach(b => { if (!b.dataset.val) b.dataset.val = b.getAttribute('aria-label'); b.setAttribute('aria-label', LANG === 'en' ? T(b.dataset.val) : b.dataset.val); });
}
export function setLang(l) {
  LANG = l === 'en' ? 'en' : 'vi'; cache.clear();
  document.documentElement.lang = LANG;
  busy = true;
  swapBlocks(); swapButtons(); walk(document.body);
  if (obs) obs.takeRecords();
  busy = false;
  if (!obs) {
    obs = new MutationObserver(list => {
      if (busy || LANG !== 'en') return;
      busy = true;
      for (const m of list) {
        if (m.type === 'characterData') doText(m.target);
        else for (const n of m.addedNodes) walk(n);
      }
      obs.takeRecords();
      busy = false;
    });
    obs.observe(document.body, { childList: true, subtree: true, characterData: true });
  }
}
