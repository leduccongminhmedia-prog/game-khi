import json,struct
import numpy as np
CT={5120:(np.int8,127),5121:(np.uint8,255),5122:(np.int16,32767),5123:(np.uint16,65535),5125:(np.uint32,0),5126:(np.float32,0)}
NC={'SCALAR':1,'VEC2':2,'VEC3':3,'VEC4':4,'MAT4':16}
class G:
    def __init__(s,f):
        b=open(f,'rb').read(); l=struct.unpack('<I',b[12:16])[0]; s.j=json.loads(b[20:20+l]); bl=struct.unpack('<I',b[20+l:24+l])[0]
        s.bin=bytearray(b[28+l:28+l+bl])
    def acc(s,i,raw=False):
        j=s.j; a=j['accessors'][i]; bv=j['bufferViews'][a['bufferView']]; dt,mx=CT[a['componentType']]; k=NC[a['type']]; n=a['count']
        isz=np.dtype(dt).itemsize; stride=bv.get('byteStride',isz*k); off=bv.get('byteOffset',0)+a.get('byteOffset',0)
        raw_=np.frombuffer(bytes(s.bin),dtype=np.uint8,count=(n-1)*stride+isz*k,offset=off)
        x=raw_[(np.arange(n)[:,None]*stride+np.arange(k*isz)[None,:])].copy().view(dt).reshape(n,k)
        if raw: return x
        x=x.astype(np.float64)
        if a.get('normalized'): x=np.maximum(x/mx,-1) if dt in(np.int8,np.int16) else x/mx
        return x
    def add(s,arr,ctype,typ,normalized=False,minmax=False,target=None):
        dt=CT[ctype][0]; data=np.ascontiguousarray(arr.astype(dt)).tobytes()
        while len(s.bin)%4: s.bin.append(0)
        off=len(s.bin); s.bin+=data
        bv={'buffer':0,'byteOffset':off,'byteLength':len(data)}
        if target: bv['target']=target
        s.j['bufferViews'].append(bv)
        a={'bufferView':len(s.j['bufferViews'])-1,'componentType':ctype,'count':len(arr),'type':typ}
        if normalized: a['normalized']=True
        if minmax: a['min']=arr.min(0).tolist(); a['max']=arr.max(0).tolist()
        s.j['accessors'].append(a); return len(s.j['accessors'])-1
    def save(s,f):
        while len(s.bin)%4: s.bin.append(0)
        s.j['buffers'][0]['byteLength']=len(s.bin)
        js=json.dumps(s.j,separators=(',',':')).encode()
        while len(js)%4: js+=b' '
        out=struct.pack('<III',0x46546C67,2,12+8+len(js)+8+len(s.bin))+struct.pack('<II',len(js),0x4E4F534A)+js+struct.pack('<II',len(s.bin),0x004E4942)+bytes(s.bin)
        open(f,'wb').write(out)
def q2m(q):
    x,y,z,w=q; return np.array([[1-2*(y*y+z*z),2*(x*y-z*w),2*(x*z+y*w)],[2*(x*y+z*w),1-2*(x*x+z*z),2*(y*z-x*w)],[2*(x*z-y*w),2*(y*z+x*w),1-2*(x*x+y*y)]])
def local(n):
    if 'matrix' in n: return np.array(n['matrix']).reshape(4,4).T
    M=np.eye(4); M[:3,:3]=q2m(n.get('rotation',[0,0,0,1]))*np.array(n.get('scale',[1,1,1]))[None,:]; M[:3,3]=n.get('translation',[0,0,0]); return M
def worlds(j):
    W={}
    def walk(i,P):
        W[i]=P@local(j['nodes'][i])
        for c in j['nodes'][i].get('children',[]): walk(c,W[i])
    for r in j['scenes'][0]['nodes']: walk(r,np.eye(4))
    return W
