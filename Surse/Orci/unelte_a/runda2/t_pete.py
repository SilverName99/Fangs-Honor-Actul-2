from lib2 import *; from zone import Z
def pete3(im,zs,put=.95):
    l=tolab(im); L,a,b=l[...,0],l[...,1],l[...,2]; G=lambda x,q:cv2.GaussianBlur(x,(0,0),q); m=np.zeros(L.shape,np.float32)
    for z in zs: m=np.maximum(m,poly(L.shape,z))
    h=np.degrees(np.arctan2(G(b,1),G(a,1))); C=np.hypot(a,b); ok=m*(im[...,3]>200)*(L>14)*(h>66)*(C>10); s=im.shape[0]/45
    n=G(ok.astype(np.float32),s)+1e-3; ma,mb,mL=[G(x*ok.astype(np.float32),s)/n for x in (a,b,L)]; hm=np.degrees(np.arctan2(mb,ma))
    w=ss(hm-h,2.5,11)*ss(L,9,16)*G(m,im.shape[0]/200)*put; w=G(w.astype(np.float32),1.2); sc=np.clip(L/np.maximum(mL,1),.55,1.2)
    l[...,1]=a+(ma*sc-a)*w; l[...,2]=b+(mb*sc-b)*w; return back(l,im),w,m
if __name__=="__main__":
    T=[]
    for n,s in (("Orc_Ferit",.75),("Zdrobitor_Ferit",.75),("Orc_Racnet",.45),("Zdrobitor_CiocanulSus",.68),("Tobosar_Ferit",.75),("Aruncator_Ferit",.75)):
        a=r1(n); b,w,m=pete3(a,Z[n]); row=[]
        for q in (a,b,None):
            c=a if q is None else q; g=np.full(a.shape[:2]+(3,),110,np.float32); al=c[...,3:4]/255.; g=(g*(1-al)+c[...,:3]*al)
            if q is None: g=g*.6; g[...,2]+=m*60; g[...,0]+=w*150
            row.append(cv2.resize(g.clip(0,255).astype(np.uint8),None,fx=s,fy=s,interpolation=cv2.INTER_AREA))
        T.append(np.hstack(row))
    for i in range(0,6,2):
        W=max(t.shape[1] for t in T[i:i+2]); Image.fromarray(np.vstack([np.pad(t,((0,0),(0,W-t.shape[1]),(0,0))) for t in T[i:i+2]])).save(f"p{i//2}.png")
