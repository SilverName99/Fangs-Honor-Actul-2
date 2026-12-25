"""Lupul de ceata cel ales de autor: finisarea. Desenul nu se schimba: margini, ton, subtierea firelor, putina ceata din firele lui."""
import numpy as np,cv2
from PIL import Image
F="C:/Users/axise/Desktop/Fangs&Honor Actul 2/Surse/Fiare/"
W3=np.float32([.299,.587,.114])
X=[0,.10,.16,.22,.36,.56,.66,.78,1]
def mono(x,xs,ys):  # Fritsch-Carlson
  xs,ys=np.float64(xs),np.float64(ys);h=np.diff(xs);d=np.diff(ys)/h;m=np.r_[d[0],2/(1/d[:-1]+1/d[1:]),d[-1]]
  k=np.clip(np.searchsorted(xs,x,side="right")-1,0,len(h)-1);t=(x-xs[k])/h[k]
  return (2*t**3-3*t**2+1)*ys[k]+(t**3-2*t**2+t)*h[k]*m[k]+(-2*t**3+3*t**2)*ys[k+1]+(t**3-t**2)*h[k]*m[k+1]
def poly(ps,shape,b=6):
  m=np.zeros(shape,np.uint8)
  for p in ps:cv2.fillPoly(m,[np.int32(p)],1)
  return cv2.GaussianBlur(m.astype(np.float32),(0,0),b)
def smear(a,ang,n,wave=0):
  """trage harta pe directia ang (grade, 0=dreapta, 90=jos), cu putere care scade; pornire abrupta"""
  L=n;k=np.zeros((2*L+1,2*L+1),np.float32);c,s=np.cos(np.radians(ang)),np.sin(np.radians(ang))
  for t in np.linspace(0,L,3*L):k[int(round(L-t*s)),int(round(L-t*c))]+=(1-t/L)**1.2
  return cv2.filter2D(a,-1,k/k.sum(),borderType=cv2.BORDER_CONSTANT)
def noise(shape,ang,seed,cell=26,st=9):
  """zgomot lung pe directia parului"""
  r=np.random.default_rng(seed);d=int(np.hypot(*shape))+4;n=np.zeros((d,d),np.float32)
  for c,w in((cell,1),(cell/2.2,.6),(cell/5,.35)):
    n+=w*cv2.resize(r.random((max(2,int(d/c)),max(2,int(d/c/st)))).astype(np.float32),(d,d),interpolation=cv2.INTER_CUBIC)
  M=cv2.getRotationMatrix2D((d/2,d/2),-ang,1);n=cv2.warpAffine(n,M,(d,d),borderMode=cv2.BORDER_REFLECT)
  y,x=(d-shape[0])//2,(d-shape[1])//2;n=n[y:y+shape[0],x:x+shape[1]]
  return np.clip((n-np.percentile(n,5))/(np.percentile(n,95)-np.percentile(n,5)),0,1)
def finish(im,solid,hair,ang=12,seed=1,Y=(0,.05,.09,.15,.325,.54,.64,.77,1),dr=0,fog=.34,reach=120,thin=190,end=.60,fade=(),core_k=61,lo=12,dry=False,cap=172,lum=.22,keep=()):
  """solid/hair: masti 0..1. fade: [(x0,y0,x1,y1,taria la capat)] = corpul insusi se subtiaza pe directia aceea"""
  a=np.array(im.convert("RGBA")).astype(np.float32);al=np.clip((a[...,3]-lo)/(251-lo),0,1);h,w=al.shape
  # firimituri
  n,lab,st,_=cv2.connectedComponentsWithStats((al>.05).astype(np.uint8),connectivity=8);k=np.zeros(n,bool);k[1+np.argmax(st[1:,4])]=1
  for x,y in keep:k[lab[y,x]]=1
  k[0]=0
  if not dry:k[1:]|=st[1:,4]>900
  al*=cv2.dilate(k[lab].astype(np.uint8),np.ones((3,3)))
  # culoarea de sub marginea subtire: din interior
  g=a[...,:3];wt=(al**6)[...,None]
  def inn(sg):
    d=cv2.GaussianBlur(wt[...,0],(0,0),sg)[...,None];return cv2.GaussianBlur(g*wt,(0,0),sg)/np.maximum(d,1e-6),(d>1e-5)
  lc,ok=inn(4);t=np.clip((.97-al)/.3,0,1)[...,None]*solid[...,None]*ok;g=g*(1-t)+lc*t
  aS=np.clip((al-.25)/.68,0,1);al=al*(1-solid)+aS*solid
  # tonul, pe ce e plin
  sm=cv2.GaussianBlur(al,(0,0),6);q=np.clip((np.maximum(sm,(al>.98)*1.)-.55)/.4,0,1);q=q*q*(3-2*q);q=np.maximum(q,solid);q=np.maximum(q,.75*hair)
  L=g@W3/255;gain=mono(L.clip(0,1),X,Y)/np.maximum(L,1/255)
  if dr:
    x=np.clip((np.arange(w)/w-.35)/.45,0,1);gain=gain*(1-dr*(x*x*(3-2*x)))[None]
  g=g*(1+(gain-1)*q)[...,None]
  L=g@W3/255;s=(np.clip((.3-L)/.2,0,1)*q)[...,None];g=g*(1+s*np.float32([-.02,0,.03]))
  if not dry:
    # miezul: corpul fara fire; firele se subtiaza cu cat sunt mai departe de el
    e=cv2.getStructuringElement(cv2.MORPH_ELLIPSE,(core_k,core_k))
    core=cv2.morphologyEx((al>.9).astype(np.uint8),cv2.MORPH_OPEN,e)
    d=cv2.GaussianBlur(cv2.distanceTransform(1-core,cv2.DIST_L2,5),(0,0),5)
    u=np.clip(d/thin,0,1);th=1-(1-end)*(u*u*(3-2*u))**.8
    f=np.ones_like(al)
    yy,xx=np.mgrid[:h,:w]
    for x0,y0,x1,y1,v in fade:
      vx,vy=x1-x0,y1-y0;p=np.clip(((xx-x0)*vx+(yy-y0)*vy)/(vx*vx+vy*vy),0,1);p=p*p*(3-2*p);f*=1-(1-v)*p
    alh=al*(1-hair*(1-th*f))
    # fire albe -> cenusii
    Lh=cv2.GaussianBlur((g@W3)*al,(0,0),5)/np.maximum(cv2.GaussianBlur(al,(0,0),5),1e-3);c=np.where(Lh>cap,(cap+(Lh-cap)*.25)/np.maximum(Lh,1),1);out=hair*np.clip(d/40,0,1)
    g=g*(1-(1-c)*out)[...,None]*(1+lum*hair*np.clip(d/70,0,1))[...,None]
    # ceata: firele lui, trase mai departe si topite
    src=np.clip(al*hair*np.clip(d/30+.25,0,1),0,1);src=src*(1-core*.7)
    fg=np.zeros_like(al)
    for an,ln,wg in((ang,reach,1),(ang-14,int(reach*.7),.6),(ang+16,int(reach*.8),.7)):fg+=wg*smear(src,an,ln)
    ns=noise((h,w),ang,seed,cell=44,st=6);fg=fg*(.30+.85*ns)
    r=np.random.default_rng(seed);wv=cv2.resize(r.random((max(3,h//90),max(3,w//150))).astype(np.float32),(w,h),interpolation=cv2.INTER_CUBIC)-.5
    X0,Y0=np.meshgrid(np.arange(w,dtype=np.float32),np.arange(h,dtype=np.float32));dy=(16*np.sin(X0/48+wv*9)+wv*30)*np.clip(d/60,0,1)
    fg=cv2.remap(fg,X0,(Y0+dy).astype(np.float32),cv2.INTER_LINEAR);fg=cv2.GaussianBlur(fg,(0,0),8);fg/=max(np.percentile(fg[fg>.02],97),1e-3) if (fg>.02).any() else 1
    fg=np.clip(fg,0,1.1)*fog*(1-solid*.95)
    col=cv2.GaussianBlur(g*(al*hair)[...,None],(0,0),38)/np.maximum(cv2.GaussianBlur(al*hair,(0,0),38),1e-4)[...,None]
    cl=(col@W3)[...,None];col=(cl*.92+col*.08)*np.float32([.985,1,1.02]);col=col*np.minimum(1,146/np.maximum(cl,1))
    oa=alh+fg*(1-alh);g=(g*alh[...,None]+col*(fg*(1-alh))[...,None])/np.maximum(oa,1e-4)[...,None];al=oa
  al=np.where(al<.012,0,al)
  r=np.dstack([g.clip(0,255),al.clip(0,1)*255]).round().astype(np.uint8);r[r[...,3]==0]=0
  return Image.fromarray(r,"RGBA")
def crop(im,m,t=5):
  a=np.array(im);ys,xs=np.nonzero(a[...,3]>t);a=a[ys.min():ys.max()+1,xs.min():xs.max()+1];b=np.pad(a,((m,m),(m,m),(0,0)));return Image.fromarray(b,"RGBA"),(xs.min()-m,ys.min()-m)
def over(im,c):
  return Image.alpha_composite(Image.new("RGBA",im.size,tuple(c)+(255,)),im.convert("RGBA")).convert("RGB")
def met(im):
  a=np.array(im.convert("RGBA")).astype(np.float32);o=a[...,3]>242;L=a[...,:3]@W3/255;x=np.median(np.nonzero(o)[1]);X_=np.arange(a.shape[1])[None]*np.ones((a.shape[0],1))
  lb=cv2.cvtColor(a[...,:3]/255,cv2.COLOR_RGB2LAB)
  return "mean %.2f std %.3f p2 %.2f p50 %.2f p98 %.2f st %.2f dr %.2f a %.1f b %.1f C %.1f"%(L[o].mean(),L[o].std(),*np.percentile(L[o],[2,50,98]),L[o&(X_<x)].mean(),L[o&(X_>=x)].mean(),lb[...,1][o].mean(),lb[...,2][o].mean(),np.hypot(lb[...,1],lb[...,2])[o].mean())
