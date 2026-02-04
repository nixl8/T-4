from pathlib import Path
import lxml.etree as ET
path=Path('WordtoXmlconversion_ACS/Sample_Testing/input/115571-20260121T101648Z-3-001/115571/CHAOS_115571.xml_final.xml')
parser=ET.XMLParser(recover=True,huge_tree=True)
tree=ET.parse(str(path),parser)
def lname(tag):
    if not isinstance(tag,str):
        return ''
    if '}' in tag:
        return tag.split('}',1)[1]
    if ':' in tag:
        return tag.split(':',1)[1]
    return tag
appendix_displays=0
body_displays=0
for display in tree.getroot().iter():
    if lname(display.tag)!='display':
        continue
    ancestors=[lname(el.tag) for el in display.iterancestors() if isinstance(el.tag,str)]
    if 'appendices' in ancestors:
        appendix_displays+=1
    elif 'sections' in ancestors:
        body_displays+=1
print('gold appendix displays',appendix_displays)
print('gold body displays',body_displays)
