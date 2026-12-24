from lib2 import *
A={"Orc":dict(js=(1306,1040),ts=(1469,1325),jd=(850,581),ang=45,k=.585,ytaie=612,xtaie=730,pad=60),
"Orc2":dict(js=(1158,928),ts=(1300,1188),jd=(1288,897),ang=42.5,k=.94,ytaie=925,xtaie=1110,pad=90),
"Orc3":dict(js=(1150,953),ts=(1298,1209),jd=(1275,903),ang=41,k=.94,ytaie=930,xtaie=1110,pad=90)}
if __name__=="__main__":
    for n,p in A.items(): sv("t_"+n,topor(r1(n+"_Ferit"),r1(n+"_Racnet"),**p))
