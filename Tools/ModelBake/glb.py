import json,struct,os,io
import numpy as np
from PIL import Image

CT={5120:np.int8,5121:np.uint8,5122:np.int16,5123:np.uint16,5125:np.uint32,5126:np.float32}
NC={"SCALAR":1,"VEC2":2,"VEC3":3,"VEC4":4,"MAT4":16}

def load(path):
    data=open(path,"rb").read()
    magic,ver,length=struct.unpack_from("<III",data,0)
    assert magic==0x46546C67
    off=12; js=None; bin_=b""
    while off<length:
        clen,ctype=struct.unpack_from("<II",data,off); chunk=data[off+8:off+8+clen]
        if ctype==0x4E4F534A: js=json.loads(chunk)
        elif ctype==0x004E4942: bin_=chunk
        off+=8+clen
    return js,bin_,os.path.dirname(path)

def accessor(js,bin_,i):
    a=js["accessors"][i]; bv=js["bufferViews"][a["bufferView"]]
    dt=np.dtype(CT[a["componentType"]]); n=NC[a["type"]]
    start=bv.get("byteOffset",0)+a.get("byteOffset",0)
    stride=bv.get("byteStride",0) or dt.itemsize*n
    count=a["count"]
    raw=np.frombuffer(bin_,dtype=np.uint8,count=stride*(count-1)+dt.itemsize*n,offset=start)
    out=np.lib.stride_tricks.as_strided(raw.view(np.uint8),shape=(count,dt.itemsize*n),strides=(stride,1)).copy().view(dt).reshape(count,n)
    if a.get("normalized"):
        out=out.astype(np.float32)/np.iinfo(dt).max
    return out.astype(np.float32) if dt!=np.float32 and not a.get("normalized") and a["componentType"]!=5125 and a["componentType"]!=5123 and a["componentType"]!=5121 else out

def image(js,bin_,base,i,cache,override=None):
    if i in cache: return cache[i]
    im=js["images"][i]
    if override:
        img=Image.open(override)
    elif "bufferView" in im:
        bv=js["bufferViews"][im["bufferView"]]; o=bv.get("byteOffset",0)
        img=Image.open(io.BytesIO(bin_[o:o+bv["byteLength"]]))
    else:
        img=Image.open(os.path.join(base,im["uri"]))
    arr=np.asarray(img.convert("RGBA")).astype(np.float32)/255.0
    cache[i]=arr; return arr

def srgb_to_linear(c):
    return np.where(c<=0.04045,c/12.92,((c+0.055)/1.055)**2.4)

def linear_to_srgb(c):
    c=np.clip(c,0,1)
    return np.where(c<=0.0031308,c*12.92,1.055*np.power(c,1/2.4)-0.055)

def trs(node):
    if "matrix" in node: return np.array(node["matrix"],dtype=np.float64).reshape(4,4).T
    t=np.array(node.get("translation",[0,0,0]),dtype=np.float64)
    x,y,z,w=node.get("rotation",[0,0,0,1]); s=np.array(node.get("scale",[1,1,1]),dtype=np.float64)
    r=np.array([[1-2*(y*y+z*z),2*(x*y-z*w),2*(x*z+y*w)],[2*(x*y+z*w),1-2*(x*x+z*z),2*(y*z-x*w)],[2*(x*z-y*w),2*(y*z+x*w),1-2*(x*x+y*y)]])
    m=np.eye(4); m[:3,:3]=r*s; m[:3,3]=t; return m

def triangles(path,texture=None):
    js,bin_,base=load(path); cache={}
    out=[]
    def visit(ni,parent,names):
        node=js["nodes"][ni]; m=parent@trs(node); nm=names+[node.get("name","")]
        if "mesh" in node:
            for prim in js["meshes"][node["mesh"]]["primitives"]:
                if prim.get("mode",4)!=4: continue
                at=prim["attributes"]
                pos=accessor(js,bin_,at["POSITION"]).astype(np.float64)
                idx=accessor(js,bin_,prim["indices"]).reshape(-1).astype(np.int64) if "indices" in prim else np.arange(len(pos))
                col=np.ones((len(pos),3))
                mat=js["materials"][prim["material"]] if "material" in prim else {}
                pbr=mat.get("pbrMetallicRoughness",{})
                f=np.array(pbr.get("baseColorFactor",[1,1,1,1]))[:3]
                col=col*f
                if "baseColorTexture" in pbr and "TEXCOORD_0" in at:
                    tex=js["textures"][pbr["baseColorTexture"]["index"]]
                    img=image(js,bin_,base,tex["source"],cache,texture)
                    uv=accessor(js,bin_,at["TEXCOORD_0"]).astype(np.float64)
                    h,w=img.shape[:2]
                    px=np.clip((np.mod(uv[:,0],1.0)*w).astype(int),0,w-1); py=np.clip((np.mod(uv[:,1],1.0)*h).astype(int),0,h-1)
                    col=col*srgb_to_linear(img[py,px,:3])
                if "COLOR_0" in at:
                    vc=accessor(js,bin_,at["COLOR_0"]).astype(np.float64)[:,:3]
                    col=col*vc
                p4=np.c_[pos,np.ones(len(pos))]@m.T
                tri=p4[idx,:3].reshape(-1,3,3); c=col[idx].reshape(-1,3,3).mean(axis=1)
                if np.linalg.det(m[:3,:3])<0: tri=tri[:,[0,2,1]]
                out.append((tri,c,"/".join(nm),mat.get("name","")))
        for ch in node.get("children",[]): visit(ch,m,nm)
    scene=js["scenes"][js.get("scene",0)]
    for r in scene["nodes"]: visit(r,np.eye(4),[])
    return out
