from pathlib import Path
import lxml.etree as ET, sys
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
appendices=[el for el in tree.getroot().iter() if lname(el.tag)=='appendices']
if appendices:
    first=appendices[0]
    section=None
    for sec in first:
        if lname(sec.tag)=='section':
            section=sec
            break
    if section is not None:
        sys.stdout.buffer.write(ET.tostring(section,encoding='utf-8',pretty_print=True)[:1000])
