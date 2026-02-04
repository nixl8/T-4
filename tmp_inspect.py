from lxml import etree as ET
from pathlib import Path
path = Path('WordtoXmlconversion_ACS/Sample_Testing/input/115571-20260121T101648Z-3-001/115571/CHAOS_115571_original_out.xml')
parser = ET.XMLParser(recover=True, resolve_entities=False, huge_tree=True)
root = ET.parse(str(path), parser).getroot()
print('article attrs', root.attrib)
for child in root:
    print('child', child.tag, 'attrs', child.attrib)
    if child.tag.endswith('body'):
        for sec in child.findall('.//{*}section')[:3]:
            title = sec.find('{*}section-title')
            print('section title', title.text if title is not None else None)
            break
        break
