# splits a sheet in its figures: taie.py sheet outprefix -> outprefix_0.png ... (left-right, row by row)
import sys,numpy as np,cv2
from PIL import Image
im=np.array(Image.open(sys.argv[1]).convert("RGBA")); a=im[...,3]; thr=int(sys.argv[3]) if len(sys.argv)>3 else 60
n,lab,st,ce=cv2.connectedComponentsWithStats((a>thr).astype(np.uint8),connectivity=8)
big=[k for k in range(1,n) if st[k,4]>30000]
H=im.shape[0]; big.sort(key=lambda k:(int(ce[k][1]>H/2),ce[k][0]))
print(len(big),[tuple(map(int,st[k])) for k in big]); small=[tuple(map(int,st[k])) for k in range(1,n) if 40<st[k,4]<=30000]; print("mici",small[:20])
# every visible pixel to the nearest big figure
seed=np.zeros(a.shape,np.int32)
for i,k in enumerate(big): seed[lab==k]=i+1
d,l=cv2.distanceTransformWithLabels((seed==0).astype(np.uint8),cv2.DIST_L2,5,labelType=cv2.DIST_LABEL_PIXEL)
m=np.zeros(l.max()+1,np.int32); m[l[seed>0]]=seed[seed>0]; near=m[l]
for i,k in enumerate(big):
    o=im.copy(); o[...,3]=np.where((near==i+1)&(d<14),a,0); ys,xs=np.nonzero(o[...,3]>0)
    Image.fromarray(o[max(0,ys.min()-10):ys.max()+11,max(0,xs.min()-10):xs.max()+11]).save(f"{sys.argv[2]}_{i}.png")
