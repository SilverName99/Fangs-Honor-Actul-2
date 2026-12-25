import sys;sys.path.insert(0,"C:/Users/axise/AppData/Local/Temp/claude/s/003104233612/scratchpad/lup_ales")
from lup3 import *
O="C:/Users/axise/AppData/Local/Temp/claude/s/003104233612/scratchpad/lup_ales/"
R="C:/Users/axise/Desktop/Fangs&Honor Actul 2/"
def idle():
  im=Image.open(F+"generate/LupCeata_Idle_gen1.png");sh=im.size[::-1]
  solid=poly([[(100,0),(365,0),(372,120),(300,300),(255,400),(200,480),(100,480)],
    [(440,730),(690,680),(700,760),(690,1330),(320,1330),(330,1200),(430,1180)],
    [(1095,640),(1180,700),(1228,760),(1210,860),(1240,960),(1262,1010),(1262,1100),(1250,1320),(1090,1320),(1090,1230),(1200,1180),(1210,980),(1110,760)],
    [(1262,690),(1370,820),(1430,900),(1500,965),(1525,1010),(1528,1090),(1570,1120),(1570,1330),(1410,1330),(1410,1230),(1480,1200),(1460,1060),(1400,930),(1250,790)]],sh,7)
  hair=poly([[(760,200),(2048,200),(2048,1300),(1570,1300),(1545,1130),(1530,960),(1420,880),(1385,700),(1500,520),(1420,400),(1230,335),(900,340),(780,300)],
    [(690,690),(800,640),(1000,540),(1105,560),(1100,900),(700,900)],
    [(1225,720),(1300,800),(1420,960),(1420,1130),(1262,1130),(1258,960),(1215,860)]],sh,16)
  hair=hair*(1-solid)
  return finish(im,solid,hair,ang=14,dr=.10,fade=[(1560,660,1900,1080,.6)],fog=.31,reach=130)
if __name__=="__main__":
  i=idle();i.save(O+"idle_full.png");print(met(i));print(met(Image.open(R+"Surse/Lup/lup_idle.png")));print(met(Image.open(R+"Surse/Fiare/poze/vechi_lup/LupCeata_Stat.png")))
  W=Image.new("RGB",(2048,2720))
  for k,c in enumerate(((24,28,24),(225,222,214))):W.paste(over(i,c),(0,1360*k))
  W.save(O+"v1.jpg",quality=92)
