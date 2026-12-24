import sys,os; sys.path.insert(0,os.path.dirname(__file__))
from fin import *
from PIL import ImageDraw, ImageFont
import m1
V=Image.open(P+"Assets/Art/Lovituri/Vale_Stat.png")
def prima(fn,name,hu,out,groundfrac):
    W=Image.new("RGBA",(1600,1000),(134,128,119,255))
    u=112 if name=="Pietros" else 118
    im=Image.open(fn); h=int(hu*u); w=int(im.width*h/im.height); im=im.resize((w,h),Image.LANCZOS)
    v=V.resize((int(V.width*6.6*u/V.height),int(6.6*u)),Image.LANCZOS)
    tot=v.width+w+20; x=(1600-tot)//2; base=870
    W.alpha_composite(v,(x,base-v.height)); W.alpha_composite(im,(x+v.width+20,base-h+18))
    d=ImageDraw.Draw(W); f=ImageFont.truetype(P+"Assets/Resources/Fonturi/"+[q for q in os.listdir(P+"Assets/Resources/Fonturi") if q.endswith(".ttf")][0],54) if [q for q in os.listdir(P+"Assets/Resources/Fonturi") if q.endswith(".ttf")] else ImageFont.truetype("C:/Windows/Fonts/georgia.ttf",50)
    d.text((x+v.width+20+w//2,935),out[1],font=f,fill=(40,32,24),anchor="mm"); W.convert("RGB").save(F+"planse/"+out[0],quality=92)
if __name__=="__main__":
    a=tone(soft(clean(Image.open(F+"generate/B_salamazdra_stat_1.png")),2),"s"); save(a,F+"poze/Salamazdra_Idle.png")
    a=tone(soft(weave(clean(Image.open(F+"generate/B_pietros_stat_1.png"))),3),"p"); save(a,F+"poze/Pietros_Idle.png")
    for n in ["Salamazdra","Pietros"]: m1.st(F+f"poze/{n}_Idle.png")
    prima(F+"poze/Salamazdra_Idle.png","Salamazdra",3.82,("Salamazdra_prima.jpg","Sălămâzdra"),0)
    prima(F+"poze/Pietros_Idle.png","Pietros",5.4,("Pietros_prima.jpg","Pietrosul"),0)
