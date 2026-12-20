// Kết nối tới máy chủ online (WebSocket). Máy người chơi không lưu gì xuống ổ đĩa:
// mã phiên đăng nhập chỉ nằm trong bộ nhớ, tắt game là mất, mở lại thì đăng nhập lại.
// Địa chỉ máy chủ (bản 18): chỉ một chỗ, tệp Resources/server_address.txt.
// Mạng chạy ở luồng nền; mọi tin nhắn được đưa về luồng chính qua Pump() (GameRunner gọi mỗi khung hình).
using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.IO;
using System.Net.WebSockets;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using TDM.Core;
using UnityEngine;

namespace TDM.Client
{
    public static class Net
    {
        public static string url, token; public static bool ready, connecting, want; public static JObj user, save;
        public static string status = ""; public static float rtt;
        static ClientWebSocket ws; static CancellationTokenSource cts; static int gen;
        static int rid = 1; static readonly Dictionary<int, (Action<JObj> ok, Action<string> no, float until)> wait = new Dictionary<int, (Action<JObj>, Action<string>, float)>();
        static readonly Dictionary<string, List<Action<JObj>>> hs = new Dictionary<string, List<Action<JObj>>>();
        public static Action<byte[]> onVoice; public static Action onStatus;
        // từ luồng nền về luồng chính
        abstract class Msg { public int g; }
        class TextMsg : Msg { public string s; } class BinMsg : Msg { public byte[] b; } class OpenMsg : Msg { } class CloseMsg : Msg { public string why; }
        static readonly ConcurrentQueue<Msg> inq = new ConcurrentQueue<Msg>();
        // gửi đi: một hàng đợi, một luồng gửi (WebSocket chỉ cho một lệnh gửi một lúc)
        static readonly BlockingCollection<(byte[] b, bool bin)> outq = new BlockingCollection<(byte[], bool)>();
        static long pendingBytes; static Thread sender; static float tries, retryAt = -1;

        public static bool LoggedIn => user != null;
        public static long MyId => user != null ? (long)Json.Num(user.GetValueOrDefault("id")) : 0;
        public static string Group => user != null ? Json.S(user.GetValueOrDefault("group")) : null;
        public static bool Adult => Group == "adult";
        public static string Http => url == null ? null : url.Replace("wss://", "https://").Replace("ws://", "http://").Replace("/ws", "");

        // bản 37: bỏ hết hàm nghe tin của lần chạy trước. Unity có thể giữ nguyên biến static giữa hai lần bấm Play
        // (tắt "Reload Domain"), khi đó tin "vào trận" còn gọi vào giao diện cũ đã bị huỷ -> MissingReferenceException.
        public static void Off() { hs.Clear(); onStatus = null; onVoice = null; wait.Clear(); }
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)] static void ResetStatics() => Off();
        public static void On(string t, Action<JObj> f) { if (!hs.TryGetValue(t, out var l)) hs[t] = l = new List<Action<JObj>>(); l.Add(f); }
        static void Emit(string t, JObj m) { if (hs.TryGetValue(t, out var l)) foreach (var f in l.ToArray()) { try { f(m); } catch (Exception e) { Debug.LogException(e); } } }

        // bản 18: một địa chỉ máy chủ cố định, đọc từ Assets/TheDeadlyMonkey/Resources/server_address.txt (đóng gói vào game,
        // chạy được cả trên Android / iOS). Không còn ô nhập máy chủ trong game.
        public static string LoadUrl()
        {
            if (url != null) return url;
            string u = null;
            try
            {
                var ta = Resources.Load<TextAsset>("server_address");
                if (ta != null) foreach (var line in ta.text.Split('\n')) { var s = line.Trim(); if (s.Length > 0 && !s.StartsWith("#")) { u = s; break; } }
            }
            catch { }
            url = Norm(u ?? "ws://127.0.0.1:8787"); return url;
        }
        public static string Norm(string u)
        {
            u = (u ?? "").Trim();
            if (u.StartsWith("https://")) u = "wss://" + u.Substring(8); else if (u.StartsWith("http://")) u = "ws://" + u.Substring(7);
            else if (!u.StartsWith("ws://") && !u.StartsWith("wss://")) u = "ws://" + u;
            u = u.TrimEnd('/'); if (!u.EndsWith("/ws")) u += "/ws"; return u;
        }
        public static void SetUrl(string u) { url = Norm(u); Close(); Connect(); }

        public static void Connect()
        {
            want = true; LoadUrl();
            if (ws != null || connecting) return;
            connecting = true; ready = false; status = "connecting"; onStatus?.Invoke();
            int g = ++gen; var c = new ClientWebSocket(); c.Options.KeepAliveInterval = TimeSpan.FromSeconds(15);
            ws = c; cts = new CancellationTokenSource(); var tok = cts.Token; string target = url;
            if (sender == null) { sender = new Thread(SendLoop) { IsBackground = true, Name = "net-send" }; sender.Start(); }
            Task.Run(async () =>
            {
                try
                {
                    using (var to = CancellationTokenSource.CreateLinkedTokenSource(tok)) { to.CancelAfter(10000); await c.ConnectAsync(new Uri(target), to.Token); }
                    inq.Enqueue(new OpenMsg { g = g });
                    var buf = new byte[64 * 1024]; var ms = new MemoryStream();
                    while (c.State == WebSocketState.Open && !tok.IsCancellationRequested)
                    {
                        var r = await c.ReceiveAsync(new ArraySegment<byte>(buf), tok);
                        if (r.MessageType == WebSocketMessageType.Close) break;
                        ms.Write(buf, 0, r.Count);
                        if (ms.Length > 4 * 1024 * 1024) break;
                        if (!r.EndOfMessage) continue;
                        var data = ms.ToArray(); ms.SetLength(0);
                        if (r.MessageType == WebSocketMessageType.Binary) inq.Enqueue(new BinMsg { g = g, b = data });
                        else inq.Enqueue(new TextMsg { g = g, s = Encoding.UTF8.GetString(data) });
                    }
                    string why = c.CloseStatus == (WebSocketCloseStatus)4029 ? "Quá nhiều kết nối từ máy này, hãy thử lại sau." : c.CloseStatus == (WebSocketCloseStatus)4008 ? "Bạn đã bị ngắt kết nối vì gửi dữ liệu lạ." : null;
                    inq.Enqueue(new CloseMsg { g = g, why = why });
                }
                catch (Exception e) { inq.Enqueue(new CloseMsg { g = g, why = tok.IsCancellationRequested ? null : "Không kết nối được máy chủ (" + Short(e) + ")." }); }
            });
        }
        static string Short(Exception e) { var m = (e.InnerException ?? e).Message; return m.Length > 80 ? m.Substring(0, 80) : m; }
        public static void Close()
        {
            want = false; gen++;
            try { cts?.Cancel(); } catch { }
            var c = ws; ws = null; connecting = false; ready = false;
            if (c != null) Task.Run(async () => { try { if (c.State == WebSocketState.Open) await c.CloseAsync(WebSocketCloseStatus.NormalClosure, "", CancellationToken.None); } catch { } c.Dispose(); });
            FailAll("Mất kết nối tới máy chủ.");
        }
        static void FailAll(string why) { var l = new List<(Action<JObj> ok, Action<string> no, float until)>(wait.Values); wait.Clear(); foreach (var w in l) try { w.no?.Invoke(why); } catch (Exception e) { Debug.LogException(e); } }

        static void SendLoop()
        {
            foreach (var (b, bin) in outq.GetConsumingEnumerable())
            {
                Interlocked.Add(ref pendingBytes, -b.Length);
                var c = ws; if (c == null || c.State != WebSocketState.Open) continue;
                try { c.SendAsync(new ArraySegment<byte>(b), bin ? WebSocketMessageType.Binary : WebSocketMessageType.Text, true, CancellationToken.None).Wait(10000); } catch { }
            }
        }
        static void Out(byte[] b, bool bin) { if (Interlocked.Read(ref pendingBytes) > 256 * 1024) return; Interlocked.Add(ref pendingBytes, b.Length); outq.Add((b, bin)); }
        public static void Send(JObj o) { if (ready || o.GetValueOrDefault("t") as string == "hello") Out(Encoding.UTF8.GetBytes(Json.Write(o)), false); }
        public static void SendBin(byte[] b) { if (ready) Out(b, true); }

        // hỏi máy chủ và chờ trả lời (gọi lại ở luồng chính)
        public static void Req(string t, JObj o, Action<JObj> ok, Action<string> no = null)
        {
            o = o ?? new JObj(); o["t"] = t;
            if (ws == null || (!ready && t != "hello")) { no?.Invoke(I18n.T("Chưa kết nối được máy chủ.")); return; }
            int id = rid++; o["rid"] = id; wait[id] = (ok, no, Time.unscaledTime + 10);
            Out(Encoding.UTF8.GetBytes(Json.Write(o)), false);
        }

        static float pingT;
        public static void Pump()
        {
            while (inq.TryDequeue(out var m))
            {
                if (m.g != gen) continue;
                if (m is OpenMsg) OnOpen();
                else if (m is TextMsg tm) OnText(tm.s);
                else if (m is BinMsg bm) { try { onVoice?.Invoke(bm.b); } catch (Exception e) { Debug.LogException(e); } }
                else if (m is CloseMsg cm) OnClose(cm.why);
            }
            float now = Time.unscaledTime;
            if (wait.Count > 0)
            {
                List<int> late = null; foreach (var kv in wait) if (now > kv.Value.until) (late ??= new List<int>()).Add(kv.Key);
                if (late != null) foreach (var id in late) { var w = wait[id]; wait.Remove(id); w.no?.Invoke(I18n.T("Máy chủ không trả lời.")); }
            }
            if (ready && now > pingT) { pingT = now + 5; Send(new JObj("ping") { ["c"] = (double)now * 1000 }); }
            if (want && ws == null && !connecting && retryAt >= 0 && now >= retryAt) { retryAt = -1; Connect(); }
        }
        static void OnOpen()
        {
            connecting = false; tries = 0;
            var h = new JObj { ["proto"] = Proto.PROTO }; if (token != null) h["token"] = token; if (dev != null) h["dev"] = dev;
            ready = true; // cho phép gửi hello
            Req("hello", h, r =>
            {
                if (r.GetValueOrDefault("banned") is string b) { token = null; status = b; }
                else status = "ok";
                user = r.GetValueOrDefault("user") as JObj; save = r.GetValueOrDefault("save") as JObj; news = r.GetValueOrDefault("news") as JObj ?? news;
                lastHello = r; if (r.GetValueOrDefault("region") is JObj rg) region = rg; mailOn = Json.B(r.GetValueOrDefault("mail")) || mailOn;
                if (r.GetValueOrDefault("content") is JObj ct) Content.ApplyObj(ct); // bản 14: giá, đồ, thời gian chế độ theo máy chủ
                if (user == null) token = null;
                onStatus?.Invoke();
                var me = new JObj { ["user"] = user, ["save"] = save, ["hello"] = true }; Emit("me", me);
            }, err => { status = err; ready = false; onStatus?.Invoke(); });
        }
        static void OnText(string s)
        {
            if (!Json.TryParse(s, out var o) || !(o is JObj m)) return;
            var t = Json.S(m.GetValueOrDefault("t"));
            if (t == "res")
            {
                int id = Json.I(m.GetValueOrDefault("rid"));
                if (wait.TryGetValue(id, out var w)) { wait.Remove(id); if (Json.B(m.GetValueOrDefault("ok"))) w.ok?.Invoke(m); else w.no?.Invoke(Json.S(m.GetValueOrDefault("err")) ?? "Lỗi"); }
                return;
            }
            if (t == "pong") { rtt = Time.unscaledTime * 1000 - Json.F(m.GetValueOrDefault("c")); return; }
            if (t == "me") user = m.GetValueOrDefault("user") as JObj ?? user;
            if (t == "news") news = m.GetValueOrDefault("news") as JObj ?? news;
            if (t == "play") { play = m; if (m.GetValueOrDefault("region") is JObj rg) region = rg; }
            if (t == "kicked") { want = false; token = null; }
            if (t != null) Emit(t, m);
        }
        static void OnClose(string why)
        {
            var c = ws; ws = null; connecting = false; ready = false; c?.Dispose();
            status = why ?? "Mất kết nối tới máy chủ."; onStatus?.Invoke();
            FailAll("Mất kết nối tới máy chủ.");
            Emit("closed", new JObj());
            if (want) { retryAt = Time.unscaledTime + Mathf.Min(15, Mathf.Pow(2, tries++)); }
        }

        // câu trả lời có "user"/"save" mới (vd. mua đồ ở cửa hàng): cập nhật và báo cho giao diện
        // bản 14: thông báo của quản trị và sự kiện chuối (máy chủ gửi khi vào và khi đổi)
        public static JObj news;
        public static string NewsText => news != null ? news.GetValueOrDefault("text") as string : null;
        public static double EventMult => news != null && news.GetValueOrDefault("mult") is double d ? d : 1;
        public static void TakeMe(JObj r)
        {
            if (r.GetValueOrDefault("user") is JObj u) user = u; if (r.GetValueOrDefault("save") is JObj s) save = s;
            Emit("me", new JObj { ["user"] = user, ["save"] = save });
        }
        // ---------------- tài khoản
        static void TakeAuth(JObj r)
        {
            token = r.GetValueOrDefault("token") as string ?? token; user = r.GetValueOrDefault("user") as JObj; save = r.GetValueOrDefault("save") as JObj; news = r.GetValueOrDefault("news") as JObj ?? news;
            Emit("me", new JObj { ["user"] = user, ["save"] = save });
        }
        public static void Login(string username, string password, Action<JObj> ok, Action<string> no) =>
            Req("login", new JObj { ["username"] = username, ["password"] = password }, r => { TakeAuth(r); ok?.Invoke(r); }, no);
        public static void Register(JObj o, Action<JObj> ok, Action<string> no) { if (BetaCode.Length > 0) o["beta"] = BetaCode; Req("register", o, r => { TakeAuth(r); ok?.Invoke(r); }, BetaNo(no)); }
        // bản 26: bản chơi thử kín: máy chủ đòi mã mời khi tạo tài khoản mới (lỗi bắt đầu bằng "BETA:")
        public static string BetaCode = ""; public static Action OnBetaNeeded;
        static Action<string> BetaNo(Action<string> no) => e => { if (e != null && e.StartsWith("BETA:")) { e = e.Substring(5).Trim(); OnBetaNeeded?.Invoke(); } no?.Invoke(e); };
        public static void Logout(Action done)
        {
            Req("logout", new JObj { ["token"] = token }, _ => Fin(), _ => Fin());
            void Fin() { Forget(); done?.Invoke(); }
        }
        // xoá phiên trong bộ nhớ (sau khi đăng xuất hoặc xoá tài khoản)
        public static void Forget() { token = null; user = null; save = null; play = null; Emit("me", new JObj { ["user"] = null }); }

        // ---------------- bản 15: tài khoản khách, điều khoản, vùng phát hành, giờ chơi
        public static JObj region, play, lastHello; public static bool mailOn; public static string dev; // dev: mã máy đã băm (chống dùng mã quà / giới thiệu nhiều lần trên một máy)
        public static bool Guest => user != null && Json.B(user.GetValueOrDefault("guest"));
        public static bool NeedTerms => user != null && Json.I(user.GetValueOrDefault("terms")) < Proto.TERMS_VER;
        public static string AgeLabel => region != null && region.GetValueOrDefault("label") is string l ? l : "18+";
        public static bool RegionLowGore => region != null && Json.B(region.GetValueOrDefault("lowGore"));
        public static bool PlayLimited => play != null && Json.B(play.GetValueOrDefault("limited"));
        public static int PlayLeft => play != null ? Json.I(play.GetValueOrDefault("left"), -1) : -1;
        public static void Guest_(string dob, JObj save, Action<JObj> ok, Action<string> no) => Req("guest", new JObj { ["dob"] = dob, ["save"] = save, ["beta"] = BetaCode.Length > 0 ? BetaCode : null }, r => { TakeAuth(r); ok?.Invoke(r); }, BetaNo(no));
        public static void AcceptTerms(Action<JObj> ok, Action<string> no) => Req("terms.accept", new JObj { ["ver"] = (double)Proto.TERMS_VER }, r => { TakeMe(r); ok?.Invoke(r); }, no);
        public static void Upgrade(JObj o, Action<JObj> ok, Action<string> no) => Req("guest.upgrade", o, r => { token = r.GetValueOrDefault("token") as string ?? token; TakeMe(r); ok?.Invoke(r); }, no);
    }
}
