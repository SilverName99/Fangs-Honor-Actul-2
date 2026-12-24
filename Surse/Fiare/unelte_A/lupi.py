import sys;sys.path.insert(0,"C:/Users/axise/AppData/Local/Temp/claude/s/003104233612/scratchpad/fiare_A")
from fin import *
def ochi(im,box=None):
  """irises: nearly white, as described; only the yellow-green pixels"""
  a=np.array(im);h=cv2.cvtColor(a[...,:3],cv2.COLOR_RGB2HSV)
  m=((h[...,0]>22)&(h[...,0]<60)&(h[...,1]>32)&(h[...,2]>105)&(a[...,3]>240)).astype(np.uint8)
  n,l,st,ce=cv2.connectedComponentsWithStats(cv2.morphologyEx(m,cv2.MORPH_CLOSE,np.ones((5,5))),connectivity=8)
  k=[i for i in range(1,n) if 60<st[i,4]<2500 and m[l==i].mean()>.4]
  k=sorted(k,key=lambda i:-(h[...,1].astype(float)*m)[l==i].sum())[:2]
  print("   eyes",[tuple(int(v) for v in st[i]) for i in k])
  mk=np.isin(l,k).astype(np.float32);mk=cv2.GaussianBlur(cv2.dilate(mk,np.ones((3,3))),(0,0),1.2)[...,None]
  g=a[...,:3].astype(np.float32);L=(g@np.float32([.299,.587,.114]))[...,None];new=(L+(g-L)*.3)*1.1+4*(L>90)
  a[...,:3]=(g*(1-mk)+new*mk).clip(0,255).astype(np.uint8);return Image.fromarray(a,"RGBA")
def lin(im):
  """fine weave of the mist smoothed; hairs (full alpha) untouched"""
  a=np.array(im).astype(np.float32);al=a[...,3]/255
  b=cv2.GaussianBlur((al<.88).astype(np.float32),(0,0),6)*np.clip((.9-al)/.25,0,1)
  w=al[...,None]+1e-3
  sm=cv2.GaussianBlur(a[...,:3]*w,(0,0),2.6)/cv2.GaussianBlur(w,(0,0),2.6)[...,None]
  a[...,:3]=a[...,:3]*(1-b[...,None])+sm*b[...,None];a[...,3]=a[...,3]*(1-b)+cv2.GaussianBlur(a[...,3],(0,0),2.2)*b
  return Image.fromarray(a.clip(0,255).round().astype(np.uint8),"RGBA")
if __name__=="__main__":
  im=Image.open(F+"generate/LupCeata_poze_gen.png").convert("RGBA")
  for n,box,s in (("Muscatura",(0,0,1308,1080),1),("Ceata",(1308,0,2560,1080),1),("Lovit",(2560,0,3840,1080),1),("Ferit",(0,1080,1290,2160),1),("Cazut",(1280,1080,2560,2160),0)):
    i=im.crop(box)
    if s: i=lin(i)
    i=fin(i,soft=bool(s),lo=None if s else 60)
    # tone: to the standing drawing
    if n!="Cazut": i=ochi(i)
    a=np.array(i).astype(np.float32);o=a[...,3]>240;L=(a[...,:3]@np.float32([.299,.587,.114]))
    k={"Muscatura":1.05}.get(n,1.0);a[...,:3]*=k
    i=Image.fromarray(a.clip(0,255).astype(np.uint8),"RGBA")
    i.save(F+f"poze/LupCeata_{n}.png");print(n,i.size)
  i=fin(lin(ceata(Image.open(F+"generate/LupCeata_Idle_gen2.png"))),soft=True);i=ochi(i);i.save(F+"poze/LupCeata_Idle.png");print(i.size)
  prima("LupCeata","Lupul de ceață",4.2)
