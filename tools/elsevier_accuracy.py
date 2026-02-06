import argparse
import os
import re
import subprocess
import sys
import zipfile
from pathlib import Path
import difflib
from collections import Counter

try:
    if sys.stdout.encoding and sys.stdout.encoding.lower() != "utf-8":
        sys.stdout.reconfigure(encoding="utf-8")
except Exception:
    pass

try:
    import lxml.etree as ET
except Exception as exc:
    print(f"ERROR: lxml is required: {exc}")
    sys.exit(2)


def localname(tag: str) -> str:
    if not isinstance(tag, str):
        return ""
    if tag.startswith("{"):
        return tag.split("}", 1)[1]
    if ":" in tag:
        return tag.split(":", 1)[1]
    return tag


def normalize_text(text: str) -> str:
    if text is None:
        return ""
    return " ".join(text.split())


def is_math_node(el: ET._Element) -> bool:
    if not isinstance(el.tag, str):
        return False
    if localname(el.tag) == "math":
        return True
    ns = ""
    if el.tag.startswith("{"):
        ns = el.tag.split("}", 1)[0].lstrip("{")
    return "MathML" in ns


def is_in_math(el: ET._Element) -> bool:
    cur = el
    while cur is not None:
        if is_math_node(cur):
            return True
        cur = cur.getparent()
    return False

def is_in_ignored(el: ET._Element, ignore_math: bool, ignore_floats: bool, ignore_tail: bool, ignore_lists: bool) -> bool:
    cur = el
    while cur is not None:
        if ignore_math and is_math_node(cur):
            return True
        if isinstance(cur.tag, str):
            name = localname(cur.tag)
            if ignore_floats and name == "floats":
                return True
            if ignore_tail and name == "tail":
                return True
            if ignore_lists and name in {"list", "list-item", "label"}:
                return True
        cur = cur.getparent()
    return False


def leaf_fingerprints(xml_path: Path, ignore_math: bool, ignore_floats: bool, ignore_tail: bool, ignore_lists: bool) -> list[str]:
    parser = ET.XMLParser(recover=True, resolve_entities=False, huge_tree=True)
    tree = ET.parse(str(xml_path), parser)
    root = tree.getroot()
    items = []
    for el in root.iter():
        if not isinstance(el.tag, str):
            continue
        # Leaf elements only (ignore comment/PI children)
        has_element_child = any(isinstance(child.tag, str) for child in el)
        if has_element_child:
            continue
        if is_in_ignored(el, ignore_math=ignore_math, ignore_floats=ignore_floats, ignore_tail=ignore_tail, ignore_lists=ignore_lists):
            continue
        path_parts = []
        cur = el
        while cur is not None:
            name = localname(cur.tag)
            if not name:
                name = "_"
            path_parts.append(name)
            cur = cur.getparent()
        path = "/".join(reversed(path_parts))
        text = normalize_text(ET.tostring(el, method="text", encoding=str))
        if el.attrib:
            attrs = []
            for k, v in sorted(el.attrib.items()):
                attrs.append(f"{localname(k)}={normalize_text(v)}")
            attr_str = "|".join(attrs)
        else:
            attr_str = ""
        items.append(f"{path}|{attr_str}|{text}")
    return items


def decode_fingerprint(fingerprint: str) -> tuple[str, str, str]:
    parts = fingerprint.split("|", 2)
    while len(parts) < 3:
        parts.append("")
    return parts[0], parts[1], parts[2]


def summarize_differences(label: str, counter: Counter, limit: int) -> list[str]:
    lines = []
    if not counter:
        lines.append(f"    {label}: none")
        return lines

    lines.append(f"    {label}: {sum(counter.values())} leaf nodes across {len(counter)} unique paths")
    for fingerprint, count in counter.most_common(limit):
        path, attrs, text = decode_fingerprint(fingerprint)
        attrs_str = f" [{attrs}]" if attrs else ""
        text_snippet = (text[:60] + "...") if len(text) > 60 else text
        lines.append(f"      {count:>4}x {path}{attrs_str} --> {text_snippet}")
    return lines


def accuracy_score(pred_xml: Path, gold_xml: Path, ignore_math: bool, ignore_floats: bool, ignore_tail: bool, ignore_lists: bool) -> dict:
    pred = leaf_fingerprints(pred_xml, ignore_math=ignore_math, ignore_floats=ignore_floats, ignore_tail=ignore_tail, ignore_lists=ignore_lists)
    gold = leaf_fingerprints(gold_xml, ignore_math=ignore_math, ignore_floats=ignore_floats, ignore_tail=ignore_tail, ignore_lists=ignore_lists)

    pred_counter = Counter(pred)
    gold_counter = Counter(gold)
    pred_set = set(pred_counter)
    gold_set = set(gold_counter)

    matches = len(pred_set & gold_set)
    struct_precision = matches / len(pred_set) if pred_set else 0.0
    struct_recall = matches / len(gold_set) if gold_set else 0.0
    struct_f1 = (2 * struct_precision * struct_recall / (struct_precision + struct_recall)) if (struct_precision + struct_recall) else 0.0

    # Text-only similarity (ignores tag structure)
    pred_text = normalize_text(extract_text(pred_xml, ignore_math=ignore_math, ignore_floats=ignore_floats, ignore_tail=ignore_tail, ignore_lists=ignore_lists))
    gold_text = normalize_text(extract_text(gold_xml, ignore_math=ignore_math, ignore_floats=ignore_floats, ignore_tail=ignore_tail, ignore_lists=ignore_lists))
    text_similarity = difflib.SequenceMatcher(None, pred_text, gold_text).ratio()

    # Token-level F1 on text content (ignores tag structure)
    pred_tokens = tokenize(pred_text)
    gold_tokens = tokenize(gold_text)
    pred_counts = Counter(pred_tokens)
    gold_counts = Counter(gold_tokens)
    common = sum((pred_counts & gold_counts).values())
    text_precision = common / sum(pred_counts.values()) if pred_counts else 0.0
    text_recall = common / sum(gold_counts.values()) if gold_counts else 0.0
    text_f1 = (2 * text_precision * text_recall / (text_precision + text_recall)) if (text_precision + text_recall) else 0.0

    return {
        "matches": matches,
        "pred": len(pred_set),
        "gold": len(gold_set),
        "precision": struct_precision,
        "recall": struct_recall,
        "f1": struct_f1,
        "text_similarity": text_similarity,
        "text_f1": text_f1,
        "pred_counter": pred_counter,
        "gold_counter": gold_counter,
    }


def extract_text(xml_path: Path, ignore_math: bool, ignore_floats: bool, ignore_tail: bool, ignore_lists: bool) -> str:
    parser = ET.XMLParser(recover=True, resolve_entities=False, huge_tree=True)
    tree = ET.parse(str(xml_path), parser)
    root = tree.getroot()
    parts = []
    for text_node in root.xpath("//text()"):
        if not text_node:
            continue
        parent = text_node.getparent()
        if parent is None:
            continue
        if not isinstance(parent.tag, str):
            parent = parent.getparent()
        if parent is None:
            continue
        if is_in_ignored(parent, ignore_math=ignore_math, ignore_floats=ignore_floats, ignore_tail=ignore_tail, ignore_lists=ignore_lists):
            continue
        parts.append(str(text_node))
    return "".join(parts)

STOP_TOKENS = {
    "math", "text", "missing", "mergeformat", "seq", "mteqn", "macrobutton", "mtplaceref", "arabic",
    "ref", "figure", "ins", "del", "query", "spice3g", "boolean", "replies", "yes", "no", "para",
    "ce", "id", "name", "type", "please", "your", "names"
}

def tokenize(text: str) -> list[str]:
    if not text:
        return []
    tokens = re.findall(r"[a-z0-9]+", text.lower())
    return [t for t in tokens if len(t) >= 2 and not t.isdigit() and t not in STOP_TOKENS]

def find_first(patterns, root: Path) -> Path | None:
    for pattern in patterns:
        matches = list(root.glob(pattern))
        if matches:
            return matches[0]
    return None


def guess_id_from_name(name: str) -> str:
    m = re.search(r"(\d{4,})", name)
    return m.group(1) if m else "0"


def build_zip(zip_path: Path, docx: Path, meta_xml: Path | None) -> None:
    if zip_path.exists():
        zip_path.unlink()
    with zipfile.ZipFile(zip_path, "w", compression=zipfile.ZIP_DEFLATED) as zf:
        zf.write(docx, arcname=docx.name)
        if meta_xml is not None:
            zf.write(meta_xml, arcname=meta_xml.name)


def run_conversion(exe: Path, zip_path: Path, journal_id: str, article_id: str, workflow: str, project: str) -> None:
    dll = exe.with_suffix(".dll")
    if dll.exists():
        cmd = ["dotnet", str(dll), str(zip_path), journal_id, article_id, workflow, project]
    else:
        cmd = [str(exe), str(zip_path), journal_id, article_id, workflow, project]
    result = subprocess.run(cmd, capture_output=True, text=True)
    debug_appendix = os.environ.get("APPENDIX_DEBUG")
    if debug_appendix and debug_appendix.strip():
        stdout = (result.stdout or "").strip()
        stderr = (result.stderr or "").strip()
        if stdout:
            print(stdout)
        if stderr:
            print(stderr, file=sys.stderr)
    if result.returncode != 0:
        raise RuntimeError(
            "Conversion failed.\n"
            f"Command: {' '.join(cmd)}\n"
            f"stdout: {result.stdout}\n"
            f"stderr: {result.stderr}"
        )

def parse_dtd_name(xml_path: Path) -> str | None:
    try:
        text = xml_path.read_text(encoding="utf-8", errors="ignore")
    except Exception:
        return None
    m = re.search(r'<!DOCTYPE\\s+[^>]*...\\s+[\"\\\']([^\"\\\']+\\.dtd)[\"\\\']', text, re.IGNORECASE)
    if not m:
        return None
    return Path(m.group(1)).name

def run_dtd_validation(validator: Path, dtd_root: Path, xml_path: Path) -> tuple[str, int, str]:
    dtd_name = parse_dtd_name(xml_path) or "art560.dtd"
    dtd_dir = dtd_root / dtd_name.replace(".dtd", "").lower()
    dtd_file = dtd_dir / dtd_name
    if not dtd_file.exists():
        return ("SKIP", 0, f"DTD not found: {dtd_file}")

    if validator.name.lower().startswith("xmlvalid"):
        cmd = [str(validator), "-n", f"--dtd={dtd_file}", str(xml_path)]
    else:
        cmd = [str(validator), "--noout", "--dtdvalid", str(dtd_file), "--path", str(dtd_dir), str(xml_path)]
    result = subprocess.run(cmd, capture_output=True, text=True)
    output = "\n".join([result.stdout or "", result.stderr or ""]).strip()
    lines = [line for line in output.splitlines() if line.strip()]
    error_count = len(lines)
    if result.returncode == 0:
        return ("PASS", 0, "")
    return ("FAIL", error_count, lines[0] if lines else "DTD validation failed")


def main() -> int:
    parser = argparse.ArgumentParser(description="Run Elsevier conversion and compute XML accuracy.")
    parser.add_argument("--input-root", default="", help="Root folder containing input subfolders")
    parser.add_argument("--exe", default="", help="Path to WordtoXmlconversion_ACS.exe (required unless --no-convert)")
    parser.add_argument("--project", default="Elsevier_Conversion", help="Project name")
    parser.add_argument("--workflow", default="ed", help="Workflow value")
    parser.add_argument("--xmllint", default="", help="Optional path to xmllint.exe")
    parser.add_argument("--dtd-root", default="", help="Optional path to DTD root folder")
    parser.add_argument("--show-mismatches", action="store_true", help="Print per-sample structural mismatches")
    parser.add_argument("--include-math", action="store_true", help="Include MathML in similarity scoring")
    parser.add_argument("--include-floats", action="store_true", help="Include floats/figures/tables in similarity scoring")
    parser.add_argument("--include-tail", action="store_true", help="Include tail/bibliography in similarity scoring")
    parser.add_argument("--ignore-lists", action="store_true", help="Ignore list labels/items in similarity scoring")
    parser.add_argument("--mismatch-limit", type=int, default=15, help="Max unique mismatch paths to print per bucket")
    parser.add_argument("--no-convert", action="store_true", help="Skip conversion and compare existing output XMLs")
    parser.add_argument("--pipe-format", action="store_true", help="Print summary in 'Docx | Sim | Struct | Matches' format")
    args = parser.parse_args()

    repo_root = Path(__file__).resolve().parents[1]
    input_root = Path(args.input_root) if args.input_root else None
    exe = Path(args.exe) if args.exe else None
    xmlvalid = repo_root / "WordtoXmlconversion_ACS" / "Supporting_files" / "Parser" / "xmlvalid.exe"
    xmllint = Path(args.xmllint) if args.xmllint else repo_root / "WordtoXmlconversion_ACS" / "Supporting_files" / "Parser" / "Xmllint" / "xmllint.exe"
    validator = xmlvalid if xmlvalid.exists() else xmllint
    dtd_root = Path(args.dtd_root) if args.dtd_root else repo_root / "WordtoXmlconversion_ACS" / "Supporting_files" / "DTD"

    if input_root is None:
        candidates = [
            repo_root / "Sample_Testing" / "custom_input",
            repo_root / "Sample_Testing" / "input",
            repo_root / "WordtoXmlconversion_ACS" / "Sample_Testing" / "custom_input",
            repo_root / "WordtoXmlconversion_ACS" / "Sample_Testing" / "input",
            repo_root / "sample_testing.custom_input",
        ]
        input_root = next((c for c in candidates if c.exists()), None)
        if input_root is None:
            print("ERROR: --input-root not provided and no default sample folder found.")
            return 2
    if not input_root.exists():
        print(f"ERROR: input root not found: {input_root}")
        return 2

    if not args.no_convert:
        if not exe or not exe.exists():
            print(f"ERROR: exe not found: {exe}")
            return 2
    if not validator.exists():
        print(f"WARNING: validator not found: {validator}")
    if not dtd_root.exists():
        print(f"WARNING: DTD root not found: {dtd_root}")

    def collect_samples(root: Path) -> list[Path]:
        samples: list[Path] = []
        if not root.exists():
            return samples

        def has_direct_samples(folder: Path) -> bool:
            has_docx = bool(list(folder.glob("*.docx")))
            has_gold = bool(list(folder.glob("*_xml_final.xml"))) or bool(list(folder.glob("*final.xml")))
            return has_docx and has_gold

        def walk(folder: Path) -> None:
            if has_direct_samples(folder):
                samples.append(folder)
                return
            for sub in sorted([p for p in folder.iterdir() if p.is_dir()]):
                walk(sub)

        if root.is_dir():
            walk(root)
        return samples

    results = []
    for sub in collect_samples(input_root):
        docx = find_first(["**/*.docx"], sub)
        meta = find_first(["**/*_meta_final.xml", "**/*.xml"], sub)
        gold = find_first(["**/*_xml_final.xml", "**/*final.xml"], sub)

        if not docx or not gold:
            print(f"SKIP: {sub} (docx or gold xml not found)")
            continue

        zip_path = docx.parent / f"{docx.stem}.zip"
        if not args.no_convert:
            build_zip(zip_path, docx, meta)

            article_id = guess_id_from_name(docx.name)
            journal_id = article_id

            run_conversion(exe, zip_path, journal_id, article_id, args.workflow, args.project)

        pred_xml = docx.parent / f"{docx.stem}_out.xml"
        if not pred_xml.exists():
            fallback_out = find_first(["**/*_out.xml"], docx.parent)
            if fallback_out and fallback_out.exists():
                pred_xml = fallback_out
            else:
                alt_pred = docx.parent / f"{docx.stem}_one.xml"
                if alt_pred.exists():
                    pred_xml = alt_pred
                else:
                    fallback_pred = find_first(["**/*_one.xml"], docx.parent)
                    if fallback_pred and fallback_pred.exists():
                        pred_xml = fallback_pred
                    else:
                        print(f"ERROR: output not found: {pred_xml}")
                        continue

        ignore_math = not args.include_math
        ignore_floats = not args.include_floats
        ignore_tail = not args.include_tail
        ignore_lists = args.ignore_lists
        score = accuracy_score(pred_xml, gold, ignore_math=ignore_math, ignore_floats=ignore_floats, ignore_tail=ignore_tail, ignore_lists=ignore_lists)
        if validator.exists() and dtd_root.exists():
            v_status, v_errors, v_note = run_dtd_validation(validator, dtd_root, pred_xml)
        else:
            v_status, v_errors, v_note = ("SKIP", 0, "validator/DTD not available")
        results.append((sub.name, docx.name, gold.name, pred_xml.name, score, v_status, v_errors, v_note, ignore_math, ignore_floats, ignore_tail, ignore_lists))

    if not results:
        print("No results.")
        return 1

    if args.pipe_format:
        print("Docx                              | Sim: Similarity(%)   | Struct: StructF1(%)    | Matches: Matches/Gold")
        for folder, docx_name, gold_name, pred_name, score, v_status, v_errors, v_note, ignore_math, ignore_floats, ignore_tail, ignore_lists in results:
            print(
                f"{docx_name:<33} | Sim: {score['text_f1']*100:6.2f} %       | Struct: {score['f1']*100:6.2f} %       | Matches: {score['matches']}/{score['gold']}"
            )
            if args.show_mismatches:
                missing_counter = score["gold_counter"] - score["pred_counter"]
                extra_counter = score["pred_counter"] - score["gold_counter"]
                limit = max(1, args.mismatch_limit)
                for line in summarize_differences("Missing vs gold", missing_counter, limit):
                    print(line)
                for line in summarize_differences("Extra vs gold", extra_counter, limit):
                    print(line)
        return 0

    print("Folder\tDocx\tGoldXml\tPredXml\tTextF1(%)\tTextSim(%)\tStructF1(%)\tSimilarity(%)\tDTD\tDTDErrors\tMatches\tPred\tGold")
    for folder, docx_name, gold_name, pred_name, score, v_status, v_errors, v_note, ignore_math, ignore_floats, ignore_tail, ignore_lists in results:
        similarity = score["text_f1"] * 100.0
        print(
            f"{folder}	{docx_name}	{gold_name}	{pred_name}	"
            f"{score['text_f1']*100:.2f}	{score['text_similarity']*100:.2f}	{score['f1']*100:.2f}	"
            f"{similarity:.2f}	{v_status}	{v_errors}	{score['matches']}	{score['pred']}	{score['gold']}"
        )
        if v_note and v_status in ("FAIL", "SKIP"):
            print(f"  DTD note: {v_note}")
        if args.show_mismatches:
            missing_counter = score["gold_counter"] - score["pred_counter"]
            extra_counter = score["pred_counter"] - score["gold_counter"]
            limit = max(1, args.mismatch_limit)
            for line in summarize_differences("Missing vs gold", missing_counter, limit):
                print(line)
            for line in summarize_differences("Extra vs gold", extra_counter, limit):
                print(line)

    return 0


if __name__ == "__main__":
    raise SystemExit(main())
