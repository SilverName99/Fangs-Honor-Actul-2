# brings the two standing pictures on the canvas of orc_idle.png and compares
import numpy as np
from PIL import Image
P="C:/Users/axise/Desktop/Fangs&Honor Actul 2/"; D="C:/Users/axise/AppData/Local/Temp/claude/s/003104233612/scratchpad/orci_A/"; G=P+"Surse/Orci/generate/"
o=Image.open(P+"Surse/Orc/orc_idle.png").convert("RGBA"); sh=Image.new("RGB",(1024*3+0,1600),(125,117,105)); sh.paste(o,(0,0),o)
for k,n in enumerate(("A3_orc2_idle_gen","A4_orc3_idle_gen")):
    g=Image.open(G+n+".png").convert("RGBA"); print(g.size,g.getchannel("A").getextrema())
    r=g.resize((1120,1680),Image.LANCZOS).crop((48,40,48+1024,40+1600)); r.save(D+f"idle{k+2}.png"); sh.paste(r,(1024*(k+1),0),r)
    a=np.array(o)[...,3]>128; b=np.array(r)[...,3]>128
    v=np.zeros((1600,1024,3),np.uint8); v[...,0]=255*a; v[...,1]=255*b; v[...,2]=255*(a&b); Image.fromarray(v).resize((512,800)).save(D+f"suprap{k+2}.png")
    print("iou",(a&b).sum()/(a|b).sum(), [ (np.nonzero(m.any(1))[0][[0,-1]],np.nonzero(m.any(0))[0][[0,-1]]) for m in (a,b)])
sh.save(D+"trei_idle.jpg",quality=93)
x=Image.new("RGB",(1024,800)); x.paste(Image.open(D+"suprap2.png"),(0,0)); x.paste(Image.open(D+"suprap3.png"),(512,0)); x.save(D+"suprap.png")
