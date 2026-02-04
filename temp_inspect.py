from pathlib import Path
import lxml.etree as ET, sys
pred=Path('WordtoXmlconversion_ACS/Sample_Testing/input/115571-20260121T101648Z-3-001/115571/CHAOS_115571_original_out.xml')
parser=ET.XMLParser(recover=True,huge_tree=True)
tree=ET.parse(str(pred),parser)
ns={'ce':'http://www.elsevier.com/xml/common/dtd'}
sections=tree.xpath('.//ce:sections/ce:section',namespaces=ns)
for sec in sections:
    title=sec.findtext('{http://www.elsevier.com/xml/common/dtd}section-title')
    if title=='Equations of swing phase':
        for child in sec:
            name=child.tag.split('}',1)[-1] if isinstance(child.tag,str) and '}' in child.tag else child.tag
            snippet=''.join(child.itertext())[:80]
            sys.stdout.buffer.write(f"{name}: {snippet}\n".encode('utf-8',errors='ignore'))
        break
