// Mọi con số chỉnh cảm giác chơi đặt ở đây. Bản Unity: khỉ con và quái đều nhanh hơn bản web vòng 10,
// quái vẫn luôn nhanh hơn khỉ con (khỉ chạy tối đa khoảng 11,4 m/s, quái người chơi chạy 13,2 m/s).
namespace TDM.Core
{
    public class MoveT { public float walk, sprint, accel, turnAccel, brake, airAccel, airCap, jump, coyote, buffer, push; }
    public class HuntT { public float walk, run, climb, climbRun; }
    public class DashT { public float v, t, cd, safe; }
    public class SlingT { public int ammo, max; public float cd, stun, imm, respawn; }
    public class BoostT { public float cub, mon, t; }
    public class HoldT { public float sh, side, reach, lift, outA; }
    public class ThrowT { public float v, up, max, stun; }

    public class Diff
    {
        public string name; public float walk, run, climb, react, lungeP, atk, vision, hear, mash, aim, flee, think;
    }

    public static class Tuning
    {
        // vòng 10 -> Unity: walk 5.6->6.6, sprint 8.6->10.2, nhảy 8.8->9.2
        // bản 33: Thắng muốn khỉ con và quái chạy nhanh như nhau và nhanh hơn chút: chạy của cả hai 13,6 (khỉ 10,2, quái 13,2 trước đây)
        public static readonly MoveT Move = new MoveT { walk = 6.6f, sprint = 13.6f, accel = 21, turnAccel = 34, brake = 14, airAccel = 10.5f, airCap = 15, jump = 9.2f, coyote = 0.14f, buffer = 0.16f, push = 1.3f };
        // quái do người chơi điều khiển: vòng 10 walk 7.4 run 11.2 climb 4.8 climbRun 6.0
        public static readonly HuntT Hunt = new HuntT { walk = 8.6f, run = 13.6f, climb = 5.6f, climbRun = 7.0f };
        public static readonly DashT Dash = new DashT { v = 17, t = 0.26f, cd = 5, safe = 0.35f };
        public static readonly SlingT Sling = new SlingT { ammo = 3, cd = 1.1f, stun = 1.8f, imm = 9, respawn = 60, max = 3 };
        public static readonly BoostT ClimbBoost = new BoostT { cub = 9.4f, mon = 10.2f, t = 0.34f };
        public static readonly HoldT Hold = new HoldT { sh = 2.24f, side = 0.42f, reach = 1.45f, lift = 0.42f, outA = 0.5f };
        public static readonly ThrowT Throw = new ThrowT { v = 24, up = 2.2f, max = 2.2f, stun = 1.3f };
        // gầm (R): khỉ trong tầm hoảng sợ chạy chậm, không lướt được và bị lộ vị trí cho quái; quái phải đứng gầm (đi chậm) 1,2 giây
        public const float RoarR = 14, RoarRWall = 7, RoarFear = 2.5f, RoarSlow = 0.65f, RoarSpot = 4, RoarSelf = 1.2f;
        public const float SpeedK = 1.12f;          // hệ số chung cho cú phốc bậc, nhảy qua đầu quái, đà nhảy của quái
        public const float CrawlSide = 0.85f;       // bản 35: bò ngang trên tường = 85% tốc độ leo
        public const float CubClimb = 4.1f, CubClimbRun = 5.5f; // leo tường khỉ con (vòng 10: 3.5 / 4.7)
        public const float MonJump = 9.4f;          // nhảy của quái (vòng 10: 9.0)
        public const float Lunge = 17.5f;           // lao vồ của quái (vòng 10: 15)
        public const float LeapCub = 22.5f, LeapMon = 24.5f; // phóng theo hướng nhìn khỏi tường (vòng 10: 21 / 23)
        public const float WallBounceH = 14;        // đạp tường bật sang tường bên (vòng 10: 13)
        public const int BinN = 3; public const float BinR = 1.7f;
        // cầu dao (Sống sót): số cái, giây giữ E, số giây cửa mở sớm hơn mỗi cái
        public const int Breakers = 3; public const float BreakerHold = 3, BreakerGain = 15; // bản 13: 25 làm cửa mở quá sớm, khỉ thắng gần như mọi ván
        // cứu bạn: số cú đấm vào quái đang cầm khỉ (trong RescueWin giây) để quái buông ra
        public const int RescueHits = 3; public const float RescueWin = 3.5f;
        public const float BellEvery = 30, BellShow = 5;
        public const float IdleWarn = 15, IdleEnd = 25;
        public const float Gravity = 22;

        // ---- bản 11: vật phẩm. Đèn pin: quái trong 9 m phía trước, thấy được, bị loá 1,2 giây (không tóm, không chém, đi chậm nửa)
        public const float LightR = 9, LightCone = 0.55f, LightBlind = 1.2f, LightImm = 6, BlindSlow = 0.5f;
        public const float SmokeR = 4.5f, SmokeT = 8;            // bom khói: đám khói che mắt quái 8 giây
        public const int ItemEach = 3; public const float ItemRespawn = 45; // mỗi loại 3 cái rải ngẫu nhiên mỗi ván, nhặt rồi 45 giây sau mọc lại
        // tủ trốn: số tủ, trốn tối đa 15 giây (ngột ngạt quá phải ra), tủ vừa mở / vừa ra thì 6 giây sau mới vào lại được
        public const float StamK = 3.5f; // bản 34: Thắng muốn sức nhiều gấp 3,5: chạy / leo / lướt tốn sức chia 3,5 (thanh vẫn 0..100, hồi đầy nhanh như bản 33)
        public const int Lockers = 8, LockerHp = 3; public const float LockerFix = 45; // bản 34: 3 đòn thì tủ vỡ, 45 giây sau tủ được dựng lại
        public const float HideMax = 15, HideCd = 6, LockerReach = 1.5f, OpenReach = 2.0f;
        public const float PingCd = 4, PingShow = 6;              // ping "Quái ở đây": hồi 4 giây, hiện 6 giây trên bản đồ của đồng đội
        // cửa thoát mở nhanh hơn khi còn ít khỉ: Sống sót cửa mở sớm hơn tới (1 + DoorLost) lần; Chạy trốn còn 3 khỉ chỉ cần 3 trạm, còn 1-2 khỉ chỉ cần 2 trạm
        public const float DoorLost = 0.5f; // bản 13: bot thử cho thấy 1.0 làm khỉ thắng quá dễ ở Sống sót
        public const float AfkWarn = 30, AfkKick = 45;
        // bản 14: mở dần tính năng cho người mới theo cấp (vài ván đầu chỉ chạy, trốn tủ, bật cầu dao)
        public const int UnlockItems = 3, UnlockRescue = 4, UnlockSwing = 5;
        // ---- bản 14: thể lực cho chạy, leo, lướt; đu xà; tiếng động; căng thẳng cuối ván; cửa sập
        public const float DashCost = 25, ClimbDrain = 7, ClimbRunDrain = 14, TiredSlow = 0.8f, TiredUntil = 30, SwingDrain = 5;
        public const float SwingR = 1.85f, SwingL = 1.4f, SwingReach = 0.8f, SwingMax = 12, SwingPump = 5.5f; // khỉ thả xà không nhanh hơn 12 m/s (quái 13,2)
        public const float NoiseRun = 22, NoiseLand = 16, NoiseDash = 18, NoiseWalk = 6, NoiseDoor = 26, NoiseEvery = 1.1f;
        public const float TenseAt = 60, TenseSpeed = 0.06f;     // còn 60 giây: đèn chập chờn, quái nhanh dần thêm tới 6%
        public const float DoorBreak = 3, DoorShut = 25, DoorFix = 30, DoorReach = 2.2f; // quái phá cửa 3 giây; cửa tự mở sau 25 giây; cửa vỡ 30 giây sau mới lắp lại            // bản 12: đứng yên 30 giây bị nhắc, 45 giây thì máy chơi thay

        // ---- bản 12: mỗi thân quái một kỹ năng riêng
        public const float MawLunge = 1.18f, MawLungeT = 0.46f;   // Mõm Quỷ: cú vồ xa hơn
        public const float HollowInvis = 1.6f, HollowLungeCd = 6.5f; // Quỷ Rỗng: tàng hình 1,6 giây sau cú vồ (khỉ ở xa 5 m không thấy), vồ hồi lâu hơn
        public const float BlackRoarCd = 9;                       // Thợ Mỏ đen: gầm hồi nhanh hơn (12 -> 9 giây)
        public const float UmberClimb = 1.15f;                    // Thợ Mỏ nâu: leo tường nhanh hơn 15%
        public const float SulfurStun = 0.65f;                    // Thợ Mỏ lưu huỳnh: bị ná cao su bắn choáng ngắn hơn 35%
        public const float IvoryReach = 0.3f;                     // Thợ Mỏ bạc: tầm tóm xa thêm 0,3 m

        // độ khó áp lên phe đối thủ của người chơi (walk/run/climb là tốc độ quái bot)
        public static readonly Diff De = new Diff { name = "Dễ", walk = 7.8f, run = 13.6f, climb = 4.5f, react = 0.45f, lungeP = 0.25f, atk = 1.5f, vision = 22, hear = 7, mash = 5, aim = 0.13f, flee = 10, think = 0.35f };
        public static readonly Diff Vua = new Diff { name = "Vừa", walk = 8.4f, run = 13.6f, climb = 5.1f, react = 0.25f, lungeP = 0.5f, atk = 1.15f, vision = 30, hear = 9, mash = 7, aim = 0.07f, flee = 14, think = 0.25f };
        public static readonly Diff Kho = new Diff { name = "Khó", walk = 9.0f, run = 13.6f, climb = 5.6f, react = 0.1f, lungeP = 0.8f, atk = 0.85f, vision = 38, hear = 11, mash = 9, aim = 0.035f, flee = 18, think = 0.18f };
        public static Diff DiffOf(string id) => id == "de" ? De : id == "kho" ? Kho : Vua;
    }
}
