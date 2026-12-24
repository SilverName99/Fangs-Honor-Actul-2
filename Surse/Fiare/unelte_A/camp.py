import sys;sys.path.insert(0,"C:/Users/axise/AppData/Local/Temp/claude/s/003104233612/scratchpad/fiare_A")
from fin import *
P=1080/22; CY=2.37; CX=2.9
def L(W,name,ppu,y,off,op=1):
  i=Image.open(R+f"Surse/Fundaluri/Padure/{name}.png").convert("RGBA");k=P/ppu;i=i.resize((round(i.width*k),round(i.height*k)),3)
  yy=round(540-(y-CY)*P-i.height)
  x=-off%i.width-i.width
  while x<1920: W.paste(i,(x,yy),i);x+=i.width
def scene(fog,off=0):
  W=Image.new("RGB",(1920,1080),(90,90,90))
  hz=[.3,.62,.45,.16] if fog else [0]*4
  for (n,ppu,y),h in zip([("padure_1_cer",49,-5.4),("padure_2_departe",73,3.8),("padure_3_mijloc",68,2.0),("padure_4_drum",60,-4.47)],hz):
    L(W,n,ppu,y,off)
    if h: W=Image.blend(W,Image.new("RGB",W.size,(176,180,184)),h)
  if fog:
    # a drifting bank behind the beasts, thicker low
    rng=np.random.default_rng(4);n=cv2.resize(rng.random((9,16)).astype(np.float32),(1920,1080),interpolation=2)
    yy=np.linspace(0,1,1080)[:,None];m=np.clip(n*.55,0,.5)*np.exp(-((yy-.62)/.2)**2)*np.clip(np.linspace(-.3,1.2,1920),.25,1)[None]
    a=np.array(W).astype(np.float32);a=a*(1-m[...,None])+np.float32([184,188,191])*m[...,None];W=Image.fromarray(a.astype(np.uint8))
  return W
def at(W,f,ux,uy,h,cx=None,flip=False,tone=None):
  """picture f, feet at ux (centre),uy units, h units tall"""
  im=Image.open(f).convert("RGBA");x=960+(ux-CX)*P;y=540-(uy-CY)*P
  i=im.resize((round(im.width*h*P/im.height),round(h*P)),Image.LANCZOS)
  # soft contact shadow
  a=np.array(i)[...,3];b=np.nonzero(a[int(a.shape[0]*.86):].max(0)>120)[0];x0=x-i.width/2
  sh=np.zeros((1080,1920),np.float32);cv2.ellipse(sh,(int(x0+(b.min()+b.max())/2),int(y-3)),(int((b.max()-b.min())*.56),15),0,0,360,1,-1);sh=cv2.GaussianBlur(sh,(0,0),9)*.42
  A=np.array(W).astype(np.float32)*(1-sh[...,None]);W.paste(Image.fromarray(A.astype(np.uint8)))
  if tone:
    q=np.array(i).astype(np.float32);q[...,:3]=q[...,:3]*(1-tone[0])+np.float32(tone[1:])*tone[0];i=Image.fromarray(q.astype(np.uint8),"RGBA")
  W.paste(i,(round(x0),round(y-i.height)),i)
if __name__=="__main__":
  scene(False).save(R.replace(R,"C:/Users/axise/AppData/Local/Temp/claude/s/003104233612/scratchpad/fiare_A/")+"c0.jpg");scene(True).save("C:/Users/axise/AppData/Local/Temp/claude/s/003104233612/scratchpad/fiare_A/c1.jpg")
