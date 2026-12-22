// Dữ liệu nhân vật, phím bấm, trí khôn bot, sự kiện và vật phẩm.
using System.Collections.Generic;

namespace TDM.Core
{
    // phím bấm của một nhân vật trong một bước mô phỏng (máy chủ nhận từ máy khách rồi kiểm tra lại)
    public class Inp
    {
        public float x, z; public bool sprint, jump, fire, grab, lunge, roar, use, drop, emote, slash, climb, fp, item, ping, skill, hold, toss; public int emoteId; // bản 34: toss = nhấn nhanh dứt khoát để ném xác / tay đang cầm (chuột trái không ném nữa) // bản 33: hold = quái giữ nút giơ xác / tay đang cầm theo hướng nhìn // bản 15: skill = kỹ năng quái (K), emoteId = biểu cảm 0-4 // bản 11: item = dùng vật phẩm, ping = báo "Quái ở đây"
        public int mash;
        public V3? aim;
        public float? face, kf, ks, lookYaw, lookP;
        public void ClearEdges() { jump = fire = grab = lunge = roar = drop = emote = slash = item = ping = skill = toss = false; mash = 0; }
    }
    public class Mem { public V3 p; public float t; public Char m; }
    public class AiState
    {
        public Dictionary<int, float> bad = new Dictionary<int, float>(), unreach = new Dictionary<int, float>();
        public Dictionary<int, Mem> mem = new Dictionary<int, Mem>();
        public float pBest = 1e9f, pT, t, stuckT, chkT, idleT, grabT, atkT = 0.6f, reachT, fireT = 0.4f, strafe = 1, campT;
        public int pk = -1, pi, goal = -1, fails, fleeT, killPick;
        public List<int> path; public string mode = "wander";
        public V3 lastP, goalP, noiseP, campP; public bool hasGoalP, hasNoise, hasCamp;
        public Char target; public byte[] reach;
        public TaskStation task; public Pickup gunP;
        public bool hasPlan, planRip, planTwo, slashPick;
        public int giftI = -1; public float rescueT, noRescueT; // khỉ bot đang lao vào đấm quái để cứu bạn
    }
    public class Stats { public float alive, tasks; public int coins, freed, catches, hits, rescues, rescued, items, hides, doors, swings, fixes; }
    public class Gun { public int ammo; }

    public class Char
    {
        public int id; public bool monster, infected, isPlayer, bot; public string name, uid;
        public string fur = "cocoa", skin = "maw", weap = "saw", fx = "base"; public bool hat, scarf;
        public string acc = "none", sling = "base"; // bản 31: phụ kiện đeo trên khỉ con, kiểu ná
        public bool jail; public int caught, gift = -1; public float jailT, turnT, riseT; // bản 49: đang bị nhốt trong lồng, số lần bị bắt, quà đang mang (-1 không), giây còn lại trước khi hoá quái, đang hoá quái, đã chết và sắp trỗi dậy
        public string Kind => monster ? "monster" : "monkey";
        public V3 pos, vel, wallN, lastN, prev; public float yaw, pyaw, pgait; public float r, h;
        public bool ground, hasWall, climbing, alive = true, escaped; public bool airDashed; // bản 20: đã lao / lướt một lần trong lần nhảy này
        public float netFoe = -1; // chơi online: máy chủ gửi khoảng cách tới đối thủ gần nhất (để tim đập, không lộ vị trí)
        public bool netHide; // chơi online: máy chủ không cho thấy nhân vật này (sau tường)
        public float pushT; // bản 37: thời gian đang đẩy vào tường (để bắt đầu trèo)
        public float climbCd, gait, stride, landT, landV, stamina = 100, health = 100, escapeBar, mashAcc;
        public int arms = 2, carry, limb, killK, boostN, lv = 99; // lv: cấp người chơi (bản 14 mở dần tính năng); bot = 99
        public Char grabbedBy, holding;
        public float stunT, stunImm, emoteT, slashT, slashCd, slashPend, ripT, wallJumpT, dashT, dashCd, lungeT, lungeCd = 2, grabCd, attackCd, roarCd = 6, fireCd, invulnT, leapT;
        // gầm: fearT khỉ con hoảng sợ (chạy chậm, không lướt), spotT khỉ con bị lộ vị trí cho quái, roarT quái đang gầm (đi chậm)
        public float fearT, spotT, roarT, workT, grabBuf, slashBuf; // *Buf: đệm phím bấm sớm (đang hồi chiêu) để không bị nuốt phím // workT: đang sửa cầu dao / trạm (để vẽ tư thế)
        public float mantleT, vaultT, vaultX, vaultZ, vaultF, flipT, tauntCd, climbBoostT, glideT, ripCd, killT, killD, airCap, jumpBuf, coyote, kickCd, groundT; // groundT bản 16: đứng chắc trên đất bao lâu (chặn lướt/vồ giữa không trung)
        public bool hand2, autoGrip, hasBounce; public float grabT; public float bounceX, bounceZ;
        public Gun gun;
        public bool thrown; public int thrownBy = -1; public float thrownT, thrownD;
        public int rescueN; public float rescueT; // quái đang cầm khỉ: số cú đấm cứu bạn của các khỉ khác, tắt dần
        // bản 11: vật phẩm đang cầm (Item.*), quái bị đèn pin làm loá, khỉ trốn trong tủ (chỉ số tủ, -1 là không), hồi chiêu ping
        // bản 12: quái Quỷ Rỗng tàng hình một lúc sau cú vồ
        public int item, hideIn = -1; public float blindT, blindImm, invisT, pingCd, hideT, openCd; public bool usePrev;
        public float skillCd = 8, senseT; public int emoteId; // bản 15
        // bản 14: đu xà (swing: số xà, -1 là không đu), tiếng động, mệt (hết thể lực: đi chậm tới khi hồi 30)
        public int swing = -1; public float swingS, swingTh, swingW, swingCd, noiseCd, noiseR; public bool tired, useEaten;
        // bản 26: khỉ phản bội (theo phe quái), thùng gỗ đang bê (-1 không), đang cầm thẻ thang máy, kẹt bao lâu, đang lội nước, giữ nút dùng bao lâu (cạy nắp cống, phá tường, khoá cửa)
        public bool traitor, card; public int crate = -1, mover = -1; public float stuckT, wetT, slipK = 1, holdT, betrayCd, scentT, splashT, bumpT; public V3 stuckP; public int holdWhat = -1;
        // bản 27: cõng bạn (piggy = đang cõng ai, piggyBy = đang được ai cõng; carried / carrying là cờ cho máy khách), bộ đàm, sổ tay, bò trần, giả giọng
        public Char piggy, piggyBy; public bool carried, carrying, radio; public float piggyT, ceilT, ceilY, dropT, lureCd; public readonly System.Collections.Generic.List<int> pages = new System.Collections.Generic.List<int>();
        // bản 42: Vượt nước: đã ở dưới nước bao lâu, đã quá giờ (quái sắp tới), quái đang lao tới khỉ nào, tuyến đá của bot và điểm đang đứng
        public float vWetT, vWait; public bool vDoom, vMiss, vScare, vFaced; public float vFaceT; public float liftT; public int liftIdx = -1; public Char vRush; public int vRoute = -1, vIdx;
        public V3? vCheck; public float vCheckT, vIgnoreT, vPaceT; public int vPace; public int stones; public float throwCd, throwFaceT; public V3? vLure; public bool vLureGo; public float vLureT, vWandT; public V3 vWand; // bản 44: sỏi ném dụ quái (Vượt nước)
        public Inp inp = new Inp(); public AiState ai = new AiState(); public Stats st = new Stats();
    }

    // sự kiện cho máy khách vẽ hiệu ứng, phát tiếng, hiện chữ (to = -1: gửi mọi người)
    public class Ev
    {
        public string type; public int to = -1, id = -1, by = -1, s;
        public string text, cls, n, side, win, why;
        public V3? p, dir, right, a, b; public bool hit; public int[] idx;
        public Ev(string type) { this.type = type; }
    }
    // bản 24: xác khỉ / cánh tay rời sau khi bị giết (máy chủ giữ vị trí, quái nhặt lên mang đi, thả hoặc ném).
    // kind 0 xác, 1 cánh tay; side 1 trái, 2 phải; off: bit 1 trái, bit 2 phải = xác đã mất tay đó; by: id quái đang cầm (-1 không ai)
    public class Body { public int id, kind, cub, side, off, by = -1; public V3 p, v; public float yaw, spin, t; public bool rest; }
    public class Pickup { public V3 p; public bool on, temp; public int ammo, kind; public float t; } // kind: 0 ná cao su, còn lại xem Item
    // bản 11: vật phẩm nhặt được (mỗi khỉ cầm 1 cái, bấm Z / nút vật phẩm để dùng)
    public static class ItemK { public const int None = 0, Light = 1, Smoke = 2, Band = 3; }
    public class Smoke { public V3 p; public float t; }
    // tủ trốn: khỉ vào trốn, quái phải mở tủ mới thấy. yaw: hướng cửa tủ quay ra
    public class Locker { public V3 p; public float yaw, openT, cd, seenT, hitCd, brokeT; public int who = -1, hp = Tuning.LockerHp; public bool Broken => hp <= 0; } // bản 34: quái đập vỡ được tủ
    public class Coin { public V3 p; public bool on; public float t; }
    public class Bin { public V3 p; public float pulse; }
    public class TaskStation { public V3 p; public float prog; public bool done; public int who; }
    public class Noise { public V3 p; public float t; }

    public class HumanSlot { public string uid, name, fur = "cocoa", skin = "maw", weap = "saw", fx = "base", acc = "none", sling = "base"; public bool hat = true, scarf = true; public int lv = 99; }
    public class BotLook { public string name, fur; }
    public class GameOpts
    {
        public string mode = "song", diff = "vua", role = "monkey";
        public int players = 10;
        public List<HumanSlot> humans; public int monsterIdx = -1, monsterIdx2 = -1, monsters = 1; // bản 14: phòng 8–10 người có 2 quái
        public int time; // bản 14: chủ phòng riêng đặt thời gian ván (giây), 0 = mặc định của chế độ
        public string challenge; // bản 27: luật thử thách tuần ("toi", "nhanh", "suong", "tay"), null = ván thường
        public List<BotLook> bots;
        public string fur = "cocoa", skin = "maw", weap = "saw", fx = "base", acc = "none", sling = "base"; public bool hat = true, scarf = true;
        public bool allBots;
        public bool duel; // bản 15: khởi động 1 chọi 1
        public bool events; // bản 15: sự kiện ngẫu nhiên trong ván (mất điện, sương, quái nổi điên)
        public bool lowGore; // bản 15: vùng phát hành bật chế độ ít máu: không xé đôi, không nhổ tay
        public bool traitor; // bản 26: một khỉ con bí mật theo phe quái
    }
}
