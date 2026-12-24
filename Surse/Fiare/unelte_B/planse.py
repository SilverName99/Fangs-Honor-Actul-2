import sys,os; sys.path.insert(0,os.path.dirname(__file__))
from fin import *
from PIL import ImageDraw,ImageFont,ImageFilter,ImageEnhance
from camp import camp
FT=ImageFont.truetype("C:/Windows/Fonts/georgia.ttf",30); FB=ImageFont.truetype("C:/Windows/Fonts/georgiab.ttf",44)
N={"Salamazdra":[("Idle",1,"stă"),("Scuipat",1.08,"Scuipatul"),("Coada",1.33,"Coada"),("Lovit",1.38,"lovită"),("Ferit",.92,"se ferește"),("Cazut",.85,"căzută")],
   "Pietros":[("Idle",1,"stă"),("Izbitura",.92,"Izbitura"),("Ridicat",1.5,"Bate pământul"),("Lovit",1.06,"lovit"),("Ferit",1.0,"se ferește"),("Cazut",.80,"căzut")]}
op=lambda b,p:Image.open(F+f"poze/{b}_{p}.png").convert("RGBA")
def foaie():
    W=Image.new("RGBA",(3840,1340),(134,128,119,255)); d=ImageDraw.Draw(W); y=0
    for b,t,hu in [("Salamazdra","Sălămâzdra",300),("Pietros","Pietrosul",370)]:
        ims=[]; 
        for p,k,l in N[b]:
            im=op(b,p); h=round(hu*k); ims.append((im.resize((round(im.width*h/im.height),h),Image.LANCZOS),l))
        tot=sum(i.width for i,_ in ims); q=min(1,(3840-7*40)/tot); ims=[(i.resize((round(i.width*q),round(i.height*q)),Image.LANCZOS),l) for i,l in ims]; tot=sum(i.width for i,_ in ims); gap=(3840-tot)/7
        x=gap; base=y+(490 if b=="Salamazdra" else 640); d.text((50,y+26),t,font=FB,fill=(38,30,22))
        for i,l in ims: W.alpha_composite(i,(round(x),base-i.height)); d.text((x+i.width/2,base+55),l,font=FT,fill=(38,30,22),anchor="mm"); x+=i.width+gap
        y+=590
    W.convert("RGB").save(F+"planse/b_fiarele.jpg",quality=92)
def shadow(L,x,y,w):
    s=Image.new("L",L.size,0); ImageDraw.Draw(s).ellipse((x-w//2,y-9,x+w//2,y+9),fill=105); s=s.filter(ImageFilter.GaussianBlur(7)); L.paste(Image.new("RGBA",L.size,(18,12,8,255)),(0,0),s)
def scena(bg,b,hu,rain):
    W,pr,Y=camp(f"Surse/Fundaluri/{bg}_lupta.txt"); u=1080/22
    def put(im,h,cx,yy):
        h=round(h*u); im=im.resize((round(im.width*h/im.height),h),Image.LANCZOS); shadow(W,cx,Y(yy)-2,int(im.width*.85)); W.alpha_composite(im,(cx-im.width//2,Y(yy)-h+4))
    V=Image.open(P+"Assets/Art/Lovituri/Vale_Stat.png").convert("RGBA"); Fi=Image.open(P+"Assets/Art/Lovituri/Finn_Stat.png").convert("RGBA")
    put(Fi,6.56,480,-1.7); put(V,6.6,800,-1.7); put(op(b,"Idle"),hu,1290 if b=="Pietros" else 1310,-1.7)
    if pr: W.alpha_composite(pr)
    im=W.convert("RGB")
    if rain:
        a=np.asarray(im).astype(np.float32)/255; g=a@np.float32([.3,.59,.11]); a=(a*.72+g[...,None]*.28)*np.float32([.95,1.0,1.07])
        r=np.random.default_rng(4); L=Image.new("L",(1920,1080),0); d=ImageDraw.Draw(L)
        for _ in range(900):
            x,y=r.integers(0,2000),r.integers(-60,1080); l=r.integers(18,46); d.line((x,y,x-l*.16,y+l),fill=int(r.integers(40,115)),width=int(r.integers(1,3)))
        m=np.asarray(L.filter(ImageFilter.GaussianBlur(.7))).astype(np.float32)[...,None]/255; a=a+(np.float32([.78,.83,.9])-a)*m*.75
        im=Image.fromarray((a.clip(0,1)*255).astype(np.uint8))
    y0=Y(-1.7)-452; return im.crop((0,y0,1920,y0+538))
if __name__=="__main__":
    foaie()
    W=Image.new("RGB",(1920,1080),(20,16,12)); W.paste(scena("Padure/padure","Salamazdra",3.82,1),(0,0)); W.paste(scena("Podis/podis","Pietros",5.4,0),(0,542)); W.save(F+"planse/b_pe_camp.jpg",quality=93)
