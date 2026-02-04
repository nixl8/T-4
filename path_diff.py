from pathlib import Path
from lxml import etree as ET
from collections import Counter

def iter_leaf_paths(path):
    parser = ET.XMLParser(recover=True, resolve_entities=False, huge_tree=True)
    tree = ET.parse(str(path), parser)
    root = tree.getroot()
    for el in root.iter():
        if len(el) != 0 or not isinstance(el.tag, str):
            continue
        parts = []
        cur = el
        while cur is not None:
            name = cur.tag if isinstance(cur.tag, str) else "_"
            if name.startswith('{'):
                name = name.split('}', 1)[1]
            elif ':' in name:
                name = name.split(':', 1)[1]
            parts.append(name)
            cur = cur.getparent()
        yield "/".join(reversed(parts))

def summarize(pred_path, gold_path, limit=20):
    pred_paths = Counter(iter_leaf_paths(pred_path))
    gold_paths = Counter(iter_leaf_paths(gold_path))
    extra = pred_paths - gold_paths
    missing = gold_paths - pred_paths
    print('Top extra paths:')
    for path, count in extra.most_common(limit):
        print(f"  {count:4d}  {path}")
    print('\nTop missing paths:')
    for path, count in missing.most_common(limit):
        print(f"  {count:4d}  {path}")

summarize(
    Path('WordtoXmlconversion_ACS/Sample_Testing/input/115571-20260121T101648Z-3-001/115571/CHAOS_115571_original_out.xml'),
    Path('WordtoXmlconversion_ACS/Sample_Testing/input/115571-20260121T101648Z-3-001/115571/CHAOS_115571.xml_final.xml')
)
