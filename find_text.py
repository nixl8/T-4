from lxml import etree as ET
from pathlib import Path
path = Path("WordtoXmlconversion_ACS/Sample_Testing/input/115571-20260121T101648Z-3-001/115571/CHAOS_115571_original_out.xml")
parser = ET.XMLParser(recover=True, resolve_entities=False, huge_tree=True)
root = ET.parse(str(path), parser).getroot()
for el in root.iter():
    if isinstance(el.tag,str) and 'Definition of the normalized matrices' in ''.join(el.itertext()):
        path=[]
        cur=el
        while cur is not None:
            path.append(cur.tag if isinstance(cur.tag,str) else '_')
            cur=cur.getparent()
        print('found in', ' -> '.join(path[:5]))
        break
