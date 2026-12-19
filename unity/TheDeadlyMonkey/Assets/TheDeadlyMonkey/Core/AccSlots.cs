// Bản 33: nhóm chỗ đeo của từng phụ kiện (sinh từ Scripts/Client/AccFit.cs): 0 đầu, 1 mặt, 2 cổ, 3 lưng và ngực.
// Mỗi nhóm đeo được một món, các nhóm đeo cùng lúc. Danh sách đang đeo lưu thành chuỗi "id1,id2" (không đeo gì: "none").
using System;
using System.Collections.Generic;
using System.Linq;
namespace TDM.Core
{
    public static class AccSlots
    {
        public static readonly Dictionary<string, int> GROUP = new Dictionary<string, int>
        {
            ["cap_red"] = 0,
            ["beanie"] = 0,
            ["chef"] = 0,
            ["cowboy"] = 0,
            ["party"] = 0,
            ["propeller"] = 0,
            ["tophat"] = 0,
            ["viking"] = 0,
            ["fedora"] = 0,
            ["wizard"] = 0,
            ["crown"] = 0,
            ["bunny"] = 0,
            ["nonla"] = 0,
            ["coconut"] = 0,
            ["horns"] = 0,
            ["sunhat"] = 0,
            ["pineapple"] = 0,
            ["banana"] = 0,
            ["flowers"] = 0,
            ["ushanka"] = 0,
            ["catears"] = 0,
            ["witch"] = 0,
            ["trucker"] = 0,
            ["helm"] = 0,
            ["wig_red"] = 0,
            ["wig_black"] = 0,
            ["shades"] = 1,
            ["skullmask"] = 1,
            ["goggles"] = 1,
            ["sunglasses"] = 1,
            ["pacifier"] = 1,
            ["bowtie"] = 3,
            ["necktie"] = 3,
            ["chain"] = 2,
            ["scarf"] = 2,
            ["bandana"] = 2,
            ["cape"] = 2,
            ["backpack"] = 3,
            ["jetpack"] = 3,
            ["angel"] = 3,
            ["bat"] = 3,
            ["dragon"] = 3,
            ["turtle"] = 3,
            ["guitar"] = 3,
            ["acoustic"] = 3
        };
        public static readonly string[] GROUP_NAME = { "Đầu", "Mặt", "Cổ", "Lưng & ngực" }, GROUP_NAME_EN = { "Head", "Face", "Neck", "Back & chest" };
        public static int Group(string id) => id != null && GROUP.TryGetValue(id, out var g) ? g : -1;
        public static List<string> List(string acc)
        {
            var l = new List<string>();
            foreach (var p in (acc ?? "").Split(new[] { ',' }, StringSplitOptions.RemoveEmptyEntries)) { var x = p.Trim(); if (x != "none" && Group(x) >= 0 && !l.Contains(x) && !l.Exists(y => Group(y) == Group(x))) l.Add(x); }
            return l;
        }
        public static string Join(List<string> l) => l.Count == 0 ? "none" : string.Join(",", l.OrderBy(Group));
        public static bool Has(string acc, string id) => id == "none" ? List(acc).Count == 0 : List(acc).Contains(id);
        // đeo id vào nhóm của nó (thay món cũ cùng nhóm); id "none" kèm nhóm g thì tháo món của nhóm đó (g < 0: tháo hết)
        public static string With(string acc, string id, int g = -1)
        {
            var l = List(acc);
            if (id == null || id == "none") { if (g < 0) l.Clear(); else l.RemoveAll(x => Group(x) == g); return Join(l); }
            int gi = Group(id); if (gi < 0) return Join(l);
            l.RemoveAll(x => Group(x) == gi); l.Add(id); return Join(l);
        }
        public static string InGroup(string acc, int g) { foreach (var x in List(acc)) if (Group(x) == g) return x; return "none"; }
    }
}
