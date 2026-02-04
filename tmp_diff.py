from pathlib import Path
from lxml import etree as ET

def leafs(path):
    parser = ET.XMLParser(recover=True, resolve_entities=False, huge_tree=True)
    tree = ET.parse(str(path), parser)
    root = tree.getroot()
    res = []
    for el in root.iter():
        if len(el) != 0 or not isinstance(el.tag, str):
            continue
        parts = []
        cur = el
        while cur is not None:
            name = cur.tag if isinstance(cur.tag, str) else "_"
            if name.startswith('{'):
                name = name.split('}', 1)[1]
            elif ':' in name:
                name = name.split(':', 1)[1]
            parts.append(name)
            cur = cur.getparent()
        path_str = "/".join(reversed(parts))
        text = " ".join((el.text or "").split())
        attrs = "|".join(
            f"{(k.split('}', 1)[1] if '}' in k else (k.split(':', 1)[1] if ':' in k else k))}={' '.join((v or '').split())}"
            for k, v in sorted(el.attrib.items())
        )
        res.append(f"{path_str}|{attrs}|{text}")
    return res

pred = Path('WordtoXmlconversion_ACS/Sample_Testing/input/115571-20260121T101648Z-3-001/115571/CHAOS_115571_original_out.xml')
gold = Path('WordtoXmlconversion_ACS/Sample_Testing/input/115571-20260121T101648Z-3-001/115571/CHAOS_115571.xml_final.xml')
pleafs = set(leafs(pred))
cleafs = set(leafs(gold))
print('pred leaf count', len(pleafs), 'gold', len(cleafs), 'matches', len(pleafs & cleafs))
extra = pleafs - cleafs
missing = cleafs - pleafs
print('extra sample count', len(extra))
for item in list(extra)[:15]:
    print(item.encode('unicode_escape').decode())
print('missing sample count', len(missing))
for item in list(missing)[:15]:
    print(item.encode('unicode_escape').decode())
