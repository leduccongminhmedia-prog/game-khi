// Bản 37: tự chụp màn hình để kiểm tra giao diện (không ảnh hưởng khi chơi bình thường).
// Chạy bản build với: -tdmshots <thư mục> [-tdmmobile] [-screen-width 1920 -screen-height 1080]
// Chụp: đăng nhập, menu, Chơi offline (+ bảng tuỳ chọn), tủ đồ (khỉ, vũ khí), cài đặt, cách chơi, nạp chuối,
// rồi vào từng map: màn chờ, giới thiệu vai, trong ván, tạm dừng. Xong thì tự thoát.
using System.Collections;
using System.IO;
using TDM.Core;
using UnityEngine;

namespace TDM.Client
{
    public partial class GameRunner
    {
        static string shotDir; static bool shotEn;
        static readonly System.Text.RegularExpressions.Regex VnRe = new System.Text.RegularExpressions.Regex("[ăâđêôơưàáảãạằắẳẵặầấẩẫậèéẻẽẹềếểễệìíỉĩịòóỏõọồốổỗộờớởỡợùúủũụừứửữựỳýỷỹỵĂÂĐÊÔƠƯ]");
        // bản 40: tiếng Anh: ghi chữ còn tiếng Việt (chữ đang hiện trên màn) vào con_tieng_viet.txt
        void VnLeft(string name)
        {
            if (!shotEn) return; var sb = new System.Text.StringBuilder();
            foreach (var t in FindObjectsByType<UnityEngine.UI.Text>(FindObjectsInactive.Exclude))
            {
                if (!t.isActiveAndEnabled || t.color.a < 0.05f || string.IsNullOrEmpty(t.text) || !VnRe.IsMatch(t.text)) continue;
                string path = t.name; var tr = t.transform.parent; for (int k = 0; k < 4 && tr; k++, tr = tr.parent) path = tr.name + "/" + path;
                sb.AppendLine(name + "\t" + path + "\t" + t.text.Replace("\n", " | "));
            }
            File.AppendAllText(Path.Combine(shotDir, "con_tieng_viet.txt"), sb.ToString());
        }
        static void ShotArgs()
        {
            var a = System.Environment.GetCommandLineArgs();
            for (int i = 0; i < a.Length; i++)
            {
                if (a[i] == "-tdmshots" && i + 1 < a.Length) shotDir = a[i + 1];
                if (a[i] == "-tdmmobile") Platform.forceMobile = true;
                if (a[i] == "-tdmen") shotEn = true; // bản 40: chụp bằng tiếng Anh và ghi mọi chữ tiếng Việt còn sót trên màn
            }
        }
        IEnumerator Shot(string name)
        {
            yield return new WaitForSecondsRealtime(0.6f);
            yield return Grab(name); VnLeft(name);
        }
        // bản 39b: chụp riêng từ một vị trí máy quay tự đặt (không qua CamRig, không có giao diện): cận cảnh tay cầm vũ khí
        IEnumerator GrabFrom(string name, Vector3 pos, Vector3 at, float fov)
        {
            yield return new WaitForEndOfFrame();
            var t = camera.transform; Vector3 p0 = t.position; Quaternion r0 = t.rotation; float f0 = camera.fieldOfView; var tt = camera.targetTexture; float n0 = camera.nearClipPlane;
            var rt = new RenderTexture(1280, 960, 24); t.position = pos; t.LookAt(at); camera.fieldOfView = fov; camera.nearClipPlane = 0.05f; camera.targetTexture = rt; camera.Render();
            var prev = RenderTexture.active; RenderTexture.active = rt; var tex = new Texture2D(rt.width, rt.height, TextureFormat.RGB24, false); tex.ReadPixels(new Rect(0, 0, rt.width, rt.height), 0, 0); tex.Apply(false);
            RenderTexture.active = prev; camera.targetTexture = tt; t.position = p0; t.rotation = r0; camera.fieldOfView = f0; camera.nearClipPlane = n0; rt.Release(); Destroy(rt);
            Directory.CreateDirectory(shotDir); File.WriteAllBytes(Path.Combine(shotDir, name + ".png"), tex.EncodeToPNG()); Destroy(tex);
        }
        // ghi vị trí máy quay, khung bao mô hình (toạ độ màn hình 0..1) để tìm vì sao mất chân
        void DumpView(string file, CharView v, string label)
        {
            var sb = new System.Text.StringBuilder(); var ct = camera.transform;
            sb.AppendLine($"{label}: cam {ct.position} fwd {ct.forward} fov {camera.fieldOfView:0.0} near {camera.nearClipPlane:0.00} rect {camera.rect}");
            if (v != null && v.root)
            {
                sb.AppendLine($"  root {v.root.transform.position} active {v.root.activeInHierarchy} scale {v.root.transform.lossyScale}");
                foreach (var r in v.root.GetComponentsInChildren<Renderer>(true))
                {
                    var b = r.bounds; var lo = camera.WorldToViewportPoint(b.min); var hi = camera.WorldToViewportPoint(b.max);
                    sb.AppendLine($"  {r.name} on {r.enabled && r.gameObject.activeInHierarchy} bounds y {b.min.y:0.00}..{b.max.y:0.00} center {b.center} vp y {lo.y:0.00}..{hi.y:0.00} mats {r.sharedMaterials.Length}");
                }
            }
            File.AppendAllText(Path.Combine(shotDir, file), sb.ToString());
        }
        // bản 44c: tìm vật che màn (mảng xanh trong suốt): mọi renderer đang thấy mà phủ lớn trên màn, hoặc trong suốt, hoặc sát máy quay
        void DumpCover(string label)
        {
            var sb = new System.Text.StringBuilder(); var ct = camera.transform; sb.AppendLine($"{label}: cam {ct.position} fwd {ct.forward}");
            foreach (var r in FindObjectsByType<Renderer>(FindObjectsInactive.Exclude))
            {
                if (!r || !r.enabled || !r.gameObject.activeInHierarchy || !r.isVisible) continue;
                var b = r.bounds; float d = Mathf.Sqrt(b.SqrDistance(ct.position));
                float x0 = 1, x1 = 0, y0 = 1, y1 = 0; int front = 0;
                for (int i = 0; i < 8; i++)
                {
                    var c = new Vector3((i & 1) == 0 ? b.min.x : b.max.x, (i & 2) == 0 ? b.min.y : b.max.y, (i & 4) == 0 ? b.min.z : b.max.z);
                    var v = camera.WorldToViewportPoint(c); if (v.z <= 0) continue; front++;
                    x0 = Mathf.Min(x0, v.x); x1 = Mathf.Max(x1, v.x); y0 = Mathf.Min(y0, v.y); y1 = Mathf.Max(y1, v.y);
                }
                float cov = front == 0 ? 0 : Mathf.Clamp01(Mathf.Min(x1, 1) - Mathf.Max(x0, 0)) * Mathf.Clamp01(Mathf.Min(y1, 1) - Mathf.Max(y0, 0));
                var m = r.sharedMaterial; int q = m ? m.renderQueue : 0; bool tr = q >= 2450;
                if (!(tr && cov > 0.05f) && !(d < 2.5f && cov > 0.2f)) continue;
                string col = m && m.HasProperty("_Color") ? ColorUtility.ToHtmlStringRGBA(m.GetColor("_Color")) : "-";
                var path = r.name; var t = r.transform.parent; for (int k = 0; k < 3 && t; k++, t = t.parent) path = t.name + "/" + path;
                sb.AppendLine($"  {path} mat {(m ? m.name : "-")} shader {(m ? m.shader.name : "-")} queue {q} color {col} dist {d:0.0} phu {cov:0.00} size {b.size}");
            }
            File.AppendAllText(Path.Combine(shotDir, "che_man.txt"), sb.ToString());
        }
        // chụp màn hình bằng ReadPixels (không cần module ScreenCapture)
        IEnumerator Grab(string name)
        {
            yield return new WaitForEndOfFrame();
            Directory.CreateDirectory(shotDir);
            var tex = new Texture2D(Screen.width, Screen.height, TextureFormat.RGB24, false);
            tex.ReadPixels(new Rect(0, 0, Screen.width, Screen.height), 0, 0); tex.Apply(false);
            File.WriteAllBytes(Path.Combine(shotDir, name + ".png"), tex.EncodeToPNG()); Destroy(tex);
        }
        IEnumerator ShotTour()
        {
            yield return new WaitForSecondsRealtime(2f);
            SetLang(shotEn ? "en" : "vi"); yield return new WaitForSecondsRealtime(0.5f); // bản 42: lượt thường luôn chụp tiếng Việt (trước giữ tiếng Anh từ lượt -tdmen)
            yield return Shot("01_dang_nhap");
            ui.CloseModal(); show.focus = "menu"; ui.Show("menu"); yield return Shot("02_menu");
            ui.OfflineModal(); yield return Shot("03_choi_offline");
            Ui.ShotOffMode("thoat"); ui.OfflineModal(); yield return new WaitForSecondsRealtime(0.6f); yield return Shot("03b_offline_tron_thoat"); Ui.ShotOffMode("song"); ui.OfflineModal(); // bản 43: mỗi chế độ một map
            // bản 40: mô hình con đang mặc thay cho ảnh poster
            Ui.ShotOffRole("mon"); ui.OfflineModal(); yield return new WaitForSecondsRealtime(1.0f); yield return Shot("03d_offline_quai");
            Ui.ShotOffRole("cub"); ui.OfflineModal(); yield return new WaitForSecondsRealtime(1.0f); yield return Shot("03e_offline_khi_con");
            Ui.ShotOffMode("vuot"); ui.OfflineModal(); yield return new WaitForSecondsRealtime(1.0f); yield return Shot("03f_offline_vuot_nuoc"); Ui.ShotOffMode("song"); // bản 42: Vượt nước không chọn vai / map
            Ui.ShotOffRole("mon"); ui.OfflineModal();
            ui.ShotOffMore(); yield return Shot("04_tuy_chon_them"); ui.CloseModal();
            ui.Show("shop"); yield return Shot("05_tu_do_khi");
            ui.ShotShopTab("vk"); yield return new WaitForSecondsRealtime(2.5f); yield return Shot("06_tu_do_vu_khi"); // bản 39b: chờ máy quay lướt xong sang quái
            ui.ShotShopTab("quai"); yield return new WaitForSecondsRealtime(2.5f); yield return Shot("06b_tu_do_quai");
            DumpView("tu_do.txt", show.mon, "06b quai"); DumpUi("06b_tu_do_quai_ui.txt");
            { var mp = Cv.P(show.mc.pos); yield return GrabFrom("06c_tu_do_quai_toan_than", mp + new Vector3(0, 1.4f, 0) + new Vector3(camera.transform.forward.x, 0, camera.transform.forward.z).normalized * -6.5f, mp + new Vector3(0, 1.2f, 0), 50); }
            ui.Show("settings"); yield return Shot("07_cai_dat");
            ui.from = "menu"; ui.Show("help"); yield return Shot("08_cach_choi");
            ui.Show("topup"); yield return Shot("09_nap_chuoi");
            ui.ShotLobby(); yield return Shot("09b_sanh_online"); // bản 41: sảnh mới với tài khoản giả
            ui.ShotProfile(); yield return Shot("09f_ho_so"); ui.CloseModal();
            // bản 40: màn Phòng chờ mới với phòng giả (không cần máy chủ), bảng Luật phòng, hỏi Rời phòng
            ui.ShotRoom(); yield return new WaitForSecondsRealtime(0.5f); yield return Shot("09c_phong_cho");
            ui.ShotRoomRules(); yield return Shot("09d_luat_phong"); ui.CloseModal();
            ui.ShotRoomLeave(); yield return Shot("09e_roi_phong"); ui.CloseModal();
            ui.ShotRoomEnd();
            // bản 43: ảnh chờ lúc mở game (dựng lại để chụp)
            BootSplash.Show(); BootSplash.Set(0.62f, L2("Đang nạp mô hình…", "Loading models…")); yield return new WaitForSecondsRealtime(0.3f); yield return Shot("00_anh_cho_mo_game"); yield return BootSplash.Hide();
            int n = 0;
            foreach (var (md, dmap, drole) in new[] { ("song", "xmas", "monkey"), ("thoat", "blackout", "monkey"), ("thoat", "blackout", "monster") })
            {
                var d = MapData.Find(dmap);
                n++; string tag = (10 + n * 4) + "_" + d.id;
                ui.Show("menu"); yield return null;
                StartTest(md, d.id, drole);
                yield return Grab(tag + "a_man_cho");
                float t = 0; while (state != St.Reveal && state != St.Play && t < 30) { t += Time.unscaledDeltaTime; yield return null; }
                yield return new WaitForSecondsRealtime(1.7f); // bản 42: chờ các phần màn Nhận vai hiện hết
                yield return Shot(tag + "b_gioi_thieu_vai"); DumpUi(tag + "b_ui.txt");
                t = 0; while (state != St.Play && t < 15) { t += Time.unscaledDeltaTime; yield return null; }
                yield return new WaitForSecondsRealtime(2.5f);
                yield return Shot(tag + "c_trong_van");
                if (n <= 2) { ui.ListOpen(!ui.ListIsOpen); yield return null; yield return Shot(tag + "c2_bang_nguoi_choi"); ui.ListOpen(!ui.ListIsOpen); } // bản 42: bảng Người chơi trạng thái còn lại
                yield return ExtraShots(tag, d);
                Pause(); yield return Shot(tag + "d_tam_dung");
                ToMenu(); yield return new WaitForSecondsRealtime(0.5f);
            }
            // bản 42: chế độ Vượt nước trên map Undertow: màn Nhận vai, trong ván, rơi xuống nước (cảnh báo), quái lao tới
            {
                string tag = "40_undertow";
                ui.Show("menu"); yield return null;
                StartTest("vuot", "undertow", "monkey");
                yield return Grab(tag + "a_man_cho");
                float t = 0; while (state != St.Reveal && state != St.Play && t < 30) { t += Time.unscaledDeltaTime; yield return null; }
                yield return new WaitForSecondsRealtime(1.7f);
                yield return Shot(tag + "b_gioi_thieu_vai");
                t = 0; while (state != St.Play && t < 15) { t += Time.unscaledDeltaTime; yield return null; }
                yield return new WaitForSecondsRealtime(3f);
                yield return Shot(tag + "c_trong_van");
                var p = G?.player;
                if (p != null && p.alive && !online)
                {
                    // bản 44: ném sỏi xuống nước: chụp lúc sỏi đang bay và lúc quái lao tới chỗ sỏi rơi
                    {
                        G.releaseT = 0; cam.yaw = Mathf.PI; cam.pitch = -0.15f; yield return new WaitForSecondsRealtime(0.3f);
                        var td = G.WaterThrowDir(p, new V3(0.15f, 0.25f, -1f).Normalized); cam.yaw = Mathf.Atan2(td.x, td.z); yield return null; G.TestThrow(p, td); int n0 = p.stones;
                        yield return new WaitForSecondsRealtime(0.25f); yield return Grab(tag + "c2_nem_soi");
                        float w2 = Time.realtimeSinceStartup; Char lm = null;
                        while (lm == null && Time.realtimeSinceStartup - w2 < 3) { foreach (var c in G.chars) if (c.monster && c.vLure != null) lm = c; yield return null; }
                        yield return new WaitForSecondsRealtime(0.6f); yield return Grab(tag + "c3_quai_toi_cho_soi");
                        System.IO.File.AppendAllText(Path.Combine(shotDir, "doc.txt"), $"nem soi: con {n0} vien, quai bi du {(lm != null ? lm.name : "khong")} ({G.lureWhy})\n");
                    }
                    // thả quái, đặt mình xuống nước và giữ yên (stunT) để thấy cảnh báo đếm giờ rồi cú lao của quái
                    G.releaseT = 0; p.pos = new V3(6.5f, -0.5f, -3.5f); p.vel = V3.Zero; p.vWetT = 0; p.vDoom = false; p.vFaced = false; foreach (var mm in G.chars) if (mm.monster) { mm.vRush = null; mm.vScare = false; mm.vFaceT = 0; } p.stunT = 2.5f; cam.yaw = Mathf.PI; cam.pitch = -0.2f;
                    yield return new WaitForSecondsRealtime(0.3f); yield return Grab(tag + "d_duoi_nuoc"); // Shot chờ 0,6 giây: quá 0,75 giây mất rồi
                    float w0 = Time.realtimeSinceStartup; while (p.vWetT < Game.VuotGrace + 0.08f && p.alive && Time.realtimeSinceStartup - w0 < 3) yield return null;
                    yield return Grab(tag + "e_quai_lao_toi");
                    { float w1 = Time.realtimeSinceStartup; while (cam.faceT <= 0 && p.alive && Time.realtimeSinceStartup - w1 < 3) yield return null; yield return new WaitForSecondsRealtime(0.45f); yield return Grab(tag + "e2_can_mat_quai"); } // bản 43d
                    // bản 43: cận cảnh hai quái dưới hồ (Underhollow, Cá Mập Khỉ)
                    yield return new WaitForSecondsRealtime(1.5f);
                    for (int qi = 0; qi < 2 && qi < G.chars.Count; qi++)
                    {
                        var q = G.chars[qi]; if (!q.monster) continue; var qp = Cv.P(q.pos); var qf = Cv.P(new V3(Mathf.Sin(q.yaw), 0, Mathf.Cos(q.yaw)));
                        yield return GrabFrom(tag + "f_quai_" + q.skin, qp + qf * 7f + Vector3.up * 4.5f, qp + Vector3.up * 1.4f, 55);
                    }
                }
                ToMenu(); yield return new WaitForSecondsRealtime(0.5f);
            }
            yield return new WaitForSecondsRealtime(1f);
            Application.Quit();
        }
        // bản 39: ghi mọi hình UI đang hiện (đường dẫn, loại, màu, ảnh, khung trên màn) để tìm ô lạ trên màn hình
        void DumpUi(string file)
        {
            var sb = new System.Text.StringBuilder(); var c = new Vector3[4];
            foreach (var g in FindObjectsByType<UnityEngine.UI.Graphic>(FindObjectsInactive.Exclude))
            {
                if (!g.isActiveAndEnabled || g.color.a < 0.05f) continue;
                var cv = g.canvas; if (!cv) continue; g.rectTransform.GetWorldCorners(c);
                Camera ccam = cv.renderMode == RenderMode.ScreenSpaceOverlay ? null : cv.worldCamera;
                Vector2 a0 = RectTransformUtility.WorldToScreenPoint(ccam, c[0]), a2 = RectTransformUtility.WorldToScreenPoint(ccam, c[2]);
                string path = g.name; var t = g.transform.parent; for (int k = 0; k < 6 && t; k++, t = t.parent) path = t.name + "/" + path;
                string spr = g is UnityEngine.UI.Image im && im.sprite ? im.sprite.name : g is UnityEngine.UI.RawImage ri && ri.texture ? "tex:" + ri.texture.name : g is UnityEngine.UI.Text tx ? "text:" + tx.text.Replace("\n", " ") : "-";
                sb.AppendLine($"{g.GetType().Name}\t{path}\t#{ColorUtility.ToHtmlStringRGBA(g.color)}\t{spr}\t[{a0.x:0},{Screen.height - a2.y:0} - {a2.x:0},{Screen.height - a0.y:0}]");
            }
            File.WriteAllText(Path.Combine(shotDir, file), sb.ToString());
        }
        // bản 39: chụp thêm trong ván: khu trên đầu cầu thang, chân cầu thang, đi vào đồ vật
        IEnumerator ExtraShots(string tag, MapData.Def d)
        {
            var p = G?.player; if (p == null || online) yield break;
            if (d.own) G.releaseT = 90; else if (G.releaseT > 0.05f) G.releaseT = 0.05f; // bản 43b: Mất Điện: giữ quái trong lồng tới cảnh cuối để chụp đủ // bản 39b: quái bị nhốt 12 giây đầu ván (đứng yên, tay bám song sắt): thả ra để thử đi / va đồ
            yield return new WaitForSecondsRealtime(0.2f);
            void Put(float x, float y, float z, float dx, float dz) { p.pos = new V3(x, y, z); p.vel = V3.Zero; p.climbing = false; cam.yaw = Mathf.Atan2(dx, dz); cam.pitch = -0.12f; }
            if (d.rooms.Length >= MapData.ROOM)
            {
                var r = d.rooms; int A = r[8] < 0.5f ? 0 : 1; float sg = r[9];
                float x = r[6] + (A == 0 ? sg * 3f : 0), z = r[7] + (A == 1 ? sg * 3f : 0);
                Put(x, r[4] + 0.05f, z, A == 0 ? sg : 0, A == 1 ? sg : 0); yield return new WaitForSecondsRealtime(1.2f); yield return Grab(tag + "e_khu_tren");
                Put(r[6] - (A == 0 ? sg * 3.5f : 0), r[4] + 0.05f, r[7] - (A == 1 ? sg * 3.5f : 0), A == 0 ? sg : 0, A == 1 ? sg : 0); yield return new WaitForSecondsRealtime(1.2f); yield return Grab(tag + "f_cua_khu");
            }
            if (d.stairs.Length >= MapData.STAIR)
            {
                var st = d.stairs; float cx = (st[0] + st[2]) / 2;
                bool lowA = st[5] > 0; float z0 = lowA ? st[1] - 2.5f : st[3] + 2.5f, dz = lowA ? 1 : -1;
                Put(cx, 0.05f, z0, 0, dz); yield return new WaitForSecondsRealtime(1.2f); yield return Grab(tag + "g_cau_thang"); DumpCover(tag + "g_cau_thang");
            }
            if (G.movers.Count > 0)
            {
                // bản 39b: chọn món có lối đi thẳng tới (không bị tường / bàn chắn giữa), đứng cách 3 m rồi đi vào
                Mover best = null; float bd = 1e9f, bdx = 0, bdz = 1; var W = G.world;
                foreach (var m in G.movers)
                {
                    if (!m.Tall || m.kind == 2 || m.p.y > 0.5f || W.InsideSolid(m.p + new V3(0, 0.3f, 0))) continue; // bỏ ghế nằm lọt gầm bàn
                    float dd = V3.Dist(m.p, p.pos); if (dd >= bd) continue;
                    for (int k = 0; k < 4; k++)
                    {
                        float ddx = k == 0 ? 0 : k == 1 ? 0 : k == 2 ? 1 : -1, ddz = k == 0 ? 1 : k == 1 ? -1 : 0;
                        var st0 = new V3(m.p.x - ddx * 3f, m.p.y + 0.05f, m.p.z - ddz * 3f); bool ok = !W.InsideSolid(st0 + new V3(0, 0.5f, 0));
                        for (float side = -0.5f; ok && side <= 0.51f; side += 0.5f)
                        { var o = new V3(ddz * side, 0.5f, -ddx * side); ok = W.Los(st0 + o, m.p + o + new V3(-ddx * 0.4f, 0, -ddz * 0.4f)); }
                        if (ok) { bd = dd; best = m; bdx = ddx; bdz = ddz; break; }
                    }
                }
                if (best != null)
                {
                    Put(best.p.x - bdx * 3f, best.p.y + 0.05f, best.p.z - bdz * 3f, bdx, bdz); yield return new WaitForSecondsRealtime(0.8f); yield return Grab(tag + "h_do_vat_truoc");
                    Controls.stick = new Vector2(0, 0.7f); yield return new WaitForSecondsRealtime(1.4f); Controls.stick = Vector2.zero;
                    yield return new WaitForSecondsRealtime(0.8f); yield return Grab(tag + "i_do_vat_sau");
                    System.IO.File.AppendAllText(Path.Combine(shotDir, "do_vat.txt"), $"{d.id}: kind {best.kind} fallen {best.fallen} st {best.st} moved {V3.Dist(best.p, best.home):0.00}\n");
                }
            }
            // bản 43: map Mất Điện: lồng quái đã mở, trạm điện, tủ, cổng nâng lên khi đủ điện
            if (d.own && !p.monster)
            {
                Put(-36, 6.05f, 19.5f, 0, 1); yield return new WaitForSecondsRealtime(1.0f); yield return Grab(tag + "l_tram_dien");
                Put(-21.5f, 6.05f, -10, -1, 0); yield return new WaitForSecondsRealtime(1.0f); yield return Grab(tag + "m_tu");
                Put(-43, 6.05f, 0, -1, 0); yield return new WaitForSecondsRealtime(0.8f); yield return Grab(tag + "n_cong_dong");
                G.ForceOpenExits(); yield return new WaitForSecondsRealtime(2.6f); yield return Grab(tag + "o_cong_mo");
                Put(-11, 0.05f, -3, 0, 1); Controls.stick = new Vector2(0, 0.8f); yield return new WaitForSecondsRealtime(2.5f); Controls.stick = Vector2.zero;
                yield return Grab(tag + "p_len_doc"); DumpCover(tag + "p_len_doc"); System.IO.File.AppendAllText(Path.Combine(shotDir, "doc.txt"), $"len doc: y {p.pos.y:0.00} z {p.pos.z:0.00} con song {p.alive}\n");
                G.releaseT = 0.05f; yield return new WaitForSecondsRealtime(1.6f);
                yield return GrabFrom(tag + "k_long_quai", Cv.P(new V3(0, 4.5f, 9.5f)), Cv.P(new V3(0, 1.2f, 0)), 60);
            }
            // bản 39b: cận cảnh tay cầm vũ khí của quái (nhìn chéo phía trước bên phải)
            if (p.monster)
            {
                float d0 = cam.dist, p0 = cam.pitch, y0 = p.yaw; Controls.stick = Vector2.zero;
                yield return new WaitForSecondsRealtime(1.0f);
                var b = Cv.P(p.pos); var fw = Cv.P(new V3(Mathf.Sin(p.yaw), 0, Mathf.Cos(p.yaw))); var rt = Vector3.Cross(Vector3.up, fw).normalized; var at = b + Vector3.up * 1.2f;
                // thử 4 vũ khí: cưa đĩa, dao phay (có xương), rìu, búa (tĩnh)
                string w0 = p.weap;
                foreach (var wn in new[] { "saw", "cleaver", "axe", "hammer" })
                {
                    p.weap = Catalog.WJoin(wn, "talons"); SwapView(p); yield return new WaitForSecondsRealtime(0.7f);
                    p.yaw = p.pyaw = y0; b = Cv.P(p.pos); at = b + Vector3.up * 1.2f;
                    yield return GrabFrom(tag + "j_" + wn + "_a", at + fw * 2.6f + rt * 1.3f + Vector3.up * 0.4f, at, 55);
                    yield return GrabFrom(tag + "j_" + wn + "_b", at + fw * 2.6f - rt * 1.3f + Vector3.up * 0.4f, at, 55);
                }
                p.weap = w0; SwapView(p);
                if (G.player != null) DumpView("tu_do.txt", null, tag + "j");
                cam.dist = d0; cam.pitch = p0; cam.yaw = y0;
            }
        }
    }
}
