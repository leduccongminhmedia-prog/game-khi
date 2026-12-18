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
        public static readonly MoveT Move = new MoveT { walk = 6.6f, sprint = 10.2f, accel = 21, turnAccel = 34, brake = 14, airAccel = 10.5f, airCap = 15, jump = 9.2f, coyote = 0.14f, buffer = 0.16f, push = 1.3f };
        // quái do người chơi điều khiển: vòng 10 walk 7.4 run 11.2 climb 4.8 climbRun 6.0
        public static readonly HuntT Hunt = new HuntT { walk = 8.6f, run = 13.2f, climb = 5.6f, climbRun = 7.0f };
        public static readonly DashT Dash = new DashT { v = 17, t = 0.26f, cd = 5, safe = 0.35f };
        public static readonly SlingT Sling = new SlingT { ammo = 3, cd = 1.1f, stun = 1.8f, imm = 9, respawn = 60, max = 3 };
        public static readonly BoostT ClimbBoost = new BoostT { cub = 9.4f, mon = 10.2f, t = 0.34f };
        public static readonly HoldT Hold = new HoldT { sh = 1.95f, side = 0.37f, reach = 1.3f, lift = 0.42f, outA = 0.5f };
        public static readonly ThrowT Throw = new ThrowT { v = 24, up = 2.2f, max = 2.2f, stun = 1.3f };
        // gầm (R): khỉ trong tầm hoảng sợ chạy chậm, không lướt được và bị lộ vị trí cho quái; quái phải đứng gầm (đi chậm) 1,2 giây
        public const float RoarR = 14, RoarRWall = 7, RoarFear = 2.5f, RoarSlow = 0.65f, RoarSpot = 4, RoarSelf = 1.2f;
        public const float SpeedK = 1.12f;          // hệ số chung cho cú phốc bậc, nhảy qua đầu quái, đà nhảy của quái
        public const float CubClimb = 4.1f, CubClimbRun = 5.5f; // leo tường khỉ con (vòng 10: 3.5 / 4.7)
        public const float MonJump = 9.4f;          // nhảy của quái (vòng 10: 9.0)
        public const float Lunge = 17.5f;           // lao vồ của quái (vòng 10: 15)
        public const float LeapCub = 22.5f, LeapMon = 24.5f; // phóng theo hướng nhìn khỏi tường (vòng 10: 21 / 23)
        public const float WallBounceH = 14;        // đạp tường bật sang tường bên (vòng 10: 13)
        public const int BinN = 3; public const float BinR = 1.7f;
        // cầu dao (Sống sót): số cái, giây giữ E, số giây cửa mở sớm hơn mỗi cái
        public const int Breakers = 3; public const float BreakerHold = 3, BreakerGain = 25;
        // cứu bạn: số cú đấm vào quái đang cầm khỉ (trong RescueWin giây) để quái buông ra
        public const int RescueHits = 3; public const float RescueWin = 3.5f;
        public const float BellEvery = 30, BellShow = 5;
        public const float IdleWarn = 15, IdleEnd = 25;
        public const float Gravity = 22;

        // độ khó áp lên phe đối thủ của người chơi (walk/run/climb là tốc độ quái bot)
        public static readonly Diff De = new Diff { name = "Dễ", walk = 7.8f, run = 11.6f, climb = 4.5f, react = 0.45f, lungeP = 0.25f, atk = 1.5f, vision = 22, hear = 7, mash = 5, aim = 0.13f, flee = 10, think = 0.35f };
        public static readonly Diff Vua = new Diff { name = "Vừa", walk = 8.4f, run = 12.4f, climb = 5.1f, react = 0.25f, lungeP = 0.5f, atk = 1.15f, vision = 30, hear = 9, mash = 7, aim = 0.07f, flee = 14, think = 0.25f };
        public static readonly Diff Kho = new Diff { name = "Khó", walk = 9.0f, run = 13.2f, climb = 5.6f, react = 0.1f, lungeP = 0.8f, atk = 0.85f, vision = 38, hear = 11, mash = 9, aim = 0.035f, flee = 18, think = 0.18f };
        public static Diff DiffOf(string id) => id == "de" ? De : id == "kho" ? Kho : Vua;
    }
}
