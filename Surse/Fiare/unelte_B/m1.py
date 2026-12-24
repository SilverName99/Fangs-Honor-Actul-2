from PIL import Image
import numpy as np, colorsys
P="C:/Users/axise/Desktop/Fangs&Honor Actul 2/Surse/"
G=P+"Fiare/generate/"
def st(f):
    a=np.array(Image.open(f).convert("RGBA")).astype(float); al=a[...,3]; m=al>250; c=a[...,:3][m]/255
    Y=c@[.299,.587,.114]; mx=c.max(1);mn=c.min(1); s=(mx-mn)/np.maximum(mx,1e-3)
    ch=(mx-mn)
    print(f.split("/")[-1],"Y %.3f sd %.3f p2 %.3f p50 %.3f p98 %.3f  S %.3f chroma %.3f p98 %.3f"%(Y.mean(),Y.std(),*np.percentile(Y,[2,50,98]),s.mean(),ch.mean(),np.percentile(ch,98)), "semi %.3f"%(((al>0)&(al<250)).sum()/m.sum()), "bbox",Image.open(f).convert("RGBA").getchannel("A").point(lambda v:255*(v>20)).getbbox())
if __name__=="__main__":
    for f in [P+"Lup/lup_idle.png",P+"Mistret/mistret_idle.png",P+"Mistret/mistret_atac_act1.png",G+"B_salamazdra_stat_1.png",G+"B_pietros_stat_1.png"]: st(f)
    for n,bx,o in [("B_salamazdra_stat_1.png",[(40,120,740,520),(1000,440,1700,840)],"zs"),("B_pietros_stat_1.png",[(60,500,760,900),(600,100,1300,500)],"zp")]:
        im=Image.open(G+n).convert("RGBA"); W=Image.new("RGBA",im.size,(128,122,114,255)); W.alpha_composite(im)
        O=Image.new("RGB",(1400,1600))
        for i,b in enumerate(bx): O.paste(W.crop(b).convert("RGB").resize((1400,800),Image.LANCZOS),(0,800*i))
        O.save(f"C:/Users/axise/AppData/Local/Temp/claude/s/003104233612/scratchpad/fiare_B/{o}.jpg",quality=90)
