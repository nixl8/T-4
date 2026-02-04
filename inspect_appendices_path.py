from lxml import etree as ET
from pathlib import Path
path = Path("WordtoXmlconversion_ACS/Sample_Testing/input/115571-20260121T101648Z-3-001/115571/CHAOS_115571.xml_final.xml")
parser = ET.XMLParser(recover=True, resolve_entities=False, huge_tree=True)
root = ET.parse(str(path), parser).getroot()
for el in root.iter():
    if isinstance(el.tag, str) and el.tag.split(':')[-1] == 'appendices':
        elem = el
        break
else:
    elem = None
print('found?', elem is not None)
if elem is not None:
    path=[]
    cur=elem
    while cur is not None:
        tag = cur.tag if isinstance(cur.tag,str) else '_'
        path.append(tag)
        cur = cur.getparent()
    print('path', ' -> '.join(reversed(path)))
    print('child sections', len(elem.findall('.//section')))
