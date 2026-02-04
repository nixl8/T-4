from lxml import etree as ET
from pathlib import Path
path = Path("WordtoXmlconversion_ACS/Sample_Testing/input/115571-20260121T101648Z-3-001/115571/CHAOS_115571_original_out.xml")
parser = ET.XMLParser(recover=True, resolve_entities=False, huge_tree=True)
root = ET.parse(str(path), parser).getroot()
ns={'ce':'http://www.elsevier.com/xml/common/dtd'}
for sec in root.findall('.//ce:sections/ce:section', ns):
    title = sec.find('ce:section-title', ns)
    text = ''.join(title.itertext()) if title is not None else '<no title>'
    print(text)
