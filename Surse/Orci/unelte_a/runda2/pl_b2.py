import json
from plansa import *
H=json.load(open("r2/inaltimi.json"))
et=[("Stat","stă"),("Atac","Toporul"),("Racnet","Răcnetul"),("Lovit","lovit"),("Ferit","se ferește"),("Cazut","căzut")]
plansa([(t,[(f"{n}_{a}",b) for a,b in et]) for n,t in (("Orc","Orcul de acum"),("Orc2","Orcul cu blană de lup"),("Orc3","Orcul cu craniul pictat"))],H,P+"Surse/Orci/planse/a_trei_orci.png",hh=640)
