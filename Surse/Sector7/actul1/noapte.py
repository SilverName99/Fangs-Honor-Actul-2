"""Noaptea hărții noi, din zi, fără generare: culorile zi -> noapte se învață din perechea veche, bucată cu bucată; focul Kaiei
își păstrează lumina, iar fortul are o fereastră aprinsă la baracă, în locul luminii din curtea vechiului castel.
    python -I -X utf8 Surse/Sector7/actul1/noapte.py        (după compune.py; scrie sector_noapte.png, aici)"""
import cv2, numpy as np
from PIL import Image
AICI='Surse/Sector7/actul1/'
I=lambda f: np.asarray(Image.open(f).convert('RGB'),np.float32)/255
Z0,N0,Z1=I('Surse/Sector7/generate/v9_zi.png'),I('Surse/Sector7/generate/v9_noapte.png'),I(AICI+'sector_zi.png')
M=np.asarray(Image.open(AICI+'masca.png'),np.float32)/255
gauss=lambda x,s: cv2.GaussianBlur(x,(0,0),s)
# places: what is learned from (around the change), the fires of the old night
LOC=[((1300,0,2660,760),[]),((3060,300,3700,1080),[(3330,910,150)]),((1960,600,3040,1300),[(2328,1176,210),(2502,1010,40)])]
def tras(d):
    r,g,b=d[...,0],d[...,1],d[...,2]; s=gauss(d,14); p=np.float32([.3,.59,.11]); l,sl=d@p,s@p
    return np.stack([np.ones_like(r),r,g,b,r*r,g*g,b*b,r*g,r*b,g*b,l**3,s[...,0],s[...,1],s[...,2],sl*sl,l*sl,(r-b)*sl],-1)
N1=N0.copy(); rng=np.random.default_rng(7)
for (x0,y0,x1,y1),foc in LOC:
    a,n,b,m=(q[y0:y1,x0:x1] for q in (Z0,N0,Z1,M)); h,w=m.shape
    Y,X=np.mgrid[0:h,0:w].astype(np.float32); cinstit=np.ones((h,w),bool)
    for fx,fy,r in foc: cinstit&=np.hypot(X+x0-fx,Y+y0-fy)>r
    apr=gauss((m>.05).astype(np.float32),60)+.03; T=tras(a); k=T.shape[-1]
    i=rng.choice(np.flatnonzero(cinstit.ravel()),min(300000,int(cinstit.sum())),replace=False)
    A,B,W=T.reshape(-1,k)[i],n.reshape(-1,3)[i],apr.ravel()[i]; sw=np.sqrt(W)[:,None]
    for _ in range(4):
        C,*_=np.linalg.lstsq(A*sw,B*sw,rcond=None); e=np.abs(A@C-B).max(1); sw=np.sqrt(W/(1+(e/.05)**2))[:,None]
    v,u=np.clip(T@C,0,1),np.clip(tras(b)@C,0,1); print((x0,y0),'eroarea mijlocie',round(float(np.median(e)),3))
    bun=(cinstit&(m<.02)&(np.abs(v-n).max(2)<.12)).astype(np.float32)
    cor=np.stack([gauss((n[...,c]-v[...,c])*bun,40) for c in range(3)],-1)/(gauss(bun,40)[...,None]+.05); u=np.clip(u+cor,0,1)
    if x0==1960:                     # the camp's fire: its light, by distance, over the new things around it
        fx,fy=2328-x0,1176-y0; d=np.hypot(X-fx,(Y-fy)*1.25); rez=np.clip(n-np.clip(v+cor,0,1),0,1)
        for c in range(3):
            pr=np.array([np.median(rez[...,c][(d>=q)&(d<q+10)&(a.mean(2)>.25)]) for q in range(0,220,10)]); pr=np.convolve(np.pad(pr,1,'edge'),[.25,.5,.25],'valid')
            L=np.interp(d,np.arange(5,220,10),pr,right=0)*np.clip((215-d)/60,0,1); med=gauss(b[...,c],30)
            u[...,c]=np.clip(u[...,c]+L*np.clip(b[...,c]/np.maximum(med,.1),.3,1.6),0,1)
    out=n*(1-m[...,None])+u*m[...,None]
    if x0==3060:                     # the barrack's window and its small light
        fx,fy=3369-x0,943-y0; d=np.hypot(X-fx,Y-fy); hl=np.exp(-(d/26)**2)[...,None]*np.float32([.42,.24,.07])*np.clip(b.mean(2)*2.2,.25,1)[...,None]
        f=((np.abs(X-fx)<=4)&(np.abs(Y-fy)<=5)).astype(np.float32); f=gauss(f,.8)[...,None]; out=np.clip((out+hl)*(1-f)+np.float32([1,.74,.34])*f,0,1)
    N1[y0:y1,x0:x1]=out
Image.fromarray(np.rint(N1*255).astype(np.uint8)).save(AICI+'sector_noapte.png')
