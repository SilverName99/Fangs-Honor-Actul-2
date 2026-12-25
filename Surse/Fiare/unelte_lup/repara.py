"""Runda a doua: dintii de sus la Muscatura, ochii inchisi si coada lui Cazut, pata de la Lovit. Coordonate in imaginea decupata din prima runda."""
import sys;sys.path.insert(0,"C:/Users/axise/AppData/Local/Temp/claude/s/003104233612/scratchpad/lup_ales")
from poze import *
S=8
def layer(box):return Image.new("RGBA",((box[2]-box[0])*S,(box[3]-box[1])*S),(0,0,0,0))
def down(l,b=0.):
  a=np.array(l).astype(np.float32);a[...,:3]*=a[...,3:]/255;a=cv2.resize(a,(l.width//S,l.height//S),interpolation=cv2.INTER_AREA)
  return cv2.GaussianBlur(a,(0,0),b) if b else a          # premultiplicat
def comp(top,bot):  # premultiplicate
  return top+bot*(1-top[...,3:]/255)
def pm(a):a=a.astype(np.float32).copy();a[...,:3]*=a[...,3:]/255;return a
def un(a):o=a.copy();o[...,:3]=a[...,:3]*255/np.maximum(a[...,3:],1e-3);return o
def bez(p,q,r,n=14):t=np.linspace(0,1,n)[:,None];p,q,r=map(np.float64,(p,q,r));return (1-t)**2*p+2*t*(1-t)*q+t*t*r
def tooth(l,box,x,y,w,h,lean,k=1.):
  """un dinte: baza la (x,y), latime w, inaltime h, varful impins cu lean spre gat; mat, luminat din stanga"""
  T=np.array([x+lean,y+h]);A=np.array([x-w/2,y-2]);B=np.array([x+w/2,y-2])
  lf=bez(A,(x-w*.42+lean*.12,y+h*.6),T);rt=bez(T,(x+w*.36+lean*.45,y+h*.45),B);f=lambda P:[((px-box[0])*S,(py-box[1])*S) for px,py in P]
  d=ImageDraw.Draw(l);c=lambda r,g,b:(int(r*k),int(g*k),int(b*k),255)
  P=np.vstack([lf,rt]);cen=P.mean(0);d.polygon(f(cen+(P-cen)*1.0+np.sign(P-cen)*.45),fill=(46,30,30,210))
  d.polygon(f(P),fill=c(150,134,122))
  md=bez(B*.45+A*.55,(x+w*.10+lean*.3,y+h*.5),T);d.polygon(f(np.vstack([lf,md[::-1]])),fill=c(199,184,168))
  h1=bez(A*.72+B*.28,(x-w*.16+lean*.2,y+h*.5),T*.9+np.array([x,y])*.1);d.line(f(h1),fill=c(226,216,203),width=max(1,int(S*.13*w)))
  # spre gingie, mai inchis
def muscatura(im):
  a=np.array(im);box=(140,185,275,245);b=np.s_[box[1]:box[3],box[0]:box[2]];u=layer(box);d=ImageDraw.Draw(u);f=lambda P:[((x-box[0])*S,(y-box[1])*S) for x,y in P]
  lip=[(152,208),(158,211),(166,211.4),(175,209.6),(185,206.4),(195,202.4),(205,199),(215,196.8),(224,196.6)]
  d.line(f([(x,y+1.0) for x,y in lip]),fill=(58,36,36,255),width=int(S*4.2),joint="curve")
  for x,y,w,h,ln in ((155.6,211,3.4,4.4,.5),(159.6,211.8,3.6,5.2,.7),(168.6,211.8,8.4,15.2,3.4),(181.6,208,4.6,4.2,1.0),(191.6,204.2,6.4,5.4,1.6),(201.4,200.6,8.6,6.6,1.9),(212.6,197.6,9.6,8.2,1.7)):tooth(u,box,x,y,w,h,ln,.90)
  sh=np.array(u).astype(np.float32);yy=np.arange(sh.shape[0])[:,None]/S+box[1];xx=np.arange(sh.shape[1])[None]/S+box[0]
  ly=np.interp(xx,[p[0] for p in lip],[p[1] for p in lip]);sh[...,:3]*=(.52+.48*np.clip((yy-ly-.5)/4.5,0,1))[...,None];u=Image.fromarray(sh.astype(np.uint8),"RGBA")   # spre gingie, in umbra buzei
  q=pm(a[b]);un_=down(u,.55);r=comp(q,un_)                      # sub buza
  t=layer(box);                                                  # maselele din fundul gurii, pe gingia intunecata
  for x,y,w,h,ln in ((223.4,199.4,8.6,6.2,.5),(232.6,202,7.4,4.6,.2),(240.6,205.4,6,3.4,-.2)):tooth(t,box,x,y,w,h,ln,.70)
  t=down(t,.6);yy,xx=np.mgrid[box[1]:box[3],box[0]:box[2]].astype(np.float32)
  lin_=np.interp(xx,[218,224,232,240,247,252],[197.6,198.6,200.4,203.2,207,211]);t*=np.clip(yy-lin_,0,1)[...,None];r=comp(t,r)
  a[b]=un(r).clip(0,255).round();return Image.fromarray(a,"RGBA")
def inchide(a,ell,src,line,w,dark=(30,27,30),lum=1.0,ridge=None):
  """acopera ochiul (elipsa) cu blana de la src (deplasare), apoi o singura linie, curbata in jos"""
  h_,w_=a.shape[:2];(cx,cy,rx,ry,an)=ell;yy,xx=np.mgrid[:h_,:w_].astype(np.float32);c,s=np.cos(np.radians(an)),np.sin(np.radians(an))
  X=((xx-cx)*c+(yy-cy)*s)/rx;Y=(-(xx-cx)*s+(yy-cy)*c)/ry;m=np.clip((1.12-np.sqrt(X*X+Y*Y))/.24,0,1)[...,None]
  x0,x1,y0,y1=int(cx-34),int(cx+34),int(cy-34),int(cy+34);B=np.s_[y0:y1,x0:x1];g=a[...,:3].astype(np.float32)
  hole=(m[B][...,0]>0).astype(np.uint8);base=cv2.inpaint(g[B].clip(0,255).astype(np.uint8),hole,5,cv2.INPAINT_TELEA).astype(np.float32);base=cv2.GaussianBlur(base,(0,0),3)
  fur=np.roll(g,(src[1],src[0]),(0,1))[B];fur=fur-cv2.GaussianBlur(fur,(0,0),4)
  n=(base*lum+fur);g[B]=g[B]*(1-m[B])+n*m[B]
  box=(x0,y0,x1,y1);l=layer(box);d=ImageDraw.Draw(l);P=bez(*line,40);f=lambda p:((p[0]-x0)*S,(p[1]-y0)*S)
  for k,p in enumerate(P):
    t=k/39;r=S*w*(.35+.65*np.sin(np.pi*min(1,t*1.05+.03))**.7)/2;X_,Y_=f(p);d.ellipse((X_-r,Y_-r,X_+r,Y_+r),fill=dark+(240,))
  # umbra moale sub pleoapa, lumina subtire deasupra
  L=down(l,.5);sh=cv2.GaussianBlur(L[...,3],(0,0),2.4)/255;up=np.roll(sh,-4,0)
  z=g[B]*(1-.45*np.clip(sh*1.6,0,1))[...,None]*(1+.16*np.clip(up*1.6,0,1)*(1-np.clip(sh*2,0,1)))[...,None]
  z=z*(1-L[...,3:]/255)+L[...,:3];g[B]=z;o=a.copy();o[...,:3]=g.clip(0,255).round();return o
def coada(a,raw,seed=5):
  h,w=a.shape[:2];ra=raw[...,3].astype(np.float32)/251;zone=poly([[(1062,60),(1320,60),(1320,430),(1034,430),(1034,300),(1040,262),(1062,200)]],(h,w),5)
  core=np.clip((ra-.50)/.40,0,1);core=core*core*(3-2*core);al=a[...,3]/255.;A2=al*(1-zone)+np.minimum(al,core)*zone
  g=a[...,:3].astype(np.float32);solid=((ra>.93)&(al>.93)).astype(np.float32)
  def inn(s):
    o=g.copy();done=np.zeros((h,w),bool)
    for q in(s,s*2.5,s*6):
      dn=cv2.GaussianBlur(solid,(0,0),q);v=cv2.GaussianBlur(g*solid[...,None],(0,0),q)/np.maximum(dn,1e-6)[...,None];k=(dn>.02)&~done;o[k]=v[k];done|=k
    return o
  t=(np.clip((.96-ra)/.25,0,1)*zone)[...,None];g=g*(1-t)+inn(5)*t
  r=np.random.default_rng(seed);cn,_=cv2.findContours((A2>.55).astype(np.uint8),cv2.RETR_EXTERNAL,cv2.CHAIN_APPROX_NONE);cn=max(cn,key=len)[:,0].astype(np.float64)
  cs=np.stack([cv2.GaussianBlur(cn[:,i:i+1],(0,0),4)[:,0] for i in(0,1)],1);tg=np.roll(cs,-3,0)-np.roll(cs,3,0)
  nr=np.stack([-tg[:,1],tg[:,0]],1);nr/=np.maximum(np.hypot(*nr.T),1e-6)[:,None]
  p=cs+nr*6;ins=A2[p[:,1].clip(0,h-1).astype(int),p[:,0].clip(0,w-1).astype(int)];nr=np.where((ins>.55)[:,None],-nr,nr) # in afara
  box=(1020,60,1330,430);l=layer(box);d=ImageDraw.Draw(l);n=0;lg=inn(1.5)
  idx=np.nonzero(zone[cs[:,1].astype(int).clip(0,h-1),cs[:,0].astype(int).clip(0,w-1)]>.6)[0]
  for k in r.permutation(np.repeat(idx,2)):
    c,N=cs[k],nr[k];x,y=c
    top=N[1]<-.2;base=np.interp(x,[1040,1140,1220,1262],[22,27,42,66]) if top else np.interp(x,[1034,1080,1180,1240,1265],[55,34,32,44,70])
    an=np.radians(base+r.normal(0,8));D=np.array([np.cos(an),np.sin(an)]);o=D@N
    if o<.05:an=np.arctan2(*(D+N*.3)[::-1]);D=np.array([np.cos(an),np.sin(an)])
    L=r.uniform(6,20)*(1.35 if r.random()<.1 else 1)*np.interp(x,[1034,1070],[.6,1])*np.interp(x,[1235,1258],[1,1.5]);s=c-D*r.uniform(9,20);e=c+D*(L-5);m=(s+e)/2+np.array([-D[1],D[0]])*r.normal(0,2.6)
    P=bez(s,m,e,18);wd=r.uniform(1.0,2.3);q=s-D*r.uniform(0,10)+r.normal(0,4,2);qx,qy=int(np.clip(q[0],0,w-1)),int(np.clip(q[1],0,h-1))
    col=(g[qy,qx] if solid[qy,qx]>.5 else lg[int(np.clip(s[1],0,h-1)),int(np.clip(s[0],0,w-1))])*r.uniform(.68,1.26);T=np.array([-D[1],D[0]])
    ww=wd*np.sin(np.pi*np.linspace(.18,1,18))**.8/2;Q=np.vstack([P+T*ww[:,None],(P-T*ww[:,None])[::-1]])
    d.polygon([((X-box[0])*S,(Y-box[1])*S) for X,Y in Q],fill=tuple(int(v) for v in col.clip(0,255))+(int(r.uniform(120,225)),));n+=1
  lay=np.zeros((h,w,4),np.float32);q=down(l,.45);y1,x1=min(box[3],h),min(box[2],w);lay[box[1]:y1,box[0]:x1]=q[:y1-box[1],:x1-box[0]]
  lay*=np.clip((zone-.25)/.5,0,1)[...,None]
  # firele stau peste margine, dar nu acopera blana pictata din interior
  far=cv2.GaussianBlur((ra>.985).astype(np.float32),(0,0),3);lay*=(1-.85*np.clip((far-.4)/.5,0,1)*(A2>.97))[...,None]
  o=un(comp(lay,pm(np.dstack([g,A2*255]))));print("fire",n);return o.clip(0,255).round().astype(np.uint8)
def curata(im):
  a=np.array(im);n,lab,st,_=cv2.connectedComponentsWithStats((a[...,3]>0).astype(np.uint8),connectivity=8);a[lab!=1+np.argmax(st[1:,4])]=0;return Image.fromarray(a,"RGBA")
def cazut(im,raw):
  a=np.array(im)
  a=inchide(a,(168.5,216.5,13.5,8.5,-38),(-26,-12),((158.5,225.5),(172.5,226),(182,206)),2.1)
  a=inchide(a,(121,265.5,8,6.2,48),(0,24),((115.5,263),(117.5,271.5),(124,274)),1.7,lum=.97)
  a=coada(a,np.array(raw))
  # umbra moale ramasa sub gat, burta si calcaie
  yy,xx=np.mgrid[:a.shape[0],:a.shape[1]].astype(np.float32);al=a[...,3]/255.;c=np.clip((al-.42)/.5,0,1);z=np.clip((yy-np.interp(xx,[190,240,560,700,1000,1030],[300,285,285,255,255,262]))/14,0,1)*(1-np.clip((xx-1026)/14,0,1))*(xx>120)
  a[...,3]=((al*(1-z)+c*z)*255).round();return Image.fromarray(a,"RGBA")
def repara(n,im,s):
  """im: imaginea din prima runda, decupata cu margine 4; s: foaia generata"""
  if n=="Muscatura":im=muscatura(im)
  if n=="Lovit":  # a doua pata, abia vazuta, deasupra cetii
    q=np.array(im).astype(np.float32);yy,xx=np.mgrid[:q.shape[0],:q.shape[1]];q[...,3]*=1-np.exp(-(((xx-634)/26.)**4+((yy-160)/17.)**4));q[q[...,3]<3]=0;im=Image.fromarray(q.round().astype(np.uint8),"RGBA")
  if n=="Cazut":im=cazut(im,s.crop((1234,1493,1234+im.width,1493+im.height)))
  return crop(curata(im),4)[0]
if __name__=="__main__":
  import os;s=sheet();os.makedirs(O+"noi",exist_ok=True)
  for n in("Muscatura","Lovit","Cazut","Ceata","Ferit"):
    i,_=crop(pose(n,s),4);j=repara(n,i,s);j.save(O+f"noi/LupCeata_{n}.png");print(n,i.size,j.size)
