from rest import *
PL=[(640,358),(645,370),(700,395),(750,420),(780,456),(795,446),(830,418),(870,401),(905,398),(925,410),(938,432),(942,440),(957,415),(952,395),(935,372),(923,365),(926,360),(951,318),(945,315),(898,338),(880,318),(870,310),(872,305),(886,266),(880,264),(846,292),(830,285),(800,282),(796,278),(797,256),(790,254),(780,262),(760,255),(725,262),(690,290),(660,330)]
PJ=[(700,398),(780,438),(797,428),(830,402),(870,384),(905,381),(925,395),(940,436),(965,480),(976,498),(969,503),(935,493),(890,476),(835,486),(800,503),(785,470),(740,450)]
BR=[(556,215),(548,240),(543,256),(540,272),(533,288),(521,303),(510,318),(500,333),(485,348),(477,358),(474,370),(466,383),(455,397),(445,410)]
def zd(rot=76,k=.60,c=(530,322),f=.0):
    im=np.pad(r1("Zdrobitor_CiocanulSus"),((0,0),(0,30),(0,0))); src=r1("Zdrobitor_Stat"); h,w=im.shape[:2]
    t=np.radians(rot); co,si=np.cos(t)*k,np.sin(t)*k; x0,y0=805,350; M=np.float32([[co,-si,c[0]-co*x0+si*y0],[si,co,c[1]-si*x0-co*y0]])
    m=poly(im.shape,BR+[(445,600),(640,600),(640,250),(578,250),(578,215)],.6); d=cv2.distanceTransform((m>.5).astype(np.uint8),cv2.DIST_L2,5); um=.32+.60*ss(d,0,30)
    p=pre(im); fur=p*m[...,None]; q=over(strat(im,src,PJ,M,None,.6,um*.72),strat(im,src,PL,M,None,.6,um))
    behind=over(fur*np.float32([.8,.8,.8,1]),q)*m[...,None]; o=behind+p*(1-m[...,None]); o=unpre(o)
    return pete3(o,Z["Zdrobitor_CiocanulSus"])[0]
if __name__=="__main__":
    im=taie(curata(margine(zd()),2,250)); sv("Zdrobitor_CiocanulSus",im)
    # field version (second half of ciocan.py)
    IH=960.; z=rd(P+"Surse/Zdrobitor/zdrobitor_idle.png"); b=scal(im,1584/IH)
    def cizme(im):
        a=im[...,3]>120; r=a[int(im.shape[0]*.93):int(im.shape[0]*.995)]; c=np.nonzero(r.any(0))[0]; s=[t for t in np.split(c,np.nonzero(np.diff(c)>20)[0]+1) if len(t)>30]; return (s[0].mean()+s[-1].mean())/2,s[-1].mean()-s[0].mean(),np.nonzero(a.any(1))[0].max()
    mz,dz,jz=cizme(z); mb,db,jb=cizme(b); ex=190; W,HH=z.shape[1]+2*ex,1800; can=np.zeros((HH,W,4),np.uint8); x0=int(round(ex+mz-mb)); y0=HH-(z.shape[0]-jz)-jb
    hb=min(b.shape[0],HH-y0); can[y0:y0+hb,x0:x0+b.shape[1]]=b[:hb]; sv("Zdrobitor_CiocanulSus_camp",can); print(im.shape,can.shape,x0,y0,dz,db)
