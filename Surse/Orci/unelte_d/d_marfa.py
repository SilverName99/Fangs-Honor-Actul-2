# Marfa fiarelor: taie foaia în patru și le aduce la 256x256, ca cele din Assets/Resources/Merinde. Din rădăcina proiectului.
import numpy as np,cv2,sys
from PIL import Image
R="C:/Users/axise/Desktop/Fangs&Honor Actul 2/"; M=R+"Surse/Fiare/marfa/"
sys.path.insert(0,R+"Surse/Orci/unelte_b")
from b_finisare import bleed
im=np.array(Image.open(M+"generate/marfa_gen1.png").convert("RGBA")); al=im[...,3]
n,l,s,c=cv2.connectedComponentsWithStats((al>20).astype(np.uint8),connectivity=8)
for nume,(x,y) in dict(BlanaCeata=(0,0),Placa=(1,0),Venin=(0,1),Scoarta=(1,1)).items():
    ids=[i for i in range(1,n) if s[i,4]>400 and int(c[i][0]//1024)==x and int(c[i][1]//1024)==y]
    m=cv2.dilate(np.isin(l,ids).astype(np.uint8),np.ones((5,5)))>0; q=im.copy(); q[...,3]=np.where(m,al,0)
    a=np.clip((q[...,3].astype(np.float32)-22)/206,0,1)*255; o=np.dstack([bleed(q),a]).clip(0,255).round().astype(np.uint8); o[o[...,3]==0]=0
    ys,xs=np.nonzero(o[...,3]); i=Image.fromarray(o[ys.min():ys.max()+1,xs.min():xs.max()+1]); print(nume,len(ids),i.size)
    k=246/max(i.size); t=i.convert("RGBa").resize((round(i.width*k),round(i.height*k)),Image.LANCZOS)
    f=Image.new("RGBa",(256,256)); f.paste(t,((256-t.width)//2,(256-t.height)//2)); f.convert("RGBA").save(M+nume+".png")
