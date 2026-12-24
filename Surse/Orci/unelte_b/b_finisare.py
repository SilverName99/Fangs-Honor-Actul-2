# Curăță, aduce culorile, scoate steaua de lumină de la Scutas_Ferit și scrie pozele și numerele de înălțime.
import cv2,numpy as np,json
from PIL import Image
S="C:/Users/axise/Desktop/Fangs&Honor Actul 2/_teste/orci_b/"
P="C:/Users/axise/Desktop/Fangs&Honor Actul 2/Surse/Orci/"
W=np.array([.299,.587,.114])
SC={"Scutas":{"Izbitura":.715,"Pavaza":.71,"Lovit":.62,"Ferit":.622,"Cazut":.62},"Vanator":{"Sulita":.661,"Panda":.666,"Lovit":.60,"Ferit":.556,"Cazut":.60}}
TINTA={"Scutas":(73.,.635),"Vanator":(76.,.615)}
def bleed(im):
    a=im[...,3]/255.; w=np.where(a>.97,1.,a)[...,None].astype(np.float32); c=im[...,:3].astype(np.float32)
    n=cv2.GaussianBlur(c*(a[...,None]>.97),(0,0),2.5); d=cv2.GaussianBlur((a>.97).astype(np.float32),(0,0),2.5)[...,None]
    inn=np.where(d>1e-3,n/np.maximum(d,1e-3),c); return np.where(a[...,None]>.97,c,c*w+inn*(1-w))
def finish(im,o,den):
    al=im[...,3].astype(np.float32); al=np.clip((al-22)/(228-22),0,1)*255
    c=bleed(im)
    if den: 
        b=cv2.cvtColor(np.clip(c,0,255).astype(np.uint8),cv2.COLOR_RGB2BGR); b=cv2.fastNlMeansDenoisingColored(b,None,den,den,3,11); c=cv2.cvtColor(b,cv2.COLOR_BGR2RGB).astype(np.float32)
    m=al>200; y=c@W; s=((c.max(2)-c.min(2))/np.maximum(c.max(2),1))[m].mean(); ty,ts=TINTA[o]
    g=(ty/y[m].mean())**.75; k=(ts/s)**.75
    c=(c@W)[...,None]+(c-(c@W)[...,None])*k; c=np.clip(c*g,0,255)
    out=np.dstack([c,al]).round().astype(np.uint8)
    out[out[...,3]==0]=0
    n,l,st,_=cv2.connectedComponentsWithStats((out[...,3]>0).astype(np.uint8),connectivity=8)
    small=np.isin(l,[i for i in range(1,n) if st[i,4]<130]); out[small]=0
    ys,xs=np.nonzero(out[...,3]>0); out=out[ys.min():ys.max()+1,xs.min():xs.max()+1]
    return np.pad(out,((4,4),(4,4),(0,0))),round(float(g),3),round(float(k),3)
def spark(im):
    # the parry: the star of light goes (nothing glows), the splinters and three thin sparks stay, the rim keeps its iron
    E=np.array([(196,212),(210,185),(222,160),(231,148),(240,137),(250,126),(258,116),(266,108),(274,100),(288,87),(300,77),(318,64),(345,50)],np.int32)
    H,Wd=im.shape[:2]; m=np.zeros((H,Wd),np.uint8); cv2.fillPoly(m,[np.vstack([E,[(345,20),(205,20),(196,60)]])],255)
    out=m>0; d=cv2.distanceTransform(m,cv2.DIST_L2,5)
    yy,xx=np.mgrid[:H,:Wd]; box=(xx>205)&(xx<345)&(yy>55)&(yy<140)&out&~((yy>111)&(xx<216))
    c=im[...,:3].astype(np.float32); al=im[...,3].astype(np.float32); y=c@W
    keep=np.maximum(np.clip((d-24)/3,0,1)*np.clip((al-105)*3,0,255),al*np.clip(1.6-d,0,1))
    al=np.where(box,keep,al); 
    warm=box&(d>20)&(keep>0); c=np.where(warm[...,None],np.array([226,146,62],np.float32),c)
    r=np.hypot(xx-270,yy-103); f=np.clip((38-r)/12,0,1)*(~out)*np.clip((y-125)/50,0,1)
    dim=(100+.12*y)[...,None]*np.array([1.42,.86,.46],np.float32); c=c*(1-f[...,None])+dim*f[...,None]
    return np.dstack([c,al]).clip(0,255).astype(np.uint8)
if __name__=="__main__":
    R={}
    for o,d in SC.items():
        im=np.array(Image.open(P+f"generate/{o}_Idle_gen1.png").convert("RGBA")); idh=None
        q,g,k=finish(im,o,0); idh=q.shape[0]-8; print(o,"Idle",q.shape,g,k)
        i=Image.fromarray(q); i.save(S+f"{o}_idle_full.png")
        # Idle: 1600 tall like zdrobitor_idle; Stat: the same drawing, 4 px margin
        t=i.resize((round(i.width*1592/(i.height-8)) if 0 else round(i.width*1600/i.height),1600),Image.LANCZOS); t.save(P+f"poze/{o}_Idle.png"); t.save(P+f"poze/{o}_Stat.png")
        for p,s in d.items():
            im=np.array(Image.open(S+f"cut_{o}_{p}.png"))
            if (o,p)==("Scutas","Ferit"): im=spark(im)
            q,g,k=finish(im,o,3); Image.fromarray(q).save(P+f"poze/{o}_{p}.png")
            R[f"{o}_{p}"]=round((q.shape[0]-8)/s/idh,3); print(o,p,q.shape,g,k,R[f"{o}_{p}"])
    json.dump(R,open(S+"nr.json","w"))
