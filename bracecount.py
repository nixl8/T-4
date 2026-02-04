import pathlib
text = pathlib.Path('WordtoXmlconversion_ACS/ExportXml_Ext.cs').read_text(encoding='utf-8')
count = 0
for idx, line in enumerate(text.splitlines(), 1):
    count += line.count('{')
    count -= line.count('}')
    if idx % 1000 == 0:
        print(idx, count)
print('final', count)
