"""Schițele și măștile pentru cele trei bucăți repictate ale hărții Sectorului 7 (28 decembrie 2026): din harta de zi se taie
bucata, peste ea se desenează din linii ce trebuie să apară (unde și cât de mare), iar masca spune ce are voie modelul să schimbe.
    python -I -X utf8 Surse/Sector7/actul1/schite.py      (din rădăcina proiectului; scrie în generate/)"""
from PIL import Image, ImageDraw, ImageFilter
import random
G='Surse/Sector7/actul1/generate/'
Z=Image.open('Surse/Sector7/generate/v9_zi.png').convert('RGB')
# the pieces, in pixels of the 3840x2160 map
B={'A':(1380,20,2660,740),'B':(2640,360,3840,1035),'C':(1960,636,3040,1244)}
OUT=(2720,1530)
INK=(24,22,20);LUM=(176,170,158);MED=(140,136,128);UMB=(96,94,94)
def stanca(d,x,y,w,h,s=1):
    """a crag: base centre x,y; its lit side to the left, its shadow to the right"""
    r=random.Random(int(x*7+y))
    vx=x-w*.08*s; vy=y-h
    st=[(x-w/2,y),(x-w*.34,y-h*.42),(x-w*.2,y-h*.62),(vx,vy)]; dr=[(x+w*.16,y-h*.7),(x+w*.3,y-h*.38),(x+w/2,y)]
    m=[(vx,vy),(x+w*.02,y-h*.55),(x-w*.05,y-h*.25),(x+w*.03,y)]
    d.polygon(st+m[1:]+[(x-w/2,y)],fill=LUM); d.polygon(m+dr[::-1]+[(vx,vy)],fill=UMB)
    d.line([st[1],(x-w*.2,y-h*.2),(x-w*.24,y)],fill=MED,width=4); d.line(st+dr,fill=INK,width=4,joint='curve'); d.line(m,fill=INK,width=3)
def brad(d,x,y,h):
    for i in range(4): d.polygon([(x,y-h+i*h*.2),(x-h*.1*(i+1.3),y-h*.7+i*h*.22),(x+h*.1*(i+1.3),y-h*.7+i*h*.22)],fill=(44,62,44))
    d.line((x,y,x,y-h*.1),fill=(60,44,30),width=4)
def bucata(k): return Z.crop(B[k])
# ------------------------------------------------ A: the gate, the climb, the stone
a=bucata('A'); d=ImageDraw.Draw(a); m=Image.new('L',a.size,0); q=ImageDraw.Draw(m)
IA=(148,140,70)
d.polygon([(20,340),(130,325),(250,360),(395,425),(400,470),(290,484),(180,505),(60,470),(20,440)],fill=IA)
d.polygon([(570,320),(640,320),(720,430),(700,455),(560,470),(480,470)],fill=(156,144,72))
for x,y,w,h in [(640,250,150,110),(1010,350,150,80),(930,372,150,90),(860,300,130,130),(720,235,170,140),(800,175,190,130),(660,330,130,95),(840,372,140,95),(745,345,150,120)]: stanca(d,x,y,w,h)
d.line([(768,440),(790,385),(735,350),(700,300),(745,262),(800,228),(860,214),(930,240)],fill=(206,186,146),width=6)
for x,y,h in [(612,330,70),(905,250,60),(1000,390,66),(690,372,60)]: brad(d,x,y,h)
# the marked stone and the wall with the claws
d.polygon([(776,228),(782,150),(797,132),(812,150),(818,228)],fill=(186,180,166),outline=INK,width=4)
for y in (156,174,192,210): d.polygon([(797,y-8),(804,y),(797,y+8),(790,y)],outline=INK,width=2)
d.polygon([(824,228),(830,160),(884,140),(916,190),(910,236)],fill=(150,146,138),outline=INK,width=4)
for i in range(4): d.line((838+i*15,214-i*3,862+i*14,168-i*2),fill=INK,width=4)
# the gate: ruined walls with stumps of towers, the arch over the road
d.polygon([(590,468),(592,412),(622,398),(640,416),(668,404),(672,372),(700,366),(704,410),(716,400),(716,470)],fill=(150,142,126),outline=INK,width=4)
d.polygon([(822,462),(822,392),(842,402),(858,384),(868,350),(896,344),(900,410),(930,424),(958,446),(966,470)],fill=(150,142,126),outline=INK,width=4)
d.pieslice((706,318,830,442),180,360,fill=(164,154,134),outline=INK,width=4); d.rectangle((706,378,736,466),fill=(164,154,134),outline=INK,width=3); d.rectangle((800,378,830,462),fill=(164,154,134),outline=INK,width=3)
d.pieslice((736,348,800,412),180,360,fill=(150,140,96)); d.rectangle((737,380,799,440),fill=(150,140,96))
d.polygon([(742,470),(796,470),(786,384),(764,384)],fill=(196,180,146))
for x,y in [(712,340),(730,326),(824,350),(822,372),(716,402),(690,372)]: d.ellipse((x-9,y-7,x+9,y+7),fill=(74,92,44))
q.polygon([(0,300),(120,306),(262,340),(410,408),(420,470),(296,486),(175,522),(0,478)],fill=255)
q.polygon([(548,330),(548,200),(640,120),(740,60),(850,30),(930,110),(985,200),(935,290),(1010,270),(1110,330),(1100,410),(985,480),(900,492),(800,500),(700,500),(560,486)],fill=255)
SCH={'A':(a,m)}
# ------------------------------------------------ B: the burnt garrison, the fort
b=bucata('B'); d=ImageDraw.Draw(b); m=Image.new('L',b.size,0); q=ImageDraw.Draw(m); F=lambda x,y:((x-1320)*2,(y-180)*2)
P=lambda l:[F(*p) for p in l]
d.polygon(P([(1655,205),(1700,190),(1775,190),(1790,250),(1745,300),(1690,300)]),fill=(108,104,100))
d.polygon(P([(1668,302),(1690,280),(1740,272),(1778,284),(1784,304),(1750,316),(1690,318)]),fill=(120,92,66),outline=INK)
def pari(l,h,n):
    for (x0,y0),(x1,y1) in zip(l,l[1:]):
        for i in range(n):
            t=i/n; x=x0+(x1-x0)*t; y=y0+(y1-y0)*t; hh=h*random.Random(int(x*9+y)).uniform(.35,1)
            px,py=F(x,y); d.polygon([(px-4,py),(px-3,py-2*hh),(px,py-2*hh-7),(px+3,py-2*hh),(px+4,py)],fill=(38,32,30),outline=INK)
pari([(1676,298),(1690,282),(1738,274),(1774,284),(1780,300)],15,7); 
d.rectangle([F(1722,272),F(1742,284)],fill=(60,48,40)); d.polygon(P([(1716,292),(1728,292),(1728,284),(1716,284)]),fill=(130,126,120),outline=INK,width=3)
for x in (1744,1750,1758,1764): d.line(P([(x,292),(x-1,262)]),fill=(34,28,26),width=5)
d.line(P([(1742,268),(1766,264)]),fill=(34,28,26),width=5); d.line(P([(1744,286),(1764,268)]),fill=(34,28,26),width=4)
pari([(1676,298),(1690,314),(1704,317)],14,5); pari([(1738,317),(1766,312),(1780,300)],14,5)
for x in (1708,1734): d.line(P([(x,318),(x,288)]),fill=(30,26,24),width=8)
# the fort: a low wall, two watch posts with wooden roofs, a flag
d.polygon(P([(1585,470),(1592,400),(1640,392),(1735,400),(1742,470),(1690,512),(1600,500)]),fill=(128,124,96))
zid=(166,156,138)
d.polygon(P([(1604,470),(1650,484),(1650,508),(1604,494)]),fill=zid,outline=INK,width=4); d.polygon(P([(1650,484),(1726,466),(1726,488),(1650,508)]),fill=(134,126,112),outline=INK,width=4)
d.line(P([(1604,470),(1668,456),(1726,466)]),fill=INK,width=4); d.polygon(P([(1660,470),(1690,462),(1712,468),(1684,478)]),fill=(104,76,48),outline=INK,width=3)
for x,y,h in ((1604,494,46),(1724,488,40)):
    d.rectangle([F(x-10,y-h+8),F(x+10,y)],fill=zid,outline=INK,width=4)
    d.rectangle([F(x-9,y-h-2),F(x+9,y-h+8)],fill=(70,52,36),outline=INK,width=3); d.polygon(P([(x-15,y-h-1),(x,y-h-15),(x+15,y-h-1)]),fill=(98,72,48),outline=INK,width=4)
d.pieslice([F(1620,480),F(1634,500)],180,360,fill=(60,44,30),outline=INK,width=3); d.rectangle([F(1620,490),F(1634,502)],fill=(60,44,30))
d.line(P([(1652,484),(1652,430)]),fill=(70,52,36),width=5); d.polygon(P([(1653,431),(1680,434),(1674,441),(1680,448),(1653,447)]),fill=(38,52,96),outline=INK,width=3)
d.polygon(P([(1663,434),(1668,439),(1663,444),(1658,439)]),fill=(220,170,70))
q.polygon(P([(1640,300),(1660,262),(1690,235),(1692,182),(1780,182),(1800,230),(1792,300),(1780,322),(1700,330),(1655,322)]),fill=255)
q.polygon(P([(1578,470),(1580,402),(1640,384),(1740,390),(1752,470),(1745,496),(1660,517),(1640,510),(1590,506)]),fill=255)
SCH['B']=(b,m)
# ------------------------------------------------ C: the beam, Kaia's camp, the house gone
c=bucata('C'); d=ImageDraw.Draw(c); m=Image.new('L',c.size,0); q=ImageDraw.Draw(m)
d.line((296,70,404,116),fill=(26,22,20),width=9)
for x,y,r in [(250,128,9),(318,140,8),(330,120,6),(210,132,8),(420,84,7),(465,72,8),(395,88,6)]: d.ellipse((x-r*1.4,y-r,x+r*1.4,y+r),fill=(120,118,112),outline=INK,width=2); d.arc((x-r*2.2,y-r*.4,x+r*2.2,y+r*1.7),0,180,fill=(236,240,240),width=4)
d.polygon([(462,300),(560,240),(600,290),(664,370),(660,410),(570,480),(470,420)],fill=(108,112,58))
for x,y,h in [(480,372,110),(520,350,120),(560,372,125),(604,356,105),(500,428,115),(545,430,130),(592,428,110),(632,402,90)]: brad(d,x,y,h)
d.polygon([(372,520),(392,468),(452,478),(464,534),(430,534)],fill=(82,98,120),outline=INK,width=4); d.line((372,520,392,468,452,478),fill=(196,150,70),width=4); d.polygon([(384,522),(400,482),(432,530)],fill=(40,38,40))
for x,y,w,h in [(282,508,56,40),(480,530,62,44),(300,470,50,34)]: d.ellipse((x-w/2,y-h,x+w/2,y+h*.2),fill=(128,128,118),outline=INK,width=4); d.chord((x-w/2,y-h,x+w/2,y+h*.2),190,350,fill=(92,110,52))
for x,y,h in [(250,520,120),(330,470,110),(440,462,130),(276,580,90),(500,585,100)]: brad(d,x,y,h)
q.polygon([(180,150),(200,100),(262,50),(330,30),(450,60),(520,50),(510,100),(440,165),(330,165),(240,160)],fill=255)
q.polygon([(455,330),(540,225),(600,215),(625,290),(672,372),(668,420),(560,500),(455,470)],fill=255)
q.polygon([(222,590),(215,430),(300,395),(450,395),(520,470),(530,600),(420,606),(300,604)],fill=255)
q.ellipse((340,508,396,566),fill=0)     # the fire stays where the night's light is
SCH['C']=(c,m)
if __name__=='__main__':
    for k,(s,m) in SCH.items():
        s.resize(OUT,Image.LANCZOS).save(G+f'{k}_schita.png'); m.resize(OUT,Image.LANCZOS).filter(ImageFilter.GaussianBlur(3)).point(lambda v:255 if v>127 else 0).save(G+f'{k}_masca.png')
        Z.crop(B[k]).resize(OUT,Image.LANCZOS).save(G+f'{k}_zi.png')
