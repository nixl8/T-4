using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;
using System.Xml;
using System.Xml.Linq;

namespace WordtoXmlconversion
{
    public class ExportXml_Common
    {

        public static bool IsEmptyElement(XNode node)
        {
            if (node != null)
            {
                if (node.NodeType == XmlNodeType.Element)
                {
                    XElement element = node as XElement;
                    if (element.IsEmpty) //  || (!element.HasElements && string.IsNullOrEmpty(element.Value))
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
                if (ExportXml_Common.IsEmptyElement(element) && (!element.HasAttributes || ignoreAttribute))
                {                    
                    element.ReplaceWith(element.Nodes());
                    ++occurrences;                   
                }
            }

            return occurrences;
        }
        public static int AttributeAdd(IEnumerable<XElement> elements, XAttribute attribute, bool update = false)//For the specified path.,if the attribute is null,the new attribute will be added,else the attribute will get updated.
        {
            int count = 0;
            foreach (XElement element in elements)
            {
                XAttribute att = element.Attributes().Where(a => a.Name == attribute.Name).FirstOrDefault();
                if (att == null)
                { element.Add(attribute); ++count; }
                else if (update)
                { att.Value = attribute.Value; ++count; }
            }
            return count;
        }
        public static int CleanSpace(IEnumerable<XElement> elements, ExportXml.Position position, bool delete, string trimText = @"[\s\u00A0\u2009]+", bool considerChildForTrim = false)
        {
            int occurrences = 0;

            foreach (XElement element in elements.Reverse())
            {
                switch (position)
                {
                    case ExportXml.Position.FrontOutside:
                        {
                            XNode node = element.PreviousNode;
                            if (node != null)
                            {
                                if (node.NodeType == XmlNodeType.Whitespace)
                                {
                                    node.Remove();
                                    ++occurrences;
                                }
                                else if (node.NodeType == XmlNodeType.Text)
                                {
                                    XText text = node as XText;
                                    if (String.IsNullOrEmpty(text.Value))
                                    {
                                        text.Remove();
                                        ++occurrences;
                                    }
                                    else
                                    {
                                        Match match = Regex.Match(text.Value, trimText + "$");
                                        if (match.Success)
                                        {
                                            if (text.Value == match.Value)
                                            { text.Remove(); }
                                            else
                                            { text.Value = text.Value.Substring(0, match.Index); }
                                            ++occurrences;
                                        }
                                    }
                                }
                            }
                        }
                        break;

                    case ExportXml.Position.FrontInside:
                        {
                            if (!ExportXml_Ext.CheckCharacterStyle(element)) //204947 [Spirit: 44184]                           
                            {
                                XNode N1 = element.FirstNode;
                                while (N1 != null)
                                {
                                    if (N1.NodeType == XmlNodeType.Whitespace)
                                    {
                                        if (!delete) element.AddBeforeSelf(N1);
                                        N1.Remove();
                                        ++occurrences;
                                    }
                                    else if (N1.NodeType == XmlNodeType.Text)
                                    {
                                        XText T1 = N1 as XText;
                                        if (String.IsNullOrEmpty(T1.Value))
                                        {
                                            T1.Remove();
                                            ++occurrences;
                                        }
                                        else
                                        {
                                            Match match = Regex.Match(T1.Value, "^" + trimText);
                                            if (match.Success)
                                            {
                                                if (!delete) element.AddBeforeSelf(new XText(match.Value));

                                                if (T1.Value == match.Value)
                                                {
                                                    T1.Remove();
                                                    ++occurrences;
                                                }
                                                else
                                                {
                                                    T1.Value = T1.Value.Substring(match.Length);
                                                    ++occurrences;
                                                    break;
                                                }
                                            }
                                            else
                                            {
                                                break;
                                            }
                                        }
                                    }
                                    else if (N1.NodeType == XmlNodeType.Element)
                                    {
                                        XElement E1 = N1 as XElement;
                                        if (E1.Name.LocalName == "INS")
                                        {
                                            N1 = E1.FirstNode;
                                            continue;
                                        }
                                        else if (E1.Name.LocalName == "DEL")
                                        {
                                            N1 = E1.NextNode;
                                            continue;
                                        }
                                        else if (E1.Name.LocalName == "tab")
                                        {
                                            N1 = E1.NextNode;
                                            if (!delete) { element.AddBeforeSelf(E1); }
                                            E1.Remove();
                                            continue;
                                        }
                                        else if (considerChildForTrim)
                                        {
                                            N1 = E1.FirstNode;
                                            continue;
                                        }
                                        break;
                                    }
                                    else
                                    {
                                        break;
                                    }

                                    N1 = element.FirstNode;
                                }
                            }
                        }
                        break;

                    case ExportXml.Position.BackInside:
                        {
                            if (!ExportXml_Ext.CheckCharacterStyle(element)) //204947 [Spirit: 44184]                            
                            {
                                XNode N1 = element.LastNode;
                                while (N1 != null)
                                {
                                    if (N1.NodeType == XmlNodeType.Whitespace)
                                    {
                                        if (!delete) element.AddAfterSelf(N1);

                                        N1.Remove();
                                        ++occurrences;
                                    }
                                    else if (N1.NodeType == XmlNodeType.Text)
                                    {
                                        XText T1 = N1 as XText;
                                        if (String.IsNullOrEmpty(T1.Value))
                                        {
                                            T1.Remove();
                                            ++occurrences;
                                        }
                                        else
                                        {
                                            Match match = Regex.Match(T1.Value, trimText + "$");
                                            if (match.Success)
                                            {
                                                if (!delete) element.AddAfterSelf(new XText(match.Value));

                                                if (T1.Value == match.Value)
                                                {
                                                    T1.Remove();
                                                    ++occurrences;
                                                }
                                                else
                                                {
                                                    T1.Value = T1.Value.Substring(0, match.Index);
                                                    ++occurrences;
                                                    break;
                                                }
                                            }
                                            else
                                            {
                                                break;
                                            }
                                        }
                                    }
                                    else if (N1.NodeType == XmlNodeType.Element)
                                    {
                                        XElement E1 = N1 as XElement;
                                        if (E1.Name.LocalName == "INS")
                                        {
                                            N1 = E1.LastNode;
                                            continue;
                                        }
                                        else if (E1.Name.LocalName == "DEL")
                                        {
                                            N1 = E1.PreviousNode;
                                            continue;
                                        }
                                        else if (E1.Name.LocalName == "tab")
                                        {
                                            N1 = E1.PreviousNode;
                                            if (!delete) { element.AddAfterSelf(E1); }
                                            E1.Remove();
                                            continue;
                                        }
                                        else if (considerChildForTrim)
                                        {
                                            N1 = E1.LastNode;
                                            continue;
                                        }
                                        break;
                                    }
                                    else
                                    {
                                        break;
                                    }

                                    N1 = element.LastNode;
                                }
                            }
                        }
                        break;

                    case ExportXml.Position.BackOutside:
                        {
                            XNode node = element.NextNode;
                            if (node != null)
                            {
                                if (node.NodeType == XmlNodeType.Whitespace)
                                {
                                    node.Remove();
                                    ++occurrences;
                                }
                                else if (node.NodeType == XmlNodeType.Text)
                                {
                                    XText text = node as XText;
                                    if (String.IsNullOrEmpty(text.Value))
                                    {
                                        text.Remove();
                                        ++occurrences;
                                    }
                                    else
                                    {
                                        Match match = Regex.Match(text.Value, "^" + trimText);
                                        if (match.Success)
                                        {
                                            if (text.Value == match.Value)
                                            { text.Remove(); }
                                            else
                                            { text.Value = text.Value.Substring(match.Length); }
                                            ++occurrences;
                                        }
                                    }
                                }
                            }
                        }
                        break;
                }
            }

            return occurrences;
        }

        public static bool IsSkipElement(XNode node)
        {
            if (node != null && node.NodeType == XmlNodeType.Element)
            {
                XElement element = node as XElement;
                if (element != null)
                {
                    if (element.Name.LocalName == "section")
                    {
                        if (element.FirstNode != null && ((System.Xml.Linq.XElement)element.FirstNode).Name.LocalName == "section-title" && !string.IsNullOrWhiteSpace(((System.Xml.Linq.XElement)element.FirstNode).Value) && Regex.IsMatch(((System.Xml.Linq.XElement)element.FirstNode).Value, @"(CRediT authorship contribution statement)", RegexOptions.IgnoreCase)) { return true; }
                    }
                    else if (element.Name.LocalName == "section-title")
                    {
                        if (!string.IsNullOrWhiteSpace(element.Value) && Regex.IsMatch(element.Value, @"(CRediT authorship contribution statement)", RegexOptions.IgnoreCase)) { return true; }
                    }
                    else if (element.Name.LocalName == "contributor-role") { return true; }
                }
            }
            return false;
        }

        public static int CleanSpace(XElement element, ExportXml.Position position, bool delete, string trimText = @"[\s\u00A0\u2009]+", bool considerChildForTrim = false)
        {
            int occurrences = 0;
            
                switch (position)
                {
                    case ExportXml.Position.FrontOutside:
                        {
                            XNode node = element.PreviousNode;
                            if (node != null)
                            {
                                if (node.NodeType == XmlNodeType.Whitespace)
                                {
                                    node.Remove();
                                    ++occurrences;
                                }
                                else if (node.NodeType == XmlNodeType.Text)
                                {
                                    XText text = node as XText;
                                    if (String.IsNullOrEmpty(text.Value))
                                    {
                                        text.Remove();
                                        ++occurrences;
                                    }
                                    else
                                    {
                                        Match match = Regex.Match(text.Value, trimText + "$");
                                        if (match.Success)
                                        {
                                            if (text.Value == match.Value)
                                            { text.Remove(); }
                                            else
                                            { text.Value = text.Value.Substring(0, match.Index); }
                                            ++occurrences;
                                        }
                                    }
                                }
                            }
                        }
                        break;

                    case ExportXml.Position.FrontInside:
                        {
                            if (!ExportXml_Ext.CheckCharacterStyle(element)) //204947 [Spirit: 44184]                           
                            {
                                XNode N1 = element.FirstNode;
                                while (N1 != null)
                                {
                                    if (N1.NodeType == XmlNodeType.Whitespace)
                                    {
                                        if (!delete) element.AddBeforeSelf(N1);
                                        N1.Remove();
                                        ++occurrences;
                                    }
                                    else if (N1.NodeType == XmlNodeType.Text)
                                    {
                                        XText T1 = N1 as XText;
                                        if (String.IsNullOrEmpty(T1.Value))
                                        {
                                            T1.Remove();
                                            ++occurrences;
                                        }
                                        else
                                        {
                                            Match match = Regex.Match(T1.Value, "^" + trimText);
                                            if (match.Success)
                                            {
                                                if (!delete) element.AddBeforeSelf(new XText(match.Value));

                                                if (T1.Value == match.Value)
                                                {
                                                    T1.Remove();
                                                    ++occurrences;
                                                }
                                                else
                                                {
                                                    T1.Value = T1.Value.Substring(match.Length);
                                                    ++occurrences;
                                                    break;
                                                }
                                            }
                                            else
                                            {
                                                break;
                                            }
                                        }
                                    }
                                    else if (N1.NodeType == XmlNodeType.Element)
                                    {
                                        XElement E1 = N1 as XElement;
                                        if (E1.Name.LocalName == "INS")
                                        {
                                            N1 = E1.FirstNode;
                                            continue;
                                        }
                                        else if (E1.Name.LocalName == "DEL")
                                        {
                                            N1 = E1.NextNode;
                                            continue;
                                        }
                                        else if (E1.Name.LocalName == "tab")
                                        {
                                            N1 = E1.NextNode;
                                            if (!delete) { element.AddBeforeSelf(E1); }
                                            E1.Remove();
                                            continue;
                                        }
                                        else if (considerChildForTrim)
                                        {
                                            N1 = E1.FirstNode;
                                            continue;
                                        }
                                        break;
                                    }
                                    else
                                    {
                                        break;
                                    }

                                    N1 = element.FirstNode;
                                }
                            }
                        }
                        break;

                    case ExportXml.Position.BackInside:
                        {
                            if (!ExportXml_Ext.CheckCharacterStyle(element)) //204947 [Spirit: 44184]                            
                            {
                                XNode N1 = element.LastNode;
                                while (N1 != null)
                                {
                                    if (N1.NodeType == XmlNodeType.Whitespace)
                                    {
                                        if (!delete) element.AddAfterSelf(N1);

                                        N1.Remove();
                                        ++occurrences;
                                    }
                                    else if (N1.NodeType == XmlNodeType.Text)
                                    {
                                        XText T1 = N1 as XText;
                                        if (String.IsNullOrEmpty(T1.Value))
                                        {
                                            T1.Remove();
                                            ++occurrences;
                                        }
                                        else
                                        {
                                            Match match = Regex.Match(T1.Value, trimText + "$");
                                            if (match.Success)
                                            {
                                                if (!delete) element.AddAfterSelf(new XText(match.Value));

                                                if (T1.Value == match.Value)
                                                {
                                                    T1.Remove();
                                                    ++occurrences;
                                                }
                                                else
                                                {
                                                    T1.Value = T1.Value.Substring(0, match.Index);
                                                    ++occurrences;
                                                    break;
                                                }
                                            }
                                            else
                                            {
                                                break;
                                            }
                                        }
                                    }
                                    else if (N1.NodeType == XmlNodeType.Element)
                                    {
                                        XElement E1 = N1 as XElement;
                                        if (E1.Name.LocalName == "INS")
                                        {
                                            N1 = E1.LastNode;
                                            continue;
                                        }
                                        else if (E1.Name.LocalName == "DEL")
                                        {
                                            N1 = E1.PreviousNode;
                                            continue;
                                        }
                                        else if (E1.Name.LocalName == "tab")
                                        {
                                            N1 = E1.PreviousNode;
                                            if (!delete) { element.AddAfterSelf(E1); }
                                            E1.Remove();
                                            continue;
                                        }
                                        else if (considerChildForTrim)
                                        {
                                            N1 = E1.LastNode;
                                            continue;
                                        }
                                        break;
                                    }
                                    else
                                    {
                                        break;
                                    }

                                    N1 = element.LastNode;
                                }
                            }
                        }
                        break;

                    case ExportXml.Position.BackOutside:
                        {
                            XNode node = element.NextNode;
                            if (node != null)
                            {
                                if (node.NodeType == XmlNodeType.Whitespace)
                                {
                                    node.Remove();
                                    ++occurrences;
                                }
                                else if (node.NodeType == XmlNodeType.Text)
                                {
                                    XText text = node as XText;
                                    if (String.IsNullOrEmpty(text.Value))
                                    {
                                        text.Remove();
                                        ++occurrences;
                                    }
                                    else
                                    {
                                        Match match = Regex.Match(text.Value, "^" + trimText);
                                        if (match.Success)
                                        {
                                            if (text.Value == match.Value)
                                            { text.Remove(); }
                                            else
                                            { text.Value = text.Value.Substring(match.Length); }
                                            ++occurrences;
                                        }
                                    }
                                }
                            }
                        }
                        break;
             
            }

            return occurrences;
        }

        public static int SwapIfOnlyChild(IEnumerable<XElement> elements)
        {
            int count = 0;
            foreach (XElement E1 in elements.Reverse())
            {
                if (E1.Nodes().Count() == 1)
                {
                    XElement E2 = E1.FirstNode as XElement;
                    XElement E3 = new XElement(E1.Name, E1.Attributes(), E2.Nodes());
                    XElement E4 = new XElement(E2.Name, E2.Attributes(), E3);
                    E1.ReplaceWith(E4);
                    ++count;
                }
            }
            return count;
        }

        public static string CleanCommentString(string arg, bool text)
        {
            arg = Regex.Replace(arg, "[\u0020\u00A0\u2002\u2003\u2004\u2005\u2006\u2007\u2008\u2009\u200A\u200B\u202F\u205F\u3000\uFEFF]+", " ");
            arg = Regex.Replace(arg, "[\u02D9]", ".");
            arg = Regex.Replace(arg, "[\u2500\u25AC]", "\u2013");
            arg = Regex.Replace(arg, "[\u2550\u3013]", "=");
            arg = Regex.Replace(arg, "[\u2630]", "\u2261");

            if (text) arg = WordtoXmlconversion.Strings.SimpleTxt2Xml(arg);

            return arg.Replace('-', '\u2010');
        }

        public static void ElementCoverBelow(XElement element, XElement by)
        {
            XElement temp = new XElement(by);
            temp.Add(element.Nodes());
            element.RemoveNodes();
            element.Add(temp);
        }

        public static int ElementMergeInlineBack(IEnumerable<XElement> elements, List<XName> allowedElements, bool bounded)
        {
            int count = 0;

            if (allowedElements == null) allowedElements = new List<XName>();

            foreach (XElement element in elements.Reverse())
            {
                XElement nextElementOfSameName = null;

                List<XNode> G1 = new List<XNode>();
                List<XNode> G2 = new List<XNode>();

                XNode N1 = element.NextNode;
                while (N1 != null)
                {
                    if (N1.NodeType == XmlNodeType.Element)
                    {
                        XElement E1 = N1 as XElement;
                        if (allowedElements.Contains(E1.Name))
                        {
                            if (G2.Count > 0)
                            {
                                G1.AddRange(G2);
                                G2.Clear();
                            }
                            G1.Add(N1);
                        }
                        else
                        {
                            if (E1.Name == element.Name) nextElementOfSameName = E1;
                            break;
                        }
                    }
                    else if (N1.NodeType == XmlNodeType.Text)
                    {
                        XText T1 = N1 as XText;
                        if (string.IsNullOrWhiteSpace(T1.Value))
                            G2.Add(N1);
                        else
                            break;
                    }
                    else
                    {
                        G2.Add(N1);
                        //G1.Add(N1);
                    }
                    N1 = N1.NextNode;
                }

                if (nextElementOfSameName != null)
                {
                    if (G2.Count > 0) G1.AddRange(G2);
                    if (G1.Count > 0)
                    {
                        element.Add(G1);
                        foreach (XNode N2 in G1.ToArray()) N2.Remove();
                    }

                    element.Add(nextElementOfSameName.Nodes());
                    nextElementOfSameName.Remove();
                }
                else if (!bounded)
                {
                    if (G2.Count > 0) G1.AddRange(G2);
                    if (G1.Count > 0)
                    {
                        element.Add(G1);
                        foreach (XNode N2 in G1.ToArray()) N2.Remove();
                    }
                }
            }

            return count;
        }

        public static int ElementMergeInlineFront(IEnumerable<XElement> elements, List<XName> allowedElements, bool bounded)
        {
            int count = 0;

            if (allowedElements == null) allowedElements = new List<XName>();

            foreach (XElement element in elements.ToList())
            {
                XElement nextElementOfSameName = null;

                List<XNode> G1 = new List<XNode>();
                List<XNode> G2 = new List<XNode>();

                XNode N1 = element.PreviousNode;
                while (N1 != null)
                {
                    if (N1.NodeType == XmlNodeType.Element)
                    {
                        XElement E1 = N1 as XElement;
                        if (allowedElements.Contains(E1.Name))
                        {
                            if (G2.Count > 0)
                            {
                                G1.AddRange(G2);
                                G2.Clear();
                            }
                            G1.Add(N1);
                        }
                        else
                        {
                            if (E1.Name == element.Name) nextElementOfSameName = E1;
                            break;
                        }
                    }
                    else if (N1.NodeType == XmlNodeType.Text)
                    {
                        XText T1 = N1 as XText;
                        if (string.IsNullOrWhiteSpace(T1.Value))
                            G2.Add(N1);
                        else
                            break;
                    }
                    else
                    {
                        G2.Add(N1);
                        //G1.Add(N1);
                    }
                    N1 = N1.PreviousNode;
                }

                if (nextElementOfSameName != null)
                {
                    if (G2.Count > 0) G1.AddRange(G2);
                    if (G1.Count > 0)
                    {
                        G1.Reverse();
                        element.AddFirst(G1);
                        foreach (XNode N2 in G1.ToArray()) N2.Remove();
                    }

                    element.AddFirst(nextElementOfSameName.Nodes());
                    nextElementOfSameName.Remove();
                }
                else if (!bounded)
                {
                    if (G2.Count > 0) G1.AddRange(G2);
                    if (G1.Count > 0)
                    {
                        G1.Reverse();
                        element.AddFirst(G1);
                        foreach (XNode N2 in G1.ToArray()) N2.Remove();
                    }
                }
            }

            return count;
        }

        public static void TrimStart(IEnumerable<XElement> elements, Regex regex)
        {
            if (elements != null)
            {
                foreach (XElement element in elements)
                {
                    ExportXml_Common.TrimStart(element, regex);
                }
            }
        }

        public static void TrimStart(XElement element, Regex regex)
        {
            if (element != null && regex != null)
            {
                Match match = regex.Match(element.Value);
                if (match.Success) ExportXml_Common.TrimStart(element, match.Length);
            }
        }

        public static void TrimStart(XElement element, int length)
        {
            foreach (XText text in element.DescendantNodes().OfType<XText>().Where(t => t.Parent.Name.LocalName != "DEL"))
            {
                if (length <= 0)
                {
                    return;
                }
                else if (string.IsNullOrEmpty(text.Value))
                { }
                else if (text.Value.Length <= length)
                {
                    length -= text.Value.Length;
                    text.Value = string.Empty;
                }
                else
                {
                    text.Value = text.Value.Substring(length);
                    return;
                }
            }
        }

        public static bool IsIdentical(XElement E1, XElement E2, List<XName> ignoreAttributes = null)
        {
            if (E1.Name == E2.Name)
            {
                if (ignoreAttributes == null) ignoreAttributes = new List<XName>();

                Dictionary<XName, string> attributes = new Dictionary<XName, string>();

                foreach (XAttribute attribute in E1.Attributes())
                {
                    if (ignoreAttributes.Contains(attribute.Name)) continue;

                    attributes.Add(attribute.Name, attribute.Value);
                }

                foreach (XAttribute attribute in E2.Attributes())
                {
                    if (ignoreAttributes.Contains(attribute.Name)) continue;

                    string value = string.Empty;
                    if (!attributes.TryGetValue(attribute.Name, out value)) return false;
                    else if (attribute.Value != value) return false;
                    attributes.Remove(attribute.Name);
                }

                return (attributes.Count == 0);
            }

            return false;
        }

        //public static void TakeDescendantAttribute(List<XElement> elements, XName descendant, List<XName> attributes, bool preserveAttributesInSource = false)
        public static void TakeDescendantAttribute(IEnumerable<XElement> elements, XName descendant, List<XName> attributes, bool preserveAttributesInSource = false)
        {
            foreach (XElement element in elements)
            {
                XElement node = element.Descendants(descendant).FirstOrDefault();
                if (node != null) CopyAttribute(element, node, attributes, preserveAttributesInSource);
            }
        }

        public static void CopyAttribute(XElement to, XElement from, List<XName> attributes, bool preserveAttributesInSource)
        {
            if (attributes == null)
            {
                foreach (XAttribute a1 in from.Attributes().ToList())
                {
                    XAttribute a2 = to.Attribute(a1.Name);
                    if (a2 == null)
                    { to.Add(a1); }
                    else
                    { a2.Value = a1.Value; }
                    if (!preserveAttributesInSource) a1.Remove();
                }
            }
            else
            {
                foreach (XName a0 in attributes)
                {
                    XAttribute a1 = from.Attribute(a0);
                    if (a1 != null)
                    {
                        XAttribute a2 = to.Attribute(a0);
                        if (a2 == null)
                        { to.Add(a1); }
                        else
                        { a2.Value = a1.Value; }
                        if (!preserveAttributesInSource) a1.Remove();
                    }
                }
            }
        }

        public static void TextReplace(XElement element, Regex oldChar, string newChar)
        {
            if (oldChar.IsMatch(element.Value))
            {
                foreach (XText text in element.DescendantNodes().OfType<XText>())
                {
                    text.Value = oldChar.Replace(text.Value, newChar);
                }
            }
        }

        public static void TextReplace(XElement element, string oldChar, string newChar, bool all)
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
                        node.Value = ExportXml_Common.ReplaceFirstInstance(node.Value, temp.Substring(ls, le), replace);

                        if (s >= ns) break;

                        first = false;
                    }

                    if (all) ExportXml_Common.TextReplace(element, oldChar, newChar, all);

                    return;
                }
            }

            //foreach (XText text in element.DescendantNodes().OfType<XText>())
            //{
            //    if (all)
            //    {
            //        while (text.Value.Contains(oldChar)) text.Value = this.ReplaceFirstInstance(text.Value, oldChar, newChar);
            //    }
            //    else 
            //    {
            //        if (text.Value.Contains(oldChar)) text.Value = this.ReplaceFirstInstance(text.Value, oldChar, newChar);
            //    }
            //}
        }

        public static string ReplaceFirstInstance(string source, string find, string replace)
        {
            int index = source.IndexOf(find);
            return index < 0 ? source : source.Substring(0, index) + replace + source.Substring(index + find.Length);
        }
        public static string GetNameValue(XElement element)
        {
            string name = string.Empty;
            foreach (XElement ele in element.Elements().Reverse())
            {
                if (ele.Value != null)
                {
                    string value = WordtoXmlconversion.Strings.CleanXElement(ele);
                    name += value + " ";
                }
            }
            return name;
        }

        #region 44222
        public static int CleanParentIfOnlyChild(IEnumerable<XElement> elements) 
        {
            int count = 0;
            foreach (XElement element in elements.Reverse())
            {
                XElement parent = element.Parent;
                if (parent != null)
                {
                    if (parent.Nodes().Count() == 1)
                    {
                        parent.ReplaceWith(parent.Nodes());
                        count++;                     
                    }
                }
            }
            return count;            
        }
        #endregion
    }
}
