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
        public bool emote; public float al = 1, rip, slash;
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
        public float bodyY, pitch, roll, twist, headY, headP, turn; float? lastYaw;
        public float roarFx, wallOff; public int tap;
        public int weapSide = 1; public float[] grip = new float[2], gripKnuckle = new float[2];
        public readonly List<RNode> weapons = new List<RNode>();

        static readonly string[] SIDES = { "L", "R" };
        static readonly string[] FINGERS = { "Thumb", "Index", "Middle", "Outer" };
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
        }

        public RNode Bone(string n) => bones.TryGetValue(n, out var b) ? b : null;

        // vũ khí cầm tay: model vũ khí cùng bộ xương nhưng mọi đỉnh theo một xương bàn tay.
        // Chuyển thành khối cứng gắn vào xương bàn tay (cán nằm trong lòng bàn tay), bàn tay đó luôn nắm chặt.
        public RNode GripWeapon(GltfModel w, V3? pivot = null, V3? off = null, float[] rot = null, bool main = false, float fist = 1, float knuckle = 1, Func<string, bool> drop = null)
        {
            var wroot = w.Instantiate(out var wmap); wroot.UpdateWorld();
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
                    string bn = w.nodes[sk.joints[bi]].name; int sd = bn.EndsWith("L") ? 0 : 1; if (side < 0) side = sd;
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
                        pos[v * 3] = x.x; pos[v * 3 + 1] = x.y; pos[v * 3 + 2] = x.z;
                        if (nrm != null)
                        {
                            float a = p.nrm[v * 3], b = p.nrm[v * 3 + 1], cc = p.nrm[v * 3 + 2]; var e = nm.e;
                            var r = new V3(e[0] * a + e[1] * b + e[2] * cc, e[4] * a + e[5] * b + e[6] * cc, e[8] * a + e[9] * b + e[10] * cc).Normalized;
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
            piv.pos = c1 + (off ?? V3.Zero);
            if (rot != null) piv.rot = Q.Euler(rot[0], rot[1], rot[2], "XYZ");
            Bone("Palm" + SIDES[side]).Add(grp);
            if (main) weapSide = side;
            grip[side] = fist; gripKnuckle[side] = knuckle;
            weapons.Add(grp);
            return grp;
        }

        void ResetBones() { foreach (var r in rest) { r.b.rot = r.q; r.b.pos = r.p; } }

        static void SetWorldQuat(RNode A, Q qW) { var pq = A.parent.WorldQuat(); A.rot = (pq.Inverse * qW).Normalized; }

        // IK hai đoạn: vai -> khuỷu -> cổ tay tới điểm tw (thế giới). poleW: hướng khuỷu (thế giới)
        void SolveArm(int sd, V3 tw, V3 poleW)
        {
            RNode A = bones["Arm" + SIDES[sd]], B = bones["Forearm" + SIDES[sd]], C = bones["Palm" + SIDES[sd]];
            V3 a = A.WorldPos(), b = B.WorldPos(), c = C.WorldPos();
            float l1 = V3.Dist(a, b), l2 = V3.Dist(b, c);
            var u = (b - a).Normalized; var n = V3.Cross(u, c - b);
            if (n.x * n.x + n.y * n.y + n.z * n.z < 1e-10f) return; n = n.Normalized;
            var w = V3.Cross(u, n); var q1 = Q.FromRotationMatrix(M4.Basis(u, n, w));
            var d = tw - a; float dist = d.Length; if (dist < 1e-5f) return; d = d / dist;
            dist = clamp(dist, MathF.Abs(l1 - l2) + 1e-3f, (l1 + l2) * 0.999f);
            float along = (l1 * l1 - l2 * l2 + dist * dist) / (2 * dist), h = MathF.Sqrt(MathF.Max(0, l1 * l1 - along * along));
            var p = poleW - d * V3.Dot(poleW, d); if (p.x * p.x + p.y * p.y + p.z * p.z < 1e-8f) p = new V3(0, -1, 0) + d * d.y; p = p.Normalized;
            var e = a + d * along + p * h;
            u = (e - a).Normalized; n = V3.Cross(p, d).Normalized;
            w = V3.Cross(u, n); var q2 = Q.FromRotationMatrix(M4.Basis(u, n, w));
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
            var C = bones["Palm" + SIDES[sd]];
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
                var b0 = Bone(FINGERS[f] + SIDES[sd]); var b1 = Bone(FINGERS[f] + "Tip" + SIDES[sd]); if (b0 == null) continue;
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
            dt = MathF.Min(dt, 0.05f);
            ResetBones();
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
            if (c.landT > 0) bY -= (c.landT / 0.22f) * (c.landV > 0 ? c.landV : 0.5f) * 0.1f * H;
            if (stun) { pi = 0.5f + MathF.Sin(time * 3) * 0.05f; hP = 0.35f; hY = MathF.Sin(time * 4) * 0.4f; ro = MathF.Sin(time * 3.3f) * 0.08f; bY = -0.06f * H; }
            bool flail = c.grabbedBy != null || c.thrown;
            if (flail) { pi = -0.2f + MathF.Sin(time * 9) * 0.15f; ro = MathF.Sin(time * 13) * 0.25f; hY = MathF.Sin(time * 11) * 0.5f; }
            if (c.thrown) { pi = MathF.Sin(time * 7) * 0.8f; ro = MathF.Sin(time * 5) * 0.6f; }
            if (c.holding != null) { pi = o.two ? 0.12f : 0.05f; ro = o.two ? 0 : -0.1f; }
            int kk = c.holding != null ? o.killK : 0; float ku = o.killU;
            if (kk == 1) { pi = 0.18f + MathF.Sin(time * 40) * 0.03f * ku; hP = -0.3f; ro = MathF.Sin(time * 33) * 0.05f * ku; }
            else if (kk == 2) { float k = ku < 0.4f ? -smooth(ku / 0.4f) : -1 + 1.9f * smooth(clamp((ku - 0.4f) / 0.35f, 0, 1)); pi = 0.1f + MathF.Max(0, k) * 0.8f - MathF.Max(0, -k) * 0.35f; hP = -0.2f - MathF.Max(0, k) * 0.3f; bY = -MathF.Max(0, k) * 0.08f * H; }
            else if (kk == 3) { float k = ku < 0.55f ? smooth(ku / 0.55f) : 1 - 1.8f * smooth(clamp((ku - 0.55f) / 0.3f, 0, 1)); tw = k * 0.7f; pi = 0.08f + MathF.Max(0, -k) * 0.25f; }
            else if (kk == 4) { pi = 0.15f; hP = -0.3f; }
            if (c.lungeT > 0) { pi = 0.6f; hP = -0.5f; bY = 0.05f * H; }
            float roarK = clamp(roarFx, 0, 1);
            if (roarK > 0) { pi = lerp(pi, -0.35f, roarK); hP = lerp(hP, -0.6f, roarK); }
            if (o.emote) { hY = MathF.Sin(time * 3) * 0.25f; ro += MathF.Sin(time * 6) * 0.06f; }
            float sl = o.slash, slK = sl > 0 ? (sl < 0.3f ? -smooth(sl / 0.3f) : -1 + 2 * smooth(clamp((sl - 0.3f) / 0.35f, 0, 1))) : 0;
            if (sl > 0) { tw = slK * 0.45f; pi += 0.12f * MathF.Max(0, slK); hP -= 0.1f; }
            float rip = o.rip, ripK = rip > 0 ? smooth(clamp((1 - rip - 0.05f) / 0.3f, 0, 1)) : 0;
            if (rip > 0) { pi = lerp(0.15f, -0.3f, ripK); hP = lerp(0.2f, -0.6f, ripK); ro = MathF.Sin(time * 17) * 0.05f * ripK; bY = 0.02f * H * ripK; }
            if (o.look != null && !stun && !flail) { hY = clamp(MathX.AngD(yaw, o.look.Value), -1, 1) * 0.85f; if (o.lookP != null) hP += clamp(-o.lookP.Value, -0.5f, 0.6f) * 0.6f; }
            float kb = kexp(12, dt);
            bodyY = lerp(bodyY, bY, kexp(18, dt)); pitch = lerp(pitch, pi, kb); roll = lerp(roll, ro, kb); twist = lerp(twist, tw, kb);
            headY = lerp(headY, hY, kexp(8, dt)); headP = lerp(headP, hP, kexp(8, dt));
            var rootB = Bone("Root"); if (rootB != null) rootB.pos = rootB.pos + new V3(0, bodyY / s, 0);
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
                    float f = time * (14 + i * 3) + i * 1.7f;
                    tx = sgn * (0.6f + 0.15f * MathF.Sin(f * 0.7f)) * L; ty = shd.y + (0.35f + 0.25f * MathF.Sin(f)) * L; tz = (0.15f + 0.3f * MathF.Cos(f * 1.1f)) * L;
                    plant = 0; curl = 0.5f + 0.5f * MathF.Sin(f * 2); poleUp = 1;
                }
                else if (c.climbing)
                {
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
                else if (sl > 0 && (i == ws || !monster))
                {
                    if (monster)
                    {
                        float k1 = smooth(clamp(sl / 0.3f, 0, 1)), k2 = smooth(clamp((sl - 0.3f) / 0.3f, 0, 1)), k3 = smooth(clamp((sl - 0.6f) / 0.4f, 0, 1));
                        tx = lerp(lerp(lerp(bs.x, -0.78f * L * wm, k1), 0.38f * L * wm, k2), bs.x, k3);
                        ty = lerp(lerp(lerp(bs.y, shd.y + 0.55f * L, k1), shd.y - 0.2f * L, k2), bs.y, k3);
                        tz = lerp(lerp(lerp(bs.z, 0, k1), 0.85f * L, k2), bs.z, k3);
                        curl = 0.9f; poleUp = 0.7f * (1 - k3);
                    }
                    else
                    {
                        float k = sl < 0.35f ? smooth(sl / 0.35f) : 1 - smooth((sl - 0.35f) / 0.65f), side = i == 1 ? 1 : 0.35f;
                        tx = lerp(bs.x, sgn * 0.12f * L, k * side); ty = lerp(bs.y, shd.y + 0.05f * L, k * side); tz = lerp(bs.z, 0.95f * L, k * side); curl = 1;
                        if (i == 0) tz = lerp(bs.z, 0.35f * L, k);
                    }
                    plant = 0; snap = true;
                }
                else if (sl > 0 && monster && i != ws)
                {
                    tx = 0.45f * L * wm; ty = shd.y + 0.1f * L; tz = 0.45f * L; plant = 0; curl = 0.7f; poleUp = 0.4f;
                }
                else if (c.lungeT > 0) { tx = sgn * 0.3f * L; ty = shd.y + 0.05f * L; tz = 0.95f * L; plant = 0; curl = 0.2f; }
                else if (roarK > 0.05f) { tx = sgn * 0.75f * L; ty = shd.y + 0.45f * L; tz = 0.25f * L; plant = 0; curl = 0.6f + 0.3f * MathF.Sin(time * 20 + i); poleUp = 1; }
                else if (o.emote && i == 1) { tx = -0.38f * L + MathF.Sin(time * 11) * 0.16f * L; ty = shd.y + 0.55f * L; tz = 0.3f * L; plant = 0; poleUp = 1; }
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
                if (kn > 0 && hd.plant > 0.01f) { var pb = bones["Palm" + SIDES[i]]; pb.rot = pb.rot * Q.AxisX(KNUCKLE_ROT * kn * hd.plant * (1 - hd.wall)); }
                CurlFingers(i, hd.curl);
            }
            wrap.UpdateWorld();
        }
    }
}
