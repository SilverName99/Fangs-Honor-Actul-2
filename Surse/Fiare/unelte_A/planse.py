import sys,json;sys.path.insert(0,"C:/Users/axise/AppData/Local/Temp/claude/s/003104233612/scratchpad/fiare_A")
from fin import *
import camp
P=F+"poze/";num=json.load(open("C:/Users/axise/AppData/Local/Temp/claude/s/003104233612/scratchpad/fiare_A/num.json"))
W=ground(3000,1330);d=ImageDraw.Draw(W);f1,f2=font(46),font(26)
for r,(b,t,u,ds) in enumerate((("Scorburar","Scorburarul",4.7,(("Laba","Laba de scoarță"),("Bustean","Se face buștean"))),("LupCeata","Lupul de ceață",4.23,(("Muscatura","Mușcătura din ceață"),("Ceata","Se pierde în ceață"))))):
  base=560+r*650;d.text((40,base-515),t,fill=(40,34,28),font=f1)
  L=[("Stat","Stat")]+list(ds)+[("Lovit","Lovit"),("Ferit","Ferit"),("Cazut","Căzut")]
  px=64;ims=[]
  for n,lb in L:
    i=Image.open(P+f"{b}_{n}.png");h=u*px*(1 if n=="Stat" else num[f"{b}_{n}"]);ims.append((i,h,i.width*h/i.height,lb))
  k=min(1,(2920-5*22)/sum(w for _,_,w,_ in ims));gap=(2920-sum(w*k for _,_,w,_ in ims))/5;x=40
  for i,h,w,lb in ims:
    put(W,i,x,base,h*k);d.text((x+w*k/2,base+34),lb,fill=(60,52,42),font=f2,anchor="mm");x+=w*k+gap
W.save(F+"planse/a_fiarele.jpg",quality=93)
# pe camp
camp.CY=6.62
a=np.array(camp.scene(False)).astype(np.float32);b=np.array(camp.scene(True)).astype(np.float32)
x=np.linspace(0,1,1920)[None,:,None];m=np.clip((x-.42)/.35,0,1);m=m*m*(3-2*m)*.92
W=Image.fromarray((a*(1-m)+b*m).astype(np.uint8))
Lv=R+"Assets/Art/Lovituri/"
camp.at(W,Lv+"Finn_Stat.png",-13.2,1.0,6.9)
camp.at(W,Lv+"Vale_Stat.png",-8.2,-1.3,6.6)
camp.at(W,P+"LupCeata_Stat.png",11.2,1.3,4.23,tone=(.07,170,175,180))
camp.at(W,P+"LupCeata_Stat.png",17.6,-.9,4.23,tone=(.02,170,175,180))
camp.at(W,P+"Scorburar_Stat.png",4.6,-1.7,4.7)
W.save(F+"planse/a_pe_camp.jpg",quality=93);print(W.size)
