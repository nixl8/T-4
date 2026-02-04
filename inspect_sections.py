from lxml import etree as ET
from pathlib import Path
path = Path("WordtoXmlconversion_ACS/Sample_Testing/input/115571-20260121T101648Z-3-001/115571/CHAOS_115571_original_out.xml")
parser = ET.XMLParser(recover=True, resolve_entities=False, huge_tree=True)
root = ET.parse(str(path), parser).getroot()
sections = root.find('.//{http://www.elsevier.com/xml/common/dtd}sections')
print('sections children', len(list(sections)))
for sec in sections.findall('{http://www.elsevier.com/xml/common/dtd}section'):
    title = sec.find('{http://www.elsevier.com/xml/common/dtd}section-title')
    if title is not None:
        text = ''.join(title.itertext())
    else:
        text = ''
    if 'appendix' in text.lower():
        print('found title', text)
        break
else:
    print('no appendix sections')
