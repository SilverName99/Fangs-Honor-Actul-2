from PIL import Image
P="C:/Users/axise/Desktop/Fangs&Honor Actul 2/"; D="C:/Users/axise/AppData/Local/Temp/claude/s/003104233612/scratchpad/orci_A/"
a=Image.open(P+"Surse/Orc/orc_idle.png").convert("RGBA"); b=Image.new("RGB",(1120,1680),(150,150,150)); b.paste(a,(48,40),a); b.save(D+"idle_in.png")
