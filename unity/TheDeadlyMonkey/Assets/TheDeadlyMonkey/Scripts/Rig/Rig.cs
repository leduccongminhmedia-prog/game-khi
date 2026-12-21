// Cử động cho model khỉ có xương (Root, Spine, Head, Arm, Forearm, Palm, ngón tay). Chuyển gần như nguyên văn từ rig.js.
// Khỉ không có chân, đi bằng hai tay dài: tay chống xuống đứng yên trên sàn trong lúc thân lao qua, rồi vung lên trước.
// Khuỷu và vai gập bằng IK hai đoạn, cổ tay úp sát mặt bám, ngón tay co khi bay, duỗi khi chống.
// Mọi phép tính ở toạ độ glTF/three.js trên cây RNode; Unity chỉ chép kết quả sang Transform (CharView).
using System;
using System.Collections.Generic;
using TDM.Core;
using TDM.Glb;
using Char = TDM.Core.Char;

namespace TDM.Rig
{
    public class Hand { public V3 cur, lockP; public float plant = 1, wall, curl, dip; public bool init, locked; }

    public class PoseOpts
    {
        public float? look, lookP; public V3? held; public bool two; public int killK; public float killU;
        public int gun; // 0 không, 1 cầm, 2 góc nhìn thứ nhất
        public bool emote; public int emoteId; public float al = 1, rip, slash;
        public V3? lookAt; // nhân vật khác đáng để ý (khỉ nhìn quái, quái nhìn khỉ gần nhất)
    }

    public class WeaponPart { public string name; public GltfModel model; public int mat; public float[] pos, nrm, uv, col; public int colComps; public int[] idx; }

    public class Rigged
    {
        public RNode wrap, scene; public RNode[] map; public GltfModel model;
        public readonly Dictionary<string, RNode> bones = new Dictionary<string, RNode>();
        readonly List<(RNode b, Q q, V3 p)> rest = new List<(RNode, Q, V3)>();
        readonly Dictionary<RNode, Q> restQ = new Dictionary<RNode, Q>();
        // số đo lúc đứng nghỉ (mét, khung wrap)
        public float s, H, l1, l2, L, spineY;
        public V3[] shoulder = new V3[2], palm = new V3[2], pole = new V3[2]; public Q[] palmQ = new Q[2];
        public Hand[] hands = { new Hand(), new Hand() };
        // bản 33: quái có chân (xương Thigh/Shin/Foot): chân bước thật bằng IK, đi bằng cả tay lẫn chân (chéo nhau như thú bốn chân)
        public bool legs; readonly RNode[] thighB = new RNode[2], shinB = new RNode[2], footB = new RNode[2];
        V3[] hip0 = new V3[2], ankle0 = new V3[2]; Q[] footQ0 = new Q[2]; float legL; public Hand[] feet = { new Hand(), new Hand() };
        // bản 33: leo tường: xoay cả thân cho sống lưng dựng đứng, áp bụng vào tường, đẩy thân ra cho khỏi lún vào tường
        float lean0, climbK, climbPush; V3 pivot0, head0, spine0; Q climbQ = Q.Identity;
        public float bodyY, pitch, roll, twist, headY, headP, turn; float? lastYaw; float liftV = 1; // bản 23: độ nâng thân quái (0 bụng chạm sàn, 1 chống thẳng tay)
        public float roarFx, wallOff; public int tap;
        // bản 9: hoạt ảnh theo sự kiện (chỉ để nhìn). roarFx đếm ngược từ ROAR_D, khớp với tiếng gầm roar2 (đường bao âm lượng ROAR_ENV, mỗi ô 0,1 giây)
        public const float ROAR_D = 3.3f;
        static readonly float[] ROAR_ENV = { 0.00f, 0.30f, 0.24f, 0.26f, 0.29f, 0.32f, 0.27f, 0.32f, 0.32f, 0.43f, 0.78f, 0.88f, 0.67f, 0.77f, 0.56f, 1.00f, 0.73f, 0.80f, 0.86f, 0.51f, 0.51f, 0.50f, 0.42f, 0.51f, 0.39f, 0.28f, 0.20f, 0.11f, 0.10f, 0.07f, 0.08f, 0.05f, 0.05f, 0.04f };
        static float RoarEnv(float t) { float f = t / 0.1f; int i = (int)f; if (i < 0) return 0; if (i >= ROAR_ENV.Length - 1) return 0; return lerp(ROAR_ENV[i], ROAR_ENV[i + 1], f - i); }
        // yankT quái giật đứt tay khỉ, hurtT khỉ đau quằn quại vì mất tay, reachT quái vồ hai tay, snatchT khỉ bị tóm giật nảy,
        // openT quái xoè tay buông khỉ, pickT khỉ cúi nhặt chìa khoá
        public float yankT, hurtT, reachT, snatchT, openT, pickT, throwT; // bản 46: throwT khỉ vung tay ném sỏi
        public const float THROW_D = 0.55f, YANK_D = 0.62f, HURT_D = 0.95f, REACH_D = 0.34f, SNATCH_D = 0.4f, OPEN_D = 0.45f, PICK_D = 0.75f;
        public int weapSide = 1; public float[] grip = new float[2], gripKnuckle = new float[2];
        public readonly List<RNode> weapons = new List<RNode>();
        // chuyển động phụ chỉ để nhìn (không ảnh hưởng luật chơi)
        public float downT, downD = 1, flinch; public int slashVar; float lastSl;
        public bool noBeat; // bản 42: mô hình xem trước (sảnh, chơi offline): quái không đứng dậy đấm ngực (mẫu không chân trông như lơ lửng)
        public int idleKind; float idleT = 3, idleD = 1, idleLeft; readonly Random rnd = new Random();
        V3 prevVel; bool prevInit; float leanP, leanPV, leanR, leanRV;

        static readonly string[] SIDES = { "L", "R" };
        static readonly string[] FINGERS = { "Thumb", "Index", "Middle", "Outer" };
        // tên xương ghép sẵn (Pose chạy mỗi khung cho mọi nhân vật: không ghép chuỗi trong đó)
        static readonly string[] ARM = { "ArmL", "ArmR" }, FOREARM = { "ForearmL", "ForearmR" }, PALM = { "PalmL", "PalmR" };
        static readonly string[,] FING = new string[4, 2], FTIP = new string[4, 2];
        static Rigged()
        {
            for (int f = 0; f < 4; f++) for (int sd = 0; sd < 2; sd++) { FING[f, sd] = FINGERS[f] + SIDES[sd]; FTIP[f, sd] = FINGERS[f] + "Tip" + SIDES[sd]; }
        }
        static readonly V3 X = new V3(1, 0, 0);
        static readonly Q qWall = Q.AxisAngle(X, -MathF.PI / 2);
        static float smooth(float x) => x * x * (3 - 2 * x);
        static float frac(float x) => x - MathF.Floor(x);
        static float kexp(float r, float dt) => 1 - MathF.Exp(-r * dt);
        static float lerp(float a, float b, float t) => a + (b - a) * t;
        static float clamp(float x, float a, float b) => x < a ? a : x > b ? b : x;

        public static bool IsRig(GltfModel m)
        {
            int ok = 0; foreach (var n in m.nodes) if (n.isJoint && (n.name == "ArmL" || n.name == "ForearmL" || n.name == "PalmL" || n.name == "ArmR" || n.name == "Spine" || n.name == "Head")) ok++;
            return ok >= 6;
        }

        // bọc một model khỉ có xương; height là chiều cao mong muốn (mét)
        public Rigged(GltfModel m, float height)
        {
            model = m; H = height;
            wrap = new RNode("wrap"); scene = m.Instantiate(out map); wrap.Add(scene);
            scene.Traverse(o => { if (o.isBone && !bones.ContainsKey(o.name)) bones[o.name] = o; });
            m.RestBounds(scene, map, out var mn, out var mx);
            s = height / MathF.Max(0.1f, mx.y - MathF.Min(0, mn.y));
            scene.scale = new V3(s, s, s);
            wrap.UpdateWorld();
            foreach (var kv in bones) { rest.Add((kv.Value, kv.Value.rot, kv.Value.pos)); restQ[kv.Value] = kv.Value.rot; }
            V3 wp(RNode o) => wrap.WorldToLocal(o.WorldPos());
            for (int i = 0; i < 2; i++) { shoulder[i] = wp(bones["Arm" + SIDES[i]]); palm[i] = wp(bones["Palm" + SIDES[i]]); }
            spineY = wp(bones["Spine"]).y;
            l1 = V3.Dist(wp(bones["ForearmL"]), shoulder[0]); l2 = V3.Dist(wp(bones["PalmL"]), wp(bones["ForearmL"])); L = l1 + l2;
            for (int i = 0; i < 2; i++) palmQ[i] = bones["Palm" + SIDES[i]].WorldQuat();
            for (int i = 0; i < 2; i++)
            {
                V3 sh = shoulder[i], pm = palm[i], el = wp(bones["Forearm" + SIDES[i]]);
                var dd = (pm - sh).Normalized; var pe = el - sh; pe = pe - dd * V3.Dot(pe, dd); pole[i] = pe.Normalized;
            }
            for (int i = 0; i < 2; i++) hands[i].cur = palm[i];
            for (int i = 0; i < 2; i++) { thighB[i] = Bone("Thigh" + SIDES[i]); shinB[i] = Bone("Shin" + SIDES[i]); footB[i] = Bone("Foot" + SIDES[i]); }
            legs = thighB[0] != null && shinB[0] != null && footB[0] != null && thighB[1] != null && shinB[1] != null && footB[1] != null;
            var wq0 = wrap.WorldQuat();
            if (legs)
            {
                for (int i = 0; i < 2; i++) { hip0[i] = wp(thighB[i]); ankle0[i] = wp(footB[i]); footQ0[i] = (wq0.Inverse * footB[i].WorldQuat()).Normalized; feet[i].cur = ankle0[i]; }
                legL = V3.Dist(hip0[0], wp(shinB[0])) + V3.Dist(wp(shinB[0]), ankle0[0]);
            }
            spine0 = wp(bones["Spine"]); head0 = bones.ContainsKey("Head") ? wp(bones["Head"]) : spine0 + new V3(0, 0.2f * H, 0);
            pivot0 = legs ? (hip0[0] + hip0[1]) * 0.5f : new V3(0, Math.Min(spine0.y, 0.45f * H), 0);
            { var v = head0 - pivot0; lean0 = clamp(MathF.Atan2(v.z, MathF.Max(1e-3f, v.y)), 0, 1.65f); if (v.y < 0) lean0 = 1.65f; }
        }
        V3 ClimbTNoPush(V3 p) => pivot0 + climbQ.Rotate(p - pivot0);
        V3 ClimbT(V3 p) => climbK <= 0.001f ? p : pivot0 + climbQ.Rotate(p - pivot0) + new V3(0, 0, -climbPush);

        public RNode Bone(string n) => bones.TryGetValue(n, out var b) ? b : null;

        // vũ khí cầm tay: model vũ khí cùng bộ xương nhưng mọi đỉnh theo một xương bàn tay.
        // Chuyển thành khối cứng gắn vào xương bàn tay (cán nằm trong lòng bàn tay), bàn tay đó luôn nắm chặt.
        // bản 36: vũ khí tĩnh (không có xương, gốc toạ độ ở tay cầm, cán dọc trục +Y, đơn vị mét) như 10 vũ khí gói Level-0 Horror / Relay Tools.
        // Đặt theo đúng thế cầm của dao phay có sẵn (đo trong hệ toạ độ bàn tay phải): cán dọc trục AX, lưỡi (trục +X của mô hình) quay về BX.
        static readonly V3 GRIP_C = new V3(0.01f, 0.205f, 0.077f), GRIP_AX = new V3(-0.99f, -0.12f, 0.08f), GRIP_BX = new V3(0.11f, -0.92f, -0.37f);
        // bản 39: thế cầm đo trên bộ xương Mõm Quỷ (đốt ngón trỏ / giữa / út trong hệ bàn tay phải). Bộ xương khác (Quỷ Rỗng, Cá Mập, Cuồng Bạo…)
        // có bàn tay xoay và to nhỏ khác nên đổi thế cầm sang hệ bàn tay của chính model đó; cán lật lại cho đầu vũ khí ló ra phía ngón cái
        // (trước đầu rìu / búa ló ra phía ngón út, cầm ngược, trông như vũ khí không khớp tay).
        static readonly V3 MAW_I = new V3(0.058f, 0.183f, -0.02f), MAW_M = new V3(-0.008f, 0.199f, -0.002f), MAW_O = new V3(-0.068f, 0.174f, 0.025f);
        static void HandBasis(V3 i, V3 m, V3 o, out V3 f, out V3 a, out V3 n)
        {
            f = m.Normalized; a = i - o; a = (a - f * V3.Dot(a, f)).Normalized; n = V3.Cross(f, a);
        }
        // bản 39c: đổi điểm / hướng đo trong hệ bàn tay Mõm Quỷ sang hệ bàn tay của model đang dùng (xoay + to nhỏ theo độ dài bàn tay)
        struct HandMap { public V3 fm, am, nm, f, a, n; public float k; public V3 Map(V3 v) => f * V3.Dot(v, fm) + a * V3.Dot(v, am) + n * V3.Dot(v, nm); }
        HandMap MapHand(string sd)
        {
            // tay trái của Mõm Quỷ là ảnh gương tay phải theo trục x (đo trên model): lấy mốc soi gương cho tay trái
            V3 Mx(V3 v) => sd == "L" ? new V3(-v.x, v.y, v.z) : v;
            var h = new HandMap(); HandBasis(Mx(MAW_I), Mx(MAW_M), Mx(MAW_O), out h.fm, out h.am, out h.nm); h.f = h.fm; h.a = h.am; h.n = h.nm; h.k = 1;
            RNode pb = Bone("Palm" + sd), bi = Bone("Index" + sd), bm = Bone("Middle" + sd), bo = Bone("Outer" + sd);
            if (pb == null || bi == null || bm == null || bo == null || OldGrip) return h;
            wrap.UpdateWorld();
            V3 li = pb.WorldToLocal(bi.WorldPos()), lm = pb.WorldToLocal(bm.WorldPos()), lo = pb.WorldToLocal(bo.WorldPos());
            if (lm.Length > 1e-5f && (li - lo).Length > 1e-5f) { HandBasis(li, lm, lo, out h.f, out h.a, out h.n); h.k = lm.Length / MAW_M.Length; }
            return h;
        }
        // bản 39b: chạy với -tdmgripold để so với thế cầm cũ (bản 38) khi chụp ảnh kiểm tra
        public static readonly bool OldGrip = System.Environment.CommandLine.Contains("-tdmgripold");
        public RNode GripStatic(GltfModel w, float scale = 1)
        {
            var palmB = Bone("PalmR"); if (palmB == null) return null;
            V3 fm, am, nm; HandBasis(MAW_I, MAW_M, MAW_O, out fm, out am, out nm);
            V3 f = fm, a = am, nn = nm; float k = 1;
            RNode bi = Bone("IndexR"), bm = Bone("MiddleR"), bo = Bone("OuterR");
            if (bi != null && bm != null && bo != null && !OldGrip)
            {
                wrap.UpdateWorld();
                V3 li = palmB.WorldToLocal(bi.WorldPos()), lm = palmB.WorldToLocal(bm.WorldPos()), lo = palmB.WorldToLocal(bo.WorldPos());
                if (lm.Length > 1e-5f && (li - lo).Length > 1e-5f) { HandBasis(li, lm, lo, out f, out a, out nn); k = lm.Length / MAW_M.Length; }
            }
            V3 Map(V3 v) => f * V3.Dot(v, fm) + a * V3.Dot(v, am) + nn * V3.Dot(v, nm);
            var ay = Map(OldGrip ? GRIP_AX : GRIP_AX * -1).Normalized; var bx0 = Map(GRIP_BX); var bx = bx0 - ay * V3.Dot(bx0, ay); bx = bx.Normalized; var cz = V3.Cross(bx, ay);
            scale *= k;
            var wroot = w.Instantiate(out var wmap); wroot.UpdateWorld();
            var parts = new List<WeaponPart>();
            for (int ni = 0; ni < w.nodes.Count; ni++)
            {
                var g = w.nodes[ni]; if (g.mesh < 0) continue; var M = wmap[ni].world;
                foreach (var p in w.meshes[g.mesh].prims)
                {
                    int n = p.VCount; var pos = new float[n * 3]; float[] nrm = p.nrm != null ? new float[n * 3] : null;
                    for (int v = 0; v < n; v++)
                    {
                        var q = M.Point(new V3(p.pos[v * 3], p.pos[v * 3 + 1], p.pos[v * 3 + 2])) * scale;
                        var x = bx * q.x + ay * q.y + cz * q.z; // vị trí trong hệ bàn tay, tính từ chỗ nắm
                        pos[v * 3] = x.x; pos[v * 3 + 1] = x.y; pos[v * 3 + 2] = x.z;
                        if (nrm != null)
                        {
                            var d = M.Dir(new V3(p.nrm[v * 3], p.nrm[v * 3 + 1], p.nrm[v * 3 + 2])); var r = (bx * d.x + ay * d.y + cz * d.z).Normalized;
                            nrm[v * 3] = r.x; nrm[v * 3 + 1] = r.y; nrm[v * 3 + 2] = r.z;
                        }
                    }
                    parts.Add(new WeaponPart { name = g.name, model = w, mat = p.mat, pos = pos, nrm = nrm, uv = p.uv, col = p.col, colComps = p.colComps, idx = p.idx });
                }
            }
            var grp = new RNode("weapon"); var piv = new RNode("pivot"); grp.Add(piv);
            foreach (var p in parts) piv.Add(new RNode(p.name) { tag = p });
            piv.pos = Map(GRIP_C) * k;
            palmB.Add(grp);
            weapSide = 1; grip[1] = 1; gripKnuckle[1] = 1;
            NoteWeapDir(1, parts, piv.pos);
            weapons.Add(grp);
            return grp;
        }
        public RNode GripWeapon(GltfModel w, V3? pivot = null, V3? off = null, float[] rot = null, bool main = false, float fist = 1, float knuckle = 1, Func<string, bool> drop = null, bool remap = false)
        {
            var wroot = w.Instantiate(out var wmap); wroot.UpdateWorld();
            // bản 39c: vũ khí cầm (cưa, dao phay...): xoay quanh điểm nắm rồi đổi sang hệ bàn tay của model (như vũ khí tĩnh); găng vuốt giữ như cũ
            HandMap hm = default; bool useMap = remap && !OldGrip; Q rq = rot != null ? Q.Euler(rot[0], rot[1], rot[2], "XYZ") : default;
            var parts = new List<WeaponPart>(); int side = -1;
            for (int ni = 0; ni < w.nodes.Count; ni++)
            {
                var g = w.nodes[ni]; if (g.mesh < 0 || g.skin < 0) continue;
                var sk = w.skins[g.skin];
                foreach (var p in w.meshes[g.mesh].prims)
                {
                    if (p.joints == null || p.weights == null) continue;
                    var cnt = new Dictionary<int, float>();
                    for (int i = 0; i < p.VCount; i += 7) for (int k = 0; k < 4; k++) { float wt = p.weights[i * 4 + k]; if (wt > 0.01f) { int j = p.joints[i * 4 + k]; cnt[j] = (cnt.TryGetValue(j, out var c0) ? c0 : 0) + wt; } }
                    int bi = 0; float best = -1; foreach (var kv in cnt) if (kv.Value > best) { best = kv.Value; bi = kv.Key; }
                    if (bi >= sk.joints.Length) continue;
                    string bn = w.nodes[sk.joints[bi]].name; int sd = bn.EndsWith("L") ? 0 : 1; if (side < 0) { side = sd; if (useMap) hm = MapHand(SIDES[sd]); }
                    string mname = p.mat >= 0 ? w.mats[p.mat].name : "";
                    if (drop != null && drop(mname)) continue;
                    // bind = ma trận thế giới của lưới lúc nạp
                    var M = M4.Mul(new M4(sk.ibm[bi]), wmap[ni].world);
                    var c = pivot ?? new V3(0.01f, 0.205f, 0.077f);
                    int n = p.VCount; var pos = new float[n * 3]; float[] nrm = p.nrm != null ? new float[n * 3] : null;
                    var nm = M.Inverse(); // ma trận pháp tuyến = (M^-1)^T
                    for (int v = 0; v < n; v++)
                    {
                        var x = M.Point(new V3(p.pos[v * 3], p.pos[v * 3 + 1], p.pos[v * 3 + 2])) - c;
                        if (useMap) { if (rot != null) x = rq.Rotate(x); x = hm.Map(x) * hm.k; }
                        pos[v * 3] = x.x; pos[v * 3 + 1] = x.y; pos[v * 3 + 2] = x.z;
                        if (nrm != null)
                        {
                            float a = p.nrm[v * 3], b = p.nrm[v * 3 + 1], cc = p.nrm[v * 3 + 2]; var e = nm.e;
                            var r = new V3(e[0] * a + e[1] * b + e[2] * cc, e[4] * a + e[5] * b + e[6] * cc, e[8] * a + e[9] * b + e[10] * cc).Normalized;
                            if (useMap) { if (rot != null) r = rq.Rotate(r); r = hm.Map(r).Normalized; }
                            nrm[v * 3] = r.x; nrm[v * 3 + 1] = r.y; nrm[v * 3 + 2] = r.z;
                        }
                    }
                    parts.Add(new WeaponPart { name = w.nodes[ni].name, model = w, mat = p.mat, pos = pos, nrm = nrm, uv = p.uv, col = p.col, colComps = p.colComps, idx = p.idx });
                }
            }
            if (side < 0 || Bone("Palm" + SIDES[side]) == null) return null;
            var grp = new RNode("weapon"); var piv = new RNode("pivot"); grp.Add(piv);
            var c1 = pivot ?? new V3(0.01f, 0.205f, 0.077f);
            foreach (var p in parts) { var mn = new RNode(p.name) { tag = p }; piv.Add(mn); }
            if (useMap) piv.pos = hm.Map(c1) * hm.k + (off ?? V3.Zero);
            else { piv.pos = c1 + (off ?? V3.Zero); if (rot != null) piv.rot = rq; }
            Bone("Palm" + SIDES[side]).Add(grp);
            if (main) weapSide = side;
            grip[side] = fist; gripKnuckle[side] = knuckle;
            if (useMap && fist > 0.5f) NoteWeapDir(side, parts, piv.pos);
            weapons.Add(grp);
            return grp;
        }

        // bản 40: vũ khí cầm dọc. Lúc cầm: ghi hướng từ chỗ nắm tới đầu vũ khí và trục dọc bàn tay (hệ của xương bàn tay).
        // Mỗi khung: xoay cổ tay quanh trục dọc bàn tay cho đầu vũ khí chĩa lên trên (hơi ngả về trước), như cầm kiếm dựng đứng.
        readonly V3[] weapDirL = new V3[2], weapAxisL = new V3[2];
        public static readonly bool FlatGrip = Array.IndexOf(Environment.GetCommandLineArgs(), "-tdmgripngang") >= 0;
        void NoteWeapDir(int sd, List<WeaponPart> parts, V3 pivPos)
        {
            float best = -1; V3 far = V3.Zero;
            foreach (var p in parts) for (int v = 0; v + 2 < p.pos.Length; v += 3) { var q = new V3(p.pos[v], p.pos[v + 1], p.pos[v + 2]); float l = q.Length; if (l > best) { best = l; far = q; } }
            if (best < 1e-4f) return;
            weapDirL[sd] = far.Normalized;
            V3 ax = new V3(0, 1, 0); RNode pb = Bone("Palm" + SIDES[sd]), bm = Bone("Middle" + SIDES[sd]);
            if (pb != null && bm != null) { wrap.UpdateWorld(); var lm = pb.WorldToLocal(bm.WorldPos()); if (lm.Length > 1e-5f) ax = lm.Normalized; }
            weapAxisL[sd] = ax;
        }
        readonly float[] upAng = new float[2]; readonly bool[] upInit = new bool[2]; float poseDt = 1 / 60f;
        void UprightWeapon(int sd, Q wrapQ)
        {
            if (FlatGrip || OldGrip || weapons.Count == 0 || grip[sd] < 0.5f || weapAxisL[sd].Length < 0.5f) { upInit[sd] = false; upAng[sd] = 0; return; }
            var C = bones[PALM[sd]]; var q = C.WorldQuat();
            var ax = q.Rotate(weapAxisL[sd]).Normalized; var d = q.Rotate(weapDirL[sd]);
            var up = new V3(0, 1, 0) + wrapQ.Rotate(new V3(0, 0, 1)) * 0.35f;
            // bản 48: trước đây khi cẳng tay gần thẳng đứng (tay vung lúc chạy) thì bỏ hẳn phần dựng đứng vũ khí, khung sau lại dựng: vũ khí giật qua lại.
            // Giờ độ dựng giảm dần theo độ nghiêng (không bật / tắt đột ngột) và góc xoay được làm mượt theo thời gian.
            var t = up - ax * V3.Dot(up, ax); float tl = t.Length;
            var dp = d - ax * V3.Dot(d, ax); float dl = dp.Length;
            float want = 0;
            if (tl > 0.08f && dl > 1e-3f)
            {
                t = t * (1 / tl); dp = dp * (1 / dl);
                float wgt = MathX.Clamp((tl - 0.08f) / 0.17f, 0, 1); wgt = wgt * wgt * (3 - 2 * wgt);
                want = MathF.Atan2(V3.Dot(V3.Cross(dp, t), ax), V3.Dot(dp, t)) * wgt;
            }
            float da = want - upAng[sd]; while (da > MathF.PI) da -= 2 * MathF.PI; while (da < -MathF.PI) da += 2 * MathF.PI;
            upAng[sd] += da * (upInit[sd] ? kexp(22, poseDt) : 1); upInit[sd] = true;
            if (MathF.Abs(upAng[sd]) < 1e-4f) return;
            SetWorldQuat(C, (Q.AxisAngle(ax, upAng[sd]) * q).Normalized);
        }

        void ResetBones() { foreach (var r in rest) { r.b.rot = r.q; r.b.pos = r.p; } }

        static void SetWorldQuat(RNode A, Q qW) { var pq = A.parent.WorldQuat(); A.rot = (pq.Inverse * qW).Normalized; }

        // IK hai đoạn: vai -> khuỷu -> cổ tay tới điểm tw (thế giới). poleW: hướng khuỷu (thế giới)
        void SolveArm(int sd, V3 tw, V3 poleW) => SolveTwo(bones[ARM[sd]], bones[FOREARM[sd]], bones[PALM[sd]], tw, poleW);
        void SolveTwo(RNode A, RNode B, RNode C, V3 tw, V3 poleW)
        {
            V3 a = A.WorldPos(), b = B.WorldPos(), c = C.WorldPos();
            float l1 = V3.Dist(a, b), l2 = V3.Dist(b, c);
            var u = (b - a).Normalized; var n = V3.Cross(u, c - b);
            if (n.x * n.x + n.y * n.y + n.z * n.z < 1e-10f) return; n = n.Normalized;
            var w = V3.Cross(u, n); var q1 = Q.FromBasis(u, n, w);
            var d = tw - a; float dist = d.Length; if (dist < 1e-5f) return; d = d / dist;
            dist = clamp(dist, MathF.Abs(l1 - l2) + 1e-3f, (l1 + l2) * 0.999f);
            float along = (l1 * l1 - l2 * l2 + dist * dist) / (2 * dist), h = MathF.Sqrt(MathF.Max(0, l1 * l1 - along * along));
            var p = poleW - d * V3.Dot(poleW, d); if (p.x * p.x + p.y * p.y + p.z * p.z < 1e-8f) p = new V3(0, -1, 0) + d * d.y; p = p.Normalized;
            var e = a + d * along + p * h;
            u = (e - a).Normalized; n = V3.Cross(p, d).Normalized;
            w = V3.Cross(u, n); var q2 = Q.FromBasis(u, n, w);
            var q3 = q2 * q1.Inverse;
            SetWorldQuat(A, q3 * A.WorldQuat());
            A.UpdateWorld();
            b = B.WorldPos(); c = C.WorldPos();
            u = (c - b).Normalized; var tmp = tw - b; if (tmp.x * tmp.x + tmp.y * tmp.y + tmp.z * tmp.z < 1e-10f) return; tmp = tmp.Normalized;
            q3 = Q.FromUnitVectors(u, tmp);
            SetWorldQuat(B, q3 * B.WorldQuat());
            B.UpdateWorld();
        }

        void OrientPalm(int sd, Q wrapQ, float k, float wall, Q? extraQ)
        {
            if (k <= 0.001f && extraQ == null) return;
            var C = bones[PALM[sd]];
            var q1 = palmQ[sd]; if (wall > 0) q1 = Q.Slerp(q1, qWall * palmQ[sd], wall);
            if (extraQ != null) q1 = extraQ.Value * q1;
            q1 = wrapQ * q1;
            var qW = Q.Slerp(C.WorldQuat(), q1, clamp(k, 0, 1));
            SetWorldQuat(C, qW);
        }

        const float KNUCKLE_LIFT = -0.17f, KNUCKLE_ROT = MathF.PI / 2;
        static readonly float[][] FIST = { new[] { 0.75f, 0.9f }, new[] { 1.45f, 1.35f }, new[] { 1.45f, 1.35f }, new[] { 1.45f, 1.35f } };
        void CurlFingers(int sd, float k)
        {
            float g = grip[sd];
            for (int f = 0; f < 4; f++)
            {
                var b0 = Bone(FING[f, sd]); var b1 = Bone(FTIP[f, sd]); if (b0 == null) continue;
                float a0 = (f == 0 ? 0.5f : 0.9f) * k, a1 = a0 * 1.1f;
                if (g > 0) { a0 = lerp(a0, FIST[f][0], g); a1 = lerp(a1, FIST[f][1], g); }
                b0.rot = restQ[b0] * Q.AxisX(a0);
                if (b1 != null) b1.rot = restQ[b1] * Q.AxisX(a1);
            }
        }

        // tư thế mỗi khung hình. c: nhân vật trong luật chơi; yaw: hướng thân (wrap đã đặt vị trí/xoay trước)
        public void Pose(Char c, float yaw, float dt, float time, PoseOpts o)
        {
            o ??= new PoseOpts();
            dt = MathF.Min(dt, 0.05f); poseDt = dt;
            ResetBones();
            yankT = MathF.Max(0, yankT - dt); hurtT = MathF.Max(0, hurtT - dt); reachT = MathF.Max(0, reachT - dt);
            snatchT = MathF.Max(0, snatchT - dt); openT = MathF.Max(0, openT - dt); pickT = MathF.Max(0, pickT - dt); throwT = MathF.Max(0, throwT - dt);
            if (c.holding == null) yankT = 0;
            bool monster = c.monster;
            float cy = MathF.Cos(yaw), sy = MathF.Sin(yaw);
            float vf = c.vel.x * sy + c.vel.z * cy, vs = c.vel.x * cy - c.vel.z * sy;
            float sp = MathX.Hyp2(c.vel.x, c.vel.z);
            bool ground = c.ground && !c.climbing && c.grabbedBy == null;
            bool air = !c.ground && !c.climbing && c.grabbedBy == null && c.holding == null;
            bool stun = c.stunT > 0;
            if (lastYaw == null) lastYaw = yaw;
            float yr = MathX.AngD(lastYaw.Value, yaw) / MathF.Max(dt, 1e-3f); lastYaw = yaw;
            turn = lerp(turn, clamp(yr * sp * 0.012f, -0.35f, 0.35f), kexp(8, dt));
            float gait = lerp(c.pgait, c.gait, o.al);
            float runK = clamp((sp - 2.2f) / 3.6f, 0, 1) * (ground ? 1 : 0);
            float bY = 0, pi = 0, ro = 0, tw = 0, hP = 0, hY = 0; const float TAU = MathF.PI * 2;
            bool moving = sp > 0.4f;
            if (ground && moving)
            {
                float D = lerp(0.62f, 0.45f, runK);
                float walkB = 0.5f - 0.5f * MathF.Cos(TAU * 2 * gait), runB = MathF.Max(0, MathF.Sin(TAU * (gait - D * 0.6f)));
                bY = lerp(walkB * 0.03f - 0.03f, runB * 0.1f - 0.07f, runK) * H;
                bY -= MathF.Max(hands[0].dip, hands[1].dip) * 0.018f * H;
                pi = lerp(0.28f, 0.6f, runK) + clamp(vf, -3, 8) * 0.012f + runB * 0.1f * runK;
                ro = (1 - runK) * 0.07f * MathF.Sin(TAU * gait) + turn;
                tw = (1 - runK) * 0.16f * MathF.Sin(TAU * gait);
                hP = -pi * 0.6f;
            }
            else if (ground)
            {
                bY = MathF.Sin(time * 2.1f + c.id) * 0.006f * H;
                pi = 0.05f + MathF.Sin(time * 2.1f + c.id) * 0.02f;
                hY = MathF.Sin(time * 0.37f + c.id * 2) * 0.35f; hP = MathF.Sin(time * 0.53f + c.id) * 0.08f;
            }
            if (c.climbing) { pi = -0.12f; bY = 0; hP = -0.35f; tw = 0.12f * MathF.Sin(TAU * gait); ro = 0.06f * MathF.Sin(TAU * gait); }
            if (air) { pi = c.vel.y > 0 ? 0.3f : 0.12f; hP = -0.25f; }
            if (c.swing >= 0) { pi = clamp(vf * 0.05f, -0.55f, 0.55f); hP = -0.45f; ro = MathF.Sin(time * 2.4f) * 0.05f; bY = 0; }
            if (!monster && c.ceilT > 0) { pi = clamp(vf * 0.04f, -0.3f, 0.3f); hP = -0.5f; ro = MathF.Sin(TAU * gait) * 0.07f; tw = MathF.Sin(TAU * gait) * 0.1f; bY = 0; } // bản 47: đu trần, thân đung đưa theo nhịp tay // bản 14: đu xà, thân lắc theo đà
            if (c.landT > 0) bY -= (c.landT / 0.22f) * (c.landV > 0 ? c.landV : 0.5f) * 0.1f * H;
            if (stun) { pi = 0.5f + MathF.Sin(time * 3) * 0.05f; hP = 0.35f; hY = MathF.Sin(time * 4) * 0.4f; ro = MathF.Sin(time * 3.3f) * 0.08f; bY = -0.06f * H; }
            bool flail = c.grabbedBy != null || c.thrown;
            if (flail) { pi = -0.2f + MathF.Sin(time * 9) * 0.15f; ro = MathF.Sin(time * 13) * 0.25f; hY = MathF.Sin(time * 11) * 0.5f; }
            if (c.thrown) { pi = MathF.Sin(time * 7) * 0.8f; ro = MathF.Sin(time * 5) * 0.6f; }
            // khỉ mất tay: ưỡn ngửa, đầu hất ra sau, co giật
            if (hurtT > 0 && !c.thrown) { float k = smooth(clamp(hurtT / HURT_D * 1.4f, 0, 1)); pi = lerp(pi, -0.55f + MathF.Sin(time * 23) * 0.12f, k); hP = lerp(hP, -0.85f, k); ro += MathF.Sin(time * 31) * 0.3f * k; tw += MathF.Sin(time * 19) * 0.25f * k; }
            // vừa bị tóm: giật nảy người, đầu quật
            if (snatchT > 0 && c.grabbedBy != null) { float k = MathF.Sin(MathF.PI * (1 - snatchT / SNATCH_D)); pi -= 0.5f * k; hP += 0.55f * k; ro += 0.2f * k; }
            // hoảng sợ vì tiếng gầm: khom người, run, ngó quanh
            if (c.fearT > 0 && !monster && !flail && !c.climbing) { float k = clamp(c.fearT / 0.4f, 0, 1); pi += 0.22f * k; hP += 0.15f * k; ro += MathF.Sin(time * 27) * 0.035f * k; hY = lerp(hY, MathF.Sin(time * 3.1f) * 0.9f, 0.6f * k); bY -= 0.03f * H * k; }
            // đang sửa cầu dao / trạm: cúi nhìn bảng điện, vặn tay
            if (c.workT > 0 && !monster && ground && !moving) { pi = lerp(pi, 0.28f, 0.85f); hP = lerp(hP, 0.25f, 0.85f); tw += MathF.Sin(time * 4.5f) * 0.06f; }
            // nhặt chìa khoá: cúi gập xuống rồi đứng thẳng giơ chìa
            if (pickT > 0) { float u = 1 - pickT / PICK_D, k = u < 0.4f ? smooth(u / 0.4f) : 1 - smooth((u - 0.4f) / 0.6f); pi = lerp(pi, 1.05f, k); bY -= 0.2f * H * k; hP = lerp(hP, -0.5f, k); }
            if (c.holding != null) { pi = o.two ? 0.12f : 0.05f; ro = o.two ? 0 : -0.1f; }
            int kk = c.holding != null ? o.killK : 0; float ku = o.killU;
            if (kk == 1) { pi = 0.18f + MathF.Sin(time * 40) * 0.03f * ku; hP = -0.3f; ro = MathF.Sin(time * 33) * 0.05f * ku; }
            else if (kk == 2) { float k = ku < 0.4f ? -smooth(ku / 0.4f) : -1 + 1.9f * smooth(clamp((ku - 0.4f) / 0.35f, 0, 1)); pi = 0.1f + MathF.Max(0, k) * 0.8f - MathF.Max(0, -k) * 0.35f; hP = -0.2f - MathF.Max(0, k) * 0.3f; bY = -MathF.Max(0, k) * 0.08f * H; }
            else if (kk == 3) { float k = ku < 0.55f ? smooth(ku / 0.55f) : 1 - 1.8f * smooth(clamp((ku - 0.55f) / 0.3f, 0, 1)); tw = k * 0.7f; pi = 0.08f + MathF.Max(0, -k) * 0.25f; }
            else if (kk == 4) { pi = 0.15f; hP = -0.3f; }
            if (c.lungeT > 0) { pi = 0.75f; hP = -0.7f; bY = 0.04f * H; ro = MathF.Sin(time * 26) * 0.05f; } // quái vồ tới: chúi người, đầu cúi, móng xoè
            // quái vồ hai tay khi bấm tóm
            if (reachT > 0 && c.holding == null) { float u = 1 - reachT / REACH_D, k = MathF.Sin(MathF.PI * clamp(u * 1.15f, 0, 1)); pi += 0.45f * k; hP -= 0.35f * k; bY -= 0.05f * H * k; }
            // quái giật đứt tay khỉ: vươn tay túm, giật mạnh ra sau, ưỡn người, giơ cánh tay lên
            if (yankT > 0)
            {
                float u = 1 - yankT / YANK_D, k1 = smooth(clamp(u / 0.25f, 0, 1)), k2 = smooth(clamp((u - 0.25f) / 0.15f, 0, 1)), k3 = smooth(clamp((u - 0.62f) / 0.38f, 0, 1));
                float wm0 = weapSide == 1 ? 1 : -1;
                tw = (0.25f * k1 - 0.85f * k2) * (1 - k3) * wm0; pi = 0.25f * k1 * (1 - k2) - 0.35f * k2 * (1 - k3) + pi * k3; hP = -0.45f * k2 * (1 - k3); ro += MathF.Sin(time * 35) * 0.06f * k2 * (1 - k3);
            }
            // quái buông khỉ: hất tay ra
            if (openT > 0) { float k = MathF.Sin(MathF.PI * (1 - openT / OPEN_D)); pi -= 0.12f * k; }
            // ---- quán tính: tăng tốc thì ngả tới, phanh thì ngả ra sau, rẽ thì nghiêng (lò xo, có nảy nhẹ)
            {
                float dtc = MathF.Max(dt, 1 / 120f);
                if (!prevInit) { prevVel = c.vel; prevInit = true; }
                float ax = clamp((c.vel.x - prevVel.x) / dtc, -40, 40), az = clamp((c.vel.z - prevVel.z) / dtc, -40, 40); prevVel = c.vel;
                bool calm = !flail && !c.climbing && c.holding == null && c.grabbedBy == null;
                float af = calm ? ax * sy + az * cy : 0, aside = calm ? ax * cy - az * sy : 0;
                float tP = clamp(af * 0.011f, -0.32f, 0.32f), tR = clamp(-aside * 0.009f, -0.25f, 0.25f);
                leanPV += ((tP - leanP) * 140 - leanPV * 15) * dt; leanP += leanPV * dt;
                leanRV += ((tR - leanR) * 140 - leanRV * 15) * dt; leanR += leanRV * dt;
                leanP = clamp(leanP, -0.45f, 0.45f); leanR = clamp(leanR, -0.35f, 0.35f);
                pi += leanP; ro += leanR; hP -= leanP * 0.7f; // đầu giữ thăng bằng
            }
            // tiếp đất: khuỵu người tới trước theo độ cao rơi
            if (c.landT > 0 && !flail) { float k = c.landT / 0.22f * (c.landV > 0 ? c.landV : 0.5f); pi += k * 0.35f; hP -= k * 0.25f; }
            // lướt (C): chúi người lao tới
            if (c.dashT > 0 && !flail) { pi = monster ? 0.85f : 1.0f; hP = monster ? -0.65f : -0.8f; bY -= (monster ? 0.05f : 0.09f) * H; ro = MathF.Sin(time * 30) * 0.05f; tw = 0; }
            // trúng ná: giật ngửa người
            if (flinch > 0) { pi -= 0.55f * flinch; hP += 0.4f * flinch; flinch = MathF.Max(0, flinch - dt * 2.5f); }
            // ---- đứng chơi lâu: gãi đầu, ngó quanh, quái đấm ngực / khỉ vỗ tay
            bool idleOk = ground && !moving && !stun && !flail && c.holding == null && c.killK == 0 && o.slash <= 0 && o.rip <= 0 && !o.emote && o.gun == 0 && c.lungeT <= 0 && downT <= 0 && c.fearT <= 0 && c.workT <= 0 && pickT <= 0 && throwT <= 0 && roarFx <= 0;
            float idleE = 0;
            if (!idleOk) { idleKind = 0; idleLeft = 0; idleT = MathF.Max(idleT, 2.5f); }
            else if (idleKind == 0) { idleT -= dt; if (idleT <= 0) { idleKind = 1 + rnd.Next(noBeat && monster ? 2 : 3); idleD = idleLeft = idleKind == 3 ? 2.6f : 2.2f; idleT = 4 + (float)rnd.NextDouble() * 6; } }
            else { idleLeft -= dt; if (idleLeft <= 0) idleKind = 0; }
            if (idleKind != 0) { float u = 1 - idleLeft / idleD; idleE = smooth(clamp(MathF.Min(u / 0.18f, (1 - u) / 0.18f), 0, 1)); }
            if (idleKind == 1) { if (monster) { ro += 0.35f * idleE * MathF.Sin(time * 2.2f); hP += 0.15f * idleE; } else { hP += 0.25f * idleE; ro += 0.12f * idleE; hY -= 0.3f * idleE; } }
            else if (idleKind == 2) { hY = lerp(hY, 1.05f * MathF.Sin(time * 1.6f), idleE); tw += 0.15f * idleE * MathF.Sin(time * 1.6f); }
            else if (idleKind == 3 && monster) { pi = lerp(pi, -0.22f, idleE); hP = lerp(hP, -0.45f, idleE); bY += 0.02f * H * idleE; }
            // ---- bị ném văng rồi rơi xuống sàn: nằm sấp, ngóc đầu, chống tay đứng dậy
            float downK = 0;
            if (downT > 0)
            {
                float u = 1 - downT / downD; downK = u < 0.6f ? 1 : 1 - smooth((u - 0.6f) / 0.4f);
                pi = lerp(pi, 1.2f, downK); bY = lerp(bY, -0.3f * H, downK); hP = lerp(hP, -0.95f, downK); ro = lerp(ro, MathF.Sin(time * 5) * 0.06f, downK); tw = lerp(tw, 0, downK);
                downT = MathF.Max(0, downT - dt);
            }
            if (o.look == null && o.lookAt != null && !stun && !flail && downK < 0.5f)
            {
                var d = o.lookAt.Value - c.pos; float hz = MathX.Hyp2(d.x, d.z);
                if (hz > 0.3f) { hY = lerp(hY, clamp(MathX.AngD(yaw, MathF.Atan2(d.x, d.z)), -1.1f, 1.1f) * 0.85f, 0.85f); hP += clamp(-MathF.Atan2(d.y - c.h * 0.5f, hz), -0.4f, 0.4f) * 0.5f; }
            }
            // gầm khớp tiếng: hít vào (cúi, gồng), rồi ưỡn ngực, ngửa đầu, rung người theo âm lượng của tiếng gầm, cuối cùng thả lỏng
            float roarK = 0, roarE = 0;
            if (roarFx > 0)
            {
                float rt = ROAR_D - roarFx; roarE = RoarEnv(rt);
                float inh = rt < 0.35f ? MathF.Sin(MathF.PI * rt / 0.35f) : 0;
                roarK = clamp(MathF.Min(rt / 0.25f, roarFx / 0.5f), 0, 1) * clamp(0.35f + roarE * 0.9f, 0, 1);
                pi = lerp(pi, -0.15f - 0.4f * roarE, roarK) + 0.3f * inh; hP = lerp(hP, -0.35f - 0.55f * roarE, roarK) + 0.35f * inh;
                ro += MathF.Sin(time * 41) * 0.045f * roarE; tw += MathF.Sin(time * 2.3f) * 0.18f * roarK; bY += (0.025f * roarE - 0.03f * inh) * H;
                hY += MathF.Sin(time * 37) * 0.06f * roarE;
            }
            if (o.emote)
            {
                // bản 15: 5 biểu cảm: 0 vẫy tay, 1 nhảy múa, 2 trêu quái, 3 cười lăn, 4 chỉ mặt
                switch (o.emoteId)
                {
                    case 1: hY = MathF.Sin(time * 4) * 0.3f; ro += MathF.Sin(time * 8) * 0.14f; tw += MathF.Sin(time * 4) * 0.35f; bY += MathF.Abs(MathF.Sin(time * 8)) * 0.06f * H; break;
                    case 2: hY = MathF.Sin(time * 10) * 0.35f; pi += 0.25f; ro += MathF.Sin(time * 10) * 0.05f; break;
                    case 3: hP = -0.45f + MathF.Sin(time * 18) * 0.06f; ro += MathF.Sin(time * 19) * 0.07f; bY += MathF.Sin(time * 18) * 0.015f * H; break;
                    case 4: hY = 0; pi += 0.1f; break;
                    default: hY = MathF.Sin(time * 3) * 0.25f; ro += MathF.Sin(time * 6) * 0.06f; break;
                }
            }
            float sl = o.slash, slK = sl > 0 ? (sl < 0.3f ? -smooth(sl / 0.3f) : -1 + 2 * smooth(clamp((sl - 0.3f) / 0.35f, 0, 1))) : 0;
            // mỗi nhát chém đổi kiểu: 0 chém ngang, 1 bổ từ trên xuống, 2 chém trái tay (khỉ con: đấm phải, đấm trái, xô hai tay)
            if (sl > 0 && (lastSl <= 0 || sl < lastSl - 0.25f)) slashVar = (slashVar + 1) % 3;
            lastSl = sl;
            int sv = slashVar;
            if (sl > 0)
            {
                if (sv == 0) { tw = slK * 0.45f; pi += 0.12f * MathF.Max(0, slK); }
                else if (sv == 1) { tw = slK * 0.12f * (weapSide == 1 ? 1 : -1); pi += monster ? (slK < 0 ? 0.35f * slK : 0.6f * slK) : 0.3f * MathF.Max(0, slK); }
                else { tw = monster ? -slK * 0.5f : 0; pi += monster ? 0.1f * MathF.Max(0, slK) : 0.35f * MathF.Max(0, slK); }
                hP -= 0.1f;
            }
            float rip = o.rip, ripK = rip > 0 ? smooth(clamp((1 - rip - 0.05f) / 0.3f, 0, 1)) : 0;
            if (rip > 0) { pi = lerp(0.15f, -0.3f, ripK); hP = lerp(0.2f, -0.6f, ripK); ro = MathF.Sin(time * 17) * 0.05f * ripK; bY = 0.02f * H * ripK; }
            if (o.look != null && !stun && !flail) { hY = clamp(MathX.AngD(yaw, o.look.Value), -1, 1) * 0.85f; if (o.lookP != null) hP += clamp(-o.lookP.Value, -0.5f, 0.6f) * 0.6f; }
            // bản 23: quái đứng yên thì bụng nằm sát sàn; đi thì hai tay chống đẩy người lên theo từng bước (chạy nhanh nâng cao nhất).
            // Chỉ là hình: vị trí, va chạm và luật chơi do máy chủ quyết định vẫn như cũ.
            if (monster && !c.infected)
            {
                bool free = ground && !stun && !flail && c.holding == null && c.lungeT <= 0 && c.dashT <= 0 && roarK < 0.05f && sl <= 0 && rip <= 0 && downT <= 0 && c.swing < 0 && !o.emote && reachT <= 0 && c.landT <= 0;
                float push = moving ? MathF.Max(0, MathF.Sin(TAU * 2 * gait)) : 0;
                float want = !free ? 1 : moving ? lerp(0.55f, 0.95f, runK) + 0.15f * push : 0;
                liftV = lerp(liftV, want, kexp(want > liftV ? 9 : 2.2f, dt)); // chống lên nhanh, hạ bụng xuống chậm
                float down = 1 - clamp(liftV, 0, 1);
                bY -= down * 0.27f * H; pi += down * 0.28f; hP -= down * 0.25f;
            }
            float kb = kexp(12, dt);
            bodyY = lerp(bodyY, bY, kexp(18, dt)); pitch = lerp(pitch, pi, kb); roll = lerp(roll, ro, kb); twist = lerp(twist, tw, kb);
            headY = lerp(headY, hY, kexp(8, dt)); headP = lerp(headP, hP, kexp(8, dt));
            var rootB = Bone("Root");
            // bản 33: leo tường: dựng sống lưng thẳng đứng (thân áp vào tường), lùi thân ra khỏi mặt tường
            climbK = lerp(climbK, c.climbing && c.grabbedBy == null ? 1 : 0, kexp(9, dt));
            if (climbK > 0.001f && rootB != null && rootB.parent != null && lean0 > 0.15f)
            {
                climbQ = Q.AxisX(-lean0 * climbK);
                float wallZ = c.r + 0.04f, front = MathF.Max(ClimbTNoPush(head0).z, ClimbTNoPush(spine0).z) + 0.17f * H;
                climbPush = MathF.Max(0, front - wallZ) * climbK;
                wrap.UpdateWorld();
                var wq = wrap.WorldQuat();
                var r0 = wrap.WorldToLocal(rootB.WorldPos());
                var rW = wrap.LocalToWorld(ClimbT(r0));
                SetWorldQuat(rootB, (wq * climbQ * wq.Inverse * rootB.WorldQuat()).Normalized);
                rootB.pos = rootB.parent.WorldToLocal(rW);
            }
            else { climbQ = Q.Identity; climbPush = 0; }
            if (rootB != null) rootB.pos = rootB.pos + new V3(0, bodyY / s, 0);
            var spine = Bone("Spine"); spine.rot = spine.rot * Q.Euler(pitch, twist, roll, "YXZ");
            var head = Bone("Head"); if (head != null) head.rot = head.rot * Q.Euler(headP - pitch * 0.4f, headY - twist, -roll * 0.5f, "YXZ");
            wrap.UpdateWorld();
            // ---- tay
            var wrapQ = wrap.WorldQuat();
            float vlx = sp > 0.05f ? vs / sp : 0, vlz = sp > 0.05f ? vf / sp : 1;
            int ws = weapSide; float wm = ws == 1 ? 1 : -1;
            for (int i = 0; i < 2; i++)
            {
                float sgn = i == 0 ? 1 : -1; var hd = hands[i]; var bs = palm[i]; var shd = shoulder[i];
                float tx = bs.x, ty = bs.y, tz = bs.z, plant = 1, wall = 0, curl = 0, poleUp = 0; Q? extraQ = null; bool snap = false, locked = false;
                if (!(ground && moving)) hd.locked = false;
                if (flail)
                {
                    float f = time * (14 + i * 3) * (hurtT > 0 ? 1.7f : 1) + i * 1.7f;
                    tx = sgn * (0.6f + 0.15f * MathF.Sin(f * 0.7f)) * L; ty = shd.y + (0.35f + 0.25f * MathF.Sin(f)) * L; tz = (0.15f + 0.3f * MathF.Cos(f * 1.1f)) * L;
                    plant = 0; curl = 0.5f + 0.5f * MathF.Sin(f * 2); poleUp = 1;
                }
                else if (c.swing >= 0)
                {
                    // hai tay giơ thẳng lên nắm xà
                    tx = sgn * 0.16f * L; ty = shd.y + 0.98f * L; tz = 0.02f * L; plant = 0; curl = 1; poleUp = 1;
                }
                else if (!monster && c.ceilT > 0)
                {
                    // bản 47: đu trần: hai tay giơ lên bám trần, thay nhau với tới trước (tay đang với hạ xuống chút rồi bám lại)
                    float ph = frac(gait + i * 0.5f), reach = MathF.Sin(ph * TAU);
                    tx = sgn * 0.2f * L; ty = shd.y + (0.98f - 0.12f * MathF.Max(0, -MathF.Cos(ph * TAU))) * L; tz = (0.05f + 0.32f * reach) * L; plant = 0; curl = 1; poleUp = 1;
                }
                else if (c.climbing)
                {
                    shd = ClimbT(shd);
                    float ph = frac(gait + i * 0.5f), Dc = 0.55f;
                    float top = shd.y + 0.62f * L, bot = shd.y - 0.05f * L, wz = c.r + 0.04f + wallOff;
                    if (ph < Dc) { float k = ph / Dc; ty = lerp(top, bot, k); tz = wz; plant = 1; }
                    else { float k = smooth((ph - Dc) / (1 - Dc)); ty = lerp(bot, top, k); tz = wz - MathF.Sin(MathF.PI * k) * 0.18f * L; plant = 1 - MathF.Sin(MathF.PI * k); curl = MathF.Sin(MathF.PI * k) * 0.8f; }
                    tx = sgn * 0.42f * L; wall = 1; poleUp = 0.6f;
                }
                else if (rip > 0)
                {
                    tx = sgn * lerp(0.13f, 0.88f, ripK) * L; ty = shd.y + lerp(0.12f, 0.42f, ripK) * L; tz = lerp(0.6f, 0.28f, ripK) * L;
                    plant = 0; curl = 1; poleUp = 0.8f; snap = true;
                }
                else if (yankT > 0 && c.holding != null && o.held != null && !o.two && i == ws)
                {
                    // tay rảnh túm vai khỉ rồi giật phăng ra sau, giơ cánh tay vừa nhổ lên
                    var t = wrap.WorldToLocal(o.held.Value);
                    float u = 1 - yankT / YANK_D, k1 = smooth(clamp(u / 0.25f, 0, 1)), k2 = smooth(clamp((u - 0.25f) / 0.15f, 0, 1)), k3 = smooth(clamp((u - 0.62f) / 0.38f, 0, 1));
                    float gx = t.x + wm * 0.16f * L, gy = t.y + 0.1f * L, gz = t.z - 0.02f;
                    float px = wm * 0.95f * L, py = shd.y + 0.3f * L, pz = 0.05f * L;
                    float ux = wm * 0.55f * L, uy = shd.y + 0.75f * L, uz = 0.25f * L;
                    tx = lerp(lerp(lerp(bs.x, gx, k1), px, k2), ux, k3); ty = lerp(lerp(lerp(bs.y, gy, k1), py, k2), uy, k3); tz = lerp(lerp(lerp(bs.z, gz, k1), pz, k2), uz, k3);
                    ty += MathF.Sin(time * 40) * 0.02f * L * k2 * (1 - k3);
                    plant = 0; curl = k1 > 0.6f ? 1 : 0.2f; poleUp = 0.7f; snap = true;
                }
                else if (c.holding != null && o.held != null && o.two)
                {
                    var t = wrap.WorldToLocal(o.held.Value);
                    float pull = kk == 4 ? smooth(ku) * 0.12f : 0, sh = MathF.Sin(time * 27 + i) * (0.006f + pull * 0.08f);
                    tx = t.x + sgn * (0.16f + pull); ty = t.y - 0.04f + sh; tz = t.z - 0.02f; plant = 0; curl = 0.95f; snap = true; poleUp = 0.35f;
                }
                else if (c.holding != null && o.held != null && i != ws)
                {
                    var t = wrap.WorldToLocal(o.held.Value);
                    float sh = MathF.Sin(time * 31) * 0.012f * L;
                    tx = t.x + sh; ty = t.y + sh; tz = t.z; plant = 0; curl = 0.95f; snap = true; poleUp = 0.15f;
                }
                else if (c.holding != null && o.held != null)
                {
                    tx = sgn * 0.5f * L; ty = shd.y - 0.3f * L; tz = 0.38f * L; plant = 0; curl = 0.9f; poleUp = 0.5f;
                }
                else if (openT > 0 && c.holding == null && monster && i != ws)
                {
                    // buông khỉ: bàn tay bật xoè ra phía trước rồi rũ xuống
                    float u = 1 - openT / OPEN_D, k = MathF.Sin(MathF.PI * u);
                    tx = lerp(bs.x, sgn * 0.6f * L, k); ty = lerp(bs.y, shd.y + 0.05f * L, k); tz = lerp(bs.z, 0.85f * L, k); plant = 0; curl = -0.35f * k; poleUp = 0.4f; snap = true;
                }
                else if (reachT > 0 && c.holding == null && monster && sl <= 0)
                {
                    // vồ: hai tay xoè rộng lao tới rồi khép lại
                    float u = 1 - reachT / REACH_D, ko = smooth(clamp(u / 0.45f, 0, 1)), kc = smooth(clamp((u - 0.45f) / 0.35f, 0, 1)), kbk = smooth(clamp((u - 0.8f) / 0.2f, 0, 1));
                    tx = lerp(lerp(bs.x, sgn * 0.62f * L, ko), sgn * 0.18f * L, kc); ty = lerp(bs.y, shd.y + 0.12f * L, ko); tz = lerp(lerp(bs.z, 1.0f * L, ko), 1.08f * L, kc);
                    tx = lerp(tx, bs.x, kbk); ty = lerp(ty, bs.y, kbk); tz = lerp(tz, bs.z, kbk);
                    plant = 0; curl = kc > 0.3f ? 1 : -0.15f; poleUp = 0.5f; snap = true;
                }
                else if (sl > 0 && (i == ws || !monster))
                {
                    if (monster)
                    {
                        float k1 = smooth(clamp(sl / 0.3f, 0, 1)), k2 = smooth(clamp((sl - 0.3f) / 0.3f, 0, 1)), k3 = smooth(clamp((sl - 0.6f) / 0.4f, 0, 1));
                        // điểm vung lên (a) và điểm chém tới (b) của từng kiểu
                        float ax_ = -0.78f * L * wm, ay_ = shd.y + 0.55f * L, az_ = 0, bx_ = 0.38f * L * wm, by_ = shd.y - 0.2f * L, bz_ = 0.85f * L;
                        if (sv == 1) { ax_ = 0.12f * L * wm; ay_ = shd.y + 0.95f * L; az_ = -0.12f * L; bx_ = 0.08f * L * wm; by_ = shd.y - 0.5f * L; bz_ = 0.95f * L; }
                        else if (sv == 2) { ax_ = -0.5f * L * wm; ay_ = shd.y - 0.2f * L; az_ = 0.45f * L; bx_ = 0.9f * L * wm; by_ = shd.y + 0.4f * L; bz_ = 0.5f * L; }
                        tx = lerp(lerp(lerp(bs.x, ax_, k1), bx_, k2), bs.x, k3);
                        ty = lerp(lerp(lerp(bs.y, ay_, k1), by_, k2), bs.y, k3);
                        tz = lerp(lerp(lerp(bs.z, az_, k1), bz_, k2), bs.z, k3);
                        curl = 0.9f; poleUp = (sv == 1 ? 1f : 0.7f) * (1 - k3);
                    }
                    else
                    {
                        float k = sl < 0.35f ? smooth(sl / 0.35f) : 1 - smooth((sl - 0.35f) / 0.65f);
                        int main = sv == 1 ? 0 : 1; float side = sv == 2 ? 1 : i == main ? 1 : 0.35f;
                        tx = lerp(bs.x, sgn * (sv == 2 ? 0.2f : 0.12f) * L, k * side); ty = lerp(bs.y, shd.y + 0.05f * L, k * side); tz = lerp(bs.z, 0.95f * L, k * side); curl = sv == 2 ? 0.1f : 1;
                        if (sv != 2 && i != main) tz = lerp(bs.z, 0.35f * L, k);
                    }
                    plant = 0; snap = true;
                }
                else if (sl > 0 && monster && i != ws)
                {
                    tx = 0.45f * L * wm; ty = shd.y + 0.1f * L; tz = 0.45f * L; plant = 0; curl = 0.7f; poleUp = 0.4f;
                }
                else if (downK > 0.01f)
                {
                    // nằm: hai tay dang ra chống sàn; lúc đứng dậy kéo về dưới vai
                    tx = sgn * lerp(MathF.Abs(bs.x), 0.75f * L, downK); ty = bs.y; tz = lerp(bs.z, 0.55f * L, downK) + MathF.Sin(time * 6 + i * 2) * 0.04f * L * downK;
                    plant = 1; curl = -0.1f; poleUp = 0.3f;
                }
                else if (c.dashT > 0 && monster) { tx = sgn * 0.22f * L; ty = shd.y + 0.02f * L; tz = 1.0f * L; plant = 0; curl = 0; poleUp = 0.3f; }
                else if (c.dashT > 0) { tx = sgn * 0.42f * L; ty = shd.y - 0.18f * L; tz = -0.55f * L; plant = 0; curl = 0.1f; poleUp = 0.6f; snap = true; } // khỉ con lướt: tay vuốt ra sau như lao người
                else if (c.lungeT > 0) { tx = sgn * 0.58f * L; ty = shd.y + 0.12f * L; tz = 0.95f * L; plant = 0; curl = -0.2f; poleUp = 0.5f; snap = true; } // quái vồ: móng xoè rộng
                else if (roarK > 0.05f) { float sp_ = 0.55f + 0.25f * roarE; tx = sgn * sp_ * L; ty = shd.y + (0.2f + 0.3f * roarE) * L; tz = (0.35f - 0.1f * roarE) * L; plant = 0; curl = 0.35f + 0.55f * roarE * (0.5f + 0.5f * MathF.Sin(time * 24 + i)); poleUp = 1; ty += MathF.Sin(time * 33 + i * 2) * 0.025f * L * roarE; }
                else if (throwT > 0 && i == 1 && !monster)
                {
                    // bản 46: ném sỏi: tay phải vung từ sau vai ra trước rồi thu về
                    float u = 1 - throwT / THROW_D, ks = smooth(clamp(u / 0.3f, 0, 1)), kr = smooth(clamp((u - 0.45f) / 0.55f, 0, 1));
                    float wx = lerp(-0.34f * L, -0.08f * L, ks), wy = lerp(shd.y + 0.5f * L, shd.y + 0.18f * L, ks), wz = lerp(-0.3f * L, 1.0f * L, ks);
                    tx = lerp(wx, bs.x, kr); ty = lerp(wy, bs.y, kr); tz = lerp(wz, bs.z, kr);
                    plant = 0; curl = ks < 0.5f ? 0.9f : 0.1f; poleUp = 0.7f; snap = true;
                }
                else if (pickT > 0 && i == 1)
                {
                    float u = 1 - pickT / PICK_D, kd = u < 0.4f ? smooth(u / 0.4f) : 0, ku2 = u >= 0.4f ? smooth((u - 0.4f) / 0.6f) : 0;
                    tx = lerp(bs.x, -0.12f * L, kd) * (1 - ku2) + (-0.3f * L) * ku2; ty = lerp(bs.y, bs.y - 0.15f * L, kd) * (1 - ku2) + (shd.y + 0.55f * L) * ku2; tz = lerp(bs.z, 0.6f * L, kd) * (1 - ku2) + 0.35f * L * ku2;
                    plant = 0; curl = u > 0.35f ? 1 : 0; poleUp = 0.5f;
                }
                else if (c.workT > 0 && !monster && ground && !moving)
                {
                    // vặn cầu dao: hai tay đưa ra trước ngực, thay nhau kéo
                    tx = sgn * 0.17f * L; ty = shd.y + 0.02f * L + MathF.Sin(time * 9 + i * MathF.PI) * 0.09f * L; tz = 0.62f * L + MathF.Cos(time * 9 + i * MathF.PI) * 0.05f * L; plant = 0; curl = 0.85f; poleUp = 0.3f;
                }
                else if (c.fearT > 0 && !monster && !(ground && moving) && !air && !stun)
                {
                    // sợ: hai tay co lên che mặt, run
                    tx = sgn * 0.2f * L; ty = shd.y + 0.32f * L + MathF.Sin(time * 29 + i) * 0.015f * L; tz = 0.32f * L; plant = 0; curl = 0.7f; poleUp = 0.9f;
                }
                else if (o.emote && o.emoteId == 1) { tx = sgn * (0.42f + MathF.Sin(time * 8 + i * MathF.PI) * 0.12f) * L; ty = shd.y + (0.5f + MathF.Sin(time * 8 + i) * 0.15f) * L; tz = 0.15f * L; plant = 0; poleUp = 1; curl = 0.2f; }
                else if (o.emote && o.emoteId == 2) { tx = sgn * 0.22f * L; ty = shd.y + 0.62f * L + MathF.Sin(time * 14 + i * 2) * 0.05f * L; tz = 0.12f * L; plant = 0; poleUp = 1; curl = -0.3f; } // hai tay vẫy cạnh tai
                else if (o.emote && o.emoteId == 3) { tx = sgn * 0.16f * L; ty = shd.y - 0.32f * L + MathF.Sin(time * 18 + i) * 0.03f * L; tz = 0.35f * L; plant = 0; curl = 0.8f; poleUp = 0.2f; } // ôm bụng cười
                else if (o.emote && o.emoteId == 4 && i == 1) { tx = -0.1f * L; ty = shd.y + 0.12f * L; tz = 0.95f * L; plant = 0; curl = 0.6f; poleUp = 0.5f; } // chỉ thẳng
                else if (o.emote && o.emoteId == 0 && i == 1) { tx = -0.38f * L + MathF.Sin(time * 11) * 0.16f * L; ty = shd.y + 0.55f * L; tz = 0.3f * L; plant = 0; poleUp = 1; }
                else if (o.gun > 0 && i == 1 && (!air || o.gun == 2))
                {
                    tx = -0.12f * L; ty = shd.y - 0.05f * L; tz = 0.78f * L; plant = 0; curl = 0.8f;
                    if (o.gun == 2) { tx = -0.3f * L; ty = shd.y - 0.3f * L; tz = 0.62f * L; }
                }
                else if (air)
                {
                    float up = clamp(c.vel.y / 6, -1, 1), fl = MathF.Sin(time * 9 + i * 2) * 0.06f * L;
                    tx = sgn * lerp(0.45f, 0.38f, up) * L; ty = lerp(bs.y + 0.25f * L, shd.y + 0.15f * L, (up + 1) / 2) + fl; tz = lerp(0.55f, 0.8f, (up + 1) / 2) * L;
                    plant = 0; curl = 0.7f; poleUp = 0.4f;
                    if (c.leapT > 0) { float k = clamp(c.leapT / 0.5f, 0, 1); tx = lerp(tx, sgn * 0.85f * L, k); ty = lerp(ty, shd.y + 0.35f * L, k); tz = lerp(tz, 0.2f * L, k); curl = lerp(curl, 0, k); poleUp = 1; }
                    else if (c.vel.y < -7) { tx = sgn * 0.7f * L; ty = shd.y + 0.5f * L + fl * 2; tz = 0.3f * L; curl = 0.3f; poleUp = 1; } // rơi cao: vung tay giữ thăng bằng
                }
                else if (stun) { tx = sgn * (MathF.Abs(bs.x) + 0.2f * L); tz = bs.z + 0.15f * L; plant = 1; }
                else if (ground && moving)
                {
                    float off = lerp(0.5f, 0.12f, runK), ph = frac(gait + i * off), D = lerp(0.62f, 0.45f, runK);
                    float f = 1.2f + sp * (monster ? 0.3f : 0.36f), Amax = (monster ? 0.42f : 0.46f) * L, A = MathF.Min(Amax, sp * D / (2 * f));
                    float s1;
                    if (ph < D) { s1 = 1 - 2 * ph / D; plant = 1; }
                    else { float k = smooth((ph - D) / (1 - D)); s1 = -1 + 2 * k; plant = 0; float lift = MathF.Sin(MathF.PI * k); ty += lift * lerp(0.12f, 0.2f, runK) * L; curl = lift * 0.6f; }
                    float fwdBias = lerp(0.12f, 0.28f, runK) * L;
                    tx = bs.x + vlx * (A * s1) + sgn * runK * 0.04f * L; tz = bs.z + vlz * (A * s1) + fwdBias * vlz;
                    if (plant >= 1)
                    {
                        if (!hd.locked) { hd.lockP = wrap.LocalToWorld(new V3(tx, ty, tz)); hd.locked = true; tap++; hd.dip = 1; }
                        var t = wrap.WorldToLocal(hd.lockP);
                        float dx = t.x - shd.x, dz = t.z - shd.z;
                        if (MathX.Hyp2(dx, dz) > 0.95f * L || t.z < bs.z - 1.1f * L) hd.locked = false; else { tx = t.x; tz = t.z; locked = true; }
                    }
                    else hd.locked = false;
                    if (plant >= 1) curl = -0.12f;
                }
                else
                {
                    tz = bs.z + 0.05f * L; tx = bs.x * 1.05f;
                    curl = MathF.Max(0, MathF.Sin(time * 1.3f + i * 2 + c.id)) * 0.25f;
                    if (idleE > 0)
                    {
                        float qx = tx, qy = ty, qz = tz, qc = curl, qp = 0; bool use = false;
                        if (idleKind == 1 && i == 1 && !monster) { qx = -0.08f * L; qy = shd.y + 0.62f * L; qz = 0.02f * L; qc = 0.5f + 0.5f * MathF.Sin(time * 16); qp = 1; use = true; } // gãi đầu
                        else if (idleKind == 1 && monster && i == ws) { qx = 0.2f * L * wm; qy = shd.y + 0.5f * L; qz = 0.15f * L; qc = 0.8f; qp = 1; use = true; } // xoa gáy, bẻ cổ
                        else if (idleKind == 3 && monster)
                        {
                            float beat = MathF.Max(0, MathF.Sin(time * 9 + i * MathF.PI)); // đấm ngực xen kẽ hai tay
                            qx = sgn * 0.16f * L; qy = shd.y - 0.08f * L; qz = lerp(0.5f, 0.2f, beat) * L; qc = 1; qp = 0.5f; use = true;
                        }
                        else if (idleKind == 3)
                        {
                            float cl = MathF.Abs(MathF.Sin(time * 7)); // vỗ tay
                            qx = sgn * lerp(0.035f, 0.22f, cl) * L; qy = shd.y - 0.12f * L; qz = 0.42f * L; qc = 0; qp = 0.4f; use = true;
                        }
                        if (use) { tx = lerp(tx, qx, idleE); ty = lerp(ty, qy, idleE); tz = lerp(tz, qz, idleE); curl = lerp(curl, qc, idleE); poleUp = qp * idleE; plant = 1 - idleE; }
                    }
                }
                float kn = gripKnuckle[i];
                if (kn > 0) ty += KNUCKLE_LIFT * s * kn * clamp(plant, 0, 1);
                var tt = new V3(tx, ty, tz);
                if (!hd.init) { hd.cur = tt; hd.init = true; }
                float rate = snap ? 40 : plant > 0.5f && ground ? 30 : 18;
                if (locked) hd.cur = tt; else hd.cur = V3.Lerp(hd.cur, tt, kexp(rate, dt));
                hd.plant = lerp(hd.plant, plant, kexp(14, dt)); hd.wall = lerp(hd.wall, wall, kexp(10, dt));
                hd.curl = lerp(hd.curl, curl, kexp(12, dt));
                hd.dip = MathF.Max(0, hd.dip - dt * 7);
                var pl = pole[i]; pl = new V3(pl.x, pl.y - poleUp * 0.8f, pl.z).Normalized; pl = wrapQ.Rotate(pl);
                SolveArm(i, wrap.LocalToWorld(hd.cur), pl);
                OrientPalm(i, wrapQ, hd.plant, hd.wall, extraQ);
                if (kn > 0 && hd.plant > 0.01f) { var pb = bones[PALM[i]]; pb.rot = pb.rot * Q.AxisX(KNUCKLE_ROT * kn * hd.plant * (1 - hd.wall)); }
                CurlFingers(i, hd.curl);
                if (i == ws) UprightWeapon(i, wrapQ);
            }
            if (legs) PoseLegs(c, ground, moving, air, flail, runK, gait, sp, vlx, vlz, time, dt, wrapQ);
            wrap.UpdateWorld();
        }

        // bản 33: chân của quái có chân. Đi / chạy: chân bước chéo với tay (tay trái cùng nhịp chân phải), bàn chân đứng yên trên sàn lúc chống;
        // leo: chân đạp lên tường dưới hai tay; trên không: co chân; bị tóm / ném: đạp loạn.
        void PoseLegs(Char c, bool ground, bool moving, bool air, bool flail, float runK, float gait, float sp, float vlx, float vlz, float time, float dt, Q wrapQ)
        {
            wrap.UpdateWorld();
            for (int i = 0; i < 2; i++)
            {
                float sgn = i == 0 ? 1 : -1; var fd = feet[i]; var bs = ankle0[i];
                float tx = bs.x, ty = bs.y, tz = bs.z; bool locked = false; V3 pole = new V3(sgn * 0.15f, 0.25f, 1);
                Q fq = wrapQ * footQ0[i];
                if (!(ground && moving)) fd.locked = false;
                if (flail)
                {
                    float f = time * (12 + i * 3) + i * 2.1f;
                    ty = bs.y + (0.35f + 0.2f * MathF.Sin(f)) * legL; tz = bs.z + 0.25f * legL * MathF.Cos(f * 1.1f); tx = bs.x * 1.2f;
                }
                else if (c.climbing)
                {
                    var hp = ClimbT(hip0[i]);
                    float ph = frac(gait + (1 - i) * 0.5f + 0.25f), Dc = 0.55f, wz = c.r + 0.02f;
                    float top = hp.y - 0.3f * legL, bot = MathF.Max(0.04f * H, hp.y - 0.85f * legL);
                    if (ph < Dc) { float k = ph / Dc; ty = lerp(top, bot, k); tz = wz; }
                    else { float k = smooth((ph - Dc) / (1 - Dc)); ty = lerp(bot, top, k); tz = wz - MathF.Sin(MathF.PI * k) * 0.2f * legL; }
                    tx = hp.x * 1.35f; pole = new V3(sgn * 0.8f, -0.5f, -0.2f);
                    fq = wrapQ * qWall * footQ0[i];
                }
                else if (air)
                {
                    float up = clamp(c.vel.y / 6, -1, 1);
                    ty = bs.y + lerp(0.15f, 0.4f, (up + 1) / 2) * legL; tz = bs.z + 0.12f * legL; tx = bs.x * 1.1f;
                }
                else if (ground && moving)
                {
                    float off = lerp(0.5f, 0.12f, runK), ph = frac(gait + (1 - i) * off), D = lerp(0.62f, 0.45f, runK);
                    float f = 1.2f + sp * 0.3f, A = MathF.Min(0.45f * legL, sp * D / (2 * f)), s1;
                    if (ph < D) s1 = 1 - 2 * ph / D;
                    else { float k = smooth((ph - D) / (1 - D)); s1 = -1 + 2 * k; ty += MathF.Sin(MathF.PI * k) * lerp(0.12f, 0.22f, runK) * legL; }
                    tx = bs.x + vlx * (A * s1); tz = bs.z + vlz * (A * s1);
                    if (ph < D)
                    {
                        if (!fd.locked) { fd.lockP = wrap.LocalToWorld(new V3(tx, ty, tz)); fd.locked = true; }
                        var t = wrap.WorldToLocal(fd.lockP);
                        if (MathX.Hyp2(t.x - hip0[i].x, t.z - hip0[i].z) > 0.95f * legL) fd.locked = false; else { tx = t.x; tz = t.z; ty = bs.y; locked = true; }
                    }
                    else fd.locked = false;
                }
                var tt = new V3(tx, ty, tz);
                if (!fd.init) { fd.cur = tt; fd.init = true; }
                if (locked) fd.cur = tt; else fd.cur = V3.Lerp(fd.cur, tt, kexp(flail ? 18 : 22, dt));
                SolveTwo(thighB[i], shinB[i], footB[i], wrap.LocalToWorld(fd.cur), wrapQ.Rotate(pole.Normalized));
                SetWorldQuat(footB[i], fq.Normalized); footB[i].UpdateWorld();
            }
        }
    }
}
