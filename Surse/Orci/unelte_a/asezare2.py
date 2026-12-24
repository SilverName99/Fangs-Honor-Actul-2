# the layout sheets for Orc2 / Orc3: cell 1 = the new man standing, the other five = the common orc
import os,numpy as np
from PIL import Image
P="C:/Users/axise/Desktop/Fangs&Honor Actul 2/"; D="C:/Users/axise/AppData/Local/Temp/claude/s/003104233612/scratchpad/orci_A/"; A="C:/Users/axise/Desktop/Fangs&Honor Visual Novel/Actul 1/Personaje/"
def cr(f):
    im=Image.open(f).convert("RGBA"); return im.crop(im.getchannel("A").point(lambda v:255*(v>30)).getbbox())
S0=1000
F=[(P+"Assets/Art/Lovituri/Orc_Atac.png",1300),(P+"Surse/Orci/generate/A2_orc_racnet_gen.png",1880),(P+"Assets/Art/Lovituri/Orc_Lovit.png",1300),(D+"t1_0.png",940),(A+"Orc normal/Orc normal rapus.png",1260)]
for k in (2,3):
    s=Image.new("RGB",(3840,2160),(150,150,150)); a=cr(D+f"idle{k}t.png"); a=a.resize((round(a.width*S0/a.height),S0),Image.LANCZOS)
    ims=[a]+[(lambda i,h:i.resize((round(i.width*S0/h),round(i.height*S0/h)),Image.LANCZOS))(cr(f),h) for f,h in F]
    for i,m in enumerate(ims): s.paste(m,(1280*(i%3)+640-m.width//2,1080*(i//3+1)-40-m.height),m)
    s.save(D+f"layout_orc{k}.png"); print([m.size for m in ims])
