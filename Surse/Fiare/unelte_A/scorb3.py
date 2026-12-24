import sys;sys.path.insert(0,"C:/Users/axise/AppData/Local/Temp/claude/s/003104233612/scratchpad/fiare_A2")
from scorb2 import *
from grid import grid
def cut(src,p,s=1.0,capete=()):
  """capete: laturile rupte de-a curmezisul, cu aschii si lemn deschis"""
  a=np.array(Image.open(src).convert("RGBA")).astype(np.float32);x0,y0=np.min(p,0)-34;x1,y1=np.max(p,0)+34
  rng=np.random.default_rng(int(p[0][0]));q=[];pale=np.zeros(a.shape[:2],np.float32)
  for k,((ax,ay),(bx,by)) in enumerate(zip(p,p[1:]+p[:1])):
    L=np.hypot(bx-ax,by-ay);nx,ny=(by-ay)/L,-(bx-ax)/L;br=k in capete;n=max(1,int(L/(8 if br else 7)))
    for i,t in enumerate(np.arange(n)/n):
      o=(rng.uniform(6,24) if i%2 else -rng.uniform(2,14)) if br else rng.normal(0,1.6)
      q.append((ax+(bx-ax)*t+nx*o,ay+(by-ay)*t+ny*o))
    if br:cv2.line(pale,(int(ax+nx*10),int(ay+ny*10)),(int(bx+nx*10),int(by+ny*10)),1,34)
  m=np.zeros(a.shape[:2],np.uint8);cv2.fillPoly(m,[np.int32(np.array(q)*8)],255,shift=3,lineType=cv2.LINE_AA)
  pale=cv2.GaussianBlur(pale,(0,0),5)[...,None]*.8;l=(a[...,:3]@W3)[...,None];l=70+(l-l[m>0].mean())*.9+62
  a[...,:3]=a[...,:3]*(1-pale)+(l/132*np.float32([168,124,80])).clip(0,235)*pale
  a[...,3]*=m/255.;return pm(a[y0:y1,x0:x1])
def lay(C,p,cx,cy,rot,sx,sy,th,flip=False,gain=1.0):
  """bucata culcata pe jos: rotita, turtita, cu grosime de lemn dedesubt"""
  if flip:p=p[:,::-1]
  h,w=p.shape[:2];r=np.deg2rad(rot);R=np.array([[np.cos(r),-np.sin(r)],[np.sin(r),np.cos(r)]]);M_=np.diag([sx,sy])@R
  D=4;W_=C.shape[1];H_=C.shape[0]
  A2=np.c_[M_,np.array([cx,cy])-M_@np.array([w/2,h/2])]
  sm=cv2.GaussianBlur(p,(0,0),max(.01,.45/min(sx,sy)-.35)) if min(sx,sy)<.8 else p
  q=cv2.warpAffine(sm,A2,(W_,H_),flags=cv2.INTER_CUBIC).clip(0,255);q[...,:3]*=gain
  # grosimea
  al=q[...,3]/255;t=np.zeros_like(al)
  for d in range(1,th+1):t=np.maximum(t,np.roll(al,d,0))
  t=cv2.GaussianBlur(t,(0,0),.7)*(cv2.GaussianBlur(t,(0,0),.7)>.05)
  rng=np.random.default_rng(3);n=cv2.GaussianBlur(rng.random((H_,W_)).astype(np.float32),(0,0),sigmaX=2.2,sigmaY=.7);n=(n-n.mean())/n.std()
  yy=cv2.GaussianBlur(al,(0,0),2)
  shade=np.clip(.62+.13*n+.25*yy,.3,1.1);wood=np.float32([150,108,68])*shade[...,None]
  xs=np.nonzero(al.max(0)>.5)[0];g=np.interp(np.arange(W_),[xs.min(),xs.max()],[1.08,.72])[None,:,None]
  wood=wood*g;T=np.dstack([wood*t[...,None],t*255])
  L=T*(1-al[...,None])+q
  return C*(1-L[...,3:]/255)+L
m=poly(M,A.shape[:2],3)[...,None]
keep=poly([(1015,520),(1040,498),(1110,495),(1110,640),(1015,640)],A.shape[:2],5)[...,None]   # radacina cozii: ramane desenul de dedesubt
a0=pm(A);C=a0*(1-m)+(Bw+keep*a0*(1-Bw[...,3:]/255))*m
# sangele: mai putin si mai inchis
u=un(C);R_=u[...,0]-u[...,1];z=poly([(225,760),(290,760),(300,920),(225,920)],A.shape[:2],4)
r=np.clip((R_-52)/30,0,1)*z;lum=(u[...,:3]@W3)[...,None];u[...,:3]=u[...,:3]*(1-r[...,None]*.6)+(lum*np.float32([1.0,.55,.45])*.8)*(r[...,None]*.6)
drop=poly([(225,896),(290,896),(290,925),(225,925)],A.shape[:2],1);u[...,3]*=1-drop
C=np.pad(pm(u),((0,40),(0,0),(0,0)))
I=S+"r1/Scorburar_Idle.png";Lv=S+"r1/Scorburar_Lovit.png"
Bf=S+"r1/Scorburar_Cazut.png"
f1=cut(Bf,[(890,186),(912,196),(938,212),(962,246),(988,290),(1004,330),(1012,352),(1000,372),(985,378),(972,396),(955,404),(940,428),(938,404),(946,372),(944,340),(934,300),(916,258),(898,216)])
f2=cut(Bf,[(536,232),(560,224),(600,226),(632,250),(655,290),(646,320),(634,336),(636,372),(632,432),(616,398),(602,392),(596,366),(580,344),(572,310),(556,278)])
# aschiile din Scorburar_Lovit
l3=np.array(Image.open(Lv)).astype(np.float32);n,lb,st,_=cv2.connectedComponentsWithStats((l3[...,3]>60).astype(np.uint8))
sp=[]
for k in sorted(range(1,n),key=lambda k:-st[k,4])[1:5]:
  x,y,w,h=st[k,:4];b=l3[y-3:y+h+3,x-3:x+w+3].copy();b[...,3]*=cv2.dilate((lb==k).astype(np.uint8),np.ones((3,3)))[y-3:y+h+3,x-3:x+w+3];sp.append(pm(b));print(w,h)
C=lay(C,f1,868,946,100,1.0,.72,5)
C=lay(C,f2,372,934,-98,.95,.7,5,flip=True)
C=lay(C,sp[0],1085,902,28,.95,.8,3)
C=lay(C,sp[1],720,978,10,1.0,.9,2)
C=lay(C,sp[2],508,962,-15,1.0,.9,2)
C=lay(C,sp[3],1010,948,25,1.0,.9,2)
C=un(C).round().astype(np.uint8);al=C[...,3];ys,xs=np.nonzero(al>8)
C=C[ys.min():ys.max()+1,xs.min():xs.max()+1];C=np.pad(C,((4,4),(4,4),(0,0)));C[C[...,3]==0]=0
a=C.astype(np.float32);z=poly([(955,175),(988,180),(1000,205),(985,217),(958,212)],a.shape[:2],3)   # pata de la radacina cozii
L=a[...,:3]@W3;ref=np.float32([92,68,52]);a[...,:3]=a[...,:3]*(1-z[...,None]*.85)+ref*(.55+L/110*.45)[...,None]*z[...,None]*.85;n=np.clip((a[...,3]/255-.35)/.5,0,1);a[...,3]=a[...,3]*(1-z)+n*255*z
w=(a[...,3:]/255)**3;q=cv2.GaussianBlur(a[...,:3]*w,(0,0),3)/np.maximum(cv2.GaussianBlur(w[...,0],(0,0),3)[...,None],1e-5);t=np.clip(1-a[...,3:]/255*1.15,0,1)
a[...,:3]=a[...,:3]*(1-t)+q*t;C=a.clip(0,255).round().astype(np.uint8);C[C[...,3]==0]=0
im=Image.fromarray(C,"RGBA");im.save(S+"Scorburar_Cazut.png");print(im.size,"beast bottom offset",ys.max()-ys.min())
grid(im,"gC.jpg",(125,120,110),5000,None,1.5);grid(im,"gP.jpg",(125,120,110),5000,(180,560,1214,689),1.9);grid(im,"gCd.jpg",(22,26,22),5000,None,1.5)
from lup2 import met
print(met(Image.open(I)),"\n",met(im),"\n",met(Image.open(S+"r1/Scorburar_Ferit.png")))
