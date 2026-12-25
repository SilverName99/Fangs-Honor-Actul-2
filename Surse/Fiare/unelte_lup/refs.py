from PIL import Image
F="C:/Users/axise/Desktop/Fangs&Honor Actul 2/Surse/Fiare/";O="C:/Users/axise/AppData/Local/Temp/claude/s/003104233612/scratchpad/lup_ales/"
i=Image.open(O+"idle_full.png");w=Image.new("RGBA",i.size,(150,147,141,255));r=Image.alpha_composite(w,i).convert("RGB");r.save(O+"ref_lup.png")
r.crop((80,0,720,640)).resize((1536,1536),3).save(O+"ref_cap.png")
