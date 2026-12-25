import sys;sys.path[:0]=["C:/Users/axise/AppData/Local/Temp/claude/s/003104233612/scratchpad/lup_ales","C:/Users/axise/AppData/Local/Temp/claude/s/003104233612/scratchpad/fiare_A"]
import json,numpy as np,cv2
from PIL import Image,ImageDraw,ImageEnhance
import camp
from fin import R,F,put,ground,font,prima
O="C:/Users/axise/AppData/Local/Temp/claude/s/003104233612/scratchpad/lup_ales/"
num=json.load(open(O+"num.json"));P=F+"poze/LupCeata_"
prima("LupCeata","Lupul de ceață",1299/257)
W=ground(3000,1500);d=ImageDraw.Draw(W);d.text((40,34),"Lupul de ceață",fill=(40,34,28),font=font(46))
ims=[]
for n,l in (("Stat","Stat"),("Muscatura","Mușcătura din ceață"),("Ceata","Se pierde în ceață"),("Lovit","Lovit"),("Ferit","Ferit"),("Cazut","Căzut")):
  i=Image.open(P+n+".png");h=1*(num.get(n,1));ims.append((i,h,i.width*h/i.height,l))
u=(2940-5*8)/sum(w for _,_,w,_ in ims);x=30;base=690;print("inaltime stat",u)
for i,h,w,l in ims:
  put(W,i,x,base,h*u);d.text((x+w*u/2,base+38),l,fill=(60,52,42),font=font(28),anchor="mm");x+=w*u+8
def bg(kind):
  if kind=="padure":
    s=camp.scene(False).crop((560,60,1540,720));s=ImageEnhance.Brightness(s).enhance(.42);s=Image.blend(s,Image.new("RGB",s.size,(24,32,44)),.22);t="Pădure, pe întuneric"
  elif kind=="ceata":s=camp.scene(True).crop((560,60,1540,720));t="Ceață"
  else:
    s=Image.new("RGB",(1920,1080),(90,90,90))
    for f,ppu,y in (("Podis/podis_1_cer",49,-5.4),("Campie/campie_2_departe",73,7.8),("Campie/campie_3_mijloc",68,2.0),("Podis/podis_4_drum",60,-4.47)):
      i=Image.open(R+f"Surse/Fundaluri/{f}.png").convert("RGBA");k=camp.P/ppu;i=i.resize((round(i.width*k),round(i.height*k)),3);s.paste(i,(-300,round(540-(y-camp.CY)*camp.P-i.height)),i)
    s=s.crop((560,60,1540,720));t="Câmp, ziua"
  return s.resize((980,660),3),t
for k,kd in enumerate(("padure","camp","ceata")):
  b,t=bg(kd);i=Image.open(P+"Stat.png");h=500;w=i.width*h/i.height;X,Y=140,628
  a=np.array(i)[...,3];sh=np.zeros((660,980),np.float32)
  for px in (405-123,565-123,1165-123,1495-123):cv2.ellipse(sh,(int(X+px*h/i.height),Y-4),(46,9),0,0,360,1,-1)
  cv2.ellipse(sh,(int(X+870*h/i.height),Y-4),(330,14),0,0,360,.45,-1)
  sh=cv2.GaussianBlur(sh,(0,0),9)*.45;b=Image.fromarray((np.array(b)*(1-sh[...,None])).astype(np.uint8))
  j=i
  if kd=="padure":q=np.array(i).astype(np.float32);q[...,:3]*=np.float32([.62,.66,.74]);j=Image.fromarray(q.astype(np.uint8),"RGBA")
  put(b,j,X,Y,h);W.paste(b,(15+k*995,770));d.text((15+k*995+490,1464),t,fill=(60,52,42),font=font(28),anchor="mm")
W2=ground(3000,1330);W2.paste(W.crop((0,0,900,110)),(0,0));W2.paste(W.crop((0,280,3000,1500)),(0,110));W=W2
W.save(F+"planse/a2_lupul_ales.jpg",quality=93)
