from lib2 import *
H=json.load(open(D0+"inaltimi1.json")); H.update(json.load(open(D0+"inaltimi2.json")))
def inalt(im,h):
    """empty space above, so one number serves the attack and the blow"""
    return np.pad(im,((h-im.shape[0],0),(0,0),(0,0))) if h>=im.shape[0] else im[im.shape[0]-h:]
def pune(n,im,h=None):
    Image.fromarray(im).save(OUT+n+".png"); H[n]=h if h else H[n]; print(n,im.shape[1],im.shape[0],H[n])
def g(n,sp=1500): return taie(curata(rd(O2+n+".png"),2,252,sp))
pune("Orc2_Idle",curata(rd(O2+"Orc2_Idle.png"),2,252,200),1)
s=taie(rd(OUT+"Orc2_Idle.png")); pune("Orc2_Stat",s,1)
a=g("Orc2_Atac"); print("atac2",a.shape); pune("Orc2_Atac",inalt(a,1426),1.0); l=g("Orc2_Lovit"); print("lovit2",l.shape); pune("Orc2_Lovit",inalt(l,1153),1.0)
a=r1("Orc3_Atac"); pune("Orc3_Atac",inalt(a,1413),1.0); l=r1("Orc3_Lovit"); pune("Orc3_Lovit",inalt(l,1158),1.0)
l=r1("Orc_Lovit"); print("lovit1 sus gol",np.nonzero(l[...,3].max(1)>0)[0][0]); pune("Orc_Lovit",l[l.shape[0]-1070:],1.0)
pune("Orc2_Cazut",g("Orc2_Cazut"),.72); [pune(n,r1(n),.72) for n in ("Orc_Cazut","Orc3_Cazut")]
for n in ("Orc_Racnet","Orc_Ferit","Orc2_Racnet","Orc2_Ferit","Orc3_Racnet","Orc3_Ferit","Tobosar_Ferit","Zdrobitor_Ferit","Zdrobitor_CiocanulSus","Aruncator_Zimtat","Aruncator_Ferit"):
    a=g(n); o=r1(n).shape[0]; pune(n,a,round(H[n]*a.shape[0]/o,2))
for n in ("Orc2_Fata","Orc3_Fata","Zdrobitor_CiocanulSus_camp"): Image.fromarray(rd(O2+n+".png")).save(OUT+n+".png")
json.dump(H,open(D0+"r2/inaltimi.json","w"),indent=1)
