import sys,os; sys.path.insert(0,os.path.dirname(__file__))
from fin import *
import m1,petice
# name: sheet, box (fractions x0,y0,x1,y1), beast, denoise
L={"Salamazdra_Scuipat":("B_salamazdra_foaie_2",(0,0,1,.465),"s",2),"Salamazdra_Coada":("B_salamazdra_coada_3b",(0,0,1,1),"s",2),
"Salamazdra_Lovit":("B_salamazdra_foaie_1",(0,.49,.5,1),"s",3),"Salamazdra_Ferit":("B_feriti_foaie_2",(0,0,1,.42),"s",2),
"Salamazdra_Cazut":("B_cazuti_foaie_1",(0,0,1,.46),"s",2),
"Pietros_Izbitura":("B_pietros_foaie_2",(0,0,1,.465),"p",2),"Pietros_Ridicat":("B_pietros_foaie_1",(.58,0,.92,.507),"p",3),
"Pietros_Lovit":("B_pietros_foaie_2",(0,.465,1,1),"p",2),"Pietros_Ferit":("B_feriti_foaie_2",(0,.42,1,1),"p",2),
"Pietros_Cazut":("B_cazuti_foaie_1",(0,.46,1,1),"p",2)}
GAM={"Salamazdra_Cazut":1.12,"Salamazdra_Lovit":1.0}
OCRU={"Salamazdra_Coada":.5}  # how much of the tone goes in: the new tail came out nearly ochre already (all of it turned the blotches olive)
C={}
for n,(f,b,k,h) in L.items():
    if len(sys.argv)>1 and n not in sys.argv[1:]: continue
    im=C.setdefault(f,Image.open(F+"generate/"+f+".png").convert("RGBA")); W,H=im.size
    a=clean(im.crop((int(b[0]*W),int(b[1]*H),int(b[2]*W),int(b[3]*H))),specks=25); a=soft(weave(a) if k=="p" else a,h)
    if n=="Pietros_Ridicat": a=petice.grains(a,int(b[0]*W))  # the white grain between the forelegs goes
    if n=="Pietros_Lovit":  # the white of the eye becomes a dark animal's eye, a thin pale rim left
        ox,oy=571,1081-int(.465*H); r=a[oy-26:oy+26,ox-34:ox+34,:3]; yy,xx=np.mgrid[-26:26,-34:34]; Y=r@np.float32([.299,.587,.114]); w=cv2.GaussianBlur(((Y>105)&((xx/27.)**2+(yy/17.)**2<1)).astype(np.float32),(0,0),1.2)[...,None]*.9
        hi=((xx+4)**2+(yy+5)**2<7)[...,None]
        r[:]=np.where(hi,r,r*(1-w)+w*(r*np.float32([.42,.29,.2])))
    g=1.0 if k=="s" else 1.15; T={"s":.222,"p":.272}[k]; T*=1.08 if n=="Salamazdra_Cazut" else 1
    for _ in range(3):
        q=tone(a,k,g); med=np.median((q[...,:3]@np.float32([.299,.587,.114]))[q[...,3]>250])/255; g=float(np.clip(g*np.log(T)/np.log(med),.85,1.4))
    b,w=a,OCRU.get(n,1.0); a=tone(a,k,g); a[...,:3]=b[...,:3]*(1-w)+a[...,:3]*w; print("gamma %.2f"%g); save(a,F+f"poze/{n}.png")
    if n=="Pietros_Cazut":  # the corded rims of the sockets; needs Pietros_Lovit finished
        o=lambda q:np.array(Image.open(F+f"poze/{q}.png")).astype(np.float32); Image.fromarray(petice.rims(o(n),o("Pietros_Lovit")).round().astype(np.uint8)).save(F+f"poze/{n}.png")
    m1.st(F+f"poze/{n}.png")
