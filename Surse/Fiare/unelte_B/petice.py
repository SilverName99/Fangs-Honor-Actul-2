"""Round 2 mends, code only. grains(): the white grain between the forelegs of Pietros_Ridicat (called by poze.py, before the tone).
rims(): the corded rims round the two empty sockets of Pietros_Cazut become the torn lip of the hide, with crumbs of sandstone left in it."""
import numpy as np, cv2
from PIL import Image
def blur(v,s): return cv2.GaussianBlur(v,(0,0),s)
def grains(a,ox):
    """a: float RGBA crop of B_pietros_foaie_1, ox: its left edge in the sheet. Only the far foreleg behind the near one is touched."""
    x0,y0,x1,y1=2500-ox,370,2650-ox,530; r=a[y0:y1,x0:x1,:3]; h,w=r.shape[:2]
    pts=(np.array([(2536,404),(2560,398),(2592,403),(2622,412),(2632,418),(2618,436),(2606,452),(2590,470),(2576,482),(2566,491),(2553,506),(2541,509),(2529,492),(2537,474),(2525,452),(2534,432),(2527,415)])-[2500,370]).astype(np.int32)
    M=np.zeros((h,w),np.float32); cv2.fillPoly(M,[pts],1)
    near=np.zeros((h,w),np.uint8); cv2.fillPoly(near,[(np.array([(2650,400),(2641,408),(2626,428),(2614,444),(2602,461),(2584,477),(2571,490),(2556,504),(2553,530),(2650,530)])-[2500,370]).astype(np.int32)],1)
    d=cv2.distanceTransform(1-near,cv2.DIST_L2,5); M=blur(M,5)*np.clip((d-1)/3,0,1)
    Y=r@np.float32([.299,.587,.114]); med=cv2.medianBlur(np.clip(Y,0,255).astype(np.uint8),15).astype(np.float32)
    bad=cv2.dilate((Y-med>9).astype(np.uint8),np.ones((3,3),np.uint8)); k=((1-bad)*(1-near)).astype(np.float32)[...,None]
    n5,n12=blur(k[...,0],4),blur(k[...,0],12); t=np.clip(n5/.25,0,1)[...,None]
    low=blur(r*k,4)/np.maximum(n5,1e-3)[...,None]*t+blur(r*k,12)/np.maximum(n12,1e-3)[...,None]*(1-t); low=blur(low,2.5)*(1-.22*np.exp(-d/9))[...,None]
    # fur of the same beast: the high detail of the near upper arm, laid on the leg's own shade
    q=a[388:388+h,2716-ox:2716-ox+w,:3]; ql=blur(q,5); hp=q/np.maximum(ql,1)
    new=low*(1+(hp-1)*1.0)
    r[:]=r*(1-M[...,None])+new*M[...,None]
    # the few specks that sat on the rim of the near leg
    Y=r@np.float32([.299,.587,.114]); q=cv2.medianBlur(r.clip(0,255).astype(np.uint8),7).astype(np.float32); y7=q@np.float32([.299,.587,.114]); yy=np.mgrid[:h,:w][0]
    w=blur(cv2.dilate(((Y-y7>22)&(r.max(-1)-r.min(-1)<72)&(Y>150)&(d<5)&(cv2.distanceTransform(near,cv2.DIST_L2,5)<5)&(yy>50)&(yy<118)).astype(np.float32),np.ones((2,2))),.6)[...,None]; r[:]=r*(1-w)+q*w; return a
A=[(185,690),(175,600),(185,530),(225,455),(275,395),(340,340),(420,300),(500,272),(580,252),(660,255),(740,257),(820,245),(900,222),(980,185),(1060,148),(1130,122),(1210,108),(1290,110),(1350,128),(1378,170),(1375,230),(1350,300),(1325,370),(1300,440),(1275,510),(1230,555),(1160,585),(1080,620),(1000,655),(930,690),(880,730),(845,785),(790,835),(720,875),(670,925),(620,980),(570,1040),(510,1095),(440,1070),(370,1025),(300,985),(262,930),(240,860),(222,790),(200,725)]
B=[(150,145),(230,160),(320,165),(400,190),(480,230),(560,265),(640,290),(720,305),(800,340),(870,375),(940,410),(1000,460),(1050,510),(1090,560),(1115,620),(1080,680),(1000,695),(920,705),(840,735),(770,770),(690,795),(620,765),(560,725),(490,690),(420,645),(350,610)]
L=[(110,125),(180,160),(260,165),(360,165),(430,190),(480,260),(530,340),(600,395),(680,415),(740,460),(820,520),(880,575),(868,650),(835,740),(790,810),(700,865),(600,875),(500,915)]
A=[(600+x/3,200+y/3) for x,y in A]; B=[(1220+x/4,100+y/4) for x,y in B]; L=[(660+x/3,130+y/3) for x,y in L]
def path(p,closed):
    p=np.array(p,float); q=np.vstack([p,p[:1]]) if closed else p
    s=np.r_[0,np.cumsum(np.hypot(*np.diff(q,axis=0).T))]; t=np.arange(int(s[-1]))
    k=np.exp(-.5*(np.arange(-15,16)/4.)**2); k/=k.sum(); f=lambda v:np.convolve(np.pad(v,15,mode="wrap" if closed else "edge"),k,"valid")
    x,y=f(np.interp(t,s,q[:,0])),f(np.interp(t,s,q[:,1])); dx,dy=np.gradient(x),np.gradient(y); l=np.hypot(dx,dy); return x,y,dx/l,dy/l
def noise(n,s,seed):
    v=np.random.default_rng(seed).normal(size=n+200); k=np.exp(-.5*(np.arange(-60,61)/s)**2); v=np.convolve(v,k,"same")[100:100+n]; return (v-v.mean())/v.std()
def rm(im,x,y): return cv2.remap(im,x.astype(np.float32),y.astype(np.float32),cv2.INTER_CUBIC,borderMode=cv2.BORDER_REPLICATE)
def rims(im,stone):
    """im, stone: float RGBA, Pietros_Cazut and Pietros_Lovit as finished."""
    out=im.copy(); H,W=im.shape[:2]
    lx,ly,ltx,lty=path(L,0)
    for name,P,cl in(("A",A,1),("B",B,0)):
        px,py,tx,ty=path(P,cl); n=len(px); x0,x1,y0,y1=int(px.min())-34,int(px.max())+34,int(py.min())-34,int(py.max())+34
        yy,xx=np.mgrid[y0:y1,x0:x1].astype(np.float32); dd=(xx[...,None]-px)**2+(yy[...,None]-py)**2; i=dd.argmin(-1); del dd
        ex,ey=xx-px[i],yy-py[i]; s=i+ex*tx[i]+ey*ty[i]; d=ex*ty[i]-ey*tx[i]   # d>0 outside the socket (the path runs clockwise)
        at=lambda v:np.interp(s,np.arange(n),v)
        def back(dn): return rm(im[...,:3],at(px)+at(ty)*dn,at(py)-at(tx)*dn)
        ping=lambda v,a,b:a+np.abs((v-a+(b-a))%(2*(b-a))-(b-a))
        # lit side: where the outward normal looks away from the light (up-left) the lip catches it
        lit=np.clip(at(np.convolve(np.pad((ty+(-tx))*-1*-1,20,mode="edge"),np.ones(41)/41,"valid"))*.7,-1,1)  # outward normal (ty,-tx) . (1,1)
        Hd=back(np.where(d<13,ping(d,13,25),d)); s0=s; s=np.where((s<22)&(name=="B"),44-s,s); Sk=back(np.where(d>-12,ping(d,-26,-12),d)); s=s0
        # the grain of the borrowed skin and fur comes from an open patch, so nothing mirrors along the edge
        def grain(bx,sg):
            q=im[bx[1]:bx[3],bx[0]:bx[2],:3]; q=(q/np.maximum(blur(q,sg),1)); q=np.hstack([q,q[:,::-1]]); q=np.vstack([q,q[::-1]]); return np.tile(q,(4,4,1))[:y1-y0,:x1-x0]
        t=np.clip((d+15)/4,0,1)[...,None]; Sk=Sk*(1-t)+blur(Sk,4)*grain((1335,185,1440,242) if name=="B" else (760,330,900,430),4)*t
        if name=="A": t=np.clip((15-d)/4,0,1)[...,None]; Hd=Hd*(1-t)+blur(Hd,4)*grain((1150,330,1330,500),4)*t
        if name=="B":  # little hide round this one: the flank's fur, in the light of the back
            don=im[330:330+(y1-y0),1180:1180+(x1-x0),:3]; fur=don/np.maximum(blur(don,8),1)
            col=don.mean((0,1))*(1.10-.10*np.clip(lit,0,1))[...,None]; Hb=col*fur
            t=np.clip((d-6)/5,0,1)[...,None]; Hd=Hb*(1-t)+im[y0:y1,x0:x1,:3]*t
        else:  # the hide loses the dark roll that lay under the cord
            q=blur(Hd,7); t=blur(Hd.mean(-1),7); ref=blur(back(np.where(d<20,24.,d)),9); w=np.clip(1-(d-8)/14,0,1)[...,None]*.6; Hd=Hd*(1-w)+Hd/np.maximum(q,1)*ref*w
        jag=3.0*noise(n,17,3)+1.7*noise(n,5,4)+.8*noise(n,1.8,5); b=at(np.clip(jag,-8,7))-1.5; e=d-b     # e>0: hide
        wd=at(np.clip(2.6+1.3*noise(n,11,6),1,6)); m=np.clip(e/1.6+.5,0,1)[...,None]
        up=np.clip(-lit,0,1); dn=np.clip(lit,0,1)
        # the lip: darkens to the crease, a dull interrupted light on the side that faces it
        lip=1-.34*np.exp(-np.clip(e,0,None)/wd)*(1-.45*dn); gl=.16*np.exp(-((e-3.2)/1.8)**2)*dn*at(np.clip(.5+.8*noise(n,9,7),0,1.4)); Hd=Hd*(lip+gl)[...,None]
        sh=1-(.62-.2*dn)*np.exp(-np.clip(-e,0,None)/(3+at(np.clip(5+2*noise(n,14,8),2,9))*(.35+.65*up))); Sk=Sk*sh[...,None]
        new=Sk*(1-m)+Hd*m
        # crumbs of the plate that stayed in the hide: the broken edge of Pietros_Lovit, unrolled
        segs={"A":[(70,58,20,8.5),(205,34,150,6),(345,74,95,9),(455,26,215,6),(560,46,40,7.5),(700,30,260,6)],"B":[(66,34,150,6),(128,70,60,8.5),(222,22,240,5),(262,40,10,7)]}[name]
        for j,(c,ln,src,hw) in enumerate(segs):
            c=c%n; u=s-c; u=(u+n/2)%n-n/2 if cl else u; r2=np.random.default_rng(50+j+(9 if name=="B" else 0))
            uu=np.arange(-ln,ln+1); prof=np.clip(1-(np.abs(uu)/(ln/2))**2.6,0,None)**.6
            nz=lambda q:np.interp(u,uu,noise(len(uu),q,int(r2.integers(1e6)))); pr=np.interp(u,uu,prof)
            top=hw*pr*(1+.16*nz(3)+.12*nz(1.3)); bot=-hw*pr*(1+.22*nz(4)+.16*nz(1.5)); v=d-at(np.clip(jag,-8,7))*.5
            al=np.clip(np.minimum(top-v,v-bot)*1.1+.2,0,1)*(np.abs(u)<ln/2)
            si=np.clip(src+ln/2+u,0,len(lx)-1); ii=np.arange(len(lx)); g=lambda q:np.interp(si,ii,q); dv=np.clip(v*1.05,-9,9)
            St=rm(stone[...,:3],g(lx)+g(lty)*dv,g(ly)-g(ltx)*dv); Y=St.mean(-1,keepdims=True)
            St=(St*.86+Y*.14)*np.float32([1.0,.93,.92])*(1.08+.0*dn-.10*up)[...,None]
            St=St*(1-.45*np.clip(1-(v-bot)/3.5,0,1)*(.4+.6*up))[...,None]
            cs=np.clip(1-np.maximum(np.maximum(v-top,bot-v),0)/5,0,1)*(pr>.05); new=new*(1-.5*cs*(1-al))[...,None]
            new=new*(1-al[...,None])+St*al[...,None]
        w=np.clip((13-d)/5,0,1)*np.clip((d+15)/6,0,1) if name=="A" else np.clip((10.5-d)/3.5,0,1)*np.clip((d+15)/6,0,1)
        if name=="B":  # the plates on the two sides stay as they are, and the ends melt in
            pl=np.zeros(w.shape,np.uint8); C=lambda q:(np.array([(1220+a/4-x0,100+b/4-y0) for a,b in q])).round().astype(np.int32)
            cv2.fillPoly(pl,[C([(-200,-100),(120,95),(200,205),(265,280),(320,380),(352,460),(345,530),(300,565),(200,590),(-200,590)])],1)
            cv2.fillPoly(pl,[C([(1035,345),(1100,440),(1150,530),(1175,640),(1200,900),(1700,900),(1700,300)])],1)
            w=w*np.clip((cv2.distanceTransform(1-pl,cv2.DIST_L2,5)-1)/3,0,1)*np.clip((s+4)/8,0,1)*np.clip((n+2-s)/10,0,1)
        o=out[y0:y1,x0:x1,:3]; o[:]=(o*(1-w[...,None])+new*w[...,None]).clip(0,255)
    return out
