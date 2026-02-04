from lxml import etree as ET
from pathlib import Path
path = Path("WordtoXmlconversion_ACS/Sample_Testing/input/115571-20260121T101648Z-3-001/115571/CHAOS_115571.xml_final.xml")
parser = ET.XMLParser(recover=True, resolve_entities=False, huge_tree=True)
root = ET.parse(str(path), parser).getroot()
count = 0
for el in root.iter():
    if isinstance(el.tag, str) and el.tag.split(':')[-1] == 'appendices':
        count += 1
print('appendices count', count)
