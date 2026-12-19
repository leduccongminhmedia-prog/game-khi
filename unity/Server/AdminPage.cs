// Bản 15: trang quản trị trên trình duyệt: http(s)://<máy chủ>/admin. Đăng nhập bằng tài khoản admin.
// Mã phiên chỉ giữ trong bộ nhớ của trang (tải lại trang là phải đăng nhập lại). Mọi chữ hiện ra đều qua textContent.
namespace TDM.Server;

public static class AdminPage
{
    public static readonly string Html = """
<!doctype html><html lang="vi"><head><meta charset="utf-8"><meta name="viewport" content="width=device-width,initial-scale=1">
<title>The Deadly Monkey · Quản trị</title>
<style>
:root{--bg:#120c0a;--card:#1f1512;--line:#3a2a24;--tx:#f1e6dc;--mut:#a8968a;--red:#c8372d;--ok:#5fa86b;--warn:#d9a441}
*{box-sizing:border-box}body{margin:0;background:var(--bg);color:var(--tx);font:15px/1.45 system-ui,Segoe UI,Roboto,sans-serif}
header{display:flex;gap:12px;align-items:center;padding:14px 18px;border-bottom:1px solid var(--line);position:sticky;top:0;background:var(--bg)}
header b{font-size:18px;letter-spacing:.5px}header span{color:var(--mut);font-size:13px}
nav{display:flex;gap:6px;flex-wrap:wrap;margin-left:auto}button,input,select{font:inherit;color:var(--tx);background:#2a1d19;border:1px solid var(--line);border-radius:8px;padding:7px 11px}
button{cursor:pointer}button:hover{border-color:#6b4c40}button.on{background:var(--red);border-color:var(--red)}button.red{border-color:var(--red);color:#ffb3aa}button.ok{border-color:var(--ok);color:#b7e6c0}
main{max-width:1000px;margin:0 auto;padding:18px}.card{background:var(--card);border:1px solid var(--line);border-radius:12px;padding:14px 16px;margin-bottom:12px}
.row{display:flex;gap:8px;flex-wrap:wrap;align-items:center}.mut{color:var(--mut);font-size:13px}.tag{display:inline-block;padding:1px 8px;border-radius:99px;background:#33241f;font-size:12px;margin-right:4px}
.chat{margin-top:8px;padding:8px 10px;background:#160f0d;border-radius:8px;font-size:13px;max-height:180px;overflow:auto}.chat div{margin:2px 0}.hl{color:#ffb3aa}
pre{white-space:pre-wrap;word-break:break-word;font-size:12px;color:var(--mut);margin:6px 0 0}#msg{position:fixed;bottom:16px;left:50%;transform:translateX(-50%);background:#2a1d19;border:1px solid var(--line);padding:9px 16px;border-radius:10px;display:none}
.grid{display:grid;grid-template-columns:repeat(auto-fit,minmax(150px,1fr));gap:10px}.big{font-size:26px;font-weight:700}
#login{max-width:360px;margin:12vh auto}#login input{width:100%;margin:6px 0}
</style></head><body>
<div id="login" class="card"><b>Quản trị The Deadly Monkey</b><p class="mut">Đăng nhập bằng tài khoản admin. Chỉ dùng trang này qua https khi máy chủ ở trên mạng.</p>
<input id="u" placeholder="Tên đăng nhập" autocomplete="username"><input id="p" type="password" placeholder="Mật khẩu" autocomplete="current-password">
<div class="row"><button class="on" id="go">Đăng nhập</button><span id="lerr" class="mut"></span></div></div>
<div id="app" style="display:none"><header><b>Quản trị</b><span id="who"></span>
<nav><button data-t="dash" class="on">Tổng quan</button><button data-t="rep">Báo cáo</button><button data-t="old">Đã xử lý</button><button data-t="usr">Người chơi</button><button data-t="crash">Lỗi game</button><button data-t="code">Mã quà</button><button data-t="ops">Bảo trì · thông báo</button><button data-t="srv">Máy chủ</button><button data-t="beta">Chơi thử kín · FPS</button><button id="out">Thoát</button></nav></header>
<main id="main"></main></div><div id="msg"></div>
<script>
const $=s=>document.querySelector(s);let ws,rid=1,wait={},token=null,tab="rep";
function el(t,p,...k){const e=document.createElement(t);if(p)for(const[a,b]of Object.entries(p)){if(a=="text")e.textContent=b;else if(a=="on")e.onclick=b;else e.setAttribute(a,b)}for(const c of k)if(c!=null)e.append(c);return e}
function toast(s){const m=$("#msg");m.textContent=s;m.style.display="block";clearTimeout(m.t);m.t=setTimeout(()=>m.style.display="none",3500)}
function when(t){return t?new Date(t).toLocaleString("vi-VN"):"–"}
function call(t,o={}){return new Promise((ok,bad)=>{const id=rid++;wait[id]={ok,bad};ws.send(JSON.stringify(Object.assign({t,rid:id},o)))}).catch(e=>{toast(e);throw e})}
function connect(){return new Promise((ok,bad)=>{ws=new WebSocket((location.protocol=="https:"?"wss://":"ws://")+location.host+"/ws");
ws.onmessage=e=>{let m;try{m=JSON.parse(e.data)}catch{return}if(m.t=="res"&&wait[m.rid]){const w=wait[m.rid];delete wait[m.rid];m.ok?w.ok(m):w.bad(m.err)}else if(m.t=="kicked"){toast(m.reason)}};
ws.onopen=()=>call("hello",{proto:PROTO}).then(ok,bad);ws.onclose=()=>{if(token){toast("Mất kết nối, hãy đăng nhập lại.");token=null;$("#app").style.display="none";$("#login").style.display="block"}}})}
const PROTO=__PROTO__;
$("#go").onclick=async()=>{$("#lerr").textContent="";try{await connect();const r=await call("login",{username:$("#u").value.trim().toLowerCase(),password:$("#p").value,web:true});token=r.token;$("#p").value="";$("#who").textContent=r.user.display+" ("+r.user.username+")";$("#login").style.display="none";$("#app").style.display="block";show("dash")}catch(e){$("#lerr").textContent=e||"Không kết nối được."}};
$("#p").onkeydown=e=>{if(e.key=="Enter")$("#go").click()};
$("#out").onclick=()=>{call("logout",{token}).finally(()=>{token=null;ws.close();location.reload()})};
document.querySelectorAll("nav button[data-t]").forEach(b=>b.onclick=()=>show(b.dataset.t));
function show(t){tab=t;document.querySelectorAll("nav button[data-t]").forEach(b=>b.classList.toggle("on",b.dataset.t==t));const m=$("#main");m.textContent="";({dash,rep:()=>reports(false),old:()=>reports(true),usr:users,crash:crashes,code:codes,ops,srv:server,beta})[t]()}
const RS={chat:"Chat",voice:"Voice",name:"Tên",avatar:"Ảnh đại diện",cheat:"Gian lận",other:"Khác"};
function banBox(name,after){const r=el("div",{class:"row"});const d=el("select");for(const[v,l]of[["1","1 ngày"],["3","3 ngày"],["7","7 ngày"],["30","30 ngày"],["0","Vĩnh viễn"]])d.append(el("option",{value:v,text:l}));const why=el("input",{placeholder:"Lý do (người chơi sẽ thấy)"});
r.append(d,why,el("button",{class:"red",text:"Khoá",on:()=>{if(!confirm("Khoá "+name+"?"))return;call("admin.ban",{username:name,on:true,days:+d.value,reason:why.value,handle:true}).then(x=>{toast(x.ok);after()})}}));return r}
async function reports(handled){const m=$("#main");const r=await call("admin.reports2",{handled});if(!r.list.length){m.append(el("p",{class:"mut",text:handled?"Chưa có báo cáo đã xử lý.":"Không có báo cáo mới."}));return}
for(const x of r.list){const c=el("div",{class:"card"});c.append(el("div",{class:"row"},el("b",{text:x.display+" ("+x.name+")"}),el("span",{class:"tag",text:RS[x.reason]||x.reason}),x.banned?el("span",{class:"tag hl",text:"đang bị khoá"}):null,el("span",{class:"mut",text:"bị báo "+x.total+" lần · bởi "+x.from+" · "+when(x.at)})));
if(x.note)c.append(el("div",{text:"Ghi chú: "+x.note}));if(x.chat&&x.chat.length){const ch=el("div",{class:"chat"});for(const t of x.chat){ch.append(el("div",{class:t.from==x.target?"hl":"",text:(t.from==x.target?x.display:"người báo")+": "+t.text}))}c.append(ch)}
if(!handled){c.append(el("div",{class:"row",style:"margin-top:8px"},el("button",{class:"ok",text:"Không vi phạm, đánh dấu xong",on:()=>call("admin.done",{id:x.id}).then(()=>{toast("Đã đánh dấu xong.");show(tab)})}),el("button",{text:"Mời ra khỏi game",on:()=>call("admin.kick",{username:x.name}).then(y=>toast(y.ok))})),banBox(x.name,()=>show(tab)))}
m.append(c)}}
function users(){const m=$("#main");const q=el("input",{placeholder:"Tìm theo tên đăng nhập hoặc tên hiển thị"});const out=el("div");
const go=async()=>{out.textContent="";const r=await call("admin.user",{q:q.value.trim()});if(!r.list.length)out.append(el("p",{class:"mut",text:"Không tìm thấy."}));
for(const u of r.list){const c=el("div",{class:"card"});c.append(el("div",{class:"row"},el("b",{text:u.display+" ("+u.username+")"}),u.admin?el("span",{class:"tag",text:"admin"}):null,u.guest?el("span",{class:"tag",text:"khách"}):null,el("span",{class:"tag",text:{adult:"18+",teen:"13–17"}[u.group]||u.group}),u.online?el("span",{class:"tag",text:"đang online"}):null,u.banned?el("span",{class:"tag hl",text:u.until?"khoá tới "+when(u.until):"khoá vĩnh viễn"}):null),
el("div",{class:"mut",text:"Tạo "+when(u.created)+" · vào lần cuối "+when(u.seen)+" · "+u.games+" ván · bị báo "+u.reports+" lần"+(u.reason?" · lý do khoá: "+u.reason:"")}));
if(!u.admin)c.append(u.banned?el("div",{class:"row"},el("button",{class:"ok",text:"Mở khoá",on:()=>call("admin.ban",{username:u.username,on:false}).then(x=>{toast(x.ok);go()})})):banBox(u.username,go));out.append(c)}};
q.onkeydown=e=>{if(e.key=="Enter")go()};m.append(el("div",{class:"row card"},q,el("button",{class:"on",text:"Tìm",on:go})),out)}
async function crashes(){const m=$("#main");const r=await call("admin.crashes");m.append(el("div",{class:"row",style:"margin-bottom:10px"},el("span",{class:"mut",text:"Lỗi giống nhau được gộp lại. Sắp theo số lần."}),el("button",{class:"red",text:"Xoá danh sách",on:()=>{if(confirm("Xoá hết?"))call("admin.crashclear").then(x=>{toast(x.ok);show(tab)})}})));
if(!r.list.length){m.append(el("p",{class:"mut",text:"Chưa có lỗi nào được gửi về."}));return}
for(const x of r.list)m.append(el("div",{class:"card"},el("div",{class:"row"},el("b",{text:"x"+x.n}),el("span",{class:"tag",text:x.users+" người"}),el("span",{class:"tag",text:"bản "+(x.ver||"?")}),el("span",{class:"mut",text:x.plat+" · lần cuối "+when(x.last)})),el("div",{text:x.msg}),el("pre",{text:x.stack})))}
async function dash(){const m=$("#main");const r=await call("admin.dash");const g=el("div",{class:"grid"});
for(const[l,v]of[["Đang online",r.online],["Phòng đang chơi",r.playing+" / "+r.rooms],["Tài khoản mới hôm nay",r.newToday],["Người vào hôm nay",r.activeToday],["Người vào 7 ngày",r.active7],["Ván hôm nay",r.gamesToday],["Quảng cáo xem hôm nay",r.adsToday],["Doanh thu",r.revenue+" đ (chưa mở thanh toán)"],["Tổng tài khoản",r.users],["Tài khoản khách",r.guests],["Báo cáo chưa xử lý",r.reports]])g.append(el("div",{class:"card"},el("div",{class:"mut",text:l}),el("div",{class:"big",text:String(v)})));
m.append(g);if(r.maint)m.append(el("div",{class:"card hl",text:r.maint.on?"Đang bảo trì":"Bảo trì lúc "+when(r.maint.at)}))}
async function codes(){const m=$("#main");const f={code:el("input",{placeholder:"Mã (để trống: tự tạo)"}),bal:el("input",{placeholder:"Số chuối",type:"number",value:"200"}),item:el("select"),max:el("input",{placeholder:"Số lượt",type:"number",value:"100"}),days:el("input",{placeholder:"Hết hạn sau (ngày, 0 = không)",type:"number",value:"7"}),note:el("input",{placeholder:"Ghi chú (vd. Shorts 20/12)"})};
for(const[v,l]of[["","Không kèm món"],["fur:khoidau","Lông Tân binh"],["fur:banbe","Lông Bạn thân"],["fur:ngay7","Lông Huyền thoại"],["emo:dance","Biểu cảm Nhảy múa"],["emo:taunt","Biểu cảm Trêu quái"],["fx:gold","Vệt Vàng ròng"]])f.item.append(el("option",{value:v,text:l}));
const out=el("div");const render=list=>{out.textContent="";if(!list.length)out.append(el("p",{class:"mut",text:"Chưa có mã nào."}));for(const c of list)out.append(el("div",{class:"card row"},el("b",{text:c.code}),el("span",{class:"tag",text:(c.bal?c.bal+" chuối":"")+(c.item?" + "+c.item:"")}),el("span",{class:"mut",text:c.used+"/"+c.max+" lượt · "+(c.until?"hết hạn "+when(c.until):"không hết hạn")+(c.note?" · "+c.note:"")}),el("button",{class:"red",text:"Xoá",on:()=>{if(confirm("Xoá mã "+c.code+"?"))call("admin.code.del",{code:c.code}).then(x=>render(x.list))}})))};
m.append(el("div",{class:"card"},el("b",{text:"Tạo mã quà tặng"}),el("p",{class:"mut",text:"Mỗi tài khoản và mỗi máy chỉ dùng một mã một lần. Tài khoản khách không dùng được."}),el("div",{class:"row"},f.code,f.bal,f.item,f.max,f.days,f.note,el("button",{class:"on",text:"Tạo",on:()=>call("admin.code.create",{code:f.code.value,bal:+f.bal.value,item:f.item.value,max:+f.max.value,days:+f.days.value,note:f.note.value}).then(x=>{toast(x.ok);f.code.value="";render(x.list)})}))),out);
render((await call("admin.code.list")).list)}
function ops(){const m=$("#main");const mins=el("input",{type:"number",value:"10",placeholder:"Phút"});const mt=el("input",{placeholder:"Lý do (vd. cập nhật bản 16)"});
const ann=el("input",{placeholder:"Thông báo hiện ở sảnh (để trống để gỡ)"});const mu=el("select");for(const v of["1.5","2","3"])mu.append(el("option",{value:v,text:"Chuối x"+v}));const hrs=el("input",{type:"number",value:"24",placeholder:"Giờ"});
m.append(el("div",{class:"card"},el("b",{text:"Bảo trì có đếm ngược"}),el("p",{class:"mut",text:"Người chơi thấy đếm ngược. 2 phút 30 giây cuối không vào ván mới được. Hết giờ thì mọi người (trừ admin) được mời ra nhẹ nhàng và không vào lại được tới khi tắt bảo trì hoặc khởi động lại máy chủ."}),
el("div",{class:"row"},mins,mt,el("button",{class:"red",text:"Bắt đầu đếm ngược",on:()=>{if(confirm("Bảo trì sau "+mins.value+" phút?"))call("admin.maint",{minutes:+mins.value,text:mt.value}).then(x=>toast(x.ok))}}),el("button",{class:"ok",text:"Tắt bảo trì",on:()=>call("admin.maint",{minutes:0}).then(x=>toast(x.ok))}))),
el("div",{class:"card"},el("b",{text:"Thông báo"}),el("div",{class:"row"},ann,el("button",{text:"Đăng",on:()=>call("admin.announce",{text:ann.value}).then(x=>toast(x.ok))}))),
el("div",{class:"card"},el("b",{text:"Sự kiện chuối"}),el("div",{class:"row"},mu,hrs,el("button",{text:"Bật",on:()=>call("admin.event",{mult:+mu.value,hours:+hrs.value}).then(x=>toast(x.ok))}),el("button",{text:"Tắt",on:()=>call("admin.event",{mult:1,hours:0}).then(x=>toast(x.ok))}))))}
async function beta(){const m=$("#main");const r=await call("admin.beta");
const n=el("input",{type:"number",value:"10",placeholder:"Số mã"}),uses=el("input",{type:"number",value:"1",placeholder:"Lượt mỗi mã"}),note=el("input",{placeholder:"Ghi chú (vd. bạn bè)"});
m.append(el("div",{class:"card"},el("b",{text:"Bản chơi thử kín"}),el("p",{class:"mut",text:"Bật thì chỉ người có mã mời mới tạo được tài khoản mới (đăng ký hoặc khách). Tài khoản đã có vẫn vào bình thường."}),
el("div",{class:"row"},el("span",{class:"tag",text:r.on?"ĐANG BẬT":"đang tắt"}),el("button",{class:r.on?"red":"ok",text:r.on?"Tắt chơi thử kín":"Bật chơi thử kín",on:()=>call("admin.betaset",{on:!r.on}).then(x=>{toast(x.ok);show(tab)})})),
el("div",{class:"row",style:"margin-top:8px"},n,uses,note,el("button",{class:"on",text:"Tạo mã mời",on:()=>call("admin.betaadd",{n:+n.value,uses:+uses.value,note:note.value}).then(x=>{toast(x.ok);show(tab)})}))));
const cl=el("div",{class:"card"},el("b",{text:"Mã mời"}));if(!r.list.length)cl.append(el("p",{class:"mut",text:"Chưa có mã nào."}));
for(const c of r.list)cl.append(el("div",{class:"row"},el("b",{text:c.code}),el("span",{class:"mut",text:c.used+"/"+c.max+" lượt"+(c.note?" · "+c.note:"")+" · "+when(c.created)}),el("button",{class:"red",text:"Xoá",on:()=>call("admin.betadel",{code:c.code}).then(()=>show(tab))})));
m.append(cl);const t=await call("admin.tele",{days:7});const ft=el("div",{class:"card"},el("b",{text:"FPS theo máy (7 ngày)"}),el("p",{class:"mut",text:"Game gửi số đo khoảng mỗi phút trong ván: FPS trung bình, FPS thấp nhất, ping, mức hình. Mức hình 0 Thấp, 1 Vừa, 2 Cao, 3 Rất cao."}));
if(!t.list.length)ft.append(el("p",{class:"mut",text:"Chưa có số đo nào."}));
for(const d of t.list)ft.append(el("div",{class:"row"},el("b",{text:d.dev}),el("span",{class:"tag",text:d.fps+" FPS"}),el("span",{class:"tag",text:"thấp nhất "+d.fmin}),el("span",{class:"tag",text:"ping "+d.ping+" ms"}),el("span",{class:"tag",text:"mức hình "+d.qmin+"–"+d.qmax}),el("span",{class:"mut",text:d.os+" · "+d.gpu+" · "+d.users+" người · "+d.n+" lần đo · RAM "+d.mem+" MB · "+when(d.last)})));
m.append(ft)}
async function server(){const m=$("#main");const r=await call("admin.server");const g=el("div",{class:"grid"});
for(const[l,v]of[["Tài khoản",r.users],["Khách",r.guests],["Đang online",r.online],["Phòng",r.rooms],["Báo cáo mới",r.reports],["Dấu hiệu gian lận",r.anomalies]])g.append(el("div",{class:"card"},el("div",{class:"mut",text:l}),el("div",{class:"big",text:String(v)})));
m.append(g,el("div",{class:"card"},el("div",{text:"Vùng phát hành: "+r.region.id+" · nhãn tuổi "+r.region.label+" · "+(r.region.teenLimit?"giới hạn "+r.region.teenMin+" phút/ngày cho dưới 18":"không giới hạn giờ")+" · "+(r.region.lowGore?"chế độ ít máu":"máu đầy đủ")}),
el("div",{text:"Gửi email lấy lại mật khẩu: "+(r.mail?"đang bật":"chưa bật (xem DOC_TRUOC.txt)")}),el("div",{text:"Sao lưu gần nhất: "+(r.backup||"chưa có")}),
el("div",{class:"row",style:"margin-top:8px"},el("button",{text:"Sao lưu ngay",on:()=>call("admin.backup").then(x=>{toast(x.ok);show(tab)})}))))}
</script></body></html>
""".Replace("__PROTO__", TDM.Core.Proto.PROTO.ToString());
}
