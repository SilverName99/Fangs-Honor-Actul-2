from lib2 import *
from t_axe import A as AX
F={"Idle":[[(20,180),(330,200),(330,330),(385,385),(400,440),(405,520),(385,535),(320,500),(310,425),(290,408),(180,412),(150,450),(140,540),(155,600),(210,660),(230,680),(180,770),(20,770)]],
"Atac":[[(100,130),(355,140),(350,200),(385,280),(440,320),(500,400),(505,440),(430,440),(420,385),(390,365),(340,380),(300,440),(270,520),(100,520)]],
"Racnet":[[(140,170),(350,170),(370,260),(420,280),(420,330),(440,380),(440,450),(415,470),(385,440),(370,385),(310,400),(270,440),(140,440)]],
"Lovit":[[(240,95),(380,80),(480,85),(470,140),(430,180),(435,270),(390,285),(370,225),(330,235),(290,270),(240,290)]],
"Ferit":[[(600,310),(600,200),(700,140),(845,130),(870,170),(815,230),(770,270),(750,350),(700,365),(680,320),(690,300),(640,300)]],
"Cazut":[[(440,40),(470,0),(620,60),(650,370),(600,350),(585,260),(560,200),(500,190),(450,240),(445,290),(385,280),(395,220),(430,150)]]}
T=np.float32([2.3,17.0])
def piele(im,n):
    l=tolab(im); L,a,b=l[...,0],l[...,1],l[...,2]; G=lambda x,q:cv2.GaussianBlur(x,(0,0),q)
    f=np.zeros(L.shape,np.float32)
    for z in F[n]: f=np.maximum(f,poly(L.shape,z))
    al=(im[...,3]>200).astype(np.float32); D=G(al,3)+1e-3; A_,B_,L_=[G(x*al,3)/D for x in (a,b,L)]
    w=ss(4.6-A_,0,2.6)*ss(B_-4.2,0,3.2)*ss(L_,6,14)*(1-G(f,2.5)); core=(w>.8)&(al>0)
    d=T-np.float32([a[core].mean(),b[core].mean()]); w=G(w.astype(np.float32),1.5); k=ss(L,3,26)
    l[...,1]+=d[0]*w*k; l[...,2]+=d[1]*w*k; o=back(l,im); hs=cv2.cvtColor(o[...,:3],cv2.COLOR_RGB2HSV)[core]; print(n,"mutat",d.round(1),"HSV",np.median(hs,0)); return o,w
def colt(im,sterg,dx,dy):
    """the tusk's point covered with the paint beside it, up to a jagged break; the break gets a thin dark rim and a paler face"""
    m=poly(im.shape,sterg,.5); o=clona(im,m,dx,dy); r=cv2.GaussianBlur(cv2.dilate(m,np.ones((3,3)))-m,(0,0),.5).clip(0,1); l=tolab(im)
    b=(l[...,0]>38).astype(np.float32)*(l[...,2]>10); r=r*cv2.GaussianBlur(b,(0,0),.7); r2=cv2.GaussianBlur((cv2.dilate(m,np.ones((9,9)))-cv2.dilate(m,np.ones((3,3)))).clip(0,1),(0,0),.7)*cv2.GaussianBlur(b,(0,0),.7)
    q=o[...,:3].astype(np.float32); q=q*(1-.55*r[...,None]); q=q+(np.float32([205,184,144])-q)*(.38*r2)[...,None]; o[...,:3]=q.clip(0,255); return o
def fuior(pts,pas=11,inalt=5,lat=1,seed=1):
    """a cut line that ends in strands of hair: small slanted points towards the outside"""
    g=np.random.default_rng(seed); p=np.float32(pts); out=[tuple(p[0])]
    for a,b in zip(p[:-1],p[1:]):
        d=b-a; L=np.hypot(*d); d/=L; n=np.float32([d[1],-d[0]])*lat; t=0
        while t<L-3:
            s_=min(pas*g.uniform(.6,1.4),L-t); h=inalt*g.uniform(.2,1.2); tip=a+d*(t+s_*.95)+n*h; out+= [tuple(a+d*(t+s_*.45)+n*h*.25),tuple(tip),tuple(a+d*(t+s_))]; t+=s_
    return out
def clona(im,m,dx,dy):
    """the paint from (dx,dy) further covers m"""
    s=np.roll(im,(-dy,-dx),(0,1)); w=m[...,None]; o=im.copy(); o[...,:3]=np.clip(im[...,:3]*(1-w)+s[...,:3]*w,0,255); return o
def gata2(im): return margine(im)
def main():
    R={}
    # standing
    R["Idle"]=r1("Orc2_Idle")
    # attack: the two flying braids out, the left tusk broken
    im=r1("Orc2_Atac"); im=sterge(im,poly(im.shape,[(470,-5),(470,62)]+fuior([(484,71),(500,75),(520,80),(540,89),(558,102),(572,113)],10,4)+[(582,100),(592,84),(600,74),(612,70),(640,60),(760,20),(760,-5)],.6))
    im=umple(im,poly(im.shape,[(495,80),(503,79),(515,92),(511,97),(503,92)],.7),4); im=colt(im,[(402,270),(412,271),(415,277),(411,281),(415,285),(410,291),(402,286)],-16,0); R["Atac"]=im
    im=r1("Orc2_Racnet")
    m=orange(im,(440,250,540,320)); im=umple(im,m,5); m=orange(im,(410,260,440,330)); im=umple(im,m*.9,4); R["Racnet"]=colt(im,[(350,200),(359,201),(368,211),(364,213),(361,210),(357,215),(352,211)],-14,6)
    im=r1("Orc2_Lovit"); im=sterge(im,poly(im.shape,[(556,30),(551,46)]+fuior([(545,50),(530,52),(515,57),(490,66),(465,76),(440,86)],12,4,-1)+[(380,90),(380,20),(540,10)],.6)); im=sterge(im,poly(im.shape,[(500,30),(500,62),(512,61),(530,57),(546,48),(546,30)],.6)); im=umple(im,poly(im.shape,[(554,81),(548,85),(545,93),(548,99),(556,102),(564,97),(568,90),(564,85)],.7),4); im=colt(im,[(636,77),(639,87),(629,100),(625,97),(621,102),(617,98),(611,103),(614,93),(624,82)],-26,-6); R["Lovit"]=im
    im=topor(r1("Orc2_Ferit"),r1("Orc2_Racnet"),**AX["Orc2"])
    im=sterge(im,poly(im.shape,[(1056,96)]+fuior([(1057,102),(1066,122),(1077,150),(1083,185),(1085,215),(1090,245),(1094,270),(1096,285)],17,6)+[(1099,292),(1101,306),(1108,322),(1121,338),(1133,370),(1140,480),(1240,480),(1240,96)],.6)); im=umple(im,poly(im.shape,[(1009,140),(1014,140),(1020,149),(1023,140),(1028,140),(1033,155),(1031,168),(1022,172),(1011,164)],.7),4); im=colt(im,[(850,160),(862,160),(869,172),(875,181),(873,183),(868,180),(864,185),(860,182),(856,187),(850,177)],-20,2); R["Ferit"]=im
    im=r1("Orc2_Cazut"); R["Cazut"]=umple(im,poly(im.shape,[(369,153),(376,150),(383,160),(381,169),(374,171),(367,161)],.7),4)
    return R
def orange(im,b):
    x0,y0,x1,y1=b; l=tolab(im); C=np.hypot(l[...,1],l[...,2]); h=np.degrees(np.arctan2(l[...,2],l[...,1])); m=((C>22)&(l[...,1]>9)&(l[...,0]>22)).astype(np.uint8); q=np.zeros_like(m); q[y0:y1,x0:x1]=m[y0:y1,x0:x1]
    return cv2.dilate(q,np.ones((9,9),np.uint8)).astype(np.float32)
from t_pete import pete3
Z2={'Ferit':[[(650,780),(780,740),(860,800),(880,950),(850,1010),(720,1010),(650,900)],[(400,760),(460,740),(480,860),(300,1040),(270,980)],[(990,330),(1110,360),(1130,460),(1130,600),(1050,630),(1010,480)]],
'Racnet':[[(830,300),(960,330),(1010,460),(960,540),(860,480)],[(740,830),(900,810),(980,960),(980,1060),(860,1040)],[(340,780),(470,750),(480,880),(320,1050),(210,1000)]]}
if __name__=="__main__":
    R=main(); W=[]
    for n,im in R.items(): o,w=piele(im,n); o=pete3(o,Z2[n],.8)[0] if n in Z2 else o; o=margine(o); sv("Orc2_"+n,o); Image.fromarray((w*255).astype(np.uint8)).save(O2+f"m_{n}.png")
