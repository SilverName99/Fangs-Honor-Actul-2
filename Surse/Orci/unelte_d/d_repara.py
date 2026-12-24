# Runda a doua: capul Stegarului la culoarea trupului, același topor în toate pozele, prăjina fără capete în plus.
# repara(d) primește pozele gata tăiate (dicționar nume -> RGBA) și le întoarce îndreptate. Coordonatele sunt ale pozelor finale.
import cv2,numpy as np
W=np.array([.299,.587,.114],np.float32)
def smooth(a,b,x): t=np.clip((x-a)/(b-a),0,1); return t*t*(3-2*t)
def pol(sh,*ps,moale=0):
    m=np.zeros((sh[0]*4,sh[1]*4),np.uint8)
    for p in ps: cv2.fillPoly(m,[np.round(np.array(p,np.float32)*4).astype(np.int32)],255)
    m=cv2.resize(m,(sh[1],sh[0]),interpolation=cv2.INTER_AREA).astype(np.float32)/255
    return cv2.GaussianBlur(m,(0,0),moale) if moale else m
def peste(jos,sus):
    a=sus[...,3:]/255.; b=jos[...,3:]/255.; o=a+b*(1-a); c=(sus[...,:3]*a+jos[...,:3]*b*(1-a))/np.maximum(o,1e-4); return np.dstack([c,o*255])
def duce(src,m,ang,k,la,de,sh):
    # piesa m din src, rotită cu ang grade în sensul acelor, mărită k, punctul de -> la
    t=np.deg2rad(ang); c,s=np.cos(t)*k,np.sin(t)*k
    M=np.array([[c,-s,la[0]-c*de[0]+s*de[1]],[s,c,la[1]-s*de[0]-c*de[1]]],np.float32)
    a=src[...,3:]/255.*m[...,None]; p=cv2.warpAffine(np.dstack([src[...,:3]*a,a]).astype(np.float32),M,(sh[1],sh[0]),flags=cv2.INTER_CUBIC)
    a=np.clip(p[...,3:],0,1); return np.dstack([np.clip(p[...,:3]/np.maximum(a,1e-3),0,255),a*255])
lab=lambda c:cv2.cvtColor((np.clip(c,0,255)/255).astype(np.float32),cv2.COLOR_RGB2LAB)
rgb=lambda l:cv2.cvtColor(l.astype(np.float32),cv2.COLOR_LAB2RGB)*255
# ---- capul: conturul pielii (pe lângă fundalul gol poate trece), gura scoasă, un petic de burtă pentru măsură
CAP={"Atac":([(470,300),(480,250),(520,215),(570,205),(625,225),(645,262),(655,258),(660,262),(650,300),(640,325),(655,360),(610,372),(588,360),(562,352),(500,322),(482,318)],[(496,338),(560,322),(576,352),(540,362),(496,362)],(650,520,830,575)),
 "Ferit":([(640,195),(655,130),(700,100),(760,98),(815,130),(815,180),(838,182),(800,235),(800,290),(760,290),(738,262),(715,250),(665,228),(650,222)],[(648,232),(710,222),(728,250),(700,262),(648,245)],(560,470,740,530)),
 "Lovit":([(650,225),(690,160),(730,130),(790,128),(845,170),(845,230),(870,250),(830,285),(805,285),(790,300),(750,285),(748,250),(735,238),(705,215),(680,212)],[(676,196),(700,190),(738,212),(752,205),(745,238),(720,240),(680,214)],(700,480,770,590)),
 "Cazut":([(470,130),(500,80),(550,52),(600,58),(628,85),(640,92),(655,95),(665,130),(668,215),(650,232),(632,252),(570,262),(545,262),(520,240),(490,215)],[(570,250),(600,225),(630,235),(622,250),(575,265)],(820,390,905,495)),
 "SteagulSus":([(370,1000),(378,900),(400,868),(450,848),(492,858),(530,925),(553,978),(545,990),(530,1000),(520,1040),(475,1030),(460,1000),(420,992)],[(376,938),(395,922),(425,925),(445,955),(455,950),(450,985),(425,995),(376,978)],(420,1260,640,1370))}
def cap(a,p):
    P,G,(x0,y0,x1,y1)=CAP[p]; sh=a.shape; c=a[...,:3].astype(np.float32); L=lab(c); h=cv2.cvtColor((c/255).astype(np.float32),cv2.COLOR_RGB2HSV)
    sl=(a[...,3]>200)&(L[...,0]>14)&(L[...,0]<78)&(h[...,0]>18)&(h[...,0]<75)&(h[...,1]>.22)&(h[...,1]<.7)
    z=np.zeros(sh[:2],bool); z[y0:y1,x0:x1]=1; r=L[z&sl]; ba,bb=np.median(r[:,1]),np.median(r[:,2])
    m=pol(sh,P,moale=2.5)*(1-pol(sh,G,moale=2))
    hu=(h[...,0]+180)%360-180
    w=m*smooth(9,17,hu)*(1-smooth(66,85,hu))*smooth(.16,.27,h[...,1])*(1-.92*smooth(.62,.80,h[...,1])*smooth(38,55,L[...,0]))
    # culoarea medie din jur e adusă la ținta capului; urmele de pensulă rămân
    q=w*(a[...,3]>200)+1e-6; B=lambda v:cv2.GaussianBlur((v*q).astype(np.float32),(0,0),9)/np.maximum(cv2.GaussianBlur(q.astype(np.float32),(0,0),9),1e-5)
    da=np.clip(ba+(.8 if p=="Cazut" else 3)-B(L[...,1]),-11,1.5); db=np.clip(bb+1.0-B(L[...,2]),-7,4)
    M=(m>.9)&(w>.5); i0=np.median(L[M],0); L2=L.copy(); L2[...,1]+=da*w; L2[...,2]+=db*w; c2=np.clip(rgb(L2),0,255)
    i1=np.median(lab(c2)[M],0); print(f"  capul {p}: a {i0[1]:.1f} -> {i1[1]:.1f}, burta {ba:.1f}; b {i0[2]:.1f} -> {i1[2]:.1f}, burta {bb:.1f}")
    return np.dstack([c2*(m>0)[...,None]+c*(m<=0)[...,None],a[...,3]])
def fara_sange(t):
    # tăișul din Cazut e pătat: petele se fac os-fier, ca restul tăișului
    L=lab(t[...,:3]); H,Wd=t.shape[:2]; z=pol(t.shape,[(0,690),(60,715),(130,730),(215,725),(215,765),(0,765)],moale=1.5)
    s=z*smooth(13,20,L[...,1]); s=cv2.GaussianBlur(cv2.dilate(s,np.ones((3,3))),(0,0),.8)*z
    L2=L.copy(); L2[...,1]=5+(L[...,1]-5)*.15; L2[...,2]=12+(L[...,2]-12)*.3; L2[...,0]=L[...,0]*.75+31
    o=L*(1-s[...,None])+L2*s[...,None]; return np.dstack([np.clip(rgb(o),0,255),t[...,3]])
def sterge(a,*ps):
    a=a.astype(np.float32).copy(); a[...,3]*=1-pol(a.shape,*ps); return a
def umbra(t,pumn,put=.45,r=7):
    # umbra mâinii pe coadă
    u=cv2.GaussianBlur(pumn,(0,0),r); t=t.copy(); t[...,:3]*=1-put*np.clip(u*1.6,0,1)[...,None]; return t
def lum(a,m): m=(m>.9)&(a[...,3]>200); return float((a[...,:3]@W)[m].mean())
def repara(d):
    d={k:v.astype(np.float32) for k,v in d.items()}
    cz,lv=d["Cazut"],d["Lovit"]
    TC=pol(cz.shape,[(0,600),(300,600),(276,720),(215,765),(0,765)]); curat=fara_sange(cz)
    TL=pol(lv.shape,[(0,765),(50,755),(64,752),(79,768),(83,783),(99,801),(118,812),(200,770),(200,960),(0,960)])
    # Ferit
    a=d["Ferit"]; st=[(130,425),(300,425),(311,496),(321,500),(328,508),(330,520),(328,536),(323,543),(318.5,549),(319,556),(324,563),(300,566),(290,625),(130,625)]
    ve=pol(a.shape,st); l0=lum(a,ve); b=sterge(a,st,[(880,60),(905,62.5),(911,63.5),(914.5,66),(914.5,100),(912,128),(909,145),(910,165),(913.5,182),(920,196),(924.5,206),(931,235),(939,250),(938,262),(935,280),(933,294),(915,294),(880,230)])
    t=duce(curat,TC,0.5,.98,(250,502),(155,664),a.shape); t[...,:3]*=(l0/lum(t,np.ones(a.shape[:2])))**.6
    d["Ferit"]=peste(umbra(t,pol(a.shape,[(321,500),(330,520),(321,546),(420,560),(420,480)])),b)
    # Atac: pânza imaginii crește la stânga cu D, ca să încapă vârful tăișului
    D=34; a=np.pad(d["Atac"],((0,0),(D,0),(0,0))); X=lambda p:[(x+D,y) for x,y in p]
    st=X([(-D,215),(150,215),(193,339),(203,350),(206,358),(200,365),(182,371.5),(167,376),(159,384),(150,430),(-D,430)])
    ve=pol(a.shape,st); l0=lum(a,ve); b=sterge(a,st,X([(767,0),(767,36),(774,32),(781,30.5),(789,31),(795,33.5),(800,37),(806,39),(806,0)]))
    t=duce(curat,TC,22,.95,(116+D,307),(155,664),a.shape); t[...,:3]*=(l0/lum(t,np.ones(a.shape[:2])))**.6
    d["Atac"]=peste(umbra(t,pol(a.shape,X([(193,339),(206,358),(165,377),(165,420),(260,420),(260,340)]))),b)
    # Steagul sus: lama veche dispare sub pielea coapsei din Lovit, lama adevărată atârnă cu tăișul într-o parte
    a=d["SteagulSus"]; ve=[(198,1637),(228,1631),(250,1615),(262,1600),(268,1588),(330,1588),(326,1602),(318,1604),(322,1618),(335,1630),(352,1634),(382,1624),(366,1665),(358,1710),(368,1752),(340,1752),(300,1742),(250,1715),(222,1685)]
    m=pol(a.shape,ve); m=cv2.GaussianBlur(cv2.dilate(m,np.ones((7,7))),(0,0),1.6)
    f=duce(lv,np.ones(lv.shape[:2],np.float32),0,1.3,(250,1660),(390,775),a.shape)
    L,F=lab(a[...,:3]),lab(f[...,:3]); ring=(cv2.dilate(m,np.ones((41,41)))>.5)&(m<.02)&(a[...,3]>200); yy,xx=np.mgrid[:a.shape[0],:a.shape[1]]
    # lumina și culoarea din jur, întinse peste gol; din coapsa împrumutată rămâne doar desenul pielii
    q=(ring&(xx<330)).astype(np.float32); E=lambda V,s:np.dstack([cv2.GaussianBlur(V[...,i]*q,(0,0),s) for i in range(3)])/np.maximum(cv2.GaussianBlur(q,(0,0),s),1e-4)[...,None]
    fin=F-np.dstack([cv2.GaussianBlur(F[...,i],(0,0),14) for i in range(3)]); N_=rgb(E(L,26)*np.array([1,.7,1])+fin*np.array([.95,.4,.5])); N_=np.clip(N_,0,255)
    b=a.copy(); b[...,:3]=a[...,:3]*(1-m[...,None])+N_*m[...,None]
    r=(pol(a.shape,[(323,1553),(348,1558),(348,1596),(320,1596)])>.5).astype(np.uint8)  # colțul gulerului vechi
    b[...,:3]=cv2.inpaint(np.clip(b[...,:3],0,255).astype(np.uint8),r*255,6,cv2.INPAINT_TELEA)
    t=duce(lv,TL,-27,1.21,(297,1588),(66,787),a.shape); k=lum(a,pol(a.shape,ve))/lum(t,np.ones(a.shape[:2])); t[...,:3]*=k**.6
    s=cv2.GaussianBlur(np.roll(t[...,3]/255,(9,7),(0,1)),(0,0),7); b[...,:3]*=1-.5*s[...,None]
    o=peste(b,t); o[...,3]=np.maximum(o[...,3],0); d["SteagulSus"]=o
    d["Lovit"]=sterge(lv,[(1121,0),(1121,62.5),(1126,62),(1133,61.5),(1139,64.5),(1145,68.5),(1150,71.5),(1156,73.5),(1170,60),(1170,0)])
    for p in CAP:
        q=d[p]
        if p=="Atac": q=np.dstack([q]); r=cap(q[:,D:],p); q[:,D:]=r; d[p]=q
        else: d[p]=cap(q,p)
    for p in d:
        o=np.clip(d[p],0,255).round().astype(np.uint8); o[o[...,3]==0]=0
        n,l,s,_=cv2.connectedComponentsWithStats((o[...,3]>0).astype(np.uint8),connectivity=8); o[np.isin(l,[i for i in range(1,n) if s[i,4]<130])]=0; d[p]=o
    return d
