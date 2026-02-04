from pathlib import Path
text=Path('WordtoXmlconversion_ACS/ExportXml_Ext.cs').read_text(encoding='utf-8')
marker='// Ensure a minimal Elsevier structure'
pos=text.index(marker)
start=text.find('{', pos)
level=0
end=None
for i in range(start, len(text)):
    c=text[i]
    if c=='{':
        level+=1
    elif c=='}':
        level-=1
        if level==0:
            end=i
            break
if end is None:
    raise SystemExit('block not found')
line=text[:end+1].count('\n')+1
print(line)
