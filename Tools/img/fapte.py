"""
Vale at what he does, painted over the whole screen (Assets/Scripts/Sat/ImagineaFaptei.cs): Act 1's own pictures, which the
author asked for in Act 2 as well (27 December 2026), from his folder to Assets/Resources/Fapte, all 1920 x 1080. Then
Tools/unity/CalendarBuilder.cs sets how Unity reads them.
    python -X utf8 Tools/img/fapte.py ["<the folder Actul 1/Evenimente/Recurente>"]
"""
import os, sys
from PIL import Image

R = os.path.dirname(os.path.dirname(os.path.dirname(os.path.abspath(__file__))))
S = sys.argv[1] if len(sys.argv) > 1 else os.path.dirname(R) + "/Fangs&Honor Visual Novel/Actul 1/Evenimente/Recurente"
D = R + "/Assets/Resources/Fapte/"
# (in Act 2 the roof of his room is mended)
CE = {"somn_casa_noapte": "somn_casa_reparata", "somn_casa_zi": "somn_casa_zi_reparata", "somn_taverna_noapte": "somn_taverna", "somn_taverna_zi": "somn_taverna_zi",
      "apa": "munca_apa", "paine": "munca_paine", "camp": "munca_arat", "vaci": "munca_vaci", "moara": "munca_moara"}
os.makedirs(D, exist_ok=True)
for nume, sursa in CE.items():
    im = Image.open(f"{S}/{sursa}.png").convert("RGB")
    if im.size != (1920, 1080):
        im = im.resize((1920, 1080), Image.LANCZOS)
    im.save(D + nume + ".jpg", quality=95, subsampling=0)
print(f"{len(CE)} pictures in {D}")
