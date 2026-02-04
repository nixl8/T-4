from lxml import etree as ET
from pathlib import Path
path = Path("WordtoXmlconversion_ACS/Sample_Testing/input/115571-20260121T101648Z-3-001/115571/CHAOS_115571_original_out.xml")
parser = ET.XMLParser(recover=True, resolve_entities=False, huge_tree=True)
root = ET.parse(str(path), parser).getroot()
for para in root.findall('.//{http://www.elsevier.com/xml/common/dtd}para'):
    text = ''.join(para.itertext())
    if 'Definition of the normalized matrices' in text:
        print('para id', para.get('id'))
        sec = para.getparent()
        while sec is not None and not (isinstance(sec.tag,str) and sec.tag.endswith('section')):
            sec = sec.getparent()
        if sec is not None:
            title = sec.find('{http://www.elsevier.com/xml/common/dtd}section-title')
            print('section title', ''.join(title.itertext()) if title is not None else None)
        break
else:
    print('not found')
