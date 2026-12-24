# Taie foile cu poze în figuri; rulează întâi, apoi b_finisare.py. Lucrul de mijloc stă în _teste/orci_b/.
import cv2,numpy as np
from PIL import Image
S="C:/Users/axise/Desktop/Fangs&Honor Actul 2/_teste/orci_b/"
G="C:/Users/axise/Desktop/Fangs&Honor Actul 2/Surse/Orci/generate/"
# boxes that hold each figure with its loose bits; a component belongs to the box that holds its centre
N={"Scutas":{"Izbitura":(200,0,1900,1000),"Pavaza":(2100,60,3800,1010),"Lovit":(0,1070,1380,2160),"Ferit":(1376,1030,2566,2160),"Cazut":(2510,1200,3840,2160)},
   "Vanator":{"Sulita":(0,0,2240,950),"Panda":(2200,0,3600,950),"Lovit":(90,960,1320,2160),"Ferit":(1360,960,2350,2160),"Cazut":(2460,1190,3840,2160)}}
for o,d in N.items():
    im=np.array(Image.open(G+f"{o}_poze_gen1.png").convert("RGBA")); al=im[...,3]
    k,l,s,c=cv2.connectedComponentsWithStats((al>20).astype(np.uint8),connectivity=8)
    big=[i for i in range(1,k) if s[i,4]>150]
    for p,(x0,y0,x1,y1) in d.items():
        ids=[i for i in big if x0<=c[i][0]<x1 and y0<=c[i][1]<y1]
        # a component whose centre is in two boxes goes to the one it fills most: take only if its box fits
        ids=[i for i in ids if s[i,0]>=x0-2 and s[i,0]+s[i,2]<=x1+2 and s[i,1]>=y0-2]
        m=np.isin(l,ids); m=cv2.dilate(m.astype(np.uint8),np.ones((5,5)))>0
        q=im.copy(); q[...,3]=np.where(m,al,0)
        b=[min(s[i,0] for i in ids)-6,min(s[i,1] for i in ids)-6,max(s[i,0]+s[i,2] for i in ids)+6,max(s[i,1]+s[i,3] for i in ids)+6]
        b=[max(0,b[0]),max(0,b[1]),min(3840,b[2]),min(2160,b[3])]
        Image.fromarray(q).crop(b).save(S+f"cut_{o}_{p}.png"); print(o,p,len(ids),b)
