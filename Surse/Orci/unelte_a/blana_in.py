from PIL import Image
P="C:/Users/axise/Desktop/Fangs&Honor Actul 2/"; D="C:/Users/axise/AppData/Local/Temp/claude/s/003104233612/scratchpad/orci_A/"
g=Image.open(P+"Surse/Orci/generate/A5_orc2_poze_gen.png").convert("RGBA"); CW,CH=906,765; k=5440/2576
C=[(340,200),(1245,265),(2010,215),(440,985),(1320,940),(2190,1130)]
s=Image.new("RGB",(2720,1530),(150,150,150)); B=[]
for i,(x,y) in enumerate(C):
    x0,y0=max(0,int(x*k-CW/2)),max(0,int(y*k-CH/2)); B.append((x0,y0)); c=g.crop((x0,y0,x0+CW,y0+CH)); f=Image.new("RGB",(CW,CH),(150,150,150)); f.paste(c,(0,0),c)
    s.paste(f,((i%3)*907,(i//3)*765))
for x in (906,1813): s.paste((255,255,255),(x-2,0,x+3,1530))
s.paste((255,255,255),(0,763,2720,768)); s.save(D+"blana_in.png"); print(B)
