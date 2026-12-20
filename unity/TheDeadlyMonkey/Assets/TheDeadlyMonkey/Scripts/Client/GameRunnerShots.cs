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
        static string shotDir;
        static void ShotArgs()
        {
            var a = System.Environment.GetCommandLineArgs();
            for (int i = 0; i < a.Length; i++)
            {
                if (a[i] == "-tdmshots" && i + 1 < a.Length) shotDir = a[i + 1];
                if (a[i] == "-tdmmobile") Platform.forceMobile = true;
            }
        }
        IEnumerator Shot(string name)
        {
            yield return new WaitForSecondsRealtime(0.6f);
            yield return Grab(name);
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
            yield return Shot("01_dang_nhap");
            ui.CloseModal(); show.focus = "menu"; ui.Show("menu"); yield return Shot("02_menu");
            ui.OfflineModal(); yield return Shot("03_choi_offline");
            ui.ShotOffMore(); yield return Shot("04_tuy_chon_them"); ui.CloseModal();
            ui.Show("shop"); yield return Shot("05_tu_do_khi");
            ui.ShotShopTab("vk"); yield return Shot("06_tu_do_vu_khi");
            ui.Show("settings"); yield return Shot("07_cai_dat");
            ui.from = "menu"; ui.Show("help"); yield return Shot("08_cach_choi");
            ui.Show("topup"); yield return Shot("09_nap_chuoi");
            int n = 0;
            foreach (var d in MapData.All)
            {
                n++; string tag = (10 + n * 4) + "_" + d.id;
                ui.Show("menu"); yield return null;
                StartTest(n % 2 == 0 ? "song" : n % 3 == 0 ? "thoat" : "song", d.id, n % 2 == 0 ? "monster" : "monkey");
                yield return Grab(tag + "a_man_cho");
                float t = 0; while (state != St.Reveal && state != St.Play && t < 30) { t += Time.unscaledDeltaTime; yield return null; }
                yield return Shot(tag + "b_gioi_thieu_vai");
                t = 0; while (state != St.Play && t < 15) { t += Time.unscaledDeltaTime; yield return null; }
                yield return new WaitForSecondsRealtime(2.5f);
                yield return Shot(tag + "c_trong_van");
                Pause(); yield return Shot(tag + "d_tam_dung");
                ToMenu(); yield return new WaitForSecondsRealtime(0.5f);
            }
            yield return new WaitForSecondsRealtime(1f);
            Application.Quit();
        }
    }
}
