using DocumentFormat.OpenXml.Drawing;
using DocumentFormat.OpenXml.Drawing.Charts;
using DocumentFormat.OpenXml.ExtendedProperties;
using DocumentFormat.OpenXml.Office2016.Excel;
using Newtonsoft.Json.Linq;
using RestSharp;
using System;
using System.Collections.Generic;
using System.Data;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Xml;
using System.Xml.Linq;
using System.Xml.XPath;
using static WordtoXmlconversion.MainConversion;
using static WordtoXmlconversion.MainConversion.references;

namespace WordtoXmlconversion
{
    partial class ExportXml
    {
        readonly XNamespace _pkg = "http://schemas.microsoft.com/office/2006/xmlPackage";
        readonly XNamespace _w = "http://schemas.openxmlformats.org/wordprocessingml/2006/main";

        string preListStyle = string.Empty;
        List<XElement> groupListItemRange = null;
        bool unnumberList = false;
        string mainListStyle = string.Empty;
        string subListStyle = string.Empty;
        enum THeadType { Unknown = 0, Shading = 1, Style = 2 }
        protected string CleanXML(string xml, XmlType xmlType)
        {


            switch (xmlType)
            {
                case XmlType.JATS_ACS:
                case XmlType.BITS_CUP:
                    break;
                default:
                    //foreach (KeyValuePair<string, string> kvp in XML_Utility.SpecialSymbols(ref this._pathInfo))
                    //{ if (xml.Contains(kvp.Key)) xml = xml.Replace(kvp.Key, kvp.Value); }
                    break;
            }

            #region Few Clean
            {
                XDocument doc = XDocument.Parse(xml, LoadOptions.PreserveWhitespace);

                xml = doc.ToString(SaveOptions.DisableFormatting);
            }
            #endregion

            xml = xml.Replace("&lt;ACPMML&gt;", "<ACPMML>").Replace("&lt;/ACPMML&gt;", "</ACPMML>").Replace("&lt;ACPMML&gt;", "<ACPMML>").Replace("&lt;/pice3GMathML&gt;", "</ACPMML>"); //spirit 32867 :: included "&lt;pice3GMathML&gt;"
            xml = xml.Replace(" xmlns=\"http://www.w3.org/1998/Math/MathML\"", "");
            MatchCollection MO = Regex.Matches(xml, "<ACPMML>");
            MatchCollection MC = Regex.Matches(xml, "</ACPMML>");




            bool bMathTypeToPlainTex = false;

            if (bMathTypeToPlainTex && this._pathInfo.DTD != "CUP-JATS_1.2") bMathTypeToPlainTex = false;

            if ((!bMathTypeToPlainTex) && (!_AAHeader))
            {
                if (MO.Count != MC.Count)
                {
                    Console.WriteLine("ACPMML tag Open count: " + MO.Count);
                    Console.WriteLine("ACPMML tag Close count: " + MC.Count);

                    Console.WriteLine("Some equations are not converted properly!");
                }
                else if (MO.Count != this._MathType + this._TextMath)
                {
                    Console.WriteLine("Tool converted Eq. : " + MO.Count);
                    Console.WriteLine("Total mathtype Eq. : " + Convert.ToString(this._MathType + this._TextMath));
                    Console.WriteLine("Some MathType equations are not converted properly!");
                }
            }



            return XML_Utility.CleanJunk(xml, xmlType);
        }
        protected bool AddAtFront(XElement element1, XElement element2)
        {
            if (string.IsNullOrWhiteSpace(element1.Value))
                return true;
            else if (string.IsNullOrWhiteSpace(element2.Value))
                return true;
            else
            {
                bool fe = Regex.IsMatch(element1.Value, @"[\p{IsArabic}\p{IsHebrew}][\s\u00A0\u2009]*$");
                bool bs = Regex.IsMatch(element2.Value, @"^[\s\u00A0\u2009]*[\p{IsArabic}\p{IsHebrew}]");
                return fe && bs;
            }
        }
        protected bool CanMerge(XElement element1, XElement element2)
        {
            if (element1.HasElements || element2.HasElements)
                return true;
            else if (string.IsNullOrWhiteSpace(element1.Value))
                return true;
            else if (string.IsNullOrWhiteSpace(element2.Value))
                return true;
            else
            {
                bool fe = Regex.IsMatch(element1.Value, @"[\p{IsArabic}\p{IsHebrew}][\s\u00A0\u2009]*$");
                bool bs = Regex.IsMatch(element2.Value, @"^[\s\u00A0\u2009]*[\p{IsArabic}\p{IsHebrew}]");
                return !fe || !bs;
            }
        }
        protected bool IdenticalNode(XElement element1, XElement element2)
        {
            if (element1.Name.LocalName != element2.Name.LocalName) return false;

            Dictionary<string, string> attributes = new Dictionary<string, string>();

            foreach (XAttribute attribute in element1.Attributes())
            {
                attributes.Add(attribute.Name.LocalName, attribute.Value);
            }

            int same = 0;

            foreach (XAttribute attribute in element2.Attributes())
            {
                if (attributes.ContainsKey(attribute.Name.LocalName))
                {
                    if (attributes[attribute.Name.LocalName] == attribute.Value)
                    {
                        ++same;
                        continue;
                    }
                }

                return false;
            }

            return (attributes.Count == same);
        }
        protected int Swap(ref XDocument doc, string element1, string element2)
        {
            int count = 0;
            do
            {
                XElement E2 = doc.XPathSelectElement(string.Format("//{0}/{1}", element1, element2));
                if (E2 == null) return count;
                XElement E1 = E2.Parent;
                foreach (XElement E3 in E1.Elements(element2).Reverse())
                { E3.ReplaceWith(E3.Nodes()); }
                XElement E4 = new XElement(element2, E2.Attributes(), E1);
                E1.AddBeforeSelf(E4);
                E1.Remove();
                ++count;
            }
            while (true);
        }

        protected int SwapChildElement(ref XDocument doc, string element1, string element2, string childAttrib, string childAttribValue)
        {
            int count = 0;
            do
            {
                XElement E2 = doc.XPathSelectElement(string.Format("//{0}/{1}", element1, element2));
                if (E2 == null) return count;
                XElement E1 = E2.Parent;
                foreach (XElement E3 in E1.Elements(element2).Where(r => r.Attribute(childAttrib) != null && !string.IsNullOrWhiteSpace(r.Attribute(childAttrib).Value) && Regex.IsMatch(r.Attribute(childAttrib).Value, childAttribValue, RegexOptions.IgnoreCase)).Reverse())
                { E3.ReplaceWith(E3.Nodes()); }
                XElement E4 = new XElement(element2, E2.Attributes(), E1);
                E1.AddBeforeSelf(E4);
                E1.Remove();
                ++count;
            }
            while (true);
        }

        private void ProcessFootnoteEndnoteLink(ref XDocument doc)
        {
            Dictionary<string, string> _dictNotes = new Dictionary<string, string>();
            foreach (XElement FEN in doc.XPathSelectElements("//notes[(@type='endnotes')]/note[(@id) and descendant::bookmark[@name]] | //notes[(@type='footnotes')]/note[(@id) and descendant::bookmark[@name]]").Reverse())
            {
                XElement E1 = FEN.Descendants("bookmark").FirstOrDefault();
                if (E1 != null)
                {
                    XAttribute A1 = E1.Attribute("name");
                    XAttribute A2 = FEN.Attribute("id");
                    if (A1 != null && !string.IsNullOrWhiteSpace(A1.Value) && A2 != null && !string.IsNullOrWhiteSpace(A2.Value)) { _dictNotes.Add(A1.Value, A2.Value); }
                }
            }

            foreach (XElement FENotes in doc.XPathSelectElements("//link-note-ref[@altId]").Reverse())
            {
                string linkID = string.Empty;
                XAttribute att = FENotes.Attribute("altId");
                if (att != null && !string.IsNullOrWhiteSpace(att.Value) && _dictNotes.TryGetValue(att.Value, out linkID))
                {
                    FENotes.SetAttributeValue("ref-type", "fn");
                    FENotes.SetAttributeValue("rid", linkID);
                }
            }
        }

        public string GetXmlMapping(string name)
        {
            if (this._doc != null)
            {
                string path = string.Format("//style[@name='{0}']", name);
                foreach (XElement style in this._doc.XPathSelectElements(path))
                {
                    XElement mapping = style.Element("mapping");
                    if (mapping != null)
                    {
                        if (!string.IsNullOrEmpty(mapping.Value)) return mapping.Value;
                    }
                }
            }
            return string.Empty;
        }
        protected int SwapIfOnlyChild(ref XDocument doc, string element1, string element2)
        {
            return ExportXml_Common.SwapIfOnlyChild(doc.XPathSelectElements(string.Format("//{0}[child::{1}]", element1, element2)));

        }

        private int BulkDeletion(XNode node, string value, ref Stack<XNode> nodes)
        {
            if (node != null)
            {
                nodes.Push(node);

                if (node.NodeType == XmlNodeType.Element)
                {
                    XElement element = node as XElement;
                    if (element != null)
                    {
                        if (element.Name == "DELend")
                        {
                            XAttribute attribute = element.Attribute("id");
                            if (attribute != null) return (attribute.Value == value ? 1 : -1);
                        }

                        foreach (XNode child in element.Nodes())
                        {
                            int val = this.BulkDeletion(child, value, ref nodes);
                            if (val != 0) return val;
                        }
                    }
                }

                return this.BulkDeletion(node.NextNode, value, ref nodes);
            }

            return 0;
        }

        protected void BulkDeletion(ref XDocument doc)
        {
            int count;

            do
            {
                count = 0;

                foreach (XElement E1 in doc.XPathSelectElements("//DELstart[@id]").Reverse())
                {
                    Stack<XNode> nodes = new Stack<XNode>();
                    XAttribute A1 = E1.Attribute("id");

                    if (this.BulkDeletion(E1, A1.Value, ref nodes) == 1)
                    {
                        while (nodes.Count > 0)
                        {
                            XNode N2 = nodes.Pop();
                            if (N2.NodeType == XmlNodeType.Element)
                            {
                                XElement E2 = N2 as XElement;
                                E2.ReplaceWith(E2.Nodes());
                                ++count;
                            }
                            else if (N2.NodeType == XmlNodeType.Text)
                            {
                                XElement E2 = new XElement("DEL", N2);
                                N2.ReplaceWith(E2);
                                ++count;
                            }
                        }
                    }
                }
            }
            while (count > 0);

            foreach (XElement E1 in doc.XPathSelectElements("//DELstart | //DELend").Reverse())
            { E1.Remove(); }

            //this.SwapIfOnlyChild(ref doc, "p", "DEL");
        }

        protected void MoveUp(ref XDocument doc, string path, string upto)
        {
            foreach (XElement element in doc.XPathSelectElements(path).Reverse())
            {
                XElement parent = element.Parent;
                while (parent != null)
                {
                    if (parent.Name.LocalName == upto)
                    {
                        XElement temp = new XElement(element.Name);
                        temp.Add(element.Attributes());
                        element.AddBeforeSelf(element.Nodes());
                        element.Remove();
                        temp.Add(parent);
                        parent.ReplaceWith(temp);
                        break;
                    }
                    parent = parent.Parent;
                }
            }
        }

        private void ConvertProblematicFontContentToMath(XElement element, Regex include, string font, ref List<string> textToMathFonts)
        {
            if (element == null) return;

            XElement forMath = element;
            XElement parent = forMath.Parent;

            while (parent != null)
            {
                if (parent.Name.LocalName == "S3GCC")
                {
                    XAttribute tag = parent.Attribute("tag");
                    if (tag != null)
                    {
                        if (tag.Value == "Text2MathML")
                        {
                            return;
                        }
                    }
                }
                else if (parent.Name.LocalName == "Text2MathML")
                {
                    return;
                }
                else if (include.IsMatch(parent.Name.LocalName))
                {
                    forMath = parent;
                }
                else
                {
                    break;
                }

                parent = parent.Parent;
            }

            forMath.ReplaceWith(new XElement("Text2MathML", forMath));

            if (!textToMathFonts.Contains(font)) textToMathFonts.Add(font);
        }
        private int UnwantedElemants(ref XDocument doc)
        {
            int count = 0;

            foreach (string pat in new string[]
                                        {
                                            "//span[not(@*)]",
                                            "//shading[not(@fill) or @fill='auto' or @fill='FFFFFF']",
                                            "//color[not(@code) or @code='auto' or @code='000000']",
                                            "//font[not(@name)]"
                                        })
            {
                foreach (XElement element in doc.XPathSelectElements(pat).Reverse())
                {
                    element.ReplaceWith(element.Nodes());
                    ++count;
                }
            }

            return count;
        }


        #region "change Reference mdash text to previous author node."
        protected void ReplaceMdashWithAuthor(ref XDocument doc)
        {
            int eleSeq = 0;
            XNode appendNode = null;
            this.CleanElement(ref doc, "//citation[not(child::author)]/span[@style='None'] | //citation[not(child::author)]/color"); //STAMS::436561 //STAMS::503746
            foreach (XElement mixed in doc.XPathSelectElements("//bibliography//citation", this._nsm).ToList())
            {
                eleSeq = 0;
                foreach (XNode child in mixed.Nodes())
                {
                    //Update only for mdash exist in begins
                    eleSeq += 1;
                    if (eleSeq != 1) break;

                    if (child.NodeType.ToString().Trim().ToLower() == "text" &&
                        Regex.IsMatch(((System.Xml.Linq.XText)child).Value.Trim(), "^(—)+"))
                    {

                        if (appendNode != null)
                        {
                            //Retain text exist
                            Match mDashText = Regex.Match(((System.Xml.Linq.XText)child).Value, "^(?:—)+(.*?)$");
                            string retainText = "";
                            if (mDashText.Success)
                            {
                                retainText = mDashText.Groups[1].ToString();
                            }

                            if (retainText != "")
                            {
                                child.AddAfterSelf(new XText(retainText));
                                child.ReplaceWith(appendNode);
                            }
                            else
                            {
                                child.ReplaceWith(appendNode);
                            }
                        }
                    }
                    else if (child.NodeType.ToString().Trim().ToLower() == "element") { appendNode = child; }
                }
            }
        }
        #endregion

        public List<string> GetExpandofListofElementValue(List<XElement> listSup)
        {
            List<string> listResult = new List<string>();
            foreach (var item in listSup)
            {
                string sValue = item.Value.Replace(char.ConvertFromUtf32(8211), "-");
                if (sValue.Contains(","))
                {
                    foreach (var itv in sValue.Split(",").ToList())
                    {
                        if (itv.Trim().Contains("-"))
                        {
                            try
                            {
                                for (int I = Convert.ToInt32(itv.Trim().Split('-')[0].TrimStart('[').TrimStart('(').TrimEnd(']').TrimEnd(')')); I <= Convert.ToInt32(itv.Trim().Split('-')[1].TrimStart('[').TrimStart('(').TrimEnd(']').TrimEnd(')')); I++)
                                {
                                    listResult.Add(I.ToString());
                                }
                            }
                            catch { }

                        }
                        else
                        {
                            listResult.Add(itv.Trim());
                        }
                    }
                }
                else if (sValue.Contains("-"))
                {
                    try
                    {
                        for (int I = Convert.ToInt32(sValue.Trim().Split('-')[0].TrimStart('[').TrimStart('(').TrimEnd(']').TrimEnd(')')); I <= Convert.ToInt32(sValue.Trim().Split('-')[1].TrimStart('[').TrimStart('(').TrimEnd(']').TrimEnd(')')); I++)
                        {
                            listResult.Add(I.ToString());
                        }
                    }
                    catch { }

                }
                else
                {
                    listResult.Add(sValue.Trim().Trim('[').Trim(']'));
                }
            }
            return listResult;
        }
        public List<string> GetTrimofListofElementValue(List<XElement> listRef)
        {
            List<string> listResult = new List<string>();
            foreach (var item in listRef)
            {
                listResult.Add(item.Value.Trim().TrimEnd('.').TrimStart('[').TrimStart('(').TrimEnd(']').TrimEnd(')'));
            }
            return listResult;
        }

        public static string ExpandNumbers(string supTagContent)
        {
            List<int> expandedNumbers = new List<int>();
            supTagContent = supTagContent.Replace(char.ConvertFromUtf32(8211), "-");
            supTagContent = supTagContent.Trim().TrimEnd('.').TrimStart('[').TrimStart('(').TrimEnd(']').TrimEnd(')');
            string[] parts = supTagContent.Split(',');

            foreach (string part in parts)
            {
                string trimmedPart = part.Trim();
                if (trimmedPart.Contains('-'))
                {
                    string[] rangeParts = trimmedPart.Split('-');
                    if (rangeParts.Length == 2 && int.TryParse(rangeParts[0].Trim(), out int start) && int.TryParse(rangeParts[1].Trim(), out int end))
                    {
                        for (int i = start; i <= end; i++)
                        {
                            expandedNumbers.Add(i);
                        }
                    }
                }
                else
                {
                    if (int.TryParse(trimmedPart, out int number))
                    {
                        expandedNumbers.Add(number);
                    }
                }
            }
            string collecval = "";
            expandedNumbers.ToList().ForEach(x => { collecval += x.ToString() +",";  });
            collecval = collecval.TrimEnd(',');
            return collecval;
        }

        public XElement GetCitationofGivenValue(string sValue, List<XElement> listReflabel)
        {
            List<string> listCons = new List<string>();
            XElement xTemp = new XElement("Temp");
            sValue = sValue.Replace(char.ConvertFromUtf32(8211), "-");//8211
            sValue = sValue.Replace(char.ConvertFromUtf32(8212), "-");//8212
            sValue = sValue.Replace(char.ConvertFromUtf32(8722), "-");//8722 decimal value8212
            if (sValue.Contains(","))
            {

                foreach (string sT in sValue.Split(',').ToList())
                {
                    if (sT.Contains("-"))
                    {
                        try
                        {
                            XElement xBib1 = listReflabel.Where(x => x.Parent != null && x.Parent.HasAttributes && x.Value.Trim().TrimEnd('.').TrimStart('[').TrimStart('(').TrimEnd(')').TrimEnd(']').TrimEnd('.') == Regex.Replace(sT, "([a-z])", "").Trim().Split('-')[0].Trim().TrimEnd('.').TrimStart('[').TrimStart('(').TrimEnd(')').TrimEnd(']').TrimEnd('.')).Select(x => x.Parent).FirstOrDefault();
                            XElement xBib2 = listReflabel.Where(x => x.Parent != null && x.Parent.HasAttributes && x.Value.Trim().TrimEnd('.').TrimStart('[').TrimStart('(').TrimEnd(')').TrimEnd(']').TrimEnd('.') == Regex.Replace(sT, "([a-z])", "").Trim().Split('-')[1].Trim().TrimEnd('.').TrimStart('[').TrimStart('(').TrimEnd(')').TrimEnd(']').TrimEnd('.')).Select(x => x.Parent).FirstOrDefault();
                            string checkval1 = string.Empty;
                            string checkval2 = string.Empty;
                            string tempval1 = Regex.Replace(sT, "([a-z])", "").Trim().Split('-')[0].TrimEnd('.').TrimStart('[').TrimStart('(').TrimEnd(')').TrimEnd(']').TrimEnd('.').Trim();
                            string tempval2 = Regex.Replace(sT, "([a-z])", "").Trim().Split('-')[1].TrimEnd('.').TrimStart('[').TrimStart('(').TrimEnd(')').TrimEnd(']').TrimEnd('.').Trim();

                            if (xBib1.Descendants("label").Any() && xBib2.Descendants("label").Any())
                            {
                                checkval1 = Regex.Replace(xBib1.Attribute("id").Value.Trim(), "B", "");
                                checkval2 = Regex.Replace(xBib2.Attribute("id").Value.Trim(), "B", "");
                            }
                            if (xBib1 != null && xBib2 != null && tempval1 == checkval1 && tempval2 == checkval2)
                            {
                                for (int I = Convert.ToInt32(Regex.Replace(sT, "([a-z])", "").Trim().Split('-')[0].TrimEnd('.').TrimStart('[').TrimStart('(').TrimEnd(')').TrimEnd(']').TrimEnd('.')); I <= Convert.ToInt32(Regex.Replace(sT, "([a-z])", "").Trim().Split('-')[1].TrimEnd('.').TrimStart('[').TrimStart('(').TrimEnd(')').TrimEnd(']').TrimEnd('.')); I++)
                                {
                                    XElement xBib = listReflabel.Where(x => x.Parent != null && x.Parent.HasAttributes && x.Value.Trim().TrimEnd('.').TrimStart('[').TrimStart('(').TrimEnd(')').TrimEnd(']').TrimEnd('.') == I.ToString().Trim().TrimEnd('.').TrimStart('[').TrimStart('(').TrimEnd(')').TrimEnd(']').TrimEnd('.')).Select(x => x.Parent).FirstOrDefault();
                                    if (xBib != null)
                                    {
                                        listCons.Add(xBib.Attribute("id").Value);
                                    }
                                }
                                for (int i = 0; i < listCons.Count; i++)
                                {
                                    //xTemp.Add(new XElement("link-bib", listCons[i], new XAttribute("ref-style", "superscript"), new XAttribute("altId", "BibliographyNumbered"), new XAttribute("rid", listCons[i]))); karups30122024
                                    if (i == 0 || i == listCons.Count-1)
                                    {
                                        xTemp.Add(new XElement("link-bib", listCons[i].Replace("B", "").Trim(), new XAttribute("altId", "BibliographyNumbered"), new XAttribute("rid", listCons[i])));
                                    }
                                    else if (i > 0)
                                    {
                                        if (this._client.ToUpper() == "JATS14")
                                        {
                                            xTemp.Add(new XElement("link-bib", listCons[i].Replace("B", "").Trim(), new XAttribute("altId", "BibliographyNumbered"), new XAttribute("specific-use", "suppress-in-print"), new XAttribute("rid", listCons[i])));
                                        }
                                        else
                                        {
                                            xTemp.Add(new XElement("link-bib", listCons[i].Replace("B", "").Trim(), new XAttribute("altId", "BibliographyNumbered"), new XAttribute("rid", listCons[i])));
                                        }
                                    }//"Suppress-in-print"
                                    if (i == 0)
                                    {
                                        xTemp.Add(new XText("–"));
                                    }                                    
                                }
                            }
                            else
                            {
                                xTemp.Add(new XElement("sup", sT));
                                xTemp.Add(new XText(", "));
                            }
                        }
                        catch
                        {
                            xTemp.Add(new XElement("sup", sT));
                            xTemp.Add(new XText(", "));
                        }
                    }
                    else
                    {
                        XElement xBib = listReflabel.Where(x => x.Parent != null && x.Parent.HasAttributes && x.Value.Trim().TrimEnd('.').TrimStart('[').TrimStart('(').TrimEnd(')').TrimEnd(']').TrimEnd('.') == Regex.Replace(sT, "([a-z])", "").Trim().TrimEnd('.').TrimStart('[').TrimStart('(').TrimEnd(')').TrimEnd(']').TrimEnd('.')).Select(x => x.Parent).FirstOrDefault();
                        if (xBib != null)
                        {
                            //xTemp.Add(new XElement("link-bib", listCons[i], new XAttribute("ref-style", "superscript"), new XAttribute("altId", "BibliographyNumbered"), new XAttribute("rid", listCons[i])));
                            xTemp.Add(new XElement("link-bib", sT.Trim().TrimEnd('.').TrimStart('[').TrimStart('(').TrimEnd(')').TrimEnd(']').TrimEnd('.'), new XAttribute("altId", "BibliographyNumbered"), new XAttribute("rid", xBib.Attribute("id").Value)));
                            xTemp.Add(new XText(", "));
                        }
                        else
                        {
                            xTemp.Add(new XElement("sup", sT));
                            xTemp.Add(new XText(", "));
                        }
                    }
                }
                if (xTemp.LastNode != null && xTemp.LastNode.NodeType == XmlNodeType.Text && xTemp.LastNode.ToString() == ", ") xTemp.LastNode.Remove();
            }
            else if (sValue.Contains("-"))
            {
                try
                {
                    XElement xBib1 = listReflabel.Where(x => x.Parent != null && x.Parent.HasAttributes && x.Value.Trim().TrimEnd('.').TrimStart('[').TrimStart('(').TrimEnd(')').TrimEnd(']').TrimEnd('.') == Regex.Replace(sValue, "([a-z])", "").Trim().Split('-')[0].TrimEnd('.').Trim('[').Trim('(').TrimEnd('.')).Select(x => x.Parent).FirstOrDefault();
                    XElement xBib2 = listReflabel.Where(x => x.Parent != null && x.Parent.HasAttributes && x.Value.Trim().TrimEnd('.').TrimStart('[').TrimStart('(').TrimEnd(')').TrimEnd(']').TrimEnd('.') == Regex.Replace(sValue, "([a-z])", "").Trim().Split('-')[1].TrimEnd('.').Trim(']').Trim(')').TrimEnd('.')).Select(x => x.Parent).FirstOrDefault();

                    string checkval1 = string.Empty;
                    string checkval2 = string.Empty;
                    string tempval1 = Regex.Replace(sValue, "([a-z])", "").Trim().Split('-')[0].TrimEnd('.').TrimStart('[').TrimStart('(').TrimEnd(')').TrimEnd(']').TrimEnd('.').Trim();
                    string tempval2 = Regex.Replace(sValue, "([a-z])", "").Trim().Split('-')[1].TrimEnd('.').TrimStart('[').TrimStart('(').TrimEnd(')').TrimEnd(']').TrimEnd('.').Trim();

                    if (xBib1.Descendants("label").Any() && xBib2.Descendants("label").Any())
                    {
                        checkval1 = Regex.Replace(xBib1.Attribute("id").Value.Trim(), "B", "");
                        checkval2 = Regex.Replace(xBib2.Attribute("id").Value.Trim(), "B", "");
                    }
                    if (xBib1 != null && xBib2 != null && tempval1 == checkval1 && tempval2 == checkval2)
                    {
                        for (int I = Convert.ToInt32(Regex.Replace(sValue, "([a-z])", "").Trim().Split('-')[0].TrimEnd('.').TrimStart('[').TrimStart('(').TrimEnd(')').TrimEnd(']').TrimEnd('.')); I <= Convert.ToInt32(Regex.Replace(sValue, "([a-z])", "").Trim().Split('-')[1].TrimEnd('.').TrimStart('[').TrimStart('(').TrimEnd(')').TrimEnd(']').TrimEnd('.')); I++)
                        {
                            XElement xBib = listReflabel.Where(x => x.Parent != null && x.Parent.HasAttributes && x.Value.Trim().TrimEnd('.').TrimStart('[').TrimStart('(').TrimEnd(')').TrimEnd(']').TrimEnd('.') == I.ToString().Trim().TrimEnd('.').TrimStart('[').TrimStart('(').TrimEnd(')').TrimEnd(']').TrimEnd('.')).Select(x => x.Parent).FirstOrDefault();
                            if (xBib != null)
                            {
                                listCons.Add(xBib.Attribute("id").Value);
                            }
                        }
                        for (int i = 0; i < listCons.Count; i++)
                        {
                            //xTemp.Add(new XElement("link-bib", listCons[i], new XAttribute("ref-style", "superscript"), new XAttribute("altId", "BibliographyNumbered"), new XAttribute("rid", listCons[i])));
                            if (i == 0 || i == listCons.Count-1)
                            {
                                xTemp.Add(new XElement("link-bib", listCons[i].Replace("B", "").Trim(), new XAttribute("altId", "BibliographyNumbered"), new XAttribute("rid", listCons[i])));
                            }
                            else if (i > 0)
                            {
                                if (this._client.ToUpper() == "JATS14")
                                {
                                    xTemp.Add(new XElement("link-bib", listCons[i].Replace("B", "").Trim(), new XAttribute("altId", "BibliographyNumbered"), new XAttribute("specific-use", "suppress-in-print"), new XAttribute("rid", listCons[i])));
                                }
                                else
                                {
                                    xTemp.Add(new XElement("link-bib", listCons[i].Replace("B", "").Trim(), new XAttribute("altId", "BibliographyNumbered"), new XAttribute("rid", listCons[i])));
                                }
                                }//"Suppress-in-print"
                                if (i == 0)
                            {
                                xTemp.Add(new XText("–"));
                            }
                        }
                    }
                    else
                    {
                        xTemp.Add(new XElement("sup", sValue));
                    }
                }
                catch
                {
                    xTemp.Add(new XElement("sup", sValue));
                }
            }
            else
            {
                XElement xBib = listReflabel.Where(x => x.Parent != null && x.Parent.HasAttributes && x.Parent.Attribute("id") != null && x.Value.Trim().TrimEnd('.').TrimStart('[').TrimStart('(').TrimEnd(')').TrimEnd(']').TrimEnd('.') == Regex.Replace(sValue, "([a-z])", "").Trim().TrimEnd('.').Trim('[').Trim(']').Trim('(').Trim(')').TrimEnd('.')).Select(x => x.Parent).FirstOrDefault();
                if (xBib != null)
                {
                    //<ce:cross-ref id="cf0150" refid="bb0070">
                    //xTemp.Add(new XElement("link-bib", listCons[i], new XAttribute("ref-style", "superscript"), new XAttribute("altId", "BibliographyNumbered"), new XAttribute("rid", listCons[i])));
                    xTemp.Add(new XElement("link-bib", sValue.Trim(), new XAttribute("altId", "BibliographyNumbered"), new XAttribute("rid", xBib.Attribute("id").Value)));
                }
                else
                {
                    xTemp.Add(new XElement("sup", sValue));
                }
            }
            return xTemp;
        }
        
        
        public XElement GetCitationOnlineofGivenValue(string sValue, List<XElement> listReflabel)
        {
            bool addndash = false;
            List<string> listCons = new List<string>();
            XElement xTemp = new XElement("bibref-group");
            if(sValue.Contains(char.ConvertFromUtf32(8211)))
            {
                sValue = sValue.Replace(char.ConvertFromUtf32(8211), "-");//8211
                sValue = sValue.Replace(char.ConvertFromUtf32(8212), "-");//8212
                sValue = sValue.Replace(char.ConvertFromUtf32(8722), "-");//8722 decimal value8212
                addndash = true;
            }
            if (sValue.Contains(","))
            {
                foreach (string sT in sValue.Split(',').ToList())
                {
                    if (sT.Contains("-"))
                    {
                        try
                        {
                            XElement xBib1 = listReflabel.Where(x => x.Parent != null && x.Parent.HasAttributes && x.Value.Trim().TrimEnd('.').TrimStart('[').TrimStart('(').TrimEnd(')').TrimEnd(']').TrimEnd('.') == Regex.Replace(sT, "([a-z])", "").Trim().Split('-')[0].Trim().TrimEnd('.').TrimStart('[').TrimStart('(').TrimEnd(')').TrimEnd(']').TrimEnd('.')).Select(x => x.Parent).FirstOrDefault();
                            XElement xBib2 = listReflabel.Where(x => x.Parent != null && x.Parent.HasAttributes && x.Value.Trim().TrimEnd('.').TrimStart('[').TrimStart('(').TrimEnd(')').TrimEnd(']').TrimEnd('.') == Regex.Replace(sT, "([a-z])", "").Trim().Split('-')[1].Trim().TrimEnd('.').TrimStart('[').TrimStart('(').TrimEnd(')').TrimEnd(']').TrimEnd('.')).Select(x => x.Parent).FirstOrDefault();
                            
                            string checkval1 = string.Empty;
                            string checkval2 = string.Empty;
                            string tempval1 = Regex.Replace(sT, "([a-z])", "").Trim().Split('-')[0].TrimEnd('.').TrimStart('[').TrimStart('(').TrimEnd(')').TrimEnd(']').TrimEnd('.').Trim();
                            string tempval2 = Regex.Replace(sT, "([a-z])", "").Trim().Split('-')[1].TrimEnd('.').TrimStart('[').TrimStart('(').TrimEnd(')').TrimEnd(']').TrimEnd('.').Trim();

                            if (xBib1.Descendants("label").Any() && xBib2.Descendants("label").Any())
                            {
                                checkval1 = Regex.Replace(xBib1.Attribute("id").Value.Trim(), "B", "");
                                checkval2 = Regex.Replace(xBib2.Attribute("id").Value.Trim(), "B", "");
                            }
                            if (xBib1 != null && xBib2 != null && tempval1 == checkval1 && tempval2 == checkval2)
                            {
                                for (int I = Convert.ToInt32(Regex.Replace(sT, "([a-z])", "").Trim().Split('-')[0].TrimEnd('.').TrimStart('[').TrimStart('(').TrimEnd(')').TrimEnd(']').TrimEnd('.')); I <= Convert.ToInt32(Regex.Replace(sT, "([a-z])", "").Trim().Split('-')[1].TrimEnd('.').TrimStart('[').TrimStart('(').TrimEnd(')').TrimEnd(']').TrimEnd('.')); I++)
                                {
                                    XElement xBib = listReflabel.Where(x => x.Parent != null && x.Parent.HasAttributes && x.Value.Trim().TrimEnd('.').TrimStart('[').TrimStart('(').TrimEnd(')').TrimEnd(']').TrimEnd('.') == I.ToString().Trim().TrimEnd('.').TrimStart('[').TrimStart('(').TrimEnd(')').TrimEnd(']').TrimEnd('.')).Select(x => x.Parent).FirstOrDefault();
                                    if (xBib != null)
                                    {
                                        listCons.Add(xBib.Attribute("id").Value);
                                    }
                                }
                                for (int i = 0; i < listCons.Count; i++)
                                {
                                    //xTemp.Add(new XElement("link-bib", listCons[i], new XAttribute("ref-style", "superscript"), new XAttribute("altId", "BibliographyNumbered"), new XAttribute("rid", listCons[i]))); karups30122024
                                    if (i == 0 || i == listCons.Count - 1)
                                    {
                                        xTemp.Add(new XElement("link-bib", listCons[i].Replace("B", "").Trim(), new XAttribute("altId", "BibliographyNumbered"), new XAttribute("rid", listCons[i])));
                                    }
                                    else if (i > 0)
                                    {
                                        if (this._client.ToUpper() == "JATS14")
                                        {
                                            xTemp.Add(new XElement("link-bib", listCons[i].Replace("B", "").Trim(), new XAttribute("altId", "BibliographyNumbered"), new XAttribute("rid", listCons[i]), new XAttribute("specific-use", "suppress-in-print")));
                                        }
                                        else
                                        {
                                            xTemp.Add(new XElement("link-bib", listCons[i].Replace("B", "").Trim(), new XAttribute("altId", "BibliographyNumbered"), new XAttribute("rid", listCons[i])));
                                        }
                                    }//listCons[i].Replace("B", "").Trim()
                                    if (i == 0)
                                    {
                                        if (addndash) { xTemp.Add(new XText("–")); }
                                        else { xTemp.Add(new XText("-")); }
                                    }
                                }
                            }
                            else
                            {
                                xTemp.Add(sT.Trim().TrimEnd('.').TrimStart('[').TrimStart('(').TrimEnd(')').TrimEnd(']').TrimEnd('.'));
                                xTemp.Add(new XText(", "));
                            }
                        }
                        catch
                        {
                            xTemp.Add(sT.Trim().TrimEnd('.').TrimStart('[').TrimStart('(').TrimEnd(')').TrimEnd(']').TrimEnd('.'));
                            xTemp.Add(new XText(", "));
                        }
                    }
                    else
                    {
                        XElement xBib = listReflabel.Where(x => x.Parent != null && x.Parent.HasAttributes && x.Value.Trim().TrimEnd('.').TrimStart('[').TrimStart('(').TrimEnd(')').TrimEnd(']').TrimEnd('.') == Regex.Replace(sT,"([a-z])","").Trim().TrimEnd('.').TrimStart('[').TrimStart('(').TrimEnd(')').TrimEnd(']').TrimEnd('.')).Select(x => x.Parent).FirstOrDefault();
                        if (xBib != null)
                        {
                            //xTemp.Add(new XElement("link-bib", listCons[i], new XAttribute("ref-style", "superscript"), new XAttribute("altId", "BibliographyNumbered"), new XAttribute("rid", listCons[i])));
                            xTemp.Add(new XElement("link-bib", sT.Trim().TrimEnd('.').TrimStart('[').TrimStart('(').TrimEnd(')').TrimEnd(']').TrimEnd('.'), new XAttribute("altId", "BibliographyNumbered"), new XAttribute("rid", xBib.Attribute("id").Value)));
                            xTemp.Add(new XText(", "));
                        }
                        else
                        {
                            xTemp.Add(sT.Trim().TrimEnd('.').TrimStart('[').TrimStart('(').TrimEnd(')').TrimEnd(']').TrimEnd('.'));
                            xTemp.Add(new XText(", "));
                        }
                    }
                }
                if (xTemp.LastNode != null && xTemp.LastNode.NodeType == XmlNodeType.Text && xTemp.LastNode.ToString() == ", ") xTemp.LastNode.Remove();
            }
            else if (sValue.Contains("-"))
            {
                try
                {
                    XElement xBib1 = listReflabel.Where(x => x.Parent != null && x.Parent.HasAttributes && x.Value.Trim().TrimEnd('.').TrimStart('[').TrimStart('(').TrimEnd(')').TrimEnd(']').TrimEnd('.') == Regex.Replace(sValue, "([a-z])", "").Trim().Split('-')[0].TrimEnd('.').Trim('[').Trim('(').TrimEnd('.')).Select(x => x.Parent).FirstOrDefault();
                    XElement xBib2 = listReflabel.Where(x => x.Parent != null && x.Parent.HasAttributes && x.Value.Trim().TrimEnd('.').TrimStart('[').TrimStart('(').TrimEnd(')').TrimEnd(']').TrimEnd('.') == Regex.Replace(sValue, "([a-z])", "").Trim().Split('-')[1].TrimEnd('.').Trim(']').Trim(')').TrimEnd('.')).Select(x => x.Parent).FirstOrDefault();

                    string checkval1 = string.Empty;
                    string checkval2 = string.Empty;
                    string tempval1 = Regex.Replace(sValue, "([a-z])", "").Trim().Split('-')[0].TrimEnd('.').TrimStart('[').TrimStart('(').TrimEnd(')').TrimEnd(']').TrimEnd('.').Trim();
                    string tempval2 = Regex.Replace(sValue, "([a-z])", "").Trim().Split('-')[1].TrimEnd('.').TrimStart('[').TrimStart('(').TrimEnd(')').TrimEnd(']').TrimEnd('.').Trim();

                    if (xBib1.Descendants("label").Any() && xBib2.Descendants("label").Any())
                    {
                        checkval1 = Regex.Replace(xBib1.Attribute("id").Value.Trim(), "B", "");
                        checkval2 = Regex.Replace(xBib2.Attribute("id").Value.Trim(), "B", "");
                    }
                    if (xBib1 != null && xBib2 != null && tempval1 == checkval1 && tempval2 == checkval2)
                    {
                        for (int I = Convert.ToInt32(Regex.Replace(sValue, "([a-z])", "").Trim().Split('-')[0].TrimEnd('.').TrimStart('[').TrimStart('(').TrimEnd(')').TrimEnd(']').TrimEnd('.')); I <= Convert.ToInt32(Regex.Replace(sValue, "([a-z])", "").Trim().Split('-')[1].TrimEnd('.').TrimStart('[').TrimStart('(').TrimEnd(')').TrimEnd(']').TrimEnd('.')); I++)
                        {
                            XElement xBib = listReflabel.Where(x => x.Parent != null && x.Parent.HasAttributes && x.Value.Trim().TrimEnd('.').TrimStart('[').TrimStart('(').TrimEnd(')').TrimEnd(']').TrimEnd('.') == I.ToString().Trim().TrimEnd('.').TrimStart('[').TrimStart('(').TrimEnd(')').TrimEnd(']').TrimEnd('.')).Select(x => x.Parent).FirstOrDefault();
                            if (xBib != null)
                            {
                                listCons.Add(xBib.Attribute("id").Value);
                            }
                        }
                        for (int i = 0; i < listCons.Count; i++)
                        {
                            //xTemp.Add(new XElement("link-bib", listCons[i], new XAttribute("ref-style", "superscript"), new XAttribute("altId", "BibliographyNumbered"), new XAttribute("rid", listCons[i])));
                            if (i == 0 || i == listCons.Count - 1)
                            {
                                xTemp.Add(new XElement("link-bib", listCons[i].Replace("B", "").Trim(), new XAttribute("altId", "BibliographyNumbered"), new XAttribute("rid", listCons[i])));
                            }
                            else if (i > 0)
                            {
                                if (this._client.ToUpper() == "JATS14")
                                {
                                    xTemp.Add(new XElement("link-bib", listCons[i].Replace("B", "").Trim(), new XAttribute("altId", "BibliographyNumbered"), new XAttribute("rid", listCons[i]), new XAttribute("specific-use", "suppress-in-print")));
                                }
                                else
                                {
                                    xTemp.Add(new XElement("link-bib", listCons[i].Replace("B", "").Trim(), new XAttribute("altId", "BibliographyNumbered"), new XAttribute("rid", listCons[i])));
                                }
                            }//listCons[i].Replace("B", "").Trim()
                            if (i == 0)
                            {
                                if (addndash) { xTemp.Add(new XText("–")); }
                                else { xTemp.Add(new XText("-")); }
                            }
                        }
                    }
                    else
                    {
                        xTemp.Add(sValue.Trim().TrimEnd('.').TrimStart('[').TrimStart('(').TrimEnd(')').TrimEnd(']').TrimEnd('.'));
                    }
                }
                catch
                {
                    xTemp.Add(sValue);
                }
            }
            else
            {
                XElement xBib = listReflabel.Where(x => x.Parent != null && x.Parent.HasAttributes && x.Parent.Attribute("id") != null && x.Value.Trim().TrimEnd('.').TrimStart('[').TrimStart('(').TrimEnd(')').TrimEnd(']').TrimEnd('.') == Regex.Replace(sValue, "([a-z])", "").Trim().TrimEnd('.').Trim('[').Trim(']').Trim('(').Trim(')').TrimEnd('.')).Select(x => x.Parent).FirstOrDefault();
                if (xBib != null)
                {
                    //<ce:cross-ref id="cf0150" refid="bb0070">
                    //xTemp.Add(new XElement("link-bib", listCons[i], new XAttribute("ref-style", "superscript"), new XAttribute("altId", "BibliographyNumbered"), new XAttribute("rid", listCons[i])));
                    xTemp.Add(new XElement("link-bib", sValue.Trim().TrimEnd('.').TrimStart('[').TrimStart('(').TrimEnd(')').TrimEnd(']').TrimEnd('.'), new XAttribute("altId", "BibliographyNumbered"), new XAttribute("rid", xBib.Attribute("id").Value)));
                }
                else
                {
                    xTemp.Add(sValue.Trim().TrimEnd('.').TrimStart('[').TrimStart('(').TrimEnd(')').TrimEnd(']').TrimEnd('.'));
                }
            }
            return xTemp;
        }
        
        
        public XDocument GetRefLinkTagged(XDocument root, bool superscript = true)
        {
            try
            {
                #region label

                foreach (XElement xEle in root.XPathSelectElements("//ref[not(child::label)]/mixed-citation").Where(x => Regex.IsMatch(x.Value, _numbRef, RegexOptions.IgnoreCase)).ToList())
                {
                    string sLabel = Regex.Match(xEle.Value, SpiceBase._numbRef).Value;
                    XNode xText = xEle.Nodes().Where(x => x.NodeType == XmlNodeType.Text && x.ToString().StartsWith(sLabel)).FirstOrDefault();
                    if (xText != null)
                    {
                        ((XText)xText).Value = ((XText)xText).Value.Remove(0, sLabel.Length);
                        xEle.Parent.AddFirst(new XElement("label", sLabel.Trim()));
                    }
                }
                #endregion

                #region Superscript crosslink

                if (superscript && root.XPathSelectElements("//bibref[@rid]").Count() == 0)
                {
                    //List<XElement> listSup = root.XPathSelectElements("//sup").Where(x => !x.Value.ToCharArray().Any(x => char.IsLetter(x)) && !x.Value.StartsWith("§")  && !x.Value.StartsWith("®") && !x.Value.StartsWith("-") && !x.Value.StartsWith("−") && !x.Value.EndsWith("−") && !x.Value.Contains("+")).ToList();
                    List<XElement> listSup = root.XPathSelectElements("//sup[not(parent::kwd or parent::p[@class='Omath_With_No'] or parent::p[@class='Abstract_Para'])]").Where(x => x.Value.Any() && x.Value != null && !x.Value.StartsWith("-") && !x.Value.StartsWith("−") && !x.Value.EndsWith("−") && !x.Value.Contains("+") && Regex.IsMatch(x.Value, @"\d+")).ToList();
                    List<string> listSupcontent = GetExpandofListofElementValue(listSup).Distinct().ToList();
                    List<XElement> listRefLabel = root.XPathSelectElements("//ref/label").ToList();
                    List<string> listRefLeblContent = GetTrimofListofElementValue(listRefLabel).Where(x => x != "").Distinct().ToList();
                    var listUnion = listRefLeblContent.Intersect(listSupcontent.OrderBy(x => x)).ToList();
                    if (listUnion.Count() != 0 && listRefLeblContent.Count() != 0 && (listUnion.Count() == listRefLeblContent.Count() || (listRefLeblContent.Count() - listUnion.Count()) < 5))
                    {
                        List<string> listSkipEle = new List<string>() { "affiliation", "correspondence", "abstract" };
                        List<string> listOfSkipClass = new List<string>() { "Abstract_Para" };
                        foreach (XElement xSup in listSup)
                        {
                            XNode xPre = xSup.PreviousNode;
                            if (listSkipEle.Exists(x => x == xSup.Parent.Name.LocalName)) continue;
                            if (xSup.Parent != null && xSup.Parent.Attributes("class").Any() && listOfSkipClass.Contains(xSup.Parent.Attribute("class").Value)) continue;
                            if (xPre == null) continue;
                            Regex regEx = new Regex(@"\b(inch|inches|foot|feet|yard|yards|mile|miles|acre|acres|gallon|gallons|pound|pounds|ounce|ounces|metre|second|kilogram|ampere|kelvin|candela|mole|kilometre|centimetre|millimetre|micrometre|nanometre|hectare|are|kilolitre|litre|centilitre|millilitre|microlitre|metricton|gram|centigram|milligram|microgram|hertz|newton|joule|pascal|watt|coulomb|volt|farad|ohm|siemens|weber|tesla|henry|lumen|lux|m|s|kg|A|K|cd|mol|km|cm|mm|nm|sq|ha|a|sq|m3|kl|l|cl|ml|t|g|cg|mg|Hz|N|J|Pa|W|C|V|F|S|Wb|T|H|lm|lx)\b", RegexOptions.IgnoreCase);
                            Regex regexUnits = new Regex(@"\b((?<rt>(\d+(?:\.\d+)?)([\u0020|\u00A0|\u1680|\u2000|\u2001|\u2002|\u2003|\u2004|\u2005|\u2006|\u2007|\u2008|\u200A|\u202F|\u205F|\u3000]*)(A\b|Z\b|z\b|yr\b|Y\b|wt%\B|wt\b|wk\b|Wb\b|W\b|vol%\B|vol\b|V\b|units\/ml\b|U\/mL\b|Torr\b|THz\b|TeV\b|Td\b|t\b|Sv\b|St\b|sr\b|sb\b|S\b|Ry\b|rps\b|rpm\b|rad\b|R\b|Q\b|psig\b|psia\b|psi\b|ps\b|ppm\b|pF\b|pc\b|Pa\b|P\b|oz\b|osM\b|Oe\b|ns\b|Np\b|nm\b|nb\b|n\/s\b|n\/f\b|N\b|m?\b|M?\b|mF\b|Mx\b|mwe\b|MW\b|mV\/s\b|mV\b|mTorr\b|msr\b|mrad\b|MPa\b|mosM\b|mol%\B|mmol\b|mol\b|mo\b|mmHg\b|mm Hg\b|mm\b|mL\b|ml\b|mK\b|min\b|mile2\b|MHz\b|mH\b|mg\b|MeV\b|mCi\b|Mc\/s\b|mb\b|mA\b|m.w.e.\B|M\b|lx\b|LU\b|lm\/W\b|lm\b|lb\/in.2\b|lb\b|L\/min\b|L\b|l\b|k?\b|kW h\b|kW\b|kV\b|kt\b|kPc\b|kOe\b|km2\b|km\b|kK\b|kJ\/L\b|kJ\b|kHz\b|kgf\b|kg m\b|kg\b|keV\b|kDa\b|kcal\b|kat\b|k\b|J\b|in.\B|Hz\b|HV\b|hpf\b|hp\b|hg\b|ha\b|h\b|Gy\b|GV\b|GPa\b|GHz\b|gfw\b|gew\b|GeV\b|Gc\/s\b|g-at.\B|gal\b|g\/dL\b|g at. wt\b|g\b|ft lb\b|ft\b|fpm\b|fm\b|fL\b|fc\b|f\b|eV\/2\b|eV\b|esu\b|erg\b|emu\b|Eh\b|e\/cm3\b|e\/at.\B|E\b|dyn\b|dis\/s\b|dis\/min\b|dB\b|da\b|d\b|cSt\b|cpm\b|cP\b|counts\/s\b|cm3\b|cm\b|cl\b|Ci\b|cd\b|cal\b|C\b|Btu\b|Bq\b|bps\b|bp\b|b\b|AU\b|atu\b|atm\b|at.%\B|at. wt\b|at. ppm\b|arc sec\b|amu\b|aF\b|a.u.\B|A t\/m\b|A h\b|Å\b|a\b|‰\B|µ?\b|µW\b|µV\b|µSv\b|µsec\b|µS\/cm\b|µs\b|µmol\b|µm Hg\b|µm\b|µl\b|µJ\b|µin.\B|µH\b|µg\b|µF\b|µCi\b|µC\b|µbar\b|µB\b|µA\b|µ\b|°R\b|°F\b|%\B)))$");
                            if (xPre.NodeType == XmlNodeType.Text && xPre.ToString().Split(' ').Last().Length < 3 && xPre.ToString().Split(' ').Last() != "") continue;
                            if (xPre.NodeType == XmlNodeType.Text && regEx.IsMatch(xPre.ToString().Split(' ').Last())) continue;
                            if (xPre.NodeType == XmlNodeType.Text && regexUnits.IsMatch(xPre.ToString().Split(' ').Last())) continue;
                            if (xPre.NodeType == XmlNodeType.Element && ((XElement)xPre).Value.Split(' ').Last().Length < 3) continue;
                            if (xPre.NodeType == XmlNodeType.Element && regEx.IsMatch(((XElement)xPre).Value.Split(' ').Last())) continue;
                            XElement xCita = GetCitationofGivenValue(xSup.Value, listRefLabel);
                            if (xCita != null)//karups link-bib
                            {
                                xSup.ReplaceWith(xCita.Nodes());
                            }
                        }
                    }
                    else
                    {
                        List<string> listSkipEle = new List<string>() { "affiliation", "correspondence" };
                        foreach (XElement xSup in listSup)
                        {
                            XNode xPre = xSup.PreviousNode;
                            if (listSkipEle.Exists(x => x == xSup.Parent.Name.LocalName)) continue;
                            if (xPre == null) continue;
                            Regex regEx = new Regex(@"\b(inch|inches|foot|feet|yard|yards|mile|miles|acre|acres|gallon|gallons|pound|pounds|ounce|ounces|metre|second|kilogram|ampere|kelvin|candela|mole|kilometre|centimetre|millimetre|micrometre|nanometre|hectare|are|kilolitre|litre|centilitre|millilitre|microlitre|metricton|gram|centigram|milligram|microgram|hertz|newton|joule|pascal|watt|coulomb|volt|farad|ohm|siemens|weber|tesla|henry|lumen|lux|m|s|kg|A|K|cd|mol|km|cm|mm|nm|sq|ha|a|sq|m3|kl|l|cl|ml|t|g|cg|mg|Hz|N|J|Pa|W|C|V|F|S|Wb|T|H|lm|lx)\b", RegexOptions.IgnoreCase);
                            Regex regexUnits = new Regex(@"\b((?<rt>(\d+(?:\.\d+)?)([\u0020|\u00A0|\u1680|\u2000|\u2001|\u2002|\u2003|\u2004|\u2005|\u2006|\u2007|\u2008|\u200A|\u202F|\u205F|\u3000]*)(A\b|Z\b|z\b|yr\b|Y\b|wt%\B|wt\b|wk\b|Wb\b|W\b|vol%\B|vol\b|V\b|units\/ml\b|U\/mL\b|Torr\b|THz\b|TeV\b|Td\b|t\b|Sv\b|St\b|sr\b|sb\b|S\b|Ry\b|rps\b|rpm\b|rad\b|R\b|Q\b|psig\b|psia\b|psi\b|ps\b|ppm\b|pF\b|pc\b|Pa\b|P\b|oz\b|osM\b|Oe\b|ns\b|Np\b|nm\b|nb\b|n\/s\b|n\/f\b|N\b|m?\b|M?\b|mF\b|Mx\b|mwe\b|MW\b|mV\/s\b|mV\b|mTorr\b|msr\b|mrad\b|MPa\b|mosM\b|mol%\B|mmol\b|mol\b|mo\b|mmHg\b|mm Hg\b|mm\b|mL\b|ml\b|mK\b|min\b|mile2\b|MHz\b|mH\b|mg\b|MeV\b|mCi\b|Mc\/s\b|mb\b|mA\b|m.w.e.\B|M\b|lx\b|LU\b|lm\/W\b|lm\b|lb\/in.2\b|lb\b|L\/min\b|L\b|l\b|k?\b|kW h\b|kW\b|kV\b|kt\b|kPc\b|kOe\b|km2\b|km\b|kK\b|kJ\/L\b|kJ\b|kHz\b|kgf\b|kg m\b|kg\b|keV\b|kDa\b|kcal\b|kat\b|k\b|J\b|in.\B|Hz\b|HV\b|hpf\b|hp\b|hg\b|ha\b|h\b|Gy\b|GV\b|GPa\b|GHz\b|gfw\b|gew\b|GeV\b|Gc\/s\b|g-at.\B|gal\b|g\/dL\b|g at. wt\b|g\b|ft lb\b|ft\b|fpm\b|fm\b|fL\b|fc\b|f\b|eV\/2\b|eV\b|esu\b|erg\b|emu\b|Eh\b|e\/cm3\b|e\/at.\B|E\b|dyn\b|dis\/s\b|dis\/min\b|dB\b|da\b|d\b|cSt\b|cpm\b|cP\b|counts\/s\b|cm3\b|cm\b|cl\b|Ci\b|cd\b|cal\b|C\b|Btu\b|Bq\b|bps\b|bp\b|b\b|AU\b|atu\b|atm\b|at.%\B|at. wt\b|at. ppm\b|arc sec\b|amu\b|aF\b|a.u.\B|A t\/m\b|A h\b|Å\b|a\b|‰\B|µ?\b|µW\b|µV\b|µSv\b|µsec\b|µS\/cm\b|µs\b|µmol\b|µm Hg\b|µm\b|µl\b|µJ\b|µin.\B|µH\b|µg\b|µF\b|µCi\b|µC\b|µbar\b|µB\b|µA\b|µ\b|°R\b|°F\b|%\B)))$");
                            if (xPre.NodeType == XmlNodeType.Text && xPre.ToString().Split(' ').Last().Length < 3) continue;
                            if (xPre.NodeType == XmlNodeType.Text && regEx.IsMatch(xPre.ToString().Split(' ').Last())) continue;
                            if (xPre.NodeType == XmlNodeType.Text && regexUnits.IsMatch(xPre.ToString().Split(' ').Last())) continue;
                            if (xPre.NodeType == XmlNodeType.Element && ((XElement)xPre).Value.Split(' ').Last().Length < 3) continue;
                            if (xPre.NodeType == XmlNodeType.Element && regEx.IsMatch(((XElement)xPre).Value.Split(' ').Last())) continue;
                            XElement xCita = GetCitationofGivenValue(xSup.Value, listRefLabel);
                            if (xCita != null)
                            {
                                xSup.ReplaceWith(xCita.Nodes());
                            }
                        }
                    }

                }
                #endregion
                #region non-superscript ref citations
                else
                {
                    if (root.XPathSelectElements("//bibref[@rid]").Count() == 0)
                    {
                        string pattern = "(\\[|\\()(\\s*)((\\d+)(\\s*)[a-z]?((\\s*)(\\,|\\-|\\\u2013|;|\\u2013)?\\s*(\\d+)(\\s*)[a-z]?){0,}?)(\\]|\\))";
                        List<XElement> listRefLabels = root.XPathSelectElements("//ref/label").ToList();
                        List<XElement> citationParaCollection = root.XPathSelectElements("//content/p[@class='myPara' or @class='sec1' ]").ToList();
                        if (citationParaCollection.Count > 0)
                        {
                            foreach (XElement para in citationParaCollection)
                            {
                                if (Regex.IsMatch(para.Value, pattern))
                                {
                                    List<string> matches = new List<string>();
                                    Regex.Matches(para.Value, pattern).ToList().ForEach(match =>
                                    {
                                        if (!matches.Contains(match.Value))
                                        {
                                            matches.Add(match.Value);
                                        }
                                    });
                                    if (matches.Count > 0)
                                    {
                                        string paraElementWithLink = para.ToString();
                                        foreach (string match in matches)
                                        {
                                            string reflink = string.Empty;
                                            reflink = getrefIDCollection(match, listRefLabels);
                                            if (!string.IsNullOrEmpty(reflink))
                                            {
                                                if (Regex.Matches(reflink, "bibref").Count > 1)
                                                {
                                                    reflink = "<bibref-group>" + reflink + "</bibref-group>";
                                                }
                                                paraElementWithLink = paraElementWithLink.Replace(match, reflink);
                                            }
                                        }
                                        para.ReplaceWith(XElement.Parse(paraElementWithLink));
                                    }
                                }
                            }
                        }
                    }
                }
                #endregion
                return root;
            }
            catch (Exception ex)
            {
                var err = ex.Message;
                return root;
            }
        }
        public string getrefIDCollection(string matchvalue, List<XElement> listRefLabels)
        {
            try
            {
                string refattrib = string.Empty;
                matchvalue = matchvalue.Replace(char.ConvertFromUtf32(8211), "-");
                string[] bibcitat = matchvalue.TrimStart('[', '(').TrimEnd(']', ')').Split(',').ToArray();
                if (bibcitat.Length > 0)
                {
                    foreach (string label in bibcitat)
                    {
                        if (label.Contains("-"))
                        {
                            string[] citat = label.TrimStart('(', '[').TrimEnd('.', ']', ')').Split('-');

                            foreach (string label2 in citat)
                            {
                                XElement labe = listRefLabels.Where(lbl => lbl.Value.TrimStart('(', '[').TrimEnd('.', ']', ')') == label2.Trim()).FirstOrDefault();
                                if (labe != null)
                                {
                                    string refLink = string.Empty;
                                    refLink = getrefIDCollectionSub(labe);
                                    if (!string.IsNullOrEmpty(refLink))
                                    {
                                        refattrib += refLink;
                                        if (label2 != citat.Last())
                                        {
                                            refattrib += "-";
                                        }
                                    }
                                }
                            }
                        }
                        else
                        {
                            XElement labe = listRefLabels.Where(lbl => lbl.Value.TrimStart('(', '[').TrimEnd('.', ']', ')') == label.Trim()).FirstOrDefault();
                            if (labe != null)
                            {
                                string refLink = string.Empty;
                                refLink = getrefIDCollectionSub(labe);
                                if (!string.IsNullOrEmpty(refLink))
                                {
                                    refattrib += refLink;
                                    if (label != bibcitat.Last())
                                    {
                                        refattrib += ",";
                                    }
                                }
                            }
                        }
                    }
                }
                return refattrib;
            }
            catch
            {
                return string.Empty;
            }
        }
        public string getrefIDCollectionSub(XElement labe)
        {
            try
            {
                string lbl = labe.Value.TrimStart('(', '[').TrimEnd('.', ']', ')').Trim();
                XElement refLink = new XElement("bibref");
                refLink.SetAttributeValue("rid", "ref" + lbl);
                return refLink.ToString();
            }
            catch
            {
                return string.Empty;
            }
        }
        public void GetCSLProcessedRef(ref XDocument root)
        {
            try
            {
                foreach (XElement xEle in root.XPathSelectElements("//bibliography").ToList())
                {
                    var Reflist = xEle.Descendants("ref").ToList();
                    if (Reflist.Count() > 0)
                    {
                        string strRef = "<ref-list>";
                        foreach (XElement xRef in Reflist)
                        {
                            strRef += xRef.ToString();
                        }
                        strRef += "</ref-list>";

                        var refs = CSL("jats-acs-withoutsort", strRef, "jats");
                        refs = refs.Replace("&", "&amp;");
                        if (string.IsNullOrEmpty(refs)) return;
                        var refListEle = XElement.Parse(refs, LoadOptions.PreserveWhitespace);
                        if (refListEle != null)
                        {
                            var RefElements = refListEle.Elements();
                            foreach (var RefElement in RefElements.Reverse())
                            {
                                Reflist.Last().AddAfterSelf(RefElement);
                            }
                            Reflist.Remove();
                        }
                    }
                }

            }
            catch (Exception ex)
            {
                Console.WriteLine("CSL:" + ex.Message);
            }
        }

        public string Newvalidatedoiurlxtag(string AfterRef)
        {
            XElement AfterRefOut;
            try
            {
                AfterRefOut = XElement.Parse(AfterRef, LoadOptions.PreserveWhitespace);
            }
            catch (System.Xml.XmlException ex)
            {
                System.Console.WriteLine("XML Parsing Error: " + ex.Message);
                return AfterRef;
            }

            string doiValue = AfterRefOut.Descendants("doi").FirstOrDefault()?.Value ?? string.Empty;
            if (!string.IsNullOrEmpty(doiValue))
            {
                string findTagPattern = stringtopatternChange(doiValue);
                string doiUrlPrefix = @"^(http(s)?:\/\/((www\.)?(dx\.)?(doi\.)?org(\/|\:))?)?(http(s)?:\/\/((www\.)?(dx\.)?(doi\.)?org(\/|\:))?)?";
                string fullPattern = doiUrlPrefix + Regex.Escape(findTagPattern) + "$";
                string[] tagsToCheck = { "x", "url", "comment" };
                var elementsToRemove = AfterRefOut.Descendants().Where(e => tagsToCheck.Contains(e.Name.LocalName, StringComparer.OrdinalIgnoreCase) &&
                                !string.IsNullOrEmpty(e.Value) && Regex.IsMatch(e.Value.Trim(), fullPattern, RegexOptions.IgnoreCase | RegexOptions.ExplicitCapture)).ToList();
                foreach (var element in elementsToRemove)
                {
                    element.Remove();
                }
            }

            try
            {
                return GetInnerXml(AfterRefOut);
            }
            catch (Exception ex)
            {
                Console.WriteLine("CSL Error in GetInnerXml:" + ex.Message);
                return AfterRef;
            }
        }

        public string validatedoiurlxtag(string AfterRef)
        {
            XElement AfterRefOut = XElement.Parse(AfterRef, LoadOptions.PreserveWhitespace);
            //XElement AfterRefOut = XElement.Parse(AfterRef);
            string skipdoi = "";
            try 
            { 
                if (AfterRefOut.Descendants("doi").Any() && AfterRefOut.Descendants("doi") != null)
                {
                    skipdoi = AfterRefOut.Descendants("doi").FirstOrDefault().Value;
                }
                if (!string.IsNullOrEmpty(skipdoi))
                {
                    string FindTagPattern = stringtopatternChange(skipdoi);
                    XElement Xtag = AfterRefOut.Descendants("x").Where(x => x.Value.Any() && x.Value != null && !string.IsNullOrEmpty(x.Value) && Regex.IsMatch(x.Value, @"^(http(s)?:\/\/((www\.)?(dx\.)?(doi\.)?org(\/|\:))?)?(http(s)?:\/\/((www\.)?(dx\.)?(doi\.)?org(\/|\:))?)?" + FindTagPattern + @"$", RegexOptions.IgnoreCase)).FirstOrDefault();
                    XElement URLtag = AfterRefOut.Descendants("url").Where(x => x.Value.Any() && x.Value != null && !string.IsNullOrEmpty(x.Value) && Regex.IsMatch(x.Value, @"^(http(s)?:\/\/((www\.)?(dx\.)?(doi\.)?org(\/|\:))?)?(http(s)?:\/\/((www\.)?(dx\.)?(doi\.)?org(\/|\:))?)?" + FindTagPattern + @"$", RegexOptions.IgnoreCase)).FirstOrDefault();
                    XElement Commenttag = AfterRefOut.Descendants("comment").Where(x => x.Value.Any() && x.Value != null && !string.IsNullOrEmpty(x.Value) && Regex.IsMatch(x.Value, @"^(http(s)?:\/\/((www\.)?(dx\.)?(doi\.)?org(\/|\:))?)?(http(s)?:\/\/((www\.)?(dx\.)?(doi\.)?org(\/|\:))?)?" + FindTagPattern + @"$", RegexOptions.IgnoreCase)).FirstOrDefault();
                    if(Xtag != null){ Xtag.Remove(); }
                    if(URLtag != null){ URLtag.Remove(); }
                    if(Commenttag != null){ Commenttag.Remove(); }
                }
                return GetInnerXml(AfterRefOut);
            }
            catch (Exception ex)
            {
                Console.WriteLine("CSL:" + ex.Message);
                return GetInnerXml(AfterRefOut);
            }
        }


        public string Validatebeforeandafterreference(string BeforeRef, string AfterRef)
        {
            bool RefValiResult = false;
            string Resultcollect = "";
            //XElement BforeRefOut = XElement.Parse("<ref>" + BeforeRef + "</ref>");
            //BeforeRef = BforeRefOut.Value.ToString();
            BeforeRef = Regex.Replace(BeforeRef, @"\<([^<>]+?)\>", "");
            string BackupBeforeRef = BeforeRef;

            try
            {
                string AfterOutRef = "";
                string innerTextGivSurRef = "";
                string innerTextSurGivRef = "";


                XElement AfterRefOut = XElement.Parse(AfterRef);
                XElement DummGivSurRefOut = XElement.Parse(AfterRef);
                XElement DummSurGivRefOut = XElement.Parse(AfterRef);
                BeforeRef = Regex.Replace(BeforeRef, @"(\&amp\;|\&)(\#x(2212|2013)\;)", string.Empty);
                BeforeRef = Regex.Replace(BeforeRef, @"^(?:(\s*)(\u002D|\u2212|\u2010|\u2013)?)?(\s*)(\(|\[)?(\s*)(\(|\[)?(\s*)(\d+)(((\s*)(\)|\])?(\s*)(\(|\[)?(\s*)(\.)?(\d+)(\.)?(\s*)(\)|\])?(\s*))+)?(\.)?(\s*)(\)|\])?(\s*)", string.Empty, RegexOptions.IgnoreCase).Trim();
                //if (Regex.IsMatch(BeforeRef, @"(Doi|doi|DOI)(\:)?"))//Program.Workflow == "lea" && 
                //{
                //    BeforeRef = Regex.Replace(BeforeRef, @"(Doi|doi|DOI)(\:)?", string.Empty);
                //}
                BeforeRef = Regex.Replace(BeforeRef, @"\s*\,?\.?\;?\:?\-?\u2212?\u2013?\u200B?\u201C?\u201D?\u2018?\u2019?\u0027?", string.Empty);
                
                if (!string.IsNullOrEmpty(DummSurGivRefOut.ToString()))
                {
                    if (DummGivSurRefOut.Descendants("etal").Any() && DummGivSurRefOut.Descendants("etal") != null && string.IsNullOrEmpty(DummGivSurRefOut.Descendants("etal").FirstOrDefault().Value))
                    {
                        DummGivSurRefOut.Descendants("etal").FirstOrDefault().Value = "et al";
                    }
                    if (DummGivSurRefOut.Descendants("editor").Any() && DummGivSurRefOut.Descendants("editor") != null && !DummGivSurRefOut.Descendants("editor").LastOrDefault().NextNode.ToString().ToLower().Contains("eds") && !DummGivSurRefOut.Descendants("editor").LastOrDefault().NextNode.ToString().ToLower().Contains("ed"))
                    {
                        if (Regex.IsMatch(BackupBeforeRef, @"((\s+)(Ed)(\.)?(\s+))", RegexOptions.IgnoreCase))
                        {
                            DummGivSurRefOut.Descendants("editor").LastOrDefault().AddAfterSelf(new XText("Ed"));
                        }
                        if (Regex.IsMatch(BackupBeforeRef, @"((\s+)(Eds)(\.)?(\s+))", RegexOptions.IgnoreCase))
                        {
                            DummGivSurRefOut.Descendants("editor").LastOrDefault().AddAfterSelf(new XText("Eds"));
                        }
                    }
                    foreach (XElement SurGivRef in DummSurGivRefOut.XPathSelectElements("//citation/author|//citation/person-group/name").ToList())
                    {
                        foreach (XElement surnam in SurGivRef.Descendants("surname").ToList())
                        {
                            SurGivRef.Add(surnam);
                            surnam.Remove();
                        }
                        foreach (XElement suff in SurGivRef.Descendants("suffix").ToList())
                        {
                            SurGivRef.Add(suff);
                            suff.Remove();
                        }
                    }
                }
                if (!string.IsNullOrEmpty(DummGivSurRefOut.ToString()))
                {
                    if (DummSurGivRefOut.Descendants("etal").Any() && DummSurGivRefOut.Descendants("etal") != null && string.IsNullOrEmpty(DummSurGivRefOut.Descendants("etal").FirstOrDefault().Value))
                    {
                        DummSurGivRefOut.Descendants("etal").FirstOrDefault().Value = "et al";
                    }
                    if (DummSurGivRefOut.Descendants("editor").Any() && DummSurGivRefOut.Descendants("editor") != null && !DummSurGivRefOut.Descendants("editor").LastOrDefault().NextNode.ToString().ToLower().Contains("eds") && !DummSurGivRefOut.Descendants("editor").LastOrDefault().NextNode.ToString().ToLower().Contains("ed"))
                    {
                        if (Regex.IsMatch(BackupBeforeRef, @"((\s+)(Ed)(\.)?(\s+))", RegexOptions.IgnoreCase))
                        {
                            DummSurGivRefOut.Descendants("editor").LastOrDefault().AddAfterSelf(new XText("Ed"));
                        }
                        if (Regex.IsMatch(BackupBeforeRef, @"((\s+)(Eds)(\.)?(\s+))", RegexOptions.IgnoreCase))
                        {
                            DummSurGivRefOut.Descendants("editor").LastOrDefault().AddAfterSelf(new XText("Eds"));
                        }
                    }
                    foreach (XElement GivSurRef in DummGivSurRefOut.XPathSelectElements("//citation/author|//citation/person-group/name").ToList())
                    {
                        foreach (XElement suff in GivSurRef.Descendants("suffix").ToList())
                        {
                            GivSurRef.Add(suff);
                            suff.Remove();
                        }
                        foreach (XElement givnam in GivSurRef.Descendants("given-names").ToList())
                        {
                            GivSurRef.Add(givnam);
                            givnam.Remove();
                        }
                    }
                }
                if (!string.IsNullOrEmpty(AfterRefOut.ToString()))
                {
                    if (AfterRefOut.Descendants("etal").Any() && AfterRefOut.Descendants("etal") != null && string.IsNullOrEmpty(AfterRefOut.Descendants("etal").FirstOrDefault().Value))
                    {
                        AfterRefOut.Descendants("etal").FirstOrDefault().Value = "et al";
                    }
                    if (AfterRefOut.Descendants("editor").Any() && AfterRefOut.Descendants("editor") != null && !AfterRefOut.Descendants("editor").LastOrDefault().NextNode.ToString().ToLower().Contains("eds") && !AfterRefOut.Descendants("editor").LastOrDefault().NextNode.ToString().ToLower().Contains("ed"))
                    {
                        if (Regex.IsMatch(BackupBeforeRef, @"((\s+)(Ed)(\.)?(\s+))", RegexOptions.IgnoreCase))
                        {
                            AfterRefOut.Descendants("editor").LastOrDefault().AddAfterSelf(new XText("Ed"));
                        }
                        if (Regex.IsMatch(BackupBeforeRef, @"((\s+)(Eds)(\.)?(\s+))", RegexOptions.IgnoreCase))
                        {
                            AfterRefOut.Descendants("editor").LastOrDefault().AddAfterSelf(new XText("Eds"));
                        }
                    }
                }
                AfterOutRef = AfterRefOut.Value.Trim();
                innerTextGivSurRef = DummGivSurRefOut.Value.Trim();
                innerTextSurGivRef = DummSurGivRefOut.Value.Trim();

                AfterOutRef = Regex.Replace(AfterOutRef, @"(\&amp\;|\&)(\#x(2212|2013)\;)", string.Empty);
                AfterOutRef = Regex.Replace(AfterOutRef, @"^(?:(\s*)(\u002D|\u2212|\u2010|\u2013)?)?(\s*)(\(|\[)?(\s*)(\(|\[)?(\s*)(\d+)(((\s*)(\)|\])?(\s*)(\(|\[)?(\s*)(\.)?(\d+)(\.)?(\s*)(\)|\])?(\s*))+)?(\.)?(\s*)(\)|\])?(\s*)", string.Empty, RegexOptions.IgnoreCase).Trim();
                innerTextGivSurRef = Regex.Replace(innerTextGivSurRef, @"(\&amp\;|\&)(\#x(2212|2013)\;)", string.Empty);
                innerTextGivSurRef = Regex.Replace(innerTextGivSurRef, @"^(?:(\s*)(\u002D|\u2212|\u2010|\u2013)?)?(\s*)(\(|\[)?(\s*)(\(|\[)?(\s*)(\d+)(((\s*)(\)|\])?(\s*)(\(|\[)?(\s*)(\.)?(\d+)(\.)?(\s*)(\)|\])?(\s*))+)?(\.)?(\s*)(\)|\])?(\s*)", string.Empty, RegexOptions.IgnoreCase).Trim();
                innerTextSurGivRef = Regex.Replace(innerTextSurGivRef, @"(\&amp\;|\&)(\#x(2212|2013)\;)", string.Empty);
                innerTextSurGivRef = Regex.Replace(innerTextSurGivRef, @"^(?:(\s*)(\u002D|\u2212|\u2010|\u2013)?)?(\s*)(\(|\[)?(\s*)(\(|\[)?(\s*)(\d+)(((\s*)(\)|\])?(\s*)(\(|\[)?(\s*)(\.)?(\d+)(\.)?(\s*)(\)|\])?(\s*))+)?(\.)?(\s*)(\)|\])?(\s*)", string.Empty, RegexOptions.IgnoreCase).Trim();
                //if (Regex.IsMatch(innerTextGivSurRef, @"(Doi|doi|DOI)(\:)?"))//Program.Workflow == "lea" && 
                //{
                //    innerTextGivSurRef = Regex.Replace(innerTextGivSurRef, @"(Doi|doi|DOI)(\:)?", string.Empty);
                //    innerTextSurGivRef = Regex.Replace(innerTextSurGivRef, @"(Doi|doi|DOI)(\:)?", string.Empty);
                //}
                AfterOutRef = Regex.Replace(AfterOutRef, @"\s*\,?\.?\;?\:?\-?\u2212?\u2013?\u201C?\u201D?\u2018?\u2019?\u0027?", string.Empty);
                innerTextGivSurRef = Regex.Replace(innerTextGivSurRef, @"\s*\,?\.?\;?\:?\-?\u2212?\u2013?\u200B?\u201C?\u201D?\u2018?\u2019?\u0027?", string.Empty);
                innerTextSurGivRef = Regex.Replace(innerTextSurGivRef, @"\s*\,?\.?\;?\:?\-?\u2212?\u2013?\u200B?\u201C?\u201D?\u2018?\u2019?\u0027?", string.Empty);

                string skipyearinnerTextGivSurRef = innerTextGivSurRef;
                string skipyearinnerTextSurGivRef = innerTextSurGivRef;
                string skipyearinnerTextOrg = BeforeRef;
                string skipyearAfterOutRef = AfterOutRef;
                
                if (Regex.IsMatch(skipyearinnerTextOrg, @"HYPERLINK\""(.*?)\"""))
                {
                    skipyearinnerTextGivSurRef = Regex.Replace(skipyearinnerTextGivSurRef, @"HYPERLINK\""(.*?)\""", "");
                    skipyearinnerTextSurGivRef = Regex.Replace(skipyearinnerTextSurGivRef, @"HYPERLINK\""(.*?)\""", "");
                    skipyearinnerTextOrg = Regex.Replace(skipyearinnerTextOrg, @"HYPERLINK\""(.*?)\""", "");
                    skipyearAfterOutRef = Regex.Replace(skipyearAfterOutRef, @"HYPERLINK\""(.*?)\""", "");
                }
                //if (Regex.IsMatch(skipyearinnerTextOrg, @"(http(s)?\/\/((dx)?(doi)?org\/)?)?(http(s)?\/\/((dx)?(doi)?org\/)?)"))//Program.Workflow == "lea" && 
                //{
                //    skipyearinnerTextGivSurRef = Regex.Replace(skipyearinnerTextGivSurRef, @"(http(s)?\/\/((dx)?(doi)?org\/)?)?(http(s)?\/\/((dx)?(doi)?org\/)?)", "");
                //    skipyearinnerTextSurGivRef = Regex.Replace(skipyearinnerTextSurGivRef, @"(http(s)?\/\/((dx)?(doi)?org\/)?)?(http(s)?\/\/((dx)?(doi)?org\/)?)", "");
                //    skipyearinnerTextOrg = Regex.Replace(skipyearinnerTextOrg, @"(http(s)?\/\/((dx)?(doi)?org\/)?)?(http(s)?\/\/((dx)?(doi)?org\/)?)", "");
                //    skipyearAfterOutRef = Regex.Replace(skipyearAfterOutRef, @"(http(s)?\/\/((dx)?(doi)?org\/)?)?(http(s)?\/\/((dx)?(doi)?org\/)?)", "");
                //}

                if (BeforeRef == AfterOutRef || skipyearinnerTextOrg == skipyearAfterOutRef || skipyearinnerTextOrg == skipyearinnerTextSurGivRef || skipyearinnerTextOrg == skipyearinnerTextGivSurRef)
                {
                    RefValiResult = true;
                }

                string skipdoi = "";
                string tempdoi = "";
                if (DummGivSurRefOut.Descendants("doi").Any() && DummGivSurRefOut.Descendants("doi") != null)
                {
                    skipdoi = DummGivSurRefOut.Descendants("doi").FirstOrDefault().Value;
                    tempdoi = @"<doi>";
                }
                if (!RefValiResult && !string.IsNullOrEmpty(skipdoi))
                {
                    string Replacetext = "";
                    string Findtext = "";
                    string FindTagPattern = "";
                    string partTagPattern = "";
                    string doipattern = stringtopatternChange(skipdoi);
                    doipattern = doipattern.Replace("\\/", "(\\s*)\\/(\\s*)");
                    doipattern = doipattern.Replace("org\\:", "org(\\/|\\:)");
                    doipattern = doipattern.Replace("org\\/", "org(\\/|\\:)");
                    string skipdoipattern = "";
                    string skipdoitagpattern = "";
                    string partval = "";
                    bool firstval = false;
                    bool secondval = false;
                    if (Regex.IsMatch(BackupBeforeRef, @"\s*((((Review|Article)(\.|\,|\:|\;|\u002D|\u2212|\u2013|\u200B)?(\s*))?(doi(\.|\,|\:|\;|\u002D|\u2212|\u2013|\u200B)?\s*)?doi|(doi(\.|\,|\:|\;|\u002D|\u2212|\u2013|\u200B)?\s*)?(doi(\.|\,|\:|\;|\u002D|\u2212|\u2013|\u200B)?\s*)?(http(s)?(\:)?\/\/((www(\.)?)?(dx(\.)?)?(doi(\.)?)?org(\/|\:)?)?)?(http(s)?(\:)?\/\/((www(\.)?)?(dx(\.)?)?(doi(\.)?)?org(\/)?)?))(\.|\,|\:|\;|\u002D|\u2212|\u2013|\u200B)?)\s*" + doipattern, RegexOptions.IgnoreCase))
                    {
                        Replacetext = Regex.Match(BackupBeforeRef, @"\s*((((Review|Article)(\.|\,|\:|\;|\u002D|\u2212|\u2013|\u200B)?(\s*))?(doi(\.|\,|\:|\;|\u002D|\u2212|\u2013|\u200B)?\s*)?doi|(doi(\.|\,|\:|\;|\u002D|\u2212|\u2013|\u200B)?\s*)?(doi(\.|\,|\:|\;|\u002D|\u2212|\u2013|\u200B)?\s*)?(http(s)?(\:)?\/\/((www(\.)?)?(dx(\.)?)?(doi(\.)?)?org(\/|\:)?)?)?(http(s)?(\:)?\/\/((www(\.)?)?(dx(\.)?)?(doi(\.)?)?org(\/)?)?))(\.|\,|\:|\;|\u002D|\u2212|\u2013|\u200B)?)\s*" + doipattern, RegexOptions.IgnoreCase).Value;
                        Replacetext = Replacetext.Replace(skipdoi, "").Trim();
                        skipdoi = skipdoi.Replace("org:", "org/");
                        Replacetext = Replacetext.Replace(skipdoi, "").Trim();
                        skipdoi = skipdoi.Replace("org/", "org:");
                        Replacetext = Replacetext.Replace(skipdoi, "").Trim();
                        string[] tempsplit = Replacetext.Split(' ');
                        if(tempsplit.Count()>1)
                        {
                            partval = tempsplit[0].Trim();
                            partTagPattern = stringtopatternChange(Regex.Replace(partval, @"[\s*\,\.\;\:\u002D\u2212\u2013\u200B]", string.Empty).Trim());
                            Replacetext = tempsplit[1].Trim();
                        }
                        Findtext = Regex.Replace(Replacetext, @"[\s*\,\.\;\:\u002D\u2212\u2013\u200B]", string.Empty).Trim();
                        skipdoipattern = Regex.Replace(skipdoi, @"[\s*\,\.\;\:\u002D\u2212\u2013\u200B]", string.Empty).Trim();

                        FindTagPattern = stringtopatternChange(Findtext);
                        skipdoitagpattern = stringtopatternChange(skipdoipattern);
                        FindTagPattern = Regex.Replace(FindTagPattern, @"org(\:|\/)", "org");
                        FindTagPattern = Regex.Replace(FindTagPattern, "org", @"org(\:|\/)?");
                        skipdoitagpattern = Regex.Replace(skipdoitagpattern, @"org(\:|\/)", "org");
                        skipdoitagpattern = Regex.Replace(skipdoitagpattern, "org", @"org(\:|\/)?");

                    }
                    if (!Regex.IsMatch(skipyearinnerTextGivSurRef, FindTagPattern + skipdoitagpattern) && Regex.IsMatch(skipyearinnerTextOrg, FindTagPattern + skipdoitagpattern))
                    {
                        secondval = true;
                        skipyearinnerTextOrg = Regex.Replace(skipyearinnerTextOrg, FindTagPattern + skipdoitagpattern, skipdoipattern, RegexOptions.IgnoreCase);
                        if (BeforeRef == AfterOutRef || skipyearinnerTextOrg == skipyearAfterOutRef || skipyearinnerTextOrg == skipyearinnerTextSurGivRef || skipyearinnerTextOrg == skipyearinnerTextGivSurRef)
                        {
                            RefValiResult = true;
                        }
                        skipyearinnerTextOrg = Regex.Replace(skipyearinnerTextOrg, skipdoitagpattern, "doi" + skipdoipattern, RegexOptions.IgnoreCase);
                        if (BeforeRef == AfterOutRef || skipyearinnerTextOrg == skipyearAfterOutRef || skipyearinnerTextOrg == skipyearinnerTextSurGivRef || skipyearinnerTextOrg == skipyearinnerTextGivSurRef)
                        {
                            RefValiResult = true;
                        }
                        skipyearinnerTextOrg = Regex.Replace(skipyearinnerTextOrg, "doi" + skipdoitagpattern, skipdoipattern, RegexOptions.IgnoreCase);
                        if (BeforeRef == AfterOutRef || skipyearinnerTextOrg == skipyearAfterOutRef || skipyearinnerTextOrg == skipyearinnerTextSurGivRef || skipyearinnerTextOrg == skipyearinnerTextGivSurRef)
                        {
                            RefValiResult = true;
                        }
                    }
                    if (!string.IsNullOrEmpty(partval) && !Regex.IsMatch(skipyearinnerTextGivSurRef, partTagPattern + FindTagPattern + skipdoitagpattern) && Regex.IsMatch(skipyearinnerTextOrg, partTagPattern + FindTagPattern + skipdoitagpattern))
                    {
                        firstval = true;
                        skipyearinnerTextOrg = Regex.Replace(skipyearinnerTextOrg, partTagPattern + FindTagPattern + skipdoitagpattern, FindTagPattern + skipdoipattern, RegexOptions.IgnoreCase);
                        if (BeforeRef == AfterOutRef || skipyearinnerTextOrg == skipyearAfterOutRef || skipyearinnerTextOrg == skipyearinnerTextSurGivRef || skipyearinnerTextOrg == skipyearinnerTextGivSurRef)
                        {
                            RefValiResult = true;
                        }
                    }
                    if (!string.IsNullOrEmpty(partval) && !Regex.IsMatch(skipyearinnerTextGivSurRef, partTagPattern + skipdoitagpattern) && Regex.IsMatch(skipyearinnerTextOrg, partTagPattern + skipdoitagpattern))
                    {
                        firstval = true;
                        skipyearinnerTextOrg = Regex.Replace(skipyearinnerTextOrg, partTagPattern + skipdoitagpattern, skipdoipattern, RegexOptions.IgnoreCase);
                        if (BeforeRef == AfterOutRef || skipyearinnerTextOrg == skipyearAfterOutRef || skipyearinnerTextOrg == skipyearinnerTextSurGivRef || skipyearinnerTextOrg == skipyearinnerTextGivSurRef)
                        {
                            RefValiResult = true;
                        }
                    }
                    if (firstval||secondval)
                    {
                        tempdoi += ",";
                    }
                    if (firstval)
                    {
                        tempdoi += partval;
                    }
                    if (secondval)
                    {
                        if(firstval)
                        {
                            tempdoi += " ";
                        }
                        tempdoi +=  Replacetext;
                    }
                    if (firstval || secondval)
                    {
                        Resultcollect += tempdoi + "|";
                    }
                    if (!RefValiResult)
                    {
                        skipyearinnerTextGivSurRef = Regex.Replace(skipyearinnerTextGivSurRef, "(" + FindTagPattern + "|doi|)" + skipdoitagpattern, "");
                        skipyearinnerTextSurGivRef = Regex.Replace(skipyearinnerTextSurGivRef, "(" + FindTagPattern + "|doi|)" + skipdoitagpattern, "");
                        skipyearinnerTextOrg = Regex.Replace(skipyearinnerTextOrg, "(" + FindTagPattern + "|doi|)" + skipdoitagpattern, "");
                        skipyearAfterOutRef = Regex.Replace(skipyearAfterOutRef, "(" + FindTagPattern + "|doi|)" + skipdoitagpattern, "");
                        if (BeforeRef == AfterOutRef || skipyearinnerTextOrg == skipyearAfterOutRef || skipyearinnerTextOrg == skipyearinnerTextSurGivRef || skipyearinnerTextOrg == skipyearinnerTextGivSurRef)
                        {
                            RefValiResult = true;
                        }
                    }
                }

                string skipfpage = "";
                string tempfpage = "";
                if (DummGivSurRefOut.Descendants("fpage").Any() && DummGivSurRefOut.Descendants("fpage") != null)
                {
                    skipfpage = DummGivSurRefOut.Descendants("fpage").FirstOrDefault().Value;
                    tempfpage = @"<fpage>";
                }
                else if (DummGivSurRefOut.Descendants("elocator").Any() && DummGivSurRefOut.Descendants("elocator") != null)
                {
                    skipfpage = DummGivSurRefOut.Descendants("elocator").FirstOrDefault().Value;
                    tempfpage = @"<elocator>";
                }
                if (!RefValiResult && !string.IsNullOrEmpty(skipfpage))
                {
                    string Replacetext = "";
                    string Findtext = "";
                    if (Regex.IsMatch(BackupBeforeRef, @"\s+((p(p)?|No)(\.|\,|\:|\;|\u002D|\u2212|\u2013|\u200B)?)\s*" + skipfpage, RegexOptions.IgnoreCase))
                    {
                        Replacetext = Regex.Match(BackupBeforeRef, @"\s+((p(p)?|No)(\.|\,|\:|\;|\u002D|\u2212|\u2013|\u200B)?)\s*" + skipfpage, RegexOptions.IgnoreCase).Value;
                        Replacetext = Replacetext.Replace(skipfpage, "").Trim();
                        Findtext = Regex.Replace(Replacetext, @"[\s*\,\.\;\:\u002D\u2212\u2013\u200B]", string.Empty).Trim();
                    }
                    if (!Regex.IsMatch(skipyearinnerTextGivSurRef, Findtext + skipfpage) && Regex.IsMatch(skipyearinnerTextOrg, Findtext + skipfpage))
                    {
                        skipyearinnerTextOrg = Regex.Replace(skipyearinnerTextOrg, Findtext + skipfpage, skipfpage, RegexOptions.IgnoreCase);
                        tempfpage += "," + Replacetext;
                        Resultcollect += tempfpage + "|";
                        if (BeforeRef == AfterOutRef || skipyearinnerTextOrg == skipyearAfterOutRef || skipyearinnerTextOrg == skipyearinnerTextSurGivRef || skipyearinnerTextOrg == skipyearinnerTextGivSurRef)
                        {
                            RefValiResult = true;
                        }
                    }
                }

                string skipvol = "";
                string tempvol = "";
                if (DummGivSurRefOut.Descendants("volume").Any() && DummGivSurRefOut.Descendants("volume") != null)
                {
                    skipvol = DummGivSurRefOut.Descendants("volume").FirstOrDefault().Value;
                    tempvol = @"<volume>";
                }
                if (!RefValiResult && !string.IsNullOrEmpty(tempvol))
                {
                    string Replacetext = "";
                    string Findtext = "";
                    if (Regex.IsMatch(BackupBeforeRef, @"\s+(vol|volume)(\.|\,|\:|\;|\u002D|\u2212|\u2013|\u200B)?\s*" + skipvol, RegexOptions.IgnoreCase))
                    {
                        Replacetext = Regex.Match(BackupBeforeRef, @"\s+(vol|volume)(\.|\,|\:|\;|\u002D|\u2212|\u2013|\u200B)?\s*" + skipvol, RegexOptions.IgnoreCase).Value;
                        Replacetext = Replacetext.Replace(skipvol, "").Trim();
                        Findtext = Regex.Replace(Replacetext, @"[\s*\,\.\;\:\u002D\u2212\u2013\u200B]", string.Empty).Trim();
                    }
                    if (!Regex.IsMatch(skipyearinnerTextGivSurRef, Findtext + skipvol) && Regex.IsMatch(skipyearinnerTextOrg, Findtext + skipvol))
                    {
                        skipyearinnerTextOrg = Regex.Replace(skipyearinnerTextOrg, Findtext + skipvol, skipvol, RegexOptions.IgnoreCase);
                        tempvol += "," + Replacetext;
                        Resultcollect += tempvol + "|";
                        if (BeforeRef == AfterOutRef || skipyearinnerTextOrg == skipyearAfterOutRef || skipyearinnerTextOrg == skipyearinnerTextSurGivRef || skipyearinnerTextOrg == skipyearinnerTextGivSurRef)
                        {
                            RefValiResult = true;
                        }
                    }
                }

                if (!RefValiResult && DummGivSurRefOut.Descendants("year").Any() && DummGivSurRefOut.Descendants("year") != null && DummGivSurRefOut.Descendants("year").FirstOrDefault().Value.Any())
                {
                    string skipfindyear = @"(\()?" + DummGivSurRefOut.Descendants("year").FirstOrDefault().Value + @"(\))?";
                    skipyearinnerTextGivSurRef = Regex.Replace(skipyearinnerTextGivSurRef, skipfindyear, "");
                    skipyearinnerTextSurGivRef = Regex.Replace(skipyearinnerTextSurGivRef, skipfindyear, "");
                    skipyearinnerTextOrg = Regex.Replace(skipyearinnerTextOrg, skipfindyear, "");
                    skipyearAfterOutRef = Regex.Replace(skipyearAfterOutRef, skipfindyear, "");
                    if (BeforeRef == AfterOutRef || skipyearinnerTextOrg == skipyearAfterOutRef || skipyearinnerTextOrg == skipyearinnerTextSurGivRef || skipyearinnerTextOrg == skipyearinnerTextGivSurRef)
                    {
                        RefValiResult = true;
                    }
                }

                if (!RefValiResult && DummGivSurRefOut.Descendants("issue").Any() && DummGivSurRefOut.Descendants("issue") != null && DummGivSurRefOut.Descendants("issue").FirstOrDefault().Value.Any())
                {
                    string skipfindyear = @"(\()?" + DummGivSurRefOut.Descendants("issue").FirstOrDefault().Value + @"(\))?";
                    skipyearinnerTextGivSurRef = Regex.Replace(skipyearinnerTextGivSurRef, skipfindyear, "");
                    skipyearinnerTextSurGivRef = Regex.Replace(skipyearinnerTextSurGivRef, skipfindyear, "");
                    skipyearinnerTextOrg = Regex.Replace(skipyearinnerTextOrg, skipfindyear, "");
                    skipyearAfterOutRef = Regex.Replace(skipyearAfterOutRef, skipfindyear, "");
                    if (BeforeRef == AfterOutRef || skipyearinnerTextOrg == skipyearAfterOutRef || skipyearinnerTextOrg == skipyearinnerTextSurGivRef || skipyearinnerTextOrg == skipyearinnerTextGivSurRef)
                    {
                        RefValiResult = true;
                    }
                }

                string skipchaptertitle = "";
                //if (!RefValiResult && DummGivSurRefOut.Descendants("citation")?.FirstOrDefault()?.Attributes("citation-type")?.FirstOrDefault()?.Value == "edited-book")
                string tempchaptertitle = "";
                if (DummGivSurRefOut.Descendants("chapter-title").Any() && DummGivSurRefOut.Descendants("chapter-title") != null)
                {
                    skipchaptertitle = DummGivSurRefOut.Descendants("chapter-title").FirstOrDefault().Value;
                    tempchaptertitle = @"</chapter-title>";
                }
                else if (DummGivSurRefOut.Descendants("article-title").Any() && DummGivSurRefOut.Descendants("article-title") != null)
                {
                    skipchaptertitle = DummGivSurRefOut.Descendants("article-title").FirstOrDefault().Value;
                    tempchaptertitle = @"</article-title>";
                }
                else if (DummGivSurRefOut.Descendants("book-title").Any() && DummGivSurRefOut.Descendants("book-title") != null)
                {
                    skipchaptertitle = DummGivSurRefOut.Descendants("book-title").FirstOrDefault().Value;
                    tempchaptertitle = @"</book-title>";
                }

                if (!RefValiResult && !string.IsNullOrEmpty(skipchaptertitle))
                {
                    string Replacetext = "";
                    string Findtext = "";
                    if (Regex.IsMatch(BackupBeforeRef, skipchaptertitle + @"(\.|\,|\:|\;|\u002D|\u2212|\u2013|\u200B)?\s*(In)(\.|\,|\:|\;|\u002D|\u2212|\u2013|\u200B)?\s*", RegexOptions.IgnoreCase))
                    {
                        Replacetext = Regex.Match(BackupBeforeRef, skipchaptertitle + @"(\.|\,|\:|\;|\u002D|\u2212|\u2013|\u200B)?\s*(In)(\.|\,|\:|\;|\u002D|\u2212|\u2013|\u200B)?\s", RegexOptions.IgnoreCase).Value;
                        Replacetext = Replacetext.Replace(skipchaptertitle, "").Trim();
                        Replacetext = Replacetext.TrimStart('.').Trim();
                        Findtext = Regex.Replace(Replacetext, @"[\s*\,\.\;\:\u002D\u2212\u2013\u200B]", string.Empty).Trim();
                    }

                    if (!string.IsNullOrEmpty(Findtext))
                    {
                        skipchaptertitle = Regex.Replace(skipchaptertitle, @"(\&amp\;|\&)(\#x(2212|2013)\;)", string.Empty);
                        skipchaptertitle = Regex.Replace(skipchaptertitle, @"\s*\,?\.?\;?\:?\-?\u2212?\u2013?\u200B?\u201C?\u201D?\u2018?\u2019?\u0027?", string.Empty);

                        if (!Regex.IsMatch(skipyearinnerTextGivSurRef, skipchaptertitle + Findtext) && Regex.IsMatch(skipyearinnerTextOrg, skipchaptertitle + Findtext))
                        {
                            skipyearinnerTextOrg = Regex.Replace(skipyearinnerTextOrg, skipchaptertitle + Findtext, skipchaptertitle, RegexOptions.IgnoreCase);
                            tempchaptertitle += "," + Replacetext;
                            Resultcollect += tempchaptertitle + "|";
                            if (BeforeRef == AfterOutRef || skipyearinnerTextOrg == skipyearAfterOutRef || skipyearinnerTextOrg == skipyearinnerTextSurGivRef || skipyearinnerTextOrg == skipyearinnerTextGivSurRef)
                            {
                                RefValiResult = true;
                            }
                        }
                    }
                }

                string skipbooktitle = "";
                string tempbooktitle = "";
                //if (!RefValiResult && DummGivSurRefOut.Descendants("citation")?.FirstOrDefault()?.Attributes("citation-type")?.FirstOrDefault()?.Value == "book")
                if (DummGivSurRefOut.Descendants("book-title").Any() && DummGivSurRefOut.Descendants("book-title") != null)
                {
                    skipbooktitle = DummGivSurRefOut.Descendants("book-title").FirstOrDefault().Value;
                    tempbooktitle = @"<book-title>";
                }
                else if (DummGivSurRefOut.Descendants("article-title").Any() && DummGivSurRefOut.Descendants("article-title") != null)
                {
                    skipbooktitle = DummGivSurRefOut.Descendants("article-title").FirstOrDefault().Value;
                    tempbooktitle = @"</article-title>";
                }

                if (!RefValiResult && !string.IsNullOrEmpty(skipbooktitle))
                {
                    string Replacetext = "";
                    string Findtext = "";
                    if (Regex.IsMatch(BackupBeforeRef, @"\s+(In(\.|\,|\:|\;|\u002D|\u2212|\u2013|\u200B|\s+)?)\s*" + skipbooktitle, RegexOptions.IgnoreCase))
                    {
                        Replacetext = Regex.Match(BackupBeforeRef, @"\s+(In(\.|\,|\:|\;|\u002D|\u2212|\u2013|\u200B|\s+)?)\s*" + skipbooktitle, RegexOptions.IgnoreCase).Value;
                        Replacetext = Replacetext.Replace(skipbooktitle, "").Trim();
                        Findtext = Regex.Replace(Replacetext, @"[\s*\,\.\;\:\u002D\u2212\u2013\u200B]", string.Empty).Trim();
                    }

                    if (!string.IsNullOrEmpty(Replacetext))
                    {
                        skipbooktitle = Regex.Replace(skipbooktitle, @"(\&amp\;|\&)(\#x(2212|2013)\;)", string.Empty, RegexOptions.IgnoreCase);
                        skipbooktitle = Regex.Replace(skipbooktitle, @"\s*\,?\.?\;?\:?\-?\u2212?\u2013?\u200B?\u201C?\u201D?\u2018?\u2019?\u0027?", string.Empty, RegexOptions.IgnoreCase);
                        if (!Regex.IsMatch(skipyearinnerTextGivSurRef, Findtext + skipbooktitle) && Regex.IsMatch(skipyearinnerTextOrg, Findtext + skipbooktitle))
                        {
                            skipyearinnerTextOrg = Regex.Replace(skipyearinnerTextOrg, Findtext + skipbooktitle, skipbooktitle, RegexOptions.IgnoreCase);
                            tempbooktitle += "," + Replacetext;
                            Resultcollect += tempbooktitle + "|";
                            if (BeforeRef == AfterOutRef || skipyearinnerTextOrg == skipyearAfterOutRef || skipyearinnerTextOrg == skipyearinnerTextSurGivRef || skipyearinnerTextOrg == skipyearinnerTextGivSurRef)
                            {
                                RefValiResult = true;
                            }
                        }
                    }
                }

                string skiparticletitle = "";
                string temparticletitle = "";
                if (DummGivSurRefOut.Descendants("article-title").Any() && DummGivSurRefOut.Descendants("article-title") != null)
                {
                    skiparticletitle = DummGivSurRefOut.Descendants("article-title").FirstOrDefault().Value;
                    temparticletitle = @"<article-title>";
                }
                if (!RefValiResult && !string.IsNullOrEmpty(skiparticletitle))
                {
                    string Replacetext = "";
                    string Findtext = "";
                    if (Regex.IsMatch(BackupBeforeRef, @"\s+(In(\.|\,|\:|\;|\u002D|\u2212|\u2013|\u200B|\s+)?)\s*" + skiparticletitle, RegexOptions.IgnoreCase))
                    {
                        Replacetext = Regex.Match(BackupBeforeRef, @"\s+(In(\.|\,|\:|\;|\u002D|\u2212|\u2013|\u200B|\s+)?)\s*" + skiparticletitle, RegexOptions.IgnoreCase).Value;
                        Replacetext = Replacetext.Replace(skiparticletitle, "").Trim();
                        Findtext = Regex.Replace(Replacetext, @"[\s*\,\.\;\:\u002D\u2212\u2013\u200B]", string.Empty).Trim();
                    }

                    if (!string.IsNullOrEmpty(Replacetext))
                    {
                        skiparticletitle = Regex.Replace(skiparticletitle, @"(\&amp\;|\&)(\#x(2212|2013)\;)", string.Empty, RegexOptions.IgnoreCase);
                        skiparticletitle = Regex.Replace(skiparticletitle, @"\s*\,?\.?\;?\:?\-?\u2212?\u2013?\u200B?\u201C?\u201D?\u2018?\u2019?\u0027?", string.Empty, RegexOptions.IgnoreCase);
                        if (!Regex.IsMatch(skipyearinnerTextGivSurRef, Findtext + skiparticletitle) && Regex.IsMatch(skipyearinnerTextOrg, Findtext + skiparticletitle))
                        {
                            skipyearinnerTextOrg = Regex.Replace(skipyearinnerTextOrg, Findtext + skiparticletitle, skiparticletitle, RegexOptions.IgnoreCase);
                            temparticletitle += "," + Replacetext;
                            Resultcollect += temparticletitle + "|";
                            if (BeforeRef == AfterOutRef || skipyearinnerTextOrg == skipyearAfterOutRef || skipyearinnerTextOrg == skipyearinnerTextSurGivRef || skipyearinnerTextOrg == skipyearinnerTextGivSurRef)
                            {
                                RefValiResult = true;
                            }
                        }
                    }
                }

                if (!RefValiResult && DummGivSurRefOut.Descendants("author").Any() && DummGivSurRefOut.Descendants("author") != null)
                {
                    DummGivSurRefOut.Descendants("author").ToList().ForEach(x =>
                    {
                        string Replace1 = x.Value;
                        string temp1 = "";
                        string temp2 = "";
                        foreach (XElement surnam in x.Descendants("surname").ToList())
                        {
                            temp1 += surnam.Value;
                        }
                        foreach (XElement givnam in x.Descendants("given-names").ToList())
                        {
                            temp2 += givnam.Value;
                        }
                        string Replace2 = temp1 + temp2;
                        string Replace3 = temp2 + temp1;
                        Replace1 = Regex.Replace(Replace1, @"([\s+\,\.\;\:])", "");
                        Replace2 = Regex.Replace(Replace2, @"([\s+\,\.\;\:])", "");
                        Replace3 = Regex.Replace(Replace3, @"([\s+\,\.\;\:])", "");
                        skipyearinnerTextGivSurRef = Regex.Replace(skipyearinnerTextGivSurRef, Replace1, "", RegexOptions.IgnoreCase);
                        skipyearinnerTextGivSurRef = Regex.Replace(skipyearinnerTextGivSurRef, Replace2, "", RegexOptions.IgnoreCase);
                        skipyearinnerTextGivSurRef = Regex.Replace(skipyearinnerTextGivSurRef, Replace3, "", RegexOptions.IgnoreCase);
                        skipyearinnerTextSurGivRef = Regex.Replace(skipyearinnerTextSurGivRef, Replace1, "", RegexOptions.IgnoreCase);
                        skipyearinnerTextSurGivRef = Regex.Replace(skipyearinnerTextSurGivRef, Replace2, "", RegexOptions.IgnoreCase);
                        skipyearinnerTextSurGivRef = Regex.Replace(skipyearinnerTextSurGivRef, Replace3, "", RegexOptions.IgnoreCase);
                        skipyearAfterOutRef = Regex.Replace(skipyearAfterOutRef, Replace1, "", RegexOptions.IgnoreCase);
                        skipyearAfterOutRef = Regex.Replace(skipyearAfterOutRef, Replace2, "", RegexOptions.IgnoreCase);
                        skipyearAfterOutRef = Regex.Replace(skipyearAfterOutRef, Replace3, "", RegexOptions.IgnoreCase);
                        skipyearinnerTextOrg = Regex.Replace(skipyearinnerTextOrg, Replace1, "", RegexOptions.IgnoreCase);
                        skipyearinnerTextOrg = Regex.Replace(skipyearinnerTextOrg, Replace2, "", RegexOptions.IgnoreCase);
                        skipyearinnerTextOrg = Regex.Replace(skipyearinnerTextOrg, Replace3, "", RegexOptions.IgnoreCase);
                    });
                    if (BeforeRef == AfterOutRef || skipyearinnerTextOrg == skipyearAfterOutRef || skipyearinnerTextOrg == skipyearinnerTextSurGivRef || skipyearinnerTextOrg == skipyearinnerTextGivSurRef)
                    {
                        RefValiResult = true;
                    }
                }

                if (!RefValiResult && DummGivSurRefOut.Descendants("name").Any() && DummGivSurRefOut.Descendants("name") != null)
                {
                    DummGivSurRefOut.Descendants("name").ToList().ForEach(x =>
                    {
                        string Replace1 = x.Value;
                        string temp1 = "";
                        string temp2 = "";
                        foreach (XElement surnam in x.Descendants("surname").ToList())
                        {
                            temp1 +=  surnam.Value;
                        }
                        foreach (XElement givnam in x.Descendants("given-names").ToList())
                        {
                            temp2 +=  givnam.Value;
                        }
                        string Replace2 = temp1 + temp2;
                        string Replace3 = temp2 + temp1;
                        Replace1 = Regex.Replace(Replace1, @"([\s+\,\.\;\:])", "");
                        Replace2 = Regex.Replace(Replace2, @"([\s+\,\.\;\:])", "");
                        Replace3 = Regex.Replace(Replace3, @"([\s+\,\.\;\:])", "");
                        skipyearinnerTextGivSurRef = Regex.Replace(skipyearinnerTextGivSurRef, Replace1, "", RegexOptions.IgnoreCase);
                        skipyearinnerTextGivSurRef = Regex.Replace(skipyearinnerTextGivSurRef, Replace2, "", RegexOptions.IgnoreCase);
                        skipyearinnerTextGivSurRef = Regex.Replace(skipyearinnerTextGivSurRef, Replace3, "", RegexOptions.IgnoreCase);
                        skipyearinnerTextSurGivRef = Regex.Replace(skipyearinnerTextSurGivRef, Replace1, "", RegexOptions.IgnoreCase);
                        skipyearinnerTextSurGivRef = Regex.Replace(skipyearinnerTextSurGivRef, Replace2, "", RegexOptions.IgnoreCase);
                        skipyearinnerTextSurGivRef = Regex.Replace(skipyearinnerTextSurGivRef, Replace3, "", RegexOptions.IgnoreCase);
                        skipyearAfterOutRef = Regex.Replace(skipyearAfterOutRef, Replace1, "", RegexOptions.IgnoreCase);
                        skipyearAfterOutRef = Regex.Replace(skipyearAfterOutRef, Replace2, "", RegexOptions.IgnoreCase);
                        skipyearAfterOutRef = Regex.Replace(skipyearAfterOutRef, Replace3, "", RegexOptions.IgnoreCase);
                        skipyearinnerTextOrg = Regex.Replace(skipyearinnerTextOrg, Replace1, "", RegexOptions.IgnoreCase);
                        skipyearinnerTextOrg = Regex.Replace(skipyearinnerTextOrg, Replace2, "", RegexOptions.IgnoreCase);
                        skipyearinnerTextOrg = Regex.Replace(skipyearinnerTextOrg, Replace3, "", RegexOptions.IgnoreCase);
                    });
                    if (BeforeRef == AfterOutRef || skipyearinnerTextOrg == skipyearAfterOutRef || skipyearinnerTextOrg == skipyearinnerTextSurGivRef || skipyearinnerTextOrg == skipyearinnerTextGivSurRef)
                    {
                        RefValiResult = true;
                    }
                }
                return Resultcollect + RefValiResult;

            }
            catch
            {
                return "false";
            }
        }

        public string refoutmissingtextreplacement(string orginalval, string modifiedcont)
        {
            string backuorg = orginalval;
            try
            {
                string[] ModifRefval = modifiedcont.Split('|', StringSplitOptions.None);
                if (ModifRefval.Count() > 1)
                {
                    foreach (string splsngva in ModifRefval)
                    {
                        string[] sepRefval = splsngva.Split(',', StringSplitOptions.None);
                        if (sepRefval.Count() > 1)
                        {
                            string FindTagPattern = stringtopatternChange(sepRefval[0].ToString());
                            string ReplaceAddedText = sepRefval[1].ToString();
                            if ((sepRefval[0].Contains("<book-title>") || sepRefval[0].Contains("<article-title>")) && Regex.IsMatch(orginalval, @"(\.|\,|\:|\;)?\s*\<\/x\>" + FindTagPattern))
                            {
                                orginalval = Regex.Replace(orginalval, @"(\.|\,|\:|\;)?(\s*)(\<\/x\>)(" + FindTagPattern + ")", "$1$2" + ReplaceAddedText + " $3$4");
                            }
                            else if ((sepRefval[0].Contains("</chapter-title>") || sepRefval[0].Contains("</article-title>") || sepRefval[0].Contains("</book-title>")) && Regex.IsMatch(orginalval, FindTagPattern + @"\<x\>(\.|\,|\:|\;)?\s*"))
                            {
                                orginalval = Regex.Replace(orginalval, "(" + FindTagPattern + @")(\<x\>)(\.|\,|\:|\;)?(\s*)", "$1$2$3$4" + ReplaceAddedText + " ");
                            }
                            else if (sepRefval[0].Contains("<fpage>") && Regex.IsMatch(orginalval, @"(\.|\,|\:|\;)?\s*\<\/x\>" + FindTagPattern))
                            {
                                orginalval = Regex.Replace(orginalval, @"(\.|\,|\:|\;)?(\s*)(\<\/x\>)(" + FindTagPattern + ")", "$1$2" + ReplaceAddedText + " $3$4");
                            }
                            else if (sepRefval[0].Contains("<volume>") && Regex.IsMatch(orginalval, @"(\.|\,|\:|\;)?\s*\<\/x\>" + FindTagPattern))
                            {
                                orginalval = Regex.Replace(orginalval, @"(\.|\,|\:|\;)?(\s*)(\<\/x\>)(" + FindTagPattern + ")", "$1$2" + ReplaceAddedText + " $3$4");
                            }
                            else if (sepRefval[0].Contains("<doi>") && Regex.IsMatch(orginalval, @"(\.|\,|\:|\;)?\s*\<\/x\>" + FindTagPattern))
                            {
                                if (sepRefval[1].Contains("http"))
                                {
                                    orginalval = Regex.Replace(orginalval, @"(\.|\,|\:|\;)?(\s*)(DOI(\.|\,|\:|\;)?(\s*))?(\<\/x\>)(" + FindTagPattern + ")", "$1$2$3" + ReplaceAddedText + "$6$7");
                                }
                                else
                                {
                                    orginalval = Regex.Replace(orginalval, @"(\.|\,|\:|\;)?(\s*)(DOI(\.|\,|\:|\;)?(\s*))?(\<\/x\>)(" + FindTagPattern + ")", "$1$2" + ReplaceAddedText + " " + "$3$6$7");
                                }
                            }
                        }
                    }
                }
                return orginalval;
            }

            catch
            {
                return backuorg;
            }
        }
        public static void LabelandGroupRefProcess(ref XDocument root)
        {
            string LabelExtractionPattern = @"^(?:(\s*)(\u002D|\u2212|\u2010|\u2013)?)?((\[|\()?(\s*)\d+(\s*)(\.|\-)?(\s*)(\]|\))?\s*)?";
            string GroupLabelExtractionPattern = @"(\bFrom(\s*)NLM(\.|\:)|\bsee(\.|\:)(\s*)((\()?[a-z]{1}\))|^(?:(\s*)(\u002D|\u2212|\u2010|\u2013)?)?((\[|\()?(\s*)\d+(\s*)\.?(\s*)(\]|\))?\s*)?((\()?[a-z]{1}\)))";
            var bibElements = root.Descendants("bib").Where(b => b.Parent != null && b.Parent.Name != "ref").ToList();
            int refCount = 0;
            foreach (XElement bib in bibElements)
            {
                refCount++;
                string refId = "B" + refCount.ToString();
                string bibContentText = bib.Value.Trim();
                Match labelMatch = Regex.Match(bibContentText, LabelExtractionPattern);
                int? year = ExtractYear(bib.Value);
                Match GrouplabelMatch = Regex.Match(bibContentText, GroupLabelExtractionPattern);
                XElement StructureElement = null;
                if (year > 1)
                {
                    WordtoXmlconversion.MainConversion.references.isContainsGroupRef = true;
                    StructureElement = new XElement("UnStructureGroupRef");
                }
                else
                {
                    StructureElement = new XElement("UnStructureRef");
                }
                XElement labelElement = bib.Descendants("label").FirstOrDefault();

                if (labelElement != null && !string.IsNullOrWhiteSpace(labelElement.Value))
                {
                    string refLabel = Regex.Replace(labelElement.Value.Trim(), @"(\(|\)|\[|\]|\-)", "");
                    var citationNodes = labelElement.NodesAfterSelf().ToList();
                    XElement newLabelElement = new XElement("label", refLabel);
                    XElement newInnerBib = new XElement("bib");
                    newInnerBib.Add(citationNodes);
                    XElement refElement = new XElement("ref", new XAttribute("id", refId), newLabelElement, StructureElement, newInnerBib);
                    labelElement.Remove();
                    bib.ReplaceWith(refElement);
                }
                else
                {
                    if (labelMatch.Success)
                    {
                        string refLabel = Regex.Replace(labelMatch.Groups[0].Value.Trim(), @"(\(|\)|\[|\]|\-)", "");
                        int labelLength = labelMatch.Groups[0].Value.Length;
                        string originalInnerXml = bib.Nodes().Aggregate("", (current, node) => current + node.ToString());
                        string cleanedInnerXml = originalInnerXml.Substring(labelLength).TrimStart();
                        XElement newInnerBib = new XElement("bib");
                        try
                        {
                            newInnerBib.Add(XElement.Parse($"<tmp>{cleanedInnerXml}</tmp>").Nodes());
                        }
                        catch (System.Xml.XmlException ex)
                        {
                            System.Diagnostics.Debug.WriteLine($"XML Parsing Error for ref {refId}: {ex.Message}");
                            newInnerBib.Add(new XText(cleanedInnerXml));
                        }
                        XElement refElement = null;
                        if (!string.IsNullOrEmpty(refLabel))
                        {
                            XElement newLabelElement = new XElement("label", refLabel);
                            refElement = new XElement("ref", new XAttribute("id", refId), newLabelElement, StructureElement, newInnerBib);
                        }
                        else
                        {
                            refElement = new XElement("ref", new XAttribute("id", refId), StructureElement, newInnerBib);
                        }
                        bib.ReplaceWith(refElement);
                    }
                }
            }
        }
        
        public static void GroupLabelRefProcess(ref XDocument root)
        {
            string LabelExtractionPattern = @"^(?:(\s*)(\u002D|\u2212|\u2010|\u2013)?)?((\[|\()?(\s*)([a-z])(\s*)\.?(\s*)(\]|\))?\s*)?";
            var bibElements = root.Descendants("R").Where(b => b.Parent != null && b.Parent.Name != "GroupRef").ToList();
            int refCount = 0;
            foreach (XElement bib in bibElements)
            {
                refCount++;
                string refId = "GR" + refCount.ToString();
                string bibContentText = bib.Value.Trim();
                Match labelMatch = Regex.Match(bibContentText, LabelExtractionPattern);
                XElement labelElement = bib.Descendants("label").FirstOrDefault();

                if (labelElement != null && !string.IsNullOrWhiteSpace(labelElement.Value))
                {
                    string refLabel = Regex.Replace(labelElement.Value.Trim(), @"(\(|\)|\[|\])","");
                    var citationNodes = labelElement.NodesAfterSelf().ToList();
                    XElement newLabelElement = new XElement("label", refLabel);
                    XElement newInnerBib = new XElement("R");
                    newInnerBib.Add(citationNodes);
                    XElement refElement = new XElement("GroupRef", new XAttribute("id", refId), newLabelElement, newInnerBib);
                    labelElement.Remove();
                    bib.ReplaceWith(refElement);
                }
                else
                {
                    if (labelMatch.Success)
                    {
                        string refLabel = Regex.Replace(labelMatch.Groups[0].Value.Trim(), @"(\(|\)|\[|\])","");
                        int labelLength = labelMatch.Groups[0].Value.Length;
                        string originalInnerXml = bib.Nodes().Aggregate("", (current, node) => current + node.ToString());
                        string cleanedInnerXml = originalInnerXml.Substring(labelLength).TrimStart();
                        XElement newInnerBib = new XElement("R");
                        try
                        {
                            newInnerBib.Add(XElement.Parse($"<tmp>{cleanedInnerXml}</tmp>").Nodes());
                        }
                        catch (System.Xml.XmlException ex)
                        {
                            System.Diagnostics.Debug.WriteLine($"XML Parsing Error for ref {refId}: {ex.Message}");
                            newInnerBib.Add(new XText(cleanedInnerXml));
                        }
                        XElement refElement = null;
                        if (!string.IsNullOrEmpty(refLabel))
                        {
                            XElement newLabelElement = new XElement("label", refLabel);
                            refElement = new XElement("GroupRef", new XAttribute("id", refId), newLabelElement, newInnerBib);
                        }
                        else
                        {
                            refElement = new XElement("GroupRef", new XAttribute("id", refId), newInnerBib);
                        }
                        bib.ReplaceWith(refElement);
                    }
                }
            }
        }
        
        public static void GroupRefCheckingProcess(ref XDocument root)
        {
            List<XElement> bibElements = root.XPathSelectElements("//ref/UnStructureGroupRef").ToList();
            string temprefs = string.Empty;
            foreach (XElement bib in bibElements)
            {
                temprefs += Regex.Replace(Regex.Replace(Regex.Replace(Regex.Replace(Regex.Replace(Regex.Replace(Regex.Replace(bib.Parent.ToString(), @"\r\n", ""), @"\t",""), @"\<UnStructureGroupRef(\s*)\/\>", ""), @"\<label\>([^<>]+?)\<\/label\>", ""), @"\<bib([^<>]+?)?\>(?:(\s*)(\u002D|\u2212|\u2010|\u2013)?)?(\s*)(\(|\[)?(\s*)(\d+)?(\.)?(\s*)(\)|\])?(\s*)",""), @"\<\/bib\>", ""), @"(\<ref([^<>]+?)?\>)(\s*)", "$1");
            }
            string InGroupRef = "<reflist>" + temprefs + "</reflist>";
            string llmOut = "";
            try
            {
                llmOut = AIProcess.GroupReferenceIdentificationQuery(InGroupRef, "ACEQuery_GroupReferenceIdentification");
            }
            catch (Exception ex)
            {
                
            }
            if (!string.IsNullOrEmpty(llmOut) && llmOut.Contains("</R>"))
            {
                XElement paraOut=null;
                XElement paraIn=null;
                try
                {
                    paraOut = XElement.Parse(llmOut, LoadOptions.PreserveWhitespace);
                    paraIn = XElement.Parse(InGroupRef, LoadOptions.PreserveWhitespace);
                }
                catch
                {
                }

                if (paraOut != null && paraIn != null && paraOut.Descendants("ref").Count() == paraIn.Descendants("ref").Count())
                {
                    var refLisOrg = Regex.Replace(Regex.Replace(Regex.Replace(Regex.Replace(paraIn.ToString(), @"(\s*)(\r)?(\n)", ""), @"(\&amp\;amp\;)", "&amp;"), @"(\&)", "&amp;"), @"(\&amp\;amp\;)", "&amp;");
                    var refLisMod = Regex.Replace(Regex.Replace(Regex.Replace(Regex.Replace(paraOut.ToString(), @"(\s*)(\r)?(\n)", ""), @"(\&amp\;amp\;)", "&amp;"), @"(\&)", "&amp;"), @"(\&amp\;amp\;)", "&amp;");
                    foreach (var texRef in paraIn.Descendants("ref"))
                    {
                        if (texRef.Attributes("id").Any() && texRef.Attributes("id") != null)
                        {
                            string attid = texRef.Attribute("id").Value;
                            XElement tagRef = paraOut.Descendants("ref").Where(x => x.Attributes("id").Any() && x.Attribute("id") != null && x.Attribute("id").Value == attid).FirstOrDefault();
                            XElement ReplacetagRef = root.XPathSelectElements("//ref").Where(x => x.Attributes("id").Any() && x.Attribute("id") != null && x.Attribute("id").Value == attid).FirstOrDefault();
                            if (tagRef != null && Regex.IsMatch(tagRef.ToString(), @"</R>", RegexOptions.IgnoreCase))
                            {
                                string refOutText = Regex.Replace(Regex.Replace(Regex.Replace(tagRef.ToString(), @"(\s*)\<R([^<>]+?)\>", ""), @"\<\/R\>"," "), @"\<(\/)?ref([^<>]+?)?\>", "").Trim();
                                string innerTextOrg = Regex.Replace(texRef.ToString(), @"\<(\/)?ref([^<>]+?)?\>", "").Trim();
                                if(refOutText== innerTextOrg)
                                {
                                    ReplacetagRef.Descendants("bib").FirstOrDefault().Value = string.Empty;
                                    ReplacetagRef.Descendants("bib").FirstOrDefault().Add(tagRef.Nodes());
                                    ReplacetagRef.Descendants("UnStructureGroupRef").Remove();
                                }
                            }
                        }
                    }
                }
            }
        }

        public static int ExtractYear(string reference)
        {
            if (string.IsNullOrWhiteSpace(reference)) return 0;
            string pattern = @"(\s+|\()(18|19|20)\d{2}([a-z])?\b";
            MatchCollection matches = Regex.Matches(reference, pattern);
            int yearcount = 0;
            foreach (var match in matches)
            {
                string currentyear = DateTime.Now.Year.ToString();
                if (int.TryParse(Regex.Replace(Regex.Replace(match.ToString().Trim(), @"\(", ""), @"([a-z])$",""), out int year))
                {
                    if (year <= DateTime.Now.Year)
                    {
                        yearcount++;
                    }
                }
            }
            return yearcount;
        }

        public void GetProcessedTail(ref XDocument root)
        {
            var VFirstRefCount = root.XPathSelectElements("//bib[@refid]").ToList();
            try
            {
                // "//bibliography", new List<string>() { "bib" });

                string logText = string.Empty;
                string AIlogText = string.Empty;
                string SingleAIlogText = string.Empty;
                string arslog = string.Empty;
                List<XElement> FormatChanges = root.Descendants().Elements("bib").ToList();
                int refcout = 0;
                FormatChanges.ToList().ForEach(refe =>
                {
                    refcout++;
                    refe.Add(new XAttribute("refid", "B" + refcout.ToString()));
                });
                Debug.Print("Attribute id re-arrange");
                foreach (var TailTag in root.Descendants().Elements("bib").ToList())
                {
                    if (TailTag != null)
                    {
                        try
                        {
                            var Reflist = root.XPathSelectElements("//bib").ToList();
                            if (Reflist.Count() > 0)
                            {
                                Dictionary<XElement, int> dictRef = new Dictionary<XElement, int>();
                                int I = 0; int K = 1;
                                foreach (var refEl in Reflist)
                                {
                                    dictRef.Add(refEl, K);
                                    I = I + 1;
                                    if (I == 20)
                                    {
                                        K = K + 1;
                                        I = 0;
                                    }
                                }
                                Dictionary<int, List<XElement>> DicRefElement = dictRef.GroupBy(x => x.Value).ToDictionary(t => t.Key, t => t.Select(r => r.Key).ToList());
                                foreach (KeyValuePair<int, List<XElement>> dicdata in DicRefElement)
                                {
                                    var refs = new references().NewGetReferences(dicdata.Value.Select(x => Regex.Replace(Regex.Replace(x.Value, @"(\<\/bib\>)", ""), @"(\<bib.*?\>)", "")).ToList());

                                    arslog += refs + Environment.NewLine;

                                    Debug.Print("Reference ARS Process");

                                    if (!string.IsNullOrEmpty(refs))
                                    {
                                        var refList = XElement.Parse(refs);
                                        if (refList != null && refList.Elements().Count() == 0)
                                        {
                                            refs = new references().NewGetReferences(dicdata.Value.Select(x => Regex.Replace(Regex.Replace(x.Value, @"(\<\/bib\>)", ""), @"(\<bib.*?\>)", "")).ToList());
                                        }
                                    }
                                    if (!string.IsNullOrEmpty(refs))
                                    {
                                        var refList = XElement.Parse(refs);
                                        if (refList != null && refList.Elements().Count() == 0)
                                        {
                                            System.Threading.Thread.Sleep(1000);
                                            refs = new references().NewGetReferences(dicdata.Value.Select(x => Regex.Replace(Regex.Replace(x.Value, @"(\<\/bib\>)", ""), @"(\<bib.*?\>)", "")).ToList());
                                        }
                                    }
                                    if (!string.IsNullOrEmpty(refs))
                                    {
                                        var refListEle = XElement.Parse(refs);
                                        if (refListEle != null && refListEle.Elements().Count() != 0)
                                        {
                                            var RefElements = refListEle.Elements();

                                            foreach (var RefElement in RefElements.Reverse())
                                            {
                                                string Refmislabel = null;
                                                XElement mixedCitation = RefElement.Descendants("mixed-citation").FirstOrDefault();
                                                string refText = GetInnerXml(mixedCitation);

                                                string innerTextOrg = RefElement.Value.Trim();//karupps label 21022025

                                                var Labmatch = Regex.Match(refText, @"^(?:(\s*)(\u002D|\u2212|\u2010|\u2013)?)?(\s*)(\(|\[)?(\s*)(\d+)(\.)?(\s*)(\)|\])?(\s*)");
                                                if (Labmatch != null && !string.IsNullOrEmpty(Labmatch.Value))
                                                {
                                                    Refmislabel = Labmatch.Value.ToString().Trim();
                                                }

                                                refText = Regex.Replace(refText, @"^(?:(\s*)(\u002D|\u2212|\u2010|\u2013)?)?((\[|\()?\d+(\.)?(\]|\))?(\s*))", "");

                                                bool NewMethod = true; // Individual reference structuring skip variable
                                                if (!Regex.IsMatch(refText, @"(article-title|person-group|acs-cite-author)", RegexOptions.IgnoreCase))
                                                {
                                                    string refOutText = string.Empty;
                                                    if (Refmislabel != null)
                                                    {
                                                        XElement misslabel = new XElement("label");
                                                        misslabel.Value = Refmislabel;
                                                        if (!mixedCitation.Parent.Descendants("label").Any())
                                                        {
                                                            mixedCitation.AddBeforeSelf(misslabel);
                                                        }
                                                    }

                                                    Debug.Print("ARS Missing Reference Collection");

                                                    if (NewMethod)
                                                    {
                                                        XElement Refunstruc = new XElement("UnStructureRef");
                                                        XElement GroupRefunstruc = new XElement("UnStructureGroupRef");
                                                        if (WordtoXmlconversion.MainConversion.references.isContainsGroupRef && Regex.IsMatch(refText, @"((\b|\(|\s+)[a-z]{1}\)(\s+)|\bFrom(\s*)NLM(\.|\:)?)") && (Regex.Matches(refText, @"((\b|\(|\s+)[a-z]{1}\)(\s+))").Count() > 1 | Regex.Matches(refText, @"(\bFrom(\s*)NLM(\.|\:)?)").Count() > 0))
                                                        {
                                                            mixedCitation.AddBeforeSelf(GroupRefunstruc);
                                                        }
                                                        else
                                                        {
                                                            mixedCitation.AddBeforeSelf(Refunstruc);
                                                        }
                                                    }
                                                    else
                                                    {
                                                        if (WordtoXmlconversion.MainConversion.references.isContainsGroupRef && Regex.IsMatch(refText, @"(\([a-z]{1}\))"))
                                                        {
                                                            string refLabel = string.Empty;
                                                            foreach (string item in Regex.Split(refText, @"\(([a-z])\)"))
                                                            {
                                                                if (string.IsNullOrEmpty(item)) continue;
                                                                string gruplab = Regex.Replace(item, @"(\(|\)|\[|\])", "").Trim();
                                                                if (gruplab.Length > 1 && gruplab.Length < 3) { refLabel = gruplab; continue; }
                                                                if (item.Length == 1) { refLabel = item; continue; }
                                                                string tempText = ReferenceStructure(item.Trim());

                                                                if (string.IsNullOrEmpty(tempText) || tempText.Contains("unable to structure the reference"))
                                                                {
                                                                    tempText = ReferenceStructure(item.Trim());
                                                                }
                                                                if (string.IsNullOrEmpty(tempText) || tempText.Contains("unable to structure the reference"))
                                                                {
                                                                    System.Threading.Thread.Sleep(1000);
                                                                    tempText = ReferenceStructure(item.Trim());
                                                                }

                                                                tempText = Regex.Match(tempText, "<citation[^>]*>(.*?)</citation>").Value;

                                                                if (string.IsNullOrEmpty(tempText))
                                                                {
                                                                    tempText = "<citation citation-type=\"error\">" + item.Trim() + "</citation>";
                                                                }
                                                                if (!string.IsNullOrEmpty(tempText) && tempText.Contains("unable to structure the reference"))
                                                                {
                                                                    tempText = "<citation citation-type=\"journal\">" + item.Trim() + "</citation>";
                                                                }
                                                                if (!string.IsNullOrEmpty(refLabel))
                                                                {
                                                                    string temprefOutText = "<ref>" + tempText + "</ref>";

                                                                    string Repdoiurl = validatedoiurlxtag(temprefOutText);
                                                                    Repdoiurl = Regex.Replace(Repdoiurl, @"(\r)?\n\s*", "");
                                                                    temprefOutText = "<ref>" + Repdoiurl + "</ref>";

                                                                    string refvalgroupresult = Validatebeforeandafterreference(item.Trim(), temprefOutText);
                                                                    if (refvalgroupresult.ToLower().Contains("true"))
                                                                    {
                                                                        string reffinalresult = refoutmissingtextreplacement(tempText, refvalgroupresult);
                                                                        tempText = reffinalresult;
                                                                    }
                                                                    else
                                                                    {
                                                                        tempText = "<citation citation-type=\"journal\">" + item.Trim() + "</citation>";
                                                                    }
                                                                    tempText = Regex.Replace(tempText, "(<citation[^>]*>)", "$1<label>" + refLabel + "</label>");
                                                                }
                                                                refOutText += tempText;
                                                            }
                                                        }
                                                        else
                                                        {
                                                            refOutText = ReferenceStructure(refText);

                                                            if (string.IsNullOrEmpty(refOutText) || refOutText.Contains("unable to structure the reference"))
                                                            {
                                                                refOutText = ReferenceStructure(refText);
                                                            }
                                                            if (string.IsNullOrEmpty(refOutText) || refOutText.Contains("unable to structure the reference"))
                                                            {
                                                                System.Threading.Thread.Sleep(1000);
                                                                refOutText = ReferenceStructure(refText);
                                                            }
                                                            if (string.IsNullOrEmpty(refOutText))
                                                            {
                                                                //XElement refOut = new XElement("ref");
                                                                //XElement E1 = new XElement("xnote");
                                                                //XElement E2 = new XElement("p", refText);
                                                                //E1.Add(E2);
                                                                //refOut.Add(E1);
                                                                //if (refOut != null)
                                                                //{
                                                                mixedCitation.Value = string.Empty;
                                                                mixedCitation.Add(refText);
                                                                logText += "\r\n" + innerTextOrg + "\r\n" + refText + Environment.NewLine;
                                                                //}
                                                            }
                                                        }
                                                        XElement xElement = null;
                                                        if (!string.IsNullOrEmpty(refOutText) && !refOutText.Contains("unable to structure the reference"))
                                                        {
                                                            try
                                                            {
                                                                refOutText = "<ref>" + refOutText + "</ref>";
                                                                string refvalresult = "false";

                                                                if (!WordtoXmlconversion.MainConversion.references.isContainsGroupRef)
                                                                {
                                                                    string Repdoiurl = validatedoiurlxtag(refOutText);
                                                                    Repdoiurl = Regex.Replace(Repdoiurl, @"(\r)?\n\s*", "");
                                                                    refOutText = "<ref>" + Repdoiurl + "</ref>";
                                                                    refvalresult = Validatebeforeandafterreference(innerTextOrg, refOutText);
                                                                }

                                                                if (refvalresult.ToLower().Contains("true"))
                                                                {
                                                                    string reffinalresult = refoutmissingtextreplacement(refOutText, refvalresult);

                                                                    xElement = XElement.Parse(reffinalresult);
                                                                    XElement mixedCitationNew = new XElement("mixed-citation");
                                                                    XAttribute citationType = new XAttribute("citation-type", "");
                                                                    if (xElement != null)
                                                                    {
                                                                        citationType.Value = xElement.Descendants("citation")?.FirstOrDefault()?.Attributes("citation-type")?.FirstOrDefault()?.Value;
                                                                        mixedCitationNew.Add(citationType);
                                                                        mixedCitationNew.Add(xElement.Descendants("citation")?.FirstOrDefault()?.Nodes());
                                                                        mixedCitation.ReplaceWith(mixedCitationNew);
                                                                        AIlogText += "\r\n" + innerTextOrg + "\r\n" + mixedCitationNew.ToString();
                                                                    }
                                                                }
                                                                else if (WordtoXmlconversion.MainConversion.references.isContainsGroupRef)
                                                                {
                                                                    XElement refOut = new XElement("ref");
                                                                    XDocument tempDoc = XDocument.Parse(refOutText);
                                                                    foreach (XElement item in tempDoc.Descendants("citation"))
                                                                    {
                                                                        if (item.Attributes().Any() && item.Attribute("citation-type") != null && item.Attribute("citation-type").Value != null && item.Attribute("citation-type").Value == "error")
                                                                        {
                                                                            XElement E1 = new XElement("xnote");
                                                                            XElement E2 = new XElement("p", item.Nodes());
                                                                            E1.Add(E2);
                                                                            refOut.Add(E1);
                                                                        }
                                                                        else
                                                                        {
                                                                            refOut.Add(item);
                                                                        }
                                                                    }
                                                                    if (refOut != null)
                                                                    {
                                                                        mixedCitation.ReplaceWith(refOut.Nodes());
                                                                        AIlogText += "\r\n" + innerTextOrg + "\r\n" + refOut.ToString();
                                                                    }
                                                                }
                                                                else
                                                                {
                                                                    logText += "Content mismatches between Input and API Output, refer below:-" + Environment.NewLine +
                                                                        "API Input: {'" + innerTextOrg + "'}" + Environment.NewLine + "Api Ouptput: {'" + refOutText.ToString() + "'}" + Environment.NewLine;
                                                                }
                                                            }
                                                            catch (Exception ex)
                                                            {
                                                                Console.WriteLine(ex.StackTrace + xElement.ToString() + refOutText + innerTextOrg);
                                                            }
                                                        }
                                                    }
                                                }
                                                dicdata.Value.Last().AddAfterSelf(RefElement);
                                            }
                                            dicdata.Value.Remove();
                                        }
                                    }
                                }
                            }

                        }
                        catch (Exception ex)
                        {
                            Console.WriteLine("tail : " + ex.Message);
                        }
                    }
                }

                int strefxcout = 0;
                root.XPathSelectElements("//ref").ToList().ForEach(refe =>
                {
                    strefxcout++;
                    refe.Attribute("id").Value = "B" + strefxcout.ToString();
                });

                Debug.Print("Multiple Reference Processing");

                var AIReflist = root.XPathSelectElements("//ref/UnStructureRef").ToList();
                if (AIReflist.Count() > 0)
                {
                    Dictionary<XElement, int> dictRef = new Dictionary<XElement, int>();
                    int I = 0; int K = 1;
                    foreach (var refEl in AIReflist)
                    {
                        dictRef.Add(refEl.Parent, K);
                        I = I + 1;
                        if (I == 8)
                        {
                            K = K + 1;
                            I = 0;
                        }
                    }
                    Dictionary<int, List<XElement>> DicRefElement = dictRef.GroupBy(x => x.Value).ToDictionary(t => t.Key, t => t.Select(r => r.Key).ToList());
                    foreach (KeyValuePair<int, List<XElement>> dicdata in DicRefElement)
                    {
                        var temprefs = "";
                        var Finaltemprefs = "";
                        foreach (var tempval in dicdata.Value)
                        {
                            temprefs += Regex.Replace(Regex.Replace(Regex.Replace(Regex.Replace(Regex.Replace(Regex.Replace(Regex.Replace(tempval.ToString(), @"\r\n", ""), @"\t", ""), @"\<UnStructureRef(\s*)\/\>", ""), @"\<label\>([^<>]+?)\<\/label\>", ""), @"\<mixed-citation([^<>]+?)?\>(?:(\s*)(\u002D|\u2212|\u2010|\u2013)?)?(\s*)(\(|\[)?(\s*)(\d+)?(\.)?(\s*)(\)|\])?(\s*)", ""), @"\<\/mixed-citation\>", ""), @"(\<ref([^<>]+?)?\>)(\s*)", "$1");
                        }
                        Finaltemprefs = "<reflist>" + temprefs + "</reflist>";
                        var refs = MultiReferenceStructure(Finaltemprefs);

                        AIlogText += refs + Environment.NewLine;

                        MatchCollection RefAttMiss = Regex.Matches(refs, @"(\<ref\s*)(id\s*=\s*)([A-z]+\d+)(\>)");

                        if (RefAttMiss.Count > 0)
                        {
                            refs = Regex.Replace(refs, @"(\<ref\s*)(id\s*=\s*)([A-Z]+\d+)(\>)", "$1$2\"$3\"$4");
                        }

                        if (!string.IsNullOrEmpty(refs) && !Regex.IsMatch(refs, "(article-title|person-group|year)", RegexOptions.IgnoreCase))
                        {
                            refs = MultiReferenceStructure("<reflist>" + temprefs + "</reflist>");
                        }

                        Debug.Print("Return Multiple Reference");

                        var refLisOrg = XElement.Parse(Finaltemprefs, LoadOptions.PreserveWhitespace);
                        var refListConvt = XElement.Parse(refs, LoadOptions.PreserveWhitespace);

                        foreach (var texRef in refLisOrg.Descendants("ref"))
                        {
                            XElement xElement = null;
                            string refOutText = string.Empty;
                            if (texRef.Attributes("id").Any() && texRef.Attributes("id") != null)
                            {
                                string attid = texRef.Attribute("id").Value;
                                XElement tagRef = refListConvt.Descendants("ref").Where(x => x.Attributes("id").Any() && x.Attribute("id") != null && x.Attribute("id").Value == attid).FirstOrDefault();
                                XElement ReplacetagRef = root.XPathSelectElements("//ref").Where(x => x.Attributes("id").Any() && x.Attribute("id") != null && x.Attribute("id").Value == attid).FirstOrDefault();
                                if (tagRef != null && Regex.IsMatch(tagRef.ToString(), @"(article-title|person-group)", RegexOptions.IgnoreCase))
                                {
                                    refOutText = tagRef.ToString();
                                    string innerTextOrg = texRef.Value.ToString();
                                    string refvalresult = "false";

                                    string Repdoiurl = validatedoiurlxtag(refOutText);
                                    Repdoiurl = Regex.Replace(Repdoiurl, @"(\r)?\n\s*", "");
                                    refOutText = "<ref>" + Repdoiurl + "</ref>";
                                    refvalresult = Validatebeforeandafterreference(innerTextOrg, refOutText);

                                    if (refvalresult.ToLower().Contains("true"))
                                    {
                                        string reffinalresult = refoutmissingtextreplacement(refOutText, refvalresult);

                                        xElement = XElement.Parse(reffinalresult, LoadOptions.PreserveWhitespace);
                                        XElement mixedCitationNew = new XElement("mixed-citation");
                                        XAttribute citationType = new XAttribute("citation-type", "");
                                        if (xElement != null)
                                        {
                                            citationType.Value = xElement.Descendants("citation")?.FirstOrDefault()?.Attributes("citation-type")?.FirstOrDefault()?.Value;
                                            mixedCitationNew.Add(citationType);
                                            mixedCitationNew.Add(xElement.Descendants("citation")?.FirstOrDefault()?.Nodes());
                                            ReplacetagRef.Descendants("mixed-citation").FirstOrDefault().ReplaceWith(mixedCitationNew);
                                            ReplacetagRef.Descendants("UnStructureRef").Remove();
                                        }
                                    }
                                }
                            }
                        }
                    }
                }

                Debug.Print("Single Reference Processing");

                var SingleAIReflist = root.XPathSelectElements("//ref/UnStructureRef|//ref/UnStructureGroupRef").ToList();
                if (SingleAIReflist.Count() > 0)
                {
                    foreach (var tempval in SingleAIReflist)
                    {
                        var tempref = tempval.Parent.Descendants("mixed-citation").FirstOrDefault().ToString();
                        string Finaltemprefs = Regex.Replace(Regex.Replace(Regex.Replace(Regex.Replace(Regex.Replace(Regex.Replace(Regex.Replace(tempref, @"\r\n", ""), @"\t", ""), @"\<(UnStructureGroupRef|UnStructureRef)(\s*)\/\>", ""), @"\<label\>([^<>]+?)\<\/label\>", ""), @"\<mixed-citation([^<>]+?)?\>(?:(\s*)(\u002D|\u2212|\u2010|\u2013)?)?(\s*)(\(|\[)?(\s*)(\d+)(\.)?(\s*)(\)|\])?(\s*)", ""), @"\<\/mixed-citation\>", ""), @"(\<ref([^<>]+?)?\>)(\s*)", "$1");

                        //begin
                        string refOutText = string.Empty;
                        bool GroupRefprocess = false;

                        if (WordtoXmlconversion.MainConversion.references.isContainsGroupRef && Regex.IsMatch(Finaltemprefs, @"((\b|\(|\s+)[a-z]{1}\)(\s+)|\bFrom(\s*)NLM(\.|\:)?)"))
                        {
                            string refLabel = string.Empty;
                            foreach (string item in Regex.Split(Finaltemprefs, @"((?:\b|\(|\s+)[a-z]{1}(?:\))(?:\s+)|\bFrom(?:\s*)NLM(?:\.|\:)?)"))
                            {
                                if (string.IsNullOrEmpty(item)) continue;
                                string gruplab = Regex.Replace(item, @"(\(|\)|\[|\]|\s)", "").Trim();
                                if (gruplab.Length >= 1 && gruplab.Length < 3) { refLabel = gruplab; continue; }
                                if (item.Length == 1) { refLabel = item; continue; }
                                string tempText = ReferenceStructure(item.Trim());
                                GroupRefprocess = true;
                                if (string.IsNullOrEmpty(tempText) || tempText.Contains("unable to structure the reference"))
                                {
                                    tempText = ReferenceStructure(item.Trim());
                                }
                                if (string.IsNullOrEmpty(tempText) || tempText.Contains("unable to structure the reference"))
                                {
                                    System.Threading.Thread.Sleep(1000);
                                    tempText = ReferenceStructure(item.Trim());
                                }

                                tempText = Regex.Match(tempText, "<citation[^>]*>(.*?)</citation>").Value;

                                if (string.IsNullOrEmpty(tempText))
                                {
                                    tempText = "<citation citation-type=\"error\">" + item.Trim() + "</citation>";
                                }
                                if (!string.IsNullOrEmpty(tempText) && tempText.Contains("unable to structure the reference"))
                                {
                                    tempText = "<citation citation-type=\"journal\">" + item.Trim() + "</citation>";
                                }
                                if (!string.IsNullOrEmpty(refLabel))
                                {
                                    string temprefOutText = "<ref>" + tempText + "</ref>";

                                    string Repdoiurlx = validatedoiurlxtag(temprefOutText);
                                    Repdoiurlx = Regex.Replace(Repdoiurlx, @"(\r)?\n\s*", "");
                                    temprefOutText = "<ref>" + Repdoiurlx + "</ref>";

                                    string refvalgroupresult = Validatebeforeandafterreference(item.Trim(), temprefOutText);
                                    if (refvalgroupresult.ToLower().Contains("true"))
                                    {
                                        string reffinalresult = refoutmissingtextreplacement(tempText, refvalgroupresult);
                                        tempText = reffinalresult;
                                    }
                                    else
                                    {
                                        tempText = "<citation citation-type=\"journal\">" + item.Trim() + "</citation>";
                                    }
                                    tempText = Regex.Replace(tempText, "(<citation[^>]*>)", "$1<label>" + refLabel + "</label>");
                                }
                                refOutText += tempText;
                            }
                        }
                        else
                        {
                            refOutText = ReferenceStructure(Finaltemprefs);

                            if (string.IsNullOrEmpty(refOutText) || refOutText.Contains("unable to structure the reference"))
                            {
                                refOutText = ReferenceStructure(Finaltemprefs);
                            }
                            if (string.IsNullOrEmpty(refOutText) || refOutText.Contains("unable to structure the reference"))
                            {
                                System.Threading.Thread.Sleep(1000);
                                refOutText = ReferenceStructure(Finaltemprefs);
                            }
                            if (string.IsNullOrEmpty(refOutText))
                            {
                                tempval.Parent.Descendants("UnStructureRef").Remove();
                            }
                        }

                        SingleAIlogText += "\r\n" + refOutText + "\r\n" + Finaltemprefs + Environment.NewLine;

                        if (!string.IsNullOrEmpty(refOutText) && !refOutText.Contains("unable to structure the reference"))
                        {
                            refOutText = "<ref>" + refOutText + "</ref>";

                            if (GroupRefprocess)
                            {
                                Debug.Print("Group Reference Processing");

                                XElement refOut = new XElement("ref");
                                XDocument tempDoc = XDocument.Parse(refOutText);
                                foreach (XElement item in tempDoc.Descendants("citation"))
                                {
                                    if (item.Attributes().Any() && item.Attribute("citation-type") != null && item.Attribute("citation-type").Value != null && item.Attribute("citation-type").Value == "error")
                                    {
                                        XElement E1 = new XElement("xnote");
                                        XElement E2 = new XElement("p", item.Nodes());
                                        E1.Add(E2);
                                        refOut.Add(E1);
                                    }
                                    else
                                    {
                                        refOut.Add(item);
                                    }
                                }
                                if (refOut != null)
                                {
                                    tempval.Parent.Descendants("mixed-citation").FirstOrDefault().ReplaceWith(refOut.Nodes());
                                    if (tempval.Parent.Descendants("UnStructureRef").Any())
                                    {
                                        tempval.Parent.Descendants("UnStructureRef").Remove();
                                    }
                                    if (tempval.Parent.Descendants("UnStructureGroupRef").Any())
                                    {
                                        tempval.Parent.Descendants("UnStructureGroupRef").Remove();
                                    }
                                }
                            }
                            else
                            {
                                Debug.Print("Single Reference Collection Processing");

                                var refListConvt = XElement.Parse(refOutText, LoadOptions.PreserveWhitespace);

                                XElement xElement = null;

                                refOutText = refListConvt.ToString();
                                string innerTextOrg = Finaltemprefs;

                                string Repdoiurly = validatedoiurlxtag(refOutText);
                                Repdoiurly = Regex.Replace(Repdoiurly, @"(\r)?\n\s*", "");
                                refOutText = "<ref>" + Repdoiurly + "</ref>";
                                string refvalresult = Validatebeforeandafterreference(innerTextOrg, refOutText);

                                if (refvalresult.ToLower().Contains("true"))
                                {
                                    string reffinalresult = refoutmissingtextreplacement(refOutText, refvalresult);
                                    xElement = XElement.Parse(reffinalresult, LoadOptions.PreserveWhitespace);
                                    XElement mixedCitationNew = new XElement("mixed-citation");
                                    XAttribute citationType = new XAttribute("citation-type", "");
                                    if (xElement != null)
                                    {
                                        citationType.Value = xElement.Descendants("citation")?.FirstOrDefault()?.Attributes("citation-type")?.FirstOrDefault()?.Value;
                                        mixedCitationNew.Add(citationType);
                                        mixedCitationNew.Add(xElement.Descendants("citation")?.FirstOrDefault()?.Nodes());
                                        tempval.Parent.Descendants("mixed-citation").FirstOrDefault().ReplaceWith(mixedCitationNew);
                                        if (tempval.Parent.Descendants("UnStructureRef").Any())
                                        {
                                            tempval.Parent.Descendants("UnStructureRef").Remove();
                                        }
                                    }
                                }
                                else
                                {
                                    if (tempval.Parent.Descendants("UnStructureRef").Any())
                                    {
                                        tempval.Parent.Descendants("UnStructureRef").Remove();
                                    }
                                }
                            }
                        }
                    }
                }

                Debug.Print("Reference Log Collection Processing");

                if (!string.IsNullOrEmpty(arslog))
                {
                    File.WriteAllText(Program._fileName.Replace("_out.xml", "_ARS_RefStructureLog.txt"), arslog);
                }
                if (!string.IsNullOrEmpty(AIlogText))
                {
                    File.WriteAllText(Program._fileName.Replace("_out.xml", "_MultiRefStructureLog.txt"), AIlogText);
                }
                if (!string.IsNullOrEmpty(SingleAIlogText))
                {
                    File.WriteAllText(Program._fileName.Replace("_out.xml", "_SingleRefStructureLog.txt"), SingleAIlogText);
                }
                if (!string.IsNullOrEmpty(logText))
                {
                    File.WriteAllText(Program._fileName.Replace("_out.xml", "_RefUnStructureLog.txt"), logText);
                }

                int refxcout = 0;
                root.XPathSelectElements("//ref").ToList().ForEach(refe =>
                {
                    refxcout++;
                    refe.Attribute("id").Value = "B" + refxcout.ToString();
                });

                foreach (XElement forchan in FormatChanges)
                {
                    string attid = "";
                    string orgval = "";
                    string articleval = "";
                    XElement Elearticle = null;
                    if (Regex.IsMatch(forchan.ToString(), @"(\<(i|b|sup|sub)\>)"))
                    {
                        if (forchan.Attribute("refid") != null)
                        {
                            attid = forchan.Attribute("refid").Value;
                        }
                        orgval = forchan.ToString().Replace("\r\n", "").Replace("\t", "").Replace("<b>", "").Replace("</b>", "");
                        XElement temporg = XElement.Parse(orgval);
                        var modRef = root.XPathSelectElements("//ref").Where(x => x.Attributes("id").Any() && x.Attribute("id") != null && x.Attribute("id").Value == attid).FirstOrDefault();
                        if (modRef != null && modRef.Descendants("article-title").Any())
                        {
                            Elearticle = modRef.Descendants("article-title").FirstOrDefault();
                            articleval = Elearticle.Value;
                            string retbibval = biborgcomparearticle(temporg, articleval);
                            if (retbibval != null && !string.IsNullOrEmpty(retbibval))
                            {
                                string valref = "<temp>" + retbibval + "</temp>";
                                XElement Runex = XElement.Parse(valref);
                                Elearticle.Value = string.Empty;
                                Elearticle.Add(Runex.Nodes());
                            }
                        }
                    }
                }

                if (root.XPathSelectElements("//prefix").Count() > 0)
                {
                    foreach (var fpagecoll in root.XPathSelectElements("//author/prefix").Where(x => x.Value != null && x.Value.Any() && !string.IsNullOrEmpty(x.Value)).ToList())
                    {
                        XNode nextNode = fpagecoll.NextNode;
                        string tempspace = "";
                        if (nextNode != null)
                        {
                            if (nextNode.NodeType == XmlNodeType.Text)
                            {
                                tempspace = nextNode.ToString();
                                nextNode.Remove();
                            }
                            if (nextNode.NodeType == XmlNodeType.Element)
                            {
                                XElement nextSibling = nextNode as XElement;
                                if (nextSibling.Name == "x")
                                {
                                    tempspace = nextNode.ToString();
                                    nextNode.Remove();
                                }
                            }
                        }
                        if (!string.IsNullOrEmpty(tempspace))
                        {
                            fpagecoll.Parent.Descendants("surname").FirstOrDefault().AddFirst(fpagecoll.Value + tempspace);
                        }
                        else
                        {
                            fpagecoll.Parent.Descendants("surname").FirstOrDefault().AddFirst(fpagecoll.Value + new XText(" "));
                        }
                        fpagecoll.Remove();
                    }
                }

                foreach (var fpagecoll in root.XPathSelectElements("//elocator").Where(x => x.Value != null && x.Value.Any() && !string.IsNullOrEmpty(x.Value)).ToList())
                {
                    if (fpagecoll != null)
                    {
                        fpagecoll.Name = "elocation-id";
                    }
                }

                foreach (var nameetal in root.XPathSelectElements("//name").Where(x => x.Value != null && x.Value.Any() && !string.IsNullOrEmpty(x.Value) && Regex.IsMatch(x.Value, @"^(\s*)et(\s*)al(\.)?(\s*)$")).ToList())
                {
                    if (nameetal != null)
                    {
                        nameetal.Value = string.Empty;
                        nameetal.Name = "etal";
                    }
                }

                foreach (var fpagecoll in root.XPathSelectElements("//fpage").Where(x => x.Value != null && x.Value.Any() && !string.IsNullOrEmpty(x.Value) && Regex.IsMatch(x.Value, "^(e|0)") && !Regex.IsMatch(x.Value, "(−|-|–|\u2013|\u2212|\u002D)") && x.Parent.XPathSelectElements("lpage").Count() == 0).ToList())
                {
                    fpagecoll.Name = "elocation-id";
                }

                foreach (var fpagecoll in root.XPathSelectElements("//elocation-id").Where(x => x.Value != null && x.Value.Any() && !string.IsNullOrEmpty(x.Value) && !Regex.IsMatch(x.Value, "^(e|0)") && x.Parent.XPathSelectElements("lpage").Count() > 0).ToList())
                {
                    fpagecoll.Name = "fpage";
                }

                foreach (var fpagecoll in root.XPathSelectElements("//fpage").Where(x => x.Value != null && x.Value.Any() && !string.IsNullOrEmpty(x.Value) && !Regex.IsMatch(x.Value, "^(e|0)") && x.Parent.XPathSelectElements("lpage").Count() == 0 && x.Parent.XPathSelectElements("pub-id").Any() && x.Parent.XPathSelectElements("pub-id") != null && Regex.IsMatch(x.Parent.XPathSelectElements("pub-id").FirstOrDefault().Value, x.Value.Trim() + "$")).ToList())
                {
                    fpagecoll.Name = "elocation-id";
                }

                foreach (var fpagecoll in root.XPathSelectElements("//elocation-id").Where(x => x.Value != null && x.Value.Any() && !string.IsNullOrEmpty(x.Value) && !Regex.IsMatch(x.Value, "^(e|0)") && x.Parent.XPathSelectElements("lpage").Count() == 0 && x.Parent.XPathSelectElements("pub-id").Any() && x.Parent.XPathSelectElements("pub-id") != null && !Regex.IsMatch(x.Parent.XPathSelectElements("pub-id").FirstOrDefault().Value, x.Value.Trim() + "$")).ToList())
                {
                    fpagecoll.Name = "fpage";
                }

                foreach (var fpagecoll in root.XPathSelectElements("//elocation-id").Where(x => x.Value != null && x.Value.Any() && !string.IsNullOrEmpty(x.Value) && !Regex.IsMatch(x.Value, "^(e|0)") && x.Parent.XPathSelectElements("lpage").Count() == 0 && x.Parent.XPathSelectElements("pub-id").Count() == 0).ToList())
                {
                    fpagecoll.Name = "fpage";
                }

                foreach (var fpagecoll in root.XPathSelectElements("//elocation-id").Where(x => x.Value != null && x.Value.Any() && !string.IsNullOrEmpty(x.Value) && Regex.Matches(x.Value, "(e)").Count() > 1 && x.Parent.XPathSelectElements("lpage").Count() == 0 && x.Parent.XPathSelectElements("pub-id").Count() == 0).ToList())
                {
                    fpagecoll.Name = "fpage";
                }

                foreach (var fpagecoll in root.XPathSelectElements("//fpage").Where(x => x.Value != null && x.Value.Any() && !string.IsNullOrEmpty(x.Value) && Regex.Matches(x.Value, "(−|-|–|\u2013|\u2212|\u002D)").Count() > 0 && x.Parent.XPathSelectElements("lpage").Count() == 0 && x.Parent.XPathSelectElements("pub-id").Count() == 0).ToList())
                {
                    string fval = string.Empty;
                    string lval = string.Empty;
                    fval = Regex.Replace(fpagecoll.Value, @"(−|-|–|\u2013|\u2212|\u002D)((e)?\d+)", "");
                    lval = Regex.Replace(fpagecoll.Value, @"((e)?\d+)(−|-|–|\u2013|\u2212|\u002D)((e)?\d+)", "$4");
                    fpagecoll.Value = fval;
                    XElement templpage = new XElement("lpage");
                    templpage.Value = lval;
                    fpagecoll.AddAfterSelf(templpage);
                }

                int refcount = 0;
                root.XPathSelectElements("//ref").ToList().ForEach(refe =>
                {
                    refcount++;
                    refe.Attribute("id").Value = "B" + refcount.ToString();
                });
            }
            catch (Exception ex)
            {
                Console.WriteLine("getprocessed tail: " + ex.Message);
            }
            var VEndRefCount = root.XPathSelectElements("//ref[@id]").ToList();
            if (VEndRefCount.Count() > 0 && VFirstRefCount.Count() > 0 && VEndRefCount.Count() != VFirstRefCount.Count())
            {
                XElement spanTag = CommentTag2SpanTag("Reference Count Not Matched.");
                VEndRefCount.FirstOrDefault().AddAfterSelf(new XComment(this.GetOuterXML(spanTag)));
            }
        }

        public void NewGetProcessedTail(ref XDocument root)
        {
            var VFirstRefCount = root.XPathSelectElements("//ref[@id]").Select(e => new XElement(e)).ToList();
            try
            {
                string AIlogText = string.Empty;
                string SingleAIlogText = string.Empty;

                var AIReflist = root.XPathSelectElements("//ref/UnStructureRef").ToList();
                if (AIReflist.Count() > 0)
                {
                    Dictionary<XElement, int> dictRef = new Dictionary<XElement, int>();
                    int I = 0; int K = 1;
                    foreach (var refEl in AIReflist)
                    {
                        dictRef.Add(refEl.Parent, K);
                        I = I + 1;
                        if (I == 8)
                        {
                            K = K + 1;
                            I = 0;
                        }
                    }
                    Dictionary<int, List<XElement>> DicRefElement = dictRef.GroupBy(x => x.Value).ToDictionary(t => t.Key, t => t.Select(r => r.Key).ToList());
                    foreach (KeyValuePair<int, List<XElement>> dicdata in DicRefElement)
                    {
                        var temprefs = "";
                        var Finaltemprefs = "";
                        foreach (var tempval in dicdata.Value)
                        {
                            temprefs += Regex.Replace(Regex.Replace(Regex.Replace(Regex.Replace(Regex.Replace(Regex.Replace(Regex.Replace(Regex.Replace(Regex.Replace(tempval.ToString(), @"\r\n", ""), @"\t", ""), @"\<UnStructureRef(\s*)\/\>", ""), @"\<label\>([^<>]+?)\<\/label\>", ""), @"\<bib([^<>]+?)?\>(?:(\s*)(\u002D|\u2212|\u2010|\u2013)?)?(\s*)(\(|\[)?(\s*)(\d+)?(\.)?(\s*)(\)|\])?(\s*)", ""), @"\<\/bib\>", ""), @"\<(i|b|sup|sub)\>", ""), @"\<\/(i|b|sup|sub)\>", ""), @"(\<ref([^<>]+?)?\>)(\s*)", "$1");
                        }
                        Finaltemprefs = "<reflist>" + temprefs + "</reflist>";
                        var refs = MultiReferenceStructure(Finaltemprefs);

                        AIlogText += Finaltemprefs + Environment.NewLine + refs + Environment.NewLine;

                        MatchCollection RefAttMiss = Regex.Matches(refs, @"(\<ref\s*)(id\s*=\s*)([A-z]+\d+)(\>)");

                        if (RefAttMiss.Count > 0)
                        {
                            refs = Regex.Replace(refs, @"(\<ref\s*)(id\s*=\s*)([A-Z]+\d+)(\>)", "$1$2\"$3\"$4");
                        }

                        if (!string.IsNullOrEmpty(refs) && !Regex.IsMatch(refs, "(article-title|person-group|year)", RegexOptions.IgnoreCase))
                        {
                            refs = MultiReferenceStructure("<reflist>" + temprefs + "</reflist>");
                        }

                        Debug.Print("Return Multiple Reference");

                        if (Regex.IsMatch(refs, @"(article-title|person-group|collab)", RegexOptions.IgnoreCase))
                        {
                            Finaltemprefs = Regex.Replace(Regex.Replace(Regex.Replace(Regex.Replace(Finaltemprefs, @"(\r)?(\n)", ""), @"(\&amp\;amp\;)", "&amp;"), @"(\&)", "&amp;"), @"(\&amp\;amp\;)", "&amp;");
                            var refLisOrg = XElement.Parse(Finaltemprefs, LoadOptions.PreserveWhitespace);
                            refs = Regex.Replace(Regex.Replace(Regex.Replace(Regex.Replace(refs, @"(\r)?(\n)", ""), @"(\&amp\;amp\;)", "&amp;"), @"(\&)", "&amp;"), @"(\&amp\;amp\;)", "&amp;");
                            var refListConvt = XElement.Parse(refs, LoadOptions.PreserveWhitespace);
                            if (refLisOrg.Descendants("ref").Count() == refListConvt.Descendants("ref").Count())
                            {
                                foreach (var texRef in refLisOrg.Descendants("ref"))
                                {
                                    XElement xElement = null;
                                    string refOutText = string.Empty;
                                    if (texRef.Attributes("id").Any() && texRef.Attributes("id") != null)
                                    {
                                        string attid = texRef.Attribute("id").Value;
                                        XElement tagRef = refListConvt.Descendants("ref").Where(x => x.Attributes("id").Any() && x.Attribute("id") != null && x.Attribute("id").Value == attid).FirstOrDefault();
                                        XElement ReplacetagRef = root.XPathSelectElements("//ref").Where(x => x.Attributes("id").Any() && x.Attribute("id") != null && x.Attribute("id").Value == attid).FirstOrDefault();
                                        if (tagRef != null && Regex.IsMatch(tagRef.ToString(), @"(article-title|person-group|collab)", RegexOptions.IgnoreCase))
                                        {
                                            refOutText = tagRef.ToString();
                                            string innerTextOrg = texRef.Value.ToString();
                                            string refvalresult = "false";

                                            string Repdoiurl = Newvalidatedoiurlxtag(refOutText);
                                            refOutText = "<ref>" + Regex.Replace(Repdoiurl, @"(\r)?\n\s*", "") + "</ref>";
                                            refvalresult = Validatebeforeandafterreference(innerTextOrg, refOutText);

                                            if (refvalresult.ToLower().Contains("true"))
                                            {
                                                string reffinalresult = refoutmissingtextreplacement(refOutText, refvalresult);

                                                xElement = XElement.Parse(reffinalresult, LoadOptions.PreserveWhitespace);
                                                XElement mixedCitationNew = new XElement("mixed-citation");
                                                XAttribute citationType = new XAttribute("citation-type", "");
                                                if (xElement != null)
                                                {
                                                    citationType.Value = xElement.Descendants("citation")?.FirstOrDefault()?.Attributes("citation-type")?.FirstOrDefault()?.Value;
                                                    mixedCitationNew.Add(citationType);
                                                    mixedCitationNew.Add(xElement.Descendants("citation")?.FirstOrDefault()?.Nodes());
                                                    ReplacetagRef.Descendants("bib").FirstOrDefault().ReplaceWith(mixedCitationNew);
                                                    ReplacetagRef.Descendants("UnStructureRef").Remove();
                                                }
                                            }
                                        }
                                    }
                                }
                            }
                        }
                    }
                }

                Debug.Print("Single Reference Processing");

                var SingleAIReflist = root.XPathSelectElements("//ref/UnStructureRef|//ref/UnStructureGroupRef").ToList();
                if (SingleAIReflist.Count() > 0)
                {
                    foreach (var tempval in SingleAIReflist)
                    {
                        var tempref = tempval.Parent.Descendants("bib").FirstOrDefault().ToString();
                        string Finaltemprefs = Regex.Replace(Regex.Replace(Regex.Replace(Regex.Replace(Regex.Replace(Regex.Replace(Regex.Replace(Regex.Replace(Regex.Replace(tempref, @"\r\n", ""), @"\t", ""), @"\<(UnStructureGroupRef|UnStructureRef)(\s*)\/\>", ""), @"\<label\>([^<>]+?)\<\/label\>", ""), @"\<bib([^<>]+?)?\>((?:(\s*)(\u002D|\u2212|\u2010|\u2013)?)?(\s*)(\(|\[)?(\s*)(\d+)(\.)?(\s*)(\)|\])?(\s*))?", ""), @"\<\/bib\>", ""), @"\<(i|b|sup|sub)\>", ""), @"\<\/(i|b|sup|sub)\>", ""), @"(\<ref([^<>]+?)?\>)(\s*)", "$1");
                        string refOutText = string.Empty;
                        bool GroupRefprocess = false;

                        if (WordtoXmlconversion.MainConversion.references.isContainsGroupRef && Regex.IsMatch(Finaltemprefs, @"((\b|\(|\s+)[a-z]{1}\)(\s+)|\bFrom(\s*)NLM(\.|\:)?)"))
                        {
                            string refLabel = string.Empty;
                            foreach (string item in Regex.Split(Finaltemprefs, @"((?:\b|\(|\s+)[a-z]{1}(?:\))(?:\s+)|\bFrom(?:\s*)NLM(?:\.|\:)?)"))
                            {
                                if (string.IsNullOrEmpty(item)) continue;
                                string gruplab = Regex.Replace(item, @"(\(|\)|\[|\]|\s)", "").Trim();
                                if (gruplab.Length >= 1 && gruplab.Length < 3) { refLabel = gruplab; continue; }
                                if (item.Length == 1) { refLabel = item; continue; }
                                string tempRunText = "<reflist><ref id=\"1\">" + item.Trim() + "</ref></reflist>";
                                Console.WriteLine("Group Reference:" + tempRunText);
                                var Grefs = MultiReferenceStructure(tempRunText);
                                string temprefOutText = string.Empty;
                                if (Regex.IsMatch(Grefs, @"(article-title|person-group|collab)", RegexOptions.IgnoreCase))
                                {
                                    Finaltemprefs = Regex.Replace(Regex.Replace(Regex.Replace(Regex.Replace(tempRunText, @"(\r)?(\n)", ""), @"(\&amp\;amp\;)", "&amp;"), @"(\&)", "&amp;"), @"(\&amp\;amp\;)", "&amp;");
                                    var refLisOrg = XElement.Parse(Finaltemprefs, LoadOptions.PreserveWhitespace);
                                    string innerTextOrg = refLisOrg.Value.ToString();
                                    Grefs = Regex.Replace(Regex.Replace(Regex.Replace(Regex.Replace(Grefs, @"(\r)?(\n)", ""), @"(\&amp\;amp\;)", "&amp;"), @"(\&)", "&amp;"), @"(\&amp\;amp\;)", "&amp;");
                                    var temptext = XElement.Parse(Grefs, LoadOptions.PreserveWhitespace);
                                    var tagRef = temptext.Descendants("ref").FirstOrDefault();
                                    Console.WriteLine("Group Reference:" + Grefs);
                                    GroupRefprocess = true;
                                    temprefOutText = tagRef.ToString();
                                    string Repdoiurlx = Newvalidatedoiurlxtag(temprefOutText);
                                    temprefOutText = "<ref>" + Regex.Replace(Repdoiurlx, @"(\r)?\n\s*", "") + "</ref>";
                                    string refvalgroupresult = Validatebeforeandafterreference(innerTextOrg, temprefOutText);
                                    if (refvalgroupresult.ToLower().Contains("true"))
                                    {
                                        string reffinalresult = refoutmissingtextreplacement(temprefOutText, refvalgroupresult);
                                        temprefOutText = reffinalresult.Replace("<ref>", "").Replace("</ref>", "");
                                    }
                                    else
                                    {
                                        temprefOutText = "<citation citation-type=\"journal\">" + item.Trim() + "</citation>";
                                    }
                                }
                                else
                                {
                                    XElement Citel = new XElement("citation", new XAttribute("citation-type", "journal"), item.Trim());
                                    temprefOutText = Citel.ToString();
                                }
                                if (!string.IsNullOrEmpty(refLabel))
                                {
                                    temprefOutText = Regex.Replace(temprefOutText, "(<citation[^>]*>)", "$1<label>" + refLabel + "</label>");
                                }
                                refOutText += temprefOutText;
                            }
                            Debug.Print("Group Reference Processing");

                            XElement refOut = new XElement("ref");
                            XDocument tempDoc = XDocument.Parse("<tempref>" + refOutText + "</tempref>");
                            foreach (XElement item in tempDoc.Descendants("citation"))
                            {
                                refOut.Add(item);
                            }
                            if (refOut != null)
                            {
                                tempval.Parent.Descendants("bib").FirstOrDefault().ReplaceWith(refOut.Nodes());
                                if (tempval.Parent.Descendants("UnStructureGroupRef").Any())
                                {
                                    tempval.Parent.Descendants("UnStructureGroupRef").Remove();
                                }
                            }
                            SingleAIlogText += tempref + Environment.NewLine + refOutText + Environment.NewLine;
                        }
                        else
                        {
                            XElement xElement = null;

                            string tempRunText = "<reflist><ref id=\"1\">" + Finaltemprefs + "</ref></reflist>";

                            var Gxrefs = MultiReferenceStructure(tempRunText);

                            SingleAIlogText += Finaltemprefs + Environment.NewLine + Gxrefs + Environment.NewLine;

                            if (Regex.IsMatch(Gxrefs, @"(article-title|person-group|collab)", RegexOptions.IgnoreCase))
                            {

                                Finaltemprefs = Regex.Replace(Regex.Replace(Regex.Replace(Regex.Replace(tempRunText, @"(\r)?(\n)", ""), @"(\&amp\;amp\;)", "&amp;"), @"(\&)", "&amp;"), @"(\&amp\;amp\;)", "&amp;");
                                var refLisOrg = XElement.Parse(Finaltemprefs, LoadOptions.PreserveWhitespace);
                                string innerTextOrg = refLisOrg.Value.ToString();
                                Gxrefs = Regex.Replace(Regex.Replace(Regex.Replace(Regex.Replace(Gxrefs, @"(\r)?(\n)", ""), @"(\&amp\;amp\;)", "&amp;"), @"(\&)", "&amp;"), @"(\&amp\;amp\;)", "&amp;");
                                var temptext = XElement.Parse(Gxrefs, LoadOptions.PreserveWhitespace);
                                var tagRef = temptext.Descendants("ref").FirstOrDefault();

                                if (tagRef != null && Regex.IsMatch(tagRef.ToString(), @"(article-title|person-group|collab)", RegexOptions.IgnoreCase))
                                {
                                    refOutText = tagRef.ToString();
                                    string refvalresult = "false";

                                    string Repdoiurl = Newvalidatedoiurlxtag(refOutText);
                                    refOutText = "<ref>" + Regex.Replace(Repdoiurl, @"(\r)?\n\s*", "") + "</ref>";
                                    refvalresult = Validatebeforeandafterreference(innerTextOrg, refOutText);

                                    if (refvalresult.ToLower().Contains("true"))
                                    {
                                        string reffinalresult = refoutmissingtextreplacement(refOutText, refvalresult);

                                        xElement = XElement.Parse(reffinalresult, LoadOptions.PreserveWhitespace);
                                        XElement mixedCitationNew = new XElement("mixed-citation");
                                        XAttribute citationType = new XAttribute("citation-type", "");
                                        if (xElement != null)
                                        {
                                            citationType.Value = xElement.Descendants("citation")?.FirstOrDefault()?.Attributes("citation-type")?.FirstOrDefault()?.Value;
                                            mixedCitationNew.Add(citationType);
                                            mixedCitationNew.Add(xElement.Descendants("citation")?.FirstOrDefault()?.Nodes());
                                            tempval.Parent.Descendants("bib").FirstOrDefault().ReplaceWith(mixedCitationNew);
                                            if (tempval.Parent.Descendants("UnStructureRef").Any())
                                            {
                                                tempval.Parent.Descendants("UnStructureRef").Remove();
                                            }
                                        }
                                    }
                                    else
                                    {
                                        if (tempval.Parent.Descendants("UnStructureRef").Any())
                                        {
                                            tempval.Parent.Descendants("UnStructureRef").Remove();
                                        }
                                    }
                                }
                            }
                            else
                            {
                                if (tempval.Parent.Descendants("UnStructureRef").Any())
                                {
                                    tempval.Parent.Descendants("UnStructureRef").Remove();
                                }
                            }

                        }
                    }
                }

                Debug.Print("Reference Log Collection Processing");

                if (!string.IsNullOrEmpty(AIlogText))
                {
                    File.WriteAllText(Program._fileName.Replace("_out.xml", "_MultiRefStructureLog.txt"), AIlogText);
                }
                if (!string.IsNullOrEmpty(SingleAIlogText))
                {
                    File.WriteAllText(Program._fileName.Replace("_out.xml", "_SingleRefStructureLog.txt"), SingleAIlogText);
                }

                foreach (XElement forchan in VFirstRefCount)
                {
                    string attid = "";
                    string orgval = "";
                    string articleval = "";
                    XElement Elearticle = null;
                    if (Regex.IsMatch(forchan.ToString(), @"(\<(i|b|sup|sub)\>)"))
                    {
                        if (forchan.Attribute("id") != null)
                        {
                            attid = forchan.Attribute("id").Value;
                        }
                        orgval = Regex.Replace(Regex.Replace(Regex.Replace(Regex.Replace(Regex.Replace(Regex.Replace(Regex.Replace(Regex.Replace(Regex.Replace(forchan.ToString(), @"\r\n", ""), @"\t", ""), @"\<(UnStructureGroupRef|UnStructureRef)(\s*)\/\>", ""), @"\<label\>([^<>]+?)\<\/label\>", ""), @"\<bib([^<>]+?)?\>((?:(\s*)(\u002D|\u2212|\u2010|\u2013)?)?(\s*)(\(|\[)?(\s*)(\d+)(\.)?(\s*)(\)|\])?(\s*))?", ""), @"\<\/bib\>", ""), @"\<b\>", ""), @"\<\/b\>", ""), @"(\<ref([^<>]+?)?\>)(\s*)", "$1");
                        XElement temporg = XElement.Parse(orgval);
                        var modRef = root.XPathSelectElements("//ref").Where(x => x.Attributes("id").Any() && x.Attribute("id") != null && x.Attribute("id").Value == attid).FirstOrDefault();
                        if (modRef != null && modRef.Descendants("article-title").Any())
                        {
                            Elearticle = modRef.Descendants("article-title").FirstOrDefault();
                            articleval = Elearticle.Value;
                            string retbibval = biborgcomparearticle(temporg, articleval);
                            if (retbibval != null && !string.IsNullOrEmpty(retbibval))
                            {
                                string valref = "<temp>" + retbibval + "</temp>";
                                XElement Runex = XElement.Parse(valref);
                                Elearticle.Value = string.Empty;
                                Elearticle.Add(Runex.Nodes());
                            }
                        }
                    }
                }

                if (root.XPathSelectElements("//prefix").Count() > 0)
                {
                    foreach (var fpagecoll in root.XPathSelectElements("//author/prefix").Where(x => x.Value != null && x.Value.Any() && !string.IsNullOrEmpty(x.Value)).ToList())
                    {
                        XNode nextNode = fpagecoll.NextNode;
                        string tempspace = "";
                        if (nextNode != null)
                        {
                            if (nextNode.NodeType == XmlNodeType.Text)
                            {
                                tempspace = nextNode.ToString();
                                nextNode.Remove();
                            }
                            if (nextNode.NodeType == XmlNodeType.Element)
                            {
                                XElement nextSibling = nextNode as XElement;
                                if (nextSibling.Name == "x")
                                {
                                    tempspace = nextNode.ToString();
                                    nextNode.Remove();
                                }
                            }
                        }
                        if (!string.IsNullOrEmpty(tempspace))
                        {
                            fpagecoll.Parent.Descendants("surname").FirstOrDefault().AddFirst(fpagecoll.Value + tempspace);
                        }
                        else
                        {
                            fpagecoll.Parent.Descendants("surname").FirstOrDefault().AddFirst(fpagecoll.Value + new XText(" "));
                        }
                        fpagecoll.Remove();
                    }
                }

                foreach (var fpagecoll in root.XPathSelectElements("//elocator").Where(x => x.Value != null && x.Value.Any() && !string.IsNullOrEmpty(x.Value)).ToList())
                {
                    if (fpagecoll != null)
                    {
                        fpagecoll.Name = "elocation-id";
                    }
                }

                foreach (var nameetal in root.XPathSelectElements("//name").Where(x => x.Value != null && x.Value.Any() && !string.IsNullOrEmpty(x.Value) && Regex.IsMatch(x.Value, @"^(\s*)et(\s*)al(\.)?(\s*)$")).ToList())
                {
                    if (nameetal != null)
                    {
                        nameetal.Value = string.Empty;
                        nameetal.Name = "etal";
                    }
                }

                foreach (var fpagecoll in root.XPathSelectElements("//fpage").Where(x => x.Value != null && x.Value.Any() && !string.IsNullOrEmpty(x.Value) && Regex.IsMatch(x.Value, "^(e|0)") && !Regex.IsMatch(x.Value, "(−|-|–|\u2013|\u2212|\u002D)") && x.Parent.XPathSelectElements("lpage").Count() == 0).ToList())
                {
                    fpagecoll.Name = "elocation-id";
                }

                foreach (var fpagecoll in root.XPathSelectElements("//elocation-id").Where(x => x.Value != null && x.Value.Any() && !string.IsNullOrEmpty(x.Value) && !Regex.IsMatch(x.Value, "^(e|0)") && x.Parent.XPathSelectElements("lpage").Count() > 0).ToList())
                {
                    fpagecoll.Name = "fpage";
                }

                foreach (var fpagecoll in root.XPathSelectElements("//fpage").Where(x => x.Value != null && x.Value.Any() && !string.IsNullOrEmpty(x.Value) && !Regex.IsMatch(x.Value, "^(e|0)") && x.Parent.XPathSelectElements("lpage").Count() == 0 && x.Parent.XPathSelectElements("pub-id").Any() && x.Parent.XPathSelectElements("pub-id") != null && Regex.IsMatch(x.Parent.XPathSelectElements("pub-id").FirstOrDefault().Value, x.Value.Trim() + "$")).ToList())
                {
                    fpagecoll.Name = "elocation-id";
                }

                foreach (var fpagecoll in root.XPathSelectElements("//elocation-id").Where(x => x.Value != null && x.Value.Any() && !string.IsNullOrEmpty(x.Value) && !Regex.IsMatch(x.Value, "^(e|0)") && x.Parent.XPathSelectElements("lpage").Count() == 0 && x.Parent.XPathSelectElements("pub-id").Any() && x.Parent.XPathSelectElements("pub-id") != null && !Regex.IsMatch(x.Parent.XPathSelectElements("pub-id").FirstOrDefault().Value, x.Value.Trim() + "$")).ToList())
                {
                    fpagecoll.Name = "fpage";
                }

                foreach (var fpagecoll in root.XPathSelectElements("//elocation-id").Where(x => x.Value != null && x.Value.Any() && !string.IsNullOrEmpty(x.Value) && !Regex.IsMatch(x.Value, "^(e|0)") && x.Parent.XPathSelectElements("lpage").Count() == 0 && x.Parent.XPathSelectElements("pub-id").Count() == 0).ToList())
                {
                    fpagecoll.Name = "fpage";
                }

                foreach (var fpagecoll in root.XPathSelectElements("//elocation-id").Where(x => x.Value != null && x.Value.Any() && !string.IsNullOrEmpty(x.Value) && Regex.Matches(x.Value, "(e)").Count() > 1 && x.Parent.XPathSelectElements("lpage").Count() == 0 && x.Parent.XPathSelectElements("pub-id").Count() == 0).ToList())
                {
                    fpagecoll.Name = "fpage";
                }

                foreach (var fpagecoll in root.XPathSelectElements("//fpage").Where(x => x.Value != null && x.Value.Any() && !string.IsNullOrEmpty(x.Value) && Regex.Matches(x.Value, "(−|-|–|\u2013|\u2212|\u002D)").Count() > 0 && x.Parent.XPathSelectElements("lpage").Count() == 0 && x.Parent.XPathSelectElements("pub-id").Count() == 0).ToList())
                {
                    string fval = string.Empty;
                    string lval = string.Empty;
                    fval = Regex.Replace(fpagecoll.Value, @"(−|-|–|\u2013|\u2212|\u002D)((e)?\d+)", "");
                    lval = Regex.Replace(fpagecoll.Value, @"((e)?\d+)(−|-|–|\u2013|\u2212|\u002D)((e)?\d+)", "$4");
                    fpagecoll.Value = fval;
                    XElement templpage = new XElement("lpage");
                    templpage.Value = lval;
                    fpagecoll.AddAfterSelf(templpage);
                }

            }
            catch (Exception ex)
            {
                Console.WriteLine("Newgetprocessed tail: " + ex.Message);
                Console.WriteLine(ex.StackTrace);
            }
            var VEndRefCount = root.XPathSelectElements("//ref[@id]").ToList();
            if (VEndRefCount.Count() > 0 && VFirstRefCount.Count() > 0 && VEndRefCount.Count() != VFirstRefCount.Count())
            {
                XElement spanTag = CommentTag2SpanTag("Reference Count Not Matched.");
                VEndRefCount.FirstOrDefault().AddAfterSelf(new XComment(this.GetOuterXML(spanTag)));
            }
        }
        
        public void GroupRefenProcessedTail(ref XDocument root)
        {
            var VFirstRefCount = root.XPathSelectElements("//GroupRef[@id]").Select(e => new XElement(e)).ToList();
            try
            {
                string AIlogText = string.Empty;
                string SingleAIlogText = string.Empty;

                var AIReflist = root.XPathSelectElements("//GroupRef").ToList();
                if (AIReflist.Count() > 0)
                {
                    Dictionary<XElement, int> dictRef = new Dictionary<XElement, int>();
                    int I = 0; int K = 1;
                    foreach (var refEl in AIReflist)
                    {
                        dictRef.Add(refEl, K);
                        I = I + 1;
                        if (I == 8)
                        {
                            K = K + 1;
                            I = 0;
                        }
                    }
                    Dictionary<int, List<XElement>> DicRefElement = dictRef.GroupBy(x => x.Value).ToDictionary(t => t.Key, t => t.Select(r => r.Key).ToList());
                    foreach (KeyValuePair<int, List<XElement>> dicdata in DicRefElement)
                    {
                        var temprefs = "";
                        var Finaltemprefs = "";
                        foreach (var tempval in dicdata.Value)
                        {
                            temprefs += Regex.Replace(Regex.Replace(Regex.Replace(Regex.Replace(Regex.Replace(Regex.Replace(Regex.Replace(tempval.ToString(), @"\r\n", ""), @"\t",""), @"\<label\>([^<>]+?)\<\/label\>", ""), @"\<(\/)?R([^<>]+?)?\>",""), @"\<(\/)?(i|b|sup|sub)\>", ""), @"(\<GroupRef([^<>]+?)?\>)(\s*)", "<ref$2>"), @"(\<\/GroupRef\>)", "</ref>");
                        }
                        Finaltemprefs = "<reflist>" + temprefs + "</reflist>";
                        var refs = MultiReferenceStructure(Finaltemprefs);

                        AIlogText += Finaltemprefs + Environment.NewLine + refs + Environment.NewLine;

                        MatchCollection RefAttMiss = Regex.Matches(refs, @"(\<ref\s*)(id\s*=\s*)([A-z]+\d+)(\>)");

                        if (RefAttMiss.Count>0)
                        { 
                            refs = Regex.Replace(refs, @"(\<ref\s*)(id\s*=\s*)([A-Z]+\d+)(\>)", "$1$2\"$3\"$4");
                        }

                        if (!string.IsNullOrEmpty(refs) && !Regex.IsMatch(refs, "(article-title|person-group|year)",RegexOptions.IgnoreCase))
                        {
                            refs = MultiReferenceStructure("<reflist>" + temprefs + "</reflist>");
                        }

                        Debug.Print("Return Multiple Reference");

                        if(Regex.IsMatch(refs, @"(article-title|person-group|collab)", RegexOptions.IgnoreCase))
                        {
                            Finaltemprefs = Regex.Replace(Regex.Replace(Regex.Replace(Regex.Replace(Finaltemprefs, @"(\r)?(\n)", ""), @"(\&amp\;amp\;)", "&amp;"), @"(\&)", "&amp;"), @"(\&amp\;amp\;)", "&amp;");
                            var refLisOrg = XElement.Parse(Finaltemprefs, LoadOptions.PreserveWhitespace);
                            refs = Regex.Replace(Regex.Replace(Regex.Replace(Regex.Replace(refs, @"(\r)?(\n)", ""), @"(\&amp\;amp\;)", "&amp;"), @"(\&)", "&amp;"), @"(\&amp\;amp\;)", "&amp;");
                            var refListConvt = XElement.Parse(refs, LoadOptions.PreserveWhitespace);
                            if (refLisOrg.Descendants("ref").Count() == refListConvt.Descendants("ref").Count())
                            {
                                foreach (var texRef in refLisOrg.Descendants("ref"))
                                {
                                    XElement xElement = null;
                                    string refOutText = string.Empty;
                                    if (texRef.Attributes("id").Any() && texRef.Attributes("id") != null)
                                    {
                                        string attid = texRef.Attribute("id").Value;
                                        XElement tagRef = refListConvt.Descendants("ref").Where(x => x.Attributes("id").Any() && x.Attribute("id") != null && x.Attribute("id").Value == attid).FirstOrDefault();
                                        XElement ReplacetagRef = root.XPathSelectElements("//GroupRef").Where(x => x.Attributes("id").Any() && x.Attribute("id") != null && x.Attribute("id").Value == attid).FirstOrDefault();
                                        if (tagRef != null && Regex.IsMatch(tagRef.ToString(), @"(article-title|person-group|collab)", RegexOptions.IgnoreCase))
                                        {
                                            refOutText = tagRef.ToString();
                                            string innerTextOrg = texRef.Value.ToString();
                                            string refvalresult = "false";

                                            string Repdoiurl = Newvalidatedoiurlxtag(refOutText);
                                            refOutText = "<ref>" + Regex.Replace(Repdoiurl, @"(\r)?\n\s*", "") + "</ref>";
                                            refvalresult = Validatebeforeandafterreference(innerTextOrg, refOutText);

                                            if (refvalresult.ToLower().Contains("true"))
                                            {
                                                string reffinalresult = refoutmissingtextreplacement(refOutText, refvalresult);

                                                xElement = XElement.Parse(reffinalresult, LoadOptions.PreserveWhitespace);
                                                XElement mixedCitationNew = new XElement("mixed-citation");
                                                XAttribute citationType = new XAttribute("citation-type", "");
                                                XAttribute GroupCitid = new XAttribute("id", "");
                                                if (xElement != null)
                                                {
                                                    citationType.Value = xElement.Descendants("citation")?.FirstOrDefault()?.Attributes("citation-type")?.FirstOrDefault()?.Value;
                                                    mixedCitationNew.Add(citationType);
                                                    if(ReplacetagRef.Descendants("label").Any())
                                                    { 
                                                        mixedCitationNew.Add(ReplacetagRef.Descendants("label"));
                                                        GroupCitid.Value = ReplacetagRef.Attributes("id")?.FirstOrDefault()?.Value;
                                                        mixedCitationNew.Add(GroupCitid);
                                                    }
                                                    mixedCitationNew.Add(xElement.Descendants("citation")?.FirstOrDefault()?.Nodes());
                                                    ReplacetagRef.AddAfterSelf(mixedCitationNew);
                                                    ReplacetagRef.Remove();
                                                }
                                            }
                                        }
                                    }
                                }
                            }
                        }
                    }
                }

                Debug.Print("Single Reference Processing");

                var SingleAIReflist = root.XPathSelectElements("//GroupRef").ToList();
                if (SingleAIReflist.Count() > 0)
                {
                    foreach (var tempval in SingleAIReflist)
                    {
                        var tempref = tempval.ToString();
                        string Finaltemprefs = Regex.Replace(Regex.Replace(Regex.Replace(Regex.Replace(Regex.Replace(Regex.Replace(Regex.Replace(tempref, @"\r\n", ""), @"\t", ""), @"\<label\>([^<>]+?)\<\/label\>", ""), @"\<(\/)?R([^<>]+?)?\>", ""), @"\<(\/)?(i|b|sup|sub)\>", ""), @"(\<GroupRef([^<>]+?)?\>)(\s*)", "<ref$2>"), @"(\<\/GroupRef\>)", "</ref>");
                        string refOutText = string.Empty;
                        XElement xElement = null;

                        string tempRunText = "<reflist>" + Finaltemprefs + "</reflist>";

                        var Gxrefs = MultiReferenceStructure(tempRunText);

                        SingleAIlogText += Finaltemprefs + Environment.NewLine + Gxrefs + Environment.NewLine;

                        if (Regex.IsMatch(Gxrefs, @"(article-title|person-group|collab)", RegexOptions.IgnoreCase))
                        {

                            Finaltemprefs = Regex.Replace(Regex.Replace(Regex.Replace(Regex.Replace(tempRunText, @"(\r)?(\n)", ""), @"(\&amp\;amp\;)", "&amp;"), @"(\&)", "&amp;"), @"(\&amp\;amp\;)", "&amp;");
                            var refLisOrg = XElement.Parse(Finaltemprefs, LoadOptions.PreserveWhitespace);
                            string innerTextOrg = refLisOrg.Value.ToString();
                            Gxrefs = Regex.Replace(Regex.Replace(Regex.Replace(Regex.Replace(Gxrefs, @"(\r)?(\n)", ""), @"(\&amp\;amp\;)", "&amp;"), @"(\&)", "&amp;"), @"(\&amp\;amp\;)", "&amp;");
                            var temptext = XElement.Parse(Gxrefs, LoadOptions.PreserveWhitespace);
                            var tagRef = temptext.Descendants("ref").FirstOrDefault();

                            if (tagRef != null && Regex.IsMatch(tagRef.ToString(), @"(article-title|person-group|collab)", RegexOptions.IgnoreCase))
                            {
                                refOutText = tagRef.ToString();
                                string refvalresult = "false";

                                string Repdoiurl = Newvalidatedoiurlxtag(refOutText);
                                refOutText = "<ref>" + Regex.Replace(Repdoiurl, @"(\r)?\n\s*", "") + "</ref>";
                                refvalresult = Validatebeforeandafterreference(innerTextOrg, refOutText);

                                if (refvalresult.ToLower().Contains("true"))
                                {
                                    string reffinalresult = refoutmissingtextreplacement(refOutText, refvalresult);

                                    xElement = XElement.Parse(reffinalresult, LoadOptions.PreserveWhitespace);
                                    XElement mixedCitationNew = new XElement("mixed-citation");
                                    XAttribute citationType = new XAttribute("citation-type", "");
                                    XAttribute GroupCitid = new XAttribute("id", "");
                                    if (xElement != null)
                                    {
                                        citationType.Value = xElement.Descendants("citation")?.FirstOrDefault()?.Attributes("citation-type")?.FirstOrDefault()?.Value;
                                        mixedCitationNew.Add(citationType);
                                        if (tempval.Descendants("label").Any())
                                        {
                                            mixedCitationNew.Add(tempval.Descendants("label"));
                                            GroupCitid.Value = tempval.Attributes("id")?.FirstOrDefault()?.Value;
                                            mixedCitationNew.Add(GroupCitid);
                                        }
                                        mixedCitationNew.Add(xElement.Descendants("citation")?.FirstOrDefault()?.Nodes());
                                        tempval.AddAfterSelf(mixedCitationNew);
                                        tempval.Remove();
                                    }
                                }
                                else
                                {
                                    tempval.Descendants("R").FirstOrDefault().AddAfterSelf(tempval.Descendants("R").FirstOrDefault().Nodes());
                                    tempval.Descendants("R").Remove();
                                    XElement mixedCitationNew = new XElement("mixed-citation");
                                    XAttribute citationType = new XAttribute("citation-type", "journal");
                                    XAttribute GroupCitid = new XAttribute("id", "");
                                    mixedCitationNew.Add(citationType);
                                    GroupCitid.Value = tempval.Attributes("id")?.FirstOrDefault()?.Value;
                                    mixedCitationNew.Add(GroupCitid);
                                    mixedCitationNew.Add(tempval.Nodes());
                                    tempval.AddAfterSelf(mixedCitationNew);
                                    tempval.Remove();
                                }
                            }
                        }
                    }
                }

                if (!string.IsNullOrEmpty(AIlogText))
                {
                    File.WriteAllText(Program._fileName.Replace("_out.xml", "_MultiGroupRefStructureLog.txt"), AIlogText);
                }
                if (!string.IsNullOrEmpty(SingleAIlogText))
                {
                    File.WriteAllText(Program._fileName.Replace("_out.xml", "_SingleGroupRefStructureLog.txt"), SingleAIlogText);
                }

                foreach (XElement forchan in VFirstRefCount)
                {
                    string attid = "";
                    string orgval = "";
                    string articleval = "";
                    XElement Elearticle = null;
                    if (Regex.IsMatch(forchan.ToString(), @"(\<(i|b|sup|sub)\>)"))
                    {
                        if (forchan.Attribute("id") != null)
                        {
                            attid = forchan.Attribute("id").Value;
                        }
                        orgval = Regex.Replace(Regex.Replace(Regex.Replace(Regex.Replace(Regex.Replace(Regex.Replace(Regex.Replace(Regex.Replace(forchan.ToString(), @"\r\n", ""), @"\t", ""), @"\<(UnStructureGroupRef|UnStructureRef)(\s*)\/\>", ""), @"\<label\>([^<>]+?)\<\/label\>", ""), @"\<(\/)?R([^<>]+?)?\>", ""), @"\<b\>", ""), @"\<\/b\>", ""), @"(\<GroupRef([^<>]+?)?\>)(\s*)", "$1");
                        XElement temporg = XElement.Parse(orgval);
                        var modRef = root.XPathSelectElements("//mixed-citation").Where(x => x.Attributes("id").Any() && x.Attribute("id") != null && x.Attribute("id").Value == attid).FirstOrDefault();
                        if (modRef != null && modRef.Descendants("article-title").Any())
                        {
                            Elearticle = modRef.Descendants("article-title").FirstOrDefault();
                            articleval = Elearticle.Value;
                            string retbibval = biborgcomparearticle(temporg, articleval);
                            if (retbibval != null && !string.IsNullOrEmpty(retbibval))
                            {
                                string valref = "<temp>" + retbibval + "</temp>";
                                XElement Runex = XElement.Parse(valref);
                                Elearticle.Value = string.Empty;
                                Elearticle.Add(Runex.Nodes());
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("New Group Refernce processed tail: " + ex.Message);
                Console.WriteLine(ex.StackTrace);
            }
            var VEndRefCount = root.XPathSelectElements("//mixed-citation").ToList();
            if (VEndRefCount.Count() > 0 && VFirstRefCount.Count() > 0 && VEndRefCount.Count() != VFirstRefCount.Count())
            {
                XElement spanTag = CommentTag2SpanTag("Group Reference Count Not Matched.");
                VEndRefCount.FirstOrDefault().AddAfterSelf(new XComment(this.GetOuterXML(spanTag)));
            }
        }

        public string biborgcomparearticle(XElement org, string find)
        {
            string Original = Regex.Replace(org.ToString(), @"\<(\/)?(bib|ref|GroupRef)([^<>]+?)?\>", "");
            int findlen = find.Length;
            XElement Reforg = org;
            string temptxt = "";
            string Finalout = "";
            string listele = "";
            bool ValFind = false;
            try
            {
                Reforg.Nodes().ToList().ForEach(txt =>
                {
                    if (txt != null && !ValFind)
                    {
                        if (txt.NodeType == XmlNodeType.Element)
                        {
                            int intemp = ((XElement)txt).Name.LocalName.Length + 2 + ((XElement)txt).Name.LocalName.Length + 3;
                            temptxt += ((XElement)txt).Value;
                            listele += "|" + intemp;
                            XElement Psibling = txt as XElement;
                            Psibling.Descendants().ToList().ForEach(stxt =>
                            {
                                if (stxt != null)
                                {
                                    if (stxt.NodeType == XmlNodeType.Element)
                                    {
                                        int inttemp = ((XElement)stxt).Name.LocalName.Length + 2 + ((XElement)stxt).Name.LocalName.Length + 3;
                                        listele += "|" + inttemp;
                                    }
                                }
                            });
                        }
                        else if (txt.NodeType == XmlNodeType.Text)
                        {
                            temptxt += ((XText)txt).Value;
                        }
                    }
                    if (temptxt.Contains(find) && !ValFind)
                    {
                        listele = listele.Trim('|');
                        string[] listelemsp = listele.Split('|');
                        int startingPosition = temptxt.IndexOf(find);
                        int endingPosition = startingPosition + findlen;
                        string Finalval = org.Value.Substring(startingPosition, findlen);
                        if (Finalval == find)
                        {
                            if (Regex.Replace(Original.Substring(startingPosition, findlen), @"\<([^<>]+?)\>", "").Trim() == find)
                            {
                                Finalout = Original.Substring(startingPosition, findlen);
                            }
                            int focal = 0;
                            foreach (string septem in listelemsp)
                            {
                                if (ValFind) continue;
                                int tempval = 0;
                                int.TryParse(septem, out tempval);
                                focal = focal + tempval;
                                int seccal = 0;
                                foreach (string inseptem in listelemsp.Reverse())
                                {
                                    if (ValFind) continue;
                                    int tempsval = 0;
                                    int.TryParse(inseptem, out tempsval);
                                    seccal = seccal + tempsval;
                                    if (Regex.Replace(Original.Substring(startingPosition, findlen + seccal), @"\<([^<>]+?)\>", "") == find)
                                    {
                                        Finalout = Original.Substring(startingPosition, findlen + seccal);
                                        ValFind = true;
                                    }
                                    else if (Regex.Replace(Original.Substring(startingPosition + focal, findlen + seccal), @"\<([^<>]+?)\>", "") == find)
                                    {
                                        Finalout = Original.Substring(startingPosition + focal, findlen + seccal);
                                        ValFind = true;
                                    }
                                }
                            }
                        }
                    }
                });
            }
            catch (Exception ex)
            {
                Console.WriteLine("biborgcomparearticle: " + ex.Message);
            }
            return Finalout;
        }

        public string ReferenceStructure(string bodyContent)
        {
            try
            {
                string pathstruc = null;
                bodyContent = bodyContent.Replace("&amp;", "&#x26;");
                if (this._pathInfo.WORKFLOW != "tnf")
                {
                    //pathstruc = "http://localhost:8787/aceapi/Refstructuat";
                    pathstruc = "https://acp-uat.straive.com/aceapi/refstruct";
                    //pathstruc = "https://asml.straive.com/aceapi/refstruct";

                }
                else
                {
                    pathstruc = "https://acp-uat.straive.com/aceapi/Refstructuat";

                }
                var client = new RestClient(pathstruc);
                client.Timeout = -1;
                var request = new RestRequest(Method.POST);
                request.AddHeader("App-Name", "test");
                request.AddHeader("refid", "r001");
                request.AddParameter("text", bodyContent, ParameterType.RequestBody);
                IRestResponse response = client.Execute(request);
                return response.Content;
                //return "<ref id=\"ref001\"><citation citation-type=\"journal\"><name><surname>Domingo</surname><x>, </x><given-names>L. R.</given-names></name><x>; </x><name><surname>Chamorro</surname><x>, </x><given-names>E.</given-names></name><x>; </x><name><surname>Pérez</surname><x>, </x><given-names>P.</given-names></name><article-title>Understanding the Reactivity of Captodative Ethylenes in Polar Cycloaddition Reactions. A Theoretical Study</article-title><x>. </x><source><journalTitle>J. Org. Chem.</journalTitle></source><x>, </x><year>2008</year><x>, </x><volume>73</volume><x>, </x><fpage>4615</fpage><x>–</x><lpage>4624</lpage><x>.  </x></citation></ref>";
                //return "<ref id=\"ref001\"><citation citation-type=\"journal\"><name><surname>Domingo</surname><x>, </x><given-names>L. R.</given-names></name><x>; </x><name><surname>Pérez</surname><x>, </x><given-names>P.</given-names></name><article-title>The nucleophilicity N index in organic chemistry</article-title><x>. </x><source><journalTitle>Org. Biomol. Chem.</journalTitle></source><year>2011</year><x>, </x><volume>9</volume><x>, </x><fpage>7168</fpage><x>–</x><lpage>7175</lpage><x>.  </x></citation></ref>";
            }
            catch
            {
                return "";
            }
        }

        public string MultiReferenceStructure(string bodyContent)
        {
            try
            {
                string pathstruc = null;
                //bodyContent = bodyContent.Replace("&amp;", "&#x26;");
                pathstruc = "https://acp-uat.straive.com/aceapi/refstructurebatch";
                var client = new RestClient(pathstruc);
                client.Timeout = -1;
                var request = new RestRequest(Method.POST);
                request.AddHeader("App-Name", "test");
                request.AddHeader("refid", "r001");
                request.AddHeader("client-name", "SN Journals");
                request.AddHeader("location", "IN");
                request.AddHeader("Content-Type", "application/xml"); 
                request.AddParameter("application/xml", bodyContent, ParameterType.RequestBody);
                IRestResponse response = client.Execute(request);
                return response.Content;
            }
            catch
            {
                return "";
            }
        }

        public void RegexReplaceInXElement(ref XDocument xDoc, XElement xEle, string sPattern, XElement eleName)
        {
            XNode xText = null;
            xText = xEle.Descendants().Nodes().OfType<XText>().Where(x => Regex.IsMatch(x.Value, sPattern, RegexOptions.IgnoreCase)).FirstOrDefault();
            if (xText != null && xText.ToString().Length == Regex.Match(xText.ToString(), sPattern, RegexOptions.IgnoreCase).Value.Length)
            {
                eleName.Add(xText);
                xText.ReplaceWith(eleName);
            }
            else if (xText != null && xText.ToString().Length != Regex.Match(xText.ToString(), sPattern, RegexOptions.IgnoreCase).Value.Length)
            {
                string sLabel = Regex.Match(xEle.Value, sPattern, RegexOptions.IgnoreCase).Value.TrimEnd();
                if (Regex.IsMatch(sLabel, @"([A-z]+|(\(|\[))$"))
                {
                    sLabel = Regex.Replace(sLabel, @"([A-z]+|(\(|\[))$", "").TrimEnd();
                }
                xText = xEle.Descendants().Nodes().Where(x => x.NodeType == XmlNodeType.Text && x.ToString().StartsWith(sLabel)).FirstOrDefault();
                if (xText != null)
                {
                    ((XText)xText).Value = ((XText)xText).Value.Remove(0, sLabel.Length);
                    if (Regex.IsMatch(sLabel, @"(\d+)?(\s*\u002D\s*)(\d+)?"))
                    {
                        sLabel = Regex.Replace(sLabel, @"(\d+)?(\s*\u002D\s*)(\d+)?", " $1$3");
                    }
                    eleName.Add(sLabel.Trim());
                    xEle.AddFirst(eleName);
                }
            }
            else if (xText == null)
            {
                string sLabel = Regex.Match(xEle.Value, sPattern, RegexOptions.IgnoreCase).Value.TrimEnd();
                if (Regex.IsMatch(sLabel, @"([A-z]+|(\(|\[))$"))
                {
                    sLabel = Regex.Replace(sLabel, @"([A-z]+|(\(|\[))$", "").TrimEnd();
                }
                xText = xEle.Nodes().Where(x => x.NodeType == XmlNodeType.Text && x.ToString().StartsWith(sLabel)).FirstOrDefault();
                if (xText != null)
                {
                    ((XText)xText).Value = ((XText)xText).Value.Remove(0, sLabel.Length);

                    if (Regex.IsMatch(sLabel, @"(\d+)?(\s*\u002D\s*)(\d+)?"))
                    {
                        sLabel = Regex.Replace(sLabel, @"(\d+)?(\s*\u002D\s*)(\d+)?", " $1$3");
                    }
                    eleName.Add(sLabel.Trim());
                    xEle.AddFirst(eleName);
                }
            }
        }
        public int CleanElementIfOnlyChild(string path, Regex skip = null) //For the specified path,it selects one element.if it element consists parentsnodes count=1,the element will be replacedWith next elementNode.
        {
            int count = 0;
            foreach (XElement element in this._doc.XPathSelectElements(path, this._nsm).Reverse())
            {
                if (element.Parent.Nodes().Count() == 1)
                {
                    if (skip != null)
                    {
                        if (skip.IsMatch(element.Value)) continue;
                    }

                    element.ReplaceWith(element.Nodes());
                    ++count;
                }
            }
            return count;
        }

        public int XCleanElementIfOnlyChild(ref XDocument xDoc, string path, Regex skip = null) //For the specified path,it selects one element.if it element consists parentsnodes count=1,the element will be replacedWith next elementNode.
        {
            int count = 0;
            foreach (XElement element in xDoc.XPathSelectElements(path, this._nsm).Reverse())
            {
                if (element.Parent.Nodes().Count() == 1)
                {
                    if (skip != null)
                    {
                        if (skip.IsMatch(element.Value)) continue;
                    }

                    element.ReplaceWith(element.Nodes());
                    ++count;
                }
            }
            return count;
        }

        public void GetSectionHeadLabelProcessed(ref XDocument root)
        {
            try
            {
                //string sPatn = @"^((\d+|[VIX]+)(\.(\d+|[VIX])+)*[\.:]?)\s+";
                string sPatn = @"^(\()?((\d+|[VIX]+)(\.(\d+|[VIX])+)*[\.:]?)(\))?\s+";
                foreach (XElement xEle in root.XPathSelectElements(GlobalV.sectionXpath).Where(x => Regex.IsMatch(x.Value, sPatn, RegexOptions.IgnoreCase)).ToList())
                {
                    string sLabel = Regex.Match(xEle.Value, sPatn, RegexOptions.IgnoreCase).Value;
                    XNode xText = xEle.Nodes().Where(x => x.NodeType == XmlNodeType.Text && x.ToString().StartsWith(sLabel)).FirstOrDefault();
                    if (xText != null)
                    {
                        ((XText)xText).Value = ((XText)xText).Value.Remove(0, sLabel.Length);
                        if (xEle.Parent.Name.LocalName.Contains("sec"))
                        {
                            xEle.Parent.AddFirst(new XElement("label", sLabel.Trim()));
                        }
                        else if (xEle.Parent.Parent.Name.LocalName.Contains("sec"))
                        {
                            xEle.Parent.Parent.AddFirst(new XElement("label", sLabel.Trim()));
                        }
                        else if (xEle.Parent.Parent.Parent.Name.LocalName.Contains("sec"))
                        {
                            xEle.Parent.Parent.Parent.AddFirst(new XElement("label", sLabel.Trim()));
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error Section Head: " + ex.Message);
            }
        }

        public void MergeSectionBoldTags(ref XDocument root)
        {
            try
            {
                foreach (XElement xEle in root.XPathSelectElements(GlobalV.sectionXpath))
                {
                    if (xEle!=null && xEle.Parent != null && xEle.Parent.Name.LocalName.Contains("sec"))
                    {
                        string text = string.Empty;
                        xEle.Nodes().Where(x => x.NodeType == XmlNodeType.Text).ToList().ForEach(txt => text += txt.ToString());
                        if (!string.IsNullOrEmpty(text) && (text == "\t" || text == " "))
                        {
                            if (xEle.FirstNode.NodeType == XmlNodeType.Element)
                            {
                                XElement firstele = (XElement)xEle.FirstNode;
                                xEle.Nodes().Where(x => x != xEle.FirstNode).ToList().ForEach(txt =>
                                {
                                    if (txt.NodeType == XmlNodeType.Text)
                                    {
                                        firstele.Value += txt.ToString();
                                    }
                                    else
                                    {
                                        XElement ele = (XElement)txt;
                                        firstele.Value += ele.Value;
                                    }
                                    txt.Remove();
                                });
                            }
                        }
                    }
                }
            }
            catch (Exception e)
            {
                Console.WriteLine(e.Message);
                Console.WriteLine(e.StackTrace);
            }
        }

        public static string CSL(string style, string XML, string customer = "")
        {
            try
            {
                //string cslserver = "https://nodiuat.straive.com/csl-client/CSLXMLinput";
                //var client = new RestClient(cslserver);
                //client.Timeout = -1;
                //var request = new RestRequest(Method.POST);
                //request.AddHeader("Content-Type", "application/x-www-form-urlencoded");
                //request.AddParameter("cslstyle", style);
                //request.AddParameter("content", XML);
                //if (!string.IsNullOrEmpty(customer))
                //{
                //    request.AddParameter("customer", customer);
                //}
                //IRestResponse response = client.Execute(request);
                //return response.Content;
                return "";
            }
            catch
            {
                Console.WriteLine("Error: While fetching datas from CSL\n");
                return "";
            }
        }
        public void GetKeyWordTagProcessed(ref XDocument root)
        {
            try
            {
                var keyWordTagLt = root.XPathSelectElements("//kwd-group").ToList();
                XElement KeyTitle = null;
                if (keyWordTagLt.Count() > 0)
                {
                    foreach (var keyWordTag in keyWordTagLt.ToList())
                    {
                        if (keyWordTag != null)
                        {
                            var KWText = keyWordTag.Value.Trim().TrimStart(';').TrimStart('.').Trim().TrimEnd(';').TrimEnd('.').ToString();
                            var KWTagString = Regex.Replace(Regex.Replace(keyWordTag.ToString(), @"\<\/kwd-group\>", ""), @"\<kwd-group.*?\>", "").Trim().TrimStart(';').TrimStart('.').Trim().TrimEnd(';').TrimEnd('.');
                            //KWTagString = Regex.Replace(KWTagString.ToString(), @"(\<.*?\>)(\,|\;|\.)(\<\/.*?\>)", "$2").Trim().TrimStart(';').TrimStart(',').TrimStart('.').Trim().TrimEnd(';').TrimEnd(',').TrimEnd('.');
                            string Keyscript = @"(\<([^<>]+?)\>)([^<>]+?)(\,|\;|\:|\u2022)([^<>]+?)(\<\/\2\>)";//karups 03122024
                            MatchCollection ItalicKey = Regex.Matches(KWTagString, Keyscript, RegexOptions.Singleline);
                            if (ItalicKey.Count > 0)
                            {
                                foreach (Match emat in ItalicKey)
                                {
                                    var matchval = emat.Value.Replace(emat.Groups[4].Value, emat.Groups[6].Value + emat.Groups[4].Value + emat.Groups[1].Value);
                                    KWTagString = KWTagString.Replace(emat.Value.ToString(), matchval);
                                }
                            }
                            KWTagString = Regex.Replace(KWTagString.ToString(), @"(\<([^<>]+?)\>)(\<\/\2>)", "");
                            KWTagString = Regex.Replace(KWTagString, SpiceBase._keywordbolditalic, "$3$11", RegexOptions.IgnoreCase);
                            var MatchedString = Regex.Match(KWTagString, SpiceBase._keyword, RegexOptions.IgnoreCase);
                            if (MatchedString != null && MatchedString.Value != "")
                            {
                                KeyTitle = new XElement("title", MatchedString.Value);
                                KWTagString = KWTagString.Replace(MatchedString.Value, "").Replace($@"<b></b>", "");
                            }
                            KWTagString = KWTagString.Replace("&amp;", "&");
                            KWTagString = Regex.Replace(KWTagString, @"([a-zA-Z0-9])\s*[,;]\s+(\<?[a-zA-Z0-9])", "$1~$2");
                            var KWList = KWTagString.Split(new char[] { '~', ',', ';', '•' }).Select(e => $@"<kwd>{e.Trim().TrimEnd(';').TrimEnd(',')}</kwd>").ToList();
                            if (KWList.Count > 0)
                            {
                                XElement xKEyw = new XElement("kwd-group");
                                if (KeyTitle != null)
                                {
                                    xKEyw.Add(KeyTitle);
                                }
                                foreach (string st in KWList)
                                {
                                    xKEyw.Add(XElement.Parse(st.ToString().Replace(" & ", " &amp; ")));
                                }
                                keyWordTag.ReplaceWith(xKEyw);
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                var err = ex.Message;
            }

        }
        public void GetAuthorTagProcessed(ref XDocument root)
        {
            try
            {
                Console.WriteLine("Author Structuring started!...");
                string cleanauth = "";
                var AuthorTags = root.XPathSelectElements("//p[@class='Authors']").ToList();
                bool AuthLLMValid = false;
                #region  /* Author LLM Integration starts here - by Saravanan on 02 Jan, 2025 */
                Char[] trimChars = { ' ', '.' };
                foreach (var item in AuthorTags)
                {
                    string DocAuth = item.ToString();
                    string llmOutText = "";
                    DocAuth = Regex.Replace(DocAuth, @"(\<([^<>]+?)\>)", "");
                    DocAuth = Regex.Replace(DocAuth, @"([\,\.\;\:\s+\[\(\]\)])", "");

                    if (item != null)
                    {
                        string innerXML = GetInnerXml(item);
                        try
                        {
                            llmOutText = AIProcess.AuthorQuery(innerXML.Trim(), "ACEQuery_Author");
                        }
                        catch
                        {
                        }
                        if (!string.IsNullOrEmpty(llmOutText))
                        {
                            XElement llmOut = null;
                            try
                            {
                                llmOut = XElement.Parse(llmOutText);
                            }
                            catch
                            {
                            }
                            if (llmOut!=null && !string.IsNullOrEmpty(llmOut.Value.ToString()))
                            {
                                foreach (XElement nameval in llmOut.XPathSelectElements("//contrib/name").ToList())
                                {
                                    AuthLLMValid = false;
                                    string ValidateGivenSurAuthor = "";
                                    string ValidateSurGivenAuthor = "";
                                    string surname = "";
                                    string Givenname = "";
                                    foreach (XElement surnam in nameval.Descendants("surname").ToList())
                                    {
                                        surname = surname + surnam.Value;
                                    }
                                    foreach (XElement givnam in nameval.Descendants("given-names").ToList())
                                    {
                                        Givenname = Givenname + givnam.Value;
                                    }
                                    ValidateGivenSurAuthor = Givenname + surname;
                                    ValidateSurGivenAuthor = surname + Givenname;
                                    ValidateGivenSurAuthor = Regex.Replace(ValidateGivenSurAuthor, @"([\d+\s+\,\.\;\:])", "");
                                    ValidateSurGivenAuthor = Regex.Replace(ValidateSurGivenAuthor, @"([\d+\s+\,\.\;\:])", "");

                                    if (!string.IsNullOrEmpty(DocAuth) && !string.IsNullOrEmpty(ValidateGivenSurAuthor) && !string.IsNullOrEmpty(ValidateSurGivenAuthor))
                                    {
                                        if (DocAuth.Contains(ValidateGivenSurAuthor) || DocAuth.Contains(ValidateSurGivenAuthor))
                                        {
                                            AuthLLMValid = true;
                                        }
                                        else
                                        {
                                            break;
                                        }
                                    }
                                }
                                if (AuthLLMValid)
                                {
                                    item.ReplaceWith(llmOut);
                                    foreach (var Empsurname in root.XPathSelectElements("//contrib-group/contrib/name").Where(x => x.Descendants("given-names").Any() && x.Descendants("surname").Any() && x.Descendants("given-names") != null && x.Descendants("surname") != null && x.Descendants("given-names").Count() > 0 && x.Descendants("surname").Count() > 0).ToList())
                                    {
                                        XElement Sunam = Empsurname.Descendants("surname").FirstOrDefault();
                                        Empsurname.Add(Sunam);
                                        Sunam.Remove();
                                    }
                                }
                            }
                        }

                        //llmOut.Name = "contrib-group";
                        //int authorSeq = 1;
                        //foreach (XElement contrib in llmOut.Descendants("contrib"))
                        //{
                        //    XAttribute contribTyle = new XAttribute("contrib-type", "author");
                        //    XAttribute contribId = new XAttribute("id", "ath" + authorSeq++);
                        //    contrib.Add(contribTyle);
                        //    contrib.Add(contribId);
                        //}

                        //foreach (XElement xref in llmOut.Descendants("contrib").Descendants("xref").Reverse())
                        //{
                        //    if (xref.Value.ToLower().Contains("affiliation")) { xref.Remove(); continue; }
                        //    string affTemp = string.Empty;
                        //    XElement xrefNew = new XElement("xref");
                        //    XAttribute xrefId = null;
                        //    affTemp = xref.Value.Trim();
                        //    if (string.IsNullOrEmpty(affTemp) && xref.Attributes().Any() && xref.Attribute("rid") != null && xref.Attribute("rid").Value != null && xref.Attribute("ref-type") != null && xref.Attribute("ref-type").Value != null)
                        //    {
                        //        affTemp = xref.Attribute("rid").Value;
                        //        if (xref.Attribute("ref-type").Value.Contains("note"))
                        //        {
                        //            xrefId = new XAttribute("rid", "cor" + affTemp);
                        //        }
                        //        else
                        //        {
                        //            xrefId = new XAttribute("rid", "aff" + affTemp);
                        //        }
                        //    }
                        //    else
                        //    {
                        //        if (affTemp.Contains("*")) xrefId = new XAttribute("rid", "cor1");
                        //        else xrefId = new XAttribute("rid", "aff" + affTemp);
                        //    }
                        //    xrefNew.Add(xrefId);
                        //    xref.ReplaceWith(xrefNew);
                        //}                        
                    }
                    //karups 24032025

                    #endregion /* Author LLM Integration ends here - by Saravanan on 02 Jan, 2025 */

                    #region Old Code

                    if (!AuthLLMValid)
                    {
                        XElement xAuthors = new XElement("contrib-group");
                        Console.WriteLine("AuthorTag: " + item.ToString());

                        var AuthorTag = Regex.Replace(Regex.Replace(item.ToString(), @"\<\/p\>", ""), @"\<p.*?\>", "").Trim().TrimStart(',').TrimStart(';').TrimStart('.').Trim().TrimEnd(';').TrimEnd('.').TrimStart(',');
                        cleanauth = Regex.Match(AuthorTag, @"(Author)(s)?(\s*)(Names)?(\:)?(\s*)").Value;
                        var ATString = AuthorTag.ToString().Replace(" and ", ", ").Replace(",,", ",").Replace("<i>", "").Replace("</i>", "").Replace("<b>", "").Replace("</b>", "");
                        ATString = Regex.Replace(ATString, @"(\(|\)|\[|\])", "", RegexOptions.IgnoreCase);
                        ATString = Regex.Replace(ATString, @"\r\n(\s*)", "", RegexOptions.Singleline);
                        ATString = Regex.Replace(ATString, @"<sup>(\s*)", "<sup>", RegexOptions.Singleline);
                        ATString = Regex.Replace(ATString, @"(\s*)</sup>", "</sup>", RegexOptions.Singleline);
                        ATString = Regex.Replace(ATString, @"\s+", " ", RegexOptions.Singleline);
                        ATString = Regex.Replace(ATString, @"(Author)(s)?(\s*)(Names)?(\:)?(\s*)", "", RegexOptions.IgnoreCase);
                        if (Regex.IsMatch(ATString, "(\\s+of\\s+|Techn|Univer|Inst|Depart|\\d{3})")) continue;

                        //string superscript = @"</sup>(\,|\;)<sup>";
                        //foreach (Match sup in Regex.Matches(ATString, superscript, RegexOptions.IgnoreCase))
                        //{
                        //    if(Regex.IsMatch(sup.Value, @"\,"))
                        //    {
                        //        var Reg = new Regex(@$"\,");
                        //        var supvalue = Reg.Replace(sup.Groups[1].Value, "<sup>,</sup>");
                        //        //sup = Reg.Replace(sup.Groups[1].Value, "<sup>,</sup>");
                        //    }
                        //}
                        if (!ATString.Contains("<sup>"))
                        {
                            string superscript = @"(\w+)(\,|\;)?(\d+|\*)([(\,|\;)(\d+|*)]*)";//karups 03122024
                            MatchCollection exemtn = Regex.Matches(ATString, superscript, RegexOptions.Singleline);
                            if (exemtn.Count > 0)
                            {
                                foreach (Match emat in exemtn)
                                {
                                    var matchval = emat.Value.Replace(emat.Value.ToString(), emat.Groups[1].Value + "<sup>" + emat.Groups[2].Value + emat.Groups[3].Value + emat.Groups[4].Value + "</sup>");
                                    matchval = matchval.Replace(",</sup>", "</sup>,");
                                    matchval = matchval.Replace("<sup>,", ",<sup>");
                                    ATString = ATString.Replace(emat.Value.ToString(), matchval);
                                }
                            }
                        }
                        string authorpattern1 = @"((\w+\s\w+,\s){1,}\w+\s\w+\s?" + _email + @"\s?\<sup\>[1*,]+" + _email + @"\<\/sup\>)";
                        if (Regex.IsMatch(ATString, authorpattern1, RegexOptions.Singleline))
                        {
                            var tempATString = ATString;
                            var tempTag = new XElement("temp");
                            //author-id=""{piiid}-{GetRandomId()}
                            string athpat = @"(((?<givnm>\w+)\s(?<surnm>\w+)),\s)";
                            foreach (Match attcoll in Regex.Matches(ATString, athpat, RegexOptions.Singleline))
                            {
                                var newathele = new XElement("name", new XElement("given-names", attcoll.Groups["givnm"].Value.ToString()), new XElement("surname", attcoll.Groups["surnm"].Value.ToString()));
                                tempTag.Add(newathele);
                                tempATString = tempATString.Replace(attcoll.Value.ToString(), "");
                            }
                            string athpat1 = @"((?<givnm>\w+)\s(?<surnm>\w+)\<sup\>(?<aff>\*),(?<email>([\w\-\.]+\@([\w-]+\.)+[\w-]{2,4}))\<\/sup\>)";
                            string athpat2 = @"((?<givnm>\w+)\s(?<surnm>\w+)\s(?<email1>([\w\-\.]+\@([\w-]+\.)+[\w-]{2,4}))\s\<sup\>(?<aff>[1*,]+),(?<email2>([\w\-\.]+\@([\w-]+\.)+[\w-]{2,4}))\<\/sup\>)";
                            if (Regex.IsMatch(tempATString, athpat1, RegexOptions.Singleline))
                            {
                                foreach (Match attcoll in Regex.Matches(tempATString, athpat1, RegexOptions.Singleline))
                                {
                                    var newathele = new XElement("author", new XElement("ce_given-name", attcoll.Groups["givnm"].Value.ToString()), new XElement("ce_surname", attcoll.Groups["surnm"].Value.ToString()));
                                    var crossele = new XElement("xref", attcoll.Groups["aff"].Value.ToString());
                                    var eaddele = new XElement("email", new XAttribute("xlink_href", "mailto:" + attcoll.Groups["email"].Value.ToString()), attcoll.Groups["email"].Value.ToString());
                                    newathele.Add(crossele);
                                    newathele.Add(eaddele);
                                    tempTag.Add(newathele);
                                }
                            }
                            else if (Regex.IsMatch(tempATString, athpat2, RegexOptions.Singleline))
                            {
                                var newathele = new XElement("name", new XElement("given-names", Regex.Match(tempATString, athpat2, RegexOptions.Singleline).Groups["givnm"].Value.ToString()), new XElement("surname", Regex.Match(tempATString, athpat2, RegexOptions.Singleline).Groups["surnm"].Value.ToString()));
                                foreach (string sT in Regex.Match(tempATString, athpat2, RegexOptions.Singleline).Groups["aff"].Value.ToString().Split(',', StringSplitOptions.RemoveEmptyEntries).Select(x => x.Trim()).ToList())
                                {
                                    newathele.Add(new XElement("xref", new XElement("sup", sT)));
                                }
                                if (Regex.Match(tempATString, athpat2, RegexOptions.Singleline).Groups["email1"].Value.ToString().Trim().ToLower() == Regex.Match(tempATString, athpat2, RegexOptions.Singleline).Groups["email2"].Value.ToString().Trim().ToLower())
                                {
                                    newathele.Add(new XElement("email", new XAttribute("xlink_href", "mailto:" + Regex.Match(tempATString, athpat2, RegexOptions.Singleline).Groups["email1"].Value.ToString()), Regex.Match(tempATString, athpat2, RegexOptions.Singleline).Groups["email1"].Value.ToString()));
                                }
                                else
                                {
                                    newathele.Add(new XElement("email", new XAttribute("xlink_href", "mailto:" + Regex.Match(tempATString, athpat2, RegexOptions.Singleline).Groups["email1"].Value.ToString()), Regex.Match(tempATString, athpat2, RegexOptions.Singleline).Groups["email1"].Value.ToString()));
                                    newathele.Add(new XElement("email", new XAttribute("xlink_href", "mailto:" + Regex.Match(tempATString, athpat2, RegexOptions.Singleline).Groups["email2"].Value.ToString()), Regex.Match(tempATString, athpat2, RegexOptions.Singleline).Groups["email2"].Value.ToString()));
                                }
                                //Regex.Match(tempATString, athpat2, RegexOptions.Singleline)
                                tempTag.Add(newathele);
                            }
                        }
                        else if (!ATString.Contains("<sup>"))
                        {
                            var starReg = new Regex(@$"\s*[,]\s*\*\s*");
                            var ATvalue = starReg.Replace(ATString, "*,");
                            ATvalue = Regex.Replace(ATString, @"Authors\:\s*", "");
                            var AuthorsList = ATvalue.Split(new string[] { "&", "," }, StringSplitOptions.RemoveEmptyEntries).ToList();
                            var mailval = "";
                            if (AuthorsList.Count() > 0)
                            {
                                var tempTag = new XElement("temp");
                                foreach (var author in AuthorsList)
                                {
                                    var Auth = author.Trim();
                                    if (Regex.IsMatch(Auth, @"(?<!\w)(\s*?and\s*?)"))
                                    {
                                        Auth = Regex.Replace(Auth, @"(?<!\w)(\s*?and\s*?)", "").Trim();
                                    }
                                    var AffFlag = false;
                                    var NewAuthorTag = XElement.Parse(@$"<name></name>");

                                    var innerSplit = Regex.Split(Auth, $@"\s+").ToList();
                                    for (int i = 0; i < innerSplit.Count(); i++)
                                    {
                                        var Ele = innerSplit[i].Trim();
                                        if (Ele.Contains("*"))
                                        {
                                            Ele = Ele.Substring(0, Ele.Length - 1);
                                            AffFlag = true;
                                        }
                                        if (Regex.IsMatch(Ele, _email, RegexOptions.Singleline))
                                        {
                                            MatchCollection emt = Regex.Matches(Ele, _email, RegexOptions.Singleline);
                                            if (emt.Count > 0)
                                            {
                                                foreach (Match emat in emt.Distinct())
                                                {
                                                    mailval = emat.Groups[0].Value.ToString();
                                                    AffFlag = true;
                                                }
                                            }
                                        }
                                        else if (innerSplit.Count() != 1 && i == innerSplit.Count() - 1)
                                        {
                                            var lastEle = XElement.Parse(@$"<surname>{Ele}</surname>");
                                            NewAuthorTag.Add(lastEle);
                                        }
                                        else
                                        {
                                            var InitialEle = XElement.Parse(@$"<given-names>{Ele.Replace(" ", "")}</given-names>");
                                            NewAuthorTag.Add(InitialEle);
                                        }
                                    }
                                    if (AffFlag == true)
                                    {
                                        var CrossRefTag = XElement.Parse($@"<xref>*</xref>");
                                        var eaddele = new XElement("email", new XAttribute("xlink_href", "mailto:" + mailval), mailval);
                                        NewAuthorTag.Add(CrossRefTag, eaddele);
                                    }
                                    tempTag.Add(NewAuthorTag);
                                    xAuthors.Add(new XElement("contrib", new XAttribute("contrib-type", "author"), NewAuthorTag));
                                }
                            }
                        }
                        else
                        {
                            //if (!ATString.Replace("<sup>*</sup>", "*").Contains("<sup>")) ATString = ATString.Replace("<sup>*</sup>", "*");
                            if (ATString != null && ATString != "" && ATString.Contains(",") && !ATString.StartsWith("<sup>"))
                            {
                                var ATStr = Regex.Replace(ATString, @"(\<p (.*?)\>)", "", RegexOptions.Singleline);
                                ATStr = ATStr.Replace(@"</p>", "").Replace("<b>", "").Replace("<i>", "").Replace("</b>", "").Replace("</i>", "");
                                ATStr = Regex.Replace(ATStr, @"\r\n", "", RegexOptions.Singleline);
                                ATStr = Regex.Replace(ATStr, @"((and)$)", "", RegexOptions.Singleline);
                                while (ATStr.Contains("  "))
                                { ATStr = ATStr.Replace("  ", " "); }                                
                                if (ATStr.Contains("</sup> <i>, "))
                                {
                                    ATStr = ATStr.Replace("</sup> <i>, ", "</sup>, <i>");
                                }
                                if (ATStr.Contains("</sup>*,"))
                                {
                                    ATStr = ATStr.Replace("</sup>*,", "*</sup>,");
                                }
                                if (ATStr.EndsWith("</sup>*"))
                                {
                                    ATStr = ATStr.Replace("</sup>*", "*</sup>");
                                }
                                if (ATStr.Contains("</sup>,<sup>"))
                                {
                                    ATStr = ATStr.Replace("</sup>,<sup>", "</sup><sup>,</sup><sup>");
                                }
                                if (ATStr.Contains("<sub>, </sub>"))
                                {
                                    ATStr = ATStr.Replace("<sub>, </sub>", ", ");
                                }
                                if (ATStr.Contains("</sup>*")) ATStr = ATStr.Replace("</sup>*", "*</sup>");
                                if (ATStr.Contains("</sup> *")) ATStr = ATStr.Replace("</sup> *", "*</sup>");
                                if (ATStr.Contains("*<sup>"))
                                {
                                    ATStr = ATStr.Replace("*<sup>", "<sup>*</sup><sup>");
                                }
                                if (Regex.IsMatch(ATStr, @"(\<\/sup\>\<sup\>)"))
                                {
                                    var matchval = Regex.Match(ATStr, @"(\<\/sup\>\<sup\>)").Value;
                                    ATStr = ATStr.Replace(matchval, "");
                                }
                                if (ATStr.Contains("<sup>,"))
                                {
                                    ATStr = ATStr.Replace("<sup>,", ",<sup>");
                                }
                                if (ATStr.Contains("</sup>,") && ATStr.Contains(",<sup>") && ATStr.Contains("</sup> "))
                                {
                                    ATStr = ATStr.Replace("</sup>,", "</sup>");
                                    ATStr = ATStr.Replace("<sup>", ",<sup>");
                                    ATStr = ATStr.Replace(",,<sup>", ",<sup>");
                                }
                                if (ATStr.Contains("</sup>,") == false && ATStr.Contains(",<sup>") && ATStr.Contains("</sup> "))
                                {
                                    ATStr = ATStr.Replace(",<sup>", " <sup>").Replace("</sup> ", "</sup>, ");
                                }
                                if (ATStr.Contains(" and ")) ATStr = ATStr.Replace(" and ", " ");
                                if (Regex.IsMatch(ATStr, @"(\<\/sup\>\<sup\>)"))
                                {
                                    var matchval = Regex.Match(ATStr, @"(\<\/sup\>\<sup\>)").Value;
                                    ATStr = ATStr.Replace(matchval, "");
                                }
                                Console.WriteLine(ATStr);
                                string autpat = @"((?<nm>(.?))\s([\w\-\.]+\@([\w-]+\.)+[\w-]{2,4})?(\<sup\>(?<aff>(.?))\<\/sup\>)\s([\w\-\.]+\@([\w-]+\.)+[\w-]{2,4})?|(?<nm>(.*?))$)";//@"((?<nm>(.*?))\s*([\w\-\.]+\@([\w-]+\.)+[\w-]{2,4})?\<sup\>(?<aff>(.*?))\<\/sup\>\s*([\w\-\.]+\@([\w-]+\.)+[\w-]{2,4})?)";// @"((?<nm>(.*?))\<sup\>(?<aff>(.*?))\<\/sup\>)";
                                XElement tempaut = new XElement("tempath");
                                if (Regex.Match(ATStr, autpat, RegexOptions.Singleline).Success)
                                {
                                    MatchCollection mtt = Regex.Matches(ATStr, autpat, RegexOptions.Singleline);
                                    if (mtt != null && mtt.Count() > 0)
                                    {
                                        foreach (Match mt in mtt)
                                        {
                                            try
                                            {
                                                if (mtt.Count() >= 1)//karups comma
                                                {
                                                    var tempmt = mt.Groups[0].Value;
                                                    if(!string.IsNullOrEmpty(tempmt))
                                                    { 
                                                        MatchCollection exemt = Regex.Matches(tempmt, @"(\<sup\>(.*?)\<\/sup\>)", RegexOptions.Singleline);
                                                        if (exemt.Count > 0)
                                                        {
                                                            foreach (Match emat in exemt)
                                                            {
                                                                var matchval = emat.Groups[0].Value.ToString().Replace(",", "[[]]");
                                                                tempmt = tempmt.Replace(emat.Groups[0].Value.ToString(), matchval);
                                                            }
                                                        }
                                                        string[] splitmtcomma = tempmt.Split(",");
                                                        string[] splitmtsimi = tempmt.Split(";");
                                                        string[] splitmt = null;
                                                        if (splitmtcomma.Count() > 1)
                                                        {
                                                            splitmt = splitmtcomma;
                                                        }
                                                        else if (splitmtsimi.Count() > 1)
                                                        {
                                                            splitmt = splitmtsimi;
                                                        }
                                                        if (splitmt != null && splitmt.Count() > 1 && splitmt[0].Split(' ').Count() > 1)
                                                        {
                                                            foreach (string str in splitmt)
                                                            {
                                                                XElement testtemp = XElement.Parse(@"<temp>" + str.Replace("[[]]", ",") + "</temp>");
                                                                string mtval = str.Replace("[[]]", ",");
                                                                if (mtval != null && mtval != "" && mtval.StartsWith(", ")) mtval = mtval.Substring(2, mtval.Length - 2).Trim();
                                                                testtemp = XElement.Parse(@"<temp>" + mtval + "</temp>");
                                                                tempaut.Add(testtemp);
                                                            }
                                                        }
                                                        else
                                                        {
                                                            XElement testtemp = XElement.Parse(@"<temp>" + mt.Groups[0].Value.Trim() + "</temp>");
                                                            string mtval = mt.Groups[0].Value.Trim();
                                                            if (mtval != null && mtval != "" && mtval.StartsWith(", ")) mtval = mtval.Substring(2, mtval.Length - 2).Trim();
                                                            testtemp = XElement.Parse(@"<temp>" + mtval + "</temp>");
                                                            tempaut.Add(testtemp);
                                                        }
                                                    }
                                                }
                                                else
                                                {
                                                    XElement testtemp = XElement.Parse(@"<temp>" + mt.Groups[0].Value.Trim() + "</temp>");
                                                    string mtval = mt.Groups[0].Value.Trim();
                                                    if (mtval != null && mtval != "" && mtval.StartsWith(", ")) mtval = mtval.Substring(2, mtval.Length - 2).Trim();
                                                    testtemp = XElement.Parse(@"<temp>" + mtval + "</temp>");
                                                    tempaut.Add(testtemp);
                                                }
                                            }
                                            catch (Exception ex)
                                            {
                                                Console.WriteLine(mt.Groups[0].Value + " error: " + ex.Message.ToString());
                                            }
                                        }
                                    }
                                }
                                else
                                {
                                    string[] strarr = ATStr.Split(@"</sup>,");
                                    foreach (string str in strarr)
                                    {
                                        Console.WriteLine(str);
                                        if (str.Contains("</sup>*,"))
                                        {
                                            string[] strarr_ = str.Split(",");
                                            foreach (string str_ in strarr_)
                                            {
                                                if (str_.Contains("</sup>"))
                                                {
                                                    XElement temp = XElement.Parse(@"<temp>" + str_ + @"</temp>");
                                                    tempaut.Add(temp);
                                                }
                                                else
                                                {
                                                    XElement temp = XElement.Parse(@"<temp>" + str_.Replace("</sup>", "") + @"</sup></temp>");
                                                    tempaut.Add(temp);
                                                }
                                            }
                                        }
                                        else if (str.Contains("</sup> and"))
                                        {
                                            string[] strarr_ = str.Split("</sup> and");
                                            foreach (string str_ in strarr_)
                                            {
                                                if (str_.Contains("</sup>"))
                                                {
                                                    XElement temp = XElement.Parse(@"<temp>" + str_ + @"</temp>");
                                                    tempaut.Add(temp);
                                                }
                                                else
                                                {
                                                    XElement temp = XElement.Parse(@"<temp>" + str_.Replace("</sup>", "") + @"</sup></temp>");
                                                    tempaut.Add(temp);
                                                }
                                            }
                                        }
                                        else
                                        {
                                            if (str != null && str != "" && str.Trim().StartsWith("<sup>"))
                                            { }
                                            else
                                            {
                                                if (str.Contains("<sup>"))
                                                {
                                                    XElement temp = XElement.Parse(@"<temp>" + str.Replace("</sup>", "") + @"</sup></temp>");
                                                    tempaut.Add(temp);
                                                }
                                                else
                                                {
                                                    XElement temp = XElement.Parse(@"<temp>" + str + @"</temp>");
                                                    tempaut.Add(temp);
                                                }
                                            }
                                        }
                                    }
                                }

                                var tempTag = new XElement("temp");
                                foreach (XElement temp in tempaut.Descendants("temp"))
                                {
                                    Console.WriteLine(temp.ToString());
                                    if (!string.IsNullOrEmpty(temp.Value))
                                    {
                                        var tempval = temp.ToString().Replace("<temp>", "").Replace("</temp>", "").Replace(" and", " ").Replace(" <i>and ", "").Trim();
                                        tempval = tempval.Replace("* </sup>", "*</sup>");
                                        //if (tempval.Contains("*") && Regex.IsMatch(tempval, @"(?<!\d+)\*") && !tempval.Contains("<sup>*</sup>") && !tempval.Contains("<sup>*") && !tempval.Contains("*</sup>"))
                                        //{
                                        //    tempval = tempval.Replace("*", "<sup>*</sup>");
                                        //}
                                        //tempval = tempval.Replace(",</sup>", "</sup>");//TODO nivetha
                                        //var Auth = "";
                                        var AffFlag = false;
                                        //var affvalue = "";
                                        var mailval = "";
                                        List<string> listAuth = new List<string>();
                                        List<string> listaffvalue = new List<string>();
                                        MatchCollection emt = Regex.Matches(tempval, _email, RegexOptions.Singleline);
                                        if (emt.Count > 0)
                                        {
                                            foreach (Match emat in emt)
                                            {
                                                mailval = emat.Groups[0].Value.ToString();
                                                tempval = tempval.Replace(mailval, "");
                                            }
                                        }

                                        string sAuthor = tempval;
                                        string pat = @"(\<sup\>(?<value>.*?)\<\/sup\>)";
                                        MatchCollection mt = Regex.Matches(tempval, pat, RegexOptions.Singleline);
                                        foreach (Match mat in Regex.Matches(tempval, pat, RegexOptions.Singleline))
                                        {
                                            listaffvalue.Add(mat.Groups["value"].Value.ToString());
                                            listAuth.Add(tempval.Replace(mat.Groups[0].Value.ToString(), "").Trim());
                                            sAuthor = sAuthor.Replace(mat.Groups[0].Value.ToString(), "").Trim();
                                        }


                                        var NewAuthorTag = XElement.Parse(@$"<name></name>");
                                        var innerSplit = Regex.Split(sAuthor, $@"\s+").ToList();
                                        for (int i = 0; i < innerSplit.Count(); i++)
                                        {
                                            var Ele = innerSplit[i].Trim();
                                            Ele = Ele.Replace("</i>", "");
                                            if (Ele.Contains("*"))
                                            {
                                                if (Ele.Contains("<sup>"))
                                                {
                                                    Ele = Ele.Substring(0, Ele.Length);
                                                }
                                                else
                                                {
                                                    Ele = Ele.Substring(0, Ele.Length - 1);
                                                }

                                                AffFlag = true;
                                            }
                                            if (innerSplit.Count() != 1 && i == innerSplit.Count() - 1)
                                            {
                                                var eleval = Ele.Trim();

                                                eleval = eleval.Replace("<i>", "").Replace("</i>", "").Replace(",", "").Replace("，", "").Trim();
                                                var lastEle = XElement.Parse(@$"<surname>{eleval}</surname>");
                                                NewAuthorTag.Add(lastEle);
                                            }
                                            else
                                            {
                                                var eleval = Ele.Trim();
                                                eleval = eleval.Replace("<i>", "").Replace("</i>", "").Replace(",", "").Replace("，", "").Trim();
                                                var InitialEle = XElement.Parse(@$"<given-names>{eleval}</given-names>");
                                                NewAuthorTag.Add(InitialEle);
                                            }
                                        }
                                        if (NewAuthorTag.Descendants("given-names").Count() > 1)
                                        {
                                            IEnumerable<XElement> giveles = from test in NewAuthorTag.Descendants("given-names") select test;
                                            while (giveles.Count() > 1)
                                            {
                                                XElement newgivele = (XElement)giveles.First().NextNode;
                                                if (newgivele != null && newgivele.Value != "" && newgivele.Value.EndsWith(".") && giveles.First().Value != "" && giveles.First().Value.EndsWith("."))// <givenname>Walaa F.</givenname>
                                                { giveles.First().Value += " " + newgivele.Value; }
                                                else { giveles.First().Value += " " + newgivele.Value; }

                                                newgivele.Remove();
                                                giveles = from test in NewAuthorTag.Descendants("given-names") select test;

                                            }
                                        }
                                        if (listaffvalue != null && listaffvalue.Count > 0)
                                        {
                                            foreach (var affvalue in listaffvalue)
                                            {
                                                if (affvalue.Contains(","))
                                                {
                                                    foreach (string aff in affvalue.Split(","))
                                                    {
                                                        if (aff != "" && aff != null)
                                                        {
                                                            string affval = aff.Trim();

                                                            if (affval.StartsWith("<i>") && affval.EndsWith("</i>") == false) affval = aff.Trim() + @"</i>";
                                                            if (affval.StartsWith("<b>") && affval.EndsWith("</b>") == false) affval = aff.Trim() + @"</b>";
                                                            if (affval.StartsWith("<i>") == false && affval.EndsWith("</i>")) affval = @"<i>" + aff.Trim();
                                                            if (affval.StartsWith("<b>") == false && affval.EndsWith("</b>")) affval = @"<b>" + aff.Trim();
                                                            var CrossRefTag = XElement.Parse($@"<xref>" + affval + "</xref>");
                                                            if (affval.Contains("*"))
                                                            {
                                                                if (affval.Length > 1)
                                                                {
                                                                    affval = affval.Replace("*", "");
                                                                    NewAuthorTag.Add(new XElement("xref", affval));
                                                                }
                                                                NewAuthorTag.Add(XElement.Parse($@"<xref>*</xref>"));
                                                            }
                                                            else
                                                            {
                                                                NewAuthorTag.Add(CrossRefTag);

                                                            }

                                                        }

                                                    }
                                                }
                                                else
                                                {
                                                    if ((affvalue.Contains("#") || affvalue.Contains("*") || affvalue.Contains("†") || affvalue.Contains("§")) && !Regex.IsMatch(affvalue, "[a-z]", RegexOptions.IgnoreCase))
                                                    {
                                                        XElement CrossRefTag;
                                                        //affvalue = affvalue.Replace("#", "").Replace("*", "");
                                                        if (affvalue.Replace("#", "").Replace("*", "") != null && affvalue.Replace("#", "").Replace("*", "") != "")
                                                        {
                                                            CrossRefTag = XElement.Parse($@"<xref>" + affvalue.Replace("#", "").Replace("*", "").Trim() + "</xref>");
                                                        }
                                                        if (affvalue.Contains("†"))
                                                        {
                                                            CrossRefTag = XElement.Parse($@"<xref>†</xref>");
                                                            NewAuthorTag.Add(CrossRefTag);
                                                        }
                                                        if (affvalue.Contains("§"))
                                                        {
                                                            CrossRefTag = XElement.Parse($@"<xref>§</xref>");
                                                            NewAuthorTag.Add(CrossRefTag);
                                                        }
                                                        if (affvalue.Contains("#"))
                                                        {
                                                            CrossRefTag = XElement.Parse($@"<xref>#</xref>");
                                                            NewAuthorTag.Add(CrossRefTag);

                                                        }
                                                        if (affvalue.Contains("*"))
                                                        {
                                                            CrossRefTag = XElement.Parse($@"<xref>*</xref>");
                                                            NewAuthorTag.Add(CrossRefTag);
                                                        }
                                                    }
                                                    else if (affvalue.Length > 1)
                                                    {
                                                        string sTemp = affvalue.Replace("[", "").Replace("]", "");
                                                        foreach (char cVal in sTemp.ToCharArray().Where(x => char.IsDigit(x) || char.IsLetter(x)).ToList())
                                                        {
                                                            NewAuthorTag.Add(new XElement("xref", cVal.ToString()));
                                                            sTemp = sTemp.Replace(cVal.ToString(), "");
                                                        }
                                                        if (sTemp.Length > 0 && sTemp != " " && sTemp != "  ")
                                                        {
                                                            NewAuthorTag.Add(new XElement("xref", sTemp));
                                                        }
                                                    }
                                                    else
                                                    {
                                                        var CrossRefTag = XElement.Parse($@"<xref>" + affvalue + "</xref>");

                                                        NewAuthorTag.Add(CrossRefTag);
                                                    }

                                                }
                                            }
                                        }
                                        if (AffFlag == true)
                                        {
                                            var CrossRefTag = XElement.Parse($@"<xref>⁎</xref>");
                                            var eAddress = XElement.Parse($@"<email></email>");
                                            NewAuthorTag.Add(CrossRefTag, eAddress);
                                        }

                                        emt = Regex.Matches(temp.Value, SpiceBase._email, RegexOptions.Singleline);
                                        if (emt.Count > 0)
                                        {
                                            foreach (Match emat in emt.Distinct())
                                            {
                                                mailval = emat.Groups[0].Value.ToString();
                                                var eaddele = new XElement("email", new XAttribute("xlink_href", "mailto:" + mailval), mailval);
                                                NewAuthorTag.Add(eaddele);
                                            }
                                        }
                                        tempTag.Add(NewAuthorTag);
                                        xAuthors.Add(new XElement("contrib", new XAttribute("contrib-type", "author"), NewAuthorTag));
                                    }
                                }
                            }
                            else if (ATString != null && ATString != "" && ATString.Contains("<sup>"))
                            {
                                string[] singleauthorsplit = ATString.Split("<sup>");
                                if (singleauthorsplit != null && singleauthorsplit.Count() == 2)
                                {
                                    string authval = singleauthorsplit[0];
                                    string emailval = singleauthorsplit[1].Replace("</sup>", "").Replace("</p>", "");
                                    string ptagpat = @"(\<p (.*?)\>)";
                                    authval = Regex.Replace(authval, ptagpat, "", RegexOptions.Singleline);
                                    if (Regex.IsMatch(emailval, SpiceBase._email, RegexOptions.Singleline) && authval != null && authval != "")
                                    {
                                        string[] athspli = authval.Split(" ");
                                        int cnt = 0;
                                        var NewAuthorTag = XElement.Parse(@$"<name></name>");
                                        var givnm = new XElement("given-names");
                                        var surnm = new XElement("surname");
                                        foreach (var athspl in athspli)
                                        {
                                            cnt++;
                                            if (cnt == 1)
                                            {
                                                givnm.Add(athspl.Trim());
                                            }
                                            else { surnm.Add(athspl.Trim()); }
                                        }
                                        NewAuthorTag.Add(givnm);
                                        NewAuthorTag.Add(surnm);
                                        var eaddele = new XElement("email", new XAttribute("xlink_href", "mailto:" + emailval), emailval);
                                        NewAuthorTag.Add(eaddele);
                                        xAuthors.Add(new XElement("contrib", new XAttribute("contrib-type", "author"), NewAuthorTag));
                                    }
                                    else if (Regex.IsMatch(authval, SpiceBase._email, RegexOptions.Singleline) && authval != null && authval != "")
                                    {
                                        authval = Regex.Replace(ATString, ptagpat, "", RegexOptions.Singleline);
                                        singleauthorsplit = authval.Split(" ");
                                        int c = 0;
                                        var NewAuthor = XElement.Parse(@$"<name></name>");
                                        var givnm = new XElement("given-names");
                                        var surnm = new XElement("surname");
                                        XElement eadd = new XElement("email");
                                        var AffFlag = false;
                                        foreach (var athspl in singleauthorsplit)
                                        {
                                            var Ele = athspl.Trim();

                                            c++;
                                            if (c == 1)
                                            {
                                                givnm.Add(athspl.Trim());
                                            }
                                            else if (Ele.Contains("*"))
                                            {
                                                Ele = Ele.Substring(0, Ele.Length - 1);
                                                AffFlag = true;
                                            }
                                            else if (Regex.IsMatch(Ele, SpiceBase._email, RegexOptions.Singleline))
                                            {
                                                AffFlag = true;
                                                eadd.Add(new XAttribute("xlink_href", "mailto:" + Ele), Ele);
                                            }
                                            else
                                            {
                                                surnm.Add(athspl.Trim());
                                            }
                                        }

                                        NewAuthor.Add(givnm);
                                        NewAuthor.Add(surnm);
                                        if (AffFlag == true)
                                        {
                                            var CrossRefTag = XElement.Parse($@"<xref>*</xref>");
                                            NewAuthor.Add(CrossRefTag, eadd);
                                        }
                                        xAuthors.Add(new XElement("contrib", new XAttribute("contrib-type", "author"), NewAuthor));
                                    }
                                    else if (ATString != null && ATString != "" && ATString.Contains("</sup>") && !Regex.IsMatch(emailval, SpiceBase._email, RegexOptions.Singleline) && !Regex.IsMatch(authval, SpiceBase._email, RegexOptions.Singleline))//author split issue update.
                                    {
                                        var ATStr = Regex.Replace(ATString, @"(\<p (.*?)\>)", "", RegexOptions.Singleline);
                                        ATStr = ATStr.Replace(@"</p>", "").Replace("<b>", "").Replace("<i>", "").Replace("</b>", "").Replace("</i>", "");
                                        ATStr = Regex.Replace(ATStr, @"\r\n", "", RegexOptions.Singleline);
                                        if (ATStr.Contains(" and ")) ATStr = ATStr.Replace(" and ", " ");
                                        singleauthorsplit = ATStr.Split("</sup>", StringSplitOptions.RemoveEmptyEntries);

                                        if (singleauthorsplit != null && singleauthorsplit.Count() == 1)
                                        {
                                            var tempTagx = new XElement("temp");
                                            foreach (var author in singleauthorsplit)
                                            {
                                                var Auth = author.Trim().Replace("</sup>", "").Replace("</p>", "").Replace("<sup>", "");
                                                var AffFlag = false;
                                                var NewAuthorTag = XElement.Parse(@$"<name></name>");
                                                var innerSplit = Regex.Split(Auth, $@"\s+").ToList();
                                                for (int i = 0; i < innerSplit.Count(); i++)
                                                {
                                                    var Ele = innerSplit[i].Trim();
                                                    if (Ele.Contains("*"))
                                                    {
                                                        Ele = Ele.Substring(0, Ele.Length - 1);
                                                        AffFlag = true;
                                                    }
                                                    if (innerSplit.Count() != 1 && i == innerSplit.Count() - 1)
                                                    {
                                                        var lastEle = XElement.Parse(@$"<surname>{Ele}</surname>");
                                                        NewAuthorTag.Add(lastEle);
                                                    }
                                                    else
                                                    {
                                                        var InitialEle = XElement.Parse(@$"<given-names>{Ele.Replace(" ", "")}</given-names>");
                                                        NewAuthorTag.Add(InitialEle);
                                                    }
                                                }
                                                if (AffFlag == true)
                                                {
                                                    var CrossRefTag = XElement.Parse($@"<xref>*</xref>");
                                                    NewAuthorTag.Add(CrossRefTag);
                                                }
                                                tempTagx.Add(NewAuthorTag);
                                                xAuthors.Add(new XElement("contrib", new XAttribute("contrib-type", "author"), NewAuthorTag));
                                            }
                                        }
                                    }
                                }
                                else if (ATString != null && ATString != "" && ATString.Contains("</sup>"))//author split issue update.
                                {
                                    var ATStr = Regex.Replace(ATString, @"(\<p (.*?)\>)", "", RegexOptions.Singleline);
                                    ATStr = ATStr.Replace(@"</p>", "").Replace("<b>", "").Replace("<i>", "").Replace("</b>", "").Replace("</i>", "");
                                    ATStr = Regex.Replace(ATStr, @"\r\n", "", RegexOptions.Singleline);
                                    if (ATStr.Contains(" and ")) ATStr = ATStr.Replace(" and ", " ");
                                    singleauthorsplit = ATStr.Split("</sup>", StringSplitOptions.RemoveEmptyEntries);

                                    if (singleauthorsplit != null && singleauthorsplit.Count() == 2)
                                    {
                                        string authval = singleauthorsplit[0];
                                        string emailval = singleauthorsplit[1].Replace("</sup>", "").Replace("</p>", "").Replace("<sup>", "");
                                        string ptagpat = @"(\<p (.*?)\>)";
                                        authval = Regex.Replace(authval, ptagpat, "", RegexOptions.Singleline);
                                        var tempTag = new XElement("temp");
                                        foreach (var author in singleauthorsplit)
                                        {
                                            var Auth = author.Trim().Replace("</sup>", "").Replace("</p>", "").Replace("<sup>", "");
                                            var AffFlag = false;
                                            var NewAuthorTag = XElement.Parse(@$"<name></name>");
                                            var innerSplit = Regex.Split(Auth, $@"\s+").ToList();
                                            for (int i = 0; i < innerSplit.Count(); i++)
                                            {
                                                var Ele = innerSplit[i].Trim();
                                                if (Ele.Contains("*"))
                                                {
                                                    Ele = Ele.Substring(0, Ele.Length - 1);
                                                    AffFlag = true;
                                                }
                                                if (innerSplit.Count() != 1 && i == innerSplit.Count() - 1)
                                                {
                                                    var lastEle = XElement.Parse(@$"<surname>{Ele}</surname>");
                                                    NewAuthorTag.Add(lastEle);
                                                }
                                                else
                                                {
                                                    var InitialEle = XElement.Parse(@$"<given-names>{Ele.Replace(" ", "")}</given-names>");
                                                    NewAuthorTag.Add(InitialEle);
                                                }
                                            }
                                            if (AffFlag == true)
                                            {
                                                var CrossRefTag = XElement.Parse($@"<xref>*</xref>");
                                                NewAuthorTag.Add(CrossRefTag);
                                            }
                                            tempTag.Add(NewAuthorTag);
                                            xAuthors.Add(new XElement("contrib", new XAttribute("contrib-type", "author"), NewAuthorTag));
                                        }
                                    }
                                }
                            }
                            if (xAuthors.HasElements)
                            {
                                item.ReplaceWith(xAuthors);
                            }
                        }
                    }
                }

                #endregion

                List<XElement> Corrpara = root.XPathSelectElements("//contrib-group").ToList();
                if (Corrpara.Count > 1)
                {
                    for (int i = 1; i < Corrpara.Count; i++)
                    {
                        Corrpara[0].Add(Corrpara[i]);
                        Corrpara[i].Remove();
                    }
                }

                IEnumerable<XElement> athgrpeles = from test in root.Descendants("ce_author-group").Descendants("ce_sup") select test;
                if(athgrpeles!=null)
                {
                    foreach (XElement supele in athgrpeles.ToList())
                    {
                        supele.Value = supele.Value.Trim();
                    }
                }

                //contrib-group contrib contrib-type="author" karups24112024

                foreach (var Empsurname in root.XPathSelectElements("//contrib-group/contrib/name").Where(x => x.Descendants("given-names").Any() && x.Descendants("surname").Any() && x.Descendants("given-names") != null && x.Descendants("surname") != null && x.Descendants("given-names").Count() > 1 && x.Descendants("surname").Count() == 1 && string.IsNullOrEmpty(x.Descendants("surname").FirstOrDefault().Value)).ToList())
                {
                    Empsurname.Descendants("surname").Remove();
                    Empsurname.Descendants("given-names").LastOrDefault().Name = "surname";
                }

                foreach (var GivenMergTags in root.XPathSelectElements("//contrib-group/contrib/name").ToList())
                {
                    if (GivenMergTags.Descendants("given-names").Count() > 1)
                    {
                        IEnumerable<XElement> giveles = from test in GivenMergTags.Descendants("given-names") select test;
                        while (giveles.Count() > 1)
                        {
                            XElement newgivele = (XElement)giveles.First().NextNode;
                            if (newgivele != null && newgivele.Value != "" && newgivele.Value.EndsWith(".") && giveles.First().Value != "" && giveles.First().Value.EndsWith("."))// <givenname>Walaa F.</givenname>
                            { giveles.First().Value += newgivele.Value; }
                            else { giveles.First().Value += " " + newgivele.Value; }

                            newgivele.Remove();
                            giveles = from test in GivenMergTags.Descendants("given-names") select test;

                        }
                    }

                }

                foreach (var xrefsep in root.XPathSelectElements("//contrib-group/contrib/xref").Where(x => x.Attributes().Any()).ToList())
                {
                    xrefsep.Attributes().Remove();
                }

                foreach (var xrefsep in root.XPathSelectElements("//contrib-group/contrib/xref").Where(x => x.Value != null && !string.IsNullOrEmpty(x.Value) && Regex.IsMatch(x.Value, @"[\(\[\)\]]")).ToList())
                {
                    xrefsep.Value = Regex.Replace(xrefsep.Value, @"[\(\[\)\]]", "");
                }

                foreach (var xrefsep in root.XPathSelectElements("//contrib-group/contrib/xref").Where(x => x.Value != null && !string.IsNullOrEmpty(x.Value) && Regex.IsMatch(x.Value, @"[,;]")).ToList())
                {
                    string splitCharacters = ",;";
                    string[] parts = xrefsep.Value.Split(splitCharacters.ToCharArray(), StringSplitOptions.RemoveEmptyEntries);
                    foreach (string partin in parts)
                    {
                        if (!string.IsNullOrEmpty(partin))
                        {
                            var newxref = new XElement("xref");
                            newxref.Add(partin);
                            xrefsep.AddBeforeSelf(newxref);
                        }
                    }
                    xrefsep.Remove();
                }

                foreach (var xrefsep in root.XPathSelectElements("//contrib-group/contrib/xref").Where(x => x.Value != null && !string.IsNullOrEmpty(x.Value) && Regex.IsMatch(x.Value, @"((\W)?(\w+)(\W)?)")).ToList())
                {
                    string[] parts = Regex.Split(xrefsep.Value,@"(\w+)");
                    foreach (string partin in parts)
                    {
                        if(!string.IsNullOrEmpty(partin))
                        {
                            var newxref = new XElement("xref");
                            newxref.Add(partin);
                            xrefsep.AddBeforeSelf(newxref);
                        }
                    }
                    xrefsep.Remove();
                }
                foreach (var xrefsep in root.XPathSelectElements("//contrib-group/contrib/xref").Where(x => x.Value != null && !string.IsNullOrEmpty(x.Value) && Regex.IsMatch(x.Value, @"(\*\W|\W\*)")).ToList())
                {
                    string[] parts = Regex.Split(xrefsep.Value, @"(\W)");
                    foreach (string partin in parts)
                    {
                        if (!string.IsNullOrEmpty(partin))
                        {
                            var newxref = new XElement("xref");
                            newxref.Add(partin);
                            xrefsep.AddBeforeSelf(newxref);
                        }
                    }
                    xrefsep.Remove();
                }
            }
            catch (Exception ex)
            {
                var err = ex.Message;
                Console.WriteLine("Author Structuring error: " + ex.Message.ToString());

            }
        }
        protected string GetOuterXML(XNode Node)
        {
            return this.RemoveNamespaceDeclaration(Node.ToString(SaveOptions.DisableFormatting));
        }
        public string RemoveNamespaceDeclaration(string value, List<string> elements = null)
        {
            return value;
        }
        public void GetAbbreviationDef(ref XDocument root)
        {
            try
            {
                List<XElement> abbreviationList = root.XPathSelectElements("//def-item").Where(def => !def.Descendants("term").Any() && def.Value != "\n" && def.Value != "").ToList();
                foreach (XElement xEle in abbreviationList)
                {
                    XNode node = xEle.FirstNode;
                    if (node != null)
                    {
                        if (node.NodeType != XmlNodeType.Element)
                        {
                            List<XElement> xSplited = null;
                            if (xEle.Value.Contains(char.ConvertFromUtf32(9)))
                            {
                                xSplited = XML_Utility.GetSplitedElementByGivenText(xEle, char.ConvertFromUtf32(9));
                            }
                            else if (xEle.Value.Contains(":"))
                            {
                                xSplited = XML_Utility.GetSplitedElementByGivenText(xEle, ":");
                            }
                            if (xSplited != null && xSplited.Count == 2)
                            {
                                XElement xtemp = new XElement("def-item");
                                xtemp.Add(new XElement("term", xSplited[0].Nodes()));
                                xtemp.Add(new XElement("def", xSplited[1].Nodes()));
                                xEle.ReplaceWith(xtemp);
                            }
                            else
                            {
                                XElement xtemp = new XElement("def-item");
                                xtemp.Add(new XElement("term", xEle.Nodes()));
                                xtemp.Add(new XElement("def", " "));
                                xEle.ReplaceWith(xtemp);
                            }
                        }
                    }
                }
            }
            catch (Exception e)
            {
                Console.WriteLine("Error occurred in GetAbbreviationDef" + e.Message);
            }
        }

        public string stringtopatternChange(string Inputstring)
        {
            string pattern = "";
            foreach (char c in Inputstring)
            {
                if (char.IsLetter(c))
                    pattern += c; // Uppercase Letter
                else if (char.IsDigit(c))
                    pattern += c; // Number
                else if (char.IsWhiteSpace(c))
                    pattern += @"\s"; // Space
                else if((int)c==95)
                    pattern += c;
                else
                    pattern += @"\" + c; // Punctuation/Symbol
            }
            return pattern;
        }

        public void AffiliationStrucutre(ref XDocument xDoc)
        {
            string tempaff = "";
            try
            {
                int sectstart = 20;
                if (xDoc.XPathSelectElements("//p[@class='sec1']").Any())
                {
                    sectstart = int.Parse(xDoc.XPathSelectElements("//p[@class='sec1']").Where(x => x.Attributes().Any() && x.Attributes("aid") != null && x.Attributes("aid").Any() && x.Attributes("aid").FirstOrDefault().Value != null && x.Attributes("aid").FirstOrDefault().Value.Any() && !string.IsNullOrEmpty(x.Attributes("aid").FirstOrDefault().Value)).Attributes("aid").FirstOrDefault().Value);
                }

                var affTags = xDoc.XPathSelectElements("//affiliation").Where(e => e.Attributes("aid").Any() &&
                !Regex.IsMatch(e.Attribute("aid").Value, "[A-z]", RegexOptions.IgnoreCase) && int.Parse(e.Attribute("aid").Value) < sectstart).ToList();

                //#region  /* affiliation LLM Integration starts here - by Saravanan on 02 Jan, 2025 */
                //XElement contribGroup = xDoc.Descendants("contrib-group")?.FirstOrDefault();

                //int affSeq = 1;
                //foreach (var item in affTags)
                //{
                //    if (item != null)
                //    {
                //        string innerXML = GetInnerXml(item);
                //        string llmOutText = AIProcess.AffilliationQuery(innerXML.Trim(), "ACEQuery_Affiliation");

                //        XElement llmOut = XElement.Parse(llmOutText);
                //        foreach (XElement aff in llmOut.Descendants("aff"))
                //        {
                //            XAttribute affId = new XAttribute("id", "aff" + affSeq++);
                //            aff.Add(affId);
                //            contribGroup.Add(aff);
                //            contribGroup.Descendants("contrib").Last().AddAfterSelf(aff);
                //        }
                //        item.Remove();
                //    }
                //}
                //#endregion /* Author LLM Integration ends here - by Saravanan on 02 Jan, 2025 */

                //foreach (XElement xref in xDoc.XPathSelectElements("//contrib/xref").Reverse())
                //{
                //    string xrefValue = xref.Value.Trim();
                //    if (xrefValue.ToLower().Contains("affiliation")) { xref.Remove(); continue; }

                //    if (!string.IsNullOrEmpty(xrefValue))
                //    {
                //        XElement xrefNew = new XElement("xref");
                //        XAttribute xrefId = null;

                //        XElement eleAff = xDoc.Descendants("aff").Where(e => e.Elements("label").Any() && e.Element("label").Value.Trim() == xrefValue)?.FirstOrDefault();
                //        if (eleAff != null)
                //        {
                //            string affId = eleAff?.Attribute("id")?.Value.Trim();
                //            if (string.IsNullOrEmpty(affId))
                //            {
                //                if (xref.Attribute("ref-type").Value.Contains("note")) xrefId = new XAttribute("rid", "cor1");
                //                else if (xrefValue.Contains("*")) xrefId = new XAttribute("rid", "cor1");
                //                //else xrefId = new XAttribute("rid", xrefValue);
                //            }
                //            else
                //            {
                //                if (xrefValue.Contains("*")) xrefId = new XAttribute("rid", "cor1");
                //                else xrefId = new XAttribute("rid", affId);
                //            }
                //        }
                //        else
                //        {
                //            if (xrefValue.Contains("*")) xrefId = new XAttribute("rid", "cor1");
                //            else xrefId = new XAttribute("rid", "xref1");
                //        }
                //        xrefNew.Add(xrefId);
                //        xref.ReplaceWith(xrefNew);
                //    }
                //}


                //return;

                if (affTags != null && affTags.Count() > 0)
                {
                    var NewAffGTag = new XElement("Aff");
                    foreach (var item in affTags)
                    {
                        XElement xOldEle = item;
                        XElement xSup = null;
                        if (Regex.IsMatch(item.ToString(), @"^(\s*)<affiliation([^<>]+?)>(\s*)<sup>"))
                        {
                            if (item.Descendants("sup").Any() && item.Descendants("sup") != null)
                            {
                                xSup = item.Descendants("sup").FirstOrDefault();
                                xSup.Value = Regex.Replace(xSup.Value, @"[\(\[\)\]]", "");
                            }
                            if (xSup != null) xSup.Remove();
                        }
                        bool isamp = false;
                        Dictionary<string, string> ampinfo = new Dictionary<string, string>();
                        string tempxaff = "";
                        tempxaff = item.Value;
                        if (!String.IsNullOrEmpty(item.Value) && item.Value.Contains("&"))
                        {
                            isamp = true;
                            tempxaff = Regex.Replace(item.Value, @"(\s*)&amp;(\s*)", " and ");
                            tempxaff = Regex.Replace(item.Value, @"(\s*)&(\s*)", " and ");
                        }

                        XElement xAff = null;
                        string sGetAff = "";

                        sGetAff = AIProcess.AffilliationQuery(tempxaff, "ACEQuery_Affiliation");
                        if (string.IsNullOrEmpty(sGetAff))
                        {
                            sGetAff = AIProcess.AffilliationQuery(tempxaff, "ACEQuery_Affiliation");
                        }
                        if (string.IsNullOrEmpty(sGetAff))
                        { 
                            sGetAff = new references().GetAffiliation(tempxaff);
                        }

                        if (sGetAff!=null && !string.IsNullOrEmpty(sGetAff))
                        {
                            sGetAff = Regex.Replace(sGetAff, @"(\<\/aff\>(\s*)\<aff\>|\<\/affiliation\>(\s*)\<affiliation\>|\<address\>|\<\/address\>)", "");
                            xAff = XElement.Parse(sGetAff);
                            List<string> listduplabel = new List<string>();
                            string str = item.Value;

                            tempaff += xAff;
                            var tags = xAff.Elements().ToList();
                            var sortedByLengthtag = tags.OrderBy(s => s.Value.Length).Reverse().ToList();
                            //Console.Write(sortedByLengthtag.ToList());
                            sortedByLengthtag.ForEach(x =>
                            {
                                string Elemvalue = "";
                                string Elemname = "";
                                string ElemAttrib = "";
                                if (x is XElement)
                                {
                                    if (!string.IsNullOrEmpty(x.Value) && !string.IsNullOrEmpty(x.Name.ToString()))//x.Value.Any() && x.Value!=null &&
                                    {
                                        Elemvalue = x.Value;
                                        Elemname = x.Name.ToString();
                                    }
                                    if (x.Attributes().Count() > 0)
                                    {
                                        if (x.Attribute("type") !=null && x.Attribute("type").Value.Any() && !string.IsNullOrEmpty(x.Attribute("type").Value))
                                        {
                                            if (x.Attribute("type").Value.ToString() == "institution")
                                            {
                                                Elemname = "institution";
                                            }
                                            else if (x.Attribute("type").Value.ToString() != "institution")
                                            {
                                                Elemname = "department";
                                            }
                                        }
                                        else if (x.Attribute("key") != null && x.Attribute("key").Value.Any())
                                        {
                                            ElemAttrib = x.Attribute("key").Value.ToString();
                                        }
                                    }

                                    string FindPattern = stringtopatternChange(Elemvalue);
                                    if (isamp) FindPattern = Regex.Replace(FindPattern, @"\\s(and|\&|\&amp\;)\\s", @"\s*(and|\&|\&amp\;)\s*");
                                    FindPattern = Regex.Replace(FindPattern, @"\\'", @"(\u0022|\u0027)");

                                    //foreach (var Affnode in item.Nodes().ToList())
                                    //{
                                    //    if (Affnode.NodeType == XmlNodeType.Text)
                                    //    {
                                    //        string xstr = Regex.Replace(Affnode.ToString(), @"^(Table|Figure)\s*(\:)\s*(\d+)", "$1 $3$2");
                                    //        Affnode.ReplaceWith(xstr);
                                    //    }
                                    //}

                                    foreach (Match match in Regex.Matches(str, FindPattern))
                                    {
                                        if(!listduplabel.Contains(match.Value))
                                        {
                                            string sTemp = match.Value;
                                            XElement xXref = null;
                                            if(!string.IsNullOrEmpty(Elemname))
                                            {
                                                if (!string.IsNullOrEmpty(ElemAttrib))
                                                {
                                                    xXref = new XElement(Elemname, new XAttribute("country", ElemAttrib));
                                                }
                                                else
                                                {
                                                    xXref = new XElement(Elemname);
                                                }
                                                xXref.Value = sTemp;
                                                str = str.Replace(match.Value, xXref.ToString());
                                                listduplabel.Add(match.Value);
                                            }
                                        }
                                    }
                                }
                            });

                            str = Regex.Replace(str, @"(\<\/department\>)((\,)?(\s*)(and)?(\s*))(\<department\>)", "$2");
                            //str = Regex.Replace(str, @"\<\/institution\>(\,)?(\s*)\<institution\>", ", ");
                            //str = Regex.Replace(str, @"(\<\/([^<>]+?)\>)(\s+)(<([^<>]+?)>)", "$3$1$4");
                            str = Regex.Replace(str, "&(?!(amp\\;))", "&amp;");
                            XElement tempAff = XElement.Parse("<temp>" + str + "</temp>", LoadOptions.PreserveWhitespace);
                            if (xAff != null)
                            {
                                item.Value = string.Empty;
                                item.Add(tempAff.Nodes());
                                if (xSup != null)
                                {
                                    item.AddFirst(xSup);
                                }
                            }
                        }
                        else
                        {
                            //item.ReplaceWith(xOldEle);
                            if (xSup != null) item.AddFirst(xSup);
                        }
                        //if (xAff != null)
                        //{
                        //    var postcode = xAff.Descendants("postCode").FirstOrDefault();
                        //    var city = xAff.Descendants("settlement").FirstOrDefault();
                        //    if (postcode != null && city != null)
                        //    {
                        //        postcode.AddBeforeSelf(city);
                        //        city.Remove();
                        //    }
                        //}
                    }
                    RenameElement(ref xDoc, "//street", "street-address");
                    RenameElement(ref xDoc, "//addrLine", "street-address");
                    RenameElement(ref xDoc, "//region", "state-csu");
                    RenameElement(ref xDoc, "//settlement", "city");

                    CleanElement(ref xDoc, "//institution/city");
                    CleanElement(ref xDoc, "//institution/state-csu");
                    CleanElement(ref xDoc, "//institution/street-address");
                    CleanElement(ref xDoc, "//institution/postCode");
                    CleanElement(ref xDoc, "//institution/country");

                    CleanElement(ref xDoc, "//department/city");
                    CleanElement(ref xDoc, "//department/state-csu");
                    CleanElement(ref xDoc, "//department/street-address");
                    CleanElement(ref xDoc, "//department/postCode");
                    CleanElement(ref xDoc, "//department/country");

                    CleanElement(ref xDoc, "//country/city");
                    CleanElement(ref xDoc, "//country/state-csu");
                    CleanElement(ref xDoc, "//country/street-address");
                    CleanElement(ref xDoc, "//country/postCode");

                    CleanElement(ref xDoc, "//postCode/city");
                    CleanElement(ref xDoc, "//postCode/state-csu");
                    CleanElement(ref xDoc, "//postCode/street-address");
                    CleanElement(ref xDoc, "//postCode/country");

                    CleanElement(ref xDoc, "//street-address/city");
                    CleanElement(ref xDoc, "//street-address/state-csu");
                    CleanElement(ref xDoc, "//street-address/postCode");
                    CleanElement(ref xDoc, "//street-address/country");

                    CleanElement(ref xDoc, "//state-csu/city");
                    CleanElement(ref xDoc, "//state-csu/street-address");
                    CleanElement(ref xDoc, "//state-csu/postCode");
                    CleanElement(ref xDoc, "//state-csu/country"); 
                    
                    CleanElement(ref xDoc, "//city/state-csu");
                    CleanElement(ref xDoc, "//city/street-address");
                    CleanElement(ref xDoc, "//city/postCode");
                    CleanElement(ref xDoc, "//city/country");
                }
                foreach(XElement CountryaffTags in xDoc.XPathSelectElements("//affiliation").ToList())
                {
                    if (CountryaffTags.Elements("country").Count() > 1 && CountryaffTags.Elements("city").Count() == 0)
                    {
                        var countryElements = CountryaffTags.Elements("country").ToList();
                        XElement firstCountry = countryElements.First();
                        XElement newCity = new XElement("city", firstCountry.Value);
                        firstCountry.AddBeforeSelf(newCity);
                        firstCountry.Remove();
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error AffStu:" + ex.Message + tempaff + " Stackrace: " + ex.StackTrace);
            }
        }
        protected XDocument PostProcess(string xml, int empType, TableType tblType, CellAlign alignUsing, ExportXml.ColumnWidthType columnWidthTypeInColspec, XmlType xmlType)
        {
            XDocument doc = XDocument.Parse(this.CleanXML(xml, xmlType), LoadOptions.PreserveWhitespace);
            XNamespace mml = "http://www.w3.org/1998/Math/MathML";
            XmlNamespaceManager nsm = new XmlNamespaceManager(new NameTable());
            nsm.AddNamespace("mml", mml.NamespaceName);
            Console.WriteLine("xml prepocess started!");
            try
            {

                

                bool SpecialArticle = false;

                if (doc.XPathSelectElements("//p[@class='DocTitle_En']").Any())
                {
                    if(doc.XPathSelectElements("//p[@class='DocTitle_En']").Where(x => x.Value.Any() && x.Value != null &&!string.IsNullOrEmpty(x.Value) && Regex.IsMatch(x.Value, @"\b(Erratum|Review|Correction)(\s*)(Article)\b")).Count()>0)
                    {
                        SpecialArticle = true;
                    }
                }
                int sectstart = 20;

                //bool startsec = true;
                //int sectstart = 0;
                //int secstartPara = 0;
                //int paracont = 0;
                //int temparcount = 0;
                //foreach (XElement bodystartid in doc.XPathSelectElements("//p[@class]").Where(x => x.Attributes().Any() && x.Attributes("aid") != null && x.Attributes("aid").Any() && x.Attributes("aid").FirstOrDefault().Value != null && x.Attributes("aid").FirstOrDefault().Value.Any() && !string.IsNullOrEmpty(x.Attributes("aid").FirstOrDefault().Value)).ToList())
                //{
                //    paracont++;
                //    if (bodystartid.Attribute("class").Value == "sec1")
                //    {
                //        sectstart = int.Parse(bodystartid.Attribute("id").Value);
                //        break;
                //    }
                //    else if (bodystartid.Attribute("class").Value == "myPara")
                //    {
                //        temparcount++;
                //        if (temparcount == 1 && paracont == 0)
                //        {
                //            secstartPara = int.Parse(bodystartid.Attribute("id").Value);
                //        }
                //        sectstart = int.Parse(bodystartid.Attribute("id").Value);
                //        break;
                //    }
                //}
                //if (startsec && doc.XPathSelectElements("//p[@class='sec1']").Any())
                //{
                //    sectstart = int.Parse(doc.XPathSelectElements("//p[@class='sec1']").Where(x => x.Attributes().Any() && x.Attributes("aid") != null && x.Attributes("aid").Any() && x.Attributes("aid").FirstOrDefault().Value != null && x.Attributes("aid").FirstOrDefault().Value.Any() && !string.IsNullOrEmpty(x.Attributes("aid").FirstOrDefault().Value)).Attributes("aid").FirstOrDefault().Value);
                //    startsec = false;
                //}
                //if (startsec && doc.XPathSelectElements("//p[@class='myPara']").Any())
                //{
                //    sectstart = int.Parse(doc.XPathSelectElements("//p[@class='myPara']").Where(x => x.Attributes().Any() && x.Attributes("aid") != null && x.Attributes("aid").Any() && x.Attributes("aid").FirstOrDefault().Value != null && x.Attributes("aid").FirstOrDefault().Value.Any() && !string.IsNullOrEmpty(x.Attributes("aid").FirstOrDefault().Value)).Attributes("aid").FirstOrDefault().Value);
                //    startsec = false;
                //}

                //if(startsec)
                //{
                //    sectstart = 20;
                //}

                int GrapCount = doc.XPathSelectElements("//p[@class='sec1']|//p[@class='s1']|//p[@class='DocTitle_En']|//p[@class='Abstract_Head']|//p[@class='Abstract_Para']").ToList().Count();
                int totalParaCount = doc.XPathSelectElements("//p").ToList().Count();

                if (GrapCount > 0 && totalParaCount > 20)
                {
                    XElement firstsec = doc.XPathSelectElements("//p[@class='sec1']").ToList().FirstOrDefault();
                    if (firstsec != null)
                    {
                        string reg = @"(Running_Author|Running_Title|Running_Head|DocTitle_En)";
                        XNode node = firstsec.PreviousNode;
                        while (node != null && node.NodeType == XmlNodeType.Element)
                        {
                            if (((XElement)node).HasAttributes && ((XElement)node).Attribute("class") != null && Regex.IsMatch(((XElement)node).Attribute("class").Value, reg))
                                break; 
                            if (((XElement)node).HasAttributes && ((XElement)node).Attributes("aid").Any() && ((XElement)node).Attribute("aid") != null && int.Parse(((XElement)node).Attribute("aid").Value)==1)
                                break; 
                            if (((XElement)node).Descendants().Any() && ((XElement)node).Descendants("graphic").Any() && ((XElement)node).Descendants("graphic").FirstOrDefault().Value == "Display Image")
                                ((XElement)node).SetAttributeValue("class", "Synopsis_Para");
                            node = node.PreviousNode;
                        }
                    }
                }

                if (doc.XPathSelectElements("//p[@class='Reference_Head']").Where(x => x.Value.Any() && x.Value != null && !string.IsNullOrEmpty(x.Value) && Regex.IsMatch(x.Value, @"^(\s*)(\(|\[)?(\s*)(\d+|\W)?(\.)?(\s*)Key(\s*)reference(s)?$", RegexOptions.IgnoreCase)).ToList().Count() > 0)
                {
                    XElement firstelement = doc.XPathSelectElements("//p[@class='Reference_Head']").Where(x => x.Value.Any() && x.Value != null && !string.IsNullOrEmpty(x.Value) && Regex.IsMatch(x.Value, @"^(\s*)(\(|\[)?(\s*)(\d+|\W)?(\.)?(\s*)Key(\s*)reference(s)?$", RegexOptions.IgnoreCase)).ToList().FirstOrDefault();
                    if (firstelement != null)
                    {
                        firstelement.SetAttributeValue("class", "sec1");
                        firstelement.SetAttributeValue("style", "sec1");
                        string reg = @"(Reference_Head|Acknowledgement_Para|s1|sec1)";
                        XNode node = firstelement.NextNode;
                        while (node != null && node.NodeType == XmlNodeType.Element)
                        {
                            if (((XElement)node).HasAttributes && ((XElement)node).Attribute("class") != null && Regex.IsMatch(((XElement)node).Attribute("class").Value, reg))
                            {
                                break;
                            }
                            if (((XElement)node).HasAttributes && ((XElement)node).Attribute("class") != null && ((XElement)node).Attribute("class").Value == "Reference")
                            {
                                ((XElement)node).SetAttributeValue("class", "myPara");
                                ((XElement)node).SetAttributeValue("style", "myPara");
                            }
                            node = node.NextNode;
                        }
                    }
                }

                int totpar = int.Parse(doc.XPathSelectElements("//p").Where(x => x.Attributes().Any() && x.Attributes("aid") != null && x.Attributes("aid").Any() && x.Attribute("aid").Value != null && x.Attribute("aid").Value.Any() && !string.IsNullOrEmpty(x.Attribute("aid").Value)).Attributes("aid").LastOrDefault().Value);

                int refvalt = 0;

                if(doc.XPathSelectElements("//p").Where(x => x.Value.Any() && x.Value != null && !string.IsNullOrEmpty(x.Value) && Regex.IsMatch(x.Value, @"^https\:\/\/pubs\.acs\.org\/doi\/", RegexOptions.IgnoreCase)).ToList().Count==1)
                {
                    foreach (XElement fronttext in doc.XPathSelectElements("//p").Where(x => x.Value.Any() && x.Value != null && !string.IsNullOrEmpty(x.Value) && Regex.IsMatch(x.Value, @"^https\:\/\/pubs\.acs\.org\/doi\/", RegexOptions.IgnoreCase) && int.Parse(x.Attribute("aid").Value) < 5).ToList())
                    {
                        fronttext.SetAttributeValue("class", "Erratum_Para");
                        fronttext.SetAttributeValue("style", "Erratum_Para");
                        string tempfronttext = fronttext.Value.Trim();
                        string tempText = ReferenceStructure(fronttext.Value.Trim());
                        if(!string.IsNullOrEmpty(tempText))
                        {
                            var checktempText = XElement.Parse(tempText, LoadOptions.PreserveWhitespace);
                            foreach (XElement ele in checktempText.Descendants("x").ToList())
                            {
                                if (ele.Value != null)
                                {
                                    if (ele.Value.Any() && !string.IsNullOrEmpty(ele.Value))
                                    {
                                        ele.AddAfterSelf(ele.Nodes());
                                    }
                                    else if (string.IsNullOrEmpty(ele.Value))
                                    {
                                        ele.AddAfterSelf(new XText(" "));
                                    }
                                    ele.Remove();
                                }
                            }
                            if (fronttext.Value == checktempText.Value)
                            {
                                fronttext.Value = string.Empty;
                                fronttext.Add(checktempText.Descendants("citation").Nodes());
                            }
                        }
                        break;
                    }
                }

                XElement FtRefHead = doc.XPathSelectElements("//p[@class='Reference_Head']").FirstOrDefault();
                XElement FirstRef = doc.XPathSelectElements("//p[@class='Reference']").FirstOrDefault();
                if (FtRefHead == null && FirstRef != null)
                {
                    List<XElement> MissRefHead = doc.XPathSelectElements("//p").Where(x => x.Value.Any() && x.Value != null && !string.IsNullOrEmpty(x.Value) && Regex.IsMatch(x.Value, @"^(\s*)(\(|\[)?(\s*)(\d+|\W)?(\.)?(\s*)(Reference)(s)?(\.|\;|\:)?(\s*)(\)|\])?(\s*)$", RegexOptions.IgnoreCase)).ToList();
                    bool Refhhead = false;
                    foreach (var sinRef in MissRefHead)
                    {
                        if (sinRef.Parent != null && sinRef.Parent.Name.LocalName == "article")
                        {
                            Refhhead = false;
                            ++refvalt;
                        }
                    }
                    if (!Refhhead && refvalt == 0)
                    {
                        FirstRef.AddBeforeSelf(new XElement("p", new XAttribute("class", "Reference_Head"), new XAttribute("aid", ++totpar), "References"));
                    }
                }

                int RefStart = 0;
                int RefParEnd = 0;
                if (doc.XPathSelectElements("//p[@class='Reference_Head']").Any())
                {
                    RefStart = int.Parse(doc.XPathSelectElements("//p[@class='Reference_Head']").Where(x => x.Attributes().Any() && x.Attributes("aid") != null && x.Attributes("aid").Any() && x.Attribute("aid").Value != null && x.Attribute("aid").Value.Any() && !string.IsNullOrEmpty(x.Attribute("aid").Value)).Attributes("aid").FirstOrDefault().Value);
                }
                if (doc.XPathSelectElements("//p[@class='Reference']").Any())
                {
                    RefParEnd = int.Parse(doc.XPathSelectElements("//p[@class='Reference']").Where(x => x.Attributes().Any() && x.Attributes("aid") != null && x.Attributes("aid").Any() && x.Attribute("aid").Value != null && x.Attribute("aid").Value.Any() && !string.IsNullOrEmpty(x.Attribute("aid").Value)).Attributes("aid").LastOrDefault().Value);
                }
                if (RefParEnd == 0 && RefStart > 0)
                {
                    RefParEnd = RefStart;
                }

                if (RefParEnd > 0)
                {
                    string FindTitleinEnd = string.Empty;
                    if (doc.XPathSelectElements("//p[@class='DocTitle_En']").Count()>0)
                    {
                        FindTitleinEnd = Regex.Replace(doc.XPathSelectElements("//p[@class='DocTitle_En']").FirstOrDefault().Value.ToLower(), @"(\.|\,|\;|\:|−|-|–|\u2013|\u2212|\u002D|\s+|\(|\)|\[|\])", "", RegexOptions.IgnoreCase);
                    }
                    string FindAuthinEnd = string.Empty;
                    if (doc.XPathSelectElements("//p[@class='Authors']").Count() > 0)
                    {
                        FindAuthinEnd = Regex.Replace(doc.XPathSelectElements("//p[@class='Authors']").FirstOrDefault().Value.ToLower(), @"(\.|\,|\;|\:|−|-|–|\u2013|\u2212|\u002D|\s+|\(|\)|\[|\])", "", RegexOptions.IgnoreCase);
                    }
                    if (doc.XPathSelectElements("//p[@class='s1']|//p[@class='sec1']|//p[@class='DocTitle_En']|//p[@class='Authors']").Where(x => x.Attributes().Any() && x.Attributes("aid") != null && x.Attributes("aid").Any() && x.Attribute("aid").Value != null && x.Attribute("aid").Value.Any() && !string.IsNullOrEmpty(x.Attribute("aid").Value) && int.Parse(x.Attribute("aid").Value) > RefParEnd).ToList().Count() > 0)
                    {
                        foreach (XElement Atxele in doc.XPathSelectElements("//p[@class='s1']|//p[@class='sec1']|//p[@class='DocTitle_En']|//p[@class='Authors']").Where(x => x.Attributes().Any() && x.Attributes("aid") != null && x.Attributes("aid").Any() && x.Attribute("aid").Value != null && x.Attribute("aid").Value.Any() && !string.IsNullOrEmpty(x.Attribute("aid").Value) && int.Parse(x.Attribute("aid").Value) > RefParEnd).ToList())
                        {
                            if (Atxele.Attributes().Any() && Atxele.Attributes("style").Any() && Atxele.Attributes("style") != null && Atxele.Attributes("class").Any() && Atxele.Attributes("class") != null)
                            {
                                string tempcheck = Regex.Replace(Atxele.Value.ToLower(), @"(\.|\,|\;|\:|−|-|–|\u2013|\u2212|\u002D|\s+|\(|\)|\[|\])", "", RegexOptions.IgnoreCase);
                                if (tempcheck == FindTitleinEnd || tempcheck == FindAuthinEnd)
                                {
                                    Atxele.ReplaceWith(new XElement("x", Atxele.Nodes()));
                                }
                                else
                                {
                                    Atxele.SetAttributeValue("class", "Synopsis_Head");
                                    Atxele.SetAttributeValue("style", "Synopsis_Head");
                                }
                            }
                        }
                    }

                    if (doc.XPathSelectElements("//p").Where(x => x.Attributes().Any() && x.Attributes("aid") != null && x.Attributes("aid").Any() && x.Attribute("aid").Value != null && x.Attribute("aid").Value.Any() && !string.IsNullOrEmpty(x.Attribute("aid").Value) && int.Parse(x.Attribute("aid").Value) > RefParEnd).ToList().Count() <= 5)
                    {
                        foreach (XElement Atxele in doc.XPathSelectElements("//p").Where(x => x.Attributes().Any() && x.Attributes("aid") != null && x.Attributes("aid").Any() && x.Attribute("aid").Value != null && x.Attribute("aid").Value.Any() && !string.IsNullOrEmpty(x.Attribute("aid").Value) && int.Parse(x.Attribute("aid").Value) > RefParEnd).ToList())
                        {
                            string tempcheck = Regex.Replace(Atxele.Value.ToLower(), @"(\.|\,|\;|\:|−|-|–|\u2013|\u2212|\u002D|\s+|\(|\)|\[|\])", "", RegexOptions.IgnoreCase);
                            XAttribute attClass = null;
                            XAttribute attStyle = null;
                            int xfind = 0;
                            if (Atxele.Attributes().Any() && Atxele.Attributes("style").Any() && Atxele.Attributes("style") != null && Atxele.Attributes("class").Any() && Atxele.Attributes("class") != null && Atxele.Attribute("class").Value != null && Atxele.Attribute("class").Value.Any() && !Regex.IsMatch(Atxele.Attribute("class").Value, @"(caption)", RegexOptions.IgnoreCase))
                            {
                                attClass = Atxele.Attribute("class");
                                attStyle = Atxele.Attribute("style");
                                if (xfind == 0 && attClass != null && attClass.Value.Any() && attClass.Value != null && !string.IsNullOrEmpty(attClass.Value) && Regex.IsMatch(attClass.Value, @"(Authors|DocTitle_En|Running_Head|Affiliation)", RegexOptions.IgnoreCase))
                                {
                                    if (this._client.ToUpper() == "ACS")// || this._client.ToUpper() == "JATS14"
                                    {
                                        Atxele.ReplaceWith(new XElement("x", Atxele.Nodes()));
                                        xfind++;
                                    }
                                    else
                                    {
                                        if (tempcheck == FindTitleinEnd || tempcheck == FindAuthinEnd)
                                        {
                                            Atxele.ReplaceWith(new XElement("x", Atxele.Nodes()));
                                        }
                                        else
                                        {
                                            Atxele.SetAttributeValue("class", "myBPara");
                                            Atxele.SetAttributeValue("style", "myBPara");
                                            xfind++;
                                        }
                                    }
                                }
                                if (xfind== 0 && attClass != null && attClass.Value.Any() && attClass.Value != null && !string.IsNullOrEmpty(attClass.Value) && !Regex.IsMatch(attClass.Value, @"(Authors|DocTitle_En|Running_Head|Affiliation)", RegexOptions.IgnoreCase))
                                {
                                    if (tempcheck == FindTitleinEnd || tempcheck == FindAuthinEnd)
                                    {
                                        Atxele.ReplaceWith(new XElement("x", Atxele.Nodes()));
                                    }
                                    else
                                    {
                                        Atxele.SetAttributeValue("class", "Synopsis_Para");
                                        Atxele.SetAttributeValue("style", "Synopsis_Para");
                                    }
                                }
                            }
                        }
                    }
                }


                //malignmark

                foreach (XElement malig in doc.XPathSelectElements("//malignmark").ToList())
                {
                    if (malig.Value != null && string.IsNullOrEmpty(malig.Value))
                    {
                        malig.Name = "mtext";
                        malig.Value = "&";
                    }
                }

                foreach (XElement unequat in doc.XPathSelectElements("//p[@class='Normal']").ToList())
                {
                    var tags = unequat.Elements().ToList();
                    if (tags.Count > 0 && unequat.ToString().Contains("<ACPMML>"))
                    {
                        if (unequat.Attributes().Any() && unequat.Attributes("style").Any() && unequat.Attributes("style") != null && unequat.Attributes("class").Any() && unequat.Attributes("class") != null)
                        {
                            unequat.SetAttributeValue("class", "Omath_With_No");
                            unequat.SetAttributeValue("style", "Omath_With_No");
                        }
                    }
                }

                foreach (XElement dispele in doc.XPathSelectElements("//p").Where(x => x.Value.Any() && x.Value != null && Regex.IsMatch(x.ToString(), @"<p([^<>]+?)>((\r)?\n)?(\s*)(\t)?(\s*)<ACPMML>") && x.Attributes().Any() && x.Attribute("class").Value != null && (x.Attribute("class").Value == "myPara" || x.Attribute("class").Value == "Para Continue")).ToList())
                {
                    if (dispele.Nodes().Count() == 2)
                    {
                        string findval = "";
                        Regex reg = new Regex(@"^(\s*)(\t)?(\s*)(\.|\,|\;|\;)?(\s*)(Eq(uatio)?(n)?(\.)?)?(\s*)(\(|\[|\{)?(\s*)(Eq(uatio)?(n)?(\.)?)?(\s*)(\d+)(\s*)(\)|\]|\})?(\s*)(\.|\,|\;|\;)?(\s*)(\t)?(\s*)$");
                        Regex reg1 = new Regex(@"(\s*)(\t)?(\s*)(\.|\,|\;|\;)?(\s*)(Eq(uatio)?(n)?(\.)?)?(\s*)(\(|\[|\{)?(\s*)(Eq(uatio)?(n)?(\.)?)?(\s*)(\d+)(\s*)(\)|\]|\})?(\s*)(\.|\,|\;|\;)?(\s*)(\t)?(\s*)$");
                        if (string.IsNullOrEmpty(findval) && dispele.Nodes().FirstOrDefault().NodeType == XmlNodeType.Text)
                        {
                            findval = dispele.Nodes().FirstOrDefault().ToString();
                        }
                        if (string.IsNullOrEmpty(findval) && dispele.Nodes().LastOrDefault().NodeType == XmlNodeType.Text)
                        {
                            findval = dispele.Nodes().LastOrDefault().ToString();
                        }
                        Match unlabel = reg.Match(findval);
                        Match unlabelx = reg1.Match(findval);
                        if (unlabel.Success || unlabelx.Success)
                        {
                            dispele.SetAttributeValue("class", "Omath_With_No");
                            dispele.SetAttributeValue("style", "Omath_With_No");
                        }
                    }
                    if (dispele.Nodes().Count() == 1)
                    {
                        dispele.SetAttributeValue("class", "Omath_Without_No");
                        dispele.SetAttributeValue("style", "Omath_Without_No");
                    }
                }


                foreach (XElement dispele in doc.XPathSelectElements("//p[@class='Omath_With_No']|//p[@class='Omath_Without_No']").Where(x => x.Value.Any() && x.Value != null && x.Attributes().Any()).ToList())
                {
                    if (dispele.Descendants("ACPMML").Count() > 2)
                    {
                        dispele.SetAttributeValue("class", "myPara");
                        dispele.SetAttributeValue("style", "myPara");
                    }
                }

                foreach (XElement dispele in doc.XPathSelectElements("//p[@class='Omath_With_No']|//p[@class='Omath_Without_No']").Where(x => x.Value.Any() && x.Value != null && x.Attributes().Any()).ToList())
                {
                    if (dispele.Descendants("ACPMML").Count() > 0 && dispele.Nodes().Count() >3)
                    {
                        if (Regex.IsMatch(dispele.Value.ToLower(),"^(the|and|where|is|was|to)"))
                        {
                            dispele.SetAttributeValue("class", "myPara");
                            dispele.SetAttributeValue("style", "myPara");
                        }
                    }
                }                

                foreach (XElement xele in doc.XPathSelectElements("//p").Where(x => x.Value.Any() && x.Value != null && !string.IsNullOrEmpty(x.Value) && Regex.IsMatch(x.Value, @"^([_|\-|\+|\*|]+)$")).ToList())
                {
                    if (xele.Parent != null && xele.Parent.Name.LocalName == "article")
                    {
                        xele.ReplaceWith(new XElement("x", xele.Nodes()));
                    }
                }

                foreach (XElement xele in doc.XPathSelectElements("//p[@style='myPara']").Where(x => x.Value.Any() && x.Value != null && !string.IsNullOrEmpty(x.Value) && Regex.IsMatch(x.Value, @"^(\s*)(\(|\[)?(\s*)(\d+|\W)?(\.)?(\s*)(Table(\s*)of(\s*)Content(s)?|(\()?TOC(\))?(\s*)Graphic)") && x.Value.Length>50).ToList())
                {
                    xele.SetAttributeValue("class", "Synopsis_Para");
                    xele.SetAttributeValue("style", "Synopsis_Para");
                }

                foreach (XElement xele in doc.XPathSelectElements("//p[@style='CONCLUSION']|//p[@style='EXPERIMENTAL_SECTION']").ToList())
                {
                    xele.SetAttributeValue("class", "sec1");
                    xele.SetAttributeValue("style", "sec1");
                }

                foreach(XElement xselabel in doc.XPathSelectElements("//p[contains(@style,'sec')]/label").ToList())
                {
                    string labval = string.Empty;
                    string seclevel = string.Empty;
                    if (xselabel!=null && xselabel.Value.Any() && xselabel.Value!=null && !string.IsNullOrEmpty(xselabel.Value))
                    {
                        labval = xselabel.Value.Trim().TrimEnd('.');
                    }
                    if (!string.IsNullOrEmpty(labval))
                    {
                        if(Regex.IsMatch(labval,@"\."))
                        {
                            seclevel = (Regex.Matches(labval, @"\.").Count + 1).ToString();
                        }
                        else
                        {
                            seclevel = "1";
                        }
                    }
                    if(!string.IsNullOrEmpty(seclevel))
                    {
                        if(xselabel.Parent.Attribute("style").Value!="sec"+seclevel)
                        {
                            xselabel.Parent.SetAttributeValue("class", "sec" + seclevel);
                            xselabel.Parent.SetAttributeValue("style", "sec" + seclevel);
                        }
                    }
                }

                foreach (XElement affTag in doc.XPathSelectElements("//p[@class='ABSTRACT_Head']").ToList())
                {
                    affTag.SetAttributeValue("class", "Abstract_Head");
                    affTag.SetAttributeValue("style", "Abstract_Head");
                }


                foreach (XElement AbsHead in doc.XPathSelectElements("//p[@class='Abstract_Head']").Where(x => x.Value.Any() && x.Value != null && !string.IsNullOrEmpty(x.Value) && Regex.IsMatch(x.Value, @"Abstract", RegexOptions.IgnoreCase) && Regex.IsMatch(x.Value, "(Introduction|Background|Methods|Results|Conclusions)", RegexOptions.IgnoreCase)).ToList())
                {
                    XNode AbsNextnode = null;
                    if (AbsHead != null && AbsHead.NextNode != null)
                    {
                        AbsNextnode = AbsHead.NextNode;
                        if (AbsNextnode.NodeType == XmlNodeType.Element)
                        {
                            XElement AbsEle = AbsNextnode as XElement;
                            if (AbsEle.Attributes().Any() && AbsEle.Attributes("class").Any() && AbsEle.Attributes("class") != null && AbsEle.Attributes("class").FirstOrDefault().Value.Any() && AbsEle.Attributes("class").FirstOrDefault().Value !=null && AbsEle.Attributes("class").FirstOrDefault().Value == "Abstract_Sec")
                            {
                                string AbsSectval = Regex.Replace(AbsHead.Value, "Abstract", "", RegexOptions.IgnoreCase);
                                AbsHead.Value = "Abstract";
                                XElement AbssecHead = new XElement("p", new XAttribute("style", "Abstract_Sec"), new XAttribute("class", "Abstract_Sec"), AbsSectval);
                                AbsHead.AddAfterSelf(AbssecHead);
                                AbsEle.SetAttributeValue("class", "Abstract_Para");
                                AbsEle.SetAttributeValue("style", "Abstract_Para");
                            }
                        }
                    }
                }



                bool TrueSecl = false;
                string tocpattern = @"^((TOC|Graphical(s)?|Topic)(\s*)(of)?(\s*)(Art|Abstract|Graphic(al)?)?(s)?(\s*)(\()?(For(\s*)Table(\s*)of(\s*)Content(s)?(\s*)Only)?(\))?|(\()?(For)?(\s*)Table(\s*)of(\s*)Content(s)?(\s*)(\/)?(\(Toc\))?(\s*)(use)?(\s*)(Art(\s*)or(\s*)Graphic(al)?|ONLY|Art|Graphic(al)?)?(s)?(\s*)(Abstract)?(\))?(\s*)|Toc|Graphic(al)?(s)?|For(\s*)TOC(\s*)use(\s*)only)(:)?";

                if (doc.XPathSelectElements("//p").Where(x => x.Attributes().Any() && x.Attribute("class") != null && x.Attribute("class").Value != null && x.Attribute("class").Value == "Abstract_Head").Count() == 0)
                {
                    XElement Abselement = doc.XPathSelectElements("//p").Where(x => x.Attributes().Any() && x.Attribute("class") != null && x.Attribute("class").Value == "Abstract_Para").FirstOrDefault();
                    if (Abselement != null)
                    {
                        Abselement.AddBeforeSelf(new XElement("p", new XAttribute("class", "Abstract_Head"), "Abstract"));
                    }
                }

                foreach (XElement Atxele in doc.XPathSelectElements("//p").Where(a => a.Value != null && !string.IsNullOrEmpty(a.Value) && Regex.IsMatch(a.Value, @"^(\s*)(\(|\[)?(\s*)(\*|\d+)?(\s*)(Corresponding(\s*)Author(s)?|E(\-)?mail)(\s*)(\.|\;|\:)?(\s*)(\)|\])?(\s*)", RegexOptions.IgnoreCase)).ToList())
                {
                    if (Atxele.Attributes().Any() && Atxele.Attributes("style").Any() && Atxele.Attributes("style") != null && Atxele.Attributes("class").Any() && Atxele.Attributes("class") != null)
                    {
                        Atxele.SetAttributeValue("class", "Corresponding_Author");
                        Atxele.SetAttributeValue("style", "Corresponding_Author");
                    }
                }

                foreach (XElement Atxele in doc.XPathSelectElements("//FootnoteText/p").Where(a => a.Value != null && !string.IsNullOrEmpty(a.Value) && Regex.IsMatch(a.Value, @"^(\s*)(\(|\[)?(\s*)(\*|\d+)?(\.)?(\s*)(Corresponding(\s*)Author(s)?|E(\-)?mail)\s*(\.|\:)?(\s*)", RegexOptions.IgnoreCase)).ToList())//nivetha
                {
                    if (Atxele.Attributes().Any() && Atxele.Attributes("style").Any() && Atxele.Attributes("style") != null && Atxele.Attributes("class").Any() && Atxele.Attributes("class") != null)
                    {
                        Atxele.SetAttributeValue("class", "Corresponding_Author");
                        Atxele.SetAttributeValue("style", "Corresponding_Author");
                    }
                    doc.XPathSelectElements("//article").LastOrDefault().Add(Atxele);
                    Atxele.Remove();
                }

                foreach (XElement unxele in this._doc.XPathSelectElements("//FootnoteText").ToList())
                {
                    foreach (XElement Autele in unxele.Elements())
                    {
                        Autele.Name = "x";
                    }
                    unxele.Remove();
                }

                bool Authvariable = false;
                foreach (XElement Atxele in doc.XPathSelectElements("//p[@class='Authors']").Where(e => e.Attributes("aid").Any() && int.Parse(e.Attribute("aid").Value) < sectstart).Reverse())
                {
                    Authvariable = true;
                }

                bool Affvariable = false;
                int affattrval = 0;
                foreach (XElement affTag in doc.XPathSelectElements("//p[@class='Affiliation']").Where(e => e.Attributes("aid").Any() && int.Parse(e.Attribute("aid").Value) < sectstart).Reverse())
                {
                    Affvariable = true;
                    affattrval = int.Parse(affTag.Attribute("aid").Value);
                }


                foreach (XElement Atxele in doc.XPathSelectElements("//p[@class='Authors']").Where(e => e.Attributes("aid").Any() && int.Parse(e.Attribute("aid").Value) > sectstart).Reverse())
                {
                    if (Authvariable)
                    {
                        Atxele.SetAttributeValue("class", "myPara");
                        Atxele.SetAttributeValue("style", "myPara");
                    }
                }

                bool Corrvariable = false;
                foreach (XElement Atxele in doc.XPathSelectElements("//p[@class='Corresponding_Author']|//p[@class='Contact_Information_Para']|//p[@class='Corresponding_Email']").Where(e => e.Attributes("aid").Any() && int.Parse(e.Attribute("aid").Value) < sectstart).Reverse())
                {
                    Corrvariable = true;
                    if (Atxele != null)
                    {
                        Atxele.SetAttributeValue("class", "Corresponding_Author");
                        Atxele.SetAttributeValue("style", "Corresponding_Author");
                    }
                }

                int Corattval = 0;
                foreach (XElement Atxele in doc.XPathSelectElements("//p[@class='Corresponding_Author']|//p[@class='Contact_Information_Para']").ToList())
                {
                    Corattval = int.Parse(Atxele.Attribute("aid").Value);
                    if (Corrvariable && Affvariable && Corattval > affattrval)
                    {
                        XElement Nextaffnod = Atxele.NextNode as XElement;

                        while (Nextaffnod != null && Nextaffnod.NodeType == XmlNodeType.Element)
                        {
                            XElement xtemp = Nextaffnod.NextNode as XElement;
                            if (Nextaffnod.Attributes().Any() && Nextaffnod.Attributes("class").Any() && Nextaffnod.Attributes("class") != null && Nextaffnod.Attributes("style").Any() && Nextaffnod.Attributes("style") != null && Nextaffnod.Attribute("class").Value == "Affiliation")
                            {
                                Nextaffnod.SetAttributeValue("class", "Contact_Information_Para");
                                Nextaffnod.SetAttributeValue("style", "Contact_Information_Para");
                            }
                            if (Nextaffnod.Attributes().Any() && Nextaffnod.Attributes("class").Any() && Nextaffnod.Attributes("class") != null && Nextaffnod.Attributes("style").Any() && Nextaffnod.Attributes("style") != null && Regex.IsMatch(Nextaffnod.Attribute("class").Value, @"(myPara|s\d+|S\d+|sec\\d+|Abstract_(Head|Para)|Keyword|(Table|Figure)_Caption)", RegexOptions.IgnoreCase))
                            {
                                break;
                            }
                            Nextaffnod = xtemp;
                        }
                    }
                }

                foreach (XElement Atxele in doc.XPathSelectElements("//p[@class='Corresponding_Author']|//p[@class='Contact_Information_Para']").Where(e => e.Attributes("aid").Any() && int.Parse(e.Attribute("aid").Value) > sectstart).Reverse())
                {
                    if (Corrvariable || SpecialArticle)
                    {
                        if (Atxele != null && Atxele.Attributes("class").FirstOrDefault().Value == "Corresponding_Author")
                        {
                            Atxele.SetAttributeValue("class", "s1");
                            Atxele.SetAttributeValue("style", "S1");
                        }
                        else
                        {
                            Atxele.SetAttributeValue("class", "myPara");
                            Atxele.SetAttributeValue("style", "myPara");
                        }
                    }
                }

                foreach (XElement Atxele in doc.XPathSelectElements("//p[@class='Corresponding_Author']|//p[@class='Contact_Information_Para']").ToList())
                {
                    if (!Corrvariable && Affvariable)
                    {
                        XElement Nextaffnod = Atxele.NextNode as XElement;

                        while (Nextaffnod != null && Nextaffnod.NodeType == XmlNodeType.Element)
                        {
                            XElement xtemp = Nextaffnod.NextNode as XElement;
                            if (Nextaffnod.Attributes().Any() && Nextaffnod.Attributes("class").Any() && Nextaffnod.Attributes("class") != null && Nextaffnod.Attributes("style").Any() && Nextaffnod.Attributes("style") != null && Nextaffnod.Attribute("class").Value == "Affiliation" && Regex.IsMatch(Nextaffnod.Value, @"^(\s*)\u002A"))
                            {
                                Nextaffnod.SetAttributeValue("class", "Contact_Information_Para");
                                Nextaffnod.SetAttributeValue("style", "Contact_Information_Para");
                            }
                            if (Nextaffnod.Attributes().Any() && Nextaffnod.Attributes("class").Any() && Nextaffnod.Attributes("class") != null && Nextaffnod.Attributes("style").Any() && Nextaffnod.Attributes("style") != null && Regex.IsMatch(Nextaffnod.Attribute("class").Value, @"(myPara|s\d+|sec\d+|(Acknowledgement|Abstract|Abbreviation|Reference)_(Head|Para)|Keyword|(Table|Figure)_Caption|Reference)", RegexOptions.IgnoreCase))
                            {
                                break;
                            }
                            Nextaffnod = xtemp;
                        }
                    }
                }

                foreach (XElement Atxele in doc.XPathSelectElements("//p[@class='Affiliation']").Where(e => e.Attributes("aid").Any() && int.Parse(e.Attribute("aid").Value) > sectstart).Reverse())
                {
                    if (Affvariable)
                    {
                        Atxele.SetAttributeValue("class", "myPara");
                        Atxele.SetAttributeValue("style", "myPara");
                    }
                }

                bool Keyvariable = false;
                foreach (XElement keyTag in doc.XPathSelectElements("//p[@class='Keyword_Head']|//p[@class='Keyword']").Where(e => e.Attributes("aid").Any() && e.Attribute("aid").Value != null && int.Parse(e.Attribute("aid").Value) < sectstart).Reverse())
                {
                    Keyvariable = true;
                }

                foreach (XElement Atxele in doc.XPathSelectElements("//p[@class='Keyword_Head']|//p[@class='Keyword']").Where(e => e.Attributes("aid").Any() && e.Attribute("aid").Value != null && int.Parse(e.Attribute("aid").Value) > sectstart).Reverse())
                {
                    if (Keyvariable)
                    {
                        if (Atxele != null && Atxele.Attributes("class").FirstOrDefault().Value == "Keyword_Head")
                        {
                            Atxele.SetAttributeValue("class", "s1");
                            Atxele.SetAttributeValue("style", "S1");
                        }
                        else
                        {
                            Atxele.SetAttributeValue("class", "myPara");
                            Atxele.SetAttributeValue("style", "myPara");
                        }
                    }
                }

                foreach (XElement Atxele in doc.XPathSelectElements("//p[@class='Reference']").Where(e => e.Attributes("aid").Any() && e.Attribute("aid").Value != null && int.Parse(e.Attribute("aid").Value) < RefStart).Reverse())
                {
                    Atxele.SetAttributeValue("class", "myPara");
                    Atxele.SetAttributeValue("style", "myPara");
                }

                /* below loop created to change unwanted affiliations to myPara style when it is presented in backmatter by Saravanan on 08 Jan 2025 */

                foreach (XElement coremail in doc.XPathSelectElements("//p[@class='Author_Contribution']|//p[@class='Data_Availability']|//p[@class='Supporting_Information_head']|//p[@class='Authorbiography_Head']").ToList())//
                {
                    if (coremail.Attributes("style") != null && coremail.Attributes("style").Any() && int.Parse(coremail.Attribute("aid").Value) > sectstart)
                    {
                        coremail.Attributes("class").FirstOrDefault().Value = "s1";
                        coremail.Attributes("style").FirstOrDefault().Value = "S1";
                    }
                }

                foreach (XElement Figcap in doc.XPathSelectElements("//p[@class='Figure_Caption']").Where(fs => fs.Value.Any() && !string.IsNullOrEmpty(fs.Value) && Regex.IsMatch(fs.Value, @"^(\r)?(\n)")).ToList())
                {
                    XElement NewPara = new XElement("p", new XAttribute("style", "Figure_Caption"), new XAttribute("class", "Figure_Caption"));
                    var temp = Regex.Replace(Regex.Replace(Figcap.ToString(), @"\<\/p\>", ""), @"\<p.*?\>", "");
                    temp = Regex.Replace(temp, @"^(\r)?\n", "", RegexOptions.Singleline);
                    XElement xele = XElement.Parse("<temp>" + temp + "</temp>");
                    Figcap.Value = string.Empty;
                    Figcap.Add(xele.Nodes());
                }

                foreach (XElement Figcap in doc.XPathSelectElements("//p[@class='Figure_Caption']").Where(f => f.Value.Any() && !string.IsNullOrEmpty(f.Value) && f.Value != null && !Regex.IsMatch(f.Value, @"^(\n)?^(\s*)(\(|\[)?(\s*)(\d+|\W)?(\.)?(\s*)(T(ab|AB)|F(ig|IG)|S(ch|CH)|G(rap|RAP)|B(ox|OX)|C(hart|HART))(\.)?(le|hic|ure|eme|LE|HIC|URE|EME)?(\s*)(\.)?(\s*)\d+")).ToList())
                {
                    if (Figcap.Attributes("style") != null && Figcap.Attributes("style").Any())
                    {
                        XNode Pnode = Figcap.PreviousNode;
                        string PAttrval = null;
                        if (Pnode != null)
                        {
                            if (Pnode.NodeType == XmlNodeType.Element)
                            {
                                XElement Psibling = Pnode as XElement;
                                if (Psibling.Attributes("class").Any())
                                {
                                    PAttrval = Psibling.Attribute("class").Value;
                                }
                            }
                        }
                        if (PAttrval == "Figure_Caption" || PAttrval == "Figure_Footnote")
                        {
                            Figcap.Attributes("class").FirstOrDefault().Value = "Figure_Footnote";
                            Figcap.Attributes("style").FirstOrDefault().Value = "Figure_Footnote";
                        }
                        //else
                        //{
                        //    Figcap.Attributes("class").FirstOrDefault().Value = "attrib";
                        //    Figcap.Attributes("style").FirstOrDefault().Value = "attrib";
                        //}
                    }
                }

                foreach (XElement FigprevImag in doc.XPathSelectElements("//p[@style='Figure_Caption']").ToList())
                {
                    XNode PreviousNode = FigprevImag.PreviousNode;
                    XNode NextNode = FigprevImag.NextNode;
                    if (PreviousNode != null && PreviousNode.NodeType == XmlNodeType.Element && ((XElement)PreviousNode).Descendants("graphic").Any() && ((XElement)PreviousNode).Descendants("graphic").FirstOrDefault().Value == "Display Image")
                    {
                        while (PreviousNode != null && PreviousNode.NodeType == XmlNodeType.Element)
                        {
                            XNode tempPreviousNode = PreviousNode.PreviousNode;
                            if (PreviousNode != null && PreviousNode.NodeType == XmlNodeType.Element && ((XElement)PreviousNode).Descendants("graphic").Any() && ((XElement)PreviousNode).Descendants("graphic").FirstOrDefault().Value == "Display Image")
                            {
                                PreviousNode.Remove();
                            }
                            else
                            {
                                break;
                            }
                            PreviousNode = tempPreviousNode;
                        }
                    }
                    else if (NextNode != null && NextNode.NodeType == XmlNodeType.Element && ((XElement)NextNode).Descendants("graphic").Any() && ((XElement)NextNode).Descendants("graphic").FirstOrDefault().Value == "Display Image")
                    {
                        while (NextNode != null && NextNode.NodeType == XmlNodeType.Element)
                        {
                            XNode tempNextNode = NextNode.PreviousNode;
                            if (NextNode != null && NextNode.NodeType == XmlNodeType.Element && ((XElement)NextNode).Descendants("graphic").Any() && ((XElement)NextNode).Descendants("graphic").FirstOrDefault().Value == "Display Image")
                            {
                                NextNode.Remove();
                            }
                            else
                            {
                                break;
                            }
                            NextNode = tempNextNode;
                        }
                    }
                }

                foreach (XElement figgrapin in doc.XPathSelectElements("//p[@style='Figure_Caption']/graphic").ToList())
                {
                    figgrapin.Remove();
                }

                foreach (XElement xele in doc.XPathSelectElements("//p[@style='Figure_Caption']").Where(x => x.Value.Any() && x.Value != null && !string.IsNullOrEmpty(x.Value) && Regex.IsMatch(x.Value, @"^(\s*)F(ig|IG)(\.)?(ure|URE)(\s*)(\.)?(\s*)(\d+)(\s*)([a-z]{2,})")).ToList())
                {
                    xele.SetAttributeValue("class", "myPara");
                    xele.SetAttributeValue("style", "myPara");
                }

                foreach (XElement xele in doc.XPathSelectElements("//p[@style='Figure_Caption']|//p[@style='Table_Caption']|//p[@style='TextBox_Caption']").Where(x => x.Value.Any() && x.Value != null && !string.IsNullOrEmpty(x.Value) && !Regex.IsMatch(x.Value, @"^(\s*)(\(|\[)?(\s*)(\d+|\W)?(\.)?(\s*)(T(ab|AB)|F(ig|IG)|S(ch|CH)|G(rap|RAP)|B(ox|OX)|C(hart|HART))(\.)?(le|hic|ure|eme|LE|HIC|URE|EME)?(\s*)(\.)?(\s*)\d+")).ToList())
                {
                    xele.SetAttributeValue("class", "myPara");
                    xele.SetAttributeValue("style", "myPara");
                }

                foreach (XElement xele in doc.XPathSelectElements("//p[@style='Figure_Caption']").Where(x => x.Value.Any() && x.Value != null && !string.IsNullOrEmpty(x.Value) && Regex.IsMatch(x.Value, @"^(\s*)(\(|\[)?(\s*)(\d+|\W)?(\.)?(\s*)F(ig|IG)(\.)?(ure|URE)?(\s*)(\.)?(\s*)0(\.)")).ToList())
                {
                    xele.SetAttributeValue("class", "myPara");
                    xele.SetAttributeValue("style", "myPara");
                }

                foreach (XElement Atxele in doc.XPathSelectElements("//p").Where(a => a.Value != null && !string.IsNullOrEmpty(a.Value) && Regex.IsMatch(a.Value, @"^(\s*)(\(|\[)?(\s*)(\d+|\W)?(\.)?(\s*)(Notes|Funding(\s*)(Sources)?|(Corresponding)?(\s*)Author((\()?s(\))?|ship)?(\s*)((Contribution|Information)(s)?)?(\s*)(statement)?|Supporting(\s*)(Information|Video)(s)?|Data(\s*)(and(\s*)(code|Software))?(\s*)availability(\s*)(statement)?|((AS)?SOCIATED|Ac(c)?ess(ion)?)(\s*)(Content|Code)(s)?(\s*)(INFORMATION(s)?)?|Datasets(\s*)used(\s*)for(\s*)simulated(\s*)measurements|Contribution|Present(\s*)Addresses|(DECLAR(A|E)TION|Conflict)(\s*)of(\s*)(COMPETING)?(\s*)Interest|Credit(\s*)authorship(\s*)contribution(\s*)statem(ent)?|Ethic(al|s)(\s*)(Statement|approval)(\s*)(and(\s*)consent(\s*)to(\s*)participate)?|Informed(\s*)Consent(\s*)(for(\s*)publication)?|Biograph(ies|y))(\s*)(\.|\;|\:)?(\s*)(\)|\])?(\s*)$", RegexOptions.IgnoreCase)).ToList())
                {
                    XAttribute attClass = null;
                    XAttribute attStyle = null;
                    if (Atxele.Attributes().Any() && Atxele.Attributes("style").Any() && Atxele.Attributes("style") != null && Atxele.Attributes("class").Any() && Atxele.Attributes("class") != null && int.Parse(Atxele.Attribute("aid").Value) > sectstart)
                    {
                        attClass = Atxele.Attribute("class");
                        attStyle = Atxele.Attribute("style");
                        if (attClass != null && attClass.Value.Any() && attClass.Value != null && !string.IsNullOrEmpty(attClass.Value) && (attClass.Value != "Corresponding_Author" || attClass.Value != "Figure_Footnote" || attClass.Value != "Table_Footnote"))
                        {
                            attClass.Value = "s1";
                        }
                        if (attStyle != null && attStyle.Value.Any() && attStyle.Value != null && !string.IsNullOrEmpty(attStyle.Value) && (attClass.Value != "Corresponding_Author" || attClass.Value != "Figure_Footnote" || attClass.Value != "Table_Footnote"))
                        {
                            attStyle.Value = "S1";
                        }
                    }
                }

                foreach (XElement Atxele in doc.XPathSelectElements("//p[@class='Ethics_Heading']|//p[@class = 'Competing_Interests']|//p[@class = 'Conflicts_of_Interest']").ToList())
                {
                    if (Atxele.Attributes("style") != null && Atxele.Attributes("style").Any() && int.Parse(Atxele.Attribute("aid").Value) > sectstart)
                    {
                        Atxele.Attribute("class").Value = "s1";
                        Atxele.Attribute("style").Value = "S1";
                    }
                }

                foreach (XElement Atxele in doc.XPathSelectElements("//p[@class='document_note']").ToList())
                {
                    if (Atxele.Attributes("style") != null && Atxele.Attributes("style").Any() && int.Parse(Atxele.Attribute("aid").Value) < sectstart)
                    {
                        Atxele.Attribute("class").Value = "Author_notes";
                        Atxele.Attribute("style").Value = "Author_notes";
                    }
                    if (Atxele.Attributes("style") != null && Atxele.Attributes("style").Any() && int.Parse(Atxele.Attribute("aid").Value) > sectstart)
                    {
                        Atxele.Attribute("class").Value = "myPara";
                        Atxele.Attribute("style").Value = "myPara";
                    }
                }

                if (doc.XPathSelectElements("//p[@class='Author_notes']").Where(x => x.Attributes().Any() && x.Attributes("aid") != null && x.Attributes("aid").Any() && x.Attribute("aid").Value != null && x.Attribute("aid").Value.Any() && !string.IsNullOrEmpty(x.Attribute("aid").Value) && int.Parse(x.Attribute("aid").Value) < sectstart).ToList().Count() > 0)
                {
                    foreach (XElement Atxele in doc.XPathSelectElements("//p[@class='Author_notes']").ToList())
                    {
                        if (Atxele.Attributes("style") != null && Atxele.Attributes("style").Any() && int.Parse(Atxele.Attribute("aid").Value) > sectstart)
                        {
                            Atxele.Attribute("class").Value = "myPara";
                            Atxele.Attribute("style").Value = "myPara";
                        }
                    }
                }

                //contributed equally to this work
                string Authnotepattern = @"((author(s)?)?(\s*)(contributed(\s*)equally(\s*)(to(\s*)(the|this)(\s*)(work|paper))?|share(\s*)the(\s*)first(\s*)authorship)|Deceased(\s*)(\w+)(\s*)\d+(\,|\;|\:)(\s*)\d+)(\.|\;|\:)?(\s*)(\)|\])?(\s*)$";
                foreach (XElement Authnotele in doc.XPathSelectElements("//p").Where(x => x.Value.Any() && x.Value != null && !string.IsNullOrEmpty(x.Value) && Regex.IsMatch(x.Value, Authnotepattern, RegexOptions.IgnoreCase)).ToList())
                {
                    if (Authnotele.Attributes().Any() && Authnotele.Attributes("class") != null && Authnotele.Attributes("class").Any() && Authnotele.Attributes("style") != null && Authnotele.Attributes("style").Any() && int.Parse(Authnotele.Attribute("aid").Value) < sectstart)
                    {
                        Authnotele.SetAttributeValue("class", "Author_notes");
                        Authnotele.SetAttributeValue("style", "Author_notes");
                    }
                    if (Authnotele.Descendants("b").Any())
                    {
                        foreach (var delbol in Authnotele.Descendants("b").ToList())
                        {
                            delbol.AddBeforeSelf(delbol.Nodes());
                            delbol.Remove();
                        }
                    }
                }

                //karups 09022025
                foreach (XElement Atxele in doc.XPathSelectElements("//p").Where(a => a.Value != null && !string.IsNullOrEmpty(a.Value) && Regex.IsMatch(a.Value, @"^(\s*)(\(|\[)?(\s*)(\d+|\W)?(\.)?(\s*)(Hightlight)(\s*)(\.|\;|\:)?(\s*)(\)|\])?(\s*)$", RegexOptions.IgnoreCase)).ToList())
                {
                    if (Atxele.Attributes("style") != null && Atxele.Attributes("style").Any())
                    {
                        Atxele.Attribute("class").Value = "sec1";
                        Atxele.Attribute("style").Value = "sec1";
                    }
                }

                foreach (XElement dispele in doc.XPathSelectElements("//p").Where(x => x.Value.Any() && x.Value != null && Regex.IsMatch(x.ToString(), @"<p([^<>]+?)>((\r)?\n)?(\s*)(\t)?(\s*)<ACPMML>") && x.Attributes().Any() && x.Attribute("class").Value != null && x.Attribute("class").Value == "myPara").ToList())
                {
                    if (dispele.Nodes().Count() == 2)
                    {
                        string findval = "";
                        Regex reg = new Regex(@"^(\s*)(\t)?(\s*)(\.|\,|\;|\;)?(\s*)(Eq(uatio)?(n)?(\.)?)?(\s*)(\(|\[|\{)?(\s*)(Eq(uatio)?(n)?(\.)?)?(\s*)(\d+)(\s*)(\)|\]|\})?(\s*)(\.|\,|\;|\;)?(\s*)(\t)?(\s*)$");
                        Regex reg1 = new Regex(@"(\s*)(\t)?(\s*)(\.|\,|\;|\;)?(\s*)(Eq(uatio)?(n)?(\.)?)?(\s*)(\(|\[|\{)?(\s*)(Eq(uatio)?(n)?(\.)?)?(\s*)(\d+)(\s*)(\)|\]|\})?(\s*)(\.|\,|\;|\;)?(\s*)(\t)?(\s*)$");
                        if (string.IsNullOrEmpty(findval) && dispele.Nodes().FirstOrDefault().NodeType == XmlNodeType.Text)
                        {
                            findval = dispele.Nodes().FirstOrDefault().ToString();
                        }
                        if (string.IsNullOrEmpty(findval) && dispele.Nodes().LastOrDefault().NodeType == XmlNodeType.Text)
                        {
                            findval = dispele.Nodes().LastOrDefault().ToString();
                        }
                        Match unlabel = reg.Match(findval);
                        Match unlabelx = reg1.Match(findval);
                        if (unlabel.Success || unlabelx.Success)
                        {
                            dispele.SetAttributeValue("class", "Omath_With_No");
                            dispele.SetAttributeValue("style", "Omath_With_No");
                        }
                    }
                    if (dispele.Nodes().Count() == 1)
                    {
                        dispele.SetAttributeValue("class", "Omath_Without_No");
                        dispele.SetAttributeValue("style", "Omath_Without_No");
                    }
                }



                #region ACP 
                // doctoxml Abstract Toc Text move to x tag
                string pattern = @"^(\s*)(\(|\[)?(\s*)((\d+)?(\.)?(\s*)(((GRAPHIC(al)?|Entry)?(s)?(\s*)For|The|Insert)?(\s*)(Caption|Title|Figure|Table|Graphic(al)?|Topic|PICTURE)(s)?(\s*)(and|of|\+|\/)?(\s*)(Abstract|legend|Caption|Table|Graphic(al)?|Figure|PICTURE|Content)?(s)?(\s*)(and|of|\+|\/)?(\s*)(Abstract|legend|Caption|Table|Graphic(al)?|Figure|Content|PICTURE)?(s)?(\s*)(Abstract|legend|Caption|Table|Graphic(al)?|Figure|Content|PICTURE)?(s)?)|(((Entry)?(\s*)For|The|Insert)?(\s*)((Abstract|Graphic(al)?|Table|Figure|PICTURE)(s)?(\s*)of(\s*)Content(s)?(\s*)(use)?|Toc)(\s*)(Only|(artwork|Table|Figure|Graphic(al)?|PICTURE)(s)?(\s*)(here)?|\(Toc\)(\s*)(Image|graphic(al)?|PICTURE)?)?)|((Table|Figure|PICTURE)(s)?(\s*)at(\s*)published(\s*)size)|(Scheme|Table|Figure|PICTURE)(s)?(\s*)and(\s*)(Scheme|Table|Figure|PICTURE)(s)?|Polarized(\s*)light(\s*)modulation(\s*)of(\s*)photo-thermal(\s*)self-propulsion|(Scheme|Table|Figure|PICTURE)(s)?(\s*)(\d+)(\s*)(near)?(\s*)here|Insert(\s*)(Graphic(al)?|Table|Figure|PICTURE)(s)?(\s*)(\d+)(\s*)(and|&|-)?(\s*)(\d+)?(\s*)here|(Abstract)?(\s*)Graphic(al)?(\s*)(Abstract)?|For(\s*)TOC(\s*)use(\s*)only|Table(\s*)of(\s*)Contents(\s*)\(TOC(\s*)graphic(al)?\)(\s*)\/(\s*)Graphic(al)?(\s*)for(\s*)manuscript|TOC(\s*)graphic(al)?,(\s*)and(\s*)synopsis)(\.|\;|\:)?(\s*)(\)|\])?(\s*)$";
                foreach (XElement Figpele in doc.XPathSelectElements("//p").Where(x => x.Value.Any() && x.Value != null && !string.IsNullOrEmpty(x.Value) && Regex.IsMatch(x.Value, pattern, RegexOptions.IgnoreCase)).ToList())
                {
                    if (this._client.ToUpper() == "ACS" || this._client.ToUpper() == "JATS14" || this._client.ToUpper() == "FRONTIERS")
                    {
                        if (Figpele.Parent != null && Figpele.Parent.Name.LocalName == "article")
                        {
                            Figpele.ReplaceWith(new XElement("x", Figpele.Nodes()));
                        }
                    }
                    else
                    {
                        Figpele.SetAttributeValue("class", "myPara");
                        Figpele.SetAttributeValue("style", "myPara");
                    }
                }

                foreach (XElement Figele in doc.XPathSelectElements("//p").Where(x => x.Value.Any() && x.Value != null && !string.IsNullOrEmpty(x.Value) && Regex.IsMatch(x.Value, @"^(\s*)(\(|\[)?(\s*)(\d+|\W)?(\.)?(Topic of)?(\s*)((Tab|Fig|Sch|Eq(n)?)(\.)?(le|ure|eme|uation)?(s)?(\s*)(\.)?(\s*)((s)?\d+([a-z])?)|Graphic(s)?|Abstract(\s*)Graphic(\s*)(\()Only(\s*)for(\s*)Table(\s*)of(\s*)Contents(\))|Synopsis(\s*)TOC)(\s*)(\.|\;|\:)?(\s*)(\)|\])?(\s*)$", RegexOptions.IgnoreCase)).ToList())
                {                    
                    if (this._client.ToUpper() == "ACS" || this._client.ToUpper() == "JATS14" || this._client.ToUpper() == "FRONTIERS")
                    {
                        if (Figele.Parent != null && Figele.Parent.Name.LocalName == "article")
                        {
                            Figele.ReplaceWith(new XElement("x", Figele.Nodes()));
                        }
                    }
                    else
                    {
                        Figele.SetAttributeValue("class", "myPara");
                        Figele.SetAttributeValue("style", "myPara");
                    }
                }

                foreach (XElement Figele in doc.XPathSelectElements("//p").Where(x => x.Value.Any() && x.Value != null && !string.IsNullOrEmpty(x.Value) && Regex.IsMatch(x.Value, @"^(\s*)(\(|\[)?(\s*)(\d+|\W)?(\.)?(Topic of)?(\s*)((Tab|Fig|Sch|Eq(n)?)(\.)?(le|ure|eme|uation)?(s)?(\s*)(\.)?(\s*)((s)?\d+([a-z])?)|Graphic(s)?|Abstract(\s*)Graphic(\s*)(\()Only(\s*)for(\s*)Table(\s*)of(\s*)Contents(\))|Synopsis(\s*)TOC)(\s*)(\.|\;|\:)?(\s*)(\)|\])?(\s*)", RegexOptions.IgnoreCase)).ToList())
                {
                    if(Figele.Descendants("UnKnownTag").Any())
                    {
                        XElement corrcheck = new XElement("newtemp");
                        corrcheck.Add(Figele.Nodes());
                        foreach(XElement remoele in corrcheck.Descendants("UnKnownTag").ToList())
                        {
                            remoele.Remove();
                        }
                        if(Regex.IsMatch(corrcheck.Value.Trim(), @"^(\s*)(\(|\[)?(\s*)(\d+|\W)?(\.)?(Topic of)?(\s*)((Tab|Fig|Sch|Eq(n)?)(\.)?(le|ure|eme|uation)?(s)?(\s*)(\.)?(\s*)((s)?\d+([a-z])?)|Graphic(s)?|Abstract(\s*)Graphic(\s*)(\()Only(\s*)for(\s*)Table(\s*)of(\s*)Contents(\))|Synopsis(\s*)TOC)(\s*)(\.|\;|\:)?(\s*)(\)|\])?(\s*)$", RegexOptions.IgnoreCase))
                        {
                            if (this._client.ToUpper() == "ACS" || this._client.ToUpper() == "JATS14" || this._client.ToUpper() == "FRONTIERS")
                            {
                                if (Figele.Parent != null && Figele.Parent.Name.LocalName == "article")
                                {
                                    Figele.ReplaceWith(new XElement("x", Figele.Nodes()));
                                }
                            }
                            else
                            {
                                Figele.SetAttributeValue("class", "myPara");
                                Figele.SetAttributeValue("style", "myPara");
                            }
                        }
                    }
                }

                foreach (XElement Revele in doc.XPathSelectElements("//p").Where(x => x.Value.Any() && x.Value != null && !string.IsNullOrEmpty(x.Value) && Regex.IsMatch(x.Value, @"^(\s*)(\(|\[)?(\s*)(Revised|Accepted|Originally|First draft)(\s*)(submitted|for publication)?(\:)?(\s*)(\d+)?(\s*)(jan|feb|mar|apr|may|jun|jul|aug|sep|oct|nov|dec)", RegexOptions.IgnoreCase)).ToList())
                {
                    if (this._client.ToUpper() == "ACS" || this._client.ToUpper() == "JATS14" || this._client.ToUpper() == "FRONTIERS")
                    {
                        Revele.ReplaceWith(new XElement("x", Revele.Nodes()));
                    }
                    else
                    {
                        Revele.SetAttributeValue("class", "myPara");
                        Revele.SetAttributeValue("style", "myPara");
                    }
                }

                //Abbreviation_Head
                foreach (XElement Abbele in doc.XPathSelectElements("//p").Where(x => x.Value.Any() && x.Value != null && !string.IsNullOrEmpty(x.Value) && Regex.IsMatch(x.Value, @"^(\s*)(\(|\[)?(\s*)(\d+|\W)?(\.)?(\s*)(Abbreviation)(s)?(\.|\;|\:)?(\s*)(\)|\])?(\s*)$", RegexOptions.IgnoreCase)).ToList())
                {
                    if (Abbele.Attributes().Any() && Abbele.Attributes("class") != null && Abbele.Attributes("class").Any())
                    {
                        Abbele.SetAttributeValue("class", "Abbreviation_Head");
                    }
                }



                foreach (XElement Abbele in doc.XPathSelectElements("//p[@class='Abbreviation_Head']").Where(x => x.Value.Any() && x.Value != null && !string.IsNullOrEmpty(x.Value) && Regex.IsMatch(x.Value, @"^(\s*)(\(|\[)?(\s*)(\d+|\W)?(\.)?(\s*)(ORCID)(s)?(\.|\;|\:)?(\s*)(\)|\])?(\s*)$", RegexOptions.IgnoreCase)).ToList())
                {
                    if (Abbele.Attributes().Any() && Abbele.Attributes("class").Any() && Abbele.Attributes("class") != null && Abbele.Attributes("style").Any() && Abbele.Attributes("style") != null)
                    {
                        Abbele.SetAttributeValue("class", "s1");
                        Abbele.SetAttributeValue("style", "S1");
                    }
                    XElement Mainnod = Abbele.NextNode as XElement;

                    while (Mainnod != null && Mainnod.NodeType == XmlNodeType.Element)
                    {
                        XElement xtemp = Mainnod.NextNode as XElement;
                        if (Mainnod.Attributes().Any() && Mainnod.Attributes("class").Any() && Mainnod.Attributes("class") != null && Mainnod.Attributes("style").Any() && Mainnod.Attributes("style") != null && Mainnod.Attribute("class").Value == "Abbreviation_Para")
                        {
                            Mainnod.SetAttributeValue("class", "myPara");
                            Mainnod.SetAttributeValue("style", "myPara");
                        }
                        else
                        {
                            break;
                        }
                        Mainnod = xtemp;
                    }
                }

                foreach (XElement Abbele in doc.XPathSelectElements("//p[@class='sec1']").ToList())
                {
                    XElement Mainnod = Abbele.NextNode as XElement;

                    while (Mainnod != null && Mainnod.NodeType == XmlNodeType.Element)
                    {
                        XElement xtemp = Mainnod.NextNode as XElement;
                        if (Mainnod.Attributes().Any() && Mainnod.Attributes("class").Any() && Mainnod.Attributes("class") != null && Mainnod.Attributes("style").Any() && Mainnod.Attributes("style") != null && Regex.IsMatch(Mainnod.Attribute("class").Value, @"s1|sec1"))
                        {
                            string secval = null;
                            if (Abbele.Attribute("class").Value == "sec1")
                            {
                                Mainnod.Attributes("class").FirstOrDefault().Value = "sec2";
                                Mainnod.Attributes("style").FirstOrDefault().Value = "sec2";
                            }
                        }
                        else
                        {
                            break;
                        }
                        Mainnod = xtemp;
                    }
                }

                //bullet para

                foreach (XElement Abbele in doc.XPathSelectElements("//p[@class='myPara']").Where(x => x.Descendants().Any() && x.Descendants("label").Any() && x.Descendants("label").FirstOrDefault().Attributes().Any() && x.Descendants("label").FirstOrDefault().Attributes("format").Any() && x.Descendants("label").FirstOrDefault().Attribute("format").Value == "bullet").ToList())
                {
                    if (Abbele.Descendants("label").Any() && Abbele.Descendants("label").FirstOrDefault().Attributes().Any() && Abbele.Descendants("label").FirstOrDefault().Attributes("format").Any() && Abbele.Descendants("label").FirstOrDefault().Attribute("format").Value == "bullet")
                    {
                        XElement Mainnod = Abbele.NextNode as XElement;
                        XElement MainList = new XElement("list");
                        XElement MainListitem = new XElement("list-item");
                        MainListitem.Add(Abbele.Descendants("label").FirstOrDefault());
                        Abbele.Descendants("label").FirstOrDefault().Remove();
                        MainListitem.Add(Abbele);
                        MainList.Add(MainListitem);

                        while (Mainnod != null && Mainnod.NodeType == XmlNodeType.Element && Mainnod.Descendants().Any() && Mainnod.Descendants("label").Any() && Mainnod.Descendants("label").FirstOrDefault().Attributes().Any() && Mainnod.Descendants("label").FirstOrDefault().Attributes("format").Any() && Mainnod.Descendants("label").FirstOrDefault().Attribute("format").Value == "bullet")
                        {
                            XElement xtemp = Mainnod.NextNode as XElement;
                            XElement MainListsitem = new XElement("list-item");
                            MainListsitem.Add(Mainnod.Descendants("label").FirstOrDefault());
                            Mainnod.Descendants("label").FirstOrDefault().Remove();
                            MainListsitem.Add(Mainnod);
                            Mainnod.Remove();
                            MainList.Add(MainListsitem);
                            Mainnod = xtemp;
                        }
                        Abbele.AddBeforeSelf(MainList);
                        Abbele.Remove();
                    }
                }

                //Duplicate Figure Caption:
                List<string> Figcapval = new List<string>();
                foreach (XElement FigCap in doc.XPathSelectElements("//p[@class='Figure_Caption']").ToList())
                {
                    Figcapval.Add(FigCap.Value.ToString());
                }

                if (this._client.ToUpper() == "ACS" || this._client.ToUpper() == "JATS14" || this._client.ToUpper() == "FRONTIERS")
                {
                    foreach (string Figfindval in Figcapval)
                    {
                        int skipvar = 0;
                        foreach (XElement FigCap in doc.XPathSelectElements("//p[@class='Figure_Caption']").Where(x => x.Value != null && x.Value.Any() && x.Value == Figfindval).ToList())
                        {
                            skipvar++;
                            if (skipvar > 1)
                            {
                                FigCap.ReplaceWith(new XElement("x", FigCap.Nodes()));
                            }
                        }
                    }
                }

                foreach (XElement Affele in doc.XPathSelectElements("//p").Where(x => x.Value.Any() && x.Value != null && !string.IsNullOrEmpty(x.Value) && Regex.IsMatch(x.Value, @"^(\s*)(\(|\[)?(\s*)(\d+|\W)?(\.)?(\s*)((Author|Affiliation)((\()?s(\))?)?('|’)?(\s*)(Address|Information|NAMES|)?)(\.|\;|\:)?(\s*)(\)|\])?(\s*)$", RegexOptions.IgnoreCase)).ToList())
                {
                    if (Affele.Attributes("style") != null && Affele.Attributes("style").Any() && int.Parse(Affele.Attribute("aid").Value) > sectstart)
                    {
                        Affele.SetAttributeValue("class", "s1");
                        Affele.SetAttributeValue("style", "S1");
                    }
                    else if (int.Parse(Affele.Attribute("aid").Value) < sectstart)
                    {
                        if (this._client.ToUpper() == "ACS" || this._client.ToUpper() == "JATS14" || this._client.ToUpper() == "FRONTIERS")
                        {
                            Affele.ReplaceWith(new XElement("x", Affele.Nodes()));
                        }
                        else
                        {
                            Affele.SetAttributeValue("class", "myPara");
                            Affele.SetAttributeValue("style", "myPara");
                        }
                    }
                }

                foreach (XElement Refele in doc.XPathSelectElements("//p").Where(x => x.Value.Any() && x.Value != null && !string.IsNullOrEmpty(x.Value) && Regex.IsMatch(x.Value, @"^(\s*)(\(|\[)?(\s*)(\d+|\W)?(\.)?(\s*)(Reference)(s)?(\.|\;|\:)?(\s*)(\)|\])?(\s*)$", RegexOptions.IgnoreCase)).ToList())
                {
                    if (Refele.Attributes().Any() && Refele.Attributes("class").Any() && Refele.Attributes("class") != null && Refele.Attributes("style").Any() && Refele.Attributes("style") != null)
                    {
                        Refele.Attributes("class").FirstOrDefault().Value = "Reference_Head";
                        Refele.Attributes("style").FirstOrDefault().Value = "Reference_Head";
                    }
                }

                if (Program._Workflow == "tnf")
                {
                    foreach (XElement Refele in doc.XPathSelectElements("//p").Where(x => x.Value.Any() && x.Value != null && !string.IsNullOrEmpty(x.Value) && Regex.IsMatch(x.Value, @"^(\s*)(\(|\[)?(\s*)(\d+|\W)?(\.)?(\s*)(Reference(s)?(\s*)(Annotation))(\.|\;|\:)?(\s*)(\)|\])?(\s*)$", RegexOptions.IgnoreCase)).ToList())
                    {
                        if (Refele.Attributes().Any() && Refele.Attributes("class").Any() && Refele.Attributes("class") != null && Refele.Attributes("style").Any() && Refele.Attributes("style") != null)
                        {
                            Refele.Attributes("class").FirstOrDefault().Value = "sec1";
                            Refele.Attributes("style").FirstOrDefault().Value = "sec1";
                        }
                    }
                }


                foreach (XElement Refele in doc.XPathSelectElements("//p").Where(x => x.Value.Any() && x.Value != null && !string.IsNullOrEmpty(x.Value) && Regex.IsMatch(x.Value, @"^(\s*)(\(|\[)?(\s*)(\d+|\W)?(\.)?(\s*)(Acknowledg)(e)?(ment)(s)?(\.|\;|\:)?(\s*)(\)|\])?(\s*)$", RegexOptions.IgnoreCase)).ToList())
                {
                    if (Refele.Attributes().Any() && Refele.Attributes("class").Any() && Refele.Attributes("class") != null && Refele.Attributes("style").Any() && Refele.Attributes("style") != null)
                    {
                        Refele.Attributes("class").FirstOrDefault().Value = "Acknowledgement_Head";
                        Refele.Attributes("style").FirstOrDefault().Value = "Acknowledgement_Head";
                    }
                }

                foreach (XElement Refele in doc.XPathSelectElements("//p").Where(x => x.Value.Any() && x.Value != null && !string.IsNullOrEmpty(x.Value) && Regex.IsMatch(x.Value, @"^(\s*)(\(|\[)?(\s*)(\d+|\W)?(\.)?(\s*)(Acknowledg)(e)?(ment)(s)?(\.|\;|\:)?(\s*)(\)|\])?(\s*)", RegexOptions.IgnoreCase) && x.Value.Length > 20).ToList())
                {
                    if (Refele.Attributes().Any() && Refele.Attributes("class").Any() && Refele.Attributes("class") != null && Refele.Attributes("style").Any() && Refele.Attributes("style") != null)
                    {
                        Refele.Attributes("class").FirstOrDefault().Value = "Acknowledgement_Para";
                        Refele.Attributes("style").FirstOrDefault().Value = "Acknowledgement_Para";
                    }

                    XElement headerP=null;
                    XElement boldElement = Refele.Element("b");

                    if (boldElement != null)
                    {
                        if (boldElement.Value.ToLower().Contains("acknowledg"))
                        {
                            headerP = new XElement("p", boldElement);
                            boldElement.Remove();
                        }
                    }
                    else
                    {
                        string fullText = Refele.Value;
                        int splitIndex = fullText.IndexOf(':') != -1 ? fullText.IndexOf(':') + 1 : 16;
                        if (splitIndex > fullText.Length) splitIndex = fullText.Length;
                        string headerText = fullText.Substring(0, splitIndex).Trim();
                        headerP = new XElement("p", new XElement("bold", headerText));
                        Refele.Value = fullText.Substring(splitIndex).Trim();
                    }
                    if (headerP != null)
                    {
                        headerP.SetAttributeValue("class", "Acknowledgement_Head");
                        headerP.SetAttributeValue("style", "Acknowledgement_Head");
                        Refele.AddBeforeSelf(headerP);
                    }
                }

                


                foreach (XElement Runele in doc.XPathSelectElements("//p[@class='Running_Author']|//p[@class='Running_Head']").ToList())
                {
                    if (this._client.ToUpper() == "ACS")
                    {
                        Runele.ReplaceWith(new XElement("x", Runele.Value));
                    }
                    else if (this._client.ToUpper() == "JATS14")
                    {
                        Runele.SetAttributeValue("class", "sec1");
                        Runele.SetAttributeValue("style", "sec1");
                    }
                    else
                    {
                        Runele.SetAttributeValue("class", "myPara");
                        Runele.SetAttributeValue("style", "myPara");
                    }
                }

                ElementCoverBelow(ref doc, "//article", new XElement("content"));
                AttributeUpdate(doc, "//node()[@style='s1']", "style", "S1");
                if (this._client.ToUpper() == "ACS")
                {
                    List<string> listSkipEle = new List<string>() { "Unknown", "Authors", "Affiliation" };
                    foreach (string str in listSkipEle)
                    {
                        foreach (XElement ele in doc.XPathSelectElements("//p[@class='" + str + "']"))
                        {
                            XElement doctitle = doc.XPathSelectElement("//p[@class='DocTitle_En']");
                            if (doctitle != null)
                            {
                                if (ele.Value == doctitle.Value)
                                {
                                    RenameElement(ref doc, "//p[@class='" + str + "']", "x");
                                }
                            }
                        }
                    }
                }

                List<XElement> ldoctitle = doc.XPathSelectElements("//p[@class='DocTitle_En']").ToList();//nivetha
                if (ldoctitle.Count > 1)
                {
                    ldoctitle.ForEach(doctit =>
                    {
                        XNode nxt = doctit.NextNode;

                        if (doctit.PreviousNode == null && nxt != null && ((XElement)nxt).HasAttributes && ((XElement)nxt).FirstAttribute.Value == "DocTitle_En")
                        {
                            if (nxt.NextNode != null && ((XElement)nxt.NextNode).HasAttributes && (((XElement)nxt.NextNode).FirstAttribute.Value == "Authors" || ((XElement)nxt.NextNode).FirstAttribute.Value == "Affiliation"))
                            {
                                //
                            }
                        }
                        else if (doctit.PreviousNode != null && nxt != null && ((XElement)nxt).HasAttributes && (((XElement)nxt).FirstAttribute.Value == "Authors" || ((XElement)nxt).FirstAttribute.Value == "Affiliation"))
                        {
                            //
                        }
                        else if (doctit.PreviousNode != null && nxt == null && (((XElement)nxt).FirstAttribute.Value != "Authors" || ((XElement)nxt).FirstAttribute.Value != "Affiliation"))
                        {
                            if (this._client.ToUpper() == "ACS" || this._client.ToUpper() == "JATS14" || this._client.ToUpper() == "FRONTIERS")
                            {
                                doctit.ReplaceWith(new XElement("x", doctit.Value));
                            }
                            else
                            {
                                doctit.SetAttributeValue("class", "myPara");
                                doctit.SetAttributeValue("style", "myPara");
                            }
                        }
                    });
                }

                foreach (XElement xelement in doc.XPathSelectElements("//p").Where(x => x.Value != null && !string.IsNullOrEmpty(x.Value) && !Regex.IsMatch(x.Value, tocpattern, RegexOptions.IgnoreCase)).ToList())
                {
                    string NAttrval = null;
                    if (TrueSecl == false && xelement.Attributes().Any() && xelement.Attributes("class").Any() && xelement.Attribute("class") != null && (xelement.Attribute("class").Value == "myPara" || xelement.Attribute("class").Value == "Display_Quotes" || xelement.Attribute("class").Value == "sec2"))
                    {
                        XNode Pnode = xelement.PreviousNode;
                        XNode Nnode = xelement.NextNode;
                        if (Nnode != null)
                        {
                            if (Nnode.NodeType == XmlNodeType.Element)
                            {
                                XElement Nsibling = Nnode as XElement;
                                if (Nsibling.Attributes("class").Any())
                                {
                                    NAttrval = Nsibling.Attribute("class").Value;
                                }
                            }
                        }
                        if (Pnode != null && NAttrval != null && !NAttrval.Contains("Keyword"))
                        {
                            if (Pnode.NodeType == XmlNodeType.Element)
                            {
                                XElement Psibling = Pnode as XElement;
                                if (Psibling.Attributes("class").Any())
                                {
                                    string PAttrval = Psibling.Attribute("class").Value;
                                    XElement FstPara = new XElement("sec1", new XAttribute("type", "BBM"));
                                    Psibling.AddAfterSelf(FstPara);
                                }
                            }
                            TrueSecl = true;
                            break;
                        }
                    }
                    else if (TrueSecl == false && xelement.Attributes().Any() && xelement.Attributes("class").Any() && xelement.Attribute("class") != null && (xelement.Attribute("class").Value == "sec1"))
                    {
                        TrueSecl = true;
                        break;
                    }
                }

                //AttributeUpdate(doc, "//p[@style='Keyword_Head']", "style", "s1");
                List<string> listBaseStyle = new List<string>() { "Abstract_Sec", "Keyword", "Keyword_Head", "Contact_Information_Para", "Corresponding_Author", "Corresponding_Email", "Affiliation", "DocTitle_En", "Reference_Head", "Abstract_Head", "Abstract_Head", "Reference", "Abstract_Para", "Acknowledgement_Para", "Competing_Interests", "Data_Availability", "Short title" };
                List<string> listTargetStyle = new List<string>() { "AbsSec", "kwd-group", "kwdHead", "CorrPara", "CorrAuth", "CorrAuth", "affiliation", "title", "bibliography", "abstract", "abstract", "bib", "AbsPara", "p", "S1", "S1", "subtitle" };
                foreach (string sSt in listBaseStyle)
                {
                    RenameElement(ref doc, "//p[@class='" + sSt + "']", listTargetStyle[listBaseStyle.IndexOf(sSt)]);
                }
                //#region Author information, affiliation in body part changed to x element.
                //foreach (XElement ele in doc.XPathSelectElements("//p[@class='s1']").Where(x=> Regex.IsMatch(x.Value, @"(AUTHOR INFORMATION|Corresponding Authors)", RegexOptions.IgnoreCase)).ToList())
                //{
                //    XNode nxt = ele.NextNode;
                //    //while (nxt != null && nxt.NodeType == XmlNodeType.Element)
                //    //{
                //        if (nxt != null && ((XElement)nxt).HasAttributes && ((XElement)nxt).FirstAttribute.Value == "Contact_Information_Para")
                //        {
                //            ele.Add(new XElement("x", nxt));
                //        }
                //        nxt = ele.NextNode;
                //    //}  
                //}
                //#endregion

                try 
                {
                    foreach (XElement tabelem in doc.XPathSelectElements("//table").ToList())
                    {
                        bool allValid = true;

                        XNode previousNode = tabelem.PreviousNode;
                        if (previousNode == null)
                        {
                            previousNode = tabelem.PreviousNode?.PreviousNode;
                        }
                        if (previousNode == null)
                        {
                            previousNode = tabelem.PreviousNode?.PreviousNode?.PreviousNode;
                        }
                        if (previousNode != null)
                        {
                            if (previousNode.NodeType == XmlNodeType.Element)
                            {
                                XElement previousElement = previousNode as XElement;
                                if (previousElement.Attributes().Any() && previousElement.Attributes("class").FirstOrDefault().Value == "Table_Caption")
                                {
                                    continue;
                                }
                            }
                        }

                        foreach (var row in tabelem.Descendants("row").ToList())
                        {
                            if (!allValid)
                            {
                                continue;
                            }
                            if(row.Descendants("entry").Count()!=3)
                            {
                                allValid = false;
                            }
                            var col1Entry = row.Elements("entry").FirstOrDefault(e => (string)e.Attribute("colname") == "col1");
                            var col2Entry = row.Elements("entry").FirstOrDefault(e => (string)e.Attribute("colname") == "col2");
                            var col3Entry = row.Elements("entry").FirstOrDefault(e => (string)e.Attribute("colname") == "col3");

                            if (allValid && col1Entry != null)
                            {
                                bool isCol1Empty = !col1Entry.Nodes().Any() && string.IsNullOrWhiteSpace(col1Entry.Value);
                                if (isCol1Empty)
                                {
                                    Console.WriteLine(" Column 1 is Empty.");
                                }
                                else
                                {
                                    allValid = false;
                                }
                            }

                            if (allValid && col2Entry != null && col2Entry.Nodes().Count() == 1 && col2Entry.Elements().Count() == 1 && col2Entry.Elements().First().Name.LocalName == "p")
                            {
                                var pElement = col2Entry.Element("p");
                                if (pElement != null && pElement.Elements().Count() == 1 && pElement.Nodes().Count() == 1 && pElement.Elements().First().Name.LocalName == "display")
                                {
                                    Console.WriteLine("Column 2 is Math-Only.");
                                }
                                else
                                {
                                    allValid = false;
                                }
                            }

                            if (allValid && col3Entry != null && col3Entry.Nodes().Count() == 1 && col3Entry.Elements().Count() == 1 && col3Entry.Elements().First().Name.LocalName == "list-item")
                            {
                                var pElement = col3Entry.Element("list-item");
                                if (pElement != null && pElement.Nodes().Count() == 1 && pElement.Elements().Count() == 1 && pElement.Elements().First().Name.LocalName == "label")
                                {
                                    Console.WriteLine("Column 3 is label.");
                                }
                                else
                                {
                                    allValid = false;
                                }
                            }
                        }

                        if (allValid)
                        {
                            foreach (var row in tabelem.Descendants("row").ToList())
                            {
                                var col1Entry = row.Elements("entry").FirstOrDefault(e => (string)e.Attribute("colname") == "col1");
                                var col2Entry = row.Elements("entry").FirstOrDefault(e => (string)e.Attribute("colname") == "col2");
                                var col3Entry = row.Elements("entry").FirstOrDefault(e => (string)e.Attribute("colname") == "col3");
                                XElement TabEqu = new XElement("p", new XAttribute("class", "Omath_With_No"), new XAttribute("style", "Omath_With_No"));
                                if (col2Entry != null && col2Entry.Elements().Count() == 1 && col2Entry.Elements().First().Name.LocalName == "p")
                                {
                                    var pElement = col2Entry.Element("p");
                                    if (pElement != null && pElement.Elements().Count() == 1 && pElement.Elements().First().Name.LocalName == "display")
                                    {
                                        TabEqu.Add(pElement.Element("display").Nodes());
                                    }
                                }

                                if (col3Entry != null && col3Entry.Elements().Count() == 1 && col3Entry.Elements().First().Name.LocalName == "list-item")
                                {
                                    var pElement = col3Entry.Element("list-item");
                                    if (pElement != null && pElement.Elements().Count() == 1 && pElement.Elements().First().Name.LocalName == "label")
                                    {
                                        TabEqu.Add(col3Entry.Element("list-item").Nodes());
                                    }
                                }
                                tabelem.AddBeforeSelf(TabEqu);
                            }
                            tabelem.Remove();
                        }
                    }
                }
                catch (Exception err)
                {
                    Console.WriteLine("Table in bettween Math" + err.Message);
                }

                if (Program.Workflow == "tnf")//nivetha
                {
                    foreach (XElement ele in doc.XPathSelectElements("//p/b").Where(x => Regex.IsMatch(x.Value, @"^(Table|Figure)\s*(\:)\s*(\d+)", RegexOptions.IgnoreCase)).ToList())
                    {
                        XNode fig = ele.Nodes().Where(x => x.NodeType == XmlNodeType.Text).FirstOrDefault();
                        if (fig != null)
                        {
                            string str = Regex.Replace(fig.ToString(), @"^(Table|Figure)\s*(\:)\s*(\d+)", "$1 $3$2");
                            fig.ReplaceWith(str);
                        }
                    }
                }

                #region ACP Reference
                ElementCoverBelow(ref doc, "//bibliography", new XElement("p", new XAttribute("style", "S1")));
                GroupElementBaseonNextElement(ref doc, "//bibliography", new List<string>() { "bib" });
                LabelandGroupRefProcess(ref doc);
                GroupRefCheckingProcess(ref doc);
                GroupLabelRefProcess(ref doc);
                GroupRefenProcessedTail(ref doc);
                foreach (XElement groupbib in doc.XPathSelectElements("//bib", this._nsm).Where(x => x.Descendants().Any() && x.Descendants("mixed-citation").Any()).ToList())
                {
                    groupbib.AddBeforeSelf(groupbib.Nodes());
                    groupbib.Remove();
                }
                NewGetProcessedTail(ref doc);//karups
                //GetProcessedTail(ref doc);
                this.ElementCoverAbove(ref doc, "//bib", new XElement("citation", new XAttribute("citation-type", "journal")));
                foreach (XElement citetal in doc.XPathSelectElements("//citation/bib", this._nsm).ToList())
                {
                    citetal.Parent.Add(citetal.Nodes());
                    citetal.Remove();
                }
                var targetParas = doc.Descendants("p").Where(p => p.PreviousNode is XElement prev && prev.Name == "sec1" && (string)prev.Attribute("type") == "BBM");
                bool yesdropcap = true;
                if(targetParas!=null)
                {
                    foreach (var p in targetParas)
                    {
                        XText firstTextNode = p.DescendantNodes().OfType<XText>().FirstOrDefault();
                        if (firstTextNode != null && !string.IsNullOrWhiteSpace(firstTextNode.Value) && yesdropcap)
                        {
                            yesdropcap = false;
                            string originalText = firstTextNode.Value.TrimStart();
                            string firstChar = originalText.Substring(0, 1);
                            string remainingText = originalText.Substring(1);
                            XElement styledContent = new XElement("styled-content", new XAttribute("style-type", "dropcap"), firstChar);
                            firstTextNode.ReplaceWith(styledContent, new XText(remainingText));
                        }
                    }
                }

                CleanElement(ref doc, "//UnStructureGroupRef");
                CleanElement(ref doc, "//UnStructureRef");
                //RenameElement(ref doc, "//ref//x", "x1");//reference x changed to x1 -- nivetha
                foreach (XElement acs in doc.XPathSelectElements("//ref-list//citation/comment").Where(x => x.Value != null && !string.IsNullOrEmpty(x.Value) && Regex.IsMatch(x.Value, @"^http(s)?\:")).ToList())
                {
                    if (acs != null)
                    {
                        XElement uritag = new XElement("uri");
                        uritag.Add(acs.Nodes());
                        acs.AddAfterSelf(uritag);
                        acs.Remove();
                    }
                }
                foreach (XElement acs in doc.XPathSelectElements("//ref-list//citation//comment").Where(x => x.Value != null && x.Value.Any() && !string.IsNullOrEmpty(x.Value)).ToList())
                {
                    acs.AddAfterSelf(acs.Nodes());
                    acs.Remove();
                }
                foreach (XElement ele in doc.XPathSelectElements("//ref//x").ToList())//&& Regex.IsMatch(x.Value, @"(\.|\,|\;|\:|−|-|–|\u2013|\u2212|\u002D|\s*\(|\)|\d+)\s*")
                {
                    if (ele.Value != null)
                    {
                        if (ele.Value.Any() && !string.IsNullOrEmpty(ele.Value))
                        {
                            ele.AddAfterSelf(ele.Nodes());
                        }
                        else if (string.IsNullOrEmpty(ele.Value))
                        {
                            ele.AddAfterSelf(new XText(" "));
                        }
                        ele.Remove();
                    }
                }

                foreach (XElement citetal in doc.XPathSelectElements("//ref//addition-author", this._nsm).Where(x => x.Value.Any() && x.Value != null && !string.IsNullOrEmpty(x.Value) && Regex.IsMatch(x.Value.Trim(), @"^(\s*)et(\s*)al(\.)?(\s*)", RegexOptions.IgnoreCase)).ToList())
                {
                    citetal.Value = string.Empty;
                    citetal.Name = "etal";
                }


                foreach (XElement pElement in doc.XPathSelectElements("//ref//doi", this._nsm).Where(x => x.Value.Any() && x.Value != null && !string.IsNullOrEmpty(x.Value) && Regex.IsMatch(x.Value, @"^(doi(\.|\:|\;|\,)?\s*)?(((http(s)?\:\/\/((www\.)?(dx\.)?(doi\.)?org(\/|\:))?)?(http(s)?\:\/\/)?((www\.)?(dx\.)?(doi\.)?org(\/)?)?|doi)(\.|\:|\;|\,)?(\s*))?(doi(\.|\:|\;|\,)?\s*)?(10\.[0-9]{4,}/)")).Reverse())
                {
                    XNode node = pElement.PreviousNode;
                    if (node != null && node.NodeType == XmlNodeType.Text)
                    {
                        XText text = node as XText;
                        Match match = Regex.Match(text.Value, @"(\s+)(doi(\.|\:|\;|\,)?\s*)?((http(s)?\:\/\/((www\.)?(dx\.)?(doi\.)?org(\/|\:))?)?(http(s)?\:\/\/)?((www\.)?(dx\.)?(doi\.)?org(\/)?)?|doi)(\.|\:|\;|\,)?(\s*)(doi(\.|\:|\;|\,)?\s*)?", RegexOptions.IgnoreCase);
                        if (match.Success)
                        {
                            text.Value = Regex.Replace(text.Value, match.Value.TrimStart(' '), "", RegexOptions.IgnoreCase);
                            pElement.ReplaceWith(XElement.Parse(string.Format("<uri>{0}{1}</uri>", match.Value.TrimStart(' '), Regex.Replace(pElement.ToString(), @"\<(\/)?doi\>", "", RegexOptions.IgnoreCase)), LoadOptions.PreserveWhitespace));
                        }
                    }
                }

                foreach (XElement xele in doc.XPathSelectElements("//ref//url").Where(x => x.Value.Any() && Regex.IsMatch(x.Value, @"^(doi(\.|\:|\;|\,)?\s*)?((http(s)?\:\/\/(dx\.)?(doi\.)?org(\/|\:))?http(s)?\:\/\/(dx\.)?(doi\.)?org(\/)?|doi)(\.|\:|\;|\,)?(\s*)(doi(\.|\:|\;|\,)?\s*)?", RegexOptions.IgnoreCase)).ToList())
                {
                    if (xele != null)
                    {
                        xele.Name = "uri";
                    }
                }

                foreach (XElement pElement in doc.XPathSelectElements("//ref//uri", this._nsm).Where(x => x.Value.Any() && x.Value != null && !string.IsNullOrEmpty(x.Value) && Regex.IsMatch(x.Value, @"^(doi(\.|\:|\;|\,)?\s*)?(((http(s)?\:\/\/((www\.)?(dx\.)?(doi\.)?org(\/|\:))?)?(http(s)?\:\/\/)?((www\.)?(dx\.)?(doi\.)?org(\/)?)?|doi)(\.|\:|\;|\,)?(\s*))?(doi(\.|\:|\;|\,)?\s*)?(10\.[0-9]{4,}/)")).Reverse())
                {
                    XNode node = pElement.PreviousNode;
                    if (node != null && node.NodeType == XmlNodeType.Text)
                    {
                        XText text = node as XText;
                        Match match = Regex.Match(text.Value, @"(\s+)(doi(\.|\:|\;|\,)?\s*)?((http(s)?\:\/\/((www\.)?(dx\.)?(doi\.)?org(\/|\:))?)?(http(s)?\:\/\/)?((www\.)?(dx\.)?(doi\.)?org(\/)?)?|doi)(\.|\:|\;|\,)?(\s*)(doi(\.|\:|\;|\,)?\s*)?", RegexOptions.IgnoreCase);
                        if (match.Success)
                        {
                            text.Value = Regex.Replace(text.Value, match.Value.TrimStart(' '), "", RegexOptions.IgnoreCase);
                            pElement.AddFirst(match.Value.TrimStart(' '));
                        }
                    }
                }

                foreach (var reference in doc.XPathSelectElements("//bibliography/ref").ToList())
                {
                    string idValue = reference.Attribute("id")?.Value ?? "";
                    string labelValue = reference.Element("label")?.Value ?? "";
                    string idNumeric = Regex.Match(idValue, @"\d+").Value;
                    string labelNumeric = Regex.Match(labelValue, @"\d+").Value;

                    if (!string.IsNullOrEmpty(labelValue) && idNumeric != labelNumeric)
                    {
                        XElement spanTag = CommentTag2SpanTag("Please check Reference label mismatch.");
                        reference.Add(new XComment(this.GetOuterXML(spanTag)));
                    }
                }

                //GetCSLProces
                //sedRef(ref doc);
                //RenameElement(ref doc, "//postCode", "postal-code");
                #endregion
                #region sec bold issue
                foreach (XElement xEle in doc.XPathSelectElements("//p[@style='sec1']|//p[@style='sec2']|//p[@style='sec3']|//p[@style='sec4']|//p[@style='sec5']").ToList())
                {
                    if (xEle.Descendants("b").Any())
                    {
                        int eleCount = xEle.Elements().Where(ele => ele.Value.Length > 0).Count();
                        int boldeleCount = xEle.Descendants("b").Count();
                        if (eleCount > 1 && eleCount == boldeleCount)
                        {
                            List<XElement> elementList = xEle.Elements().ToList();
                            XElement b = new XElement("b");
                            foreach (XElement child in xEle.Elements().ToList())
                            {
                                if (child.Name == "b")
                                {
                                    b.Add(new XText(child.Value));
                                    child.Remove();
                                }
                                else if (child.Elements().Count() == 1 && child.Descendants("b").Any())
                                {
                                    b.Add(new XElement(child.Name) { Value = child.Value });
                                    child.Remove();
                                }
                                else
                                {
                                    XElement copy = XElement.Parse(child.ToString());
                                    b.Add(copy);
                                    child.Remove();
                                }
                            }
                            XElement root = XElement.Parse(xEle.ToString());
                            root.AddFirst(b);
                            xEle.ReplaceWith(root);
                        }
                    }
                }
                #endregion
                #region label [sec, fig, table]
                foreach (XElement xEle in doc.XPathSelectElements("//p[@style='Float-Caption']|//p[@style='Table_Caption']|//p[@style='Figure_Caption']|//p[@style='TextBox_Caption']|//p[@style='Appendix_Head']").ToList())
                {
                    if (xEle.Attribute("style").Value == "Table_Caption")
                    { RegexReplaceInXElement(ref doc, xEle, GlobalV._regExFloat, new XElement("label", new XAttribute("altId", "tab"))); }
                    else if (xEle.Attribute("style").Value == "Figure_Caption")
                    {
                        if (xEle.Value.Trim().ToLower().StartsWith("sch"))
                            RegexReplaceInXElement(ref doc, xEle, GlobalV._regExFloat, new XElement("label", new XAttribute("altId", "sch")));
                        else if (xEle.Value.Trim().ToLower().StartsWith("cha"))
                            RegexReplaceInXElement(ref doc, xEle, GlobalV._regExFloat, new XElement("label", new XAttribute("altId", "cha")));
                        else
                        {
                            RegexReplaceInXElement(ref doc, xEle, GlobalV._regExFloat, new XElement("label", new XAttribute("altId", "fig")));
                        }
                    }
                    else if (xEle.Attribute("style").Value == "TextBox_Caption")
                    { RegexReplaceInXElement(ref doc, xEle, GlobalV._regExFloat, new XElement("label", new XAttribute("altId", "box"))); }
                    else if (xEle.Attribute("style").Value == "Appendix_Head")
                    { RegexReplaceInXElement(ref doc, xEle, GlobalV._regExFloat, new XElement("label", new XAttribute("altId", "app"))); }
                }

                CleanElement(ref doc, "//b[child::label]");
                CleanElement(ref doc, "//i[child::label]");
                #endregion

                #region ACP Author 

                GetAuthorTagProcessed(ref doc);
                RenameElement(ref doc, "//p[@style='Authors']", "contrib-group");
                foreach (XElement xele in doc.XPathSelectElements("//name/xref").Reverse())
                {
                    xele.Parent.AddAfterSelf(xele);
                    xele.Remove();
                }
                #endregion
                #region Author information, affiliation in body part changed to x element.
                //foreach (XElement ele in doc.XPathSelectElements("//p[@class='s1']").ToList())
                //{
                //    if (Regex.IsMatch(ele.Value, @"AUTHOR INFORMATION", RegexOptions.IgnoreCase))
                //    {
                //        ele.ReplaceWith(new XElement("x", ele.Value));
                //        XNode nxt = ele.NextNode;
                //    }
                //}
                //List<XElement> laff = doc.XPathSelectElements("//affiliation").ToList();
                //laff.ForEach(aff =>
                //{
                //    XNode prev = aff.PreviousNode;
                //    if (prev != null && prev.NodeType == XmlNodeType.Element && ((XElement)prev).Name.LocalName != "contrib-group")
                //    {
                //        aff.ReplaceWith(new XElement("x", aff.Value));
                //    }
                //});
                #endregion
                #region ACP Affiliation 
                AffiliationStrucutre(ref doc); //karups
                RenameAttribute(ref doc, "//country[@key]", "key", "country");
                RenameElement(ref doc, "//postCode", "postal-code");
                ElementCoverAbove(ref doc, "//orgName", new XElement("organization"));
                RenameElement(ref doc, "//orgName[@type='department']", "department");
                RenameElement(ref doc, "//orgName[@type='laboratory']", "department");
                RenameElement(ref doc, "//orgName[@type='institution']", "institution");
                RenameElement(ref doc, "//addrLine", "street-address");
                RenameElement(ref doc, "//region", "state-csu");

                RenameElement(ref doc, "//settlement", "city");
                CleanElement(ref doc, "//affiliation/address");
                CleanElement(ref doc, "//correspondence//b");



                foreach (XElement ContrEle in doc.XPathSelectElements("//name/surname").ToList())
                {
                    if (ContrEle != null && string.IsNullOrEmpty(ContrEle.ToString()) && ContrEle.FirstNode.NextNode != null)
                    {
                        XNode Mainnod = ContrEle.FirstNode.NextNode;
                        while (Mainnod != null && Mainnod.NodeType == XmlNodeType.Element)
                        {
                            XNode xtemp = Mainnod.NextNode;
                            ContrEle.Parent.AddAfterSelf(Mainnod);
                            Mainnod.Remove();
                            Mainnod = xtemp;
                        }
                    }
                }

                #endregion

                #region ACP abstract
                ElementCoverBelow(ref doc, "//abstract[@class='Abstract_Head']", new XElement("title"));
                RenameElement(ref doc, "//p[@style='Abstract_sec']", "AbsSec");
                RenameElement(ref doc, "//p[@class='Abstract_Para']", "AbsPara");


                GroupElementBaseonNextElement(ref doc, "//abstract[@class='Abstract_Head']", new List<string>() { "AbsPara", "AbsSec" });
                RenameElement(ref doc, "//AbsPara", "p");
                ElementCoverBelow(ref doc, "//AbsSec", new XElement("p", new XAttribute("style", "S2")));
                foreach (XElement xElement in doc.XPathSelectElements("//AbsSec").ToList())
                {
                    XNode xNe = xElement.NextNode;
                    if (xNe != null && xNe.NodeType == XmlNodeType.Element && ((XElement)xNe).Name == "p")
                    {
                        xElement.Add(xNe); xNe.Remove();
                    }
                }
                CleanElement(ref doc, "//AbsSec");
                #endregion

                #region ACP Keyword       
                ElementCoverBelow(ref doc, "//kwdHead", new XElement("title"));
                //CleanElement(ref doc, "//kwd-group/i|//kwd-group//b|//kwd-group/sub/i|//kwd-group/sub/b|//kwd-group/sup/b|//kwd-group/sup/i|//kwd-group/sub|//kwd-group/sup");
                CleanElement(ref doc, "//kwd-group/i|//kwd-group//b|//kwd-group/sub/b|//kwd-group/sup/b");

                GetKeyWordTagProcessed(ref doc);
                XElement KeyTitle = doc.XPathSelectElements("//kwdHead").FirstOrDefault();
                if (KeyTitle != null)
                {
                    GroupElementBaseonNextElement(ref doc, "//kwdHead", new List<string>() { "kwd-group" });
                    this.CleanElement(ref doc, "//kwd-group");
                    RenameElement(ref doc, "//kwdHead", "kwd-group");
                }
                #endregion
                RenameElement(ref doc, "//xx", "p");

                foreach (XElement xele in doc.XPathSelectElements("//p[@style='Author_notes']").ToList())
                {
                    if (xele.PreviousNode != null && !Regex.IsMatch(((XElement)xele.PreviousNode).Value, @"^Author Contribution(s)?$"))
                    {
                        XElement note = new XElement("notes", new XAttribute("notes-type", "Author_notes"));
                        note.Add(xele.Nodes());
                        xele.AddAfterSelf(note);
                        xele.Remove();
                    }
                }

                foreach (XElement xele in doc.XPathSelectElements("//affiliation").Where(x => x.Descendants().Any() && x.Descendants("department").Any() && !x.Descendants("institution").Any()).ToList())
                {
                    if (xele.Descendants("department").Any())
                    {
                        xele.Descendants("department").FirstOrDefault().Name = "institution";
                    }
                }

                #region ACP Acknowledgement --- nivetha
                //ElementCoverBelow(ref doc, "//p[@style='Acknowledgement_Head']", new XElement("title"));
                //RenameElement(ref doc, "//p[@class='Acknowledgement_Head']", "ack");
                //RenameElement(ref doc, "//p[@class='Acknowledgement_Para']", "ackpara");
                GroupElementBaseonNextElement(ref doc, "//p[@style='Acknowledgement_Head']", new List<string>() { "ackpara" });
                //RenameElement(ref doc, "//ackpara", "p");
                AttributeUpdate(doc, "//p[@style='Acknowledgement_Head']", "style", "S1");//Acknowledgement_Head
                AttributeUpdate(doc, "//p[@style='Acknowledgement_Para']", "style", "myPara");

                //foreach (XElement ackp in doc.XPathSelectElements("//p[@class='Acknowledgement_Para']").ToList())
                //{
                //    XElement ele = doc.XPathSelectElements("//ack").FirstOrDefault();
                //    ele.Add(ackp);
                //    ackp.Remove();
                //    RemoveAttribute(ref doc, "//p[@class='Acknowledgement_Para']", "class");
                //    RemoveAttribute(ref doc, "//p[@style='Acknowledgement_Para']", "style");
                //}

                #endregion
                //Supporting_Information_head
                AttributeUpdate(doc, "//p[@style='Supporting_Information_head']", "style", "S1");//Acknowledgement_Head

                //GroupElementBaseonNextElement(ref doc, "//correspondence", new List<string>() { "CorrPara" });
                XElement Doccontrib = doc.XPathSelectElements("//contrib-group").FirstOrDefault();
                XElement DocTitle = doc.XPathSelectElements("//title[@class='DocTitle_En']").FirstOrDefault();

                if (doc.XPathSelectElements("//CorrAuth").Count() > 0 || doc.XPathSelectElements("//CorrPara").Count() > 0)
                {
                    XElement newcorr = new XElement("correspondence");
                    bool supfundcorr = false;
                    foreach (XElement corvalx in doc.XPathSelectElements("//CorrAuth").ToList())
                    {
                        if (corvalx != null && !string.IsNullOrEmpty(corvalx.ToString()))
                        {
                            //if (!supfundcorr && corvalx.Descendants("sup").Any() && corvalx.Descendants("sup") != null && Regex.IsMatch(corvalx.ToString(), @"^(\s*)<([^<>]+?)>(\s*)<sup>"))
                            //{
                            //    supfundcorr = true;
                            //    newcorr.AddFirst(corvalx.Descendants("sup").FirstOrDefault());
                            //    corvalx.Descendants("sup").FirstOrDefault().Remove();
                            //}
                            //else if (!supfundcorr && Regex.IsMatch(corvalx.ToString(), @"^(\<([^<>]+?)\>)(\s*)([\(\[]*([\u002A]+)[\)\]\.,\s]*)"))
                            //{
                            //    var textNodes = corvalx.Nodes().OfType<XText>().ToList();
                            //    var MainReg = new Regex(@"^(\s*)([\(\[]*([\u002A]+)[\)\]\.,\s]*)", RegexOptions.IgnoreCase);
                            //    for (int i = 0; i < textNodes.Count; i++)
                            //    {
                            //        XText textNode = textNodes[i];
                            //        string textValue = textNode.Value;

                            //        if (MainReg.IsMatch(textValue))
                            //        {
                            //            Match match = MainReg.Match(textValue);
                            //            string asterisk = match.Value; 
                            //            XElement superscript = new XElement("label", asterisk);
                            //            string remainingText = MainReg.Replace(textValue, "", 1); 
                            //            XText newTextNode = new XText(remainingText);
                            //            textNode.ReplaceWith(superscript, newTextNode);
                            //        }
                            //    }
                            //}
                            ////newcorr.Add(corvalx.Nodes());
                                        newcorr.Add(corvalx);
                            corvalx.Remove();
                        }
                    }
                    foreach (XElement cotvalx in doc.XPathSelectElements("//CorrPara").ToList())
                    {
                        if (cotvalx != null && !string.IsNullOrEmpty(cotvalx.ToString()))
                        {
                            //if (!supfundcorr && cotvalx.Descendants("sup").Any() && cotvalx.Descendants("sup") != null && Regex.IsMatch(cotvalx.ToString(), @"^(\s*)<([^<>]+?)>(\s*)<sup>"))
                            //{
                            //    supfundcorr = true;
                            //    newcorr.AddFirst(cotvalx.Descendants("sup"));
                            //    cotvalx.Descendants("sup").Remove();
                            //}
                            //else if (!supfundcorr && Regex.IsMatch(cotvalx.ToString(), @"^(\<CorrPara([^<>]+?)\>)(\s*)([\(\[]*([\u002A]+)[\)\]\.,\s]*)"))
                            //{
                            //    var textNodes = cotvalx.Nodes().OfType<XText>().ToList();
                            //    var MainReg = new Regex(@"^(\s*)([\(\[]*([\u002A]+)[\)\]\.,\s]*)", RegexOptions.IgnoreCase);
                            //    for (int i = 0; i < textNodes.Count; i++)
                            //    {
                            //        XText textNode = textNodes[i];
                            //        string textValue = textNode.Value;

                            //        if (MainReg.IsMatch(textValue))
                            //        {
                            //            Match match = MainReg.Match(textValue);
                            //            string asterisk = match.Value; // Should be "*"

                            //            XElement superscript = new XElement("label", asterisk);

                            //            string remainingText = MainReg.Replace(textValue, "", 1); // Replace the first occurrence only

                            //            XText newTextNode = new XText(remainingText);

                            //            textNode.ReplaceWith(superscript, newTextNode);
                            //        }
                            //    }
                            //}
                            //newcorr.Add(cotvalx.Nodes());
                            newcorr.Add(cotvalx);
                            cotvalx.Remove();
                        }
                    }

                    if ((DocTitle != null && Doccontrib != null) || (DocTitle == null && Doccontrib != null))
                    {
                        Doccontrib.AddAfterSelf(newcorr);
                    }
                    else if (DocTitle != null && Doccontrib == null)
                    {
                        DocTitle.AddAfterSelf(newcorr);
                    }
                }
                //karups

                XElement Misscorr = doc.XPathSelectElements("//correspondence").FirstOrDefault();
                if (Misscorr == null)
                {
                    XElement newcorr = new XElement("correspondence");
                    newcorr.Add(XElement.Parse("<Main><label>*</label>Corresponding Author:</Main>").Nodes());
                    if ((DocTitle != null && Doccontrib != null) || (DocTitle == null && Doccontrib != null))
                    {
                        Doccontrib.AddAfterSelf(newcorr);
                    }
                    else if (DocTitle != null && Doccontrib == null)
                    {
                        DocTitle.AddAfterSelf(newcorr);
                    }
                    XElement spanTag = CommentTag2SpanTag("Corresponding author by Tool.");
                    newcorr.Add(new XComment(this.GetOuterXML(spanTag)));
                }
                
                foreach (XElement ele in doc.XPathSelectElements("//CorrAuth|//CorrPara").Where(x => Regex.IsMatch(x.Value, @"^([\(\[]*([\u002A*]+)[\)\]\.,\s]*)", RegexOptions.IgnoreCase)).ToList())
                {
                    if (Regex.IsMatch(ele.ToString(), @"^(\s*)<([^<>]+?)>(\s*)<sup>"))
                    {
                        XElement suppval = ele.Descendants("sup").FirstOrDefault();
                        if (suppval != null && !string.IsNullOrEmpty(suppval.Value))
                        {
                            suppval.Name = "label";
                        }
                    }
                    else if (Regex.IsMatch(ele.ToString(), @"^(\s*)<([^<>]+?)>(\s*)<b>"))
                    {
                        XElement suppval = ele.Descendants("b").FirstOrDefault();
                        if (suppval != null && !string.IsNullOrEmpty(suppval.Value))
                        {
                            suppval.Name = "label";
                        }
                    }
                    else
                    {
                        if (ele.Nodes().Count() > 0)
                        {
                            foreach (XNode xTar in ele.Nodes().Where(x => x.NodeType == XmlNodeType.Text && Regex.IsMatch(x.ToString(), @"^([\(\[]*([\u002A*]+)[\)\]\.,\s]*)")))
                            {
                                string tarval = xTar.ToString();
                                var MainReg = new Regex(@"^([\(\[]*([\u002A*]+)[\)\]\.,\s]*)", RegexOptions.IgnoreCase);
                                var figval = MainReg.Match(xTar.ToString()).Value;
                                string asterisk = figval.ToString();
                                XElement superscript = new XElement("label", asterisk);
                                string remainingText = MainReg.Replace(tarval, "", 1); 
                                XText newTextNode = new XText(remainingText);
                                xTar.ReplaceWith(superscript, newTextNode);
                            }
                        }
                    }
                }


                foreach (XElement corr in doc.XPathSelectElements("//correspondence|//CorrAuth|//CorrPara").ToList())
                {
                    if (corr.Descendants("sup")?.FirstOrDefault() == null && !Regex.IsMatch(corr.Value,@"(\s*)\u002A"))
                    {
                        corr.AddFirst(new XElement("label", "*"));
                        /* changed this by Saravanan on 29 Nov, 2024 */
                        XElement spanTag = CommentTag2SpanTag("* added in Corresponding author by Tool.");
                        corr.Add(new XComment(this.GetOuterXML(spanTag)));
                        //XComment cmt = new XComment("* added in Corresponding author by Tool.");
                        //corr.Add(cmt);
                    }
                }

                foreach (XElement Tablcorr in doc.XPathSelectElements("//table").ToList())
                {
                    if (Tablcorr.Descendants("inline-graphic").Count() > 2)
                    {
                        XElement TabEntry = Tablcorr.Descendants().Where(x => x.Name.LocalName == "p").FirstOrDefault();
                        XElement spanTag = CommentTag2SpanTag("Morethan One Inline Image presented in this table.");
                        TabEntry.Add(new XComment(this.GetOuterXML(spanTag)));
                    }
                }

                foreach (XElement GrapAbsHead in doc.XPathSelectElements("//p[@class='Graphical_Abstract_Head']").Where(x=>x.Value.Any() && x.Value!=null && !string.IsNullOrEmpty(x.Value) && !Regex.IsMatch(x.Value, "GRAPHICAL ABSTRACT",RegexOptions.IgnoreCase)).ToList())
                {
                    GrapAbsHead.Name = "synoppara";
                }

                #region ACP Synopsis
                //this.ElementCoverBelow(ref doc, "//p[@class='Synopsis_Head']", new XElement("title"));

                foreach (XElement synparagrap in doc.XPathSelectElements("//p[@class='Synopsis_Para']/graphic").ToList())
                {
                    XElement xtagdum = new XElement("x", "Toc Graphic");
                    synparagrap.Parent.AddBeforeSelf(xtagdum);
                    synparagrap.Remove();
                }

                RenameElement(ref doc, "//p[@class='Synopsis_Para']", "synoppara");

                foreach (XElement abssym in doc.XPathSelectElements("//p[@class='Synopsis_Head']").Where(x => x.Value.Any() && x.Value != null && !string.IsNullOrEmpty(x.Value) && Regex.IsMatch(x.Value, @"Lay Abstract")).ToList())
                {
                    abssym.Add(new XAttribute("type", "short"));
                    XElement newhead = new XElement("title");
                    newhead.Add(abssym.Nodes());
                    abssym.Value = string.Empty;
                    abssym.Add(newhead);
                }

                XElement SynopTitle = doc.XPathSelectElements("//p[@class='Synopsis_Head']").FirstOrDefault();
                XElement SynopPara = doc.XPathSelectElements("//synoppara").FirstOrDefault();
                if (SynopTitle == null && SynopPara != null)
                {
                    XElement FstPara = new XElement("p", new XAttribute("class", "Synopsis_Head"));
                    FstPara.Value = "Synopsis";
                    SynopPara.AddBeforeSelf(FstPara);
                }

                ElementCoverBelow(ref doc, "//p[@class='Synopsis_Head']", new XElement("title"));

                if (doc.XPathSelectElements("//p[@class='Synopsis_Head']").Count() == 1)
                {
                    XElement FndSynopTitle = doc.XPathSelectElements("//p[@class='Synopsis_Head']").FirstOrDefault();
                    foreach (XElement Repsynoppara in doc.XPathSelectElements("//synoppara").Reverse().ToList())
                    {
                        FndSynopTitle.AddAfterSelf(Repsynoppara);
                        Repsynoppara.Remove();
                    }
                }

                GroupElementBaseonNextElement(ref doc, "//p[@class='Synopsis_Head']", new List<string>() { "synoppara" });
                RenameElement(ref doc, "//p[@class='Synopsis_Head']", "synopsis");

                XElement SynopHead = doc.XPathSelectElements("//synopsis[@type='short']").FirstOrDefault();
                if (SynopHead != null)
                {
                    RenameElement(ref doc, "//synoppara", "p");
                }

                //AttributeUpdate(doc, "//synopsis[@class='Synopsis_Head']", "style", "synopsis");
                //Acknowledgement_Head
                #endregion

                #region ACP Table
                CleanElement(ref doc, "//table[child::tgroup]");
                AttributeUpdate(doc, "//p[@style='Table_Caption']", "style", "Float-Caption");
                RemoveAttribute(ref doc, "//th[@style]|//tr[@style]|//td[@style]", "style");
                RenameElement(ref doc, "//p[@style='Table_Footnote']", "table-note");
                RenameElement(ref doc, "//p[@style='Figure_Footnote']", "figure-note");
                RenameElement(ref doc, "//p[@style='Table_Legend']", "table-note");
                RenameElement(ref doc, "//p[@style='Figure_Legend']", "figure-note");
                #endregion

                #region ACP Figure

                AttributeUpdate(doc, "//p[@style='Figure_Caption']", "style", "Float-Caption");

                AttributeUpdate(doc, "//p[@style='TextBox_Caption']", "style", "Float-Caption");

                #endregion

                #region ACP Footnote and Endnote
                this.ElementCoverAbove(ref doc, "//FootnoteText", new XElement("fn-group", new XAttribute("content-type", "footnotes")));
                this.ElementCoverAbove(ref doc, "//EndnoteText", new XElement("fn-group", new XAttribute("content-type", "endnotes")));

                #endregion
                #region ACP Box
                //this.RenameElement(ref doc, "//p[@class='TextBox_Caption']", "box");
                #endregion
                #region ACP Appendix
                AttributeUpdate(doc, "//p[@style='Appendix_Head']", "style", "A1");
                #endregion
                #region ACP Display_Quotes
                this.RenameElement(ref doc, "//p[@class='Display_Quotes']", "disp-quote");
                this.ElementCoverBelow(ref doc, "//disp-quote", new XElement("p"));
                #endregion

                #region ACP Abbreviation - /* Implemented LLM procedure, modified by Saravanan on Dec 18, 2024 */

                this.RenameElement(ref doc, "//p[@class='Abbreviation_Head']", "def-list");
                this.ElementCoverBelow(ref doc, "//def-list[@class='Abbreviation_Head']", new XElement("title"));//new XElement("ce_keywords", new XAttribute("class", "abr")), false);
                this.RenameElement(ref doc, "//p[@class='Abbreviation'or @class='Abbreviation_Para']", "def-item");
                foreach (XElement Deflabel in doc.XPathSelectElements("//def-item/label[@format='bullet']").ToList())
                {
                    Deflabel.Remove();
                }
                GetAbbreviationDef(ref doc);
                foreach (XElement ele in doc.XPathSelectElements("//def-item").Where(p => p.Value == "\n").ToList())
                {
                    ele.Remove();
                }

                /* Implemented LLM procedure, modified by Saravanan on Dec 18, 2024 */
                //Char[] trimChars = { ' ', '.' };
                //XElement abbHead = doc.Descendants("def-list").Where(e => e.Attributes("class").Any() && e.Attribute("class").Value.ToLower().Trim() == "abbreviation_head").FirstOrDefault();
                //if (abbHead != null && abbHead.Descendants("def-item").Count() <= 0)
                //{
                //    XElement abbPara = (XElement)abbHead.NextNode;
                //    string llmOutText = AIProcess.AbbreviationQuery(abbPara.Value.Trim(trimChars), "ACEQuery_Abbreviation");
                //    if (!llmOutText.Contains("<def-item>"))
                //    {
                //        llmOutText = "";
                //        llmOutText = AIProcess.AbbreviationQuery(abbPara.Value.Trim(trimChars), "ACEQuery_Abbreviation");

                //    }
                //    if (!string.IsNullOrEmpty(llmOutText) && llmOutText.Contains("<def-item>"))
                //    {
                //        XElement llmOut = XElement.Parse(llmOutText);
                //        abbHead.Add(llmOut.Nodes());
                //        abbPara.Remove();
                //    }
                //}

                //foreach (XElement xEle in doc.XPathSelectElements("//def-item").ToList())
                //{
                //    XElement deflist = doc.XPathSelectElements("//def-list").FirstOrDefault();

                //    if (deflist != null && xEle.NodeType == XmlNodeType.Element)
                //    {
                //        deflist.Add(xEle);
                //        xEle.Remove();
                //    }
                //}

                foreach (XElement xEle in doc.XPathSelectElements("//def-list").ToList())
                {
                    XNode xNext = xEle.NextNode;
                    while (xNext != null && xNext.NodeType == XmlNodeType.Element)
                    {
                        if (((XElement)xNext).Name.LocalName == "def-item")
                        {
                            xEle.Add(xNext);
                            xNext.Remove();
                        }
                        else
                        {
                            break;
                        }
                        xNext = xEle.NextNode;
                    }
                }

                foreach (XElement xAbbSep in doc.XPathSelectElements("//def-list/title"))
                {
                    string TabSep = string.Empty;
                    string AbbSep = string.Empty;
                    foreach (XElement unknotag in xAbbSep.Descendants("UnKnownTag").ToList())
                    {
                        if (string.IsNullOrEmpty(TabSep) && xAbbSep.Value.Contains("table to text"))
                        {
                            TabSep = "1-col";
                        }
                        if (string.IsNullOrEmpty(AbbSep) && xAbbSep.Value.Contains("splitted by colon"))
                        {
                            AbbSep = ":";
                        }
                        if (string.IsNullOrEmpty(AbbSep) && xAbbSep.Value.Contains("splitted by comma"))
                        {
                            AbbSep = ",";
                        }
                        if (string.IsNullOrEmpty(AbbSep) && xAbbSep.Value.Contains("splitted by dash"))
                        {
                            AbbSep = "-";
                        }
                        if (string.IsNullOrEmpty(AbbSep) && xAbbSep.Value.Contains("splitted by tab"))
                        {
                            TabSep = string.Empty;
                        }
                        unknotag.Remove();
                    }
                    if(string.IsNullOrEmpty(TabSep) && !string.IsNullOrEmpty(AbbSep))
                    {
                        TabSep = "para";
                    }
                    if (!string.IsNullOrEmpty(AbbSep) && xAbbSep.Parent != null)
                    {
                        string attrValue = $"{TabSep}; delimiter-char: {AbbSep}";
                        xAbbSep.Parent.SetAttributeValue("specific-use", attrValue);
                    }
                }


                XElement xAbbHead = doc.XPathSelectElement("//def-list[@class='Abbreviation_Head']/title");
                if (xAbbHead != null && Regex.IsMatch(xAbbHead.Value, @"Abbreviations:\s?", RegexOptions.IgnoreCase))
                {
                    xAbbHead.Value = "Abbreviations";
                }
                #endregion//karupps

                #region ACP Nomenclature/def-list
                AttributeUpdate(doc, "//p[@style='Nomenclature_Head']", "style", "S1");
                this.RenameElement(ref doc, "//p[@class='Nomenclature_Head']", "def-list");
                AttributeUpdate(doc, "//def-list[@class='Nomenclature_Head']", "display-style", "1-col");
                this.ElementCoverBelow(ref doc, "//def-list[@class='Nomenclature_Head']", new XElement("title"));
                foreach (XElement xEle in doc.XPathSelectElements("//def-list").ToList())
                {
                    XNode xNext = xEle.NextNode;
                    while (xNext != null && xNext.NodeType == XmlNodeType.Element)
                    {
                        if (((XElement)xNext).Name.LocalName == "def-list") break;
                        if (((XElement)xNext).Name.LocalName == "bibliography") break;
                        if (((XElement)xNext).Name.LocalName == "fn-group") break;
                        if (((XElement)xNext).Name.LocalName == "tgroup") break;
                        if (((XElement)xNext).Name.LocalName == "p") break;
                        if (((XElement)xNext).Name.LocalName == "abstract") break;

                        //if (((XElement)xNext).Name.LocalName == "p" && ((XElement)xNext).HasAttributes && ((XElement)xNext).Attributes("class").Any() && ((XElement)xNext).Attribute("class").Value.ToLower() == "sec1") break;
                        xEle.Add(xNext);
                        xNext.Remove();
                        xNext = xEle.NextNode;
                    }
                }
                this.RenameElement(ref doc, "//def-list/p[@class='myPara']", "def-item");
                GetAbbreviationDef(ref doc);
                #endregion

                #region ACP Equation
                AttributeUpdate(doc, "//p[@style='Omath_With_No']|//p[@style='Omath_Without_No']", "style", "display-math");

                try
                {
                    foreach (XElement dispele in doc.XPathSelectElements("//ACPMML").ToList())//nivetha
                    {
                        if (dispele.Parent?.FirstAttribute?.Value == "Omath_With_No" || dispele.Parent?.FirstAttribute?.Value == "Omath_Without_No")
                        {
                            XNode val = null;
                            bool Labelupdate = false;

                            if (dispele.NextNode != null)
                            {
                                val = dispele.NextNode;
                            }
                            if (dispele.NextNode?.NextNode != null)
                            {
                                val = dispele.NextNode.NextNode;
                            }

                            Regex reg = new Regex(@"^(\s*)(\t)?(\s*)(\.|\,|\;|\;)?([-]{2,})?(\s*)(Eq(uatio)?(n)?(\.)?)?(\s*)(\(|\[|\{)?(\s*)(Eq(uatio)?(n)?(\.)?)?(\s*)((\d+)([a-z])?)(\s*)(\)|\]|\})?(\s*)(\.|\,|\;|\;)?([-]{2,})?(\s*)(\t)?(\s*)$", RegexOptions.IgnoreCase);
                            if (val != null && !string.IsNullOrEmpty(val.ToString()) && !Regex.IsMatch(val.ToString(), "<uncertain"))
                            {
                                Match label = null;
                                XNode xEText = val;
                                XNode xText = val;
                                string FindText = null;
                                if (xEText != null && xEText.NodeType == XmlNodeType.Element)
                                {
                                    FindText = ((XElement)xEText).Value;
                                }
                                if (xText != null && xText.NodeType == XmlNodeType.Text)
                                {
                                    FindText = ((XText)xText).Value;
                                }
                                label = reg.Match(FindText);

                                if (label.Success && !Labelupdate)
                                {
                                    string sLabel = Regex.Match(val.ToString(), @"(\s*)(\t)?(\s*)(\.|\,|\;|\;)?([-]{2,})?(\s*)(Eq(uatio)?(n)?(\.)?)?(\s*)(\(|\[|\{)?(\s*)(Eq(uatio)?(n)?(\.)?)?(\s*)((\d+)([a-z])?)(\s*)(\)|\]|\})?(\s*)(\.|\,|\;|\;)?([-]{2,})?(\s*)(\t)?(\s*)", RegexOptions.IgnoreCase).Value.TrimEnd();
                                    if (val != null && !string.IsNullOrEmpty(sLabel))
                                    {
                                        if (xEText != null && xEText.NodeType == XmlNodeType.Element)
                                        {
                                            ((XElement)xEText).Value = ((XElement)xEText).Value.Remove(((XElement)xEText).Value.Length - sLabel.Length, sLabel.Length);
                                        }
                                        if (xText != null && xText.NodeType == XmlNodeType.Text)
                                        {
                                            ((XText)xText).Value = ((XText)xText).Value.Remove(((XText)xText).Value.Length - sLabel.Length, sLabel.Length);
                                        }
                                        if (Regex.IsMatch(sLabel, @"(\s*)(\t)?(\s*)(\.|\,|\;|\;)?([-]{2,})?(\s*)(Eq(uatio)?(n)?(\.)?)?(\s*)(\(|\[|\{)?(\s*)(Eq(uatio)?(n)?(\.)?)?(\s*)((\d+)([a-z])?)(\s*)(\)|\]|\})?(\s*)(\.|\,|\;|\;)?([-]{2,})?(\s*)(\t)?(\s*)", RegexOptions.IgnoreCase))
                                        {
                                            sLabel = Regex.Replace(sLabel, @"(\s*)(\t)?(\s*)(\.|\,|\;|\;)?([-]{2,})?(\s*)(Eq(uatio)?(n)?(\.)?)?(\s*)(\(|\[|\{)?(\s*)(Eq(uatio)?(n)?(\.)?)?(\s*)((\d+)([a-z])?)(\s*)(\)|\]|\})?(\s*)(\.|\,|\;|\;)?([-]{2,})?(\s*)(\t)?(\s*)", "$19", RegexOptions.IgnoreCase);
                                        }
                                        XElement eleName = new XElement("label", sLabel.Trim());
                                        val.AddAfterSelf(eleName);
                                    }
                                }
                            }
                        }
                    }

                    foreach (XElement dispele in doc.XPathSelectElements("//ACPMML").ToList())//nivetha
                    {
                        if (dispele.Parent?.FirstAttribute?.Value == "Omath_With_No" || dispele.Parent?.FirstAttribute?.Value == "Omath_Without_No")
                        {
                            XNode val = null;
                            bool Labelupdate = false;

                            if (dispele.PreviousNode != null)
                            {
                                val = dispele.PreviousNode;
                            }
                            if (dispele.PreviousNode?.PreviousNode != null)
                            {
                                val = dispele.PreviousNode.PreviousNode;
                            }

                            Regex reg = new Regex(@"^(\s*)(\t)?(\s*)(\.|\,|\;|\;)?([-]{2,})?(\s*)(Eq(uatio)?(n)?(\.)?)?(\s*)(\(|\[|\{)?(\s*)(Eq(uatio)?(n)?(\.)?)?(\s*)((\d+)([a-z])?)(\s*)(\)|\]|\})?(\s*)(\.|\,|\;|\;)?([-]{2,})?(\s*)(\t)?(\s*)$", RegexOptions.IgnoreCase);
                            if (val != null && !string.IsNullOrEmpty(val.ToString()) && !Regex.IsMatch(val.ToString(), "<uncertain"))
                            {
                                Match label = null;
                                XNode xEText = val;
                                XNode xText = val;
                                string FindText = null;
                                if (xEText != null && xEText.NodeType == XmlNodeType.Element)
                                {
                                    FindText = ((XElement)xEText).Value;
                                }
                                if (xText != null && xText.NodeType == XmlNodeType.Text)
                                {
                                    FindText = ((XText)xText).Value;
                                }
                                label = reg.Match(FindText);

                                if (label.Success && !Labelupdate)
                                {
                                    string sLabel = Regex.Match(val.ToString(), @"(\s*)(\t)?(\s*)(\.|\,|\;|\;)?([-]{2,})?(\s*)(Eq(uatio)?(n)?(\.)?)?(\s*)(\(|\[|\{)?(\s*)(Eq(uatio)?(n)?(\.)?)?(\s*)((\d+)([a-z])?)(\s*)(\)|\]|\})?(\s*)(\.|\,|\;|\;)?([-]{2,})?(\s*)(\t)?(\s*)", RegexOptions.IgnoreCase).Value.TrimEnd();
                                    if (val != null && !string.IsNullOrEmpty(sLabel))
                                    {
                                        if (xEText != null && xEText.NodeType == XmlNodeType.Element)
                                        {
                                            ((XElement)xEText).Value = ((XElement)xEText).Value.Remove(((XElement)xEText).Value.Length - sLabel.Length, sLabel.Length);
                                        }
                                        if (xText != null && xText.NodeType == XmlNodeType.Text)
                                        {
                                            ((XText)xText).Value = ((XText)xText).Value.Remove(((XText)xText).Value.Length - sLabel.Length, sLabel.Length);
                                        }
                                        if (Regex.IsMatch(sLabel, @"(\s*)(\t)?(\s*)(\.|\,|\;|\;)?([-]{2,})?(\s*)(Eq(uatio)?(n)?(\.)?)?(\s*)(\(|\[|\{)?(\s*)(Eq(uatio)?(n)?(\.)?)?(\s*)((\d+)([a-z])?)(\s*)(\)|\]|\})?(\s*)(\.|\,|\;|\;)?([-]{2,})?(\s*)(\t)?(\s*)", RegexOptions.IgnoreCase))
                                        {
                                            sLabel = Regex.Replace(sLabel, @"(\s*)(\t)?(\s*)(\.|\,|\;|\;)?([-]{2,})?(\s*)(Eq(uatio)?(n)?(\.)?)?(\s*)(\(|\[|\{)?(\s*)(Eq(uatio)?(n)?(\.)?)?(\s*)((\d+)([a-z])?)(\s*)(\)|\]|\})?(\s*)(\.|\,|\;|\;)?([-]{2,})?(\s*)(\t)?(\s*)", "$19", RegexOptions.IgnoreCase);
                                        }
                                        XElement eleName = new XElement("label", sLabel.Trim());
                                        dispele.AddAfterSelf(eleName);
                                    }
                                }
                            }
                        }
                    }

                    foreach (XElement dispele in doc.XPathSelectElements("//ACPMML").ToList())//nivetha math with text
                    {
                        if (dispele.Parent?.FirstAttribute?.Value == "Omath_With_No" || dispele.Parent?.FirstAttribute?.Value == "Omath_Without_No")
                        {
                            XNode preval = null;

                            if (dispele.PreviousNode != null && !Regex.IsMatch(dispele.PreviousNode.ToString(), "<label>"))
                            {
                                preval = dispele.PreviousNode;
                            }
                            if (dispele.PreviousNode?.PreviousNode != null && !Regex.IsMatch(dispele.PreviousNode?.PreviousNode.ToString(), "<label>"))
                            {
                                preval = dispele.PreviousNode.PreviousNode;
                            }

                            XNode nexval = null;

                            if (dispele.NextNode != null && !Regex.IsMatch(dispele.NextNode.ToString(), "<label>"))
                            {
                                nexval = dispele.NextNode;
                            }
                            if (dispele.NextNode?.NextNode != null && !Regex.IsMatch(dispele.NextNode?.NextNode.ToString(), "<label>"))
                            {
                                nexval = dispele.NextNode.NextNode;
                            }


                            Regex nexreg = new Regex(@"(\s*)(\t)?(\s*)(\.|\,|\;|\;)?([-]{2,})?(\s*)(Eq(uatio)?(n)?(\.)?)?(\s*)(\(|\[|\{)?(\s*)(Eq(uatio)?(n)?(\.)?)?(\s*)((\d+)([a-z])?)(\s*)(\)|\]|\})?(\s*)(\.|\,|\;|\;)?([-]{2,})?(\s*)(\t)?(\s*)$", RegexOptions.IgnoreCase);
                            if (nexval != null && !string.IsNullOrEmpty(nexval.ToString()))
                            {
                                Match label = null;
                                XNode nexEText = nexval;
                                XNode nexText = nexval;
                                string FindText = null;
                                if (nexEText != null && nexEText.NodeType == XmlNodeType.Element)
                                {
                                    FindText = ((XElement)nexEText).Value;
                                }
                                if (nexText != null && nexText.NodeType == XmlNodeType.Text)
                                {
                                    FindText = ((XText)nexText).Value;
                                }
                                label = nexreg.Match(FindText);

                                if (label.Success)
                                {
                                    string sLabel = Regex.Match(nexval.ToString(), @"(\s*)(\t)?(\s*)(\.|\,|\;|\;)?([-]{2,})?(\s*)(Eq(uatio)?(n)?(\.)?)?(\s*)(\(|\[|\{)?(\s*)(Eq(uatio)?(n)?(\.)?)?(\s*)((\d+)([a-z])?)(\s*)(\)|\]|\})?(\s*)(\.|\,|\;|\;)?([-]{2,})?(\s*)(\t)?(\s*)$", RegexOptions.IgnoreCase).Value.TrimEnd();
                                    if (nexval != null && !string.IsNullOrEmpty(sLabel))
                                    {
                                        if (nexEText != null && nexEText.NodeType == XmlNodeType.Element)
                                        {
                                            ((XElement)nexEText).Value = ((XElement)nexEText).Value.Remove(((XElement)nexEText).Value.Length - sLabel.Length, sLabel.Length);
                                        }
                                        if (nexText != null && nexText.NodeType == XmlNodeType.Text)
                                        {
                                            ((XText)nexText).Value = ((XText)nexText).Value.Remove(((XText)nexText).Value.Length - sLabel.Length, sLabel.Length);
                                        }
                                        if (Regex.IsMatch(sLabel, @"(\s*)(\t)?(\s*)(\.|\,|\;|\;)?([-]{2,})?(\s*)(Eq(uatio)?(n)?(\.)?)?(\s*)(\(|\[|\{)?(\s*)(Eq(uatio)?(n)?(\.)?)?(\s*)((\d+)([a-z])?)(\s*)(\)|\]|\})?(\s*)(\.|\,|\;|\;)?([-]{2,})?(\s*)(\t)?(\s*)", RegexOptions.IgnoreCase))
                                        {
                                            sLabel = Regex.Replace(sLabel, @"(\s*)(\t)?(\s*)(\.|\,|\;|\;)?([-]{2,})?(\s*)(Eq(uatio)?(n)?(\.)?)?(\s*)(\(|\[|\{)?(\s*)(Eq(uatio)?(n)?(\.)?)?(\s*)((\d+)([a-z])?)(\s*)(\)|\]|\})?(\s*)(\.|\,|\;|\;)?([-]{2,})?(\s*)(\t)?(\s*)", "$19", RegexOptions.IgnoreCase);
                                        }
                                        XElement eleName = new XElement("label", sLabel.Trim());
                                        dispele.Parent.Add(eleName);
                                    }
                                }
                                XElement math = new XElement("Text2MathML");
                                if (nexEText != null && !string.IsNullOrEmpty(nexEText.ToString()) && nexEText.ToString() != " " && nexEText.NodeType == XmlNodeType.Element)
                                {
                                    math.Add(nexEText);
                                    nexEText.AddAfterSelf(math);
                                    nexEText.Remove();
                                }
                                if (nexText != null && !string.IsNullOrEmpty(nexText.ToString()) && nexText.ToString() != " " && nexText.NodeType == XmlNodeType.Text)
                                {
                                    math.Add(nexText);
                                    nexText.AddAfterSelf(math);
                                    nexText.Remove();
                                }
                            }

                            Regex prereg = new Regex(@"^(\s*)(\t)?(\s*)(\.|\,|\;|\;)?([-]{2,})?(\s*)(Eq(uatio)?(n)?(\.)?)?(\s*)(\(|\[|\{)?(\s*)(Eq(uatio)?(n)?(\.)?)?(\s*)((\d+)([a-z])?)(\s*)(\)|\]|\})?(\s*)(\.|\,|\;|\;)?([-]{2,})?(\s*)(\t)?(\s*)", RegexOptions.IgnoreCase);
                            if (preval != null && !string.IsNullOrEmpty(preval.ToString()))
                            {
                                Match label = null;
                                XNode preEText = preval;
                                XNode preText = preval;
                                string FindText = null;
                                if (preEText != null && preEText.NodeType == XmlNodeType.Element)
                                {
                                    FindText = ((XElement)preEText).Value;
                                }
                                if (preText != null && preText.NodeType == XmlNodeType.Text)
                                {
                                    FindText = ((XText)preText).Value;
                                }
                                label = prereg.Match(FindText);

                                if (label.Success)
                                {
                                    string sLabel = Regex.Match(preval.ToString(), @"^(\s*)(\t)?(\s*)(\.|\,|\;|\;)?([-]{2,})?(\s*)(Eq(uatio)?(n)?(\.)?)?(\s*)(\(|\[|\{)?(\s*)(Eq(uatio)?(n)?(\.)?)?(\s*)((\d+)([a-z])?)(\s*)(\)|\]|\})?(\s*)(\.|\,|\;|\;)?([-]{2,})?(\s*)(\t)?(\s*)", RegexOptions.IgnoreCase).Value.TrimEnd();
                                    if (preval != null && !string.IsNullOrEmpty(sLabel))
                                    {
                                        if (preEText != null && preEText.NodeType == XmlNodeType.Element)
                                        {
                                            ((XElement)preEText).Value = ((XElement)preEText).Value.Remove(((XElement)preEText).Value.Length - sLabel.Length, sLabel.Length);
                                        }
                                        if (preText != null && preText.NodeType == XmlNodeType.Text)
                                        {
                                            ((XText)preText).Value = ((XText)preText).Value.Remove(((XText)preText).Value.Length - sLabel.Length, sLabel.Length);
                                        }
                                        if (Regex.IsMatch(sLabel, @"(\s*)(\t)?(\s*)(\.|\,|\;|\;)?([-]{2,})?(\s*)(Eq(uatio)?(n)?(\.)?)?(\s*)(\(|\[|\{)?(\s*)(Eq(uatio)?(n)?(\.)?)?(\s*)((\d+)([a-z])?)(\s*)(\)|\]|\})?(\s*)(\.|\,|\;|\;)?([-]{2,})?(\s*)(\t)?(\s*)", RegexOptions.IgnoreCase))
                                        {
                                            sLabel = Regex.Replace(sLabel, @"(\s*)(\t)?(\s*)(\.|\,|\;|\;)?([-]{2,})?(\s*)(Eq(uatio)?(n)?(\.)?)?(\s*)(\(|\[|\{)?(\s*)(Eq(uatio)?(n)?(\.)?)?(\s*)((\d+)([a-z])?)(\s*)(\)|\]|\})?(\s*)(\.|\,|\;|\;)?([-]{2,})?(\s*)(\t)?(\s*)", "$19", RegexOptions.IgnoreCase);
                                        }
                                        XElement eleName = new XElement("label", sLabel.Trim());
                                        dispele.AddAfterSelf(eleName);
                                    }
                                }
                                XElement math = new XElement("Text2MathML");
                                if (preEText != null && !string.IsNullOrEmpty(preEText.ToString()) && preEText.ToString() != " " && preEText.NodeType == XmlNodeType.Element)
                                {
                                    math.Add(preEText);
                                    preEText.AddAfterSelf(math);
                                    preEText.Remove();
                                }
                                if (preText != null && !string.IsNullOrEmpty(preText.ToString()) && preText.ToString() != " " && preText.NodeType == XmlNodeType.Text)
                                {
                                    math.Add(preText);
                                    preText.AddAfterSelf(math);
                                    preText.Remove();
                                }
                            }
                        }
                    }

                    foreach (XElement dispele in doc.XPathSelectElements("//MathError").ToList())//nivetha
                    {
                        if (dispele.Parent?.FirstAttribute?.Value == "Omath_With_No" || dispele.Parent?.FirstAttribute?.Value == "Omath_Without_No")
                        {
                            XNode val = null;
                            bool Labelupdate = false;

                            if (dispele.NextNode != null)
                            {
                                val = dispele.NextNode;
                            }

                            if (dispele.NextNode?.NextNode != null)
                            {
                                val = dispele.NextNode.NextNode;
                            }

                            Regex reg = new Regex(@"^(\s*)(\t)?(\s*)(\.|\,|\;|\;)?([-]{2,})?(\s*)(Eq(uatio)?(n)?(\.)?)?(\s*)(\(|\[|\{)?(\s*)(Eq(uatio)?(n)?(\.)?)?(\s*)((\d+)([a-z])?)(\s*)(\)|\]|\})?(\s*)(\.|\,|\;|\;)?([-]{2,})?(\s*)(\t)?(\s*)$", RegexOptions.IgnoreCase);
                            if (val != null && !string.IsNullOrEmpty(val.ToString()) && !Regex.IsMatch(val.ToString(), "<uncertain"))
                            {
                                Match label = null;
                                XNode xEText = val;
                                XNode xText = val;
                                string FindText = null;
                                if (xEText != null && xEText.NodeType == XmlNodeType.Element)
                                {
                                    FindText = ((XElement)xEText).Value;
                                }
                                if (xText != null && xText.NodeType == XmlNodeType.Text)
                                {
                                    FindText = ((XText)xText).Value;
                                }
                                label = reg.Match(FindText);
                                if (label.Success && !Labelupdate)
                                {
                                    string sLabel = Regex.Match(val.ToString(), @"(\s*)(\t)?(\s*)(\.|\,|\;|\;)?([-]{2,})?(\s*)(Eq(uatio)?(n)?(\.)?)?(\s*)(\(|\[|\{)?(\s*)(Eq(uatio)?(n)?(\.)?)?(\s*)((\d+)([a-z])?)(\s*)(\)|\]|\})?(\s*)(\.|\,|\;|\;)?([-]{2,})?(\s*)(\t)?(\s*)", RegexOptions.IgnoreCase).Value.TrimEnd();
                                    if (val != null && !string.IsNullOrEmpty(sLabel))
                                    {
                                        if (xEText != null && xEText.NodeType == XmlNodeType.Element)
                                        {
                                            ((XElement)xEText).Value = ((XElement)xEText).Value.Remove(((XElement)xEText).Value.Length - sLabel.Length, sLabel.Length);
                                        }
                                        if (xText != null && xText.NodeType == XmlNodeType.Text)
                                        {
                                            ((XText)xText).Value = ((XText)xText).Value.Remove(((XText)xText).Value.Length - sLabel.Length, sLabel.Length);
                                        }
                                        if (Regex.IsMatch(sLabel, @"(\s*)(\t)?(\s*)(\.|\,|\;|\;)?([-]{2,})?(\s*)(Eq(uatio)?(n)?(\.)?)?(\s*)(\(|\[|\{)?(\s*)(Eq(uatio)?(n)?(\.)?)?(\s*)((\d+)([a-z])?)(\s*)(\)|\]|\})?(\s*)(\.|\,|\;|\;)?([-]{2,})?(\s*)(\t)?(\s*)", RegexOptions.IgnoreCase))
                                        {
                                            sLabel = Regex.Replace(sLabel, @"(\s*)(\t)?(\s*)(\.|\,|\;|\;)?([-]{2,})?(\s*)(Eq(uatio)?(n)?(\.)?)?(\s*)(\(|\[|\{)?(\s*)(Eq(uatio)?(n)?(\.)?)?(\s*)((\d+)([a-z])?)(\s*)(\)|\]|\})?(\s*)(\.|\,|\;|\;)?([-]{2,})?(\s*)(\t)?(\s*)", "$19", RegexOptions.IgnoreCase);
                                        }
                                        XElement eleName = new XElement("label", sLabel.Trim());
                                        val.AddAfterSelf(eleName);
                                    }
                                }
                            }
                        }
                    }

                    foreach (XElement dispele in doc.XPathSelectElements("//p[@style='display-math']").Where(x => x.Attributes().Any() && x.Attributes("class").Any() && x.Attributes("class") != null && Regex.IsMatch(x.Attribute("class").Value.ToString(), @"(Omath_With(out)?_No|Text Math)")).ToList())
                    {
                        Regex reg = new Regex(@"(\s*)(\t)?(\s*)(\.|\,|\;|\;)?([-]{2,})?(\s*)(Eq(uatio)?(n)?(\.)?)?(\s*)(\(|\[|\{)?(\s*)(Eq(uatio)?(n)?(\.)?)?(\s*)((\d+)([a-z])?)(\s*)(\)|\]|\})?(\s*)(\.|\,|\;|\;)?([-]{2,})?(\s*)(\t)?(\s*)$", RegexOptions.IgnoreCase);
                        if (dispele != null && !string.IsNullOrEmpty(dispele.ToString()) && !Regex.IsMatch(dispele.ToString(), @"\<label\>") && !Regex.IsMatch(dispele.ToString(), @"\<math\>") && !Regex.IsMatch(dispele.ToString(), "MathError") && !Regex.IsMatch(dispele.ToString(), "ACPMML") && Regex.IsMatch(dispele.ToString(), @"(\s*)(\t)?(\s*)(\.|\,|\;|\;)?([-]{2,})?(\s*)(Eq(uatio)?(n)?(\.)?)?(\s*)(\(|\[|\{)?(\s*)(Eq(uatio)?(n)?(\.)?)?(\s*)((\d+)([a-z])?)(\s*)(\)|\]|\})?(\s*)(\.|\,|\;|\;)?([-]{2,})?(\s*)(\t)?(\s*)\<\/p\>$", RegexOptions.IgnoreCase))
                        {
                            XElement math = new XElement("Text2MathML", dispele.Nodes());
                            dispele.Value = string.Empty;
                            Match label = reg.Match(math.Value.ToString());
                            if (label.Success)
                            {
                                string sLabel = Regex.Match(math.Value, @"(\s*)(\t)?(\s*)(\.|\,|\;|\;)?([-]{2,})?(\s*)(Eq(uatio)?(n)?(\.)?)?(\s*)(\(|\[|\{)?(\s*)(Eq(uatio)?(n)?(\.)?)?(\s*)((\d+)([a-z])?)(\s*)(\)|\]|\})?(\s*)(\.|\,|\;|\;)?([-]{2,})?(\s*)(\t)?(\s*)$", RegexOptions.IgnoreCase).Value;

                                string FindLab = Regex.Replace(sLabel, @"(\s+|\(|\)|\[|\]|\{|\}|Eq(uatio)?(n)?(\.)?|([-]{2,}))", "", RegexOptions.IgnoreCase);

                                string FindPattern = stringtopatternChange(sLabel);

                                XNode xEText = math.Nodes().Where(x => x.NodeType == XmlNodeType.Element && Regex.IsMatch(x.ToString(), FindPattern, RegexOptions.IgnoreCase)).FirstOrDefault();

                                XNode xText = math.Nodes().Where(x => x.NodeType == XmlNodeType.Text && Regex.IsMatch(x.ToString(), FindPattern, RegexOptions.IgnoreCase)).FirstOrDefault();

                                if (!string.IsNullOrEmpty(sLabel))
                                {
                                    if (xEText != null && xEText.NodeType == XmlNodeType.Element)
                                    {
                                        ((XElement)xEText).Value = ((XElement)xEText).Value.Remove(((XElement)xEText).Value.Length - sLabel.Length, sLabel.Length);
                                    }
                                    if (xText != null && xText.NodeType == XmlNodeType.Text)
                                    {
                                        ((XText)xText).Value = ((XText)xText).Value.Remove(((XText)xText).Value.Length - sLabel.Length, sLabel.Length);
                                    }
                                    if (Regex.IsMatch(sLabel, @"(\s*)(\t)?(\s*)(\.|\,|\;|\;)?([-]{2,})?(\s*)(Eq(uatio)?(n)?(\.)?)?(\s*)(\(|\[|\{)?(\s*)(Eq(uatio)?(n)?(\.)?)?(\s*)((\d+)([a-z])?)(\s*)(\)|\]|\})?(\s*)(\.|\,|\;|\;)?([-]{2,})?(\s*)(\t)?(\s*)", RegexOptions.IgnoreCase))
                                    {
                                        sLabel = Regex.Replace(sLabel, @"(\s*)(\t)?(\s*)(\.|\,|\;|\;)?([-]{2,})?(\s*)(Eq(uatio)?(n)?(\.)?)?(\s*)(\(|\[|\{)?(\s*)(Eq(uatio)?(n)?(\.)?)?(\s*)((\d+)([a-z])?)(\s*)(\)|\]|\})?(\s*)(\.|\,|\;|\;)?([-]{2,})?(\s*)(\t)?(\s*)$", "$19", RegexOptions.IgnoreCase);
                                    }
                                    XElement eleName = new XElement("label", sLabel.Trim());
                                    dispele.Add(eleName);
                                }
                            }
                            dispele.AddFirst(math);
                        }
                    }

                    foreach (XElement dispele in doc.XPathSelectElements("//p[@style='display-math']").Where(x => x.Attributes().Any() && x.Attributes("class").Any() && x.Attributes("class") != null && Regex.IsMatch(x.Attribute("class").Value.ToString(), @"(Omath_With(out)?_No|Text Math)")).ToList())
                    {
                        Regex reg = new Regex(@"^(\s*)(\t)?(\s*)(\.|\,|\;|\;)?([-]{2,})?(\s*)(Eq(uatio)?(n)?(\.)?)?(\s*)(\(|\[|\{)?(\s*)(Eq(uatio)?(n)?(\.)?)?(\s*)((\d+)([a-z])?)(\s*)(\)|\]|\})?(\s*)(\.|\,|\;|\;)?([-]{2,})?(\s*)(\t)?(\s*)", RegexOptions.IgnoreCase);
                        if (dispele != null && !string.IsNullOrEmpty(dispele.ToString()) && !Regex.IsMatch(dispele.ToString(), @"\<label\>") && !Regex.IsMatch(dispele.ToString(), @"\<math\>") && !Regex.IsMatch(dispele.ToString(), "MathError") && !Regex.IsMatch(dispele.ToString(), "ACPMML") && Regex.IsMatch(dispele.ToString(), @"^\<p([^<>]+?)\>(\s*)(\t)?(\s*)(\.|\,|\;|\;)?([-]{2,})?(\s*)(Eq(uatio)?(n)?(\.)?)?(\s*)(\(|\[|\{)?(\s*)(Eq(uatio)?(n)?(\.)?)?(\s*)((\d+)([a-z])?)(\s*)(\)|\]|\})?(\s*)(\.|\,|\;|\;)?([-]{2,})?(\s*)(\t)?(\s*)", RegexOptions.IgnoreCase))
                        {
                            XElement math = new XElement("Text2MathML", dispele.Nodes());
                            dispele.Value = string.Empty;
                            Match label = reg.Match(math.Value.ToString());
                            if (label.Success)
                            {
                                string sLabel = Regex.Match(math.Value, @"^(\s*)(\t)?(\s*)(\.|\,|\;|\;)?([-]{2,})?(\s*)(Eq(uatio)?(n)?(\.)?)?(\s*)(\(|\[|\{)?(\s*)(Eq(uatio)?(n)?(\.)?)?(\s*)((\d+)([a-z])?)(\s*)(\)|\]|\})?(\s*)(\.|\,|\;|\;)?([-]{2,})?(\s*)(\t)?(\s*)", RegexOptions.IgnoreCase).Value;

                                string FindLab = Regex.Replace(sLabel, @"(\s+|\(|\)|\[|\]|\{|\}|Eq(uatio)?(n)?(\.)?|([-]{2,}))", "", RegexOptions.IgnoreCase);

                                string FindPattern = stringtopatternChange(sLabel);

                                XNode xEText = null;

                                XNode xText = null;

                                if (math.Nodes().FirstOrDefault().NodeType == XmlNodeType.Element && Regex.IsMatch(math.Nodes().FirstOrDefault().ToString(), FindPattern, RegexOptions.IgnoreCase))
                                {
                                    xEText = math.Nodes().FirstOrDefault();
                                }

                                if (math.Nodes().FirstOrDefault().NodeType == XmlNodeType.Text && Regex.IsMatch(math.Nodes().FirstOrDefault().ToString(), FindPattern, RegexOptions.IgnoreCase))
                                {
                                    xText = math.Nodes().FirstOrDefault();
                                }

                                if (!string.IsNullOrEmpty(sLabel))
                                {
                                    if (xEText != null && xEText.NodeType == XmlNodeType.Element)
                                    {
                                        ((XElement)xEText).Value = ((XElement)xEText).Value.Remove(0, sLabel.Length);
                                    }
                                    if (xText != null && xText.NodeType == XmlNodeType.Text)
                                    {
                                        ((XText)xText).Value = ((XText)xText).Value.Remove(0, sLabel.Length);
                                    }
                                    if (Regex.IsMatch(sLabel, @"(\s*)(\t)?(\s*)(\.|\,|\;|\;)?([-]{2,})?(\s*)(Eq(uatio)?(n)?(\.)?)?(\s*)(\(|\[|\{)?(\s*)(Eq(uatio)?(n)?(\.)?)?(\s*)((\d+)([a-z])?)(\s*)(\)|\]|\})?(\s*)(\.|\,|\;|\;)?([-]{2,})?(\s*)(\t)?(\s*)", RegexOptions.IgnoreCase))
                                    {
                                        sLabel = Regex.Replace(sLabel, @"^(\s*)(\t)?(\s*)(\.|\,|\;|\;)?([-]{2,})?(\s*)(Eq(uatio)?(n)?(\.)?)?(\s*)(\(|\[|\{)?(\s*)(Eq(uatio)?(n)?(\.)?)?(\s*)((\d+)([a-z])?)(\s*)(\)|\]|\})?(\s*)(\.|\,|\;|\;)?([-]{2,})?(\s*)(\t)?(\s*)", "$19", RegexOptions.IgnoreCase);
                                    }
                                    XElement eleName = new XElement("label", sLabel.Trim());
                                    dispele.Add(eleName);
                                }
                            }
                            dispele.AddFirst(math);
                        }
                        else if (dispele != null && !string.IsNullOrEmpty(dispele.ToString()) && !Regex.IsMatch(dispele.ToString(), @"\<label\>") && !Regex.IsMatch(dispele.ToString(), @"\<math\>") && !Regex.IsMatch(dispele.ToString(), "MathError") && !Regex.IsMatch(dispele.ToString(), "ACPMML"))
                        {
                            XElement mathx = new XElement("Text2MathML", dispele.Nodes());
                            dispele.Value = string.Empty;
                            dispele.AddFirst(mathx);
                        }
                    }
                }
                catch (Exception err)
                {
                    Console.WriteLine("Math Label" + err.Message);
                }
                                
                #endregion
                #region List
                    RenameElement(ref doc, "//p[@style='List_Level1']", "list-item");

                #endregion
                #region ACP mypara starts with where moved to Omath para. --- nivetha
                //foreach (XElement dispele in doc.XPathSelectElements("//p[@class='Omath_With_No']").ToList())//nivetha
                //{
                //    XNode nextNode = dispele.NextNode;
                //    if (nextNode != null && nextNode.NodeType == XmlNodeType.Element && Regex.IsMatch(((XElement)nextNode).Value, @"^((w|W)here|the values|here)"))
                //    {
                //        dispele.Add(nextNode);
                //        nextNode.Remove();
                //    }
                //}
                // CleanElement(ref doc, "//p[@class='Omath_With_No']/p[@class='myPara']");
                #endregion
                #region ACP Cross link           

                //GetRefLinkTagged(doc);
                /* Above function commented and Reference citation linking integrated with LLM by Saravanan on 15 Feb, 2025 */
                //Reference Citation for LLM Prompt
                
                bool NameandDateRefCitation = false;
                
                if (this._client.ToUpper() == "FRONTIERS" && doc.XPathSelectElements("//ref").Any())
                {
                    HashSet<string> names = new HashSet<string>();
                    HashSet<string> years = new HashSet<string>();

                    List<XElement> NamDatCitlistRef = doc.XPathSelectElements("//ref").ToList();
                    StringBuilder sb = new StringBuilder("Reference List\n---------------------------------------------------------\n<ref-list>"); 
                    foreach (XElement SinRef in NamDatCitlistRef)
                    {
                        string year = SinRef.Descendants("year").FirstOrDefault()?.Value;
                        string firstName = SinRef.Descendants("person-group").Descendants("surname").FirstOrDefault()?.Value;
                        sb.Append(GetOuterXML(SinRef));
                        if (!string.IsNullOrEmpty(firstName)) names.Add(Regex.Escape(firstName));
                        if (!string.IsNullOrEmpty(year)) years.Add(Regex.Escape(year));
                    }
                    sb.Append("</ref-list>\n---------------------------------------------------------\nInput Paragraph\n---------------------------------------------------------\n");
                    string singleReferenceParagraph = sb.ToString();
                    if (names.Count > 0 && years.Count > 0)
                    {
                        string NamePattern = "(" + string.Join("|", names) + ")";
                        string YearPattern = "(" + string.Join("|", years) + ")";
                        string SkipCitPara = "(Unknown|DocTitle_En|Authors|Affiliation|Corresponding_Author|Abstract_Head|Abstract_Para|Synopsis_Para|Keyword_Head|Keyword|Omath_With_No|s1|Acknowledgement_Head|Acknowledgement_Para|Reference_Head|Reference)";

                        var targetParagraphs = doc.XPathSelectElements("//p").Where(x =>
                            x.Attribute("class") != null && !Regex.IsMatch(x.Attribute("class").Value, SkipCitPara, RegexOptions.IgnoreCase) &&
                            Regex.IsMatch(x.Value, NamePattern, RegexOptions.IgnoreCase) && Regex.IsMatch(x.Value, YearPattern, RegexOptions.IgnoreCase)).ToList();

                        if (targetParagraphs.Count > 0)
                        {
                            NameandDateRefCitation = true;
                            foreach (XElement item in targetParagraphs)
                            {
                                string LmminputparaandRef = singleReferenceParagraph + item.ToString() + "\n---------------------------------------------------------\n";
                                string llmOut = "";
                                try
                                {
                                    llmOut = AIProcess.ReferenceNameDateCitationQuery(LmminputparaandRef, "ACEQuery_ReferenceNameDateCitation");
                                }
                                catch (Exception ex)
                                {
                                    continue;
                                }
                                if (!string.IsNullOrEmpty(llmOut) && llmOut.Contains("<bibrefND rid"))
                                {
                                    XElement paraOut;
                                    try
                                    {
                                        paraOut = XElement.Parse(llmOut);
                                    }
                                    catch
                                    {
                                        paraOut = item;
                                    }

                                    if (paraOut != null)
                                    {
                                        string DumparaCheck = Regex.Replace(item.ToString(), @"\s+", "");
                                        string DumparaOutCheck = Regex.Replace(paraOut.ToString(), @"(\<(\/)?bibrefND([^<>]+?)?\>|\s+)", "");

                                        if (string.Equals(DumparaCheck, DumparaOutCheck, StringComparison.OrdinalIgnoreCase))
                                        {
                                            item.ReplaceWith(paraOut);
                                        }
                                    }
                                }
                            }
                        }
                    }
                }

                List<XElement> CitlistRefLabel = doc.XPathSelectElements("//ref/label").ToList();
                var referenceIds = doc.XPathSelectElements("//ref").Where(r => r.Attributes("id").Any() && r.Attribute("id") != null).Select(r => r.Attribute("id").Value).ToList();
                if (!NameandDateRefCitation && CitlistRefLabel.Count() > 0)
                {
                    String SkipCitPara = "(Unknown|DocTitle_En|Authors|Affiliation|Corresponding_Author|Abstract_Head|Abstract_Para|Synopsis_Para|Keyword_Head|Keyword|Omath_With_No|s1|Acknowledgement_Head|Acknowledgement_Para|Reference_Head|Reference)";
                    foreach (XElement item in doc.XPathSelectElements("//p").Where(x => x.Attributes().Any() && x.Attributes("class").Any() && x.Attributes("class") != null && !Regex.IsMatch(x.Attributes("class").FirstOrDefault().Value, SkipCitPara, RegexOptions.IgnoreCase) && Regex.IsMatch(x.ToString(), "<sup>")).ToList())
                    {
                        Dictionary<int, string> CitposString = new Dictionary<int, string>();
                        CitposString.Clear();
                        string llmOut = "";
                        try
                        {
                            llmOut = AIProcess.ReferenceCitationQuery(GetOuterXML(item), "ACEQuery_ReferenceCitation");
                        }
                        catch
                        {
                        }
                        if (llmOut != null && !string.IsNullOrEmpty(llmOut) && Regex.IsMatch(llmOut.ToString(), "<bibref>") && Regex.IsMatch(llmOut.ToString(), "<sup>"))
                        {
                            int supcount = 0;
                            XElement paraOut = null;
                            try
                            {
                                paraOut = XElement.Parse(llmOut);//karups 20022025
                            }
                            catch
                            {
                            }
                            //item.ReplaceWith(paraOut);
                            if (paraOut != null && paraOut.XPathSelectElements("sup").Count() == item.XPathSelectElements("sup").Count())
                            {
                                foreach (XElement SupEle in paraOut.XPathSelectElements("sup").ToList())
                                {
                                    XElement BibEle = SupEle.Descendants("bibref").FirstOrDefault();
                                    if (BibEle != null)
                                    {
                                        CitposString.Add(supcount, SupEle.Value);
                                    }
                                    supcount++;
                                }
                                List<XElement> Supref = item.Descendants("sup").ToList();

                                foreach (KeyValuePair<int, string> ele in CitposString)
                                {
                                    if (Supref[ele.Key].Value == ele.Value)
                                    {
                                        XElement Bibreftag = new XElement("bibref-group", Supref[ele.Key].Nodes());
                                        Supref[ele.Key].Value = string.Empty;
                                        Supref[ele.Key].Add(Bibreftag);
                                    }
                                }
                            }
                        }
                    }

                    foreach (XElement item in doc.XPathSelectElements("//entry/p|//table-note").Where(x => x.Value.Any() && x.Value != null && Regex.IsMatch(x.ToString(), "<sup>")).ToList())
                    {
                        Dictionary<int, string> CitposString = new Dictionary<int, string>();
                        CitposString.Clear();
                        string llmOut = "";
                        try
                        {
                            llmOut = AIProcess.ReferenceCitationQuery(GetOuterXML(item), "ACEQuery_ReferenceCitation");
                        }
                        catch
                        {
                        }
                        if (llmOut != null && !string.IsNullOrEmpty(llmOut) && Regex.IsMatch(llmOut.ToString(), "<bibref>") && Regex.IsMatch(llmOut.ToString(), "<sup>"))
                        {
                            int supcount = 0;
                            XElement paraOut = null;
                            try
                            {
                                paraOut = XElement.Parse(llmOut);//karups 20022025
                            }
                            catch
                            {
                            }
                            //item.ReplaceWith(paraOut);
                            if (paraOut != null && paraOut.XPathSelectElements("sup").Count() == item.XPathSelectElements("sup").Count())
                            {
                                foreach (XElement SupEle in paraOut.XPathSelectElements("sup").ToList())
                                {
                                    XElement BibEle = SupEle.Descendants("bibref").FirstOrDefault();
                                    if (BibEle != null)
                                    {
                                        CitposString.Add(supcount, SupEle.Value);
                                    }
                                    supcount++;
                                }
                                List<XElement> Supref = item.Descendants("sup").ToList();

                                foreach (KeyValuePair<int, string> ele in CitposString)
                                {
                                    if (Supref[ele.Key].Value == ele.Value)
                                    {
                                        XElement Bibreftag = new XElement("bibref-group", Supref[ele.Key].Nodes());
                                        Supref[ele.Key].Value = string.Empty;
                                        Supref[ele.Key].Add(Bibreftag);
                                    }
                                }
                            }
                        }
                    }

                    foreach (XElement xEle in doc.XPathSelectElements("//sup/bibref-group").ToList())
                    {
                        XElement xCita = GetCitationofGivenValue(xEle.Value, CitlistRefLabel);
                        if (xCita != null && !string.IsNullOrEmpty(xCita.Value.ToString()))
                        {
                            xEle.Parent.AddBeforeSelf(xCita.Nodes());
                            xEle.Parent.Remove();
                        }
                    }

                    var refcitationIds = doc.XPathSelectElements("//link-bib").Where(r => r.Attributes("rid").Any() && r.Attribute("rid") != null).Select(r => r.Attribute("rid").Value).Distinct().OrderBy(rid => rid).ToList();

                    var FixedElements = referenceIds.Where(i => !refcitationIds.Contains(i)).ToList();

                    if (FixedElements.Count > 0 && doc.XPathSelectElements("//link-bib").Count() > 0)
                    {
                        string findmisrefcoll = "(";
                        //FixedElements.ToList().ForEach(x => findmisrefcoll += Regex.Replace(x.ToString(),"B","") +"|");
                        referenceIds.ToList().ForEach(x => findmisrefcoll += Regex.Replace(x.ToString(), "B", "") + "|");
                        findmisrefcoll = findmisrefcoll.TrimEnd('|') + ")";
                        List<XElement> listSup = doc.XPathSelectElements("//sup[not(parent::DocTitle_En or parent::Affiliation or parent::Synopsis_Para or parent::kwd or parent::Text2MathML or parent::p[@class='Omath_With_No'] or parent::p[@class='Abstract_Para'] or parent::p[@class='Acknowledgement_Para'])]").Where(x => x.Value.Any() && x.Value != null && !Regex.IsMatch(x.Value, @"^[-?−?®?§?]") && !Regex.IsMatch(x.Value, @"[−?]$") && !Regex.IsMatch(x.Value, @"[+]") && Regex.IsMatch(x.Value, @"\d+")).ToList();
                        List<string> listSupcontent = GetExpandofListofElementValue(listSup).Distinct().ToList();
                        List<XElement> listRefLabel = doc.XPathSelectElements("//ref/label").ToList();
                        List<string> listSkipElem = new List<string>() { "affiliation", "correspondence", "abstract", "kwd-group", "kwd" };
                        List<string> listOfSkipClass = new List<string>() { "Abstract_Para" };
                        foreach (XElement xSup in listSup)
                        {
                            XNode xPre = xSup.PreviousNode;
                            XNode xNex = xSup.NextNode;
                            if (listSkipElem.Exists(x => x == xSup.Parent.Name.LocalName)) continue;
                            if (xSup.Parent != null && xSup.Parent.Attributes("class").Any() && listOfSkipClass.Contains(xSup.Parent.Attribute("class").Value)) continue;
                            if (xPre == null) continue;
                            Regex regEx = new Regex(@"\b(inch|inches|foot|feet|yard|yards|mile|miles|acre|acres|gallon|gallons|pound|pounds|ounce|ounces|metre|second|kilogram|ampere|kelvin|candela|mole|kilometre|centimetre|millimetre|micrometre|nanometre|hectare|are|kilolitre|litre|centilitre|millilitre|microlitre|metricton|gram|centigram|milligram|microgram|hertz|newton|joule|pascal|watt|coulomb|volt|farad|ohm|siemens|weber|tesla|henry|lumen|lux|m|s|kg|A|K|cd|mol|km|cm|mm|nm|sq|ha|a|sq|m3|kl|l|cl|ml|t|g|cg|mg|Hz|N|J|Pa|W|C|V|F|S|Wb|T|H|lm|lx)\b", RegexOptions.IgnoreCase);
                            Regex regexUnits = new Regex(@"\b((?<rt>(\d+(?:\.\d+)?)([\u0020|\u00A0|\u1680|\u2000|\u2001|\u2002|\u2003|\u2004|\u2005|\u2006|\u2007|\u2008|\u200A|\u202F|\u205F|\u3000]*)(A\b|Z\b|z\b|yr\b|Y\b|wt%\B|wt\b|wk\b|Wb\b|W\b|vol%\B|vol\b|V\b|units\/ml\b|U\/mL\b|Torr\b|THz\b|TeV\b|Td\b|t\b|Sv\b|St\b|sr\b|sb\b|S\b|Ry\b|rps\b|rpm\b|rad\b|R\b|Q\b|psig\b|psia\b|psi\b|ps\b|ppm\b|pF\b|pc\b|Pa\b|P\b|oz\b|osM\b|Oe\b|ns\b|Np\b|nm\b|nb\b|n\/s\b|n\/f\b|N\b|m?\b|M?\b|mF\b|Mx\b|mwe\b|MW\b|mV\/s\b|mV\b|mTorr\b|msr\b|mrad\b|MPa\b|mosM\b|mol%\B|mmol\b|mol\b|mo\b|mmHg\b|mm Hg\b|mm\b|mL\b|ml\b|mK\b|min\b|mile2\b|MHz\b|mH\b|mg\b|MeV\b|mCi\b|Mc\/s\b|mb\b|mA\b|m.w.e.\B|M\b|lx\b|LU\b|lm\/W\b|lm\b|lb\/in.2\b|lb\b|L\/min\b|L\b|l\b|k?\b|kW h\b|kW\b|kV\b|kt\b|kPc\b|kOe\b|km2\b|km\b|kK\b|kJ\/L\b|kJ\b|kHz\b|kgf\b|kg m\b|kg\b|keV\b|kDa\b|kcal\b|kat\b|k\b|J\b|in.\B|Hz\b|HV\b|hpf\b|hp\b|hg\b|ha\b|h\b|Gy\b|GV\b|GPa\b|GHz\b|gfw\b|gew\b|GeV\b|Gc\/s\b|g-at.\B|gal\b|g\/dL\b|g at. wt\b|g\b|ft lb\b|ft\b|fpm\b|fm\b|fL\b|fc\b|f\b|eV\/2\b|eV\b|esu\b|erg\b|emu\b|Eh\b|e\/cm3\b|e\/at.\B|E\b|dyn\b|dis\/s\b|dis\/min\b|dB\b|da\b|d\b|cSt\b|cpm\b|cP\b|counts\/s\b|cm3\b|cm\b|cl\b|Ci\b|cd\b|cal\b|C\b|Btu\b|Bq\b|bps\b|bp\b|b\b|AU\b|atu\b|atm\b|at.%\B|at. wt\b|at. ppm\b|arc sec\b|amu\b|aF\b|a.u.\B|A t\/m\b|A h\b|Å\b|a\b|‰\B|µ?\b|µW\b|µV\b|µSv\b|µsec\b|µS\/cm\b|µs\b|µmol\b|µm Hg\b|µm\b|µl\b|µJ\b|µin.\B|µH\b|µg\b|µF\b|µCi\b|µC\b|µbar\b|µB\b|µA\b|µ\b|°R\b|°F\b|%\B)))$");
                            if (xPre.NodeType == XmlNodeType.Text && xPre.ToString().Split(' ').Last().Length < 3 && xPre.ToString().Split(' ').Last() != "") continue;
                            if (xNex != null && xNex.NodeType == XmlNodeType.Text && (!Regex.IsMatch(xNex.ToString().Split(' ').First().ToString(), @"[\.\,\:\;\-\u2013\u2212\u002D14]") && xNex.ToString().Split(' ').First().Length < 3) && xNex.ToString().Split(' ').First() != "") continue;
                            if (xPre.NodeType == XmlNodeType.Text && regEx.IsMatch(xPre.ToString().Split(' ').Last())) continue;
                            if (xNex != null && xNex.NodeType == XmlNodeType.Text && regEx.IsMatch(xNex.ToString().Split(' ').First())) continue;
                            if (xPre.NodeType == XmlNodeType.Text && regexUnits.IsMatch(xPre.ToString().Split(' ').Last())) continue;
                            if (xNex != null && xNex.NodeType == XmlNodeType.Text && regexUnits.IsMatch(xNex.ToString().Split(' ').First())) continue;
                            if (xPre.NodeType == XmlNodeType.Element && ((XElement)xPre).Value.Split(' ').Last().Length < 3) continue;
                            if (xNex != null && xNex.NodeType == XmlNodeType.Element && ((XElement)xNex).Value.Split(' ').First().Length < 3) continue;
                            if (xPre.NodeType == XmlNodeType.Element && regEx.IsMatch(((XElement)xPre).Value.Split(' ').Last())) continue;
                            if (xNex != null && xNex.NodeType == XmlNodeType.Element && regEx.IsMatch(((XElement)xNex).Value.Split(' ').First())) continue;
                            string expensup = ExpandNumbers(xSup.Value);

                            if (Regex.IsMatch(expensup, findmisrefcoll))
                            {
                                XElement xCita = GetCitationofGivenValue(xSup.Value, listRefLabel);
                                if (xCita != null)//karups link-bib
                                {
                                    xSup.ReplaceWith(xCita.Nodes());
                                }
                            }
                        }
                    }

                    string tempOnlinepattern = @"(?<!(Eq(uation)?(.)?(\s*)|\d+))(\[|\()(\s*)((\d+)(\s*)[a-z]?((\s*)(\,|\-|\u2013|;|\u2013)?(\s*)(\d+)(\s*)[a-z]?){0,}?)(\]|\))";
                    //string tempOnlinepattern = @"(?<!(\d+))(\[|\()(\s*)((\d+)(\s*)[a-z]?((\s*)(\,|\-|\u2013|;|\u2013)?(\s*)(\d+)(\s*)[a-z]?){0,}?)(\]|\))";
                    List<XElement> tempcitationParaCollection = doc.XPathSelectElements("//entry/p").Where(x => x.Value.Any() && x.Value != null && !string.IsNullOrEmpty(x.Value) && Regex.IsMatch(x.ToString(), tempOnlinepattern, RegexOptions.IgnoreCase)).ToList();
                    List<XElement> tempOnlinelistRefLabels = doc.XPathSelectElements("//ref/label").ToList();
                    if (tempcitationParaCollection.Count > 0)
                    {
                        foreach (XElement para in tempcitationParaCollection)
                        {
                            if (Regex.IsMatch(para.ToString(), tempOnlinepattern))
                            {
                                List<string> matches = new List<string>();
                                Regex.Matches(para.ToString(), tempOnlinepattern).ToList().ForEach(match =>
                                {
                                    if (!matches.Contains(match.Value))
                                    {
                                        matches.Add(match.Value);
                                    }
                                });
                                if (matches.Count > 0)
                                {
                                    string paraElementWithLink = para.ToString();
                                    foreach (string match in matches)
                                    {
                                        XElement reflink = GetCitationOnlineofGivenValue(match, tempOnlinelistRefLabels);
                                        if (reflink != null)
                                        {
                                            paraElementWithLink = paraElementWithLink.Replace(match, reflink.ToString());
                                        }
                                    }
                                    para.ReplaceWith(XElement.Parse(paraElementWithLink));
                                }
                            }
                        }
                    }
                }

                var xrefcitationIds = doc.XPathSelectElements("//link-bib").Where(r => r.Attributes("rid").Any() && r.Attribute("rid") != null).Select(r => r.Attribute("rid").Value).Distinct().OrderBy(rid => rid).ToList();

                if (!NameandDateRefCitation && CitlistRefLabel.Count() / 2 > xrefcitationIds.Count() && CitlistRefLabel.Count() > 0)
                {
                    string Onlinepattern = ""; //@"(?<!(Eq(uation)?(.)?(\s*)|\d+))(\[|\()(\s*)((\d+)(\s*)[a-z]?((\s*)(\,|\-|\u2013|;|\u2013)?(\s*)(\d+)(\s*)[a-z]?){0,}?)(\]|\))";
                    List<XElement> citationParaCollection = null; //doc.XPathSelectElements("//p[@class='myPara' or @class='sec1']").Where(x => x.Value.Any() && x.Value != null && !string.IsNullOrEmpty(x.Value) && Regex.IsMatch(x.Value.ToString(), Onlinepattern, RegexOptions.IgnoreCase)).ToList();
                    string RoundOnlinepattern = @"(?<!(Eq(uation)?(.)?(\s*)|\d+))(\()(\s*)((\d+)(\s*)[a-z]?((\s*)(\,|\-|\u2013|;|\u2013)?(\s*)(\d+)(\s*)[a-z]?){0,}?)(\))";
                    string SquareOnlinepattern = @"(?<!(Eq(uation)?(.)?(\s*)|\d+))(\[)(\s*)((\d+)(\s*)[a-z]?((\s*)(\,|\-|\u2013|;|\u2013)?(\s*)(\d+)(\s*)[a-z]?){0,}?)(\])";
                    List<XElement> OnlinelistRefLabels = doc.XPathSelectElements("//ref/label").ToList();
                    List<XElement> RoundcitationParaCollection = doc.XPathSelectElements("//p[@class='myPara' or @class='sec1' or @class ='Para Continue']").Where(x => x.Value.Any() && x.Value != null && !string.IsNullOrEmpty(x.Value) && Regex.IsMatch(x.ToString(), RoundOnlinepattern, RegexOptions.IgnoreCase)).ToList();
                    List<XElement> SquarecitationParaCollection = doc.XPathSelectElements("//p[@class='myPara' or @class='sec1' or @class ='Para Continue']").Where(x => x.Value.Any() && x.Value != null && !string.IsNullOrEmpty(x.Value) && Regex.IsMatch(x.ToString(), SquareOnlinepattern, RegexOptions.IgnoreCase)).ToList();
                    if(RoundcitationParaCollection.Count > SquarecitationParaCollection.Count)
                    {
                        Onlinepattern = RoundOnlinepattern;
                        citationParaCollection = RoundcitationParaCollection;
                    }
                    else
                    {
                        Onlinepattern = SquareOnlinepattern;
                        citationParaCollection = SquarecitationParaCollection;
                    }
                    if (citationParaCollection.Count > 0)
                    {
                        foreach (XElement para in citationParaCollection)
                        {
                            if (Regex.IsMatch(para.ToString(), Onlinepattern))
                            {
                                List<string> matches = new List<string>();
                                Regex.Matches(para.ToString(), Onlinepattern).ToList().ForEach(match =>
                                {
                                    if (!matches.Contains(match.Value))
                                    {
                                        matches.Add(match.Value);
                                    }
                                });
                                if (matches.Count > 0)
                                {
                                    string paraElementWithLink = para.ToString();
                                    foreach (string match in matches)
                                    {
                                        XElement reflink = GetCitationOnlineofGivenValue(match, OnlinelistRefLabels);
                                        if (reflink != null)
                                        {
                                            paraElementWithLink = paraElementWithLink.Replace(match, reflink.ToString());
                                        }
                                    }
                                    para.ReplaceWith(XElement.Parse(paraElementWithLink));
                                }
                            }
                        }
                    }
                }

                //Ref Name and Date citation 01032025

                //Crosslinking NamDatcl = new Crosslinking(doc, this._lang, LinkableObjectType.BibliographyNameDate, ref this._pathInfo);

                //if (NamDatcl.GetLinkableObject())
                //{
                //    //NamDatcl.CitationFormat = "H";
                //    //NamDatcl.SetBibliographyNameDate(all: true, updateYear: false);
                //    //NamDatcl.CrossReferNameDate();
                //    //NamDatcl.SetBibliographyNameDate();
                //    //NamDatcl.CrossReferNameDate();
                //}

                ElementCoverBelow(ref doc, "//link-bib", new XElement("xref", new XAttribute("ref-type", "bibr")));
                foreach (XElement xEle in doc.XPathSelectElements("//link-bib[@rid]/xref").ToList())
                {
                    xEle.Add(new XAttribute("rid", xEle.Parent.Attribute("rid").Value));
                    if(xEle.Parent.Attributes("specific-use").Any())
                    {
                        xEle.Add(new XAttribute("specific-use", xEle.Parent.Attribute("specific-use").Value));
                    }
                }

                AppendAttribute(ref doc, "//bibrefND", new XAttribute("ref-type", "bibr"));
                this.RenameElement(ref doc, "//bibrefND", "xref");

                ////Figure 
                Crosslinking cl = new Crosslinking(this._doc, this._lang, LinkableObjectType.Floats, ref this._pathInfo);
                cl.GetLinkableObject();
                cl.CrossReferObjects();
                #endregion


                #endregion

                List<XElement> mathtype7 = doc.XPathSelectElements("//inline-graphic[@Mathtype7]").ToList();
                foreach (XElement element in mathtype7)
                {
                    XAttribute AE = element.Attribute("Mathtype7");
                    if (AE != null)
                    {
                        string xmath = AE.Value;
                        xmath = Regex.Replace(xmath, @"""mathml""\:", string.Empty);
                        xmath = Regex.Replace(xmath, @"^({"")", string.Empty);
                        xmath = Regex.Replace(xmath, @"(""})$", string.Empty);
                        xmath = xmath.Replace("&lt;", "<").Replace("&gt;", ">").Replace("&quot;", "\"").Replace("&apos;", "'").Replace("&amp;", "&");
                        xmath = xmath.Replace("\\\"", "'");
                        xmath = Regex.Replace(xmath, @"<mml:math(\s+[^<>]*|)>", "<mml:math alttext=\"oMath\" xmlns:mml=\"http://www.w3.org/1998/Math/MathML\">");
                        xmath = Regex.Replace(xmath, @"<math(\s+[^<>]*|)>", "<math alttext=\"oMath\" xmlns=\"http://www.w3.org/1998/Math/MathML\">");
                        XElement E2 = new XElement("ACPMML", xmath);
                        element.ReplaceWith(E2);
                    }
                }

                #region List Label
                foreach (string[] label in new string[][]
                        {
                            new string[] { "o", "Courier New", "\u25CB" }
                        })
                {
                    foreach (XElement element in doc.XPathSelectElements(string.Format("//list-item[@format='bullet' and @text='{0}' and @font='{1}']//S3GCC[@tag='list-label' and @altId]", label[0], label[1]), nsm).Reverse())
                    {
                        element.ReplaceWith(new XElement("label", label[2]));
                    }
                }

                foreach (XElement element in doc.XPathSelectElements("//list-item[@format='bullet' and @text]//S3GCC[@tag='list-label' and @altId]", nsm).Reverse())
                {
                    XElement list = element.Parent;
                    while (list != null)
                    {
                        if (list.Name.LocalName.Equals("list-item"))
                        {
                            XAttribute font = list.Attribute("font");
                            if (font != null)
                                element.ReplaceWith(new XElement("label", new XElement("symbol", new XAttribute("font", font.Value), list.Attribute("text").Value)));
                            else
                                element.ReplaceWith(new XElement("label", list.Attribute("text").Value));
                            list.SetAttributeValue("font", null);
                            list.SetAttributeValue("text", null);
                            break;
                        }
                        list = list.Parent;
                    }
                }

                foreach (XElement element in doc.XPathSelectElements("//list-item[@format='bullet' and @text]", nsm).Reverse())
                {
                    bool boolab = false;
                    XAttribute font = element.Attribute("font");
                    XElement p = element.Element("p");
                    XElement Llabel = element.Descendants("label").FirstOrDefault();
                    if (p == null) p = element;
                    if (font != null)
                    {
                        p.AddFirst(new XElement("label", new XElement("symbol", new XAttribute("font", font.Value), element.Attribute("text").Value)));
                        boolab = true;
                    }
                    else
                    {
                        p.AddFirst(new XElement("label", element.Attribute("text").Value));
                        boolab = true;
                    }
                    if (Llabel != null && boolab)
                    {
                        Llabel.Remove();
                    }
                    element.SetAttributeValue("font", null);
                    element.SetAttributeValue("text", null);
                }
                //204273
                this.SwapIfOnlyChild(ref doc, "S3GCC[@tag='list-label']", "list-item[not(descendant::S3GCC[@tag='list-label'])]");

                if (xmlType == XmlType.BITS_TaylorAndFrancis) { this.SwapIfOnlyChild(ref doc, "S3GCC[@tag='list-label']", "p[(@style='H1' or @style='H2' or @style='H3' or @style='H4' or @style='H5' or @style='H6' or @style='H7') and not(descendant::S3GCC[@tag='list-label'])]"); } //STAMS::498231

                #region 53481
                if (xmlType == XmlType.JATS_Hindawi)
                {
                    for (int i = 1; i <= 9; i++)
                    {
                        this.SwapIfOnlyChild(ref doc, "S3GCC[@tag='list-label']", string.Format("p[@style='A{0}']", i));
                    }
                }
                #endregion

                foreach (XElement element in doc.XPathSelectElements("//S3GCC[@tag='list-label' and @altId]", nsm).Reverse())
                {
                    element.ReplaceWith(new XElement("label", element.Attribute("altId").Value));
                }
                foreach (XElement element in doc.XPathSelectElements("//list-label[@altId]", nsm).Reverse())
                {
                    element.ReplaceWith(new XElement("label", element.Attribute("altId").Value));
                }
                #endregion

                #region Hari: Custom footnote mark - dont alter
                foreach (KeyValuePair<string, string> kvp in new Dictionary<string, string> { { "footnote reference", "footnote" }, { "endnote reference", "endnote" } })
                {
                    bool bcleansup = false;  // Spirit::75428
                    foreach (XElement xref in doc.XPathSelectElements(string.Format("//span[@style='{0}']//xref[@ref-type='{1}']", kvp.Key, kvp.Value), nsm).Reverse())
                    {
                        try
                        {
                            XElement span = xref.Parent;
                            while (span != null)
                            {
                                if (span.Name.LocalName == "span")
                                {
                                    XAttribute style = span.Attribute("style");
                                    if (style != null)
                                    {
                                        if (string.Equals(style.Value, kvp.Key))
                                        {
                                            span.ReplaceWith(xref);
                                            bcleansup = true;  // Spirit::75428
                                            break;
                                        }
                                    }
                                }
                                span = span.Parent;
                            }
                        }
                        catch
                        { }
                    }



                }
                #endregion

                this.UnwantedElemants(ref doc);

                List<string> bookmarks = new List<string>();
                this.WordStylesToXml(ref doc, "p", "document-category", new XElement("document-categories"));

                string[] emphasis = new string[] { "bold", "caps", "color[not(ancestor::S3GCC[@tag = 'link-bib'])]", "emp[not(ancestor::S3GCC[@tag='program-code'])]", "font", "italic", "monospace[not(ancestor::S3GCC[@tag='program-code'])]", "overline", "outline", "roman", "sans-serif", "sc", "shading", "span[@style and not(@style='*authorname' or  descendant::inline-graphic)]", "strike", "sub", "sup", "underline", "R2L" };
                string allEmphasis = "//" + string.Join(" | //", emphasis);
                string[] emphasisMergeIdentical = new string[] { "bold", "caps", "color", "emp", "font", "italic", "monospace", "overline", "outline", "roman", "sans-serif", "sc", "shading", "span", "strike", "sub", "sup", "underline", "R2L" }; //Spirit::31080
                string allEmphasisMergeIdentical = "//" + string.Join(" | //", emphasisMergeIdentical); //Spirit::31080
                {
                    int count;
                    do
                    {
                        do
                        {
                            count = 0;
                            while (this.RemoveNode(ref doc, "//DEL/INS | //INS/DEL", true) > 0) ++count;
                            foreach (XElement element in doc.XPathSelectElements("//emp[not(@*)]", nsm).Reverse())
                            {
                                element.ReplaceWith(element.Nodes());
                                ++count;
                            }
                            foreach (string emp in emphasis)
                            {
                                while (this.SwapIfOnlyChild(ref doc, "DEL", emp) > 0) ++count;
                                while (this.SwapIfOnlyChild(ref doc, "INS", emp) > 0) ++count;
                            }
                            while (this.RemoveNode(ref doc, "//DEL/TEXT") > 0) ++count;
                        }
                        while (count > 0);

                        foreach (XElement element in doc.XPathSelectElements(allEmphasis, nsm).Reverse())
                        {
                            if (element.HasElements)
                            {
                                // last
                                {
                                    XNode node = element.LastNode;
                                    if (node != null)
                                    {
                                        if (node.NodeType == XmlNodeType.Element)
                                        {
                                            XElement sibling = node as XElement;
                                            if (Regex.IsMatch(sibling.Name.LocalName, "^(break|tab)$"))
                                            {
                                                element.AddAfterSelf(node);
                                                node.Remove();
                                                ++count;
                                            }
                                        }
                                    }
                                }
                                // first
                                {
                                    XNode node = element.FirstNode;
                                    if (node != null)
                                    {
                                        if (node.NodeType == XmlNodeType.Element)
                                        {
                                            XElement sibling = node as XElement;
                                            if (Regex.IsMatch(sibling.Name.LocalName, "^(break|tab)$"))
                                            {
                                                element.AddBeforeSelf(node);
                                                node.Remove();
                                                ++count;
                                            }
                                        }
                                    }
                                }
                            }
                        }

                        count += this.MergeIdenticalNode(ref doc, allEmphasisMergeIdentical.Replace(" //span ", " //span[@style and not(@style='compound') and not(@style='surname') and not(@style='given-names')] ").Replace(" //italic ", " //italic[not(ancestor::surname) and not(ancestor::given-names) and not(ancestor::S3GCC[@tag='author' and @altId='author'])] "), true);
                        count += this.MergeIdenticalNode(ref doc, "//TEXT", true);

                        while (this.ElementSplit(ref doc, allEmphasis, "break", false) > 0) ++count;
                    }
                    while (count > 0);

                }


                #region clean formating (to remove space after <sup> node) included here bcoz it should be handled before the swapping taking place.
                {
                    int count;
                    do
                    {
                        count = 0;
                        count += ExportXml_Common.CleanSpace(doc.XPathSelectElements(allEmphasis), Position.FrontInside, false);
                        count += ExportXml_Common.CleanSpace(doc.XPathSelectElements(allEmphasis), Position.BackInside, false);
                        count += ExportXml_Common.CleanEmptyElement(doc.XPathSelectElements(allEmphasis), true);
                    }
                    while (count > 0);
                }
                #endregion

                bool bConvertS1styletoXTag = false;
                if (bConvertS1styletoXTag && (this._client.ToUpper() == "ACS" || this._client.ToUpper() == "JATS14"))
                {
                    foreach (XElement element in doc.XPathSelectElements("//p[@style='S1']", nsm))
                    {
                        XElement AddXtag = new XElement("xtag", new XAttribute("style", "S1"), element.Value);
                        element.AddAfterSelf(AddXtag);
                    }
                }
                {


                    {
                        int count;

                        do
                        {
                            count = 0;

                            count += ExportXml_Common.CleanSpace(doc.XPathSelectElements("//division | //institution | //post-box | //street | //city | //state | //post-code | //country"), Position.FrontInside, false);
                            count += ExportXml_Common.CleanSpace(doc.XPathSelectElements("//division | //institution | //post-box | //street | //city | //state | //post-code | //country"), Position.BackInside, false);
                            count += ExportXml_Common.CleanEmptyElement(doc.XPathSelectElements("//division | //institution | //post-box | //street | //city | //state | //post-code | //country"), true);

                            count += ExportXml_Common.CleanSpace(doc.XPathSelectElements("//citation/label | //citation/author | //citation/editor | //citation/etal | //citation/ellipsis | //citation/collab | //citation/article-title | //citation/translated-title | //citation/journal-title | //citation/chapter-title | //citation/book-title | //citation/series-title | //citation/year | //citation/volume | //citation/edition | //citation/article-number | //citation/issue | //citation/first-page | //citation/last-page | //citation/publisher-name | //citation/publisher-loc | //citation/isbn | //citation/issn | //citation/doi | //citation/article-id | //citation/conference | //citation/plaintiff | //citation/defendant | //citation/patent"), Position.FrontInside, false); //spirit 44993  | //citation/comment removed to retain Space inside 
                            count += ExportXml_Common.CleanSpace(doc.XPathSelectElements("//citation/label | //citation/author | //citation/editor | //citation/etal | //citation/ellipsis | //citation/collab | //citation/article-title | //citation/translated-title | //citation/journal-title | //citation/chapter-title | //citation/book-title | //citation/series-title | //citation/year | //citation/volume | //citation/edition | //citation/article-number | //citation/issue | //citation/first-page | //citation/last-page | //citation/publisher-name | //citation/publisher-loc | //citation/isbn | //citation/issn | //citation/doi | //citation/article-id | //citation/conference | //citation/plaintiff | //citation/defendant | //citation/patent"), Position.BackInside, false);  //spirit 44993  | //citation/comment removed to retain Space inside 
                            count += ExportXml_Common.CleanEmptyElement(doc.XPathSelectElements("//citation/label | //citation/author | //citation/editor | //citation/etal | //citation/ellipsis | //citation/collab | //citation/article-title | //citation/translated-title | //citation/journal-title | //citation/chapter-title | //citation/book-title | //citation/series-title | //citation/year | //citation/volume | //citation/edition | //citation/article-number | //citation/issue | //citation/first-page | //citation/last-page | //citation/publisher-name | //citation/publisher-loc | //citation/isbn | //citation/issn | //citation/doi | //citation/article-id | //citation/comment | //citation/conference | //citation/plaintiff | //citation/defendant | //citation/patent"), true);
                        }
                        while (count > 0);
                    }



                    this.SwapIfOnlyChild(ref doc, "label", "p");

                    this.SwapIfOnlyChild(ref doc, "p", "abstract");

                    foreach (XElement element in doc.XPathSelectElements("//p", nsm).Reverse())
                    {
                        if (element.HasElements)
                        {
                            // last
                            {
                                XNode node = element.LastNode;
                                if (node != null)
                                {
                                    if (node.NodeType == XmlNodeType.Element)
                                    {
                                        XElement sibling = node as XElement;
                                        if (Regex.IsMatch(sibling.Name.LocalName, "^(break|tab)$"))
                                        { node.Remove(); }
                                    }
                                }
                            }
                            // first
                            {
                                XNode node = element.FirstNode;
                                if (node != null)
                                {
                                    if (node.NodeType == XmlNodeType.Element)
                                    {
                                        XElement sibling = node as XElement;
                                        if (Regex.IsMatch(sibling.Name.LocalName, "^(break)$")) // |tab
                                        { node.Remove(); }
                                    }
                                }
                            }
                        }
                    }



                    #region Styles
                    {

                        Dictionary<string, bool> stylesInDocument = new Dictionary<string, bool>();
                        List<string> styles = new List<string>();
                        List<string> listInputMapStyle = new List<string>();
                        List<string> listOutputMapStyle = new List<string>();

                        if (styles.Count > 0)
                        {
                            bool bIgnoreStyleBasedStructure = false;
                            if (!bIgnoreStyleBasedStructure)
                            {
                                foreach (XElement E1 in doc.XPathSelectElements("//p[@style] | //span[@style]", nsm).Reverse())
                                {
                                    XAttribute A1 = E1.Attribute("style");

                                    if (A1 != null)
                                    {
                                        if (!stylesInDocument.ContainsKey(A1.Value)) stylesInDocument.Add(A1.Value, false);

                                        if (styles.Contains(A1.Value))
                                        {
                                            string value = "";// this._pathInfo.ClientPreferences.ReadValue(StyleMapping, A1.Value);
                                            //value = this._pathInfo.ClientPreferences.ReadValue(string.Format("{0}_{1}", StyleMapping, this._lang), A1.Value, value);
                                            //73678::Lakshmi
                                            //value = this._pathInfo.ClientPreferences.ReadValue(string.Format("{0}_{1}", StyleMapping, this._fileInfo.JBID), A1.Value, value);
                                            if (listInputMapStyle.Count > 0 && listInputMapStyle.Contains(A1.Value))
                                            {
                                                value = listOutputMapStyle[listInputMapStyle.IndexOf(A1.Value)].Replace("--", "=");
                                            }
                                            if (string.IsNullOrWhiteSpace(value))
                                            { value = GetXmlMapping(A1.Value); }

                                            if (!string.IsNullOrWhiteSpace(value))
                                            {
                                                if (!stylesInDocument[A1.Value]) stylesInDocument[A1.Value] = true;

                                                XElement E2 = this.StringToElement(value, E1, A1);
                                                if (E2 != null) E1.ReplaceWith(E2);
                                            }
                                        }
                                    }
                                }
                            }
                        }
                    }
                    #endregion



                    this.RemoveAttribute(ref doc, "//p[@style='Spice3G']", "style");
                    this.RemoveAttribute(ref doc, "//p[@style='Normal']", "style");
                    this.RemoveAttribute(ref doc, "//p[@style='Normal (Web)']", "style");

                    this.WordStylesToXml(ref doc, "p", "miscellaneous", new XElement("miscellaneous"));
                    this.WordStylesToXml(ref doc, "p", "saluta", new XElement("salutation"));
                    this.WordStylesToXml(ref doc, "p", "salute", new XElement("salutation"));
                    this.WordStylesToXml(ref doc, "p", "Signature", new XElement("signature"));

                    this.WordStylesToXml(ref doc, "p", "S1", new XElement("title"), new XElement("ssec1"));
                    this.WordStylesToXml(ref doc, "p", "S2", new XElement("title"), new XElement("ssec2"));
                    this.WordStylesToXml(ref doc, "p", "S3", new XElement("title"), new XElement("ssec3"));
                    this.WordStylesToXml(ref doc, "p", "S4", new XElement("title"), new XElement("ssec4"));
                    this.WordStylesToXml(ref doc, "p", "S5", new XElement("title"), new XElement("ssec5"));
                    this.WordStylesToXml(ref doc, "p", "S6", new XElement("title"), new XElement("ssec6"));
                    this.WordStylesToXml(ref doc, "p", "S7", new XElement("title"), new XElement("ssec7"));
                    this.WordStylesToXml(ref doc, "p", "S8", new XElement("title"), new XElement("ssec8"));
                    this.WordStylesToXml(ref doc, "p", "S9", new XElement("title"), new XElement("ssec9"));
                    this.WordStylesToXml(ref doc, "p", "H1", new XElement("title"), new XElement("sec1"));
                    this.WordStylesToXml(ref doc, "p", "H2", new XElement("title"), new XElement("sec2"));
                    this.WordStylesToXml(ref doc, "p", "H3", new XElement("title"), new XElement("sec3"));
                    this.WordStylesToXml(ref doc, "p", "H4", new XElement("title"), new XElement("sec4"));
                    this.WordStylesToXml(ref doc, "p", "H5", new XElement("title"), new XElement("sec5"));
                    this.WordStylesToXml(ref doc, "p", "H6", new XElement("title"), new XElement("sec6"));
                    this.WordStylesToXml(ref doc, "p", "H7", new XElement("title"), new XElement("sec7"));
                    this.WordStylesToXml(ref doc, "p", "H8", new XElement("title"), new XElement("sec8"));
                    this.WordStylesToXml(ref doc, "p", "H9", new XElement("title"), new XElement("sec9"));
                    this.WordStylesToXml(ref doc, "p", "sec1", new XElement("title"), new XElement("sec1"));
                    this.WordStylesToXml(ref doc, "p", "sec2", new XElement("title"), new XElement("sec2"));
                    this.WordStylesToXml(ref doc, "p", "sec3", new XElement("title"), new XElement("sec3"));
                    this.WordStylesToXml(ref doc, "p", "sec4", new XElement("title"), new XElement("sec4"));
                    this.WordStylesToXml(ref doc, "p", "sec5", new XElement("title"), new XElement("sec5"));
                    this.WordStylesToXml(ref doc, "p", "sec6", new XElement("title"), new XElement("sec6"));
                    this.WordStylesToXml(ref doc, "p", "sec7", new XElement("title"), new XElement("sec7"));
                    this.WordStylesToXml(ref doc, "p", "sec8", new XElement("title"), new XElement("sec8"));
                    this.WordStylesToXml(ref doc, "p", "sec9", new XElement("title"), new XElement("sec9"));



                    this.WordStylesToXml(ref doc, "p", "A1", new XElement("title"), new XElement("sec1", new XAttribute("type", "appendix")));
                    this.WordStylesToXml(ref doc, "p", "A2", new XElement("title"), new XElement("sec2", new XAttribute("type", "appendix")));
                    this.WordStylesToXml(ref doc, "p", "A3", new XElement("title"), new XElement("sec3", new XAttribute("type", "appendix")));
                    this.WordStylesToXml(ref doc, "p", "A4", new XElement("title"), new XElement("sec4", new XAttribute("type", "appendix")));
                    this.WordStylesToXml(ref doc, "p", "A5", new XElement("title"), new XElement("sec5", new XAttribute("type", "appendix")));
                    this.WordStylesToXml(ref doc, "p", "A6", new XElement("title"), new XElement("sec6", new XAttribute("type", "appendix")));
                    this.WordStylesToXml(ref doc, "p", "A7", new XElement("title"), new XElement("sec7", new XAttribute("type", "appendix")));
                    this.WordStylesToXml(ref doc, "p", "A8", new XElement("title"), new XElement("sec8", new XAttribute("type", "appendix")));
                    this.WordStylesToXml(ref doc, "p", "A9", new XElement("title"), new XElement("sec9", new XAttribute("type", "appendix")));

                    this.WordStylesToXml(ref doc, "p", "1 title", new XElement("para", new XAttribute("style", "title")));
                    this.WordStylesToXml(ref doc, "p", "2 sub-title", new XElement("para", new XAttribute("style", "subtitle")));
                    this.WordStylesToXml(ref doc, "p", "3 alt-title", new XElement("para", new XAttribute("style", "alttitle")));
                    this.WordStylesToXml(ref doc, "p", "4 alt-subtitle", new XElement("para", new XAttribute("style", "altsubtitle")));

                    this.WordStylesToXml(ref doc, "p", "copy-editor", new XElement("COPYEDITOR"));
                    this.WordStylesToXml(ref doc, "p", "copyeditor", new XElement("COPYEDITOR"));
                    this.WordStylesToXml(ref doc, "p", "pre-editor", new XElement("PREEDITOR"));
                    this.WordStylesToXml(ref doc, "p", "copyediting-level", new XElement("COPYEDITING-LEVEL"));
                    this.WordStylesToXml(ref doc, "p", "ResponsibleEditor", new XElement("ResponsibleEditor"));

                    #region 39307
                    this.WordStylesToXml(ref doc, "p", "H1A", new XElement("title"), new XElement("sec1a"));
                    this.WordStylesToXml(ref doc, "p", "H2A", new XElement("title"), new XElement("sec2a"));
                    this.WordStylesToXml(ref doc, "p", "H3A", new XElement("title"), new XElement("sec3a"));
                    #endregion


                    this.WordStylesToXml(ref doc, "p", "list-title", new XElement("list-title"));

                    this.WordStylesToXml(ref doc, "p", "FeatureH1", new XElement("title"), new XElement("ssec1", new XAttribute("style", "FeatureH1"))); //	25996
                    this.WordStylesToXml(ref doc, "p", "FeatureH2", new XElement("title"), new XElement("ssec2", new XAttribute("style", "FeatureH2")));
                    this.WordStylesToXml(ref doc, "p", "FeatureH3", new XElement("title"), new XElement("ssec3", new XAttribute("style", "FeatureH3")));

                    this.WordStylesToXml(ref doc, "p", "author-byline", new XElement("author-byline")); //34322

                    #region List in Section Heading
                    if (this._client != "Wiley_Dummies")
                    {
                        int count;
                        do
                        {
                            count = 0;
                            foreach (XElement ele in doc.XPathSelectElements("//list-item/sec | //list-item/sec0 | //list-item/sec1 | //list-item/sec2 | //list-item/sec3 | //list-item/sec4 | //list-item/sec5 | //list-item/sec6 | //list-item/sec7 | //list-item/sec8 | //list-item/sec9 | //list-item/ssec1 | //list-item/ssec2 | //list-item/ssec3 | //list-item/ssec4 | //list-item/ssec5 | //list-item/ssec6 | //list-item/ssec7 | //list-item/ssec8 | //list-item/ssec9", nsm).Reverse())
                            {
                                XElement par = ele.Parent;
                                XNode pre = ele.PreviousNode;

                                if (pre != null)
                                {
                                    if (pre.NodeType == XmlNodeType.Element)
                                    {
                                        XElement label = pre as XElement;
                                        if (label.Name.LocalName == "label") label.Remove();
                                    }
                                }

                                XAttribute att1 = par.Attribute("id");
                                if (att1 != null)
                                {
                                    XAttribute att2 = ele.Attribute("id");
                                    if (att2 == null) ele.Add(att1);
                                }

                                par.ReplaceWith(par.Nodes());
                                ++count;
                            }

                            foreach (XElement ele in doc.XPathSelectElements("//list[not(child::list-item) and not(child::list) and not(child::title)]", nsm).Reverse())
                            {
                                ele.ReplaceWith(ele.Nodes());
                                ++count;
                            }
                        }
                        while (count != 0);
                    }
                    #endregion
                }

                #region List
                {
                    this.MoveUp(ref doc, "//Spice3GList[not(child::list-item)]", "list-item");
                    this.MoveUp(ref doc, "//list[not(child::list-item) and not(child::Spice3GList)]", "Spice3GList");

                    Dictionary<int, XElement> list_ext = new Dictionary<int, XElement>();

                    foreach (XElement item in doc.XPathSelectElements("//list-item[not(@left_ind)]", nsm))
                    {
                        int li = 0;
                        {
                            XElement E1 = item.Element("p");
                            if (E1 != null)
                            {
                                int lli = 0, lfi = 0;

                                XAttribute A11 = E1.Attribute("left_ind");
                                if (A11 != null) int.TryParse(A11.Value, out lli);

                                // 26358 # first_ind removed
                                //XAttribute A12 = E1.Attribute("first_ind");
                                //if (A12 != null) int.TryParse(A12.Value, out lfi);

                                li = lli + lfi;
                            }
                        }

                        item.SetAttributeValue("left_ind", li);
                    }

                    ExportXml_Common.TakeDescendantAttribute(doc.XPathSelectElements("//tgroup", nsm), "p", new List<XName> { "left_ind" }, true);
                    this.SwapChild(ref doc, "//label/list-item"); //204273 :: nithya :: spirit 37494 

                    #region spirit 52595
                    {
                        foreach (XElement element in doc.XPathSelectElements("//list-item", nsm).ToList())
                        {
                            XNode NN = element.NextNode;
                            if (NN != null && NN.NodeType == XmlNodeType.Element)
                            {
                                XElement NE = NN as XElement;
                                if (NE != null && NE.Name.LocalName == "p")
                                {
                                    XAttribute A1 = NE.Attribute("style");
                                    if (A1 != null && Regex.IsMatch(A1.Value, @"^(Float-Caption)$", RegexOptions.IgnoreCase))
                                    {
                                        XNode NN2 = NN.NextNode;
                                        if (NN2 != null && NN2.NodeType == XmlNodeType.Element)
                                        {
                                            XElement NE2 = NN2 as XElement;
                                            if (ExportXml_Common.IsIdentical(element, NE2))
                                            {
                                                XElement listPara = NE2.Descendants("p").Where(r => (r.Attribute("style") != null && Regex.IsMatch(r.Attribute("style").Value, @"^(list-continue)$", RegexOptions.IgnoreCase))).FirstOrDefault();
                                                if (listPara != null)
                                                {
                                                    element.Add(new XElement("MoveOutofList", NN));
                                                    NN.Remove();
                                                }
                                            }
                                        }
                                    }
                                }
                            }
                        }
                    }
                    #endregion

                    // ExportXml_Common.CleanEmptyElement(doc.XPathSelectElements("//p"),false); //Spirit ::59969

                    foreach (XElement item in doc.XPathSelectElements("//list-item", nsm))
                    {
                        // list level
                        int ll = 0;
                        {
                            XAttribute A1 = item.Attribute("level");
                            if (A1 != null) int.TryParse(A1.Value, out ll);
                        }

                        if (ll == 0)
                        {
                            list_ext.Clear();
                            list_ext.Add(ll, item);
                        }
                        else
                        {
                            foreach (int k in list_ext.Keys.ToList())
                            {
                                if (k >= ll && list_ext.ContainsKey(k))
                                {
                                    list_ext.Remove(k);
                                }
                            }

                            XNode N1 = item.PreviousNode;
                            if (N1 != null)
                            {
                                if (N1.NodeType == XmlNodeType.Element)
                                {
                                    XElement E1 = N1 as XElement;

                                    if (E1.Name != item.Name)
                                    {
                                        list_ext.Clear();
                                    }
                                }
                            }

                            list_ext.Add(ll, item);
                        }

                        // list indent
                        int li = 0;
                        {
                            XAttribute A2 = item.Attribute("left_ind");
                            if (A2 != null) int.TryParse(A2.Value, out li);
                        }

                        if (li > 0)
                        {
                            XElement refElement = item;

                            XNode nextNode = refElement.NextNode;

                            while (nextNode != null)
                            {
                                if (nextNode.NodeType != XmlNodeType.Element) break;

                                XElement nextElement = nextNode as XElement;
                                //if (nextElement.Name.LocalName != "p") break;

                                if (nextElement.Name.LocalName == "list-item")
                                {
                                    break;
                                }
                                //204273 :: nithya
                                //else if (!Regex.IsMatch(nextElement.Name.LocalName, @"^(p)$"))
                                //else if (!Regex.IsMatch(nextElement.Name.LocalName, @"^(p|block)$"))
                                //204273 :: updated to exclude reference part being include in list item (brill)
                                else if (!Regex.IsMatch(nextElement.Name.LocalName, @"^(p|block|bibliography|further-reading)$"))
                                {

                                    XAttribute attr = nextElement.Attribute("left_ind"); //204273 :: nithya :: spirit 37494
                                    if (attr == null) //204273 :: nithya :: spirit 37494                                    
                                    {
                                        //nextElement = nextElement.Element("p"); //204947 [Spirit: 43928] - Commented and fine-tuned in next line
                                        nextElement = nextElement.Elements().Where(r => Regex.IsMatch(r.Name.LocalName, @"^(p|def-item)$")).FirstOrDefault(); //204947 [Spirit: 43928]
                                        if (nextElement == null)
                                        {
                                            break;
                                        }
                                    }
                                }

                                int pli = 0, pfi = 0;

                                XAttribute A3 = nextElement.Attribute("left_ind");
                                if (A3 != null) int.TryParse(A3.Value, out pli);

                                // 26358, 32798 # first_ind removed
                                //XAttribute A4 = nextElement.Attribute("first_ind");
                                //if (A4 != null) int.TryParse(A4.Value, out pfi);

                                int pi = pli + pfi;

                                if (pi < li)
                                {
                                    XNode nextNodeToProcess = null;

                                    foreach (int k in list_ext.Keys.Reverse())
                                    {
                                        int nli = 0;

                                        XAttribute A5 = list_ext[k].Attribute("left_ind");
                                        if (A5 != null) int.TryParse(A5.Value, out nli);

                                        if (pi >= nli)
                                        {
                                            refElement = list_ext[k];
                                            nextNodeToProcess = nextNode.NextNode;

                                            XElement newElement = new XElement(refElement.Name, refElement.Attributes(), nextNode);
                                            newElement.SetAttributeValue("style", "list-continue");

                                            nextNode.ReplaceWith(newElement);
                                            break;
                                        }
                                    }

                                    if (nextNodeToProcess == null)
                                        break;
                                }
                                else
                                {
                                    refElement.Add(nextNode);
                                    nextNode.Remove();

                                    nextNode = refElement.NextNode;
                                }
                            }
                        }
                    }

                    #region 68147  

                    foreach (XElement element in doc.XPathSelectElements("//list-item", nsm).ToList())
                    {
                        XNode NN = element.NextNode;
                        if (NN != null && NN.NodeType == XmlNodeType.Element)
                        {
                            XElement NE = NN as XElement;
                            if (NE.Name.LocalName == "p" && ((IEnumerable<XElement>)NE.Elements()).Count() == 1)
                            {
                                XElement NK = NE.Descendants("display").FirstOrDefault();
                                if (NK != null && NK.Name.LocalName == "display")
                                {
                                    XElement NR = element.Descendants("p").LastOrDefault();
                                    if (NR != null)
                                    {
                                        NR.Add(NE);
                                        NE.Remove();
                                    }
                                }
                            }
                        }
                    }
                    #endregion


                    int L1 = 6, L2 = 12;

                    foreach (XElement element in doc.XPathSelectElements("//list-item[@format='bullet' and not(@style='list-continue') and @text and @font]", nsm))
                    {
                        bool required = true;

                        #region Spirit #14500
                        XElement E1 = element.Element("label");
                        XElement E2 = element.Element("p");
                        if (E1 != null)
                        {
                            required = false;
                        }
                        else if (E2 != null)
                        {
                            XElement E3 = E2.Element("label");
                            if (E3 != null) required = false;
                        }
                        #endregion

                        if (required)
                        {
                            string text = element.Attribute("text").Value;
                            string font = element.Attribute("font").Value;

                            XElement label = new XElement("label");
                            XElement symbol = new XElement("symbol");
                            symbol.SetAttributeValue("font", font);
                            symbol.Add(text);
                            label.Add(symbol);
                            element.AddFirst(label);
                        }

                        element.Attribute("text").Remove();
                        element.Attribute("font").Remove();
                    }



                    #region spirit 22542 :: Handle List Heading

                    foreach (XElement element in doc.XPathSelectElements("//list-title[not(parent::list-item or parent::Spice3GList or parent::list)]", nsm).Reverse())
                    {
                        XNode node = element.NextNode;
                        while (node != null)
                        {
                            if (node.NodeType != XmlNodeType.Element) break;

                            XElement next = node as XElement;

                            if (Regex.IsMatch(next.Name.LocalName, @"^(list-item|list|Spice3GList)$"))
                            {
                                next.AddFirst(element);
                                element.Remove();
                            }
                            else if (Regex.IsMatch(next.Name.LocalName, @"^(p)$"))
                            {
                                if (string.IsNullOrWhiteSpace(next.Value))
                                {
                                    node = node.NextNode;
                                    continue;
                                }
                            }
                            break;
                        }
                    }

                    #endregion

                    List<string> lists = new List<string>();

                    foreach (XElement element in doc.XPathSelectElements("//list-item[not(parent::list)]", nsm).Reverse())
                    {
                        //string level = "0", format = "bullet";
                        string level = "99", format = "unknown";

                        foreach (XAttribute attribute in element.Attributes())
                        {
                            switch (attribute.Name.LocalName)
                            {
                                case "level": level = attribute.Value; break;
                                case "format": format = attribute.Value; break;
                            }
                        }

                        string name = string.Format("list_{0}_{1}", level.PadLeft(L1, '0'), format);
                        if (!lists.Contains(name)) lists.Add(name);

                        XElement list = new XElement(name);
                        list.Add(element);
                        element.ReplaceWith(list);
                    }

                    if (lists.Count > 0)
                    {
                        lists.Sort();
                        lists.Reverse();

                        List<string> subList = new List<string>();

                        foreach (string list in lists)
                        {
                            foreach (XElement element in doc.XPathSelectElements(string.Format("//{0}", list), nsm).Reverse())
                            {
                                // Back
                                if (subList.Count > 0)
                                {
                                    do
                                    {
                                        XNode node = element.NextNode;
                                        if (node == null) break;
                                        if (node.NodeType != XmlNodeType.Element) break;

                                        XElement next = node as XElement;
                                        if (next.Name.LocalName != list)
                                        {
                                            if (!subList.Contains(next.Name.LocalName)) break;
                                            if (next.Name.LocalName.Substring(0, L2) == list.Substring(0, L2)) break;
                                            element.Add(next);
                                        }
                                        else
                                        {
                                            #region spirit 30175 :: To avoid mege with same level if list-title present
                                            XElement E0 = next.Elements("list-item").FirstOrDefault();
                                            if (E0 != null)
                                            {
                                                if (E0.Descendants("list-title").FirstOrDefault() != null) break;
                                            }
                                            #endregion

                                            element.Add(next.Nodes());
                                        }
                                        next.Remove();
                                    }
                                    while (true);
                                }

                                // Front
                                {
                                    XNode node = element.PreviousNode;
                                    if (node == null) continue;
                                    if (node.NodeType != XmlNodeType.Element) continue;

                                    #region 55391::Lakshmi
                                    XElement E0 = element.Elements("list-item").FirstOrDefault();
                                    if (E0 != null)
                                    {
                                        if (E0.Descendants("list-title").FirstOrDefault() != null) continue;
                                    }
                                    #endregion

                                    XElement previous = node as XElement;
                                    if (previous.Name.LocalName != list) continue;
                                    previous.Add(element.Nodes());
                                    element.Remove();
                                }
                            }
                            subList.Add(list);

                        }



                        foreach (string list in lists)
                        {
                            foreach (XElement element in doc.XPathSelectElements(string.Format("//{0}", list), nsm).Reverse())
                            {
                                string[] temp = list.Split(new char[] { ' ', '_' }, 3, StringSplitOptions.RemoveEmptyEntries);
                                if (temp.Length == 3)
                                {
                                    XElement listGroup = new XElement(temp[0]);
                                    listGroup.Add(new XAttribute("type", temp[2]));
                                    listGroup.Add(element.Nodes());
                                    element.ReplaceWith(listGroup);
                                }
                            }
                        }
                    }

                    foreach (XElement element in doc.XPathSelectElements("//list-item[@format]", nsm))
                    { element.Attribute("format").Remove(); }

                    foreach (XElement element in doc.XPathSelectElements("//list-item[@text]", nsm))
                    { element.Attribute("text").Remove(); }

                    foreach (XElement element in doc.XPathSelectElements("//list-item[@font]", nsm))
                    { element.Attribute("font").Remove(); }




                    foreach (XElement element in doc.XPathSelectElements("//list-item[@level]", nsm))
                    { element.Attribute("level").Remove(); }

                    //foreach (XElement element in doc.XPathSelectElements("//list[not(@*) and not(child::list-item)]"))
                    //{
                    //    element.AddBeforeSelf(element.Nodes());
                    //    element.Remove();
                    //}
                    int count = 0;
                    do
                    {
                        count = 0;
                        foreach (XElement element in doc.XPathSelectElements("//list", nsm).Reverse())
                        {
                            XNode node = element.PreviousNode;
                            if (node != null)
                            {
                                if (node.NodeType == XmlNodeType.Element)
                                {
                                    XElement sibling = node as XElement;
                                    if (sibling.Name.LocalName == "list-item")
                                    {
                                        ++count;
                                        sibling.Add(element);
                                        element.Remove();
                                    }
                                }
                            }
                        }
                    } while (count != 0);

                    do
                    {
                        XElement element = doc.XPathSelectElement("//list-item[@style='list-continue']", nsm);
                        if (element == null) break;

                        element.SetAttributeValue("style", null);

                        XNode previousNode = element.PreviousNode;
                        if (previousNode != null)
                        {
                            if (previousNode.NodeType == XmlNodeType.Element)
                            {
                                XElement previousElement = previousNode as XElement;

                                if (element.Name == previousElement.Name)
                                {
                                    previousElement.Add(element.Nodes());
                                    element.Remove();
                                }
                            }
                        }
                    }
                    while (true);

                    this.TakeUpIfFirstChild(ref doc, ref nsm, "//list-item/p[not(@style='Float-Caption') and not(@style='Display-Caption')]/label"); // 67993


                    this.RenameElement(ref doc, "//list-title", "title");
                    this.TakeUpIfFirstChild(ref doc, ref nsm, "//list-item[not(@style='RunInHead')]/title");
                }


                #endregion

                #region Table
                {
                    foreach (XElement tgroup in doc.XPathSelectElements("//tgroup", nsm))
                    {
                        THeadType theadType = THeadType.Unknown;
                        string previous = "tbody";

                        while (true)
                        {
                            XElement row = tgroup.Element("row");
                            if (row == null) break;

                            string name = "tbody";

                            foreach (XElement entry in row.Elements("entry"))
                            {
                                XAttribute rowspan = entry.Attribute("rowspan");
                                if (rowspan != null)
                                {
                                    if (rowspan.Value == "no")
                                    {
                                        name = previous;
                                        goto identified;
                                    }
                                }

                                if (theadType != THeadType.Style)
                                {
                                    XAttribute fill = entry.Attribute("fill");
                                    if (fill != null)
                                    {
                                        if (fill.Value == GlobalV._tableColumnHeadColor)
                                        {
                                            name = "thead";
                                            theadType = THeadType.Shading;
                                            goto identified;
                                        }
                                    }
                                }

                                if (theadType != THeadType.Shading)
                                {
                                    foreach (XElement p in entry.Descendants("p")) //62889 :: Descendant updated
                                    {
                                        XAttribute style = p.Attribute("style");
                                        if (style != null)
                                        {
                                            if (style.Value == GlobalV._tableColumnHeadStyle)
                                            {
                                                name = "thead";
                                                theadType = THeadType.Style;
                                                goto identified;
                                            }
                                        }
                                    }
                                }
                            }

                        identified:
                            previous = name;

                            XElement parent = null;
                            XNode N1 = row.PreviousNode;
                            if (N1 != null)
                            {
                                if (N1.NodeType == XmlNodeType.Element)
                                {
                                    XElement E1 = N1 as XElement;

                                    if (E1.Name.LocalName == name) parent = E1;
                                }
                            }
                            if (parent == null)
                            {
                                row.ReplaceWith(new XElement(name, row));
                            }
                            else
                            {
                                parent.Add(row);
                                row.Remove();
                            }
                        }
                    }

                    foreach (XElement element in doc.XPathSelectElements("//tgroup[@direction='right_to_left' and @cols]", nsm))
                    {
                        int col = int.Parse(element.Attribute("cols").Value);

                        if (col > 0)
                        {
                            Dictionary<string, string> colnumb = new Dictionary<string, string>();
                            Dictionary<string, string> colname = new Dictionary<string, string>();

                            for (int i = 1; i <= col; ++i)
                            {
                                colnumb.Add(Convert.ToString(i), Convert.ToString(col - i + 1));
                                colname.Add(string.Format("col{0}", i), string.Format("col{0}", col - i + 1));
                            }

                            List<XElement> colspecs = new List<XElement>();

                            foreach (XElement table in element.Elements())
                            {
                                if ((table.Name == "thead") || (table.Name == "tbody"))
                                {
                                    foreach (XElement row in table.Elements("row"))
                                    {
                                        Stack<XElement> entries = new Stack<XElement>();
                                        foreach (XElement entry in row.Elements("entry").Reverse())
                                        {
                                            XAttribute cnum = entry.Attribute("colnum");
                                            XAttribute cnam = entry.Attribute("colname");
                                            XAttribute csta = entry.Attribute("namest");
                                            XAttribute cend = entry.Attribute("nameend");

                                            if (cnum != null) cnum.Value = colnumb[cnum.Value];
                                            if (cnam != null) cnam.Value = colname[cnam.Value];

                                            if ((csta != null) && (cend != null))
                                            {
                                                string temp = colname[csta.Value];
                                                csta.Value = colname[cend.Value];
                                                cend.Value = temp;
                                            }
                                            else if (csta != null)
                                            { csta.Remove(); }
                                            else if (cend != null)
                                            { cend.Remove(); }

                                            entries.Push(entry);

                                            entry.Remove();
                                        }

                                        while (entries.Count > 0)
                                        { row.AddFirst(entries.Pop()); }
                                    }
                                }
                                else if (table.Name == "colspec")
                                {
                                    colspecs.Add(table);
                                }
                            }

                            if (colspecs.Count > 0)
                            {
                                foreach (XElement colspec in colspecs)
                                {
                                    XAttribute cnum = colspec.Attribute("colnum");
                                    XAttribute cnam = colspec.Attribute("colname");

                                    if (cnum != null) cnum.Value = colnumb[cnum.Value];
                                    if (cnam != null) cnam.Value = colname[cnam.Value];

                                    element.AddFirst(colspec);
                                    colspec.Remove();
                                }
                            }
                        }

                        element.Attribute("direction").Remove();
                    }

                    bool bTableHeadRuleForSpannedCells = true;
                    //string sTableHeadRuleForSpannedCells = this._pathInfo.ClientPreferences.GetValue("TableHeadRuleForSpannedCells", bTableHeadRuleForSpannedCells.ToString());
                    //bool.TryParse(sTableHeadRuleForSpannedCells, out bTableHeadRuleForSpannedCells);

                    #region frame
                    foreach (XElement tgroup in doc.XPathSelectElements("//tgroup", nsm))
                    {
                        string tableFrame = "none", tableColsep = "0", tableRowsep = "0";

                        WordtoXmlconversion.Status tableTop = Status.Ideal, tableBottom = Status.Ideal, tableLeft = Status.Ideal, tableRight = Status.Ideal;

                        this.TableAttribute(tgroup, ref tableRowsep, ref tableColsep, ref tableTop, ref tableBottom, ref tableLeft, ref tableRight);

                        int entryLeftCount = 0, entryRightCount = 0;

                        List<XElement> rows = tgroup.Descendants("row").ToList();

                        int N1 = rows.Count;

                        for (int I1 = 1; I1 <= N1; ++I1)
                        {
                            XElement row = rows[I1 - 1];

                            bool isHead = (row.Parent.Name.LocalName == "thead") && bTableHeadRuleForSpannedCells;

                            string rowColsep = tableColsep, rowRowsep = tableRowsep;

                            int entryTopCount = 0, entryBottomCount = 0;

                            List<XElement> entries = row.Elements("entry").ToList();

                            int N2 = entries.Count;

                            for (int I2 = 1; I2 <= N2; ++I2)
                            {
                                XElement entry = entries[I2 - 1];

                                string entryColsep = tableColsep, entryRowsep = tableRowsep;

                                WordtoXmlconversion.Status entryTop = Status.Ideal, entryBottom = Status.Ideal, entryLeft = Status.Ideal, entryRight = Status.Ideal;

                                this.TableAttribute(entry, ref entryRowsep, ref entryColsep, ref entryTop, ref entryBottom, ref entryLeft, ref entryRight);

                                #region cell with bottom rule
                                switch (entryBottom)
                                {
                                    case Status.On:
                                        ++entryBottomCount;
                                        entryRowsep = "1";
                                        break;

                                    case Status.Off:
                                        --entryBottomCount;
                                        entryRowsep = "0";
                                        break;
                                }

                                if (isHead && entryRowsep == "0")
                                {
                                    XAttribute namest = entry.Attribute("namest");
                                    XAttribute nameend = entry.Attribute("nameend");

                                    if (namest != null && nameend != null)
                                    {
                                        if (namest.Value != nameend.Value)
                                            entryRowsep = "1";
                                    }
                                }

                                this.UpdateAttribute(entry, "rowsep", entryRowsep);
                                #endregion

                                #region cell with top rule
                                switch (entryTop)
                                {
                                    case Status.On:
                                        ++entryTopCount;

                                        if (I1 > 1)
                                        {
                                            XElement row2 = rows[I1 - 2];
                                            List<XElement> entries2 = row2.Elements("entry").ToList();
                                            if (entries2.Count == N2) this.UpdateAttribute(entries2[I2 - 1], "rowsep", "1");
                                        }
                                        break;

                                    case Status.Off:
                                        --entryTopCount;
                                        break;
                                }
                                #endregion

                                #region cell with left rule
                                switch (entryLeft)
                                {
                                    case Status.On:
                                        if (I2 == 1)
                                        {
                                            ++entryLeftCount;
                                        }
                                        else
                                        {
                                            this.UpdateAttribute(entries[I2 - 2], "colsep", "1");
                                        }
                                        break;
                                }
                                #endregion

                                #region cell with right rule
                                switch (entryRight)
                                {
                                    case Status.On:
                                        entryColsep = "1";
                                        if (I2 == N2) ++entryRightCount;
                                        break;

                                    case Status.Off:
                                        entryColsep = "0";
                                        break;
                                }

                                this.UpdateAttribute(entry, "colsep", entryColsep);
                                #endregion
                            }

                            if (N2 == entryBottomCount)
                            {
                                rowRowsep = "1";
                                if (I1 == N1) tableBottom = Status.On;
                            }
                            else if (N2 + entryBottomCount == 0)
                            {
                                rowRowsep = "0";
                            }

                            this.UpdateAttribute(row, "rowsep", rowRowsep);

                            if (N2 == entryTopCount)
                            {
                                if (I1 == 1) // first row
                                {
                                    tableTop = Status.On;
                                }
                                else
                                {
                                    XElement row2 = rows[I1 - 2];

                                    this.UpdateAttribute(row2, "rowsep", "1");

                                    foreach (XElement entries2 in row2.Elements("entry"))
                                        this.UpdateAttribute(entries2, "rowsep", "1");
                                }
                            }
                        }

                        if (N1 == entryLeftCount) tableLeft = Status.On;
                        if (N1 == entryRightCount) tableRight = Status.On;

                        if (tableTop == Status.Ideal) tableTop = Status.Off;
                        if (tableBottom == Status.Ideal) tableBottom = Status.Off;
                        if (tableLeft == Status.Ideal) tableLeft = Status.Off;
                        if (tableRight == Status.Ideal) tableRight = Status.Off;

                        if (tableTop == Status.On && tableBottom == Status.On)
                        {
                            if (tableLeft == Status.On && tableRight == Status.On)
                            {
                                //if (tableRowsep != "0" && tableColsep != "0") //204273 nithya :: spirit 39694 updated for frame type border 
                                //{
                                //    tableFrame = "allBorder";
                                //}
                                //else
                                //{
                                tableFrame = "all";
                                //}
                            }
                            else tableFrame = "topbot";
                        }
                        else if (tableTop == Status.On)
                        {
                            tableFrame = "top";
                        }
                        else if (tableBottom == Status.On)
                        {
                            tableFrame = "bottom";
                        }
                        else if (tableLeft == Status.On && tableRight == Status.On)
                        {
                            tableFrame = "sides";
                        }
                        else if (tableLeft == Status.On)
                        {
                            tableFrame = "left";
                        }
                        else if (tableRight == Status.On)
                        {
                            tableFrame = "right";
                        }

                        this.UpdateAttribute(tgroup, "frame", tableFrame);
                        this.UpdateAttribute(tgroup, "rowsep", tableRowsep);
                        this.UpdateAttribute(tgroup, "colsep", tableColsep);
                    }
                    #endregion

                    //#region  Remove rowsep attribute
                    //{
                    //    bool bRemoveAttributeRowsep = false;
                    //    string sRemoveAttributeRowsep = this._pathInfo.ClientPreferences.GetValue("RemoveAttributeRowsep", bRemoveAttributeRowsep.ToString());
                    //    bool.TryParse(sRemoveAttributeRowsep, out bRemoveAttributeRowsep);

                    //    if (bRemoveAttributeRowsep)
                    //        this.RemoveAttribute(ref doc, "//entry[@rowsep] | //row[@rowsep] | //tgroup[@rowsep]", "rowsep");
                    //}
                    //#endregion

                    #region  Remove colsep attribute
                    {
                        bool bRemoveAttributeColsep = false;
                        //string sRemoveAttributeColsep = this._pathInfo.ClientPreferences.GetValue("RemoveAttributeColsep", bRemoveAttributeColsep.ToString());
                        //bool.TryParse(sRemoveAttributeColsep, out bRemoveAttributeColsep);

                        if (bRemoveAttributeColsep)
                            this.RemoveAttribute(ref doc, "//entry[@colsep] | //row[@colsep] | //tgroup[@colsep]", "colsep");
                    }
                    #endregion

                    #region Hidden Columns
                    {
                        bool hasHidden = false;

                        foreach (XElement element in doc.XPathSelectElements("//tgroup[@cols]", nsm))
                        {
                            int col = int.Parse(element.Attribute("cols").Value);
                            int maxCol = 1, actCol = col;

                            while (actCol > maxCol)
                            {
                                Dictionary<int, int> span = new Dictionary<int, int>();
                                int rows = 0;

                                foreach (XElement table in element.Elements())
                                {
                                    if ((table.Name == "thead") || (table.Name == "tbody"))
                                    {
                                        foreach (XElement row in table.Elements("row"))
                                        {
                                            int entries = 0;

                                            foreach (XElement entry in row.Elements("entry").Reverse())
                                            {
                                                XAttribute csta = entry.Attribute("namest");
                                                XAttribute cend = entry.Attribute("nameend");
                                                XAttribute cspn = entry.Attribute("colspan");

                                                if (csta == null)
                                                {
                                                    if (cend != null) cend.Remove();
                                                    if (cspn != null) cspn.Remove();
                                                }
                                                else if (cend == null)
                                                {
                                                    csta.Remove();
                                                    if (cspn != null) cspn.Remove();
                                                }
                                                else
                                                {
                                                    int sta = int.Parse(csta.Value.Substring(3));
                                                    int end = int.Parse(cend.Value.Substring(3));

                                                    for (int e = sta; e <= end; ++e)
                                                    {
                                                        if (!span.ContainsKey(e)) span.Add(e, 0);
                                                        ++span[e];
                                                    }
                                                }

                                                ++entries;
                                            }

                                            if (actCol == entries) goto TryNextTableForHiddenColumns;

                                            maxCol = Math.Max(maxCol, entries);
                                            ++rows;
                                        }
                                    }
                                }

                                List<int> hidden = span.Where(p => p.Value == rows).OrderBy(p => p.Key).Select(p => p.Key).ToList();

                                if (hidden.Count > 0)
                                {
                                    hasHidden = true;

                                    Dictionary<string, string> newNum = new Dictionary<string, string>();
                                    Dictionary<string, string> newSta = new Dictionary<string, string>();
                                    Dictionary<string, string> newEnd = new Dictionary<string, string>();

                                    for (int os = 1, ns = 1, ne = 0; os <= actCol; ++os)
                                    {
                                        newNum.Add(os.ToString(), ns.ToString());
                                        newSta.Add(string.Format("col{0}", os), string.Format("col{0}", ns));
                                        // if (!hidden.Contains(os)) { ++ns; ++ne; }
                                        if (hidden[0] != os) { ++ns; ++ne; }
                                        newEnd.Add(string.Format("col{0}", os), string.Format("col{0}", ne));
                                    }

                                    List<string> colname = new List<string>();

                                    foreach (XElement table in element.Elements().Reverse())
                                    {
                                        if ((table.Name == "thead") || (table.Name == "tbody"))
                                        {
                                            foreach (XElement row in table.Elements("row"))
                                            {
                                                Stack<XElement> entries = new Stack<XElement>();
                                                foreach (XElement entry in row.Elements("entry").Reverse())
                                                {
                                                    XAttribute cnum = entry.Attribute("colnum");
                                                    XAttribute cnam = entry.Attribute("colname");
                                                    XAttribute csta = entry.Attribute("namest");
                                                    XAttribute cend = entry.Attribute("nameend");
                                                    XAttribute cspn = entry.Attribute("colspan");

                                                    if (cnum != null) cnum.Value = newNum[cnum.Value];
                                                    if (cnam != null) cnam.Value = newSta[cnam.Value];

                                                    if (csta != null)
                                                    {
                                                        csta.Value = newSta[csta.Value];
                                                        cend.Value = newEnd[cend.Value];

                                                        if (csta.Value == cend.Value)
                                                        {
                                                            csta.Remove();
                                                            cend.Remove();

                                                            if (cspn != null) cspn.Remove();
                                                        }
                                                        else if (cspn != null)
                                                        {
                                                            cspn.Value = Convert.ToString(1 + int.Parse(cend.Value.Substring(3)) - int.Parse(csta.Value.Substring(3)));
                                                        }
                                                    }
                                                }
                                            }
                                        }
                                        else if (table.Name == "colspec")
                                        {
                                            XAttribute cnum = table.Attribute("colnum");
                                            XAttribute cnam = table.Attribute("colname");

                                            if (cnum != null) cnum.Value = newNum[cnum.Value];
                                            if (cnam != null) cnam.Value = newSta[cnam.Value];

                                            if (colname.Contains(cnam.Value))
                                                table.Remove();
                                            else
                                                colname.Add(cnam.Value);
                                        }
                                    }

                                    //element.Attribute("cols").Value = Convert.ToString(col - hidden.Count);
                                    --actCol;
                                }
                                else
                                {
                                    break;
                                }
                            }

                        TryNextTableForHiddenColumns:
                            if (col != actCol) element.Attribute("cols").Value = Convert.ToString(actCol);
                        }

                        if (hasHidden) Console.WriteLine("Some hidden columns are removed in tables!");
                    }
                    #endregion

                    #region spirit 52595
                    bool bAddTableCharAlignInColSpec = true; // if "false" given then char align will be retained in the respective entry itself.
                                                             //string sAddTableCharAlignInColSpec = this._pathInfo.ClientPreferences.GetValue("AddTableCharAlignInColSpec", bAddTableCharAlignInColSpec.ToString());
                                                             //bool.TryParse(sAddTableCharAlignInColSpec, out bAddTableCharAlignInColSpec);
                                                             //if (bChangeAsperSPS && (this._client == "Wiley_Journals" || this._client == "Wiley_Journals_IN"))

                    bool bAddTableAlignIfEquals = true;
                    //string sAddTableAlignIfEquals = this._pathInfo.ClientPreferences.GetValue("AddTableAlignIfEquals", bAddTableAlignIfEquals.ToString());
                    //bool.TryParse(sAddTableAlignIfEquals, out bAddTableAlignIfEquals);
                    #endregion

                    if ((xmlType == XmlType.JATS_ACS || xmlType == XmlType.JATS_14) && _pathInfo.IsFrontEnd)
                    {
                        this.AppendAttribute(ref doc, "//entry[@char='\u200b']", new XAttribute("ZeroWidthSpace", "true"));
                    }
                    #region SPIRIT 79849 - PG0431::Selva - update Handling index bookmark in empty entry within table data.                
                    foreach (XElement element in doc.XPathSelectElements("//entry//index-term-bookmark-end[not(parent::p) and (preceding-sibling::p)]", nsm).Reverse())
                    {
                        XNode node = element.Parent;

                        XElement parent = node as XElement;

                        if (parent.Name.LocalName == "entry")
                        {
                            parent.AddAfterSelf(element);
                            element.Remove();
                        }
                    }
                    #endregion

                    foreach (XElement element in doc.XPathSelectElements("//tgroup[@cols]", nsm))
                    {
                        string colsep = "0", rowsep = "0";

                        int col = int.Parse(element.Attribute("cols").Value);
                        if (col > 0)
                        {
                            XAttribute A1 = element.Attribute("colsep");
                            XAttribute A2 = element.Attribute("rowsep");

                            if (A1 != null) colsep = A1.Value;
                            if (A2 != null) rowsep = A2.Value;

                            Dictionary<string, int>[] colAligns = new Dictionary<string, int>[col];

                            for (int i = 0; i < col; i++)
                            { colAligns[i] = new Dictionary<string, int>(); }

                            List<XElement> colspecs = new List<XElement>();

                            foreach (XElement table in element.Elements())
                            {
                                if ((table.Name == "thead") || (table.Name == "tbody"))
                                {
                                    List<XElement> rows = table.Elements("row").ToList();
                                    int row = rows.Count;
                                    if (row > 0)
                                    {
                                        int[,] rowspans = new int[row, col];
                                        for (int r = row - 1; r >= 0; r--)
                                        {
                                            XElement rowNode = rows[r];
                                            List<XElement> cells = rowNode.Elements("entry").ToList();
                                            for (int c = cells.Count - 1; c >= 0; c--)
                                            {
                                                XElement entryNode = cells[c];
                                                string rowspan = string.Empty, alig = "left";
                                                int colnum = 0;
                                                foreach (XAttribute att in entryNode.Attributes())
                                                {
                                                    switch (att.Name.LocalName)
                                                    {
                                                        case "morerows":
                                                        case "rowspan": rowspan = att.Value; break;
                                                        case "colnum": colnum = int.Parse(att.Value); break;
                                                        case "align": if (att.Value != "char") alig = att.Value; break;
                                                        case "char":
                                                            //alig = att.Value;
                                                            if (bAddTableCharAlignInColSpec) alig = att.Value; // spirit 52595 bAddTableCharAlignInColSpec added
                                                            break;
                                                    }
                                                }
                                                if (colnum != 0)
                                                {
                                                    //if (alig != "left")
                                                    //{
                                                    //    if (align[colnum - 1] == "left") align[colnum - 1] = alig;
                                                    //}

                                                    if ((rowspan == "no") && (r != 0))
                                                    {
                                                        rowspans[r - 1, colnum - 1] += rowspans[r, colnum - 1] + 1;
                                                        if (this._client != "LWW_Books")
                                                        { entryNode.Remove(); }
                                                    }
                                                    else if (rowspan == "yes")
                                                    {
                                                        entryNode.Attribute("morerows").Value = Convert.ToString(rowspans[r, colnum - 1]);
                                                        entryNode.Attribute("rowspan").Value = Convert.ToString(rowspans[r, colnum - 1] + 1);
                                                    }

                                                    if (colAligns[colnum - 1].ContainsKey(alig))
                                                        colAligns[colnum - 1][alig]++;
                                                    else
                                                        colAligns[colnum - 1].Add(alig, 1);
                                                }
                                            }
                                        }
                                    }
                                }
                                else if (table.Name == "colspec")
                                {
                                    colspecs.Add(table);
                                }
                            }

                            string[] align = new string[col];

                            for (int i = 1; i <= col; ++i)
                            {
                                Dictionary<string, int> colAlign = colAligns[i - 1];
                                //string alig = colAlign.Count == 0 ? "left" : colAlign.Aggregate((c1, c2) => c1.Value > c2.Value ? c1 : c2).Key;
                                string alig = colAlign.Count == 0 ? "left" : bAddTableAlignIfEquals ? colAlign.Aggregate((c1, c2) => c1.Value >= c2.Value ? c1 : c2).Key : colAlign.Aggregate((c1, c2) => c1.Value > c2.Value ? c1 : c2).Key; //spirit 52595 bAddTableAlignIfEquals > to >= added
                                align[i - 1] = alig;

                                if (alignUsing == CellAlign.Column)
                                {
                                    foreach (XElement entry in element.Descendants("entry").Where(e => e.Attribute("colnum") != null && e.Attribute("colnum").Value == Convert.ToString(i)))
                                    {
                                        switch (alig)
                                        {
                                            case "left":
                                            case "center":
                                            case "right":
                                            case "justify":
                                                {
                                                    XAttribute att1 = entry.Attribute("align");
                                                    if (att1 != null)
                                                    {
                                                        if (att1.Value == alig)
                                                        {
                                                            att1.Remove();
                                                            XAttribute att2 = entry.Attribute("char");
                                                            if (att2 != null) att2.Remove();
                                                        }
                                                    }
                                                }
                                                break;

                                            default:
                                                {
                                                    XAttribute att1 = entry.Attribute("char");
                                                    if (att1 != null)
                                                    {
                                                        if (att1.Value == alig)
                                                        {
                                                            att1.Remove();
                                                            XAttribute att2 = entry.Attribute("align");
                                                            if (att2 != null) att2.Remove();
                                                        }
                                                    }
                                                }
                                                break;
                                        }
                                    }
                                }
                            }

                            if (colspecs.Count > 0)
                            {
                                foreach (XElement colspec in colspecs)
                                {
                                    XAttribute cnum = colspec.Attribute("colnum");
                                    if (cnum != null)
                                    {
                                        int i = 0;
                                        if (int.TryParse(cnum.Value, out i))
                                        {
                                            XAttribute att1 = colspec.Attribute("colsep");
                                            if (att1 == null) colspec.Add(new XAttribute("colsep", colsep));

                                            XAttribute att2 = colspec.Attribute("rowsep");
                                            if (att2 == null) colspec.Add(new XAttribute("rowsep", colsep));

                                            if (alignUsing != CellAlign.Cell)
                                            {
                                                if (1 <= i && i <= col)
                                                {
                                                    switch (align[i - 1])
                                                    {
                                                        case "left":
                                                        case "center":
                                                        case "right":
                                                        case "justify":
                                                            XAttribute att3 = colspec.Attribute("align");
                                                            if (att3 == null) colspec.Add(new XAttribute("align", align[i - 1]));
                                                            else att3.Value = align[i - 1];

                                                            XAttribute att4 = colspec.Attribute("char");
                                                            if (att4 != null) att4.Remove();
                                                            break;

                                                        default:
                                                            XAttribute att5 = colspec.Attribute("align");
                                                            if (att5 == null) colspec.Add(new XAttribute("align", "char"));
                                                            else att5.Value = "char";

                                                            XAttribute att6 = colspec.Attribute("char");
                                                            if (att6 == null) colspec.Add(new XAttribute("char", align[i - 1]));
                                                            else att6.Value = align[i - 1];
                                                            break;
                                                    }
                                                }
                                            }
                                        }
                                    }
                                }
                            }
                            else
                            {
                                for (int i = col; i >= 1; i--)
                                {
                                    XElement ele = new XElement("colspec");
                                    ele.Add(new XAttribute("colnum", i));
                                    ele.Add(new XAttribute("colname", "col" + i));
                                    ele.Add(new XAttribute("colwidth", "1*"));
                                    ele.Add(new XAttribute("colsep", colsep));
                                    ele.Add(new XAttribute("rowsep", rowsep));

                                    if (alignUsing != CellAlign.Cell)
                                    {
                                        switch (align[i - 1])
                                        {
                                            case "left":
                                            case "center":
                                            case "right":
                                            case "justify":
                                                ele.Add(new XAttribute("align", align[i - 1]));
                                                break;

                                            default:
                                                ele.Add(new XAttribute("align", "char"));
                                                ele.Add(new XAttribute("char", align[i - 1]));
                                                break;
                                        }
                                    }

                                    element.AddFirst(ele);
                                }
                            }
                        }
                    }

                    if (columnWidthTypeInColspec != ColumnWidthType.Points)
                    {
                        foreach (XElement element in doc.XPathSelectElements("//tgroup", nsm))
                        {
                            List<XElement> colspecs = element.Elements("colspec").ToList();

                            if (colspecs.Count > 0)
                            {
                                int total = 0, min = int.MaxValue;

                                foreach (XElement colspec in colspecs)
                                {
                                    int width = 100;
                                    XAttribute att = colspec.Attribute("width");
                                    if (att == null)
                                    {
                                        att = new XAttribute("width", width);
                                        colspec.Add(att);
                                    }
                                    else if (!int.TryParse(att.Value, out width))
                                    {
                                        total = 0;
                                        break;
                                    }
                                    total += width;
                                    min = Math.Min(min, width);
                                }

                                if (total > 0)
                                {
                                    if (columnWidthTypeInColspec == ColumnWidthType.Percentage)
                                    {
                                        int balance = 100;
                                        for (int i = colspecs.Count; i >= 1; i--)
                                        {
                                            XElement colspec = colspecs[i - 1];
                                            XAttribute att = colspec.Attribute("width");
                                            if (i == 1)
                                            {
                                                att.Value = string.Format("{0}%", balance);
                                            }
                                            else
                                            {
                                                int width = int.Parse(att.Value);
                                                int percent = (width * 100) / total;
                                                balance -= percent;
                                                att.Value = string.Format("{0}%", percent);
                                            }
                                        }
                                    }
                                    else
                                    {
                                        for (int i = colspecs.Count; i >= 1; i--)
                                        {
                                            XElement colspec = colspecs[i - 1];
                                            XAttribute att = colspec.Attribute("width");

                                            int width = int.Parse(att.Value);

                                            string counts = string.Empty;

                                            if (width != total)
                                            {
                                                //int percent = (width * 100) / total;

                                                //if (percent > 90) counts = "9";
                                                //else if (percent > 80) counts = "8";
                                                //else if (percent > 70) counts = "7";
                                                //else if (percent > 60) counts = "6";
                                                //else if (percent > 50) counts = "5";
                                                //else if (percent > 40) counts = "4";
                                                //else if (percent > 30) counts = "3";
                                                //else if (percent > 20) counts = "2";

                                                int q = width / min;
                                                if (q > 1) counts = Convert.ToString(q);
                                            }

                                            att.Value = string.Format("{0}*", counts);
                                        }
                                    }
                                }
                            }
                        }
                    }
                    else
                    {
                        foreach (XElement colspec in doc.XPathSelectElements("//tgroup/colspec", nsm))
                        {
                            XAttribute att = colspec.Attribute("width");
                            if (att != null)
                            {
                                if (Regex.IsMatch(att.Value, @"^(\d+)$")) att.Value += "pt";
                            }
                        }
                    }

                    if (this._client != "LWW_Books" && this._client != "Wiley_Journals")
                    {
                        foreach (XElement E0 in doc.XPathSelectElements("//tgroup[@cols='1']").Reverse())
                        {
                            List<XElement> E1 = E0.Descendants("row").ToList();
                            if (E1.Count == 1)
                            {
                                if (string.IsNullOrWhiteSpace(E1[0].Value))
                                {
                                    E0.ReplaceNodes(new XElement("inline-graphic"));
                                }
                            }
                        }
                    }

                    #region set align left if not content in entry
                    #region 62751 :: Lakshmi
                    bool bSkipLeftAlignForInlineGraphic = false;
                    //string sSkipLeftAlignForInlineGraphic = this._pathInfo.ClientPreferences.GetValue("SkipLeftAlignForInlineGraphic", bSkipLeftAlignForInlineGraphic.ToString());
                    //bool.TryParse(sSkipLeftAlignForInlineGraphic, out bSkipLeftAlignForInlineGraphic);

                    if (this._client == "Hindawi") { bSkipLeftAlignForInlineGraphic = true; }
                    #endregion

                    foreach (XElement E0 in doc.XPathSelectElements("//entry[@align]"))
                    {
                        if (E0.IsEmpty || string.IsNullOrWhiteSpace(E0.Value))
                        {
                            #region 62751 :: Lakshmi
                            bool can = true;
                            if (bSkipLeftAlignForInlineGraphic && E0.Descendants("inline-figure").FirstOrDefault() != null)
                            { can = false; }
                            #endregion

                            if (can)
                            {
                                E0.SetAttributeValue("align", "left");
                                if (E0.Attribute("char") != null)
                                {
                                    E0.Attribute("char").Remove();
                                }
                            }
                        }
                    }
                    #endregion

                    #region 42101
                    {
                        string sFirstColumnAlignment = "";// this._pathInfo.ClientPreferences.GetValue("FirstColumnAlignment");
                        string sFirstColumnAlignmentTHead = "";// this._pathInfo.ClientPreferences.GetValue("FirstColumnAlignmentTHead", sFirstColumnAlignment);
                        string sFirstColumnAlignmentTBody = "";// this._pathInfo.ClientPreferences.GetValue("FirstColumnAlignmentTBody", sFirstColumnAlignment);

                        if (!string.IsNullOrWhiteSpace(sFirstColumnAlignmentTHead))
                        {
                            if (Regex.IsMatch(sFirstColumnAlignmentTHead, "^(left|center|right|justify)$"))
                            {
                                this.AppendAttribute(ref doc, "//thead//entry[@colnum='1']", new XAttribute("align", sFirstColumnAlignmentTHead));
                            }
                            else
                            {
                                this.AppendAttribute(ref doc, "//thead//entry[@colnum='1']", new XAttribute("align", "char"));
                                this.AppendAttribute(ref doc, "//thead//entry[@colnum='1']", new XAttribute("char", sFirstColumnAlignmentTHead));
                            }
                        }

                        if (!string.IsNullOrWhiteSpace(sFirstColumnAlignmentTBody))
                        {
                            if (Regex.IsMatch(sFirstColumnAlignmentTBody, "^(left|center|right|justify)$"))
                            {
                                this.AppendAttribute(ref doc, "//tbody//entry[@colnum='1']", new XAttribute("align", sFirstColumnAlignmentTBody));
                            }
                            else
                            {
                                this.AppendAttribute(ref doc, "//tbody//entry[@colnum='1']", new XAttribute("align", "char"));
                                this.AppendAttribute(ref doc, "//tbody//entry[@colnum='1']", new XAttribute("char", sFirstColumnAlignmentTBody));
                            }
                        }
                    }
                    #endregion

                    #region spirit 30686 :: No centre alignment allowed in table body - change to left
                    {
                        string sTablePreferredAlign = "";// this._pathInfo.ClientPreferences.GetValue("TablePreferredAlign");

                        if (!string.IsNullOrEmpty(sTablePreferredAlign))
                        {
                            try
                            {
                                JArray ja1 = JArray.Parse(sTablePreferredAlign);
                                if (ja1 != null)
                                {
                                    foreach (JToken jt in ja1)
                                    {
                                        JArray ja2 = jt as JArray;
                                        if (ja2 != null)
                                        {
                                            if (ja2.Count == 3)
                                            {
                                                string tag = ja2[0].ToString();
                                                string findAlign = ja2[1].ToString();
                                                string replaceAlign = ja2[2].ToString();
                                                if (!string.IsNullOrEmpty(tag) && !string.IsNullOrEmpty(findAlign) && !string.IsNullOrEmpty(replaceAlign))
                                                {
                                                    foreach (XElement E0 in doc.XPathSelectElements(string.Format("//{0}", tag), nsm))
                                                    {
                                                        foreach (XElement E1 in E0.Descendants().Where(r => r.Attribute("align") != null))
                                                        {
                                                            if (Regex.IsMatch(E1.Attribute("align").Value, string.Format(@"^({0})$", findAlign), RegexOptions.IgnoreCase))
                                                            {
                                                                E1.SetAttributeValue("align", replaceAlign);
                                                            }
                                                        }
                                                    }
                                                }
                                            }
                                        }
                                    }
                                }
                            }
                            catch (Exception err)
                            {
                                Console.WriteLine(err.Message);
                            }
                        }
                    }
                    #endregion

                    #region spirit :: Remove table entry align
                    {
                        string sTableEntryAlignmentRequired = "";// this._pathInfo.ClientPreferences.GetValue("TableEntryAlignmentRequired", String.Empty);
                        string sxmlTableEntryAlignmentRequired = "";// this._pathInfo.ClientPreferences.GetValue("XML_TableEntryAlignmentRequired", sTableEntryAlignmentRequired);
                        if ((!string.IsNullOrEmpty(sxmlTableEntryAlignmentRequired)))
                        {
                            //bool bTableEntryAlignmentRequired = false;
                            //bool.TryParse(sTableEntryAlignmentRequired, out bTableEntryAlignmentRequired);
                            bool bxmlTableEntryAlignmentRequired = false;
                            bool.TryParse(sxmlTableEntryAlignmentRequired, out bxmlTableEntryAlignmentRequired);
                            if (!bxmlTableEntryAlignmentRequired)
                            {
                                this.RemoveAttribute(ref doc, "//entry[@char] | //colspec[@char]", "char");
                                this.RemoveAttribute(ref doc, "//entry[@align] | //colspec[@align] | //tgroup[@align]", "align");
                                this.RemoveAttribute(ref doc, "//entry[@valign] | //row[@valign] | //thead[@valign] | //tbody[@valign]", "valign"); //Based on mail commented
                            }
                        }
                    }
                    #endregion

                    this.RemoveAttribute(ref doc, "//entry[@colnum]", "colnum");
                    this.RemoveAttribute(ref doc, "//entry[@namest and not(@nameend)]", "namest");
                    this.RemoveAttribute(ref doc, "//entry[not(@namest) and @nameend]", "nameend");
                    this.RemoveAttribute(ref doc, "//entry[@namest and @colname]", "colname");

                    this.RemoveAttribute(ref doc, "//row[@rowsep='1']/entry[@rowsep='1']", "rowsep");
                    this.RemoveAttribute(ref doc, "//row[@rowsep='0']/entry[@rowsep='0']", "rowsep");

                    this.RemoveAttribute(ref doc, "//tgroup[@rowsep='1']//row[@rowsep='1']", "rowsep");
                    this.RemoveAttribute(ref doc, "//tgroup[@rowsep='0']//row[@rowsep='0']", "rowsep");

                    bool bAutoRowSepInTHead = true;
                    //string sAutoRowSepInTHead = this._pathInfo.ClientPreferences.GetValue("AutoRowSepInTHead", bAutoRowSepInTHead.ToString());
                    //bool.TryParse(sAutoRowSepInTHead, out bAutoRowSepInTHead);

                    if (bAutoRowSepInTHead)
                    {
                        this.AppendAttribute(ref doc, "//thead/row[last()]", new XAttribute("rowsep", "1"));
                        this.AppendAttribute(ref doc, "//thead/row[not(@rowsep='1')]/entry[@namest or @morerows]", new XAttribute("rowsep", "1"));
                        this.AppendAttribute(ref doc, "//thead/row[position() < last()]/entry[not(@rowsep='1')]", new XAttribute("rowsep", "1"));
                        // 40641
                        //this.AppendAttribute(ref doc, "//entry[(@rowsep='1') and not(descendant::text() or child::*)] | //entry[(@rowsep='1') and not(descendant::text()) and (count(descendant::*)=1)]", new XAttribute("rowsep", "0"));
                    }

                    //this.RemoveAttribute(ref doc, "//thead/row/entry[@rowsep='0']", "rowsep");

                    this.RemoveAttribute(ref doc, "//tgroup[@colsep='1']//row[not(@colsep)]/entry[@colsep='1']", "colsep");
                    this.RemoveAttribute(ref doc, "//tgroup[@colsep='0']//row[not(@colsep)]/entry[@colsep='0']", "colsep");



                    #region spirit 32616 To remove Valign attribute
                    {
                        string sRemoveAttributeValign = null;// this._pathInfo.ClientPreferences.GetValue("RemoveAttributeValign");

                        if (!string.IsNullOrWhiteSpace(sRemoveAttributeValign))
                        {
                            bool bRemoveAttributeValign = false;
                            bool.TryParse(sRemoveAttributeValign, out bRemoveAttributeValign);

                            if (bRemoveAttributeValign)
                            {
                                this.RemoveAttribute(ref doc, "//entry[@valign] | //row[@valign] | //thead[@valign] | //tbody[@valign]", "valign");
                            }
                        }
                    }
                    #endregion

                    // 43109
                    #region 60095::Lakshmi
                    bool bTableDisplayMath = true;
                    //string sTableDisplayMath = this._pathInfo.ClientPreferences.GetValue("TableDisplayMath", bTableDisplayMath.ToString());
                    //bool.TryParse(sTableDisplayMath, out bTableDisplayMath);

                    if (xmlType == XmlType.WileyML3G && bTableDisplayMath)
                    {
                        this.RemoveAttribute(ref doc, "//entry/p[@style='display-math' and not(child::equation-number)]", "style");
                        this.RemoveNode(ref doc, "//entry/p/display[@type='math' and not(child::equation-number)]");
                    }
                    #endregion
                    else if ((xmlType != XmlType.JATS_ACS || xmlType != XmlType.JATS_14) && xmlType != XmlType.WileyML3G) //Spirit #:53933 //Spirit ::55110                                
                    {
                        this.RemoveAttribute(ref doc, "//entry/p[@style='display-math']", "style");
                        this.RemoveNode(ref doc, "//entry/p/display[@type='math']");
                    }

                    switch (tblType)
                    {
                        case TableType.CALS:
                            this.RemoveAttribute(ref doc, "//entry[@colspan]", "colspan");
                            this.RemoveAttribute(ref doc, "//entry[@rowspan]", "rowspan");
                            break;

                        case TableType.XHTML:
                        case TableType.NISO:
                            if (this._client != "LWW_Books") //127788
                            {
                                this.RemoveAttribute(ref doc, "//entry[@namest]", "namest");
                                this.RemoveAttribute(ref doc, "//entry[@nameend]", "nameend");
                            }
                            this.RemoveAttribute(ref doc, "//entry[@morerows]", "morerows");

                            this.RenameElement(ref doc, "//entry", "td");
                            this.RenameElement(ref doc, "//row", "tr");

                            foreach (XElement element in doc.XPathSelectElements("//tgroup[@frame]", nsm))
                            {
                                XAttribute attribute = element.Attribute("frame");
                                if (attribute != null)
                                {
                                    switch (attribute.Value)
                                    {
                                        case "none": attribute.Value = "void"; break;
                                    }
                                }
                            }

                            switch (tblType)
                            {
                                case TableType.NISO:
                                    this.RenameElement(ref doc, "//colspec", "col");

                                    this.RenameAttribute(ref doc, "//col[@colwidth]", "colwidth", "width");
                                    this.RemoveAttribute(ref doc, "//col[@colnum]", "colnum");
                                    this.RemoveAttribute(ref doc, "//col[@colname]", "colname");
                                    this.RemoveAttribute(ref doc, "//col[@colsep]", "colsep");
                                    this.RemoveAttribute(ref doc, "//col[@rowsep]", "rowsep");

                                    this.AppendAttribute(ref doc, "//tr[@rowsep='1'] | //th[@rowsep='1'] | //td[@rowsep='1']", new XAttribute("style", "bottom"));
                                    this.RemoveAttribute(ref doc, "//tr[@rowsep] | //th[@rowsep] | //td[@rowsep]", "rowsep");
                                    this.RemoveAttribute(ref doc, "//tr[@colsep] | //th[@colsep] | //td[@colsep]", "colsep");

                                    this.RemoveAttribute(ref doc, "//td[@colname]", "colname");
                                    //this.RemoveAttribute(ref doc, "//td[@fill]", "fill");
                                    break;
                            }
                            break;
                    }
                }
                #endregion

                this.SwapIfOnlyChild(ref doc, "p", "attrib"); //57779
                this.RemoveNode(ref doc, "//attrib/p");
                this.FloatGroups(ref doc);

                this.SwapIfOnlyChild(ref doc, "label", "ssec2");
                this.SwapIfOnlyChild(ref doc, "label", "ssec1");
                this.SwapIfOnlyChild(ref doc, "label", "title");

                #region key-term
                ExportXml_Common.TakeDescendantAttribute(doc.XPathSelectElements("//key-term[count(child::*)=1 and child::sec1[@id]]", nsm), "sec1", new List<XName> { "id" });
                ExportXml_Common.TakeDescendantAttribute(doc.XPathSelectElements("//key-term[count(child::*)=1 and child::sec2[@id]]", nsm), "sec2", new List<XName> { "id" });
                ExportXml_Common.TakeDescendantAttribute(doc.XPathSelectElements("//key-term[count(child::*)=1 and child::sec3[@id]]", nsm), "sec3", new List<XName> { "id" });
                ExportXml_Common.TakeDescendantAttribute(doc.XPathSelectElements("//key-term[count(child::*)=1 and child::sec4[@id]]", nsm), "sec4", new List<XName> { "id" });
                ExportXml_Common.TakeDescendantAttribute(doc.XPathSelectElements("//key-term[count(child::*)=1 and child::sec5[@id]]", nsm), "sec5", new List<XName> { "id" });
                ExportXml_Common.TakeDescendantAttribute(doc.XPathSelectElements("//key-term[count(child::*)=1 and child::sec6[@id]]", nsm), "sec6", new List<XName> { "id" });
                ExportXml_Common.TakeDescendantAttribute(doc.XPathSelectElements("//key-term[count(child::*)=1 and child::sec7[@id]]", nsm), "sec7", new List<XName> { "id" });
                ExportXml_Common.TakeDescendantAttribute(doc.XPathSelectElements("//key-term[count(child::*)=1 and child::sec8[@id]]", nsm), "sec8", new List<XName> { "id" });
                ExportXml_Common.TakeDescendantAttribute(doc.XPathSelectElements("//key-term[count(child::*)=1 and child::sec9[@id]]", nsm), "sec9", new List<XName> { "id" });
                this.SwapIfOnlyChild(ref doc, "key-term", "sec1");
                this.SwapIfOnlyChild(ref doc, "key-term", "sec2");
                this.SwapIfOnlyChild(ref doc, "key-term", "sec3");
                this.SwapIfOnlyChild(ref doc, "key-term", "sec4");
                this.SwapIfOnlyChild(ref doc, "key-term", "sec5");
                this.SwapIfOnlyChild(ref doc, "key-term", "sec6");
                this.SwapIfOnlyChild(ref doc, "key-term", "sec7");
                this.SwapIfOnlyChild(ref doc, "key-term", "sec8");
                this.SwapIfOnlyChild(ref doc, "key-term", "sec9");
                this.SwapIfOnlyChild(ref doc, "key-term", "title");
                foreach (XElement keyTerm in doc.XPathSelectElements("//key-term[@id]", nsm))
                {
                    XAttribute idKeyTerm = keyTerm.Attribute("id");
                    foreach (XElement keyTermEntry in doc.XPathSelectElements(string.Format("//key-term-entry[@altId='{0}' and @id]", idKeyTerm.Value), nsm))
                    {
                        XAttribute idKeyTermEntry = keyTermEntry.Attribute("id");
                        if (!string.IsNullOrWhiteSpace(idKeyTermEntry.Value))
                        {
                            keyTerm.SetAttributeValue("altId", idKeyTermEntry.Value);
                            break;
                        }
                    }
                }
                #endregion

                foreach (string tag in new string[] { "statement", "feature", "featureFixed", "block", "blockFixed" })
                {
                    this.SwapIfOnlyChild(ref doc, "p", tag);
                    this.TakeUpIfFirstChild(ref doc, ref nsm, string.Format("//{0}[not(child::label)]/ssec1/title/label", tag));
                    this.TakeUpIfFirstChild(ref doc, ref nsm, string.Format("//{0}[not(child::label)]/ssec1/label", tag));
                    this.TakeUpIfFirstChild(ref doc, ref nsm, string.Format("//{0}[not(child::label)]/p/label", tag));
                    this.GetAttribute(ref doc, tag, "id", "label", true);
                }

                this.RenameElement(ref doc, "//box/p[child::label][1]", "para");

                foreach (XElement element in doc.XPathSelectElements("//sec1[@type='appendix'] | //sec2[@type='appendix'] | //sec3[@type='appendix'] | //sec4[@type='appendix'] | //sec5[@type='appendix'] | //sec5[@type='appendix'] | //sec7[@type='appendix'] | //sec8[@type='appendix'] | //sec9[@type='appendix']", nsm))
                {
                    element.AddBeforeSelf(new XElement("appendices"));
                    break;
                }

                foreach (XElement element in doc.XPathSelectElements("//sec1[@type='appendix']", nsm).Reverse())
                { element.AddBeforeSelf(new XElement("appendix")); }

                this.SwapIfOnlyChild(ref doc, "p", "title");
                this.SwapIfOnlyChild(ref doc, "p", "subtitle");
                this.SwapIfOnlyChild(ref doc, "p", "running-title");
                this.SwapIfOnlyChild(ref doc, "p", "running-author");
                this.SwapIfOnlyChild(ref doc, "p", "contrib-group");
                this.SwapIfOnlyChild(ref doc, "p", "affiliation");
                this.SwapIfOnlyChild(ref doc, "p", "document-id");
                this.SwapIfOnlyChild(ref doc, "p", "document-note"); //32283
                this.SwapIfOnlyChild(ref doc, "para", "document-note");
                this.SwapIfOnlyChild(ref doc, "p", "author-note");
                this.SwapIfOnlyChild(ref doc, "p", "note");
                this.SwapIfOnlyChild(ref doc, "p", "correspondence");
                this.SwapIfOnlyChild(ref doc, "p", "document-categories");
                this.SwapIfOnlyChild(ref doc, "p", "dedication");
                this.SwapIfOnlyChild(ref doc, "p", "doctopics");
                this.SwapIfOnlyChild(ref doc, "p", "doctopic");
                this.SwapIfOnlyChild(ref doc, "p", "program-code");
                this.SwapIfOnlyChild(ref doc, "p", "preformat"); //Redmine: 102466
                this.SwapIfOnlyChild(ref doc, "float", "document-note"); //32283
                this.SwapIfOnlyChild(ref doc, "p", "collaborator-group"); //34784
                this.SwapIfOnlyChild(ref doc, "p", "alt-title");
                this.SwapIfOnlyChild(ref doc, "p", "introduction"); //204947 [Spirit: 45690]  
                this.SwapIfOnlyChild(ref doc, "p", "short-title");



                foreach (string type in new string[] { "box", "quote", "program-code", "important", "questions", "answers", "correctanswer", "eyecatcher", "programcode", "geneticsequence", "example", "trailer", "literal", "overview", "tip", "warning", "recipe", "procedure", "definition", "learninggoals", "backgroundinformation", "source", "legaltext", "questionnaire", "question", "answer", "question-and-answer", "hint", "preamble", "sub-item" })
                {
                    this.SwapIfOnlyChild(ref doc, "p", type);
                    this.SwapIfOnlyChild(ref doc, "para", type);

                    foreach (XElement element in doc.XPathSelectElements(string.Format("//{0}[not(child::p) and not(child::para)]", type), nsm).Reverse())
                    {
                        XElement parent = element.Parent;
                        if (parent != null)
                        { if (Regex.IsMatch(parent.Name.LocalName, "(citation|bib)")) continue; }

                        ExportXml_Common.ElementCoverBelow(element, new XElement("p"));
                    }
                }
                //if (this._client != "CABI")
                bool bSkipDateAccess = false;


                if (this._client != "CABI" && this._client != "LWW" && this._client != "TaylorAndFrancis" && this._client != "Wiley_MRW" && this._client != "Wiley_Book_GR" && this._client != "LWW_Books" && !bSkipDateAccess)
                {
                    this.NestingGroups(ref doc, "//ssec9", new Regex(@"^(abstract|appendices|author-note|bibliography|further-reading|break|document-note|glossary|miscellaneous|nomenclature|salutation|Spice3G|appendix|note|date-received|date-accepted|date-revised|sec[0123456789]|ssec[0123456789]|Ethics|stereochem|FmBmContent|tocFront|tocPart|tocChapter|tocBack|outline|quote|source|document-id|objectives|toc|core_mini-summary|sec[123]a|closer|data-availability)$"));
                    this.NestingGroups(ref doc, "//ssec8", new Regex(@"^(abstract|appendices|author-note|bibliography|further-reading|break|document-note|glossary|miscellaneous|nomenclature|salutation|Spice3G|appendix|note|date-received|date-accepted|date-revised|sec[0123456789]|ssec[012345678]|Ethics|stereochem|FmBmContent|tocFront|tocPart|tocChapter|tocBack|outline|quote|source|document-id|objectives|toc|core_mini-summary|sec[123]a|closer|data-availability)$"));
                    this.NestingGroups(ref doc, "//ssec7", new Regex(@"^(abstract|appendices|author-note|bibliography|further-reading|break|document-note|glossary|miscellaneous|nomenclature|salutation|Spice3G|appendix|note|date-received|date-accepted|date-revised|sec[0123456789]|ssec[01234567]|Ethics|stereochem|FmBmContent|tocFront|tocPart|tocChapter|tocBack|outline|quote|source|document-id|objectives|toc|core_mini-summary|sec[123]a|closer|data-availability)$"));
                    this.NestingGroups(ref doc, "//ssec6", new Regex(@"^(abstract|appendices|author-note|bibliography|further-reading|break|document-note|glossary|miscellaneous|nomenclature|salutation|Spice3G|appendix|note|date-received|date-accepted|date-revised|sec[0123456789]|ssec[0123456]|Ethics|stereochem|FmBmContent|tocFront|tocPart|tocChapter|tocBack|outline|quote|source|document-id|objectives|toc|core_mini-summary|sec[123]a|closer|data-availability)$"));
                    this.NestingGroups(ref doc, "//ssec5", new Regex(@"^(abstract|appendices|author-note|bibliography|further-reading|break|document-note|glossary|miscellaneous|nomenclature|salutation|Spice3G|appendix|note|date-received|date-accepted|date-revised|sec[0123456789]|ssec[012345]|Ethics|stereochem|FmBmContent|tocFront|tocPart|tocChapter|tocBack|outline|quote|source|document-id|objectives|toc|core_mini-summary|sec[123]a|closer|data-availability)$"));
                    this.NestingGroups(ref doc, "//ssec4", new Regex(@"^(abstract|appendices|author-note|bibliography|further-reading|break|document-note|glossary|miscellaneous|nomenclature|salutation|Spice3G|appendix|note|date-received|date-accepted|date-revised|sec[0123456789]|ssec[01234]|Ethics|stereochem|FmBmContent|tocFront|tocPart|tocChapter|tocBack|outline|quote|source|document-id|objectives|toc|core_mini-summary|sec[123]a|closer|data-availability)$"));
                    this.NestingGroups(ref doc, "//ssec3", new Regex(@"^(abstract|appendices|author-note|bibliography|further-reading|break|document-note|glossary|miscellaneous|nomenclature|salutation|Spice3G|appendix|note|date-received|date-accepted|date-revised|sec[0123456789]|ssec[0123]|Ethics|stereochem|FmBmContent|tocFront|tocPart|tocChapter|tocBack|outline|quote|source|document-id|objectives|toc|core_mini-summary|sec[123]a|closer|data-availability)$"));
                    this.NestingGroups(ref doc, "//ssec2", new Regex(@"^(abstract|appendices|author-note|bibliography|further-reading|break|document-note|glossary|miscellaneous|nomenclature|salutation|Spice3G|appendix|note|date-received|date-accepted|date-revised|sec[0123456789]|ssec[012]|Ethics|stereochem|FmBmContent|tocFront|tocPart|tocChapter|tocBack|outline|quote|source|document-id|objectives|toc|core_mini-summary|sec[123]a|closer|data-availability)$"));
                    this.NestingGroups(ref doc, "//ssec1[parent::box]", new Regex(@"^(abstract|appendices|author-note|bibliography|further-reading|break|document-note|glossary|miscellaneous|nomenclature|salutation|Spice3G|appendix|note|date-received|date-accepted|date-revised|sec[0123456789]|ssec[01]|Ethics|stereochem|FmBmContent|tocFront|tocPart|tocChapter|tocBack|outline|source|document-id|objectives|toc|core_mini-summary|sec[123]a|closer|data-availability)$"));
                    this.NestingGroups(ref doc, "//ssec1[not(parent::box)]", new Regex(@"^(abstract|appendices|author-note|bibliography|further-reading|break|document-note|glossary|miscellaneous|nomenclature|salutation|Spice3G|appendix|note|date-received|date-accepted|date-revised|sec[0123456789]|ssec[01]|Ethics|stereochem|FmBmContent|tocFront|tocPart|tocChapter|tocBack|outline|quote|source|document-id|objectives|toc|core_mini-summary|sec[123]a|closer|data-availability)$"));

                    // Match match = null;
                    foreach (XElement element in doc.XPathSelectElements("//content/ssec1 | //box/ssec1 | //float/ssec1", nsm).Reverse())
                    {
                        if (element.Element("title") != null)
                        {
                            XElement temp = new XElement("tempval");
                            temp.Add(element.Element("title").Nodes());

                            if (temp.Descendants("label").Any())
                            {
                                temp.Descendants("label").FirstOrDefault().Remove();
                            }
                            if (!string.IsNullOrWhiteSpace(temp.Value))
                            {
                                string key = WordtoXmlconversion.Strings.MakeKey(temp.Value, 0);
                                XElement section = new XElement("sec0", element.Attributes(), element.Nodes());
                                element.ReplaceWith(section);
                            }
                        }
                    }
                    //foreach (XElement ack in doc.XPathSelectElements("//sec0/ack").ToList())//ack is present within notes fixed--- nivetha
                    //{
                    //    XElement par = ack.Parent;
                    //    if (par != null)
                    //    {
                    //        par.AddBeforeSelf(ack);
                    //        ack.Remove();
                    //    }
                    //}
                    this.RenameElement(ref doc, "//title[@altId='title']", "document-title");

                    if (xmlType == ExportXml.XmlType.NLM_LWW || xmlType == ExportXml.XmlType.JATS_LWW)//204285 :: spirit 36391
                    {
                        this.SwapIfOnlyChild(ref doc, "p", "acknowledgements");
                    }

                    this.NestingGroups(ref doc, "//sec9[not(@deletedText)]", new Regex(@"^(abstract|appendices|author-note|bibliography|further-reading|break|document-note|glossary|miscellaneous|nomenclature|salutation|Spice3G|appendix|note|date-received|date-accepted|date-revised|sec[0123456789]|Ethics|stereochem|FmBmContent|tocFront|tocPart|tocChapter|tocBack|document-id|toc|acknowledgements|core_mini-summary|document-title|sec[123]a|closer|introduction|data-availability)$"));        //|biography, deletedText attr check added 47971
                    this.NestingGroups(ref doc, "//sec8[not(@deletedText)]", new Regex(@"^(abstract|appendices|author-note|bibliography|further-reading|break|document-note|glossary|miscellaneous|nomenclature|salutation|Spice3G|appendix|note|date-received|date-accepted|date-revised|sec[012345678]|Ethics|stereochem|FmBmContent|tocFront|tocPart|tocChapter|tocBack|document-id|toc|acknowledgements|core_mini-summary|document-title|sec[123]a|closer|introduction|data-availability)$"));
                    this.NestingGroups(ref doc, "//sec7[not(@deletedText)]", new Regex(@"^(abstract|appendices|author-note|bibliography|further-reading|break|document-note|glossary|miscellaneous|nomenclature|salutation|Spice3G|appendix|note|date-received|date-accepted|date-revised|sec[01234567]|Ethics|stereochem|FmBmContent|tocFront|tocPart|tocChapter|tocBack|document-id|toc|acknowledgements|core_mini-summary|document-title|sec[123]a|closer|introduction|data-availability)$"));
                    this.NestingGroups(ref doc, "//sec6[not(@deletedText)]", new Regex(@"^(abstract|appendices|author-note|bibliography|further-reading|break|document-note|glossary|miscellaneous|nomenclature|salutation|Spice3G|appendix|note|date-received|date-accepted|date-revised|sec[0123456]|Ethics|stereochem|FmBmContent|tocFront|tocPart|tocChapter|tocBack|document-id|toc|acknowledgements|core_mini-summary|document-title|sec[123]a|closer|introduction|data-availability)$"));
                    this.NestingGroups(ref doc, "//sec5[not(@deletedText)]", new Regex(@"^(abstract|appendices|author-note|bibliography|further-reading|break|document-note|glossary|miscellaneous|nomenclature|salutation|Spice3G|appendix|note|date-received|date-accepted|date-revised|sec[012345]|Ethics|stereochem|FmBmContent|tocFront|tocPart|tocChapter|tocBack|document-id|toc|acknowledgements|core_mini-summary|document-title|sec[123]a|closer|introduction|data-availability)$"));
                    this.NestingGroups(ref doc, "//sec4[not(@deletedText)]", new Regex(@"^(abstract|appendices|author-note|bibliography|further-reading|break|document-note|glossary|miscellaneous|nomenclature|salutation|Spice3G|appendix|note|date-received|date-accepted|date-revised|sec[01234]|Ethics|stereochem|FmBmContent|tocFront|tocPart|tocChapter|tocBack|document-id|toc|acknowledgements|core_mini-summary|document-title|sec[123]a|closer|introduction|data-availability)$"));
                    this.NestingGroups(ref doc, "//sec3[not(@deletedText)]", new Regex(@"^(abstract|appendices|author-note|bibliography|further-reading|break|document-note|glossary|miscellaneous|nomenclature|salutation|Spice3G|appendix|note|date-received|date-accepted|date-revised|sec[0123]|Ethics|stereochem|FmBmContent|tocFront|tocPart|tocChapter|tocBack|document-id|toc|acknowledgements|core_mini-summary|document-title|sec[123]a|closer|introduction|data-availability)$"));
                    this.NestingGroups(ref doc, "//sec2[not(@deletedText)]", new Regex(@"^(abstract|appendices|author-note|bibliography|further-reading|break|document-note|glossary|miscellaneous|nomenclature|salutation|Spice3G|appendix|note|date-received|date-accepted|date-revised|sec[012]|Ethics|stereochem|FmBmContent|tocFront|tocPart|tocChapter|tocBack|document-id|toc|acknowledgements|core_mini-summary|document-title|sec[12]a|closer|introduction|data-availability)$"));
                    this.NestingGroups(ref doc, "//sec1[not(@deletedText)]", new Regex(@"^(abstract|appendices|author-note|bibliography|further-reading|break|document-note|glossary|miscellaneous|nomenclature|salutation|Spice3G|appendix|note|date-received|date-accepted|date-revised|sec[01]|Ethics|stereochem|FmBmContent|tocFront|tocPart|tocChapter|tocBack|document-id|toc|acknowledgements|core_mini-summary|document-title|sec[1]a|closer|introduction|data-availability)$")); //204273 :: spirit 35991 toc added //204947 [Spirit: 45690] - Added 'introduction' in all section levels // "box" added for Spirit - 46448

                    #region 39307
                    this.NestingGroups(ref doc, "//sec3a", new Regex(@"^(abstract|appendices|author-note|bibliography|further-reading|break|document-note|glossary|miscellaneous|nomenclature|salutation|Spice3G|appendix|note|date-received|date-accepted|date-revised|sec[12]|Ethics|stereochem|FmBmContent|tocFront|tocPart|tocChapter|tocBack|document-id|toc|acknowledgements|core_mini-summary|document-title|sec[123]a|closer|introduction|data-availability)$"));
                    this.NestingGroups(ref doc, "//sec2a", new Regex(@"^(abstract|appendices|author-note|bibliography|further-reading|break|document-note|glossary|miscellaneous|nomenclature|salutation|Spice3G|appendix|note|date-received|date-accepted|date-revised|sec[1]|Ethics|stereochem|FmBmContent|tocFront|tocPart|tocChapter|tocBack|document-id|toc|acknowledgements|core_mini-summary|document-title|sec[12]a|closer|introduction|data-availability)$"));
                    this.NestingGroups(ref doc, "//sec1a", new Regex(@"^(abstract|appendices|author-note|bibliography|further-reading|break|document-note|glossary|miscellaneous|nomenclature|salutation|Spice3G|appendix|note|date-received|date-accepted|date-revised|sec0|Ethics|stereochem|FmBmContent|tocFront|tocPart|tocChapter|tocBack|document-id|toc|acknowledgements|core_mini-summary|document-title|sec[1]a|closer|introduction|data-availability)$"));
                    #endregion
                    this.RenameElement(ref doc, "//document-title[@altId='title']", "title");

                    for (int i = 7; i >= 0; --i)
                    {
                        foreach (string pat in new string[] { "//sec{0}/sec{1}", "//content/sec{1}" })
                        {
                            do
                            {
                                XElement oldSec = doc.XPathSelectElement(string.Format(pat, i, i + 2));
                                if (oldSec == null) break;

                                string newName = string.Format("sec{0}", i + 1);
                                XElement newSec = new XElement(newName, oldSec);

                                do
                                {
                                    XNode nextNode = oldSec.NextNode;
                                    if (nextNode == null) break;

                                    if (nextNode.NodeType == XmlNodeType.Element)
                                    {
                                        XElement nextElement = nextNode as XElement;
                                        if (nextElement.Name.LocalName == newName || nextElement.Name.LocalName != "sec0" || nextElement.Name.LocalName != "bibliography") break;
                                    }

                                    newSec.Add(nextNode);
                                    nextNode.Remove();
                                    nextNode = oldSec.NextNode;
                                }
                                while (true);

                                oldSec.ReplaceWith(newSec);
                            }
                            while (true);
                        }
                    }

                    if (xmlType == XmlType.BITS_TaylorAndFrancis) { this.SwapIfOnlyChild(ref doc, "link-note-ref", "italic"); } //STAMS::517391

                    #region FmBmTitle Update                
                    this.RenameElement(ref doc, "//toc-title", "title");//48560
                    this.RenameElement(ref doc, "//toc-subtitle", "subtitle");//48560
                    this.SwapIfOnlyChild(ref doc, "title", "tocPart");//48560
                    this.SwapIfOnlyChild(ref doc, "title", "tocChapter");//48560                
                    this.NestingGroups(ref doc, "//FmBmContent", new Regex(@"^(abstract|appendices|author-note|bibliography|further-reading|break|document-note|dedication|glossary|miscellaneous|nomenclature|salutation|Spice3G|appendix|note|date-received|date-accepted|date-revised|Ethics|box|fixed-float|stereochem|FmBmContent|tocFront|tocPart|tocChapter|tocBack|toc)$"));
                    this.NestingGroups(ref doc, "//tocPart", new Regex(@"^(abstract|appendices|author-note|bibliography|further-reading|break|document-note|dedication|glossary|miscellaneous|nomenclature|salutation|Spice3G|appendix|note|date-received|date-accepted|date-revised|Ethics|box|float|fixed-float|stereochem|FmBmContent|tocFront|tocPart|tocBack|toc)$"));
                    this.NestingGroups(ref doc, "//tocChapter", new Regex(@"^(abstract|appendices|author-note|bibliography|further-reading|break|document-note|dedication|glossary|miscellaneous|nomenclature|salutation|Spice3G|appendix|note|date-received|date-accepted|date-revised|Ethics|box|float|fixed-float|stereochem|FmBmContent|tocFront|tocPart|tocChapter|tocBack|toc)$"));
                    #endregion

                    this.NestingGroups(ref doc, "//appendix", new Regex(@"^(abstract|appendices|author-note|bibliography|further-reading|break|document-note|glossary|miscellaneous|nomenclature|salutation|Spice3G|appendix|note|date-received|date-accepted|date-revised|sec[0]|sect[123]|stereochem|FmBmContent|tocFront|tocPart|tocChapter|tocBack|toc)$"));
                    this.NestingGroups(ref doc, "//appendices", new Regex(@"^(abstract|appendices|author-note|bibliography|further-reading|break|document-note|glossary|miscellaneous|nomenclature|salutation|Spice3G|note|sec[0]|sect[123]|stereochem|FmBmContent|tocFront|tocPart|tocChapter|tocBack|toc)$"));


                    this.GetAttribute(ref doc, "title", "id", "label");
                    this.GetAttribute(ref doc, "sec0", "id", "title");
                    this.GetAttribute(ref doc, "sec1a", "id", "title");
                    this.GetAttribute(ref doc, "sec1", "id", "title");
                    this.GetAttribute(ref doc, "sec2a", "id", "title");
                    this.GetAttribute(ref doc, "sec2", "id", "title");
                    this.GetAttribute(ref doc, "sec3a", "id", "title");
                    this.GetAttribute(ref doc, "sec3", "id", "title");
                    this.GetAttribute(ref doc, "sec4", "id", "title");
                    this.GetAttribute(ref doc, "sec5", "id", "title");
                    this.GetAttribute(ref doc, "sec6", "id", "title");
                    this.GetAttribute(ref doc, "sec7", "id", "title");
                    this.GetAttribute(ref doc, "sec8", "id", "title");
                    this.GetAttribute(ref doc, "sec9", "id", "title");
                    this.GetAttribute(ref doc, "ssec1", "id", "title");
                    this.GetAttribute(ref doc, "ssec2", "id", "title");
                    this.GetAttribute(ref doc, "ssec3", "id", "title");
                    this.GetAttribute(ref doc, "ssec4", "id", "title");
                    this.GetAttribute(ref doc, "ssec5", "id", "title");
                    this.GetAttribute(ref doc, "ssec6", "id", "title");
                    this.GetAttribute(ref doc, "ssec7", "id", "title");
                    this.GetAttribute(ref doc, "ssec8", "id", "title");
                    this.GetAttribute(ref doc, "ssec9", "id", "title");


                    foreach (XElement element in doc.XPathSelectElements("//p/display[@type='math']", nsm).Reverse())
                    {
                        XElement parent = element.Parent;
                        XAttribute style = parent.Attribute("style");

                        if (style == null) parent.Add(new XAttribute("style", "display-math"));
                        else if (style.Value != "display-chem") style.Value = "display-math";

                        element.ReplaceWith(element.Nodes());
                    }

                    foreach (XElement Bpara in doc.XPathSelectElements("//p[@class='myBPara']", nsm).ToList())
                    {
                        XElement LastSec = doc.XPathSelectElements("//sec1", nsm).LastOrDefault();
                        if(LastSec!=null)
                        {
                            Bpara.SetAttributeValue("class", "myPara");
                            Bpara.SetAttributeValue("style", "myPara");
                            LastSec.Add(Bpara);
                            Bpara.Remove();
                        }
                    }

                    this.WordStylesToXml(ref doc, "p[not(parent::entry or parent::td)]", "display-math", new XElement("formula", new XAttribute("type", "math")));
                    this.WordStylesToXml(ref doc, "p[(parent::entry or parent::td) and child::equation-number]", "display-math", new XElement("formula", new XAttribute("type", "math"))); //spirit 14915
                    this.WordStylesToXml(ref doc, "p", "display-chem", new XElement("formula", new XAttribute("type", "chem")));
                    if (this._client == "Wiley_Book_GE")
                    { this.WordStylesToXml(ref doc, "p", "chem-structure", new XElement("chemicalStructure")); }
                    else
                    { this.WordStylesToXml(ref doc, "p", "chem-structure", new XElement("formula", new XAttribute("type", "chemicalstructure"))); } // Spirit 16543 :: updated for style chemical structure

                    foreach (XElement element in doc.XPathSelectElements("//list-item/p[1]/label | //note/p[1]/label | //table-note/p[1]/label | //list-item/caption[1]/label", nsm).ToList())
                    {
                        element.Parent.AddBeforeSelf(element);
                        element.Remove();
                    }

                    {
                        int count = 0;
                        do
                        {
                            count = 0;

                            foreach (XElement element in doc.XPathSelectElements("//contrib-group//contrib-group", nsm).ToList())
                            {
                                element.ReplaceWith(element.Nodes());
                                ++count;
                            }
                            foreach (XElement element in doc.XPathSelectElements("//collab//span[@style='given-names' or @style='surname']", nsm).ToList())
                            {
                                //foreach (XElement element in doc.XPathSelectElements("//collab//span[not(ancestor::name) and (@style='given-names' or @style='surname')]", nsm).ToList()) 
                                element.ReplaceWith(element.Nodes());
                                ++count;
                            }
                        }
                        while (count != 0);
                    }
                    #region MathML

                    {

                        foreach (XElement element in doc.XPathSelectElements("//span[@style='MTConvertedEquation']").Reverse())
                        {
                            element.ReplaceWith(element.Nodes());
                        }

                        do
                        {
                            IEnumerable<XElement> elements = doc.XPathSelectElements("//bold/Text2MathML | //color/Text2MathML | //font/Text2MathML | //italic/Text2MathML | //monospace/Text2MathML | //overline/Text2MathML | //outline/Text2MathML | //roman/Text2MathML | //sans-serif/Text2MathML | //shading/Text2MathML | //strike/Text2MathML | //sub/Text2MathML | //sup/Text2MathML | //underline/Text2MathML");
                            if (elements?.Count() == 0) break;

                            foreach (XElement element in elements.Reverse())
                            {
                                XElement parent = element.Parent;
                                element.ReplaceWith(element.Nodes());
                                if (parent.Parent != null) { parent.ReplaceWith(new XElement("Text2MathML", new XElement(parent))); }
                            }
                        }
                        while (true);

                        foreach (XElement element in doc.XPathSelectElements("//ACPMML", nsm).Reverse())
                        {
                            if (WordtoXmlconversion.ExportXml_Common.IsEmptyElement(element))
                            {
                                element.Remove();
                            }
                            else
                            {
                                //Math validation verification
                                //XDocument xDoc = XDocument.Parse(element.Value, LoadOptions.PreserveWhitespace);
                                //element.ReplaceWith(xDoc.Root);
                            }
                        }
                        #region TDL Conversion Maximam Lenth issue updates
                        ///Element conversion
                        ///List<string> listupdatedTDLTag = new List<string>() { "o", "r", "t", "s", "i", "e", "ta", "tr", "td", "rl", "cl", "mg", "f", "ur", "or", "uo", "fr", "sq", "rt", "en", "sp", "sbp", "sb", "ms", "n", "ps" };
                        List<string> listupdatedTDLTag = new List<string>() { "b", "o", "r", "t", "s", "i", "e", "a", "c", "d", "l", "h", "g", "f", "j", "k", "p", "q", "u", "v", "en", "x", "si", "y", "z", "n", "ps" };
                        List<string> listCoreTDLTag = new List<string>() { "mn", "mo", "mrow", "mtext", "mstyle", "mti", "merror", "mtable", "mtr", "mtd", "rowlines", "columnlines", "maligngroup", "mfenced", "munder", "mover", "munderover", "mfrac", "msqrt", "mroot", "menclose", "msup", "msubsup", "msub", "mmultiscripts", "none", "mprescripts" };
                        foreach (string sUpTdl in listupdatedTDLTag)
                        {
                            this.RenameElement(ref doc, "//math//" + sUpTdl, listCoreTDLTag[listupdatedTDLTag.IndexOf(sUpTdl)]);
                        }
                        ///Attribute conversion
                        List<string> listCoreTDLAttribute = new List<string>() { "mathvariant", "fontfamily", "displaystyle", "accentunder", "columnalign", "type", "open", "close", "accent", "stretchy", "scriptlevel", "bevelled", "notation" };
                        List<string> listupdTDLAttribute = new List<string>() { "v", "f", "d", "au", "ca", "t", "o", "c", "a", "s", "sc", "b", "n" };
                        foreach (string sUpTdl in listupdTDLAttribute)
                        {
                            this.RenameAttribute(ref doc, "//math//node()[@" + sUpTdl + @"]", sUpTdl, listCoreTDLAttribute[listupdTDLAttribute.IndexOf(sUpTdl)]);
                        }
                        ///Attribute Value conversion
                        List<string> listCoreTDLAttriValue = new List<string>() { "updiagonalstrike downdiagonalstrike", "downdiagonalstrike", "updiagonalstrike", "horizontalstrike", "longdiv", "box", "top left", "actuarial", "bottom left", "bottom right", "fraktur", "script", "double-struck", "normal", "extra_math", "function", "text", "greek", "lc_greek", "uc_greek", "user2", "user1", "variable", "vector", "bold", "italic", "solid", "dashed", "doted", "true", "center", "right", "left", "none" };
                        List<string> listupdTDLAttriValue = new List<string>() { "uds", "dgs", "us", "hs", "ld", "x", "tl", "al", "bl", "br", "fr", "s", "ds", "n", "em", "f", "t", "g", "lg", "ug", "u2", "u1", "v", "vt", "b", "i", "so", "da", "do", "1", "c", "r", "l", "ne" };
                        foreach (string sUpTdl in listupdTDLAttriValue)
                        {
                            foreach (XElement xEle in doc.XPathSelectElements(@"//math//node()[@*='" + sUpTdl + @"']").ToList())
                            {
                                foreach (XAttribute xAtt in xEle.Attributes().Where(x => x.Value == sUpTdl).Select(x => x).ToList())
                                {
                                    xAtt.Value = listCoreTDLAttriValue[listupdTDLAttriValue.IndexOf(sUpTdl)];
                                }
                            }
                        }

                        #endregion

                        foreach (XElement mtext in doc.XPathSelectElements("//mti", this._nsm).ToList())
                        {
                            if (mtext.Value.Length > 0)
                            {
                                if(!mtext.Attributes("mathvariant").Any())
                                {
                                    mtext.Add(new XAttribute("mathvariant", "italic"));
                                }
                                mtext.Name = "mi";
                            }
                            else if (string.IsNullOrEmpty(mtext.Value))
                            {
                                mtext.Remove();
                            }
                        }

                        #region //STAMS::500376
                        bool bMergeMathOperatorsWithMathML = false;
                        //string sMergeMathOperatorsWithMathML = this._pathInfo.ClientPreferences.GetValue("MergeMathOperatorsWithMathML", bMergeMathOperatorsWithMathML.ToString());
                        //bool.TryParse(sMergeMathOperatorsWithMathML, out bMergeMathOperatorsWithMathML);
                        if (bMergeMathOperatorsWithMathML) this.MergeMathTextNode(ref doc, "//mml:math", nsm);
                        #endregion

                        foreach (XElement texunk in doc.XPathSelectElements("//Text2MathML//unknownchar", nsm).ToList())
                        {
                            texunk.AddBeforeSelf(texunk.Nodes());
                            texunk.Remove();
                        }

                        foreach (XElement element in doc.XPathSelectElements("//Text2MathML", nsm).Reverse())
                        {
                            bool retainDoubleStruck = false, checkTextElement = false; //Spirit #:61345 //Redmine #: 241902
                            if (xmlType == XmlType.JATS_ACS || xmlType == XmlType.JATS_14) { retainDoubleStruck = true; checkTextElement = true; }
                            XElement math = WordtoXmlconversion.UMathUtilites.Text2MathML.TryMakeMathML(element, mml, retainDoubleStruck, checkTextElement);
                            if (math != null) element.ReplaceWith(math);
                        }

                        foreach (XElement Mergele in doc.XPathSelectElements("//ACPMML", nsm).ToList())
                        {
                            if (Mergele.Parent.Name.LocalName == "formula")
                            {

                                XNode preval = null;
                                XNode nexval = null;

                                if (Mergele.NextNode != null)
                                {
                                    nexval = Mergele.NextNode;
                                    if (nexval.NodeType == XmlNodeType.Element)
                                    {
                                        XElement nexmath = nexval as XElement;
                                        if (nexmath.Name.LocalName == "math")
                                        {
                                            Mergele.Descendants("math").FirstOrDefault().Add(nexmath.Nodes());
                                            nexmath.Remove();
                                        }
                                    }
                                }
                                if (Mergele.PreviousNode != null)
                                {
                                    preval = Mergele.PreviousNode;
                                    if (preval.NodeType == XmlNodeType.Element)
                                    {
                                        XElement premath = preval as XElement;
                                        if (premath.Name.LocalName == "math")
                                        {
                                            Mergele.Descendants("math").FirstOrDefault().AddFirst(premath.Nodes());
                                            premath.Remove();
                                        }
                                    }
                                }
                            }
                        }

                        XNamespace xMMLNS = "http://www.w3.org/1998/Math/MathML"; ////This is for S5GMML update
                        foreach (XElement xMath in doc.XPathSelectElements("//math[not (@xmlns:mml)]", nsm).ToList())
                        {
                            xMath.Add(new XAttribute(XNamespace.Xmlns + "mml", "http://www.w3.org/1998/Math/MathML"));
                            xMath.Name = xMMLNS + xMath.Name.LocalName;
                            AddPrefixElement(xMath.Nodes(), xMMLNS);
                        }


                        this.RemoveNode(ref doc, "//Lucida-Calligraphy"); //STAMPS #: 506218

                        foreach (XElement math in doc.XPathSelectElements("//mml:math", nsm).Reverse())
                        {
                            XNode NN = math.NextNode;
                            if (NN != null && NN.NodeType == XmlNodeType.Element)
                            {
                                XElement NE = NN as XElement;
                                if (XName.Equals(math.Name, NE.Name)) // this.IdenticalNode(math, NE)
                                {
                                    math.Add(NE.Nodes());
                                    NE.Remove();
                                }
                            }
                        }

                        foreach (XElement math in doc.XPathSelectElements("//formula//mml:math | //p[@style='display-math']//mml:math", nsm))
                        {
                            math.SetAttributeValue("display", "block");
                        }

                        foreach (XElement math in doc.XPathSelectElements("//mml:math[not(@display)]", nsm))
                        {
                            math.SetAttributeValue("display", "inline");
                        }
                        #region Clean-MathML
                        {
                            //[FONTS_TO_RETAIN] Arial Unicode MS = true Times = true Times = true Curtz MT = true Old English Text = true Colonna MT = true
                            List<string> fontsToRetain = new List<string>(); // ssspringer
                            Dictionary<string, string> commonFontFamilyToMathVariant = new Dictionary<string, string>();//spr-bk,cep-bits,intex,AAAs //special fonts
                                                                                                                        // WordtoXmlconversion.MathUtilities.MathML math = new WordtoXmlconversion.MathUtilities.MathML(this_pathInfo.dbSpice3G, nsm, commonFontFamilyToMathVariant, fontsToRetain);
                            WordtoXmlconversion.MathUtilities.MathML math = new WordtoXmlconversion.MathUtilities.MathML(_pathinfo.FontFamilyToMathVariantDBPath, nsm, commonFontFamilyToMathVariant, fontsToRetain);
                            //math.Argument = Spice3G.Miscellaneous.Authentication._SPICE_STRING;

                            math.CommonText = null;
                            //this._pathInfo.ClientPreferences.ReadValue("COMMON", "MathMLWordsInMText", math.CommonText);

                            bool bMStyleDisplayStyle = math.MStyleDisplayStyle;
                            string sMStyleDisplayStyle = null;
                            //this._pathInfo.ClientPreferences.ReadValue("COMMON", "MStyleDisplayStyle", bMStyleDisplayStyle.ToString());
                            if (!string.IsNullOrEmpty(sMStyleDisplayStyle))
                            {
                                bool.TryParse(sMStyleDisplayStyle, out bMStyleDisplayStyle);
                                math.MStyleDisplayStyle = bMStyleDisplayStyle;
                            }

                            bool bMStyleMathSize = math.MStyleMathSize;
                            string sMStyleMathSize = null;
                            // this._pathInfo.ClientPreferences.ReadValue("COMMON", "MStyleMathSize", bMStyleMathSize.ToString());
                            if (!string.IsNullOrEmpty(sMStyleMathSize))
                            {
                                bool.TryParse(sMStyleMathSize, out bMStyleMathSize);
                                math.MStyleMathSize = bMStyleMathSize;
                            }

                            bool bMStyleScriptLevel = math.MStyleScriptLevel;
                            string sMStyleScriptLevel = null;
                            // this._pathInfo.ClientPreferences.ReadValue("COMMON", "MStyleScriptLevel", bMStyleScriptLevel.ToString());
                            if (!string.IsNullOrEmpty(sMStyleScriptLevel))
                            {
                                bool.TryParse(sMStyleScriptLevel, out bMStyleScriptLevel);
                                math.MStyleScriptLevel = bMStyleScriptLevel;
                            }

                            bool bSimplifyMathML = math.SimplifyMathML;
                            string sSimplifyMathML = null;//(Hindawi)
                                                          //this._pathInfo.ClientPreferences.ReadValue("COMMON", "SimplifyMathML", bSimplifyMathML.ToString());
                            if (!string.IsNullOrEmpty(sSimplifyMathML))
                            {
                                bool.TryParse(sSimplifyMathML, out bSimplifyMathML);
                                math.SimplifyMathML = bSimplifyMathML;
                            }

                            bool bRetainColorInMath = math.RetainColor;
                            //string sRetainColorInMath = this._pathInfo.ClientPreferences.ReadValue("COMMON", "RetainColorInMath", bRetainColorInMath.ToString()); //Spirirt #: 66144 - comment the line
                            string sRetainColorInMath = null; //[WileyBook and TandF]
                                                              //this._pathInfo.ClientPreferences.GetValue("RetainColorInMath", bRetainColorInMath.ToString());
                            if (!string.IsNullOrEmpty(sRetainColorInMath))
                            {
                                bool.TryParse(sRetainColorInMath, out bRetainColorInMath);
                                math.RetainColor = bRetainColorInMath;
                            }

                            bool bAvoidMovablelimits = math.AvoidMovablelimits;
                            string sAvoidMovablelimits = null; //[AAAS]
                                                               //this._pathInfo.ClientPreferences.ReadValue("COMMON", "AvoidMovablelimits", bAvoidMovablelimits.ToString());
                            if (!string.IsNullOrEmpty(sAvoidMovablelimits))
                            {
                                bool.TryParse(sAvoidMovablelimits, out bAvoidMovablelimits);
                                math.AvoidMovablelimits = bAvoidMovablelimits;
                            }

                            bool bMultiscripts = math.MultiScripts; //Spirit #:48727
                            string sMultiscripts = null;//[Not in Use]
                                                        //this._pathInfo.ClientPreferences.ReadValue("COMMON", "Multiscripts", bMultiscripts.ToString());
                            if (!string.IsNullOrEmpty(sMultiscripts))
                            {
                                bool.TryParse(sMultiscripts, out bMultiscripts);
                                math.MultiScripts = bMultiscripts;
                            }

                            if (!string.IsNullOrEmpty(this._MtExtraMath)) math.ExtraMath = this._MtExtraMath;
                            if (!string.IsNullOrEmpty(this._MtFunction)) math.Function = this._MtFunction;
                            if (!string.IsNullOrEmpty(this._MtGreekLowerCase)) math.LcGreek = this._MtGreekLowerCase;
                            if (!string.IsNullOrEmpty(this._MtGreekUppercaseCase)) math.UcGreek = this._MtGreekUppercaseCase;
                            if (!string.IsNullOrEmpty(this._MtVariable)) math.Variable = this._MtVariable;
                            if (!string.IsNullOrEmpty(this._MtVector)) math.Vector = this._MtVector;
                            if (!string.IsNullOrEmpty(this._MtUserOne)) math.UserOne = this._MtUserOne;
                            if (!string.IsNullOrEmpty(this._MtUserTwo)) math.UserTwo = this._MtUserTwo;
                            if (!string.IsNullOrEmpty(this._MtText)) math.Text = this._MtText;

                            #region MAT015::eMFC 3.1::Lakshmi
                            bool bUseMFenced = false;
                            //string sUseMFenced = this._pathInfo.ClientPreferences.GetValue("UseStretchyForMFenced", bUseMFenced.ToString());
                            //bool.TryParse(sUseMFenced, out bUseMFenced);
                            if (bUseMFenced)
                            {
                                math.UseMFenced = false;
                            }

                            bool bNoSeparatorsForMFenced = false;
                            //string sNoSeparatorsForMFenced = this._pathInfo.ClientPreferences.GetValue("NoSeparatorsForMFenced", bNoSeparatorsForMFenced.ToString());
                            //bool.TryParse(sNoSeparatorsForMFenced, out bNoSeparatorsForMFenced);
                            if (bNoSeparatorsForMFenced)
                            {
                                math.NoSeparatorsForMFenced = true;
                            }
                            #endregion

                            switch (xmlType)
                            {
                                case XmlType.JATS_Hindawi:
                                    math.CombineMText = false;
                                    math.CombineMI = false;
                                    math.MandatoryMRow = true;
                                    math.NoSeparatorsForMFenced = true;
                                    math.TrigonometricFunctionsInMI = true;
                                    math.UseMSpace = false;
                                    math.AsteriskToSuperscript = false; // 48352
                                    math.PreferredAccent = new Dictionary<string, string>
                {
                    { "\u0302", "\u005E" },  // 	29766
                    { "\u02D9", "\u0307" },
                    { "-", "\u00AF" },
                    { "\u2212", "\u00AF" }
                };
                                    math.PreferredSymbols = new Dictionary<string, string>
                {
                    { "\u007C", "\u2223" },
                    { "\u02DC", "\u007E" }      // 29766
                };
                                    math.NoEmphasisForOperators = true;
                                    math.RetainSingleFenced = true; //55786

                                    // 25921
                                    foreach (XElement m in doc.XPathSelectElements("//tr//p[count(*)=1 and not(text())]/mml:math | //tr//p[count(*)=1 and not(text())]/span[count(*)=1 and not(text())]/mml:math", nsm))
                                    {
                                        m.SetAttributeValue("display", "block");
                                    }

                                    bool bChangeSlashToFraction = true; //spirit 46536
                                                                        //string sChangeSlashToFraction = this._pathInfo.ClientPreferences.GetValue("ChangeSlashToFraction", bChangeSlashToFraction.ToString());
                                                                        //bool.TryParse(sChangeSlashToFraction, out bChangeSlashToFraction);
                                    if (!bChangeSlashToFraction)
                                    {
                                        math.ChangeSlashToFraction = bChangeSlashToFraction;
                                    }

                                    #region Spirit #: 64726
                                    {
                                        bool bMacronAccentUnder = true;
                                        //string sMacronAccentUnder = this._pathInfo.ClientPreferences.GetValue("MacronAccentUnder", bMacronAccentUnder.ToString());
                                        //bool.TryParse(sMacronAccentUnder, out bMacronAccentUnder);
                                        { math.MacronAccentUnder = bMacronAccentUnder; }
                                    }
                                    math.FractionWithinMFence = false; //Spirit #: 75620 - updated by Vinothini
                                    #endregion

                                    break;

                                case XmlType.WileyML3G:
                                    // 27136
                                    switch (this._client)
                                    {
                                        case "Wiley_AGU_Journals":
                                            break;

                                        case "Wiley_Journals_IN"://Spirit #: 62088
                                        case "Wiley_Journals_Conversion":
                                            math.CleanAccent = false; //Redmine #:96118
                                            math.RetainDotAfterSpaces = true; //STAMPS #: 509885
                                            math.RetainDotAfterSpacesWiley = true; //STAMPS #: 509885
                                            math.TrigonometricFunctionsInMI = true;
                                            math.AvoidSubSupSymbolInMrow = true; //Spirit #: 60701
                                            math.MultiScripts = true;
                                            bool bMnFencedSeparators = true; //spirit 62843
                                                                             //string ssMnFencedSeparators = this._pathInfo.ClientPreferences.GetValue("MnFencedSeparators", bMnFencedSeparators.ToString());
                                                                             //bool.TryParse(ssMnFencedSeparators, out bMnFencedSeparators);
                                            { math.MnFencedSeparators = bMnFencedSeparators; }
                                            break;

                                        case "Wiley_Journals": //Spirit #:54601
                                            string sChangeUnderToSub = "";// this._pathInfo.ClientPreferences.GetValue("ChangeUnderToSub");
                                            if (!string.IsNullOrEmpty(sChangeUnderToSub))
                                            {
                                                math.ChangeUnderToSub = sChangeUnderToSub; //Spirit #:50614
                                            }
                                            bMnFencedSeparators = true; //spirit 54601
                                                                        //string sMnFencedSeparators = this._pathInfo.ClientPreferences.GetValue("MnFencedSeparators", bMnFencedSeparators.ToString());
                                                                        //bool.TryParse(sMnFencedSeparators, out bMnFencedSeparators);
                                            { math.MnFencedSeparators = bMnFencedSeparators; }
                                            bool bMacronAccentUnder = true; //spirit 51742
                                                                            //string sMacronAccentUnder = this._pathInfo.ClientPreferences.GetValue("MacronAccentUnder", bMacronAccentUnder.ToString());
                                                                            //bool.TryParse(sMacronAccentUnder, out bMacronAccentUnder);
                                            { math.MacronAccentUnder = bMacronAccentUnder; }
                                            bool bTrigonometricFunctionsInMI = true; //spirit 66948
                                                                                     //string sTrigonometricFunctionsInMI = this._pathInfo.ClientPreferences.GetValue("TrigonometricFunctionsInMI", bTrigonometricFunctionsInMI.ToString());
                                                                                     //bool.TryParse(sTrigonometricFunctionsInMI, out bTrigonometricFunctionsInMI);
                                            { math.TrigonometricFunctionsInMI = bTrigonometricFunctionsInMI; }
                                            math.CleanAccent = false;//Redmine #:96118
                                            break;

                                        default:
                                            math.UsePrefixPostfixInfixForOperators = true;
                                            break;
                                    }
                                    break;

                                case XmlType.Cengage:
                                    math.TrigonometricFunctionsInMI = true;
                                    math.StretchyMo = false; //204947 [Spirit: 66025]     
                                    math.MultiScripts = true; //204947 [Spirit: 65483]
                                    break;

                                case XmlType.Elsevier:
                                    math.CleanAccent = false;
                                    math.MoverMacronAccent = true;
                                    math.DefaultFencedSeparators = true;
                                    //STAMPS #: 502333
                                    {
                                        bool bLCalligraphyAsBold = false;
                                        //string sLCalligraphyAsBold = this._pathInfo.ClientPreferences.GetValue("LucidaCalligraphyAsBoldScript", bLCalligraphyAsBold.ToString());
                                        //bool.TryParse(sLCalligraphyAsBold, out bLCalligraphyAsBold);
                                        if (bLCalligraphyAsBold)
                                        { math.LucidaCalligraphyAsBold = true; }
                                    }
                                    //math.PrimeAsSuperScript = false;
                                    break;

                                case XmlType.JATS_ACS:
                                    math.UseMFenced = false;
                                    math.MoverMacronAccent = true;
                                    math.ChangeMiAsMtext = false;
                                    math.AllowAsterisk = true;
                                    math.AllowFraktur = _pathinfo.IsFrontEnd;
                                    math.MultiScripts = true; //56080
                                                              //math.MandatoryMRow = docInfo.IsFrontEnd; //Spirit #: 59563
                                    bool bHandlMrow = _pathinfo.IsFrontEnd; //Spirit #: 60813
                                                                            //string sHandlMrow = this._pathInfo.ClientPreferences.GetValue("HandlMrow", bHandlMrow.ToString());
                                                                            //bool.TryParse(sHandlMrow, out bHandlMrow);
                                    if (bHandlMrow)
                                    { math.HandlMrow = bHandlMrow; }
                                    math.ChangeDoubleStruck = new Dictionary<string, string>
            {
                { "\u2102", "C" },
                { "\u210D", "H"},
                { "\u2115", "N"},
                { "\u2119", "P"},
                { "\u211A", "Q"},
                { "\u211D", "R"},
                { "\u2124", "Z"}
            };
                                    math.PrimeAsSuperScript = false;//PG4586::Vinothini - SPIRIT 61849 - update
                                    break;

                                case XmlType.JATS_MIT:
                                    math.CombineMI = false;
                                    math.AvoidMovablelimits = true;
                                    break;

                                case XmlType.Springer:
                                    math.AllowHarpoon = true;
                                    switch (this._client)
                                    {
                                        case "Springer_Books":
                                            math.RetainDotAfterSpaces = true; //Stamps #: 329268
                                            math.AsteriskToSuperscript = false; //59584
                                            math.NoSupscripttoDegree = false;
                                            math.PreferredDoubleStruck = new Dictionary<string, string>
                            {
                                { "A", "𝔸" },
                                { "B", "𝔹" },
                                { "\u2102", "ℂ" },
                                { "D", "𝔻" },
                                { "E", "𝔼" },
                                { "F", "𝔽" },
                                { "G", "𝔾" },
                                { "\u210D", "ℍ" },
                                { "I", "𝕀" },
                                { "J", "𝕁" },
                                { "K", "𝕂" },
                                { "L", "𝕃" },
                                { "M", "𝕄" },
                                { "\u2115", "ℕ" },
                                { "O", "𝕆" },
                                { "\u2119", "ℙ" },
                                { "\u211A", "ℚ" },
                                { "\u211D", "ℝ" },
                                { "S", "𝕊" },
                                { "T", "𝕋" },
                                { "U", "𝕌" },
                                { "V", "𝕍" },
                                { "W", "𝕎" },
                                { "X", "𝕏" },
                                { "Y", "𝕐" },
                                { "\u2124", "ℤ" }
                            };
                                            break;
                                    }
                                    break;

                                case XmlType.JATS_AAAS: //204947 [Spirit: 59523]
                                    math.AllowAsterisk = true;
                                    math.StretchyMo = false; //204947 [Spirit: 52500]
                                    math.StretchyFalse = true; //204947 [Spirit: 52500]
                                    math.MultiScripts = true; //Redmine #:208073
                                    math.PrimeAsSuperScript = false; //Redmine #:215481
                                    math.SkipSuperscriptForPrime = true; //Redmine #:215481
                                    bool bChangeApostropheAsPrime = true; //Redmine #:215481
                                                                          //string sChangeApostropheAsPrime = this._pathInfo.ClientPreferences.GetValue("ChangeApostropheAsPrime", bChangeApostropheAsPrime.ToString());
                                                                          //bool.TryParse(sChangeApostropheAsPrime, out bChangeApostropheAsPrime);
                                    if (bChangeApostropheAsPrime)
                                    { math.ChangeApostropheAsPrime = bChangeApostropheAsPrime; }
                                    //PG4586::Vinothini - Spirit #: 61594
                                    math.PreferredEuclidMathScript = new Dictionary<string, string> {
                                { "\uF041", "A" },
                                { "\uF042", "B" },
                                { "\uF043", "C" },
                                { "\uF044", "D" },
                                { "\uF045", "E" },
                                { "\uF046", "F" },
                                { "\uF047", "G" },
                                { "\uF048", "H" },
                                { "\uF049", "I" },
                                { "\uF04A", "J" },
                                { "\uF04B", "K" },
                                { "\uF04C", "L" },
                                { "\uF04D", "M" },
                                { "\uF04E", "N" },
                                { "\uF04F", "O" },
                                { "\uF050", "P" },
                                { "\uF051", "Q" },
                                { "\uF052", "R" },
                                { "\uF053", "S" },
                                { "\uF054", "T" },
                                { "\uF055", "U" },
                                { "\uF056", "V" },
                                { "\uF057", "W" },
                                { "\uF058", "X" },
                                { "\uF059", "Y" },
                                { "\uF05A", "Z" }
                            };
                                    math.PreferredCambriaScript = new Dictionary<string, string> {
                                { "A", "𝒜" },
                                { "B", "ℬ" },
                                { "C", "𝒞" },
                                { "D", "𝒟" },
                                { "E", "ℰ" },
                                { "F", "ℱ" },
                                { "G", "𝒢" },
                                { "H", "ℋ" },
                                { "I", "ℐ" },
                                { "J", "𝒥" },
                                { "K", "𝒦" },
                                { "L", "ℒ" },
                                { "M", "ℳ" },
                                { "N", "𝒩" },
                                { "O", "𝒪" },
                                { "P", "𝒫" },
                                { "Q", "𝒬" },
                                { "R", "ℛ" },
                                { "S", "𝒮" },
                                { "T", "𝒯" },
                                { "U", "𝒰" },
                                { "V", "𝒱" },
                                { "W", "𝒲" },
                                { "X", "𝒳" },
                                { "Y", "𝒴" },
                                { "Z", "𝒵" },
                                { "a", "𝒶" },
                                { "b", "𝒷" },
                                { "c", "𝒸" },
                                { "d", "𝒹" },
                                { "f", "𝒻" },
                                { "h", "𝒽" },
                                { "i ", "𝒾" },
                                { "j ", "𝒿" },
                                { "k", "𝓀" },
                                { "l", "𝓁" },
                                { "m", "𝓂" },
                                { "n", "𝓃" },
                                { "p", "𝓅" },
                                { "q", "𝓆" },
                                { "r", "𝓇" },
                                { "s", "𝓈" },
                                { "t", "𝓉" },
                                { "u", "𝓊" },
                                { "v", "𝓋" },
                                { "w", "𝓌" },
                                { "x", "𝓍" },
                                { "y", "𝓎" },
                                { "z", "𝓏" }
                            };
                                    break;
                                case XmlType.NLM3_SAE: //Spirit #: 65158
                                    math.SetDoubleStruckAsNormal = true;
                                    break;

                                case XmlType.BITS_TaylorAndFrancis:
                                    math.UseMFenced = false;
                                    math.PrimeAsSuperScript = false;
                                    math.PreferredAccent = new Dictionary<string, string>
                {
                    { "\u0302", "\u005E" },  // 	29766
                    { "\u0307", "\u02D9" },
                    { "-", "\u00AF" },
                    { "\u2212", "\u00AF" }
                };
                                    bool bSkipSuperscriptForPrime = true;//Redmine #:96201
                                                                         //string sSkipSuperscriptForPrime = this._pathInfo.ClientPreferences.GetValue("SkipSuperscriptForPrime", bSkipSuperscriptForPrime.ToString());
                                                                         //bool.TryParse(sSkipSuperscriptForPrime, out bSkipSuperscriptForPrime);
                                    if (bSkipSuperscriptForPrime)
                                    { math.SkipSuperscriptForPrime = bSkipSuperscriptForPrime; }
                                    math.PreferredSymbols = null;
                                    break;

                                case XmlType.OUP:
                                    switch (this._client)
                                    {
                                        case "OUP":
                                            math.UseMFenced = false;
                                            math.BracketStretchyFalse = true;
                                            bool bUseStretchyMFenced = false;
                                            //string sUseStretchyMFenced = this._pathInfo.ClientPreferences.GetValue("UseMFenced", bUseStretchyMFenced.ToString());
                                            //bool.TryParse(sUseStretchyMFenced, out bUseStretchyMFenced);
                                            if (bUseMFenced)
                                            { math.UseMFenced = true; }
                                            break;
                                    }
                                    break;
                            }
                            if (this._dtd == "JATS_JournalPublishing_MathML_1.3")
                            {
                                string sJouID = null;// this._pathInfo.ClientPreferences.GetValue("SPJ_List", null);
                                if (!string.IsNullOrEmpty(sJouID))
                                {
                                    math.PrimeAsSuperScript = false;
                                }
                            }

                            bool bPreferredAccent = true;
                            //string sPreferredAccent = this._pathInfo.ClientPreferences.GetValue("SetPreferredAccent", bPreferredAccent.ToString());
                            //bool.TryParse(sPreferredAccent, out bPreferredAccent);
                            if (!bPreferredAccent)
                            {
                                math.PreferredAccent = null;
                                math.PreferredAccentUnder = null;
                            }

                            bool bNoSupscripttoDegree = false;
                            //string sNoSupscripttoDegree = this._pathInfo.ClientPreferences.GetValue("SkipDegreeAsSupscript", bNoSupscripttoDegree.ToString());
                            //bool.TryParse(sNoSupscripttoDegree, out bNoSupscripttoDegree);
                            if (bNoSupscripttoDegree)
                            {
                                math.NoSupscripttoDegree = false;
                            }

                            math.CleanMML(ref doc, WordtoXmlconversion.MathUtilities.MathML.CleanType.XML);

                            #region JQA warning updates for wiley
                            bool bJQA = false;
                            //string sJQA = this._pathInfo.ClientPreferences.GetValue("XML_JQAMMLWarningupdates", bJQA.ToString());
                            //bool.TryParse(sJQA, out bJQA);
                            if (bJQA)
                            {
                                //The Horizontal ellipsis symbol should be with in <mi>,<mn> or <mtext>//<mo>&#x02026;</mo>
                                XName xMi = (XNamespace)"http://www.w3.org/1998/Math/MathML" + "mi";
                                foreach (XElement miMath in doc.XPathSelectElements("//mml:math//mml:mo[text()='…']", nsm).Reverse())
                                {
                                    miMath.Name = xMi;
                                }
                                //The infinity symbol should be with in <mi> //<mo>&#x0221E;</mo> 
                                foreach (XElement miMath in doc.XPathSelectElements("//mml:math//mml:mo[text()='∞']", nsm).Reverse())
                                {
                                    miMath.Name = xMi;
                                }
                                //The midline horizontal ellipsis should be with in < mi >,< mn > or<mtext> //<mi>&#x022EF;</mi>
                                foreach (XElement miMath in doc.XPathSelectElements("//mml:math//mml:mo[text()='⋯']", nsm).Reverse())
                                {
                                    miMath.Name = xMi;
                                }
                                //The empty set symbol should be with in < mi >
                                foreach (XElement miMath in doc.XPathSelectElements("//mml:math//mml:mo[text()='∅']", nsm).Reverse())
                                {
                                    miMath.Name = xMi;
                                }
                            }
                            #endregion

                            #region 204947 [Spirit: 45462]
                            bool bMathGreekCharToNormal = false;
                            //string sMathGreekCharToNormal = this._pathInfo.ClientPreferences.GetValue("MathGreekCharToNormal", bMathGreekCharToNormal.ToString());
                            //bool.TryParse(sMathGreekCharToNormal, out bMathGreekCharToNormal);

                            if (bMathGreekCharToNormal)
                            {
                                foreach (XElement miMath in doc.XPathSelectElements("//mml:math//mml:mi[@mathvariant]", nsm).Reverse())
                                {
                                    if (Regex.IsMatch(miMath.Value, @"\p{IsGreekandCoptic}"))
                                    {
                                        miMath.SetAttributeValue("mathvariant", "normal");
                                    }
                                }
                            }
                            #endregion
                        }
                        #endregion
                        #region MathML3.0
                        bool bLineBreakRequired = false;
                        bool bMalignGroupNotRequired = false;
                        bool bNewLineRequired = false;
                        bool bLineBreakStyleAfter = false;
                        if (this._dtd == "ART560" || this._dtd == "BOOK560" || this._client == "Wiley_Journals" || this._client == "Wiley_Journals_IN" || this._client == "Wiley_Journals_SPS" || this._client == "Wiley_Journals_Conversion")//PG0431::Selva - Update for Wiley.
                        { bLineBreakRequired = true; bMalignGroupNotRequired = true; bNewLineRequired = true; bLineBreakStyleAfter = true; }

                        //string sLineBreakRequired = this._pathInfo.ClientPreferences.GetValue("LineBreakRequired", bLineBreakRequired.ToString());
                        //bool.TryParse(sLineBreakRequired, out bLineBreakRequired);

                        //string sMalignGroupNotRequired = this._pathInfo.ClientPreferences.GetValue("MAlignGroupNotRequired", bMalignGroupNotRequired.ToString());
                        //bool.TryParse(sMalignGroupNotRequired, out bMalignGroupNotRequired);

                        //string sNewLineRequired = this._pathInfo.ClientPreferences.GetValue("NewLineRequired", bNewLineRequired.ToString());
                        //bool.TryParse(sNewLineRequired, out bNewLineRequired);

                        //string sLineBreakStyleAfter = this._pathInfo.ClientPreferences.GetValue("LineBreakStyleAfter", bLineBreakStyleAfter.ToString());
                        //bool.TryParse(sLineBreakStyleAfter, out bLineBreakStyleAfter);

                        if (bLineBreakRequired)
                        {
                            string sGoodBreakValue = string.Empty, sBadBreakValue = string.Empty;



                            foreach (XElement miMo in doc.XPathSelectElements("//mml:math[@display='block']/mml:mo | //mml:math[@display='block']/mml:mrow/mml:mo | //mml:mfenced[(ancestor::formula[@type='math'])]/mml:mrow/mml:mo | //mml:mtd[(ancestor::formula[@type='math'])]/mml:mo | //mml:mfenced[(ancestor::formula[@type='math'])]/mml:mo", nsm).Reverse())
                            {
                                if (!string.IsNullOrWhiteSpace(sGoodBreakValue) && Regex.IsMatch(miMo.Value, sGoodBreakValue))
                                {
                                    miMo.SetAttributeValue("linebreak", "goodbreak");
                                }
                                else if (!string.IsNullOrWhiteSpace(sBadBreakValue) && Regex.IsMatch(miMo.Value, sBadBreakValue))
                                {
                                    miMo.SetAttributeValue("linebreak", "badbreak");
                                }
                            }
                        }

                        if (bMalignGroupNotRequired)
                        {
                            foreach (XElement miMo in doc.XPathSelectElements("//mml:mtd/mml:maligngroup[1][not(text())] | //mml:mtable/mml:maligngroup[1][not(text())]", nsm).Reverse())
                            {
                                if (miMo.IsEmpty)
                                {
                                    miMo.Remove();
                                }
                            }
                        }

                        if (bNewLineRequired)
                        {
                            foreach (XElement miMo in doc.XPathSelectElements("//mml:mtr/mml:mtd[1]", nsm).Reverse())
                            {
                                if (miMo.Name.LocalName == "mo" && !string.IsNullOrWhiteSpace(miMo.Value) && Regex.IsMatch(miMo.Value, @"^([\u003D])$"))
                                { miMo.SetAttributeValue("linebreak", "newline"); }
                            }
                        }

                        if (bLineBreakStyleAfter)
                        {
                            string sLineBreakStyleAfterValue = "";// this._pathInfo.ClientPreferences.GetValue("LineBreakStyleAfterValue", @"^([\u003D])$");

                            foreach (XElement miMo in doc.XPathSelectElements("//mml:math[@display='inline']/mml:mo[@linebreak='goodbreak'] | //mml:math[@display='inline']/mml:mrow/mml:mo[@linebreak='goodbreak'] | //mml:math[@display='inline']//mml:mfenced/mml:mrow/mml:mo[@linebreak='goodbreak'] | //mml:math[@display='inline']//mml:mtd/mml:mo[@linebreak='goodbreak'] | //mml:math[@display='inline']//mml:mfenced/mml:mo[@linebreak='goodbreak']", nsm).Reverse())
                            {
                                if (Regex.IsMatch(miMo.Value, sLineBreakStyleAfterValue))
                                {
                                    miMo.SetAttributeValue("linebreakstyle", "after");
                                }
                            }
                        }

                        #endregion
                        #region Math normalize


                        bool bCanNormalizeMathML = false;
                        bool bCanNormalizeDisplayChem = true;

                        switch (xmlType)
                        {
                            case XmlType.Elsevier:
                            case XmlType.RSC:
                            case XmlType.Springer:
                            case XmlType.WileyML3G:
                            case XmlType.BITS_CUP:
                                bCanNormalizeMathML = true;
                                break;
                        }

                        //string sCanNormalizeMathML = this._pathInfo.ClientPreferences.GetValue("CanNormalizeMathML", bCanNormalizeMathML.ToString());
                        //bool.TryParse(sCanNormalizeMathML, out bCanNormalizeMathML);

                        //string sCanNormalizeDisplayChem = this._pathInfo.ClientPreferences.GetValue("CanNormalizeDisplayChemMathML", bCanNormalizeDisplayChem.ToString());
                        //bool.TryParse(sCanNormalizeDisplayChem, out bCanNormalizeDisplayChem);

                        bCanNormalizeMathML = true;
                        string supportingpath = this._pathInfo.SupportingFilesPath;

                        if (bCanNormalizeMathML)
                        {
                            WordtoXmlconversion.MathUtilities.NormalizeMML nmml = new WordtoXmlconversion.MathUtilities.NormalizeMML(nsm);
                            //nmml.Argument = WordtoXmlconversion.Miscellaneous.Authentication._SPICE_STRING;

                            WordtoXmlconversion.MathUtilities.NormalizeMML.StackType st = WordtoXmlconversion.MathUtilities.NormalizeMML.StackType.Staggered;
                            bool fraction = false, scriptSpace = true, symbolsForSpace = true, allowMultiLevelScripts = true, allowMultiLevelScriptsInStack = true;

                            switch (xmlType)
                            {
                                case XmlType.Elsevier:
                                    //st = Spice3G.MathUtilities.NormalizeMML.StackType.Stacked;
                                    //symbolsForSpace = false;
                                    //bool bThinSpaceOperatorinlineEq = false;//190634
                                    //string sThinSpaceOperatorinlineEq = this._pathInfo.ClientPreferences.GetValue("XML_ThinSpaceOperatorinlineEq", bThinSpaceOperatorinlineEq.ToString());
                                    //bool.TryParse(sThinSpaceOperatorinlineEq, out bThinSpaceOperatorinlineEq);
                                    //if (bCanNormalizeDisplayChem)
                                    //{ nmml.Normalize(doc.XPathSelectElements("//formula[@type='chem']//mml:math", nsm), empType, st, null, fraction, scriptSpace, symbolsForSpace, allowMultiLevelScripts, allowMultiLevelScriptsInStack, this._operatorSpacingSymbol, prefixScript: true, thinspace: bThinSpaceOperatorinlineEq); }
                                    //nmml.Normalize(doc.XPathSelectElements("//mml:math[not(ancestor::formula[@type='math' or @type='chem']) and not(ancestor::MathMLAlways)]", nsm), empType, st, null, fraction, scriptSpace, symbolsForSpace, allowMultiLevelScripts, allowMultiLevelScriptsInStack, this._operatorSpacingSymbol, prefixScript: true, bRemovePrimeSup: true, thinspace: bThinSpaceOperatorinlineEq);
                                    break;

                                case XmlType.Springer:
                                    //allowMultiLevelScripts = allowMultiLevelScriptsInStack = false;

                                    //bool bmoOperatoSpace = false;//55101
                                    //string smoOperatoSpace = this._pathInfo.ClientPreferences.GetValue("OperatorSpaceMO", bmoOperatoSpace.ToString());
                                    //bool.TryParse(smoOperatoSpace, out bmoOperatoSpace);

                                    //bool bSkipNormalizeSubSubMi = true;//	58770 
                                    //string sSkipNormalizeSubSubMi = this._pathInfo.ClientPreferences.GetValue("XML_SkipNormalizeSubSubMi", bSkipNormalizeSubSubMi.ToString());
                                    //bool.TryParse(sSkipNormalizeSubSubMi, out bSkipNormalizeSubSubMi);

                                    //#region STAMPS #: 341448
                                    //bool otherLangDot = false;
                                    //if (this._lang != "en") { otherLangDot = true; }
                                    //string sotherLangDot = this._pathInfo.ClientPreferences.GetValue("OtherLangDotAsComma", otherLangDot.ToString());
                                    //bool.TryParse(sotherLangDot, out otherLangDot);
                                    //#endregion

                                    //if (bCanNormalizeDisplayChem)
                                    //{ nmml.Normalize(doc.XPathSelectElements("//formula[@type='chem']//mml:math", nsm), empType, st, null, fraction, scriptSpace, symbolsForSpace, allowMultiLevelScripts, allowMultiLevelScriptsInStack, this._operatorSpacingSymbol, UnderscoreAsMO: true); }
                                    //#region Spirit #: 59268
                                    //st = Spice3G.MathUtilities.NormalizeMML.StackType.Both;
                                    //nmml.Normalize(doc.XPathSelectElements("//program-code//mml:math[not(ancestor::formula[@type='math' or @type='chem']) and not(ancestor::MathMLAlways)]", nsm), empType, st, null, fraction, scriptSpace, symbolsForSpace, allowMultiLevelScripts, allowMultiLevelScriptsInStack, this._operatorSpacingSymbol, UnderscoreAsMO: true, bmoOperatoSpace: bmoOperatoSpace, bSkipSubSubMi: bSkipNormalizeSubSubMi);
                                    //st = Spice3G.MathUtilities.NormalizeMML.StackType.Staggered;
                                    //#endregion
                                    //nmml.Normalize(doc.XPathSelectElements("//mml:math[not(ancestor::formula[@type='math' or @type='chem']) and not(ancestor::MathMLAlways)]", nsm), empType, st, null, fraction, scriptSpace, symbolsForSpace, allowMultiLevelScripts, allowMultiLevelScriptsInStack, this._operatorSpacingSymbol, UnderscoreAsMO: true, bmoOperatoSpace: bmoOperatoSpace, bSkipSubSubMi: bSkipNormalizeSubSubMi, otherLangDot: otherLangDot);
                                    break;

                                case XmlType.WileyML3G:
                                    //allowMultiLevelScripts = allowMultiLevelScriptsInStack = false;

                                    //bool bmOperatoSpace = false;
                                    //string smOperatoSpace = this._pathInfo.ClientPreferences.GetValue("OperatorSpaceMO", bmOperatoSpace.ToString());
                                    //bool.TryParse(smOperatoSpace, out bmOperatoSpace);

                                    //bool bRetainColorInMath = false;
                                    //string sRetainColorInMath = this._pathInfo.ClientPreferences.GetValue("RetainColorInMath", bRetainColorInMath.ToString());
                                    //bool.TryParse(sRetainColorInMath, out bRetainColorInMath);

                                    //bool bRemoveDegreeSpace = false; //PG4586::Vinothini - Spirit #: 77307
                                    //string sRemoveDegreeSpace = this._pathInfo.ClientPreferences.GetValue("RemoveDegreeSpaceInMath", bRemoveDegreeSpace.ToString());
                                    //bool.TryParse(sRemoveDegreeSpace, out bRemoveDegreeSpace);

                                    //if (bCanNormalizeDisplayChem)
                                    //{ nmml.Normalize(doc.XPathSelectElements("//formula[@type='chem']//mml:math", nsm), empType, st, null, fraction, scriptSpace, symbolsForSpace, allowMultiLevelScripts, allowMultiLevelScriptsInStack, this._operatorSpacingSymbol); }
                                    //nmml.Normalize(doc.XPathSelectElements("//mml:math[not(ancestor::formula[@type='math' or @type='chem']) and not(ancestor::MathMLAlways)]", nsm), empType, st, null, fraction, scriptSpace, symbolsForSpace, allowMultiLevelScripts, allowMultiLevelScriptsInStack, this._operatorSpacingSymbol, bmoOperatoSpace: bmOperatoSpace, bRetainColorInMath: bRetainColorInMath, bRemoveDegreeSpaces: bRemoveDegreeSpace); //50380   Added bmoOperatoSpace: bmOperatoSpace //77307 - bRemoveDegreeSpaces: bRemoveDegreeSpace

                                    break;

                                case XmlType.RSC:
                                    //st = Spice3G.MathUtilities.NormalizeMML.StackType.Both;
                                    //scriptSpace = false;
                                    //allowMultiLevelScriptsInStack = false;

                                    //nmml.Normalize(doc.XPathSelectElements("//mml:math[not(ancestor::MathMLAlways)]", nsm), empType, st, null, fraction, scriptSpace, symbolsForSpace, allowMultiLevelScripts, allowMultiLevelScriptsInStack, this._operatorSpacingSymbol);
                                    break;

                                case XmlType.BITS_CUP:
                                    //st = Spice3G.MathUtilities.NormalizeMML.StackType.Staggered;

                                    //nmml.Normalize(doc.XPathSelectElements("//mml:math[not(ancestor::MathMLAlways)]", nsm), empType, st, null, fraction, scriptSpace, symbolsForSpace, allowMultiLevelScripts, allowMultiLevelScriptsInStack, this._operatorSpacingSymbol, "textual-form");
                                    break;

                                case XmlType.JATS_14:
                                case XmlType.JATS_ACS:
                                    st = WordtoXmlconversion.MathUtilities.NormalizeMML.StackType.Stacked;
                                    bool overline = false; //this._fileInfo.IsConversion; //Spirit #:64075
                                    nmml.Normalize(doc.XPathSelectElements("//mml:math[not(ancestor::formula[@type='math']) and not(ancestor::MathMLAlways)]", nsm), empType, st, null, fraction, scriptSpace, symbolsForSpace, allowMultiLevelScripts, allowMultiLevelScriptsInStack, this._operatorSpacingSymbol, skipScriptLetter:true, bOperatorSpace: true, bMover: true, bOverline: overline, supportfilepath: supportingpath);
                                    break;

                                case XmlType.JATS_AAAS:
                                    //st = Spice3G.MathUtilities.NormalizeMML.StackType.Stacked;
                                    //bool bOperatorNormalSpace = false;//59947
                                    //string sOperatorNormalSpace = this._pathInfo.ClientPreferences.GetValue("NormalizeOperatorNormalSpace", bOperatorNormalSpace.ToString());
                                    //bool.TryParse(sOperatorNormalSpace, out bOperatorNormalSpace);

                                    //nmml.Normalize(doc.XPathSelectElements("//mml:math[not(ancestor::formula[@type='math']) and not(ancestor::MathMLAlways)]", nsm), empType, st, null, fraction, scriptSpace, symbolsForSpace, allowMultiLevelScripts, allowMultiLevelScriptsInStack, bOperatorNormalSpace ? "\u0020" : this._operatorSpacingSymbol, bOperatorSpace: bOperatorNormalSpace, bRemoveFunctionsSpaces: bOperatorNormalSpace);
                                    break;

                                default:
                                    //bool bmiNormalItalic = false;//53151
                                    //if (xmlType == XmlType.BITS_TaylorAndFrancis)
                                    //{ bmiNormalItalic = true; }
                                    //string smiNormalItalic = this._pathInfo.ClientPreferences.GetValue("miNormalItalic", bmiNormalItalic.ToString());
                                    //bool.TryParse(smiNormalItalic, out bmiNormalItalic);

                                    //nmml.Normalize(doc.XPathSelectElements("//mml:math[not(ancestor::formula[@type='math']) and not(ancestor::MathMLAlways)]", nsm), empType, st, null, fraction, scriptSpace, symbolsForSpace, allowMultiLevelScripts, allowMultiLevelScriptsInStack, this._operatorSpacingSymbol, bmiNormalItalic: bmiNormalItalic);
                                    break;
                            }
                        }

                        #endregion
                    }
                    #endregion

                    this.CleanElement(ref doc, "//MathMLAlways");  //STAMS::483164

                }
                #region ACP Section Head            
                MergeSectionBoldTags(ref doc);

                CleanElementIfOnlyChild("//title/i");
                CleanElementIfOnlyChild("//title/b");

                GetSectionHeadLabelProcessed(ref doc);

                XCleanElementIfOnlyChild(ref doc, "//title/i");
                XCleanElementIfOnlyChild(ref doc, "//title/b");

                #endregion

                /* change uncertain element into span tag for e.g. <!--<span id="guid" type="nodi" title="This is test query">IQ</span>-->
                //ChangeElement(ref doc, "uncertain", "spann");

                /* data availability statement handled by Saravanan on 02 Dec, 2024 */
                foreach (XElement dataAvail in doc.Descendants("title").Where(e => e.Attributes("class").Any() &&
                    e.Attribute("class").Value.ToLower() == "s1" && Regex.IsMatch(e.Value.Trim(), "^data availability", RegexOptions.IgnoreCase)).Reverse())
                {
                    XElement dataSec = dataAvail.Parent;
                    if (dataSec != null)
                    {
                        XElement xNote = new XElement("notes", new XAttribute("notes-type", "data-availability"));
                        xNote.Add(dataSec.Nodes());
                        dataSec.ReplaceWith(xNote);
                    }
                }

                #region move begins/ends space outside element for 'i,b,sup,sub'
                List<string> formatlist = new List<string>(new string[] { "i", "b", "sub", "sup", });
                foreach (string fmtlist in formatlist)
                {
                    //IEnumerable<XElement> ptags = from test in xmlDoc.Descendants("ce_simple-para") where (test.Value != null && test.Value != "" && test.Descendants(fmtlist).Count() > 0) select test;
                    IEnumerable<XElement> ptags = from test in doc.Descendants() where (test.Value != null && test.Value != "" && test.Descendants(fmtlist).Count() > 0) select test;
                    foreach (XElement ptag in ptags)
                    {
                        IEnumerable<XElement> spacefmttags = from test in ptag.Descendants(fmtlist) where (test.Value != "" && test.Value != null && (test.Value.StartsWith(" ") || test.Value.EndsWith(" "))) select test;
                        if (spacefmttags.Count() > 0)
                        {
                            foreach (XNode nd in ptag.Nodes().Where(x => x.NodeType == XmlNodeType.Element && ((XElement)x).Name == fmtlist).ToList())
                            {
                                XElement tempnd = XElement.Parse(nd.ToString());
                                if (tempnd.Value != "" && tempnd.Value != null && tempnd.Value.StartsWith(" "))
                                {
                                    if (nd.PreviousNode != null)
                                    {
                                        if (nd.PreviousNode.NodeType == XmlNodeType.Text && nd.PreviousNode.ToString().EndsWith(" ") == false) { nd.AddBeforeSelf(" "); }
                                        else if (nd.PreviousNode.NodeType == XmlNodeType.Element && ((XElement)nd.PreviousNode).Value.ToString().EndsWith(" ") == false) { nd.AddBeforeSelf(" "); }
                                    }
                                }
                                if (tempnd.Value != "" && tempnd.Value != null && tempnd.Value.EndsWith(" "))
                                {
                                    if (nd.NextNode != null)
                                    {
                                        if (nd.NextNode.NodeType == XmlNodeType.Text && nd.NextNode.ToString().EndsWith(" ") == false) { nd.AddAfterSelf(" "); }
                                        else if (nd.NextNode.NodeType == XmlNodeType.Element && ((XElement)nd.NextNode).Value.ToString().EndsWith(" ") == false) { nd.AddAfterSelf(" "); }
                                    }
                                }
                                if (tempnd.Value == "")
                                {
                                    nd.AddAfterSelf(" ");
                                    nd.Remove();
                                }
                                if (tempnd.Value != "" && tempnd.Value != null && (tempnd.Value.StartsWith(" ") || tempnd.Value.EndsWith(" ")))
                                {
                                    XElement newnd = new XElement(fmtlist, tempnd.Value.ToString().Trim());
                                    nd.ReplaceWith(newnd);
                                }

                            }
                        }
                    }
                }
                #endregion
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error postprocess:" + ex.Message + " Stackrace: " + ex.StackTrace);
            }

            Console.WriteLine("postprocess completed!");
            return doc;

        }
        protected void AttributeUpdate(XDocument doc, string nodePath, string attribute, string replace)
        {
            foreach (XElement element in doc.XPathSelectElements(nodePath))
            {
                element.SetAttributeValue(attribute, replace);
            }
        }
        private static void AddPrefixElement(IEnumerable<XNode> nodes, XNamespace xMMLNS)
        {
            foreach (XNode node in nodes)
            {
                if (node.NodeType == XmlNodeType.Element)
                {
                    ((XElement)node).Name = xMMLNS + ((XElement)node).Name.LocalName;
                    AddPrefixElement(((XElement)node).Nodes(), xMMLNS);
                }
            }
        }

        protected void TextReplace(ref XDocument doc, string path, XmlNamespaceManager nsm, string oldChar, string newChar, bool all)
        {
            foreach (XElement element in doc.XPathSelectElements(path, nsm).Reverse())
            {
                ExportXml_Common.TextReplace(element, oldChar, newChar, all);
            }
        }

        protected void TrimStart(IEnumerable<XElement> elements, Regex regex)
        {
            if (elements != null)
            {
                foreach (XElement element in elements)
                {
                    ExportXml_Common.TrimStart(element, regex);
                    //Match match = regex.Match(element.Value);
                    //if (match.Success) this.TrimStart(element, match.Length);
                }
            }
        }

        protected XElement CommentTag2SpanTag(string titleText)
        {
            try
            {
                string guiId = Guid.NewGuid().ToString();
                XElement spanTag = new XElement("span", new XAttribute("id", guiId),
                    new XAttribute("class", "EditNotAllowedNoToolTip oxe_aq_div oxe_iq"), new XAttribute("type", "nodi"), new XAttribute("title", titleText));
                spanTag.Value = "IQ";
                return spanTag;
            }
            catch (Exception ex)
            {
                return null;
            }
        }

        protected void TrimElement(ref XDocument doc, string path, List<string> front, List<string> back)
        {
            do
            {
                int count = 0;

                foreach (XElement element in doc.XPathSelectElements(path))
                {
                    XText FT = element.DescendantNodes().OfType<XText>().FirstOrDefault();
                    if (FT != null)
                    {
                        string text = FT.Value;
                        if (!string.IsNullOrEmpty(text))
                        {
                            foreach (string f in front)
                            {
                                if (text.StartsWith(f))
                                {
                                    element.AddBeforeSelf(f);
                                    FT.Value = text.Substring(f.Length);
                                    ++count;
                                }
                            }
                        }
                    }

                    XText Lt = element.DescendantNodes().OfType<XText>().LastOrDefault();
                    if (Lt != null)
                    {
                        string text = Lt.Value;
                        if (!string.IsNullOrEmpty(text))
                        {
                            foreach (string b in back)
                            {
                                if (text.EndsWith(b))
                                {
                                    element.AddAfterSelf(b);
                                    Lt.Value = text.Substring(0, text.Length - b.Length);
                                    ++count;
                                }
                            }
                        }
                    }


                }

                if (count == 0) return;
            }
            while (true);
        }

        protected XElement StringToElement(string value, XElement E1, XAttribute A1)
        {
            XElement E2 = null;
            XAttribute A3 = E1.Attribute("delta");

            if (!string.IsNullOrEmpty(value))
            {
                string[] tags = value.Split(new char[] { '/' });
                foreach (string tag in tags.Reverse())
                {
                    Dictionary<string, string> attributes = new Dictionary<string, string>();

                    string name = tag;

                    int pos = tag.IndexOf('[');
                    if (pos != -1)
                    {
                        foreach (Match match in Regex.Matches(tag, @"@(.+?)=['""](.*?)['""]", RegexOptions.IgnoreCase))
                        {
                            if (Regex.IsMatch(match.Groups[1].Value, @"^(addDelta)$"))
                            {
                                if (A3 != null)
                                {
                                    if (!attributes.ContainsKey("delta"))
                                    {
                                        attributes.Add("delta", A3.Value);
                                    }
                                }
                            }
                            else
                            {
                                if (attributes.ContainsKey(match.Groups[1].Value))
                                    attributes[match.Groups[1].Value] = match.Groups[2].Value;
                                else
                                    attributes.Add(match.Groups[1].Value, match.Groups[2].Value);
                            }
                        }
                        name = tag.Substring(0, pos);
                    }

                    XElement E3 = new XElement(name);

                    if (E2 == null)
                    {
                        E3.Add(E1.Attributes());
                        E3.Add(E1.Nodes());
                        //E3.Attribute("style").Remove();
                    }
                    else
                    {
                        E3.Add(A1); // Not Required                     
                        E3.Add(E2);
                    }

                    E2 = E3;

                    foreach (KeyValuePair<string, string> kvp in attributes)
                    {
                        XAttribute A2 = E2.Attribute(kvp.Key);
                        if (A2 != null)
                            A2.Value = kvp.Value;
                        else
                            E2.Add(new XAttribute(kvp.Key, kvp.Value));
                    }
                }
            }

            return E2;
        }

        protected void AddQueryType(XElement element, string type)
        {
            foreach (XText T1 in element.DescendantNodes().OfType<XText>())
            {
                int i = T1.Value.IndexOf(type.Substring(type.Length - 1));
                if (i > -1)
                {
                    T1.Value = T1.Value.Substring(i + 1).TrimStart(' '); // 37286 Trim()
                    break;
                }
                else
                { T1.Value = string.Empty; }
            }

            switch (type.Trim(new char[] { '[', ']', ':' }))
            {
                case "boolean":
                    element.SetAttributeValue("type", "boolean");
                    element.SetAttributeValue("replies", "Yes|No");
                    break;

                case "confirmation"://SPIRIT 78774 - updated
                    element.SetAttributeValue("type", "confirmation");
                    break;

                case "information"://SPIRIT 78774 - updated
                    element.SetAttributeValue("type", "information");
                    break;

                case "missing"://SPIRIT 78774 - updated
                    element.SetAttributeValue("type", "missing");
                    break;

                default:
                    element.SetAttributeValue("type", WordtoXmlconversion.Strings.MakeKey(type));
                    break;
            }
        }

        //protected bool IsIdentical(XElement E1, XElement E2, List<XName> ignoreAttributes = null)
        //{
        //    if (E1.Name == E2.Name)
        //    {
        //        if (ignoreAttributes == null) ignoreAttributes = new List<XName>();

        //        Dictionary<XName, string> attributes = new Dictionary<XName, string>();

        //        foreach (XAttribute attribute in E1.Attributes())
        //        {
        //            if (ignoreAttributes.Contains(attribute.Name)) continue;

        //            attributes.Add(attribute.Name, attribute.Value);
        //        }

        //        foreach (XAttribute attribute in E2.Attributes())
        //        {
        //            if (ignoreAttributes.Contains(attribute.Name)) continue;

        //            string value = string.Empty;
        //            if (!attributes.TryGetValue(attribute.Name, out value)) return false;
        //            else if (attribute.Value != value) return false;
        //            attributes.Remove(attribute.Name);
        //        }

        //        return (attributes.Count == 0);
        //    }

        //    return false;
        //}

        private void TableAttribute(XElement element, ref string rowsep, ref string colsep, ref Status border_top, ref Status border_bottom, ref Status border_left, ref Status border_right)
        {
            XAttribute BT = element.Attribute("border_top");
            if (BT != null)
            {
                border_top = Regex.IsMatch(BT.Value, @"\b(none|nil|0)\b", RegexOptions.IgnoreCase) ? Status.Off : Status.On;
                BT.Remove();
            }

            XAttribute BB = element.Attribute("border_bottom");
            if (BB != null)
            {
                border_bottom = Regex.IsMatch(BB.Value, @"\b(none|nil|0)\b", RegexOptions.IgnoreCase) ? Status.Off : Status.On;
                BB.Remove();
            }

            XAttribute BL = element.Attribute("border_left");
            if (BL != null)
            {
                border_left = Regex.IsMatch(BL.Value, @"\b(none|nil|0)\b", RegexOptions.IgnoreCase) ? Status.Off : Status.On;
                BL.Remove();
            }

            XAttribute BR = element.Attribute("border_right");
            if (BR != null)
            {
                border_right = Regex.IsMatch(BR.Value, @"\b(none|nil|0)\b", RegexOptions.IgnoreCase) ? Status.Off : Status.On;
                BR.Remove();
            }

            XAttribute BH = element.Attribute("border_horizontal");
            if (BH != null)
            {
                rowsep = Regex.IsMatch(BH.Value, @"\b(none|nil|0)\b", RegexOptions.IgnoreCase) ? "0" : "1";
                BH.Remove();
            }

            XAttribute BV = element.Attribute("border_vertical");
            if (BV != null)
            {
                colsep = Regex.IsMatch(BV.Value, @"\b(none|nil|0)\b", RegexOptions.IgnoreCase) ? "0" : "1";
                BV.Remove();
            }
        }

        private void UpdateRowAttribute(XElement row, string name, string value)
        {
            this.UpdateAttribute(row, name, value);

            foreach (XElement entry in row.Elements("entry").Where(e => (e.Attribute(name) != null) && (e.Attribute(name).Value == value)))
            {
                entry.Attribute(name).Remove();
            }
        }

        private void UpdateAttribute(XElement elemant, string name, string value)
        {
            //XAttribute att = elemant.Attribute(name);

            //if (att == null)
            //    elemant.Add(new XAttribute(name, value));
            //else
            //    att.Value = value;
            elemant.SetAttributeValue(name, value);
        }

        private bool FieldHyperlink(XElement element, string code)
        {
            Match match = Regex.Match(code, @"\b(HYPERLINK)[ ]+\\[l][ ]+['""]([^'""]+?)['""]", RegexOptions.IgnoreCase);
            if (match.Success)
            {
                XElement xref = new XElement("xref", element.Nodes(), new XAttribute("refId", match.Groups[2].Value), new XAttribute("ref-type", "hyperlink"));
                element.ReplaceWith(xref);
            }
            else
            {
                match = Regex.Match(code, @"\b(HYPERLINK)[ ]+['""]([^'""]+?)['""]", RegexOptions.IgnoreCase);
                if (match.Success)
                {
                    if (Regex.IsMatch(match.Groups[2].Value, "^(javascript):", RegexOptions.IgnoreCase))
                    {
                        element.ReplaceWith(element.Nodes());
                    }
                    else
                    {
                        XElement xref = new XElement("xref", element.Nodes(), new XAttribute("href", match.Groups[2].Value), new XAttribute("ref-type", "hyperlink"));
                        element.ReplaceWith(xref);
                    }
                }
                else
                {
                    match = Regex.Match(code, @"\b(REF)[ ]+['""]?([^'"" ]+?)['""]?[ ]+\\[l]\b", RegexOptions.IgnoreCase);
                    if (match.Success)
                    {
                        XElement xref = new XElement("xref", element.Nodes(), new XAttribute("altId", match.Groups[2].Value));
                        element.ReplaceWith(xref);
                    }
                    else
                    {
                        return false;
                    }
                }
            }

            return true;
        }

        protected int TakeUp(ref XDocument doc, string path, List<XName> upTo, bool front = false)
        {
            int count = 0;

            foreach (XElement element in doc.XPathSelectElements(path).Reverse())
            {
                XElement parent = element.Parent;
                while (parent != null)
                {
                    if (upTo.Contains(parent.Name))
                    {
                        if (front)
                            parent.AddBeforeSelf(element);
                        else
                            parent.AddAfterSelf(element);
                        element.Remove();
                        ++count;
                        break;
                    }
                    parent = parent.Parent;
                }
            }

            return count;
        }

        private int TakeUpIfFirstChild(ref XDocument doc, string path, string forParent)
        {
            int count = 0;
            foreach (XElement element in doc.XPathSelectElements(path).Reverse())
            {
                XNode N1 = element.PreviousNode;
                if (N1 == null)
                {
                    XElement E2 = element.Parent;
                    if (E2 != null)
                    {
                        bool can = string.IsNullOrWhiteSpace(forParent) ? true : Regex.IsMatch(E2.Name.LocalName, forParent);
                        if (can)
                        {
                            E2.AddBeforeSelf(element);
                            element.Remove();
                            ++count;
                        }
                    }
                }
            }
            return count;
        }

        private int TakeUpIfLastChild(ref XDocument doc, string path, string forParent)
        {
            int count = 0;
            foreach (XElement element in doc.XPathSelectElements(path).Reverse())
            {
                XNode N1 = element.NextNode;
                if (N1 == null)
                {
                    XElement E2 = element.Parent;
                    if (E2 != null)
                    {
                        bool can = string.IsNullOrWhiteSpace(forParent) ? true : Regex.IsMatch(E2.Name.LocalName, forParent);
                        if (can)
                        {
                            E2.AddAfterSelf(element);
                            element.Remove();
                            ++count;
                        }
                    }
                }
            }
            return count;
        }

        private int MergeIdenticalNode(ref XDocument doc, string path, bool acceptSpace)
        {
            int count = 0;

            List<XName> names = doc.XPathSelectElements(path).Select(n => n.Name).Distinct().ToList();
            if (names.Contains("INS")) names.Remove("INS");
            if (names.Contains("DEL")) names.Remove("DEL");
            if (names.Contains("R2L")) names.Remove("R2L");
            if (names.Contains("sub")) names.Remove("sub");
            if (names.Contains("sup")) names.Remove("sup");

            do
            {
                int occurrences = 0;

                if (names.Count > 1)
                {
                    foreach (XElement element in doc.XPathSelectElements(path).Reverse())
                    {
                        if (Regex.IsMatch(element.Name.LocalName, "^(INS|DEL|R2L)$")) continue;

                        XNode NN = element.NextNode;
                        if (NN != null)
                        {
                            if (NN.NodeType == XmlNodeType.Element)
                            {
                                XElement NE = NN as XElement;

                                //if (Regex.IsMatch(NE.Name.LocalName, "^(INS|DEL|R2L)$")) continue;
                                //if (Regex.IsMatch(NE.Name.LocalName, "^(sub|sup)$")) continue;

                                if (!XName.Equals(element, NE) && names.Contains(NE.Name))
                                {
                                    XNode CN = NE.FirstNode;
                                    if (CN != null && CN.NextNode == null)
                                    {
                                        if (CN.NodeType == XmlNodeType.Element)
                                        {
                                            XElement CE = CN as XElement;
                                            if (this.IdenticalNode(element, CE))
                                            {
                                                CE.ReplaceWith(CE.Nodes());
                                                element.Add(NE);
                                                NE.Remove();
                                                ++occurrences;
                                            }
                                        }
                                    }
                                }
                            }
                        }

                        XNode PN = element.PreviousNode;
                        if (PN != null)
                        {
                            if (PN.NodeType == XmlNodeType.Element)
                            {
                                XElement PE = PN as XElement;

                                //if (Regex.IsMatch(PE.Name.LocalName, "^(INS|DEL|R2L)$")) continue;
                                //if (Regex.IsMatch(PE.Name.LocalName, "^(sub|sup)$")) continue;

                                if (!XName.Equals(element, PE) && names.Contains(PE.Name))
                                {
                                    XNode CN = PE.LastNode;
                                    if (CN != null && CN.PreviousNode == null)
                                    {
                                        if (CN.NodeType == XmlNodeType.Element)
                                        {
                                            XElement CE = CN as XElement;
                                            if (this.IdenticalNode(element, CE))
                                            {
                                                CE.ReplaceWith(CE.Nodes());
                                                element.AddFirst(PE);
                                                PE.Remove();
                                                ++occurrences;
                                            }
                                        }
                                    }
                                }
                            }
                        }
                    }

                    foreach (XElement element in doc.XPathSelectElements("//xref[@ref-type='comment']").Reverse())
                    {
                        if (WordtoXmlconversion.ExportXml_Common.IsEmptyElement(element))
                        {
                            XNode PN = element.PreviousNode;
                            XNode NN = element.NextNode;
                            if (PN != null && NN != null)
                            {
                                if (PN.NodeType == XmlNodeType.Element && NN.NodeType == XmlNodeType.Element)
                                {
                                    XElement PE = PN as XElement;
                                    XElement NE = NN as XElement;

                                    if (Regex.IsMatch(PE.Name.LocalName, "^(INS|DEL|R2L)$")) continue;

                                    if (names.Contains(PE.Name) && names.Contains(NE.Name))
                                    {
                                        if (this.IdenticalNode(PE, NE))
                                        {
                                            PE.Add(element);
                                            PE.Add(NE.Nodes());
                                            NN.Remove();
                                            element.Remove();
                                            ++occurrences;
                                        }
                                    }
                                }
                            }
                        }
                    }
                }

                foreach (XElement element in doc.XPathSelectElements(path).Reverse())
                {
                    if (string.IsNullOrEmpty(element.Value)) // string.IsNullOrEmpty(element.Value) && element.IsEmpty
                    {
                        if (!string.Equals(element.Name.LocalName, "DEL"))
                        {
                            element.ReplaceWith(element.Nodes());
                            ++occurrences;
                        }
                    }
                    else
                    {
                        Stack<XNode> siblings = new Stack<XNode>();
                        XNode N1 = element.NextNode;

                        while (N1 != null)
                        {
                            if (N1.NodeType == XmlNodeType.Text)
                            {
                                if (element.Name.LocalName == "R2L") // 30406
                                {
                                    XText T1 = N1 as XText;
                                    if (!Regex.IsMatch(T1.Value, @"^([\s\u00A0\u2009]*|\-)$"))
                                    {
                                        N1 = null;
                                        break;
                                    }
                                }
                                else if (!acceptSpace || element.Name.LocalName == "DEL")
                                {
                                    break;
                                }
                                else
                                {
                                    XText T1 = N1 as XText;
                                    if (!Regex.IsMatch(T1.Value, @"^([\s\u00A0\u2009]*)$"))
                                    {
                                        N1 = null;
                                        break;
                                    }
                                }
                            }
                            else if (N1.NodeType == XmlNodeType.Element)
                            {
                                break;
                            }
                            siblings.Push(N1);
                            N1 = N1.NextNode;
                        }

                        if (N1 == null) continue;
                        if (N1.NodeType != XmlNodeType.Element) continue;

                        {
                            XElement E1 = N1 as XElement;
                            if (E1 == null) continue;

                            if (this.IdenticalNode(element, E1))
                            {
                                if (element.Name.LocalName == "R2L")
                                {
                                    ////foreach (XNode N2 in siblings.Reverse()) element.AddFirst(N2);
                                    //if (this.AddAtFront(element, E1))
                                    //{
                                    //    //foreach (XNode N2 in siblings.Reverse()) element.AddFirst(N2);
                                    //    //element.AddFirst(E1.Nodes());
                                    //    element.AddFirst(E1.Nodes(), siblings.Reverse());
                                    //}
                                    //else
                                    //{
                                    //    //foreach (XNode N2 in siblings) element.Add(N2);
                                    //    element.Add(siblings, E1.Nodes());
                                    //}

                                    if (siblings.Count > 0)
                                    {
                                        element.AddFirst(E1.Nodes(), siblings.Reverse());
                                    }
                                    else if (!string.IsNullOrWhiteSpace(element.Value) && !string.IsNullOrWhiteSpace(E1.Value))
                                    {
                                        element.AddFirst(E1.Nodes());
                                    }
                                    else
                                    {
                                        continue;
                                    }
                                }
                                else if (this.CanMerge(element, E1))
                                {
                                    foreach (XNode N2 in siblings) element.Add(N2);
                                    element.Add(E1.Nodes());
                                }
                                else
                                {
                                    continue;
                                }

                                E1.Remove();
                                ++occurrences;

                                while (siblings.Count > 0)
                                {
                                    XNode N2 = siblings.Pop();
                                    N2.Remove();
                                }
                            }
                            else if (Regex.IsMatch(E1.Name.LocalName, "^(INS|DEL)$"))
                            {
                                IEnumerable<XNode> childs = E1.Nodes();
                                if (childs.Count() == 1)
                                {
                                    XNode childNode = childs.First();
                                    if (childNode.NodeType == XmlNodeType.Element)
                                    {
                                        XElement child = childNode as XElement;
                                        if (this.IdenticalNode(element, child))
                                        {
                                            if (element.Name.LocalName == "R2L")
                                            {
                                                foreach (XNode N2 in siblings.Reverse())
                                                    element.AddFirst(N2);

                                                if (this.AddAtFront(element, E1))
                                                    element.AddFirst(new XElement(E1.Name, child.Nodes()));
                                                else
                                                    element.Add(new XElement(E1.Name, child.Nodes()));
                                            }
                                            else if (this.CanMerge(element, E1))
                                            {
                                                foreach (XNode N2 in siblings)
                                                    element.Add(N2);

                                                element.Add(new XElement(E1.Name, child.Nodes()));
                                            }
                                            else
                                            {
                                                continue;
                                            }

                                            E1.Remove();
                                            ++occurrences;

                                            while (siblings.Count > 0)
                                            {
                                                XNode N2 = siblings.Pop();
                                                N2.Remove();
                                            }
                                        }
                                    }
                                }
                            }
                        }
                    }
                }

                if (occurrences > 0)
                    count += occurrences;
                else
                    return count;
            }
            while (true);
        }

        protected void EntryToRow(ref XDocument doc, string parent, string child, string attribute, string hValue, string bValue)
        {
            string path = string.Format("//{0}[not(@{1})]", parent, attribute);
            foreach (XElement row in doc.XPathSelectElements(path))
            {
                string value = row.Parent.Name.LocalName == "thead" ? hValue : bValue;
                Dictionary<string, int> values = new Dictionary<string, int>();
                foreach (XElement entry in row.Elements(child))
                {
                    string val = value;
                    XAttribute att = entry.Attribute(attribute);
                    if (att != null) val = att.Value;
                    if (!values.ContainsKey(val)) values.Add(val, 1); else ++values[val];
                }
                if (values.Count > 0)
                {
                    string val = values.OrderBy(a => a.Value).First().Key;
                    if (!string.IsNullOrWhiteSpace(val)) row.Add(new XAttribute(attribute, val));
                    foreach (XElement entry in row.Elements(child).Where(e => e.Attribute(attribute) != null && e.Attribute(attribute).Value == val))
                    { entry.Attribute(attribute).Remove(); }
                }
            }
        }

        protected string GetNearestId(XElement element, string oldId, bool first = true)
        {
            while (element != null)
            {
                switch (element.Name.LocalName)
                {
                    case "xref":
                    case "nref":
                        bool can = true;
                        foreach (XAttribute attribute in element.Attributes("ref-type"))
                        {
                            if (Regex.IsMatch(attribute.Value, "^(comment)"))
                            {
                                can = false;
                                break;
                            }
                        }

                        if (can)
                        {
                            foreach (XAttribute attribute in element.Attributes("refId"))
                            { return attribute.Value; }
                        }
                        break;

                    case "anchor":
                    case "grant-sponsor":
                    case "key-term":
                    case "citation":
                    case "label":
                    case "p":
                    case "list-item": // 2015-01-17 - Hari

                        #region 33604 - Lakshmi
                        XElement parent = element.Parent;
                        if (element.Name.LocalName == "p" && element.Attribute("style") != null && Regex.IsMatch(element.Attribute("style").Value, @"^(bib)$") && Regex.IsMatch(oldId, @"^(B\d+)$"))
                        {
                            XAttribute id = element.Attribute("id");
                            if (id == null || !Regex.IsMatch(id.Value, @"^(B\d+)$"))
                            {
                                element.SetAttributeValue("id", oldId);
                                return oldId;
                            }
                        }
                        if (element.Name.LocalName == "p" && element.Attribute("style") != null && Regex.IsMatch(element.Attribute("style").Value, @"^(REF)") && !Regex.IsMatch(oldId, @"^(S[0-9]+_B[0-9]+)$"))
                        {
                            XElement xEle = element.Descendants("bookmark").Where(x => x.Attribute("name") != null && Regex.IsMatch(x.Attribute("name").Value, @"^(S[0-9]+_B[0-9]+)$"))?.FirstOrDefault();
                            if (xEle != null)
                            {
                                element.SetAttributeValue("id", xEle.Attribute("name").Value);
                                return xEle.Attribute("name").Value;
                            }
                        }
                        #region 43460
                        else if (parent.Name.LocalName == "p" && parent.Attribute("style") != null && Regex.IsMatch(parent.Attribute("style").Value, @"^(bib)$") && Regex.IsMatch(oldId, @"^(B\d+)$"))
                        {
                            XAttribute id = parent.Attribute("id");
                            if (id == null || !Regex.IsMatch(id.Value, @"^(B\d+)$"))
                            {
                                parent.SetAttributeValue("id", oldId);
                                return oldId;
                            }
                        }
                        #endregion
                        #endregion

                        foreach (XAttribute attribute in element.Attributes("id"))
                        { return attribute.Value; }
                        element.Add(new XAttribute("id", oldId));
                        return oldId;
                }

                //string id = this.GetNearestId(element.Elements().FirstOrDefault(), oldId);
                //if (id != string.Empty) return id;
                //element = element.ElementsAfterSelf().FirstOrDefault();

                if (first)
                {
                    string id = this.GetNearestId(element.ElementsAfterSelf().FirstOrDefault(), oldId, false);
                    if (id != string.Empty) return id;

                    first = false;
                }

                element = element.Parent;
            }

            return string.Empty;
        }

        protected int SwapChild(ref XDocument doc, string path)
        {
            int count = 0;

            foreach (XElement element in doc.XPathSelectElements(path).Reverse())
            {
                XElement parent = element.Parent;
                if (parent != null)
                {
                    if (parent.Nodes().Count() == 1)
                    {
                        XElement child = new XElement(parent.Name, parent.Attributes(), element.Nodes());
                        element.RemoveNodes();
                        element.Add(child);
                        parent.ReplaceWith(element);
                        ++count;
                    }
                }
            }

            return count;
        }
        public static void GroupElementBaseonNextElement(ref XDocument xDoc, string xPath, List<string> listNextEleName)
        {
            foreach (XElement xEle in xDoc.XPathSelectElements(xPath).ToList())
            {
                XNode xNext = xEle.NextNode;
                if (xNext != null && xNext.NodeType == XmlNodeType.Text && Regex.IsMatch(xNext.ToString(), @"\r\n\s+")) xNext = xEle.NextNode.NextNode;
                while (xNext != null && xNext.NodeType == XmlNodeType.Element)
                {
                    if (listNextEleName.Exists(x => x == ((XElement)xNext).Name.LocalName))
                    {
                        xEle.Add(xNext);
                        XNode xTemp = xNext;
                        xNext = xNext.NextNode;
                        xTemp.Remove();

                    }
                    else break;
                }
            }
        }
        protected void RenameElement(ref XDocument doc, string path, string name)
        {
            foreach (XElement E1 in doc.XPathSelectElements(path).Reverse())
            {
                XElement E2 = new XElement(name, E1.Attributes(), E1.Nodes());
                E1.ReplaceWith(E2);
            }
        }

        protected void RenameAttribute(ref XDocument doc, string path, string attribute, string name)
        {
            foreach (XElement E1 in doc.XPathSelectElements(path).Reverse())
            {
                XAttribute A1 = E1.Attribute(attribute);
                if (A1 != null)
                {
                    XAttribute A2 = E1.Attribute(name);
                    if (A2 != null)
                        A2.Value = A1.Value;
                    else
                        E1.Add(new XAttribute(name, A1.Value));
                    A1.Remove();
                }
            }
        }

        protected int CleanElements(ref XDocument doc, string path, Regex skip = null)
        {
            int count = 0;
            foreach (XElement element in doc.XPathSelectElements(path, this._nsm).Reverse())
            {
                if (skip != null && skip.IsMatch(element.Value))
                {
                    element.ReplaceWith(element.Nodes());
                    ++count;
                }
            }
            return count;
        }

        protected int RemoveNode(ref XDocument doc, string path, bool content = false)
        {
            int count = 0;
            foreach (XElement E1 in doc.XPathSelectElements(path).Reverse())
            {
                if (content)
                    E1.Remove();
                else
                    E1.ReplaceWith(E1.Nodes());
                ++count;
            }
            return count;
        }

        protected void RemoveAttribute(ref XDocument doc, string path, string name)
        {
            foreach (XElement E1 in doc.XPathSelectElements(path))
            {
                //XAttribute A1 = E1.Attribute(name);
                //if (A1 != null) A1.Remove();
                E1.SetAttributeValue(name, null);
            }
        }

        protected void AppendAttribute(ref XDocument doc, string path, XAttribute attribute)
        {
            foreach (XElement E1 in doc.XPathSelectElements(path))
            {
                E1.SetAttributeValue(attribute.Name, attribute.Value);
            }
        }

        protected int TakeUpIfFirstChild(ref XDocument doc, ref XmlNamespaceManager nsm, string path) //Finds the FirstChild.
        {
            int count = 0;
            foreach (XElement element in doc.XPathSelectElements(path, nsm).Reverse())
            {
                XElement parent = element.Parent;
                if ((parent != null) && (element.PreviousNode == null))
                {
                    parent.AddBeforeSelf(element); //Adds the specified content immediately before this node.
                    element.Remove();
                    ++count;
                }
            }
            return count;
        }

        protected void FloatGroups(ref XDocument doc)
        {
            bool bSubCaptionInFloats = false;
            //string sSubCaptionInFloats = this._pathInfo.ClientPreferences.GetValue("IncludeSubCaptionInFloats", bSubCaptionInFloats.ToString());
            //bool.TryParse(sSubCaptionInFloats, out bSubCaptionInFloats);

            this.SwapIfOnlyChild(ref doc, "label", "p");

            this.WordStylesToXml(ref doc, "p[not(parent::entry or parent::td)]", "Source", new XElement("source"));
            this.WordStylesToXml(ref doc, "p[not(parent::entry or parent::td)]", "Credit", new XElement("credit"));
            this.WordStylesToXml(ref doc, "p[not(parent::entry or parent::td)]", "Note", new XElement("note"));
            this.WordStylesToXml(ref doc, "p[not(parent::entry or parent::td)]", "Float-Caption", new XElement("para", new XAttribute("style", "float-caption")));
            this.WordStylesToXml(ref doc, "p[not(parent::entry or parent::td)]", "SubFloat-Caption", new XElement("para", new XAttribute("style", "subfloat-caption")));
            this.WordStylesToXml(ref doc, "p[not(parent::entry or parent::td)]", "Float-Title", new XElement("para", new XAttribute("style", "float-title")));
            this.WordStylesToXml(ref doc, "p[not(parent::entry or parent::td)]", "Supplement-Caption", new XElement("para", new XAttribute("style", "supplement-caption")));
            this.WordStylesToXml(ref doc, "p[not(parent::entry or parent::td)]", "Alt-Supplement-Caption", new XElement("para", new XAttribute("style", "alt-supplement-caption")));
            this.WordStylesToXml(ref doc, "p[not(parent::entry or parent::td)]", "Caption-Para", new XElement("para", new XAttribute("style", "caption-para"))); // new XElement("caption")
            this.WordStylesToXml(ref doc, "p[not(parent::entry or parent::td)]", "Copyright", new XElement("copyright"));//copyright added for taps project
            this.WordStylesToXml(ref doc, "p[not(parent::entry or parent::td)]", "Copyright-line", new XElement("copyright-line"));//copyright-line added for taps project
            this.WordStylesToXml(ref doc, "p[not(parent::entry or parent::td)]", "Alt-Text", new XElement("alt-text"));
            this.WordStylesToXml(ref doc, "p[not(parent::entry or parent::td)]", "synopsis", new XElement("synopsis"));
            this.WordStylesToXml(ref doc, "p[not(parent::entry or parent::td)]", "Display-Caption", new XElement("para", new XAttribute("style", "display-caption")));
            if (this._client != "Wiley_Dummies") this.WordStylesToXml(ref doc, "p[not(parent::entry or parent::td)]", "caption", new XElement("para", new XAttribute("style", "caption")));
            if (bSubCaptionInFloats) { this.WordStylesToXml(ref doc, "p[not(parent::td)]", "Sub-Caption", new XElement("para", new XAttribute("style", "sub-caption"))); }
            else { this.WordStylesToXml(ref doc, "p[not(parent::entry or parent::td)]", "Sub-Caption", new XElement("para", new XAttribute("style", "sub-caption"))); }

            if (this._client == "Wiley_Dummies")
            {
                this.WordStylesToXml(ref doc, "p[not(parent::entry or parent::td)]", "caption", new XElement("para", new XAttribute("style", "Caption")));
                this.WordStylesToXml(ref doc, "p[not(parent::entry or parent::td)]", "Caption", new XElement("para", new XAttribute("style", "Caption")));
                this.WordStylesToXml(ref doc, "p[not(parent::entry or parent::td)]", "Caption shift", new XElement("para", new XAttribute("style", "Caption shift")));
                this.WordStylesToXml(ref doc, "p[not(parent::entry or parent::td)]", "Caption-Under", new XElement("para", new XAttribute("style", "Caption-Under")));
                this.WordStylesToXml(ref doc, "p[not(parent::entry or parent::td)]", "Caption-Under 2col", new XElement("para", new XAttribute("style", "Caption-Under 2col")));
                this.WordStylesToXml(ref doc, "p[not(parent::entry or parent::td)]", "Figure", new XElement("para", new XAttribute("style", "Figure")));
                this.WordStylesToXml(ref doc, "p[not(parent::entry or parent::td)]", "Figure 2col", new XElement("para", new XAttribute("style", "Figure 2col")));
                this.WordStylesToXml(ref doc, "p[not(parent::entry or parent::td)]", "Figure before Heading 1", new XElement("para", new XAttribute("style", "Figure before Heading 1")));
                this.WordStylesToXml(ref doc, "p[not(parent::entry or parent::td)]", "Figure before Heading 2", new XElement("para", new XAttribute("style", "Figure before Heading 2")));
                this.WordStylesToXml(ref doc, "p[not(parent::entry or parent::td)]", "Figure before Heading 3", new XElement("para", new XAttribute("style", "Figure before Heading 3")));
                this.WordStylesToXml(ref doc, "p[not(parent::entry or parent::td)]", "Figure Centered", new XElement("para", new XAttribute("style", "Figure Centered")));
                this.WordStylesToXml(ref doc, "p[not(parent::entry or parent::td)]", "Figure in List", new XElement("para", new XAttribute("style", "Figure in List")));
                this.WordStylesToXml(ref doc, "p[not(parent::entry or parent::td)]", "SB FC", new XElement("para", new XAttribute("style", "SB FC")));
                this.WordStylesToXml(ref doc, "p[not(parent::entry or parent::td)]", "TB Head", new XElement("para", new XAttribute("style", "TB Head")));
                this.WordStylesToXml(ref doc, "p[not(parent::entry or parent::td)]", "F", new XElement("para", new XAttribute("style", "F")));
                this.WordStylesToXml(ref doc, "p[not(parent::entry or parent::td)]", "FC", new XElement("para", new XAttribute("style", "FC")));
            }

            #region Box
            foreach (XElement element in doc.XPathSelectElements("//block[@altId='box']").Reverse())
            {
                element.ReplaceWith(new XElement("box", element.Attributes(), element.Nodes()));
            }
            #endregion

            #region 13890 :: Incorrect Placement of ce:label and ce:para, if the float-caption wasn't styled.
            List<XElement> boxCaption = doc.XPathSelectElements("//p[child::label[@altId='fig' and not(@style='float-caption' or @style='supplement-caption' or @style='float-title')]] | //p[child::label[@altId='tab' and not(@style='float-caption' or @style='supplement-caption' or @style='float-title')]] | //p[child::label[@altId='box' and not(@style='TextBox_Caption' or @style='supplement-caption' or @style='float-title')]]").ToList(); //Spirit #: 60799
            foreach (XElement E0 in boxCaption)
            {
                E0.ReplaceWith(new XElement("para", new XAttribute("style", "float-caption"), E0.Attributes().Where(a => a.Name.LocalName != "style"), E0.Nodes()));
            }

            foreach (XElement E0 in doc.XPathSelectElements("//p[child::label[@altId='sup_fig' and not(@style='float-caption' or @style='supplement-caption')]] | //p[child::label[@altId='sup_tab' and not(@style='float-caption' or @style='supplement-caption' or @style='float-title')]]"))
            {
                E0.ReplaceWith(new XElement("para", new XAttribute("style", "supplement-caption"), E0.Attributes().Where(a => a.Name.LocalName != "style"), E0.Nodes()));
            }
            #endregion

            foreach (XElement element in doc.XPathSelectElements("//table-note[not(parent::box or parent::float)] | //legend[not(parent::box or parent::float)]").Reverse())
            {
                XNode N1 = element.PreviousNode;
                while (N1 != null)
                {
                    if (N1.NodeType != XmlNodeType.Element) break;

                    XElement E1 = N1 as XElement;
                    if (!Regex.IsMatch(E1.Name.LocalName, "^(para|p)$"))
                    {
                        break;
                    }
                    else
                    {
                        XAttribute att = E1.Attribute("style");
                        if (att != null)
                        {
                            if (Regex.IsMatch(att.Value, @"^(float-title|float-caption|subfloat-caption|supplement-caption|display-caption|Caption|Caption shift|Caption-Under|Caption-Under 2col|Figure|Figure 2col|Figure before Heading 1|Figure before Heading 2|Figure before Heading 3|Figure Centered|Figure in List|SB FC)$"))
                                break;
                        }
                    }
                    N1 = N1.PreviousNode;
                    XElement E2 = new XElement("legend", E1);
                    E1.ReplaceWith(E2);
                }
            }

            //To avoid float grouping problem in table
            foreach (XElement element in doc.XPathSelectElements("//tgroup").ToList())
            {
                List<XNode> nodes = new List<XNode>();
                XNode prevNode = element.PreviousNode;
                do
                {
                    if (prevNode == null) break;
                    //bool removed = false;
                    if (prevNode.NodeType == XmlNodeType.Element)
                    {
                        XElement E1 = prevNode as XElement;
                        if (Regex.IsMatch(E1.Name.LocalName, @"^(p|para)$"))
                        {
                            if (WordtoXmlconversion.ExportXml_Common.IsEmptyElement(E1))
                            {
                                //E1.Remove(); 
                                #region 51553
                                bool can = true;
                                XAttribute textBreakAttribute = E1.Attribute("style");
                                if (textBreakAttribute != null && textBreakAttribute.Value == "text-break")
                                { can = false; }

                                if (can)
                                { nodes.Add(E1); }
                                #endregion
                                //removed = true;
                            }
                            else
                            {
                                XAttribute att = E1.Attribute("style");
                                if (att != null)
                                {
                                    if (Regex.IsMatch(att.Value, @"^(float-title|float-caption|subfloat-caption|supplement-caption|display-caption|Caption|Caption shift|Caption-Under|Caption-Under 2col|Figure|Figure 2col|Figure before Heading 1|Figure before Heading 2|Figure before Heading 3|Figure Centered|Figure in List|SB FC)$"))
                                    {
                                        XElement E2 = E1.Descendants("label").FirstOrDefault();
                                        if (E2 != null)
                                        {
                                            XAttribute A2 = E2.Attribute("altId");
                                            if (A2 != null)
                                            {
                                                if (Regex.IsMatch(A2.Value, "^(tab|sup_tab|exc)$"))
                                                {
                                                    foreach (XNode N1 in nodes.ToList())
                                                    {
                                                        N1.Remove();
                                                    }
                                                }
                                            }
                                        }
                                    }
                                }
                                break;
                            }
                        }
                        else
                        {
                            if (Regex.IsMatch(E1.Name.LocalName, @"^(caption|source|credit|tgroup|table-note|legend|display-graphic|copyright|copyright-line|alt-text)$"))
                            {
                                foreach (XNode N1 in nodes.ToList())
                                {
                                    N1.Remove();
                                }
                            }
                            break;
                        }
                    }
                    else
                    {
                        break;
                    }

                    //if (!removed) break;
                    //prevNode = element.PreviousNode;
                    prevNode = prevNode.PreviousNode;
                }
                while (true);
            }

            #region 14496 :: Move INS, DEL tag inside label
            foreach (XElement E0 in doc.XPathSelectElements("//para[(@style='float-caption' or @style='TextBox_Caption' or @style='subfloat-caption' or @style='supplement-caption' or @style='display-caption') and child::label[preceding-sibling::DEL or preceding-sibling::INS]]"))
            {
                XElement E1 = E0.Elements("label").FirstOrDefault();
                if (E1 != null)
                {
                    do
                    {
                        XNode N1 = E1.PreviousNode;
                        if (N1 == null) break;
                        if (N1.NodeType != XmlNodeType.Element) break;

                        XElement E2 = N1 as XElement;
                        if (!Regex.IsMatch(E2.Name.LocalName, @"^(INS|DEL)$")) break;
                        E1.AddFirst(E2);
                        E2.Remove();
                    } while (true);
                }
            }
            #endregion

            foreach (XElement element in doc.XPathSelectElements("//float/para/label | //box/para/label[@altId='box']| //box/para/label[@altId='che'] | //box/para/label[@altId='tex']").Reverse())//98901 Inclued Checklist label in the Box
            {
                element.Parent.AddBeforeSelf(element);
                element.Remove();
            }


            foreach (XElement element in doc.XPathSelectElements("//para[not(parent::float or parent::fixed-float) and not(@style='caption-para' or @style='sub-caption' or @style='float-title' or @style='alt-supplement-caption' or @style='figurePart' or @style='caption')]").Reverse())
            {

                string position = "anchor";
                XElement floats = new XElement("float");

                XNode firstNode = element.FirstNode;
                if (firstNode != null)
                {
                    if (firstNode.NodeType == XmlNodeType.Element)
                    {
                        XElement firstElement = firstNode as XElement;
                        if (firstElement.Name.LocalName == "label")
                        {
                            XAttribute typ = firstElement.Attribute("altId");
                            if (typ != null)
                            {
                                if (typ.Value == "fig")
                                {
                                    floats.Add(firstElement);
                                }
                                else
                                { floats.Add(firstElement); }
                            }
                            position = "float";

                            firstElement.Remove();
                        }
                    }
                }

                {
                    XAttribute style = element.Attribute("style");
                    if (style != null)
                    {
                        switch (style.Value)
                        {
                            case "float-title":
                            case "float-caption":
                            case "subfloat-caption":
                            case "supplement-caption":
                            case "caption":
                            case "caption shift":
                            case "caption-Under":
                            case "caption-Under 2col":
                            case "figure":
                            case "figure 2col":
                            case "figure before Heading 1":
                            case "figure before Heading 2":
                            case "figure before Heading 3":
                            case "figure Centered":
                            case "figure in List":
                            case "SB FC":
                                position = "float";
                                break;

                            case "display-caption":
                                position = "anchor";
                                break;
                        }
                    }
                }
                if (element.Attribute("class").Value == "Table_Caption")
                {
                    floats.SetAttributeValue("Spice3G", "tab");
                }

                floats.SetAttributeValue("position", position);

                floats.Add(element);

                while (true)
                {
                    XNode siblingNode = element.NextNode;
                    if (siblingNode == null) break;
                    if (siblingNode.NodeType == XmlNodeType.Element)
                    {
                        XElement siblingElement = siblingNode as XElement;
                        XElement ancestorElement = siblingElement.Ancestors("pearson-figure").FirstOrDefault(); //204947 [STAMS: 171321]

                        if (siblingElement.Name.LocalName == "list")   //17236
                        {
                            //XElement list = siblingElement.XPathSelectElement("//list/list-item[1]/caption");
                            //if (list == null) break;
                            #region spirit 26426 :: caption-para list not captured within float
                            if (siblingElement.Descendants("para").Where(r => r.Attribute("style") != null && r.Attribute("style").Value == "caption-para").FirstOrDefault() != null)
                            { }
                            #endregion
                            else
                            {
                                XElement listItem = siblingElement.Element("list-item");
                                if (listItem != null)
                                {
                                    XElement caption = listItem.Element("caption");
                                    if (caption == null) break;
                                }
                            }
                        }
                        else if (Regex.IsMatch(siblingElement.Name.LocalName, @"^(ssec1)$")) //EMFC Feedback Points.
                        {
                            break;//karups Figure in between section issue
                            XNode SN = siblingElement.NextNode;
                            if (SN != null)
                            {
                                if (SN.NodeType == XmlNodeType.Element)
                                {
                                    XElement sE = SN as XElement;
                                    if (Regex.IsMatch(sE.Name.LocalName, @"^(p)$"))
                                    {
                                        XAttribute style = sE.Attribute("style");
                                        if (style == null)
                                            break;
                                        else if (!Regex.IsMatch(style.Value, "^(keyword)$"))
                                        {
                                            break;
                                        }
                                        else if (Regex.IsMatch(style.Value, "^(keyword)$"))
                                        {
                                            break;
                                        }
                                    }
                                }
                            }
                        }
                        else if (Regex.IsMatch(siblingElement.Name.LocalName, @"^(para|p)$")) //siblingElement.Name.LocalName == "p"
                        {
                            XAttribute style = siblingElement.Attribute("style");
                            if (style == null)
                                break;
                            else if (!Regex.IsMatch(style.Value, "^(chem-structure|caption-para|sub-caption|figurePart|copyright-statement|float-title|keyword)$"))
                            {
                                break;
                            }
                        }
                        else if (!Regex.IsMatch(siblingElement.Name.LocalName, "^(caption|source|credit|tgroup|table-note|legend|display-graphic|copyright|copyright-line|alt-text|long-desc|para|equation-number|note|compset|attrib)$")) //54668  //STAMS::472828 - long-desc
                        {
                            break;
                        }

                    }

                    floats.Add(siblingNode);
                    siblingNode.Remove();
                }

                element.ReplaceWith(floats);
            }

            foreach (XElement element in doc.XPathSelectElements("//para[not(parent::box or parent::float or parent::fixed-float) and (@style='caption-para' or @style='float-title')]").ToList())
            {
                XNode previousNode = element.PreviousNode;
                if (previousNode != null)
                {
                    if (previousNode.NodeType == XmlNodeType.Element)
                    {
                        XElement previousElement = previousNode as XElement;
                        if (Regex.IsMatch(previousElement.Name.LocalName, @"^(box|float|fixed-float)$"))
                        {
                            previousElement.Add(element);
                            element.Remove();
                        }
                    }
                }
            }



        }

        protected void MergeToSingle(ref XDocument doc, string path)
        {
            foreach (XElement element in doc.XPathSelectElements(path).Reverse())
            {
                while (true)
                {
                    XNode siblingNode = element.NextNode;
                    if (siblingNode == null) break;
                    if (siblingNode.NodeType == XmlNodeType.Element)
                    {
                        XElement siblingElement = siblingNode as XElement;
                        if (element.Name != siblingElement.Name) break;
                        element.Add(siblingElement.Nodes());
                    }
                    else
                    {
                        element.Add(siblingNode);
                    }
                    siblingNode.Remove();
                }
            }
        }

        protected void GetAttribute(ref XDocument doc, string element, string attribute, string child, bool update = false)
        {
            string path = string.Format(update ? "//{0}[@{1}]" : "//{0}[not(@{1})]", element, attribute);
            foreach (XElement E1 in doc.XPathSelectElements(path))
            {
                XElement E2 = E1.Element(child);
                if (E2 != null)
                {
                    XAttribute A2 = E2.Attribute(attribute);
                    if (A2 != null)
                    {
                        XAttribute A1 = E1.Attribute(attribute);
                        if (A1 == null) E1.Add(A2);
                        else A1.Value = A2.Value;
                        A2.Remove();
                    }
                }
            }
        }

        protected void GetDescendantAttribute(ref XDocument doc, string xpath, string attribute, string child) //35575
        {
            foreach (XElement E1 in doc.XPathSelectElements(xpath))
            {
                XElement E2 = E1.Descendants(child).FirstOrDefault();
                if (E2 != null)
                {
                    XAttribute A2 = E2.Attribute(attribute);
                    if (A2 != null)
                    {
                        E1.SetAttributeValue(attribute, A2.Value);
                    }
                }
            }
        }

        protected void NestingGroups(ref XDocument doc, string path, Regex exclude)
        {
            foreach (XElement E1 in doc.XPathSelectElements(path).Reverse())
            {
                string str = E1.Value;//139125
                do
                {
                    XNode node = E1.NextNode;
                    if (node == null) break;
                    if (node.NodeType != XmlNodeType.Element) break;

                    XElement next = node as XElement;

                    //47971
                    //if (exclude.IsMatch(next.Name.LocalName)) break;
                    bool canCon = false;
                    if (this._client == "Wiley_Dummies" && next.Name.LocalName == "note") { canCon = true; }
                    if (exclude.IsMatch(next.Name.LocalName))
                    {
                        XAttribute att = next.Attributes().Where(a => a.Name == "deletedText").FirstOrDefault();
                        if (Regex.IsMatch(next.Name.LocalName, "^sec[123456789]$", RegexOptions.IgnoreCase) && att != null)
                        {
                        }
                        else
                        {
                            if (canCon) { }
                            else { break; }
                        }
                    }

                    E1.Add(next);
                    next.Remove();
                }
                while (true);
            }
        }









        protected void WordStylesToXml(ref XDocument doc, string name, string style, XElement node, XElement parent = null, bool isEmpty = true)
        {
            string path = string.Format("//{0}[@style='{1}']", name, style);
            foreach (XElement E1 in doc.XPathSelectElements(path).Reverse())
            {
                if (WordtoXmlconversion.ExportXml_Common.IsEmptyElement(E1) && isEmpty) continue;

                XElement E2 = new XElement(node);
                E2.Add(E1.Nodes());
                E2.Add(E1.Attributes().Where(a => a.Name.LocalName != "style"));
                if (parent == null)
                {
                    E1.ReplaceWith(E2);
                }
                else
                {
                    XElement E3 = new XElement(parent);
                    E3.Add(E2);
                    E1.ReplaceWith(E3);
                }
            }
        }

        protected int ElementCoverAbove(ref XDocument xDoc, string path, XElement by, bool addFirst = false)
        {
            int count = 0;
            foreach (XElement element in xDoc.XPathSelectElements(path, this._nsm).Reverse())
            {
                XElement temp = new XElement(by);
                if (addFirst) temp.AddFirst(element);
                else temp.Add(element);
                element.ReplaceWith(temp);
                ++count;
            }
            return count;
        }
        protected int ElementCoverBelow(ref XDocument doc, string path, XElement by)
        {
            int count = 0;
            foreach (XElement element in doc.XPathSelectElements(path).Reverse())
            {
                this.ElementCoverBelow(element, by);
                ++count;
            }
            return count;
        }

        protected void ElementCoverBelow(XElement element, XElement by)
        {
            XElement temp = new XElement(by);
            temp.Add(element.Nodes());
            element.RemoveNodes();
            element.Add(temp);
        }

        protected int ElementSplit(ref XDocument doc, string path, XName reference, bool removeReference, bool empty = true)
        {
            int count = 0;
            foreach (XElement element in doc.XPathSelectElements(path).Reverse())
            { count += this.ElementSplit(element, reference, removeReference, empty); }
            return count;
        }

        private int ElementSplit(XElement element, XName reference, bool removeReference, bool empty) //
        {
            int count = 0;
            do
            {
                XElement E1 = element.Element(reference);
                if (E1 != null)
                { count += this.ElementSplit(E1.Parent, reference, removeReference, empty, true); }
                else
                {
                    E1 = element.Descendants(reference).FirstOrDefault();
                    if (E1 != null)
                    { count += this.ElementSplit(E1.Parent, reference, false, empty, false); }
                    else
                    { return count; }
                }
            }
            while (true);
        }

        private int ElementSplit(XElement element, XName reference, bool removeReference, bool empty, bool top)
        {
            //if (!empty) throw new NotImplementedException();
            XElement E1 = null;

            while (!WordtoXmlconversion.ExportXml_Common.IsEmptyElement(element))
            {
                if (E1 == null) E1 = new XElement(element.Name, element.Attributes());
                XNode N2 = element.FirstNode;
                if (N2 == null) break; // Check this
                if (N2.NodeType == XmlNodeType.Element)
                {
                    XElement E2 = N2 as XElement;
                    if (E2.Name == reference)
                    {
                        element.AddBeforeSelf(E1);
                        if (removeReference && top)
                        { }
                        else if (empty)
                        { element.AddBeforeSelf(E2); }
                        else
                        {
                            XElement E3 = new XElement(element.Name, element.Attributes());
                            E3.Add(E2.Nodes());
                            XElement E4 = new XElement(E2.Name, E2.Attributes());
                            E4.Add(E3);
                            element.AddBeforeSelf(E4);
                        }
                        E1 = null;
                    }
                    else
                    {
                        E1.Add(N2);
                    }
                }
                else
                {
                    E1.Add(N2);
                }
                N2.Remove();
            }
            if (E1 != null) element.AddBeforeSelf(E1);
            //element.RemoveAll();
            element.Remove();

            return 1;
        }

        protected void XmlToWordStyles(ref XDocument doc, string name, string prefix, bool matchPrefixCase = true)
        {
            List<string> unhandled = new List<string>();

            string path = string.Format("//{0}[@style]", name);

            foreach (XElement element in doc.XPathSelectElements(path).Reverse())
            {
                string style = element.Attribute("style").Value;

                if (style.StartsWith(prefix, matchPrefixCase ? StringComparison.Ordinal : StringComparison.OrdinalIgnoreCase))
                {
                    string[] items = style.Split(new char[] { WordtoXmlconversion.SpiceBase._X2W_SEP });

                    if (items.Length > 1)
                    {
                        XElement item = new XElement(items[1]);

                        for (int i = 2; i < items.Length; ++i)
                        { item.SetAttributeValue(items[i], items[++i].Replace(WordtoXmlconversion.SpiceBase._X2W_ALT, WordtoXmlconversion.SpiceBase._X2W_SEP)); }

                        foreach (XAttribute att in element.Attributes().Where(a => a.Name != "style"))
                        { item.Add(att); }

                        item.Add(element.Nodes());
                        element.ReplaceWith(item);
                    }
                }
                else if (style.StartsWith(prefix, StringComparison.OrdinalIgnoreCase))
                {
                    if (!unhandled.Contains(style)) unhandled.Add(style);
                }
            }

            if (unhandled.Count > 0)
            { Console.WriteLine("Unhandled '" + name + "' style: " + string.Join("; ", unhandled.ToArray())); }
        }

        private int TrackInText2MathML(ref XDocument doc)
        {
            int count = 0;

            foreach (XElement element in doc.XPathSelectElements("//S3GCC[@tag='Text2MathML' and (descendant::DEL or descendant::INS)]").Reverse())
            {
                element.AddBeforeSelf(new XElement("DEL", this.TrackInText2MathML(new XElement(element), "DEL", "INS")));
                element.AddBeforeSelf(new XElement("INS", this.TrackInText2MathML(new XElement(element), "INS", "DEL")));
                element.Remove();
                ++count;
            }

            return count;
        }

        private XElement TrackInText2MathML(XElement element, XName retain, XName remove)
        {
            foreach (XElement child in element.Elements().Reverse())
            {
                this.TrackInText2MathML(child, retain, remove);
                if (child.Name.Equals(retain))
                    child.ReplaceWith(child.Nodes());
                else if (child.Name.Equals(remove))
                    child.Remove();
            }
            return element;
        }

        private string GetInnerXml(XNode node)
        {
            using (XmlReader reader = node.CreateReader())
            {
                reader.MoveToContent();
                return reader.ReadInnerXml();
            }
        }

        protected void ExcludeText(XElement element, Regex regex, bool removeNodes = false)
        {
            if (element != null)
            {
                Match match = regex.Match(element.Value);
                if (match.Success)
                {
                    List<XNode> nodes = new List<XNode>();
                    List<XNode> remov = new List<XNode>(); // spirit 19437

                    this.Exclude(element, match.Length, ref nodes, ref remov);

                    if (!removeNodes) foreach (XNode node in nodes) element.AddBeforeSelf(node);

                    foreach (XNode node in remov) node.Remove();
                }
            }
        }

        public void Exclude(XElement element, int length, ref List<XNode> nodes, ref List<XNode> remove)
        {
            foreach (XNode node in element.Nodes())
            {
                if (node.NodeType == XmlNodeType.Text)
                {
                    XText text = node as XText;
                    if (length == 0) return;
                    else if (string.IsNullOrEmpty(text.Value))
                    { }
                    else if (text.Value.Length <= length)
                    {
                        nodes.Add(new XText(text.Value));
                        length -= text.Value.Length;
                        text.Value = string.Empty;
                    }
                    else
                    {
                        nodes.Add(new XText(text.Value.Substring(0, length)));
                        text.Value = text.Value.Substring(length);
                        return;
                    }
                }
                else if (node.NodeType == XmlNodeType.Element)
                {
                    XElement ele = node as XElement;
                    if (length == 0) return;
                    else if (ele.IsEmpty)
                    {
                        nodes.Add(new XElement(ele.Name, ele.Attributes()));
                    }
                    else if (ele.Value.Length <= length)
                    {
                        length -= ele.Value.Length;
                        nodes.Add(ele);
                        remove.Add(node);
                    }
                    else
                    {
                        nodes.Add(new XElement(ele.Name, ele.Attributes(), ele.Value.Substring(0, length)));
                        ele.Value = ele.Value.Substring(length);
                        return;
                    }
                }
            }
        }

        public void SequenceElement(ref XDocument doc, string xpath, string sequence, bool H1 = true, bool bIgnoreListCount = false)
        {
            if (doc == null) return;
            if (string.IsNullOrWhiteSpace(xpath)) return;
            List<string> elementList = new List<string>();
            bool process = true;
            if (!string.IsNullOrWhiteSpace(sequence))
            {
                List<string> orderList = sequence.Split(new char[] { '|' }, StringSplitOptions.RemoveEmptyEntries).ToList();
                if (orderList.Count > 0)
                {
                    foreach (XElement element in doc.XPathSelectElements(xpath).Reverse())
                    {
                        if (!elementList.Contains(element.Value))
                        { elementList.Add(element.Value); }
                    }

                    if (!bIgnoreListCount && orderList.Count != elementList.Count)
                    {
                        if (H1) Console.WriteLine("Section head level 1 was not listed in the provided list...");
                        process = false;
                    }

                    if (process && orderList.Count > 0)
                    {
                        for (int i = 0; i < orderList.Count - 1; i++)
                        {
                            XElement E1 = null;
                            XElement E2 = null;

                            foreach (XElement element in doc.XPathSelectElements(xpath).Reverse())
                            {
                                if (Regex.IsMatch(element.Value, @"^(" + orderList[i] + ")$", RegexOptions.IgnoreCase))
                                {
                                    E1 = element.Parent;
                                    break;
                                }

                            }

                            foreach (XElement element in doc.XPathSelectElements(xpath).Reverse())
                            {
                                if (Regex.IsMatch(element.Value, @"^(" + orderList[i + 1] + ")$", RegexOptions.IgnoreCase))
                                {
                                    E2 = element.Parent;
                                    break;
                                }
                            }
                            if (E1 != null && E2 != null)
                            {
                                E1.AddAfterSelf(E2);
                                E2.Remove();
                            }
                        }
                    }
                }
            }
        }

        protected XElement ContinueTillNext(XNode N1, XName name, string acceptableTextPattern)
        {
            string text = string.Empty;
            bool proceed = true;
            Regex acceptableTextRegex = new Regex(acceptableTextPattern);

            return this.ContinueTillNext(N1, name, ref acceptableTextRegex, ref proceed, ref text);
        }

        protected XElement ContinueTillNext(XNode N1, XName name, ref Regex acceptableTextRegex, ref bool proceed, ref string text)
        {
            if (proceed && (N1 != null))
            {
                switch (N1.NodeType)
                {
                    case XmlNodeType.Text:
                        XText T1 = N1 as XText;
                        if (this.IsContinuation(N1, ref acceptableTextRegex, ref text))
                        {
                            return this.ContinueTillNext(N1.NextNode, name, ref acceptableTextRegex, ref proceed, ref text);
                        }
                        else if (text.Length < 20)
                        {
                            return this.ContinueTillNext(N1.NextNode, name, ref acceptableTextRegex, ref proceed, ref text);
                        }
                        else
                        {
                            proceed = false;
                            return null;
                        }

                    case XmlNodeType.Element:
                        XElement E1 = N1 as XElement;
                        //if (E1.Name == name) return E1;

                        if (E1.Name == name)
                        {
                            XAttribute att = E1.Attribute("ref-type");
                            if (att != null && Regex.IsMatch(att.Value, @"^(comment)$", RegexOptions.IgnoreCase))
                            {
                                return this.ContinueTillNext(E1.NextNode, name, ref acceptableTextRegex, ref proceed, ref text);
                            }
                            else if (acceptableTextRegex.IsMatch(text))
                                return E1;
                            else
                                return null;
                        }
                        else if (E1.Name.LocalName == "DEL")
                            return this.ContinueTillNext(E1.NextNode, name, ref acceptableTextRegex, ref proceed, ref text);
                        else if (E1.Name.LocalName == "QUERY")
                            return this.ContinueTillNext(E1.NextNode, name, ref acceptableTextRegex, ref proceed, ref text);
                        else if (ExportXml_Common.IsEmptyElement(E1))
                            return this.ContinueTillNext(E1.NextNode, name, ref acceptableTextRegex, ref proceed, ref text);

                        XElement E2 = this.ContinueTillNext(E1.FirstNode, name, ref acceptableTextRegex, ref proceed, ref text);

                        if (E2 != null)
                            return E2;
                        else if (!proceed)
                            return null;
                        return
                            this.ContinueTillNext(E1.NextNode, name, ref acceptableTextRegex, ref proceed, ref text);
                }
            }
            return null;
        }

        protected bool IsContinuation(XNode N1, ref Regex acceptableTextRegex, ref string text)
        {
            switch (N1.NodeType)
            {
                case XmlNodeType.Text:
                    {
                        XText N2 = N1 as XText;
                        text += N2.Value;
                        return acceptableTextRegex.IsMatch(text);
                    }

                case XmlNodeType.Element:
                    {
                        XElement N2 = N1 as XElement;
                        text += N2.Value;
                        return acceptableTextRegex.IsMatch(text);
                    }
            }
            return false;
        }
        protected int ElementMergeWithBefore(ref XDocument doc, string path, XName name)
        {
            int changed = 0;
            foreach (XElement element in doc.XPathSelectElements(path).ToList())
            {
                XElement parent = element.Parent;
                if (parent.Name == name) continue;

                XNode N1 = element.PreviousNode;
                if (N1 != null)
                {
                    if (N1.NodeType == XmlNodeType.Element)
                    {
                        XElement E1 = N1 as XElement;
                        if (E1.Name == name)
                        {
                            E1.Add(element);
                            element.Remove();
                            continue;
                        }
                    }
                }

                element.AddBeforeSelf(new XElement(name, element));
                element.Remove();
                ++changed;
            }
            return changed;
        }



        protected int CleanElement(ref XDocument doc, string path, Regex skip = null)
        {
            int count = 0;
            foreach (XElement element in doc.XPathSelectElements(path, this._nsm).Reverse())
            {
                if (skip != null && !skip.IsMatch(element.Value))
                {
                    continue;
                }

                element.ReplaceWith(element.Nodes());
                ++count;
            }
            return count;
        }

        public void removeind(ref XDocument doc, List<int> indList, string vID) // spirit 71829
        {
            foreach (XElement element in doc.XPathSelectElements(string.Format("//verse[@id={0}]//p[@first_ind or @left_ind]", vID)).Reverse())
            {
                XAttribute fi = element.Attribute("first_ind");
                XAttribute ri = element.Attribute("left_ind");
                if (fi != null && ri != null)
                { }
                else if (fi != null && indList.Contains(int.Parse(fi.Value)))
                {
                    fi.Remove();

                }
                else if (ri != null && indList.Contains(int.Parse(ri.Value)))
                {
                    ri.Remove();
                }
            }
        }


        public void MultiLevelNestedEmptySection(ref XDocument doc)
        {
            for (int s1 = 7; s1 >= 0; --s1)
            {
                foreach (XElement pSec in doc.XPathSelectElements(string.Format("//sec{0}", s1), this._nsm).Reverse())
                {
                    if (pSec.Parent == null) continue;
                    Match m1 = Regex.Match(pSec.Parent.Name.LocalName, @"^(sec(\d+))$", RegexOptions.IgnoreCase);
                    Match m2 = Regex.Match(pSec.Name.LocalName, @"^(sec(\d+))$", RegexOptions.IgnoreCase);
                    if (m1.Success && m2.Success)
                    {
                        int iSecSeq = (int.Parse(m2.Groups[2].Value) - 1) - int.Parse(m1.Groups[2].Value);
                        if (iSecSeq > 0 && int.Parse(m2.Groups[2].Value) > int.Parse(m1.Groups[2].Value))
                        {
                            XElement xlSec = pSec;
                            for (int s2 = 1; s2 <= iSecSeq; s2++)
                            {
                                string nSec = string.Format("sec{0}", int.Parse(m2.Groups[2].Value) - s2);
                                xlSec = new XElement(nSec, xlSec);
                                do
                                {
                                    XNode pNode = pSec.PreviousNode;
                                    if (pNode == null) break;
                                    if (pNode.NodeType == XmlNodeType.Element && ((XElement)pNode) != null && Regex.IsMatch(((XElement)pNode).Name.LocalName, @"^(sec(\d+))$", RegexOptions.IgnoreCase))
                                    {
                                        XElement nElement = pNode as XElement;
                                        if (nElement.Name.LocalName == nSec) break;
                                        xlSec.AddFirst(pNode);
                                        pNode.Remove();
                                    }
                                    else
                                    {
                                        break;
                                    }
                                }
                                while (true);
                            }
                            pSec.ReplaceWith(xlSec);
                        }
                    }
                }
            }
        }

        public void MergeMathTextNode(ref XDocument doc, string path, XmlNamespaceManager nsm)
        {
            foreach (XElement element in doc.XPathSelectElements(path, nsm).Reverse())
            {
                if (!string.IsNullOrEmpty(element.Value))
                {
                    Stack<XNode> siblings = new Stack<XNode>();
                    XNode N1 = element.NextNode;

                    while (N1 != null)
                    {
                        if (N1.NodeType == XmlNodeType.Text)
                        {
                            XText T1 = N1 as XText;
                            if (Regex.IsMatch(T1.Value, @"^([\s\u00A0\u2009]?)([\u002B\u003C\u003D\u003E\u00B1\u00D7\u2190\u2192\u21A6\u21D0\u21D2\u2212\u2213\u223C\u2240\u2243\u2245\u2248\u2249\u224D\u2254\u2255\u2260\u2261\u2262\u2264\u2265\u226A\u226B\u226D\u227A\u227B\u2282\u2283\u2284\u2285\u2286\u2287\u228E\u2291\u2292\u2293\u2294\u2295\u2296\u2297\u2298\u2299\u007E])([\s\u00A0\u2009]?)$"))
                            {
                                siblings.Push(N1);
                                N1 = N1.NextNode;
                            }
                            else { break; }
                        }
                        else { break; }
                    }

                    if (siblings.Count > 0) element.AddAfterSelf(new XElement("Text2MathML", siblings.Reverse()));

                    while (siblings.Count > 0)
                    {
                        XNode N2 = siblings.Pop();
                        N2.Remove();
                    }
                }
            }
        }





        protected int ElementAddAsChilds(ref XDocument doc, string path, XNode child)
        {
            int count = 0;

            foreach (XElement element in doc.XPathSelectElements(path, this._nsm))
            {
                element.Add(child);
                ++count;
            }

            return count;
        }

        protected int CleanEmptyElement(ref XDocument doc, string path, bool ignoreAttribute = false)//For the specified path,To remove the empty element which doesn't contain attributes.
        {
            int total = 0, count = 0;

            do
            {
                count = ExportXml_Common.CleanEmptyElement(doc.XPathSelectElements(path, this._nsm), ignoreAttribute);
                total += count;
            }
            while (count != 0);

            return total;
        }




        private void MoveToNextAsFirstChild(ref XDocument doc, string path, string attib, string attibValue, List<XName> onlyForFollowing, XNode seperator = null)
        {
            foreach (XElement element in doc.XPathSelectElements(path, this._nsm).Reverse())
            {
                XNode N1 = element.NextNode;
                if (N1 != null && N1.NodeType == XmlNodeType.Element)
                {
                    XElement E1 = N1 as XElement;
                    if (onlyForFollowing.Contains(E1.Name) && E1.Attribute(attib) != null && !string.IsNullOrWhiteSpace(E1.Attribute(attib).Value) && Regex.IsMatch(E1.Attribute(attib).Value, attibValue, RegexOptions.IgnoreCase))
                    {
                        if (seperator != null) E1.AddFirst(seperator);
                        E1.AddFirst(element);
                        element.Remove();
                    }
                }
            }
        }




        public string ParaStyle(XElement E0)
        {
            XAttribute style = E0.Attribute("style");
            if (style == null) return string.Empty;
            return style.Value;
        }
        public bool IsListLabel(XElement E0)
        {
            XElement tab = E0.Descendants("tab").FirstOrDefault();
            if (tab != null)
            {
                return true;
            }
            else
            {
                Match match = Regex.Match(E0.Value, @"^([\t]*(([\(]?(\d+|[A-Z]|[ivxlcdm]+)(\.|\)*)|[\t]?(\u25CB|\u002A|\u25A1|\u25AD|\u25B5|\u25BF|\u2022|\u25A0|\u25B4|\u25BE|\u25C2|\u25B8|\u2713)))[\s\t]*)", RegexOptions.IgnoreCase);
                if (match.Success)
                { return true; }
            }
            return false;
        }
        private XElement StyleBasedTagging(ref XElement E0, string element, Dictionary<string, string> attribute, ref string paraTypeAttribute)
        {
            if (E0 == null) { return E0; }
            XAttribute A1 = E0.Attribute("style");
            if (A1 != null)
            {
                XElement E2 = this.StringToElement(element, E0, A1);
                if (E2 != null) E0.ReplaceWith(E2);
                if (attribute != null && attribute.Count > 0)
                {
                    foreach (KeyValuePair<string, string> kvp in attribute)
                    {
                        XAttribute att = E0.Attributes().Where(a => a.Name == kvp.Key).FirstOrDefault();
                        if (att == null)
                        { E0.Add(kvp.Value); }
                        else
                        { att.Value = kvp.Value; }
                    }
                }
                if (Regex.IsMatch(element, "^(p|abstract|answer|bibliography|bibSection|biographyInfo|block|blockFixed|caption|chemicalStructure|choice|dedication|displayedItem|entry|exerciseInstruction|exerciseParts|exerciseSection|exerciseSetup|explanation|featureFixed|field|figure|figurePart|hint|index|legalStatement|list|listItem|mathStatement|note|noteGroup|protocol|protocolMaterials|protocolRecipe|protocolSection|protocolStep|question|recipe|recipeIntro|recipeNutritionInfo|recipeTools|recipeVariation|recipeVariations|section|supportingInformation|workedSolution)$"))
                {
                    if (!string.IsNullOrEmpty(paraTypeAttribute) && element != "p")
                    {
                        XElement temp = new XElement("p", new XAttribute("type", paraTypeAttribute));
                        temp.Add(E0.Nodes());
                        E0.RemoveNodes();
                        E0.Add(temp);
                        paraTypeAttribute = string.Empty;
                    }
                    else if (!string.IsNullOrEmpty(paraTypeAttribute))
                    {
                        XAttribute att = E0.Attributes().Where(a => a.Name == "type").FirstOrDefault();
                        if (att == null)
                        { E0.Add(paraTypeAttribute); }
                        else
                        { att.Value = paraTypeAttribute; }
                        paraTypeAttribute = string.Empty;
                    }
                }
            }
            return E0;
        }

        private XElement StyleBasedGroupTagging(ref List<XElement> eles, string element, Dictionary<string, string> attribute)
        {
            if (eles != null && eles.Count > 0)
            {
                foreach (XElement E1 in eles)
                {
                    XAttribute A1 = E1.Attribute("style");
                    if (A1 != null)
                    {
                        XAttribute A2 = E1.Attribute("Spice3G");
                        if (A2 == null)
                        { E1.SetAttributeValue("Spice3G", element); }
                        else { E1.SetAttributeValue("Spice3GSub", element); }
                    }
                }
            }
            return null;
        }

        private XElement StyleBasedTaggingForChildElements(ref XElement E0, string element, Dictionary<string, string> attribute)
        {
            if (E0 == null) { return E0; }
            XAttribute A1 = E0.Attribute("style");
            if (A1 != null)
            {
                XElement E2 = this.StringToElement(element, E0, A1);
                if (E2 != null) E0.ReplaceWith(E2);
                if (attribute != null)
                {
                    foreach (KeyValuePair<string, string> kvp in attribute)
                    {
                        if (!string.IsNullOrEmpty(kvp.Key) && (kvp.Key != "spice2child") && !string.IsNullOrEmpty(kvp.Value))
                        {
                            XAttribute att = E0.Attributes().Where(a => a.Name == kvp.Key).FirstOrDefault();
                            if (att == null)
                            { E0.Add(kvp.Value); }
                            else
                            { att.Value = kvp.Value; }
                        }
                    }
                }
            }
            return E0;
        }

        private void CheckConfigurationForTagging(string styleName, ref XElement rPara, Stack<string> gElements, ref List<XElement> groupRange, Stack<string> gSubElements, ref List<XElement> groupSubRange, ref string checkPreviousStyle, ref string paraTypeAttribute)
        {

        }

        private void TaggingForGroupElements(ref List<XElement> groupRange, Stack<string> gElements)
        {
            string groupElementName = string.Empty;
            Dictionary<string, string> groupAttribute = new Dictionary<string, string>();

            if (groupRange != null && gElements.Count > 0)
            {
                while (gElements.Count > 0)
                {
                    groupElementName = gElements.Pop();

                    Match rMatch = Regex.Match(groupElementName, @"^(.*)\[(\u0040(.*)='(.*)')\]$");

                    if (rMatch.Success)
                    {
                        groupElementName = rMatch.Groups[1].Value;
                        List<string> splitAttribute = rMatch.Groups[2].Value.Split(new string[] { "and" }, StringSplitOptions.RemoveEmptyEntries).Where(s => !string.IsNullOrEmpty(s)).Select(s => s.Trim()).ToList();
                        foreach (string attribute in splitAttribute)
                        {
                            Match match = Regex.Match(attribute, "^\u0040(.*)='(.*)'$");
                            if (match.Success)
                            {
                                if (!string.IsNullOrEmpty(match.Groups[1].Value) && !string.IsNullOrEmpty(match.Groups[2].Value))
                                {
                                    if (match.Groups[1].Value == "style" && groupElementName == "list") { }
                                    else if (!groupAttribute.ContainsKey(match.Groups[1].Value))
                                    { groupAttribute.Add(match.Groups[1].Value, match.Groups[2].Value); }
                                }
                            }
                        }
                    }
                    else
                    {
                        rMatch = Regex.Match(groupElementName, @"^([^\[\u0040=\]].*)$");
                        groupElementName = rMatch.Groups[1].Value;
                        groupAttribute.Clear();
                    }
                    if (Regex.IsMatch(groupElementName, "^(feature)$"))
                    {
                        XElement E1 = groupRange.FirstOrDefault();
                        string fStyleName = this.ParaStyle(E1);
                        if (Regex.IsMatch(fStyleName, @"^(SB Head)$"))
                        {
                            if (!groupAttribute.ContainsKey("displayTitle"))
                            { groupAttribute.Add("displayTitle", "no"); }
                        }
                    }

                    if (Regex.IsMatch(groupElementName, "^(list|exercise|choiceGroup)$"))
                    { this.StyleBasedGroupTagging(ref groupRange, groupElementName, groupAttribute); }
                }
            }
        }

    }

}
