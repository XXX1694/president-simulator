import sys,os,json,struct
sys.path.insert(0,os.path.dirname(os.path.abspath(__file__)))
import numpy as np
import glb

def yaw(deg):
    r=np.radians(deg); c,s=np.cos(r),np.sin(r)
    return np.array([[c,0,s],[0,1,0],[-s,0,c]])

def recolor(colors,mode):
    if mode is None: return colors
    lum=colors@np.array([0.2126,0.7152,0.0722])
    if mode=="olive":
        lo=np.array([0.018,0.02,0.012]); mid=np.array([0.075,0.085,0.035]); hi=np.array([0.2,0.21,0.11])
        t=np.clip(lum/max(lum.max(),1e-6),0,1)[:,None]
        return np.where(t<0.5,lo+(mid-lo)*(t/0.5),mid+(hi-mid)*((t-0.5)/0.5))
    if mode=="steel":
        return np.clip(lum[:,None]*np.array([0.62,0.66,0.72])+0.02,0,1)
    return colors

def flat(tris):
    n=np.cross(tris[:,1]-tris[:,0],tris[:,2]-tris[:,0]); l=np.linalg.norm(n,axis=1,keepdims=True); l[l==0]=1
    return n/l


def gather(spec,src_root,texture):
    parts=glb.triangles(os.path.join(src_root,spec["src"]),os.path.join(src_root,texture) if texture else None)
    tris=np.concatenate([t for t,_,_,_ in parts]); cols=np.concatenate([c for _,c,_,_ in parts])
    names=np.concatenate([[n]*len(t) for t,_,n,_ in parts]); mats=np.concatenate([[m]*len(t) for t,_,_,m in parts])
    keep=np.ones(len(tris),bool)
    for d in spec.get("drop",[]): keep&=np.array([d not in n for n in names])
    for d in spec.get("dropMaterial",[]): keep&=np.array([d!=m for m in mats])
    return tris[keep],recolor(cols[keep],spec.get("recolor")),names[keep]

def bake(spec,src_root):
    variants=spec.get("variants",[spec.get("texture")])
    sets=[gather(spec,src_root,v) for v in variants]
    tris,_,names=sets[0]
    colors=[s[1] for s in sets]
    tris=tris*np.array([-1,1,1]); tris=tris[:,[0,2,1]]
    tris=tris@yaw(spec.get("yaw",0)).T
    mn=tris.reshape(-1,3).min(0); mx=tris.reshape(-1,3).max(0); size=mx-mn
    center=np.array([(mn[0]+mx[0])/2,mn[1],(mn[2]+mx[2])/2])
    unit={"height":size[1],"length":size[2],"footprint":max(size[0],size[2])}[spec.get("fit","length")]
    tris=(tris-center)/unit
    groups=spec.get("parts",{})
    assigned=np.zeros(len(tris),bool); out=[]
    for pname,filters in groups.items():
        sel=np.array([any(f in n for f in filters) for n in names])&~assigned; assigned|=sel; out.append((pname,sel))
    out.insert(0,("body",~assigned))
    result=[]
    for pname,sel in out:
        if not sel.any(): continue
        t=tris[sel]
        if pname=="body": pivot=np.zeros(3)
        else:
            src=t
            if pname in spec.get("pivotFrom",{}):
                pick=np.array([any(f in n for f in spec["pivotFrom"][pname]) for n in names])&sel
                src=tris[pick]
            pm=src.reshape(-1,3); a=pm.min(0); b=pm.max(0); pivot=np.array([(a[0]+b[0])/2,a[1],(a[2]+b[2])/2])
        result.append((pname,pivot,t-pivot,[c[sel] for c in colors]))
    return result

def weld(t,cs):
    n=np.repeat(flat(t),3,axis=0); p=t.reshape(-1,3)
    c=[np.repeat((np.clip(x,0,1)*255+0.5).astype(np.uint8),3,axis=0) for x in cs]
    key=np.hstack([np.round(p,5),np.round(n,3)]+[x.astype(float) for x in c])
    _,first,inv=np.unique(key,axis=0,return_index=True,return_inverse=True)
    return p[first],n[first],[x[first] for x in c],inv.reshape(-1)

def write(path,parts):
    with open(path,"wb") as f:
        f.write(b"PSM2"); f.write(struct.pack("<ii",len(parts),len(parts[0][3])))
        for name,pivot,t,cs in parts:
            p,n,c,idx=weld(t,cs)
            nb=name.encode(); f.write(struct.pack("<i",len(nb))); f.write(nb)
            f.write(struct.pack("<3f",*pivot)); f.write(struct.pack("<i",len(p)))
            f.write(p.astype("<f4").tobytes()); f.write(n.astype("<f4").tobytes())
            for x in c: f.write(np.c_[x,np.zeros(len(x),np.uint8)].astype(np.uint8).tobytes())
            f.write(struct.pack("<i",len(idx))); f.write(idx.astype("<i4").tobytes())

if __name__=="__main__":
    cfg=json.load(open(sys.argv[1])); src=sys.argv[2]; dst=sys.argv[3]; os.makedirs(dst,exist_ok=True)
    for name,spec in cfg.items():
        parts=bake(spec,src); write(os.path.join(dst,name+".bytes"),parts)
        print(name,"tris",sum(len(p[2]) for p in parts),"variants",len(parts[0][3]),"parts",[(p[0],[round(float(x),3) for x in p[1]]) for p in parts],"bytes",os.path.getsize(os.path.join(dst,name+".bytes")),flush=True)
