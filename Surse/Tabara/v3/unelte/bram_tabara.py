# Bram la foc: face cele patru imagini finite din originalele neatinse din generate/.
#
#   python -I -X utf8 Surse/Tabara/v3/unelte/bram_tabara.py
#
# Curatarea, asezarea si potolirea sunt cele ale lui Elian (elian_tabara.py). In plus, doar pentru Bram:
#   1. platosa(): la "sta", platosa din poala iesise cu gat de ulcior; marginea de sus se taie ca la o platosa adevarata
#      si primeste o curea cu catarama (luata de pe sulul lui). "sta ploaie" e pictata deja dupa imaginea corectata.
#   2. mana(): la "doarme", mana de pe saltea iesise mana dreapta la bratul stang; se pune cea corecta, pictata la
#      "doarme ploaie", adusa la culoarea imaginii uscate.
#   3. cureaua(): la "sta" si "sta ploaie", cureaua platosei se termina retezata in aer; acum trece lin peste marginea
#      gulerului si intra in spatele barbii, in acelasi loc in amandoua, cu muchia calda dinspre foc.
import os
import sys
import cv2
import numpy as np
from PIL import Image

sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
import elian_tabara as E

OUT = os.path.join(E.V3, "bram")
# originalul; salteaua in el (stanga, dreapta, jos)
IMAGINI = {
    "sta": ("bram_sta_gpt_2.png", (7, 2042, 1014)),
    "sta ploaie": ("bram_sta_ploaie_gpt_1.png", (8, 2042, 1012)),
    "doarme": ("bram_doarme_gpt_1.png", (1, 2046, 1013)),
    "doarme ploaie": ("bram_doarme_ploaie_gpt_1.png", (3, 2046, 1016)),
}
# ploaia, adusa exact peste imaginea uscata: in punctul (x, y) din imaginea finita, cu cat e pictata mai la dreapta
# si mai jos; mutarea se stinge lin intre puncte, iar marginile saltelei raman pe loc
POTRIVIRE = {
    "sta ploaie": [(1275, 725, 0.9, 1.9), (1580, 645, 1.1, 2.2), (372, 180, -1.7, 0.1), (342, 305, -2.0, -1.3),
                   (1045, 620, 3.4, 4.0), (227, 455, -1.4, -1.0), (182, 627, -2.8, -4.0), (1470, 830, 1.4, 1.9),
                   (910, 832, 1.8, 1.9), (75, 770, -0.8, 1.1)],
    "doarme ploaie": [(357, 762, -3.6, -1.9), (645, 765, -1.5, -2.0), (1620, 685, 1.2, 0.4), (1477, 440, 0.1, -3.0),
                      (1305, 520, -1.8, -3.8), (967, 415, 0.0, -2.2), (990, 787, -0.8, 2.0), (340, 840, -2.4, -1.3),
                      (1360, 832, -0.1, 0.0)],
}
# potrivirea cu imaginile lui Vale: luminozitatea si saturatia, inmultite cu atat; inul, dus de la albastrui spre in
TON = {"sta": (1.06, 1.08, 5.5), "sta ploaie": (1.06, 1.15, 1.5), "doarme": (1.04, 1.06, 1.0), "doarme ploaie": (0.96, 1.12, 2.0)}
CALD = 0.85                                # muchia calda e singura lui lumina, deci se potoleste mai putin ca la Elian


# ---------------------------------------------------------------- platosa
S=8
def curba(p,n=40):
    p=np.array(p,float);o=[];q=np.vstack([2*p[0]-p[1],p,2*p[-1]-p[-2]])
    for i in range(1,len(q)-2):
        for t in np.linspace(0,1,n,endpoint=False):
            a,b,c,d=q[i-1:i+3];o.append(.5*(2*b+(c-a)*t+(2*a-5*b+4*c-d)*t*t+(3*b-a-3*c+d)*t**3))
    o.append(p[-1]);return np.array(o)
def platosa(a):
    a=a.copy();x0,y0,w,h=170,330,190,220
    r=a[y0:y0+h,x0:x0+w].astype(np.float32);al=r[...,3:]/255
    def P(q):
        q=np.array(q,float);return np.stack([180+q[:,0]/5-x0,340+q[:,1]/5-y0],1)
    c=curba(P([(395,432),(440,402),(500,378),(570,356),(650,320),(722,262),(782,196),(800,172)]))
    # taierea: tot ce e deasupra curbei, pana la marginea bratului
    pol=np.vstack([c,P([(822,240),(846,246),(870,150),(870,60),(380,60),(330,400)])])
    m=np.zeros((h*S,w*S),np.uint8);cv2.fillPoly(m,[(pol*S).astype(np.int32)],255)
    m=cv2.resize(m,(w,h),interpolation=cv2.INTER_AREA).astype(np.float32)[...,None]/255
    r[...,3:]*=1-m
    # marginea rasfranta: umbra, otel, muchie luminata
    n=len(c);norm=np.gradient(c,axis=0);norm=np.stack([-norm[:,1],norm[:,0]],1);norm/=np.linalg.norm(norm,axis=1)[:,None]
    def dunga(off,gros,ca,cb,tare):
        nonlocal r
        L=np.zeros((h*S,w*S),np.float32);C=np.zeros((h*S,w*S,3),np.float32)
        q=((c+norm*off)*S).astype(np.int32)
        for i in range(n-1):
            t=np.clip((i/(n-1)-.12)/.5,0,1);t=t*t*(3-2*t);col=tuple(float(v) for v in np.array(ca)*(1-t)+np.array(cb)*t)
            cv2.line(C,tuple(int(v) for v in q[i]),tuple(int(v) for v in q[i+1]),col,int(gros*S)+6);cv2.line(L,tuple(int(v) for v in q[i]),tuple(int(v) for v in q[i+1]),1.,int(gros*S),cv2.LINE_AA)
        L=cv2.resize(L,(w,h),interpolation=cv2.INTER_AREA)[...,None]*tare;C=cv2.resize(C,(w,h),interpolation=cv2.INTER_AREA)
        r[...,:3]=r[...,:3]*(1-L)+C*L
    dunga(6.2,2.2,(52,22,12),(24,18,20),.6)
    dunga(3.0,5.0,(205,104,34),(92,84,92),.92)
    dunga(4.6,1.0,(150,66,22),(58,52,58),.8)
    dunga(0.9,1.3,(255,172,84),(198,170,160),.85)
    # cureaua cu catarama, luata de pe sulul lui
    s=np.array([(500,85),(420,115),(350,170),(310,225),(255,238),(232,265),(205,320),(172,395),(195,420),(155,505),(165,527),(210,552),(238,540),(264,490),(275,438),(300,426),(332,370),(368,300),(357,280),(402,230),(452,185),(520,148)],float)/4+[1640,590]
    H,W=a.shape[:2];ms=np.zeros((300*4,300*4),np.uint8);o=np.array([1620,570.])
    cv2.fillPoly(ms,[((s-o)*4).astype(np.int32)],255);ms=cv2.resize(ms,(300,300),interpolation=cv2.INTER_AREA).astype(np.float32)/255
    src=a[570:870,1620:1920].astype(np.float32).copy();src[...,3]=255*ms;src[...,:3]*=ms[...,None]
    k,u=1.22,np.radians(24)                     # marime, rotire
    pa=np.array([500,112.])/4+[1640,590]-o;pb=(P([(784,196)])[0])
    R=k*np.array([[np.cos(u),np.sin(u)],[-np.sin(u),np.cos(u)]]);t=pb-R@pa
    st=cv2.warpAffine(src,np.hstack([R,t[:,None]]).astype(np.float32),(w,h),flags=cv2.INTER_CUBIC);st=np.clip(st,0,255)
    sa=st[...,3:]/255
    um=cv2.GaussianBlur(np.roll(sa[...,0],(3,3),(0,1)),(0,0),2.2)[...,None]*.6
    r[...,:3]*=1-um
    xx=np.mgrid[0:h,0:w][1][...,None]/w
    st[...,:3]*=np.array([1.02,.92,.86])        # aproape de foc, putin mai calda
    r[...,:3]=r[...,:3]*(1-sa)+st[...,:3]
    r[...,3:]=np.maximum(r[...,3:],0)*(1-sa)+255*sa
    a[y0:y0+h,x0:x0+w]=np.clip(r,0,255).round().astype(np.uint8);return a

# ---------------------------------------------------------------- mana de pe saltea
X0,Y0,X1,Y1=980,780,1420,1010
def decupaj(im,pol,strans):
    """masca pielii: conturul tras cu ochiul, potrivit apoi pe culoare"""
    h,w=im.shape[:2];g=np.full((h,w),cv2.GC_BGD,np.uint8);p=np.zeros((h,w),np.uint8);cv2.fillPoly(p,[pol],1)
    k=lambda n:cv2.getStructuringElement(cv2.MORPH_ELLIPSE,(n,n))
    g[cv2.dilate(p,k(strans))>0]=cv2.GC_PR_BGD;g[p>0]=cv2.GC_PR_FGD;g[cv2.erode(p,k(strans+2))>0]=cv2.GC_FGD
    mare=cv2.cvtColor(im,cv2.COLOR_RGB2BGR);a,b=np.zeros((1,65)),np.zeros((1,65))
    cv2.grabCut(mare,g,None,a,b,6,cv2.GC_INIT_WITH_MASK);m=((g==1)|(g==3)).astype(np.uint8)
    m=cv2.morphologyEx(m,cv2.MORPH_OPEN,k(3));return cv2.GaussianBlur(m.astype(np.float32),(0,0),1.0)
NOUA=[(1036,901),(1041,895),(1049,894),(1058,898),(1046,884),(1041,874),(1046,867),(1053,866),(1062,871),(1072,884),(1078,888),(1072,870),(1067,857),(1070,850),(1079,849),(1088,853),(1095,866),(1096,874),(1107,884),(1112,893),(1106,875),(1096,858),(1099,850),(1107,849),(1117,855),(1124,868),(1131,876),(1137,878),(1150,885),(1162,881),(1180,883),(1195,878),(1215,877),(1235,880),(1252,888),(1262,888),(1290,881),(1320,868),(1350,853),(1385,838),(1385,953),(1350,953),(1310,955),(1270,961),(1230,968),(1200,973),(1150,973),(1125,967),(1113,968),(1104,962),(1085,957),(1065,945),(1050,925),(1040,912)]
VECHE=[(1082,908),(1088,902),(1095,898),(1101,893),(1112,894),(1121,907),(1130,907),(1143,919),(1158,918),(1178,906),(1186,890),(1160,893),(1138,891),(1130,880),(1134,871),(1150,866),(1165,857),(1205,852),(1240,860),(1262,871),(1290,866),(1330,848),(1385,824),(1385,948),(1310,950),(1290,952),(1255,963),(1215,975),(1175,976),(1140,973),(1125,966),(1105,958),(1090,940)]
def lab(a):return cv2.cvtColor(a.astype(np.float32)/255,cv2.COLOR_RGB2LAB)
def rgb(l):return np.clip(cv2.cvtColor(l.astype(np.float32),cv2.COLOR_LAB2RGB),0,1)*255
def ton(src,ms,dst,md):
    """aduce culorile lui src (sub masca ms) la media si imprastierea lui dst (sub md)"""
    a,b=lab(src),lab(dst);o=a.copy()
    for c in range(3):
        u,v=a[...,c][ms],b[...,c][md];o[...,c]=(a[...,c]-u.mean())*np.clip(v.std()/u.std(),.85,1.2)+v.mean()
    return rgb(o)
def mana(us,pl):
    """us: 'doarme' uscat, pl: 'doarme ploaie' (originale)"""
    o=us.copy();h,w=Y1-Y0,X1-X0
    d=us[Y0:Y1,X0:X1,:3];r=pl[Y0:Y1,X0:X1,:3];org=np.array([X0,Y0])
    mv=decupaj(d.copy(),np.array(VECHE)-org,7);mn=decupaj(r.copy(),np.array(NOUA)-org,7)
    yy,xx=np.mgrid[0:h,0:w].astype(np.float32);X=xx+X0;Y=yy+Y0
    # muchiile bratului: noua -> veche, treptat spre incheietura
    sus_n=np.interp(xx[0]+X0,[1230,1255,1290,1320,1350,1385],[880,888,881,868,853,838]);jos_n=np.interp(xx[0]+X0,[1230,1270,1310,1350,1385],[968,961,955,953,953])
    sus_v=np.interp(xx[0]+X0,[1255,1290,1330,1385],[870,866,848,824]);jos_v=np.interp(xx[0]+X0,[1230,1255,1290,1385],[970,963,951,948])
    t=np.clip((xx[0]+X0-1215)/(1300-1215),0,1);t=t*t*(3-2*t)
    s1=(sus_n-6)*(1-t)+sus_v*t;j1=(jos_n-3)*(1-t)+jos_v*t
    sy=sus_n+(Y-s1)*(jos_n-sus_n)/(j1-s1)-Y0
    al=lambda im:cv2.remap(im.astype(np.float32),xx,sy.astype(np.float32),cv2.INTER_CUBIC)
    r2=np.clip(al(r),0,255);mn2=np.clip(al(mn),0,1)
    piele=ton(r2,(mn2>.9)&(X<1380),d,(mv>.9)&(X<1380))
    # blana de sub mana, tot din cea pe ploaie, la culoarea celei uscate
    bl=(Y>966)&(Y<985)&(X>1000)&(X<1080);bl2=(Y>958)&(Y<982)&(X>1300)
    blana=ton(r2,bl|bl2,d,bl|bl2)
    # 1. patura in locul mainii vechi
    f=d.astype(np.float32);z=np.clip(cv2.GaussianBlur(cv2.dilate((mv>.05).astype(np.uint8),np.ones((9,9),np.uint8)).astype(np.float32),(0,0),2.0)*1.3,0,1)
    z*=np.clip((1300-X)/14,0,1)*np.clip((948-Y)/14,0,1)
    pat=cv2.remap(f,(xx-46).astype(np.float32),(yy-44).astype(np.float32),cv2.INTER_LINEAR,borderMode=cv2.BORDER_REFLECT)
    f=f*(1-z[...,None])+pat*z[...,None]
    # 2. blana si umbra de atingere
    zb=np.clip((Y-932)/14,0,1)*np.clip((996-Y)/12,0,1)*np.clip((X-1040)/24,0,1)*np.clip((1296-X)/20,0,1)
    f=f*(1-zb[...,None])+blana*zb[...,None]
    um=cv2.GaussianBlur(np.roll(mn2,3,0),(0,0),4.5)*np.clip((1300-X)/20,0,1)
    f*=(1-.55*um)[...,None]
    # 3. mana
    m=mn2*np.clip((1330-X)/44,0,1);m=m[...,None]
    f=f*(1-m)+piele*m
    o[Y0:Y1,X0:X1,:3]=np.clip(f,0,255).round().astype(np.uint8);return o


# ---------------------------------------------------------------- cureaua platosei
# in imaginea finita, decupajul de la CX, CY, marit de 4 ori; masurile de mai jos sunt in pixelii maririi
CX, CY, CL, CI = 230, 290, 130, 110
VECHE_ST = [(108, 372), (124, 335), (148, 255), (183, 187), (238, 134)]          # marginile curelei retezate
VECHE_DR = [(190, 372), (204, 322), (222, 270), (252, 222), (284, 180)]
VECHE_TOT = [(100, 368), (118, 330), (140, 256), (176, 178), (236, 118), (276, 126), (300, 176), (262, 232),
             (232, 282), (214, 330), (208, 368)]
MIJLOC = [(151, 376), (166, 318), (190, 262), (228, 212), (282, 181), (346, 178), (412, 196)]   # drumul cel nou
# muchia calda: cat de tare, culoarea; cat se umbreste cureaua spre barba; culoarea golului din spatele barbii
CUREA = {"sta": (0.95, (255, 156, 68), 0.50), "sta ploaie": (0.50, (206, 122, 66), 0.50)}


def cureaua(a, nume):
    tare, foc, umbra = CUREA[nume]
    o, z = a.copy(), 4
    c = a[CY:CY + CI, CX:CX + CL]
    h, w = CI * z, CL * z
    p = cv2.resize(E.premult(c), (w, h), interpolation=cv2.INTER_CUBIC)
    al0 = np.clip(p[..., 3:4] / 255, 0, 1)
    baza = np.clip(p[..., :3], 0, 255)                                           # premultiplicat
    # 1. pielea curelei vechi, desfasurata: s in lung, v in lat
    n, lat = 200, 84
    vs, vd = curba(VECHE_ST, 60), curba(VECHE_DR, 60)
    vs, vd = (q[np.linspace(0, len(q) - 1, n).astype(int)] for q in (vs, vd))
    v = ((np.arange(lat) + 0.5) / lat)[None, :, None]
    harta = (vs[:, None] * (1 - v) + vd[:, None] * v).astype(np.float32)
    piele = cv2.remap(baza, harta[..., 0], harta[..., 1], cv2.INTER_CUBIC)[:186, 7:77]
    lum = piele.mean(-1)
    jos = cv2.GaussianBlur(lum, (0, 0), 14)
    gauri = cv2.dilate((np.abs(lum - jos) > 17).astype(np.uint8), np.ones((9, 9), np.uint8))
    gauri[:, :10] = gauri[:, -10:] = 0
    neted = cv2.inpaint(np.clip(piele, 0, 255).astype(np.uint8), gauri, 7, cv2.INPAINT_TELEA).astype(np.float32)
    neted = neted[18:]
    bob = np.random.default_rng(5).normal(0, 1, neted.shape[:2]).astype(np.float32)      # bobul pielii
    bob = cv2.GaussianBlur(bob, (0, 0), 1.7) * 3.4 * 0.055 + cv2.GaussianBlur(bob, (0, 0), 4.5) * 9 * 0.05
    neted = (neted + 0.7 * (neted - cv2.GaussianBlur(neted, (0, 0), 6))) * (1 + bob[..., None])
    neted = np.vstack([neted, neted[::-1], neted])
    # 2. drumul nou: pentru fiecare pixel, cel mai apropiat punct de pe mijloc
    m = curba(MIJLOC, 60)
    d = np.gradient(m, axis=0)
    d /= np.linalg.norm(d, axis=1)[:, None]
    lung = np.r_[0, np.cumsum(np.linalg.norm(np.diff(m, axis=0), axis=1))]
    yy, xx = np.mgrid[0:h, 0:w].astype(np.float32)
    dist = np.full((h, w), 1e9, np.float32)
    care = np.zeros((h, w), int)
    for i in range(0, len(m), 2):
        q = (xx - m[i, 0]) ** 2 + (yy - m[i, 1]) ** 2
        b = q < dist
        dist[b], care[b] = q[b], i
    sl = lung[care]
    e = (xx - m[care, 0]) * -d[care, 1] + (yy - m[care, 1]) * d[care, 0]         # minus: spre foc, plus: spre gol
    jum = 41 - 7 * E.lin(sl, 90, lung[-1])                                       # se ingusteaza putin spre barba
    margine = np.clip((jum - np.abs(e)) / 3.0 + 0.5, 0, 1) * (yy < 367)
    margine *= np.clip((sl > 0) & (care < len(m) - 1), 0, 1)
    t = e / jum
    tex = cv2.remap(neted, ((t * 0.5 + 0.5) * neted.shape[1] - 0.5).astype(np.float32), sl.astype(np.float32),
                    cv2.INTER_CUBIC, borderMode=cv2.BORDER_REPLICATE)
    # gaurile, la distante egale
    for g in (74, 134, 194):
        r = np.sqrt(((sl - g) / 10.0) ** 2 + (e / 5.5) ** 2)
        gaura = np.clip((1.15 - r) * 3, 0, 1)[..., None]
        rr = np.sqrt(((sl - g + 1) / 10.0) ** 2 + ((e - 3.0) / 6.0) ** 2)
        buza = np.clip(1 - np.abs(rr - 1.15) * 3.2, 0, 1) * (e > 0)
        tex = tex * (1 + 0.45 * buza[..., None])
        tex = tex * (1 - gaura * 0.86)
    # grosimea: marginea dinspre gol in umbra, apoi umbra tot mai adanca spre barba
    tex *= (1 - 0.42 * E.lin(t, 0.62, 1.0))[..., None]
    tex *= (1 - umbra * E.lin(sl, 175, 300))[..., None]
    lumina = np.exp(-((e + jum - 4.4) / 4.2) ** 2) * tare * (1 - 0.45 * E.lin(sl, 190, 300))
    halou = np.exp(-((e + jum - 2.0) / 15.0) ** 2) * 0.24 * tare
    lumina *= 0.86 + 0.14 * np.sin(sl / 11.0) * np.sin(sl / 4.7)                 # nu ca trasa cu rigla
    foc = np.array(foc, np.float32)
    tex = tex * (1 - halou[..., None]) + foc * halou[..., None]
    tex = tex * (1 - lumina[..., None]) + foc * lumina[..., None]
    # 3. ce ramane sub ea: fara cureaua veche; deasupra gulerului, nimic; in dreapta, golul intunecat
    vm = np.zeros((h, w), np.uint8)
    cv2.fillPoly(vm, [np.array(VECHE_TOT)], 255)
    vm = cv2.GaussianBlur(vm.astype(np.float32) / 255, (0, 0), 1.2)[..., None]
    gol = np.median(baza[300:345, 232:255].reshape(-1, 3), 0)
    plin = ((e > 0) & (yy > 190)).astype(np.float32)[..., None]
    otel = ((e <= 0) & (yy > 249 + (146 - xx) * 0.36)).astype(np.float32)[..., None]   # platosa, pana la curea
    pl = cv2.inpaint(np.clip(baza, 0, 255).astype(np.uint8), ((vm[..., 0] > 0.02) | (al0[..., 0] < 0.97)).astype(np.uint8), 5,
                     cv2.INPAINT_TELEA).astype(np.float32)
    f = baza * (1 - vm) + (gol * plin + pl * otel) * vm
    fa = al0 * (1 - vm) + np.maximum(plin, otel) * vm
    # 4. firele barbii si inelul raman in fata
    lu = baza.mean(-1)
    fir = E.lin(lu, gol.mean() + 9, gol.mean() + 34) * E.lin(xx, 286, 304)
    plinb = E.lin(xx + (yy - 200) * 0.25, 352, 384)
    limba = np.clip((1.25 - np.hypot((xx - 134) / 17, (yy - 367) / 15)) * 4, 0, 1)      # limba cataramei
    fata = np.maximum(np.maximum(fir * (1 - vm[..., 0]), plinb), limba)
    um = cv2.GaussianBlur(np.roll(fata, (5, -3), (0, 1)), (0, 0), 8) * 0.55
    tex *= (1 - um)[..., None]
    # umbra curelei pe platosa si pe gol
    um2 = cv2.GaussianBlur(np.roll(margine, (5, 5), (0, 1)), (0, 0), 6)[..., None] * 0.45 * (1 - fata[..., None])
    f = f * (1 - um2 * np.clip(fa, 0, 1))
    s = margine[..., None] * (1 - fata[..., None] * np.clip(al0, 0, 1))
    f = f * (1 - margine[..., None] * (1 - fata[..., None])) + tex * s
    fa = fa * (1 - margine[..., None]) + margine[..., None]
    q = np.concatenate([f, fa * 255], -1)
    q = cv2.resize(q.astype(np.float32), (CL, CI), interpolation=cv2.INTER_AREA)
    nou = E.demult(q)
    # doar locul schimbat se inlocuieste
    sch = np.clip(np.maximum(vm[..., 0], np.maximum(s[..., 0], um2[..., 0] * 2.2)) * 6, 0, 1)
    sch = cv2.resize(sch.astype(np.float32), (CL, CI), interpolation=cv2.INTER_AREA)[..., None]
    qq = E.premult(c) * (1 - sch) + E.premult(nou) * sch
    r = E.demult(qq)
    r[sch[..., 0] < 0.004] = c[sch[..., 0] < 0.004]
    o[CY:CY + CI, CX:CX + CL] = r
    return o


def original(nume):
    return np.array(Image.open(os.path.join(E.GEN, IMAGINI[nume][0])).convert("RGBA"))


def potriveste(a, nume):
    pct = POTRIVIRE.get(nume)
    if not pct:
        return a
    st, dr, jos = IMAGINI[nume][1]
    k = (dr - st + 1) / float(E.DREAPTA - E.STANGA + 1)
    h, w = a.shape[:2]
    yy, xx = np.mgrid[0:h, 0:w].astype(np.float32)
    x, y = (xx - st) / k + E.STANGA, (yy - jos) / k + E.JOS
    sx, sy, g = np.zeros_like(xx), np.zeros_like(xx), np.full_like(xx, 0.02)
    for px, py, dx, dy in pct:
        q = np.exp(-((x - px) ** 2 + (y - py) ** 2) / (2 * 110.0 ** 2))
        sx, sy, g = sx + q * dx, sy + q * dy, g + q
    f = np.clip((E.JOS - y) / 40.0, 0, 1) * np.clip((x - E.STANGA) / 60, 0, 1) * np.clip((E.DREAPTA - x) / 60, 0, 1)
    return E.demult(cv2.remap(E.premult(a), xx + sx / g * k * f, yy + sy / g * k * f, cv2.INTER_LANCZOS4,
                              borderMode=cv2.BORDER_CONSTANT, borderValue=0))


def tonul(a, nume):
    lum, sat, inul = TON[nume]
    l = lab(a[..., :3])
    slab = np.clip((15 - np.hypot(l[..., 1], l[..., 2])) / 9, 0, 1) * E.lin(l[..., 0], 8, 26)
    l[..., 1] += 0.18 * inul * slab
    l[..., 2] += inul * slab
    c = np.clip(rgb(l), 0, 255) / 255
    y = (c @ np.array([0.2126, 0.7152, 0.0722], np.float32))[..., None]
    c = y + (c - y) * sat
    c = c * (1 + (lum - 1) * np.clip((0.75 - y) / 0.45, 0, 1))          # luminile focului raman cum sunt
    o = a.copy()
    o[..., :3] = np.clip(c * 255, 0, 255).round()
    return o


def finita(nume):
    a = original(nume)
    if nume == "sta":
        a = platosa(a)
    if nume == "doarme":
        a = mana(a, original("doarme ploaie"))
    E.SALTEA = IMAGINI[nume][1]
    a = tonul(E.potoleste(E.asaza(potriveste(E.curata(a), nume)), cald=CALD), nume)
    if nume in CUREA:
        a = cureaua(a, nume)
    a[a[..., 3] < 10] = 0
    return a


def main():
    os.makedirs(OUT, exist_ok=True)
    for nume in IMAGINI:
        a = finita(nume)
        Image.fromarray(a, "RGBA").save(os.path.join(OUT, nume + ".png"), optimize=True)
        ys, xs = np.where(a[..., 3] > 127)
        print(f"{nume:14s} {E.W}x{E.H}  desenul: x {xs.min()}..{xs.max()}  y {ys.min()}..{ys.max()}")


if __name__ == "__main__":
    main()
