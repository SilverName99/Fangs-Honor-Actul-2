import os,subprocess,sys,json
import numpy as np,cv2
from PIL import Image
sys.path.insert(0,os.path.dirname(os.path.abspath(__file__)))
from ton import tolab,back,ss
P="C:/Users/axise/Desktop/Fangs&Honor Actul 2/"; D="C:/Users/axise/AppData/Local/Temp/claude/s/003104233612/scratchpad/orci_A/"; A="C:/Users/axise/Desktop/Fangs&Honor Visual Novel/Actul 1/Personaje/"
L=P+"Assets/Art/Lovituri/"; G=P+"Surse/Orci/generate/"; OUT=P+"Surse/Orci/poze/"
def rd(f): return np.array(Image.open(f).convert("RGBA"))
def margine(im):
    """edge pixels (alpha<250 and 1 px inside) take the colour of the solid paint beside them: no halo on any ground"""
    a=im[...,3]; solid=cv2.erode((a>=250).astype(np.uint8),np.ones((3,3),np.uint8))
    d,lab=cv2.distanceTransformWithLabels((solid==0).astype(np.uint8),cv2.DIST_L2,5,labelType=cv2.DIST_LABEL_PIXEL)
    ys,xs=np.nonzero(solid); m=np.zeros((lab.max()+1,3),np.uint8); m[lab[ys,xs]]=im[ys,xs,:3]
    near=cv2.GaussianBlur(m[lab],(0,0),0.8); o=im.copy(); fix=(solid==0)&(a>0)&(d<12)
    w=np.clip((255-a.astype(np.float32))/120,0,1)[...,None]                     # the more transparent, the more it borrows
    o[...,:3]=np.where(fix[...,None],np.clip(im[...,:3]*(1-w)+near*w,0,255),im[...,:3]).astype(np.uint8); return o
def curata(im,lo=14,hi=240,specks=300):
    a=im[...,3].astype(np.float32); a=np.clip((a-lo)/(hi-lo),0,1)*255; im=im.copy(); im[...,3]=a.astype(np.uint8)
    n,lab,st,_=cv2.connectedComponentsWithStats((im[...,3]>0).astype(np.uint8),connectivity=8); b=1+int(np.argmax(st[1:,4]))
    for k in range(1,n):
        if k!=b and st[k,4]<specks: im[...,3][lab==k]=0
    return im
def pete(im,put=0.8):
    """the pink and violet blotches on the skin go back to the skin's own colour (the red scars stay, fainter)"""
    l=tolab(im); a,b=l[...,1],l[...,2]; v=(im[...,3]>200).astype(np.float32)
    C=np.hypot(a,b); h=np.degrees(np.arctan2(b,a)); pie=((h>62)&(C>14)&(l[...,0]>12)).astype(np.float32)*v
    s=im.shape[0]/90; dens=cv2.GaussianBlur(pie,(0,0),s)/(cv2.GaussianBlur(v,(0,0),s)+1e-3)
    ma,mb=[cv2.GaussianBlur(x*pie,(0,0),s)/(cv2.GaussianBlur(pie,(0,0),s)+1e-3) for x in (a,b)]
    w=ss(dens,.45,.7)*ss(62-h,2,22)*ss(26-a,0,8)*ss(l[...,0],14,24)*put; w=cv2.GaussianBlur(w,(0,0),1)
    l[...,1]=a+(ma-a)*w; l[...,2]=b+(mb-b)*w; return back(l,im)
def stat(im):
    m=im[...,3]>250; l=tolab(im)[m]; return l.mean(0),l.std(0)
def ton(im,ref,put=0.6,L_put=None):
    """mean and spread of Lab, part of the way to the reference"""
    (m,s),(M,Z)=stat(im),stat(ref); l=tolab(im); p=np.float32([put if L_put is None else L_put,put,put])
    k=1+(np.clip(Z/s,.75,1.3)-1)*p; l=(l-m)*k+m+(M-m)*p; l[...,0]=np.clip(l[...,0],0,100); return back(l,im)
def taie(im,mg=4):
    ys,xs=np.nonzero(im[...,3]>0); c=im[ys.min():ys.max()+1,xs.min():xs.max()+1]; return np.pad(c,((mg,mg),(mg,mg),(0,0)))
def scal(im,k):
    if abs(k-1)<.004: return im
    a=im[...,3:4].astype(np.float32)/255; pm=np.concatenate([im[...,:3]*a,im[...,3:4]],-1).astype(np.float32)
    q=cv2.resize(pm,(round(im.shape[1]*k),round(im.shape[0]*k)),interpolation=cv2.INTER_AREA if k<1 else cv2.INTER_CUBIC); al=np.clip(q[...,3:4],0,255)
    return np.concatenate([np.clip(q[...,:3]/np.maximum(al/255,1e-3),0,255),al],-1).astype(np.uint8)
H={}
def scrie(n,im,h):
    """h: the standing man's height in px of this picture; the number = picture / standing man"""
    Image.fromarray(im).save(OUT+n+".png"); H[n]=round(im.shape[0]/h,2); m,s=stat(im)
    print(n.ljust(26),im.shape[1],im.shape[0],"inaltime",H[n],"Lab",m.round(1),"L std",s[0].round(1))
def dinact1(f,den=5):
    t=D+"_tmp.png"; subprocess.run([sys.executable,"-I","-X","utf8",P+"Tools/img/curata_desen.py",f,t,"--margin","4","--denoise",str(den)],check=True); return rd(t)
