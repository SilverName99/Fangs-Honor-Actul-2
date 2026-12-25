import sys;sys.path[:0]=["C:/Users/axise/AppData/Local/Temp/claude/s/003104233612/scratchpad/lup_ales"]
from repara import *
import json
K=dict(Muscatura=.78,Ceata=.77,Lovit=.78,Ferit=.78,Cazut=.78)
st=Image.open(F+"poze/LupCeata_Stat.png");H=st.height
s=sheet();num={}
for n,k in K.items():
  i=repara(n,crop(pose(n,s),4)[0],s);i.save(F+f"poze/LupCeata_{n}.png");num[n]=round(i.height/k/H,2);print(n,i.size,num[n])
full=Image.open(O+"idle_full.png");full.crop((40,55,490,505)).resize((240,240),3).save(F+"poze/LupCeata_Fata.png")
json.dump(num,open(O+"num.json","w"))
