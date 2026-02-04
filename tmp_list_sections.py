import re
from lxml import etree as ET
path='WordtoXmlconversion_ACS/Sample_Testing/input/115571-20260121T101648Z-3-001/115571/CHAOS_115571_original_out.xml'
root=ET.parse(path).getroot()
ns={'ce':'http://www.elsevier.com/xml/common/dtd'}
sections=root.xpath('/article/body/ce:sections/ce:section', namespaces=ns)
print('sections from absolute path', len(sections))
for idx,sec in enumerate(sections):
    title=''.join(sec.xpath('./ce:section-title//text()', namespaces=ns)).strip()
    print(idx, title)
