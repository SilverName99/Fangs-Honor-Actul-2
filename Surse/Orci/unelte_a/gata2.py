from gata import *
from ton import orc2,orc3
# --- standing: Orc2 with the pelt without the wolf's head (from cell 1 of the repaired sheet)
i2,_=orc2(rd(D+"idle2.png"),db=5.5,da=-1.8); i3,_=orc3(rd(D+"idle3.png"))
rep=rd(D+"A5_reparat.png")[54:54+1420,457:457+900]; k=(1594-8+1)/1420; rep=scal(rep,k); can=np.zeros((1600,1024,4),np.uint8); h,w=rep.shape[:2]; w=min(w,1016); h=min(h,1592); can[8:8+h,8:8+w]=rep[:h,:w]
bm=np.array(Image.open(D+"bm0.png")).astype(np.float32)/255; M=np.zeros((3060,5440),np.float32); M[39:39+765,265:265+906]=bm; m=M[54:54+1420,457:457+900]; m=cv2.resize(m,(rep.shape[1],rep.shape[0])); mm=np.zeros((1600,1024),np.float32); mm[8:8+h,8:8+w]=m[:h,:w]
mm=np.clip(cv2.GaussianBlur(cv2.dilate(mm,np.ones((25,25))),(0,0),7),0,1)
ring=(mm>.05)&(mm<.6)&(i2[...,3]>250)&(can[...,3]>250); la,lb=tolab(i2),tolab(can); lb=(lb-lb[ring].mean(0))*(la[ring].std(0)/lb[ring].std(0)).clip(.8,1.25)+la[ring].mean(0); lb[...,0]=lb[...,0].clip(0,100); can=back(lb,can)
al=np.maximum(can[...,3],0).astype(np.float32); m3=mm[...,None]; a0=i2[...,3:4].astype(np.float32)/255; a1=al[...,None]/255; na=a0*(1-m3)+a1*m3
i2=np.concatenate([np.clip((i2[...,:3]*a0*(1-m3)+can[...,:3]*a1*m3)/np.maximum(na,1e-3),0,255),na*255],-1).astype(np.uint8)
orc=rd(P+"Surse/Orc/orc_idle.png")
for n,im in (("Orc2",i2),("Orc3",i3)):
    c=curata(margine(im),specks=200); Image.fromarray(c).save(OUT+n+"_Idle.png"); s=taie(c); scrie(n+"_Stat",s,s.shape[0])
    if n=="Orc2": i2=c
    else: i3=c
# --- the five poses; the standing man of the sheet is 1420 px
k1=1420.
subprocess.run([sys.executable,"-I","-X","utf8",D+"taie.py",D+"A5_reparat.png",D+"o2"],check=True)
for n,ref,p in (("Orc2",i2,"o2"),("Orc3",i3,"o3")):
    for i,z in ((1,"Atac"),(2,"Racnet"),(3,"Lovit"),(4,"Ferit"),(5,"Cazut")):
        im=taie(curata(margine(rd(D+f"{p}_{i}.png")),specks=1500)); im=ton(im,ref,.6,.35); q=1600/k1 if z=="none" else 1
        if n=="Orc2": im,_=orc2(im,db=4.5,da=-1.6)
        hh=k1*(.94 if z=="Cazut" else 1); scrie(f"{n}_{z}",im,hh)
json.dump(H,open(D+"inaltimi2.json","w"))
# --- the faces, framed as Fete/Orc.png
def fata(gen,fin,n,x0,y0,l,pol):
    f=fin; q=1.4857; c=rd(G+gen); (c2,_)=orc2(c,db=5.5,da=-1.8) if n=="Orc2" else orc3(c)
    a=c2.copy(); m=np.zeros(a.shape[:2],np.uint8)
    for p in pol: cv2.fillPoly(m,[np.int32([[(x+48)*q,(y+40)*q] for x,y in p])],1)
    a[...,3]=np.where(cv2.GaussianBlur(m.astype(np.float32),(0,0),1)>.5,0,a[...,3])
    X,Y,Lg=[int(v*q) for v in (x0+48,y0+40,l)]; t=a[Y:Y+Lg,X:X+Lg]; t=curata(margine(t),specks=4000); t=scal(t,330/Lg); t=np.array(Image.fromarray(t).resize((330,330),Image.LANCZOS)) if t.shape[0]!=330 else t
    Image.fromarray(t).save(OUT+n+"_Fata.png"); return t
A1=fata("A3_orc2_idle_gen.png",i2,"Orc2",250,54,311,[[(533,125),(620,100),(620,240),(560,250),(534,185)]])
A2=fata("A4_orc3_idle_gen.png",i3,"Orc3",250,42,322,[[(519,100),(640,100),(640,240),(570,215),(519,178)]])
b=Image.new("RGB",(1000,340),(128,120,110)); 
for i,t in enumerate((rd(P+"Assets/Art/Interfata/Fete/Orc.png"),A1,A2)): u=Image.fromarray(t); b.paste(u,(i*335,5),u)
b.save(D+"fete.png")
s=Image.new("RGB",(2048,1600),(125,117,105))
for i,t in enumerate((i2,i3)): u=Image.fromarray(t); s.paste(u,(1024*i,0),u)
s.save(D+"idle_gata.jpg",quality=92)
