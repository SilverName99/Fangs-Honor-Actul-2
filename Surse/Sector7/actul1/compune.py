"""Harta Sectorului 7, cu locurile ca în Actul 1 (28 decembrie 2026): din bucățile repictate se ia doar ce s-a schimbat cu
adevărat, cu margini moi, peste harta de zi; restul rămâne pixel cu pixel.
    python -I -X utf8 Surse/Sector7/actul1/compune.py       (scrie sector_zi.png și masca.png, aici)"""
import cv2, numpy as np
from PIL import Image, ImageDraw
AICI='Surse/Sector7/actul1/'; G=AICI+'generate/'
Z=np.asarray(Image.open('Surse/Sector7/generate/v9_zi.png').convert('RGB')).copy()
B={'A':(1380,20,2660,740),'B':(2640,360,3840,1035),'C':(1960,636,3040,1244)}
gauss=lambda x,s: cv2.GaussianBlur(x.astype(np.float32),(0,0),s)
disc=lambda r: cv2.getStructuringElement(cv2.MORPH_ELLIPSE,(2*r+1,2*r+1))
# what is taken from each picture: the piece, its file, the ground it may change (pixels of the piece at the map's size)
CASA=[(0,300),(120,306),(262,340),(410,408),(424,470),(296,488),(175,524),(0,480)]
URCUS=[(545,250),(552,180),(640,110),(700,60),(760,22),(850,22),(930,84),(1010,170),(1010,240),(1050,290),(1130,330),(1115,420),(1020,445),(1000,484),(900,494),(800,500),(690,494),(520,486),(464,480),(464,350),(530,300)]
# round three: the stone and the claws brought down beside the gate, rocks and the footpath where they were (the author's correction)
SUS=[(728,246),(752,190),(758,126),(790,100),(840,116),(870,90),(938,90),(992,148),(992,194),(946,221),(930,252),(862,268),(786,268)]
JOS=[(496,402),(504,328),(526,282),(610,280),(664,276),(696,296),(706,346),(698,400),(642,410),(592,420),(558,430)]
FF=lambda l:[((x-1320)*2,(y-180)*2) for x,y in l]
GARNIZOANA=FF([(1662,300),(1668,268),(1690,250),(1694,196),(1712,182),(1784,182),(1802,232),(1796,300),(1784,326),(1700,332),(1655,322)])
FORT=FF([(1578,470),(1580,402),(1636,384),(1746,390),(1756,470),(1748,500),(1660,517),(1640,511),(1588,508)])
POD=[(176,152),(196,98),(262,46),(330,26),(450,56),(522,46),(514,100),(442,168),(330,168),(238,164)]
TABARA=[(432,330),(462,230),(556,210),(600,200),(632,280),(682,372),(678,424),(580,510),(570,600),(420,607),(212,602),(200,420),(296,376),(424,384)]
LUCRURI=[('A','A_2.png',CASA),('A','A2_1.png',URCUS),('A','A3_1.png',SUS),('A','A3_1.png',JOS),('B','B_1.png',GARNIZOANA),('B','B_1.png',FORT),('C','C_1.png',POD),('C','C2_1.png',TABARA)]
def bucata(k,f):
    x0,y0,x1,y1=B[k]; return np.asarray(Image.open(G+f).convert('RGB').resize((x1-x0,y1-y0),Image.LANCZOS))
def masca(v,n,l,prag=9,mare=60,lat=5):
    h,w=v.shape[:2]; p=Image.new('L',(w,h),0); ImageDraw.Draw(p).polygon(l,fill=1); p=np.asarray(p).astype(np.uint8)
    inn=cv2.distanceTransform(p,cv2.DIST_L2,5)
    d=np.abs(gauss(n,1.2)-gauss(v,1.2)).max(2); m=((d>prag)&(p>0)).astype(np.uint8)
    c,et,st,_=cv2.connectedComponentsWithStats(cv2.morphologyEx(m,cv2.MORPH_OPEN,disc(1)))
    m=np.isin(et,[i for i in range(1,c) if st[i,4]>=mare]).astype(np.uint8)
    m=cv2.dilate(cv2.morphologyEx(m,cv2.MORPH_CLOSE,disc(9)),disc(lat))
    return np.clip(gauss(m,2.5),0,1)*np.clip(inn/9,0,1)
if __name__=='__main__':
    M=np.zeros(Z.shape[:2],np.float32)
    for k,f,l in LUCRURI:
        x0,y0,x1,y1=B[k]; n=bucata(k,f); v=Z[y0:y1,x0:x1].copy(); m=masca(v,n,l)
        Z[y0:y1,x0:x1]=np.rint(v*(1-m[...,None])+n*m[...,None]).astype(np.uint8); M[y0:y1,x0:x1]=np.maximum(M[y0:y1,x0:x1],m)
        print(k,f,int((m>.02).sum()),'pixeli')
    for x0,y0,x1,y1 in ((2578,1070,2596,1114),(2474,984,2500,1000)):      # cusaturi: two scars left of the woods' collage
        q=np.zeros(Z.shape[:2],np.uint8)[y0-30:y1+30,x0-30:x1+30]; q[30:-30,30:-30]=255; c=Z[y0-30:y1+30,x0-30:x1+30]
        s=cv2.inpaint(c.copy(),q,5,cv2.INPAINT_TELEA); a=gauss(q/255.,3)[...,None]; Z[y0-30:y1+30,x0-30:x1+30]=np.rint(c*(1-a)+s*a).astype(np.uint8)
    tufa=Z[888:940,2196:2256].copy(); e=np.zeros(tufa.shape[:2],np.float32); cv2.ellipse(e,(31,27),(22,17),0,0,360,1,-1); e=gauss(e,3)[...,None]
    c=Z[1066:1118,2556:2616]; Z[1066:1118,2556:2616]=np.rint(c*(1-e)+tufa*e).astype(np.uint8)      # a bush of the map over the last cut edge
    M[1066:1118,2556:2616]=np.maximum(M[1066:1118,2556:2616],e[...,0])
    Image.fromarray(Z).save(AICI+'sector_zi.png'); Image.fromarray(np.rint(M*255).astype(np.uint8)).save(AICI+'masca.png')
