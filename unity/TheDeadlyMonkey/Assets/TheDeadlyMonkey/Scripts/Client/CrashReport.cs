// Bản 15: báo lỗi tự động. Khi game gặp lỗi (exception), gửi câu báo lỗi + ngăn xếp gọi hàm + bản game + loại máy về máy chủ (POST /crash).
// Mỗi lỗi giống nhau chỉ gửi một lần mỗi lần mở game, tối đa 8 lỗi. Tắt được trong Cài đặt. Không lưu gì xuống máy.
// Lưu ý: lỗi làm sập hẳn ứng dụng ở tầng máy (native crash) thì mã C# không bắt được; muốn có thì dùng Unity Cloud Diagnostics hoặc Firebase Crashlytics.
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Networking;
using TDM.Core;

namespace TDM.Client
{
    public static class CrashReport
    {
        static bool on; static readonly HashSet<string> sent = new HashSet<string>(); static int count;
        public static void Init() { if (on) return; on = true; Application.logMessageReceived += OnLog; }
        // mã máy đã băm SHA-256 (không gửi mã gốc), dùng cho chống lạm dụng mã quà và giới thiệu bạn
        public static string DevHash()
        {
            try { var id = SystemInfo.deviceUniqueIdentifier; if (string.IsNullOrEmpty(id) || id == SystemInfo.unsupportedIdentifier) return null; using var sh = System.Security.Cryptography.SHA256.Create(); var b = sh.ComputeHash(System.Text.Encoding.UTF8.GetBytes("tdm:" + id)); return System.BitConverter.ToString(b, 0, 16).Replace("-", "").ToLowerInvariant(); }
            catch { return null; }
        }
        static void OnLog(string msg, string stack, LogType type)
        {
            if (type != LogType.Exception || !Prefs.crash || count >= 8 || Application.isEditor) return;
            var key = msg + "|" + (stack ?? "").Split('\n')[0]; if (!sent.Add(key)) return; count++;
            var http = Net.Http; if (string.IsNullOrEmpty(http)) return;
            var body = Json.Write(new JObj { ["ver"] = Application.version + "/p" + Proto.PROTO, ["plat"] = Application.platform.ToString() + " " + SystemInfo.operatingSystem, ["dev"] = SystemInfo.deviceModel, ["msg"] = msg, ["stack"] = stack });
            var rq = new UnityWebRequest(http + "/crash", "POST") { uploadHandler = new UploadHandlerRaw(System.Text.Encoding.UTF8.GetBytes(body)), downloadHandler = new DownloadHandlerBuffer(), timeout = 10 };
            rq.SetRequestHeader("Content-Type", "application/json");
            if (!string.IsNullOrEmpty(Net.token)) rq.SetRequestHeader("Authorization", "Bearer " + Net.token);
            var op = rq.SendWebRequest(); op.completed += _ => rq.Dispose();
        }
    }
}
