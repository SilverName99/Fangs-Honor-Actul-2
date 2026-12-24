"""Make a ready-to-use copy of rig_editor.html for one drawing: the drawing and its spec inside, so a double-click
opens it with the current outlines (no file pickers). The copy holds the image: keep it on the PC (e.g. in _teste/).

Usage: python rig_editor.py <spec.rig.json> <out.html>
In the editor, move the points of the outlines (and the joints), then "Salvează": it saves the edited spec
(Chrome/Edge ask where; other browsers put it in Downloads).
"""
import base64
import json
import mimetypes
import os
import sys

spec_path, out_path = sys.argv[1], sys.argv[2]
spec = json.load(open(spec_path, encoding="utf-8-sig"))
image_path = os.path.join(os.path.dirname(os.path.abspath(spec_path)), spec["image"])
mime = mimetypes.guess_type(image_path)[0] or "image/png"
data = f"data:{mime};base64," + base64.b64encode(open(image_path, "rb").read()).decode("ascii")
template = open(os.path.join(os.path.dirname(os.path.abspath(__file__)), "rig_editor.html"), encoding="utf-8").read()
page = (template.replace("/*SPEC*/null", json.dumps(spec))
                .replace('"/*IMAGE*/"', json.dumps(data))
                .replace('"/*NAME*/"', json.dumps(os.path.basename(spec_path))))
os.makedirs(os.path.dirname(os.path.abspath(out_path)), exist_ok=True)
open(out_path, "w", encoding="utf-8").write(page)
print(f"wrote {out_path} ({len(page) // 1024} KB): {len(spec['pieces'])} pieces, {len(spec['bones'])} bones")
