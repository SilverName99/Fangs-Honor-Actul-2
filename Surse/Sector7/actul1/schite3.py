"""Runda a treia, după îndreptarea autorului (28 decembrie 2026): întâi Poarta de piatră, puțin mai sus piatra cu semne, apoi
urcușul, apoi crăpătura. Piatra și ghearele pictate se mută jos, la piciorul stâncilor; în locul lor, sus, rămân stânci.
    python -I -X utf8 Surse/Sector7/actul1/schite3.py"""
from PIL import Image, ImageDraw
from schite2 import G, OUT, pune, salveaza
g=Image.open('Surse/Sector7/actul1/sector_zi.png').convert('RGB').crop((1380,20,2660,740))      # (what compune.py made of rounds one and two)
a=g.copy(); d=ImageDraw.Draw(a)
# up there: rocks of the same massif where the stone and the clawed rock were, and the faint trail going on to the saddle
pune(a,g,[(645,150),(665,108),(692,100),(722,130),(724,190),(700,206),(655,196)],(772,122),1.05)
pune(a,g,[(835,72),(872,78),(925,115),(960,165),(930,175),(880,150),(845,130)],(826,138),1.0)
pune(a,g,[(700,290),(760,288),(812,300),(822,318),(700,318)],(800,206),1.0)
pune(a,g,[(820,250),(870,246),(898,262),(890,300),(840,296)],(832,176),1.05)
d.line([(745,228),(778,222),(812,206),(838,176),(866,150),(904,124),(938,128),(972,160)],fill=(200,182,138),width=6)
# down here: the clawed rock and the stone beside the trail, just above the gate's left wall
pune(a,g,[(826,238),(832,176),(850,152),(885,143),(906,160),(918,206),(918,240)],(528,304)); pune(a,g,[(776,236),(778,205),(780,150),(795,134),(812,146),(820,190),(822,236)],(622,304))
q=Image.new('L',a.size,0); m=ImageDraw.Draw(q)
m.polygon([(735,240),(760,190),(764,130),(790,108),(840,124),(870,96),(935,96),(985,150),(985,190),(940,215),(925,246),(860,262),(790,262)],fill=255)
m.polygon([(505,400),(512,330),(530,290),(610,288),(660,284),(690,300),(700,345),(692,396),(640,404),(590,414),(560,424)],fill=255)
salveaza('A3_',a,q)
