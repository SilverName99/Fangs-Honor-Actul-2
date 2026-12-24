"""fin.fin(im RGBA, soft) -> cleaned & cropped; prima(name) -> author's view"""
import numpy as np,cv2
from PIL import Image,ImageDraw,ImageFont
R="C:/Users/axise/Desktop/Fangs&Honor Actul 2/"
F=R+"Surse/Fiare/"
def fin(im,soft=False,margin=12,lo=None,specks=400):
  a=np.array(im.convert("RGBA"));al=a[...,3].astype(np.float32)
  lo=lo if lo is not None else (10 if soft else 14)
  al=np.clip((al-lo)*255/((254 if soft else 245)-lo),0,255)
  hard=(al>(8 if soft else 40)).astype(np.uint8)
  n,lab,st,_=cv2.connectedComponentsWithStats(hard,connectivity=8)
  big=1+int(np.argmax(st[1:,4]))
  keep=np.zeros(n,bool);keep[big]=True
  for k in range(1,n):
    if st[k,4]>=specks: keep[k]=True
  K=cv2.dilate((keep[lab]&(hard>0)).astype(np.uint8),np.ones((5,5)))
  al=al*K
  # colour under faint pixels: taken from fuller neighbours so nothing light/dark shows at the edge
  w=(al/255)[...,None]**2;rgb=a[...,:3].astype(np.float32)
  sg=6 if soft else 3
  num=cv2.GaussianBlur(rgb*w,(0,0),sg);den=cv2.GaussianBlur(w[...,0],(0,0),sg)[...,None]
  loc=num/np.maximum(den,1e-5); t=np.clip(1-al/255*1.15,0,1)[...,None]*(den>1e-4)
  if soft: t=t*0
  rgb=rgb*(1-t)+loc*t
  out=np.dstack([np.clip(rgb,0,255),al]).round().astype(np.uint8)
  ys,xs=np.nonzero(al>5);
  c=out[ys.min():ys.max()+1,xs.min():xs.max()+1]
  return Image.fromarray(cv2.copyMakeBorder(c,margin,margin,margin,margin,cv2.BORDER_CONSTANT,value=(0,0,0,0)),"RGBA")
def put(W,im,x,base,h,flip=False,anchor="l"):
  im=im.crop(im.getchannel("A").point(lambda v:255*(v>60)).getbbox()) if False else im
  k=h/im.height;i=im.resize((round(im.width*k),round(h)),Image.LANCZOS)
  if flip:i=i.transpose(0)
  if anchor=="m":x=x-i.width//2
  W.paste(i,(int(x),int(base-i.height)),i);return i.width
def ground(w,h):
  y=np.linspace(0,1,h)[:,None];x=np.linspace(0,1,w)[None]
  v=128+22*(1-np.hypot((x-.5)*1.3,(y-.45)))-12*(y>0.86)*0
  return Image.fromarray(np.dstack([v*1.0,v*.97,v*.91]).clip(0,255).astype(np.uint8))
def font(n):return ImageFont.truetype("C:/Windows/Fonts/georgiab.ttf",n)
def prima(name,label,units,vis=None):
  W=ground(1600,1000);d=ImageDraw.Draw(W)
  im=Image.open(F+f"poze/{name}_Idle.png");v=Image.open(R+"Assets/Art/Lovituri/Vale_Stat.png")
  u=min(122,1130/(im.width/im.height*units),122)
  base=880
  d.ellipse([40,base-30,1560,base+40],fill=(118,113,104))
  put(W,v,40,base,6.6*u)
  w=im.width/im.height*units*u
  put(W,im,1570-w,base+6,units*u)
  d.text((1570-w/2,935),label,fill=(40,34,28),font=font(44),anchor="mm");d.text((230,935),"Vale",fill=(70,62,52),font=font(30),anchor="mm")
  W.save(F+f"planse/{name}_prima.jpg",quality=93)
def ceata(im,tone=(124,127,131),g=1.45,k=.9):
  """the wisps: ash, not white; thinner toward their ends; the solid body stays as painted"""
  a=np.array(im.convert("RGBA")).astype(np.float32);al=a[...,3]/255
  core=cv2.erode((al>.93).astype(np.uint8),np.ones((5,5)))
  core=cv2.GaussianBlur(cv2.dilate(core,np.ones((9,9))).astype(np.float32),(0,0),5)
  t=np.clip((.97-al)/.45,0,1)*(1-core*.6)
  L=a[...,:3]@np.float32([.299,.587,.114]); ton=np.float32(tone)
  # keep the hairs drawn inside the mist: only its mean light is brought down
  mean=cv2.GaussianBlur(L*al,(0,0),14)/np.maximum(cv2.GaussianBlur(al,(0,0),14),1e-3)
  tgt=np.clip(ton[None,None]*((L/np.maximum(mean,1))[...,None]),0,255)
  a[...,:3]=a[...,:3]*(1-t[...,None]*k)+tgt*(t[...,None]*k)
  # alpha: only where it is mist, not on the narrow edge of paws and head
  mist=cv2.GaussianBlur(((al>.04)&(al<.9)).astype(np.float32),(0,0),7);mist=np.clip((mist-.35)/.3,0,1)
  a2=np.power(al,1+(g-1)*mist)
  a[...,3]=a2*255
  return Image.fromarray(a.clip(0,255).round().astype(np.uint8),"RGBA")
def ceata(im,cap=112,g=1.35,op=.92,tint=(.985,1.0,1.02)):
  """the wisps: ash, not white; thinner toward their ends; the solid body stays as painted"""
  a=np.array(im.convert("RGBA")).astype(np.float32);al=np.clip(a[...,3]/255*1.03-.03,0,1)
  part=((al>.03)&(al<.96)).astype(np.float32)
  m=cv2.GaussianBlur(part,(0,0),12);m=np.clip((m-.25)/.45,0,1)
  L=a[...,:3]@np.float32([.299,.587,.114])
  Ls=cv2.GaussianBlur(L*al,(0,0),10)/np.maximum(cv2.GaussianBlur(al,(0,0),10),1e-3)
  s=np.where(Ls>cap,(cap+(Ls-cap)*.25)/np.maximum(Ls,1),1)
  s=1-(1-s)*m
  a[...,:3]*=s[...,None]
  gray=(a[...,:3]@np.float32([.299,.587,.114]))[...,None]*np.float32(tint)
  a[...,:3]=a[...,:3]*(1-.7*m[...,None])+gray*.7*m[...,None]
  a[...,3]=np.power(al,1+(g-1)*m)*(1-(1-op)*m)*255
  return Image.fromarray(a.clip(0,255).round().astype(np.uint8),"RGBA")
def ceata(im,cap=132,g=1.45,tint=(.99,1.0,1.015),wide=26):
  """the wisps: ash, not white; thinner toward their ends; the solid body stays as painted"""
  a=np.array(im.convert("RGBA")).astype(np.float32);al=np.clip(a[...,3]/255*1.03-.03,0,1)
  part=((al>.03)&(al<.96)).astype(np.float32)
  m=cv2.GaussianBlur(part,(0,0),9);m=np.clip((m-.3)/.4,0,1)          # true mist, not the thin edge of a paw
  mw=cv2.GaussianBlur(cv2.dilate((m>.5).astype(np.uint8),cv2.getStructuringElement(2,(2*wide+1,)*2)).astype(np.float32),(0,0),wide*.7)
  L=a[...,:3]@np.float32([.299,.587,.114])
  Ls=cv2.GaussianBlur(L*al,(0,0),8)/np.maximum(cv2.GaussianBlur(al,(0,0),8),1e-3)
  s=np.where(Ls>cap,(cap+(Ls-cap)*.2)/np.maximum(Ls,1),1); s=1-(1-s)*mw
  a[...,:3]*=s[...,None]
  gray=(a[...,:3]@np.float32([.299,.587,.114]))[...,None]*np.float32(tint)
  a[...,:3]=a[...,:3]*(1-.7*mw[...,None])+gray*.7*mw[...,None]
  a[...,3]=np.power(al,1+(g-1)*m)*255
  return Image.fromarray(a.clip(0,255).round().astype(np.uint8),"RGBA")
