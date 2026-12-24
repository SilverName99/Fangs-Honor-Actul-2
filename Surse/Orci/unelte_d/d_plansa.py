# Planșa c_stegarul.png: pozele Stegarului, el între ceilalți la mărimea din joc, marfa la mărimea unui loc din inventar.
from PIL import Image,ImageDraw,ImageFont
R="C:/Users/axise/Desktop/Fangs&Honor Actul 2/"; P=R+"Surse/Orci/poze/"
F=lambda f,h:ImageFont.truetype(R+"Assets/Fonts/"+f,h)
T=F("Cinzel/Cinzel.ttf",34); N=F("Alegreya/Alegreya.ttf",26); W=2500; G=(112,108,104,255)
def ia(f):
    i=Image.open(f).convert("RGBA"); return i.crop(i.getchannel("A").point(lambda v:255*(v>20)).getbbox())
def mar(i,h): return i.convert("RGBa").resize((round(i.width*h/i.height),round(h)),Image.LANCZOS).convert("RGBA")
def rand(its,H,titlu,sub=True):
    s=Image.new("RGBA",(W,H),G); d=ImageDraw.Draw(s); d.text((30,14),titlu,font=T,fill=(240,226,196)); gol=(W-sum(i.width for i,_ in its))/(len(its)+1); x=gol; jos=H-60
    for i,n in its:
        s.alpha_composite(i,(int(x),jos-i.height)); d.text((x+i.width/2,jos+12),n,font=N,fill=(240,230,210),anchor="mt"); x+=i.width+gol
    return s
B=495
r1=rand([(mar(ia(P+f"Stegar_{p}.png"),B*h),n) for p,h,n in (("Idle",1,"în picioare"),("Atac",.745,"Toporul stegarului"),("SteagulSus",1.215,"Steagul sus"),("Lovit",.763,"lovit"),("Ferit",.686,"ferit"),("Cazut",.553,"căzut"))],790,"Stegarul")
U=56
r2=rand([(mar(i,i.height*U/k),n) for f,k,n in (("Orc_Stat",188,"Orcul"),("Orc2_Stat",188,"Orcul, cu blană de lup"),("Stegar_Stat",190,"Stegarul"),("Scutas_Stat",206,"Scutașul"),("Zdrobitor_Stat",178,"Zdrobitorul")) for i in [ia(P+f+".png")]],790,"Lângă ceilalți, la mărimea din joc")
it=[("Surse/Fiare/marfa/BlanaCeata","blană de lup de ceață"),("Assets/Resources/Merinde/BlanaLup","blană de lup (în joc)"),("Surse/Fiare/marfa/Placa","placă de pietros"),("Assets/Resources/Echipament/Scut","scut (în joc)"),("Surse/Fiare/marfa/Venin","glandă cu venin"),("Assets/Resources/Echipament/Plosca","ploscă (în joc)"),("Surse/Fiare/marfa/Scoarta","scoarță de scorburar"),("Assets/Resources/Echipament/Lemne","lemne (în joc)")]
r3=Image.new("RGBA",(W,470),G); d=ImageDraw.Draw(r3); d.text((30,14),"Marfa fiarelor: sus de două ori mai mare, jos cât un loc din inventar",font=T,fill=(240,226,196))
for k,(f,n) in enumerate(it):
    c=int(W/16*(2*k+1))
    for L,y in ((184,80),(92,316)):
        d.rounded_rectangle((c-L/2,y,c+L/2,y+L),6,fill=(38,31,26,255),outline=(120,92,56,255),width=2); i=ia(R+f+".png"); q=L*.86/max(i.size); i=mar(i,i.height*q); r3.alpha_composite(i,(int(c-i.width/2),int(y+L/2-i.height/2)))
    d.text((c,428),n,font=N,fill=(240,230,210),anchor="mt")
s=Image.new("RGBA",(W,r1.height+r2.height+r3.height+12),(30,25,22,255)); y=0
for r in (r1,r2,r3): s.paste(r,(0,y)); y+=r.height+6
s.convert("RGB").save(R+"Surse/Orci/planse/c_stegarul.png"); print(s.size)
