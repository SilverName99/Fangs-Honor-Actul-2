import sys;sys.path.insert(0,"C:/Users/axise/AppData/Local/Temp/claude/s/003104233612/scratchpad/lup_ales")
import numpy as np,cv2
from PIL import Image,ImageDraw,ImageFilter
import schita as K
O=K.O;F="C:/Users/axise/Desktop/Fangs&Honor Actul 2/Surse/Fiare/"
g=Image.open(F+"generate/LupCeata_ales_poze_gen1.png").convert("RGBA");id_=Image.open(F+"generate/LupCeata_Idle_gen1.png").convert("RGBA")
def wipe(im,poly,b=14):
  m=Image.new("L",im.size,255);ImageDraw.Draw(m).polygon([(int(x*1.4907),int(y*1.4907)) for x,y in poly],fill=0);m=m.filter(ImageFilter.GaussianBlur(b))
  a=np.array(im);a[...,3]=(a[...,3]*(np.array(m)/255.)).astype(np.uint8);return Image.fromarray(a,"RGBA")
g=wipe(g,[(560,190),(720,120),(1130,120),(1130,430),(990,430),(900,350),(800,240),(650,215)])
g=wipe(g,[(590,380),(690,400),(760,455),(600,440)],6)
g=wipe(g,[(1160,200),(1420,170),(1490,250),(1480,420),(1330,640),(1160,640)],30)
g=wipe(g,[(2240,190),(2540,100),(2540,310),(2400,330),(2300,280)],8)
g=wipe(g,[(60,740),(380,740),(470,880),(420,930),(420,1080),(300,1180),(60,1180)],14)
g=wipe(g,[(860,740),(2576,740),(2576,1449),(860,1449)],1)
def piece(poly,b=10):
  m=Image.new("L",id_.size,0);ImageDraw.Draw(m).polygon(poly,fill=255);m=m.filter(ImageFilter.GaussianBlur(b));a=np.array(id_);a[...,3]=(a[...,3]*(np.array(m)/255.)).astype(np.uint8)
  im=Image.fromarray(a,"RGBA");return im.crop(im.getbbox())
back=piece([(820,330),(820,220),(1300,220),(1800,300),(1800,560),(1560,520),(1440,400),(1240,330)])
tail=piece([(1430,480),(1540,480),(1700,640),(1980,740),(1980,1160),(1700,1080),(1500,850)],16)
bel=piece([(700,690),(960,590),(1090,580),(1080,680),(960,900),(720,800)])
W=Image.new("RGBA",(3840,2160),(196,194,190,255))
def put(p,x,y,k,rot=0,flip=False,op=1):
  i=p.resize((int(p.width*k),int(p.height*k)),3)
  if flip:i=i.transpose(0)
  if rot:i=i.rotate(rot,expand=True,resample=3)
  if op<1:i.putalpha(i.getchannel("A").point(lambda v:int(v*op)))
  W.alpha_composite(i,(int(x-i.width/2),int(y-i.height/2)))
put(back,1090,330,.62,8);put(back,1310,370,.62,2);put(tail,1420,480,.62,38)
put(back,2030,370,.62,-6,True,.8);put(back,1960,520,.62,4,True,.7);put(back,1980,680,.6,14,True,.6)
put(back,3420,330,.5,12);put(back,3530,440,.45,-4)
put(back,470,1300,.62,-10,True);put(back,430,1420,.62,-2,True);put(back,450,1540,.62,8,True);put(back,520,1220,.5,-20,True,.8)
W.alpha_composite(g)
R=W.convert("RGB");d=ImageDraw.Draw(R);K.d=d
from schita import curve,limb,leg,paw,head,ear,FAR,NEAR,BODY,HEAD
def dead(X,Y,v):
  s=.62
  curve([(X+830,Y+90),(X+930,Y+150),(X+1000,Y+230),(X+1080,Y+260)],[50,90,70,10],(120,)*3)
  L=[([(400,150),(300,250),(170,310),(60,330)],FAR),([(790,150),(870,260),(800,350),(900,400)],FAR),([(420,170),(400,300),(290,380),(180,410)],NEAR),([(820,160),(720,270),(690,390),(570,420)],NEAR)] if v==0 else [([(400,150),(330,270),(210,330),(90,350)],FAR),([(790,150),(760,290),(870,350),(960,410)],FAR),([(420,170),(440,300),(330,360),(230,420)],NEAR),([(820,160),(660,250),(770,350),(850,440)],NEAR)]
  curve([(X+360,Y+60),(X+520,Y+50),(X+680,Y+90),(X+820,Y+100)],[210,200,130,140],BODY)
  for q,c in L:
    q=[(X+a,Y+b) for a,b in q];limb(q,[80,46,38,32],c);x,y=q[-1];d.ellipse([x-38,y-20,x+30,y+20],fill=c)
  curve([(X+190,Y+170),(X+260,Y+120),(X+350,Y+80)],[110,140,190],BODY)
  head((X+190,Y+180),184,s*1.05,jaw=12,ears=(58,30))
pass
for x in (1640,2740):d.line([x,0,x,1080],fill=(225,)*3,width=4)
for x in (1300,2560):d.line([x,1080,x,2160],fill=(225,)*3,width=4)
d.line([0,1080,3840,1080],fill=(225,)*3,width=4)
R.save(O+"schita2.png")
