# round 2 helpers: pictures come from r1 (the first round's finished ones), results go to r2/out, then to poze/
import sys,os; sys.dont_write_bytecode=True
D0="C:/Users/axise/AppData/Local/Temp/claude/s/003104233612/scratchpad/orci_A/"; sys.path.insert(0,D0)
from gata import *
R1=D0+"r1/"; O2=D0+"r2/out/"; os.makedirs(O2,exist_ok=True)
def r1(n): return rd(R1+n+".png")
def sv(n,im): Image.fromarray(im).save(O2+n+".png")
def poly(shape,pts,f=0,ss_=4):
    h,w=shape[:2]; m=np.zeros((h,w),np.uint8); cv2.fillPoly(m,[np.int32(np.round(np.float32(pts)*16))],255,cv2.LINE_AA,4); m=m.astype(np.float32)/255
    return cv2.GaussianBlur(m,(0,0),f) if f else m
def pre(im): a=im[...,3:4].astype(np.float32)/255; return np.concatenate([im[...,:3]*a,a],-1).astype(np.float32)
def unpre(p): a=np.clip(p[...,3:4],0,1); return np.concatenate([np.clip(p[...,:3]/np.maximum(a,1e-3),0,255),a*255+.5],-1).clip(0,255).astype(np.uint8)
def sterge(im,m): o=im.copy(); o[...,3]=(im[...,3]*(1-m)).astype(np.uint8); return o
def warp(p,M,wh):
    """premultiplied float image through M (2x3); shrunk first when it gets smaller, so it stays clean"""
    k=np.sqrt(abs(np.linalg.det(M[:,:2])))
    if k<.8: p=cv2.GaussianBlur(p,(0,0),.42/k)
    return cv2.warpAffine(p,np.float32(M),wh,flags=cv2.INTER_CUBIC if k>=.8 else cv2.INTER_LINEAR,borderValue=(0,)*p.shape[2])
def sim(s0,s1,d0,ang,k):
    """s0 -> d0, the direction s0->s1 becomes the angle ang (degrees, y down), scale k"""
    a0=np.degrees(np.arctan2(s1[1]-s0[1],s1[0]-s0[0])); t=np.radians(ang-a0); c,s=np.cos(t)*k,np.sin(t)*k
    return np.float32([[c,-s,d0[0]-c*s0[0]+s*s0[1]],[s,c,d0[1]-s*s0[0]-c*s0[1]]])
def over(b,t): return t+b*(1-t[...,3:4])
def umple(im,m,r=4,noise=1.0):
    """inpaint the colour (not the alpha) under m; a little of the paint's own grain is put back"""
    M=(m>.02).astype(np.uint8); q=cv2.inpaint(im[...,:3].copy(),M,r,cv2.INPAINT_TELEA).astype(np.float32)
    g=im[...,:3].astype(np.float32); g=(g-cv2.GaussianBlur(g,(0,0),2)).mean(-1); sd=g[(cv2.dilate(M,np.ones((15,15)))>0)&(M==0)&(im[...,3]>200)].std()
    n=cv2.GaussianBlur(np.random.default_rng(3).normal(0,1,M.shape).astype(np.float32),(0,0),1.1); q+=(n/n.std()*sd*.45*noise)[...,None]
    w=np.clip(cv2.GaussianBlur(m,(0,0),.7)*1.3,0,1)[...,None]; o=im.copy(); o[...,:3]=np.clip(im[...,:3]*(1-w)+q*w,0,255); return o
def pete2(im,put=.92,ex=None,lo=.42):
    """violet and pink blotches on the skin -> hue of the skin around, the shadow (L) kept; thin scars stay, fainter"""
    l=tolab(im); L,a,b=l[...,0],l[...,1],l[...,2]; v=(im[...,3]>200).astype(np.float32); s=im.shape[0]/60
    h=np.degrees(np.arctan2(b,a)); C=np.hypot(a,b); pie=((h>64)&(C>9)&(L>10)).astype(np.float32)*v
    G=lambda x,q:cv2.GaussianBlur(x,(0,0),q); dens=G(pie,s)/(G(v,s)+1e-3); n=G(pie,s)+1e-3; ma,mb=G(a*pie,s)/n,G(b*pie,s)/n
    hs=np.degrees(np.arctan2(G(b,1.2),G(a,1.2))); hm=np.degrees(np.arctan2(mb,ma)); Cs=np.hypot(G(a,1.2),G(b,1.2))
    w=ss(dens,lo,lo+.2)*ss(hm-hs,7,20)*ss(np.hypot(ma,mb)*1.05+6-Cs,0,6)*ss(L,10,18)*ss(66-L,0,10)*put*v
    if ex is not None: w=w*(1-ex)
    w=G(w,1.5); sc=np.clip(L/ (G(L*pie,s)/n+1e-3),.6,1.25)
    l[...,1]=a+(ma*sc-a)*w; l[...,2]=b+(mb*sc-b)*w; return back(l,im),w
def topor(im,src,js,ts,jd,ang,k,ytaie,xtaie,pad,bl=5):
    """the axe of the roar picture on the shaft of the dodging one; joined across the shaft at jd"""
    im=np.pad(im,((0,0),(0,pad),(0,0))); h,w=im.shape[:2]; M=sim(js,ts,jd,ang,k)
    Y,X=np.mgrid[0:h,0:w].astype(np.float32); u=np.radians(ang); t=(X-jd[0])*np.cos(u)+(Y-jd[1])*np.sin(u)
    st=np.float32([[js[0],js[1]]]); d=np.float32(ts)-np.float32(js); d/=np.linalg.norm(d); YS,XS=np.mgrid[0:src.shape[0],0:src.shape[1]].astype(np.float32)
    along=(XS-js[0])*d[0]+(YS-js[1])*d[1]; across=-(XS-js[0])*d[1]+(YS-js[1])*d[0]; L=np.hypot(*(np.float32(ts)-np.float32(js)))
    lat=(across>55/k)&(across<330/k)&(along>-190/k); c=(((along>-60/k)|lat)&(src[...,3]>40)).astype(np.uint8); n,lab=cv2.connectedComponents(c); tl=lab[int(js[1]),int(js[0])]
    ms=cv2.dilate((lab==tl).astype(np.uint8),np.ones((3,3)))*((along>-60/k)|lat).astype(np.float32)
    q=warp(pre(src)*ms[...,None],M,(w,h)); u2=-(X-jd[0])*np.sin(u)+(Y-jd[1])*np.cos(u); g=np.where(abs(u2)>50*min(1,k*1.05),1,ss(t,-bl,bl))[...,None]; old=1-ss(t,-bl,bl); old[(X>xtaie)&(Y>ytaie)]=0
    zona=(X>xtaie-40)|(t<0); old=np.where(X>xtaie-60,old,1)[...,None]
    p=pre(im)*old; q=q*g; o=p+q*(1-0) ; o[...,3]=np.minimum(o[...,3],1); return unpre(o)
