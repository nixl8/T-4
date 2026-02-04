using DocumentFormat.OpenXml.Math;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Xml;
using System.Xml.Linq;
using System.Xml.XPath;
using System.Xml.Xsl;
using static WordtoXmlconversion.Program;

namespace WordtoXmlconversion
{
    public class WordML
    {
        enum StyleType { character, paragraph, table }

        XDocument _doc = null;
        XmlNamespaceManager _nsm = null;

        XElement _defaultPPr = null;
        XElement _defaultRPr = null;

        XslCompiledTransform _transformMathML = null;
        XslCompiledTransform _transformOOML = null;

        static XNamespace _a = "http://schemas.openxmlformats.org/drawingml/2006/main";

        static XNamespace _m = "http://schemas.openxmlformats.org/officeDocument/2006/math";
        static XNamespace _mc = "http://schemas.openxmlformats.org/markup-compatibility/2006";
        static XNamespace _o = "urn:schemas-microsoft-com:office:office";
        static XNamespace _r = "http://schemas.openxmlformats.org/officeDocument/2006/relationships";
        static XNamespace _v = "urn:schemas-microsoft-com:vml";
        static XNamespace _w = "http://schemas.openxmlformats.org/wordprocessingml/2006/main";
        static XNamespace _w10 = "urn:schemas-microsoft-com:office:word";
        static XNamespace _w14 = "http://schemas.microsoft.com/office/word/2010/wordml";
        static XNamespace _wne = "http://schemas.microsoft.com/office/word/2006/wordml";
        static XNamespace _wp = "http://schemas.openxmlformats.org/drawingml/2006/wordprocessingDrawing";
        static XNamespace _wp14 = "http://schemas.microsoft.com/office/word/2010/wordprocessingDrawing";
        static XNamespace _wpc = "http://schemas.microsoft.com/office/word/2010/wordprocessingCanvas";
        static XNamespace _wpg = "http://schemas.microsoft.com/office/word/2010/wordprocessingGroup";
        static XNamespace _wpi = "http://schemas.microsoft.com/office/word/2010/wordprocessingInk";
        static XNamespace _wps = "http://schemas.microsoft.com/office/word/2010/wordprocessingShape";

        static XNamespace _mml = "http://www.w3.org/1998/Math/MathML";
        static XNamespace _relation = "http://schemas.openxmlformats.org/package/2006/relationships";
        static XNamespace _pkg = "http://schemas.microsoft.com/office/2006/xmlPackage";

        Dictionary<string, XElement> _styles = null;

        Dictionary<string, string> _bmToStyle = null;
        Dictionary<string, string> _paraStyleToStyle = null;
        Dictionary<string, string> _charStyleToStyle = null;
        Dictionary<string, string> _bmToCharStyle = null;
        Dictionary<string, string> _HyperlinkToCharStyle = null;


        string[] content = new string[] { "w:document", "w:footnotes", "w:endnotes", "w:comments" };

        //string _Key = string.Empty;
        //public string Argument
        //{
        //    set { this._Key = value; }
        //}

        Dictionary<string, string> _fontFamily = new Dictionary<string, string>();
        public Dictionary<string, string> FontFamily
        {
            get { return this._fontFamily; }
        }

        List<string> _fontsToCheck = new List<string>();
        public List<string> FontsToCheck
        {
            get { return this._fontsToCheck; }
        }

        List<string> _listStyle = new List<string>();
        public List<string> ListStyle
        {
            get { return this._listStyle; }
        }
        WordtoXmlconversion.JobInfo _pathInfo = null;
        public WordML(ref WordtoXmlconversion.JobInfo pathInfo)
        {
            _pathInfo = pathInfo;
            this._nsm = new XmlNamespaceManager(new NameTable());

            this._nsm.AddNamespace("m", WordML._m.NamespaceName);
            this._nsm.AddNamespace("mc", WordML._mc.NamespaceName);
            this._nsm.AddNamespace("o", WordML._o.NamespaceName);
            this._nsm.AddNamespace("r", WordML._r.NamespaceName);
            this._nsm.AddNamespace("v", WordML._v.NamespaceName);
            this._nsm.AddNamespace("w", WordML._w.NamespaceName);
            this._nsm.AddNamespace("w10", WordML._w10.NamespaceName);
            this._nsm.AddNamespace("w14", WordML._w14.NamespaceName);
            this._nsm.AddNamespace("wne", WordML._wne.NamespaceName);
            this._nsm.AddNamespace("wp", WordML._wp.NamespaceName);
            this._nsm.AddNamespace("wp14", WordML._wp14.NamespaceName);
            this._nsm.AddNamespace("wpc", WordML._wpc.NamespaceName);
            this._nsm.AddNamespace("wpg", WordML._wpg.NamespaceName);
            this._nsm.AddNamespace("wpi", WordML._wpi.NamespaceName);
            this._nsm.AddNamespace("wps", WordML._wps.NamespaceName);

            this._nsm.AddNamespace("mml", WordML._mml.NamespaceName);
            this._nsm.AddNamespace("relation", WordML._relation.NamespaceName);
            this._nsm.AddNamespace("pkg", WordML._pkg.NamespaceName);

            // for theme - Office Theme
            this._nsm.AddNamespace("a", WordML._a.NamespaceName);

            // this._transformMathML = XSLComiledTranformProcess(@"C:\Users\e402897\Downloads\omml2mml_ACP.xsl");
            // this._transformOOML = XSLComiledTranformProcess( @"C:\Users\e402897\Downloads\WMLtoXML.xsl");
            this._transformMathML = XSLComiledTranformProcess(Path.Combine(this._pathInfo.SupportingFilesPath, "omml2mml_ACP.xsl"));
            this._transformOOML = XSLComiledTranformProcess(Path.Combine(this._pathInfo.SupportingFilesPath, "WMLtoXML.xsl"));

            this._styles = new Dictionary<string, XElement>();
        }
        public static XslCompiledTransform XSLComiledTranformProcess(string FileNAme)
        {
            XslCompiledTransform ct = new XslCompiledTransform(false);
            ct.Load(FileNAme);
            return ct;
        }
        private void GetData()
        {
            this._fontFamily.Clear();

            if (this._doc != null)
            {
                foreach (XElement font in this._doc.XPathSelectElements("//pkg:part[@pkg:name='/word/fontTable.xml']/pkg:xmlData/w:fonts/w:font[@w:name]", this._nsm))
                {
                    string mathvariant = null;

                    XAttribute name = font.Attribute(WordML._w + "name");

                    XElement charset = font.Element(WordML._w + "charset");
                    if (charset != null)
                    {
                        XAttribute val = charset.Attribute(WordML._w + "val");
                        if (val != null)
                        {
                            int value = 0;
                            if (int.TryParse(val.Value, out value))
                            {
                                if (value != 0)
                                    this._fontsToCheck.Add(name.Value);
                            }
                        }
                    }

                    XElement family = font.Element(WordML._w + "family");
                    if (family != null)
                    {
                        XAttribute val = family.Attribute(WordML._w + "val");
                        if (val != null)
                        {
                            switch (val.Value)
                            {
                                case "decorative":  // Novelty Font
                                    mathvariant = "script"; // risk
                                    break;

                                case "modern":      // Monospace Font
                                    mathvariant = "monospace";
                                    break;

                                case "roman":       // Proportional Font With Serifs
                                    mathvariant = "normal";
                                    break;

                                case "script":      // Script Font
                                    mathvariant = "script";
                                    break;

                                case "swiss":       // Proportional Font Without Serifs
                                    mathvariant = "sans-serif";
                                    break;

                                case "auto":        // No Font Family
                                    break;
                            }
                        }
                    }

                    if (!string.IsNullOrEmpty(mathvariant))
                    {
                        bool bold = false, italic = false;

                        XElement embedRegular = font.Element(WordML._w + "embedRegular");
                        XElement embedBold = font.Element(WordML._w + "embedBold");
                        XElement embedItalic = font.Element(WordML._w + "embedItalic");
                        XElement embedBoldItalic = font.Element(WordML._w + "embedBoldItalic");

                        if (embedBold != null) bold = true;
                        if (embedItalic != null) italic = true;
                        if (embedBoldItalic != null) bold = italic = true;

                        switch (mathvariant)
                        {
                            case "normal":
                                if (bold && italic)
                                { mathvariant = "bold-italic"; }
                                else if (bold)
                                { mathvariant = "bold"; }
                                else if (italic)
                                { mathvariant = "italic"; }
                                break;

                            case "monospace":
                                break;

                            case "sans-serif":
                                if (bold && italic)
                                { mathvariant = "sans-serif-bold-italic"; }
                                else if (bold)
                                { mathvariant = "bold-sans-serif"; }
                                else if (italic)
                                { mathvariant = "sans-serif-italic"; }
                                break;

                            case "script":
                                if (bold)
                                { mathvariant = "bold-script"; }
                                break;
                        }

                        if (this._fontFamily.ContainsKey(name.Value))
                        {
                            this._fontFamily[name.Value] = mathvariant;
                        }
                        else
                        {
                            this._fontFamily.Add(name.Value, mathvariant);
                        }

                        XElement altName = font.Element(WordML._w + "altName");
                        if (altName != null)
                        {
                            XAttribute val = altName.Attribute(WordML._w + "val");
                            if (val != null)
                            {
                                if (!this._fontFamily.ContainsKey(val.Value))
                                {
                                    this._fontFamily.Add(val.Value, mathvariant);
                                }
                            }
                        }
                    }
                }

                foreach (XElement part in this._doc.XPathSelectElements("//pkg:part[@pkg:name='/word/fontTable.xml']", this._nsm).Reverse())
                {
                    part.Remove();
                }
            }
        }

        private void Theme()
        {
            // http://www.datypic.com/sc/ooxml/e-a_majorFont-1.html

            if (this._doc != null)
            {
                string majorLatin = this.GetThemeFont("//a:fontScheme/a:majorFont/a:latin", "typeface");
                string majorEA = this.GetThemeFont("//a:fontScheme/a:majorFont/a:ea", "typeface");
                string majorCS = this.GetThemeFont("//a:fontScheme/a:majorFont/a:cs", "typeface");

                string minorLatin = this.GetThemeFont("//a:fontScheme/a:minorFont/a:latin", "typeface");
                string minorEA = this.GetThemeFont("//a:fontScheme/a:minorFont/a:ea", "typeface");
                string minorCS = this.GetThemeFont("//a:fontScheme/a:minorFont/a:cs", "typeface");

                Dictionary<string, string> fonts = new Dictionary<string, string>();

                fonts.Add("majorEastAsia", majorEA);
                fonts.Add("majorBidi", majorCS);
                fonts.Add("majorAscii", majorLatin);
                fonts.Add("majorHAnsi", majorLatin);

                fonts.Add("minorEastAsia", minorEA);
                fonts.Add("minorBidi", minorCS);
                fonts.Add("minorAscii", minorLatin);
                fonts.Add("minorHAnsi", minorLatin);

                this.SetThemeFont("//w:rFonts[@w:asciiTheme]", WordML._w + "asciiTheme", WordML._w + "ascii", ref fonts);
                this.SetThemeFont("//w:rFonts[@w:hAnsiTheme]", WordML._w + "hAnsiTheme", WordML._w + "hAnsi", ref fonts);
                this.SetThemeFont("//w:rFonts[@w:eastAsiaTheme]", WordML._w + "eastAsiaTheme", WordML._w + "eastAsia", ref fonts);
                this.SetThemeFont("//w:rFonts[@w:cstheme]", WordML._w + "cstheme", WordML._w + "cs", ref fonts);
            }
        }

        private string GetThemeFont(string path, XName attribute)
        {
            XElement xElement = this._doc.XPathSelectElement(path, this._nsm);
            if (xElement != null)
            {
                XAttribute xAttribute = xElement.Attribute(attribute);
                if (xAttribute != null) return xAttribute.Value;
            }
            return string.Empty;
        }

        private void SetThemeFont(string path, XName themeAttribute, XName fontAttribute, ref Dictionary<string, string> fonts)
        {
            foreach (XElement xElement in this._doc.XPathSelectElements(path, this._nsm))
            {
                XAttribute tAttribute = xElement.Attribute(themeAttribute);
                XAttribute fAttribute = xElement.Attribute(fontAttribute);
                if (tAttribute != null && fAttribute == null)
                {
                    string name = string.Empty;
                    if (fonts.TryGetValue(tAttribute.Value, out name)) xElement.SetAttributeValue(fontAttribute, name);
                }
            }
        }

        // 	29547
        private void FontsHint()
        {
            // https://msdn.microsoft.com/en-us/library/documentformat.openxml.wordprocessing.runfonts(v=office.15).aspx

            foreach (XElement rFonts in this._doc.XPathSelectElements("//w:r/w:rPr/w:rFonts[@w:hint]", this._nsm))
            {
                XAttribute hint = rFonts.Attribute(WordML._w + "hint");
                if (hint != null)
                {
                    XElement r = rFonts.Parent.Parent;
                    XElement t = r.Element(WordML._w + "t");

                    if (t != null)
                    {
                        bool remove = false;

                        switch (hint.Value)
                        {
                            case "ascii":
                            case "asciiTheme":
                                remove = true;
                                break;

                            case "cs":
                            case "cstheme":
                                remove = Regex.IsMatch(t.Value, @"^[\P{L}\w]*$");
                                break;

                            case "eastAsia":
                            case "eastAsiaTheme":
                                remove = Regex.IsMatch(t.Value, @"^[\P{L}\w]*$");
                                break;

                            case "hAnsi":
                            case "hAnsiTheme":
                                remove = Regex.IsMatch(t.Value, @"^[\P{L}\w]*$");
                                break;
                        }

                        if (remove) hint.Remove();
                    }
                }
            }
        }

        private void CollectStyles()
        {
            this._styles.Clear();

            if (this._doc != null)
            {
                this._defaultPPr = this._doc.XPathSelectElement("//pkg:part[@pkg:name='/word/styles.xml']/pkg:xmlData/w:styles/w:docDefaults/w:pPrDefault/w:pPr", this._nsm);
                this._defaultRPr = this._doc.XPathSelectElement("//pkg:part[@pkg:name='/word/styles.xml']/pkg:xmlData/w:styles/w:docDefaults/w:rPrDefault/w:rPr", this._nsm);

                this.CollectStyles("//pkg:part[@pkg:name='/word/styles.xml']//w:styles/w:style[@w:styleId]");
                this.CollectStyles("//pkg:part[not(@pkg:name='/word/styles.xml')]//w:styles/w:style[@w:styleId]");

                foreach (XElement part in this._doc.XPathSelectElements("//pkg:part[@pkg:name='/word/styles.xml']", this._nsm).Reverse())
                {
                    part.Remove();
                }
            }
        }

        private void CollectStyles(string path)
        {
            foreach (XElement style in this._doc.XPathSelectElements(path, this._nsm))
            {
                string id = style.Attribute(WordML._w + "styleId").Value;
                if (!this._styles.ContainsKey(id)) this._styles.Add(id, style);
            }
        }

        private void CleanStyles()
        {
            #region 30247
            //foreach (XElement shd in this._doc.XPathSelectElements("//w:tc/w:tcPr/w:shd", this._nsm))
            //{
            //    XElement tc = shd.Parent.Parent;

            //    foreach (XElement p in tc.Descendants(WordML._w + "p"))
            //    {
            //        XElement pPr = p.Element(WordML._w + "pPr");

            //        if (pPr == null)
            //        {
            //            pPr = new XElement(WordML._w + "pPr");
            //            p.AddFirst(pPr);
            //        }

            //        XElement pShd = pPr.Element(WordML._w + "shd");
            //        if (pShd == null) pPr.Add(shd);
            //    }
            //}
            #endregion

            #region 27467
            foreach (XElement pPr in this._doc.XPathSelectElements("//w:pPr[not(child::w:pStyle)]", this._nsm))
            {
                pPr.Add(new XElement(WordML._w + "pStyle", new XAttribute(WordML._w + "val", "Normal")));
            }
            #endregion

            foreach (string key in this._styles.Keys.ToList())
            {
                XElement style = this._styles[key];
                this.CleanStyles(ref style);
            }
        }

        private void CleanStyles(ref XElement style)
        {
            XElement basedOn = style.Element(WordML._w + "basedOn");
            if (basedOn != null)
            {
                string id = basedOn.Attribute(WordML._w + "val").Value;
                XElement basedOnStyle = null;
                if (this._styles.TryGetValue(id, out basedOnStyle))
                {
                    if (basedOnStyle != null)
                    {
                        this.CleanStyles(ref basedOnStyle);
                        this.CopyRunProperties(ref style, ref basedOnStyle);
                    }
                }
                basedOn.Remove();
            }
        }

        private void CopyRunProperties(ref XElement S1, ref XElement S2)
        {
            foreach (XName node in new XName[] { WordML._w + "pPr", WordML._w + "rPr", WordML._w + "tblPr" })
            {
                XElement P2 = S2.Element(node);
                if (P2 != null)
                {
                    XElement P1 = S1.Element(node);
                    if (P1 == null)
                    {
                        S1.Add(P2);
                    }
                    else
                    {
                        //foreach (XElement C2 in P2.Elements())
                        //{
                        //    XElement C1 = P1.Element(C2.Name);
                        //    if (C1 == null)
                        //        P1.Add(C2);
                        //}
                        this.CopyDefaults(P2, P1);
                    }
                }
            }
        }

        private void MergeParagraphAndCharacterStyle(XElement pPr, WordtoXmlconversion.JobInfo pathInfos = null)
        {
            XElement rPr = pPr.Element(WordML._w + "rPr");
            if (rPr != null)
            {
                XElement p = pPr.Parent;
                if (p != null)
                {
                    #region 38683
                    //foreach (XElement r in p.Elements(WordML._w + "r"))
                    //{
                    //    XElement t = r.Element(WordML._w + "rPr");
                    //    if (t == null)
                    //    { r.AddFirst(rPr); }
                    //    else
                    //    { this.CopyElement(rPr, t); }
                    //}
                    this.MergeParagraphAndCharacterStyle(ref rPr, p, pathInfos);
                    #endregion

                }
            }
        }

        private void MergeParagraphAndCharacterStyle(ref XElement rPr, XElement parent, WordtoXmlconversion.JobInfo pathInfos = null)
        {
            if (parent != null)
            {
                foreach (XElement child in parent.Elements())
                {
                    switch (child.Name.LocalName)
                    {
                        case "r":
                        case "ctrlPr":
                            XElement t = child.Element(WordML._w + "rPr");
                            if (t == null)
                            { child.AddFirst(rPr); }
                            else
                            { this.CopyElement(rPr, t); }
                            break;

                        // 38683
                        case "sdt":
                        case "sdtContent":
                            this.MergeParagraphAndCharacterStyle(ref rPr, child);
                            break;
                        // ins, del cases :: 55940
                        case "del":
                        case "ins":
                            if (pathInfos != null)
                            {
                                if (pathInfos.DTD == "Precedent" && pathInfos.Client == "LexisNexis")
                                {
                                    this.MergeParagraphAndCharacterStyle(ref rPr, child);
                                }
                            }
                            break;

                        default:
                            if (child.Name.Namespace.Equals(WordML._m))
                                this.MergeParagraphAndCharacterStyle(ref rPr, child);
                            break;
                    }
                }
            }
        }

        private void RemoveCharacterStyle()
        {
            if (this._doc != null)
            {
                foreach (string con in this.content)
                {
                    this.RemoveStyle(this._doc.XPathSelectElements(String.Format("//{0}//w:rStyle[@w:val]", con), this._nsm), StyleType.character);
                }
            }
        }

        private void RemoveParagraphStyle(WordtoXmlconversion.JobInfo pathInfos = null)
        {
            if (this._doc != null)
            {
                foreach (string con in this.content)
                {
                    //this.RemoveNode(this._doc.XPathSelectElements(String.Format("//{0}//w:pPr/w:rPr/w:vertAlign[not(@w:val) or @w:val='baseline']", con), this._nsm));
                    //this.RemoveNode(this._doc.XPathSelectElements(String.Format("//{0}//w:pPr/w:rPr/w:position[not(@w:val) or @w:val='0']", con), this._nsm));
                    //this.RemoveNode(this._doc.XPathSelectElements(String.Format("//{0}//w:pPr/w:rPr/w:b[@w:val='0' or @w:val='none' or @w:val='off']", con), this._nsm));
                    //this.RemoveNode(this._doc.XPathSelectElements(String.Format("//{0}//w:pPr/w:rPr/w:i[@w:val='0' or @w:val='none' or @w:val='off']", con), this._nsm));
                    //this.RemoveNode(this._doc.XPathSelectElements(String.Format("//{0}//w:pPr/w:rPr/w:u[not(@w:val) or @w:val='0' or @w:val='none' or @w:val='off']", con), this._nsm));
                    this.RemoveStyle(this._doc.XPathSelectElements(String.Format("//{0}//w:pStyle[@w:val]", con), this._nsm), StyleType.paragraph, false, pathInfos);
                }
            }
        }

        private void RemoveTableStyle()
        {
            if (this._doc != null)
            {
                foreach (string con in this.content)
                {
                    this.RemoveStyle(this._doc.XPathSelectElements(String.Format("//{0}//w:tblStyle[@w:val]", con), this._nsm), StyleType.table);
                }
            }
        }

        private void RemoveNode(IEnumerable<XElement> elements)
        {
            foreach (XElement S0 in elements.Reverse())
            { S0.Remove(); }
        }

        private void CopyAttribute(XElement from, XElement to, bool onlyNew = true)
        {
            foreach (XAttribute fAttribute in from.Attributes())
            {
                XAttribute tAttribute = to.Attribute(fAttribute.Name);

                if (tAttribute == null)
                    to.Add(fAttribute);
                else if (!onlyNew)
                    tAttribute.SetValue(fAttribute.Value);
            }
        }

        private void CopyElement(XElement from, XElement to)
        {
            bool indAdd = false;

            foreach (XElement f in from.Elements())
            {
                XElement t = to.Element(f.Name);
                if (t == null)
                {
                    to.Add(f);
                    if (f.Name.LocalName == "ind") indAdd = true;
                }
                else
                {
                    if (f.HasAttributes)
                    {
                        // 26606
                        if (f.Name.LocalName == "ind")
                        {
                            this.CopyAttribute(f, t);
                        }
                        // 28586
                        else if (f.Name.LocalName == "rFonts")
                        {
                            this.CopyAttribute(f, t);
                        }
                    }

                    if (f.HasElements)
                    {
                        this.CopyElement(f, t);
                    }
                }
            }

            #region 26358
            if (indAdd)
            {
                XElement fromNumPr = from.Element(WordML._w + "numPr");
                XElement toNumPr = to.Element(WordML._w + "numPr");

                if (fromNumPr == null && toNumPr != null)
                {
                    XElement ilvl = toNumPr.Element(WordML._w + "ilvl");
                    if (ilvl != null)
                    {
                        XAttribute val = ilvl.Attribute(WordML._w + "val");
                        if (val != null)
                        {
                            int il = 0;
                            if (int.TryParse(val.Value, out il))
                            {
                                if (il > 0)
                                {
                                    XElement ind = to.Element(WordML._w + "ind");
                                    if (ind != null)
                                    {
                                        XAttribute left = ind.Attribute(WordML._w + "left");
                                        if (left != null)
                                        {
                                            int li = 0;
                                            if (int.TryParse(left.Value, out li))
                                            {
                                                left.Value = Convert.ToString(li * (il + 1));
                                            }
                                        }
                                    }
                                }
                            }
                        }
                    }
                }
            }
            #endregion
        }

        private void RemoveStyle(IEnumerable<XElement> eleStyles, StyleType type, bool removeStyleName = true, WordtoXmlconversion.JobInfo pathInfos = null)
        {
            foreach (XElement eleStyle in eleStyles.Reverse())
            {
                string styleId = eleStyle.Attribute(WordML._w + "val").Value;
                if (this._styles.ContainsKey(styleId))
                {
                    XElement refStyle = this._styles[styleId];
                    XElement elePr = eleStyle.Parent;

                    switch (type)
                    {
                        case StyleType.character:
                            {
                                XElement refRPr = refStyle.Element(WordML._w + "rPr");
                                if (refRPr != null) this.CopyElement(refRPr, elePr);
                            }
                            break;

                        case StyleType.paragraph:
                            {
                                XElement refPPr = refStyle.Element(WordML._w + "pPr");
                                if (refPPr != null)
                                {
                                    this.CopyElement(refPPr, elePr);
                                }

                                // Taken out of above if-block :: some style dont have w:pPr
                                XElement refRPr = refStyle.Element(WordML._w + "rPr");
                                if (refRPr != null)
                                {
                                    XElement eleRPr = elePr.Element(WordML._w + "rPr");
                                    if (eleRPr == null)
                                    { elePr.Add(refRPr); }
                                    else
                                    { this.CopyElement(refRPr, eleRPr); }
                                }

                                this.MergeParagraphAndCharacterStyle(elePr, pathInfos);
                            }
                            break;

                        case StyleType.table:
                            {
                                XElement P1 = refStyle.Element(WordML._w + "tblPr");
                                if (P1 != null) this.CopyElement(P1, elePr);
                            }
                            break;
                    }

                    if (removeStyleName)
                    {
                        bool customStyle = Regex.IsMatch(styleId, @"^(heading|toc|TOC Heading|Index|Signature|EndnoteReference|FootnoteReference)[ ]?(\d*)$", RegexOptions.IgnoreCase);

                        XAttribute A1 = refStyle.Attribute(WordML._w + "customStyle");

                        if (A1 != null)
                        { customStyle = String.Compare(A1.Value, "1") == 0; }

                        if (!customStyle)
                            eleStyle.Remove();
                    }
                }
            }
        }

        private void GetActualStyleName()
        {
            if (this._doc != null)
            {
                foreach (string con in this.content)
                {
                    this.GetActualStyleName(this._doc.XPathSelectElements(String.Format("//{0}//w:pStyle[@w:val] | //{0}//w:rStyle[@w:val]", con), this._nsm));
                }
            }
        }

        private void GetActualStyleName(IEnumerable<XElement> elements)
        {
            foreach (XElement S0 in elements)
            {
                string id = S0.Attribute(WordML._w + "val").Value;
                if (this._styles.ContainsKey(id))
                {
                    XElement S1 = this._styles[id];
                    XElement P1 = S1.Element(WordML._w + "name");
                    if (P1 != null) S0.Attribute(WordML._w + "val").Value = P1.Attribute(WordML._w + "val").Value;
                }
            }
        }

        private void CleanBookmark()
        {
            if (this._doc != null)
            {
                foreach (XElement bookmarkStart in this._doc.XPathSelectElements("//w:bookmarkStart[@w:id and @w:name]", this._nsm).Reverse())
                {
                    XAttribute name = bookmarkStart.Attribute(WordML._w + "name");
                    if (name != null && Regex.IsMatch(name.Value, @"^(_log\d+)$"))
                    {
                        XAttribute id = bookmarkStart.Attribute(WordML._w + "id");
                        if (id != null)
                        {
                            foreach (XElement bookmarkEnd in this._doc.XPathSelectElements(string.Format("//w:bookmarkEnd[@w:id='{0}']", id.Value), this._nsm).Reverse())
                            { bookmarkEnd.Remove(); }
                        }
                        bookmarkStart.Remove();
                    }
                }
            }
        }

        private void CleanHyperlink()
        {
            if (this._doc != null)
            {
                foreach (XElement hyperlink in this._doc.XPathSelectElements("//w:hyperlink[@r:id and not(@w:href)]", this._nsm))
                {
                    //XElement target = this._doc.XPathSelectElement(String.Format("//relation:Relationship[(@Id='{0}' and @TargetMode='External') and @Target]", hyperlink.Attribute(this._r + "id").Value), this._nsm);
                    //if (target != null) { hyperlink.SetAttributeValue(this._w + "href", target.Attribute("Target").Value); }

                    IEnumerable<XElement> targets = this._doc.XPathSelectElements(String.Format("//relation:Relationship[(@Id='{0}' and @TargetMode='External') and @Target]", hyperlink.Attribute(WordML._r + "id").Value), this._nsm);
                    if (targets.Count() == 1)
                    {
                        XElement target = targets.First();
                        hyperlink.SetAttributeValue(WordML._w + "href", target.Attribute("Target").Value);
                    }
                    else if (targets.Count() > 1)
                    {
                        XElement parent = hyperlink.Parent;
                        string key = string.Empty;
                        while (parent != null)
                        {
                            if (parent.Name.LocalName == "body")
                            { key = "document"; break; }
                            else if (parent.Name.LocalName == "footnote")
                            { key = "footnotes"; break; }
                            else if (parent.Name.LocalName == "endnote")
                            { key = "endnotes"; break; }
                            parent = parent.Parent;
                        }

                        foreach (XElement target in targets)
                        {
                            bool correct = false;
                            parent = target.Parent;
                            while (parent != null)
                            {
                                if (parent.Name.LocalName == "part")
                                {
                                    XAttribute name = parent.Attribute(WordML._pkg + "name");
                                    if (name != null && !string.IsNullOrEmpty(name.Value))
                                    {
                                        if (name.Value.ToLower().Contains(key)) correct = true;
                                    }
                                    break;
                                }
                                parent = parent.Parent;
                            }
                            if (correct)
                            {
                                hyperlink.SetAttributeValue(WordML._w + "href", target.Attribute("Target").Value);
                                break;
                            }
                        }
                    }
                }
            }
        }

        private void CleanImagedata()
        {
            if (this._doc != null)
            {
                foreach (XElement hyperlink in this._doc.XPathSelectElements("//w:hyperlink[@r:id and not(@w:href)]", this._nsm))
                {
                    XElement target = this._doc.XPathSelectElement(String.Format("//relation:Relationship[(@Id='{0}' and @TargetMode='External') and @Target]", hyperlink.Attribute(WordML._r + "id").Value), this._nsm);
                    if (target != null) { hyperlink.SetAttributeValue(WordML._w + "href", target.Attribute("Target").Value); }
                }
            }
        }

        private void ListFormats()
        {
            if (this._doc != null)
            {
                foreach (XElement numPr in this._doc.XPathSelectElements("//w:numPr[not(child::w:ilvl) and child::w:numId]", this._nsm))
                { numPr.Add(new XElement(WordML._w + "ilvl", new XAttribute(WordML._w + "val", "0"))); }

                foreach (XElement numPr in this._doc.XPathSelectElements("//w:numPr[child::w:ilvl and child::w:numId]", this._nsm))
                {
                    string numId = numPr.Element(WordML._w + "numId").Attribute(WordML._w + "val").Value;
                    string ilvl = numPr.Element(WordML._w + "ilvl").Attribute(WordML._w + "val").Value;

                    string abstractNumId = numId;

                    XElement target = this._doc.XPathSelectElement(String.Format("//w:num[@w:numId='{0}']/w:abstractNumId[@w:val]", numId), this._nsm);
                    if (target != null) { abstractNumId = target.Attribute(WordML._w + "val").Value; }

                    XElement numFmt = null, lvlText = null, rPr = null, pPr = null;

                    target = this._doc.XPathSelectElement(String.Format("//w:abstractNum[@w:abstractNumId='{0}']/w:lvl[@w:ilvl='{1}']", abstractNumId, ilvl), this._nsm);
                    if (target != null)
                    {
                        numFmt = target.Element(WordML._w + "numFmt");
                        lvlText = target.Element(WordML._w + "lvlText");
                        rPr = target.Element(WordML._w + "rPr");
                        pPr = target.Element(WordML._w + "pPr");
                    }

                    // 28625
                    target = this._doc.XPathSelectElement(String.Format("//w:num[@w:numId='{0}']/w:lvlOverride[@w:ilvl='{1}']/w:lvl[@w:ilvl='{1}']", numId, ilvl), this._nsm);
                    if (target != null)
                    {
                        numFmt = target.Element(WordML._w + "numFmt");
                        lvlText = target.Element(WordML._w + "lvlText");
                        rPr = target.Element(WordML._w + "rPr");
                        pPr = target.Element(WordML._w + "pPr");
                    }

                    if (numFmt != null) numPr.Add(numFmt);
                    if (lvlText != null) numPr.Add(lvlText);
                    if (rPr != null) numPr.Add(rPr);
                    if (pPr != null) numPr.Add(pPr);
                }
            }
        }

        private void DeletedParagraph()
        {
            if (this._doc != null)
            {
                //foreach (XElement element in this._doc.XPathSelectElements("//w:rPr[w:del]/w:ins", this._nsm).Reverse())
                //{
                //    element.Remove();
                //}

                //foreach (XElement element in this._doc.XPathSelectElements("//w:p[w:pPr/w:rPr/w:ins]", this._nsm))
                //{
                //    element.Add(new XElement("inserted_enter_mark"));
                //}

                //// @w:rsidDel and 
                //foreach (XElement element in this._doc.XPathSelectElements("//w:p[w:pPr/w:rPr/w:del]", this._nsm).Reverse())
                //{
                //    XAttribute rsidDel = element.Attribute(WordML._w + "rsidDel");

                //    XNode N1 = element.NextNode;
                //    while (N1 != null)
                //    {
                //        if (N1.NodeType != XmlNodeType.Element)
                //        {
                //            element.Add(N1);
                //            N1.Remove();
                //        }
                //        else
                //        {
                //            XElement E1 = N1 as XElement;

                //            //E1.Elements(WordML._w + "pPr").Remove();
                //            //element.Add(new XElement("deleted_enter_mark"));
                //            //element.Add(E1.Nodes());
                //            //E1.Remove();

                //            if (rsidDel != null) rsidDel.Remove();
                //            element.Elements(WordML._w + "pPr").Remove();
                //            E1.AddFirst(new XElement("deleted_enter_mark"));
                //            E1.AddFirst(element.Nodes());
                //            element.Remove();
                //            break;
                //        }

                //        N1 = element.NextNode;
                //    }

                //    //if (rsidDel != null) rsidDel.Remove();
                //}

                //foreach (XElement element in this._doc.XPathSelectElements("//w:p[@w:rsidDel]", this._nsm).Reverse())
                //{
                //    XAttribute rsidDel = element.Attribute(WordML._w + "rsidDel");
                //    if (rsidDel != null)
                //    {
                //        XNode N1 = element.NextNode;
                //        while (N1 != null)
                //        {
                //            if (N1.NodeType != XmlNodeType.Element)
                //            {
                //                element.Add(N1);
                //                N1.Remove();
                //            }
                //            else
                //            {
                //                XElement E1 = N1 as XElement;

                //                XAttribute rsidRDefault = E1.Attribute(WordML._w + "rsidRDefault");
                //                XAttribute rsidP = E1.Attribute(WordML._w + "rsidP");

                //                bool merge = false;

                //                if (rsidRDefault != null && rsidDel.Value == rsidRDefault.Value)
                //                { merge = true; }
                //                else if (rsidP != null && rsidDel.Value == rsidP.Value)
                //                { merge = true; }

                //                if (merge)
                //                {
                //                    E1.Elements(WordML._w + "pPr").Remove();
                //                    element.Add(new XElement("deleted_enter_mark"));
                //                    element.Add(E1.Nodes());
                //                    E1.Remove();
                //                }
                //                else
                //                {
                //                    break;
                //                }
                //            }

                //            N1 = element.NextNode;
                //        }
                //    }
                //}

                ////foreach (XElement element in this._doc.XPathSelectElements("//w:p[w:pPr/w:rPr/w:ins]", this._nsm))
                ////{
                ////    element.SetAttributeValue("delta", "ins");
                ////}

                ////foreach (XElement element in this._doc.XPathSelectElements("//w:p[w:pPr/w:rPr/w:del]", this._nsm))
                ////{
                ////    element.SetAttributeValue("delta", "del"); 
                ////}

                foreach (XElement element in this._doc.XPathSelectElements("//w:body/w:moveTo | //w:body/w:moveToRangeStart | //w:body/w:moveToRangeEnd | //w:body/w:moveFrom | //w:body/w:moveFromRangeStart | //w:body/w:moveFromRangeEnd", this._nsm).Reverse())
                {
                    XNode N1 = element.NextNode;
                    while (N1 != null)
                    {
                        if (N1.NodeType != XmlNodeType.Element)
                        {
                            element.Add(N1);
                            N1.Remove();
                        }
                        else
                        {
                            XElement E1 = N1 as XElement;
                            E1.AddFirst(element);
                            element.Remove();
                            break;
                        }
                        N1 = element.NextNode;
                    }
                }
            }
        }

        private void Defaults()
        {
            if (this._doc != null)
            {
                if (this._defaultPPr != null) this.Defaults("//w:document//w:lvl | //w:document//w:p | //w:document//w:pPrChange | //w:document//w:style | //w:document//w:tblStylePr", WordML._w + "pPr", _defaultPPr);
                // careful in adding //w:document//m:*
                if (this._defaultRPr != null) this.Defaults("//w:document//m:ctrlPr | //w:document//m:r | //w:document//w:del | //w:document//w:ins | //w:document//w:lvl | //w:document//w:pPr | //w:document//w:r | //w:document//w:rPrChange | //w:document//w:sdtEndPr | //w:document//w:sdtPr | //w:document//w:sdtPr | //w:document//w:tblStylePr", WordML._w + "rPr", _defaultRPr);
            }
        }

        private void Defaults(string path, XName name, XElement element)
        {
            if (element != null)
            {
                foreach (XElement E1 in this._doc.XPathSelectElements(path, this._nsm))
                {
                    XElement C1 = E1.Element(name);

                    if (C1 == null)
                    {
                        E1.AddFirst(element);
                    }
                    else
                    {
                        this.CopyDefaults(element, C1);
                    }
                }
            }
        }

        private void CopyDefaults(XElement from, XElement to)
        {
            foreach (XAttribute fromAttribute in from.Attributes())
            {
                switch (fromAttribute.Name.LocalName)
                {
                    case "val":
                        break;

                    default:
                        XAttribute toAttribute = to.Attribute(fromAttribute.Name);
                        if (toAttribute == null) to.Add(fromAttribute);
                        break;
                }
            }

            foreach (XElement fromElement in from.Elements())
            {
                XElement toElement = to.Element(fromElement.Name);
                if (toElement == null)
                {
                    to.Add(fromElement);
                }
                else
                {
                    this.CopyDefaults(fromElement, toElement);
                }
            }
        }

        // to reduce file size
        private void Clean(WordtoXmlconversion.JobInfo pathInfo = null)
        {
            if (this._doc != null)
            {
                foreach (XElement part in this._doc.XPathSelectElements("//pkg:part[@pkg:name]", this._nsm).Reverse())
                {
                    XAttribute name = part.Attribute(WordML._pkg + "name");

                    if (name == null || string.IsNullOrEmpty(name.Value))
                    {
                        part.Remove();
                    }
                    else
                    {

                        switch (name.Value.ToLower())
                        {
                            case "/word/document.xml":
                            case "/word/endnotes.xml":
                            case "/word/footnotes.xml":
                            case "/word/comments.xml":
                            //case "/word/settings.xml":
                            case "/word/styles.xml":
                            case "/word/numbering.xml":
                            case "/word/fontTable.xml":
                                break;

                            default:
                                if (!Regex.IsMatch(name.Value, @"^(/word/theme/|/word/_rels/)", RegexOptions.IgnoreCase))
                                {
                                    part.Remove();
                                }
                                break;
                        }
                    }
                }
                // format
                this._doc.XPathSelectElements("//w:sz", this._nsm).Remove();
                this._doc.XPathSelectElements("//w:szCs", this._nsm).Remove();
                this._doc.XPathSelectElements("//w:iCs", this._nsm).Remove();
                this._doc.XPathSelectElements("//w:bCs", this._nsm).Remove();
                this._doc.XPathSelectElements("//w:pPr/w:spacing", this._nsm).Remove();
                // table
                this._doc.XPathSelectElements("//w:tabs", this._nsm).Remove();
                this._doc.XPathSelectElements("//w:tblLook", this._nsm).Remove();
                // control
                this._doc.XPathSelectElements("//w:placeholder", this._nsm).Remove();
                this._doc.XPathSelectElements("//w:showingPlcHdr", this._nsm).Remove();
            }
        }

        private void Simplify()
        {
            if (this._doc != null)
            {
                // lang
                this._doc.XPathSelectElements("//w:lang[@w:val='en-US' or @w:val='en-GB']", this._nsm).Remove();
                this.CleanAttribute("//w:lang[@w:val and @w:eastAsia]", WordML._w + "eastAsia");
                this.CleanAttribute("//w:lang[@w:val and @w:bidi]", WordML._w + "bidi");

                // font
                this.CleanAttribute("//w:rFonts[@w:ascii and @w:hint='cs' and @w:cs]", WordML._w + "ascii");
                this.CleanAttribute("//w:rFonts[@w:ascii and @w:hint='eastAsia' and @w:eastAsia]", WordML._w + "ascii");
                this._doc.XPathSelectElements("//w:rFonts[@w:ascii='Times New Roman' or @w:ascii='Cambria Math']", this._nsm).Remove();
                this.CleanAttribute("//w:rFonts[@w:asciiTheme]", WordML._w + "asciiTheme");
                this.CleanAttribute("//w:rFonts[@w:hAnsi]", WordML._w + "hAnsi");
                this.CleanAttribute("//w:rFonts[@w:hAnsiTheme]", WordML._w + "hAnsiTheme");
                this.CleanAttribute("//w:rFonts[@w:eastAsia]", WordML._w + "eastAsia");
                this.CleanAttribute("//w:rFonts[@w:eastAsiaTheme]", WordML._w + "eastAsiaTheme");
                this.CleanAttribute("//w:rFonts[@w:cs]", WordML._w + "cs");
                this.CleanAttribute("//w:rFonts[@w:cstheme]", WordML._w + "cstheme");
                this.CleanAttribute("//w:rFonts[@w:hint]", WordML._w + "hint");

                // ID
                this.CleanAttribute("//w:p[@w:rsidR] | //w:r[@w:rsidR] | //w:tr[@w:rsidR]", WordML._w + "rsidR");
                this.CleanAttribute("//w:p[@w:rsidRPr] | //w:r[@w:rsidRPr] | //w:tr[@w:rsidRPr]", WordML._w + "rsidRPr");
                this.CleanAttribute("//w:p[@w:rsidRDefault] | //w:r[@w:rsidRDefault] | //w:tr[@w:rsidRDefault]", WordML._w + "rsidRDefault");
                this.CleanAttribute("//w:p[@w:rsidP] | //w:r[@w:rsidP]| //w:tr[@w:rsidP]", WordML._w + "rsidP");

                // ind
                this.CleanAttribute("//w:ind[@w:right='0']", WordML._w + "right");
                this.CleanAttribute("//w:ind[@w:left='0']", WordML._w + "left");
                this.CleanAttribute("//w:ind[@w:firstLine='0']", WordML._w + "firstLine");
                this._doc.XPathSelectElements("//w:ind[not(@*)]", this._nsm).Remove();

                // color & shd
                this._doc.XPathSelectElements("//w:color[@w:val='auto' or @w:val='000000']", this._nsm).Remove();
                foreach (XElement ele in this._doc.XPathSelectElements("//w:shd[@w:fill='auto' and @w:color!='auto']", this._nsm)) //Redmine # : 82765 Table shading will not appear in XML Due to the color and fill attribte value changed in open XML
                {
                    XAttribute att = ele.Attribute(WordML._w + "color");

                    XAttribute attf = ele.Attribute(WordML._w + "fill");
                    attf.Value = att.Value;
                    att.Value = "auto";
                }
                this._doc.XPathSelectElements("//w:shd[@w:fill='auto']", this._nsm).Remove();
                this._doc.XPathSelectElements("//w:rPr[not(child::*)]", this._nsm).Remove();
                this._doc.XPathSelectElements("//w:pPr[not(child::*)]", this._nsm).Remove();
            }
        }

        private void CleanAttribute(string path, XName name)
        {
            foreach (XElement element in this._doc.XPathSelectElements(path, this._nsm))
            {
                element.SetAttributeValue(name, null);
            }
        }

        public void ApplyCharStyle(XElement Ele, string styleid)
        {
            XElement rPr = Ele.Descendants(_w + "rPr").FirstOrDefault();
            if (rPr == null)
            {
                rPr = new XElement(_w + "rPr");
                Ele.Add(rPr);
            }
            XElement rStyle = rPr.Descendants(_w + "rStyle").FirstOrDefault();
            if (rStyle == null)
            {
                rStyle = new XElement(_w + "rStyle");
                rPr.Add(rStyle);
            }
            rStyle.SetAttributeValue(_w + "val", styleid);
        }
        public string ExtractXML(string file, int empType, int tableAlignmentType, bool developer, bool bOneXML, bool isStyleLog, WordtoXmlconversion.ExportXml.XmlType xClintType, bool MoveBookmarkToCellInTable = false, WordtoXmlconversion.JobInfo pathInfo = null)
        {
            this._doc = XDocument.Load(file, LoadOptions.None);

            #region Redmine #: 141245 - List of margin styles in MS
            if (isStyleLog)
            {
                foreach (XElement element in this._doc.XPathSelectElements("//w:document//w:pStyle[@w:val]", this._nsm).Reverse())
                {
                    string styleId = element.Attribute(WordML._w + "val").Value;
                    if (!this._listStyle.Contains(styleId)) { this._listStyle.Add(styleId); }
                }
            }
            #endregion
            this.Clean(pathInfo);


            this.GetData();

            //this.Defaults();

            this.Theme();
            this.FontsHint();

            this.CollectStyles();
            this.CleanStyles();

            #region 35181 :: Carriage return in different font causing error
            foreach (XElement element in this._doc.XPathSelectElements("//w:pPr/w:rPr/w:rFonts", this._nsm).Reverse())
            {
                element.Remove();
            }
            #endregion

            // 2015-01-17 -- for char style problem in para
            // 2015-02-28 -- #10066 /w:rStyle
            foreach (XElement element in this._doc.XPathSelectElements("//w:p/w:pPr[child::w:pStyle]/w:rPr", this._nsm).Reverse())
            {
                // 20756 -- Language loosed
                // element.Remove();
                element.Elements().Where(e => !Regex.IsMatch(e.Name.LocalName, "^(lang|rFonts|color|ins|del)$")).Remove();
                if (!element.HasElements) element.Remove();
            }

            // 13807
            foreach (XElement element in this._doc.XPathSelectElements("//w:lang[@w:val='nb-NO']", this._nsm).Reverse())
            { element.ReplaceWith(element.Nodes()); }

            #region 42872
            foreach (XElement element in this._doc.XPathSelectElements("//w:r[w:rPr/w:rtl]/w:t", this._nsm).Reverse())
            {
                bool remove = false;

                if (string.IsNullOrEmpty(element.Value))
                {
                    remove = true;
                }
                else if (Regex.IsMatch(element.Value, @"^(\d+)$"))
                {
                    remove = true;
                }
                else if (Regex.IsMatch(element.Value, @"^(\s+|\.)$"))
                {
                    XNode NN = element.Parent.NextNode;
                    if (NN == null)
                    {
                        remove = true;
                    }
                    else if (NN.NodeType == XmlNodeType.Element)
                    {
                        XElement NE = NN as XElement;
                        if (element.Parent.Name.Equals(NE.Name))
                        {
                            XElement rPr = NE.Element(WordML._w + "rPr");
                            if (rPr != null)
                            {
                                XElement rtl = rPr.Element(WordML._w + "rtl");
                                if (rtl == null)
                                {
                                    remove = true;
                                }
                            }
                        }
                    }
                }
                if (remove)
                {
                    XElement rPr = element.Parent.Element(WordML._w + "rPr");
                    if (rPr != null)
                    {
                        XElement rtl = rPr.Element(WordML._w + "rtl");
                        if (rtl != null)
                        {
                            rtl.Remove();
                        }
                    }
                }
            }
            #endregion

            this.RemoveTableStyle();
            this.RemoveCharacterStyle();
            this.RemoveParagraphStyle(pathInfo);
            //this.MergeParagraphAndCharacterStyle();
            this.Defaults();

            // 14151 & 17452
            this.DeletedParagraph();

            this.GetActualStyleName();

            this.CleanBookmark();
            this.CleanHyperlink();
            this.CleanImagedata();

            this.Simplify();

            this.ListFormats();

            this.MoveBookmarkToCellInTable(MoveBookmarkToCellInTable); //spirit 55681

            #region For Para ID textbox
            bool bParaID = false;
            //string sbParaID = pathInfo.ClientPreferences.GetValue("XML_ExtractParaIDFromTextBox", bParaID.ToString());
            //bool.TryParse(sbParaID, out bParaID);
            foreach (XElement sdt in this._doc.XPathSelectElements("//mc:AlternateContent[child::mc:Fallback]", this._nsm).Reverse())
            {
                XElement xPara = sdt.Descendants(WordML._w + "txbxContent").Descendants(WordML._w + "p").FirstOrDefault();
                sdt.Name = "milestone";
                sdt.Add(new XAttribute("unit", "para-id"));
                if (xPara == null) sdt.Add(new XAttribute("num", "")); else sdt.Add(new XAttribute("num", xPara.Value));
            }
            #endregion

            #region display tag in table cell
            {
                #region 36036::Lakshmi
                bool bDisplayTagInTableCell = true;
                //string sDisplayTagInTableCell = pathInfo.ClientPreferences.GetValue("DisplayTagInTableCell", bDisplayTagInTableCell.ToString());
                //bool.TryParse(sDisplayTagInTableCell, out bDisplayTagInTableCell);
                #endregion

                foreach (XElement sdt in this._doc.XPathSelectElements("//w:tr/w:sdt", this._nsm).Reverse())
                {
                    XElement sdtContent = sdt.Element(WordML._w + "sdtContent");
                    if (sdtContent != null)
                    {
                        XElement tc = sdtContent.Element(WordML._w + "tc");
                        if (tc != null)
                        {
                            XElement newTc = new XElement(tc);

                            XElement p = newTc.Element(WordML._w + "p");

                            #region 36036::Lakshmi
                            List<XElement> paras = newTc.Elements(WordML._w + "p").ToList();
                            if (paras.Count > 1 && bDisplayTagInTableCell)
                            {
                                continue;
                            }
                            #endregion

                            if (p == null) p = newTc.Element(WordML._w + "sdt");

                            if (p != null)
                            {
                                sdtContent.RemoveNodes();
                                sdtContent.Add(p);

                                p.ReplaceWith(sdt);
                                sdt.ReplaceWith(newTc);
                            }
                        }
                    }
                }
            }
            #endregion

            #region Custom footnote mark
            //foreach (XElement note in this._doc.XPathSelectElements("//w:footnoteReference[@w:customMarkFollows='1'] | //w:endnoteReference[@w:customMarkFollows='1']", this._nsm).Reverse())
            //{
            //    do
            //    {
            //        XNode nn = note.NextNode;
            //        if (nn == null) break;

            //        note.Add(nn);
            //        nn.Remove();
            //    }
            //    while (true);
            //}
            #endregion


            // M0:oMath to _mml:math
            List<XElement> oMaths = this._doc.XPathSelectElements("//m:oMath", this._nsm).ToList();
            if (oMaths.Count > 0)
            {
                for (int i = oMaths.Count - 1; i >= 0; --i)
                {
                    XElement element = oMaths[i];
                    XPathDocument xpd = new XPathDocument(new StringReader(element.ToString()));
                    using (StringWriter sr = new StringWriter())
                    {
                        this._transformMathML.Transform(xpd.CreateNavigator(), null, sr);

                        XDocument mml = XDocument.Parse(sr.ToString(), LoadOptions.None);
                        mml.Root.SetAttributeValue("alttext", "oMath");
                        element.ReplaceWith(mml.Root);
                    }
                }
            }

            #region Spirit: 59026

            if (pathInfo != null && pathInfo.Client == "LexisNexis" && pathInfo.DTD == "Precedent")
            {
                foreach (XElement e in this._doc.XPathSelectElements("//w:rStyle[@w:val='opt-key']/parent::w:rPr/following-sibling::w:t", this._nsm))
                {
                    e.Name = "lnb-prec_field";
                    e.SetAttributeValue("opt-key", "opt");

                    XName xn = XName.Get("space", "http://www.w3.org/XML/1998/namespace"); // DEFAULT, undeclared, namespace!
                    XAttribute a = e.Attribute(xn);
                    if (a != null)
                    {
                        a.Remove();
                    }
                }
            }

            #endregion

            #region 61690
            if (pathInfo != null && pathInfo.Client == "LexisNexis" && pathInfo.DTD == "Treatise_v021")
            {
                foreach (XElement E1 in this._doc.XPathSelectElements("//w:r[descendant::w:rPrChange]", this._nsm).Reverse())
                { E1.Name = "FormatChange"; }

                foreach (XElement E2 in this._doc.XPathSelectElements("//w:pPr[descendant::w:pPrChange and descendant::w:ind]", this._nsm).Reverse())
                { E2.Name = "IndentChange"; }
            }
            #endregion



            StringBuilder xml = new StringBuilder();

            xml.Append("<root>");
            foreach (string con in this.content)
            {
                foreach (XElement element in this._doc.XPathSelectElements(String.Format("//{0}", con), this._nsm))
                { xml.Append(element.ToString()); }
            }
            xml.Append("</root>");



            // to XML
            {
                string xmlContent = string.Empty;

                XsltArgumentList argList = new XsltArgumentList();
                argList.AddParam("EmphasisType", string.Empty, empType);
                argList.AddParam("TableAlignmentType", string.Empty, tableAlignmentType);

                XPathDocument xpd = new XPathDocument(new StringReader(xml.ToString()));
                using (StringWriter sr = new StringWriter())
                {
                    this._transformOOML.Transform(xpd.CreateNavigator(), argList, sr);
                    Console.WriteLine("OMML completed!");
                    xmlContent = sr.ToString();
                    //return sr.ToString();
                }

                /* purpose of below code for missing spaces in below cases 
                 <p style="Normal" text_align="left">
						<underline style="single">
							<bold>P</bold>
						</underline>
						<underline style="single">
							<bold>enicilloic</bold>
						</underline>
						<underline style="single">
							<bold> </bold>
						</underline>
						<underline style="single">
							<bold>A</bold>
						</underline>
						<underline style="single">
							<bold>cid</bold>
						</underline>
						<sup>
							<bold> </bold>
						</sup>
						<sup>
							<bold>§</bold>
						</sup>
					</p> by Saravanan on 11 Dec, 2024 */
                if (!string.IsNullOrEmpty(xmlContent))
                {
                    XDocument xDoc = XDocument.Parse(xmlContent, LoadOptions.PreserveWhitespace);
                    this.ElementMerge("//underline", xDoc);
                    this.ElementMerge("//sup", xDoc);
                    this.ElementMerge("//sub", xDoc);
                    this.ElementMerge("//bold", xDoc);
                    this.ElementMerge("//italic", xDoc);
                    xmlContent = xDoc.ToString();
                }

                return xmlContent;
            }
        }

        public string GetSimpleXml(string openXml)
        {
            this._doc = XDocument.Parse(openXml, LoadOptions.PreserveWhitespace);
            return this.GetSimpleXml();
        }

        private string GetSimpleXml()
        {
            if (this._doc == null) throw new ArgumentNullException();

            StringBuilder xml = new StringBuilder();

            xml.Append("<root>");
            foreach (XElement element in this._doc.XPathSelectElements("//w:document", this._nsm))
            { xml.Append(element.ToString()); }
            xml.Append("</root>");

            // to XML
            {
                XsltArgumentList argList = new XsltArgumentList();
                argList.AddParam("EmphasisType", String.Empty, 1);

                XPathDocument xpd = new XPathDocument(new StringReader(xml.ToString()));
                using (StringWriter sr = new StringWriter())
                {
                    this._transformOOML.Transform(xpd.CreateNavigator(), argList, sr);
                    return sr.ToString();
                }
            }
        }

        static public List<string> GetDocumentReviewers(string WordOpenXML, List<string> skipElement = null)
        {
            List<string> reviewers = new List<string>();

            try
            {
                XDocument doc = XDocument.Parse(WordOpenXML);

                XmlNamespaceManager nsm = new XmlNamespaceManager(new NameTable());
                nsm.AddNamespace("w", WordML._w.NamespaceName);

                foreach (XElement att in doc.XPathSelectElements("//node()[@w:author]", nsm))
                {
                    if (skipElement != null && skipElement.Exists(x => x == att.Name.LocalName)) continue;

                    XAttribute aut = att.Attribute(WordML._w + "author");
                    if (aut != null) reviewers.Add(aut.Value);
                }
            }
            catch
            { }

            reviewers.Sort();

            return reviewers.Distinct().ToList<string>();
        }

        static public List<string> GetDocumentFonts(string WordOpenXML, bool symbolsAlso)
        {
            List<string> fonts = new List<string>();

            try
            {
                XDocument doc = XDocument.Parse(WordOpenXML);

                XmlNamespaceManager nsm = new XmlNamespaceManager(new NameTable());
                nsm.AddNamespace("w", WordML._w.NamespaceName);

                foreach (XElement ele in doc.XPathSelectElements("//w:rPr/w:rFonts[@w:ascii]", nsm))
                {
                    XAttribute att = ele.Attribute(WordML._w + "ascii");
                    if (att != null) fonts.Add(att.Value);
                }

                if (symbolsAlso)
                {
                    foreach (XElement ele in doc.XPathSelectElements("//w:sym[@w:font]", nsm))
                    {
                        XAttribute att = ele.Attribute(WordML._w + "font");
                        if (att != null) fonts.Add(att.Value);
                    }
                }
            }
            catch
            { }

            fonts.Sort();

            return fonts.Distinct().ToList<string>();
        }

        private void MoveBookmarkToCellInTable(bool moveit) //spirit 55681
        {
            ///<summary>
            ///BookMark is moved from outside the Row to inside the Cell 
            ///</summary>
            if (this._doc != null && moveit)
            {
                try
                {
                    foreach (XElement bookmarkStart in this._doc.XPathSelectElements("//w:bookmarkStart[@w:id and @w:name and ancestor::w:tbl]", this._nsm).Reverse())
                    {
                        XAttribute name = bookmarkStart.Attribute(WordML._w + "name");
                        if (name != null && !Regex.IsMatch(name.Value, @"^(_log\d+)$"))
                        {
                            XAttribute id = bookmarkStart.Attribute(WordML._w + "id");
                            if (id != null)
                            {
                                XElement bookmarkEnd = this._doc.XPathSelectElements(string.Format("//w:bookmarkEnd[@w:id='{0}' and parent::w:tbl]", id.Value), this._nsm).LastOrDefault();
                                if (bookmarkEnd != null)
                                {
                                    XNode N1 = bookmarkEnd.PreviousNode;
                                    if (N1 != null && N1.NodeType == XmlNodeType.Element)
                                    {
                                        XElement E1 = N1 as XElement;
                                        if (E1 != null && Regex.IsMatch(E1.Name.LocalName, @"^(tr)$", RegexOptions.IgnoreCase))
                                        {
                                            XElement E2 = E1.Elements(WordML._w + "tc").LastOrDefault();
                                            if (E2 != null)
                                            {
                                                E2.Add(bookmarkEnd);
                                                bookmarkEnd.Remove();
                                            }
                                        }
                                    }
                                }
                            }
                        }
                    }
                }
                catch { }
            }
        }

        public int ElementMerge(string path, XDocument xDoc, List<XName> skipAttributes = null, List<XName> mergeAttribute = null, XNode connector = null, string regexTextConnectors = @"^[\s\u00A0\u2009]*$")
        {
            int count = 0;

            if (skipAttributes == null) skipAttributes = new List<XName>();
            if (mergeAttribute == null) mergeAttribute = new List<XName>();

            foreach (XElement element in xDoc.XPathSelectElements(path, this._nsm).Reverse())
            {
                XNode pNode = element.PreviousNode;

                Stack<XText> space = new Stack<XText>();

                if (element.Name.LocalName != "DEL" && regexTextConnectors != null)
                {
                    while (pNode != null)
                    {
                        if (pNode.NodeType == XmlNodeType.Text)
                        {
                            XText text = pNode as XText;
                            if (Regex.IsMatch(text.Value, regexTextConnectors))
                            {
                                space.Push(text);
                            }
                            else
                            {
                                break;
                            }
                        }
                        else if (pNode.NodeType == XmlNodeType.Element)
                        {
                            break;
                        }
                        else if (pNode.NodeType == XmlNodeType.ProcessingInstruction)
                        {
                            break;
                        }

                        pNode = pNode.PreviousNode;
                    }
                }

                if (pNode != null)
                {
                    if (pNode.NodeType == XmlNodeType.Element)
                    {
                        XElement sibling = pNode as XElement;
                        if (sibling.Name == element.Name)
                        {
                            Dictionary<XName, List<string>> forMerging = new Dictionary<XName, List<string>>();
                            Dictionary<XName, string> attributes = new Dictionary<XName, string>();

                            foreach (XAttribute attribute in sibling.Attributes())
                            {
                                if (mergeAttribute.Contains(attribute.Name))
                                {
                                    if (!forMerging.ContainsKey(attribute.Name)) forMerging.Add(attribute.Name, new List<string>());
                                    forMerging[attribute.Name].Add(attribute.Value);
                                }
                                else if (!skipAttributes.Contains(attribute.Name))
                                {
                                    if (!attributes.ContainsKey(attribute.Name))
                                    { attributes.Add(attribute.Name, attribute.Value); }
                                }
                            }

                            foreach (XAttribute attribute in element.Attributes())
                            {
                                if (mergeAttribute.Contains(attribute.Name))
                                {
                                    if (!forMerging.ContainsKey(attribute.Name)) forMerging.Add(attribute.Name, new List<string>());
                                    forMerging[attribute.Name].Add(attribute.Value);
                                }
                                else if (!skipAttributes.Contains(attribute.Name))
                                {
                                    if (!attributes.ContainsKey(attribute.Name))
                                    { attributes.Add(attribute.Name, attribute.Value); }
                                    else if (attributes[attribute.Name] == attribute.Value)
                                    { attributes.Remove(attribute.Name); }
                                }
                            }

                            if (attributes.Count == 0)
                            {
                                if (connector != null) sibling.Add(connector);

                                while (space.Count > 0)
                                {
                                    XText text = space.Pop();
                                    sibling.Add(text);
                                    text.Remove();
                                }

                                sibling.Add(element.Nodes());

                                foreach (XName attribute in skipAttributes)
                                {
                                    XAttribute att = sibling.Attribute(attribute);
                                    if (att != null) att.Remove();
                                }

                                foreach (KeyValuePair<XName, List<string>> kvp in forMerging)
                                {
                                    XAttribute att = sibling.Attribute(kvp.Key);
                                    if (att != null)
                                        att.Value = String.Join(" ", kvp.Value);
                                    else
                                        sibling.Add(new XAttribute(kvp.Key, String.Join(" ", kvp.Value)));
                                }

                                element.Remove();

                                ++count;
                            }
                        }
                    }
                }
            }

            return count;
        }

    }
}
