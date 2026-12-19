import sys; sys.path.insert(0,'/tmp/gaunt')
from glb import *
SRC='/mnt/project-files/tdm-unity/TheDeadlyMonkey/Assets/StreamingAssets/models/monster-maw.glb'
g=G(SRC); j=g.j
idx={n['name']:i for i,n in enumerate(j['nodes'])}
W0=worlds(j)
def sc(name,k):
    n=j['nodes'][idx[name]]; n['translation']=[x*k for x in n.get('translation',[0,0,0])]
for s in 'LR':
    sc('Forearm.'+s,1.12); sc('Palm.'+s,1.2)
    for f in ['Thumb','Index','Middle','Outer']: sc(f+'.'+s,1.12); sc(f+'Tip.'+s,1.5)
h=j['nodes'][idx['Head']]; h['translation']=[0,0.83,0.17]   # đầu chúi về trước (lưng gù)
W1=worlds(j)
D={i:W1[i]@np.linalg.inv(W0[i]) for i in W0}
rng=np.random.default_rng(7)
def noise(p,f,seed):
    r=np.random.default_rng(seed); s=np.zeros(len(p))
    for o in range(4):
        d=r.normal(size=3); d/=np.linalg.norm(d); ph=r.uniform(0,6.28)
        s+=np.sin(p@d*f*(1.9**o)+ph)/(1.6**o)
    return s/2.2
def lin(*c): return np.array(c)
done_ibm=set()
for ni,n in enumerate(j['nodes']):
    if 'mesh' not in n or 'skin' not in n: continue
    sk=j['skins'][n['skin']]; joints=sk['joints']
    ibm=g.acc(sk['inverseBindMatrices']).reshape(-1,4,4).transpose(0,2,1)
    M=W0[joints[0]]@ibm[0]; Minv=np.linalg.inv(M)
    if n['skin'] not in done_ibm:
        newibm=np.array([np.linalg.inv(W1[jn])@M for jn in joints])
        sk['inverseBindMatrices']=g.add(newibm.transpose(0,2,1).reshape(-1,16).astype(np.float32),5126,'MAT4'); done_ibm.add(n['skin'])
    for p in j['meshes'][n['mesh']]['primitives']:
        at=p['attributes']; P=g.acc(at['POSITION']); Jt=g.acc(at['JOINTS_0']).astype(int); Wt=g.acc(at['WEIGHTS_0'])
        mat=j['materials'][p['material']]['name']
        Pw=(np.c_[P,np.ones(len(P))]@M.T)[:,:3]
        Dm=np.array([D[jn] for jn in joints])
        Pn=np.einsum('vk,vkij,vj->vi',Wt,Dm[Jt],np.c_[Pw,np.ones(len(P))])[:,:3]
        # gầy guộc: thân kéo vào trục sống lưng, bụng hóp
        wsp=np.zeros(len(P))
        for k in range(4):
            jn=np.array(joints)[Jt[:,k]]; m=np.isin(jn,[idx['Spine'],idx['Root']]); wsp+=Wt[:,k]*m
        if mat in('Tufts','Fur','Nap','Raw','Wire','Dull'):
            ax=np.array([0,0,0.05]); k=1-0.2*np.clip((wsp-0.3)/0.5,0,1)
            belly=(Pn[:,2]>0.12)&(Pn[:,1]>0.95)&(Pn[:,1]<1.55); k=np.where(belly,k-0.08*np.clip((wsp-0.3)/0.5,0,1),k)
            Pn[:,0]=Pn[:,0]*k; Pn[:,2]=ax[2]+(Pn[:,2]-ax[2])*k
        if mat=='Tooth':
            c=Pn.mean(0); Pn=c+(Pn-c)*np.array([0.9,1.45,0.95])
        Pl=(np.c_[Pn,np.ones(len(Pn))]@Minv.T)[:,:3]
        at['POSITION']=g.add(Pl.astype(np.float32),5126,'VEC3',minmax=True,target=34962)
        # màu
        if 'COLOR_0' in at:
            C=g.acc(at['COLOR_0'])[:,:3]
            n1=noise(Pn,7,1); n2=noise(Pn,4,2); n3=noise(Pn,5.5,3); n4=noise(Pn,22,4)
            if mat in('Tufts','Fur'):
                dark=lin(0.055,0.047,0.04)*(0.75+0.5*n1[:,None]+0.2*n4[:,None])
                lum=C@np.array([0.3,0.59,0.11]); t=np.clip((lum-0.04)*5,0,1)[:,None]
                pale=C*0.9*np.array([0.95,1.0,0.9])
                front=((Pn[:,2]>0.1)&(Pn[:,1]>0.95)&(Pn[:,1]<1.65)).astype(float)
                rib=0.5+0.5*np.sin(Pn[:,1]*58); rib=1-front*(1-(0.35+0.65*rib**0.6))
                base=dark*(1-t)+pale*t*rib[:,None]
                mange=np.clip((n2-0.35)*4,0,1)[:,None]; base=base*(1-mange)+lin(0.30,0.22,0.19)*mange
                blood=np.clip((n3-0.55)*4,0,1)[:,None]; C=base*(1-blood)+lin(0.16,0.012,0.01)*blood
            elif mat=='Nap':
                rib=0.5+0.5*np.sin(Pn[:,1]*58); rib=0.35+0.65*rib**0.6
                base=lin(0.46,0.41,0.33)*rib[:,None]*(0.85+0.3*n4[:,None])
                blood=np.clip((n3-0.45)*3,0,1)[:,None]*np.clip((1.5-Pn[:,1])*3,0,1)[:,None]
                C=base*(1-blood)+lin(0.2,0.015,0.01)*blood
            elif mat=='Leather':
                C=lin(0.13,0.125,0.1)*(0.8+0.4*n1[:,None])
            elif mat=='Bone':
                C=C*0.8*(0.8+0.35*n4[:,None])+lin(0.02,0.025,0.01)
            elif mat=='Raw':
                C=lin(0.3,0.012,0.008)*(0.7+0.5*n1[:,None])
            elif mat=='Tooth':
                C=lin(0.42,0.38,0.22)*(0.8+0.3*n4[:,None])
            C=np.clip(C,0,1)
            at['COLOR_0']=g.add(np.round(C*255).astype(np.uint8),5121,'VEC3',normalized=True,target=34962)
# vật liệu: mắt hõm phát sáng xanh bệnh, hốc đỏ
for m in j['materials']:
    if m['name']=='Pale': m['emissiveFactor']=[0.75,1.0,0.55]; m['pbrMetallicRoughness']['baseColorFactor']=[0.75,1.0,0.55,1]
    if m['name']=='Ember': m['emissiveFactor']=[1.0,0.08,0.03]; m['pbrMetallicRoughness']['baseColorFactor']=[1.0,0.08,0.03,1]
for n in j['nodes']:
    if n.get('name')=='Maw': n['name']='Gaunt'
j.setdefault('asset',{})['generator']='The Deadly Monkey: Ma Doi (tu Mom Quy)'
out=sys.argv[1] if len(sys.argv)>1 else '/tmp/gaunt/monster-gaunt.glb'
g.save(out); print('ok',out)
