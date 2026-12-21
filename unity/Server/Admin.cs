// Công cụ quản trị chạy trên máy chủ (không mở ra mạng). Dùng cùng DATA_DIR với máy chủ.
using TDM.Core;

namespace TDM.Server;

public static class Admin
{
    static string dataDirOf(Db db) => db.Dir;
    public static void Run(Db db, string[] a)
    {
        string cmd = a.Length > 0 ? a[0] : "", arg = a.Length > 1 ? a[1] : "";
        UserRow User(string n) { var r = db.UserByName((n ?? "").ToLowerInvariant()); if (r == null) { Console.Error.WriteLine("Không có tài khoản: " + n); Environment.Exit(1); } return r; }
        string When(long t) => DateTimeOffset.FromUnixTimeMilliseconds(t).UtcDateTime.ToString("yyyy-MM-dd HH:mm");
        switch (cmd)
        {
            // bản 35: dòng cho tệp Resources/admin_offline.txt của game (admin đăng nhập được khi máy chủ tắt). Chỉ chứa mã băm, không chứa mật khẩu.
            case "offline-hash":
                {
                    if (a.Length < 3 || a[2].Length < 8) { Console.Error.WriteLine("Cách dùng: TdmServer admin offline-hash <tên> <mật khẩu 8+ ký tự>"); Environment.Exit(1); }
                    Console.WriteLine(arg.ToLowerInvariant() + ":" + Auth.HashPassword(a[2]));
                    break;
                }
            // bản 43e: xuất mã băm của mọi admin ra tệp (mặc định DATA_DIR/admin_offline.txt), chép vào Assets/TheDeadlyMonkey/Resources/ của game
            case "offline-export":
                {
                    var lines = db.AdminOfflineLines(); if (lines.Count == 0) { Console.Error.WriteLine("Chưa có tài khoản admin nào."); Environment.Exit(1); }
                    var f = a.Length > 1 ? a[1] : Path.Combine(db.Dir, "admin_offline.txt");
                    File.WriteAllText(f, "# admin đăng nhập khi máy chủ tắt (chỉ mã băm, không có mật khẩu)\n" + string.Join("\n", lines) + "\n");
                    Console.WriteLine("Đã ghi " + lines.Count + " admin vào " + f); break;
                }
            case "reports": { var rows = db.ReportsOpen(); if (rows.Count == 0) Console.WriteLine("Không có báo cáo mới."); foreach (var r in rows) Console.WriteLine(r); break; }
            case "done": db.HandleReport(long.Parse(arg)); Console.WriteLine("Đã đánh dấu #" + arg); break;
            case "user":
                {
                    var r = User(arg); var age = Proto.AgeOf(r.dob);
                    Console.WriteLine($"id {r.id}, tên {r.username}, hiển thị {r.display}, tuổi {age} ({Proto.AgeGroup(age)}), chuối {r.coins}, ván {r.games}, thắng {r.wins}, khoá {(r.banned ? "có: " + r.banReason : "không")}, tạo {When(r.created)}");
                    break;
                }
            case "ban": { var r = User(arg); db.Ban(r.id, a.Length > 2 ? string.Join(" ", a.Skip(2)) : "vi phạm luật chơi"); db.DelSessionsOf(r.id); Console.WriteLine("Đã khoá " + r.username); break; }
            // bản 15: khoá có thời hạn, xem lỗi game, sao lưu ngay
            case "ban-days":
                {
                    var r = User(arg); double d = a.Length > 2 ? double.Parse(a[2], System.Globalization.CultureInfo.InvariantCulture) : 1;
                    db.Ban(r.id, a.Length > 3 ? string.Join(" ", a.Skip(3)) : "vi phạm luật chơi", DateTimeOffset.UtcNow.ToUnixTimeMilliseconds() + (long)(d * 86_400_000)); db.DelSessionsOf(r.id);
                    Console.WriteLine($"Đã khoá {r.username} trong {d} ngày"); break;
                }
            case "crashes": { var rows = db.Crashes(30); if (rows.Count == 0) Console.WriteLine("Chưa có lỗi nào."); foreach (var x in rows) Console.WriteLine($"x{x.n} ({x.users} người) bản {x.ver} {x.platform}, lần cuối {When(x.last)}\n  {x.msg}\n  {string.Join("\n  ", x.stack.Split('\n').Take(4))}"); break; }
            case "backup": { Hub.DataDir = dataDirOf(db); var hub = new Hub(db); Console.WriteLine("Đã sao lưu: " + hub.Backup()); break; }
            case "unban": { var r = User(arg); db.Unban(r.id); Console.WriteLine("Đã mở khoá " + r.username); break; }
            case "clear-avatar": { var r = User(arg); db.ClearAvatar(r.id); Console.WriteLine("Đã xoá ảnh của " + r.username); break; }
            case "stats":
                Console.WriteLine($"tài khoản {db.Scalar("SELECT COUNT(*) FROM users")}, bị khoá {db.Scalar("SELECT COUNT(*) FROM users WHERE banned = 1")}, phiên {db.Scalar("SELECT COUNT(*) FROM sessions")}, báo cáo chưa xử lý {db.Scalar("SELECT COUNT(*) FROM reports WHERE handled = 0")}");
                break;
            case "give": { var r = User(arg); long n = a.Length > 2 ? long.Parse(a[2]) : 0; db.AddBal(r.id, n); Console.WriteLine($"Đã cộng {n} chuối vào ví {r.username} (còn {db.UserById(r.id).bal})"); break; }
            case "set-pass":
                {
                    var r = User(arg); if (a.Length < 3 || a[2].Length < 8) { Console.Error.WriteLine("Mật khẩu ít nhất 8 ký tự."); Environment.Exit(1); }
                    db.SetPass(r.id, Auth.HashPassword(a[2])); db.DelSessionsOf(r.id); Console.WriteLine("Đã đổi mật khẩu " + r.username + " (các phiên cũ đã bị đăng xuất)"); break;
                }
            case "make-admin": { var r = User(arg); db.SetRole(r.id, "admin"); Console.WriteLine(r.username + " giờ là admin"); break; }
            case "remove-admin": { var r = User(arg); db.SetRole(r.id, ""); db.DelSessionsOf(r.id); Console.WriteLine(r.username + " không còn là admin"); break; }
            // bản 14: thông báo, sự kiện, mùa giải (máy chủ đang chạy sẽ thấy khi người chơi vào lại hoặc gọi lệnh trong game)
            case "announce": db.SetMeta("announce", a.Length > 1 ? string.Join(" ", a.Skip(1)) : null); Console.WriteLine(a.Length > 1 ? "Đã đặt thông báo." : "Đã gỡ thông báo."); break;
            case "event":
                {
                    double mu = a.Length > 1 ? double.Parse(a[1], System.Globalization.CultureInfo.InvariantCulture) : 1, h = a.Length > 2 ? double.Parse(a[2], System.Globalization.CultureInfo.InvariantCulture) : 0;
                    if (mu <= 1 || h <= 0) { db.SetMeta("event_mult", null); db.SetMeta("event_until", null); Console.WriteLine("Đã tắt sự kiện."); break; }
                    db.SetMeta("event_mult", Math.Min(mu, 3).ToString(System.Globalization.CultureInfo.InvariantCulture)); db.SetMeta("event_until", (DateTimeOffset.UtcNow.ToUnixTimeMilliseconds() + (long)(Math.Min(h, 168) * 3_600_000)).ToString());
                    Console.WriteLine($"Sự kiện chuối x{Math.Min(mu, 3)} trong {Math.Min(h, 168)} giờ."); break;
                }
            case "season": { var hub = new Hub(db); Console.WriteLine($"Đã kết thúc mùa, {hub.EndSeason()} người nhận quà."); break; }
            default: Console.WriteLine("Lệnh: admin reports | ban-days <tên> <số ngày> [lý do] | crashes | backup | | done <mã> | user <tên> | ban <tên> [lý do] | unban <tên> | clear-avatar <tên> | stats | give <tên> <chuối> | set-pass <tên> <mật khẩu> | make-admin <tên> | remove-admin <tên> | announce [nội dung] | event <hệ số 1-3> <giờ> | season"); break;
        }
        db.Dispose();
    }
}
