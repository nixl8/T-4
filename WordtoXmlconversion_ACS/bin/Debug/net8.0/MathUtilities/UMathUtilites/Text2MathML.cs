using System;
using System.Xml;
using System.Xml.Linq;
using System.Xml.XPath;
using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;
using System.Runtime.CompilerServices;

namespace WordtoXmlconversion.UMathUtilites
{
    public class Text2MathML
    {
        static string _alttext = null;

        static Dictionary<string, string> _doubleStruck = new Dictionary<string, string>
            {
                { "𝔸", "A" },
                { "𝔹", "B" },
                { "𝔻", "D" },
                { "𝔼", "E" },
                { "𝔽", "F" },
                { "𝔾", "G" },
                { "𝕀", "I" },
                { "𝕁", "J" },
                { "𝕂", "K" },
                { "𝕃", "L" },
                { "𝕄", "M" },
                { "𝕆", "O" },
                { "𝕊", "S" },
                { "𝕋", "T" },
                { "𝕌", "U" },
                { "𝕍", "V" },
                { "𝕎", "W" },
                { "𝕏", "X" },
                { "𝕐", "Y" },
                { "𝕒", "a" },
                { "𝕓", "b" },
                { "𝕔", "c" },
                { "𝕕", "d" },
                { "𝕖", "e" },
                { "𝕗", "f" },
                { "𝕘", "g" },
                { "𝕙", "h" },
                { "𝕚", "i" },
                { "𝕛", "j" },
                { "𝕜", "k" },
                { "𝕝", "l" },
                { "𝕞", "m" },
                { "𝕟", "n" },
                { "𝕠", "o" },
                { "𝕡", "p" },
                { "𝕢", "q" },
                { "𝕣", "r" },
                { "𝕤", "s" },
                { "𝕥", "t" },
                { "𝕦", "u" },
                { "𝕧", "v" },
                { "𝕨", "w" },
                { "𝕩", "x" },
                { "𝕪", "y" },
                { "𝕫", "z"}
            };
        
        public static XElement TryMakeMathML(XElement ele, XNamespace mml, bool retainDoubleStruck = false, bool checkTextElement = false)
        {
            try
            {
                Text2MathML._alttext = null;

                XElement math = new XElement(mml + "math", Text2MathML.MakeMathML(ele, mml, retainDoubleStruck, checkTextElement));
                if (!string.IsNullOrEmpty(Text2MathML._alttext)) math.Add(new XAttribute("alttext", Text2MathML._alttext));

                return math;
            }
            catch
            {
                return null;
            }
        }

        private static XElement MakeMathML(XElement element, XNamespace mml, bool retainDoubleStruck = false, bool checkTextElement = false)
        {
            XElement mrow = new XElement(mml + "mrow");

            if (element != null)
            {
                foreach (XNode node in element.Nodes())
                {
                    switch (node.NodeType)
                    {
                        case XmlNodeType.Text:
                            XText T1 = node as XText;
                            #region Redmine #: 241902
                            bool canProcess = true;
                            List<char> characters = T1.Value.ToCharArray().ToList();
                            if (checkTextElement && characters.Count > 1)
                            { CheckCorrectElement(T1, mml, ref mrow); canProcess = false; }
                            #endregion
                            if (canProcess)
                            {
                                if (retainDoubleStruck && characters.Count == 1) //Spirit #: 61345
                                {
                                    string value = string.Empty;
                                    if (_doubleStruck.TryGetValue(T1.Value, out value))
                                    { 
                                        mrow.Add(new XElement(mml + "mi", new XAttribute("mathvariant", "double-struck"), value)); 
                                    }
                                    else
                                    {
                                        mrow.Add(new XElement(mml + "mtext", node));
                                    }
                                }
                                else
                                {
                                    if (Regex.IsMatch(T1.Value, @"([0-9A-z]*)(\/)([0-9A-z]+)$", RegexOptions.IgnoreCase))
                                    {
                                        foreach (char c in T1.Value)
                                        {
                                            if (Regex.IsMatch(c.ToString(), "^([0-9])$"))
                                            {
                                                mrow.Add(new XElement(mml + "mn", c));
                                            }
                                            else if (Regex.IsMatch(c.ToString(), "^([A-z])$"))
                                            {
                                                mrow.Add(new XElement(mml + "mtext", c));
                                            }
                                            else if (Regex.IsMatch(c.ToString(), @"^(\/)$"))
                                            { mrow.Add(new XElement(mml + "mo", c)); }
                                        }
                                    }
                                    else { mrow.Add(new XElement(mml + "mtext", node)); }
                                }
                            }
                            break;

                        case XmlNodeType.Element:
                            {
                                XElement E0 = node as XElement;
                                string name = E0.Name.LocalName;

                                switch (name)
                                {
                                    case "monospace":
                                    case "sans-serif":
                                        mrow.Add(new XElement(mml + "mstyle", new XAttribute("mathvariant", name), Text2MathML.MakeMathML(E0, mml, retainDoubleStruck, checkTextElement)));
                                        break;

                                    case "outline":
                                        mrow.Add(new XElement(mml + "mstyle", new XAttribute("mathvariant", "double-struck"), Text2MathML.MakeMathML(E0, mml, retainDoubleStruck, checkTextElement)));
                                        break;

                                    case "roman":
                                        mrow.Add(new XElement(mml + "mtext", Text2MathML.MakeMathML(E0, mml, retainDoubleStruck, checkTextElement)));
                                        break;

                                    case "overline":
                                        mrow.Add(new XElement(mml + "mover", new XElement(mml + "mrow", Text2MathML.MakeMathML(E0, mml, retainDoubleStruck, checkTextElement)), new XElement(mml + "mo", new XAttribute("stretchy", "true"), new XText("\u0305"))));
                                        break;

                                    case "u":
                                    case "underline":
                                        mrow.Add(new XElement(mml + "munder", new XElement(mml + "mrow", Text2MathML.MakeMathML(E0, mml, retainDoubleStruck, checkTextElement)), new XElement(mml + "mo", new XAttribute("stretchy", "true"), new XText("\u0332"))));
                                        break;

                                    case "strike":
                                        mrow.Add(new XElement(mml + "menclose", new XAttribute("notation", "horizontalstrike"), new XElement(mml + "mrow", Text2MathML.MakeMathML(E0, mml, retainDoubleStruck, checkTextElement))));
                                        break;

                                    case "sup":
                                        mrow.Add(new XElement(mml + "msup", new XElement(mml + "mrow"), Text2MathML.MakeMathML(E0, mml, retainDoubleStruck, checkTextElement)));
                                        break;

                                    case "sub":
                                        mrow.Add(new XElement(mml + "msub", new XElement(mml + "mrow"), Text2MathML.MakeMathML(E0, mml, retainDoubleStruck, checkTextElement)));
                                        break;

                                    case "sc":
                                        mrow.Add(new XElement(mml + "mi", new XAttribute("mathsize", "small"),new XAttribute("mathvariant", "normal"), Text2MathML.MakeMathML(E0, mml, retainDoubleStruck, checkTextElement)));//redmine:114074 small-caps math style e402047
                                        break;

                                    case "font":
                                        {
                                            XAttribute attribute = E0.Attribute("name");
                                            if (attribute == null || string.IsNullOrWhiteSpace(attribute.Value))
                                                mrow.Add(Text2MathML.MakeMathML(E0, mml, retainDoubleStruck, checkTextElement));
                                            else
                                                mrow.Add(new XElement(mml + "mstyle", new XAttribute("fontfamily", attribute.Value), Text2MathML.MakeMathML(E0, mml, retainDoubleStruck, checkTextElement)));
                                        }
                                        break;

                                    case "bold":
                                    case "b":
                                        mrow.Add(new XElement(mml + "mstyle", new XAttribute("mathvariant", "bold"), Text2MathML.MakeMathML(E0, mml, retainDoubleStruck, checkTextElement)));
                                        break;


                                    case "italic":
                                    case "i":
                                        mrow.Add(new XElement(mml + "mstyle", new XAttribute("mathvariant", "italic"), Text2MathML.MakeMathML(E0, mml, retainDoubleStruck, checkTextElement)));
                                        break;

                                    case "emp":
                                        {
                                            XElement E1 = Text2MathML.MakeMathML(E0, mml, retainDoubleStruck, checkTextElement);

                                            XAttribute style = E0.Attribute("style");
                                            if (style != null)
                                            {
                                                if (style.Value == "italic") E1 = new XElement(mml + "mstyle", new XAttribute("mathvariant", "italic"), E1);
                                            }

                                            XAttribute weight = E0.Attribute("weight");
                                            if (weight != null)
                                            {
                                                if (weight.Value == "bold") E1 = new XElement(mml + "mstyle", new XAttribute("mathvariant", "bold"), E1);
                                            }

                                            XAttribute underline = E0.Attribute("underline");
                                            if (underline != null)
                                            {
                                                if (!string.IsNullOrEmpty(underline.Value)) E1 = new XElement(mml + "munder", new XElement(mml + "mrow", E1), new XElement(mml + "mo", new XAttribute("stretchy", "true"), new XText("\u0332")));
                                            }

                                            XAttribute strike = E0.Attribute("strike");
                                            if (strike != null)
                                            {
                                                if (!string.IsNullOrEmpty(strike.Value)) E1 = new XElement(mml + "menclose", new XAttribute("notation", "horizontalstrike"), new XElement(mml + "mrow", E1));
                                            }

                                            XAttribute font = E0.Attribute("font");
                                            if (font != null)
                                            {
                                                if (!string.IsNullOrEmpty(font.Value)) E1 = new XElement(mml + "mstyle", new XAttribute("fontfamily", font.Value), E1);
                                            }

                                            XAttribute variant = E0.Attribute("variant");
                                            if (variant != null)
                                            {
                                                if (variant.Value == "caps") throw new Exception("Un-handled element!");
                                                if (variant.Value == "small-caps") throw new Exception("Un-handled element!");
                                            }

                                            mrow.Add(E1);
                                        }
                                        break;

                                    case "color":
                                        {
                                            XAttribute attribute = E0.Attribute("code");
                                            if (attribute == null || string.IsNullOrWhiteSpace(attribute.Value))
                                                mrow.Add(Text2MathML.MakeMathML(E0, mml, retainDoubleStruck, checkTextElement));
                                            else
                                                mrow.Add(new XElement(mml + "mstyle", new XAttribute("mathcolor", string.Concat("#", attribute.Value)), Text2MathML.MakeMathML(E0, mml, retainDoubleStruck, checkTextElement)));
                                        }
                                        break;

                                    case "shading":
                                        {
                                            XAttribute attribute = E0.Attribute("fill");
                                            if (attribute == null || string.IsNullOrWhiteSpace(attribute.Value))
                                                mrow.Add(Text2MathML.MakeMathML(E0, mml, retainDoubleStruck, checkTextElement));
                                            else
                                                mrow.Add(new XElement(mml + "mstyle", new XAttribute("mathbackground", string.Concat("#", attribute.Value)), Text2MathML.MakeMathML(E0, mml, retainDoubleStruck, checkTextElement)));
                                        }
                                        break;

                                    case "Text2MathML":
                                    case "Spice3GMathML":
                                        mrow.Add(Text2MathML.MakeMathML(E0, mml, retainDoubleStruck, checkTextElement));
                                        break;

                                    case "math":
                                        XAttribute alttext = E0.Attribute("alttext");
                                        if (alttext != null) Text2MathML._alttext = alttext.Value;

                                        mrow.Add(new XElement(mml + "mrow", E0.Nodes()));
                                        break;

                                    case "tab":
                                        mrow.Add(new XElement(mml + "mspace", new XAttribute("width", "2em"))); //STAMS::474589
                                        break;

                                    case "Lucida-Calligraphy":
                                        mrow.Add(new XElement(mml + "mi", new XAttribute("mathvariant", "bold-script"), Text2MathML.MakeMathML(E0, mml, retainDoubleStruck, checkTextElement)));
                                        break;
                                    case "Script":
                                        mrow.Add(new XElement(mml + "mi", new XAttribute("mathvariant", "script"), Text2MathML.MakeMathML(E0, mml, retainDoubleStruck, checkTextElement)));
                                        break;

                                    case "span":
                                        {
                                            XAttribute style = E0.Attribute("style");
                                            if (style != null)
                                            {
                                                if (E0.Attributes().Count() == 1 || style.Value == "MTConvertedEquation")
                                                {
                                                    mrow.Add(Text2MathML.MakeMathML(E0, mml, retainDoubleStruck, checkTextElement));
                                                    break;
                                                }
                                            }
                                        }
                                        throw new Exception("Un-handled element!");

                                    default:
                                        throw new Exception("Un-handled element!");
                                }
                                break;
                            }

                        default:
                            mrow.Add(node);
                            break;
                    }
                }
            }

            return mrow;
        }

        public static void CheckCorrectElement(XText T1, XNamespace mml, ref XElement mrow) //Redmine #: 241902
        {
            foreach (char c in T1.Value)
            {
                if (Regex.IsMatch(c.ToString(), "^([0-9])$"))
                { mrow.Add(new XElement(mml + "mn", c)); }
                else if (Regex.IsMatch(c.ToString(), @"^(\/)$"))
                { mrow.Add(new XElement(mml + "mo", c)); }
                else
                {
                    mrow.Add(new XElement(mml + "mtext", c));
                }
            }
        }

    }
}
