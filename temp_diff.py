from pathlib import Path
from collections import Counter
import re
from lxml import etree as ET

def norm_tag(tag):
    return re.sub(r'^{[^}]+}', '', tag)

def leafs(path):
    tree = ET.parse(str(path))
    res = []
    for el in tree.iter():
        if len(el):
            continue
        if not isinstance(el.tag, str):
            continue
        cur = el
        parts = []
        while cur is not None:
            parts.append(norm_tag(cur.tag))
            cur = cur.getparent()
        p = " /\.join(reversed(parts))
