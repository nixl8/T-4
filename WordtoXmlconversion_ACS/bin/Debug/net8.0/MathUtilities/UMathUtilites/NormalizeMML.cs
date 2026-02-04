using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Xml;
using System.Xml.Linq;
using System.Xml.XPath;
using System.Xml.Xsl;
using System.Text.RegularExpressions;

namespace WordtoXmlconversion.UMathUtilites
{
    public class NormalizeMML : CommonMath
    {
        XslCompiledTransform _transformMathML = null;

        public enum StackType { Stacked, Staggered, Both }

        XmlNamespaceManager _nsm = null;

        public NormalizeMML(XmlNamespaceManager nsmgr)
        {
            this._nsm = nsmgr;
        }

        public string NormalizeMath(string math, int empType, StackType type, string op, bool fraction, bool scriptSpace, bool symbolsForSpace, bool allowMultiLevelScripts, bool allowMultiLevelScriptsInStack, string operatorSpace, XName adjacent = null, bool prefixScript = false, bool UnderscoreAsMO = false, bool skipScriptLetter = false, bool bmoOperatoSpace = false, bool bOperatorSpace = false, bool bMover = false, bool bmiNormalItalic = false, bool bSkipSubSubMi = true)
        {
            string res = string.Empty;
            XDocument doc = XDocument.Parse(math, LoadOptions.PreserveWhitespace);

            this.Normalize(doc.XPathSelectElements("//mml:math", this._nsm), empType, type, op, fraction, scriptSpace, symbolsForSpace, allowMultiLevelScripts, allowMultiLevelScriptsInStack, operatorSpace, adjacent, prefixScript, UnderscoreAsMO, skipScriptLetter, bmoOperatoSpace, bOperatorSpace, bMover, bmiNormalItalic, bSkipSubSubMi);

            XElement E1 = doc.XPathSelectElement("//mml:*", this._nsm);
            if (E1 == null) { res = doc.ToString(); }

            return res;
        }

        public static XslCompiledTransform XSLComiledTranformProcess(string FileNAme)
        {
            XslCompiledTransform ct = new XslCompiledTransform(false);
            ct.Load(FileNAme);
            return ct;
        }

        public void Normalize(IEnumerable<XElement> elements, int empType, StackType type, string op, bool fraction, bool scriptSpace, bool symbolsForSpace, bool allowMultiLevelScripts, bool allowMultiLevelScriptsInStack, string operatorSpace, XName adjacent = null, bool prefixScript = false, bool UnderscoreAsMO = false, bool skipScriptLetter = false, bool bmoOperatoSpace = false, bool bOperatorSpace = false, bool bMover = false, bool bOverline = false, bool bmiNormalItalic = false, bool bSkipSubSubMi=true, bool bRemoveFunctionsSpaces = false, bool bRetainColorInMath = false, bool bRemovePrimeSup = false, bool bRemoveDegreeSpaces = false, bool otherLangDot = false,bool thinspace=false,string supportfilepath = null)
        {
            //if (!this.IsAuthenticated()) throw new Exception("Undefined Procedure!");            

            if (elements == null) throw new Exception("Null or empty math!");

            //Miscellaneous.Cryptography cryptography = new Miscellaneous.Cryptography();
            //cryptography.EnwordPhrase = this._key;
            //cryptography.SaltValue = this._key + this._key;

            XslCompiledTransform transform = new XslCompiledTransform(true);
            this._transformMathML = XSLComiledTranformProcess(Path.Combine(supportfilepath, "MML2XML.xsl"));

            //transform.Load(new XmlTextReader(Path.Combine(supportfilepath, "MML2XML.xsl"), XmlNodeType.Document, null));
            if (thinspace) { operatorSpace = "\u2009"; }//190634
            XsltArgumentList argList = new XsltArgumentList();
            argList.AddParam("EmphasisType", string.Empty, empType);
            argList.AddParam("OperatorSpace", string.Empty, operatorSpace);            


            foreach (XElement element in elements.Reverse())
            {
                XElement E0 = new XElement(element);
                if (E0.Descendants().Where(n => n.Attribute("mathbackground") != null).FirstOrDefault() != null) continue;   //spirit 15877                 
                if (E0.Descendants().Where(n => n.Attribute("fontfamily") != null).FirstOrDefault() != null) continue;
                if (bSkipSubSubMi == false)
                { if (E0.Descendants().Where(x => x.Name.LocalName == "msub").Elements().Where(x => x.Name.LocalName == "msub").Elements().Where(x => x.Name.LocalName == "mi" && x.NextNode != null && ((XElement)x.NextNode).Name.LocalName == "mi").FirstOrDefault() != null) continue; }//58770

                if (skipScriptLetter && Regex.IsMatch(element.Value, @"^(\u2113|\u212F|\u2134|\u210A|\u1D4B6|\u1D4B7|\u1D4B8|\u1D4B9|\u1D4BB|\u1D4BD|\u1D4BE|\u1D4BF|\u1D4C0|\u1D4C1|\u1D4C2|\u1D4C3|\u1D4C5|\u1D4C6|\u1D4C7|\u1D4C8|\u1D4C9|\u1D4CA|\u1D4CB|\u1D4CC|\u1D4CD|\u1D4CE|\u1D4CF|\u1D4EA|\u1D4EB|\u1D4EC|\u1D4ED|\u1D4EE|\u1D4EF|\u1D4F0|\u1D4F1|\u1D4F2|\u1D4F3|\u1D4F4|\u1D4F5|\u1D4F6|\u1D4F7|\u1D4F8|\u1D4F9|\u1D4FA|\u1D4FB|\u1D4FC|\u1D4FD|\u1D4FE|\u1D4FF|\u1D500|\u1D501|\u1D502|\u1D503|\u210B|\u2110|\u2112|\u211B|\u212C|\u2130|\u2131|\u2133|\uA7AC|\u1D49C|\u1D49E|\u1D49F|\u1D4A2|\u1D4A5|\u1D4A6|\u1D4A9|\u1D4AA|\u1D4AB|\u1D4AC|\u1D4AE|\u1D4AF|\u1D4B0|\u1D4B1|\u1D4B2|\u1D4B3|\u1D4B4|\u1D4B5|\u1D4D0|\u1D4D1|\u1D4D2|\u1D4D3|\u1D4D4|\u1D4D5|\u1D4D6|\u1D4D7|\u1D4D8|\u1D4D9|\u1D4DA|\u1D4DB|\u1D4DC|\u1D4DD|\u1D4DE|\u1D4DF|\u1D4E0|\u1D4E1|\u1D4E2|\u1D4E3|\u1D4E4|\u1D4E5|\u1D4E6|\u1D4E7|\u1D4E8|\u1D4E9)$")) continue; //PG4586::Vinothini - Spirit #:50139
                else if(skipScriptLetter && Regex.IsMatch(element.Value, @"^(𝒶|𝒷|𝒸|𝒹|𝒻|𝒽|𝒾|𝒿|𝓀|𝓂|𝓃|𝓅|𝓆|𝓇|𝓈|𝓉|𝓊|𝓋|𝓌|𝓍|𝓎|𝓏|𝒜|𝒞|𝒟|𝒢|𝒥|𝒦|𝒩|𝒪|𝒫|𝒬|𝒮|𝒯|𝒰|𝒱|𝒲|𝒳|𝒴|𝒵)$")) continue;

                foreach (XElement mo in element.Descendants().Where(n => n.Name.LocalName == "mo" && Regex.IsMatch(n.Value, "^(\u005F|\u0394|\u03B4|\u1D5F|\u2202|\u2206)$")).Reverse()) // removed :: \u2207
                {
                    if (UnderscoreAsMO && Regex.IsMatch(mo.Value, "^(\u005F)$")) { continue; } //PG4586::Vinothini - Spirit #:52342
                    XElement mtext = new XElement(mo.Name.Namespace + "mtext", mo.Attributes(), mo.Nodes());
                    mo.ReplaceWith(mtext);
                }
                
                if (bMover)  //PG4586::Vinothini - Spirit #: 53937
                {
                    foreach (XElement mo in element.Descendants().Where(n => n.Name.LocalName == "mo" && Regex.IsMatch(n.Value, "^(\u00AF)$")).Reverse())
                    { mo.Value = "\u0305"; }

                    foreach (XElement mo in element.Descendants().Where(n => n.Name.LocalName == "mo" && Regex.IsMatch(n.Value, "^(\u2192)$")).Reverse())
                    { mo.Value = "\u20d7"; }
                }

                string tempString = element.ToString();//55101
                if (bmoOperatoSpace)
                {
                    tempString = Regex.Replace(tempString, @"<mml:mo>,<\/mml:mo>", "<mml:mn>,</mml:mn>", RegexOptions.IgnoreCase);
                    tempString = Regex.Replace(tempString, @"<mml:mo>\+<\/mml:mo>", "<mml:mn>+</mml:mn>", RegexOptions.IgnoreCase);//57276 
                    tempString = Regex.Replace(tempString, @"<mml:mo>\-<\/mml:mo>", "<mml:mn>-</mml:mn>", RegexOptions.IgnoreCase);//57276 
                }
                if (bmiNormalItalic)
                {
                    tempString = Regex.Replace(tempString, @"<mml:mi mathvariant=""normal"">(.)<\/mml:mi>", "<mml:mi>$1</mml:mi>", RegexOptions.IgnoreCase);
                }
                
                XPathDocument xpd = new XPathDocument(new StringReader(tempString));
                using (StringWriter sr = new StringWriter())
                {
                    //transform.Transform(xpd.CreateNavigator(), argList, sr);
                    _transformMathML.Transform(xpd.CreateNavigator(), argList, sr);

                    string txt = sr.ToString();
                    txt = Regex.Replace(txt, @"[\u2009]+(" + MathML._trigonometry + @")\b", "\u2009$1");
                    txt = Regex.Replace(txt, @"\b(" + MathML._trigonometry + @")[\u2009]+([\(\[])", "$1$2");

                    if (bOperatorSpace) //Spirit #:53951
                    {
                        txt = Regex.Replace(txt, @"\u00A0([\u002B\u003D\u007E\u00B1\u00D7\u00F7\u2020\u2021\u2208\u2209\u220B\u220F\u2210\u2211\u2212\u2213\u2214\u2217\u2218\u2219\u221D\u2225\u2227\u2228\u2229\u222A\u222B\u222C\u222D\u222E\u222F\u2230\u2231\u2232\u2233\u2234\u2235\u2238\u223C\u223D\u2240\u2243\u2244\u2245\u2247\u2248\u2249\u224A\u224D\u224E\u224F\u2250\u2251\u2252\u2253\u2256\u2257\u225C\u2260\u2261\u2262\u2264\u2265\u2266\u2267\u226A\u226B\u226C\u226E\u226F\u2270\u2271\u2272\u2273\u2276\u2277\u227A\u227B\u227C\u227D\u227E\u227F\u2282\u2283\u2286\u2287\u228E\u228F\u2290\u2291\u2292\u2293\u2294\u2295\u2296\u2297\u2298\u2299\u229A\u229B\u229D\u229E\u229F\u22A0\u22A1\u22A2\u22A3\u22A5\u22A8\u22A9\u22AA\u22B2\u22B3\u22B4\u22B5\u22BA\u22C0\u22C1\u22C2\u22C3\u22C4\u22C5\u22C6\u22C7\u22C8\u22C9\u22CA\u22CB\u22CC\u22CD\u22CE\u22CF\u22D0\u22D1\u22D2\u22D3\u22D4\u22D6\u22D7\u22D8\u22D9\u22DA\u22DB\u22DC\u22DD\u22DE\u22DF\u25B3\u2A00\u2A01\u2A02\u2A03\u2A04\u2A05\u2A06]+)\u00A0", " $1 ");
                        txt = Regex.Replace(txt, @"(<space width=""0.25em""[ ]?/>|<space width=""0.5em""[ ]?/>|\u2009)(,)", " ,");
                        txt = Regex.Replace(txt, @"(,)(<space width=""0.25em""[ ]?/>|<space width=""0.5em""[ ]?/>|\u2009)", ", ");
                        txt = Regex.Replace(txt, @"(,)(<space width=""0.25em""[ ]?/>|<space width=""0.5em""[ ]?/>|\u2009|\u0020)+([0-9]+)", "$1$3");
                    }
                    else
                    {
                        string oper = @"\u002B\u003D\u007E\u00B1\u00D7\u00F7\u2020\u2021\u2208\u2209\u220B\u220F\u2210\u2211\u2212\u2213\u2214\u2217\u2218\u2219\u221D\u2225\u2227\u2228\u2229\u222A\u222B\u222C\u222D\u222E\u222F\u2230\u2231\u2232\u2233\u2234\u2235\u2238\u223C\u223D\u2240\u2243\u2244\u2245\u2247\u2248\u2249\u224A\u224D\u224E\u224F\u2250\u2251\u2252\u2253\u2256\u2257\u225C\u2260\u2261\u2262\u2264\u2265\u2266\u2267\u226A\u226B\u226C\u226E\u226F\u2270\u2271\u2272\u2273\u2276\u2277\u227A\u227B\u227C\u227D\u227E\u227F\u2282\u2283\u2286\u2287\u228E\u228F\u2290\u2291\u2292\u2293\u2294\u2295\u2296\u2297\u2298\u2299\u229A\u229B\u229D\u229E\u229F\u22A0\u22A1\u22A2\u22A3\u22A5\u22A8\u22A9\u22AA\u22B2\u22B3\u22B4\u22B5\u22BA\u22C0\u22C1\u22C2\u22C3\u22C4\u22C5\u22C6\u22C7\u22C8\u22C9\u22CA\u22CB\u22CC\u22CD\u22CE\u22CF\u22D0\u22D1\u22D2\u22D3\u22D4\u22D6\u22D7\u22D8\u22D9\u22DA\u22DB\u22DC\u22DD\u22DE\u22DF\u25B3\u2A00\u2A01\u2A02\u2A03\u2A04\u2A05\u2A06";
                        txt = Regex.Replace(txt, @"(.|,|;)(\u0020|\u00A0)(<space width=""0.25em""[ ]?/>|<space width=""0.5em""[ ]?/>|\u2009)", "$1$3");
                    }

                    if (otherLangDot) //STAMPS #: 341448
                    {
                        txt = Regex.Replace(txt, @"(\d+(<[/]?(mml\:)?(\w+)(\s+[^<>]*|)>)?[,])(\u0020|\u00A0|<space width=""0.25em""[ ]?/>|<space width=""0.5em""[ ]?/>|\u2009)((<(mml\:)?(\w+)(\s+[^<>]*|)>)?\d+)", "$1$7");
                    }

                    if (bRemoveFunctionsSpaces)
                    {
                        txt = Regex.Replace(txt, @"\b(exp)[\u0020\u00A0]+(\()[\u0020\u00A0]+", "$1$2");
                    }

                    #region Spirit #: 77307
                    if (bRemoveDegreeSpaces)
                    {
                        string oper = @"\u002B\u003D\u007E\u00B1\u00D7\u00F7\u2020\u2021\u2208\u2209\u220B\u220F\u2210\u2211\u2212\u2213\u2214\u2217\u2218\u2219\u221D\u2225\u2227\u2228\u2229\u222A\u222B\u222C\u222D\u222E\u222F\u2230\u2231\u2232\u2233\u2234\u2235\u2238\u223C\u223D\u2240\u2243\u2244\u2245\u2247\u2248\u2249\u224A\u224D\u224E\u224F\u2250\u2251\u2252\u2253\u2256\u2257\u225C\u2260\u2261\u2262\u2264\u2265\u2266\u2267\u226A\u226B\u226C\u226E\u226F\u2270\u2271\u2272\u2273\u2276\u2277\u227A\u227B\u227C\u227D\u227E\u227F\u2282\u2283\u2286\u2287\u228E\u228F\u2290\u2291\u2292\u2293\u2294\u2295\u2296\u2297\u2298\u2299\u229A\u229B\u229D\u229E\u229F\u22A0\u22A1\u22A2\u22A3\u22A5\u22A8\u22A9\u22AA\u22B2\u22B3\u22B4\u22B5\u22BA\u22C0\u22C1\u22C2\u22C3\u22C4\u22C5\u22C6\u22C7\u22C8\u22C9\u22CA\u22CB\u22CC\u22CD\u22CE\u22CF\u22D0\u22D1\u22D2\u22D3\u22D4\u22D6\u22D7\u22D8\u22D9\u22DA\u22DB\u22DC\u22DD\u22DE\u22DF\u25B3\u2A00\u2A01\u2A02\u2A03\u2A04\u2A05\u2A06";
                        txt = Regex.Replace(txt, @"(\u2009|\u00A0|\u0020)([\u00B0\u00BA])(\u2009|\u00A0|\u0020)(?![" + oper + @"])", "$2");
                        txt = Regex.Replace(txt, @"(?<!" + oper + ")(\u2009|\u00A0|\u0020)([\u00B0\u00BA])(?![" + oper + @"])", "$2");
                        txt = Regex.Replace(txt, @"([\u00B0\u00BA])(\u2009|\u00A0|\u0020)(?![" + oper + @"])", "$1");
                    }
                    #endregion

                    if (!string.IsNullOrWhiteSpace(this._common_text))
                    {
                        txt = Regex.Replace(txt, @"\b(" + this._common_text + @")[\u2009]+", "$1 ", RegexOptions.IgnoreCase);
                        txt = Regex.Replace(txt, @"[\u2009]+(" + this._common_text + @")\b", " $1", RegexOptions.IgnoreCase);
                        txt = Regex.Replace(txt, @"<space width=""0.5em""[ ]?/>(" + this._common_text + @")<space width=""0.5em""[ ]?/>", " $1 ", RegexOptions.IgnoreCase);
                        txt = Regex.Replace(txt, @"<space width=""0.25em""[ ]?/>(" + this._common_text + @")<space width=""0.25em""[ ]?/>", " $1 ", RegexOptions.IgnoreCase);
                    }

                    XDocument xml = XDocument.Parse(txt, LoadOptions.None);

                    if (!allowMultiLevelScripts)
                    {
                        XElement E1 = xml.XPathSelectElement("//sub//sub | //sub//sup | //sup//sub | //sup//sup", this._nsm);
                        if (E1 != null) continue;
                    }
                    else if (!allowMultiLevelScriptsInStack)
                    {
                        XElement E1 = xml.XPathSelectElement("//stack//sub//sub | //stack//sub//sup | //stack//sup//sub | //stack//sup//sup", this._nsm);
                        if (E1 != null) continue;
                    }

                    if (bRetainColorInMath)
                    {
                        foreach (XElement E1 in xml.XPathSelectElements("//mml:mstyle[@mathcolor] | //mml:mrow[@mathcolor] | //mml:none[@mathcolor] | //mml:mprescripts[@mathcolor]", this._nsm))
                        {
                            XAttribute code = E1.Attribute("mathcolor");
                            if (code != null)
                            {
                                code.Remove();
                                E1.ReplaceWith(new XElement("color", new XAttribute("code", code.Value), E1.Nodes()));
                            }
                        }

                        foreach (XElement E1 in xml.XPathSelectElements("//color[@code]", this._nsm))
                        {
                            XAttribute code = E1.Attribute("code");
                            if (code != null)
                            { code.Value = Regex.Replace(code.Value, @"^(\#)", string.Empty); }
                        }
                    }
                    else
                    {
                        foreach (XElement E1 in xml.XPathSelectElements("//color", this._nsm))
                        { E1.ReplaceWith(E1.Nodes()); }
                    }

                    foreach (XElement E1 in xml.XPathSelectElements("//mml:mrow | //mml:none | //mml:mprescripts | //mml:mstyle[not(@*)]", this._nsm).Reverse())
                    { E1.ReplaceWith(E1.Nodes()); }

                    foreach (XElement E1 in xml.XPathSelectElements("//stack/sup | //stack/sub", this._nsm).Reverse())
                    { if (WordtoXmlconversion.XML_Utility.IsEmptyElement(E1)) E1.Remove(); }

                    foreach (XElement E1 in xml.XPathSelectElements("//stack[not(child::sup) or not(child::sub)]", this._nsm).Reverse())
                    { E1.ReplaceWith(E1.Nodes()); }

                    if (type == StackType.Staggered)
                    {
                        XElement E1 = xml.XPathSelectElement("//sub[ancestor::stack] | //sup[ancestor::stack]", this._nsm);
                        if (E1 != null) continue;
                    }
                    else if (type == StackType.Stacked)
                    {
                        XElement E1 = xml.XPathSelectElement("//sub[not(ancestor::stack) and following-sibling::node()[1][self::sup]] | //sup[not(ancestor::stack) and following-sibling::node()[1][self::sub]]", this._nsm);
                        if (E1 != null) continue;
                    }

                    if (!fraction)
                    {
                        XElement E1 = xml.XPathSelectElement("//fraction | //numer | //denom", this._nsm);
                        if (E1 != null) continue;
                    }

                    if (symbolsForSpace)
                    {
                        foreach (XElement E1 in xml.XPathSelectElements("//space[@width]", this._nsm).Reverse())
                        {
                            XAttribute A1 = E1.Attribute("width");
                            if (A1 != null)
                            {
                                Match width = Regex.Match(A1.Value, @"^([\-\u2212]?(\d+\.?\d*|\d*\.\d+))(em|)$");
                                if (width.Success)
                                {
                                    float em = 0F;

                                    if (float.TryParse(width.Groups[1].Value, out em))
                                    {
                                        string space = string.Empty;
                                        if (CommonMath.TryGetSpaceString(em, out space))
                                        {
                                            E1.ReplaceWith(new XText(space));
                                        }
                                    }
                                }
                            }
                        }
                    }
                    else
                    {
                        foreach (XElement E1 in xml.XPathSelectElements("//space[@width]", this._nsm).Reverse())
                        {
                            XAttribute A1 = E1.Attribute("width");
                            if (A1 != null)
                            {
                                Match width = Regex.Match(A1.Value, @"^([\-\u2212]?(\d+\.?\d*|\d*\.\d+))(em|)$");
                                if (width.Success)
                                {
                                    float em = 0F;

                                    if (float.TryParse(width.Groups[1].Value, out em))
                                    {
                                        if (0.24 <= em && em <= 0.26)
                                        {
                                            E1.ReplaceWith(new XText(" "));
                                        }
                                    }
                                }
                            }
                        }
                    }

                    if (!scriptSpace)
                    {
                        foreach (XElement E1 in xml.XPathSelectElements("//sup | //sub", this._nsm).Reverse())
                        {
                            foreach (XText T2 in E1.DescendantNodes().Where(N => N.NodeType == XmlNodeType.Text))
                            {
                                if (T2.Value.Contains("\u2009")) T2.Value = T2.Value.Replace("\u2009", String.Empty);
                            }
                        }
                    }

                    //if (!useNBSP)
                    //{
                    //    foreach (XText T2 in xml.DescendantNodes().Where(N => N.NodeType == XmlNodeType.Text))
                    //    {
                    //        if (T2.Value.Contains("\u00A0")) T2.Value = T2.Value.Replace("\u00A0", " ");
                    //    }
                    //}
                    
                    if (!prefixScript)
                    {
                        foreach (XElement E1 in xml.XPathSelectElements("//sup[@loc] | //sub[@loc]", this._nsm))
                        {
                            E1.SetAttributeValue("loc", null);
                        }
                    }
                    
                    #region STAMS #: 225114
                    if (bRemovePrimeSup)
                    {
                        foreach (XElement E2 in xml.XPathSelectElements("//Spice3G[@action='normalize']//sup").Reverse())
                        {
                            if (Regex.IsMatch(E2.Value, "^(\u2032|\u2033|\u2034)+$"))
                            { E2.ReplaceWith(E2.Nodes()); }
                        }
                    }
                    #endregion


                    if (bMover) //PG4586::Vinothini - Spirit #: 53937
                    {
                        XElement E3 = xml.XPathSelectElement("//mml:mover", this._nsm);
                        if (E3 != null && E3.Value.Length==2)
                        {
                            foreach (XElement E1 in xml.XPathSelectElements("//mml:mover", this._nsm).Reverse())
                            {
                                if (Regex.IsMatch(E1.Value, @"(\u0305)$", RegexOptions.IgnoreCase) && bOverline) //Spirit #: 63499 //Spirit #:64075 -bOverline
                                {
                                    List<char> charValues = E1.Value.ToCharArray().ToList();
                                    charValues.Remove('\u0305');
                                    if (charValues.Count > 1)
                                    {
                                        foreach (XText text in E1.DescendantNodes().OfType<XText>())
                                        { text.Value = Regex.Replace(text.Value, "\u0305", string.Empty); }

                                        E1.ReplaceWith(new XElement("overline", E1.Nodes()));
                                    }
                                    else
                                    { E1.ReplaceWith(E1.Nodes()); }
                                }
                                else { E1.ReplaceWith(E1.Nodes()); }
                            }

                            foreach (XElement E2 in xml.XPathSelectElements("//italic", this._nsm).Reverse())
                            {
                                XNode NN = E2.NextNode;
                                if (NN != null)
                                {
                                    if (NN.NodeType == XmlNodeType.Text)
                                    {
                                        XText text = NN as XText;
                                        if (string.IsNullOrEmpty(text.Value) || Regex.IsMatch(text.Value, @"^(\u0305)$"))
                                        { E2.Add(text); NN.Remove(); }
                                    }
                                }
                            }
                        }

                        foreach (XElement E2 in xml.XPathSelectElements("//italic", this._nsm).Reverse())
                        {
                            XNode NN = E2.NextNode;
                            while (NN != null)
                            {
                                if (NN.NodeType == XmlNodeType.Text)
                                {
                                    XText text = NN as XText;
                                    if (string.IsNullOrEmpty(text.Value) || Regex.IsMatch(text.Value, @"^(\u20d7)$"))
                                    { E2.Add(text); NN.Remove(); NN = E2.NextNode; }
                                    else if (string.IsNullOrEmpty(text.Value) || Regex.IsMatch(text.Value, @"^(\u0302)$"))
                                    { E2.Add(text); NN.Remove(); break; }
                                    else { break; }
                                }
                                else break;
                            }
                        }
                    }

                    #region Spirit #: 59947	
                    if (bOperatorSpace)
                    {
                        foreach (XElement E2 in xml.XPathSelectElements("//Spice3G[@action='normalize']").Reverse())
                        {
                            foreach (XElement E1 in E2.Elements().Reverse())
                            {
                                if (Regex.IsMatch(E1.Value, "^([\u002B\u003D\u007E\u00B1\u00D7\u00F7\u2020\u2021\u2208\u2209\u220B\u220F\u2210\u2211\u2212\u2213\u2214\u2217\u2218\u2219\u221D\u2225\u2227\u2228\u2229\u222A\u222B\u222C\u222D\u222E\u222F\u2230\u2231\u2232\u2233\u2234\u2235\u2238\u223C\u223D\u2240\u2243\u2244\u2245\u2247\u2248\u2249\u224A\u224D\u224E\u224F\u2250\u2251\u2252\u2253\u2256\u2257\u225C\u2260\u2261\u2262\u2264\u2265\u2266\u2267\u226A\u226B\u226C\u226E\u226F\u2270\u2271\u2272\u2273\u2276\u2277\u227A\u227B\u227C\u227D\u227E\u227F\u2282\u2283\u2286\u2287\u228E\u228F\u2290\u2291\u2292\u2293\u2294\u2295\u2296\u2297\u2298\u2299\u229A\u229B\u229D\u229E\u229F\u22A0\u22A1\u22A2\u22A3\u22A5\u22A8\u22A9\u22AA\u22B2\u22B3\u22B4\u22B5\u22BA\u22C0\u22C1\u22C2\u22C3\u22C4\u22C5\u22C6\u22C7\u22C8\u22C9\u22CA\u22CB\u22CC\u22CD\u22CE\u22CF\u22D0\u22D1\u22D2\u22D3\u22D4\u22D6\u22D7\u22D8\u22D9\u22DA\u22DB\u22DC\u22DD\u22DE\u22DF\u25B3\u2A00\u2A01\u2A02\u2A03\u2A04\u2A05\u2A06]+)$"))
                                {
                                    XNode pNode = E1.PreviousNode;
                                    if (pNode != null && pNode.NodeType == XmlNodeType.Text)
                                    {
                                        XText text = pNode as XText;
                                        if (text.Value == "\u00A0")
                                        {
                                            text.Value = "\u0020";
                                        }
                                    }
                                    XNode nNode = E1.NextNode;
                                    if (nNode != null && nNode.NodeType == XmlNodeType.Text)
                                    {
                                        XText text = nNode as XText;
                                        if (text.Value == "\u00A0")
                                        {
                                            text.Value = "\u0020";
                                        }
                                    }
                                }
                            }
                        }
                    }
                    #endregion


                    {
                        XElement E1 = xml.XPathSelectElement("//mml:*", this._nsm);
                        if (E1 != null) continue;
                    }

                    if (adjacent != null)
                    {
                        XElement A1 = new XElement(adjacent, xml.Root.Nodes());
                        element.AddBeforeSelf(A1);
                    }
                    else
                    {
                        element.ReplaceWith(xml.Root);
                    }
                    //element.ReplaceWith(xml.Root.Nodes());
                }
            }
        }


    }
}
