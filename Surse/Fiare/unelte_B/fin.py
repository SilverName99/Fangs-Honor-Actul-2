import numpy as np, cv2
from PIL import Image
P="C:/Users/axise/Desktop/Fangs&Honor Actul 2/"
F=P+"Surse/Fiare/"
def clean(im,specks=60,lo=14,hi=240):
    a=np.array(im.convert("RGBA")).astype(np.float32); al=a[...,3]
    al=np.clip((al-lo)/(hi-lo),0,1)*255
    n,lab,st,_=cv2.connectedComponentsWithStats((al>40).astype(np.uint8),connectivity=8)
    keep=np.isin(lab,[k for k in range(1,n) if st[k,4]>=specks])
    keep=cv2.dilate(keep.astype(np.uint8),np.ones((5,5),np.uint8))>0
    al[~keep]=0
    # colour bled from the full pixels outward so no halo stays on the edge
    f=(al>=250).astype(np.float32); num=cv2.GaussianBlur(a[...,:3]*f[...,None],(0,0),2.2); den=cv2.GaussianBlur(f,(0,0),2.2)[...,None]
    ins=num/np.maximum(den,1e-4); w=np.clip((den-.03)/.1,0,1)*np.clip((250-al)/90,0,1)[...,None]
    # thin parts (hair, slime, water) hold no full pixels near: they keep their own colour
    a[...,:3]=a[...,:3]*(1-.7*w)+ins*.7*w
    a[...,3]=al
    return a
def weave(a,plot=None):
    """the model leaves a cloth-like weave (period 2.5-5 px): its narrow peaks in the spectrum are taken out"""
    al=a[...,3:]/255; rgb=a[...,:3]; bg=rgb[al[...,0]>.9].mean(0); im=rgb*al+bg*(1-al)
    H,W=im.shape[:2]; out=np.empty_like(im); fy=np.fft.fftfreq(H)[:,None]; fx=np.fft.fftfreq(W)[None]; r=np.hypot(fx,fy)
    Y=im@np.float32([.299,.587,.114]); m=np.log(np.abs(np.fft.fft2(Y))+1)
    ms=np.fft.fftshift(m).astype(np.float32); med=cv2.medianBlur(cv2.resize(ms,(W//4,H//4),interpolation=cv2.INTER_AREA),5); loc=cv2.resize(cv2.GaussianBlur(med,(0,0),12),(W,H))
    d=cv2.GaussianBlur(ms,(0,0),1.5)-loc; pk=(d>.75)&(np.fft.fftshift(r)>.14)
    if plot: Image.fromarray(np.clip((ms-ms.min())*18,0,255).astype(np.uint8)).save(plot); print("peaks px",pk.sum())
    g=1-np.clip(cv2.GaussianBlur(cv2.dilate(pk.astype(np.float32),np.ones((9,9))),(0,0),3),0,1); g=np.fft.ifftshift(g)
    for c in range(3): out[...,c]=np.fft.ifft2(np.fft.fft2(im[...,c])*g).real
    k=al[...,0:1]>.9
    a[...,:3]=np.where(k,np.clip(out,0,255),rgb); return a
def tone(a,kind,gam=None,umbra=None):
    c=a[...,:3]/255; al=a[...,3]>0
    if kind=="p": g,sh,k,thr,comp=1.15,.12,.92,.26,.85
    else: g,sh,k,thr,comp=1.0,.08,.97,.22,.62
    if gam is not None: g=gam
    if umbra is not None: sh=umbra
    Y=(c@np.float32([.299,.587,.114]))[...,None]
    d=c-Y; mx=(c.max(-1)-c.min(-1))[...,None]; t=np.where(mx>thr,thr+(mx-thr)*comp,mx)*k/np.maximum(mx,1e-4)
    if kind=="s":  # the orange blotches go a little to ochre
        w=np.clip((mx-.22)/.2,0,1); d=d+w*mx*np.float32([-.03,.012,-.02])
    Y2=np.power(np.clip(Y,0,1),g)
    if kind=="p": Y2=Y2+.06*np.sin((Y2-.33)*np.pi*1.5)*np.clip(1-np.abs(Y2-.4)*1.2,0,1)
    Y2=np.clip(Y2,0,1)
    xs=np.nonzero(al.any(0))[0]; x=np.clip((np.arange(a.shape[1])-xs[0])/max(1,xs[-1]-xs[0]),0,1)[None,:,None]
    s=1+sh*.25-sh*1.25*x
    a=a.copy(); a[...,:3]=np.clip((Y2+d*t*(Y2/np.maximum(Y,1e-3))**.8)*s,0,1)*255
    return a.astype(np.float32)
def soft(a,h):
    b=a[...,:3].clip(0,255).astype(np.uint8); return np.dstack([cv2.fastNlMeansDenoisingColored(b,None,h,h,5,13).astype(np.float32),a[...,3]]) if h else a
def save(a,path,margin=4):
    al=a[...,3]; ys,xs=np.nonzero(al>8); y0,y1,x0,x1=ys.min(),ys.max()+1,xs.min(),xs.max()+1
    b=np.zeros((y1-y0+2*margin,x1-x0+2*margin,4),np.uint8); b[margin:-margin,margin:-margin]=a[y0:y1,x0:x1].clip(0,255).round().astype(np.uint8)
    b[b[...,3]==0]=0; Image.fromarray(b).save(path); print(path.split("/")[-1],b.shape[1],b.shape[0]); return b
