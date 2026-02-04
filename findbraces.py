import pathlib
text = pathlib.Path('WordtoXmlconversion_ACS/ExportXml_Ext.cs').read_text(encoding='utf-8')
stack = []
for idx, line in enumerate(text.splitlines(), 1):
    for pos, char in enumerate(line):
        if char == '{':
            stack.append((idx, pos))
        elif char == '}':
            if stack:
                stack.pop()
            else:
                print('extra closing brace at', idx)
if stack:
    print('Unmatched opening braces:')
    for entry in stack[-10:]:
        print(entry)
