using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Xml.Linq;
using System.Xml;
using System.Xml.XPath;
using Newtonsoft.Json.Linq;
using System.Data;
using System.Globalization;
using System.IO;
using System.Net;
using System.Xml.Serialization;
using System.Runtime.Serialization;


namespace WordtoXmlconversion
{
    public static class XML_Utility
    {
        #region Common Function

        public static void TextReplace(ref XElement element, string oldChar, string newChar, bool all)
        {
            string temp = string.Empty;

            int len = 0;

            Stack<int> tSta = new Stack<int>();
            Stack<int> tLen = new Stack<int>();

            Stack<XText> nodes = new Stack<XText>();

            foreach (XText text in element.DescendantNodes().OfType<XText>())
            {
                if (string.IsNullOrEmpty(text.Value)) continue;

                temp = string.Concat(temp, text.Value);

                tSta.Push(len);
                len += text.Value.Length;
                tLen.Push(len);

                nodes.Push(text);

                int s = temp.IndexOf(oldChar);
                if (s >= 0)
                {
                    int e = s + oldChar.Length;

                    bool first = true;

                    while (nodes.Count > 0)
                    {
                        XText node = nodes.Pop();

                        int ns = tSta.Pop();
                        int ls = Math.Max(s, ns);
                        int le = Math.Min(tLen.Pop(), e) - ls;

                        if (le <= 0) break;

                        string replace = first ? newChar : string.Empty;
                        node.Value = ReplaceFirstInstance(node.Value, temp.Substring(ls, le), replace);

                        if (s >= ns) break;

                        first = false;
                    }

                    if (all) TextReplace(ref element, oldChar, newChar, all);

                    return;
                }
            }


        }
        public static string ReplaceFirstInstance(string source, string find, string replace)
        {
            int index = source.IndexOf(find);
            return index < 0 ? source : source.Substring(0, index) + replace + source.Substring(index + find.Length);
        }
        public static int ElementMerge(ref XDocument root, string path, List<XName> skipAttributes = null, List<XName> mergeAttribute = null, XNode connector = null, string regexTextConnectors = @"^[\s\u00A0\u2009]*$")
        {
            int count = 0;

            if (skipAttributes == null) skipAttributes = new List<XName>();
            if (mergeAttribute == null) mergeAttribute = new List<XName>();

            foreach (XElement element in root.XPathSelectElements(path).Reverse())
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
        public static int CleanElementIfOnlyChild(ref XDocument root, string path, Regex skip = null)
        {
            int count = 0;
            foreach (XElement element in root.XPathSelectElements(path).Reverse())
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

        public static int CleanElement(ref XDocument doc, string path, Regex skip = null)
        {
            int count = 0;
            foreach (XElement element in doc.XPathSelectElements(path).Reverse())
            {
                if (skip != null && !skip.IsMatch(element.Value)) continue;
                element.ReplaceWith(element.Nodes());
                ++count;
            }
            return count;
        }
        public static int CleanEmptyElement(ref XDocument root, string path, bool ignoreAttribute = false)
        {
            int total = 0, count = 0;

            do
            {
                count = CleanEmptyElement(root.XPathSelectElements(path), ignoreAttribute);
                total += count;
            }
            while (count != 0);

            return total;
        }
        public static bool IsEmptyElement(XNode node)
        {
            if (node != null)
            {
                if (node.NodeType == XmlNodeType.Element)
                {
                    XElement element = node as XElement;
                    if (element.IsEmpty)
                    {
                        return true;
                    }
                    else if (element.FirstNode == null)
                    {
                        return true;
                    }
                    else
                    {
                        foreach (XNode child in element.Nodes())
                        {
                            if (child.NodeType != XmlNodeType.Text)
                            {
                                return false;
                            }
                            else
                            {
                                XText text = child as XText;
                                if (!string.IsNullOrEmpty(text.Value))
                                {
                                    return false;
                                }
                            }
                        }
                        return true;
                    }
                }
            }

            return false;
        }
        public static int CleanEmptyElement(IEnumerable<XElement> elements, bool ignoreAttribute)
        {
            int occurrences = 0;

            foreach (XElement element in elements.Reverse())
            {
                if (IsEmptyElement(element) && (!element.HasAttributes || ignoreAttribute))
                {
                    element.ReplaceWith(element.Nodes());
                    ++occurrences;
                }
            }

            return occurrences;
        }
        public static int ElementCoverAbove(ref XDocument root, string path, XElement by, bool addFirst = false)
        {
            int count = 0;
            foreach (XElement element in root.XPathSelectElements(path).Reverse())
            {
                XElement temp = new XElement(by);
                if (addFirst) temp.AddFirst(element);
                else temp.Add(element);
                element.ReplaceWith(temp);
                ++count;
            }
            return count;
        }

        public static List<XElement> GetSplitedElementByGivenText(XElement xEle, string sText)
        {
            List<XElement> listSpit = new List<XElement>();
            XElement xTemp = new XElement("temp");
            bool fSpilt = false;
            if (xEle.Nodes().Count() == 1 && xEle.Nodes().First().NodeType == XmlNodeType.Text && xEle.Nodes().First().ToString().Count(x => x == sText.ToCharArray()[0]) == 1)
            {
                listSpit.Add(new XElement("temp", xEle.Nodes().First().ToString().Split(sText.ToCharArray()[0])[0].Trim()));
                listSpit.Add(new XElement("temp", xEle.Nodes().First().ToString().Split(sText.ToCharArray()[0])[1].Trim()));
            }
            else
            {
                foreach (XNode xNod in xEle.Nodes())
                {
                    if (fSpilt)
                    {
                        xTemp.Add(xNod);
                    }
                    else
                    {
                        if (xNod.NodeType == XmlNodeType.Text && (xNod.ToString() == sText))
                        {
                            listSpit.Add(xTemp);
                            fSpilt = true;
                            xTemp = new XElement("temp");
                        }
                        else
                        {
                            xTemp.Add(xNod);
                        }
                    }
                }
                if(xTemp.Value.Contains('\t'))
                {
                    listSpit.Add(new XElement("temp", xTemp.Value.Split(sText.ToCharArray()[0])[0].Trim()));
                    listSpit.Add(new XElement("temp", xTemp.Value.Split(sText.ToCharArray()[0])[1].Trim()));
                }
                if(listSpit.Count==0)
                {
                    listSpit.Add(xTemp);
                }
            }
            return listSpit;
        }
        public static void AttributeUpdate(ref XDocument root, string nodePath, XName attribute, string replace)
        {
            foreach (XElement element in root.XPathSelectElements(nodePath))
            {
                element.SetAttributeValue(attribute, replace);
            }
            
        }
        public static void AttributeRemove(ref XDocument root, string nodePath, XName name)
        {
             AttributeRename( ref root, nodePath, name, null);
           
        }
        public static void AttributeRename( ref XDocument root, string nodePath, XName oldName, XName newName)
        {
            foreach (XElement element in root.XPathSelectElements(nodePath))
            {
                XAttribute oldAttribute = element.Attribute(oldName);
                if (oldAttribute != null)
                {
                    if (newName != null)
                    {
                        XAttribute newAttribute = element.Attribute(newName);
                        if (newAttribute == null)
                        { element.Add(new XAttribute(newName, oldAttribute.Value)); }
                        else
                        { newAttribute.Value = oldAttribute.Value; }
                    }
                    oldAttribute.Remove();
                }
            }
           
        }
        public static void ElementRename( ref XDocument root, string path, XElement to, bool includeAttributes = true, Dictionary<XName, XName> mappingAttributes = null, bool retainExistingAttributes = false)
        {
            int count = 0;
            foreach (XElement element in root.XPathSelectElements(path).Reverse())
            {
                ElementRename(element, to, includeAttributes, mappingAttributes);
                ++count;
            }
            
        }
        public static void ElementRename(XElement element, XElement to, bool includeAttributes = true, Dictionary<XName, XName> mappingAttributes = null)
        {
            XElement temp = new XElement(to);
            if (mappingAttributes != null)
            {
                foreach (KeyValuePair<XName, XName> kvp in mappingAttributes)
                {
                    XAttribute att = element.Attributes().Where(a => a.Name == kvp.Key).FirstOrDefault();
                    if (att != null) temp.SetAttributeValue(kvp.Value, att.Value);
                }
            }
            else if (includeAttributes)
            {
                foreach (XAttribute attribute in element.Attributes())
                {
                    XAttribute att = temp.Attributes().Where(a => a.Name == attribute.Name).FirstOrDefault();
                    if (att == null) temp.Add(new XAttribute(attribute));
                }
            }
            temp.Add(element.Nodes());
            element.ReplaceWith(temp);
        }
        public static void ElementCoverBelow( ref XDocument root, string path, XElement by)
        {
            int count = 0;
            foreach (XElement element in root.XPathSelectElements(path).Reverse())
            {
                ElementCoverBelow(element, by);
                ++count;
            }
           
        }
        public static void ElementCoverBelow(XElement element, XElement by)
        {
            XElement temp = new XElement(by);
            temp.Add(element.Nodes());
            element.RemoveNodes();
            element.Add(temp);
        }
        public static string BuildRegularExpression(List<string> keys, bool bound = false)
        {
            if (keys == null) return string.Empty;
            else if (keys.Count <= 0) return string.Empty;

            keys.Sort((x, y) => y.Length.CompareTo(x.Length));
            List<string> newKeys = new List<string>();
            //List<string> newKeys = keys.OrderBy(x => x.Length).ToList();
            foreach (string key in keys) newKeys.Add(BuildRegularExpression(key, bound));
            return string.Join<string>("|", newKeys);
        }

        public static string BuildRegularExpression(string key, bool bound = true, bool generic = false)
        {
            key = Regex.Escape(key).Replace("]", @"\]").Replace("}", @"\}");

            string pre = string.Empty, suf = string.Empty;

            if (bound)
            {
                if (Regex.IsMatch(key, @"^\w")) pre = @"\b";
                if (Regex.IsMatch(key, @"\w$")) suf = @"\b";
            }

            if (generic)
            {
                key = Regex.Replace(key, @"\p{L}+", @"\p{L}+");
                key = Regex.Replace(key, @"\d+", @"\d+");
            }

            return string.Concat(pre, key.Replace(@"\ ", " "), suf);
        }

        public   static int ReplaceCharacterWithNode(ref XDocument root, XElement element, Dictionary<string, XNode> replace, List<XName> ignore = null)
        {
            if (replace.Count > 0)
            {
                if (ignore == null) ignore = new List<XName>();

                Regex pattern = new Regex(BuildRegularExpression(replace.Keys.ToList()));

                ReplaceCharacterWithNode(element, ref replace, ref ignore, ref pattern);
            }

            return 0;
        }

        private static int ReplaceCharacterWithNode(XElement element, ref Dictionary<string, XNode> replace, ref List<XName> ignore, ref Regex pattern)
        {
            int count = 0;

            if (!ignore.Contains(element.Name) && pattern.IsMatch(element.Value))
            {
                foreach (XNode child in element.Nodes().Reverse())
                {
                    switch (child.NodeType)
                    {
                        case XmlNodeType.Text:
                            count += ReplaceCharacterWithNode(child as XText, ref replace, ref ignore, ref pattern);
                            break;

                        case XmlNodeType.Element:
                            count += ReplaceCharacterWithNode(child as XElement, ref replace, ref ignore, ref pattern);
                            break;
                    }
                }
            }

            return count;
        }

        public static int ReplaceCharacterWithNode(XText text, ref Dictionary<string, XNode> replace, ref List<XName> ignore, ref Regex pattern)
        {
            int count = 0;

            List<XNode> nodes = new List<XNode>();

            string t = text.Value;

            while (!string.IsNullOrEmpty(t))
            {
                Match match = pattern.Match(t);

                if (!match.Success)
                {
                    nodes.Add(new XText(t));
                    break;
                }
                else if (match.Index == 0)
                {
                    nodes.Add(replace[match.Value]);
                    t = t.Substring(match.Length);
                    ++count;
                }
                else
                {
                    nodes.Add(new XText(t.Substring(0, match.Index)));
                    nodes.Add(replace[match.Value]);
                    t = t.Substring(match.Index + match.Length);
                    ++count;
                }
            }

            if (count > 0) text.ReplaceWith(nodes);

            return count;
        }
        #endregion 
        public static string CleanJunk(string str, WordtoXmlconversion.ExportXml.XmlType xmlType)
        {
            string bkUpStr = "";
            switch (xmlType)
            {
                case WordtoXmlconversion.ExportXml.XmlType.JATS_ACS:
                case WordtoXmlconversion.ExportXml.XmlType.JATS_14:
                case WordtoXmlconversion.ExportXml.XmlType.BITS_CUP:
                                                       
                    bkUpStr = str;
                    str = str.Normalize(NormalizationForm.FormC);
                    
                    //To resolve 'Greek Ano Teleia' character converted as 'Middle dot'
                    if (Regex.IsMatch(bkUpStr, "·") && Regex.IsMatch(str, "·"))
                    { str = Regex.Replace(str, "·", "·"); }
                    break;
                default:
                    {
                        str = str.Normalize(NormalizationForm.FormC);
                        // 29669 & 40875
                        str = str.Replace("\u3008", "\u2329").Replace("\u3009", "\u232A");
                    }
                    break;
            }
            str = str.Replace("\u202C", string.Empty);
            str = Regex.Replace(str, @"[\u0000-\u0008\u000B\u000C\u000E-\u001F]", string.Empty);
            str = Regex.Replace(str, @"&#x0*[0-8BCEF];", string.Empty, RegexOptions.IgnoreCase);
            str = Regex.Replace(str, @"&#x0*1[0-9A-F];", string.Empty, RegexOptions.IgnoreCase);
            return str;
        }
    }
    public static class Strings
    {
        public static List<string> unconvUnicode = new List<string>(); //204947 [Spirit: 39468]

        public static Dictionary<string, string> pairs = new Dictionary<string, string>()
            {
                { "(", ")" },
                { "[", "]" },
                { "{", "}" },
                { "'", "'" },
                { "\"", "\"" },
                { "\u00AB", "\u00BB" },
                { "\u2018", "\u2019" },
                { "\u201A", "\u201B" },
                { "\u201C", "\u201D" },
                { "\u201E", "\u201F" },
                { "\u2039", "\u203A" },
                { "\u2045", "\u2046" },
                { "\u2329", "\u232A" },
                { "\u3008", "\u3009" },
                { "\u300A", "\u300B" },
                { "\uFF08", "\uFF09" }
            };

        public static string Reverse(string text)
        {
            return new string(text.Reverse().ToArray());
        }

        public static string MaxString(string arg, int len)
        {
            if (string.IsNullOrEmpty(arg) || len <= 0 || arg.Length <= Math.Max(5, len))
            {
                return arg;
            }
            else
            {
                return string.Concat(arg.Substring(0, len - 4), "...");
            }
        }

        public static string SimpleTxt2Xml(string arg)
        {
            return arg.Replace("&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;");
        }

        public static string SimpleXml2Txt(string arg)
        {
            arg = Regex.Replace(arg, @"<(QUERY|DEL)\b[^<>]*?/>", string.Empty, RegexOptions.IgnoreCase);
            arg = Regex.Replace(arg, @"<(QUERY|DEL)\b[^<>/]*?>(.*?)</\1>", string.Empty, RegexOptions.IgnoreCase);
            arg = Regex.Replace(arg, @"<([^<>]+?)>", string.Empty, RegexOptions.IgnoreCase);
            arg = Regex.Replace(arg, @"[ \t]+\r\n", "\r\n", RegexOptions.IgnoreCase);
            arg = Regex.Replace(arg, @"\r\n[ \t]+", "\r\n", RegexOptions.IgnoreCase);
            arg = Regex.Replace(arg, @"\r\n(\r\n)+", "\r\n", RegexOptions.IgnoreCase);
            arg = Regex.Replace(arg, @"^[\r\n]+", string.Empty, RegexOptions.IgnoreCase);
            arg = Regex.Replace(arg, @"[\r\n]+$", string.Empty, RegexOptions.IgnoreCase);

            return arg.Replace("&lt;", "<").Replace("&gt;", ">").Replace("&quot;", "\"").Replace("&apos;", "'").Replace("&amp;", "&");
        }

        public static bool SpaceToEmLength(string space, out float em)
        {
            em = 0F;
            for (int j = space.Length - 1; j >= 0; j--)
            {
                if (space[j] == '\u0020') { em += 0.25F; }
                else if (space[j] == '\u00A0') { em += 0.25F; }
                else if (space[j] == '\u2002') { em += 0.5F; }
                else if (space[j] == '\u2003') { em += 1F; }
                else if (space[j] == '\u2004') { em += 0.33F; }
                else if (space[j] == '\u2005') { em += 0.25F; }
                else if (space[j] == '\u2006') { em += 0.17F; }
                else if (space[j] == '\u2007') { em += 0.15F; }
                else if (space[j] == '\u2008') { em += 0.12F; }
                else if (space[j] == '\u2009') { em += 0.12F; }
                else if (space[j] == '\u200A') { em += 0.1F; }
                else if (space[j] == '\u200B') { em += 0F; }
                else if (space[j] == '\u0009') { em += 2F; }
                else { return false; }
            }
            return true;
        }

        public static string ToSentenceCase(string text)
        {
            if (string.IsNullOrEmpty(text)) return null;
            if (text.Length == 1) return text.ToUpper();
            return text.Substring(0, 1).ToUpper() + text.Substring(1).ToLower();
        }

        public static string ToTitleCase(string text)
        {
            if (string.IsNullOrEmpty(text)) return null;
            TextInfo ti = CultureInfo.CurrentCulture.TextInfo;
            return ti.ToTitleCase(text);
        }

        public static string ToLowerCase(string text)
        {
            if (string.IsNullOrEmpty(text)) return null;

            bool allCaps = !Regex.IsMatch(text, @"\p{Ll}");

            return Regex.Replace(text, allCaps ? @"\b\p{L}{3,}\b" : @"\b\p{Lu}\p{Ll}{2,}\b", delegate (Match m) { return m.Value.ToLower(); });
        }

        public static string CleanURI(string str)
        {
            if (string.IsNullOrWhiteSpace(str)) throw new ArgumentNullException("Clean URI...");
            try
            {
                Uri uri = new Uri(str);
                return str.EndsWith("/") ? uri.AbsoluteUri : uri.AbsoluteUri.TrimEnd('/');
            }
            catch
            {
                return str;
            }
        }

        public static string CleanURLCode(string str)
        {
            if (string.IsNullOrWhiteSpace(str)) throw new ArgumentNullException("Clean URI...");
            try
            {
                str = Regex.Replace(str, @"(\s)", @"%20");
                str = Regex.Replace(str, @"(\|)", "%7C");
                str = Regex.Replace(str, @"(\uFF5E|\u223C|\u223D|\u02DC)", @"~");
                str = Regex.Replace(str, @"(\u2243)", @"%E2%89%83");
                str = Regex.Replace(str, @"(\u2329)", @"%E2%8C%A9");
                str = Regex.Replace(str, @"(\u232A)", @"%E2%8C%AA");
                str = Regex.Replace(str, @"(\u003E)", @"%3E");
                return str;
            }
            catch
            {
                return str;
            }
        }

        public static string CleanJunk(string str, WordtoXmlconversion.ExportXml.XmlType xmlType)
        {
            string bkUpStr = "";
            switch (xmlType)
            {
                case WordtoXmlconversion.ExportXml.XmlType.JATS_ACS: 
                case WordtoXmlconversion.ExportXml.XmlType.JATS_14:
                case WordtoXmlconversion.ExportXml.XmlType.BITS_CUP: 
                    bkUpStr = str;
                    str = str.Normalize(NormalizationForm.FormC);
                    //spirit 36947
                    //To resolve 'Greek Ano Teleia' character converted as 'Middle dot'
                    if (Regex.IsMatch(bkUpStr, "·") && Regex.IsMatch(str, "·"))
                    { str = Regex.Replace(str, "·", "·"); }
                    break;
                default:
                    {
                        str = str.Normalize(NormalizationForm.FormC);
                        // 29669 & 40875
                        str = str.Replace("\u3008", "\u2329").Replace("\u3009", "\u232A");
                    }
                    break;
            }

            // 44588
            str = str.Replace("\u202C", string.Empty);

            str = Regex.Replace(str, @"[\u0000-\u0008\u000B\u000C\u000E-\u001F]", string.Empty);
            str = Regex.Replace(str, @"&#x0*[0-8BCEF];", string.Empty, RegexOptions.IgnoreCase);
            str = Regex.Replace(str, @"&#x0*1[0-9A-F];", string.Empty, RegexOptions.IgnoreCase);

            return str;
        }
        public static bool GetNameYear(string bib, ref List<XElement> names, ref string year, ref string collectNames, AuthorName.Parser nameParser, DirectoryInfo dirInfo, bool truncateYear = false, WordtoXmlconversion.LinkableObject objects = null, bool matchWithBibFile = false, XElement E2 = null) 
        {
            bib = Regex.Replace(bib, @"[\r\n]+", " ").Trim();
            string name = string.Empty;
            //Match match = Regex.Match(bib, @"^(.*?),?\s+[\(]?(eds?\.?|editors?|)[\.\)]*(\s*?)[\(\[]?\b([12]\d{3}[a-z]?|in press|in print|this issue|this volume|submitted for publication|submitted|in preparation|forthcoming|under review|under revision)\b[\)\]]?", RegexOptions.IgnoreCase);
            Match match = Regex.Match(bib, string.Format(@"^(.*?),?\s+(?:[\(]?(eds?\.?|editors?)[\.\)]*|)(\s*?)[\(\[]?(?:[\(\[][12]\d{{3}}[\]\)][a-z]?\s*)?\b([12]\d{{3}}[a-z]?|{0})(?:\s*[\(\[][12]\d{{3}}[\]\)][a-z]?)?[\)\]]?", WordtoXmlconversion.SpiceBase._year), RegexOptions.IgnoreCase); //spirit 25299  commented above line
            Match matchTwo = Regex.Match(bib, string.Format(@"^(\s*?)[\(]?(?:[\(\[][12]\d{{3}}[\]\)][a-z]?\s*)?\b([12]\d{{3}}[a-z]?|{0})(?:\s*[\(\[][12]\d{{3}}[\]\)][a-z]?)?[\)]?[\.\s]*(.*?)$", WordtoXmlconversion.SpiceBase._year), RegexOptions.IgnoreCase);
            Match match3 = null;

            string Strbib = "";
            string Strbib1 = "";
            if (E2 != null)
            {
                match3 = Regex.Match(E2.ToString(), "^(.*?)<Emphasis Type=\"Italic\">", RegexOptions.IgnoreCase);
                Match mUNstr1 = Regex.Match(E2.ToString(), @"<BibUnstructured>((?:(?!(?:\d{4}|</?BibUnstructured>|<\w+>)).)+)");
                Match teststr = null;
                if (match3.Success && mUNstr1.Success)
                {
                    Strbib = match3.Value;
                    Strbib1 = mUNstr1.Value.Trim();
                    Strbib1 = Regex.Replace(Strbib1, "<BibUnstructured>", "");
                    Strbib = Regex.Replace(Strbib, "<Emphasis Type=\"Italic\">", "");
                    Strbib = Regex.Replace(Strbib, "<BibUnstructured>", "");
                    if (Regex.IsMatch(Strbib, Strbib1))
                    {
                        Strbib = Strbib1;
                    }
                }
            }


            //Match mUNstr1 = Regex.Match(EUnstr, @"<BibUnstructured>((?:(?!(?:\d{4}|</?BibUnstructured>|<\w+>)).)+)");
            //if (mUnstr.Success && mUNstr1.Success)
            //{
            //    EUnstr = mUnstr.Value;
            //    EUnstr1 = mUNstr1.Value.Trim();
            //    EUnstr1 = Regex.Replace(EUnstr, "<Emphasis Type=\"Italic\">", "");
            //    EUnstr = Regex.Replace(EUnstr, "<Emphasis Type=\"Italic\">", "");
            //    EUnstr = Regex.Replace(EUnstr, "<BibUnstructured>", "");
            //}

            //string Strbib = "";
            //if(EUnstr != null) Strbib = bib;

            #region 36808
            if (objects != null)
            {
                XElement elements = objects._elements.LastOrDefault();
                string sName = string.Empty, fName = string.Empty, prefix = string.Empty, particle = string.Empty;

                foreach (XElement E0 in objects._elements) //spirit 43826 
                {
                    names.Add(E0);
                }

                #region spirit 48891
                if (matchWithBibFile)
                {
                    foreach (XAttribute att in elements.Attributes())
                    {
                        switch (att.Name.LocalName)
                        {
                            case "fnm": fName = att.Value; break;
                            case "snm": sName = att.Value; break;
                            case "pre": prefix = att.Value; break;
                            case "par": particle = att.Value; break;
                        }
                    }

                    Regex cName = new Regex(string.Format(string.IsNullOrWhiteSpace(fName) ? @"({1})" : @"\b(((?:{0} )?{1}[,\.]? {2}[\.,]?(?: {4})?)|((?:{0} )?{1}[,\.]? {3}[,\.]?(?: {4})?)|((?:{0} ?{2}[,\.]? {1}[,\.]?(?: {4})?))|((?:{0} )?{3}[,\.]? {2}[\.,]?(?: {4})?))", WordtoXmlconversion.RegularExpressions.BuildRegularExpression(prefix), WordtoXmlconversion.RegularExpressions.BuildRegularExpression(sName, true),WordtoXmlconversion.RegularExpressions.BuildRegularExpression(fName), WordtoXmlconversion.RegularExpressions.BuildRegularExpression(WordtoXmlconversion.Strings.AbbreviateToInitials(fName)), WordtoXmlconversion.RegularExpressions.BuildRegularExpression(particle)), RegexOptions.IgnoreCase);

                    string str = string.Empty;
                    Match match1 = cName.Match(bib);
                    if (match1.Success)
                    {
                        int po = bib.IndexOf(match1.Value);
                        if (po >= 0)
                        {
                            str = bib.Substring(0, po + match1.Length);
                        }
                    }

                    if (!Regex.IsMatch(match.Groups[1].Value, string.Format(@"(({0})([\.,:;\s])*)$", str))) collectNames = name = str;
                }
                #endregion

                //foreach (XAttribute att in elements.Attributes())
                //{
                //    switch (att.Name.LocalName)
                //    {
                //        case "fnm": fName = att.Value; break;
                //        case "snm": sName = att.Value; break;
                //        case "pre": prefix = att.Value; break;
                //        case "par": particle = att.Value; break;
                //    }
                //}

                //Regex cName = new Regex(string.Format(string.IsNullOrWhiteSpace(fName) ? @"({1})" : @"\b(((?:{0} )?{1}[,\.]? {2}[\.,]?(?: {4})?)|((?:{0} )?{1}[,\.]? {3}[,\.]?(?: {4})?)|((?:{0} ?{2}[,\.]? {1}[,\.]?(?: {4})?))|((?:{0} )?{3}[,\.]? {2}[\.,]?(?: {4})?))", Spice3G.Utilities.RegularExpressions.BuildRegularExpression(prefix), Spice3G.Utilities.RegularExpressions.BuildRegularExpression(sName, true), Spice3G.Utilities.RegularExpressions.BuildRegularExpression(fName), Spice3G.Utilities.RegularExpressions.BuildRegularExpression(Spice3G.Utilities.Strings.AbbreviateToInitials(fName)), Spice3G.Utilities.RegularExpressions.BuildRegularExpression(particle)), RegexOptions.IgnoreCase);

                //string str = string.Empty;
                //Match match1 = cName.Match(bib);
                //if (match1.Success)
                //{
                //    int po = bib.IndexOf(match1.Value);
                //    if (po >= 0)
                //    {
                //        str = bib.Substring(0, po + match1.Length);
                //    }
                //}

                //if (!Regex.IsMatch(match.Groups[1].Value, string.Format(@"(({0})([\.,:;\s])*)$", str))) collectNames = name = str;
                year = objects._number;
            }
            #endregion



            if (match.Success && !matchTwo.Success && match3 != null && !string.IsNullOrEmpty(Strbib))
            {
                if (string.IsNullOrWhiteSpace(collectNames))
                { collectNames = name = Strbib; }

                #region spirit 32763 :: Exclude year suffix
                if (truncateYear)
                {
                    Match match1 = Regex.Match(year, @"^(\d{4}|in press|n\.d\.)([\-]?[a-z]{1,2})$", RegexOptions.IgnoreCase);
                    if (match1.Success)
                    { year = match1.Groups[1].Value; }
                }
                #endregion


                if (names.Count > 0)
                {
                    return true;
                }

                bib = name;

                while (bib != null)
                {
                    if ((bib.StartsWith(" ")) || (bib.StartsWith(",")) || (bib.StartsWith(";")) || (bib.StartsWith(".")) || (bib.StartsWith(":")))
                        bib = bib.Substring(1);
                    else if ((bib.EndsWith(" ")) || (bib.EndsWith(",")) || (bib.EndsWith(";")) || (bib.EndsWith(":")))
                        bib = bib.Substring(0, bib.Length - 1);
                    else
                        break;
                }

                if (bib != string.Empty && bib != null)
                {
                    XElement auName = XElement.Parse(string.Format("<contrib>{0}</contrib>", WordtoXmlconversion.Strings.IdentifyNameParts(bib.Replace("<", "&lt;").Replace(">", "&gt;"), false).Replace("&", "&amp;"))); //	29316 replace < , > added

                    if (auName.Elements().Count() == 0)
                    {
                        auName = XElement.Parse(string.Format("<contrib><name><surname>{0}</surname></name></contrib>", bib.Trim(new char[] { ',', ' ', '.' }).Replace("&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").TrimStart(' ', '\u0022', '\u201C').TrimEnd(' ', '\u0022', '\u201D', '.'))); //spirit 21680 trim added //	29316 replace < , > added
                    }

                    foreach (XElement E1 in auName.Elements())
                    {
                        string fnm = string.Empty, pre = string.Empty, snm = string.Empty, par = string.Empty;
                        switch (E1.Name.LocalName)
                        {
                            case "name":
                                foreach (XElement cNode in E1.Elements())
                                {
                                    if (!string.IsNullOrWhiteSpace(cNode.Value))
                                    {
                                        switch (cNode.Name.LocalName)
                                        {
                                            case "familyName":
                                            case "surname": snm = cNode.Value.Trim(' ', ',').TrimStart('\u0022', '\u201C').TrimEnd('\u0022', '\u201D', '.'); break;
                                            case "givenNames":
                                            case "given-names": fnm = cNode.Value.Trim(' ', ','); break;
                                            case "Particle":
                                            case "particle": par = cNode.Value.Trim(' ', ','); break;
                                            case "Prefix":
                                            case "prefix": pre = cNode.Value.Trim(' ', ','); break;

                                        }
                                    }
                                }
                                break;

                            case "etal": snm = "et al"; break;
                        }

                        if (!string.IsNullOrWhiteSpace(snm)) names.Add(new XElement("name", new XAttribute("fnm", fnm), new XAttribute("pre", pre), new XAttribute("snm", snm), new XAttribute("par", par)));
                    }

                    if (names.Count == 0) return false;
                    return true;
                }
            }

            if (match.Success)
            {
                if (string.IsNullOrWhiteSpace(collectNames))
                { collectNames = name = match.Groups[1].Value; }
                if (string.IsNullOrEmpty(year)) year = match.Groups[4].Value;

                #region spirit 32763 :: Exclude year suffix
                if (truncateYear)
                {
                    Match match1 = Regex.Match(year, @"^(\d{4}|in press|n\.d\.)([\-]?[a-z]{1,2})$", RegexOptions.IgnoreCase);
                    if (match1.Success)
                    { year = match1.Groups[1].Value; }
                }
                #endregion


                if (names.Count > 0)
                {
                    return true;
                }

                bib = name;

                while (bib != null)
                {
                    if ((bib.StartsWith(" ")) || (bib.StartsWith(",")) || (bib.StartsWith(";")) || (bib.StartsWith(".")) || (bib.StartsWith(":")))
                        bib = bib.Substring(1);
                    else if ((bib.EndsWith(" ")) || (bib.EndsWith(",")) || (bib.EndsWith(";")) || (bib.EndsWith(":")))
                        bib = bib.Substring(0, bib.Length - 1);
                    else
                        break;
                }

                if (bib != string.Empty && bib != null)
                {
                    XElement auName = XElement.Parse(string.Format("<contrib>{0}</contrib>", WordtoXmlconversion.Strings.IdentifyNameParts(bib.Replace("<", "&lt;").Replace(">", "&gt;"), false).Replace("&", "&amp;"))); //	29316 replace < , > added

                    //if (auName.Elements().Count() == 0 && !matchTwo.Success)
                    //{
                    //    if (nameParser != null)
                    //    {
                    //        try
                    //        {
                    //            List<AuthorName.Name> parseNames = nameParser.CheckName(bib, dirInfo);
                    //            if (parseNames.Count > 0)
                    //            {
                    //                auName = new XElement("contrib");
                    //                foreach (AuthorName.Name n in parseNames)
                    //                {
                    //                    XElement aName = new XElement("name");
                    //                    if (!string.IsNullOrEmpty(n.FamilyName)) aName.Add(new XElement("surname", n.FamilyName));
                    //                    if (!string.IsNullOrEmpty(n.GivenName)) aName.Add(new XElement("given-names", n.GivenName));
                    //                    if (!string.IsNullOrEmpty(n.Suffix)) aName.Add(new XElement("suffix", n.Suffix));
                    //                    if (!string.IsNullOrEmpty(n.Prefix)) aName.Add(new XElement("prefix", n.Prefix));

                    //                    if (aName.Elements().Count() > 0) auName.Add(aName);
                    //                }
                    //            }
                    //        }
                    //        catch { }
                    //    }
                    //}

                    if (auName.Elements().Count() == 0)
                    {
                        auName = XElement.Parse(string.Format("<contrib><name><surname>{0}</surname></name></contrib>", bib.Trim(new char[] { ',', ' ', '.' }).Replace("&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").TrimStart(' ', '\u0022', '\u201C').TrimEnd(' ', '\u0022', '\u201D', '.'))); //spirit 21680 trim added //	29316 replace < , > added
                    }

                    foreach (XElement E1 in auName.Elements())
                    {
                        string fnm = string.Empty, pre = string.Empty, snm = string.Empty, par = string.Empty;
                        switch (E1.Name.LocalName)
                        {
                            case "name":
                                foreach (XElement cNode in E1.Elements())
                                {
                                    if (!string.IsNullOrWhiteSpace(cNode.Value))
                                    {
                                        switch (cNode.Name.LocalName)
                                        {
                                            case "familyName":
                                            case "surname": snm = cNode.Value.Trim(' ', ',').TrimStart('\u0022', '\u201C').TrimEnd('\u0022', '\u201D', '.'); break;
                                            case "givenNames":
                                            case "given-names": fnm = cNode.Value.Trim(' ', ','); break;
                                            case "Particle":
                                            case "particle": par = cNode.Value.Trim(' ', ','); break;
                                            case "Prefix":
                                            case "prefix": pre = cNode.Value.Trim(' ', ','); break;

                                        }
                                    }
                                }
                                break;

                            case "etal": snm = "et al"; break;
                        }

                        if (!string.IsNullOrWhiteSpace(snm)) names.Add(new XElement("name", new XAttribute("fnm", fnm), new XAttribute("pre", pre), new XAttribute("snm", snm), new XAttribute("par", par)));
                    }

                    if (names.Count == 0) return false;
                    return true;
                }
            }
            else
            {
                if (matchTwo.Success)
                {
                    if (string.IsNullOrEmpty(year))
                    {
                        year = matchTwo.Groups[2].Value;
                    }
                    names.Add(new XElement("name", new XAttribute("snm", bib)));
                    return true;
                }
            }

            return false;
        }
        public static List<WordtoXmlconversion.LinkableObject> DeSerializationCitation(string filename)
        {
            try
            {
                string file = Path.Combine(Path.GetDirectoryName(filename), Path.GetFileName(filename).Replace(".xml", ".bibs"));
                if (File.Exists(file))
                {
                    using (Stream stream = File.Open(file, FileMode.Open))
                    {
                        XmlSerializer serializer = new XmlSerializer(typeof(List<WordtoXmlconversion.LinkableObject>));

                        List<WordtoXmlconversion.LinkableObject> names = (List<WordtoXmlconversion.LinkableObject>)serializer.Deserialize(stream);
                        return names;
                    }
                }
                return null;
            }
            catch { }
            return null;
        }

        public static string CleanCombiningAccent(string str, string tagFormat, string charFormat)
        {
            foreach (Match M1 in Regex.Matches(str, @">([^<>]+?)<", RegexOptions.RightToLeft))
            {
                foreach (Match M2 in Regex.Matches(M1.Groups[1].Value, @"\p{L}([\u0300-\u036F])", RegexOptions.RightToLeft))
                {
                    string e0 = string.Empty;
                    foreach (char c0 in M2.Value)
                    {
                        e0 += string.Format(charFormat, Convert.ToUInt32(c0));
                    }
                    int si = M1.Groups[1].Index + M2.Index, le = M2.Length;
                    str = str.Substring(0, si) + string.Format(tagFormat, e0) + str.Substring(si + le);
                }
            }

            return str;
        }

        public static string PredefinedEntities(string str, bool hex, WordtoXmlconversion.ExportXml.XmlType xmlType = WordtoXmlconversion.ExportXml.XmlType.HTML5)
        {
            str = Strings.CleanJunk(str, xmlType);

            if (hex)
            { return str.Replace("&quot;", "&#x0022;").Replace("&amp;", "&#x0026;").Replace("&apos;", "&#x0027;").Replace("&lt;", "&#x003C;").Replace("&gt;", "&#x003E;"); }
            else
            { return str.Replace("&quot;", "&#34;").Replace("&amp;", "&#38;").Replace("&apos;", "&#39;").Replace("&lt;", "&#60;").Replace("&gt;", "&#62;"); }
        }

        public static List<int> StringToInt(string stringValue)
        {
            List<int> intValue = new List<int>();

            if (!string.IsNullOrEmpty(stringValue))
            {
                TextElementEnumerator charEnum = StringInfo.GetTextElementEnumerator(stringValue);
                while (charEnum.MoveNext())
                {
                    string text = charEnum.GetTextElement();
                    for (int i = 0; i < text.Length; ++i)
                    {
                        int value = char.ConvertToUtf32(text, i);
                        intValue.Add(value);
                        if (value > ushort.MaxValue) ++i;
                    }
                }
            }

            return intValue;
        }

        public static string UTF8toHEX(string str, string text = null, string attrib = null, WordtoXmlconversion.ExportXml.XmlType xmlType = WordtoXmlconversion.ExportXml.XmlType.HTML5)
        {
            str = Strings.CleanJunk(str, xmlType);

            if (!string.IsNullOrEmpty(text))
            {
                foreach (Match M1 in Regex.Matches(str, @">([^<>]+?)<", RegexOptions.RightToLeft))
                {
                    foreach (Match M2 in Regex.Matches(M1.Groups[1].Value, text, RegexOptions.RightToLeft))
                    {
                        string e0 = string.Empty;
                        char[] chars = M2.Value.ToCharArray();
                        foreach (char c0 in chars)
                        {
                            e0 += string.Format("&#x{0:X4};", Convert.ToUInt32(c0));
                        }
                        int si = M1.Groups[1].Index + M2.Index, le = M2.Length;
                        str = str.Substring(0, si) + e0 + str.Substring(si + le);
                    }
                }
            }

            if (!string.IsNullOrEmpty(attrib))
            {
                foreach (Match M1 in Regex.Matches(str, @"<(?:\w+:|)\w+ ([^<>]+?)>", RegexOptions.RightToLeft))
                {
                    string s0 = M1.Groups[1].Value;
                    foreach (Match M2 in Regex.Matches(s0, @"\b\w+=""([^<>""]+?)""", RegexOptions.RightToLeft))
                    {
                        foreach (Match M3 in Regex.Matches(M2.Groups[1].Value, attrib, RegexOptions.RightToLeft))
                        {
                            string e0 = string.Empty;
                            foreach (char c0 in M3.Value)
                            {
                                e0 += string.Format("&#x{0:X4};", Convert.ToUInt32(c0));
                            }
                            int si = M2.Groups[1].Index + M3.Index, le = M3.Length;
                            s0 = s0.Substring(0, si) + e0 + s0.Substring(si + le);
                        }
                    }
                    if (!string.Equals(s0, M1.Groups[1].Value))
                    {
                        int si = M1.Groups[1].Index, le = M1.Groups[1].Length;
                        str = str.Substring(0, si) + s0 + str.Substring(si + le);
                    }
                }
            }
            //nivetha - convert bullet to &#xF0B7;
            return Regex.Replace(str, @"[^\t\r\n \u0021-\u007E]+", delegate (Match m) //[^\t\r\n \u0021-\u002C\u002E-\u007E]
            {
                try
                {
                    StringBuilder sb = new StringBuilder();
                    foreach (int i in Strings.StringToInt(m.Value))
                        sb.AppendFormat("&#x{0:X4};", i);
                    return sb.ToString();
                }
                catch
                {
                    return m.Value;
                }
            });
        }

        public static string UTF8toDEC(string str, string text = null, string attrib = null, WordtoXmlconversion.ExportXml.XmlType xmlType = WordtoXmlconversion.ExportXml.XmlType.HTML5)
        {
            str = Strings.CleanJunk(str, xmlType);

            if (!string.IsNullOrEmpty(text))
            {
                foreach (Match M1 in Regex.Matches(str, @">([^<>]+?)<", RegexOptions.RightToLeft))
                {
                    foreach (Match M2 in Regex.Matches(M1.Groups[1].Value, text, RegexOptions.RightToLeft))
                    {
                        string e0 = string.Empty;
                        foreach (char c0 in M2.Value)
                        {
                            e0 += string.Format("&#x{0};", Convert.ToUInt32(c0));
                        }
                        int si = M1.Groups[1].Index + M2.Index, le = M2.Length;
                        str = str.Substring(0, si) + e0 + str.Substring(si + le);
                    }
                }
            }

            if (!string.IsNullOrEmpty(attrib))
            {
                foreach (Match M1 in Regex.Matches(str, @"<(?:\w+:|)\w+ ([^<>]+?)>", RegexOptions.RightToLeft))
                {
                    string s0 = M1.Groups[1].Value;
                    foreach (Match M2 in Regex.Matches(s0, @"\b\w+=""([^<>""]+?)""", RegexOptions.RightToLeft))
                    {
                        foreach (Match M3 in Regex.Matches(M2.Groups[1].Value, attrib, RegexOptions.RightToLeft))
                        {
                            string e0 = string.Empty;
                            foreach (char c0 in M3.Value)
                            {
                                e0 += string.Format("&#x{0};", Convert.ToUInt32(c0));
                            }
                            int si = M2.Groups[1].Index + M3.Index, le = M3.Length;
                            s0 = s0.Substring(0, si) + e0 + s0.Substring(si + le);
                        }
                    }
                    if (!string.Equals(s0, M1.Groups[1].Value))
                    {
                        int si = M1.Groups[1].Index, le = M1.Groups[1].Length;
                        str = str.Substring(0, si) + s0 + str.Substring(si + le);
                    }
                }
            }

            return Regex.Replace(str, @"[^\t\r\n \u0021-\u007E]+", delegate (Match m)
            {
                try
                {
                    StringBuilder sb = new StringBuilder();
                    foreach (int i in Strings.StringToInt(m.Value)) sb.AppendFormat("&#x{0};", i);
                    return sb.ToString();
                }
                catch
                {
                    return m.Value;
                }
            });
        }

        public static void HtmlEntityToUnicode(ref string str, bool hex)
        {
            Dictionary<string, string> entity = new Dictionary<string, string>();

            #region ENTITY
            entity.Add("&nbsp;", char.ConvertFromUtf32(0x000A0));
            entity.Add("&NonBreakingSpace;", char.ConvertFromUtf32(0x000A0));
            entity.Add("&iexcl;", char.ConvertFromUtf32(0x000A1));
            entity.Add("&cent;", char.ConvertFromUtf32(0x000A2));
            entity.Add("&pound;", char.ConvertFromUtf32(0x000A3));
            entity.Add("&curren;", char.ConvertFromUtf32(0x000A4));
            entity.Add("&yen;", char.ConvertFromUtf32(0x000A5));
            entity.Add("&brvbar;", char.ConvertFromUtf32(0x000A6));
            entity.Add("&sect;", char.ConvertFromUtf32(0x000A7));
            entity.Add("&Dot;", char.ConvertFromUtf32(0x000A8));
            entity.Add("&uml;", char.ConvertFromUtf32(0x000A8));
            entity.Add("&die;", char.ConvertFromUtf32(0x000A8));
            entity.Add("&DoubleDot;", char.ConvertFromUtf32(0x000A8));
            entity.Add("&copy;", char.ConvertFromUtf32(0x000A9));
            entity.Add("&COPY;", char.ConvertFromUtf32(0x000A9));
            entity.Add("&ordf;", char.ConvertFromUtf32(0x000AA));
            entity.Add("&laquo;", char.ConvertFromUtf32(0x000AB));
            entity.Add("&not;", char.ConvertFromUtf32(0x000AC));
            entity.Add("&shy;", char.ConvertFromUtf32(0x000AD));
            entity.Add("&reg;", char.ConvertFromUtf32(0x000AE));
            entity.Add("&circledR;", char.ConvertFromUtf32(0x000AE));
            entity.Add("&REG;", char.ConvertFromUtf32(0x000AE));
            entity.Add("&macr;", char.ConvertFromUtf32(0x000AF));
            entity.Add("&strns;", char.ConvertFromUtf32(0x000AF));
            entity.Add("&deg;", char.ConvertFromUtf32(0x000B0));
            entity.Add("&pm;", char.ConvertFromUtf32(0x000B1));
            entity.Add("&plusmn;", char.ConvertFromUtf32(0x000B1));
            entity.Add("&PlusMinus;", char.ConvertFromUtf32(0x000B1));
            entity.Add("&sup2;", char.ConvertFromUtf32(0x000B2));
            entity.Add("&sup3;", char.ConvertFromUtf32(0x000B3));
            entity.Add("&acute;", char.ConvertFromUtf32(0x000B4));
            entity.Add("&DiacriticalAcute;", char.ConvertFromUtf32(0x000B4));
            entity.Add("&micro;", char.ConvertFromUtf32(0x000B5));
            entity.Add("&middot;", char.ConvertFromUtf32(0x000B7));
            entity.Add("&CenterDot;", char.ConvertFromUtf32(0x000B7));
            entity.Add("&centerdot;", char.ConvertFromUtf32(0x000B7));
            entity.Add("&para;", char.ConvertFromUtf32(0x000B6));
            entity.Add("&cedil;", char.ConvertFromUtf32(0x000B8));
            entity.Add("&Cedilla;", char.ConvertFromUtf32(0x000B8));
            entity.Add("&sup1;", char.ConvertFromUtf32(0x000B9));
            entity.Add("&ordm;", char.ConvertFromUtf32(0x000BA));
            entity.Add("&raquo;", char.ConvertFromUtf32(0x000BB));
            entity.Add("&frac14;", char.ConvertFromUtf32(0x000BC));
            entity.Add("&frac12;", char.ConvertFromUtf32(0x000BD));
            entity.Add("&half;", char.ConvertFromUtf32(0x000BD));
            entity.Add("&frac34;", char.ConvertFromUtf32(0x000BE));
            entity.Add("&iquest;", char.ConvertFromUtf32(0x000BF));
            entity.Add("&Agrave;", char.ConvertFromUtf32(0x000C0));
            entity.Add("&Aacute;", char.ConvertFromUtf32(0x000C1));
            entity.Add("&Acirc;", char.ConvertFromUtf32(0x000C2));
            entity.Add("&Atilde;", char.ConvertFromUtf32(0x000C3));
            entity.Add("&Auml;", char.ConvertFromUtf32(0x000C4));
            entity.Add("&angst;", char.ConvertFromUtf32(0x000C5));
            entity.Add("&Aring;", char.ConvertFromUtf32(0x000C5));
            entity.Add("&AElig;", char.ConvertFromUtf32(0x000C6));
            entity.Add("&Ccedil;", char.ConvertFromUtf32(0x000C7));
            entity.Add("&Egrave;", char.ConvertFromUtf32(0x000C8));
            entity.Add("&Eacute;", char.ConvertFromUtf32(0x000C9));
            entity.Add("&Ecirc;", char.ConvertFromUtf32(0x000CA));
            entity.Add("&Euml;", char.ConvertFromUtf32(0x000CB));
            entity.Add("&Igrave;", char.ConvertFromUtf32(0x000CC));
            entity.Add("&Iacute;", char.ConvertFromUtf32(0x000CD));
            entity.Add("&Icirc;", char.ConvertFromUtf32(0x000CE));
            entity.Add("&Iuml;", char.ConvertFromUtf32(0x000CF));
            entity.Add("&ETH;", char.ConvertFromUtf32(0x000D0));
            entity.Add("&Ntilde;", char.ConvertFromUtf32(0x000D1));
            entity.Add("&Ograve;", char.ConvertFromUtf32(0x000D2));
            entity.Add("&Oacute;", char.ConvertFromUtf32(0x000D3));
            entity.Add("&Ocirc;", char.ConvertFromUtf32(0x000D4));
            entity.Add("&Otilde;", char.ConvertFromUtf32(0x000D5));
            entity.Add("&Ouml;", char.ConvertFromUtf32(0x000D6));
            entity.Add("&times;", char.ConvertFromUtf32(0x000D7));
            entity.Add("&Oslash;", char.ConvertFromUtf32(0x000D8));
            entity.Add("&Ugrave;", char.ConvertFromUtf32(0x000D9));
            entity.Add("&Uacute;", char.ConvertFromUtf32(0x000DA));
            entity.Add("&Ucirc;", char.ConvertFromUtf32(0x000DB));
            entity.Add("&Uuml;", char.ConvertFromUtf32(0x000DC));
            entity.Add("&Yacute;", char.ConvertFromUtf32(0x000DD));
            entity.Add("&THORN;", char.ConvertFromUtf32(0x000DE));
            entity.Add("&szlig;", char.ConvertFromUtf32(0x000DF));
            entity.Add("&agrave;", char.ConvertFromUtf32(0x000E0));
            entity.Add("&aacute;", char.ConvertFromUtf32(0x000E1));
            entity.Add("&acirc;", char.ConvertFromUtf32(0x000E2));
            entity.Add("&atilde;", char.ConvertFromUtf32(0x000E3));
            entity.Add("&auml;", char.ConvertFromUtf32(0x000E4));
            entity.Add("&aring;", char.ConvertFromUtf32(0x000E5));
            entity.Add("&aelig;", char.ConvertFromUtf32(0x000E6));
            entity.Add("&ccedil;", char.ConvertFromUtf32(0x000E7));
            entity.Add("&egrave;", char.ConvertFromUtf32(0x000E8));
            entity.Add("&eacute;", char.ConvertFromUtf32(0x000E9));
            entity.Add("&ecirc;", char.ConvertFromUtf32(0x000EA));
            entity.Add("&euml;", char.ConvertFromUtf32(0x000EB));
            entity.Add("&igrave;", char.ConvertFromUtf32(0x000EC));
            entity.Add("&iacute;", char.ConvertFromUtf32(0x000ED));
            entity.Add("&icirc;", char.ConvertFromUtf32(0x000EE));
            entity.Add("&iuml;", char.ConvertFromUtf32(0x000EF));
            entity.Add("&eth;", char.ConvertFromUtf32(0x000F0));
            entity.Add("&ntilde;", char.ConvertFromUtf32(0x000F1));
            entity.Add("&ograve;", char.ConvertFromUtf32(0x000F2));
            entity.Add("&oacute;", char.ConvertFromUtf32(0x000F3));
            entity.Add("&ocirc;", char.ConvertFromUtf32(0x000F4));
            entity.Add("&otilde;", char.ConvertFromUtf32(0x000F5));
            entity.Add("&ouml;", char.ConvertFromUtf32(0x000F6));
            entity.Add("&div;", char.ConvertFromUtf32(0x000F7));
            entity.Add("&divide;", char.ConvertFromUtf32(0x000F7));
            entity.Add("&oslash;", char.ConvertFromUtf32(0x000F8));
            entity.Add("&ugrave;", char.ConvertFromUtf32(0x000F9));
            entity.Add("&uacute;", char.ConvertFromUtf32(0x000FA));
            entity.Add("&ucirc;", char.ConvertFromUtf32(0x000FB));
            entity.Add("&uuml;", char.ConvertFromUtf32(0x000FC));
            entity.Add("&yacute;", char.ConvertFromUtf32(0x000FD));
            entity.Add("&thorn;", char.ConvertFromUtf32(0x000FE));
            entity.Add("&yuml;", char.ConvertFromUtf32(0x000FF));
            entity.Add("&Amacr;", char.ConvertFromUtf32(0x00100));
            entity.Add("&amacr;", char.ConvertFromUtf32(0x00101));
            entity.Add("&Abreve;", char.ConvertFromUtf32(0x00102));
            entity.Add("&abreve;", char.ConvertFromUtf32(0x00103));
            entity.Add("&Aogon;", char.ConvertFromUtf32(0x00104));
            entity.Add("&aogon;", char.ConvertFromUtf32(0x00105));
            entity.Add("&Cacute;", char.ConvertFromUtf32(0x00106));
            entity.Add("&cacute;", char.ConvertFromUtf32(0x00107));
            entity.Add("&Ccirc;", char.ConvertFromUtf32(0x00108));
            entity.Add("&ccirc;", char.ConvertFromUtf32(0x00109));
            entity.Add("&Cdot;", char.ConvertFromUtf32(0x0010A));
            entity.Add("&cdot;", char.ConvertFromUtf32(0x0010B));
            entity.Add("&Ccaron;", char.ConvertFromUtf32(0x0010C));
            entity.Add("&ccaron;", char.ConvertFromUtf32(0x0010D));
            entity.Add("&Dcaron;", char.ConvertFromUtf32(0x0010E));
            entity.Add("&dcaron;", char.ConvertFromUtf32(0x0010F));
            entity.Add("&Dstrok;", char.ConvertFromUtf32(0x00110));
            entity.Add("&dstrok;", char.ConvertFromUtf32(0x00111));
            entity.Add("&Emacr;", char.ConvertFromUtf32(0x00112));
            entity.Add("&emacr;", char.ConvertFromUtf32(0x00113));
            entity.Add("&Edot;", char.ConvertFromUtf32(0x00116));
            entity.Add("&edot;", char.ConvertFromUtf32(0x00117));
            entity.Add("&Eogon;", char.ConvertFromUtf32(0x00118));
            entity.Add("&eogon;", char.ConvertFromUtf32(0x00119));
            entity.Add("&Ecaron;", char.ConvertFromUtf32(0x0011A));
            entity.Add("&ecaron;", char.ConvertFromUtf32(0x0011B));
            entity.Add("&Gcirc;", char.ConvertFromUtf32(0x0011C));
            entity.Add("&gcirc;", char.ConvertFromUtf32(0x0011D));
            entity.Add("&Gbreve;", char.ConvertFromUtf32(0x0011E));
            entity.Add("&gbreve;", char.ConvertFromUtf32(0x0011F));
            entity.Add("&Gdot;", char.ConvertFromUtf32(0x00120));
            entity.Add("&gdot;", char.ConvertFromUtf32(0x00121));
            entity.Add("&Gcedil;", char.ConvertFromUtf32(0x00122));
            entity.Add("&Hcirc;", char.ConvertFromUtf32(0x00124));
            entity.Add("&hcirc;", char.ConvertFromUtf32(0x00125));
            entity.Add("&Hstrok;", char.ConvertFromUtf32(0x00126));
            entity.Add("&hstrok;", char.ConvertFromUtf32(0x00127));
            entity.Add("&Itilde;", char.ConvertFromUtf32(0x00128));
            entity.Add("&itilde;", char.ConvertFromUtf32(0x00129));
            entity.Add("&Imacr;", char.ConvertFromUtf32(0x0012A));
            entity.Add("&imacr;", char.ConvertFromUtf32(0x0012B));
            entity.Add("&Iogon;", char.ConvertFromUtf32(0x0012E));
            entity.Add("&iogon;", char.ConvertFromUtf32(0x0012F));
            entity.Add("&Idot;", char.ConvertFromUtf32(0x00130));
            entity.Add("&imath;", char.ConvertFromUtf32(0x00131));
            entity.Add("&inodot;", char.ConvertFromUtf32(0x00131));
            entity.Add("&IJlig;", char.ConvertFromUtf32(0x00132));
            entity.Add("&ijlig;", char.ConvertFromUtf32(0x00133));
            entity.Add("&Jcirc;", char.ConvertFromUtf32(0x00134));
            entity.Add("&jcirc;", char.ConvertFromUtf32(0x00135));
            entity.Add("&Kcedil;", char.ConvertFromUtf32(0x00136));
            entity.Add("&kcedil;", char.ConvertFromUtf32(0x00137));
            entity.Add("&kgreen;", char.ConvertFromUtf32(0x00138));
            entity.Add("&Lacute;", char.ConvertFromUtf32(0x00139));
            entity.Add("&lacute;", char.ConvertFromUtf32(0x0013A));
            entity.Add("&Lcedil;", char.ConvertFromUtf32(0x0013B));
            entity.Add("&lcedil;", char.ConvertFromUtf32(0x0013C));
            entity.Add("&Lcaron;", char.ConvertFromUtf32(0x0013D));
            entity.Add("&lcaron;", char.ConvertFromUtf32(0x0013E));
            entity.Add("&Lmidot;", char.ConvertFromUtf32(0x0013F));
            entity.Add("&lmidot;", char.ConvertFromUtf32(0x00140));
            entity.Add("&Lstrok;", char.ConvertFromUtf32(0x00141));
            entity.Add("&lstrok;", char.ConvertFromUtf32(0x00142));
            entity.Add("&Nacute;", char.ConvertFromUtf32(0x00143));
            entity.Add("&nacute;", char.ConvertFromUtf32(0x00144));
            entity.Add("&Ncedil;", char.ConvertFromUtf32(0x00145));
            entity.Add("&ncedil;", char.ConvertFromUtf32(0x00146));
            entity.Add("&Ncaron;", char.ConvertFromUtf32(0x00147));
            entity.Add("&ncaron;", char.ConvertFromUtf32(0x00148));
            entity.Add("&napos;", char.ConvertFromUtf32(0x00149));
            entity.Add("&ENG;", char.ConvertFromUtf32(0x0014A));
            entity.Add("&eng;", char.ConvertFromUtf32(0x0014B));
            entity.Add("&Omacr;", char.ConvertFromUtf32(0x0014C));
            entity.Add("&omacr;", char.ConvertFromUtf32(0x0014D));
            entity.Add("&Odblac;", char.ConvertFromUtf32(0x00150));
            entity.Add("&odblac;", char.ConvertFromUtf32(0x00151));
            entity.Add("&OElig;", char.ConvertFromUtf32(0x00152));
            entity.Add("&oelig;", char.ConvertFromUtf32(0x00153));
            entity.Add("&Racute;", char.ConvertFromUtf32(0x00154));
            entity.Add("&racute;", char.ConvertFromUtf32(0x00155));
            entity.Add("&Rcedil;", char.ConvertFromUtf32(0x00156));
            entity.Add("&rcedil;", char.ConvertFromUtf32(0x00157));
            entity.Add("&Rcaron;", char.ConvertFromUtf32(0x00158));
            entity.Add("&rcaron;", char.ConvertFromUtf32(0x00159));
            entity.Add("&Sacute;", char.ConvertFromUtf32(0x0015A));
            entity.Add("&sacute;", char.ConvertFromUtf32(0x0015B));
            entity.Add("&Scirc;", char.ConvertFromUtf32(0x0015C));
            entity.Add("&scirc;", char.ConvertFromUtf32(0x0015D));
            entity.Add("&Scedil;", char.ConvertFromUtf32(0x0015E));
            entity.Add("&scedil;", char.ConvertFromUtf32(0x0015F));
            entity.Add("&Scaron;", char.ConvertFromUtf32(0x00160));
            entity.Add("&scaron;", char.ConvertFromUtf32(0x00161));
            entity.Add("&Tcedil;", char.ConvertFromUtf32(0x00162));
            entity.Add("&tcedil;", char.ConvertFromUtf32(0x00163));
            entity.Add("&Tcaron;", char.ConvertFromUtf32(0x00164));
            entity.Add("&tcaron;", char.ConvertFromUtf32(0x00165));
            entity.Add("&Tstrok;", char.ConvertFromUtf32(0x00166));
            entity.Add("&tstrok;", char.ConvertFromUtf32(0x00167));
            entity.Add("&Utilde;", char.ConvertFromUtf32(0x00168));
            entity.Add("&utilde;", char.ConvertFromUtf32(0x00169));
            entity.Add("&Umacr;", char.ConvertFromUtf32(0x0016A));
            entity.Add("&umacr;", char.ConvertFromUtf32(0x0016B));
            entity.Add("&Ubreve;", char.ConvertFromUtf32(0x0016C));
            entity.Add("&ubreve;", char.ConvertFromUtf32(0x0016D));
            entity.Add("&Uring;", char.ConvertFromUtf32(0x0016E));
            entity.Add("&uring;", char.ConvertFromUtf32(0x0016F));
            entity.Add("&Udblac;", char.ConvertFromUtf32(0x00170));
            entity.Add("&udblac;", char.ConvertFromUtf32(0x00171));
            entity.Add("&Uogon;", char.ConvertFromUtf32(0x00172));
            entity.Add("&uogon;", char.ConvertFromUtf32(0x00173));
            entity.Add("&Wcirc;", char.ConvertFromUtf32(0x00174));
            entity.Add("&wcirc;", char.ConvertFromUtf32(0x00175));
            entity.Add("&Ycirc;", char.ConvertFromUtf32(0x00176));
            entity.Add("&ycirc;", char.ConvertFromUtf32(0x00177));
            entity.Add("&Yuml;", char.ConvertFromUtf32(0x00178));
            entity.Add("&Zacute;", char.ConvertFromUtf32(0x00179));
            entity.Add("&zacute;", char.ConvertFromUtf32(0x0017A));
            entity.Add("&Zdot;", char.ConvertFromUtf32(0x0017B));
            entity.Add("&zdot;", char.ConvertFromUtf32(0x0017C));
            entity.Add("&Zcaron;", char.ConvertFromUtf32(0x0017D));
            entity.Add("&zcaron;", char.ConvertFromUtf32(0x0017E));
            entity.Add("&fnof;", char.ConvertFromUtf32(0x00192));
            entity.Add("&imped;", char.ConvertFromUtf32(0x001B5));
            entity.Add("&gacute;", char.ConvertFromUtf32(0x001F5));
            entity.Add("&jmath;", char.ConvertFromUtf32(0x00237));
            entity.Add("&ip.atrn;", char.ConvertFromUtf32(0x00250));
            entity.Add("&ip.alpha;", char.ConvertFromUtf32(0x00251));
            entity.Add("&ip.altrn;", char.ConvertFromUtf32(0x00252));
            entity.Add("&ip.bhk;", char.ConvertFromUtf32(0x00253));
            entity.Add("&ip.oop;", char.ConvertFromUtf32(0x00254));
            entity.Add("&ip.ccrl;", char.ConvertFromUtf32(0x00255));
            entity.Add("&ip.drtl;", char.ConvertFromUtf32(0x00256));
            entity.Add("&ip.dhk;", char.ConvertFromUtf32(0x00257));
            entity.Add("&ip.erv;", char.ConvertFromUtf32(0x00258));
            entity.Add("&ip.schwa;", char.ConvertFromUtf32(0x00259));
            entity.Add("&ip.schwh;", char.ConvertFromUtf32(0x0025A));
            entity.Add("&ip.eop;", char.ConvertFromUtf32(0x0025B));
            entity.Add("&ip.eoprv;", char.ConvertFromUtf32(0x0025C));
            entity.Add("&ip.eoprh;", char.ConvertFromUtf32(0x0025D));
            entity.Add("&ip.eoprc;", char.ConvertFromUtf32(0x0025E));
            entity.Add("&ip.jstrk;", char.ConvertFromUtf32(0x0025F));
            entity.Add("&nvlt;", char.ConvertFromUtf32(0x00026) + char.ConvertFromUtf32(0x0003C) + char.ConvertFromUtf32(0x020D2));
            entity.Add("&ip.ghk;", char.ConvertFromUtf32(0x00260));
            entity.Add("&ip.gscr;", char.ConvertFromUtf32(0x00261));
            entity.Add("&ip.gscp;", char.ConvertFromUtf32(0x00262));
            entity.Add("&ip.gamma;", char.ConvertFromUtf32(0x00263));
            entity.Add("&ip.rams;", char.ConvertFromUtf32(0x00264));
            entity.Add("&ip.htrn;", char.ConvertFromUtf32(0x00265));
            entity.Add("&ip.hhk;", char.ConvertFromUtf32(0x00266));
            entity.Add("&ip.hengh;", char.ConvertFromUtf32(0x00267));
            entity.Add("&ip.istrk;", char.ConvertFromUtf32(0x00268));
            entity.Add("&ip.iota;", char.ConvertFromUtf32(0x00269));
            entity.Add("&ip.iscp;", char.ConvertFromUtf32(0x0026A));
            entity.Add("&ip.ltild;", char.ConvertFromUtf32(0x0026B));
            entity.Add("&ip.lbelt;", char.ConvertFromUtf32(0x0026C));
            entity.Add("&ip.lrfhk;", char.ConvertFromUtf32(0x0026D));
            entity.Add("&ip.lezh;", char.ConvertFromUtf32(0x0026E));
            entity.Add("&ip.mtrn;", char.ConvertFromUtf32(0x0026F));
            entity.Add("&ip.mtrnl;", char.ConvertFromUtf32(0x00270));
            entity.Add("&ip.mhk;", char.ConvertFromUtf32(0x00271));
            entity.Add("&ip.nlhk;", char.ConvertFromUtf32(0x00272));
            entity.Add("&ip.nrfhk;", char.ConvertFromUtf32(0x00273));
            entity.Add("&ip.nscp;", char.ConvertFromUtf32(0x00274));
            entity.Add("&ip.obar;", char.ConvertFromUtf32(0x00275));
            entity.Add("&ip.oescp;", char.ConvertFromUtf32(0x00276));
            entity.Add("&ip.omegc;", char.ConvertFromUtf32(0x00277));
            entity.Add("&ip.phi;", char.ConvertFromUtf32(0x00278));
            entity.Add("&ip.rtrn;", char.ConvertFromUtf32(0x00279));
            entity.Add("&ip.rtrnl;", char.ConvertFromUtf32(0x0027A));
            entity.Add("&ip.rtrnh;", char.ConvertFromUtf32(0x0027B));
            entity.Add("&ip.rleg;", char.ConvertFromUtf32(0x0027C));
            entity.Add("&ip.rtl;", char.ConvertFromUtf32(0x0027D));
            entity.Add("&ip.rfh;", char.ConvertFromUtf32(0x0027E));
            entity.Add("&ip.rrvfh;", char.ConvertFromUtf32(0x0027F));
            entity.Add("&ip.rscp;", char.ConvertFromUtf32(0x00280));
            entity.Add("&ip.rscpi;", char.ConvertFromUtf32(0x00281));
            entity.Add("&ip.shk;", char.ConvertFromUtf32(0x00282));
            entity.Add("&ip.esh;", char.ConvertFromUtf32(0x00283));
            entity.Add("&ip.jsthk;", char.ConvertFromUtf32(0x00284));
            entity.Add("&ip.eshrv;", char.ConvertFromUtf32(0x00285));
            entity.Add("&ip.eshcl;", char.ConvertFromUtf32(0x00286));
            entity.Add("&ip.ttrn;", char.ConvertFromUtf32(0x00287));
            entity.Add("&ip.trfhk;", char.ConvertFromUtf32(0x00288));
            entity.Add("&ip.ubar;", char.ConvertFromUtf32(0x00289));
            entity.Add("&ip.upsi;", char.ConvertFromUtf32(0x0028A));
            entity.Add("&ip.vhk;", char.ConvertFromUtf32(0x0028B));
            entity.Add("&ip.vtrn;", char.ConvertFromUtf32(0x0028C));
            entity.Add("&ip.wtrn;", char.ConvertFromUtf32(0x0028D));
            entity.Add("&ip.ytrn;", char.ConvertFromUtf32(0x0028E));
            entity.Add("&ip.yscp;", char.ConvertFromUtf32(0x0028F));
            entity.Add("&ip.zrfhk;", char.ConvertFromUtf32(0x00290));
            entity.Add("&ip.zcrl;", char.ConvertFromUtf32(0x00291));
            entity.Add("&ip.ezh;", char.ConvertFromUtf32(0x00292));
            entity.Add("&ip.ezhcl;", char.ConvertFromUtf32(0x00293));
            entity.Add("&ip.gl.;", char.ConvertFromUtf32(0x00294));
            entity.Add("&ip.gl.rv;", char.ConvertFromUtf32(0x00295));
            entity.Add("&ip.gl.in;", char.ConvertFromUtf32(0x00296));
            entity.Add("&ip.cstre;", char.ConvertFromUtf32(0x00297));
            entity.Add("&ip.bulls;", char.ConvertFromUtf32(0x00298));
            entity.Add("&ip.bscp;", char.ConvertFromUtf32(0x00299));
            entity.Add("&ip.eopc;", char.ConvertFromUtf32(0x0029A));
            entity.Add("&ip.gschk;", char.ConvertFromUtf32(0x0029B));
            entity.Add("&ip.hscp;", char.ConvertFromUtf32(0x0029C));
            entity.Add("&ip.jxtl;", char.ConvertFromUtf32(0x0029D));
            entity.Add("&ip.ktrn;", char.ConvertFromUtf32(0x0029E));
            entity.Add("&ip.lscp;", char.ConvertFromUtf32(0x0029F));
            entity.Add("&ip.qhk;", char.ConvertFromUtf32(0x002A0));
            entity.Add("&ip.gl.st;", char.ConvertFromUtf32(0x002A1));
            entity.Add("&ip.gl.rs;", char.ConvertFromUtf32(0x002A2));
            entity.Add("&ip.dz;", char.ConvertFromUtf32(0x002A3));
            entity.Add("&ip.dezh;", char.ConvertFromUtf32(0x002A4));
            entity.Add("&ip.dzcl;", char.ConvertFromUtf32(0x002A5));
            entity.Add("&ip.ts;", char.ConvertFromUtf32(0x002A6));
            entity.Add("&ip.tesh;", char.ConvertFromUtf32(0x002A7));
            entity.Add("&ip.tccl;", char.ConvertFromUtf32(0x002A8));
            entity.Add("&ip.feng;", char.ConvertFromUtf32(0x002A9));
            entity.Add("&ip.ls;", char.ConvertFromUtf32(0x002AA));
            entity.Add("&ip.lz;", char.ConvertFromUtf32(0x002AB));
            entity.Add("&ip.smack;", char.ConvertFromUtf32(0x002AC));
            entity.Add("&ip.gnash;", char.ConvertFromUtf32(0x002AD));
            entity.Add("&circ;", char.ConvertFromUtf32(0x002C6));
            entity.Add("&caron;", char.ConvertFromUtf32(0x002C7));
            entity.Add("&Hacek;", char.ConvertFromUtf32(0x002C7));
            entity.Add("&breve;", char.ConvertFromUtf32(0x002D8));
            entity.Add("&Breve;", char.ConvertFromUtf32(0x002D8));
            entity.Add("&dot;", char.ConvertFromUtf32(0x002D9));
            entity.Add("&DiacriticalDot;", char.ConvertFromUtf32(0x002D9));
            entity.Add("&ring;", char.ConvertFromUtf32(0x002DA));
            entity.Add("&ogon;", char.ConvertFromUtf32(0x002DB));
            entity.Add("&tilde;", char.ConvertFromUtf32(0x002DC));
            entity.Add("&DiacriticalTilde;", char.ConvertFromUtf32(0x002DC));
            entity.Add("&dblac;", char.ConvertFromUtf32(0x002DD));
            entity.Add("&DiacriticalDoubleAcute;", char.ConvertFromUtf32(0x002DD));
            entity.Add("&c.grave;", char.ConvertFromUtf32(0x00300));
            entity.Add("&c.acute;", char.ConvertFromUtf32(0x00301));
            entity.Add("&c.circ;", char.ConvertFromUtf32(0x00302));
            entity.Add("&c.tilde;", char.ConvertFromUtf32(0x00303));
            entity.Add("&c.macr;", char.ConvertFromUtf32(0x00304));
            entity.Add("&c.ovline;", char.ConvertFromUtf32(0x00305));
            entity.Add("&c.breve;", char.ConvertFromUtf32(0x00306));
            entity.Add("&c.dotab;", char.ConvertFromUtf32(0x00307));
            entity.Add("&c.uml;", char.ConvertFromUtf32(0x00308));
            entity.Add("&c.hookab;", char.ConvertFromUtf32(0x00309));
            entity.Add("&c.ringab;", char.ConvertFromUtf32(0x0030A));
            entity.Add("&c.dblac;", char.ConvertFromUtf32(0x0030B));
            entity.Add("&c.caron;", char.ConvertFromUtf32(0x0030C));
            entity.Add("&c.vlnab;", char.ConvertFromUtf32(0x0030D));
            entity.Add("&c.dvlnab;", char.ConvertFromUtf32(0x0030E));
            entity.Add("&c.dblgr;", char.ConvertFromUtf32(0x0030F));
            entity.Add("&c.cndrb;", char.ConvertFromUtf32(0x00310));
            entity.Add("&c.ibreve;", char.ConvertFromUtf32(0x00311));
            entity.Add("&DownBreve;", char.ConvertFromUtf32(0x00311));
            entity.Add("&c.tcomab;", char.ConvertFromUtf32(0x00312));
            entity.Add("&c.comab;", char.ConvertFromUtf32(0x00313));
            entity.Add("&c.rcomab;", char.ConvertFromUtf32(0x00314));
            entity.Add("&c.comabr;", char.ConvertFromUtf32(0x00315));
            entity.Add("&c.gravbl;", char.ConvertFromUtf32(0x00316));
            entity.Add("&c.acutbl;", char.ConvertFromUtf32(0x00317));
            entity.Add("&c.ltckbl;", char.ConvertFromUtf32(0x00318));
            entity.Add("&c.rtckbl;", char.ConvertFromUtf32(0x00319));
            entity.Add("&c.langab;", char.ConvertFromUtf32(0x0031A));
            entity.Add("&c.horn;", char.ConvertFromUtf32(0x0031B));
            entity.Add("&c.lhrgbl;", char.ConvertFromUtf32(0x0031C));
            entity.Add("&c.utckbl;", char.ConvertFromUtf32(0x0031D));
            entity.Add("&c.dtckbl;", char.ConvertFromUtf32(0x0031E));
            entity.Add("&c.plusbl;", char.ConvertFromUtf32(0x0031F));
            entity.Add("&c.minbl;", char.ConvertFromUtf32(0x00320));
            entity.Add("&c.palat;", char.ConvertFromUtf32(0x00321));
            entity.Add("&c.retro;", char.ConvertFromUtf32(0x00322));
            entity.Add("&c.dotbl;", char.ConvertFromUtf32(0x00323));
            entity.Add("&c.diarbl;", char.ConvertFromUtf32(0x00324));
            entity.Add("&c.ringbl;", char.ConvertFromUtf32(0x00325));
            entity.Add("&c.commbl;", char.ConvertFromUtf32(0x00326));
            entity.Add("&c.cedil;", char.ConvertFromUtf32(0x00327));
            entity.Add("&c.ogonek;", char.ConvertFromUtf32(0x00328));
            entity.Add("&c.vlnbl;", char.ConvertFromUtf32(0x00329));
            entity.Add("&c.brgbl;", char.ConvertFromUtf32(0x0032A));
            entity.Add("&c.idarbl;", char.ConvertFromUtf32(0x0032B));
            entity.Add("&c.carnbl;", char.ConvertFromUtf32(0x0032C));
            entity.Add("&c.circbl;", char.ConvertFromUtf32(0x0032D));
            entity.Add("&c.brvbl;", char.ConvertFromUtf32(0x0032E));
            entity.Add("&c.ibrvbl;", char.ConvertFromUtf32(0x0032F));
            entity.Add("&c.tildbl;", char.ConvertFromUtf32(0x00330));
            entity.Add("&c.macrbl;", char.ConvertFromUtf32(0x00331));
            entity.Add("&c.uline;", char.ConvertFromUtf32(0x00332));
            entity.Add("&c.duline;", char.ConvertFromUtf32(0x00333));
            entity.Add("&c.tildov;", char.ConvertFromUtf32(0x00334));
            entity.Add("&c.sstrov;", char.ConvertFromUtf32(0x00335));
            entity.Add("&c.lstrov;", char.ConvertFromUtf32(0x00336));
            entity.Add("&c.ssolov;", char.ConvertFromUtf32(0x00337));
            entity.Add("&c.lsolov;", char.ConvertFromUtf32(0x00338));
            entity.Add("&c.rhrgbl;", char.ConvertFromUtf32(0x00339));
            entity.Add("&c.ibrgbl;", char.ConvertFromUtf32(0x0033A));
            entity.Add("&c.squbl;", char.ConvertFromUtf32(0x0033B));
            entity.Add("&c.sglbl;", char.ConvertFromUtf32(0x0033C));
            entity.Add("&c.xab;", char.ConvertFromUtf32(0x0033D));
            entity.Add("&c.vtilde;", char.ConvertFromUtf32(0x0033E));
            entity.Add("&c.dovlin;", char.ConvertFromUtf32(0x0033F));
            entity.Add("&c.brgab;", char.ConvertFromUtf32(0x00346));
            entity.Add("&c.eqbl;", char.ConvertFromUtf32(0x00347));
            entity.Add("&c.dvlnbl;", char.ConvertFromUtf32(0x00348));
            entity.Add("&c.langbl;", char.ConvertFromUtf32(0x00349));
            entity.Add("&c.ntldab;", char.ConvertFromUtf32(0x0034A));
            entity.Add("&c.hmthab;", char.ConvertFromUtf32(0x0034B));
            entity.Add("&c.apeqab;", char.ConvertFromUtf32(0x0034C));
            entity.Add("&c.lrarbl;", char.ConvertFromUtf32(0x0034D));
            entity.Add("&c.uarrbl;", char.ConvertFromUtf32(0x0034E));
            entity.Add("&c.grjoin;", char.ConvertFromUtf32(0x0034F));
            entity.Add("&Aacgr;", char.ConvertFromUtf32(0x00386));
            entity.Add("&Eacgr;", char.ConvertFromUtf32(0x00388));
            entity.Add("&EEacgr;", char.ConvertFromUtf32(0x00389));
            entity.Add("&Iacgr;", char.ConvertFromUtf32(0x0038A));
            entity.Add("&Oacgr;", char.ConvertFromUtf32(0x0038C));
            entity.Add("&Uacgr;", char.ConvertFromUtf32(0x0038E));
            entity.Add("&OHacgr;", char.ConvertFromUtf32(0x0038F));
            entity.Add("&idiagr;", char.ConvertFromUtf32(0x00390));
            entity.Add("&Alpha;", char.ConvertFromUtf32(0x00391));
            entity.Add("&Agr;", char.ConvertFromUtf32(0x00391));
            entity.Add("&Beta;", char.ConvertFromUtf32(0x00392));
            entity.Add("&Bgr;", char.ConvertFromUtf32(0x00392));
            entity.Add("&Gamma;", char.ConvertFromUtf32(0x00393));
            entity.Add("&Ggr;", char.ConvertFromUtf32(0x00393));
            entity.Add("&Delta;", char.ConvertFromUtf32(0x00394));
            entity.Add("&Dgr;", char.ConvertFromUtf32(0x00394));
            entity.Add("&Epsilon;", char.ConvertFromUtf32(0x00395));
            entity.Add("&Egr;", char.ConvertFromUtf32(0x00395));
            entity.Add("&Zeta;", char.ConvertFromUtf32(0x00396));
            entity.Add("&Zgr;", char.ConvertFromUtf32(0x00396));
            entity.Add("&Eta;", char.ConvertFromUtf32(0x00397));
            entity.Add("&EEgr;", char.ConvertFromUtf32(0x00397));
            entity.Add("&Theta;", char.ConvertFromUtf32(0x00398));
            entity.Add("&THgr;", char.ConvertFromUtf32(0x00398));
            entity.Add("&Iota;", char.ConvertFromUtf32(0x00399));
            entity.Add("&Igr;", char.ConvertFromUtf32(0x00399));
            entity.Add("&Kappa;", char.ConvertFromUtf32(0x0039A));
            entity.Add("&Kgr;", char.ConvertFromUtf32(0x0039A));
            entity.Add("&Lambda;", char.ConvertFromUtf32(0x0039B));
            entity.Add("&Lgr;", char.ConvertFromUtf32(0x0039B));
            entity.Add("&Mu;", char.ConvertFromUtf32(0x0039C));
            entity.Add("&Mgr;", char.ConvertFromUtf32(0x0039C));
            entity.Add("&Nu;", char.ConvertFromUtf32(0x0039D));
            entity.Add("&Ngr;", char.ConvertFromUtf32(0x0039D));
            entity.Add("&Xi;", char.ConvertFromUtf32(0x0039E));
            entity.Add("&Xgr;", char.ConvertFromUtf32(0x0039E));
            entity.Add("&Omicron;", char.ConvertFromUtf32(0x0039F));
            entity.Add("&Ogr;", char.ConvertFromUtf32(0x0039F));
            entity.Add("&Pi;", char.ConvertFromUtf32(0x003A0));
            entity.Add("&Pgr;", char.ConvertFromUtf32(0x003A0));
            entity.Add("&Rho;", char.ConvertFromUtf32(0x003A1));
            entity.Add("&Rgr;", char.ConvertFromUtf32(0x003A1));
            entity.Add("&Sigma;", char.ConvertFromUtf32(0x003A3));
            entity.Add("&Sgr;", char.ConvertFromUtf32(0x003A3));
            entity.Add("&Tau;", char.ConvertFromUtf32(0x003A4));
            entity.Add("&Tgr;", char.ConvertFromUtf32(0x003A4));
            entity.Add("&Upsilon;", char.ConvertFromUtf32(0x003A5));
            entity.Add("&Ugr;", char.ConvertFromUtf32(0x003A5));
            entity.Add("&Phi;", char.ConvertFromUtf32(0x003A6));
            entity.Add("&PHgr;", char.ConvertFromUtf32(0x003A6));
            entity.Add("&Chi;", char.ConvertFromUtf32(0x003A7));
            entity.Add("&KHgr;", char.ConvertFromUtf32(0x003A7));
            entity.Add("&Psi;", char.ConvertFromUtf32(0x003A8));
            entity.Add("&PSgr;", char.ConvertFromUtf32(0x003A8));
            entity.Add("&Omega;", char.ConvertFromUtf32(0x003A9));
            entity.Add("&ohm;", char.ConvertFromUtf32(0x003A9));
            entity.Add("&OHgr;", char.ConvertFromUtf32(0x003A9));
            entity.Add("&Idigr;", char.ConvertFromUtf32(0x003AA));
            entity.Add("&Udigr;", char.ConvertFromUtf32(0x003AB));
            entity.Add("&aacgr;", char.ConvertFromUtf32(0x003AC));
            entity.Add("&eacgr;", char.ConvertFromUtf32(0x003AD));
            entity.Add("&eeacgr;", char.ConvertFromUtf32(0x003AE));
            entity.Add("&iacgr;", char.ConvertFromUtf32(0x003AF));
            entity.Add("&udiagr;", char.ConvertFromUtf32(0x003B0));
            entity.Add("&alpha;", char.ConvertFromUtf32(0x003B1));
            entity.Add("&agr;", char.ConvertFromUtf32(0x003B1));
            entity.Add("&beta;", char.ConvertFromUtf32(0x003B2));
            entity.Add("&bgr;", char.ConvertFromUtf32(0x003B2));
            entity.Add("&gamma;", char.ConvertFromUtf32(0x003B3));
            entity.Add("&ggr;", char.ConvertFromUtf32(0x003B3));
            entity.Add("&delta;", char.ConvertFromUtf32(0x003B4));
            entity.Add("&dgr;", char.ConvertFromUtf32(0x003B4));
            entity.Add("&epsilon;", char.ConvertFromUtf32(0x003B5));
            entity.Add("&epsi;", char.ConvertFromUtf32(0x003B5));
            entity.Add("&egr;", char.ConvertFromUtf32(0x003B5));
            entity.Add("&zeta;", char.ConvertFromUtf32(0x003B6));
            entity.Add("&zgr;", char.ConvertFromUtf32(0x003B6));
            entity.Add("&eta;", char.ConvertFromUtf32(0x003B7));
            entity.Add("&eegr;", char.ConvertFromUtf32(0x003B7));
            entity.Add("&theta;", char.ConvertFromUtf32(0x003B8));
            entity.Add("&thgr;", char.ConvertFromUtf32(0x003B8));
            entity.Add("&iota;", char.ConvertFromUtf32(0x003B9));
            entity.Add("&igr;", char.ConvertFromUtf32(0x003B9));
            entity.Add("&kappa;", char.ConvertFromUtf32(0x003BA));
            entity.Add("&kgr;", char.ConvertFromUtf32(0x003BA));
            entity.Add("&lambda;", char.ConvertFromUtf32(0x003BB));
            entity.Add("&lgr;", char.ConvertFromUtf32(0x003BB));
            entity.Add("&mu;", char.ConvertFromUtf32(0x003BC));
            entity.Add("&mgr;", char.ConvertFromUtf32(0x003BC));
            entity.Add("&nu;", char.ConvertFromUtf32(0x003BD));
            entity.Add("&ngr;", char.ConvertFromUtf32(0x003BD));
            entity.Add("&xi;", char.ConvertFromUtf32(0x003BE));
            entity.Add("&xgr;", char.ConvertFromUtf32(0x003BE));
            entity.Add("&omicron;", char.ConvertFromUtf32(0x003BF));
            entity.Add("&ogr;", char.ConvertFromUtf32(0x003BF));
            entity.Add("&pi;", char.ConvertFromUtf32(0x003C0));
            entity.Add("&pgr;", char.ConvertFromUtf32(0x003C0));
            entity.Add("&rho;", char.ConvertFromUtf32(0x003C1));
            entity.Add("&rgr;", char.ConvertFromUtf32(0x003C1));
            entity.Add("&varsigma;", char.ConvertFromUtf32(0x003C2));
            entity.Add("&sigmav;", char.ConvertFromUtf32(0x003C2));
            entity.Add("&sfgr;", char.ConvertFromUtf32(0x003C2));
            entity.Add("&sigmaf;", char.ConvertFromUtf32(0x003C2));
            entity.Add("&sigma;", char.ConvertFromUtf32(0x003C3));
            entity.Add("&sgr;", char.ConvertFromUtf32(0x003C3));
            entity.Add("&tau;", char.ConvertFromUtf32(0x003C4));
            entity.Add("&tgr;", char.ConvertFromUtf32(0x003C4));
            entity.Add("&upsilon;", char.ConvertFromUtf32(0x003C5));
            entity.Add("&upsi;", char.ConvertFromUtf32(0x003C5));
            entity.Add("&ugr;", char.ConvertFromUtf32(0x003C5));
            //entity.Add("&phi;", char.ConvertFromUtf32(0x003C6)); 3399
            //entity.Add("&phgr;", char.ConvertFromUtf32(0x003C6));
            entity.Add("&phi;", char.ConvertFromUtf32(0x003D5));
            entity.Add("&phgr;", char.ConvertFromUtf32(0x003D5));
            entity.Add("&chi;", char.ConvertFromUtf32(0x003C7));
            entity.Add("&khgr;", char.ConvertFromUtf32(0x003C7));
            entity.Add("&psi;", char.ConvertFromUtf32(0x003C8));
            entity.Add("&psgr;", char.ConvertFromUtf32(0x003C8));
            entity.Add("&omega;", char.ConvertFromUtf32(0x003C9));
            entity.Add("&ohgr;", char.ConvertFromUtf32(0x003C9));
            entity.Add("&idigr;", char.ConvertFromUtf32(0x003CA));
            entity.Add("&udigr;", char.ConvertFromUtf32(0x003CB));
            entity.Add("&oacgr;", char.ConvertFromUtf32(0x003CC));
            entity.Add("&uacgr;", char.ConvertFromUtf32(0x003CD));
            entity.Add("&ohacgr;", char.ConvertFromUtf32(0x003CE));
            entity.Add("&vartheta;", char.ConvertFromUtf32(0x003D1));
            entity.Add("&thetav;", char.ConvertFromUtf32(0x003D1));
            entity.Add("&thetasym;", char.ConvertFromUtf32(0x003D1));
            entity.Add("&Upsi;", char.ConvertFromUtf32(0x003D2));
            entity.Add("&upsih;", char.ConvertFromUtf32(0x003D2));
            //entity.Add("&varphi;", char.ConvertFromUtf32(0x003D5)); 3399
            //entity.Add("&phiv;", char.ConvertFromUtf32(0x003D5));
            //entity.Add("&straightphi;", char.ConvertFromUtf32(0x003D5));
            entity.Add("&varphi;", char.ConvertFromUtf32(0x003C6));
            entity.Add("&phiv;", char.ConvertFromUtf32(0x003C6));
            entity.Add("&straightphi;", char.ConvertFromUtf32(0x003C6));
            entity.Add("&varpi;", char.ConvertFromUtf32(0x003D6));
            entity.Add("&piv;", char.ConvertFromUtf32(0x003D6));
            entity.Add("&Gammad;", char.ConvertFromUtf32(0x003DC));
            entity.Add("&digamma;", char.ConvertFromUtf32(0x003DD));
            entity.Add("&gammad;", char.ConvertFromUtf32(0x003DD));
            entity.Add("&varkappa;", char.ConvertFromUtf32(0x003F0));
            entity.Add("&kappav;", char.ConvertFromUtf32(0x003F0));
            entity.Add("&varrho;", char.ConvertFromUtf32(0x003F1));
            entity.Add("&rhov;", char.ConvertFromUtf32(0x003F1));
            entity.Add("&varepsilon;", char.ConvertFromUtf32(0x003F5));
            entity.Add("&epsiv;", char.ConvertFromUtf32(0x003F5));
            entity.Add("&straightepsilon;", char.ConvertFromUtf32(0x003F5));
            entity.Add("&backepsilon;", char.ConvertFromUtf32(0x003F6));
            entity.Add("&bepsi;", char.ConvertFromUtf32(0x003F6));
            entity.Add("&IOcy;", char.ConvertFromUtf32(0x00401));
            entity.Add("&DJcy;", char.ConvertFromUtf32(0x00402));
            entity.Add("&GJcy;", char.ConvertFromUtf32(0x00403));
            entity.Add("&Jukcy;", char.ConvertFromUtf32(0x00404));
            entity.Add("&DScy;", char.ConvertFromUtf32(0x00405));
            entity.Add("&Iukcy;", char.ConvertFromUtf32(0x00406));
            entity.Add("&YIcy;", char.ConvertFromUtf32(0x00407));
            entity.Add("&Jsercy;", char.ConvertFromUtf32(0x00408));
            entity.Add("&LJcy;", char.ConvertFromUtf32(0x00409));
            entity.Add("&NJcy;", char.ConvertFromUtf32(0x0040A));
            entity.Add("&TSHcy;", char.ConvertFromUtf32(0x0040B));
            entity.Add("&KJcy;", char.ConvertFromUtf32(0x0040C));
            entity.Add("&Ubrcy;", char.ConvertFromUtf32(0x0040E));
            entity.Add("&DZcy;", char.ConvertFromUtf32(0x0040F));
            entity.Add("&Acy;", char.ConvertFromUtf32(0x00410));
            entity.Add("&Bcy;", char.ConvertFromUtf32(0x00411));
            entity.Add("&Vcy;", char.ConvertFromUtf32(0x00412));
            entity.Add("&Gcy;", char.ConvertFromUtf32(0x00413));
            entity.Add("&Dcy;", char.ConvertFromUtf32(0x00414));
            entity.Add("&IEcy;", char.ConvertFromUtf32(0x00415));
            entity.Add("&ZHcy;", char.ConvertFromUtf32(0x00416));
            entity.Add("&Zcy;", char.ConvertFromUtf32(0x00417));
            entity.Add("&Icy;", char.ConvertFromUtf32(0x00418));
            entity.Add("&Jcy;", char.ConvertFromUtf32(0x00419));
            entity.Add("&Kcy;", char.ConvertFromUtf32(0x0041A));
            entity.Add("&Lcy;", char.ConvertFromUtf32(0x0041B));
            entity.Add("&Mcy;", char.ConvertFromUtf32(0x0041C));
            entity.Add("&Ncy;", char.ConvertFromUtf32(0x0041D));
            entity.Add("&Ocy;", char.ConvertFromUtf32(0x0041E));
            entity.Add("&Pcy;", char.ConvertFromUtf32(0x0041F));
            entity.Add("&Rcy;", char.ConvertFromUtf32(0x00420));
            entity.Add("&Scy;", char.ConvertFromUtf32(0x00421));
            entity.Add("&Tcy;", char.ConvertFromUtf32(0x00422));
            entity.Add("&Ucy;", char.ConvertFromUtf32(0x00423));
            entity.Add("&Fcy;", char.ConvertFromUtf32(0x00424));
            entity.Add("&KHcy;", char.ConvertFromUtf32(0x00425));
            entity.Add("&TScy;", char.ConvertFromUtf32(0x00426));
            entity.Add("&CHcy;", char.ConvertFromUtf32(0x00427));
            entity.Add("&SHcy;", char.ConvertFromUtf32(0x00428));
            entity.Add("&SHCHcy;", char.ConvertFromUtf32(0x00429));
            entity.Add("&HARDcy;", char.ConvertFromUtf32(0x0042A));
            entity.Add("&Ycy;", char.ConvertFromUtf32(0x0042B));
            entity.Add("&SOFTcy;", char.ConvertFromUtf32(0x0042C));
            entity.Add("&Ecy;", char.ConvertFromUtf32(0x0042D));
            entity.Add("&YUcy;", char.ConvertFromUtf32(0x0042E));
            entity.Add("&YAcy;", char.ConvertFromUtf32(0x0042F));
            entity.Add("&acy;", char.ConvertFromUtf32(0x00430));
            entity.Add("&bcy;", char.ConvertFromUtf32(0x00431));
            entity.Add("&vcy;", char.ConvertFromUtf32(0x00432));
            entity.Add("&gcy;", char.ConvertFromUtf32(0x00433));
            entity.Add("&dcy;", char.ConvertFromUtf32(0x00434));
            entity.Add("&iecy;", char.ConvertFromUtf32(0x00435));
            entity.Add("&zhcy;", char.ConvertFromUtf32(0x00436));
            entity.Add("&zcy;", char.ConvertFromUtf32(0x00437));
            entity.Add("&icy;", char.ConvertFromUtf32(0x00438));
            entity.Add("&jcy;", char.ConvertFromUtf32(0x00439));
            entity.Add("&kcy;", char.ConvertFromUtf32(0x0043A));
            entity.Add("&lcy;", char.ConvertFromUtf32(0x0043B));
            entity.Add("&mcy;", char.ConvertFromUtf32(0x0043C));
            entity.Add("&ncy;", char.ConvertFromUtf32(0x0043D));
            entity.Add("&ocy;", char.ConvertFromUtf32(0x0043E));
            entity.Add("&pcy;", char.ConvertFromUtf32(0x0043F));
            entity.Add("&rcy;", char.ConvertFromUtf32(0x00440));
            entity.Add("&scy;", char.ConvertFromUtf32(0x00441));
            entity.Add("&tcy;", char.ConvertFromUtf32(0x00442));
            entity.Add("&ucy;", char.ConvertFromUtf32(0x00443));
            entity.Add("&fcy;", char.ConvertFromUtf32(0x00444));
            entity.Add("&khcy;", char.ConvertFromUtf32(0x00445));
            entity.Add("&tscy;", char.ConvertFromUtf32(0x00446));
            entity.Add("&chcy;", char.ConvertFromUtf32(0x00447));
            entity.Add("&shcy;", char.ConvertFromUtf32(0x00448));
            entity.Add("&shchcy;", char.ConvertFromUtf32(0x00449));
            entity.Add("&hardcy;", char.ConvertFromUtf32(0x0044A));
            entity.Add("&ycy;", char.ConvertFromUtf32(0x0044B));
            entity.Add("&softcy;", char.ConvertFromUtf32(0x0044C));
            entity.Add("&ecy;", char.ConvertFromUtf32(0x0044D));
            entity.Add("&yucy;", char.ConvertFromUtf32(0x0044E));
            entity.Add("&yacy;", char.ConvertFromUtf32(0x0044F));
            entity.Add("&iocy;", char.ConvertFromUtf32(0x00451));
            entity.Add("&djcy;", char.ConvertFromUtf32(0x00452));
            entity.Add("&gjcy;", char.ConvertFromUtf32(0x00453));
            entity.Add("&jukcy;", char.ConvertFromUtf32(0x00454));
            entity.Add("&dscy;", char.ConvertFromUtf32(0x00455));
            entity.Add("&iukcy;", char.ConvertFromUtf32(0x00456));
            entity.Add("&yicy;", char.ConvertFromUtf32(0x00457));
            entity.Add("&jsercy;", char.ConvertFromUtf32(0x00458));
            entity.Add("&ljcy;", char.ConvertFromUtf32(0x00459));
            entity.Add("&njcy;", char.ConvertFromUtf32(0x0045A));
            entity.Add("&tshcy;", char.ConvertFromUtf32(0x0045B));
            entity.Add("&kjcy;", char.ConvertFromUtf32(0x0045C));
            entity.Add("&ubrcy;", char.ConvertFromUtf32(0x0045E));
            entity.Add("&dzcy;", char.ConvertFromUtf32(0x0045F));
            entity.Add("&ensp;", char.ConvertFromUtf32(0x02002));
            entity.Add("&emsp;", char.ConvertFromUtf32(0x02003));
            entity.Add("&emsp13;", char.ConvertFromUtf32(0x02004));
            entity.Add("&emsp14;", char.ConvertFromUtf32(0x02005));
            entity.Add("&ZeroWidthSpace;", char.ConvertFromUtf32(0x0200B));
            entity.Add("&NegativeMediumSpace;", char.ConvertFromUtf32(0x0200B));
            entity.Add("&NegativeThickSpace;", char.ConvertFromUtf32(0x0200B));
            entity.Add("&NegativeThinSpace;", char.ConvertFromUtf32(0x0200B));
            entity.Add("&NegativeVeryThinSpace;", char.ConvertFromUtf32(0x0200B));
            entity.Add("&hairsp;", char.ConvertFromUtf32(0x0200A));
            entity.Add("&VeryThinSpace;", char.ConvertFromUtf32(0x0200A));
            entity.Add("&thinsp;", char.ConvertFromUtf32(0x02009));
            entity.Add("&ThinSpace;", char.ConvertFromUtf32(0x02009));
            entity.Add("&puncsp;", char.ConvertFromUtf32(0x02008));
            entity.Add("&numsp;", char.ConvertFromUtf32(0x02007));
            entity.Add("&zwnj;", char.ConvertFromUtf32(0x0200C));
            entity.Add("&zwj;", char.ConvertFromUtf32(0x0200D));
            entity.Add("&lrm;", char.ConvertFromUtf32(0x0200E));
            entity.Add("&rlm;", char.ConvertFromUtf32(0x0200F));
            entity.Add("&hyphen;", char.ConvertFromUtf32(0x02010));
            entity.Add("&dash;", char.ConvertFromUtf32(0x02010));
            entity.Add("&ndash;", char.ConvertFromUtf32(0x02013));
            entity.Add("&mdash;", char.ConvertFromUtf32(0x02014));
            entity.Add("&horbar;", char.ConvertFromUtf32(0x02015));
            entity.Add("&Verbar;", char.ConvertFromUtf32(0x02016));
            entity.Add("&Vert;", char.ConvertFromUtf32(0x02016));
            entity.Add("&lsquo;", char.ConvertFromUtf32(0x02018));
            entity.Add("&OpenCurlyQuote;", char.ConvertFromUtf32(0x02018));
            entity.Add("&rsquo;", char.ConvertFromUtf32(0x02019));
            entity.Add("&CloseCurlyQuote;", char.ConvertFromUtf32(0x02019));
            entity.Add("&rsquor;", char.ConvertFromUtf32(0x02019));
            entity.Add("&sbquo;", char.ConvertFromUtf32(0x0201A));
            entity.Add("&lsquor;", char.ConvertFromUtf32(0x0201A));
            entity.Add("&ldquo;", char.ConvertFromUtf32(0x0201C));
            entity.Add("&OpenCurlyDoubleQuote;", char.ConvertFromUtf32(0x0201C));
            entity.Add("&rdquo;", char.ConvertFromUtf32(0x0201D));
            entity.Add("&CloseCurlyDoubleQuote;", char.ConvertFromUtf32(0x0201D));
            entity.Add("&rdquor;", char.ConvertFromUtf32(0x0201D));
            entity.Add("&bdquo;", char.ConvertFromUtf32(0x0201E));
            entity.Add("&ldquor;", char.ConvertFromUtf32(0x0201E));
            entity.Add("&dagger;", char.ConvertFromUtf32(0x02020));
            entity.Add("&Dagger;", char.ConvertFromUtf32(0x02021));
            entity.Add("&ddagger;", char.ConvertFromUtf32(0x02021));
            entity.Add("&bull;", char.ConvertFromUtf32(0x02022));
            entity.Add("&bullet;", char.ConvertFromUtf32(0x02022));
            entity.Add("&nldr;", char.ConvertFromUtf32(0x02025));
            entity.Add("&hellip;", char.ConvertFromUtf32(0x02026));
            entity.Add("&mldr;", char.ConvertFromUtf32(0x02026));
            entity.Add("&permil;", char.ConvertFromUtf32(0x02030));
            entity.Add("&pertenk;", char.ConvertFromUtf32(0x02031));
            entity.Add("&prime;", char.ConvertFromUtf32(0x02032));
            entity.Add("&Prime;", char.ConvertFromUtf32(0x02033));
            entity.Add("&tprime;", char.ConvertFromUtf32(0x02034));
            entity.Add("&bprime;", char.ConvertFromUtf32(0x02035));
            entity.Add("&backprime;", char.ConvertFromUtf32(0x02035));
            entity.Add("&lsaquo;", char.ConvertFromUtf32(0x02039));
            entity.Add("&rsaquo;", char.ConvertFromUtf32(0x0203A));
            entity.Add("&OverBar;", char.ConvertFromUtf32(0x0203E));
            entity.Add("&oline;", char.ConvertFromUtf32(0x0203E));
            entity.Add("&caret;", char.ConvertFromUtf32(0x02041));
            entity.Add("&hybull;", char.ConvertFromUtf32(0x02043));
            entity.Add("&frasl;", char.ConvertFromUtf32(0x02044));
            entity.Add("&bsemi;", char.ConvertFromUtf32(0x0204F));
            entity.Add("&qprime;", char.ConvertFromUtf32(0x02057));
            entity.Add("&ThickSpace;", char.ConvertFromUtf32(0x0205F) + char.ConvertFromUtf32(0x0200A));
            entity.Add("&MediumSpace;", char.ConvertFromUtf32(0x0205F));
            entity.Add("&NoBreak;", char.ConvertFromUtf32(0x02060));
            entity.Add("&af;", char.ConvertFromUtf32(0x02061));
            entity.Add("&ApplyFunction;", char.ConvertFromUtf32(0x02061));
            entity.Add("&it;", char.ConvertFromUtf32(0x02062));
            entity.Add("&InvisibleTimes;", char.ConvertFromUtf32(0x02062));
            entity.Add("&ic;", char.ConvertFromUtf32(0x02063));
            entity.Add("&InvisibleComma;", char.ConvertFromUtf32(0x02063));
            entity.Add("&euro;", char.ConvertFromUtf32(0x020AC));
            entity.Add("&c.lharab;", char.ConvertFromUtf32(0x020D0));
            entity.Add("&c.rharab;", char.ConvertFromUtf32(0x020D1));
            entity.Add("&c.lvlnov;", char.ConvertFromUtf32(0x020D2));
            entity.Add("&c.svlnov;", char.ConvertFromUtf32(0x020D3));
            entity.Add("&c.awarab;", char.ConvertFromUtf32(0x020D4));
            entity.Add("&c.cwarab;", char.ConvertFromUtf32(0x020D5));
            entity.Add("&c.larrab;", char.ConvertFromUtf32(0x020D6));
            entity.Add("&c.ringov;", char.ConvertFromUtf32(0x020D8));
            entity.Add("&c.cwrgov;", char.ConvertFromUtf32(0x020D9));
            entity.Add("&c.awrgov;", char.ConvertFromUtf32(0x020DA));
            entity.Add("&tdot;", char.ConvertFromUtf32(0x020DB));
            entity.Add("&TripleDot;", char.ConvertFromUtf32(0x020DB));
            entity.Add("&c.qdotab;", char.ConvertFromUtf32(0x020DC));
            entity.Add("&DotDot", char.ConvertFromUtf32(0x020DC));
            entity.Add("&c.circen;", char.ConvertFromUtf32(0x020DD));
            entity.Add("&c.squen;", char.ConvertFromUtf32(0x020DE));
            entity.Add("&c.diamen;", char.ConvertFromUtf32(0x020DF));
            entity.Add("&c.cirben;", char.ConvertFromUtf32(0x020E0));
            entity.Add("&c.lrarab;", char.ConvertFromUtf32(0x020E1));
            entity.Add("&c.scrnen;", char.ConvertFromUtf32(0x020E2));
            entity.Add("&c.keyen;", char.ConvertFromUtf32(0x020E3));
            entity.Add("&c.utrien;", char.ConvertFromUtf32(0x020E4));
            entity.Add("&c.bsolov;", char.ConvertFromUtf32(0x020E5));
            entity.Add("&c.dvstov;", char.ConvertFromUtf32(0x020E6));
            entity.Add("&c.annty;", char.ConvertFromUtf32(0x020E7));
            entity.Add("&c.tdotbl;", char.ConvertFromUtf32(0x020E8));
            entity.Add("&c.wbrgab;", char.ConvertFromUtf32(0x020E9));
            entity.Add("&c.larrov;", char.ConvertFromUtf32(0x020EA));
            entity.Add("&complexes;", char.ConvertFromUtf32(0x02102));
            entity.Add("&Copf;", char.ConvertFromUtf32(0x02102));
            entity.Add("&incare;", char.ConvertFromUtf32(0x02105));
            entity.Add("&gscr;", char.ConvertFromUtf32(0x0210A));
            entity.Add("&Hscr;", char.ConvertFromUtf32(0x0210B));
            entity.Add("&hamilt;", char.ConvertFromUtf32(0x0210B));
            entity.Add("&HilbertSpace;", char.ConvertFromUtf32(0x0210B));
            entity.Add("&Hfr;", char.ConvertFromUtf32(0x0210C));
            entity.Add("&Poincareplane;", char.ConvertFromUtf32(0x0210C));
            entity.Add("&Hopf;", char.ConvertFromUtf32(0x0210D));
            entity.Add("&quaternions;", char.ConvertFromUtf32(0x0210D));
            entity.Add("&planckh;", char.ConvertFromUtf32(0x0210E));
            entity.Add("&hslash;", char.ConvertFromUtf32(0x0210F));
            entity.Add("&hbar;", char.ConvertFromUtf32(0x0210F));
            entity.Add("&planck;", char.ConvertFromUtf32(0x0210F));
            entity.Add("&plankv;", char.ConvertFromUtf32(0x0210F));
            entity.Add("&Iscr;", char.ConvertFromUtf32(0x02110));
            entity.Add("&imagline;", char.ConvertFromUtf32(0x02110));
            entity.Add("&Ifr;", char.ConvertFromUtf32(0x02111));
            entity.Add("&image;", char.ConvertFromUtf32(0x02111));
            entity.Add("&Im;", char.ConvertFromUtf32(0x02111));
            entity.Add("&imagpart;", char.ConvertFromUtf32(0x02111));
            entity.Add("&Lscr;", char.ConvertFromUtf32(0x02112));
            entity.Add("&lagran;", char.ConvertFromUtf32(0x02112));
            entity.Add("&Laplacetrf;", char.ConvertFromUtf32(0x02112));
            entity.Add("&ell;", char.ConvertFromUtf32(0x02113));
            entity.Add("&Nopf;", char.ConvertFromUtf32(0x02115));
            entity.Add("&naturals;", char.ConvertFromUtf32(0x02115));
            entity.Add("&numero;", char.ConvertFromUtf32(0x02116));
            entity.Add("&copysr;", char.ConvertFromUtf32(0x02117));
            entity.Add("&wp;", char.ConvertFromUtf32(0x02118));
            entity.Add("&weierp;", char.ConvertFromUtf32(0x02118));
            entity.Add("&Popf;", char.ConvertFromUtf32(0x02119));
            entity.Add("&primes;", char.ConvertFromUtf32(0x02119));
            entity.Add("&Qopf;", char.ConvertFromUtf32(0x0211A));
            entity.Add("&rationals;", char.ConvertFromUtf32(0x0211A));
            entity.Add("&Rscr;", char.ConvertFromUtf32(0x0211B));
            entity.Add("&realine;", char.ConvertFromUtf32(0x0211B));
            entity.Add("&real;", char.ConvertFromUtf32(0x0211C));
            entity.Add("&Rfr;", char.ConvertFromUtf32(0x0211C));
            entity.Add("&Re;", char.ConvertFromUtf32(0x0211C));
            entity.Add("&realpart;", char.ConvertFromUtf32(0x0211C));
            entity.Add("&Ropf;", char.ConvertFromUtf32(0x0211D));
            entity.Add("&reals;", char.ConvertFromUtf32(0x0211D));
            entity.Add("&rx;", char.ConvertFromUtf32(0x0211E));
            entity.Add("&trade;", char.ConvertFromUtf32(0x02122));
            entity.Add("&TRADE;", char.ConvertFromUtf32(0x02122));
            entity.Add("&Zopf;", char.ConvertFromUtf32(0x02124));
            entity.Add("&integers;", char.ConvertFromUtf32(0x02124));
            entity.Add("&mho;", char.ConvertFromUtf32(0x02127));
            entity.Add("&Zfr;", char.ConvertFromUtf32(0x02128));
            entity.Add("&zeetrf;", char.ConvertFromUtf32(0x02128));
            entity.Add("&iiota;", char.ConvertFromUtf32(0x02129));
            entity.Add("&Bscr;", char.ConvertFromUtf32(0x0212C));
            entity.Add("&bernou;", char.ConvertFromUtf32(0x0212C));
            entity.Add("&Bernoullis;", char.ConvertFromUtf32(0x0212C));
            entity.Add("&Cfr;", char.ConvertFromUtf32(0x0212D));
            entity.Add("&Cayleys;", char.ConvertFromUtf32(0x0212D));
            entity.Add("&escr;", char.ConvertFromUtf32(0x0212F));
            entity.Add("&Escr;", char.ConvertFromUtf32(0x02130));
            entity.Add("&expectation;", char.ConvertFromUtf32(0x02130));
            entity.Add("&Fscr;", char.ConvertFromUtf32(0x02131));
            entity.Add("&Fouriertrf;", char.ConvertFromUtf32(0x02131));
            entity.Add("&Mscr;", char.ConvertFromUtf32(0x02133));
            entity.Add("&phmmat;", char.ConvertFromUtf32(0x02133));
            entity.Add("&Mellintrf;", char.ConvertFromUtf32(0x02133));
            entity.Add("&oscr;", char.ConvertFromUtf32(0x02134));
            entity.Add("&order;", char.ConvertFromUtf32(0x02134));
            entity.Add("&orderof;", char.ConvertFromUtf32(0x02134));
            entity.Add("&aleph;", char.ConvertFromUtf32(0x02135));
            entity.Add("&alefsym;", char.ConvertFromUtf32(0x02135));
            entity.Add("&beth;", char.ConvertFromUtf32(0x02136));
            entity.Add("&gimel;", char.ConvertFromUtf32(0x02137));
            entity.Add("&daleth;", char.ConvertFromUtf32(0x02138));
            entity.Add("&DD;", char.ConvertFromUtf32(0x02145));
            entity.Add("&CapitalDifferentialD;", char.ConvertFromUtf32(0x02145));
            entity.Add("&dd;", char.ConvertFromUtf32(0x02146));
            entity.Add("&DifferentialD;", char.ConvertFromUtf32(0x02146));
            entity.Add("&ee;", char.ConvertFromUtf32(0x02147));
            entity.Add("&ExponentialE;", char.ConvertFromUtf32(0x02147));
            entity.Add("&exponentiale;", char.ConvertFromUtf32(0x02147));
            entity.Add("&ii;", char.ConvertFromUtf32(0x02148));
            entity.Add("&ImaginaryI;", char.ConvertFromUtf32(0x02148));
            entity.Add("&frac13;", char.ConvertFromUtf32(0x02153));
            entity.Add("&frac23;", char.ConvertFromUtf32(0x02154));
            entity.Add("&frac15;", char.ConvertFromUtf32(0x02155));
            entity.Add("&frac25;", char.ConvertFromUtf32(0x02156));
            entity.Add("&frac35;", char.ConvertFromUtf32(0x02157));
            entity.Add("&frac45;", char.ConvertFromUtf32(0x02158));
            entity.Add("&frac16;", char.ConvertFromUtf32(0x02159));
            entity.Add("&frac56;", char.ConvertFromUtf32(0x0215A));
            entity.Add("&frac18;", char.ConvertFromUtf32(0x0215B));
            entity.Add("&frac38;", char.ConvertFromUtf32(0x0215C));
            entity.Add("&frac58;", char.ConvertFromUtf32(0x0215D));
            entity.Add("&frac78;", char.ConvertFromUtf32(0x0215E));
            entity.Add("&larr;", char.ConvertFromUtf32(0x02190));
            entity.Add("&leftarrow;", char.ConvertFromUtf32(0x02190));
            entity.Add("&LeftArrow;", char.ConvertFromUtf32(0x02190));
            entity.Add("&ShortLeftArrow;", char.ConvertFromUtf32(0x02190));
            entity.Add("&slarr;", char.ConvertFromUtf32(0x02190));
            entity.Add("&uarr;", char.ConvertFromUtf32(0x02191));
            entity.Add("&uparrow;", char.ConvertFromUtf32(0x02191));
            entity.Add("&ShortUpArrow;", char.ConvertFromUtf32(0x02191));
            entity.Add("&UpArrow;", char.ConvertFromUtf32(0x02191));
            entity.Add("&rarr;", char.ConvertFromUtf32(0x02192));
            entity.Add("&rightarrow;", char.ConvertFromUtf32(0x02192));
            entity.Add("&RightArrow;", char.ConvertFromUtf32(0x02192));
            entity.Add("&ShortRightArrow;", char.ConvertFromUtf32(0x02192));
            entity.Add("&srarr;", char.ConvertFromUtf32(0x02192));
            entity.Add("&darr;", char.ConvertFromUtf32(0x02193));
            entity.Add("&downarrow;", char.ConvertFromUtf32(0x02193));
            entity.Add("&DownArrow;", char.ConvertFromUtf32(0x02193));
            entity.Add("&ShortDownArrow;", char.ConvertFromUtf32(0x02193));
            entity.Add("&harr;", char.ConvertFromUtf32(0x02194));
            entity.Add("&leftrightarrow;", char.ConvertFromUtf32(0x02194));
            entity.Add("&LeftRightArrow;", char.ConvertFromUtf32(0x02194));
            entity.Add("&varr;", char.ConvertFromUtf32(0x02195));
            entity.Add("&updownarrow;", char.ConvertFromUtf32(0x02195));
            entity.Add("&UpDownArrow;", char.ConvertFromUtf32(0x02195));
            entity.Add("&nwarr;", char.ConvertFromUtf32(0x02196));
            entity.Add("&nwarrow;", char.ConvertFromUtf32(0x02196));
            entity.Add("&UpperLeftArrow;", char.ConvertFromUtf32(0x02196));
            entity.Add("&nearr;", char.ConvertFromUtf32(0x02197));
            entity.Add("&nearrow;", char.ConvertFromUtf32(0x02197));
            entity.Add("&UpperRightArrow;", char.ConvertFromUtf32(0x02197));
            entity.Add("&searr;", char.ConvertFromUtf32(0x02198));
            entity.Add("&searrow;", char.ConvertFromUtf32(0x02198));
            entity.Add("&LowerRightArrow;", char.ConvertFromUtf32(0x02198));
            entity.Add("&swarr;", char.ConvertFromUtf32(0x02199));
            entity.Add("&swarrow;", char.ConvertFromUtf32(0x02199));
            entity.Add("&LowerLeftArrow;", char.ConvertFromUtf32(0x02199));
            entity.Add("&nlarr;", char.ConvertFromUtf32(0x0219A));
            entity.Add("&nleftarrow;", char.ConvertFromUtf32(0x0219A));
            entity.Add("&nrarr;", char.ConvertFromUtf32(0x0219B));
            entity.Add("&nrightarrow;", char.ConvertFromUtf32(0x0219B));
            entity.Add("&nrarrw;", char.ConvertFromUtf32(0x0219D) + char.ConvertFromUtf32(0x00338));
            entity.Add("&rarrw;", char.ConvertFromUtf32(0x0219D));
            entity.Add("&rightsquigarrow;", char.ConvertFromUtf32(0x0219D));
            entity.Add("&Larr;", char.ConvertFromUtf32(0x0219E));
            entity.Add("&twoheadleftarrow;", char.ConvertFromUtf32(0x0219E));
            entity.Add("&Uarr;", char.ConvertFromUtf32(0x0219F));
            entity.Add("&Rarr;", char.ConvertFromUtf32(0x021A0));
            entity.Add("&twoheadrightarrow;", char.ConvertFromUtf32(0x021A0));
            entity.Add("&Darr;", char.ConvertFromUtf32(0x021A1));
            entity.Add("&larrtl;", char.ConvertFromUtf32(0x021A2));
            entity.Add("&leftarrowtail;", char.ConvertFromUtf32(0x021A2));
            entity.Add("&rarrtl;", char.ConvertFromUtf32(0x021A3));
            entity.Add("&rightarrowtail;", char.ConvertFromUtf32(0x021A3));
            entity.Add("&mapstoleft;", char.ConvertFromUtf32(0x021A4));
            entity.Add("&LeftTeeArrow;", char.ConvertFromUtf32(0x021A4));
            entity.Add("&mapstoup;", char.ConvertFromUtf32(0x021A5));
            entity.Add("&UpTeeArrow;", char.ConvertFromUtf32(0x021A5));
            entity.Add("&mapsto;", char.ConvertFromUtf32(0x021A6));
            entity.Add("&map;", char.ConvertFromUtf32(0x021A6));
            entity.Add("&RightTeeArrow;", char.ConvertFromUtf32(0x021A6));
            entity.Add("&mapstodown;", char.ConvertFromUtf32(0x021A7));
            entity.Add("&DownTeeArrow;", char.ConvertFromUtf32(0x021A7));
            entity.Add("&larrhk;", char.ConvertFromUtf32(0x021A9));
            entity.Add("&hookleftarrow;", char.ConvertFromUtf32(0x021A9));
            entity.Add("&rarrhk;", char.ConvertFromUtf32(0x021AA));
            entity.Add("&hookrightarrow;", char.ConvertFromUtf32(0x021AA));
            entity.Add("&larrlp;", char.ConvertFromUtf32(0x021AB));
            entity.Add("&looparrowleft;", char.ConvertFromUtf32(0x021AB));
            entity.Add("&rarrlp;", char.ConvertFromUtf32(0x021AC));
            entity.Add("&looparrowright;", char.ConvertFromUtf32(0x021AC));
            entity.Add("&harrw;", char.ConvertFromUtf32(0x021AD));
            entity.Add("&leftrightsquigarrow;", char.ConvertFromUtf32(0x021AD));
            entity.Add("&nharr;", char.ConvertFromUtf32(0x021AE));
            entity.Add("&nleftrightarrow;", char.ConvertFromUtf32(0x021AE));
            entity.Add("&lsh;", char.ConvertFromUtf32(0x021B0));
            entity.Add("&Lsh;", char.ConvertFromUtf32(0x021B0));
            entity.Add("&rsh;", char.ConvertFromUtf32(0x021B1));
            entity.Add("&Rsh;", char.ConvertFromUtf32(0x021B1));
            entity.Add("&ldsh;", char.ConvertFromUtf32(0x021B2));
            entity.Add("&rdsh;", char.ConvertFromUtf32(0x021B3));
            entity.Add("&crarr;", char.ConvertFromUtf32(0x021B5));
            entity.Add("&cularr;", char.ConvertFromUtf32(0x021B6));
            entity.Add("&curvearrowleft;", char.ConvertFromUtf32(0x021B6));
            entity.Add("&curarr;", char.ConvertFromUtf32(0x021B7));
            entity.Add("&curvearrowright;", char.ConvertFromUtf32(0x021B7));
            entity.Add("&olarr;", char.ConvertFromUtf32(0x021BA));
            entity.Add("&circlearrowleft;", char.ConvertFromUtf32(0x021BA));
            entity.Add("&orarr;", char.ConvertFromUtf32(0x021BB));
            entity.Add("&circlearrowright;", char.ConvertFromUtf32(0x021BB));
            entity.Add("&lharu;", char.ConvertFromUtf32(0x021BC));
            entity.Add("&leftharpoonup;", char.ConvertFromUtf32(0x021BC));
            entity.Add("&LeftVector;", char.ConvertFromUtf32(0x021BC));
            entity.Add("&lhard;", char.ConvertFromUtf32(0x021BD));
            entity.Add("&DownLeftVector;", char.ConvertFromUtf32(0x021BD));
            entity.Add("&leftharpoondown;", char.ConvertFromUtf32(0x021BD));
            entity.Add("&uharr;", char.ConvertFromUtf32(0x021BE));
            entity.Add("&RightUpVector;", char.ConvertFromUtf32(0x021BE));
            entity.Add("&upharpoonright;", char.ConvertFromUtf32(0x021BE));
            entity.Add("&LeftUpVector;", char.ConvertFromUtf32(0x021BF));
            entity.Add("&uharl;", char.ConvertFromUtf32(0x021BF));
            entity.Add("&upharpoonleft;", char.ConvertFromUtf32(0x021BF));
            entity.Add("&rharu;", char.ConvertFromUtf32(0x021C0));
            entity.Add("&rightharpoonup;", char.ConvertFromUtf32(0x021C0));
            entity.Add("&RightVector;", char.ConvertFromUtf32(0x021C0));
            entity.Add("&rhard;", char.ConvertFromUtf32(0x021C1));
            entity.Add("&DownRightVector;", char.ConvertFromUtf32(0x021C1));
            entity.Add("&rightharpoondown;", char.ConvertFromUtf32(0x021C1));
            entity.Add("&dharr;", char.ConvertFromUtf32(0x021C2));
            entity.Add("&downharpoonright;", char.ConvertFromUtf32(0x021C2));
            entity.Add("&RightDownVector;", char.ConvertFromUtf32(0x021C2));
            entity.Add("&dharl;", char.ConvertFromUtf32(0x021C3));
            entity.Add("&downharpoonleft;", char.ConvertFromUtf32(0x021C3));
            entity.Add("&LeftDownVector;", char.ConvertFromUtf32(0x021C3));
            entity.Add("&rlarr;", char.ConvertFromUtf32(0x021C4));
            entity.Add("&rightleftarrows;", char.ConvertFromUtf32(0x021C4));
            entity.Add("&RightArrowLeftArrow;", char.ConvertFromUtf32(0x021C4));
            entity.Add("&udarr;", char.ConvertFromUtf32(0x021C5));
            entity.Add("&UpArrowDownArrow;", char.ConvertFromUtf32(0x021C5));
            entity.Add("&lrarr;", char.ConvertFromUtf32(0x021C6));
            entity.Add("&leftrightarrows;", char.ConvertFromUtf32(0x021C6));
            entity.Add("&LeftArrowRightArrow;", char.ConvertFromUtf32(0x021C6));
            entity.Add("&llarr;", char.ConvertFromUtf32(0x021C7));
            entity.Add("&leftleftarrows;", char.ConvertFromUtf32(0x021C7));
            entity.Add("&uuarr;", char.ConvertFromUtf32(0x021C8));
            entity.Add("&upuparrows;", char.ConvertFromUtf32(0x021C8));
            entity.Add("&rrarr;", char.ConvertFromUtf32(0x021C9));
            entity.Add("&rightrightarrows;", char.ConvertFromUtf32(0x021C9));
            entity.Add("&ddarr;", char.ConvertFromUtf32(0x021CA));
            entity.Add("&downdownarrows;", char.ConvertFromUtf32(0x021CA));
            entity.Add("&lrhar;", char.ConvertFromUtf32(0x021CB));
            entity.Add("&leftrightharpoons;", char.ConvertFromUtf32(0x021CB));
            entity.Add("&ReverseEquilibrium;", char.ConvertFromUtf32(0x021CB));
            entity.Add("&rlhar;", char.ConvertFromUtf32(0x021CC));
            entity.Add("&Equilibrium;", char.ConvertFromUtf32(0x021CC));
            entity.Add("&rightleftharpoons;", char.ConvertFromUtf32(0x021CC));
            entity.Add("&nlArr;", char.ConvertFromUtf32(0x021CD));
            entity.Add("&nLeftarrow;", char.ConvertFromUtf32(0x021CD));
            entity.Add("&nhArr;", char.ConvertFromUtf32(0x021CE));
            entity.Add("&nLeftrightarrow;", char.ConvertFromUtf32(0x021CE));
            entity.Add("&nrArr;", char.ConvertFromUtf32(0x021CF));
            entity.Add("&nRightarrow;", char.ConvertFromUtf32(0x021CF));
            entity.Add("&lArr;", char.ConvertFromUtf32(0x021D0));
            entity.Add("&DoubleLeftArrow;", char.ConvertFromUtf32(0x021D0));
            entity.Add("&Leftarrow;", char.ConvertFromUtf32(0x021D0));
            entity.Add("&uArr;", char.ConvertFromUtf32(0x021D1));
            entity.Add("&DoubleUpArrow;", char.ConvertFromUtf32(0x021D1));
            entity.Add("&Uparrow;", char.ConvertFromUtf32(0x021D1));
            entity.Add("&rArr;", char.ConvertFromUtf32(0x021D2));
            entity.Add("&DoubleRightArrow;", char.ConvertFromUtf32(0x021D2));
            entity.Add("&Implies;", char.ConvertFromUtf32(0x021D2));
            entity.Add("&Rightarrow;", char.ConvertFromUtf32(0x021D2));
            entity.Add("&dArr;", char.ConvertFromUtf32(0x021D3));
            entity.Add("&DoubleDownArrow;", char.ConvertFromUtf32(0x021D3));
            entity.Add("&Downarrow;", char.ConvertFromUtf32(0x021D3));
            entity.Add("&hArr;", char.ConvertFromUtf32(0x021D4));
            entity.Add("&DoubleLeftRightArrow;", char.ConvertFromUtf32(0x021D4));
            entity.Add("&iff;", char.ConvertFromUtf32(0x021D4));
            entity.Add("&Leftrightarrow;", char.ConvertFromUtf32(0x021D4));
            entity.Add("&vArr;", char.ConvertFromUtf32(0x021D5));
            entity.Add("&DoubleUpDownArrow;", char.ConvertFromUtf32(0x021D5));
            entity.Add("&Updownarrow;", char.ConvertFromUtf32(0x021D5));
            entity.Add("&nwArr;", char.ConvertFromUtf32(0x021D6));
            entity.Add("&neArr;", char.ConvertFromUtf32(0x021D7));
            entity.Add("&seArr;", char.ConvertFromUtf32(0x021D8));
            entity.Add("&swArr;", char.ConvertFromUtf32(0x021D9));
            entity.Add("&lAarr;", char.ConvertFromUtf32(0x021DA));
            entity.Add("&Lleftarrow;", char.ConvertFromUtf32(0x021DA));
            entity.Add("&rAarr;", char.ConvertFromUtf32(0x021DB));
            entity.Add("&Rrightarrow;", char.ConvertFromUtf32(0x021DB));
            entity.Add("&zigrarr;", char.ConvertFromUtf32(0x021DD));
            entity.Add("&larrb;", char.ConvertFromUtf32(0x021E4));
            entity.Add("&LeftArrowBar;", char.ConvertFromUtf32(0x021E4));
            entity.Add("&rarrb;", char.ConvertFromUtf32(0x021E5));
            entity.Add("&RightArrowBar;", char.ConvertFromUtf32(0x021E5));
            entity.Add("&cmdarr;", char.ConvertFromUtf32(0x021E8));
            entity.Add("&duarr;", char.ConvertFromUtf32(0x021F5));
            entity.Add("&DownArrowUpArrow;", char.ConvertFromUtf32(0x021F5));
            entity.Add("&loarr;", char.ConvertFromUtf32(0x021FD));
            entity.Add("&roarr;", char.ConvertFromUtf32(0x021FE));
            entity.Add("&hoarr;", char.ConvertFromUtf32(0x021FF));
            entity.Add("&forall;", char.ConvertFromUtf32(0x02200));
            entity.Add("&ForAll;", char.ConvertFromUtf32(0x02200));
            entity.Add("&comp;", char.ConvertFromUtf32(0x02201));
            entity.Add("&complement;", char.ConvertFromUtf32(0x02201));
            entity.Add("&npart;", char.ConvertFromUtf32(0x02202) + char.ConvertFromUtf32(0x00338));
            entity.Add("&part;", char.ConvertFromUtf32(0x02202));
            entity.Add("&PartialD;", char.ConvertFromUtf32(0x02202));
            entity.Add("&exist;", char.ConvertFromUtf32(0x02203));
            entity.Add("&Exists;", char.ConvertFromUtf32(0x02203));
            entity.Add("&nexist;", char.ConvertFromUtf32(0x02204));
            entity.Add("&nexists;", char.ConvertFromUtf32(0x02204));
            entity.Add("&NotExists;", char.ConvertFromUtf32(0x02204));
            entity.Add("&empty;", char.ConvertFromUtf32(0x02205));
            entity.Add("&emptyset;", char.ConvertFromUtf32(0x02205));
            entity.Add("&emptyv;", char.ConvertFromUtf32(0x02205));
            entity.Add("&varnothing;", char.ConvertFromUtf32(0x02205));
            entity.Add("&nabla;", char.ConvertFromUtf32(0x02207));
            entity.Add("&Del;", char.ConvertFromUtf32(0x02207));
            entity.Add("&in;", char.ConvertFromUtf32(0x02208));
            entity.Add("&Element;", char.ConvertFromUtf32(0x02208));
            entity.Add("&isin;", char.ConvertFromUtf32(0x02208));
            entity.Add("&isinv;", char.ConvertFromUtf32(0x02208));
            entity.Add("&notin;", char.ConvertFromUtf32(0x02209));
            entity.Add("&NotElement;", char.ConvertFromUtf32(0x02209));
            entity.Add("&notinva;", char.ConvertFromUtf32(0x02209));
            entity.Add("&ni;", char.ConvertFromUtf32(0x0220B));
            entity.Add("&niv;", char.ConvertFromUtf32(0x0220B));
            entity.Add("&ReverseElement;", char.ConvertFromUtf32(0x0220B));
            entity.Add("&SuchThat;", char.ConvertFromUtf32(0x0220B));
            entity.Add("&notni;", char.ConvertFromUtf32(0x0220C));
            entity.Add("&notniva;", char.ConvertFromUtf32(0x0220C));
            entity.Add("&NotReverseElement;", char.ConvertFromUtf32(0x0220C));
            entity.Add("&prod;", char.ConvertFromUtf32(0x0220F));
            entity.Add("&Product;", char.ConvertFromUtf32(0x0220F));
            entity.Add("&coprod;", char.ConvertFromUtf32(0x02210));
            entity.Add("&Coproduct;", char.ConvertFromUtf32(0x02210));
            entity.Add("&sum;", char.ConvertFromUtf32(0x02211));
            entity.Add("&Sum;", char.ConvertFromUtf32(0x02211));
            entity.Add("&minus;", char.ConvertFromUtf32(0x02212));
            entity.Add("&mnplus;", char.ConvertFromUtf32(0x02213));
            entity.Add("&mp;", char.ConvertFromUtf32(0x02213));
            entity.Add("&MinusPlus;", char.ConvertFromUtf32(0x02213));
            entity.Add("&dotplus;", char.ConvertFromUtf32(0x02214));
            entity.Add("&plusdo;", char.ConvertFromUtf32(0x02214));
            entity.Add("&setminus;", char.ConvertFromUtf32(0x02216));
            entity.Add("&Backslash;", char.ConvertFromUtf32(0x02216));
            entity.Add("&setmn;", char.ConvertFromUtf32(0x02216));
            entity.Add("&smallsetminus;", char.ConvertFromUtf32(0x02216));
            entity.Add("&ssetmn;", char.ConvertFromUtf32(0x02216));
            entity.Add("&midast;", char.ConvertFromUtf32(0x02217));
            entity.Add("&lowast;", char.ConvertFromUtf32(0x02217));
            entity.Add("&compfn;", char.ConvertFromUtf32(0x02218));
            entity.Add("&SmallCircle;", char.ConvertFromUtf32(0x02218));
            entity.Add("&radic;", char.ConvertFromUtf32(0x0221A));
            entity.Add("&Sqrt;", char.ConvertFromUtf32(0x0221A));
            entity.Add("&prop;", char.ConvertFromUtf32(0x0221D));
            entity.Add("&Proportional;", char.ConvertFromUtf32(0x0221D));
            entity.Add("&propto;", char.ConvertFromUtf32(0x0221D));
            entity.Add("&varpropto;", char.ConvertFromUtf32(0x0221D));
            entity.Add("&vprop;", char.ConvertFromUtf32(0x0221D));
            entity.Add("&infin;", char.ConvertFromUtf32(0x0221E));
            entity.Add("&angrt;", char.ConvertFromUtf32(0x0221F));
            entity.Add("&nang;", char.ConvertFromUtf32(0x02220) + char.ConvertFromUtf32(0x020D2));
            entity.Add("&ang;", char.ConvertFromUtf32(0x02220));
            entity.Add("&angle;", char.ConvertFromUtf32(0x02220));
            entity.Add("&angmsd;", char.ConvertFromUtf32(0x02221));
            entity.Add("&measuredangle;", char.ConvertFromUtf32(0x02221));
            entity.Add("&angsph;", char.ConvertFromUtf32(0x02222));
            entity.Add("&mid;", char.ConvertFromUtf32(0x02223));
            entity.Add("&shortmid;", char.ConvertFromUtf32(0x02223));
            entity.Add("&smid;", char.ConvertFromUtf32(0x02223));
            entity.Add("&VerticalBar;", char.ConvertFromUtf32(0x02223));
            entity.Add("&nmid;", char.ConvertFromUtf32(0x02224));
            entity.Add("&NotVerticalBar;", char.ConvertFromUtf32(0x02224));
            entity.Add("&nshortmid;", char.ConvertFromUtf32(0x02224));
            entity.Add("&nsmid;", char.ConvertFromUtf32(0x02224));
            entity.Add("&par;", char.ConvertFromUtf32(0x02225));
            entity.Add("&DoubleVerticalBar;", char.ConvertFromUtf32(0x02225));
            entity.Add("&parallel;", char.ConvertFromUtf32(0x02225));
            entity.Add("&shortparallel;", char.ConvertFromUtf32(0x02225));
            entity.Add("&spar;", char.ConvertFromUtf32(0x02225));
            entity.Add("&npar;", char.ConvertFromUtf32(0x02226));
            entity.Add("&NotDoubleVerticalBar;", char.ConvertFromUtf32(0x02226));
            entity.Add("&nparallel;", char.ConvertFromUtf32(0x02226));
            entity.Add("&nshortparallel;", char.ConvertFromUtf32(0x02226));
            entity.Add("&nspar;", char.ConvertFromUtf32(0x02226));
            entity.Add("&wedge;", char.ConvertFromUtf32(0x02227));
            entity.Add("&and;", char.ConvertFromUtf32(0x02227));
            entity.Add("&vee;", char.ConvertFromUtf32(0x02228));
            entity.Add("&or;", char.ConvertFromUtf32(0x02228));
            entity.Add("&caps;", char.ConvertFromUtf32(0x02229) + char.ConvertFromUtf32(0x0FE00));
            entity.Add("&cap;", char.ConvertFromUtf32(0x02229));
            entity.Add("&cups;", char.ConvertFromUtf32(0x0222A) + char.ConvertFromUtf32(0x0FE00));
            entity.Add("&cup;", char.ConvertFromUtf32(0x0222A));
            entity.Add("&int;", char.ConvertFromUtf32(0x0222B));
            entity.Add("&Integral;", char.ConvertFromUtf32(0x0222B));
            entity.Add("&Int;", char.ConvertFromUtf32(0x0222C));
            entity.Add("&iiint;", char.ConvertFromUtf32(0x0222D));
            entity.Add("&tint;", char.ConvertFromUtf32(0x0222D));
            entity.Add("&oint;", char.ConvertFromUtf32(0x0222E));
            entity.Add("&conint;", char.ConvertFromUtf32(0x0222E));
            entity.Add("&ContourIntegral;", char.ConvertFromUtf32(0x0222E));
            entity.Add("&Conint;", char.ConvertFromUtf32(0x0222F));
            entity.Add("&DoubleContourIntegral;", char.ConvertFromUtf32(0x0222F));
            entity.Add("&Cconint;", char.ConvertFromUtf32(0x02230));
            entity.Add("&cwint;", char.ConvertFromUtf32(0x02231));
            entity.Add("&cwconint;", char.ConvertFromUtf32(0x02232));
            entity.Add("&ClockwiseContourIntegral;", char.ConvertFromUtf32(0x02232));
            entity.Add("&awconint;", char.ConvertFromUtf32(0x02233));
            entity.Add("&CounterClockwiseContourIntegral;", char.ConvertFromUtf32(0x02233));
            entity.Add("&therefore;", char.ConvertFromUtf32(0x02234));
            entity.Add("&there4;", char.ConvertFromUtf32(0x02234));
            entity.Add("&Therefore;", char.ConvertFromUtf32(0x02234));
            entity.Add("&because;", char.ConvertFromUtf32(0x02235));
            entity.Add("&becaus;", char.ConvertFromUtf32(0x02235));
            entity.Add("&Because;", char.ConvertFromUtf32(0x02235));
            entity.Add("&ratio;", char.ConvertFromUtf32(0x02236));
            entity.Add("&Colon;", char.ConvertFromUtf32(0x02237));
            entity.Add("&Proportion;", char.ConvertFromUtf32(0x02237));
            entity.Add("&dotminus;", char.ConvertFromUtf32(0x02238));
            entity.Add("&minusd;", char.ConvertFromUtf32(0x02238));
            entity.Add("&mDDot;", char.ConvertFromUtf32(0x0223A));
            entity.Add("&homtht;", char.ConvertFromUtf32(0x0223B));
            entity.Add("&nvsim;", char.ConvertFromUtf32(0x0223C) + char.ConvertFromUtf32(0x020D2));
            entity.Add("&sim;", char.ConvertFromUtf32(0x0223C));
            entity.Add("&thicksim;", char.ConvertFromUtf32(0x0223C));
            entity.Add("&thksim;", char.ConvertFromUtf32(0x0223C));
            entity.Add("&Tilde;", char.ConvertFromUtf32(0x0223C));
            entity.Add("&race;", char.ConvertFromUtf32(0x0223D) + char.ConvertFromUtf32(0x00331));
            entity.Add("&backsim;", char.ConvertFromUtf32(0x0223D));
            entity.Add("&bsim;", char.ConvertFromUtf32(0x0223D));
            entity.Add("&acE;", char.ConvertFromUtf32(0x0223E) + char.ConvertFromUtf32(0x00333));
            entity.Add("&ac;", char.ConvertFromUtf32(0x0223E));
            entity.Add("&mstpos;", char.ConvertFromUtf32(0x0223E));
            entity.Add("&acd;", char.ConvertFromUtf32(0x0223F));
            entity.Add("&wr;", char.ConvertFromUtf32(0x02240));
            entity.Add("&VerticalTilde;", char.ConvertFromUtf32(0x02240));
            entity.Add("&wreath;", char.ConvertFromUtf32(0x02240));
            entity.Add("&nsim;", char.ConvertFromUtf32(0x02241));
            entity.Add("&NotTilde;", char.ConvertFromUtf32(0x02241));
            entity.Add("&nesim;", char.ConvertFromUtf32(0x02242) + char.ConvertFromUtf32(0x00338));
            entity.Add("&NotEqualTilde;", char.ConvertFromUtf32(0x02242) + char.ConvertFromUtf32(0x00338));
            entity.Add("&eqsim;", char.ConvertFromUtf32(0x02242));
            entity.Add("&EqualTilde;", char.ConvertFromUtf32(0x02242));
            entity.Add("&esim;", char.ConvertFromUtf32(0x02242));
            entity.Add("&sime;", char.ConvertFromUtf32(0x02243));
            entity.Add("&simeq;", char.ConvertFromUtf32(0x02243));
            entity.Add("&TildeEqual;", char.ConvertFromUtf32(0x02243));
            entity.Add("&nsime;", char.ConvertFromUtf32(0x02244));
            entity.Add("&NotTildeEqual;", char.ConvertFromUtf32(0x02244));
            entity.Add("&nsimeq;", char.ConvertFromUtf32(0x02244));
            entity.Add("&cong;", char.ConvertFromUtf32(0x02245));
            entity.Add("&TildeFullEqual;", char.ConvertFromUtf32(0x02245));
            entity.Add("&simne;", char.ConvertFromUtf32(0x02246));
            entity.Add("&ncong;", char.ConvertFromUtf32(0x02247));
            entity.Add("&NotTildeFullEqual;", char.ConvertFromUtf32(0x02247));
            entity.Add("&ap;", char.ConvertFromUtf32(0x02248));
            entity.Add("&approx;", char.ConvertFromUtf32(0x02248));
            entity.Add("&asymp;", char.ConvertFromUtf32(0x02248));
            entity.Add("&thickapprox;", char.ConvertFromUtf32(0x02248));
            entity.Add("&thkap;", char.ConvertFromUtf32(0x02248));
            entity.Add("&TildeTilde;", char.ConvertFromUtf32(0x02248));
            entity.Add("&nap;", char.ConvertFromUtf32(0x02249));
            entity.Add("&napprox;", char.ConvertFromUtf32(0x02249));
            entity.Add("&NotTildeTilde;", char.ConvertFromUtf32(0x02249));
            entity.Add("&ape;", char.ConvertFromUtf32(0x0224A));
            entity.Add("&approxeq;", char.ConvertFromUtf32(0x0224A));
            entity.Add("&napid;", char.ConvertFromUtf32(0x0224B) + char.ConvertFromUtf32(0x00338));
            entity.Add("&apid;", char.ConvertFromUtf32(0x0224B));
            entity.Add("&bcong;", char.ConvertFromUtf32(0x0224C));
            entity.Add("&backcong;", char.ConvertFromUtf32(0x0224C));
            entity.Add("&nvap;", char.ConvertFromUtf32(0x0224D) + char.ConvertFromUtf32(0x020D2));
            entity.Add("&asympeq;", char.ConvertFromUtf32(0x0224D));
            entity.Add("&CupCap;", char.ConvertFromUtf32(0x0224D));
            entity.Add("&nbump;", char.ConvertFromUtf32(0x0224E) + char.ConvertFromUtf32(0x00338));
            entity.Add("&NotHumpDownHump;", char.ConvertFromUtf32(0x0224E) + char.ConvertFromUtf32(0x00338));
            entity.Add("&bump;", char.ConvertFromUtf32(0x0224E));
            entity.Add("&Bumpeq;", char.ConvertFromUtf32(0x0224E));
            entity.Add("&HumpDownHump;", char.ConvertFromUtf32(0x0224E));
            entity.Add("&nbumpe;", char.ConvertFromUtf32(0x0224F) + char.ConvertFromUtf32(0x00338));
            entity.Add("&NotHumpEqual;", char.ConvertFromUtf32(0x0224F) + char.ConvertFromUtf32(0x00338));
            entity.Add("&bumpe;", char.ConvertFromUtf32(0x0224F));
            entity.Add("&bumpeq;", char.ConvertFromUtf32(0x0224F));
            entity.Add("&HumpEqual;", char.ConvertFromUtf32(0x0224F));
            entity.Add("&nedot;", char.ConvertFromUtf32(0x02250) + char.ConvertFromUtf32(0x00338));
            entity.Add("&doteq;", char.ConvertFromUtf32(0x02250));
            entity.Add("&DotEqual;", char.ConvertFromUtf32(0x02250));
            entity.Add("&esdot;", char.ConvertFromUtf32(0x02250));
            entity.Add("&doteqdot;", char.ConvertFromUtf32(0x02251));
            entity.Add("&eDot;", char.ConvertFromUtf32(0x02251));
            entity.Add("&efDot;", char.ConvertFromUtf32(0x02252));
            entity.Add("&fallingdotseq;", char.ConvertFromUtf32(0x02252));
            entity.Add("&erDot;", char.ConvertFromUtf32(0x02253));
            entity.Add("&risingdotseq;", char.ConvertFromUtf32(0x02253));
            entity.Add("&colone;", char.ConvertFromUtf32(0x02254));
            entity.Add("&Assign;", char.ConvertFromUtf32(0x02254));
            entity.Add("&coloneq;", char.ConvertFromUtf32(0x02254));
            entity.Add("&ecolon;", char.ConvertFromUtf32(0x02255));
            entity.Add("&eqcolon;", char.ConvertFromUtf32(0x02255));
            entity.Add("&ecir;", char.ConvertFromUtf32(0x02256));
            entity.Add("&eqcirc;", char.ConvertFromUtf32(0x02256));
            entity.Add("&cire;", char.ConvertFromUtf32(0x02257));
            entity.Add("&circeq;", char.ConvertFromUtf32(0x02257));
            entity.Add("&veeeq;", char.ConvertFromUtf32(0x0225A));
            entity.Add("&wedgeq;", char.ConvertFromUtf32(0x02259));
            entity.Add("&trie;", char.ConvertFromUtf32(0x0225C));
            entity.Add("&triangleq;", char.ConvertFromUtf32(0x0225C));
            entity.Add("&equest;", char.ConvertFromUtf32(0x0225F));
            entity.Add("&questeq;", char.ConvertFromUtf32(0x0225F));
            entity.Add("&ne;", char.ConvertFromUtf32(0x02260));
            entity.Add("&NotEqual;", char.ConvertFromUtf32(0x02260));
            entity.Add("&bnequiv;", char.ConvertFromUtf32(0x02261) + char.ConvertFromUtf32(0x020E5));
            entity.Add("&equiv;", char.ConvertFromUtf32(0x02261));
            entity.Add("&Congruent;", char.ConvertFromUtf32(0x02261));
            entity.Add("&nequiv;", char.ConvertFromUtf32(0x02262));
            entity.Add("&NotCongruent;", char.ConvertFromUtf32(0x02262));
            entity.Add("&nvle;", char.ConvertFromUtf32(0x02264) + char.ConvertFromUtf32(0x020D2));
            entity.Add("&le;", char.ConvertFromUtf32(0x02264));
            entity.Add("&leq;", char.ConvertFromUtf32(0x02264));
            entity.Add("&nvge;", char.ConvertFromUtf32(0x02265) + char.ConvertFromUtf32(0x020D2));
            entity.Add("&ge;", char.ConvertFromUtf32(0x02265));
            entity.Add("&geq;", char.ConvertFromUtf32(0x02265));
            entity.Add("&GreaterEqual;", char.ConvertFromUtf32(0x02265));
            entity.Add("&nleqq;", char.ConvertFromUtf32(0x02266) + char.ConvertFromUtf32(0x00338));
            entity.Add("&nlE;", char.ConvertFromUtf32(0x02266) + char.ConvertFromUtf32(0x00338));
            entity.Add("&leqq;", char.ConvertFromUtf32(0x02266));
            entity.Add("&lE;", char.ConvertFromUtf32(0x02266));
            entity.Add("&LessFullEqual;", char.ConvertFromUtf32(0x02266));
            entity.Add("&ngeqq;", char.ConvertFromUtf32(0x02267) + char.ConvertFromUtf32(0x00338));
            entity.Add("&ngE;", char.ConvertFromUtf32(0x02267) + char.ConvertFromUtf32(0x00338));
            entity.Add("&NotGreaterFullEqual;", char.ConvertFromUtf32(0x02267) + char.ConvertFromUtf32(0x00338));
            entity.Add("&geqq;", char.ConvertFromUtf32(0x02267));
            entity.Add("&gE;", char.ConvertFromUtf32(0x02267));
            entity.Add("&GreaterFullEqual;", char.ConvertFromUtf32(0x02267));
            entity.Add("&lvertneqq;", char.ConvertFromUtf32(0x02268) + char.ConvertFromUtf32(0x0FE00));
            entity.Add("&lvnE;", char.ConvertFromUtf32(0x02268) + char.ConvertFromUtf32(0x0FE00));
            entity.Add("&lneqq;", char.ConvertFromUtf32(0x02268));
            entity.Add("&lnE;", char.ConvertFromUtf32(0x02268));
            entity.Add("&gvertneqq;", char.ConvertFromUtf32(0x02269) + char.ConvertFromUtf32(0x0FE00));
            entity.Add("&gvnE;", char.ConvertFromUtf32(0x02269) + char.ConvertFromUtf32(0x0FE00));
            entity.Add("&gneqq;", char.ConvertFromUtf32(0x02269));
            entity.Add("&gnE;", char.ConvertFromUtf32(0x02269));
            entity.Add("&nLtv;", char.ConvertFromUtf32(0x0226A) + char.ConvertFromUtf32(0x00338));
            entity.Add("&NotLessLess;", char.ConvertFromUtf32(0x0226A) + char.ConvertFromUtf32(0x00338));
            entity.Add("&nLt;", char.ConvertFromUtf32(0x0226A) + char.ConvertFromUtf32(0x020D2));
            entity.Add("&ll;", char.ConvertFromUtf32(0x0226A));
            entity.Add("&Lt;", char.ConvertFromUtf32(0x0226A));
            entity.Add("&NestedLessLess;", char.ConvertFromUtf32(0x0226A));
            entity.Add("&nGtv;", char.ConvertFromUtf32(0x0226B) + char.ConvertFromUtf32(0x00338));
            entity.Add("&NotGreaterGreater;", char.ConvertFromUtf32(0x0226B) + char.ConvertFromUtf32(0x00338));
            entity.Add("&nGt;", char.ConvertFromUtf32(0x0226B) + char.ConvertFromUtf32(0x020D2));
            entity.Add("&gg;", char.ConvertFromUtf32(0x0226B));
            entity.Add("&Gt;", char.ConvertFromUtf32(0x0226B));
            entity.Add("&NestedGreaterGreater;", char.ConvertFromUtf32(0x0226B));
            entity.Add("&between;", char.ConvertFromUtf32(0x0226C));
            entity.Add("&twixt;", char.ConvertFromUtf32(0x0226C));
            entity.Add("&NotCupCap;", char.ConvertFromUtf32(0x0226D));
            entity.Add("&nlt;", char.ConvertFromUtf32(0x0226E));
            entity.Add("&nless;", char.ConvertFromUtf32(0x0226E));
            entity.Add("&NotLess;", char.ConvertFromUtf32(0x0226E));
            entity.Add("&ngt;", char.ConvertFromUtf32(0x0226F));
            entity.Add("&ngtr;", char.ConvertFromUtf32(0x0226F));
            entity.Add("&NotGreater;", char.ConvertFromUtf32(0x0226F));
            entity.Add("&nle;", char.ConvertFromUtf32(0x02270));
            entity.Add("&nleq;", char.ConvertFromUtf32(0x02270));
            entity.Add("&NotLessEqual;", char.ConvertFromUtf32(0x02270));
            entity.Add("&nge;", char.ConvertFromUtf32(0x02271));
            entity.Add("&ngeq;", char.ConvertFromUtf32(0x02271));
            entity.Add("&NotGreaterEqual;", char.ConvertFromUtf32(0x02271));
            entity.Add("&lsim;", char.ConvertFromUtf32(0x02272));
            entity.Add("&lesssim;", char.ConvertFromUtf32(0x02272));
            entity.Add("&LessTilde;", char.ConvertFromUtf32(0x02272));
            entity.Add("&gsim;", char.ConvertFromUtf32(0x02273));
            entity.Add("&GreaterTilde;", char.ConvertFromUtf32(0x02273));
            entity.Add("&gtrsim;", char.ConvertFromUtf32(0x02273));
            entity.Add("&nlsim;", char.ConvertFromUtf32(0x02274));
            entity.Add("&NotLessTilde;", char.ConvertFromUtf32(0x02274));
            entity.Add("&ngsim;", char.ConvertFromUtf32(0x02275));
            entity.Add("&NotGreaterTilde;", char.ConvertFromUtf32(0x02275));
            entity.Add("&lg;", char.ConvertFromUtf32(0x02276));
            entity.Add("&LessGreater;", char.ConvertFromUtf32(0x02276));
            entity.Add("&lessgtr;", char.ConvertFromUtf32(0x02276));
            entity.Add("&gl;", char.ConvertFromUtf32(0x02277));
            entity.Add("&GreaterLess;", char.ConvertFromUtf32(0x02277));
            entity.Add("&gtrless;", char.ConvertFromUtf32(0x02277));
            entity.Add("&ntlg;", char.ConvertFromUtf32(0x02278));
            entity.Add("&NotLessGreater;", char.ConvertFromUtf32(0x02278));
            entity.Add("&NotGreaterLess;", char.ConvertFromUtf32(0x02279));
            entity.Add("&ntgl;", char.ConvertFromUtf32(0x02279));
            entity.Add("&pr;", char.ConvertFromUtf32(0x0227A));
            entity.Add("&prec;", char.ConvertFromUtf32(0x0227A));
            entity.Add("&Precedes;", char.ConvertFromUtf32(0x0227A));
            entity.Add("&sc;", char.ConvertFromUtf32(0x0227B));
            entity.Add("&succ;", char.ConvertFromUtf32(0x0227B));
            entity.Add("&Succeeds;", char.ConvertFromUtf32(0x0227B));
            entity.Add("&prcue;", char.ConvertFromUtf32(0x0227C));
            entity.Add("&preccurlyeq;", char.ConvertFromUtf32(0x0227C));
            entity.Add("&PrecedesSlantEqual;", char.ConvertFromUtf32(0x0227C));
            entity.Add("&sccue;", char.ConvertFromUtf32(0x0227D));
            entity.Add("&succcurlyeq;", char.ConvertFromUtf32(0x0227D));
            entity.Add("&SucceedsSlantEqual;", char.ConvertFromUtf32(0x0227D));
            entity.Add("&prsim;", char.ConvertFromUtf32(0x0227E));
            entity.Add("&PrecedesTilde;", char.ConvertFromUtf32(0x0227E));
            entity.Add("&precsim;", char.ConvertFromUtf32(0x0227E));
            entity.Add("&NotSucceedsTilde;", char.ConvertFromUtf32(0x0227F) + char.ConvertFromUtf32(0x00338));
            entity.Add("&scsim;", char.ConvertFromUtf32(0x0227F));
            entity.Add("&SucceedsTilde;", char.ConvertFromUtf32(0x0227F));
            entity.Add("&succsim;", char.ConvertFromUtf32(0x0227F));
            entity.Add("&npr;", char.ConvertFromUtf32(0x02280));
            entity.Add("&NotPrecedes;", char.ConvertFromUtf32(0x02280));
            entity.Add("&nprec;", char.ConvertFromUtf32(0x02280));
            entity.Add("&nsc;", char.ConvertFromUtf32(0x02281));
            entity.Add("&NotSucceeds;", char.ConvertFromUtf32(0x02281));
            entity.Add("&nsucc;", char.ConvertFromUtf32(0x02281));
            entity.Add("&nsubset;", char.ConvertFromUtf32(0x02282) + char.ConvertFromUtf32(0x020D2));
            entity.Add("&NotSubset;", char.ConvertFromUtf32(0x02282) + char.ConvertFromUtf32(0x020D2));
            entity.Add("&vnsub;", char.ConvertFromUtf32(0x02282) + char.ConvertFromUtf32(0x020D2));
            entity.Add("&sub;", char.ConvertFromUtf32(0x02282));
            entity.Add("&subset;", char.ConvertFromUtf32(0x02282));
            entity.Add("&nsupset;", char.ConvertFromUtf32(0x02283) + char.ConvertFromUtf32(0x020D2));
            entity.Add("&NotSuperset;", char.ConvertFromUtf32(0x02283) + char.ConvertFromUtf32(0x020D2));
            entity.Add("&vnsup;", char.ConvertFromUtf32(0x02283) + char.ConvertFromUtf32(0x020D2));
            entity.Add("&sup;", char.ConvertFromUtf32(0x02283));
            entity.Add("&Superset;", char.ConvertFromUtf32(0x02283));
            entity.Add("&supset;", char.ConvertFromUtf32(0x02283));
            entity.Add("&nsub;", char.ConvertFromUtf32(0x02284));
            entity.Add("&nsup;", char.ConvertFromUtf32(0x02285));
            entity.Add("&sube;", char.ConvertFromUtf32(0x02286));
            entity.Add("&subseteq;", char.ConvertFromUtf32(0x02286));
            entity.Add("&SubsetEqual;", char.ConvertFromUtf32(0x02286));
            entity.Add("&supe;", char.ConvertFromUtf32(0x02287));
            entity.Add("&SupersetEqual;", char.ConvertFromUtf32(0x02287));
            entity.Add("&supseteq;", char.ConvertFromUtf32(0x02287));
            entity.Add("&nsube;", char.ConvertFromUtf32(0x02288));
            entity.Add("&NotSubsetEqual;", char.ConvertFromUtf32(0x02288));
            entity.Add("&nsubseteq;", char.ConvertFromUtf32(0x02288));
            entity.Add("&nsupe;", char.ConvertFromUtf32(0x02289));
            entity.Add("&NotSupersetEqual;", char.ConvertFromUtf32(0x02289));
            entity.Add("&nsupseteq;", char.ConvertFromUtf32(0x02289));
            entity.Add("&vsubne;", char.ConvertFromUtf32(0x0228A) + char.ConvertFromUtf32(0x0FE00));
            entity.Add("&varsubsetneq;", char.ConvertFromUtf32(0x0228A) + char.ConvertFromUtf32(0x0FE00));
            entity.Add("&subne;", char.ConvertFromUtf32(0x0228A));
            entity.Add("&subsetneq;", char.ConvertFromUtf32(0x0228A));
            entity.Add("&vsupne;", char.ConvertFromUtf32(0x0228B) + char.ConvertFromUtf32(0x0FE00));
            entity.Add("&varsupsetneq;", char.ConvertFromUtf32(0x0228B) + char.ConvertFromUtf32(0x0FE00));
            entity.Add("&supne;", char.ConvertFromUtf32(0x0228B));
            entity.Add("&supsetneq;", char.ConvertFromUtf32(0x0228B));
            entity.Add("&cupdot;", char.ConvertFromUtf32(0x0228D));
            entity.Add("&uplus;", char.ConvertFromUtf32(0x0228E));
            entity.Add("&UnionPlus;", char.ConvertFromUtf32(0x0228E));
            entity.Add("&NotSquareSubset;", char.ConvertFromUtf32(0x0228F) + char.ConvertFromUtf32(0x00338));
            entity.Add("&sqsub;", char.ConvertFromUtf32(0x0228F));
            entity.Add("&sqsubset;", char.ConvertFromUtf32(0x0228F));
            entity.Add("&SquareSubset;", char.ConvertFromUtf32(0x0228F));
            entity.Add("&NotSquareSuperset;", char.ConvertFromUtf32(0x02290) + char.ConvertFromUtf32(0x00338));
            entity.Add("&sqsup;", char.ConvertFromUtf32(0x02290));
            entity.Add("&sqsupset;", char.ConvertFromUtf32(0x02290));
            entity.Add("&SquareSuperset;", char.ConvertFromUtf32(0x02290));
            entity.Add("&sqsube;", char.ConvertFromUtf32(0x02291));
            entity.Add("&sqsubseteq;", char.ConvertFromUtf32(0x02291));
            entity.Add("&SquareSubsetEqual;", char.ConvertFromUtf32(0x02291));
            entity.Add("&sqsupe;", char.ConvertFromUtf32(0x02292));
            entity.Add("&sqsupseteq;", char.ConvertFromUtf32(0x02292));
            entity.Add("&SquareSupersetEqual;", char.ConvertFromUtf32(0x02292));
            entity.Add("&sqcaps;", char.ConvertFromUtf32(0x02293) + char.ConvertFromUtf32(0x0FE00));
            entity.Add("&sqcap;", char.ConvertFromUtf32(0x02293));
            entity.Add("&SquareIntersection;", char.ConvertFromUtf32(0x02293));
            entity.Add("&sqcups;", char.ConvertFromUtf32(0x02294) + char.ConvertFromUtf32(0x0FE00));
            entity.Add("&sqcup;", char.ConvertFromUtf32(0x02294));
            entity.Add("&SquareUnion;", char.ConvertFromUtf32(0x02294));
            entity.Add("&oplus;", char.ConvertFromUtf32(0x02295));
            entity.Add("&CirclePlus;", char.ConvertFromUtf32(0x02295));
            entity.Add("&CircleMinus;", char.ConvertFromUtf32(0x02296));
            entity.Add("&ominus;", char.ConvertFromUtf32(0x02296));
            entity.Add("&otimes;", char.ConvertFromUtf32(0x02297));
            entity.Add("&CircleTimes;", char.ConvertFromUtf32(0x02297));
            entity.Add("&osol;", char.ConvertFromUtf32(0x02298));
            entity.Add("&odot;", char.ConvertFromUtf32(0x02299));
            entity.Add("&CircleDot;", char.ConvertFromUtf32(0x02299));
            entity.Add("&ocir;", char.ConvertFromUtf32(0x0229A));
            entity.Add("&circledcirc;", char.ConvertFromUtf32(0x0229A));
            entity.Add("&oast;", char.ConvertFromUtf32(0x0229B));
            entity.Add("&circledast;", char.ConvertFromUtf32(0x0229B));
            entity.Add("&odash;", char.ConvertFromUtf32(0x0229D));
            entity.Add("&circleddash;", char.ConvertFromUtf32(0x0229D));
            entity.Add("&plusb;", char.ConvertFromUtf32(0x0229E));
            entity.Add("&boxplus;", char.ConvertFromUtf32(0x0229E));
            entity.Add("&minusb;", char.ConvertFromUtf32(0x0229F));
            entity.Add("&boxminus;", char.ConvertFromUtf32(0x0229F));
            entity.Add("&timesb;", char.ConvertFromUtf32(0x022A0));
            entity.Add("&boxtimes;", char.ConvertFromUtf32(0x022A0));
            entity.Add("&sdotb;", char.ConvertFromUtf32(0x022A1));
            entity.Add("&dotsquare;", char.ConvertFromUtf32(0x022A1));
            entity.Add("&vdash;", char.ConvertFromUtf32(0x022A2));
            entity.Add("&RightTee;", char.ConvertFromUtf32(0x022A2));
            entity.Add("&dashv;", char.ConvertFromUtf32(0x022A3));
            entity.Add("&LeftTee;", char.ConvertFromUtf32(0x022A3));
            entity.Add("&top;", char.ConvertFromUtf32(0x022A4));
            entity.Add("&DownTee;", char.ConvertFromUtf32(0x022A4));
            entity.Add("&bot;", char.ConvertFromUtf32(0x022A5));
            entity.Add("&bottom;", char.ConvertFromUtf32(0x022A5));
            entity.Add("&perp;", char.ConvertFromUtf32(0x022A5));
            entity.Add("&UpTee;", char.ConvertFromUtf32(0x022A5));
            entity.Add("&models;", char.ConvertFromUtf32(0x022A7));
            entity.Add("&vDash;", char.ConvertFromUtf32(0x022A8));
            entity.Add("&DoubleRightTee;", char.ConvertFromUtf32(0x022A8));
            entity.Add("&Vdash;", char.ConvertFromUtf32(0x022A9));
            entity.Add("&Vvdash;", char.ConvertFromUtf32(0x022AA));
            entity.Add("&VDash;", char.ConvertFromUtf32(0x022AB));
            entity.Add("&nvdash;", char.ConvertFromUtf32(0x022AC));
            entity.Add("&nvDash;", char.ConvertFromUtf32(0x022AD));
            entity.Add("&nVdash;", char.ConvertFromUtf32(0x022AE));
            entity.Add("&nVDash;", char.ConvertFromUtf32(0x022AF));
            entity.Add("&prurel;", char.ConvertFromUtf32(0x022B0));
            entity.Add("&vltri;", char.ConvertFromUtf32(0x022B2));
            entity.Add("&LeftTriangle;", char.ConvertFromUtf32(0x022B2));
            entity.Add("&vartriangleleft;", char.ConvertFromUtf32(0x022B2));
            entity.Add("&vrtri;", char.ConvertFromUtf32(0x022B3));
            entity.Add("&RightTriangle;", char.ConvertFromUtf32(0x022B3));
            entity.Add("&vartriangleright;", char.ConvertFromUtf32(0x022B3));
            entity.Add("&nvltrie;", char.ConvertFromUtf32(0x022B4) + char.ConvertFromUtf32(0x020D2));
            entity.Add("&ltrie;", char.ConvertFromUtf32(0x022B4));
            entity.Add("&LeftTriangleEqual;", char.ConvertFromUtf32(0x022B4));
            entity.Add("&trianglelefteq;", char.ConvertFromUtf32(0x022B4));
            entity.Add("&nvrtrie;", char.ConvertFromUtf32(0x022B5) + char.ConvertFromUtf32(0x020D2));
            entity.Add("&rtrie;", char.ConvertFromUtf32(0x022B5));
            entity.Add("&RightTriangleEqual;", char.ConvertFromUtf32(0x022B5));
            entity.Add("&trianglerighteq;", char.ConvertFromUtf32(0x022B5));
            entity.Add("&origof;", char.ConvertFromUtf32(0x022B6));
            entity.Add("&imof;", char.ConvertFromUtf32(0x022B7));
            entity.Add("&multimap;", char.ConvertFromUtf32(0x022B8));
            entity.Add("&mumap;", char.ConvertFromUtf32(0x022B8));
            entity.Add("&hercon;", char.ConvertFromUtf32(0x022B9));
            entity.Add("&intcal;", char.ConvertFromUtf32(0x022BA));
            entity.Add("&intercal;", char.ConvertFromUtf32(0x022BA));
            entity.Add("&veebar;", char.ConvertFromUtf32(0x022BB));
            entity.Add("&barvee;", char.ConvertFromUtf32(0x022BD));
            entity.Add("&angrtvb;", char.ConvertFromUtf32(0x022BE));
            entity.Add("&lrtri;", char.ConvertFromUtf32(0x022BF));
            entity.Add("&xwedge;", char.ConvertFromUtf32(0x022C0));
            entity.Add("&bigwedge;", char.ConvertFromUtf32(0x022C0));
            entity.Add("&Wedge;", char.ConvertFromUtf32(0x022C0));
            entity.Add("&xvee;", char.ConvertFromUtf32(0x022C1));
            entity.Add("&bigvee;", char.ConvertFromUtf32(0x022C1));
            entity.Add("&Vee;", char.ConvertFromUtf32(0x022C1));
            entity.Add("&xcap;", char.ConvertFromUtf32(0x022C2));
            entity.Add("&bigcap;", char.ConvertFromUtf32(0x022C2));
            entity.Add("&Intersection;", char.ConvertFromUtf32(0x022C2));
            entity.Add("&xcup;", char.ConvertFromUtf32(0x022C3));
            entity.Add("&bigcup;", char.ConvertFromUtf32(0x022C3));
            entity.Add("&Union;", char.ConvertFromUtf32(0x022C3));
            entity.Add("&diam;", char.ConvertFromUtf32(0x022C4));
            entity.Add("&diamond;", char.ConvertFromUtf32(0x022C4));
            entity.Add("&Diamond;", char.ConvertFromUtf32(0x022C4));
            entity.Add("&sdot;", char.ConvertFromUtf32(0x022C5));
            entity.Add("&sstarf;", char.ConvertFromUtf32(0x022C6));
            entity.Add("&Star;", char.ConvertFromUtf32(0x022C6));
            entity.Add("&divonx;", char.ConvertFromUtf32(0x022C7));
            entity.Add("&divideontimes;", char.ConvertFromUtf32(0x022C7));
            entity.Add("&bowtie;", char.ConvertFromUtf32(0x022C8));
            entity.Add("&ltimes;", char.ConvertFromUtf32(0x022C9));
            entity.Add("&rtimes;", char.ConvertFromUtf32(0x022CA));
            entity.Add("&lthree;", char.ConvertFromUtf32(0x022CB));
            entity.Add("&leftthreetimes;", char.ConvertFromUtf32(0x022CB));
            entity.Add("&rthree;", char.ConvertFromUtf32(0x022CC));
            entity.Add("&rightthreetimes;", char.ConvertFromUtf32(0x022CC));
            entity.Add("&bsime;", char.ConvertFromUtf32(0x022CD));
            entity.Add("&backsimeq;", char.ConvertFromUtf32(0x022CD));
            entity.Add("&cuvee;", char.ConvertFromUtf32(0x022CE));
            entity.Add("&curlyvee;", char.ConvertFromUtf32(0x022CE));
            entity.Add("&cuwed;", char.ConvertFromUtf32(0x022CF));
            entity.Add("&curlywedge;", char.ConvertFromUtf32(0x022CF));
            entity.Add("&Sub;", char.ConvertFromUtf32(0x022D0));
            entity.Add("&Subset;", char.ConvertFromUtf32(0x022D0));
            entity.Add("&Sup;", char.ConvertFromUtf32(0x022D1));
            entity.Add("&Supset;", char.ConvertFromUtf32(0x022D1));
            entity.Add("&Cap;", char.ConvertFromUtf32(0x022D2));
            entity.Add("&Cup;", char.ConvertFromUtf32(0x022D3));
            entity.Add("&fork;", char.ConvertFromUtf32(0x022D4));
            entity.Add("&pitchfork;", char.ConvertFromUtf32(0x022D4));
            entity.Add("&epar;", char.ConvertFromUtf32(0x022D5));
            entity.Add("&ltdot;", char.ConvertFromUtf32(0x022D6));
            entity.Add("&lessdot;", char.ConvertFromUtf32(0x022D6));
            entity.Add("&gtdot;", char.ConvertFromUtf32(0x022D7));
            entity.Add("&gtrdot;", char.ConvertFromUtf32(0x022D7));
            entity.Add("&nLl;", char.ConvertFromUtf32(0x022D8) + char.ConvertFromUtf32(0x00338));
            entity.Add("&Ll;", char.ConvertFromUtf32(0x022D8));
            entity.Add("&nGg;", char.ConvertFromUtf32(0x022D9) + char.ConvertFromUtf32(0x00338));
            entity.Add("&ggg;", char.ConvertFromUtf32(0x022D9));
            entity.Add("&Gg;", char.ConvertFromUtf32(0x022D9));
            entity.Add("&lesg;", char.ConvertFromUtf32(0x022DA) + char.ConvertFromUtf32(0x0FE00));
            entity.Add("&leg;", char.ConvertFromUtf32(0x022DA));
            entity.Add("&lesseqgtr;", char.ConvertFromUtf32(0x022DA));
            entity.Add("&LessEqualGreater;", char.ConvertFromUtf32(0x022DA));
            entity.Add("&gesl;", char.ConvertFromUtf32(0x022DB) + char.ConvertFromUtf32(0x0FE00));
            entity.Add("&gel;", char.ConvertFromUtf32(0x022DB));
            entity.Add("&GreaterEqualLess;", char.ConvertFromUtf32(0x022DB));
            entity.Add("&gtreqless;", char.ConvertFromUtf32(0x022DB));
            entity.Add("&cuepr;", char.ConvertFromUtf32(0x022DE));
            entity.Add("&curlyeqprec;", char.ConvertFromUtf32(0x022DE));
            entity.Add("&cuesc;", char.ConvertFromUtf32(0x022DF));
            entity.Add("&curlyeqsucc;", char.ConvertFromUtf32(0x022DF));
            entity.Add("&nprcue;", char.ConvertFromUtf32(0x022E0));
            entity.Add("&NotPrecedesSlantEqual;", char.ConvertFromUtf32(0x022E0));
            entity.Add("&nsccue;", char.ConvertFromUtf32(0x022E1));
            entity.Add("&NotSucceedsSlantEqual;", char.ConvertFromUtf32(0x022E1));
            entity.Add("&nsqsube;", char.ConvertFromUtf32(0x022E2));
            entity.Add("&NotSquareSubsetEqual;", char.ConvertFromUtf32(0x022E2));
            entity.Add("&nsqsupe;", char.ConvertFromUtf32(0x022E3));
            entity.Add("&NotSquareSupersetEqual;", char.ConvertFromUtf32(0x022E3));
            entity.Add("&lnsim;", char.ConvertFromUtf32(0x022E6));
            entity.Add("&gnsim;", char.ConvertFromUtf32(0x022E7));
            entity.Add("&prnsim;", char.ConvertFromUtf32(0x022E8));
            entity.Add("&precnsim;", char.ConvertFromUtf32(0x022E8));
            entity.Add("&scnsim;", char.ConvertFromUtf32(0x022E9));
            entity.Add("&succnsim;", char.ConvertFromUtf32(0x022E9));
            entity.Add("&nltri;", char.ConvertFromUtf32(0x022EA));
            entity.Add("&NotLeftTriangle;", char.ConvertFromUtf32(0x022EA));
            entity.Add("&ntriangleleft;", char.ConvertFromUtf32(0x022EA));
            entity.Add("&nrtri;", char.ConvertFromUtf32(0x022EB));
            entity.Add("&NotRightTriangle;", char.ConvertFromUtf32(0x022EB));
            entity.Add("&ntriangleright;", char.ConvertFromUtf32(0x022EB));
            entity.Add("&nltrie;", char.ConvertFromUtf32(0x022EC));
            entity.Add("&NotLeftTriangleEqual;", char.ConvertFromUtf32(0x022EC));
            entity.Add("&ntrianglelefteq;", char.ConvertFromUtf32(0x022EC));
            entity.Add("&nrtrie;", char.ConvertFromUtf32(0x022ED));
            entity.Add("&NotRightTriangleEqual;", char.ConvertFromUtf32(0x022ED));
            entity.Add("&ntrianglerighteq;", char.ConvertFromUtf32(0x022ED));
            entity.Add("&vellip;", char.ConvertFromUtf32(0x022EE));
            entity.Add("&ctdot;", char.ConvertFromUtf32(0x022EF));
            entity.Add("&utdot;", char.ConvertFromUtf32(0x022F0));
            entity.Add("&dtdot;", char.ConvertFromUtf32(0x022F1));
            entity.Add("&disin;", char.ConvertFromUtf32(0x022F2));
            entity.Add("&isinsv;", char.ConvertFromUtf32(0x022F3));
            entity.Add("&isins;", char.ConvertFromUtf32(0x022F4));
            entity.Add("&notindot;", char.ConvertFromUtf32(0x022F5) + char.ConvertFromUtf32(0x00338));
            entity.Add("&isindot;", char.ConvertFromUtf32(0x022F5));
            entity.Add("&notinvc;", char.ConvertFromUtf32(0x022F6));
            entity.Add("&notinvb;", char.ConvertFromUtf32(0x022F7));
            entity.Add("&notinE;", char.ConvertFromUtf32(0x022F9) + char.ConvertFromUtf32(0x00338));
            entity.Add("&isinE;", char.ConvertFromUtf32(0x022F9));
            entity.Add("&nisd;", char.ConvertFromUtf32(0x022FA));
            entity.Add("&xnis;", char.ConvertFromUtf32(0x022FB));
            entity.Add("&nis;", char.ConvertFromUtf32(0x022FC));
            entity.Add("&notnivc;", char.ConvertFromUtf32(0x022FD));
            entity.Add("&notnivb;", char.ConvertFromUtf32(0x022FE));
            entity.Add("&barwed;", char.ConvertFromUtf32(0x02305));
            entity.Add("&barwedge;", char.ConvertFromUtf32(0x02305));
            entity.Add("&Barwed;", char.ConvertFromUtf32(0x02306));
            entity.Add("&doublebarwedge;", char.ConvertFromUtf32(0x02306));
            entity.Add("&lceil;", char.ConvertFromUtf32(0x02308));
            entity.Add("&LeftCeiling;", char.ConvertFromUtf32(0x02308));
            entity.Add("&rceil;", char.ConvertFromUtf32(0x02309));
            entity.Add("&RightCeiling;", char.ConvertFromUtf32(0x02309));
            entity.Add("&lfloor;", char.ConvertFromUtf32(0x0230A));
            entity.Add("&LeftFloor;", char.ConvertFromUtf32(0x0230A));
            entity.Add("&rfloor;", char.ConvertFromUtf32(0x0230B));
            entity.Add("&RightFloor;", char.ConvertFromUtf32(0x0230B));
            entity.Add("&drcrop;", char.ConvertFromUtf32(0x0230C));
            entity.Add("&dlcrop;", char.ConvertFromUtf32(0x0230D));
            entity.Add("&urcrop;", char.ConvertFromUtf32(0x0230E));
            entity.Add("&ulcrop;", char.ConvertFromUtf32(0x0230F));
            entity.Add("&bnot;", char.ConvertFromUtf32(0x02310));
            entity.Add("&profline;", char.ConvertFromUtf32(0x02312));
            entity.Add("&profsurf;", char.ConvertFromUtf32(0x02313));
            entity.Add("&telrec;", char.ConvertFromUtf32(0x02315));
            entity.Add("&target;", char.ConvertFromUtf32(0x02316));
            entity.Add("&k.cmd;", char.ConvertFromUtf32(0x02318));
            entity.Add("&ulcorn;", char.ConvertFromUtf32(0x0231C));
            entity.Add("&ulcorner;", char.ConvertFromUtf32(0x0231C));
            entity.Add("&urcorn;", char.ConvertFromUtf32(0x0231D));
            entity.Add("&urcorner;", char.ConvertFromUtf32(0x0231D));
            entity.Add("&dlcorn;", char.ConvertFromUtf32(0x0231E));
            entity.Add("&llcorner;", char.ConvertFromUtf32(0x0231E));
            entity.Add("&drcorn;", char.ConvertFromUtf32(0x0231F));
            entity.Add("&lrcorner;", char.ConvertFromUtf32(0x0231F));
            entity.Add("&frown;", char.ConvertFromUtf32(0x02322));
            entity.Add("&sfrown;", char.ConvertFromUtf32(0x02322));
            entity.Add("&smile;", char.ConvertFromUtf32(0x02323));
            entity.Add("&ssmile;", char.ConvertFromUtf32(0x02323));
            entity.Add("&cylcty;", char.ConvertFromUtf32(0x0232D));
            entity.Add("&profalar;", char.ConvertFromUtf32(0x0232E));
            entity.Add("&topbot;", char.ConvertFromUtf32(0x02336));
            entity.Add("&ovbar;", char.ConvertFromUtf32(0x0233D));
            entity.Add("&solbar;", char.ConvertFromUtf32(0x0233F));
            entity.Add("&angzarr;", char.ConvertFromUtf32(0x0237C));
            entity.Add("&lmoust;", char.ConvertFromUtf32(0x023B0));
            entity.Add("&lmoustache;", char.ConvertFromUtf32(0x023B0));
            entity.Add("&rmoust;", char.ConvertFromUtf32(0x023B1));
            entity.Add("&rmoustache;", char.ConvertFromUtf32(0x023B1));
            entity.Add("&tbrk;", char.ConvertFromUtf32(0x023B4));
            entity.Add("&OverBracket;", char.ConvertFromUtf32(0x023B4));
            entity.Add("&bbrk;", char.ConvertFromUtf32(0x023B5));
            entity.Add("&UnderBracket;", char.ConvertFromUtf32(0x023B5));
            entity.Add("&bbrktbrk;", char.ConvertFromUtf32(0x023B6));
            entity.Add("&OverParenthesis;", char.ConvertFromUtf32(0x023DC));
            entity.Add("&UnderParenthesis;", char.ConvertFromUtf32(0x023DD));
            entity.Add("&OverBrace;", char.ConvertFromUtf32(0x023DE));
            entity.Add("&UnderBrace;", char.ConvertFromUtf32(0x023DF));
            entity.Add("&trpezium;", char.ConvertFromUtf32(0x023E2));
            entity.Add("&elinters;", char.ConvertFromUtf32(0x023E7));
            entity.Add("&blank;", char.ConvertFromUtf32(0x02423));
            entity.Add("&oS;", char.ConvertFromUtf32(0x024C8));
            entity.Add("&circledS;", char.ConvertFromUtf32(0x024C8));
            entity.Add("&boxh;", char.ConvertFromUtf32(0x02500));
            entity.Add("&HorizontalLine;", char.ConvertFromUtf32(0x02500));
            entity.Add("&boxv;", char.ConvertFromUtf32(0x02502));
            entity.Add("&boxdr;", char.ConvertFromUtf32(0x0250C));
            entity.Add("&boxdl;", char.ConvertFromUtf32(0x02510));
            entity.Add("&boxur;", char.ConvertFromUtf32(0x02514));
            entity.Add("&boxul;", char.ConvertFromUtf32(0x02518));
            entity.Add("&boxvr;", char.ConvertFromUtf32(0x0251C));
            entity.Add("&boxvl;", char.ConvertFromUtf32(0x02524));
            entity.Add("&boxhd;", char.ConvertFromUtf32(0x0252C));
            entity.Add("&boxhu;", char.ConvertFromUtf32(0x02534));
            entity.Add("&boxvh;", char.ConvertFromUtf32(0x0253C));
            entity.Add("&boxH;", char.ConvertFromUtf32(0x02550));
            entity.Add("&boxV;", char.ConvertFromUtf32(0x02551));
            entity.Add("&boxdR;", char.ConvertFromUtf32(0x02552));
            entity.Add("&boxDr;", char.ConvertFromUtf32(0x02553));
            entity.Add("&boxDR;", char.ConvertFromUtf32(0x02554));
            entity.Add("&boxdL;", char.ConvertFromUtf32(0x02555));
            entity.Add("&boxDl;", char.ConvertFromUtf32(0x02556));
            entity.Add("&boxDL;", char.ConvertFromUtf32(0x02557));
            entity.Add("&boxuR;", char.ConvertFromUtf32(0x02558));
            entity.Add("&boxUr;", char.ConvertFromUtf32(0x02559));
            entity.Add("&boxUR;", char.ConvertFromUtf32(0x0255A));
            entity.Add("&boxuL;", char.ConvertFromUtf32(0x0255B));
            entity.Add("&boxUl;", char.ConvertFromUtf32(0x0255C));
            entity.Add("&boxUL;", char.ConvertFromUtf32(0x0255D));
            entity.Add("&boxvR;", char.ConvertFromUtf32(0x0255E));
            entity.Add("&boxVr;", char.ConvertFromUtf32(0x0255F));
            entity.Add("&boxVR;", char.ConvertFromUtf32(0x02560));
            entity.Add("&boxvL;", char.ConvertFromUtf32(0x02561));
            entity.Add("&boxVl;", char.ConvertFromUtf32(0x02562));
            entity.Add("&boxVL;", char.ConvertFromUtf32(0x02563));
            entity.Add("&boxHd;", char.ConvertFromUtf32(0x02564));
            entity.Add("&boxhD;", char.ConvertFromUtf32(0x02565));
            entity.Add("&boxHD;", char.ConvertFromUtf32(0x02566));
            entity.Add("&boxHu;", char.ConvertFromUtf32(0x02567));
            entity.Add("&boxhU;", char.ConvertFromUtf32(0x02568));
            entity.Add("&boxHU;", char.ConvertFromUtf32(0x02569));
            entity.Add("&boxvH;", char.ConvertFromUtf32(0x0256A));
            entity.Add("&boxVh;", char.ConvertFromUtf32(0x0256B));
            entity.Add("&boxVH;", char.ConvertFromUtf32(0x0256C));
            entity.Add("&uhblk;", char.ConvertFromUtf32(0x02580));
            entity.Add("&lhblk;", char.ConvertFromUtf32(0x02584));
            entity.Add("&block;", char.ConvertFromUtf32(0x02588));
            entity.Add("&blk14;", char.ConvertFromUtf32(0x02591));
            entity.Add("&blk12;", char.ConvertFromUtf32(0x02592));
            entity.Add("&blk34;", char.ConvertFromUtf32(0x02593));
            entity.Add("&squ;", char.ConvertFromUtf32(0x025A1));
            entity.Add("&square;", char.ConvertFromUtf32(0x025A1));
            entity.Add("&Square;", char.ConvertFromUtf32(0x025A1));
            entity.Add("&squarf;", char.ConvertFromUtf32(0x025AA));
            entity.Add("&blacksquare;", char.ConvertFromUtf32(0x025AA));
            entity.Add("&FilledVerySmallSquare;", char.ConvertFromUtf32(0x025AA));
            entity.Add("&squf;", char.ConvertFromUtf32(0x025AA));
            entity.Add("&EmptyVerySmallSquare;", char.ConvertFromUtf32(0x025AB));
            entity.Add("&rect;", char.ConvertFromUtf32(0x025AD));
            entity.Add("&marker;", char.ConvertFromUtf32(0x025AE));
            entity.Add("&fltns;", char.ConvertFromUtf32(0x025B1));
            entity.Add("&xutri;", char.ConvertFromUtf32(0x025B3));
            entity.Add("&bigtriangleup;", char.ConvertFromUtf32(0x025B3));
            entity.Add("&utrif;", char.ConvertFromUtf32(0x025B4));
            entity.Add("&blacktriangle;", char.ConvertFromUtf32(0x025B4));
            entity.Add("&utri;", char.ConvertFromUtf32(0x025B5));
            entity.Add("&triangle;", char.ConvertFromUtf32(0x025B5));
            entity.Add("&rtrif;", char.ConvertFromUtf32(0x025B8));
            entity.Add("&blacktriangleright;", char.ConvertFromUtf32(0x025B8));
            entity.Add("&rtri;", char.ConvertFromUtf32(0x025B9));
            entity.Add("&triangleright;", char.ConvertFromUtf32(0x025B9));
            entity.Add("&xdtri;", char.ConvertFromUtf32(0x025BD));
            entity.Add("&bigtriangledown;", char.ConvertFromUtf32(0x025BD));
            entity.Add("&dtrif;", char.ConvertFromUtf32(0x025BE));
            entity.Add("&blacktriangledown;", char.ConvertFromUtf32(0x025BE));
            entity.Add("&dtri;", char.ConvertFromUtf32(0x025BF));
            entity.Add("&triangledown;", char.ConvertFromUtf32(0x025BF));
            entity.Add("&ltrif;", char.ConvertFromUtf32(0x025C2));
            entity.Add("&blacktriangleleft;", char.ConvertFromUtf32(0x025C2));
            entity.Add("&ltri;", char.ConvertFromUtf32(0x025C3));
            entity.Add("&triangleleft;", char.ConvertFromUtf32(0x025C3));
            entity.Add("&loz;", char.ConvertFromUtf32(0x025CA));
            entity.Add("&lozenge;", char.ConvertFromUtf32(0x025CA));
            entity.Add("&cir;", char.ConvertFromUtf32(0x025CB));
            entity.Add("&tridot;", char.ConvertFromUtf32(0x025EC));
            entity.Add("&xcirc;", char.ConvertFromUtf32(0x025EF));
            entity.Add("&bigcirc;", char.ConvertFromUtf32(0x025EF));
            entity.Add("&ultri;", char.ConvertFromUtf32(0x025F8));
            entity.Add("&urtri;", char.ConvertFromUtf32(0x025F9));
            entity.Add("&lltri;", char.ConvertFromUtf32(0x025FA));
            entity.Add("&EmptySmallSquare;", char.ConvertFromUtf32(0x025FB));
            entity.Add("&FilledSmallSquare;", char.ConvertFromUtf32(0x025FC));
            entity.Add("&starf;", char.ConvertFromUtf32(0x02605));
            entity.Add("&bigstar;", char.ConvertFromUtf32(0x02605));
            entity.Add("&star;", char.ConvertFromUtf32(0x02606));
            entity.Add("&phone;", char.ConvertFromUtf32(0x0260E));
            entity.Add("&rpoint;", char.ConvertFromUtf32(0x0261E));
            entity.Add("&frowny;", char.ConvertFromUtf32(0x02639));
            entity.Add("&smiley;", char.ConvertFromUtf32(0x0263A));
            entity.Add("&female;", char.ConvertFromUtf32(0x02640));
            entity.Add("&male;", char.ConvertFromUtf32(0x02642));
            entity.Add("&spades;", char.ConvertFromUtf32(0x02660));
            entity.Add("&spadesuit;", char.ConvertFromUtf32(0x02660));
            entity.Add("&clubs;", char.ConvertFromUtf32(0x02663));
            entity.Add("&clubsuit;", char.ConvertFromUtf32(0x02663));
            entity.Add("&hearts;", char.ConvertFromUtf32(0x02665));
            entity.Add("&heartsuit;", char.ConvertFromUtf32(0x02665));
            entity.Add("&diams;", char.ConvertFromUtf32(0x02666));
            entity.Add("&diamondsuit;", char.ConvertFromUtf32(0x02666));
            entity.Add("&sung;", char.ConvertFromUtf32(0x0266A));
            entity.Add("&flat;", char.ConvertFromUtf32(0x0266D));
            entity.Add("&natur;", char.ConvertFromUtf32(0x0266E));
            entity.Add("&natural;", char.ConvertFromUtf32(0x0266E));
            entity.Add("&sharp;", char.ConvertFromUtf32(0x0266F));
            entity.Add("&check;", char.ConvertFromUtf32(0x02713));
            entity.Add("&checkmark;", char.ConvertFromUtf32(0x02713));
            entity.Add("&cross;", char.ConvertFromUtf32(0x02717));
            entity.Add("&malt;", char.ConvertFromUtf32(0x02720));
            entity.Add("&maltese;", char.ConvertFromUtf32(0x02720));
            entity.Add("&sext;", char.ConvertFromUtf32(0x02736));
            entity.Add("&VerticalSeparator;", char.ConvertFromUtf32(0x02758));
            entity.Add("&lbbrk;", char.ConvertFromUtf32(0x02772));
            entity.Add("&rbbrk;", char.ConvertFromUtf32(0x02773));
            entity.Add("&bsolhsub;", char.ConvertFromUtf32(0x027C8));
            entity.Add("&suphsol;", char.ConvertFromUtf32(0x027C9));
            entity.Add("&lobrk;", char.ConvertFromUtf32(0x027E6));
            entity.Add("&LeftDoubleBracket;", char.ConvertFromUtf32(0x027E6));
            entity.Add("&robrk;", char.ConvertFromUtf32(0x027E7));
            entity.Add("&RightDoubleBracket;", char.ConvertFromUtf32(0x027E7));
            entity.Add("&lang;", char.ConvertFromUtf32(0x027E8));
            entity.Add("&langle;", char.ConvertFromUtf32(0x027E8));
            entity.Add("&LeftAngleBracket;", char.ConvertFromUtf32(0x027E8));
            entity.Add("&rang;", char.ConvertFromUtf32(0x027E9));
            entity.Add("&rangle;", char.ConvertFromUtf32(0x027E9));
            entity.Add("&RightAngleBracket;", char.ConvertFromUtf32(0x027E9));
            entity.Add("&Lang;", char.ConvertFromUtf32(0x027EA));
            entity.Add("&Rang;", char.ConvertFromUtf32(0x027EB));
            entity.Add("&loang;", char.ConvertFromUtf32(0x027EC));
            entity.Add("&roang;", char.ConvertFromUtf32(0x027ED));
            entity.Add("&xlarr;", char.ConvertFromUtf32(0x027F5));
            entity.Add("&LongLeftArrow;", char.ConvertFromUtf32(0x027F5));
            entity.Add("&longleftarrow;", char.ConvertFromUtf32(0x027F5));
            entity.Add("&xrarr;", char.ConvertFromUtf32(0x027F6));
            entity.Add("&LongRightArrow;", char.ConvertFromUtf32(0x027F6));
            entity.Add("&longrightarrow;", char.ConvertFromUtf32(0x027F6));
            entity.Add("&xharr;", char.ConvertFromUtf32(0x027F7));
            entity.Add("&LongLeftRightArrow;", char.ConvertFromUtf32(0x027F7));
            entity.Add("&longleftrightarrow;", char.ConvertFromUtf32(0x027F7));
            entity.Add("&xlArr;", char.ConvertFromUtf32(0x027F8));
            entity.Add("&DoubleLongLeftArrow;", char.ConvertFromUtf32(0x027F8));
            entity.Add("&Longleftarrow;", char.ConvertFromUtf32(0x027F8));
            entity.Add("&xrArr;", char.ConvertFromUtf32(0x027F9));
            entity.Add("&DoubleLongRightArrow;", char.ConvertFromUtf32(0x027F9));
            entity.Add("&Longrightarrow;", char.ConvertFromUtf32(0x027F9));
            entity.Add("&xhArr;", char.ConvertFromUtf32(0x027FA));
            entity.Add("&DoubleLongLeftRightArrow;", char.ConvertFromUtf32(0x027FA));
            entity.Add("&Longleftrightarrow;", char.ConvertFromUtf32(0x027FA));
            entity.Add("&xmap;", char.ConvertFromUtf32(0x027FC));
            entity.Add("&longmapsto;", char.ConvertFromUtf32(0x027FC));
            entity.Add("&dzigrarr;", char.ConvertFromUtf32(0x027FF));
            entity.Add("&nvlArr;", char.ConvertFromUtf32(0x02902));
            entity.Add("&nvrArr;", char.ConvertFromUtf32(0x02903));
            entity.Add("&nvHarr;", char.ConvertFromUtf32(0x02904));
            entity.Add("&Map;", char.ConvertFromUtf32(0x02905));
            entity.Add("&lbarr;", char.ConvertFromUtf32(0x0290C));
            entity.Add("&rbarr;", char.ConvertFromUtf32(0x0290D));
            entity.Add("&bkarow;", char.ConvertFromUtf32(0x0290D));
            entity.Add("&lBarr;", char.ConvertFromUtf32(0x0290E));
            entity.Add("&rBarr;", char.ConvertFromUtf32(0x0290F));
            entity.Add("&dbkarow;", char.ConvertFromUtf32(0x0290F));
            entity.Add("&RBarr;", char.ConvertFromUtf32(0x02910));
            entity.Add("&drbkarow;", char.ConvertFromUtf32(0x02910));
            entity.Add("&DDotrahd;", char.ConvertFromUtf32(0x02911));
            entity.Add("&UpArrowBar;", char.ConvertFromUtf32(0x02912));
            entity.Add("&DownArrowBar;", char.ConvertFromUtf32(0x02913));
            entity.Add("&Rarrtl;", char.ConvertFromUtf32(0x02916));
            entity.Add("&latail;", char.ConvertFromUtf32(0x02919));
            entity.Add("&ratail;", char.ConvertFromUtf32(0x0291A));
            entity.Add("&lAtail;", char.ConvertFromUtf32(0x0291B));
            entity.Add("&rAtail;", char.ConvertFromUtf32(0x0291C));
            entity.Add("&larrfs;", char.ConvertFromUtf32(0x0291D));
            entity.Add("&rarrfs;", char.ConvertFromUtf32(0x0291E));
            entity.Add("&larrbfs;", char.ConvertFromUtf32(0x0291F));
            entity.Add("&rarrbfs;", char.ConvertFromUtf32(0x02920));
            entity.Add("&nwarhk;", char.ConvertFromUtf32(0x02923));
            entity.Add("&nearhk;", char.ConvertFromUtf32(0x02924));
            entity.Add("&searhk;", char.ConvertFromUtf32(0x02925));
            entity.Add("&hksearow;", char.ConvertFromUtf32(0x02925));
            entity.Add("&swarhk;", char.ConvertFromUtf32(0x02926));
            entity.Add("&hkswarow;", char.ConvertFromUtf32(0x02926));
            entity.Add("&nwnear;", char.ConvertFromUtf32(0x02927));
            entity.Add("&nesear;", char.ConvertFromUtf32(0x02928));
            entity.Add("&toea;", char.ConvertFromUtf32(0x02928));
            entity.Add("&seswar;", char.ConvertFromUtf32(0x02929));
            entity.Add("&tosa;", char.ConvertFromUtf32(0x02929));
            entity.Add("&swnwar;", char.ConvertFromUtf32(0x0292A));
            entity.Add("&nrarrc;", char.ConvertFromUtf32(0x02933) + char.ConvertFromUtf32(0x00338));
            entity.Add("&rarrc;", char.ConvertFromUtf32(0x02933));
            entity.Add("&cudarrr;", char.ConvertFromUtf32(0x02935));
            entity.Add("&ldca;", char.ConvertFromUtf32(0x02936));
            entity.Add("&rdca;", char.ConvertFromUtf32(0x02937));
            entity.Add("&cudarrl;", char.ConvertFromUtf32(0x02938));
            entity.Add("&larrpl;", char.ConvertFromUtf32(0x02939));
            entity.Add("&curarrm;", char.ConvertFromUtf32(0x0293C));
            entity.Add("&cularrp;", char.ConvertFromUtf32(0x0293D));
            entity.Add("&rarrpl;", char.ConvertFromUtf32(0x02945));
            entity.Add("&harrcir;", char.ConvertFromUtf32(0x02948));
            entity.Add("&Uarrocir;", char.ConvertFromUtf32(0x02949));
            entity.Add("&lurdshar;", char.ConvertFromUtf32(0x0294A));
            entity.Add("&ldrushar;", char.ConvertFromUtf32(0x0294B));
            entity.Add("&LeftRightVector;", char.ConvertFromUtf32(0x0294E));
            entity.Add("&RightUpDownVector;", char.ConvertFromUtf32(0x0294F));
            entity.Add("&DownLeftRightVector;", char.ConvertFromUtf32(0x02950));
            entity.Add("&LeftUpDownVector;", char.ConvertFromUtf32(0x02951));
            entity.Add("&LeftVectorBar;", char.ConvertFromUtf32(0x02952));
            entity.Add("&RightVectorBar;", char.ConvertFromUtf32(0x02953));
            entity.Add("&RightUpVectorBar;", char.ConvertFromUtf32(0x02954));
            entity.Add("&RightDownVectorBar;", char.ConvertFromUtf32(0x02955));
            entity.Add("&DownLeftVectorBar;", char.ConvertFromUtf32(0x02956));
            entity.Add("&DownRightVectorBar;", char.ConvertFromUtf32(0x02957));
            entity.Add("&LeftUpVectorBar;", char.ConvertFromUtf32(0x02958));
            entity.Add("&LeftDownVectorBar;", char.ConvertFromUtf32(0x02959));
            entity.Add("&LeftTeeVector;", char.ConvertFromUtf32(0x0295A));
            entity.Add("&RightTeeVector;", char.ConvertFromUtf32(0x0295B));
            entity.Add("&RightUpTeeVector;", char.ConvertFromUtf32(0x0295C));
            entity.Add("&RightDownTeeVector;", char.ConvertFromUtf32(0x0295D));
            entity.Add("&DownLeftTeeVector;", char.ConvertFromUtf32(0x0295E));
            entity.Add("&DownRightTeeVector;", char.ConvertFromUtf32(0x0295F));
            entity.Add("&LeftUpTeeVector;", char.ConvertFromUtf32(0x02960));
            entity.Add("&LeftDownTeeVector;", char.ConvertFromUtf32(0x02961));
            entity.Add("&lHar;", char.ConvertFromUtf32(0x02962));
            entity.Add("&uHar;", char.ConvertFromUtf32(0x02963));
            entity.Add("&rHar;", char.ConvertFromUtf32(0x02964));
            entity.Add("&dHar;", char.ConvertFromUtf32(0x02965));
            entity.Add("&luruhar;", char.ConvertFromUtf32(0x02966));
            entity.Add("&ldrdhar;", char.ConvertFromUtf32(0x02967));
            entity.Add("&ruluhar;", char.ConvertFromUtf32(0x02968));
            entity.Add("&rdldhar;", char.ConvertFromUtf32(0x02969));
            entity.Add("&lharul;", char.ConvertFromUtf32(0x0296A));
            entity.Add("&llhard;", char.ConvertFromUtf32(0x0296B));
            entity.Add("&rharul;", char.ConvertFromUtf32(0x0296C));
            entity.Add("&lrhard;", char.ConvertFromUtf32(0x0296D));
            entity.Add("&udhar;", char.ConvertFromUtf32(0x0296E));
            entity.Add("&UpEquilibrium;", char.ConvertFromUtf32(0x0296E));
            entity.Add("&duhar;", char.ConvertFromUtf32(0x0296F));
            entity.Add("&ReverseUpEquilibrium;", char.ConvertFromUtf32(0x0296F));
            entity.Add("&RoundImplies;", char.ConvertFromUtf32(0x02970));
            entity.Add("&erarr;", char.ConvertFromUtf32(0x02971));
            entity.Add("&simrarr;", char.ConvertFromUtf32(0x02972));
            entity.Add("&larrsim;", char.ConvertFromUtf32(0x02973));
            entity.Add("&rarrsim;", char.ConvertFromUtf32(0x02974));
            entity.Add("&rarrap;", char.ConvertFromUtf32(0x02975));
            entity.Add("&ltlarr;", char.ConvertFromUtf32(0x02976));
            entity.Add("&gtrarr;", char.ConvertFromUtf32(0x02978));
            entity.Add("&subrarr;", char.ConvertFromUtf32(0x02979));
            entity.Add("&suplarr;", char.ConvertFromUtf32(0x0297B));
            entity.Add("&lfisht;", char.ConvertFromUtf32(0x0297C));
            entity.Add("&rfisht;", char.ConvertFromUtf32(0x0297D));
            entity.Add("&ufisht;", char.ConvertFromUtf32(0x0297E));
            entity.Add("&dfisht;", char.ConvertFromUtf32(0x0297F));
            entity.Add("&lopar;", char.ConvertFromUtf32(0x02985));
            entity.Add("&ropar;", char.ConvertFromUtf32(0x02986));
            entity.Add("&lbrke;", char.ConvertFromUtf32(0x0298B));
            entity.Add("&rbrke;", char.ConvertFromUtf32(0x0298C));
            entity.Add("&lbrkslu;", char.ConvertFromUtf32(0x0298D));
            entity.Add("&rbrksld;", char.ConvertFromUtf32(0x0298E));
            entity.Add("&lbrksld;", char.ConvertFromUtf32(0x0298F));
            entity.Add("&rbrkslu;", char.ConvertFromUtf32(0x02990));
            entity.Add("&langd;", char.ConvertFromUtf32(0x02991));
            entity.Add("&rangd;", char.ConvertFromUtf32(0x02992));
            entity.Add("&lparlt;", char.ConvertFromUtf32(0x02993));
            entity.Add("&rpargt;", char.ConvertFromUtf32(0x02994));
            entity.Add("&gtlPar;", char.ConvertFromUtf32(0x02995));
            entity.Add("&ltrPar;", char.ConvertFromUtf32(0x02996));
            entity.Add("&vzigzag;", char.ConvertFromUtf32(0x0299A));
            entity.Add("&vangrt;", char.ConvertFromUtf32(0x0299C));
            entity.Add("&angrtvbd;", char.ConvertFromUtf32(0x0299D));
            entity.Add("&ange;", char.ConvertFromUtf32(0x029A4));
            entity.Add("&range;", char.ConvertFromUtf32(0x029A5));
            entity.Add("&dwangle;", char.ConvertFromUtf32(0x029A6));
            entity.Add("&uwangle;", char.ConvertFromUtf32(0x029A7));
            entity.Add("&angmsdaa;", char.ConvertFromUtf32(0x029A8));
            entity.Add("&angmsdab;", char.ConvertFromUtf32(0x029A9));
            entity.Add("&angmsdac;", char.ConvertFromUtf32(0x029AA));
            entity.Add("&angmsdad;", char.ConvertFromUtf32(0x029AB));
            entity.Add("&angmsdae;", char.ConvertFromUtf32(0x029AC));
            entity.Add("&angmsdaf;", char.ConvertFromUtf32(0x029AD));
            entity.Add("&angmsdag;", char.ConvertFromUtf32(0x029AE));
            entity.Add("&angmsdah;", char.ConvertFromUtf32(0x029AF));
            entity.Add("&bemptyv;", char.ConvertFromUtf32(0x029B0));
            entity.Add("&demptyv;", char.ConvertFromUtf32(0x029B1));
            entity.Add("&cemptyv;", char.ConvertFromUtf32(0x029B2));
            entity.Add("&raemptyv;", char.ConvertFromUtf32(0x029B3));
            entity.Add("&laemptyv;", char.ConvertFromUtf32(0x029B4));
            entity.Add("&ohbar;", char.ConvertFromUtf32(0x029B5));
            entity.Add("&omid;", char.ConvertFromUtf32(0x029B6));
            entity.Add("&opar;", char.ConvertFromUtf32(0x029B7));
            entity.Add("&operp;", char.ConvertFromUtf32(0x029B9));
            entity.Add("&olcross;", char.ConvertFromUtf32(0x029BB));
            entity.Add("&odsold;", char.ConvertFromUtf32(0x029BC));
            entity.Add("&olcir;", char.ConvertFromUtf32(0x029BE));
            entity.Add("&ofcir;", char.ConvertFromUtf32(0x029BF));
            entity.Add("&olt;", char.ConvertFromUtf32(0x029C0));
            entity.Add("&ogt;", char.ConvertFromUtf32(0x029C1));
            entity.Add("&cirscir;", char.ConvertFromUtf32(0x029C2));
            entity.Add("&cirE;", char.ConvertFromUtf32(0x029C3));
            entity.Add("&solb;", char.ConvertFromUtf32(0x029C4));
            entity.Add("&bsolb;", char.ConvertFromUtf32(0x029C5));
            entity.Add("&boxbox;", char.ConvertFromUtf32(0x029C9));
            entity.Add("&trisb;", char.ConvertFromUtf32(0x029CD));
            entity.Add("&rtriltri;", char.ConvertFromUtf32(0x029CE));
            entity.Add("&NotLeftTriangleBar;", char.ConvertFromUtf32(0x029CF) + char.ConvertFromUtf32(0x00338));
            entity.Add("&LeftTriangleBar;", char.ConvertFromUtf32(0x029CF));
            entity.Add("&NotRightTriangleBar;", char.ConvertFromUtf32(0x029D0) + char.ConvertFromUtf32(0x00338));
            entity.Add("&RightTriangleBar;", char.ConvertFromUtf32(0x029D0));
            entity.Add("&iinfin;", char.ConvertFromUtf32(0x029DC));
            entity.Add("&infintie;", char.ConvertFromUtf32(0x029DD));
            entity.Add("&nvinfin;", char.ConvertFromUtf32(0x029DE));
            entity.Add("&eparsl;", char.ConvertFromUtf32(0x029E3));
            entity.Add("&smeparsl;", char.ConvertFromUtf32(0x029E4));
            entity.Add("&eqvparsl;", char.ConvertFromUtf32(0x029E5));
            entity.Add("&lozf;", char.ConvertFromUtf32(0x029EB));
            entity.Add("&blacklozenge;", char.ConvertFromUtf32(0x029EB));
            entity.Add("&RuleDelayed;", char.ConvertFromUtf32(0x029F4));
            entity.Add("&dsol;", char.ConvertFromUtf32(0x029F6));
            entity.Add("&xodot;", char.ConvertFromUtf32(0x02A00));
            entity.Add("&bigodot;", char.ConvertFromUtf32(0x02A00));
            entity.Add("&xoplus;", char.ConvertFromUtf32(0x02A01));
            entity.Add("&bigoplus;", char.ConvertFromUtf32(0x02A01));
            entity.Add("&xotime;", char.ConvertFromUtf32(0x02A02));
            entity.Add("&bigotimes;", char.ConvertFromUtf32(0x02A02));
            entity.Add("&xuplus;", char.ConvertFromUtf32(0x02A04));
            entity.Add("&biguplus;", char.ConvertFromUtf32(0x02A04));
            entity.Add("&bigsqcup;", char.ConvertFromUtf32(0x02A06));
            entity.Add("&xsqcup;", char.ConvertFromUtf32(0x02A06));
            entity.Add("&iiiint;", char.ConvertFromUtf32(0x02A0C));
            entity.Add("&qint;", char.ConvertFromUtf32(0x02A0C));
            entity.Add("&fpartint;", char.ConvertFromUtf32(0x02A0D));
            entity.Add("&cirfnint;", char.ConvertFromUtf32(0x02A10));
            entity.Add("&awint;", char.ConvertFromUtf32(0x02A11));
            entity.Add("&rppolint;", char.ConvertFromUtf32(0x02A12));
            entity.Add("&scpolint;", char.ConvertFromUtf32(0x02A13));
            entity.Add("&npolint;", char.ConvertFromUtf32(0x02A14));
            entity.Add("&pointint;", char.ConvertFromUtf32(0x02A15));
            entity.Add("&quatint;", char.ConvertFromUtf32(0x02A16));
            entity.Add("&intlarhk;", char.ConvertFromUtf32(0x02A17));
            entity.Add("&pluscir;", char.ConvertFromUtf32(0x02A22));
            entity.Add("&plusacir;", char.ConvertFromUtf32(0x02A23));
            entity.Add("&simplus;", char.ConvertFromUtf32(0x02A24));
            entity.Add("&plusdu;", char.ConvertFromUtf32(0x02A25));
            entity.Add("&plussim;", char.ConvertFromUtf32(0x02A26));
            entity.Add("&plustwo;", char.ConvertFromUtf32(0x02A27));
            entity.Add("&mcomma;", char.ConvertFromUtf32(0x02A29));
            entity.Add("&minusdu;", char.ConvertFromUtf32(0x02A2A));
            entity.Add("&loplus;", char.ConvertFromUtf32(0x02A2D));
            entity.Add("&roplus;", char.ConvertFromUtf32(0x02A2E));
            entity.Add("&Cross;", char.ConvertFromUtf32(0x02A2F));
            entity.Add("&timesd;", char.ConvertFromUtf32(0x02A30));
            entity.Add("&timesbar;", char.ConvertFromUtf32(0x02A31));
            entity.Add("&smashp;", char.ConvertFromUtf32(0x02A33));
            entity.Add("&lotimes;", char.ConvertFromUtf32(0x02A34));
            entity.Add("&rotimes;", char.ConvertFromUtf32(0x02A35));
            entity.Add("&otimesas;", char.ConvertFromUtf32(0x02A36));
            entity.Add("&Otimes;", char.ConvertFromUtf32(0x02A37));
            entity.Add("&odiv;", char.ConvertFromUtf32(0x02A38));
            entity.Add("&triplus;", char.ConvertFromUtf32(0x02A39));
            entity.Add("&triminus;", char.ConvertFromUtf32(0x02A3A));
            entity.Add("&tritime;", char.ConvertFromUtf32(0x02A3B));
            entity.Add("&iprod;", char.ConvertFromUtf32(0x02A3C));
            entity.Add("&intprod;", char.ConvertFromUtf32(0x02A3C));
            entity.Add("&amalg;", char.ConvertFromUtf32(0x02A3F));
            entity.Add("&capdot;", char.ConvertFromUtf32(0x02A40));
            entity.Add("&ncup;", char.ConvertFromUtf32(0x02A42));
            entity.Add("&ncap;", char.ConvertFromUtf32(0x02A43));
            entity.Add("&capand;", char.ConvertFromUtf32(0x02A44));
            entity.Add("&cupor;", char.ConvertFromUtf32(0x02A45));
            entity.Add("&cupcap;", char.ConvertFromUtf32(0x02A46));
            entity.Add("&capcup;", char.ConvertFromUtf32(0x02A47));
            entity.Add("&cupbrcap;", char.ConvertFromUtf32(0x02A48));
            entity.Add("&capbrcup;", char.ConvertFromUtf32(0x02A49));
            entity.Add("&cupcup;", char.ConvertFromUtf32(0x02A4A));
            entity.Add("&capcap;", char.ConvertFromUtf32(0x02A4B));
            entity.Add("&ccups;", char.ConvertFromUtf32(0x02A4C));
            entity.Add("&ccaps;", char.ConvertFromUtf32(0x02A4D));
            entity.Add("&ccupssm;", char.ConvertFromUtf32(0x02A50));
            entity.Add("&And;", char.ConvertFromUtf32(0x02A53));
            entity.Add("&Or;", char.ConvertFromUtf32(0x02A54));
            entity.Add("&andand;", char.ConvertFromUtf32(0x02A55));
            entity.Add("&oror;", char.ConvertFromUtf32(0x02A56));
            entity.Add("&orslope;", char.ConvertFromUtf32(0x02A57));
            entity.Add("&andslope;", char.ConvertFromUtf32(0x02A58));
            entity.Add("&andv;", char.ConvertFromUtf32(0x02A5A));
            entity.Add("&orv;", char.ConvertFromUtf32(0x02A5B));
            entity.Add("&andd;", char.ConvertFromUtf32(0x02A5C));
            entity.Add("&ord;", char.ConvertFromUtf32(0x02A5D));
            entity.Add("&wedbar;", char.ConvertFromUtf32(0x02A5F));
            entity.Add("&sdote;", char.ConvertFromUtf32(0x02A66));
            entity.Add("&simdot;", char.ConvertFromUtf32(0x02A6A));
            entity.Add("&ncongdot;", char.ConvertFromUtf32(0x02A6D) + char.ConvertFromUtf32(0x00338));
            entity.Add("&congdot;", char.ConvertFromUtf32(0x02A6D));
            entity.Add("&easter;", char.ConvertFromUtf32(0x02A6E));
            entity.Add("&apacir;", char.ConvertFromUtf32(0x02A6F));
            entity.Add("&napE;", char.ConvertFromUtf32(0x02A70) + char.ConvertFromUtf32(0x00338));
            entity.Add("&apE;", char.ConvertFromUtf32(0x02A70));
            entity.Add("&eplus;", char.ConvertFromUtf32(0x02A71));
            entity.Add("&pluse;", char.ConvertFromUtf32(0x02A72));
            entity.Add("&Esim;", char.ConvertFromUtf32(0x02A73));
            entity.Add("&Colone;", char.ConvertFromUtf32(0x02A74));
            entity.Add("&Equal;", char.ConvertFromUtf32(0x02A75));
            entity.Add("&eDDot;", char.ConvertFromUtf32(0x02A77));
            entity.Add("&ddotseq;", char.ConvertFromUtf32(0x02A77));
            entity.Add("&equivDD;", char.ConvertFromUtf32(0x02A78));
            entity.Add("&ltcir;", char.ConvertFromUtf32(0x02A79));
            entity.Add("&gtcir;", char.ConvertFromUtf32(0x02A7A));
            entity.Add("&ltquest;", char.ConvertFromUtf32(0x02A7B));
            entity.Add("&gtquest;", char.ConvertFromUtf32(0x02A7C));
            entity.Add("&nles;", char.ConvertFromUtf32(0x02A7D) + char.ConvertFromUtf32(0x00338));
            entity.Add("&nleqslant;", char.ConvertFromUtf32(0x02A7D) + char.ConvertFromUtf32(0x00338));
            entity.Add("&NotLessSlantEqual;", char.ConvertFromUtf32(0x02A7D) + char.ConvertFromUtf32(0x00338));
            entity.Add("&les;", char.ConvertFromUtf32(0x02A7D));
            entity.Add("&leqslant;", char.ConvertFromUtf32(0x02A7D));
            entity.Add("&LessSlantEqual;", char.ConvertFromUtf32(0x02A7D));
            entity.Add("&nges;", char.ConvertFromUtf32(0x02A7E) + char.ConvertFromUtf32(0x00338));
            entity.Add("&ngeqslant;", char.ConvertFromUtf32(0x02A7E) + char.ConvertFromUtf32(0x00338));
            entity.Add("&NotGreaterSlantEqual;", char.ConvertFromUtf32(0x02A7E) + char.ConvertFromUtf32(0x00338));
            entity.Add("&ges;", char.ConvertFromUtf32(0x02A7E));
            entity.Add("&geqslant;", char.ConvertFromUtf32(0x02A7E));
            entity.Add("&GreaterSlantEqual;", char.ConvertFromUtf32(0x02A7E));
            entity.Add("&lesdot;", char.ConvertFromUtf32(0x02A7F));
            entity.Add("&gesdot;", char.ConvertFromUtf32(0x02A80));
            entity.Add("&lesdoto;", char.ConvertFromUtf32(0x02A81));
            entity.Add("&gesdoto;", char.ConvertFromUtf32(0x02A82));
            entity.Add("&lesdotor;", char.ConvertFromUtf32(0x02A83));
            entity.Add("&gesdotol;", char.ConvertFromUtf32(0x02A84));
            entity.Add("&lap;", char.ConvertFromUtf32(0x02A85));
            entity.Add("&lessapprox;", char.ConvertFromUtf32(0x02A85));
            entity.Add("&gap;", char.ConvertFromUtf32(0x02A86));
            entity.Add("&gtrapprox;", char.ConvertFromUtf32(0x02A86));
            entity.Add("&lne;", char.ConvertFromUtf32(0x02A87));
            entity.Add("&lneq;", char.ConvertFromUtf32(0x02A87));
            entity.Add("&gne;", char.ConvertFromUtf32(0x02A88));
            entity.Add("&gneq;", char.ConvertFromUtf32(0x02A88));
            entity.Add("&lnap;", char.ConvertFromUtf32(0x02A89));
            entity.Add("&gnap;", char.ConvertFromUtf32(0x02A8A));
            entity.Add("&lnapprox;", char.ConvertFromUtf32(0x02A89));
            entity.Add("&gnapprox;", char.ConvertFromUtf32(0x02A8A));
            entity.Add("&lEg;", char.ConvertFromUtf32(0x02A8B));
            entity.Add("&lesseqqgtr;", char.ConvertFromUtf32(0x02A8B));
            entity.Add("&gEl;", char.ConvertFromUtf32(0x02A8C));
            entity.Add("&gtreqqless;", char.ConvertFromUtf32(0x02A8C));
            entity.Add("&lsime;", char.ConvertFromUtf32(0x02A8D));
            entity.Add("&gsime;", char.ConvertFromUtf32(0x02A8E));
            entity.Add("&lsimg;", char.ConvertFromUtf32(0x02A8F));
            entity.Add("&gsiml;", char.ConvertFromUtf32(0x02A90));
            entity.Add("&lgE;", char.ConvertFromUtf32(0x02A91));
            entity.Add("&glE;", char.ConvertFromUtf32(0x02A92));
            entity.Add("&lesges;", char.ConvertFromUtf32(0x02A93));
            entity.Add("&gesles;", char.ConvertFromUtf32(0x02A94));
            entity.Add("&els;", char.ConvertFromUtf32(0x02A95));
            entity.Add("&eqslantless;", char.ConvertFromUtf32(0x02A95));
            entity.Add("&egs;", char.ConvertFromUtf32(0x02A96));
            entity.Add("&eqslantgtr;", char.ConvertFromUtf32(0x02A96));
            entity.Add("&elsdot;", char.ConvertFromUtf32(0x02A97));
            entity.Add("&egsdot;", char.ConvertFromUtf32(0x02A98));
            entity.Add("&el;", char.ConvertFromUtf32(0x02A99));
            entity.Add("&eg;", char.ConvertFromUtf32(0x02A9A));
            entity.Add("&siml;", char.ConvertFromUtf32(0x02A9D));
            entity.Add("&simg;", char.ConvertFromUtf32(0x02A9E));
            entity.Add("&simlE;", char.ConvertFromUtf32(0x02A9F));
            entity.Add("&simgE;", char.ConvertFromUtf32(0x02AA0));
            entity.Add("&NotNestedLessLess;", char.ConvertFromUtf32(0x02AA1) + char.ConvertFromUtf32(0x00338));
            entity.Add("&LessLess;", char.ConvertFromUtf32(0x02AA1));
            entity.Add("&NotNestedGreaterGreater;", char.ConvertFromUtf32(0x02AA2) + char.ConvertFromUtf32(0x00338));
            entity.Add("&GreaterGreater;", char.ConvertFromUtf32(0x02AA2));
            entity.Add("&glj;", char.ConvertFromUtf32(0x02AA4));
            entity.Add("&gla;", char.ConvertFromUtf32(0x02AA5));
            entity.Add("&ltcc;", char.ConvertFromUtf32(0x02AA6));
            entity.Add("&gtcc;", char.ConvertFromUtf32(0x02AA7));
            entity.Add("&lescc;", char.ConvertFromUtf32(0x02AA8));
            entity.Add("&gescc;", char.ConvertFromUtf32(0x02AA9));
            entity.Add("&smt;", char.ConvertFromUtf32(0x02AAA));
            entity.Add("&lat;", char.ConvertFromUtf32(0x02AAB));
            entity.Add("&smtes;", char.ConvertFromUtf32(0x02AAC) + char.ConvertFromUtf32(0x0FE00));
            entity.Add("&smte;", char.ConvertFromUtf32(0x02AAC));
            entity.Add("&lates;", char.ConvertFromUtf32(0x02AAD) + char.ConvertFromUtf32(0x0FE00));
            entity.Add("&late;", char.ConvertFromUtf32(0x02AAD));
            entity.Add("&bumpE;", char.ConvertFromUtf32(0x02AAE));
            entity.Add("&npre;", char.ConvertFromUtf32(0x02AAF) + char.ConvertFromUtf32(0x00338));
            entity.Add("&NotPrecedesEqual;", char.ConvertFromUtf32(0x02AAF) + char.ConvertFromUtf32(0x00338));
            entity.Add("&npreceq;", char.ConvertFromUtf32(0x02AAF) + char.ConvertFromUtf32(0x00338));
            entity.Add("&pre;", char.ConvertFromUtf32(0x02AAF));
            entity.Add("&PrecedesEqual;", char.ConvertFromUtf32(0x02AAF));
            entity.Add("&preceq;", char.ConvertFromUtf32(0x02AAF));
            entity.Add("&NotSucceedsEqual;", char.ConvertFromUtf32(0x02AB0) + char.ConvertFromUtf32(0x00338));
            entity.Add("&nsucceq;", char.ConvertFromUtf32(0x02AB0) + char.ConvertFromUtf32(0x00338));
            entity.Add("&nsce;", char.ConvertFromUtf32(0x02AB0) + char.ConvertFromUtf32(0x00338));
            entity.Add("&sce;", char.ConvertFromUtf32(0x02AB0));
            entity.Add("&SucceedsEqual;", char.ConvertFromUtf32(0x02AB0));
            entity.Add("&succeq;", char.ConvertFromUtf32(0x02AB0));
            entity.Add("&prE;", char.ConvertFromUtf32(0x02AB3));
            entity.Add("&scE;", char.ConvertFromUtf32(0x02AB4));
            entity.Add("&prnE;", char.ConvertFromUtf32(0x02AB5));
            entity.Add("&precneqq;", char.ConvertFromUtf32(0x02AB5));
            entity.Add("&scnE;", char.ConvertFromUtf32(0x02AB6));
            entity.Add("&succneqq;", char.ConvertFromUtf32(0x02AB6));
            entity.Add("&precapprox;", char.ConvertFromUtf32(0x02AB7));
            entity.Add("&prap;", char.ConvertFromUtf32(0x02AB7));
            entity.Add("&scap;", char.ConvertFromUtf32(0x02AB8));
            entity.Add("&succapprox;", char.ConvertFromUtf32(0x02AB8));
            entity.Add("&prnap;", char.ConvertFromUtf32(0x02AB9));
            entity.Add("&precnapprox;", char.ConvertFromUtf32(0x02AB9));
            entity.Add("&scnap;", char.ConvertFromUtf32(0x02ABA));
            entity.Add("&succnapprox;", char.ConvertFromUtf32(0x02ABA));
            entity.Add("&Pr;", char.ConvertFromUtf32(0x02ABB));
            entity.Add("&Sc;", char.ConvertFromUtf32(0x02ABC));
            entity.Add("&subdot;", char.ConvertFromUtf32(0x02ABD));
            entity.Add("&supdot;", char.ConvertFromUtf32(0x02ABE));
            entity.Add("&subplus;", char.ConvertFromUtf32(0x02ABF));
            entity.Add("&supplus;", char.ConvertFromUtf32(0x02AC0));
            entity.Add("&submult;", char.ConvertFromUtf32(0x02AC1));
            entity.Add("&supmult;", char.ConvertFromUtf32(0x02AC2));
            entity.Add("&subedot;", char.ConvertFromUtf32(0x02AC3));
            entity.Add("&supedot;", char.ConvertFromUtf32(0x02AC4));
            entity.Add("&nsubE;", char.ConvertFromUtf32(0x02AC5) + char.ConvertFromUtf32(0x00338));
            entity.Add("&nsubseteqq;", char.ConvertFromUtf32(0x02AC5) + char.ConvertFromUtf32(0x00338));
            entity.Add("&subE;", char.ConvertFromUtf32(0x02AC5));
            entity.Add("&subseteqq;", char.ConvertFromUtf32(0x02AC5));
            entity.Add("&nsupE;", char.ConvertFromUtf32(0x02AC6) + char.ConvertFromUtf32(0x00338));
            entity.Add("&nsupseteqq;", char.ConvertFromUtf32(0x02AC6) + char.ConvertFromUtf32(0x00338));
            entity.Add("&supE;", char.ConvertFromUtf32(0x02AC6));
            entity.Add("&supseteqq;", char.ConvertFromUtf32(0x02AC6));
            entity.Add("&subsim;", char.ConvertFromUtf32(0x02AC7));
            entity.Add("&supsim;", char.ConvertFromUtf32(0x02AC8));
            entity.Add("&vsubnE;", char.ConvertFromUtf32(0x02ACB) + char.ConvertFromUtf32(0x0FE00));
            entity.Add("&varsubsetneqq;", char.ConvertFromUtf32(0x02ACB) + char.ConvertFromUtf32(0x0FE00));
            entity.Add("&subnE;", char.ConvertFromUtf32(0x02ACB));
            entity.Add("&subsetneqq;", char.ConvertFromUtf32(0x02ACB));
            entity.Add("&vsupnE;", char.ConvertFromUtf32(0x02ACC) + char.ConvertFromUtf32(0x0FE00));
            entity.Add("&varsupsetneqq;", char.ConvertFromUtf32(0x02ACC) + char.ConvertFromUtf32(0x0FE00));
            entity.Add("&supnE;", char.ConvertFromUtf32(0x02ACC));
            entity.Add("&supsetneqq;", char.ConvertFromUtf32(0x02ACC));
            entity.Add("&csub;", char.ConvertFromUtf32(0x02ACF));
            entity.Add("&csup;", char.ConvertFromUtf32(0x02AD0));
            entity.Add("&csube;", char.ConvertFromUtf32(0x02AD1));
            entity.Add("&csupe;", char.ConvertFromUtf32(0x02AD2));
            entity.Add("&subsup;", char.ConvertFromUtf32(0x02AD3));
            entity.Add("&supsub;", char.ConvertFromUtf32(0x02AD4));
            entity.Add("&subsub;", char.ConvertFromUtf32(0x02AD5));
            entity.Add("&supsup;", char.ConvertFromUtf32(0x02AD6));
            entity.Add("&suphsub;", char.ConvertFromUtf32(0x02AD7));
            entity.Add("&supdsub;", char.ConvertFromUtf32(0x02AD8));
            entity.Add("&forkv;", char.ConvertFromUtf32(0x02AD9));
            entity.Add("&topfork;", char.ConvertFromUtf32(0x02ADA));
            entity.Add("&mlcp;", char.ConvertFromUtf32(0x02ADB));
            entity.Add("&Dashv;", char.ConvertFromUtf32(0x02AE4));
            entity.Add("&DoubleLeftTee;", char.ConvertFromUtf32(0x02AE4));
            entity.Add("&Vdashl;", char.ConvertFromUtf32(0x02AE6));
            entity.Add("&Barv;", char.ConvertFromUtf32(0x02AE7));
            entity.Add("&vBar;", char.ConvertFromUtf32(0x02AE8));
            entity.Add("&vBarv;", char.ConvertFromUtf32(0x02AE9));
            entity.Add("&Vbar;", char.ConvertFromUtf32(0x02AEB));
            entity.Add("&Not;", char.ConvertFromUtf32(0x02AEC));
            entity.Add("&bNot;", char.ConvertFromUtf32(0x02AED));
            entity.Add("&rnmid;", char.ConvertFromUtf32(0x02AEE));
            entity.Add("&cirmid;", char.ConvertFromUtf32(0x02AEF));
            entity.Add("&midcir;", char.ConvertFromUtf32(0x02AF0));
            entity.Add("&topcir;", char.ConvertFromUtf32(0x02AF1));
            entity.Add("&nhpar;", char.ConvertFromUtf32(0x02AF2));
            entity.Add("&parsim;", char.ConvertFromUtf32(0x02AF3));
            entity.Add("&nparsl;", char.ConvertFromUtf32(0x02AFD) + char.ConvertFromUtf32(0x020E5));
            entity.Add("&parsl;", char.ConvertFromUtf32(0x02AFD));
            entity.Add("&O22dots;", char.ConvertFromUtf32(0x0F8E2));
            entity.Add("&bonddb;", char.ConvertFromUtf32(0x0F8E3));
            entity.Add("&bondda;", char.ConvertFromUtf32(0x0F8E4));
            entity.Add("&fddbond;", char.ConvertFromUtf32(0x0F8E5));
            entity.Add("&abond;", char.ConvertFromUtf32(0x0F8E6));
            entity.Add("&wlbond;", char.ConvertFromUtf32(0x0F8E7));
            entity.Add("&wbond;", char.ConvertFromUtf32(0x0F8E8));
            entity.Add("&tcvbond;", char.ConvertFromUtf32(0x0F8E9));
            entity.Add("&tdvbond;", char.ConvertFromUtf32(0x0F8EA));
            entity.Add("&cvbond;", char.ConvertFromUtf32(0x0F8EB));
            entity.Add("&dvbond;", char.ConvertFromUtf32(0x0F8EC));
            entity.Add("&ibond;", char.ConvertFromUtf32(0x0F8ED));
            entity.Add("&qbond;", char.ConvertFromUtf32(0x0F8EE));
            entity.Add("&freerad;", char.ConvertFromUtf32(0x0F8EF));
            entity.Add("&bondrpar;", char.ConvertFromUtf32(0x0F8F0));
            entity.Add("&bondlpar;", char.ConvertFromUtf32(0x0F8F1));
            entity.Add("&bondrsqb;", char.ConvertFromUtf32(0x0F8F2));
            entity.Add("&bondlsqb;", char.ConvertFromUtf32(0x0F8F3));
            entity.Add("&bonddot;", char.ConvertFromUtf32(0x0F8F4));
            entity.Add("&prttbond;", char.ConvertFromUtf32(0x0F8F5));
            entity.Add("&prtdbond;", char.ConvertFromUtf32(0x0F8F6));
            entity.Add("&dshtbond;", char.ConvertFromUtf32(0x0F8F7));
            entity.Add("&dottbond;", char.ConvertFromUtf32(0x0F8F8));
            entity.Add("&dshdbond;", char.ConvertFromUtf32(0x0F8F9));
            entity.Add("&dotdbond;", char.ConvertFromUtf32(0x0F8FA));
            entity.Add("&dshbond;", char.ConvertFromUtf32(0x0F8FB));
            entity.Add("&dotbond;", char.ConvertFromUtf32(0x0F8FC));
            entity.Add("&tbond;", char.ConvertFromUtf32(0x0F8FD));
            entity.Add("&dbond;", char.ConvertFromUtf32(0x0F8FE));
            entity.Add("&bond;", char.ConvertFromUtf32(0x0F8FF));
            entity.Add("&fflig;", char.ConvertFromUtf32(0x0FB00));
            entity.Add("&filig;", char.ConvertFromUtf32(0x0FB01));
            entity.Add("&fllig;", char.ConvertFromUtf32(0x0FB02));
            entity.Add("&ffilig;", char.ConvertFromUtf32(0x0FB03));
            entity.Add("&ffllig;", char.ConvertFromUtf32(0x0FB04));
            entity.Add("&Ascr;", char.ConvertFromUtf32(0x1D49C));
            entity.Add("&Cscr;", char.ConvertFromUtf32(0x1D49E));
            entity.Add("&Dscr;", char.ConvertFromUtf32(0x1D49F));
            entity.Add("&Gscr;", char.ConvertFromUtf32(0x1D4A2));
            entity.Add("&Jscr;", char.ConvertFromUtf32(0x1D4A5));
            entity.Add("&Kscr;", char.ConvertFromUtf32(0x1D4A6));
            entity.Add("&Nscr;", char.ConvertFromUtf32(0x1D4A9));
            entity.Add("&Oscr;", char.ConvertFromUtf32(0x1D4AA));
            entity.Add("&Pscr;", char.ConvertFromUtf32(0x1D4AB));
            entity.Add("&Qscr;", char.ConvertFromUtf32(0x1D4AC));
            entity.Add("&Sscr;", char.ConvertFromUtf32(0x1D4AE));
            entity.Add("&Tscr;", char.ConvertFromUtf32(0x1D4AF));
            entity.Add("&Uscr;", char.ConvertFromUtf32(0x1D4B0));
            entity.Add("&Vscr;", char.ConvertFromUtf32(0x1D4B1));
            entity.Add("&Wscr;", char.ConvertFromUtf32(0x1D4B2));
            entity.Add("&Xscr;", char.ConvertFromUtf32(0x1D4B3));
            entity.Add("&Yscr;", char.ConvertFromUtf32(0x1D4B4));
            entity.Add("&Zscr;", char.ConvertFromUtf32(0x1D4B5));
            entity.Add("&ascr;", char.ConvertFromUtf32(0x1D4B6));
            entity.Add("&bscr;", char.ConvertFromUtf32(0x1D4B7));
            entity.Add("&cscr;", char.ConvertFromUtf32(0x1D4B8));
            entity.Add("&dscr;", char.ConvertFromUtf32(0x1D4B9));
            entity.Add("&fscr;", char.ConvertFromUtf32(0x1D4BB));
            entity.Add("&hscr;", char.ConvertFromUtf32(0x1D4BD));
            entity.Add("&iscr;", char.ConvertFromUtf32(0x1D4BE));
            entity.Add("&jscr;", char.ConvertFromUtf32(0x1D4BF));
            entity.Add("&kscr;", char.ConvertFromUtf32(0x1D4C0));
            entity.Add("&lscr;", char.ConvertFromUtf32(0x1D4C1));
            entity.Add("&mscr;", char.ConvertFromUtf32(0x1D4C2));
            entity.Add("&nscr;", char.ConvertFromUtf32(0x1D4C3));
            entity.Add("&pscr;", char.ConvertFromUtf32(0x1D4C5));
            entity.Add("&qscr;", char.ConvertFromUtf32(0x1D4C6));
            entity.Add("&rscr;", char.ConvertFromUtf32(0x1D4C7));
            entity.Add("&sscr;", char.ConvertFromUtf32(0x1D4C8));
            entity.Add("&tscr;", char.ConvertFromUtf32(0x1D4C9));
            entity.Add("&uscr;", char.ConvertFromUtf32(0x1D4CA));
            entity.Add("&vscr;", char.ConvertFromUtf32(0x1D4CB));
            entity.Add("&wscr;", char.ConvertFromUtf32(0x1D4CC));
            entity.Add("&xscr;", char.ConvertFromUtf32(0x1D4CD));
            entity.Add("&yscr;", char.ConvertFromUtf32(0x1D4CE));
            entity.Add("&zscr;", char.ConvertFromUtf32(0x1D4CF));
            entity.Add("&Afr;", char.ConvertFromUtf32(0x1D504));
            entity.Add("&Bfr;", char.ConvertFromUtf32(0x1D505));
            entity.Add("&Dfr;", char.ConvertFromUtf32(0x1D507));
            entity.Add("&Efr;", char.ConvertFromUtf32(0x1D508));
            entity.Add("&Ffr;", char.ConvertFromUtf32(0x1D509));
            entity.Add("&Gfr;", char.ConvertFromUtf32(0x1D50A));
            entity.Add("&Jfr;", char.ConvertFromUtf32(0x1D50D));
            entity.Add("&Kfr;", char.ConvertFromUtf32(0x1D50E));
            entity.Add("&Lfr;", char.ConvertFromUtf32(0x1D50F));
            entity.Add("&Mfr;", char.ConvertFromUtf32(0x1D510));
            entity.Add("&Nfr;", char.ConvertFromUtf32(0x1D511));
            entity.Add("&Ofr;", char.ConvertFromUtf32(0x1D512));
            entity.Add("&Pfr;", char.ConvertFromUtf32(0x1D513));
            entity.Add("&Qfr;", char.ConvertFromUtf32(0x1D514));
            entity.Add("&Sfr;", char.ConvertFromUtf32(0x1D516));
            entity.Add("&Tfr;", char.ConvertFromUtf32(0x1D517));
            entity.Add("&Ufr;", char.ConvertFromUtf32(0x1D518));
            entity.Add("&Vfr;", char.ConvertFromUtf32(0x1D519));
            entity.Add("&Wfr;", char.ConvertFromUtf32(0x1D51A));
            entity.Add("&Xfr;", char.ConvertFromUtf32(0x1D51B));
            entity.Add("&Yfr;", char.ConvertFromUtf32(0x1D51C));
            entity.Add("&afr;", char.ConvertFromUtf32(0x1D51E));
            entity.Add("&bfr;", char.ConvertFromUtf32(0x1D51F));
            entity.Add("&cfr;", char.ConvertFromUtf32(0x1D520));
            entity.Add("&dfr;", char.ConvertFromUtf32(0x1D521));
            entity.Add("&efr;", char.ConvertFromUtf32(0x1D522));
            entity.Add("&ffr;", char.ConvertFromUtf32(0x1D523));
            entity.Add("&gfr;", char.ConvertFromUtf32(0x1D524));
            entity.Add("&hfr;", char.ConvertFromUtf32(0x1D525));
            entity.Add("&ifr;", char.ConvertFromUtf32(0x1D526));
            entity.Add("&jfr;", char.ConvertFromUtf32(0x1D527));
            entity.Add("&kfr;", char.ConvertFromUtf32(0x1D528));
            entity.Add("&lfr;", char.ConvertFromUtf32(0x1D529));
            entity.Add("&mfr;", char.ConvertFromUtf32(0x1D52A));
            entity.Add("&nfr;", char.ConvertFromUtf32(0x1D52B));
            entity.Add("&ofr;", char.ConvertFromUtf32(0x1D52C));
            entity.Add("&pfr;", char.ConvertFromUtf32(0x1D52D));
            entity.Add("&qfr;", char.ConvertFromUtf32(0x1D52E));
            entity.Add("&rfr;", char.ConvertFromUtf32(0x1D52F));
            entity.Add("&sfr;", char.ConvertFromUtf32(0x1D530));
            entity.Add("&tfr;", char.ConvertFromUtf32(0x1D531));
            entity.Add("&ufr;", char.ConvertFromUtf32(0x1D532));
            entity.Add("&vfr;", char.ConvertFromUtf32(0x1D533));
            entity.Add("&wfr;", char.ConvertFromUtf32(0x1D534));
            entity.Add("&xfr;", char.ConvertFromUtf32(0x1D535));
            entity.Add("&yfr;", char.ConvertFromUtf32(0x1D536));
            entity.Add("&zfr;", char.ConvertFromUtf32(0x1D537));
            entity.Add("&Aopf;", char.ConvertFromUtf32(0x1D538));
            entity.Add("&Bopf;", char.ConvertFromUtf32(0x1D539));
            entity.Add("&Dopf;", char.ConvertFromUtf32(0x1D53B));
            entity.Add("&Eopf;", char.ConvertFromUtf32(0x1D53C));
            entity.Add("&Fopf;", char.ConvertFromUtf32(0x1D53D));
            entity.Add("&Gopf;", char.ConvertFromUtf32(0x1D53E));
            entity.Add("&Iopf;", char.ConvertFromUtf32(0x1D540));
            entity.Add("&Jopf;", char.ConvertFromUtf32(0x1D541));
            entity.Add("&Kopf;", char.ConvertFromUtf32(0x1D542));
            entity.Add("&Lopf;", char.ConvertFromUtf32(0x1D543));
            entity.Add("&Mopf;", char.ConvertFromUtf32(0x1D544));
            entity.Add("&Oopf;", char.ConvertFromUtf32(0x1D546));
            entity.Add("&Sopf;", char.ConvertFromUtf32(0x1D54A));
            entity.Add("&Topf;", char.ConvertFromUtf32(0x1D54B));
            entity.Add("&Uopf;", char.ConvertFromUtf32(0x1D54C));
            entity.Add("&Vopf;", char.ConvertFromUtf32(0x1D54D));
            entity.Add("&Wopf;", char.ConvertFromUtf32(0x1D54E));
            entity.Add("&Xopf;", char.ConvertFromUtf32(0x1D54F));
            entity.Add("&Yopf;", char.ConvertFromUtf32(0x1D550));
            entity.Add("&aopf;", char.ConvertFromUtf32(0x1D552));
            entity.Add("&bopf;", char.ConvertFromUtf32(0x1D553));
            entity.Add("&copf;", char.ConvertFromUtf32(0x1D554));
            entity.Add("&dopf;", char.ConvertFromUtf32(0x1D555));
            entity.Add("&eopf;", char.ConvertFromUtf32(0x1D556));
            entity.Add("&fopf;", char.ConvertFromUtf32(0x1D557));
            entity.Add("&gopf;", char.ConvertFromUtf32(0x1D558));
            entity.Add("&hopf;", char.ConvertFromUtf32(0x1D559));
            entity.Add("&iopf;", char.ConvertFromUtf32(0x1D55A));
            entity.Add("&jopf;", char.ConvertFromUtf32(0x1D55B));
            entity.Add("&kopf;", char.ConvertFromUtf32(0x1D55C));
            entity.Add("&lopf;", char.ConvertFromUtf32(0x1D55D));
            entity.Add("&mopf;", char.ConvertFromUtf32(0x1D55E));
            entity.Add("&nopf;", char.ConvertFromUtf32(0x1D55F));
            entity.Add("&oopf;", char.ConvertFromUtf32(0x1D560));
            entity.Add("&popf;", char.ConvertFromUtf32(0x1D561));
            entity.Add("&qopf;", char.ConvertFromUtf32(0x1D562));
            entity.Add("&ropf;", char.ConvertFromUtf32(0x1D563));
            entity.Add("&sopf;", char.ConvertFromUtf32(0x1D564));
            entity.Add("&topf;", char.ConvertFromUtf32(0x1D565));
            entity.Add("&uopf;", char.ConvertFromUtf32(0x1D566));
            entity.Add("&vopf;", char.ConvertFromUtf32(0x1D567));
            entity.Add("&wopf;", char.ConvertFromUtf32(0x1D568));
            entity.Add("&xopf;", char.ConvertFromUtf32(0x1D569));
            entity.Add("&yopf;", char.ConvertFromUtf32(0x1D56A));
            entity.Add("&zopf;", char.ConvertFromUtf32(0x1D56B));
            entity.Add("&b.Gamma;", char.ConvertFromUtf32(0x1D6AA));
            entity.Add("&b.Delta;", char.ConvertFromUtf32(0x1D6AB));
            entity.Add("&b.Theta;", char.ConvertFromUtf32(0x1D6AF));
            entity.Add("&b.Lambda;", char.ConvertFromUtf32(0x1D6B2));
            entity.Add("&b.Xi;", char.ConvertFromUtf32(0x1D6B5));
            entity.Add("&b.Pi;", char.ConvertFromUtf32(0x1D6B7));
            entity.Add("&b.Sigma;", char.ConvertFromUtf32(0x1D6BA));
            entity.Add("&b.Upsi;", char.ConvertFromUtf32(0x1D6BC));
            entity.Add("&b.Phi;", char.ConvertFromUtf32(0x1D6BD));
            entity.Add("&b.Psi;", char.ConvertFromUtf32(0x1D6BF));
            entity.Add("&b.Omega;", char.ConvertFromUtf32(0x1D6C0));
            entity.Add("&b.alpha;", char.ConvertFromUtf32(0x1D6C2));
            entity.Add("&b.beta;", char.ConvertFromUtf32(0x1D6C3));
            entity.Add("&b.gamma;", char.ConvertFromUtf32(0x1D6C4));
            entity.Add("&b.delta;", char.ConvertFromUtf32(0x1D6C5));
            entity.Add("&b.epsi;", char.ConvertFromUtf32(0x1D6C6));
            entity.Add("&b.zeta;", char.ConvertFromUtf32(0x1D6C7));
            entity.Add("&b.eta;", char.ConvertFromUtf32(0x1D6C8));
            entity.Add("&b.thetas;", char.ConvertFromUtf32(0x1D6C9));
            entity.Add("&b.iota;", char.ConvertFromUtf32(0x1D6CA));
            entity.Add("&b.kappa;", char.ConvertFromUtf32(0x1D6CB));
            entity.Add("&b.lambda;", char.ConvertFromUtf32(0x1D6CC));
            entity.Add("&b.mu;", char.ConvertFromUtf32(0x1D6CD));
            entity.Add("&b.nu;", char.ConvertFromUtf32(0x1D6CE));
            entity.Add("&b.xi;", char.ConvertFromUtf32(0x1D6CF));
            entity.Add("&b.pi;", char.ConvertFromUtf32(0x1D6D1));
            entity.Add("&b.rho;", char.ConvertFromUtf32(0x1D6D2));
            entity.Add("&b.sigmav;", char.ConvertFromUtf32(0x1D6D3));
            entity.Add("&b.sigma;", char.ConvertFromUtf32(0x1D6D4));
            entity.Add("&b.tau;", char.ConvertFromUtf32(0x1D6D5));
            entity.Add("&b.upsi;", char.ConvertFromUtf32(0x1D6D6));
            entity.Add("&b.phi;", char.ConvertFromUtf32(0x1D6D7));
            entity.Add("&b.chi;", char.ConvertFromUtf32(0x1D6D8));
            entity.Add("&b.psi;", char.ConvertFromUtf32(0x1D6D9));
            entity.Add("&b.omega;", char.ConvertFromUtf32(0x1D6DA));
            entity.Add("&b.epsiv;", char.ConvertFromUtf32(0x1D6DC));
            entity.Add("&b.thetav;", char.ConvertFromUtf32(0x1D6DD));
            entity.Add("&b.kappav;", char.ConvertFromUtf32(0x1D6DE));
            entity.Add("&b.phiv;", char.ConvertFromUtf32(0x1D6DF));
            entity.Add("&b.rhov;", char.ConvertFromUtf32(0x1D6E0));
            entity.Add("&b.piv;", char.ConvertFromUtf32(0x1D6E1));
            entity.Add("&b.Gammad;", char.ConvertFromUtf32(0x1D7CA));
            entity.Add("&b.gammad;", char.ConvertFromUtf32(0x1D7CB));
            #endregion

            if (hex)
            {
                #region Entity
                entity.Add("&Tab;", char.ConvertFromUtf32(0x00009));
                entity.Add("&NewLine;", char.ConvertFromUtf32(0x0000A));
                entity.Add("&excl;", char.ConvertFromUtf32(0x00021));
                //entity.Add("&quot;", char.ConvertFromUtf32(0x00022));
                //entity.Add("&QUOT;", char.ConvertFromUtf32(0x00022));
                entity.Add("&num;", char.ConvertFromUtf32(0x00023));
                entity.Add("&dollar;", char.ConvertFromUtf32(0x00024));
                entity.Add("&percnt;", char.ConvertFromUtf32(0x00025));
                //entity.Add("&amp;", char.ConvertFromUtf32(0x00026));
                // entity.Add("&AMP;", char.ConvertFromUtf32(0x00026));
                //entity.Add("&apos;", char.ConvertFromUtf32(0x00027));
                entity.Add("&lpar;", char.ConvertFromUtf32(0x00028));
                entity.Add("&rpar;", char.ConvertFromUtf32(0x00029));
                entity.Add("&ast;", char.ConvertFromUtf32(0x0002A));
                entity.Add("&plus;", char.ConvertFromUtf32(0x0002B));
                entity.Add("&comma;", char.ConvertFromUtf32(0x0002C));
                entity.Add("&period;", char.ConvertFromUtf32(0x0002E));
                entity.Add("&sol;", char.ConvertFromUtf32(0x0002F));
                entity.Add("&colon;", char.ConvertFromUtf32(0x0003A));
                entity.Add("&semi;", char.ConvertFromUtf32(0x0003B));
                //entity.Add("&lt;", char.ConvertFromUtf32(0x0003C));
                //entity.Add("&LT;", char.ConvertFromUtf32(0x0003C));
                entity.Add("&bne;", char.ConvertFromUtf32(0x0003D) + char.ConvertFromUtf32(0x020E5));
                entity.Add("&equals;", char.ConvertFromUtf32(0x0003D));
                entity.Add("&nvgt;", char.ConvertFromUtf32(0x0003E) + char.ConvertFromUtf32(0x020D2));
                //entity.Add("&gt;", char.ConvertFromUtf32(0x0003E));
                //entity.Add("&GT;", char.ConvertFromUtf32(0x0003E));
                entity.Add("&quest;", char.ConvertFromUtf32(0x0003F));
                entity.Add("&commat;", char.ConvertFromUtf32(0x00040));
                entity.Add("&lsqb;", char.ConvertFromUtf32(0x0005B));
                entity.Add("&lbrack;", char.ConvertFromUtf32(0x0005B));
                entity.Add("&bsol;", char.ConvertFromUtf32(0x0005C));
                entity.Add("&rsqb;", char.ConvertFromUtf32(0x0005D));
                entity.Add("&rbrack;", char.ConvertFromUtf32(0x0005D));
                entity.Add("&Hat;", char.ConvertFromUtf32(0x0005E));
                entity.Add("&lowbar;", char.ConvertFromUtf32(0x0005F));
                entity.Add("&UnderBar;", char.ConvertFromUtf32(0x0005F));
                entity.Add("&grave;", char.ConvertFromUtf32(0x00060));
                entity.Add("&DiacriticalGrave;", char.ConvertFromUtf32(0x00060));
                entity.Add("&fjlig;", char.ConvertFromUtf32(0x00066) + char.ConvertFromUtf32(0x0006A));
                entity.Add("&lcub;", char.ConvertFromUtf32(0x0007B));
                entity.Add("&lbrace;", char.ConvertFromUtf32(0x0007B));
                entity.Add("&vert;", char.ConvertFromUtf32(0x0007C));
                entity.Add("&VerticalLine;", char.ConvertFromUtf32(0x0007C));
                entity.Add("&rbrace;", char.ConvertFromUtf32(0x0007D));
                entity.Add("&verbar;", char.ConvertFromUtf32(0x0007C));
                entity.Add("&rcub;", char.ConvertFromUtf32(0x0007D));
                #endregion

                foreach (KeyValuePair<string, string> kvp in entity) str = str.Replace(kvp.Key, kvp.Value);
            }
            else
            { foreach (KeyValuePair<string, string> kvp in entity) str = str.Replace(kvp.Value, kvp.Key); }
        }

        public static string HtmlEntityDecode(string str, bool isXml)
        {
            if (isXml)
            {
                str = Regex.Replace(str, "&(quot|amp|apos|lt|gt);", "&amp;$1;", RegexOptions.IgnoreCase);
                str = Regex.Replace(str, "&#x[0]*(22|26|27|3C|3E);", "&amp;#x$1;", RegexOptions.IgnoreCase);
                str = Regex.Replace(str, "&#[0]*(34|38|39|60|62);", "&amp;$1;", RegexOptions.IgnoreCase);
            }

            return WebUtility.HtmlDecode(str);
        }

        public static bool CheckForProperPairs(string arg, string ope, string clo)
        {
            if (!string.IsNullOrWhiteSpace(arg))
            {
                if (!string.IsNullOrWhiteSpace(ope) && !string.IsNullOrWhiteSpace(clo))
                {
                    string T0 = Regex.Replace(arg, string.Format("[^{0}{1}]", WordtoXmlconversion.RegularExpressions.BuildRegularExpression(ope, false), WordtoXmlconversion.RegularExpressions.BuildRegularExpression(clo, false)), string.Empty);
                    while (!string.IsNullOrEmpty(T0))
                    {
                        string T1 = T0.Replace(ope + clo, string.Empty);
                        if (T1 == T0) return false;
                        T0 = T1;
                    }
                }
            }
            return true;
        }

        public static string CleanSearchText(string str, bool skipSymbolChange = false)
        {
            if (string.IsNullOrEmpty(str)) return string.Empty;
            str = str.Replace("^t", " ");
            str = str.Replace("^", "^^");
            str = str.Replace("\t", " ");
            if (!skipSymbolChange)
            {
                str = Regex.Replace(str, @"[^\u0021-\u007E\s\u2026\u201C\u201D]", "#");
            }
            str = str.Replace("\u0028", "^?");
            str = str.Replace("#", "^?");
            str = Regex.Replace(str, "[ \u00A0]+", "^w");
            //str = Regex.Replace(str, "\u00A4", "^w");
            return str;
        }

        public static string CleanString(string text)
        {
            if (string.IsNullOrEmpty(text)) return string.Empty;
            text = Regex.Replace(text, @"[\u00C6]", "AE");
            text = Regex.Replace(text, @"[\u00E6]", "ae");
            text = Regex.Replace(text, @"[\u013F\u0141]", "L");
            text = Regex.Replace(text, @"[\u0140\u0142]", "l");
            text = Regex.Replace(text, @"[\u0149]", "n");
            text = Regex.Replace(text, @"[\u00D8\u04E6]", "O");
            text = Regex.Replace(text, @"[\u00F8\u04E7]", "o");
            text = Regex.Replace(text, @"\b[\u00DF]", "Ss");
            text = Regex.Replace(text, @"[\u00DF]", "ss");
            text = Regex.Replace(text, @"[\u0152]", "OE");
            text = Regex.Replace(text, @"[\u0153]", "oe");
            text = Regex.Replace(text, @"[\u0131]", "i");

            return Regex.Replace(text.Normalize(NormalizationForm.FormKD), @"\p{M}", string.Empty);
        }
        
        public static string CleanStr(string str)
        {
            if (string.IsNullOrWhiteSpace(str)) return string.Empty;

            str = Regex.Replace(str, @"( and | & | the | are | is )", @" ", RegexOptions.IgnoreCase);
            str = Regex.Replace(str, @"[^\p{L}\d]+", " ");
            str = Regex.Replace(str, @"\s+", @" ");

            return str.Trim();
        }

        public static string CleanXElement(XElement element, List<string> elementNames = null) // spirit 37402 elementnames added
        {
            if (element != null)
            {
                if (elementNames == null) // spirit 37402
                {
                    elementNames = new List<string> { "DEL", "QUERY", "xref" };
                }

                XElement temp = new XElement(element);
                //foreach (XElement del in temp.Descendants("DEL").Reverse())
                //{ del.Remove(); }
                #region spirit# :: 12428
                //foreach (string E0 in new string[] { "DEL", "QUERY", "xref" })
                foreach (string E0 in elementNames) // spirit 37402
                {
                    foreach (XElement del in temp.Descendants(E0).Reverse())
                    {
                        bool canRemove = true;
                        if (del.Name.LocalName == "xref")
                        {
                            XAttribute att = del.Attribute("ref-type");
                            if (att == null) canRemove = false;
                            else if (!Regex.IsMatch(att.Value, @"^(footnote|endnote|comment)$", RegexOptions.IgnoreCase)) canRemove = false;
                        }
                        if (canRemove) del.Remove();
                    }
                }
                #endregion
                return temp.Value;
            }
            return string.Empty;
        }


        public static string MakeKey(XElement element, int len = 3, bool retainCasing = false)
        {
            return Strings.MakeKey(Strings.CleanXElement(element), len, retainCasing);
        }

        public static string MakeKey(string str, int len = 3, bool retainCasing = false, string supNum = "", string strNum = "")
        {
            if (!string.IsNullOrWhiteSpace(str))
            {
                str = Strings.CleanString(str);

                str = Regex.Replace(str, @"[\p{Ps}\p{Pe}\p{Pi}\p{Pf}]+", string.Empty);
                str = Regex.Replace(str, @"[^\p{N}\p{L}]+", " ");
                str = Regex.Replace(str, @"\b(\p{N}+)\b", " ");

                if (len >= 3)
                {
                    if (str == str.ToUpper())
                        str = Regex.Replace(str, string.Format(@"\b(\p{{L}}{{{0}}})\p{{L}}+\b", len), "$1");
                    else
                        str = Regex.Replace(str, string.Format(@"\b(\p{{L}}\p{{Ll}}{{{0}}})\p{{Ll}}+\b", len - 1), "$1");
                }

                if (!string.IsNullOrWhiteSpace(strNum) && Regex.IsMatch(supNum, strNum) && Regex.IsMatch(str, @"^(Fig[\s]?|Tab[\s]?)$", RegexOptions.IgnoreCase)) { str = string.Format("Sup {0}", str); } //SupplementFigureImageLocatorAsMMC

                str = Regex.Replace(str, @"[\s]{2,}", " ").Trim();

                if (!string.IsNullOrEmpty(str))

                    if (retainCasing)
                    {
                        return str;
                    }
                    else
                    {
                        return str.ToLower().Replace(' ', '_');
                    }
            }

            return "???";
        }

        public static string CleanSkipWords(string str)
        {
            if (string.IsNullOrEmpty(str)) return string.Empty;
            str = Regex.Replace(str, @"[^\p{N}\p{L}]+", " ");
            str = Regex.Replace(str, WordtoXmlconversion.SpiceBase._skip_words, string.Empty);
            str = Regex.Replace(str, @"\b(\p{L}\p{Ll}{2})\p{Ll}+\b", "$1");
            str = Regex.Replace(str, @"[\s]{2,}", " ");
            return str.Trim().ToLower();
        }

        public static string CleanDot(string str)
        {
            return Regex.Replace(str, @"[\.]+", string.Empty);
        }

        public static string CleanPunctuation(string str)
        {
            return Regex.Replace(str, @"[\p{P}\p{S}]+", string.Empty).Trim();
        }

        public static string IdentifyNameParts(string str, bool few, bool wocomma = false)
        {
            str = Regex.Replace(str, @"([^,]) (et[\.]?[ ]?al)\b", "$1, $2", RegexOptions.IgnoreCase);
            str = Regex.Replace(str, @"( and | &amp; | & |; )", ", ");
            str = Regex.Replace(str, @",\s*,", ",");
            str = Regex.Replace(str, @"\s+", " ").Trim();
            str = Regex.Replace(str, @"(\p{Ll})\.$", "$1");
            str = ", " + str + ",";
            str = Regex.Replace(str, @", et[\.]?[ ]?al\.?,", ", <etal></etal>,", RegexOptions.IgnoreCase);

            Regex regex = null;

            //regex = new Regex(@", ([\p{Lu}/]{5,}[\.]?|(?:[^-,;<>]*?)(?i)\b(to|of|service|commission|department|institute|university|organization|organisation|united|associations?|global|council|collaboration)\b(?:[^,;<>]*?)),"); //removed "the" for spirit 12730
            regex = new Regex(string.Format(@", ([\p{{Lu}}/]{{5,}}[\.]?|(?:[^\-,;<>]*?)(?i)\b({0})\b(?:[^,;<>]*?)),", WordtoXmlconversion.SpiceBase._collab)); //removed "the" for spirit 12730
            while (regex.IsMatch(str)) str = regex.Replace(str, ", <name><surname>$1</surname></name>,");

            string PAR = string.Format("(?<par>(({0}) |)({0}))", WordtoXmlconversion.SpiceBase._particle_all); //spirit ID 9832
            string SUF = string.Format("(?<suf>{0})", WordtoXmlconversion.SpiceBase._suffix);

            //'Th' added for spirit 10809
            const string INI_0U = @"\p{Lu}\.?([ \-\u2010]?(\p{Lu}|Th)\b\.?)*";
            // #6655 ::to handle pattern "Siobhan O'Neill & Jose Miguel Caldas-de-Almeida"
            // spirit 9623:: "d" added to handle "d'Eramo G"
            const string NME_PF = @"(St\. )?";
            const string NME_0R = @"([dO][\u0027\u2019])?\p{Lu}([\u0027\u2019\p{L}]+([\-\u2010]\p{L}[\u0027\u2019\p{L}]*)+|[\u0027\u2019\p{L}]+)\b"; //14048::"O" added to handle "O'Neill BP"
            // # 11161 :: LINDA ROULEAU
            const string NME_0L = @"([dO][\u0027\u2019])?\p{Lu}([\u0027\u2019\p{Ll}]+([\-\u2010]\p{L}[\u0027\u2019\p{Ll}]*)+|[\u0027\u2019\p{Ll}]+)\b"; //14048::"O" added to handle "O'Neill BP"

            string INI_1U = string.Format(@"(?<ini>{0})", INI_0U);

            //particle added to handle "João C. Diniz da Costa"
            string SNM_1R = string.Format(@"(?<snm>{0}(({2}[\-\u2010])?{1} (({2}) )?){{0,2}}{1})", NME_PF, NME_0R, WordtoXmlconversion.SpiceBase._particle_all);
            // string SNM_1L = string.Format(@"(?<snm>{0}({1} (({2}) )?){{0,2}}{1})", NME_PF, NME_0L, WordtoXmlconversion.SpiceBase._particle_all);
            string SNM_1L = string.Format(@"(?<snm>{0}(({2}[\-\u2010])?{1} (({2}) )?){{0,2}}{1})", NME_PF, NME_0L, WordtoXmlconversion.SpiceBase._particle_all);

            string SNM_2R = string.Format(@"(?<snm>{0}{1})", NME_PF, NME_0R);
            string SNM_2L = string.Format(@"(?<snm>{0}{1})", NME_PF, NME_0L);

            string FNM_0R = @"\p{Lu}(\p{L}+([\-\u2010]\p{L}+)*|\p{L}+)\b";
            //string FNM_1R = string.Format(@"(?<fnm>{0}( {0})*( {1})?)", FNM_0R, INI_0U); // | \p{Lu}\p{L}+\b            
            string FNM_1R = string.Format(@"(?<fnm>({1} )?{0}( {0})*( {1})?)", FNM_0R, INI_0U); // | \p{Lu}\p{L}+\b,  ({1} )? added front (K Ravi S Selva)           

            // Name, Initials Name Jr.
            //regex = new Regex(", (" + par + " )?" + sn1 + ", " + ini + " " + fnm + ",? " + suf + ",");
            regex = new Regex(", (" + PAR + " )?" + SNM_2R + ", " + INI_1U + "( " + FNM_1R + ")?" + ",? " + SUF + ","); //Updated for spirit 10572 
            while (regex.IsMatch(str)) str = regex.Replace(str, ", <name><given-names>${ini} ${fnm}</given-names><surname>${par} ${snm}</surname><suffix>${suf}</suffix></name>,");

            // Name, Initials Name
            regex = new Regex(", (" + PAR + " )?" + SNM_2R + ", " + INI_1U + " " + FNM_1R + ",");
            while (regex.IsMatch(str)) str = regex.Replace(str, ", <name><given-names>${ini} ${fnm}</given-names><surname>${par} ${snm}</surname></name>,");

            // Name, Jr. Initials
            regex = new Regex(", (" + PAR + " )?" + SNM_2R + ", " + SUF + ",? " + FNM_1R + ",");
            while (regex.IsMatch(str)) str = regex.Replace(str, ", <name><given-names>${fnm}</given-names><surname>${par} ${snm}</surname><suffix>${suf}</suffix></name>,");

            // Name, Initials Jr.
            regex = new Regex(", (" + PAR + " )?" + SNM_2R + ", " + FNM_1R + ",? " + SUF + ",");
            while (regex.IsMatch(str)) str = regex.Replace(str, ", <name><given-names>${fnm}</given-names><surname>${par} ${snm}</surname><suffix>${suf}</suffix></name>,");

            // Name, Initials
            regex = new Regex(", (" + PAR + " )?" + SNM_2R + ", " + FNM_1R + ",");
            while (regex.IsMatch(str)) str = regex.Replace(str, ", <name><given-names>${fnm}</given-names><surname>${par} ${snm}</surname></name>,");

            // Name, Initials
            regex = new Regex(", (" + PAR + " )?" + SNM_2R + ", " + FNM_1R + ",");
            while (regex.IsMatch(str)) str = regex.Replace(str, ", <name><given-names>${fnm}</given-names><surname>${par} ${snm}</surname></name>,");

            // Name Name Name Jr. A.B.
            regex = new Regex(", (" + PAR + " )?" + SNM_1R + ",? " + SUF + ",? " + INI_1U + ",");
            while (regex.IsMatch(str)) str = regex.Replace(str, ", <name><given-names>${ini}</given-names><surname>${par} ${snm}</surname><suffix>${suf}</suffix></name>,");

            // Name Name Name A.B. Jr.
            regex = new Regex(", (" + PAR + " )?" + SNM_1L + ",? " + INI_1U + ",? " + SUF + ",");
            while (regex.IsMatch(str)) str = regex.Replace(str, ", <name><given-names>${ini}</given-names><surname>${par} ${snm}</surname><suffix>${suf}</suffix></name>,");

            regex = new Regex(", (" + PAR + " )?" + SNM_1R + ", " + INI_1U + ",? " + SUF + ",");
            while (regex.IsMatch(str)) str = regex.Replace(str, ", <name><given-names>${ini}</given-names><surname>${par} ${snm}</surname><suffix>${suf}</suffix></name>,");

            // A.B. Name Name Name Jr.
            regex = new Regex(", " + INI_1U + " (" + PAR + " )?" + SNM_1R + ",? " + SUF + ",");
            while (regex.IsMatch(str)) str = regex.Replace(str, ", <name><given-names>${ini}</given-names><surname>${par} ${snm}</surname><suffix>${suf}</suffix></name>,");

            // Name Name Name A.B.
            regex = new Regex(", (" + PAR + " )?" + SNM_1L + ",? " + INI_1U + ",");
            while (regex.IsMatch(str)) str = regex.Replace(str, ", <name><given-names>${ini}</given-names><surname>${par} ${snm}</surname></name>,");

            regex = new Regex(", (" + PAR + " )?" + SNM_1R + ", " + INI_1U + ",");
            while (regex.IsMatch(str)) str = regex.Replace(str, ", <name><given-names>${ini}</given-names><surname>${par} ${snm}</surname></name>,");

            #region 52150::Lakshmi
            if (wocomma)
            {
                regex = new Regex(", (" + PAR + " )?" + SNM_1R + ", " + INI_1U);
                while (regex.IsMatch(str)) str = regex.Replace(str, ", <name><given-names>${ini}</given-names><surname>${par} ${snm}</surname></name>");
            }
            #endregion                       

            // Name Name Name Jr. Initials
            regex = new Regex(", (" + PAR + " )?" + SNM_1R + ",? " + SUF + ",? " + FNM_1R + ",");
            while (regex.IsMatch(str)) str = regex.Replace(str, ", <name><given-names>${fnm}</given-names><surname>${par} ${snm}</surname><suffix>${suf}</suffix></name>,");

            // Name Name Name Initials Jr.
            regex = new Regex(", (" + PAR + " )?" + SNM_1R + ", " + FNM_1R + ",? " + SUF + ",");
            while (regex.IsMatch(str)) str = regex.Replace(str, ", <name><given-names>${fnm}</given-names><surname>${par} ${snm}</surname><suffix>${suf}</suffix></name>,");

            // Initials Name Name Name Jr.
            regex = new Regex(", " + FNM_1R + " (" + PAR + " )" + SNM_1R + ",? " + SUF + ",");  //Added for spirit 10071
            while (regex.IsMatch(str)) str = regex.Replace(str, ", <name><given-names>${fnm}</given-names><surname>${par} ${snm}</surname><suffix>${suf}</suffix></name>,");

            regex = new Regex(", " + FNM_1R + " (" + PAR + " )?" + SNM_1R + ",? " + SUF + ",");
            while (regex.IsMatch(str)) str = regex.Replace(str, ", <name><given-names>${fnm}</given-names><surname>${par} ${snm}</surname><suffix>${suf}</suffix></name>,");

            // spirit 59965 :: 200327 :: Handeling given name
            // A.B. Initials Name Name
            regex = new Regex(", " + FNM_1R + " (" + PAR + " )?" + SNM_1R + ",");
            while (regex.IsMatch(str)) str = regex.Replace(str, ", <name><given-names>${fnm}</given-names><surname>${par} ${snm}</surname></name>,");

            // A.B. Name Name Name
            regex = new Regex(", " + INI_1U + " (" + PAR + " )?" + SNM_1R + ",");
            while (regex.IsMatch(str)) str = regex.Replace(str, ", <name><given-names>${ini}</given-names><surname>${par} ${snm}</surname></name>,");

            // Name Name Name Initials
            // Mark Rodwell and Alan Thorpe - causing problem
            // regex = new Regex(", (" + PAR + " )?" + SNM_1R + ", " + FNM_1R + ",");
            regex = new Regex(", (" + PAR + " )?" + SNM_1R + ", " + FNM_0R + ",");
            while (regex.IsMatch(str)) str = regex.Replace(str, ", <name><given-names>${fnm}</given-names><surname>${par} ${snm}</surname></name>,");

            // Initials Name Name Name
            regex = new Regex(", " + FNM_1R + " (" + PAR + " )" + SNM_1R + ","); //Added for spirit 10071
            while (regex.IsMatch(str)) str = regex.Replace(str, ", <name><given-names>${fnm}</given-names><surname>${par} ${snm}</surname></name>,");

            regex = new Regex(", " + FNM_1R + " (" + PAR + " )?" + SNM_1R + ",");
            while (regex.IsMatch(str)) str = regex.Replace(str, ", <name><given-names>${fnm}</given-names><surname>${par} ${snm}</surname></name>,");

            // Initials A.B. Name Name Name Jr.
            regex = new Regex(", " + FNM_1R + " " + INI_1U + " (" + PAR + " )?" + SNM_1R + ",? " + SUF + ",");
            while (regex.IsMatch(str)) str = regex.Replace(str, ", <name><given-names>${fnm} ${ini}</given-names><surname>${par} ${snm}</surname><suffix>${suf}</suffix></name>,");

            regex = new Regex(", " + FNM_1R + " " + INI_1U + " (" + PAR + " )?" + SNM_1R + ",");
            while (regex.IsMatch(str)) str = regex.Replace(str, ", <name><given-names>${fnm} ${ini}</given-names><surname>${par} ${snm}</surname></name>,");

            regex = new Regex("^, " + SNM_2R + ",$");
            while (regex.IsMatch(str)) str = regex.Replace(str, ", <name><surname>${snm}</surname></name>,");

            #region degrees
            regex = new Regex(@", (Ed\.[ ]?D\.|D\.[ ]?Ed\.|Ph\.[ ]?D\.),");
            while (regex.IsMatch(str)) str = regex.Replace(str, ", <degrees>$1</degrees>,");

            str = Regex.Replace(str, @"</degrees>, <degrees>", ", ");
            str = Regex.Replace(str, @"</name>, <degrees>([^<>]*?)</degrees>", "<degrees>$1</degrees></name>");
            #endregion            

            str = Regex.Replace(str, @"[\s,]+<(/|)(name|etal|given-names|surname|suf)>", "<$1$2>");
            str = Regex.Replace(str, @"<(/|)(name|etal|given-names|surname|suf)>[\s,]+", "<$1$2>");

            if (few) str = Regex.Replace(str, "([^<>]+)$", string.Empty);

            if (!Regex.IsMatch(str, "([^<>]+?<(name|etal)>|</(name|etal)>[^<>])")) return str;

            if (few)
            {
                Match match = Regex.Match(str, @"^(?:<(name|etal)>(.+?)</\1>)+");
                if (match.Success) return match.Value;
            }

            return string.Empty;
        }

      

        public static string AbbreviateToInitials(string name, bool ignoreHyphenLowercaseAbbreviatedInitial = false, bool bIgnoreAposLowercaseAbbreviatedInitial = false, bool ignoreAposandHyphenaroundInitial = false)
        {
            string S1 = name;
            //if (name.Length > 1) name = name.Substring(0, 1) + Regex.Replace(name.Substring(1), @"[^\-\p{Lu}]+", ".");
            name = Regex.Replace(name, @"\b(\p{L}+)\b", delegate (Match match) { return match.Value.Substring(0, 1) + Regex.Replace(match.Value.Substring(1), @"[^\-\p{Lu}]+", string.Empty) + "."; });
            if (ignoreHyphenLowercaseAbbreviatedInitial) name = Regex.Replace(name, @"(-\p{Ll}\b)", string.Empty); //spirit 25539
            if (bIgnoreAposLowercaseAbbreviatedInitial) name = Regex.Replace(name, @"('\p{Ll}\b)", string.Empty);//Spirit 54377
            if (ignoreAposandHyphenaroundInitial)
            {
                if ((Regex.IsMatch(name, @"(\p{Lu}+\.\')")) || (Regex.IsMatch(name, @"(\p{Lu}+\.\′)")))
                {
                    name = Regex.Replace(name, @"(\.\')", "\'");
                    name = Regex.Replace(name, @"(\.\′)", "′");
                }
            }
            name = Regex.Replace(name, @"(\.|\-)[\.\u00B7]+", "$1");
            name = Regex.Replace(name, @"(^[\-]+|[\-]+$)", string.Empty);
            return name.Trim();
        }

        public static string InitialsFormat(string name, bool dot, bool space, bool xml, bool skipHyphenatedGivenName = false, bool checkExpandedGivenNameSpace = false, bool ignoreAposandHyphenaroundInitial = false)
        {
            if (string.IsNullOrEmpty(name)) return string.Empty;

            if (xml) name = Regex.Replace(name, @" <[^<>]*?>", string.Empty);

            bool rSpa = true;

            if (dot)
            {
                string[] tArr = name.Split(' ');

                for (int j = tArr.Length; j >= 1; j--)
                {
                    string tStr = tArr[j - 1];

                    if (tStr != tStr.ToUpper())
                    {
                        rSpa = false;

                        if ((tStr.Contains("-") || (tStr.Length == 2)) && !tStr.Contains("."))
                        {
                            bool add = true;
                            string[] tArr2 = tStr.Split('-');

                            foreach (string str in tArr2)
                            {
                                if (Regex.IsMatch(str, @"^\p{Lu}[h]$"))
                                {
                                    continue;
                                }
                                if ((str != str.ToUpper()) && str.Length > 1) // 2
                                {
                                    add = false;
                                    break;
                                }
                            }

                            if (add) tArr[j - 1] = string.Join(".-", tArr2) + ".";
                        }
                    }
                    else
                    {
                        bool pAdd = true;

                        for (int i = tStr.Length; i >= 1; i--)
                        {
                            switch (tStr.Substring(i - 1, 1))
                            {
                                case ".":
                                case "'":
                                case "′":
                                case ")":
                                case "(":
                                    pAdd = false;
                                    break;

                                case " ":
                                case "-":
                                    pAdd = true;
                                    break;

                                default:
                                    if (pAdd) tStr = tStr.Substring(0, i) + "." + tStr.Substring(i);
                                    pAdd = (tStr.Substring(i - 1, 1) != tStr.Substring(i - 1, 1).ToLower());
                                    break;
                            }

                        }

                        tArr[j - 1] = tStr;
                    }
                }

                name = string.Join(" ", tArr);
            }
            else
            {
                if (space)
                {
                    name = name.Replace(".", string.Empty);
                }
                else
                {
                    string[] tArr = name.Split(' ');

                    for (int j = tArr.Length; j >= 1; j--)
                    {
                        string tStr = tArr[j - 1];
                        if (tStr != tStr.ToUpper()) rSpa = false;
                        tArr[j - 1] = tStr.Replace(".", "").Replace(",", ""); //spirit 54568 .Replace(",", "") added
                    }

                    name = string.Join(" ", tArr);
                }
            }

            if (space)
            {
                bool pAdd = false;

                for (int i = name.Length; i >= 1; i--)
                {
                    switch (name.Substring(i - 1, 1))
                    {
                        case ".":
                            if (pAdd) name = name.Substring(0, i) + " " + name.Substring(i);
                            pAdd = false;
                            break;

                        case " ":
                        case "-":
                            pAdd = false;
                            break;

                        case "'":
                        case "′":
                            if (pAdd && !ignoreAposandHyphenaroundInitial) name = name.Substring(0, i) + " " + name.Substring(i);
                            pAdd = false;
                            break;

                        default:
                            if (pAdd)
                            {
                                if (checkExpandedGivenNameSpace && Regex.IsMatch(name.Substring(i), @"(\p{Lu}\p{Ll}+)")) { } //Spirit #: 64735
                                else { name = name.Substring(0, i) + " " + name.Substring(i); }
                            }
                            pAdd = (name.Substring(i - 1, 1) != name.Substring(i - 1, 1).ToLower());
                            break;
                    }
                }
            }
            else
            {
                if (rSpa)
                {
                    name = name.Replace(" ", string.Empty);
                }
                else
                {
                    string[] tArr = name.Split(' ');

                    for (int j = tArr.Length; j >= 1; j--)
                    {
                        string tStr = tArr[j - 1];
                        if ((tStr != tStr.ToUpper()) && !tStr.EndsWith(".")) tArr[j - 1] = " " + tStr + " ";
                    }

                    name = string.Join(string.Empty, tArr).Trim();

                    name = Regex.Replace(name, "[ ]+", " ");
                    //name = name.Replace(". ", ".");
                }
            }

            return name;
        }

        public static string InitialsFormat_ELS(string name, bool dot, bool space, bool xml, bool skipHyphenatedGivenName = false, bool checkExpandedGivenNameSpace = false)
        {
            if (string.IsNullOrEmpty(name)) return string.Empty;

            if (xml) name = Regex.Replace(name, @"<[^<>]*?>", string.Empty);

            bool rSpa = true;

            if (dot)
            {
                string[] tArr = name.Split(' ');

                for (int j = tArr.Length; j >= 1; j--)
                {
                    string tStr = tArr[j - 1];

                    if (tStr != tStr.ToUpper())
                    {
                        rSpa = false;

                        if ((tStr.Contains("-") || (tStr.Length == 2)) && !tStr.Contains("."))
                        {
                            bool add = true;
                            string[] tArr2 = tStr.Split('-');

                            foreach (string str in tArr2)
                            {
                                if (Regex.IsMatch(str, @"^\p{Lu}[h]$"))
                                {
                                    continue;
                                }
                                if ((str != str.ToUpper()) && str.Length > 1) // 2
                                {
                                    add = false;
                                    break;
                                }
                            }

                            if (add) tArr[j - 1] = string.Join(".-", tArr2) + ".";
                        }
                    }
                    else
                    {
                        bool pAdd = true;

                        for (int i = tStr.Length; i >= 1; i--)
                        {
                            switch (tStr.Substring(i - 1, 1))
                            {
                                case ".":
                                    pAdd = false;
                                    break;

                                case " ":
                                case "-":
                                    pAdd = true;
                                    break;

                                default:
                                    if (pAdd) tStr = tStr.Substring(0, i) + "." + tStr.Substring(i);
                                    pAdd = (tStr.Substring(i - 1, 1) != tStr.Substring(i - 1, 1).ToLower());
                                    break;
                            }

                        }

                        tArr[j - 1] = tStr;
                    }
                }

                name = string.Join(" ", tArr);
            }
            else
            {
                if (space)
                {
                    name = name.Replace(".", string.Empty);
                }
                else
                {
                    string[] tArr = name.Split(' ');

                    for (int j = tArr.Length; j >= 1; j--)
                    {
                        string tStr = tArr[j - 1];
                        if (tStr != tStr.ToUpper()) rSpa = false;
                        tArr[j - 1] = tStr.Replace(".", "");//.Replace(",", ""); Removed comma replace due to STAMS: 212912 //spirit 54568 .Replace(",", "") added
                    }

                    name = string.Join(" ", tArr);
                }
            }

            if (space)
            {
                bool pAdd = false;

                for (int i = name.Length; i >= 1; i--)
                {
                    switch (name.Substring(i - 1, 1))
                    {
                        case ".":
                            if (pAdd) name = name.Substring(0, i) + " " + name.Substring(i);
                            pAdd = false;
                            break;

                        case " ":
                        case "-":
                            pAdd = false;
                            break;

                        default:
                            if (pAdd)
                            {
                                if (checkExpandedGivenNameSpace && Regex.IsMatch(name.Substring(i), @"(\p{Lu}\p{Ll}+)")) { } //Spirit #: 64735
                                else { name = name.Substring(0, i) + " " + name.Substring(i); }
                            }
                            pAdd = (name.Substring(i - 1, 1) != name.Substring(i - 1, 1).ToLower());
                            break;
                    }
                }
            }
            else
            {
                if (rSpa)
                {
                    name = name.Replace(" ", string.Empty);
                }
                else
                {
                    string[] tArr = name.Split(' ');

                    for (int j = tArr.Length; j >= 1; j--)
                    {
                        string tStr = tArr[j - 1];
                        if ((tStr != tStr.ToUpper()) && !tStr.EndsWith(".")) tArr[j - 1] = " " + tStr + " ";
                    }

                    name = string.Join(string.Empty, tArr).Trim();

                    name = Regex.Replace(name, "[ ]+", " ");
                    //name = name.Replace(". ", ".");
                }
            }

            return name;
        }

        public static bool CompareName(string orgSurname, string orgGivenname, string refSurname, string refGivenname, int mode)
        {
            switch (mode)
            {
                case 1:
                    if (string.Compare(orgSurname, refSurname) == 0)
                    {
                        if (string.IsNullOrEmpty(orgSurname) || string.IsNullOrEmpty(refSurname)) return true;
                        if (string.Compare(orgGivenname, refGivenname) == 0) return true;
                    }
                    break;

                case 2:
                    if (string.Compare(orgSurname, refSurname) == 0)
                    {
                        if (string.IsNullOrEmpty(orgGivenname)) return true;////sonar13   if (string.IsNullOrEmpty(orgGivenname) || string.IsNullOrEmpty(orgGivenname)) return true;
                        if (string.Compare(InitialsFormat(orgGivenname, true, false, false), InitialsFormat(AbbreviateToInitials(refGivenname), true, false, false)) == 0) return true;
                    }
                    break;

                case 3:
                    if (string.Compare(CleanString(orgSurname), CleanString(refSurname)) == 0)
                    {
                        if (string.IsNullOrEmpty(orgSurname) || string.IsNullOrEmpty(refSurname)) return true;
                        if (string.Compare(CleanString(orgGivenname), CleanString(refGivenname)) == 0) return true;
                    }
                    break;

                case 4:
                    if (string.Compare(CleanString(orgSurname), CleanString(refSurname)) == 0)
                    {
                        if (string.IsNullOrEmpty(orgGivenname)) return true;
                        if (string.Compare(InitialsFormat(CleanString(orgGivenname), true, false, false), InitialsFormat(AbbreviateToInitials(CleanString(refGivenname)), true, false, false)) == 0) return true;
                    }
                    break;
            }

            return false;
        }

        public static string NumberOrdinal(string number)
        {
            return string.Concat(number, Strings.OrdinalPostfix(number));
        }

        public static string OrdinalPostfix(string number)
        {
            if (!string.IsNullOrEmpty(number))
            {
                if (Regex.IsMatch(number, @"^\d+$"))
                {
                    if (Regex.IsMatch(number, @"1\d$")) return "th";
                    else if (Regex.IsMatch(number, "1$")) return "st";
                    else if (Regex.IsMatch(number, "2$")) return "nd";
                    else if (Regex.IsMatch(number, "3$")) return "rd";
                    else return "th";
                }
            }
            return null;
        }

        #region Database process function
       
       

       

       

       
        #endregion

        

       
        public static Dictionary<string, string> SpecialSymbols(ref WordtoXmlconversion.JobInfo pathInfo, bool addConfigValue = true)
        {
            Dictionary<string, string> terms = new Dictionary<string, string>()
            {
                    { "\u00B5", "\u03BC" },
                    { "\u02B9", "\u2032" },
                    { "\u02BA", "\u2033" },
                    { "\u2028", " " },
                    { "\u2044", "/" },
                    { "\u2103", "\u00B0C" },
                    { "\u2109", "\u00B0F" },
                    { "\u200E", string.Empty },
                    { "\u200F", string.Empty },
                    { "\u202F", "\u00A0" },
                    { "\u2160", "I" },
                    { "\u2161", "II" },
                    { "\u2162", "III" },
                    { "\u2163", "IV" },
                    { "\u2164", "V" },
                    { "\u2165", "VI" },
                    { "\u2166", "VII" },
                    { "\u2167", "VII" },
                    { "\u2168", "IX" },
                    { "\u2169", "X" },
                    { "\u216A", "XI" },
                    { "\u216B", "XII" },
                    { "\u216C", "L" },
                    { "\u216D", "C" },
                    { "\u216E", "D" },
                    { "\u216F", "M" },
                    { "\u2170", "i" },
                    { "\u2171", "ii" },
                    { "\u2172", "iii" },
                    { "\u2173", "iv" },
                    { "\u2174", "v" },
                    { "\u2175", "vi" },
                    { "\u2176", "vii" },
                    { "\u2177", "vii" },
                    { "\u2178", "ix" },
                    { "\u2179", "x" },
                    { "\u217A", "xi" },
                    { "\u217B", "xii" },
                    { "\u217C", "l" },
                    { "\u217D", "c" },
                    { "\u217E", "d" },
                    { "\u217F", "m" },
                    { "\u0132", "IJ" },
                    { "\u0133", "ij" },
                    { "\uFB00", "ff" },
                    { "\uFB01", "fi" },
                    { "\uFB02", "fl" },
                    { "\uFB03", "ffi" },
                    { "\uFB04", "ffl" },
                    { "\uFB06", "st" },
                    //{ "\u007E", "\u223C" },
                    { "\u2018\u2018", "\u201C" },
                    { "\u2019\u2019", "\u201D" },
                    { "\u2012", "\u2013" },
                    { "\u2474", "(1)" },
                    { "\u2475", "(2)" },
                    { "\u2476", "(3)" },
                    { "\u2477", "(4)" },
                    { "\u2478", "(5)" },
                    { "\u2479", "(6)" },
                    { "\u247A", "(7)" },
                    { "\u247B", "(8)" },
                    { "\u247C", "(9)" },
                    { "\u247D", "(10)" },
                    { "\u247E", "(11)" },
                    { "\u247F", "(12)" },
                    { "\u2480", "(13)" },
                    { "\u2481", "(14)" },
                    { "\u2482", "(15)" },
                    { "\u2483", "(16)" },
                    { "\u2484", "(17)" },
                    { "\u2485", "(18)" },
                    { "\u2486", "(19)" },
                    { "\u2487", "(20)" },
                    { "\u2488", "1." },
                    { "\u2489", "2." },
                    { "\u248A", "3." },
                    { "\u248B", "4." },
                    { "\u248C", "5." },
                    { "\u248D", "6." },
                    { "\u248E", "7." },
                    { "\u248F", "8." },
                    { "\u2490", "9." },
                    { "\u2491", "10." },
                    { "\u2492", "11." },
                    { "\u2493", "12." },
                    { "\u2494", "13." },
                    { "\u2495", "14." },
                    { "\u2496", "15." },
                    { "\u2497", "16." },
                    { "\u2498", "17." },
                    { "\u2499", "18." },
                    { "\u249A", "19." },
                    { "\u249B", "20." },
                    { "\u249C", "(a)" },
                    { "\u249D", "(b)" },
                    { "\u249E", "(c)" },
                    { "\u249F", "(d)" },
                    { "\u24A0", "(e)" },
                    { "\u24A1", "(f)" },
                    { "\u24A2", "(g)" },
                    { "\u24A3", "(h)" },
                    { "\u24A4", "(i)" },
                    { "\u24A5", "(j)" },
                    { "\u24A6", "(k)" },
                    { "\u24A7", "(l)" },
                    { "\u24A8", "(m)" },
                    { "\u24A9", "(n)" },
                    { "\u24AA", "(o)" },
                    { "\u24AB", "(p)" },
                    { "\u24AC", "(q)" },
                    { "\u24AD", "(r)" },
                    { "\u24AE", "(s)" },
                    { "\u24AF", "(t)" },
                    { "\u24B0", "(u)" },
                    { "\u24B1", "(v)" },
                    { "\u24B2", "(w)" },
                    { "\u24B3", "(x)" },
                    { "\u24B4", "(y)" },
                    { "\u24b5", "(z)" },
                    //{ "\u3008", "\u2329" },
                    //{ "\u3009", "\u232A" },
                    { "\u3382", "\u03BCA" },
                    { "\u338C", "\u03BCF" },
                    { "\u338D", "\u03BCg" },
                    { "\u3395", "\u03BCl" },
                    { "\u339B", "\u03BCm" },
                    { "\u33B2", "\u03BCs" },
                    { "\u33B6", "\u03BCV" },
                    { "\u33BC", "\u03BCW" },
                    //{ "\u0405", "S" }, Don't uncomment.
                    //{ "\u0406", "I" },
                    //{ "\u0408", "J" },
                    //{ "\u0410", "A" },
                    //{ "\u0412", "B" },
                    //{ "\u0415", "E" },
                    //{ "\u041C", "M" },
                    //{ "\u041D", "H" },
                    //{ "\u041E", "O" },
                    //{ "\u0420", "P" },
                    //{ "\u0421", "C" },
                    //{ "\u0422", "T" },
                    //{ "\u0425", "X" },
                    //{ "\u0430", "a" },
                    //{ "\u0435", "e" },
                    //{ "\u043E", "o" },
                    //{ "\u0440", "p" },
                    //{ "\u0441", "c" },
                    //{ "\u0445", "x" },
                    //{ "\u0455", "s" },
                    //{ "\u0456", "i" },
                    //{ "\u0458", "j" },
                    //{ "\u04C0", "I" },
                    { "\uA78C", "'" },
                    { "\uFF01", "!" },
                    { "\uFF02", "\"" },
                    { "\uFF03", "#" },
                    { "\uFF04", "$" },
                    { "\uFF05", "%" },
                    { "\uFF06", "&amp;" },
                    { "\uFF07", "'" },
                    { "\uFF08", "(" },
                    { "\uFF09", ")" },
                    { "\uFF0A", "*" },
                    { "\uFF0B", "+" },
                    //{ "\uFF0C", "," },  //Commented for 	#60088 
                    { "\uFF0D", "-" },
                    { "\uFF0E", "." },
                    { "\uFF0F", "/" },
                    { "\uFF10", "0" },
                    { "\uFF11", "1" },
                    { "\uFF12", "2" },
                    { "\uFF13", "3" },
                    { "\uFF14", "4" },
                    { "\uFF15", "5" },
                    { "\uFF16", "6" },
                    { "\uFF17", "7" },
                    { "\uFF18", "8" },
                    { "\uFF19", "9" },
                    { "\uFF1A", ":" },
                    //{ "\uFF1B", ";" },    //Commented for 	#60088 
                    { "\uFF1C", "&lt;" },
                    { "\uFF1D", "=" },
                    { "\uFF1E", "&gt;" },
                    { "\uFF1F", "?" },
                    { "\uFF20", "@" },
                    { "\uFF21", "A" },
                    { "\uFF22", "B" },
                    { "\uFF23", "C" },
                    { "\uFF24", "D" },
                    { "\uFF25", "E" },
                    { "\uFF26", "F" },
                    { "\uFF27", "G" },
                    { "\uFF28", "H" },
                    { "\uFF29", "I" },
                    { "\uFF2A", "J" },
                    { "\uFF2B", "K" },
                    { "\uFF2C", "L" },
                    { "\uFF2D", "M" },
                    { "\uFF2E", "N" },
                    { "\uFF2F", "O" },
                    { "\uFF30", "P" },
                    { "\uFF31", "Q" },
                    { "\uFF32", "R" },
                    { "\uFF33", "S" },
                    { "\uFF34", "T" },
                    { "\uFF35", "U" },
                    { "\uFF36", "V" },
                    { "\uFF37", "W" },
                    { "\uFF38", "X" },
                    { "\uFF39", "Y" },
                    { "\uFF3A", "Z" },
                    { "\uFF3B", "[" },
                    { "\uFF3C", "\\" },
                    { "\uFF3D", "]" },
                    { "\uFF3E", "^" },
                    { "\uFF3F", "_" },
                    { "\uFF40", "`" },
                    { "\uFF41", "a" },
                    { "\uFF42", "b" },
                    { "\uFF43", "c" },
                    { "\uFF44", "d" },
                    { "\uFF45", "e" },
                    { "\uFF46", "f" },
                    { "\uFF47", "g" },
                    { "\uFF48", "h" },
                    { "\uFF49", "i" },
                    { "\uFF4A", "j" },
                    { "\uFF4B", "k" },
                    { "\uFF4C", "l" },
                    { "\uFF4D", "m" },
                    { "\uFF4E", "n" },
                    { "\uFF4F", "o" },
                    { "\uFF50", "p" },
                    { "\uFF51", "q" },
                    { "\uFF52", "r" },
                    { "\uFF53", "s" },
                    { "\uFF54", "t" },
                    { "\uFF55", "u" },
                    { "\uFF56", "v" },
                    { "\uFF57", "w" },
                    { "\uFF58", "x" },
                    { "\uFF59", "y" },
                    { "\uFF5A", "z" },
                    { "\uFF5B", "{" },
                    { "\uFF5C", "|" },
                    { "\uFF5D", "}" },
                    { "\uFF5E", "~" },
                    #region Circumflex
                    { "A\u0302", "\u00C2" },
                    { "E\u0302", "\u00CA" },
                    { "I\u0302", "\u00CE" },
                    { "O\u0302", "\u00D4" },
                    { "U\u0302", "\u00DB" },
                    { "a\u0302", "\u00E2" },
                    { "e\u0302", "\u00EA" },
                    { "i\u0302", "\u00EE" },
                    { "o\u0302", "\u00F4" },
                    { "u\u0302", "\u00FB" },
                    { "C\u0302", "\u0108" },
                    { "c\u0302", "\u0109" },
                    { "G\u0302", "\u011C" },
                    { "g\u0302", "\u011D" },
                    { "H\u0302", "\u0124" },
                    { "h\u0302", "\u0125" },
                    { "J\u0302", "\u0134" },
                    { "j\u0302", "\u0135" },
                    { "S\u0302", "\u015C" },
                    { "s\u0302", "\u015D" },
                    { "W\u0302", "\u0174" },
                    { "w\u0302", "\u0175" },
                    { "Y\u0302", "\u0176" },
                    { "y\u0302", "\u0177" },
                    { "Z\u0302", "\u1E90" },
                    { "z\u0302", "\u1E91" },
                    #endregion
                    #region Grave
                    { "A\u0300", "\u00C0" },
                    { "E\u0300", "\u00C8" },
                    { "I\u0300", "\u00CC" },
                    { "O\u0300", "\u00D2" },
                    { "U\u0300", "\u00D9" },
                    { "a\u0300", "\u00E0" },
                    { "e\u0300", "\u00E8" },
                    { "i\u0300", "\u00EC" },
                    { "o\u0300", "\u00F2" },
                    { "u\u0300", "\u00F9" },
                    { "N\u0300", "\u01F8" },
                    { "n\u0300", "\u01F9" },
                    { "W\u0300", "\u1E80" },
                    { "w\u0300", "\u1E81" },
                    { "Y\u0300", "\u1EF2" },
                    { "y\u0300", "\u1EF3" },
                    #endregion
                    #region Double Grave
                    { "A\u030F", "\u0200" },
                    { "E\u030F", "\u0204" },
                    { "I\u030F", "\u0208" },
                    { "O\u030F", "\u020C" },
                    { "U\u030F", "\u0214" },
                    { "a\u030F", "\u0201" },
                    { "e\u030F", "\u0205" },
                    { "i\u030F", "\u0209" },
                    { "o\u030F", "\u020D" },
                    { "u\u030F", "\u0215" },
                    { "R\u030F", "\u0210" },
                    { "r\u030F", "\u0211" },
                    #endregion
                    #region Acute
                    { "A\u0301", "\u00C1" },
                    { "E\u0301", "\u00C9" },
                    { "I\u0301", "\u00CD" },
                    { "O\u0301", "\u00D3" },
                    { "U\u0301", "\u00DA" },
                    { "a\u0301", "\u00E1" },
                    { "e\u0301", "\u00E9" },
                    { "i\u0301", "\u00ED" },
                    { "o\u0301", "\u00F3" },
                    { "u\u0301", "\u00FA" },
                    { "C\u0301", "\u0106" },
                    { "c\u0301", "\u0107" },
                    { "G\u0301", "\u01F4" },
                    { "g\u0301", "\u01F5" },
                    { "S\u0301", "\u015A" },
                    { "s\u0301", "\u015B" },
                    { "W\u0301", "\u1E82" },
                    { "w\u0301", "\u1E83" },
                    { "Y\u0301", "\u00DD" },
                    { "y\u0301", "\u00FD" },
                    { "Z\u0301", "\u0179" },
                    { "z\u0301", "\u017A" },
                    { "L\u0301", "\u0139" },
                    { "l\u0301", "\u013A" },
                    { "N\u0301", "\u0143" },
                    { "n\u0301", "\u0144" },
                    { "R\u0301", "\u0154" },
                    { "r\u0301", "\u0155" },
                    { "K\u0301", "\u1E30" },
                    { "k\u0301", "\u1E31" },
                    { "M\u0301", "\u1E3E" },
                    { "m\u0301", "\u1E3F" },
                    { "P\u0301", "\u1E54" },
                    { "p\u0301", "\u1E55" },
                    #endregion
                    #region Double Acute
                    { "O\u030B", "\u0150" },
                    { "o\u030B", "\u0151" },
                    { "U\u030B", "\u0170" },
                    { "u\u030B", "\u0171" },
                    { "Y\u030B", "\u04F2" },
                    { "y\u030B", "\u04F3" },
                    #endregion
                    #region Circumflex Below
                    { "D\u032D", "\u1E12" },
                    { "d\u032D", "\u1E13" },
                    { "E\u032D", "\u1E18" },
                    { "e\u032D", "\u1E19" },
                    { "L\u032D", "\u1E3C" },
                    { "l\u032D", "\u1E3D" },
                    { "N\u032D", "\u1EA4" },
                    { "n\u032D", "\u1E4B" },
                    { "T\u032D", "\u1E70" },
                    { "t\u032D", "\u1E71" },
                    { "U\u032D", "\u1E76" },
                    { "u\u032D", "\u1E77" },
                    #endregion
                    #region Tilde
                    { "A\u0303", "\u00C3" },
                    { "N\u0303", "\u00D1" },
                    { "O\u0303", "\u00D5" },
                    { "a\u0303", "\u00E3" },
                    { "n\u0303", "\u00F1" },
                    { "o\u0303", "\u00F5" },
                    { "L\u0303", "\u0128" },
                    { "l\u0303", "\u0129" },
                    { "U\u0303", "\u0168" },
                    { "u\u0303", "\u0169" },
                    { "V\u0303", "\u1E7C" },
                    { "v\u0303", "\u1E7D" },
                    { "E\u0303", "\u1EBC" },
                    { "e\u0303", "\u1EBD" },
                    { "Y\u0303", "\u1EF8" },
                    { "y\u0303", "\u1EF9" },
                    #endregion
                    #region Macron
                    { "A\u0304", "\u0100" },
                    { "E\u0304", "\u0112" },
                    { "I\u0304", "\u012A" },
                    //Redmine: 117550
                    //{ "O\u0304", "\u01AC" },
                    { "O\u0304", "\u014C" },
                    { "U\u0304", "\u016A" },
                    { "a\u0304", "\u0101" },
                    { "e\u0304", "\u0113" },
                    { "i\u0304", "\u012B" },
                    { "o\u0304", "\u014D" },
                    { "u\u0304", "\u016B" },
                    { "Y\u0304", "\u04EE" },
                    { "y\u0304", "\u04EF" },
                    { "G\u0304", "\u1E20" },
                    { "g\u0304", "\u1E21" },
                    #endregion
                    #region Breve
                    { "A\u0306", "\u0102" },
                    { "E\u0306", "\u0114" },
                    { "I\u0306", "\u012C" },
                    { "O\u0306", "\u014E" },
                    { "U\u0306", "\u016C" },
                    { "a\u0306", "\u0103" },
                    { "e\u0306", "\u0115" },
                    { "i\u0306", "\u012D" },
                    { "o\u0306", "\u014F" },
                    { "u\u0306", "\u016D" },
                    { "G\u0306", "\u011E" },
                    { "g\u0306", "\u011F" },
                    #endregion
                    #region Dot Above
                    { "C\u0307", "\u010A" },
                    { "c\u0307", "\u010B" },
                    { "E\u0307", "\u0116" },
                    { "e\u0307", "\u0117" },
                    { "G\u0307", "\u0120" },
                    { "g\u0307", "\u0121" },
                    { "I\u0307", "\u0130" },
                    { "Z\u0307", "\u017B" },
                    { "z\u0307", "\u017C" },
                    { "B\u0307", "\u1E02" },
                    { "b\u0307", "\u1E03" },
                    { "D\u0307", "\u1E0A" },
                    { "d\u0307", "\u1E0B" },
                    { "F\u0307", "\u1E1E" },
                    { "f\u0307", "\u1E1F" },
                    { "H\u0307", "\u1E22" },
                    { "h\u0307", "\u1E23" },
                    { "M\u0307", "\u1E40" },
                    { "m\u0307", "\u1E41" },
                    { "N\u0307", "\u1E44" },
                    { "n\u0307", "\u1E45" },
                    { "P\u0307", "\u1E56" },
                    { "p\u0307", "\u1E57" },
                    { "R\u0307", "\u1E58" },
                    { "r\u0307", "\u1E59" },
                    { "S\u0307", "\u1E60" },
                    { "s\u0307", "\u1E61" },
                    { "T\u0307", "\u1E6A" },
                    { "t\u0307", "\u1E6B" },
                    { "W\u0307", "\u1E86" },
                    { "w\u0307", "\u1E87" },
                    { "X\u0307", "\u1E8A" },
                    { "x\u0307", "\u1E8B" },
                    { "Y\u0307", "\u1E8E" },
                    { "y\u0307", "\u1E8F" },
                    #endregion
                    #region Diaeresis
                    { "A\u0308", "\u00C4" },
                    { "a\u0308", "\u00E4" },
                    { "E\u0308", "\u00CB" },
                    { "e\u0308", "\u00EB" },
                    { "i\u0308", "\u00EF" },
                    { "I\u0308", "\u00CF" },
                    { "H\u0308", "\u1E26" },
                    { "h\u0308", "\u1E27" },
                    { "t\u0308", "\u1E97" },
                    { "W\u0308", "\u1E84" },
                    { "w\u0308", "\u1E85" },
                    { "X\u0308", "\u1E8C" },
                    { "x\u0308", "\u1E8D" },
                    { "Y\u0308", "\u0178" },
                    { "y\u0308", "\u00FF" },
                    { "O\u0308", "\u00D6" },
                    { "o\u0308", "\u00F6" },
                    { "U\u0308", "\u00DC" },
                    { "u\u0308", "\u00FC" },
                    #endregion
                    #region Hook Above
                    { "A\u0309", "\u1EA2" },
                    { "a\u0309", "\u1EA3" },
                    { "E\u0309", "\u1EBA" },
                    { "e\u0309", "\u1EBB" },
                    { "I\u0309", "\u1EC8" },
                    { "i\u0309", "\u1EC9" },
                    { "O\u0309", "\u1ECE" },
                    { "o\u0309", "\u1ECF" },
                    { "U\u0309", "\u1EE6" },
                    { "u\u0309", "\u1EE7" },
                    { "Y\u0309", "\u1EF6" },
                    { "y\u0309", "\u1EF7" },
                    #endregion
                    #region Ring Above
                    { "A\u030A", "\u00C5" },
                    { "a\u030A", "\u00E5" },
                    { "U\u030A", "\u016E" },
                    { "u\u030A", "\u016F" },
                    { "w\u030A", "\u1E98" },
                    { "y\u030A", "\u1E99" },
                    #endregion
                    #region Caron
                    { "C\u030C", "\u010C" },
                    { "c\u030C", "\u010D" },
                    { "E\u030C", "\u011A" },
                    { "e\u030C", "\u011B" },
                    { "G\u030C", "\u01E6" },
                    { "g\u030C", "\u01E7" },
                    { "i\u030C", "\u01D0" },
                    { "I\u030C", "\u01CF" },
                    { "Z\u030C", "\u017D" },
                    { "z\u030C", "\u017E" },
                    { "L\u030C", "\u013D" },
                    { "l\u030C", "\u013E" },
                    { "D\u030C", "\u010E" },
                    { "d\u030C", "\u010F" },
                    { "A\u030C", "\u01CD" },
                    { "a\u030C", "\u01CE" },
                    { "O\u030C", "\u01D1" },
                    { "o\u030C", "\u01D2" },
                    { "U\u030C", "\u01D3" },
                    { "u\u030C", "\u01D4" },
                    { "N\u030C", "\u0147" },
                    { "n\u030C", "\u0148" },
                    { "K\u030C", "\u01E8" },
                    { "k\u030C", "\u01E9" },
                    { "R\u030C", "\u0158" },
                    { "r\u030C", "\u0159" },
                    { "S\u030C", "\u0160" },
                    { "s\u030C", "\u0161" },
                    { "T\u030C", "\u0164" },
                    { "t\u030C", "\u0165" },
                    #endregion
                    #region Inverted Breve
                    { "A\u0311", "\u0202" },
                    { "a\u0311", "\u0203" },
                    { "E\u0311", "\u0206" },
                    { "e\u0311", "\u0207" },
                    { "I\u0311", "\u020A" },
                    { "i\u0311", "\u020B" },
                    { "O\u0311", "\u020E" },
                    { "o\u0311", "\u020F" },
                    { "R\u0311", "\u0212" },
                    { "r\u0311", "\u0213" },
                    { "U\u0311", "\u0216" },
                    { "u\u0311", "\u0217" },
                    #endregion
                    #region Dot Below
                    { "B\u0323", "\u1E04" },
                    { "b\u0323", "\u1E05" },
                    { "E\u0323", "\u1EB8" },
                    { "e\u0323", "\u1EB9" },
                    { "H\u0323", "\u1E24" },
                    { "h\u0323", "\u1E25" },
                    { "i\u0323", "\u1ECB" },
                    { "I\u0323", "\u1ECA" },
                    { "Y\u0323", "\u1EF4" },
                    { "y\u0323", "\u1EF5" },
                    { "L\u0323", "\u1E36" },
                    { "l\u0323", "\u1E37" },
                    { "D\u0323", "\u1E0C" },
                    { "d\u0323", "\u1E0D" },
                    { "A\u0323", "\u1EA0" },
                    { "a\u0323", "\u1EA1" },
                    { "O\u0323", "\u1ECC" },
                    { "o\u0323", "\u1ECD" },
                    { "U\u0323", "\u1EE4" },
                    { "u\u0323", "\u1EE5" },
                    { "N\u0323", "\u1E46" },
                    { "n\u0323", "\u1E47" },
                    { "K\u0323", "\u1E32" },
                    { "k\u0323", "\u1E33" },
                    { "R\u0323", "\u1E5A" },
                    { "r\u0323", "\u1E5B" },
                    { "S\u0323", "\u1E62" },
                    { "s\u0323", "\u1E63" },
                    { "T\u0323", "\u1E6C" },
                    { "t\u0323", "\u1E6D" },
                    { "M\u0323", "\u1E42" },
                    { "m\u0323", "\u1E43" },
                    { "V\u0323", "\u1E7E" },
                    { "v\u0323", "\u1E7F" },
                    { "W\u0323", "\u1E88" },
                    { "w\u0323", "\u1E89" },
                    { "Z\u0323", "\u1E92" },
                    { "z\u0323", "\u1E93" },
                    #endregion
                    #region Diaeresis Below
                    { "U\u0324", "\u1E72" },
                    { "u\u0324", "\u1E73" },
                    #endregion
                    #region Ring Below
                    { "A\u0325", "\u1E00" },
                    { "a\u0325", "\u1E01" },
                    #endregion
                    #region Cedilla
                    { "C\u0327", "\u00C7" },
                    { "c\u0327", "\u00E7" },
                    { "G\u0327", "\u0122" },
                    { "g\u0327", "\u0123" },
                    { "K\u0327", "\u0136" },
                    { "k\u0327", "\u0137" },
                    { "L\u0327", "\u013B" },
                    { "l\u0327", "\u013C" },
                    { "N\u0327", "\u0145" },
                    { "n\u0327", "\u0146" },
                    { "R\u0327", "\u0156" },
                    { "r\u0327", "\u0157" },
                    { "S\u0327", "\u015E" },
                    { "s\u0327", "\u015F" },
                    { "T\u0327", "\u0162" },
                    { "t\u0327", "\u0163" },
                    { "H\u0327", "\u1E28" },
                    { "h\u0327", "\u1E29" },
                    #endregion
                    #region Ogonek
                    { "A\u0328", "\u0104" },
                    { "a\u0328", "\u0105" },
                    { "E\u0328", "\u0118" },
                    { "e\u0328", "\u0119" },
                    { "I\u0328", "\u012E" },
                    { "i\u0328", "\u012F" },
                    { "U\u0328", "\u0172" },
                    { "u\u0328", "\u0173" },
                    { "O\u0328", "\u01EA" },
                    { "o\u0328", "\u01EB" },
                    #endregion
                    #region Breve Below
                    { "H\u032E", "\u1E2A" },
                    { "h\u032E", "\u1E2B" },
                    #endregion
                    #region Tilde Below
                    { "E\u0330", "\u1E1A" },
                    { "e\u0330", "\u1E1B" },
                    { "I\u0330", "\u1E2C" },
                    { "i\u0330", "\u1E2D" },
                    { "U\u0330", "\u1E74" },
                    { "u\u0330", "\u1E75" }
                    #endregion
                };

            #region 33608
            bool bNormalizeSpecialSymbols = true;
            //string sNormalizeSpecialSymbols = pathInfo.ClientPreferences.ReadValue("COMMON", "NormalizeSpecialSymbols", bNormalizeSpecialSymbols.ToString());
            //bool.TryParse(sNormalizeSpecialSymbols, out bNormalizeSpecialSymbols);

            if (!bNormalizeSpecialSymbols) terms.Clear();
            #endregion

            #region 23535 :: Symbol greater than equal to (≥) and less than equal to (≤) should be slanted
            if (addConfigValue && pathInfo != null)
            {
                string sReplaceCharacters = null;// pathInfo.ClientPreferences.GetValue("ReplaceCharacters");
                if (!string.IsNullOrWhiteSpace(sReplaceCharacters))
                {
                    string arr, arry;
                    JArray jarr = JArray.Parse(sReplaceCharacters);
                    if (jarr != null)
                    {
                        foreach (JToken jt in jarr)
                        {
                            JArray ja2 = jt as JArray;
                            arr = ja2[0].ToString();
                            arry = ja2[1].ToString();
                            if (ja2 != null)
                            {
                                if (ja2.Count == 2)
                                {
                                    if (!terms.ContainsKey(arr))
                                    {
                                        terms.Add(arr, arry);
                                    }
                                }
                            }
                        }
                    }
                }
            }
            #endregion

           

            return terms;
        }

        

        

        

        public static int CountWords(XElement element)
        {
            int count = 0;
            XElement temp = new XElement(element);
            string str =WordtoXmlconversion.Strings.CleanXElement(temp);
            if (!string.IsNullOrEmpty(str))
            {
                count = Strings.CountWords(str);
            }
            return count;
        }

        public static int CountWords(string text)
        {
            if (string.IsNullOrWhiteSpace(text)) return 0;

            text = Regex.Replace(text, @"[\p{Ps}\p{Pe}\p{Pi}\p{Pf}`~!@#\$%\^&\*_\|:;,\.'""]+", string.Empty);
            text = Regex.Replace(text, @"[ ]+(\p{Sm})[ ]+", "$1");

            //return text.Split(new char[] { ' ', '/', '\\', '\u2003', '\u2004', '+', '=' }, StringSplitOptions.RemoveEmptyEntries).Count();
            return text.Split(new char[] { ' ' }, StringSplitOptions.RemoveEmptyEntries).Count(); //Spirit ID::31322::Auto-query for Abstract Word Count
        }

        public static bool IsRealAbbreviation(string S1, string S2)
        {
            if (!string.IsNullOrEmpty(S1) && !string.IsNullOrEmpty(S2))
            {
                if (string.Equals(S1, S2)) return true;

                List<string> R1 = Regex.Matches(Regex.Replace(S1, @"\b(and)\b", "&", RegexOptions.IgnoreCase), @"\b([\p{L}\d]+)\b").OfType<Match>().Select(m => m.Value).ToList();
                List<string> R2 = Regex.Matches(Regex.Replace(S2, @"\b(and)\b", "&", RegexOptions.IgnoreCase), @"\b([\p{L}\d]+)\b").OfType<Match>().Select(m => m.Value).ToList();

                if (Strings.IsRealAbbreviation(ref R1, ref R2)) return true;
                if (Strings.IsRealAbbreviation(ref R2, ref R1)) return true;

                string S3 = Strings.CleanString(S1);
                string S4 = Strings.CleanString(S2);

                if (string.Equals(S1, S3) && string.Equals(S2, S4))
                    return false;
                else
                    return Strings.IsRealAbbreviation(S3, S4);
            }

            return false;
        }

        private static bool IsRealAbbreviation(ref List<string> L1, ref List<string> L2)
        {
            int N1 = L1.Count, N2 = L2.Count;
            int I1 = 0, I2 = 0;

            bool canSkip = N1 > N2;

            while (I1 < N1 && I2 < N2)
            {
                if (L1[I1].StartsWith(L2[I2], StringComparison.OrdinalIgnoreCase))
                {
                    ++I1;
                }
                else if (canSkip && (I1 < N1 - 1) && L1[I1 + 1].StartsWith(L2[I2], StringComparison.OrdinalIgnoreCase))
                {
                    I1 += 2;
                }

                ++I2;
            }

            return I1 == N1;
        }

        public static string Truncate(string value, int maxChars)
        {
            return value.Length <= maxChars ? value : value.Substring(0, maxChars) + "...";
        }

        public static string GetLabelFormats(string label)
        {
            string labelFormat = string.Empty;
            if (!String.IsNullOrEmpty(label))
            {
                if (Regex.IsMatch(label, @"^(\s*\[[^\[\]]+\]\s*)$"))
                { labelFormat = "[*]"; }
                else if (Regex.IsMatch(label, @"^(\s*\([^\(\)]+\)\s*)$"))
                { labelFormat = "(*)"; }
                else if (Regex.IsMatch(label, @"^(\s*\{[^\{\}]+\}\s*)$"))
                { labelFormat = "{*}"; }
                else if (Regex.IsMatch(label, @"^(\s*\d+\.\s*)$"))
                { labelFormat = "*."; }
            }
            return labelFormat;
        }

        public static Dictionary<string, int> TryParseDate(XElement date)
        {
            DateTime dates;

            bool result1 = false, result2 = false, dateParse = false;

            Dictionary<string, int> DayTime = new Dictionary<string, int>();
            string str = WordtoXmlconversion.Strings.CleanXElement(date);
            str = Regex.Replace(str, string.Format(@"[{0}]", SpiceBase._dashes), SpiceBase._hyphen);

            if (DateTime.TryParse(str, out dates))  //spirit 43733 Ex: 6 October 2017 
            { }
            else
            {
                Match match = Regex.Match(str, string.Format(@"\b({0}|{1})\b", SpiceBase._month, SpiceBase._month_abb), RegexOptions.IgnoreCase);
                string txt = string.Empty;
                if (match.Success)
                {
                    txt = match.Value.TrimEnd('.'); //spirit 43733
                    if (!string.IsNullOrWhiteSpace(MonthToNumber(txt)))
                    {
                        str = Regex.Replace(str, txt, string.Format("<{0}>", MonthToNumber(txt)));
                    }
                }

                str = Regex.Replace(str, @"[\p{L}\:\,\(\)\[\]]+", string.Empty).Trim().Replace(' ', '-').TrimEnd('.');

                if (!string.IsNullOrEmpty(txt) && !string.IsNullOrEmpty(str)) //spirit 43733 added to Parse 2016 accessed 2016/20/feb
                {
                    str = Regex.Replace(str, @"<[\d]+>", txt);
                }
            }

            #region SPIRIT 67625 
                     

            try
            {
                Match match1 = Regex.Match(str, string.Format(@"(\d{{1,2}})(?:[\/\.{0}\-\s](\d{{1,2}}))(?:[\/\.{0}\-\s](\d{{4}}|\d{{1,2}}))", SpiceBase._dashes), RegexOptions.IgnoreCase);

                if (match1.Success)
                {
                    int num1, num2;

                    dateParse = true;

                    result1 = int.TryParse(match1.Groups[2].Value, out num2);
                    result2 = int.TryParse(match1.Groups[1].Value, out num1);

                    if (result1 && result2)
                    {
                        if (num1 <= 12 && num2 <= 12 && num1 != num2)
                        {
                            result1 = result2 = false;
                        }
                        else
                        {
                            if (num2 > 12 && num2 > num1)
                            {
                                str = match1.Groups[1].Value + "/" + match1.Groups[2].Value + "/" + match1.Groups[3].Value;
                            }

                            if (num1 > 12 && num1 > num2)
                            {
                                str = match1.Groups[2].Value + "/" + match1.Groups[1].Value + "/" + match1.Groups[3].Value;
                            }
                        }
                    }
                }

                if (DateTime.TryParse(str, out dates))
                {
                    int day = dates.Day;
                    int month = dates.Month;
                    int year = dates.Year;

                    if (!string.IsNullOrWhiteSpace(day.ToString()) && !Regex.IsMatch(str, string.Format(@"\b([0]?{0})\b", day.ToString(), RegexOptions.IgnoreCase))) day = 0;

                    DayTime.Add("day", day);
                    DayTime.Add("month", month);
                    DayTime.Add("year", year);

                    if (!result1 && !result2 && dateParse)
                    {
                        DayTime.Add("remark", 0);
                    }
                }
            }
            catch
            { }
            #endregion

            return DayTime;
        }

        public static string MonthToNumber(string number)
        {
            if (!String.IsNullOrWhiteSpace(number))
            {
                switch (number.ToLower().Trim())
                {
                    case "jan":
                    case "january":
                        return "01";

                    case "feb":
                    case "february":
                        return "02";

                    case "mar":
                    case "march":
                        return "03";

                    case "apr":
                    case "april":
                        return "04";

                    case "may":
                        return "05";

                    case "jun":
                    case "june":
                        return "06";

                    case "jul":
                    case "july":
                        return "07";

                    case "aug":
                    case "august":
                        return "08";

                    case "sep":
                    case "sept": //spirit 43733
                    case "september":
                        return "09";

                    case "oct":
                    case "october":
                        return "10";

                    case "nov":
                    case "november":
                        return "11";

                    case "dec":
                    case "december":
                        return "12";
                }
            }
            return string.Empty;
        }
        public static string HtmlEntityDecode(string str)
        {
            return WebUtility.HtmlDecode(str);
        }
    }
   
    public static class RegularExpressions
    {
        public static bool IsWholeNumber(string arg)
        {
            return Regex.IsMatch(arg, @"^(\d+)$");
        }

        public static bool IsNumber(string arg)
        {
            return Regex.IsMatch(arg, @"^((\d+[,]?)*\d+([\.]\d+)*)$");
        }

        public static string BuildRegularExpression(List<string> keys, bool bound = false)
        {
            if (keys == null) return string.Empty;
            else if (keys.Count <= 0) return string.Empty;

            keys.Sort((x, y) => y.Length.CompareTo(x.Length));
            List<string> newKeys = new List<string>();
            //List<string> newKeys = keys.OrderBy(x => x.Length).ToList();
            foreach (string key in keys) newKeys.Add(RegularExpressions.BuildRegularExpression(key, bound));
            return string.Join<string>("|", newKeys);
        }

        public static string BuildRegularExpression(string key, bool bound = true, bool generic = false)
        {
            key = Regex.Escape(key).Replace("]", @"\]").Replace("}", @"\}");

            string pre = string.Empty, suf = string.Empty;

            if (bound)
            {
                if (Regex.IsMatch(key, @"^\w")) pre = @"\b";
                if (Regex.IsMatch(key, @"\w$")) suf = @"\b";
            }

            if (generic)
            {
                key = Regex.Replace(key, @"\p{L}+", @"\p{L}+");
                key = Regex.Replace(key, @"\d+", @"\d+");
            }



            return string.Concat(pre, key.Replace(@"\ ", " "), suf);
        }

        public static string FlexyRegularExpression(string key)
        {
            key = key.Replace(@"\. ", @"[\.]+[\s]*");
            key = key.Replace(@"[,]? ", @"(?:[,][\s]*|[,]?[\s]+)");
            key = Regex.Replace(key, @"[\s]+", @"[\s]+");
            key = key.Replace(@"\#", @"(.)");
            return key.Replace('\u2013', '.');
        }

        public static bool MatchTextInXmlTrim(string strStart, string strEnd, string key, ref string str, ref string xml, ref int index, ref string find, ref string replace)
        {
            if (!string.IsNullOrEmpty(strStart) && !string.IsNullOrEmpty(strEnd))
            {
                if (strStart.Length == strEnd.Length)
                {
                    for (int j = 1; j <= strStart.Length; ++j)
                    {
                        if ((strStart.Substring(0, j) != strEnd.Substring(0, j)) || (strStart.Length - j == 1))
                        {
                            string pattern = BuildRegularExpression(WordtoXmlconversion.Strings.SimpleTxt2Xml(strEnd.Substring(j - 1)));
                            if (MatchTextInXml(str, pattern, key, ref index, ref find, ref replace))
                            { return ReplaceTextInXml(ref str, ref xml, ref index, ref find, ref replace); }
                        }
                    }
                }
            }
            return false;
        }

        public static bool MatchTextInXml(string xml, string pattern, string tag, ref int index, ref string find, ref string replace)
        {
            Stack<Match> S1 = new Stack<Match>();

            do
            {
                foreach (Match M0 in Regex.Matches(xml, pattern))
                {
                    string P0 = xml.Substring(0, M0.Index);
                    int P1 = P0.LastIndexOf('<'), P2 = P0.LastIndexOf('>');
                    if (P1 <= P2)
                    {
                        index = M0.Index;
                        find = M0.Value;

                        string F1 = string.Empty, F2 = string.Empty, B3 = string.Empty, B4 = string.Empty;

                        Stack<Match> S2 = new Stack<Match>();
                        while (S1.Count > 0)
                        {
                            Match M1 = S1.Pop();
                            if (M1.Index < M0.Index) continue;
                            if (M0.Index + find.Length < M1.Index) break;
                            Match M2 = Regex.Match(M1.Value, @"<(/|)([\w]+)\b");
                            if (M2.Success)
                            {
                                if (string.IsNullOrEmpty(M2.Groups[1].Value))
                                {
                                    S2.Push(M1);
                                }
                                else
                                {
                                    bool add = true;
                                    if (S2.Count > 0)
                                    {
                                        Match M3 = S2.Peek();
                                        Match M4 = Regex.Match(M3.Value, @"<([\w]+)\b");
                                        if (M4.Success)
                                        {
                                            if (M2.Groups[2].Value == M4.Groups[1].Value) add = false;
                                        }
                                    }
                                    if (add) S2.Push(M1); else S2.Pop();
                                }
                                find = find.Substring(0, M1.Index - M0.Index) + M1.Value + find.Substring(M1.Index - M0.Index);
                            }
                        }

                        while (S2.Count > 0)
                        {
                            Match M1 = S2.Pop();
                            Match M2 = Regex.Match(M1.Value, @"<(/|)([\w]+)\b");
                            if (string.IsNullOrEmpty(M2.Groups[1].Value))
                            {
                                B3 = string.Format("</{0}>", M2.Groups[2].Value) + B3;
                                B4 = B4 + M1.Value;
                            }
                            else
                            {
                                F1 = M1.Value + F1;
                                F2 = F2 + string.Format("<{0}>", M2.Groups[2].Value);
                            }
                        }
                        replace = string.Format("{0}<{2}>{1}{3}{4}</{2}>{5}", F1, F2, tag, find, B3, B4);
                        return true;
                    }
                }

                Match M5 = Regex.Match(xml, "<([^<>]+?)>", RegexOptions.RightToLeft);
                if (!M5.Success) break;
                S1.Push(M5);
                xml = xml.Substring(0, M5.Index) + xml.Substring(M5.Index + M5.Length);
            }
            while (true);

            return false;
        }

        public static bool ReplaceTextInXml(ref string str, ref string xml, ref int index, ref string find, ref string replace)
        {
            str = string.Format("{0}{2}{1}", str.Substring(0, index), str.Substring(index + find.Length), new string(WordtoXmlconversion.SpiceBase._X2W_ALT, replace.Length));
            xml = string.Format("{0}{2}{1}", xml.Substring(0, index), xml.Substring(index + find.Length), replace);
            return true;
        }

        public static string SectionAndSubsections(string lang)
        {
            switch (lang)
            {
                case "fr": return @"^\w{0,4}(nomenclature|introduction|matériaux|matériel|méthodes?|matériaux|matériel(et|&)méthodes?|méthodes?(et|&)matériel|matériaux|résultats?|discussions?|résultats?(et|&)discussions?|conclusions?|remerciements?|appendice\w?|(éléctroniques)?matériaux? supplémentaires|esm|références?|bibliographie|bibliografia|litératures? citées|lecture complémentaire)\b";
                case "it": return @"^\w{0,4}(nomenclatura|introduzione|materiale?i?|metodo?i?|materiale?i?(e|&)metodo?i?|metodo?i?(e|&)materiale?i?|risultato?i?|discussione?i?|risultato?i?(e|&)discussione?i?|conclusione?i?|riconoscimenti?|appendice\w?|(elettronico)?materiali? supplementare|esm|riferimento?|bibliografia|letterature citato|ulteriore lettura)\b";
                case "es": return @"^\w{0,4}(nomenclatura|introducción|materiale?s?|métodos?|materiale?s?(y|&)métodos?|métodos?(y|&)materiale?s?|resultados?|discusión|discusiones|resultados?(y|&)discusió?o?ne?s?|conclusiones|códigos|reconocimientos?|appendice\w?|(electrónicos)?materiales? complementarios|esm|referencias|bibliografia|literaturas citadas|leer más|experimental)\b";
                //case "de": return @"^\w{0,4}(nomenklatur|einführung|einleitung|material(ien)?|methoden?|material(ien)?(und|&)methoden?|methoden?(und|&)material(ien)?|Ergebnis(se)?|Diskussion(en)?|Ergebnis(se)?(und|&)Diskussion(en)?|Fazit|Schlussfolgerungen|bestätigen|wissen|danksagungen|blinddarm\w?|(elektronisch)?Ergänzungsmaterial|(elektronisch)?Zusatzmaterialien|esm|Referenz|Verweise|Literaturverzeichnis|Literatur(en)?zitiert|weiterlesen|weiterelesungen|relevantewebsites?|glossar|Experimental-)\b";
                //default English
                default: return @"^\w{0,4}(nomenclature|introduction|materials?|methods?|materials?(and|&)methods?|methods?(and|&)materials?|results?|discussions?|results?(and|&)discussions?|conclusions?|acknowledge?ments?|appendix\w?|(electronic)?supplementarymaterials?|esm|references?|bibliography|bibliografia|literatures?cited|furtherreadings?|relevantwebsites?|glossary|experimental)\b";
            }
        }
    }

    public class Name
    {
        protected string _GN1 = string.Empty;
        protected string _GN2 = string.Empty;
        protected string _GN3 = string.Empty;
        protected string _GN4 = string.Empty;

        protected string _SN1 = string.Empty;
        protected string _SN2 = string.Empty;
        protected string _SN3 = string.Empty;
        protected string _SN4 = string.Empty;
        protected string _SN5 = string.Empty;
        protected static string _clientNameforSpecialAttribute = string.Empty;

        public string FullName
        {
            get { return this._GN1; }
        }

        public Name(XElement name, string Removeval = null)
        {
            string given_names = string.Empty;
            string initials1 = string.Empty;
            string initials2 = string.Empty;
            string particle = string.Empty;
            string surname = string.Empty;
            string suffix = string.Empty;

            if (name != null)
            {
                foreach (XElement child in name.Elements())
                {
                    string val = Strings.CleanXElement(child).TrimEnd(',', ';');
                    if (!string.IsNullOrEmpty(Removeval)) { val = Regex.Replace(val, Removeval, string.Empty); }//234467
                    if (!string.IsNullOrWhiteSpace(val))
                    {
                        switch (child.Name.LocalName)
                        {
                            case "given-names":
                            case "given-name":
                            case "GivenName":
                            case "givenNames":
                            case "fname":
                            case "firstName":
                            case "FirstName":
                            case "middleName":
                            case "first_name":
                            case "middle_name":
                                given_names = string.Concat(given_names, " ", val);
                                break;
                            case "particle":
                            case "Particle":
                                particle = string.Concat(particle, " ", val);
                                break;

                            case "lastName":
                            case "LastName":
                            case "surname":
                            case "FamilyName":
                            case "familyName":
                            case "last_name":
                            case "family-name":
                            case "familyNamePrefix"://102085
                                surname = string.Concat(surname, " ", val);
                                break;

                            case "suffix":
                            case "Suffix":
                                suffix = string.Concat(suffix, " ", val);
                                break;
                        }
                    }
                }

                initials1 = Strings.InitialsFormat(Strings.AbbreviateToInitials(given_names), false, false, false);
                initials2 = Strings.InitialsFormat(Strings.AbbreviateToInitials(surname), false, false, false);

                //43690
                given_names = Regex.Replace(given_names.Replace(".", string.Empty), @"\b(\p{Lu}+) (\p{Lu}+)\b", "$1$2");
                given_names = Regex.Replace(given_names, @"\b(\p{Lu}+) (\p{Lu}+)\b", "$1$2");
            }

            this._GN1 = this.Trim(string.Concat(given_names, " ", particle, " ", surname, " ", suffix)).TrimEnd('.');
            this._GN2 = this.Trim(string.Concat(initials1, " ", particle, " ", surname, " ", suffix)).TrimEnd('.');
            this._GN3 = this.Trim(string.Concat(given_names, " ", surname, " ", suffix)).TrimEnd('.');
            this._GN4 = this.Trim(string.Concat(initials1, " ", surname, " ", suffix)).TrimEnd('.');

            this._SN1 = this.Trim(string.Concat(surname, " ", particle, " ", given_names, " ", suffix)).TrimEnd('.');
            this._SN2 = this.Trim(string.Concat(initials2, " ", particle, " ", given_names, " ", suffix)).TrimEnd('.');
            this._SN3 = this.Trim(string.Concat(surname, " ", given_names, " ", suffix)).TrimEnd('.');
            this._SN4 = this.Trim(string.Concat(initials2, " ", given_names, " ", suffix)).TrimEnd('.');
            this._SN5 = this.Trim(string.Concat(surname, " ", particle, " ", suffix)).TrimEnd('.');
        }

        private string Trim(string text)
        {
            return Regex.Replace(text.Replace('\u2019', '\''), @"[\s,;]{2,}", " ").Trim();
        }

        public Name(XElement name, ref WordtoXmlconversion.JobInfo pathinfo)
        {
            string given_names = string.Empty;
            string initials1 = string.Empty;
            string initials2 = string.Empty;
            string particle = string.Empty;
            string surname = string.Empty;
            string suffix = string.Empty;

            if (name != null)
            {
                foreach (XElement child in name.Elements())
                {
                    string val = Strings.CleanXElement(child).TrimEnd(',', ';');

                    if (!string.IsNullOrWhiteSpace(val))
                    {
                        switch (child.Name.LocalName)
                        {
                            case "given-names":
                            case "GivenName":
                            case "givenNames":
                            case "fname":
                            case "firstName":
                            case "middleName":
                            case "first_name":
                            case "middle_name":
                                given_names = string.Concat(given_names, " ", val);
                                break;
                            case "particle":
                            case "Particle":
                                particle = string.Concat(particle, " ", val);
                                break;

                            case "lastName":
                            case "surname":
                            case "FamilyName":
                            case "familyName":
                            case "last_name":
                                surname = string.Concat(surname, " ", val);
                                break;

                            case "suffix":
                            case "Suffix":
                                suffix = string.Concat(suffix, " ", val);
                                break;
                        }
                    }
                }

                initials1 = Strings.InitialsFormat(Strings.AbbreviateToInitials(given_names), false, false, false);
                initials2 = Strings.InitialsFormat(Strings.AbbreviateToInitials(surname), false, false, false);

                //43690
                given_names = Regex.Replace(given_names.Replace(".", string.Empty), @"\b(\p{Lu}+) (\p{Lu}+)\b", "$1$2");
                given_names = Regex.Replace(given_names, @"\b(\p{Lu}+) (\p{Lu}+)\b", "$1$2");
            }

            this._GN1 = this.Trim(string.Concat(given_names, " ", particle, " ", surname, " ", suffix)).TrimEnd('.');
            this._GN2 = this.Trim(string.Concat(initials1, " ", particle, " ", surname, " ", suffix)).TrimEnd('.');
            this._GN3 = this.Trim(string.Concat(given_names, " ", surname, " ", suffix)).TrimEnd('.');
            this._GN4 = this.Trim(string.Concat(initials1, " ", surname, " ", suffix)).TrimEnd('.');

            this._SN1 = this.Trim(string.Concat(surname, " ", particle, " ", given_names, " ", suffix)).TrimEnd('.');
            this._SN2 = this.Trim(string.Concat(initials2, " ", particle, " ", given_names, " ", suffix)).TrimEnd('.');
            this._SN3 = this.Trim(string.Concat(surname, " ", given_names, " ", suffix)).TrimEnd('.');
            this._SN4 = this.Trim(string.Concat(initials2, " ", given_names, " ", suffix)).TrimEnd('.');
            //this._SN5 = this.Trim(string.Concat(surname, " ", particle, " ", suffix)).TrimEnd('.');
        }
        public static Name GetBestMatch(Name name, IEnumerable<Name> names)
        {
            if (names != null)
            {
                // given_names & surname
                {
                    Name G = Name.GetBestMatch(name._GN1, name._GN2, name._GN3, name._GN4, names);
                    if (G != null) return G;
                }

                // surname & given_names
                {
                    Name S = Name.GetBestMatch(name._SN1, name._SN2, name._SN3, name._SN4, names);
                    if (S != null) return S;
                }

                // case 99:
                {
                 WordtoXmlconversion.JaroWinkler jw = new WordtoXmlconversion.JaroWinkler();

                    Name m = null;
                    double t = 0;

                    foreach (Name n in names)
                    {
                        double GR = jw.SimilarityRate(name._GN1, n._GN1);
                        if (GR > 0.85)
                        {
                            if (GR > t)
                            {
                                t = GR;
                                m = n;
                            }
                        }

                        double GS = jw.SimilarityRate(name._SN1, n._GN1);
                        if (GS > 0.85)
                        {
                            if (GS > t)
                            {
                                t = GS;
                                m = n;
                            }
                        }
                    }

                    #region 40439
                    if (m == null)
                    {
                        foreach (Name n in names)
                        {
                            if (string.Compare(n._SN5, name._SN5, true) == 0)
                                return n;
                        }
                    }
                    #endregion

                    return m;
                }
            }
            return null;
        }

        public static Name GetBestMatchOrcid(Name name, IEnumerable<Name> names)
        {
            if (names != null)
            {
                // given_names & surname
                {
                    Name G = Name.GetBestMatch(name._GN1, name._GN2, name._GN3, name._GN4, names);
                    if (G != null) return G;
                }

                // surname & given_names
                {
                    Name S = Name.GetBestMatch(name._SN1, name._SN2, name._SN3, name._SN4, names);
                    if (S != null) return S;
                }

                // case 99:
                {
                   WordtoXmlconversion.JaroWinkler jw = new WordtoXmlconversion.JaroWinkler();

                    Name m = null;
                    double t = 0;

                    foreach (Name n in names)
                    {
                        double GR = jw.SimilarityRate(name._GN1, n._GN1);
                        if (GR > 0.85)
                        {
                            if (GR > t)
                            {
                                t = GR;
                                m = n;
                            }
                        }

                        double GS = jw.SimilarityRate(name._SN1, n._GN1);
                        if (GS > 0.85)
                        {
                            if (GS > t)
                            {
                                t = GS;
                                m = n;
                            }
                        }
                    }

                    #region 40439
                    if (m == null)
                    {
                        foreach (Name n in names)
                        {
                            if (string.Compare(n._SN5, name._SN5, true) == 0)
                                return n;
                        }
                    }
                    #endregion

                    return m;
                }
            }
            return null;
        }

        private static Name GetBestMatch(string N1, string N2, string N3, string N4, IEnumerable<Name> names)
        {
            // case 1: Carl von Clausewitz Jr == Carl von Clausewitz Jr 
            foreach (Name n in names)
            {
                if (string.Compare(N1, n._GN1) == 0)
                    return n;
            }

            // case 2: Carl von Clausewitz Jr == Carl Von Clausewitz Jr 
            foreach (Name n in names)
            {
                if (string.Compare(N1, n._GN1, true) == 0)
                    return n;
            }

            // case 3: Carl von Clausewitz Jr == C. von Clausewitz Jr 
            foreach (Name n in names)
            {
                if (string.Compare(N2, n._GN2, true) == 0 || string.Compare(N1, n._GN2, true) == 0 || string.Compare(N2, n._GN1, true) == 0)
                    return n;
            }

            // case 4: Carl von Clausewitz Jr == Carl Clausewitz Jr 
            foreach (Name n in names)
            {
                if (string.Compare(N1, n._GN3, true) == 0 || string.Compare(N3, n._GN1, true) == 0)
                    return n;
            }

            // case 5: Carl von Clausewitz Jr == C. Clausewitz Jr 
            foreach (Name n in names)
            {
                if (string.Compare(N1, n._GN4, true) == 0 || string.Compare(N4, n._GN1, true) == 0)
                    return n;
            }

            // case 6: Carl von Clausewitz Jr == Carl Clausewitz Jr 
            foreach (Name n in names)
            {
                if (string.Compare(N2, n._GN3, true) == 0 || string.Compare(N3, n._GN2, true) == 0)
                    return n;
            }

            // case 7: Carl von Clausewitz Jr == C. Clausewitz Jr 
            foreach (Name n in names)
            {
                if (string.Compare(N2, n._GN4, true) == 0 || string.Compare(N4, n._GN2, true) == 0)
                    return n;
            }

            return null;
        }



        public static Dictionary<XElement, XElement> GetBestMatch(List<XElement> collection1, List<XElement> collection2, bool interact, string SpecialAttributeByclient)
        {
            if (collection1 != null && collection2 != null)
            {
                Dictionary<XElement, XElement> collection0 = new Dictionary<XElement, XElement>();

                Dictionary<XElement, Name> names1 = collection1.Distinct().ToDictionary(c => c, c => new Name(c));
                Dictionary<XElement, Name> names2 = collection2.Distinct().ToDictionary(c => c, c => new Name(c));

                if (!string.IsNullOrWhiteSpace(SpecialAttributeByclient))
                {
                    _clientNameforSpecialAttribute = SpecialAttributeByclient;
                }

                

                while (Name.Match(ref names1, ref names2, ref collection0, 1, interact))
                { if (names1.Count <= 0 || names2.Count <= 0) return collection0; }

                while (Name.Match(ref names1, ref names2, ref collection0, 2, interact))
                { if (names1.Count <= 0 || names2.Count <= 0) return collection0; }

                while (Name.Match(ref names1, ref names2, ref collection0, 3, interact))
                { if (names1.Count <= 0 || names2.Count <= 0) return collection0; }

                while (Name.Match(ref names1, ref names2, ref collection0, 4, interact))
                { if (names1.Count <= 0 || names2.Count <= 0) return collection0; }

                while (Name.Match(ref names1, ref names2, ref collection0, 5, interact))
                { if (names1.Count <= 0 || names2.Count <= 0) return collection0; }

                while (Name.Match(ref names1, ref names2, ref collection0, 6, interact))
                { if (names1.Count <= 0 || names2.Count <= 0) return collection0; }

                while (Name.Match(ref names1, ref names2, ref collection0, 7, interact))
                { if (names1.Count <= 0 || names2.Count <= 0) return collection0; }

                while (Name.Match(ref names1, ref names2, ref collection0, 8, interact))
                { if (names1.Count <= 0 || names2.Count <= 0) return collection0; }

                while (Name.Match(ref names1, ref names2, ref collection0, 9, interact))
                { if (names1.Count <= 0 || names2.Count <= 0) return collection0; }

                while (Name.Match(ref names1, ref names2, ref collection0, 10, interact))
                { if (names1.Count <= 0 || names2.Count <= 0) return collection0; }

                while (Name.Match(ref names1, ref names2, ref collection0, 11, interact))
                { if (names1.Count <= 0 || names2.Count <= 0) return collection0; }

                while (Name.Match(ref names1, ref names2, ref collection0, 12, interact))
                { if (names1.Count <= 0 || names2.Count <= 0) return collection0; }

                while (Name.Match(ref names1, ref names2, ref collection0, 13, interact)) // spirit uncommented for spirit 42229
                { if (names1.Count <= 0 || names2.Count <= 0) return collection0; }

                //while (Name.Match(ref names1, ref names2, ref collection0, 14)) 
                //{ if (names1.Count <= 0 || names2.Count <= 0) return collection0; }

                while (Name.Match(ref names1, ref names2, ref collection0, 0, interact))
                { if (names1.Count <= 0 || names2.Count <= 0) return collection0; }

                return collection0;
            }

            return null;
        }

        private static bool Match(ref Dictionary<XElement, Name> names1, ref Dictionary<XElement, Name> names2, ref Dictionary<XElement, XElement> collection0, int type, bool interact)
        {
            foreach (XElement name1 in names1.Keys)
            {
                if (type == 0)
                {
                    WordtoXmlconversion.JaroWinkler jw = new WordtoXmlconversion.JaroWinkler();

                    XElement name0 = null;
                    double t = 0;

                    foreach (XElement name2 in names2.Keys)
                    {
                        double GR = jw.SimilarityRate(names1[name1]._GN1, names2[name2]._GN1);
                        if (GR > 0.85)
                        {
                            if (GR > t)
                            {
                                t = GR;
                                name0 = name2;
                            }
                        }

                        double GS = jw.SimilarityRate(names1[name1]._SN1, names2[name2]._GN1);
                        if (GS > 0.85)
                        {
                            if (GS > t)
                            {
                                t = GS;
                                name0 = name2;
                            }
                        }
                    }

                    #region 38087
                    if (name0 == null)
                    {
                        string[] A1 = names1[name1].FullName.ToLower().Split(new string[] { " ", ",", ".", "-", "\u0027", "\u2019" }, StringSplitOptions.RemoveEmptyEntries);
                        foreach (XElement name2 in names2.Keys)
                        {
                            string[] A2 = names2[name2].FullName.ToLower().Split(new string[] { " ", ",", ".", "-", "\u0027", "\u2019" }, StringSplitOptions.RemoveEmptyEntries);
                            if (A2.All(A1.Contains) || A1.All(A2.Contains))
                            {
                                name0 = name2;
                                break;
                            }
                        }
                    }
                    #endregion

                    if (name0 != null)
                    {
                        collection0.Add(name1, name0);

                        names1.Remove(name1);
                        names2.Remove(name0);

                        return true;
                    }
                }
                else
                {
                    foreach (XElement name2 in names2.Keys)
                    {
                        bool result = false;

                        switch (type)
                        {
                            case 1: //Carl von Clausewitz Jr == Carl von Clausewitz Jr
                                result = string.Equals(names1[name1]._GN1, names2[name2]._GN1);
                                break;

                            case 2:
                                result = string.Equals(names1[name1]._SN1, names2[name2]._SN1);
                                break;

                            case 3: // Carl von Clausewitz Jr == Carl Von Clausewitz Jr
                                result = string.Equals(names1[name1]._GN1, names2[name2]._GN1, StringComparison.CurrentCultureIgnoreCase);
                                break;

                            case 4:
                                result = string.Equals(names1[name1]._SN1, names2[name2]._SN1, StringComparison.CurrentCultureIgnoreCase);
                                break;

                            case 5: // Carl von Clausewitz Jr == C. von Clausewitz Jr
                                    //result = string.Equals(names1[name1]._GN2, names2[name2]._GN2, StringComparison.InvariantCultureIgnoreCase) // This line commented for wrongly match ex: Haouyun Li (H Li) == He Li (H Li) 
                                    //            || string.Equals(names1[name1]._GN1, names2[name2]._GN2, StringComparison.InvariantCultureIgnoreCase)
                                    //            || string.Equals(names1[name1]._GN2, names2[name2]._GN1, StringComparison.InvariantCultureIgnoreCase);

                                result = string.Equals(names1[name1]._GN1, names2[name2]._GN2, StringComparison.InvariantCultureIgnoreCase)
                                          || string.Equals(names1[name1]._GN2, names2[name2]._GN1, StringComparison.InvariantCultureIgnoreCase);
                                break;

                            case 6:
                                //result = string.Equals(names1[name1]._SN2, names2[name2]._SN2, StringComparison.InvariantCultureIgnoreCase) // This line commented for wrongly match ex: Haouyun Li (H Li) == He Li (H Li) 
                                //            || string.Equals(names1[name1]._SN1, names2[name2]._SN2, StringComparison.InvariantCultureIgnoreCase)
                                //            || string.Equals(names1[name1]._SN2, names2[name2]._SN1, StringComparison.InvariantCultureIgnoreCase);

                                result = string.Equals(names1[name1]._SN1, names2[name2]._SN2, StringComparison.InvariantCultureIgnoreCase)
                                            || string.Equals(names1[name1]._SN2, names2[name2]._SN1, StringComparison.InvariantCultureIgnoreCase);
                                break;

                            case 7: //Carl von Clausewitz Jr == Carl Clausewitz Jr
                                result = string.Equals(names1[name1]._GN1, names2[name2]._GN3, StringComparison.InvariantCultureIgnoreCase)
                                            || string.Equals(names1[name1]._GN3, names2[name2]._GN1, StringComparison.InvariantCultureIgnoreCase);
                                break;

                            case 8:
                                result = string.Equals(names1[name1]._SN1, names2[name2]._SN3, StringComparison.InvariantCultureIgnoreCase)
                                            || string.Equals(names1[name1]._SN3, names2[name2]._SN1, StringComparison.InvariantCultureIgnoreCase);
                                break;

                            case 9: //Carl von Clausewitz Jr == Carl Clausewitz Jr
                                result = string.Equals(names1[name1]._GN1, names2[name2]._GN4, StringComparison.InvariantCultureIgnoreCase)
                                            || string.Equals(names1[name1]._GN4, names2[name2]._GN1, StringComparison.InvariantCultureIgnoreCase);
                                break;

                            case 10:
                                result = string.Equals(names1[name1]._SN1, names2[name2]._SN4, StringComparison.InvariantCultureIgnoreCase)
                                            || string.Equals(names1[name1]._SN4, names2[name2]._SN1, StringComparison.InvariantCultureIgnoreCase);
                                break;

                            case 11:  //Carl von Clausewitz Jr == Carl Clausewitz Jr
                                result = string.Equals(names1[name1]._GN2, names2[name2]._GN3, StringComparison.InvariantCultureIgnoreCase)
                                            || string.Equals(names1[name1]._GN3, names2[name2]._GN2, StringComparison.InvariantCultureIgnoreCase);
                                break;

                            case 12:
                                result = string.Equals(names1[name1]._SN2, names2[name2]._SN3, StringComparison.InvariantCultureIgnoreCase)
                                            || string.Equals(names1[name1]._SN3, names2[name2]._SN2, StringComparison.InvariantCultureIgnoreCase);
                                break;

                            //case 13:  //Carl von Clausewitz Jr == Carl Clausewitz Jr // This case commented for wrongly match ex: Haouyun Li (H Li) == He Li (H Li) 
                            //    result = string.Equals(names1[name1]._GN2, names2[name2]._GN4, StringComparison.InvariantCultureIgnoreCase)
                            //                || string.Equals(names1[name1]._GN4, names2[name2]._GN2, StringComparison.InvariantCultureIgnoreCase);
                            //    break;

                           

                            case 13: // spirit 42229 Ex: W.G.Guder (WG Guder) == Walter G. Guder (WG Guder) and Regex is checked that author sholud have mininum 2 capital letter Given Name
                                result = (string.Equals(names1[name1]._GN2, names2[name2]._GN2, StringComparison.InvariantCultureIgnoreCase) && Regex.IsMatch(names1[name1]._GN2, @"^([A-Z]([\-]?[A-Z])+[\s][\w]+)")); //44031  @"^([A-Z]{2,}[\s][\w]+)
                                break;

                            default:
                                throw new ArgumentOutOfRangeException();
                        }

                        if (result)
                        {
                            collection0.Add(name1, name2);

                            names1.Remove(name1);
                            names2.Remove(name2);

                            return true;
                        }
                    }
                }
            }

           
            return false;
        }
    }
    public class JaroWinkler
    {
        public double SimilarityRate(string source, string target)
        {
            double dist = this.JaroSimilarityRate(source, target);
            if (dist < 0 || dist > 1) throw new ArgumentOutOfRangeException("Inner distance should produce scores between 0 and 1");
            int prefLength = CommonPrefixLength(4, source, target);
            dist = dist + prefLength * 0.1 * (1 - dist);
            return dist;
        }

        private double JaroSimilarityRate(string source, string target)
        {
            int halflen = this.HalfLengthOfShorter(source, target);
            string common1 = this.CommonChars(source, target, halflen);
            string common2 = this.CommonChars(target, source, halflen);
            if (common1.Length != common2.Length) return 0;
            if (common1.Length == 0 || common2.Length == 0) return 0;

            int transpositions = GetTranspositions(common1, common2);
            double dist = (common1.Length / ((double)source.Length) + common2.Length / ((double)target.Length) + (common1.Length - transpositions) / ((double)common1.Length)) / 3.0;
            return dist;
        }

        private int HalfLengthOfShorter(string source, string target)
        {
            return (source.Length > target.Length) ? target.Length / 2 + 1 : source.Length / 2 + 1;
        }

        private string CommonChars(string s, string t, int halflen)
        {
            StringBuilder common = new StringBuilder();
            StringBuilder copy = new StringBuilder(t);
            for (int i = 0; i < s.Length; i++)
            {
                char ch = s[i];
                bool foundIt = false;
                for (int j = Math.Max(0, i - halflen); !foundIt && j < Math.Min(i + halflen, t.Length); j++)
                {
                    if (copy[j] == ch)
                    {
                        foundIt = true;
                        common.Append(ch);
                        copy[j] = '*';
                    }
                }
            }
            return common.ToString();
        }

        private int GetTranspositions(string common1, string common2)
        {
            int retVal = 0;
            for (int i = 0; i < common1.Length; i++)
            {
                if (common1[i] != common2[i]) retVal++;
            }
            retVal /= 2;
            return retVal;
        }

        private static int CommonPrefixLength(int maxLength, string common1, string common2)
        {
            int n = Math.Min(maxLength, Math.Min(common1.Length, common2.Length));
            for (int i = 0; i < n; i++)
            {
                if (common1[i] != common2[i]) return i;
            }
            return n;
        }
    }
    public static class Numbering
    {
        private const long Quadrillion = Trillion * 1000;
        private const long Trillion = Billion * 1000;
        private const long Billion = Million * 1000;
        private const long Million = Thousand * 1000;
        private const long Thousand = Hundred * 10;
        private const long Hundred = 100;

        static Dictionary<char, int> _RomanToArabic = new Dictionary<char, int>
            {
                { 'i', 1 },
                { 'v', 5 },
                { 'x', 10 },
                { 'l', 50 },
                { 'c', 100 },
                { 'd', 500 },
                { 'm', 1000 }
            };

        static Dictionary<int, string> _ArabicToRoman = new Dictionary<int, string>
            {
                { 1000, "m" },
                { 900, "cm" },
                { 500, "d" },
                { 400, "cd" },
                { 100, "c" },
                { 90, "xc" },
                { 50, "l" },
                { 40, "xl" },
                { 10, "x" },
                { 9, "ix" },
                { 5, "v" },
                { 4, "iv" },
                { 1, "i" }
            };

        static Dictionary<string, string> _SpelledToNumber = new Dictionary<string, string>()
            {
                { "zero", "0" },
                { "one", "1" },
                { "two", "2" },
                { "three", "3" },
                { "four", "4" },
                { "five", "5" },
                { "six", "6" },
                { "seven", "7" },
                { "eight", "8" },
                { "nine", "9" },
                { "ten", "10" },
                { "eleven", "11" },
                { "twelve", "12" },
                { "thirteen", "13" },
                { "fourteen", "14" },
                { "fifteen", "15" },
                { "sixteen", "16" },
                { "seventeen", "17" },
                { "eighteen", "18" },
                { "nineteen", "19" },
                { "twenty", "20" },
                { "twenty one", "21" },
                { "twenty two", "22" },
                { "twenty three", "23" },
                { "twenty four", "24" },
                { "twenty five", "25" },
                { "twenty six", "26" },
                { "twenty seven", "27" },
                { "twenty eight", "28" },
                { "twenty nine", "29" },
                { "thirty", "30" },
                { "thirty one", "31" },
                { "thirty two", "32" },
                { "thirty three", "33" },
                { "thirty four", "34" },
                { "thirty five", "35" },
                { "thirty six", "36" },
                { "thirty seven", "37" },
                { "thirty eight", "38" },
                { "thirty nine", "39" },
                { "forty", "40" },
                { "forty one", "41" },
                { "forty two", "42" },
                { "forty three", "43" },
                { "forty four", "44" },
                { "forty five", "45" },
                { "forty six", "46" },
                { "forty seven", "47" },
                { "forty eight", "48" },
                { "forty nine", "49" },
                { "fifty", "50" },
                { "fifty one", "51" },
                { "fifty two", "52" },
                { "fifty three", "53" },
                { "fifty four", "54" },
                { "fifty five", "55" },
                { "fifty six", "56" },
                { "fifty seven", "57" },
                { "fifty eight", "58" },
                { "fifty nine", "59" },
                { "sixty", "60" },
                { "sixty one", "61" },
                { "sixty two", "62" },
                { "sixty three", "63" },
                { "sixty four", "64" },
                { "sixty five", "65" },
                { "sixty six", "66" },
                { "sixty seven", "67" },
                { "sixty eight", "68" },
                { "sixty nine", "69" },
                { "seventy", "70" },
                { "seventy one", "71" },
                { "seventy two", "72" },
                { "seventy three", "73" },
                { "seventy four", "74" },
                { "seventy five", "75" },
                { "seventy six", "76" },
                { "seventy seven", "77" },
                { "seventy eight", "78" },
                { "seventy nine", "79" },
                { "eighty", "80" },
                { "eighty one", "81" },
                { "eighty two", "82" },
                { "eighty three", "83" },
                { "eighty four", "84" },
                { "eighty five", "85" },
                { "eighty six", "86" },
                { "eighty seven", "87" },
                { "eighty eight", "88" },
                { "eighty nine", "89" },
                { "ninety", "90" },
                { "ninety one", "91" },
                { "ninety two", "92" },
                { "ninety three", "93" },
                { "ninety four", "94" },
                { "ninety five", "95" },
                { "ninety six", "96" },
                { "ninety seven", "97" },
                { "ninety eight", "98" },
                { "ninety nine", "99" },
                { "one hundred", "100" }
            };

        static Dictionary<string, string> _NumberToSpelled = new Dictionary<string, string>()//Redmine : 81862
        {
            {"0" , "zero"} ,
{"1" , "One"} ,
{"2" , "Two"} ,
{"3" , "Three"} ,
{"4" , "Four"} ,
{"5" , "Five"} ,
{"6" , "Six"} ,
{"7" , "Seven"} ,
{"8" , "Eight"} ,
{"9" , "Nine"} ,
{"10" , "Ten"} ,
{"11" , "Eleven"} ,
{"12" , "Twelve"} ,
{"13" , "Thirteen"} ,
{"14" , "Fourteen"} ,
{"15" , "Fifteen"} ,
{"16" , "Sixteen"} ,
{"17" , "Seventeen" },
{"18" , "Eighteen"} ,
{"19" , "Nineteen"} ,
{"20" , "Twenty"} ,
{"21" , "Twenty One"} ,
{"22" , "Twenty Two"} ,
{"23" , "Twenty Three"} ,
{"24" , "Twenty Four"} ,
{"25" , "Twenty Five"} ,
{"26" , "Twenty Six"} ,
{"27" , "Twenty Seven"} ,
{"28" , "Twenty Eight"} ,
{"29" , "Twenty Nine"} ,
{"30" , "Thirty"} ,
{"31" , "Thirty One"} ,
{"32" , "Thirty Two"} ,
{"33" , "Thirty Three"} ,
{"34" , "Thirty Four"} ,
{"35" , "Thirty Five"} ,
{"36" , "Thirty Six"} ,
{"37" , "Thirty Seven"} ,
{"38" , "Thirty Eight"} ,
{"39" , "Thirty Nine"} ,
{"40" , "Forty"} ,
{"41" , "Forty One"} ,
{"42" , "Forty Two"} ,
{"43" , "Forty Three"} ,
{"44" , "Forty Four"} ,
{"45" , "Forty Five"} ,
{"46" , "Forty Six"} ,
{"47" , "Forty Seven"} ,
{"48" , "Forty Eight"} ,
{"49" , "Forty Nine"} ,
{"50" , "Fifty"} ,
{"51" , "Fifty One"} ,
{"52" , "Fifty Two"} ,
{"53" , "Fifty Three"} ,
{"54" , "Fifty Four"} ,
{"55" , "Fifty Five"} ,
{"56" , "Fifty Six"} ,
{"57" , "Fifty Seven"} ,
{"58" , "Fifty Eight"} ,
{"59" , "Fifty Nine"} ,
{"60" , "Sixty"} ,
{"61" , "Sixty One"} ,
{"62" , "Sixty Two"} ,
{"63" , "Sixty Three"} ,
{"64" , "Sixty Four"} ,
{"65" , "Sixty Five"} ,
{"66" , "Sixty Six"} ,
{"67" , "Sixty Seven"} ,
{"68" , "Sixty Eight"} ,
{"69" , "Sixty Nine"} ,
{"70" , "Seventy"} ,
{"71" , "Seventy One"} ,
{"72" , "Seventy Two"} ,
{"73" , "Seventy Three"} ,
{"74" , "Seventy Four"} ,
{"75" , "Seventy Five"} ,
{"76" , "Seventy Six"} ,
{"77" , "Seventy Seven"} ,
{"78" , "Seventy Eight"} ,
{"79" , "Seventy Nine"} ,
{"80" , "Eighty"} ,
{"81" , "Eighty One"} ,
{"82" , "Eighty Two"} ,
{"83" , "Eighty Three"} ,
{"84" , "Eighty Four"} ,
{"85" , "Eighty Five"} ,
{"86" , "Eighty Six"} ,
{"87" , "Eighty Seven"} ,
{"88" , "Eighty Eight"} ,
{"89" , "Eighty Nine"} ,
{"90" , "Ninety"} ,
{"91" , "Ninety One"} ,
{"92" , "Ninety Two"} ,
{"93" , "Ninety Three"} ,
{"94" , "Ninety Four"} ,
{"95" , "Ninety Five"} ,
{"96" , "Ninety Six"} ,
{"97" , "Ninety Seven"} ,
{"98" , "Ninety Eight"} ,
{"99" , "Ninety Nine " },
{"100" , "One Hundred"}

//       {"0" , "zero"} ,
//{"1" , "one"} ,
//{ "2" , "two"} ,
//{ "3" , "three"} ,
//{ "4" , "four"} ,
//{ "5" , "five"} ,
//{ "6" , "six"} ,
//{ "7" , "seven"} ,
//{ "8" , "eight"} ,
//{ "9" , "nine"} ,
//{ "10" , "ten"} ,
//{ "11" , "eleven"} ,
//{ "12" , "twelve"} ,
//{ "13" , "thirteen"} ,
//{ "14" , "fourteen"} ,
//{ "15" , "fifteen"} ,
//{ "16" , "sixteen"} ,
//{ "17" , "seventeen"} ,
//{ "18" , "eighteen"} ,
//{ "19" , "nineteen"} ,
//{ "20" , "twenty"} ,
//{ "21" , "twenty one"} ,
//{ "22" , "twenty two"} ,
//{ "23" , "twenty three"} ,
//{ "24" , "twenty four"} ,
//{ "25" , "twenty five"} ,
//{ "26" , "twenty six"} ,
//{ "27" , "twenty seven"} ,
//{ "28" , "twenty eight"} ,
//{ "29" , "twenty nine"} ,
//{ "30" , "thirty"} ,
//{ "31" , "thirty one"} ,
//{ "32" , "thirty two"} ,
//{ "33" , "thirty three"} ,
//{ "34" , "thirty four"} ,
//{ "35" , "thirty five"} ,
//{ "36" , "thirty six"} ,
//{ "37" , "thirty seven"} ,
//{ "38" , "thirty eight"} ,
//{ "39" , "thirty nine"} ,
//{ "40" , "forty"} ,
//{ "41" , "forty one"} ,
//{ "42" , "forty two"} ,
//{ "43" , "forty three"} ,
//{ "44" , "forty four"} ,
//{ "45" , "forty five"} ,
//{ "46" , "forty six"} ,
//{ "47" , "forty seven"} ,
//{ "48" , "forty eight"} ,
//{ "49" , "forty nine"} ,
//{ "50" , "fifty"} ,
//{ "51" , "fifty one"} ,
//{ "52" , "fifty two"} ,
//{ "53" , "fifty three"} ,
//{ "54" , "fifty four"} ,
//{ "55" , "fifty five"} ,
//{ "56" , "fifty six"} ,
//{ "57" , "fifty seven"} ,
//{ "58" , "fifty eight"} ,
//{ "59" , "fifty nine"} ,
//{ "60" , "sixty"} ,
//{ "61" , "sixty one"} ,
//{ "62" , "sixty two"} ,
//{ "63" , "sixty three"} ,
//{ "64" , "sixty four"} ,
//{ "65" , "sixty five"} ,
//{ "66" , "sixty six"} ,
//{ "67" , "sixty seven"} ,
//{ "68" , "sixty eight"} ,
//{ "69" , "sixty nine"} ,
//{ "70" , "seventy"} ,
//{ "71" , "seventy one"} ,
//{ "72" , "seventy two"} ,
//{ "73" , "seventy three"} ,
//{ "74" , "seventy four"} ,
//{ "75" , "seventy five"} ,
//{ "76" , "seventy six"} ,
//{ "77" , "seventy seven"} ,
//{ "78" , "seventy eight"} ,
//{ "79" , "seventy nine"} ,
//{ "80" , "eighty"} ,
//{ "81" , "eighty one"} ,
//{ "82" , "eighty two"} ,
//{ "83" , "eighty three"} ,
//{ "84" , "eighty four"} ,
//{ "85" , "eighty five"} ,
//{ "86" , "eighty six"} ,
//{ "87" , "eighty seven"} ,
//{ "88" , "eighty eight"} ,
//{ "89" , "eighty nine"} ,
//{ "90" , "ninety"} ,
//{ "91" , "ninety one"} ,
//{ "92" , "ninety two"} ,
//{ "93" , "ninety three"} ,
//{ "94" , "ninety four"} ,
//{ "95" , "ninety five"} ,
//{ "96" , "ninety six"} ,
//{ "97" , "ninety seven"} ,
//{ "98" , "ninety eight"} ,
//{ "99" , "ninety nine "} ,
//{ "100" , "one hundred"}
};

        #region 51877
        static Dictionary<string, string> _HundredSpelledToNumber = new Dictionary<string, string>()
            {
                { "one hundred and ", "1" },
                { "two hundred and ", "2" },
                { "three hundred and ", "3" },
                { "four hundred and ", "4" },
                { "five hundred and ", "5" },
                { "six hundred and ", "6" },
                { "seven hundred and ", "7" },
                { "eight hundred and ", "8" },
                { "nine hundred and ", "9" }
            };
        #endregion
        static Dictionary<string, string> _SpelledOrdinalToNumber = new Dictionary<string, string>()
            {
                { "first", "1" },
                { "second", "2" },
                { "third", "3" },
                { "fourth", "4" },
                { "fifth", "5" },
                { "sixth", "6" },
                { "seventh", "7" },
                { "eighth", "8" },
                { "ninth", "9" },
                { "tenth", "10" },
                { "eleventh", "11" },
                { "twelfth", "12" },
                { "thirteenth", "13" },
                { "fourteenth", "14" },
                { "fifteenth", "15" },
                { "sixteenth", "16" },
                { "seventeenth", "17" },
                { "eighteenth", "18" },
                { "nineteenth", "19" },
                { "twentieth", "20" },
                { "twenty-first", "21" },
                { "twenty-second", "22" },
                { "twenty-third", "23" },
                { "twenty-fourth", "24" },
                { "twenty-fifth", "25" },
                { "twenty-sixth", "26" },
                { "twenty-seventh", "27" },
                { "twenty-eighth", "28" },
                { "twenty-ninth", "29" },
                { "thirtieth", "30" },
                { "thirty-first", "31" },
                { "thirty-second", "32" },
                { "thirty-third", "33" },
                { "thirty-fourth", "34" },
                { "thirty-fifth", "35" },
                { "thirty-sixth", "36" },
                { "thirty-seventh", "37" },
                { "thirty-eighth", "38" },
                { "thirty-ninth", "39" },
                { "fourtieth", "40" },
                { "forty-first", "41" },
                { "forty-second", "42" },
                { "forty-third", "43" },
                { "forty-fourth", "44" },
                { "forty-fifth", "45" },
                { "forty-sixth", "46" },
                { "forty-seventh", "47" },
                { "forty-eighth", "48" },
                { "forty-ninth", "49" },
                { "fiftieth", "50" },
                { "fifty-first", "51" },
                { "fifty-second", "52" },
                { "fifty-third", "53" },
                { "fifty-fourth", "54" },
                { "fifty-fifth", "55" },
                { "fifty-sixth", "56" },
                { "fifty-seventh", "57" },
                { "fifty-eighth", "58" },
                { "fifty-ninth", "59" },
                { "sixtieth", "60" },
                { "sixty-first", "61" },
                { "sixty-second", "62" },
                { "sixty-third", "63" },
                { "sixty-fourth", "64" },
                { "sixty-fifth", "65" },
                { "sixty-sixth", "66" },
                { "sixty-seventh", "67" },
                { "sixty-eighth", "68" },
                { "sixty-ninth", "69" },
                { "seventieth", "70" },
                { "seventy-first", "71" },
                { "seventy-second", "72" },
                { "seventy-third", "73" },
                { "seventy-fourth", "74" },
                { "seventy-fifth", "75" },
                { "seventy-sixth", "76" },
                { "seventy-seventh", "77" },
                { "seventy-eighth", "78" },
                { "seventy-ninth", "79" },
                { "eightieth", "80" },
                { "eighty-first", "81" },
                { "eighty-second", "82" },
                { "eighty-third", "83" },
                { "eighty-fourth", "84" },
                { "eighty-fifth", "85" },
                { "eighty-sixth", "86" },
                { "eighty-seventh", "87" },
                { "eighty-eighth", "88" },
                { "eighty-ninth", "89" },
                { "ninetieth", "90" },
                { "ninety-first", "91" },
                { "ninety-second", "92" },
                { "ninety-third", "93" },
                { "ninety-fourth", "94" },
                { "ninety-fifth", "95" },
                { "ninety-sixth", "96" },
                { "ninety-seventh", "97" },
                { "ninety-eighth", "98" },
                { "ninety-ninth", "99" },
                { "one hundredth", "100" }
            };

        static Dictionary<string, string> _SpelledNumberToOrdinal = new Dictionary<string, string>()
           {
                {"one", "first"},
                {"two", "second"},
                {"three", "third"},
                {"four", "fourth"},
                {"five", "fifth"},
                {"six", "sixth"},
                {"seven", "seventh"},
                {"eight", "eighth"},
                {"nine", "ninth"},
                {"ten", "tenth"},
                {"eleven", "eleventh"},
                {"twelve", "twelfth"},
                {"thirteen", "thirteenth"},
                {"fourteen", "fourteenth"},
                {"fifteen", "fifteenth"},
                {"sixteen", "sixteenth"},
                {"seventeen", "seventeenth"},
                {"eighteen", "eighteenth"},
                {"nineteen", "nineteenth"},
                {"twenty", "twentieth"}
           };

        static Dictionary<string, string> _SpelledCommonFractions = new Dictionary<string, string>()
           {
                {"1/2", "one half"},
                {"1/4", "one fourth"},
                {"1/3", "one third"},
                {"2/3", "two third"},
                {"1/5", "one fifth"},
                {"1/6", "one sixth"},
                {"2/5", "two fifth"},
                {"3/4", "three fourth"},
                {"\u00BD", "one half"},
                {"\u00BC", "one fourth"},
                {"\u00BE", "three fourth"}
           };

        static Dictionary<string, string> _HyphenCommonFractions = new Dictionary<string, string>()
           {
                {"one half", "one-half"},
                {"one fourth", "one-fourth"},
                {"one third", "one-third"},
                {"one fifth", "one-fifth"},
                {"one sixth", "one-sixth"},
                {"two fifth", "two-fifth"},
                {"two third", "two-third"},
                {"three fourth", "three-fourth"},
                {"third quarter", "third-quarter"},
                {"first quarter", "first-quarter"},
                {"second quarter", "second-quarter"},
                {"fourth quarter", "fourth-quarter"},
                {"fifth quarter", "fifth-quarter"},
                {"sixth quarter", "sixth-quarter"},
                {"seventh quarter", "seventh-quarter"},
                {"eighth quarter", "eighth-quarter"},
                {"ninth quarter", "ninth-quarter"},
                {"third half", "third-half"},
                {"first half", "first-half"},
                {"second half", "second-half"},
                {"fourth half", "fourth-half"},
                {"fifth half", "fifth-half"},
                {"sixth half", "sixth-half"},
           };


        static Dictionary<string, string> _FractiontoInline = new Dictionary<string, string>()
           {
                {"\u00BD", "1/2"},
                {"\u00BC", "1/4"},
                {"\u2153", "1/3"},
                {"\u2154", "2/3"},
                {"\u2155", "1/5"},
                {"\u2156", "2/5"},
                {"\u2157", "3/5"},
                {"\u2158", "4/5"},
                {"\u2159", "1/6"},
                {"\u215A", "5/6"},
                {"\u215B", "1/8"},
                {"\u215C", "3/8"},
                {"\u215D", "5/8"},
                {"\u00BE", "3/4"},
                {"\u215E", "7/8"},
           };

        static Dictionary<string, string> _Greekwords = new Dictionary<string, string>()
           {
                {"alpha", "\u03B1"},
                {"beta", "\u03B2"},
                {"chi", "\u03C7"},
                {"delta", "\u03B4"},
                {"gamma", "\u03B3"},
                {"kappa", "\u03BA"},
                {"mu", "\u03BC"},
                {"omega", "\u03C9"},
                {"rho", "\u03C1"},
                {"tau", "\u03C4"},
                {"theta", "\u03B8"},
           };

        static Dictionary<string, string> _SpelledCrores = new Dictionary<string, string>(StringComparer.CurrentCultureIgnoreCase)
           {
                {"1 crore", "10 million"},
                {"2 crore", "20 million"},
                {"3 crore", "30 million"},
                {"4 crore", "40 million"},
                {"5 crore", "50 million"},
                {"6 crore", "60 million"},
                {"7 crore", "70 million"},
                {"8 crore", "80 million"},
                {"9 crore", "90 million"},
                {"10 crore", "100 million"}
           };

        static Dictionary<int, string> _CircledNumbers = new Dictionary<int, string> //204947 [Spirit: 23165]
           {
                {1, "\u2460"},
                {2, "\u2461"},
                {3, "\u2462"},
                {4, "\u2463"},
                {5, "\u2464"},
                {6, "\u2465"},
                {7, "\u2466"},
                {8, "\u2467"},
                {9, "\u2468"},
                {10, "\u2469"},
                {11, "\u246A"},
                {12, "\u246B"},
                {13, "\u246C"},
                {14, "\u246D"},
                {15, "\u246E"},
                {16, "\u246F"},
                {17, "\u2470"},
                {18, "\u2471"},
                {19, "\u2472"},
                {20, "\u2473"}
           };

        public static string ToVerbal(this int value)
        {
            return ToVerbal((long)value);
        }

        public static string ToVerbal(this long value)
        {
            if (value == 0) return "zero";

            if (value < 0)
            {
                return "negative " + ToVerbal(Math.Abs(value));
            }

            StringBuilder builder = new StringBuilder();

            int unit = 0;

            if (value >= Quadrillion)
            {
                unit = (int)(value / Quadrillion);
                value -= unit * Quadrillion;

                builder.AppendFormat("{0}{1} quadrillion", builder.Length > 0 ? ", " : String.Empty, ToVerbal(unit));
            }

            if (value >= Trillion)
            {
                unit = (int)(value / Trillion);
                value -= unit * Trillion;

                builder.AppendFormat("{0}{1} trillion", builder.Length > 0 ? ", " : String.Empty, ToVerbal(unit));
            }

            if (value >= Billion)
            {
                unit = (int)(value / Billion);
                value -= unit * Billion;

                builder.AppendFormat("{0}{1} billion", builder.Length > 0 ? ", " : String.Empty, ToVerbal(unit));
            }

            if (value >= Million)
            {
                unit = (int)(value / Million);
                value -= unit * Million;

                builder.AppendFormat("{0}{1} million", builder.Length > 0 ? ", " : String.Empty, ToVerbal(unit));
            }

            if (value >= Thousand)
            {
                unit = (int)(value / Thousand);
                value -= unit * Thousand;

                builder.AppendFormat("{0}{1} thousand", builder.Length > 0 ? ", " : String.Empty, ToVerbal(unit));
            }

            if (value >= Hundred)
            {
                unit = (int)(value / Hundred);
                value -= unit * Hundred;

                builder.AppendFormat("{0}{1} hundred", builder.Length > 0 ? ", " : String.Empty, ToVerbal(unit));
            }

            if (builder.Length > 0 && value > 0) builder.AppendFormat(" and");

            if (value >= 90)
            {
                value -= 90;

                builder.AppendFormat("{0}ninety", builder.Length > 0 ? " " : String.Empty);
            }

            if (value >= 80)
            {
                value -= 80;

                builder.AppendFormat("{0}eighty", builder.Length > 0 ? " " : String.Empty);
            }

            if (value >= 70)
            {
                value -= 70;

                builder.AppendFormat("{0}seventy", builder.Length > 0 ? " " : String.Empty);
            }

            if (value >= 60)
            {
                value -= 60;

                builder.AppendFormat("{0}sixty", builder.Length > 0 ? " " : String.Empty);
            }

            if (value >= 50)
            {
                value -= 50;

                builder.AppendFormat("{0}fifty", builder.Length > 0 ? " " : String.Empty);
            }

            if (value >= 40)
            {
                value -= 40;

                builder.AppendFormat("{0}forty", builder.Length > 0 ? " " : String.Empty);
            }

            if (value >= 30)
            {
                value -= 30;

                builder.AppendFormat("{0}thirty", builder.Length > 0 ? " " : String.Empty);
            }

            if (value >= 20)
            {
                value -= 20;

                builder.AppendFormat("{0}twenty", builder.Length > 0 ? " " : String.Empty);
            }

            if (value == 19) builder.AppendFormat("{0}nineteen", builder.Length > 0 ? " " : String.Empty);
            if (value == 18) builder.AppendFormat("{0}eighteen", builder.Length > 0 ? " " : String.Empty);
            if (value == 17) builder.AppendFormat("{0}seventeen", builder.Length > 0 ? " " : String.Empty);
            if (value == 16) builder.AppendFormat("{0}sixteen", builder.Length > 0 ? " " : String.Empty);
            if (value == 15) builder.AppendFormat("{0}fifteen", builder.Length > 0 ? " " : String.Empty);
            if (value == 14) builder.AppendFormat("{0}fourteen", builder.Length > 0 ? " " : String.Empty);
            if (value == 13) builder.AppendFormat("{0}thirteen", builder.Length > 0 ? " " : String.Empty);
            if (value == 12) builder.AppendFormat("{0}twelve", builder.Length > 0 ? " " : String.Empty);
            if (value == 11) builder.AppendFormat("{0}eleven", builder.Length > 0 ? " " : String.Empty);
            if (value == 10) builder.AppendFormat("{0}ten", builder.Length > 0 ? " " : String.Empty);
            if (value == 9) builder.AppendFormat("{0}nine", builder.Length > 0 ? " " : String.Empty);
            if (value == 8) builder.AppendFormat("{0}eight", builder.Length > 0 ? " " : String.Empty);
            if (value == 7) builder.AppendFormat("{0}seven", builder.Length > 0 ? " " : String.Empty);
            if (value == 6) builder.AppendFormat("{0}six", builder.Length > 0 ? " " : String.Empty);
            if (value == 5) builder.AppendFormat("{0}five", builder.Length > 0 ? " " : String.Empty);
            if (value == 4) builder.AppendFormat("{0}four", builder.Length > 0 ? " " : String.Empty);
            if (value == 3) builder.AppendFormat("{0}three", builder.Length > 0 ? " " : String.Empty);
            if (value == 2) builder.AppendFormat("{0}two", builder.Length > 0 ? " " : String.Empty);
            if (value == 1) builder.AppendFormat("{0}one", builder.Length > 0 ? " " : String.Empty);

            return builder.ToString();
        }

        public static string NumberTo(int number, string key)
        {
            if (string.IsNullOrWhiteSpace(key))
            {
                return Numbering.NumberToSymbol(number);
            }
            else
            {
                switch (key)
                {
                    case "a": return Numbering.NumberToAlphabet(number);
                    case "A": return Numbering.NumberToAlphabet(number).ToUpper();
                    case "i": return Numbering.NumberToRoman(number);
                    case "I": return Numbering.NumberToRoman(number).ToUpper();
                    case "*": return Numbering.NumberToAsterisk(number).ToUpper();
                    case "1": case "2": return Convert.ToString(number);//52066 
                    case "\\u2606":
                    case "\u2606": return Numbering.NumberToAsterisk(number, '\u2606');
                    case "\\u2605":
                    case "\u2605": return Numbering.NumberToAsterisk(number, '\u2605');
                    case "s":
                    case "S": return Numbering.NumberToSymbol(number);
                    case "s8a":
                    case "S8a": return Numbering.NumberToSymbolSpecial(number, new string[] { "\u2020", "\u2021", "\u00A7", "\u00B6", "\u2020\u2020", "\u2021\u2021", "\u00A7\u00A7", "\u00B6\u00B6" }, "a");
                    case "s8A":
                    case "S8A": return Numbering.NumberToSymbolSpecial(number, new string[] { "\u2020", "\u2021", "\u00A7", "\u00B6", "\u2020\u2020", "\u2021\u2021", "\u00A7\u00A7", "\u00B6\u00B6" }, "A");
                    case "s8i":
                    case "S8i": return Numbering.NumberToSymbolSpecial(number, new string[] { "\u2020", "\u2021", "\u00A7", "\u00B6", "\u2020\u2020", "\u2021\u2021", "\u00A7\u00A7", "\u00B6\u00B6" }, "i");
                    case "s8I":
                    case "S8I": return Numbering.NumberToSymbolSpecial(number, new string[] { "\u2020", "\u2021", "\u00A7", "\u00B6", "\u2020\u2020", "\u2021\u2021", "\u00A7\u00A7", "\u00B6\u00B6" }, "I");
                    case "s81":
                    case "S81": return Numbering.NumberToSymbolSpecial(number, new string[] { "\u2020", "\u2021", "\u00A7", "\u00B6", "\u2020\u2020", "\u2021\u2021", "\u00A7\u00A7", "\u00B6\u00B6" }, "1");
                    case "S10":
                    case "S12":
                    case "S26": return Numbering.NumberToSymbol(number, new string[] { "\u2020", "\u2021", "\u00A7", "\u2225", "\u22a5", "\u0023", "\u2207", "\u25cb", "\u25c6", "\u00B6", "\u0026", "\u25cf", "\u25ca", "\u25b2", "\u25a1", "\u005e", "\u00a2", "\u002B", "\u0024", "\u2220", "\u20ac", "\u00a4", "\u00a5", "\u263c", "\u00b1", "\u221e" }, 26);  //Spirit #: 61785

                    default:
                        if (key.Contains('&') && key.Contains(';'))
                        {
                            return Numbering.NumberToSymbol(number, WordtoXmlconversion.Strings.HtmlEntityDecode(key, false).ToCharArray());
                        }
                        else
                        {
                            return Numbering.NumberToSymbol(number, key.ToCharArray());
                        }
                }
            }
        }

        //public static string NumberTo(int number, string keys)
        //{
        //    if (string.IsNullOrWhiteSpace(keys))
        //        return Numbering.NumberToSymbol(number);
        //    else
        //        return Numbering.NumberToSymbol(number, keys.ToCharArray());
        //}

        public static string NumberToRoman(int num)
        {
            StringBuilder rom = new StringBuilder();

            while (num > 0)
            {
                foreach (KeyValuePair<int, string> kvp in Numbering._ArabicToRoman)
                {
                    int q = num / kvp.Key;
                    if (q > 0)
                    {
                        rom.Append(kvp.Value);
                        num -= kvp.Key;
                        break;
                    }
                }
            }

            return rom.ToString();
        }

        public static string NumberToAlphabet(int number)
        {
            if (number <= 0) throw new ArgumentException("Value must be greater that zero.");

            StringBuilder result = new StringBuilder();

            int q = number / 26;
            int r = number % 26;

            if (r > 0)
            {
                if (q > 0) result.Append(NumberToAlphabet(q));
                result.Append(char.ConvertFromUtf32(96 + r));
            }
            else
            {
                if (q > 1) result.Append(NumberToAlphabet(q - 1));
                result.Append("z");
            }

            return result.ToString();
        }

        public static string NumberToSymbol(int number)
        {
            if (number <= 0) throw new ArgumentException("Value must be greater that zero.");

            // 002A 2020 2021 00A7 00B6
            string[] value = new string[] { "*", "\u2020", "\u2021", "\u00A7", "\u00B6" };

            number = number - 1;

            int q = number / 5;
            int r = number % 5;

            StringBuilder result = new StringBuilder();

            for (int i = 0; i <= q; i++)
                result.Append(value[r]);

            return result.ToString();
        }

        public static string NumberToSymbol(int number, string[] value, int count)  //Spirit #: 61785
        {
            if (number <= 0) throw new ArgumentException("Value must be greater that zero.");

            number = number - 1;

            int q = number / count;
            int r = number % count;

            StringBuilder result = new StringBuilder();

            for (int i = 0; i <= q; i++)
                result.Append(value[r]);

            return result.ToString();
        }

        public static string NumberToSymbol(int number, char[] value)
        {
            if (number <= 0) throw new ArgumentException("Value must be greater that zero.");

            int l = value.Length;

            number = number - 1;

            int q = number / l;
            int r = number % l;

            StringBuilder result = new StringBuilder();

            for (int i = 0; i <= q; i++)
                result.Append(value[r]);

            return result.ToString();
        }

        public static string NumberToAsterisk(int number, char c = '*')
        {
            if (number <= 0) throw new ArgumentException("Value must be greater that zero.");

            return new string(c, number);
        }

        public static string NumberToGreek(int number)
        {
            if (number <= 0) throw new ArgumentException("Value must be greater that zero.");

            // 002A 2020 2021 00A7 00B6
            string[] value = new string[] { "\u03B1", "\u03B2", "\u03B3", "\u03B4", "\u03B5", "\u03B6", "\u03B7", "\u03B8", "\u03B9", "\u03BA", "\u03BB", "\u03BC", "\u03BD", "\u03BE", "\u03BF", "\u03C1", "\u03C2", "\u03C3", "\u03C4", "\u03C5", "\u03C6", "\u03C7", "\u03C8", "\u03C9" };
            int count = value.Length;

            number = number - 1;

            int q = number / count;
            int r = number % count;

            StringBuilder result = new StringBuilder();

            for (int i = 0; i <= q; i++)
                result.Append(value[r]);

            return result.ToString();
        }

        public static string NumberToSymbolSpecial(int number, string[] value, string key)
        {
            if (number <= 0) throw new ArgumentException("Value must be greater that zero.");

            int count = value.Length;

            if (number <= count) return value[number - 1];

            switch (key)
            {
                case "a": return Numbering.NumberToAlphabet(number - count);
                case "A": return Numbering.NumberToAlphabet(number - count).ToUpper();
                case "i": return Numbering.NumberToRoman(number - count);
                case "I": return Numbering.NumberToRoman(number - count).ToUpper();
                case "1": return Convert.ToString(number - count);
            }

            throw new Exception("Unhandled numbering key!");
        }

        public static string SpelledToNumber(string number)
        {
            string tnum = Regex.Replace(number.ToLower().Trim(), @"\W", "-"), nnum = null;

            //if (nos.TryGetValue(tnum, out nnum)) return nnum;
            if (Numbering._SpelledToNumber.TryGetValue(tnum, out nnum)) return nnum;

            return number;
        }
        public static string NumberTospelled(string number)//Redmine : 81862
        {
            string tnum = Regex.Replace(number.ToLower().Trim(), @"\W", "-"), nnum = null;
            //if (nos.TryGetValue(tnum, out nnum)) return nnum;
            if (Numbering._NumberToSpelled.TryGetValue(tnum, out nnum)) return nnum;
            return number;
        }
        public static Dictionary<string, string> OneToHundredSpelledNumber()
        {
            Dictionary<string, string> nos = new Dictionary<string, string>();
            nos = Numbering._SpelledToNumber;

            return nos;
        }

        public static Dictionary<string, string> HundredRangesSpelledNumber()
        {
            Dictionary<string, string> nos = new Dictionary<string, string>();
            nos = Numbering._HundredSpelledToNumber;

            return nos;
        }

        public static Dictionary<string, string> OneToHundredSpelledOrdinals()
        {
            Dictionary<string, string> nos = new Dictionary<string, string>();

            nos = Numbering._SpelledOrdinalToNumber;

            return nos;
        }

        public static Dictionary<string, string> SpelledNumberToOrdinal()
        {
            return Numbering._SpelledNumberToOrdinal;
        }

        public static int RomanToNumber(string rom)
        {
            if (!string.IsNullOrEmpty(rom))
            {
                int ara = 0;
                int key = int.MinValue;

                foreach (char r in rom.ToLower().ToCharArray().Reverse())
                {
                    int a = 0;
                    if (Numbering._RomanToArabic.TryGetValue(r, out a))
                    {
                        int f = key > a ? -1 : 1;
                        ara += f * a;
                        key = a;
                    }
                    else
                    {
                        throw new ArgumentOutOfRangeException("Unhandled roman character!");
                    }
                }

                return ara;
            }

            throw new ArgumentException("Unhandled roman format!");
        }

        public static int CodeToNumber(string code)
        {
            if (!String.IsNullOrWhiteSpace(code))
            {
                switch (code.ToLower().Trim())
                {
                    case "0": return 0;
                    case "1": return 1;
                    case "2": return 2;
                    case "3": return 3;
                    case "4": return 4;
                    case "5": return 5;
                    case "6": return 6;
                    case "7": return 7;
                    case "8": return 8;
                    case "9": return 9;
                    case "a": return 10;
                    case "b": return 11;
                    case "c": return 12;
                    case "d": return 13;
                    case "e": return 14;
                    case "f": return 15;
                    case "g": return 16;
                    case "h": return 17;
                    case "i": return 18;
                    case "j": return 19;
                    case "k": return 20;
                    case "l": return 21;
                    case "m": return 22;
                    case "n": return 23;
                    case "o": return 24;
                    case "p": return 25;
                    case "q": return 26;
                    case "r": return 27;
                    case "s": return 28;
                    case "t": return 29;
                    case "u": return 30;
                    case "v": return 31;
                    case "w": return 32;
                    case "x": return 33;
                    case "y": return 34;
                    case "z": return 35;
                }
            }
            return 0;
        }

        public static string ThousandSeparator(string value, bool characteristic = true, bool mantissa = false)
        {
            if (!characteristic && !mantissa) throw new ArgumentException();
            if (String.IsNullOrEmpty(value)) return null;
            Match match = Regex.Match(value, @"^(\d*)[\.](\d*)$");
            if (match.Success)
            {
                string chara = match.Groups[1].Value;
                string manti = match.Groups[2].Value;
                if (characteristic && !String.IsNullOrEmpty(chara))
                {
                    chara = Convert.ToInt32(chara).ToString("#,##0");
                }
                if (mantissa && !String.IsNullOrEmpty(manti))
                {
                    manti = WordtoXmlconversion.Strings.Reverse(Convert.ToInt32(WordtoXmlconversion.Strings.Reverse(manti)).ToString("#,##0"));
                }
                return chara + "." + manti;
            }
            if (Regex.IsMatch(value, @"^(\d+)$"))
            {
                return Convert.ToInt32(value).ToString("#,##0");
            }
            throw new ArgumentException();
        }

        public static int AlphabetCharacterToNumber(string number)
        {
            if (!string.IsNullOrWhiteSpace(number))
            {
                Dictionary<string, int> nos = new Dictionary<string, int>()
                    {
                        { "a", 1 },
                        { "b", 2 },
                        { "c", 3 },
                        { "d", 4 },
                        { "e", 5 },
                        { "f", 6 },
                        { "g", 7 },
                        { "h", 8 },
                        { "i", 9 },
                        { "j", 10 },
                        { "k", 11 },
                        { "l", 12 },
                        { "m", 13 },
                        { "n", 14 },
                        { "o", 15 },
                        { "p", 16 },
                        { "q", 17 },
                        { "r", 18 },
                        { "s", 19 },
                        { "t", 20 },
                        { "u", 21 },
                        { "v", 22 },
                        { "w", 23 },
                        { "x", 24 },
                        { "y", 25 },
                        { "z", 26 },
                        { "aa", 27 },
                        { "ab", 28 },
                        { "ac", 29 },
                        { "ad", 30 },
                        { "ae", 31 },
                        { "af", 32 },
                        { "ag", 33 },
                        { "ah", 34 },
                        { "ai", 35 },
                        { "aj", 36 },
                        { "ak", 37 },
                        { "al", 38 },
                        { "am", 39 },
                        { "an", 40 },
                        { "ao", 41 },
                        { "ap", 42 },
                        { "aq", 43 },
                        { "ar", 44 },
                        { "as", 45 },
                        { "at", 46 },
                        { "au", 47 },
                        { "av", 48 },
                        { "aw", 49 },
                        { "ax", 50 },
                        { "ay", 51 },
                        { "az", 52 },
                        { "ba", 53 },
                        { "bb", 54 },
                        { "bc", 55 },
                        { "bd", 56 },
                        { "be", 57 },
                        { "bf", 58 },
                        { "bg", 59 },
                        { "bh", 60 },
                        { "bi", 61 },
                        { "bj", 62 },
                        { "bk", 63 },
                        { "bl", 64 },
                        { "bm", 65 },
                        { "bn", 66 },
                        { "bo", 67 },
                        { "bp", 68 },
                        { "bq", 69 },
                        { "br", 70 },
                        { "bs", 71 },
                        { "bt", 72 },
                        { "bu", 73 },
                        { "bv", 74 },
                        { "bw", 75 },
                        { "bx", 76 },
                        { "by", 77 },
                        { "bz", 78 },
                        { "ca", 79 },
                        { "cb", 80 },
                        { "cc", 81 },
                        { "cd", 82 },
                        { "ce", 83 },
                        { "cf", 84 },
                        { "cg", 85 },
                        { "ch", 86 },
                        { "ci", 87 },
                        { "cj", 88 },
                        { "ck", 89 },
                        { "cl", 90 },
                        { "cm", 91 },
                        { "cn", 92 },
                        { "co", 93 },
                        { "cp", 94 },
                        { "cq", 95 },
                        { "cr", 96 },
                        { "cs", 97 },
                        { "ct", 98 },
                        { "cu", 99 },
                        { "cv", 100 },
                        { "cw", 101 },
                        { "cx", 102 },
                        { "cy", 103 },
                        { "cz", 104 }
                    };

                string tnum = number.ToLower().Trim();

                int nnum = 0;

                if (nos.TryGetValue(tnum, out nnum)) return nnum;
            }

            throw new ArgumentException("Unhandled roman format!");
        }

        public static string NumberToMonth(string number)
        {
            if (string.IsNullOrWhiteSpace(number)) { return string.Empty; }
            else if (!Regex.IsMatch(number, @"^(\d+)$")) { return string.Empty; }
            else if (Regex.IsMatch(number, "(" + SpiceBase._month + "|" + SpiceBase._month_abb + @")")) { return number; }
            else if (Regex.IsMatch(number, @"^(00)$")) { return string.Empty; }
            else
            {
                if (Regex.IsMatch(number, "^(01|1)$", RegexOptions.IgnoreCase)) return "January";
                if (Regex.IsMatch(number, "^(02|2)$", RegexOptions.IgnoreCase)) return "February";
                if (Regex.IsMatch(number, "^(03|3)$", RegexOptions.IgnoreCase)) return "March";
                if (Regex.IsMatch(number, "^(04|4)$", RegexOptions.IgnoreCase)) return "April";
                if (Regex.IsMatch(number, "^(05|5)$", RegexOptions.IgnoreCase)) return "May";
                if (Regex.IsMatch(number, "^(06|6)$", RegexOptions.IgnoreCase)) return "June";
                if (Regex.IsMatch(number, "^(07|7)$", RegexOptions.IgnoreCase)) return "July";
                if (Regex.IsMatch(number, "^(08|8)$", RegexOptions.IgnoreCase)) return "August";
                if (Regex.IsMatch(number, "^(09|9)$", RegexOptions.IgnoreCase)) return "September";
                if (Regex.IsMatch(number, "^(10)$", RegexOptions.IgnoreCase)) return "October";
                if (Regex.IsMatch(number, "^(11)$", RegexOptions.IgnoreCase)) return "November";
                if (Regex.IsMatch(number, "^(12)$", RegexOptions.IgnoreCase)) return "December";
            }

            throw new ArgumentException("Unhandled month format!");
        }


        public static string NumberRange(string str)
        {
            if (string.IsNullOrEmpty(str)) return string.Empty;
            else str = Regex.Replace(str, string.Format(@"[{0}]+", SpiceBase._dashes), "\u2013"); //43667

            //else str = Regex.Replace(str, @"[\u2013\-]+", "\u2013");
            //Match match = Regex.Match(str, @"\b(\d+)(\u2013|-|,\s*)(\d+)(\u2013|-|,\s*)(\d+)\b");

            Match match = Regex.Match(str, string.Format(@"\b(\d+)([{0}]|,\s*)(\d+)([{0}]|,\s*)(\d+)\b", SpiceBase._dashes));
            if (match.Success)
            {
                int a = int.Parse(match.Groups[1].Value), b = int.Parse(match.Groups[3].Value), c = int.Parse(match.Groups[5].Value);
                if (((a + 1 == b) || !match.Groups[2].Value.Contains(",")) && ((b + 1 == c) || !match.Groups[4].Value.Contains(",")))
                { return NumberRange(str.Replace(match.Value, match.Result("$1\u2013$5"))); }
            }

            match = Regex.Match(str, @",\s*");
            return match.Success ? str.Substring(0, match.Index + match.Length) + NumberRange(str.Substring(match.Index + match.Length)) : str;
        }
        public static Dictionary<string, string> FractionstoSpelled()
        {
            return Numbering._SpelledCommonFractions;
        }

        public static Dictionary<string, string> HyphenCommonFractions()
        {
            return Numbering._HyphenCommonFractions;
        }

        public static Dictionary<string, string> NormalFractions()
        {
            return Numbering._FractiontoInline;
        }

        public static Dictionary<string, string> GreekWords()
        {
            return Numbering._Greekwords;
        }

        public static Dictionary<string, string> CroresSpelled()
        {
            return Numbering._SpelledCrores;
        }

        public static Dictionary<int, string> NumbersCircled() //204947 [Spirit: 23165]
        {
            Dictionary<int, string> cno = new Dictionary<int, string>();
            cno = Numbering._CircledNumbers;

            return cno;
        }
    }
    [DataContract(Name = "Component", Namespace = "http://www.xed.spi-global.com/Spice3G")]
    public class ComponentsCount
    {
        [DataMember(Name = "JBID")]
        string _jbid = null;

        [DataMember(Name = "ACID")]
        string _acid = null;

        [DataMember(Name = "Display")]
        string _disp = null;

        [DataMember(Name = "Category")]
        string _category = "--";

        public string Category
        {
            set { this._category = value; }
        }

        [DataMember(Name = "Client")]
        string _client = null;

        [DataMember(Name = "Profile")]
        string _profile = null;

        [DataMember(Name = "User")]
        string _user = null;

        [DataMember(Name = "Count")]
        Dictionary<string, long> _count = null;

        public ComponentsCount(string jbid, string display, string acid, string client, string profile, string userType)
        {
            //this._jbid = (string.IsNullOrWhiteSpace(alias) || string.Compare(alias, jbid, true) == 0 || jbid.StartsWith(string.Concat(alias, "_"), StringComparison.CurrentCultureIgnoreCase)) ? jbid : string.Concat(jbid, "/", alias);
            this._jbid = jbid;
            this._acid = acid;
            this._disp = display;
            this._client = client;
            this._profile = userType; // profile;
            // this._user = string.Format("{0} @ {1}", Miscellaneous.UserName(), Miscellaneous.MachineName());
            this._user = "";
            this._count = new Dictionary<string, long>();
        }

        public void AddCount(string item, int count)
        {
            if (this._count.ContainsKey(item))
                this._count[item] += count;
            else
                this._count.Add(item, count);
        }

        public void AddCount(string item, long count)
        {
            if (this._count.ContainsKey(item))
                this._count[item] += count;
            else
                this._count.Add(item, count);
        }

        public void AddCount(string item, double count)
        {
            this.AddCount(item, (long)Math.Round(count, MidpointRounding.AwayFromZero));
        }
    }

   
}
