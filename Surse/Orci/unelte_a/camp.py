import sys,importlib.util
sys.dont_write_bytecode=True
P0="C:/Users/axise/Desktop/Fangs&Honor Actul 2/"
sp=importlib.util.spec_from_file_location("macheta",P0+"Surse/Fundaluri/Pod/planse/macheta.py"); m=importlib.util.module_from_spec(sp); sp.loader.exec_module(m)
m.DES.update(Orc2=("Surse/Orci/poze/Orc2_Idle.png",188),Orc3=("Surse/Orci/poze/Orc3_Idle.png",188))
A=m.scena_pod()
im=m.poza(m.compune(A,"Amiaza","Senin",aliati=[("Vale",0),("Finn",2)],inamici=[("Orc",0),("Orc2",1),("Orc3",2),("Aruncator",3),("Zdrobitor",4)],dep=m.RAND_ALIAT))
m.cu_panou(im,"Cei trei orci obișnuiți, aruncătorul și zdrobitorul, la mărimea din joc").save(P0+"Surse/Orci/planse/a_pe_camp.png"); print(im.size)
