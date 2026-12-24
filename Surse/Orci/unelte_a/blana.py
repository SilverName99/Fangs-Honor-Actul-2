# puts the repaired pelts (A7) back in the pose sheet of Orc2 (A5), with their own alpha keyed from the flat grey
from gata import *
CW,CH=906,765; B=[(265,39),(2176,177),(3791,71),(476,1697),(2334,1602),(4171,2003)]
box=[(235,190,530,700),(255,190,560,560),(270,235,530,560),(255,250,480,480),(230,220,520,470),(350,170,650,560)]   # the pelt in each cell (x0,y0,x1,y1)
a5=rd(G+"A5_orc2_poze_gen.png"); a7=rd(G+"A7_orc2_blana_gen.png")[...,:3].astype(np.float32); inn=np.array(Image.open(D+"blana_in.png").convert("RGB")).astype(np.float32)
out=a5.copy()
def cheie(c):
    g=np.median(np.concatenate([c[5:60,20:200].reshape(-1,3)]),0); d=np.abs(cv2.GaussianBlur(c,(0,0),.7)-g).max(-1)
    low=(d<13).astype(np.uint8); n,lab,st,_=cv2.connectedComponentsWithStats(low,connectivity=4); t=lab[30,30]
    bg=(lab==t)|((low>0)&(st[lab,4]>400)); near=cv2.dilate(bg.astype(np.uint8),np.ones((5,5),np.uint8))>0
    al=np.where(bg,0,np.where(near,np.clip((d-9)/28,0,1),1)).astype(np.float32); al=cv2.GaussianBlur(al,(0,0),.6)
    col=np.where(al[...,None]>.05,(c-(1-al[...,None])*g)/np.maximum(al[...,None],.05),c); return np.clip(col,0,255),al
for i,(x0,y0) in enumerate(B):
    cx,cy=(i%3)*907,(i//3)*765; ch=min(CH,1530-cy); n=a7[cy:cy+ch,cx:cx+CW]; o=inn[cy:cy+ch,cx:cx+CW]; ch,cw=n.shape[:2]
    df=np.abs(cv2.GaussianBlur(n,(0,0),2)-cv2.GaussianBlur(o,(0,0),2)).max(-1); X0,Y0,X1,Y1=box[i]
    m=np.zeros((ch,cw),np.float32); m[Y0:Y1,X0:X1]=(df[Y0:Y1,X0:X1]>14)
    m=cv2.morphologyEx(m,cv2.MORPH_OPEN,np.ones((5,5))); m=cv2.morphologyEx(m,cv2.MORPH_CLOSE,cv2.getStructuringElement(cv2.MORPH_ELLIPSE,(41,41)))
    nn,lab,st,_=cv2.connectedComponentsWithStats((m>0).astype(np.uint8)); k=1+int(np.argmax(st[1:,4])); m=(lab==k).astype(np.float32); m=cv2.dilate(m,np.ones((9,9))); m=cv2.GaussianBlur(m,(0,0),3)[...,None]
    col,al=cheie(n); old=a5[y0:y0+ch,x0:x0+cw].astype(np.float32); oa=old[...,3:4]/255
    na=oa*(1-m)+al[...,None]*m; nc=(old[...,:3]*oa*(1-m)+col*al[...,None]*m)/np.maximum(na,1e-3)
    out[y0:y0+ch,x0:x0+cw]=np.concatenate([np.clip(nc,0,255),na*255],-1).astype(np.uint8); print(i,st[k])
    Image.fromarray((m[...,0]*255).astype(np.uint8)).save(D+f"bm{i}.png")
Image.fromarray(out).save(D+"A5_reparat.png")
for bgc,nm in ((225,"rl"),(35,"rd")):
    s=Image.new("RGB",(2720,1530),(bgc,)*3)
    for i,(x0,y0) in enumerate(B): c=Image.fromarray(out[y0:y0+CH,x0:x0+CW]); s.paste(c,((i%3)*907,(i//3)*765),c)
    s.save(D+nm+".jpg",quality=92)
