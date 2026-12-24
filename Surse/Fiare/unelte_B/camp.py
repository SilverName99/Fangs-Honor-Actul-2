from PIL import Image
import re,glob
P="C:/Users/axise/Desktop/Fangs&Honor Actul 2/"
def camp(f,cx=2.9,ppu=1080/22,shift=0):
    t=open(P+f,encoding="utf8").read(); cy=float(re.search(r"^camera_y=(.*)",t,re.M)[1])
    W=Image.new("RGBA",(1920,1080),(0,0,0,255)); prim=None
    for l in re.findall(r"^layer=(.*)",t,re.M):
        q=l.split("|"); 
        if not q[1].endswith(".png"): continue
        im=Image.open(P+q[1]).convert("RGBA"); s=ppu/float(q[2]); im=im.resize((round(im.width*s),round(im.height*s)),Image.LANCZOS)
        py=round(540-(float(q[3])-cy)*ppu-im.height); L=Image.new("RGBA",(1920,1080))
        x=round(960-im.width/2+shift)
        while x>0: x-=im.width-1
        while x<1920: L.paste(im,(x,py)); x+=im.width-1
        if "PrimPlan" in q[1]: prim=L
        else: W.alpha_composite(L)
    return W,prim,lambda y: round(540-(y-cy)*ppu)
if __name__=="__main__":
    import os
    for n in ["Padure/padure","Podis/podis"]:
        W,p,_=camp(f"Surse/Fundaluri/{n}_lupta.txt"); W.alpha_composite(p) if p else 0; W.convert("RGB").resize((960,540)).save(os.path.dirname(__file__)+"/c_"+n.split("/")[1]+".jpg")
