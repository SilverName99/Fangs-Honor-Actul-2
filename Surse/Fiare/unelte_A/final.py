import sys;sys.path.insert(0,"C:/Users/axise/AppData/Local/Temp/claude/s/003104233612/scratchpad/fiare_A")
from fin import *
from lupi import lin
P=F+"poze/";M=4
def lab(im):
  a=np.array(im);m=a[...,3]>240;l=cv2.cvtColor(a[...,:3].astype(np.float32)/255,cv2.COLOR_RGB2LAB);return a,m,l
def ton(im,ref,k=.8):
  """mean and spread of light and colour brought toward the reference"""
  a,m,l=lab(im);_,mr,lr=lab(ref)
  for c in range(3):
    mu,sd=l[...,c][m].mean(),l[...,c][m].std();mr_,sr=lr[...,c][mr].mean(),lr[...,c][mr].std()
    g=np.clip(1+k*(sr/sd-1),.85,1.15);l[...,c]=(l[...,c]-mu)*g+mu+k*(mr_-mu)
  l[...,0]=l[...,0].clip(0,100)
  a=a.copy();a[...,:3]=(cv2.cvtColor(l,cv2.COLOR_LAB2RGB).clip(0,1)*255).round();return Image.fromarray(a,"RGBA")
def iris(im,pts,r=9):
  a=np.array(im).astype(np.float32);yy,xx=np.mgrid[:a.shape[0],:a.shape[1]]
  for x,y in pts:
    m=np.exp(-(((xx-x)**2+(yy-y)**2)/(2*r*r))**2)[...,None];g=a[...,:3];L=(g@np.float32([.299,.587,.114]))[...,None]
    a[...,:3]=g*(1-m)+(L+(g-L)*.3)*np.where(L>90,1.1,1)*m
  return Image.fromarray(a.clip(0,255).round().astype(np.uint8),"RGBA")
num={}
# --- Scorburar
idle=fin(Image.open(F+"generate/Scorburar_Idle_gen1.png"),margin=12);idle.save(P+"Scorburar_Idle.png");H=idle.height-24
s2=Image.open(F+"generate/Scorburar_poze_gen2.png").convert("RGBA")
al=np.array(s2)[...,3];print("sheet2 borders",[int((al[:,x]>40).sum()) for x in (1279,1280,1310,1330,2560,2620,2680)],int((al[1080]>40).sum()),int((al[1090]>40).sum()))
print([ (int(np.nonzero((al[r0:r1]>40).any(0))[0][0]),int(np.nonzero((al[r0:r1]>40).any(0))[0][-1])) for r0,r1 in ((0,1080),(1100,2160))])
def comp(box,seed):
  """the pose that holds the seed point, wherever the cell borders fall, plus its near splinters"""
  a=np.array(s2);m=(a[...,3]>40).astype(np.uint8);n,l,st,_=cv2.connectedComponentsWithStats(m)
  k=l[seed[1],seed[0]];mk=cv2.dilate((l==k).astype(np.uint8),np.ones((9,9)));a[...,3]=a[...,3]*mk
  x,y,w,h=st[k,:4];return Image.fromarray(a,"RGBA").crop((max(0,x-20),max(0,y-20),x+w+20,y+h+20))
for n,src,k in (("Laba",comp(0,(700,600)),.76),("Ferit",comp(0,(600,1750)),.74),("Cazut",comp(0,(2000,1750)),.74),
                ("Bustean",Image.open(F+"generate/Scorburar_Bustean_gen3.png"),1.13),("Lovit",Image.open(F+"generate/Scorburar_Lovit_gen3.png"),1.0)):
  i=fin(src,margin=M,specks=120);i=ton(i,idle,.75 if n not in("Bustean",) else .45);i.save(P+f"Scorburar_{n}.png");num["Scorburar_"+n]=round(i.height/k/(H+2*M),2);print(n,i.size)
fin(Image.open(F+"generate/Scorburar_Idle_gen1.png"),margin=M).save(P+"Scorburar_Stat.png")
# --- Lupul de ceata
g2=lin(ceata(Image.open(F+"generate/LupCeata_Idle_gen2.png"),cap=116,g=1.6))
idle=fin(g2,soft=True,margin=12);idle.save(P+"LupCeata_Idle.png");H=idle.height-24;fin(g2,soft=True,margin=M).save(P+"LupCeata_Stat.png")
im=Image.open(F+"generate/LupCeata_poze_gen.png").convert("RGBA")
eyes={"Ceata":[(770,303),(853,308)],"Muscatura":[(201,255),(125,252)],"Ferit":[(828,531),(753,507)]}
for n,box,s in (("Muscatura",(0,0,1308,1080),1),("Ceata",(1308,0,2560,1080),1),("Lovit",(2560,0,3840,1080),1),("Ferit",(0,1080,1290,2160),1),("Cazut",(1280,1080,2560,2160),0)):
  i=im.crop(box); i=lin(i) if s else i
  i=fin(i,soft=bool(s),margin=12,lo=None if s else 60)
  if n in eyes:i=iris(i,eyes[n])
  i=ton(i,idle,.6) if n!="Cazut" else i
  i=i.crop((8,8,i.width-8,i.height-8));i.save(P+f"LupCeata_{n}.png");num["LupCeata_"+n]=round(i.height/.72/(H+2*M),2);print(n,i.size)
for n in ("Idle","Stat","Muscatura","Ceata","Lovit","Ferit","Cazut"):
  i=Image.open(P+f"LupCeata_{n}.png");a=np.array(i).astype(np.float32);a[...,:3]*=(.97 if n=="Cazut" else .94)
  L=np.maximum(a[...,:3]@np.float32([.299,.587,.114]),1);a[...,:3]*=(np.where(L>118,118+(L-118)*.72,L)/L)[...,None]
  if n=="Cazut":a[...,3]=np.clip(a[...,3]*1.6,0,255)
  Image.fromarray(a.clip(0,255).round().astype(np.uint8),"RGBA").save(P+f"LupCeata_{n}.png")
# --- fete
for n,(x,y,s) in {"Scorburar":(0,340,620),"LupCeata":(0,130,520)}.items():
  i=Image.open(P+n+"_Idle.png");i=i.crop((x,y,x+s,y+s)).resize((240,240),3);i.save(P+n+"_Fata.png")
prima("Scorburar","Scorburarul",4.7);prima("LupCeata","Lupul de ceață",4.23)
import json;json.dump(num,open("C:/Users/axise/AppData/Local/Temp/claude/s/003104233612/scratchpad/fiare_A/num.json","w"));print(num)
