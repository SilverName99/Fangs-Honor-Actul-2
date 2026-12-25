import sys;sys.path.insert(0,"C:/Users/axise/AppData/Local/Temp/claude/s/003104233612/scratchpad/lup_ales")
from lup3 import *
from PIL import ImageDraw,ImageFilter
O="C:/Users/axise/AppData/Local/Temp/claude/s/003104233612/scratchpad/lup_ales/"
def lin(im,sg=1.5):
  """tesatura fina din ceata, netezita; firele pline raman"""
  a=np.array(im).astype(np.float32);al=a[...,3]/253
  b=cv2.GaussianBlur((al<.9).astype(np.float32),(0,0),6)*np.clip((.95-al)/.25,0,1);w=al[...,None]+1e-3
  sm=cv2.GaussianBlur(a[...,:3]*w,(0,0),sg)/cv2.GaussianBlur(w,(0,0),sg)[...,None]
  a[...,:3]=a[...,:3]*(1-b[...,None])+sm*b[...,None];a[...,3]=a[...,3]*(1-b)+cv2.GaussianBlur(a[...,3],(0,0),1.1)*b
  return Image.fromarray(a.clip(0,255).round().astype(np.uint8),"RGBA")
def iris(a,pts,r=5):
  yy,xx=np.mgrid[:a.shape[0],:a.shape[1]]
  for x,y in pts:
    m=np.exp(-(((xx-x)**2+(yy-y)**2)/(2*r*r))**2)[...,None];g=a[...,:3];L=(g@W3)[...,None];a[...,:3]=g*(1-m)+(L+(g-L)*.25)*np.where(L>90,1.06,1)*m
  return a
C={
"Muscatura":dict(box=(0,180,1648,1000),ang=8,
  solid=[[(130,330),(250,290),(420,250),(600,250),(600,330),(420,400),(330,450),(250,520),(120,520)],[(0,700),(250,640),(480,560),(520,660),(400,760),(150,920),(0,920)]],
  firm=[[(0,150),(620,180),(640,400),(480,640),(0,950)]],fade=[(900,400,1500,580,.40)],eyes=[(299,345)],hf=1),
"Ceata":dict(box=(1655,100,2700,1060),ang=172,
  solid=[[(2260,110),(2470,110),(2470,240),(2500,330),(2440,420),(2390,480),(2270,490),(2270,300)],[(2400,680),(2480,640),(2540,820),(2660,950),(2660,1050),(2500,1050)]],
  firm=[[(2270,100),(2700,100),(2700,1060),(2430,1060),(2390,640),(2290,490)]],fade=[(2330,430,1960,500,.34)],eyes=[(2311,349),(2374,347)],hf=1),
"Lovit":dict(box=(2770,20,3840,1090),ang=14,
  solid=[[(2950,30),(3420,130),(3420,235),(3280,240),(3060,215),(2950,215)],[(2780,350),(3000,400),(3060,520),(2960,640),(2950,830),(2770,830)],[(3300,650),(3370,640),(3440,800),(3500,900),(3420,1080),(3260,1080),(3370,960),(3300,780)],[(3470,800),(3560,820),(3650,880),(3620,1000),(3590,1080),(3460,1080),(3540,960),(3480,880)]],
  firm=[[(2770,20),(3420,20),(3420,230),(3200,300),(3000,560),(3060,560),(2960,860),(2770,860)]],fade=[(3600,800,3800,960,.6)],eyes=[],hf=1),
"Ferit":dict(box=(0,1090,1224,2160),ang=184,
  solid=[[(620,1330),(700,1270),(760,1215),(860,1130),(1020,1130),(1020,1220),(940,1240),(860,1290),(780,1380),(640,1420)],[(560,1700),(680,1740),(640,1800),(610,2000),(590,2130),(330,2130),(330,2030),(480,1880)],[(830,1760),(920,1840),(990,1920),(1000,1880),(1110,1930),(1100,2030),(1060,2130),(780,2130),(880,1960)]],
  firm=[[(740,1210),(860,1100),(1030,1110),(1030,1240),(900,1500),(900,1650),(620,1700),(640,1420),(700,1270)]],fade=[(1100,1800,1190,1980,.6)],eyes=[(757,1291)],hf=1),
"Cazut":dict(box=(1226,1470,2540,1940),ang=0,solid=[[(1200,1400),(2560,1400),(2560,2000),(1200,2000)]],firm=[],fade=[],eyes=[],dry=True),
"Cazut2":dict(box=(2585,1450,3840,2070),ang=0,solid=[[(2560,1400),(3840,1400),(3840,2100),(2560,2100)]],firm=[],fade=[],eyes=[],dry=True),
}
def pose(n,sheet,**kw):
  c=C[n];b=c["box"];x0,y0,x1,y1=b[0]-140,b[1]-90,b[2]+140,b[3]+90;im=Image.new("RGBA",(x1-x0,y1-y0),(0,0,0,0));im.paste(sheet.crop(b),(140,90));sh=(y1-y0,x1-x0);T=lambda P:[[(x-x0,y-y0) for x,y in p] for p in P]
  solid=poly(T(c["solid"]),sh,5) if not c.get("dry") else np.ones(sh,np.float32)
  hair=np.clip(1-solid-(poly(T(c["firm"]),sh,14) if c["firm"] else 0),0,1) if not c.get("dry") else np.zeros(sh,np.float32)
  a=np.array(im).astype(np.float32);a=iris(a,[(x-x0,y-y0) for x,y in c["eyes"]]);im=Image.fromarray(a.clip(0,255).astype(np.uint8),"RGBA")
  if not c.get("dry"):im=lin(im)
  P=dict(ang=c["ang"],fade=[(a-x0,b-y0,e-x0,f-y0,v) for a,b,e,f,v in c["fade"]],dry=c.get("dry",False),reach=90,thin=125,core_k=41,end=.72,fog=.17,dr=0,seed=3);P.update(kw)
  return finish(im,solid,hair,**P)
def sheet():
  s=Image.open(F+"generate/LupCeata_ales_poze_gen2.png").convert("RGBA")
  m=Image.new("L",(s.width,s.height),255);k=8;q=Image.new("L",(300*k,120*k),255)
  P=[(892,1189),(905,1177),(925,1158),(1000,1150),(1012,1181),(980,1182.6),(950,1183),(930,1183.6),(915,1185.5),(904,1188)]
  ImageDraw.Draw(q).polygon([((x-780)*k,(y-1100)*k) for x,y in P],fill=0);m.paste(q.resize((300,120),3).filter(ImageFilter.GaussianBlur(.7)),(780,1100))
  a=np.array(s);a[...,3]=(a[...,3]*(np.array(m)/255.)).round().astype(np.uint8);a=np.array(a)
  # o dunga alba, dreapta, ramasa in burta la Muscatura
  y0,y1,x0,x1=470,640,905,975;q=a[y0:y1,x0:x1].astype(np.float32);bg=cv2.GaussianBlur(q,(0,0),7);df=(q@np.float32([.299,.587,.114,0]))-(bg@np.float32([.299,.587,.114,0]))
  col=cv2.GaussianBlur(np.maximum(df,0),(0,0),sigmaX=.8,sigmaY=14).mean(0);cx=int(col[8:-8].argmax())+8;print("dunga la x",x0+cx,"tarie",col[cx].round(1))
  # in locul ei, blana de alaturi (26 px la dreapta), cu lumina locului
  Z=a[y0:y1,x0-20:x1+40].astype(np.float32);lw=cv2.GaussianBlur(cv2.medianBlur(a[y0:y1,x0-20:x1+40].copy(),13).astype(np.float32),(0,0),9);src=np.roll(Z-lw,-26,1)+lw
  w=np.zeros(Z.shape[:2],np.float32);w[24:-24,20+cx-5:20+cx+6]=1;w=cv2.GaussianBlur(w,(0,0),2.2)[...,None]
  a[y0:y1,x0-20:x1+40]=(Z*(1-w)+src*w).clip(0,255).astype(np.uint8);return Image.fromarray(a,"RGBA")
def view(ims,out,ground=((24,28,24),(225,222,214),(134,130,122))):
  w=max(i.width for i in ims);h=sum(i.height for i in ims);W=Image.new("RGB",(w*len(ground),h))
  y=0
  for i in ims:
    for k,c in enumerate(ground):W.paste(Image.new("RGB",(w,i.height),c),(k*w,y));W.paste(over(i,c),(k*w,y))
    y+=i.height
  W.save(O+out,quality=91)
if __name__=="__main__":
  s=sheet();r={n:pose(n,s) for n in C}
  print("idle",met(Image.open(O+"idle_full.png")))
  for n,i in r.items():print(n,met(i));i.save(O+f"p_{n}.png")
  view([r["Muscatura"],r["Ceata"]],"v2a.jpg");view([r["Lovit"],r["Ferit"]],"v2b.jpg");view([r["Cazut"],r["Cazut2"]],"v2c.jpg");s.crop((800,430,1080,680)).resize((1120,1000),3).convert("RGB").save(O+"dunga.jpg")
