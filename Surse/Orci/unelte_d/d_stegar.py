# Stegarul: taie foaia cu poze, curăță marginile, duce pielea puțin spre verde-cenușiu și scrie pozele. Din rădăcina proiectului.
import cv2,numpy as np,json,sys
from PIL import Image
R="C:/Users/axise/Desktop/Fangs&Honor Actul 2/"; G=R+"Surse/Orci/generate/"; P=R+"Surse/Orci/poze/"; T=R+"_teste/orci_c/"
sys.path.insert(0,R+"Surse/Orci/unelte_b")
from b_finisare import bleed
sys.path.insert(0,R+"Surse/Orci/unelte_d")
from d_repara import repara
W=np.array([.299,.587,.114],np.float32)
# centrul fiecărei bucăți spune a cui e
N={"SteagulSus":(0,0,1062,2160),"Atac":(1062,0,2420,1125),"Lovit":(2420,0,3840,1125),"Ferit":(1062,1100,2380,2160),"Cazut":(2330,1240,3840,2160)}
def smooth(a,b,x): t=np.clip((x-a)/(b-a),0,1); return t*t*(3-2*t)
def verde(c,al,os_):
    # skin = the olive parts, told from leather, wood and iron by the hue of the neighbourhood
    m=(al>200).astype(np.float32); q=c/255
    k=13; bl=[cv2.GaussianBlur(q[...,i]*m,(0,0),k)/np.maximum(cv2.GaussianBlur(m,(0,0),k),1e-3) for i in range(3)]
    hb=cv2.cvtColor(np.dstack(bl).astype(np.float32),cv2.COLOR_RGB2HSV); h=cv2.cvtColor(q.astype(np.float32),cv2.COLOR_RGB2HSV)
    w=smooth(25.2,28.6,hb[...,0])*smooth(17,23,h[...,0])*(1-smooth(75,100,h[...,0]))*(1-.65*smooth(.62,.8,h[...,1]))*(1-smooth(.62,.82,hb[...,2]))*smooth(.3,.42,hb[...,1])
    y=c@W; h2=h.copy(); h2[...,0]+=8*w; h2[...,1]*=1-.16*w
    if os_:   # the painted skull of the sheet is pinker than the one of the standing drawing: back to bone
        b=smooth(.55,.7,hb[...,2])*(1-smooth(.5,.62,h[...,1]))*(1-smooth(24,30,h[...,0]))*(1-w); h2[...,0]+=5*b; h2[...,1]*=1-.12*b
    o=cv2.cvtColor(h2,cv2.COLOR_HSV2RGB)*255; o*=(y/np.maximum(o@W,1e-3))[...,None]**1
    return np.clip(o,0,255),w
def finish(im,den,gain=1,sat=1):
    lo=60 if den else 22; al=np.clip((im[...,3].astype(np.float32)-lo)/(228-lo),0,1)*255; c=bleed(im)
    if den:
        b=cv2.cvtColor(np.clip(c,0,255).astype(np.uint8),cv2.COLOR_RGB2BGR); b=cv2.fastNlMeansDenoisingColored(b,None,den,den,3,11); c=cv2.cvtColor(b,cv2.COLOR_BGR2RGB).astype(np.float32)
    c,w=verde(c.astype(np.float32),al,den>0); y=(c@W)[...,None]; c=np.clip((y+(c-y)*sat)*gain,0,255)
    o=np.dstack([c,al]).round().astype(np.uint8); o[o[...,3]==0]=0
    n,l,st,_=cv2.connectedComponentsWithStats((o[...,3]>0).astype(np.uint8),connectivity=8)
    o[np.isin(l,[i for i in range(1,n) if st[i,4]<130])]=0
    ys,xs=np.nonzero(o[...,3]); o=o[ys.min():ys.max()+1,xs.min():xs.max()+1]; return np.pad(o,((4,4),(4,4),(0,0)))
def st(a):
    m=a[...,3]>200; c=a[...,:3].astype(np.float32); return (c@W)[m].mean(),((c.max(2)-c.min(2))/np.maximum(c.max(2),1))[m].mean()
if __name__=="__main__":
    im=np.array(Image.open(G+"Stegar_Idle_gen1.png").convert("RGBA")); q=finish(im,0); ti=st(q); print("idle",q.shape,ti)
    # omul 1600 px din creștet până în talpă, ca Scutas_Idle; steagul trece deasupra
    CR=545-1; k=1600/(q.shape[0]-8-CR+1); i=Image.fromarray(q); i.save(T+"idle_plin.png")
    b=i.convert("RGBa").resize((round(i.width*k),round(i.height*k)),Image.LANCZOS).convert("RGBA"); b.save(P+"Stegar_Idle.png"); b.save(P+"Stegar_Stat.png"); print("Idle",b.size)
    i.crop((318,505,698,885)).convert("RGBa").resize((260,260),Image.LANCZOS).convert("RGBA").save(P+"Stegar_Fata.png")
    SC=dict(SteagulSus=.86,Atac=.71,Lovit=.71,Ferit=.73,Cazut=.75); IH=q.shape[0]-8   # mărimea capului față de desenul în picioare
    im=np.array(Image.open(G+"Stegar_poze_gen1.png").convert("RGBA")); al=im[...,3]
    k,l,s,c=cv2.connectedComponentsWithStats((al>20).astype(np.uint8),connectivity=8)
    gata={}
    for p,(x0,y0,x1,y1) in N.items():
        ids=[i for i in range(1,k) if s[i,4]>150 and x0<=c[i][0]<x1 and y0<=c[i][1]<y1]
        print(p,[tuple(int(v) for v in s[i]) for i in ids])
        m=cv2.dilate(np.isin(l,ids).astype(np.uint8),np.ones((5,5)))>0; f=im.copy(); f[...,3]=np.where(m,al,0)
        a=finish(f,3); y,sa=st(a); g=(ti[0]/y)**.75; ks=(ti[1]/sa)**.75; a=finish(f,3,g,ks); print("  ",a.shape,round(float(g),3),round(float(ks),3),st(a))
        gata[p]=a
    # runda a doua: capul la culoarea trupului, toporul adevărat, prăjina curată
    for p,a in repara(gata).items(): Image.fromarray(a).save(P+f"Stegar_{p}.png"); print(p,a.shape,"înălțime",round((a.shape[0]-8)/SC[p]/IH,3))
