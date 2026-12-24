import sys,os; sys.path.insert(0,os.path.dirname(os.path.abspath(__file__)))
from PIL import Image,ImageDraw,ImageFont
P="C:/Users/axise/Desktop/Fangs&Honor Actul 2/"; O=P+"Surse/Orci/poze/"
try: FT=ImageFont.truetype("C:/Windows/Fonts/georgia.ttf",30)
except Exception: FT=ImageFont.load_default()
def plansa(rows,H,out,hh=560,bg=(104,97,86)):
    """rows: [(title,[ (file,label) ])]; every picture at its true height against the standing man (hh px)"""
    R=[]
    for t,l in rows:
        R.append((t,[(lambda im,h:im.resize((round(im.width*h*hh/im.height),round(h*hh)),Image.LANCZOS))(Image.open(O+f+".png").convert("RGBA"),H[f]) for f,_ in l],[b for _,b in l]))
    nc=max(len(r[1]) for r in R); cw=[max((r[1][c].width for r in R if c<len(r[1])),default=0)+36 for c in range(nc)]; rh=int(hh*1.14)+56
    s=Image.new("RGB",(sum(cw)+20,rh*len(R)+10),bg); d=ImageDraw.Draw(s)
    for j,(t,ims,lb) in enumerate(R):
        x=10; y=j*rh+int(hh*1.14)+8
        for c,(m,b) in enumerate(zip(ims,lb)):
            s.paste(m,(x+(cw[c]-m.width)//2,y-m.height),m); d.text((x+cw[c]//2,y+8),b,font=FT,fill=(238,226,200),anchor="ma"); x+=cw[c]
        d.text((14,j*rh+8),t,font=FT,fill=(255,214,140))
    s.save(out); print(s.size)
