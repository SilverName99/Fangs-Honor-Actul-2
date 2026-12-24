import os
from PIL import Image,ImageOps
P="C:/Users/axise/Desktop/Fangs&Honor Actul 2/"; D=os.path.dirname(os.path.abspath(__file__))+"/"
def cr(f):
    im=Image.open(f).convert("RGBA"); return im.crop(im.getchannel("A").point(lambda v:255*(v>30)).getbbox())
ns=["Orc/orc","Zdrobitor/zdrobitor","Aruncator/aruncator","Tobosar/tobosar"]
W,H=3840,2160; s=Image.new("RGB",(W,H),(128,128,128))
for i,n in enumerate(ns):
    a=cr(P+f"Surse/{n}_idle.png")
    for r in (0,1):
        h=940 if not(i==1 and r==1) else 800
        b=a.resize((a.width*h//a.height,h),Image.LANCZOS)
        s.paste(b,(960*i+480-b.width//2,1080*(r+1)-50-h),b)
    c=Image.new("RGB",(a.width+80,a.height+80),(128,128,128)); c.paste(a,(40,40),a); c.save(D+f"ref_{n.split('/')[1]}.png")
s.save(D+"layout1.png")
g=ImageOps.mirror(cr(P+"Assets/Art/Lovituri/Roderick_Ferit.png")); c=Image.new("RGB",(g.width+80,g.height+80),(128,128,128)); c.paste(g,(40,40),g); c.save(D+"ghid_ferit.png")
