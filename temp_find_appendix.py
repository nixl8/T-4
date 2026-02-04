from pathlib import Path
import lxml.etree as ET
pred_path=Path(r"WordtoXmlconversion_ACS/Sample_Testing/input/115571-20260121T101648Z-3-001/115571/CHAOS_115571_original_out.xml")
parser=ET.XMLParser(recover=True,huge_tree=True)
tree=ET.parse(str(pred_path),parser)
ns={'ce':'http://www.elsevier.com/xml/common/dtd'}
results=[]
for section in tree.xpath('.//ce:body//ce:sections/ce:section',namespaces=ns):
    title=section.find('{http://www.elsevier.com/xml/common/dtd}section-title')
    title_text=(title.text or '').strip() if title is not None else '(no title)'
    for para in section.findall('{http://www.elsevier.com/xml/common/dtd}para'):
        text=''.join(para.itertext())
        if 'Appendix' in text:
            results.append((title_text, text.strip()))

print('paragraphs containing "Appendix" in body sections:',len(results))
for title,text in results[:8]:
    print('SECTION:',title)
    print('TEXT:',text[:150])
    print('---')
