import sys;sys.path.insert(0,"C:/Users/axise/AppData/Local/Temp/claude/s/003104233612/scratchpad/fiare_A2")
from PIL import Image,ImageDraw
import glob,os
S="C:/Users/axise/AppData/Local/Temp/claude/s/003104233612/scratchpad/fiare_A2/"
def grid(im,out,c=(22,26,22),st=100,box=None,z=1):
  im=im.convert("RGBA");W=Image.new("RGBA",im.size,c+(255,));W=Image.alpha_composite(W,im).convert("RGB")
  box=box or (0,0)+im.size;W=W.crop(box).resize((int((box[2]-box[0])*z),int((box[3]-box[1])*z)),3);d=ImageDraw.Draw(W)
  for x in range((box[0]//st)*st,box[2],st):
    X=(x-box[0])*z;d.line([X,0,X,W.height],fill=(150,60,60));d.text((X+2,2),str(x),fill=(255,220,0))
  for y in range((box[1]//st)*st,box[3],st):
    Y=(y-box[1])*z;d.line([0,Y,W.width,Y],fill=(60,60,150));d.text((2,Y+2),str(y),fill=(255,220,0))
  W.save(S+out,quality=92)
if __name__=="__main__":
  for n in "Stat Muscatura Ceata Lovit Ferit Cazut".split():
    i=Image.open(S+f"r1/LupCeata_{n}.png");print(n,i.size);grid(i,f"g_{n}.jpg")
  print(Image.open(S+"r1/LupCeata_Idle.png").size)
