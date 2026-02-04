from pathlib import Path
import lxml.etree as ET
path=Path('WordtoXmlconversion_ACS/Sample_Testing/input/115571-20260121T101648Z-3-001/115571/CHAOS_115571.xml_final.xml')
parser=ET.XMLParser(recover=True,huge_tree=True)
tree=ET.parse(str(path),parser)
root=tree.getroot()
for el in root.iter():
    if isinstance(el.tag,str) and el.tag.endswith('appendices'):
        ancestors=[]
        cur=el.getparent()
        while cur is not None:
            ancestors.append(cur.tag)
            cur=cur.getparent()
        print('appendices ancestors',ancestors)
        break
