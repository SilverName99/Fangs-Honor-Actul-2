import sys,os; sys.path.insert(0,os.path.dirname(__file__))
from fin import *
W=Image.new("RGBA",(1600,420),(60,56,52,255)); x=10
for n in ["Mistret","Lup"]:
    im=Image.open(P+f"Assets/Art/Interfata/Fete/{n}.png").resize((390,390)); print(n,np.array(im)[...,3].mean()); W.alpha_composite(im,(x,15)); x+=400
for n,b in [("Salamazdra",(-40,-40,520,520)),("Pietros",(-20,458,630,1108))]:
    im=Image.open(F+f"poze/{n}_Idle.png"); c=im.crop(b).resize((260,260),Image.LANCZOS); c.save(F+f"poze/{n}_Fata.png"); W.alpha_composite(c.resize((390,390)),(x,15)); x+=400
    im.save(F+f"poze/{n}_Stat.png")
W.convert("RGB").save("C:/Users/axise/AppData/Local/Temp/claude/s/003104233612/scratchpad/fiare_B/fete.jpg")
# edges at 400% on dark and light
O=Image.new("RGB",(1800,1500)); T=[("Salamazdra_Scuipat",(20,60,245,185)),("Salamazdra_Coada",(40,560,265,685)),("Salamazdra_Lovit",(180,0,405,125)),("Salamazdra_Ferit",(1600,0,1825,125)),("Pietros_Izbitura",(30,540,255,665)),("Pietros_Ridicat",(0,150,225,275)),("Pietros_Ferit",(230,60,455,185)),("Pietros_Idle",(1750,700,1975,825)),("Salamazdra_Idle",(80,230,305,355)),("Pietros_Cazut",(1700,760,1925,885)),("Salamazdra_Cazut",(380,0,605,125)),("Pietros_Lovit",(60,220,285,345))]
for i,(n,b) in enumerate(T):
    c=Image.open(F+f"poze/{n}.png").crop(b).resize((450,250),Image.NEAREST) 
    for j,bg in enumerate([(18,18,20),(235,230,220)]):
        G=Image.new("RGBA",(450,250),bg+(255,)); G.alpha_composite(c); O.paste(G.convert("RGB"),((i%4)*450,(i//4)*500+j*250))
O.save("C:/Users/axise/AppData/Local/Temp/claude/s/003104233612/scratchpad/fiare_B/muchii.png")
