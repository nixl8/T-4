from pathlib import Path
import lxml.etree as ET
path=Path('WordtoXmlconversion_ACS/Sample_Testing/input/115571-20260121T101648Z-3-001/115571/CHAOS_115571.xml_final.xml')
parser=ET.XMLParser(recover=True,huge_tree=True)
tree=ET.parse(str(path),parser)
root=tree.getroot()
def lname(tag):
    return tag.split('}',1)[1] if isinstance(tag,str) and '}' in tag else tag
for el in root.iter():
    if isinstance(el.tag,str) and lname(el.tag)=='appendices':
        anc=[lname(a.tag) for a in el.iterancestors()]
        print('appendices ancestors',anc)
        break
