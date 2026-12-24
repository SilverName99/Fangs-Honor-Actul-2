import json
from plansa import *
H=json.load(open("r2/inaltimi.json"))
plansa([("Orcul",[("Orc_Stat","stă"),("Orc_Atac","Toporul"),("Orc_Racnet","Răcnetul"),("Orc_Lovit","lovit"),("Orc_Ferit","se ferește"),("Orc_Cazut","căzut")]),
("Zdrobitorul",[("Zdrobitor_Stat","stă"),("../../../Assets/Art/Lovituri/Zdrobitor_Atac","Ciocanul"),("Zdrobitor_CiocanulSus","Zdrobirea: ciocanul sus"),("../../../Assets/Art/Lovituri/Zdrobitor_Lovit","lovit"),("Zdrobitor_Ferit","se ferește"),("Zdrobitor_Cazut","căzut")]),
("Aruncătorul",[("Aruncator_Stat","stă"),("../../../Assets/Art/Lovituri/Aruncator_Atac","Toporul aruncat"),("Aruncator_Zimtat","Toporul zimțat"),("../../../Assets/Art/Lovituri/Aruncator_Lovit","lovit"),("Aruncator_Ferit","se ferește"),("Aruncator_Cazut","căzut")]),
("Toboșarul",[("Tobosar_Stat","stă"),("../../../Assets/Art/Lovituri/Tobosar_Atac","Toba"),("Tobosar_Bat","Bățul de tobă"),("../../../Assets/Art/Lovituri/Tobosar_Lovit","lovit"),("Tobosar_Ferit","se ferește"),("Tobosar_Cazut","căzut")])],
{**H,**{"../../../Assets/Art/Lovituri/"+k:v for k,v in {"Zdrobitor_Atac":1,"Zdrobitor_Lovit":1,"Aruncator_Atac":1.01,"Aruncator_Lovit":1.01,"Tobosar_Atac":1,"Tobosar_Lovit":1}.items()}},P+"Surse/Orci/planse/a_orcii_de_acum.png")
