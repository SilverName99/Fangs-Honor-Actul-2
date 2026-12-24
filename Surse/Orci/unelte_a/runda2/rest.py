from lib2 import *; from zone import Z; from t_pete import pete3; from t_axe import A as AX; from orc2 import orange
def strat(dst,src,polig,M,masca=None,f=.8,umbra=None,ton_=None):
    """a piece of src (inside polig) through M over dst; masca: where it may show; ton_: Lab gain toward (mean) of a zone"""
    h,w=dst.shape[:2]; p=pre(src)*poly(src.shape,polig,f)[...,None]; q=warp(p,M,(w,h))
    if masca is not None: q=q*masca[...,None]
    if umbra is not None: q[...,:3]*=umbra[...,None]
    return q
def aff(a,b): return cv2.getAffineTransform(np.float32(a),np.float32(b))
def tob():
    im=r1("Tobosar_Ferit")
    m=poly(im.shape,[(704,352),(703,358),(701,366),(694,379),(684,392),(678,400),(678,414),(673,424),(675,436),(681,445),(688,456),(686,465),(690,480),(694,496),(695,515),(697,560),(690,600),(978,600),(978,425),(812,412),(806,404),(790,398),(765,396),(745,388),(724,372),(710,360)],.6)
    return pete3(sterge(im,m),Z["Tobosar_Ferit"])[0]
def orc13():
    a=r1("Orc_Racnet"); m=orange(a,(500,265,570,330)); a=umple(a,m,5); a=pete3(a,Z["Orc_Racnet"])[0]; sv("Orc_Racnet",a)
    sv("Orc_Ferit",pete3(topor(r1("Orc_Ferit"),r1("Orc_Racnet"),**AX["Orc"]),Z["Orc_Ferit"])[0])
    a=r1("Orc3_Racnet"); m=orange(a,(445,270,520,325)); sv("Orc3_Racnet",umple(a,m,5)); sv("Orc3_Ferit",topor(r1("Orc3_Ferit"),r1("Orc3_Racnet"),**AX["Orc3"]))
def fata(n,x0,y0,l,pol):
    a=rd(O2+n+"_Idle.png") if n=="Orc2" else r1(n+"_Idle"); a=sterge(a,poly(a.shape,pol,.5))[y0:y0+l,x0:x0+l]; a=curata(a,2,252,3000); u=Image.fromarray(a).resize((330,330),Image.LANCZOS); u.save(O2+n+"_Fata.png")
if __name__=="__main__":
    sv("Zdrobitor_Ferit",pete3(r1("Zdrobitor_Ferit"),Z["Zdrobitor_Ferit"])[0]); sv("Tobosar_Ferit",tob()); orc13()
    fata("Orc2",250,54,311,[(700,60),(536,60),(536,143),(532,157),(528.5,163),(528.5,169),(533,178),(560,194),(600,216),(700,300)])
    fata("Orc3",250,42,322,[(700,60),(540,60),(539,160),(536,166),(537,172),(545,183),(572,199),(600,218),(700,300)])
