import sys,os; sys.path.insert(0,os.path.dirname(os.path.abspath(__file__)))
from gata import *
idle={"Orc":rd(P+"Surse/Orc/orc_idle.png"),"Zdrobitor":rd(P+"Surse/Zdrobitor/zdrobitor_idle.png"),"Aruncator":rd(P+"Surse/Aruncator/aruncator_idle.png"),"Tobosar":rd(P+"Surse/Tobosar/tobosar_idle.png")}
for n,i in idle.items(): s=taie(curata(i)); scrie(n+"_Stat",s,s.shape[0])
hh={n:taie(i).shape[0]-8 for n,i in idle.items()}
# the author's attack and blow of the common orc, brought to his standing drawing, on their old canvas
for n,p in (("Orc_Atac",.7),("Orc_Lovit",.6)):
    scrie(n,ton(rd(L+n+".png"),idle["Orc"],p,.45),1300)
S1={"Orc_Ferit":("t1_0",940),"Zdrobitor_Ferit":("t1_1",985),"Aruncator_Ferit":("t1_2",940),"Tobosar_Ferit":("t1_3",940),"Zdrobitor_CiocanulSus":("t1_5",903),"Aruncator_Zimtat":("t1_6",940),"Tobosar_Bat":("t1_7",970)}
for n,(f,h) in S1.items():
    im=taie(curata(margine(pete(rd(D+f+".png"))))); scrie(n,ton(im,idle[n.split("_")[0]],.5,.3),h)
im=scal(rd(G+"A2_orc_racnet_gen.png"),1600/1880); scrie("Orc_Racnet",ton(taie(curata(margine(pete(im)))),idle["Orc"],.5,.3),1600)
for n,(f,h) in {"Orc_Cazut":("Orc normal/Orc normal rapus",1230),"Aruncator_Cazut":("Orc aruncator/orc_aruncator_cazut",985),"Zdrobitor_Cazut":("Orc zdrobitor/orc_zdrobitor_cazut",878),"Tobosar_Cazut":("Orcul la toba/orc_toba_cazut",950)}.items():
    scrie(n,ton(margine(dinact1(A+f+".png")),idle[n.split("_")[0]],.35,.2),h)
exec(open(D+"ciocan.py",encoding="utf8").read())
json.dump(H,open(D+"inaltimi1.json","w"))
