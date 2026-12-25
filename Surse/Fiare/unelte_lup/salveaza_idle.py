import sys;sys.path[:0]=["C:/Users/axise/AppData/Local/Temp/claude/s/003104233612/scratchpad/lup_ales","C:/Users/axise/AppData/Local/Temp/claude/s/003104233612/scratchpad/fiare_A"]
from idle import *
import fin
i=idle();i.save(O+"idle_full.png")
a,o=crop(i,12);a.save(F+"poze/LupCeata_Idle.png");b,_=crop(i,4);b.save(F+"poze/LupCeata_Stat.png");print(a.size,b.size,o)
A=np.array(b)[...,3];ys=np.nonzero((A>128).any(1))[0];print("solid rows",ys.min(),ys.max())
PPU=257;fin.prima("LupCeata","Lupul de ceață",a.height/PPU)
