"""runda 2, Scorburar_Cazut: corpul culcat pe o parte din prima foaie (celula 5) + scoarta din foaia a doua"""
import sys;sys.path.insert(0,"C:/Users/axise/AppData/Local/Temp/claude/s/003104233612/scratchpad/fiare_A2")
import numpy as np,cv2
from PIL import Image
F="C:/Users/axise/Desktop/Fangs&Honor Actul 2/Surse/Fiare/";S="C:/Users/axise/AppData/Local/Temp/claude/s/003104233612/scratchpad/fiare_A2/"
W3=np.float32([.299,.587,.114])
def ton(a,ref,k=.8):
  f=lambda a:(a[...,3]>240,cv2.cvtColor(a[...,:3].astype(np.float32)/255,cv2.COLOR_RGB2LAB))
  m,l=f(a);mr,lr=f(ref)
  for c in range(3):
    mu,sd=l[...,c][m].mean(),l[...,c][m].std();mr_,sr=lr[...,c][mr].mean(),lr[...,c][mr].std()
    g=np.clip(1+k*(sr/sd-1),.85,1.15);l[...,c]=(l[...,c]-mu)*g+mu+k*(mr_-mu)
  a=a.copy().astype(np.float32);a[...,:3]=cv2.cvtColor(l,cv2.COLOR_LAB2RGB).clip(0,1)*255;return a
def tps(src,dst,shape):
  """for each dst pixel, where in src"""
  s=np.float64(src);d=np.float64(dst);n=len(d)
  U=lambda r2:np.where(r2>0,r2*np.log(np.maximum(r2,1e-9)),0)
  K=U(((d[:,None]-d[None])**2).sum(-1))+np.eye(n)*300;Pm=np.c_[np.ones(n),d];A=np.zeros((n+3,n+3));A[:n,:n]=K;A[:n,n:]=Pm;A[n:,:n]=Pm.T
  w=np.linalg.solve(A,np.r_[s,np.zeros((3,2))])
  yy,xx=np.mgrid[:shape[0],:shape[1]].astype(np.float64);o=w[n]+xx[...,None]*w[n+1]+yy[...,None]*w[n+2]
  for i in range(n):o+=U((xx-d[i,0])**2+(yy-d[i,1])**2)[...,None]*w[i]
  return o.astype(np.float32)
def pm(a):a=a.astype(np.float32).copy();a[...,:3]*=a[...,3:]/255;return a
def un(a):a=a.copy();a[...,:3]/=np.maximum(a[...,3:]/255,1e-3);return a.clip(0,255)
def poly(p,shape,s):
  m=np.zeros(shape,np.uint8);cv2.fillPoly(m,[np.int32(p)],255);return cv2.GaussianBlur(m.astype(np.float32)/255,(0,0),s)
idle=np.array(Image.open(S+"r1/Scorburar_Idle.png"))
A=np.array(Image.open(F+"generate/Scorburar_poze_gen.png").convert("RGBA").crop((1280,1080,2560,2160)))
B=np.array(Image.open(S+"r1/Scorburar_Cazut.png"))
al=np.clip((A[...,3].astype(np.float32)-14)*255/(245-14),0,255)
n,l,st,_=cv2.connectedComponentsWithStats((al>40).astype(np.uint8));k=1+int(np.argmax(st[1:,4]));al*=cv2.dilate((l==k).astype(np.uint8),np.ones((5,5)))
A[...,3]=al;A=ton(A,idle,.8)
PT=[((290,75),(300,392)),((385,32),(382,345)),((495,5),(510,316)),((640,27),(640,325)),((800,48),(770,362)),((910,58),(850,385)),((1075,125),(960,450)),((1165,215),(1010,505)),((1220,272),(1052,528)),
((1205,410),(1035,612)),((900,405),(815,690)),((940,425),(868,690)),((630,430),(672,735)),((745,385),(755,690)),((375,370),(455,705)),((520,235),(545,600)),((435,130),(440,490)),((330,230),(345,570))]
mp=tps([p[0] for p in PT],[p[1] for p in PT],A.shape[:2])
Bw=cv2.remap(pm(B),mp[...,0],mp[...,1],cv2.INTER_CUBIC,borderValue=0).clip(0,255)
M=[(300,380),(330,330),(500,290),(760,300),(980,400),(1062,505),(1078,560),(1070,612),(1040,630),(960,600),(905,575),(890,700),(868,712),(805,712),(785,690),(765,715),(715,715),(675,757),(640,720),(600,690),(540,690),(480,700),(455,726),(425,700),(400,640),(330,600),(318,560),(300,540),(290,470)]
if __name__=="__main__":
  from grid import grid
  m=poly(M,A.shape[:2],3)[...,None]
  C=pm(A)*(1-m)+Bw*m
  C=un(C).round().astype(np.uint8);np.save(S+"C.npy",C)
  grid(Image.fromarray(un(Bw).astype(np.uint8),"RGBA"),"gW.jpg",(125,120,110),50,(40,290,1280,980),1.5)
  grid(Image.fromarray(C,"RGBA"),"gC.jpg",(125,120,110),5000,(40,290,1280,980),1.5)
  grid(Image.fromarray(idle),"gI.jpg",(125,120,110),100)
