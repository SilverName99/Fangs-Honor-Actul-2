"""Planșele de văzut ale mersului și statului lui Roderick și Bram (planse/), fără Unity.

    python Surse/Revizie25dec/mers/planse.py [roderick] [bram] [grup] [noapte]   (din rădăcina proiectului; fără nume: tot)

Fiecare om: contururile peste desen, 8 cadre de mers pe gri și pe drumul prin pădure, 16 cadre la rând și un GIF cu bucla
la viteza ei. Pe magenta, fiindcă pe gri nu se vede o bucată pictată prea lat sub alta: încheieturile mărite la capetele
mișcării, mijlocul (brâul, poalele, sabia) în 16 cadre și statul pe loc în 8. Grupul: cei cinci unul lângă altul (mers și
stat) și așezați ca pe drum, la mărimea din joc. Noaptea: aceiași cinci cu torțele lor aprinse, la locurile din joc, și de
aproape cei trei care le țin, la mers și la stat. Bucățile vin din unity/bucati/ (Roderick, Bram) și din _teste/ (Vale,
Elian, Finn), animațiile din fișierele *_walk.txt și *_idle.txt ale fiecăruia.
"""
import os
import subprocess
import sys

U, P = "Surse/Revizie25dec/mers/unity", "Surse/Revizie25dec/mers/planse"
DRUM = "Surse/Fundaluri/Padure/padure_drum.txt"
VITEZA = 2.254
# cei cinci: mersul, statul și mărimea statului (idle-ul lui Vale nu-și spune PPU-ul: 380)
OAMENI = {
    "Vale": ("Surse/Vale/vale_mers_walk.txt", "_teste/vale_mers", "Surse/Vale/vale_odihna_idle.txt", "_teste/vale_odihna", 100 / 380),
    "Elian": ("Surse/Elian/elian_mers_walk.txt", "_teste/elian_mers", "Surse/Elian/elian_odihna_idle.txt", "_teste/elian_odihna", 1),
    "Finn": ("Surse/Finn/finn_mers_walk.txt", "_teste/finn_mers", "Surse/Finn/finn_odihna_idle.txt", "_teste/finn_odihna", 1),
    "Roderick": ("Surse/Roderick/roderick_mers_walk.txt", None, "Surse/Roderick/roderick_odihna_idle.txt", None, 1),
    "Bram": ("Surse/Bram/bram_mers_walk.txt", None, "Surse/Bram/bram_odihna_idle.txt", None, 1),
}
# locurile pe care le dă FundalBuilder (group=...|5|2.9|1.8|2.254|300|0.38|2) și unde stă camera la pornire
LOCURI = {"Vale": (0.472, -0.173), "Elian": (-3.481, 0.873), "Finn": (-6.480, -0.348), "Roderick": (-8.174, 0.478), "Bram": (-12.420, -0.886)}
CAMERA = -0.598
# cine ține o torță noaptea și în ce mână (torches= din Surse/Fundaluri/*/*_drum.txt)
TORTE = {"Vale": "Surse/Vale/vale_torta.txt", "Finn": "Surse/Finn/finn_torta.txt", "Bram": "Surse/Bram/bram_torta.txt"}
INCHEIETURI = ("coapsa_fata,coapsa_spate,gamba_fata,gamba_spate,laba_fata,laba_spate,degete_picior_fata,degete_picior_spate,"
               "brat_sus_fata,brat_sus_spate,antebrat_fata,antebrat_spate")
MAGENTA = "ff00ff"
# mijlocul fiecăruia, pe pânza desenului (x0,y0,x1,y1), și scara la care se desenează
MIJLOC = {"Roderick": ("130,590,690,1000", 1), "Bram": ("210,640,870,1180", 0.8)}


def ruleaza(unealta, *a):
    r = subprocess.run([sys.executable, "-I", "-X", "utf8", f"Tools/rig/{unealta}.py", *map(str, a)],
                       capture_output=True, text=True, encoding="utf-8")
    if r.returncode:
        sys.exit(r.stdout + r.stderr)
    print(r.stdout.strip().splitlines()[0])


def fisiere(om, mers):
    spec, dir_, spec2, dir2, k = OAMENI[om]
    nume = f"{om.lower()}_{'mers' if mers else 'odihna'}"
    d = dir_ if mers else dir2
    bucati, rig = (f"{d}/bucati", f"{d}/{nume}.rig.txt") if d else (f"{U}/bucati/{nume}", f"{U}/{nume}.rig.txt")
    return spec if mers else spec2, bucati, rig, 1 if mers else k


def om_pe_drum(om, mers, x, y, faza=0.0, torta=""):
    spec, bucati, rig, k = fisiere(om, mers)
    return ["--om", f"{spec}|{bucati}|{rig}|{x:.3f}|{y}|{faza:.3f}|{k:.5f}|{torta}"]


def unul(om):
    n = om.lower()
    for mers in (True, False):
        nume = f"{n}_{'mers' if mers else 'odihna'}"
        ruleaza("rig_overlay", f"Surse/{om}/{nume}.rig.json", f"{U}/bucati/{nume}", f"{P}/{nume}_contur.jpg", 1.0)
    spec, bucati, rig, _ = fisiere(om, True)
    ruleaza("rig_anim", "foaie", spec, bucati, f"{P}/{n}_mers_8cadre.jpg", "--cadre", 8, "--pe-rand", 4, "--scara", 0.42, "--sol", "--etichete")
    ruleaza("rig_anim", "foaie", spec, bucati, f"{P}/{n}_mers_16cadre.jpg", "--cadre", 16, "--pe-rand", 8, "--scara", 0.24, "--sol")
    ruleaza("rig_anim", "incheieturi", spec, bucati, f"{P}/{n}_mers_incheieturi.jpg", "--os", INCHEIETURI, "--raza", 160, "--fundal", MAGENTA)
    cutie, scara = MIJLOC[om]
    ruleaza("rig_anim", "foaie", spec, bucati, f"{P}/{n}_mers_mijloc.jpg", "--cadre", 16, "--pe-rand", 4, "--scara", scara, "--zoom", cutie, "--fundal", MAGENTA, "--etichete")
    ruleaza("rig_anim", "gif", spec, bucati, f"{P}/{n}_mers.gif", "--cadre", 24, "--scara", 0.3, "--sol")
    rand = [a for i in range(8) for a in om_pe_drum(om, True, 3.1 * i - 10.8, 0.4, i / 8)]
    ruleaza("rig_anim", "drum", DRUM, f"{P}/{n}_mers_pe_drum.jpg", "--moment", 2, "--camera", "7.2,4.6", "--decupaj", "0,300,1920,960", *rand)
    spec, bucati, rig, _ = fisiere(om, False)
    ruleaza("rig_anim", "foaie", spec, bucati, f"{P}/{n}_odihna_cadre.jpg", "--rig", rig, "--cadre", 8, "--pe-rand", 4, "--scara", 0.5, "--fundal", MAGENTA, "--etichete")


def grup():
    for mers, nume in ((True, "cinci_in_mers"), (False, "cinci_pe_loc")):
        rand = [a for i, om in enumerate(OAMENI) for a in om_pe_drum(om, mers, 9 - 4.5 * i, 0.4)]
        ruleaza("rig_anim", "drum", DRUM, f"{P}/{nume}.jpg", "--moment", 2, "--camera", "7.2,4.6", "--decupaj", "0,300,1920,960", *rand)
    asezati = [a for i, (om, (x, y)) in enumerate(LOCURI.items()) for a in om_pe_drum(om, True, x - CAMERA, y, i * 0.618034 % 1)]
    ruleaza("rig_anim", "drum", DRUM, f"{P}/grup_pe_drum.jpg", "--moment", 2, *asezati)
    ruleaza("rig_anim", "drum", DRUM, f"{P}/grup_pe_drum.gif", "--moment", 2, "--cadre", 36, "--fps", 10, "--decupaj", "330,520,1170,970", "--latime", 640, *asezati)


def noapte():
    asezati = [a for i, (om, (x, y)) in enumerate(LOCURI.items())
               for a in om_pe_drum(om, True, x - CAMERA, y, i * 0.618034 % 1, TORTE.get(om, ""))]
    ruleaza("rig_anim", "drum", DRUM, f"{P}/grup_noaptea.jpg", "--moment", 4, *asezati)
    ruleaza("rig_anim", "drum", DRUM, f"{P}/grup_noaptea.gif", "--moment", 4, "--cadre", 36, "--fps", 10, "--decupaj", "330,520,1170,970", "--latime", 640, *asezati)
    for mers, nume in ((True, "torte_in_mers"), (False, "torte_pe_loc")):
        rand = [a for i, om in enumerate(TORTE) for a in om_pe_drum(om, mers, 6.4 - 6.2 * i, 0.4, i / 3, TORTE[om])]
        ruleaza("rig_anim", "drum", DRUM, f"{P}/{nume}.jpg", "--moment", 4, "--camera", "5.4,3.8", "--decupaj", "120,60,1800,1060", *rand)


if __name__ == "__main__":
    os.makedirs(P, exist_ok=True)
    cere = [a.lower() for a in sys.argv[1:]] or ["roderick", "bram", "grup", "noapte"]
    for c in cere:
        grup() if c == "grup" else noapte() if c == "noapte" else unul(c.capitalize())
