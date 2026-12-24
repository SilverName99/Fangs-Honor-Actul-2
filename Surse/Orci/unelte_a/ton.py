import numpy as np,cv2
from PIL import Image
D="C:/Users/axise/AppData/Local/Temp/claude/s/003104233612/scratchpad/orci_A/"
def tolab(im): return cv2.cvtColor(im[...,:3].astype(np.float32)/255,cv2.COLOR_RGB2LAB)
def back(lab,im):
    o=im.copy(); o[...,:3]=np.clip(cv2.cvtColor(lab.astype(np.float32),cv2.COLOR_LAB2RGB)*255+.5,0,255).astype(np.uint8); return o
def ss(x,a,b):
    t=np.clip((x-a)/(b-a),0,1); return t*t*(3-2*t)
def orc2(im,box=None,db=7.0,da=-2.2):
    """cold grey skin -> dark grey-green: only pixels that are cool (b small, a not red)"""
    l=tolab(im); L,a,b=l[...,0],l[...,1],l[...,2]
    A=cv2.GaussianBlur(a,(0,0),4); B=cv2.GaussianBlur(b,(0,0),4)          # skin a 0..1.5; the fur 2.5, leather 7
    w=ss(3.0-A,0.2,1.8)*ss(17-B,0,5)
    w=cv2.GaussianBlur(w.astype(np.float32),(0,0),2)
    k=ss(L,8,28); l[...,2]+=db*w*k; l[...,1]+=da*w*k
    return back(l,im),w
def orc3(im,c=0.93,da=-0.4):
    """mustard skin -> ochre: less chroma, a breath greener"""
    l=tolab(im); L,a,b=l[...,0],l[...,1],l[...,2]; h=np.degrees(np.arctan2(b,a)); C=np.hypot(a,b)
    w=ss(h,64,74)*ss(C,14,26); w=cv2.GaussianBlur(w.astype(np.float32),(0,0),1.5)
    l[...,1]=a*(1-w*(1-c))+da*w; l[...,2]=b*(1-w*(1-c)); return back(l,im),w
if __name__=="__main__":
    i2=np.array(Image.open(D+"idle2.png")); i3=np.array(Image.open(D+"idle3.png")); o=Image.open("C:/Users/axise/Desktop/Fangs&Honor Actul 2/Surse/Orc/orc_idle.png").convert("RGBA")
    for n,p in (("piele2",i2[850:950,170:260]),("blana2",i2[300:420,100:200]),("piele3",i3[850:950,170:260]),("piele1",np.array(o)[850:950,170:260])):
        l=tolab(p); print(n,l.reshape(-1,3).mean(0).round(1),l.reshape(-1,3).std(0).round(1))
    r2,w2=orc2(i2); r3,w3=orc3(i3); Image.fromarray(r2).save(D+"idle2t.png"); Image.fromarray(r3).save(D+"idle3t.png")
    sh=Image.new("RGB",(3072,1600),(125,117,105))
    for k,i in enumerate((o,Image.fromarray(r2),Image.fromarray(r3))): sh.paste(i,(1024*k,0),i)
    sh.save(D+"trei_idle_t.jpg",quality=92); Image.fromarray(np.hstack([(w2*255).astype(np.uint8),(w3*255).astype(np.uint8)])).resize((1024,800)).save(D+"masti.png")
