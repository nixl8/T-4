from lxml import etree as ET
from pathlib import Path
path = Path("WordtoXmlconversion_ACS/Sample_Testing/input/115571-20260121T101648Z-3-001/115571/CHAOS_115571.xml_final.xml")
parser = ET.XMLParser(recover=True, resolve_entities=False, huge_tree=True)
root = ET.parse(str(path), parser).getroot()
appendices = None
for el in root.iter():
    if isinstance(el.tag, str) and el.tag.split(':')[-1] == 'appendices':
        appendices = el
        break
if appendices is None:
    print('no appendices')
else:
    for child in appendices:
        print('child tag', child.tag)
        title = child.find('.//section-title')
        if title is not None:
            print(' title:', ''.join(title.itertext())[:80])
        paras = child.findall('.//para')
        print(' paras', len(paras))
        break
