from lxml import etree as ET
from pathlib import Path
path=Path('WordtoXmlconversion_ACS/Sample_Testing/input/115571-20260121T101648Z-3-001/115571/CHAOS_115571_original_out.xml')
root=ET.parse(path, ET.XMLParser(recover=True, resolve_entities=False, huge_tree=True)).getroot()
ns={'ce':'http://www.elsevier.com/xml/common/dtd','mml':'http://www.w3.org/1998/Math/MathML'}
sections=root.findall('.//ce:sections/ce:section', ns)
for i,sec in enumerate(sections):
    title_el=sec.find('ce:section-title', ns)
    title=''.join(title_el.itertext()).strip() if title_el is not None else f'<untitled {i}>'
    math_count=len(sec.findall('.//mml:math', ns))
    display_count=len(sec.findall('.//ce:display', ns))
    para_count=len(sec.findall('.//ce:para', ns))
    print(f"{i:02d}: {title!r} math={math_count} display={display_count} para={para_count}")
