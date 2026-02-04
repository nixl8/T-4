from lxml import etree as ET
from pathlib import Path
path = Path('WordtoXmlconversion_ACS/Sample_Testing/input/115571-20260121T101648Z-3-001/115571/CHAOS_115571_original_out.xml')
parser = ET.XMLParser(recover=True, resolve_entities=False, huge_tree=True)
root = ET.parse(str(path), parser).getroot()
app = root.find('.//{*}appendices')
print('appendices found?', app is not None)
if app is not None:
    print('appendix children', len(app.findall('.//{*}section')))
