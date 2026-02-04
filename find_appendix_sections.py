from lxml import etree as ET
from pathlib import Path
path = Path("WordtoXmlconversion_ACS/Sample_Testing/input/115571-20260121T101648Z-3-001/115571/CHAOS_115571_original_out.xml")
parser = ET.XMLParser(recover=True, resolve_entities=False, huge_tree=True)
root = ET.parse(str(path), parser).getroot()
for sec in root.findall('.//{*}section'):
    title = sec.find('{*}section-title')
    if title is not None and 'appendix' in ''.join(title.itertext()).lower():
        print('section id', sec.get('id'), 'title', ''.join(title.itertext()))
        parent_chain=[]
        cur=sec
        while cur is not None:
            parent_chain.append(cur.tag)
            cur=cur.getparent()
        print('parents', ' -> '.join(parent_chain[:4]))
        break
else:
    print('no appendix sections found')
