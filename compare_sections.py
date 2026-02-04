from lxml import etree as ET
from pathlib import Path
ns={'ce':'http://www.elsevier.com/xml/common/dtd'}
for name,label in [('gold','WordtoXmlconversion_ACS/Sample_Testing/input/115571-20260121T101648Z-3-001/115571/CHAOS_115571.xml_final.xml'),('pred','WordtoXmlconversion_ACS/Sample_Testing/input/115571-20260121T101648Z-3-001/115571/CHAOS_115571_original_out.xml')]:
    root=ET.parse(label).getroot()
    print(name)
    for sec in root.findall('.//ce:section',ns)[:10]:
        depth=0
        cur=sec
        while cur is not None and cur.tag!=root.tag:
            if isinstance(cur.tag,str) and cur.tag.endswith('section'):
                depth+=1
            cur=cur.getparent()
        title=sec.find('ce:section-title',ns)
        text=title.text if title is not None else ''
        print('  depth',depth,'title',text)
