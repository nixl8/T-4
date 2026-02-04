import re
from lxml import etree as ET
path='WordtoXmlconversion_ACS/Sample_Testing/input/115571-20260121T101648Z-3-001/115571/CHAOS_115571_original_out.xml'
root=ET.parse(path).getroot()
ns={'ce':'http://www.elsevier.com/xml/common/dtd'}
sections=root.xpath('//ce:sections/ce:section', namespaces=ns)
print('total sections', len(sections))

def extract_title(section):
    title=section.xpath('./ce:section-title', namespaces=ns)
    if not title:
        return ''
    text=''.join(title[0].itertext())
    return re.sub(r'\s+',' ',text or '').strip()

def looks_like_numeric_heading(value):
    if not value.strip():
        return False
    compact=re.sub(r'\s+','',value)
    if not compact:
        return False
    if re.match(r'^(?:[\-\u2212])?\d+[A-Za-z ]*$', compact):
        return True
    if re.match(r'^\d{1,3}(\.\d+)*$', compact):
        return True
    return False

def section_looks_math(section):
    mml_ns='http://www.w3.org/1998/Math/MathML'
    math_nodes=len(section.xpath('.//*[namespace-uri()="%s"]' % mml_ns))
    display_nodes=len(section.xpath('.//*[local-name()="display"]'))
    para_nodes=len(section.xpath('.//*[local-name()="para" and namespace-uri()="%s"]' % ns['ce']))
    list_nodes=len(section.xpath('.//*[local-name()="list" and namespace-uri()="%s"]' % ns['ce']))
    has_mtable=bool(section.xpath('.//*[local-name()="mtable"]'))
    math_heavy = math_nodes >= 6 and math_nodes >= max(4, para_nodes)
    display_heavy = display_nodes >= 3 and display_nodes >= list_nodes
    return math_heavy or (display_heavy and has_mtable)

def is_likely_appendix(section, index, total):
    title = extract_title(section)
    if not title.strip():
        return True
    if re.search(r'\b(appendix|supplement|derivation|proof)\b', title, re.I):
        return True
    trimmed=title.strip()
    if re.match(r'^-?\s*\d', trimmed):
        return True
    if re.match(r'^[\s\-\u2013\u2014\d\.\(\)]+$', trimmed):
        return True
    letter_count=len(re.findall(r'[A-Za-z]', trimmed))
    digit_count=len(re.findall(r'\d', trimmed))
    if digit_count>0 and letter_count <=3:
        return True
    near_end = index >= max(0, total - min(6, total))
    if near_end and re.match(r'^(?:[A-Z](?:\.\d+)?|\d+[A-Z])(?:[\.\)\-]\s*|\s+)[A-Za-z0-9]', trimmed):
        return True
    if looks_like_numeric_heading(trimmed) or section_looks_math(section):
        return True
    return False

appendix_indices=[]
total=len(sections)
for idx,sec in enumerate(sections):
    if is_likely_appendix(sec, idx, total):
        appendix_indices.append(idx)
print('likely indices', appendix_indices)

def collect_trailing():
    block_start=-1
    block_end=-1
    tail_skip_budget=max(2, min(4, total//4))
    guard_re=re.compile(r'\b(conclusion|acknowledg|reference|bibliograph|nomenclat|abbreviat)\b', re.I)
    for i in range(total-1, -1, -1):
        title=extract_title(sections[i])
        if block_end<0 and guard_re.search(title or '') and tail_skip_budget>0:
            tail_skip_budget-=1
            continue
        if is_likely_appendix(sections[i], i, total):
            if block_end<0:
                block_end=i
            block_start=i
        elif block_end>=0:
            break
    if block_start <= 0 or block_end < block_start:
        return []
    if block_end-block_start+1 <2:
        cand=sections[block_start]
        title=extract_title(cand)
        if not (re.search(r'\bappendix\b', title or '', re.I) or section_looks_math(cand)):
            if title and re.search(r'[A-Za-z]{4,}', title):
                return []
    return list(range(block_start, block_end+1))

print('trailing block', collect_trailing())
