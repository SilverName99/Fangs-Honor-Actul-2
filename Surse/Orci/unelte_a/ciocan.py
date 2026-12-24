# the raised hammer: the legs drawn in a little (8% at the feet), so the boots stand as far apart as in the standing drawing
im=rd(OUT+"Zdrobitor_CiocanulSus.png"); h,w=im.shape[:2]; IH=960.; cx=327.
Y,X=np.mgrid[0:h,0:w].astype(np.float32); f=1-(.08*ss(Y/h,.50,.90)); mx=(cx+(X-cx)/f).astype(np.float32)
a=im[...,3:4].astype(np.float32)/255; pm=np.concatenate([im[...,:3]*a,im[...,3:4].astype(np.float32)],-1); q=cv2.remap(pm,mx,Y,cv2.INTER_CUBIC,borderValue=(0,0,0,0)); al=np.clip(q[...,3:4],0,255)
im=taie(curata(np.concatenate([np.clip(q[...,:3]/np.maximum(al/255,1e-3),0,255),al],-1).astype(np.uint8),2,250)); scrie("Zdrobitor_CiocanulSus",im,IH)
# the field version: the scale of zdrobitor_idle.png, same boots, canvas wider by the same amount left and right and taller only upwards
z=idle["Zdrobitor"]; k=1584/IH; b=scal(im,k)
def cizme(im):
    a=im[...,3]>120; r=a[int(im.shape[0]*.93):int(im.shape[0]*.995)]; c=np.nonzero(r.any(0))[0]; s=[t for t in np.split(c,np.nonzero(np.diff(c)>20)[0]+1) if len(t)>30]; return (s[0].mean()+s[-1].mean())/2,s[-1].mean()-s[0].mean(),np.nonzero(a.any(1))[0].max()
mz,dz,jz=cizme(z); mb,db,jb=cizme(b); ex=190; W,HH=z.shape[1]+2*ex,1800; can=np.zeros((HH,W,4),np.uint8)
x0=int(round(ex+mz-mb)); y0=HH-(z.shape[0]-jz)-jb; print("cizme",dz,db,"pus la",x0,y0,b.shape); assert x0>=0 and y0>=0 and x0+b.shape[1]<=W
hb=min(b.shape[0],HH-y0); can[y0:y0+hb,x0:x0+b.shape[1]]=b[:hb]; Image.fromarray(can).save(OUT+"Zdrobitor_CiocanulSus_camp.png")
v=Image.new("RGB",(W*2,HH),(120,112,100)); v.paste(Image.fromarray(z),(ex,HH-1600),Image.fromarray(z)); u=Image.fromarray(can); v.paste(u,(W,0),u); g=u.copy(); g.putalpha(g.getchannel("A").point(lambda t:t//2)); v.paste(g,(0,0),g); v.resize((W,HH//2)).save(D+"ciocan.png")
