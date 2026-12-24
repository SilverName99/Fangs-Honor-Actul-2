import sys;sys.path.insert(0,"C:/Users/axise/AppData/Local/Temp/claude/s/003104233612/scratchpad/fiare_A2")
from lup2 import *
import json,shutil
i0=np.array(Image.open(S+"r1/LupCeata_Idle.png"));s0=np.array(Image.open(S+"r1/LupCeata_Stat.png"));print("stat==idle crop",np.abs(i0[8:-8,8:-8].astype(int)-s0).max(),np.abs(i0[8:-8,8:-8].astype(int)-s0).mean())
st=np.array(do("Stat")).astype(np.float32)
yy,xx=np.mgrid[:st.shape[0],:st.shape[1]]
for x,y,r in ((160,356,15),(53,357,11)):   # irisii: aproape albi, fara galben
  m=np.exp(-(((xx-x)**2+(yy-y)**2)/(2*r*r))**2)[...,None];L=(st[...,:3]@W3)[...,None];st[...,:3]=st[...,:3]*(1-m)+(L+(st[...,:3]-L)*.2)*m
st=st.clip(0,255).round().astype(np.uint8);st[st[...,3]==0]=0
Image.fromarray(st,"RGBA").save(P+"LupCeata_Stat.png")
idle=Image.fromarray(np.pad(st,((8,8),(8,8),(0,0))),"RGBA");idle.save(P+"LupCeata_Idle.png");print(idle.size)
for n in "Muscatura Ceata Lovit Ferit Cazut".split():
  a=np.array(do(n));a[a[...,3]==0]=0;Image.fromarray(a,"RGBA").save(P+f"LupCeata_{n}.png")
idle.crop((0,130,520,650)).resize((240,240),3).save(P+"LupCeata_Fata.png")
shutil.copy(S+"Scorburar_Cazut.png",P)
A1=S.replace("fiare_A2","fiare_A");num=json.load(open(A1+"num.json"));num["Scorburar_Cazut"]=.83;json.dump(num,open(A1+"num.json","w"));print(num)
