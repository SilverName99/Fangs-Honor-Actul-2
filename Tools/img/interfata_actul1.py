"""Act 1's interface pieces the author asked for in Act 2 (20 December 2026: the buttons, the dialogue, the small panel,
the chest and the backpack, the book, "as in Act 1"; the author allowed Act 1's interface to be used as it is):
copied as they are into Assets/Resources/Actul1, where the interface loads them by name.

    python Tools/img/interfata_actul1.py

How the menu's pieces are imported: Tools/unity/MeniuBuilder.cs.
"""
import os
import shutil

ACT1 = os.path.join(os.path.expanduser('~'), 'Desktop', 'Fangs&Honor Visual Novel', 'Actul 1')
OUT = 'Assets/Resources/Actul1'
PIESE = [
    # the buttons of the screen (square, at the top right) and the plate ("Înapoi", the date)
    'Interfata/pe harta/ui_hud_buton.png', 'Interfata/pe harta/ui_hud_buton_hover.png',
    'Interfata/pe harta/ui_hud_placuta.png', 'Interfata/pe harta/ui_hud_ceas.png',
    'Interfata/pe harta/ui_icon_inventar.png', 'Interfata/pe harta/ui_icon_personaje.png',
    'Interfata/pe harta/ui_icon_meniu.png', 'Interfata/pe harta/ui_icon_ecran.png', 'Interfata/pe harta/ui_icon_inapoi.png',
    # the dialogue's eye
    'Interfata/Dialog/ui_icon_ochi.png',
    # the small panel (Dormi, "N-ai loc") and its parchment buttons
    'Evenimente/Shopping/ui_panou.png', 'Interfata/Meniu/ui_meniu_buton.png', 'Interfata/Meniu/ui_meniu_buton_hover.png',
    # the chest and the backpack
    'Interfata/Inventar/ui_inventar_fundal.png', 'Interfata/Inventar/ui_inventar_foaie.png',
    'Interfata/Inventar/ui_inventar_semn.png', 'Interfata/Inventar/ui_slot.png', 'Interfata/Inventar/ui_slot_hover.png',
    # the gear's places (parchment) and Act 1's drawings in the empty ones
    'Interfata/Inventar/ui_slot_echipament.png', 'Interfata/Inventar/ui_slot_echipament_hover.png',
    'Interfata/Inventar/ui_slot_cap.png', 'Interfata/Inventar/ui_slot_haina.png', 'Interfata/Inventar/ui_slot_pantaloni.png',
    'Interfata/Inventar/ui_slot_arma_primara.png', 'Interfata/Inventar/ui_slot_arma_secundara.png',
    # the book
    'Interfata/Cartea/Cartea.png',
    # the start menu (the sheet, the closed book) and the menu in the game (the hanging board, its icons)
    'Interfata/Meniu/ui_meniu_principal_panou.png', 'Interfata/Prologul/ui_prolog_coperta.png',
    'Interfata/Meniu/ui_meniu_panou.png', 'Interfata/Meniu/ui_icon_continua.png', 'Interfata/Meniu/ui_icon_optiuni.png',
]

# Act 2's own pieces of the menu, made in Act 1's manner (Surse/Revizie25dec/meniu/README.md): what they are called there
# and here. The table is Act 1's prologue table with the sector's map and a sheathed sword added.
MENIU = 'Surse/Revizie25dec/meniu'
PIESE_MENIU = [
    ('masa_actul2_cu_cartea.png', 'ui_meniu_masa.png'),
    ('titlu_joc.png', 'ui_meniu_titlu_joc.png'), ('titlu_act.png', 'ui_meniu_titlu_act.png'),
    ('icon_iesire.png', 'ui_icon_iesire.png'), ('icon_meniul_principal.png', 'ui_icon_meniul_principal.png'),
]


def main():
    os.makedirs(OUT, exist_ok=True)
    for p in PIESE:
        shutil.copyfile(os.path.join(ACT1, p), os.path.join(OUT, os.path.basename(p)))
    for de, spre in PIESE_MENIU:
        shutil.copyfile(os.path.join(MENIU, de), os.path.join(OUT, spre))
    print(len(PIESE) + len(PIESE_MENIU), 'pieces copied into', OUT)


if __name__ == '__main__':
    main()
