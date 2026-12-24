"""runda 2, lupul de ceata: ton (doar partile clare), margini stranse la labe, bot, urechi"""
import sys;sys.path.insert(0,"C:/Users/axise/AppData/Local/Temp/claude/s/003104233612/scratchpad/fiare_A2")
import numpy as np,cv2
from PIL import Image
S="C:/Users/axise/AppData/Local/Temp/claude/s/003104233612/scratchpad/fiare_A2/"
P="C:/Users/axise/Desktop/Fangs&Honor Actul 2/Surse/Fiare/poze/"
W3=np.float32([.299,.587,.114])
X=[0,.10,.16,.22,.36,.56,.63,.75,1];Y=[0,.05,.09,.14,.33,.63,.74,.87,1]
def mono(x,xs,ys):  # Fritsch-Carlson
  xs,ys=np.float64(xs),np.float64(ys);h=np.diff(xs);d=np.diff(ys)/h;m=np.r_[d[0],2/(1/d[:-1]+1/d[1:]),d[-1]]
  k=np.clip(np.searchsorted(xs,x,side="right")-1,0,len(h)-1);t=(x-xs[k])/h[k]
  return (2*t**3-3*t**2+1)*ys[k]+(t**3-2*t**2+t)*h[k]*m[k]+(-2*t**3+3*t**2)*ys[k+1]+(t**3-t**2)*h[k]*m[k+1]
POLY={
"Stat":[[(0,110),(110,110),(330,130),(330,300),(300,560),(0,570)],
  [(280,610),(440,650),(405,780),(395,1111),(160,1111),(170,980),(280,850)],
  [(525,700),(655,710),(640,800),(645,1111),(430,1111),(440,980),(510,850)],
  [(975,560),(1040,600),(1180,780),(1180,915),(1230,930),(1190,1111),(985,1111),(1000,980),(1100,900),(1110,800),(1020,700)],
  [(1280,700),(1380,760),(1440,880),(1520,890),(1525,1111),(1335,1111),(1350,980),(1385,900),(1340,800)]],
"Muscatura":[[(40,110),(370,110),(370,220),(230,400),(200,470),(100,470),(40,300)],
  [(0,420),(270,370),(400,480),(430,530),(250,610),(220,660),(0,660)]],
"Ceata":[[(800,480),(862,425),(1000,650),(1081,680),(1081,769),(910,769),(880,650),(785,560)]],
"Lovit":[[(915,10),(990,10),(1000,75),(915,75)],[(1060,150),(1156,180),(1156,245),(1090,250)],
  [(665,480),(760,400),(800,420),(800,500),(925,500),(965,590),(900,745),(795,745),(795,660),(870,600),(800,560),(760,615),(665,615)],
  [(370,695),(520,705),(400,790),(340,870),(345,964),(195,964),(200,900),(270,800),(290,740)],
  [(545,700),(745,620),(750,690),(620,780),(700,845),(785,855),(785,930),(600,930),(480,800),(480,765)]],
"Ferit":[[(140,680),(205,685),(225,740),(215,800),(290,825),(290,902),(135,902),(135,760)],
  [(430,670),(600,660),(505,740),(600,775),(680,800),(680,855),(520,855),(375,770),(375,720)],
  [(600,650),(700,610),(800,650),(860,650),(930,630),(1000,750),(1129,825),(1129,902),(960,902),(910,800),(865,750),(870,875),(735,875),(715,730)],
  [(660,560),(720,560),(720,645),(675,635)]]}
def mask(n,shape):
  m=np.zeros(shape,np.uint8)
  for p in POLY.get(n,[]):cv2.fillPoly(m,[np.int32(p)],1)
  return cv2.GaussianBlur(m.astype(np.float32),(0,0),6)
def edge(a,m,lo=.25,hi=.93):
  al=a[...,3]/255
  w=(al**10)[...,None]
  num=cv2.GaussianBlur(a[...,:3]*w,(0,0),3.5);den=cv2.GaussianBlur(w[...,0],(0,0),3.5)[...,None]
  t=np.clip((.98-al)/.25,0,1)[...,None]*m[...,None]*(den>1e-4)
  a[...,:3]=a[...,:3]*(1-t)+num/np.maximum(den,1e-5)*t
  n=np.clip((al-lo)/(hi-lo),0,1)
  a[...,3]=(al*(1-m)+n*m)*255
  return a
def ton(a,m,dr=0,warm=.45):
  # taria vine din alfa netezita (altfel ceata prinde fire de contur); in zonele clare e plina pana la margine
  al=a[...,3]/255;sm=cv2.GaussianBlur(al,(0,0),7);al=np.minimum(np.maximum(sm,cv2.GaussianBlur((al>.985).astype(np.float32),(0,0),2.5)),1)
  w=np.clip((al-.6)/.35,0,1);w=(w*w*(3-2*w));w=np.maximum(w,m)
  L=(a[...,:3]@W3)/255
  g=mono(L,X,Y)/np.maximum(L,1/255)
  if dr:
    x=np.clip((np.arange(a.shape[1])/a.shape[1]-.38)/.4,0,1);g=g*(1-dr*(x*x*(3-2*x)))[None]
  a[...,:3]*=(1+(g-1)*w)[...,None]
  # calda, foarte putin, doar pe ce e luminat
  L2=(a[...,:3]@W3)/255;q=(np.clip((L2-.38)/.3,0,1)*w*warm)[...,None]
  a[...,:3]*=1+q*np.float32([.025,0,-.045]);
  # si un strop de albastru in umbre
  s=(np.clip((.3-L2)/.2,0,1)*w)[...,None];a[...,:3]*=1+s*np.float32([-.02,0,.03])
  return a.clip(0,255)
def do(n):
  a=np.array(Image.open(S+f"r1/LupCeata_{n}.png")).astype(np.float32)
  m=mask(n,a.shape[:2]) if n!='Cazut' else np.ones(a.shape[:2],np.float32);a=edge(a,m) if n!='Cazut' else a;a=ton(a,m,.14 if n in("Stat",) else 0)
  return Image.fromarray(a.round().astype(np.uint8),"RGBA")
def met(im):
  a=np.array(im.convert("RGBA")).astype(np.float32);o=a[...,3]>242;L=a[...,:3]@W3/255;xs=np.nonzero(o)[1];x=np.median(xs);X_=np.arange(a.shape[1])[None]*np.ones((a.shape[0],1))
  hi=o&(L>np.percentile(L[o],85));lab=cv2.cvtColor(a[...,:3]/255,cv2.COLOR_RGB2LAB)
  return "mean %.2f std %.3f p2 %.2f p50 %.2f p98 %.2f  st %.2f dr %.2f  hi a %.1f b %.1f all a %.1f b %.1f"%(L[o].mean(),L[o].std(),*np.percentile(L[o],[2,50,98]),L[o&(X_<x)].mean(),L[o&(X_>=x)].mean(),lab[...,1][hi].mean(),lab[...,2][hi].mean(),lab[...,1][o].mean(),lab[...,2][o].mean())
def width(im,m):
  """mean thickness of the soft edge inside the mask: area of 0.05-0.95 / length of the 0.5 line"""
  al=np.array(im)[...,3]/255.;o=m>.9;band=((al>.05)&(al<.95)&o).sum();h=(al>.5).astype(np.uint8);ln=((h-cv2.erode(h,np.ones((3,3))))>0)&o
  return round(band/max(ln.sum(),1),2)
if __name__=="__main__":
  R="C:/Users/axise/Desktop/Fangs&Honor Actul 2/"
  for f in (R+"Surse/Lup/lup_idle.png",R+"Assets/Art/Lovituri/Lup_Atac.png",R+"Assets/Art/Lovituri/Lup_Lovit.png",R+"Assets/Art/Lovituri/Mistret_Lovit.png"):print(f[-16:],met(Image.open(f)))
  for n in "Stat Muscatura Ceata Lovit Ferit Cazut".split():
    o=Image.open(S+f"r1/LupCeata_{n}.png");i=do(n);i.save(S+f"LupCeata_{n}.png");m=mask(n,o.size[::-1])
    print(n,"\n  ",met(o),width(o,m),"\n  ",met(i),width(i,m))
  import grid
  for n in "Stat Lovit Muscatura Ceata Ferit Cazut".split(): grid.grid(Image.open(S+f"LupCeata_{n}.png"),f"n_{n}.jpg",st=5000)
