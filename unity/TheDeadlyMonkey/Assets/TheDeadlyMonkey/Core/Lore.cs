// Bản 27: sổ tay khám phá. 12 trang giấy rải trong map, ghép dần câu chuyện vì sao có Tầng 0 và Quái Khỉ.
// Máy chủ lưu trang đã nhặt theo tài khoản; chơi thử offline chỉ giữ trong lúc mở game.
namespace TDM.Core
{
    public static class Lore
    {
        public const int Count = 12;
        static readonly string[] TVI =
        {
            "Nhật ký người bảo vệ", "Bản ghi phòng thí nghiệm 0", "Thư gửi mẹ", "Biên bản kiểm kê kho", "Tờ rơi tuyển tình nguyện viên", "Ghi chú trên tường",
            "Nhật ký người bảo vệ (tiếp)", "Báo cáo sự cố số 7", "Bản vẽ ống cống", "Lời thú tội", "Trang xé vội", "Trang cuối",
        };
        static readonly string[] TEN =
        {
            "Night guard's diary", "Lab record 0", "Letter to mum", "Storage inventory", "Volunteer flyer", "Note on the wall",
            "Night guard's diary (cont.)", "Incident report no. 7", "Sewer blueprint", "Confession", "Torn page", "Last page",
        };
        static readonly string[] BVI =
        {
            "Đêm thứ ba trực ở toà nhà vàng. Đèn trần kêu rè rè cả đêm, hành lang dài hơn hôm qua. Tôi đếm được 40 bước tới cửa thoát, giờ là 57.",
            "Thí nghiệm \"Bầy đàn\": nhốt một nhóm khỉ con trong mê cung có giấy dán tường vàng, quan sát cách chúng hợp tác để tìm lối ra. Ghi chú: chúng học rất nhanh.",
            "Mẹ ơi, con được nhận làm ở viện nghiên cứu rồi. Lương cao lắm. Chỉ có điều con không được nói với ai con làm gì, và tầng dưới cùng không có cửa sổ.",
            "Kho thùng: 240 thùng gỗ, 18 bình chữa cháy, 1 lồng sắt cỡ lớn (đã hỏng song, không rõ nguyên nhân). Thiếu 3 thẻ thang máy.",
            "CẦN TÌNH NGUYỆN VIÊN cho nghiên cứu về sức bền và trí nhớ. Có chuối miễn phí. Không cần kinh nghiệm. Không hỏi nhiều.",
            "Ai đọc được dòng này: đừng bật hết cầu dao một lúc. Nó nghe thấy tiếng cầu dao. Bật xong một cái thì trốn ngay.",
            "Con khỉ lớn nhất không chịu ăn nữa. Nó ngồi nhìn camera cả ngày. Hôm nay tôi thấy nó tự mở được chốt lồng rồi tự đóng lại, như thể đang tập.",
            "Sự cố số 7: mất điện toàn toà nhà 4 phút. Khi có điện lại, lồng lớn trống trơn. Các khỉ con vẫn ở trong mê cung. Chúng tôi đã quyết định không mở cửa.",
            "Đường ống cống chạy dưới mọi tầng và đổ ra con kênh phía sau. Nắp cống nặng, phải cạy mới mở. Một con khỉ con lọt vừa, người lớn thì không.",
            "Tôi là người tắt camera đêm đó. Tôi tưởng chỉ để nó ra ngoài vài phút cho đỡ tội. Tôi không biết nó lớn đến vậy. Tôi không biết nó sẽ quay lại.",
            "...nó không đuổi để ăn. Nó đuổi vì đó là trò chơi duy nhất chúng tôi từng dạy nó. Ai chạy ra được thì thắng. Ai bị bắt thì...",
            "Nếu bạn đọc được trang cuối, nghĩa là bạn đã đi đủ xa. Toà nhà không có tầng trên. Cửa thoát là thật. Đừng quay lại tìm những trang còn lại một mình.",
        };
        static readonly string[] BEN =
        {
            "Third night guarding the yellow building. The ceiling lights buzz all night and the hallway is longer than yesterday. It was 40 steps to the exit. Now it is 57.",
            "Experiment \"Troop\": a group of cubs is locked in a maze with yellow wallpaper to watch how they work together to find a way out. Note: they learn very fast.",
            "Mum, I got the job at the research institute. The pay is great. I just can't tell anyone what I do, and the bottom floor has no windows.",
            "Storage: 240 wooden crates, 18 fire extinguishers, 1 large iron cage (bars broken, cause unknown). 3 elevator cards missing.",
            "VOLUNTEERS WANTED for a study on stamina and memory. Free bananas. No experience needed. No questions asked.",
            "Whoever reads this: don't flip all the breakers at once. It hears the breakers. Flip one, then hide straight away.",
            "The biggest monkey won't eat anymore. It sits watching the camera all day. Today I saw it open the cage latch and close it again, as if it was practising.",
            "Incident no. 7: the whole building lost power for 4 minutes. When it came back, the big cage was empty. The cubs were still in the maze. We decided not to open the doors.",
            "The sewer pipes run under every floor and drain into the canal out back. The hatches are heavy and must be pried open. A cub fits through; a grown-up does not.",
            "I'm the one who switched the cameras off that night. I thought I'd let it out for a few minutes, out of guilt. I didn't know it was that big. I didn't know it would come back.",
            "...it doesn't chase to eat. It chases because that's the only game we ever taught it. Whoever gets out wins. Whoever gets caught...",
            "If you are reading the last page, you made it far enough. The building has no upper floors. The exit is real. Don't come back alone for the other pages.",
        };
        public static string Title(int i, bool en) => i >= 0 && i < Count ? (en ? TEN[i] : TVI[i]) : "";
        public static string Body(int i, bool en) => i >= 0 && i < Count ? (en ? BEN[i] : BVI[i]) : "";
    }
}
