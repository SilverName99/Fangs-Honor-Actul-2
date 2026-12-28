"""Runda a doua: stâncile și brazii din bucăți ale hărții însăși (nu triunghiuri), ca modelul să le lege în stilul ei.
    python -I -X utf8 Surse/Sector7/actul1/schite2.py"""
from PIL import Image, ImageDraw, ImageFilter
G='Surse/Sector7/actul1/generate/'
Z=Image.open('Surse/Sector7/generate/v9_zi.png').convert('RGB')
B={'A':(1380,20,2660,740),'B':(2640,360,3840,1035),'C':(1960,636,3040,1244)}; OUT=(2720,1530)
def gen(k,f): 
    b=B[k]; return Image.open(G+f).convert('RGB').resize((b[2]-b[0],b[3]-b[1]),Image.LANCZOS)
def poli(size,l,bl=2):
    m=Image.new('L',size,0); ImageDraw.Draw(m).polygon(l,fill=255); return m.filter(ImageFilter.GaussianBlur(bl))
def pune(dst,src,l,la,s=1,oglinda=False,ton=(1,1,1)):
    """cut polygon l out of src and paste it with its box's top left at la, scaled, mirrored, toned"""
    xs=[p[0] for p in l]; ys=[p[1] for p in l]; bx=(min(xs),min(ys),max(xs),max(ys))
    c=src.crop(bx); m=poli(c.size,[(x-bx[0],y-bx[1]) for x,y in l])
    if oglinda: c=c.transpose(0); m=m.transpose(0)
    t=(int(c.size[0]*s),int(c.size[1]*s)); c=c.resize(t,Image.LANCZOS); m=m.resize(t,Image.LANCZOS)
    c=Image.merge('RGB',[ch.point(lambda v,k=k:min(255,int(v*k))) for ch,k in zip(c.split(),ton)])
    dst.paste(c,la,m)
def salveaza(k,s,m):
    s.resize(OUT,Image.LANCZOS).save(G+f'{k}2_schita.png'); m.resize(OUT,Image.LANCZOS).point(lambda v:255 if v>127 else 0).save(G+f'{k}2_masca.png')
if __name__=='__main__':
    a=Z.crop(B['A']); g=gen('A','A_2.png'); b=Z.crop(B['B'])
    # rocks of the map: the peaks at its eastern edge, under the pass (clean, without trees or towers)
    e=Z.crop((3240,1080,3840,1640)); f=Z.crop((2760,400,3360,800))
    varf1=[(85,148),(140,108),(190,60),(245,22),(300,75),(345,60),(365,60),(400,85),(470,130),(400,165),(340,175),(300,215),(240,185),(232,158),(205,150),(175,158),(110,170)]
    varf2=[(225,290),(290,230),(330,190),(378,165),(430,220),(500,290),(490,312),(400,340),(300,350),(250,310)]
    varf3=[(290,425),(330,400),(420,340),(505,305),(590,370),(598,470),(520,500),(450,470),(380,455)]
    varf4=[(95,185),(120,110),(150,60),(185,20),(210,60),(205,110),(180,170),(140,190)]
    # the old standing stone goes: grass over it
    pune(a,Z.crop(B['A']),[(420,330),(560,330),(560,470),(420,470)],(560,322)); pune(a,Z.crop(B['A']),[(440,340),(560,340),(560,440),(440,440)],(480,360))
    pune(a,e,varf1,(655,45),.8); pune(a,e,varf3,(835,95),.62,True); pune(a,f,varf4,(620,95),.9)
    pune(a,e,varf2,(560,190),.72); pune(a,e,varf2,(800,190),.68,True); pune(a,e,varf1,(880,262),.52,True); pune(a,e,varf3,(640,262),.5); pune(a,e,varf2,(985,285),.42); pune(a,e,varf1,(800,300),.4)
    d=ImageDraw.Draw(a)
    d.line([(768,430),(782,372),(750,340),(705,318),(712,285),(762,262),(798,240)],fill=(196,178,134),width=5)
    # the stone and the claws, then the gate, from the first round
    sm=[(778,232),(780,152),(794,134),(812,146),(820,232)]; pune(a,g,sm,(778,134))
    gh=[(832,214),(842,164),(872,146),(900,178),(908,212),(870,222)]; pune(a,g,gh,(832,146))
    poarta=[(525,470),(560,446),(590,430),(592,404),(632,404),(640,425),(700,392),(706,312),(762,308),(834,340),(836,392),(862,384),(868,352),(900,346),(902,412),(990,462),(960,476),(800,492),(700,480),(560,474)]
    pune(a,g,poarta,(525,308))
    q=Image.new('L',a.size,0); m=ImageDraw.Draw(q)
    m.polygon([(545,250),(560,180),(640,110),(700,60),(760,22),(850,22),(930,90),(1000,200),(940,290),(1030,262),(1130,330),(1110,420),(1010,440),(995,480),(900,490),(800,496),(690,490),(520,482),(468,476),(468,350),(545,310)],fill=255)
    m.polygon([(706,470),(706,318),(762,312),(832,344),(832,472),(796,474),(796,384),(770,362),(744,384),(740,474)],fill=0)
    salveaza('A',a,q)
    # the woods: firs of this very map in the place of the house, and closer around the camp
    c0=Z.crop(B['C']); c=c0.copy(); g=gen('C','C_1.png')
    pune(c,g,[(180,150),(200,100),(262,45),(330,30),(450,60),(515,55),(505,100),(440,165),(330,165),(240,160)],(180,30))
    brad1=[(168,520),(172,470),(190,400),(203,362),(216,400),(232,470),(236,522)]; brad2=[(520,152),(530,90),(543,48),(556,90),(568,152)]
    brad3=[(470,150),(480,100),(492,68),(504,100),(514,150)]; palc=[(860,200),(866,110),(884,50),(912,46),(935,110),(950,60),(972,110),(1000,64),(1016,170),(960,205)]
    fund=[(560,330),(575,300),(566,250),(585,232),(608,262),(616,300)]
    pune(c,c0,[(640,300),(650,200),(700,185),(722,210),(735,290),(700,330)],(552,300),.9)
    pune(c,c0,palc,(446,232),.95); pune(c,c0,palc,(520,262),.85,True); pune(c,c0,palc,(470,330),.9,True); pune(c,c0,brad1,(565,335),.9); pune(c,c0,brad1,(612,330),.7,True)
    pune(c,c0,[(425,480),(430,420),(470,398),(502,430),(490,480),(462,516)],(520,350),.75); pune(c,c0,brad1,(478,352),1,True)
    pune(c,g,[(262,590),(300,500),(280,450),(320,440),(360,470),(400,462),(455,470),(470,480),(500,490),(496,528),(460,560),(420,580),(330,585)],(262,440))
    pune(c,c0,brad1,(212,392),1); pune(c,c0,brad2,(255,405),1.2); pune(c,c0,brad1,(490,440),.9); pune(c,c0,brad2,(330,385),1); pune(c,c0,brad1,(262,500),.6)
    q=Image.new('L',c.size,0); m=ImageDraw.Draw(q)
    m.polygon([(440,330),(470,230),(560,215),(600,205),(626,280),(676,372),(672,420),(570,505),(560,600),(420,606),(215,600),(205,420),(300,380),(430,385)],fill=255); m.ellipse((334,500,402,570),fill=0)
    salveaza('C',c,q)
