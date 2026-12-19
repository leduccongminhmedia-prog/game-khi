# Bài thử tĩnh: mỗi nút cảm ứng đều có lệnh bấm (không nằm trong chú thích), lệnh đó đi tới luật chơi
import re,sys
import os
B=os.path.join(os.path.dirname(os.path.abspath(__file__)),'../../Assets/TheDeadlyMonkey/Scripts/Client/')
def strip(s):
    out=[]
    for l in s.split('\n'):
        q=False; cut=None
        for j,ch in enumerate(l):
            if ch=='"' and (j==0 or l[j-1]!='\\'): q=not q
            if not q and l[j:j+2]=='//': cut=j; break
        out.append(l if cut is None else l[:cut])
    return '\n'.join(out)
tu=strip(open(B+'TouchUi.cs').read()); ct=strip(open(B+'Controls.cs').read())
btns=re.findall(r'\b(t[A-Z]\w*) = TBtn\("(\w+)"',tu)
acts=set(re.findall(r'if \(Took\(Act\.(\w+)\)\)',ct))
feed=set(re.findall(r'if \((\w+)\) (?:\{ )?I\.(\w+)',ct))
ok=0; bad=0
for var,art in btns:
    h=re.search(re.escape(var)+r'\.down = (\(\) => \{.+?\};|.+?;)',tu)
    if not h: print(f'LỖI  {art:8} {var}: không có lệnh bấm'); bad+=1; continue
    code=h.group(1); used=re.findall(r'Act\.(\w+)',code); flags=re.findall(r'Controls\.(\w+)\s*=',code)+re.findall(r'R\.(\w+)\(',code)+re.findall(r'(OpenChat)\(',code)
    miss=[a for a in used if a not in acts]
    if miss: print(f'LỖI  {art:8} {var}: Act {miss} không được đọc trong PollTouch'); bad+=1; continue
    print(f'ĐẠT  {art:8} {var:9} → ' + (', '.join('Act.'+a for a in used) or ', '.join(flags)))
    ok+=1
print(f'{ok} nút có lệnh bấm đi tới Controls, {bad} lỗi')
# nút đè nhau trong cùng vai (toạ độ gốc)
pos={}
for m in re.finditer(r'(t[A-Z]\w*) = TBtn\("(\w+)", (\d+), (-?\d+), (-?\d+)(?:, (-?[\d.]+)f?, (-?[\d.]+)f?)?\)',tu):
    pos[m.group(2)]=(int(m.group(3)),int(m.group(4)),int(m.group(5)),float(m.group(6) or 1),float(m.group(7) or 0))
print('vị trí gốc:',pos)
