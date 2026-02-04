using System;
using System.Collections.Generic;
using System.Data;
using System.IO;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Xml;
using System.Xml.Linq;
using System.Xml.XPath;

namespace WordtoXmlconversion.UMathUtilites
{
    public class MathML : CommonMath
    {
        public enum CleanType { XML, OMath, MathType, MML2OMath }

        protected const string _pseudo_script = "\u0022\u0027\u002A\u0060\u00AA\u00B0\u00B2\u00B3\u00B4\u00B9\u00BA\u2018\u2019\u201A\u201B\u201C\u201D\u201E\u201F\u2032\u2033\u2034\u2035\u2036\u2037\u2057";

        string _extra_math = "normal";
        public string ExtraMath
        {
            get { return this._extra_math; }
            set { this._extra_math = string.IsNullOrEmpty(value) ? null : value; }
        }

        string _function = "normal";
        public string Function
        {
            get { return this._function; }
            set { this._function = string.IsNullOrEmpty(value) ? null : value; }
        }

        string _greek = "normal";
        public string Greek
        {
            get { return this._greek; }
            set { this._greek = string.IsNullOrEmpty(value) ? null : value; }
        }

        string _lc_greek = "italic";
        public string LcGreek
        {
            get { return this._lc_greek; }
            set { this._lc_greek = string.IsNullOrEmpty(value) ? null : value; }
        }

        string _text = "normal";
        public string Text
        {
            get { return this._text; }
            set { this._text = string.IsNullOrEmpty(value) ? null : value; }
        }

        string _uc_greek = "normal";
        public string UcGreek
        {
            get { return this._uc_greek; }
            set { this._uc_greek = string.IsNullOrEmpty(value) ? null : value; }
        }

        string _user1 = "monospace";
        public string UserOne
        {
            get { return this._user1; }
            set { this._user1 = string.IsNullOrEmpty(value) ? null : value; }
        }

        string _user2 = "bold-italic";
        public string UserTwo
        {
            get { return this._user2; }
            set { this._user2 = string.IsNullOrEmpty(value) ? null : value; }
        }

        string _variable = "italic";
        public string Variable
        {
            get { return this._variable; }
            set { this._variable = string.IsNullOrEmpty(value) ? null : value; }
        }

        string _vector = "bold";
        public string Vector
        {
            get { return this._vector; }
            set { this._vector = string.IsNullOrEmpty(value) ? null : value; }
        }

        bool _mstyle_mathsize = false;
        public bool MStyleMathSize
        {
            get { return this._mstyle_mathsize; }
            set { this._mstyle_mathsize = value; }
        }

        bool _mstyle_displaystyle = false;
        public bool MStyleDisplayStyle
        {
            get { return this._mstyle_displaystyle; }
            set { this._mstyle_displaystyle = value; }
        }

        bool _mstyle_scriptlevel = false;
        public bool MStyleScriptLevel
        {
            get { return this._mstyle_scriptlevel; }
            set { this._mstyle_scriptlevel = value; }
        }

        bool _trigonometric_functions_in_mi = false;
        public bool TrigonometricFunctionsInMI
        {
            get { return this._trigonometric_functions_in_mi; }
            set { this._trigonometric_functions_in_mi = value; }
        }

        bool _need_mrow = false;
        public bool MandatoryMRow
        {
            get { return this._need_mrow; }
            set { this._need_mrow = value; }
        }

        // 29135
        bool _use_mfenced = true;
        public bool UseMFenced
        {
            get { return this._use_mfenced; }
            set { this._use_mfenced = value; }
        }

        //55786
        bool _retain_single_mfenced = false;
        public bool RetainSingleFenced
        {
            get { return this._retain_single_mfenced; }
            set { this._retain_single_mfenced = value; }
        }

        // 28957
        bool _no_separators_for_mfenced = false;
        public bool NoSeparatorsForMFenced
        {
            get { return this._no_separators_for_mfenced; }
            set { this._no_separators_for_mfenced = value; }
        }

        // 29185
        bool _use_mspace = true;
        public bool UseMSpace
        {
            get { return this._use_mspace; }
            set { this._use_mspace = value; }
        }

        bool _combine_mn = true;
        public bool CombineMN
        {
            get { return this._combine_mn; }
            set { this._combine_mn = value; }
        }

        bool _combine_mi = true;
        public bool CombineMI
        {
            get { return this._combine_mi; }
            set { this._combine_mi = value; }
        }

        bool _combine_mtext = true;
        public bool CombineMText
        {
            get { return this._combine_mtext; }
            set { this._combine_mtext = value; }
        }

        //50126
        bool _mi_as_mtext = true;
        public bool ChangeMiAsMtext
        {
            get { return this._mi_as_mtext; }
            set { this._mi_as_mtext = value; }
        }

        //50126
        bool _allow_asterisk = false;
        public bool AllowAsterisk
        {
            get { return this._allow_asterisk; }
            set { this._allow_asterisk = value; }
        }

        //55911
        bool _allow_fraktur = false;
        public bool AllowFraktur
        {
            get { return this._allow_fraktur; }
            set { this._allow_fraktur = value; }
        }

        bool _mmultiscripts = false;
        public bool MultiScripts
        {
            get { return this._mmultiscripts; }
            set { this._mmultiscripts = value; }
        }

        //50126
        bool _allow_harpoon = false;
        public bool AllowHarpoon
        {
            get { return this._allow_harpoon; }
            set { this._allow_harpoon = value; }
        }

        //55581
        bool _handl_mrow = false;
        public bool HandlMrow
        {
            get { return this._handl_mrow; }
            set { this._handl_mrow = value; }
        }

        bool _stretchy_mo_without_mfrac = true;
        public bool StretchyMo //204947 [Spirit: 52500]
        {
            get { return this._stretchy_mo_without_mfrac; }
            set { this._stretchy_mo_without_mfrac = value; }
        }

        bool _skip_stretchy_null = true;
        public bool StretchyFalse //204947 [Spirit: 52500]
        {
            get { return this._skip_stretchy_null; }
            set { this._skip_stretchy_null = value; }
        }

        bool _set_stretchy_false = false;
        public bool BracketStretchyFalse //104560
        {
            get { return this._set_stretchy_false; }
            set { this._set_stretchy_false = value; }
        }

        bool _mover_macron_accent = false; //Spirit #: 60439
        public bool MoverMacronAccent
        {
            get { return this._mover_macron_accent; }
            set { this._mover_macron_accent = value; }
        }

        bool _macron_accent_under = false; //Spirit #: 51742
        public bool MacronAccentUnder
        {
            get { return this._macron_accent_under; }
            set { this._macron_accent_under = value; }
        }

        // 29766
        Dictionary<string, string> _preferred_accent = new Dictionary<string, string>
            {
                // { "\u00AF", "\u0305" },      Spirit :: 17515
                { "\u005E", "\u0302" },
                { "\u02D9", "\u0307" },          // comes with false 
                { "-", "\u00AF" },
                { "\u2212", "\u00AF" }
            };
        public Dictionary<string, string> PreferredAccent
        {
            get { return this._preferred_accent; }
            set { this._preferred_accent = value; }
        }

        Dictionary<string, string> _preferred_accent_under = new Dictionary<string, string>
            {
                { "\u005E", "\u032D" },
                { "\u2212", "\u035F" }
            };
        public Dictionary<string, string> PreferredAccentUnder
        {
            get { return this._preferred_accent_under; }
            set { this._preferred_accent_under = value; }
        }

        // 30087 & 39793 (commented)
        Dictionary<string, string> _preferred_script_symbols = new Dictionary<string, string>
            {
                { "g", "\u210A" },
                //{ "H", "\u210B" },
                //{ "I", "\u2110" },
                //{ "L", "\u2112" },
	            { "l", "\u2113" },
                //{ "P", "\u2118" },
                //{ "R", "\u211B" },
                //{ "B", "\u212C" },
	            { "e", "\u212F" },
                //{ "E", "\u2130" },
                //{ "F", "\u2131" },
                //{ "M", "\u2133" },
	            { "o", "\u2134" }
            };

        public Dictionary<string, string> PreferredScriptSymbols
        {
            get { return this._preferred_script_symbols; }
            set { this._preferred_script_symbols = value; }
        }

        Dictionary<string, string> _preferred_open_symbols = new Dictionary<string, string>
            {
                { "C", "\u2102" },
                { "H", "\u210D" },
                { "N", "\u2115" },
                { "P", "\u2119" },
                { "Q", "\u211A" },
                { "R", "\u211D" },
                { "Z", "\u2124" }
            };

        public Dictionary<string, string> PreferredOpenSymbols
        {
            get { return this._preferred_open_symbols; }
            set { this._preferred_open_symbols = value; }
        }

        Dictionary<string, string> _preferred_symbols = new Dictionary<string, string>
            {
                { "\u007C", "\u2223" }
            };

        public Dictionary<string, string> PreferredSymbols
        {
            get { return this._preferred_symbols; }
            set { this._preferred_symbols = value; }
        }

        Dictionary<string, string> _preferred_double_struck = new Dictionary<string, string>();
        public Dictionary<string, string> PreferredDoubleStruck
        {
            get { return this._preferred_double_struck; }
            set { this._preferred_double_struck = value; }
        }

        Dictionary<string, string> _change_double_struck = new Dictionary<string, string>();
        public Dictionary<string, string> ChangeDoubleStruck
        {
            get { return this._change_double_struck; }
            set { this._change_double_struck = value; }
        }

        Dictionary<string, string> _combine_symbols = new Dictionary<string, string>
            {
                { "...", "\u2026" },
                { ":=", "\u2254" },
                { "=:", "\u2255" },
                { "\u00B7\u00B7\u00B7", "\u22EF" },
                { "\u22C5\u22C5\u22C5", "\u22EF" },
                { "\u007C\u007C", "\u2016" },
                { "\u007C\u007C\u007C", "\u2980" }
            };

        public Dictionary<string, string> CombineSymbols
        {
            get { return this._combine_symbols; }
            set { this._combine_symbols = value; }
        }

        // 31123
        bool _simplify = false;
        public bool SimplifyMathML
        {
            set { this._simplify = value; }
            get { return this._simplify; }
        }

        // 34053
        bool _retain_color = false;
        public bool RetainColor
        {
            set { this._retain_color = value; }
            get { return this._retain_color; }
        }

        bool _use_pre_post_in_fix = false;
        public bool UsePrefixPostfixInfixForOperators
        {
            set { this._use_pre_post_in_fix = value; }
            get { return this._use_pre_post_in_fix; }
        }

        bool _clean_accent = true;
        public bool CleanAccent
        {
            set { this._clean_accent = value; }
            get { return this._clean_accent; }
        }

        bool _no_emphasis_for_operators = false;
        public bool NoEmphasisForOperators
        {
            get { return this._no_emphasis_for_operators; }
            set { this._no_emphasis_for_operators = value; }
        }

        bool _avoid_movablelimits = false;
        public bool AvoidMovablelimits
        {
            get { return this._avoid_movablelimits; }
            set { this._avoid_movablelimits = value; }
        }

        string _change_under_sub = string.Empty;
        public string ChangeUnderToSub
        {
            get { return this._change_under_sub; }
            set { this._change_under_sub = string.IsNullOrEmpty(value) ? null : value; }
        }

        bool _mn_fenced_separators = false;
        public bool MnFencedSeparators
        {
            get { return this._mn_fenced_separators; }
            set { this._mn_fenced_separators = value; }
        }

        XNamespace _mml = "http://www.w3.org/1998/Math/MathML";
        //XNamespace _xlink = "http://www.w3.org/1999/xlink";
        XmlNamespaceManager _nsm = null;

        protected IEnumerable<DataRow> _dataRow = null;

        Dictionary<string, string> _commonFontFamilyToMathVariant = null;
        List<string> _fontsToRetain = null;

        //spirit 48352 
        bool _normal_asterisk_to_superscript = true;
        public bool AsteriskToSuperscript
        {
            get { return this._normal_asterisk_to_superscript; }
            set { this._normal_asterisk_to_superscript = value; }
        }

        bool skipsuperscriptforDegree = true;
        public bool NoSupscripttoDegree
        {
            get { return this.skipsuperscriptforDegree; }
            set { this.skipsuperscriptforDegree = value; }
        }

        bool _prime_as_superscript = true;

        public bool PrimeAsSuperScript
        {
            get { return this._prime_as_superscript; }
            set { this._prime_as_superscript = value; }
        }

        bool change_apostrophe_prime = false; //Redmine #: 215481

        public bool ChangeApostropheAsPrime
        {
            get { return this.change_apostrophe_prime; }
            set { this.change_apostrophe_prime = value; }
        }

        bool skipSuperscriptForPrime = false; //Redmine #: 96201
        public bool SkipSuperscriptForPrime
        {
            get { return this.skipSuperscriptForPrime; }
            set { this.skipSuperscriptForPrime = value; }
        }

        bool _change_slash_to_fraction = true; //spirit 46536
        public bool ChangeSlashToFraction
        {
            get { return this._change_slash_to_fraction; }
            set { this._change_slash_to_fraction = value; }
        }

        bool _fraction_within_mfence = true; //Spirit #: 75620
        public bool FractionWithinMFence
        {
            get { return this._fraction_within_mfence; }
            set { this._fraction_within_mfence = value; }
        }

        Dictionary<string, string> _preferred_euclid_math_script = new Dictionary<string, string>();  //spirit 61594
        public Dictionary<string, string> PreferredEuclidMathScript
        {
            get { return this._preferred_euclid_math_script; }
            set { this._preferred_euclid_math_script = value; }
        }

        Dictionary<string, string> _preferred_cambria_script = new Dictionary<string, string>();  //spirit 61594
        public Dictionary<string, string> PreferredCambriaScript
        {
            get { return this._preferred_cambria_script; }
            set { this._preferred_cambria_script = value; }
        }

        //spirit 60701 
        bool _avoid_subsup_symbol_mrow = false;
        public bool AvoidSubSupSymbolInMrow
        {
            get { return this._avoid_subsup_symbol_mrow; }
            set { this._avoid_subsup_symbol_mrow = value; }
        }

        bool _set_doublestruck_normal = false; //Spirit #: 65158
        public bool SetDoubleStruckAsNormal
        {
            get { return this._set_doublestruck_normal; }
            set { this._set_doublestruck_normal = value; }
        }

        bool _retain_Space = false; //Spirit #: 329268
        public bool RetainDotAfterSpaces
        {
            get { return this._retain_Space; }
            set { this._retain_Space = value; }
        }

        bool _retain_Dot_Space = false; //Spirit #:  509885
        public bool RetainDotAfterSpacesWiley
        {
            get { return this._retain_Dot_Space; }
            set { this._retain_Dot_Space = value; }
        }

        bool _isLucidaCalligraphyAsBold = false; //STAMPS #:502333
        public bool LucidaCalligraphyAsBold
        {
            get { return this._isLucidaCalligraphyAsBold; }
            set { this._isLucidaCalligraphyAsBold = value; }
        }

        bool _default_fenced_separators = false;
        public bool DefaultFencedSeparators
        {
            get { return this._default_fenced_separators; }
            set { this._default_fenced_separators = value; }
        }

        public MathML(XmlNamespaceManager nsmgr, Dictionary<string, string> FontFamilyToMathVariant, List<string> fontsToRetain)
        {
            this._nsm = nsmgr;

            this._commonFontFamilyToMathVariant = FontFamilyToMathVariant;
            this._fontsToRetain = fontsToRetain;

            if (this._commonFontFamilyToMathVariant == null) this._commonFontFamilyToMathVariant = new Dictionary<string, string>();
            if (this._fontsToRetain == null) this._fontsToRetain = new List<string>();
        }

        //public string CleanMML(XmlNode math, bool inner)
        //{
        //    if (math != null) return this.CleanMML(math.OuterXml, inner);
        //    return String.Empty;
        //}

        public string CleanMML(string math, bool inner, CleanType type)
        {
            if (!this.IsAuthenticated()) throw new Exception("Undefined Procedure!");

            if (!string.IsNullOrWhiteSpace(math))
            {
                XDocument doc = XDocument.Parse(math, LoadOptions.PreserveWhitespace);
                this.CleanMML(ref doc, type);
                return inner ? this.GetInnerXML(doc.Root) : this.GetOuterXML(doc.Root);
            }
            return String.Empty;
            //MnFencedSeparators
        }

        public void CleanMML(ref XDocument document, CleanType type, bool allowFunctionSpace = false)
        {
            //if (!this.IsAuthenticated()) throw new Exception("Undefined Procedure!");

            if (document == null) throw new Exception("Null or empty math!");
            //if (root.Name.LocalName != "math") throw new Exception("Not a valid MathML content!");
            //ACP commented below line
            //if (Regex.IsMatch(document.Root.Value, "\uFFFD")) throw new Exception("MathType junk (\uFFFD) present!");

            #region mml:merror
            {
                foreach (XElement element in document.XPathSelectElements("//mml:merror", this._nsm).Reverse())
                {
                    Match match = Regex.Match(element.Value, @"^Unknown character \(0x[0-9A-F]{1,5}\) from ""(.+?)"" \(0x([0-9A-F]{1,5})\)$");
                    if (match.Success)
                    {
                        bool replace = true;

                        #region 43912
                        try
                        {
                            int val = Convert.ToInt32(string.Format("0x{0}", match.Groups[2].Value), 16);
                            switch (match.Groups[1].Value)
                            {
                                case "Euclid Math One":
                                    if (48 <= val && val <= 57)         // 0-9
                                    { }
                                    else if (65 <= val && val <= 90)    // A-Z
                                    { }
                                    else
                                    {
                                        replace = false;
                                    }
                                    break;

                                case "Euclid Math Two":
                                    if (65 <= val && val <= 90)         // A-Z
                                    { }
                                    else if (107 == val)                // k
                                    { }
                                    else
                                    {
                                        replace = false;
                                    }
                                    break;
                            }
                        }
                        catch
                        {
                            replace = false;
                        }
                        #endregion

                        if (replace)
                            element.ReplaceWith(new XElement(this._mml + "mi", new XAttribute("fontfamily", match.Groups[1].Value), WordtoXmlconversion.Strings.HtmlEntityDecode(string.Format("&#x{0};", match.Groups[2].Value))));
                    }
                }
            }
            #endregion

            #region break in oMath
            {
                int count = 0;

                do
                {
                    count = 0;

                    foreach (XElement element in document.XPathSelectElements("//mml:*[@linebreak='newline']", this._nsm).Reverse())
                    {
                        XElement parent = element.Parent;
                        if (parent != null)
                        {
                            XName name = element.Name;

                            XElement mtable = new XElement(this._mml + "mtable", new XAttribute("groupalign", "{right left}"));
                            XElement mtd = null;
                            bool alignGroupUsed = false;

                            foreach (XNode N1 in parent.Nodes().Reverse())
                            {
                                if (mtd == null)
                                    mtd = new XElement(this._mml + "mtd");

                                bool lineBreak = false;
                                bool alignGroup = false;

                                if (N1.NodeType == XmlNodeType.Element)
                                {
                                    XElement E1 = N1 as XElement;

                                    if (name.Equals(E1.Name))
                                    {
                                        XAttribute A1 = E1.Attribute("linebreak");
                                        if (A1 != null && A1.Value.Equals("newline"))
                                        {
                                            A1.Remove();
                                            lineBreak = true;
                                        }

                                        XAttribute A2 = E1.Attribute("maligngroup");
                                        if (A2 != null && A2.Value.Equals("true"))
                                        {
                                            A2.Remove();
                                            alignGroup = alignGroupUsed = true;
                                        }
                                    }
                                }

                                mtd.AddFirst(N1);

                                if (alignGroup)
                                {
                                    mtd.AddFirst(new XElement(this._mml + "maligngroup"));
                                }

                                if (lineBreak)
                                {
                                    if (!alignGroupUsed) mtd.AddFirst(new XElement(this._mml + "maligngroup"));

                                    mtable.AddFirst(new XElement(this._mml + "mtr", mtd));

                                    mtd = null;
                                    alignGroupUsed = false;
                                }
                            }

                            if (mtd != null)
                            {
                                mtable.AddFirst(new XElement(this._mml + "mtr", mtd));
                                if (!alignGroupUsed) mtable.AddFirst(new XElement(this._mml + "maligngroup"));
                            }

                            parent.RemoveNodes();
                            parent.Add(mtable);

                            ++count;
                            break;
                        }
                    }
                }
                while (count > 0);
            }
            #endregion

            //change_apostrophe_prime
            #region Redmine #:215481
            if (change_apostrophe_prime)
            {
                foreach (XElement E1 in document.XPathSelectElements("//mml:mo", this._nsm).Reverse())
                {
                    if (Regex.IsMatch(E1.Value, @"[\u0027']"))
                    {
                        E1.Value = "\u2032";
                    }
                }
            }
            #endregion

            #region Redmine #:96201
            if (this.skipSuperscriptForPrime)
            {
                string _pseudoscript = @"\u002A|\u00B0|\u2032|\u2033|\u2034|\u2057";
                foreach (XElement E1 in document.XPathSelectElements("//mml:mo[ancestor::mml:msup]", this._nsm).Reverse())
                {
                    Match ps = Regex.Match(E1.Value, string.Format(@"^({0})+$", _pseudoscript));
                    if (ps.Success)
                    {
                        XElement E3 = E1.Parent;
                        while (E3 != null)
                        {
                            if (E3.Name.LocalName == "msup" && E3.Parent != null)
                            {
                                E3.ReplaceWith(E3.Nodes());
                                break;
                            }
                            E3 = E3.Parent;
                        }
                    }
                }
            }
            #endregion

            if (this._preferred_cambria_script.Count > 0 && this._preferred_euclid_math_script.Count > 0)
            {
                foreach (XElement E1 in document.XPathSelectElements("//mml:mi[@mathvariant='script']", this._nsm))
                {
                    string value = string.Empty;
                    if (this._preferred_cambria_script.TryGetValue(E1.Value, out value))
                    {
                        E1.Attribute("mathvariant").Remove();
                        E1.SetValue(value);
                    }
                }

                foreach (XElement E1 in document.XPathSelectElements("//mml:mstyle[@fontfamily='Euclid Math One']/mml:mi", this._nsm))
                {
                    string value = string.Empty;
                    if (this._preferred_euclid_math_script.TryGetValue(E1.Value, out value))
                    {
                        E1.SetValue(value);
                        E1.SetAttributeValue("mathvariant", "script");
                    }
                }
            }

            foreach (string attribute in new string[] { "displaystyle", "mathsize", "scriptlevel", "mathvariant", "fontfamily", "mathbackground", "mathcolor" })
            {
                foreach (XElement element in document.XPathSelectElements(string.Format("//mml:*[@{0}='']", attribute), this._nsm))
                { element.Attribute(attribute).Remove(); }
            }

            foreach (XElement element in document.XPathSelectElements("//mml:*[@mathsize and not(@mathvariant='normal')]", this._nsm))
            { element.Attribute("mathsize").Remove(); }

            if (!this._retain_color)
            {
                foreach (string attribute in new string[] { "mathbackground", "mathcolor" })
                {
                    foreach (XElement element in document.XPathSelectElements(string.Format("//mml:*[@{0}]", attribute), this._nsm))
                    { element.Attribute(attribute).Remove(); }
                }
            }

            foreach (string[] attribute in new string[][] { new string[] { "mathcolor", "#auto" }, new string[] { "mathcolor", "#000000" }, new string[] { "mathbackground", "#FFFFFF" }, new string[] { "mathbackground", "white" }, new string[] { "fontfamily", "(Font)" } })
            {
                foreach (XElement element in document.XPathSelectElements(string.Format("//mml:*[@{0}='{1}']", attribute[0], attribute[1]), this._nsm))
                { element.Attribute(attribute[0]).Remove(); }
            }

            //foreach (KeyValuePair<string, string> attribute in new Dictionary<string, string> { { "mathcolor", "#auto" }, { "mathcolor", "#000000" } })
            //{
            //    foreach (XElement element in document.XPathSelectElements(string.Format("//mml:*[@{0}='{1}']", attribute.Key, attribute.Value), this._nsm))
            //    { element.Attribute(attribute.Key).Remove(); }
            //}

            if (!this._mstyle_displaystyle)
            {
                foreach (XElement element in document.XPathSelectElements("//mml:mstyle[@displaystyle]", this._nsm))
                { element.Attribute("displaystyle").Remove(); }
            }

            if (!this._mstyle_mathsize)
            {
                foreach (XElement element in document.XPathSelectElements("//mml:mstyle[@mathsize]", this._nsm))
                { element.Attribute("mathsize").Remove(); }
            }

            if (!this._mstyle_scriptlevel)
            {
                foreach (XElement element in document.XPathSelectElements("//mml:mstyle[@scriptlevel]", this._nsm))
                { element.Attribute("scriptlevel").Remove(); }
            }

            foreach (XElement element in document.XPathSelectElements("//mml:mfenced[@open='']", this._nsm))
            { element.SetAttributeValue("open", "none"); }

            foreach (XElement element in document.XPathSelectElements("//mml:mfenced[@close='']", this._nsm))
            { element.SetAttributeValue("close", "none"); }

            foreach (XElement element in document.XPathSelectElements("//mml:mfenced[not(@open)]", this._nsm))
            { element.SetAttributeValue("open", "("); }

            foreach (XElement element in document.XPathSelectElements("//mml:mfenced[not(@close)]", this._nsm))
            { element.SetAttributeValue("close", ")"); }

            if (this._clean_accent)
                this.TryCleanAccent(ref document);

            foreach (XElement element in document.XPathSelectElements("//mml:mglyph[@alt]", this._nsm).Reverse())
            {
                XAttribute alt = element.Attribute("alt");
                if (alt == null || string.IsNullOrWhiteSpace(alt.Value)) continue;

                int value = alt.Value.StartsWith("x") ? Convert.ToInt32(alt.Value.Substring(1), 16) : Convert.ToInt32(alt.Value);

                XAttribute fontfamily = element.Attribute("fontfamily");
                if (fontfamily == null || string.IsNullOrWhiteSpace(fontfamily.Value))
                {
                    bool text = true;
                    XElement parent = element.Parent;
                    if (parent != null)
                    {
                        switch (parent.Name.LocalName)
                        {
                            case "mi":
                            case "mn":
                            case "mo":
                            case "mtext":
                                break;

                            default:
                                text = false;
                                break;
                        }
                    }

                    if (text)
                        element.ReplaceWith(new XText(Char.ConvertFromUtf32(value)));
                    else
                        element.ReplaceWith(new XElement(this._mml + "mtext", new XText(Char.ConvertFromUtf32(value))));
                }
                else
                {
                    element.ReplaceWith(new XElement(this._mml + "mtext", fontfamily, new XText(Char.ConvertFromUtf32(value))));
                }
            }

            foreach (XElement element in document.XPathSelectElements("//mml:*[@mathvariant='extra_math']", this._nsm))
            {
                element.SetAttributeValue("mathvariant", this._extra_math);
            }

            foreach (XElement element in document.XPathSelectElements("//mml:*[@mathvariant='function']", this._nsm))
            {
                element.SetAttributeValue("mathvariant", this._function);
            }

            foreach (XElement element in document.XPathSelectElements("//mml:*[@mathvariant='greek']", this._nsm))
            {
                element.SetAttributeValue("mathvariant", this._greek);
            }

            foreach (XElement element in document.XPathSelectElements("//mml:*[@mathvariant='lc_greek']", this._nsm))
            {
                element.SetAttributeValue("mathvariant", this._lc_greek);
            }

            foreach (XElement element in document.XPathSelectElements("//mml:*[@mathvariant='text']", this._nsm))
            {
                element.SetAttributeValue("mathvariant", this._text);
            }

            foreach (XElement element in document.XPathSelectElements("//mml:*[@mathvariant='uc_greek']", this._nsm))
            {
                element.SetAttributeValue("mathvariant", this._uc_greek);
            }

            foreach (XElement element in document.XPathSelectElements("//mml:*[@mathvariant='user1']", this._nsm))
            {
                element.SetAttributeValue("mathvariant", this._user1);
            }

            foreach (XElement element in document.XPathSelectElements("//mml:*[@mathvariant='user2']", this._nsm))
            {
                element.SetAttributeValue("mathvariant", this._user2);
            }

            foreach (XElement element in document.XPathSelectElements("//mml:*[@mathvariant='variable']", this._nsm))
            {
                element.SetAttributeValue("mathvariant", this._variable);
            }

            foreach (XElement element in document.XPathSelectElements("//mml:*[@mathvariant='vector']", this._nsm))
            {
                element.SetAttributeValue("mathvariant", this._vector);
            }

            foreach (XElement element in document.XPathSelectElements("//mml:*[@mathvariant='none']", this._nsm))
            {
                element.SetAttributeValue("mathvariant", null);
            }

            // 41183
            foreach (XElement element in document.XPathSelectElements("//mml:math[@alttext='oMath']//mml:mn[@mathvariant='bold-italic']", this._nsm))
            {
                element.SetAttributeValue("mathvariant", "bold");
            }

            // 28464 : set to false
            this.DissolveMStyle(ref document, "//mml:mstyle[@mathvariant]", false);

            this.RemoveFontFamily(ref document);

            //foreach (XElement element in document.XPathSelectElements("//mml:mi[text()='\u2061'] | //mml:mo[text()='\u2061'] | //mml:mn[text()='\u2061'] | //mml:mtext[text()='\u2061']", this._nsm))
            //{ element.ReplaceWith(new XElement(this._mml + "mrow")); }

            foreach (XElement element in document.XPathSelectElements("//mml:*[not(@mathvariant) and not(@fontfamily) and @fontstyle='italic' and @fontweight='bold']", this._nsm))
            {
                element.SetAttributeValue("mathvariant", "bold-italic");
                element.Attribute("fontstyle").Remove();
                element.Attribute("fontweight").Remove();
            }

            foreach (XElement element in document.XPathSelectElements("//mml:*[not(@mathvariant) and not(@fontfamily) and @fontstyle='italic']", this._nsm))
            {
                element.SetAttributeValue("mathvariant", "italic");
                element.Attribute("fontstyle").Remove();
            }

            foreach (XElement element in document.XPathSelectElements("//mml:*[not(@mathvariant) and not(@fontfamily) and @fontweight='bold']", this._nsm))
            {
                element.SetAttributeValue("mathvariant", this.IsItalicElement(element) ? "bold-italic" : "bold");
                element.Attribute("fontweight").Remove();
            }

            foreach (XElement element in document.XPathSelectElements("//mml:mi[not(@mathvariant) and not(@fontfamily)]", this._nsm))
            {
                element.SetAttributeValue("mathvariant", this.IsItalicElement(element) ? "italic" : "normal");
            }

            foreach (XElement element in document.XPathSelectElements("//mml:mn[not(@mathvariant)] | //mml:mo[not(@mathvariant)] | //mml:mtext[not(@mathvariant)]", this._nsm))
            {
                element.SetAttributeValue("mathvariant", "normal");
            }

            #region FontFamily & MathVariant
            this.CleanMStyleAndMRow(ref document);

            this.DissolveMStyle(ref document, "//mml:mstyle", false);

            #region STAMPS #: 502333
            if (_isLucidaCalligraphyAsBold)
            {
                foreach (XElement E1 in document.XPathSelectElements("//mml:*[@fontfamily='Lucida Calligraphy']", this._nsm).Reverse())
                {
                    XAttribute mvar = E1.Attribute("mathvariant");
                    if (mvar != null)
                    { if (mvar.Value != "bold") mvar.Value = "bold"; }
                    else
                    { E1.SetAttributeValue("mathvariant", "bold"); }
                }
            }
            #endregion

            this.FontFamilyAndMathVariant(ref document);

            foreach (string path in new string[] {
                "//mml:mtext[child::mml:mtext]",
                "//mml:mtext[child::mml:mi]",
                "//mml:mtext[child::mml:mn]",
                "//mml:mtext[child::mml:mo]",
                "//mml:mi[child::mml:mi]",
                "//mml:mn[child::mml:mn]",
                "//mml:mo[child::mml:mo]",
                "//mml:mtext[child::mml:msubsup or child::mml:msup or child::mml:msub or child::mml:munderover or child::mml:mover or child::mml:munder]",
                "//mml:mi[child::mml:msubsup or child::mml:msup or child::mml:msub or child::mml:munderover or child::mml:mover or child::mml:munder]",
                "//mml:mn[child::mml:msubsup or child::mml:msup or child::mml:msub or child::mml:munderover or child::mml:mover or child::mml:munder]",
                "//mml:mo[child::mml:msubsup or child::mml:msup or child::mml:msub or child::mml:munderover or child::mml:mover or child::mml:munder]",
                "//mml:mtext[not(text()) and node()]",
                "//mml:mi[not(text()) and node()]",
                "//mml:mn[not(text()) and node()]",
                "//mml:mo[not(text()) and node()]" })
            {
                foreach (XElement element in document.XPathSelectElements(path, this._nsm).Reverse())
                {
                    element.ReplaceWith(new XElement(this._mml + "mstyle", element.Attributes(), element.Nodes()));
                }
            }

            //foreach (string path in new string[] { 
            //    "//mml:math/mml:mtext | //mml:mstyle/mml:mtext | //mml:mtr/mml:mtext | //mml:mrow/mml:mtext", 
            //    "//mml:math/mml:mi | //mml:mstyle/mml:mi | //mml:mtr/mml:mi | //mml:mrow/mml:mi", 
            //    "//mml:math/mml:mn | //mml:mstyle/mml:mn | //mml:mtr/mml:mn | //mml:mrow/mml:mn" })
            //{
            //    foreach (XElement element in document.XPathSelectElements(path, this._nsm).Reverse())
            //    { this.CombineWithNext(element, new Regex(@"\.")); }
            //}

            this.CombineWithNext(ref document, "//mml:math/mml:mtext | //mml:mstyle/mml:mtext | //mml:mtr/mml:mtext | //mml:mtd/mml:mtext | //mml:mrow/mml:mtext");
            this.CombineWithNext(ref document, "//mml:math/mml:mi | //mml:mstyle/mml:mi | //mml:mtr/mml:mi | //mml:mtd/mml:mi | //mml:mrow/mml:mi");
            this.CombineWithNext(ref document, "//mml:math/mml:mn | //mml:mstyle/mml:mn | //mml:mtr/mml:mn | //mml:mtd/mml:mn | //mml:mrow/mml:mn", includeDot: true);

            //foreach (XElement element in document.XPathSelectElements("//mml:mstyle", this._nsm).Reverse())
            //{ this.DissolveMStyle(element); }

            //foreach (XElement element in document.XPathSelectElements("//mml:mstyle[not(@*)]", this._nsm).Reverse())
            //{ element.ReplaceWith(new XElement(this._mml + "mrow", element.Nodes())); }
            #endregion

            foreach (XElement element in document.XPathSelectElements("//mml:mfenced[(@open='none') and (@close='none')]", this._nsm).Reverse())
            {
                if (element.Nodes().Count() <= 1)
                { element.ReplaceWith(new XElement(this._mml + "mrow", element.Nodes())); }
            }

            this.RemoveFontFamily(ref document);

            if (!this._allow_asterisk) //Spirit #:52957
            {
                // 41051
                foreach (XElement ast in document.XPathSelectElements("//mml:math[@alttext='oMath']", this._nsm))
                {
                    this.ReplaceText(ast, '\u002A', '\u2217');
                }
            }

            if (this._allow_harpoon) //PG4586::Vinothini - Spirit#: 51402
            {
                foreach (XElement harpoon in document.XPathSelectElements("//mml:math[@alttext='oMath']", this._nsm))
                {
                    this.ReplaceText(harpoon, '\u20D1', '\u21C0');
                }
            }

            if (this._macron_accent_under)
            {
                foreach (XElement macron in document.XPathSelectElements("//mml:math[@alttext='oMath']//mml:munder", this._nsm)) //STAMP #: 425607 - Add the //mml:munder
                {
                    this.ReplaceText(macron, '\u005F', '\u00AF');
                }
                foreach (XElement E1 in document.XPathSelectElements("//mml:math[@alttext='oMath']//mml:munder[@accentunder='false']/mml:mo[text()='\u00AF']", this._nsm).Reverse())
                {
                    XElement mover = E1.Ancestors(this._mml + "munder").FirstOrDefault();
                    if (mover != null)
                    {
                        XAttribute A1 = mover.Attribute("accentunder");
                        if (A1 != null) { A1.Value = "true"; }
                    }
                }
            }
            //#region STAMS # 225114
            //if (!PrimeAsSuperScript)
            //{
            //    foreach (XElement E1 in document.XPathSelectElements("//mml:msup[child::*[contains(text(), '\u2032')]]", this._nsm).Reverse())//[child::mml:mo[text()='\u2032']]
            //    {
            //        E1.ReplaceWith(E1.Nodes());
            //    }
            //} 
            //#endregion
            this.CorrectElement(ref document);

            this.Split(ref document, "//mml:mo");

            //if (!this._combine_mtext) this.Split(ref document, "//mml:mtext");
            //if (!this._combine_mi) this.Split(ref document, "//mml:mi");
            //if (!this._combine_mn) this.Split(ref document, "//mml:mn");

            #region multi-scripts
            //foreach (XElement element in document.XPathSelectElements("//mml:msub/node()[position()=1][self::mml:mmultiscripts] | //mml:msup/node()[position()=1][self::mml:mmultiscripts] | //mml:msubsup/node()[position()=1][self::mml:mmultiscripts]", this._nsm).Reverse())
            //{
            //    XNode N1 = element.NextNode;
            //    if (N1 != null)
            //    {
            //        if (N1.NodeType == XmlNodeType.Element)
            //        {
            //            XElement sibling = N1 as XElement;
            //            XElement parent = element.Parent;

            //            if (element.Elements().Count() >= 2)
            //            {
            //                XNode N2 = element.FirstNode.NextNode;
            //                if (N2 != null)
            //                {
            //                    if (N2.NodeType == XmlNodeType.Element)
            //                    {
            //                        XElement child = N2 as XElement;
            //                        if (child.Name.LocalName == "mprescripts")
            //                        {
            //                            switch (parent.Elements().Count())
            //                            {
            //                                case 2:
            //                                    switch (element.Name.LocalName)
            //                                    {
            //                                        case "msub":
            //                                            child.AddBeforeSelf(sibling);
            //                                            child.AddBeforeSelf(this._mml + "none");
            //                                            element.ReplaceWith(element);
            //                                            break;

            //                                        case "msup":
            //                                            child.AddBeforeSelf(this._mml + "none");
            //                                            child.AddBeforeSelf(sibling);
            //                                            element.ReplaceWith(element);
            //                                            break;
            //                                    }
            //                                    break;

            //                                case 3:
            //                                    switch (element.Name.LocalName)
            //                                    {
            //                                        case "msubsup":
            //                                            child.AddBeforeSelf(sibling);
            //                                            child.AddBeforeSelf(sibling.NextNode);
            //                                            element.ReplaceWith(element);
            //                                            break;
            //                                    }
            //                                    break;
            //                            }
            //                        }
            //                    }
            //                }
            //            }
            //        }
            //    }
            //}

            //foreach (XElement element in document.XPathSelectElements("//mml:mmultiscripts", this._nsm).Reverse())
            //{
            //    if (element.Elements().Count() >= 2)
            //    {
            //        XElement E1 = element.Elements().FirstOrDefault();

            //        if (E1.Name.LocalName == "mprescripts")
            //        {
            //            XNode N2 = element.NextNode;
            //            if (N2 != null)
            //            {
            //                if (N2.NodeType == XmlNodeType.Element)
            //                {
            //                    XElement E2 = N2 as XElement;
            //                    switch (E2.Name.LocalName)
            //                    {
            //                        case "msub":
            //                            switch (E2.Elements().Count())
            //                            {
            //                                case 2:
            //                                    XElement childd = E2.Elements().FirstOrDefault();
            //                                    break;

            //                                case 1:
            //                                    break;
            //                            }
            //                            break;

            //                        case "msup":
            //                            break;

            //                        case "msubsup":
            //                            break;
            //                    }
            //                }
            //            }
            //        }
            //    }
            //}

            // 36327
            foreach (XElement element in document.XPathSelectElements("//mml:mmultiscripts", this._nsm).Reverse())
            {
                XNode FN = element.FirstNode;
                if (FN != null && FN.NodeType == XmlNodeType.Element)
                {
                    XElement FE = FN as XElement;
                    if (Regex.IsMatch(FE.Value, "^(" + MathML._stretchy_c + ")"))
                    {
                        if (this.DisolveMultiscripts(element, FN))
                            continue;
                    }
                }

                XElement mprescripts = element.Element(this._mml + "mprescripts");
                if (mprescripts == null) this.DisolveMultiscripts(element, FN);
            }
            #endregion

            #region simple mml:mtable
            foreach (XElement mtable in document.XPathSelectElements("//mml:mtable[count(child::node())=1]", this._nsm))
            {
                foreach (XElement mtr in mtable.Elements(this._mml + "mtr").Reverse())
                {
                    bool first = true;
                    foreach (XElement mtd in mtr.Elements(this._mml + "mtd").Reverse())
                    {
                        if (!first) mtd.AddAfterSelf(new XElement(this._mml + "mspace", new XAttribute("width", "0.5em")));
                        mtd.ReplaceWith(new XElement(this._mml + "mrow", mtd.Nodes()));
                        first = false;
                    }
                    mtr.ReplaceWith(new XElement(this._mml + "mrow", mtr.Nodes()));
                }
                mtable.ReplaceWith(new XElement(this._mml + "mrow", mtable.Nodes()));
            }
            #endregion

            #region Redmine #: 96201
            if (this.skipSuperscriptForPrime)
            {
                string _pseudoscript = @"\u002A|\u00B0|\u2032|\u2033|\u2034|\u2057";
                foreach (XElement E1 in document.XPathSelectElements("//mml:mo", this._nsm).Reverse())
                {
                    Match ps = Regex.Match(E1.Value, string.Format(@"^([{0}]+)$", _pseudoscript));
                    if (ps.Success)
                    {
                        XNode PN = E1.PreviousNode;
                        if (PN != null)
                        {
                            if (PN.NodeType == XmlNodeType.Element)
                            {
                                XElement PE = PN as XElement;
                                if (Regex.IsMatch(PE.Name.LocalName, "^(mover)$"))
                                {
                                    XNode N2 = PE.LastNode;
                                    if (N2 != null)
                                    {
                                        if (N2.NodeType == XmlNodeType.Element)
                                        {
                                            XElement E3 = N2 as XElement;
                                            if (E3.Name.LocalName == "mo")
                                            {
                                                XElement temp = new XElement(this._mml + "mrow");
                                                temp.Add(E3);
                                                temp.Add(E1);
                                                E1.Remove();
                                                E3.ReplaceWith(temp);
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

            #region Spirit #: 60439
            if (this._mover_macron_accent)
            {
                foreach (XElement E1 in document.XPathSelectElements("//mml:math[@alttext='oMath']//mml:mover[@accent='false']/mml:mo[text()='\u00AF']", this._nsm).Reverse())
                {
                    XElement mover = E1.Ancestors(this._mml + "mover").FirstOrDefault();
                    if (mover != null)
                    {
                        XAttribute A1 = mover.Attribute("accent");
                        if (A1 != null) { A1.Value = "true"; }
                    }
                }
            }
            #endregion

            #region stretchy
            foreach (XElement element in document.XPathSelectElements("//mml:mover[@accent='true']/mml:mo[not(@stretchy)] | //mml:munder[@accentunder='true']/mml:mo[not(@stretchy)]", this._nsm))
            {
                element.SetAttributeValue("stretchy", "true");
            }

            foreach (XElement element in document.XPathSelectElements("//mml:mo", this._nsm)) // [not(@stretchy)]
            {
                string ix = this.GetInnerXML(element);

                if (Regex.IsMatch(ix, "^(" + MathML._stretchy_p + ")$"))
                {
                    element.SetAttributeValue("stretchy", "true");
                }
                else if (Regex.IsMatch(ix, "^(" + MathML._prod_sum_int + ")$") || !MathML._stretchable.IsMatch(ix))
                {
                    element.SetAttributeValue("stretchy", null);
                }
            }
            #endregion

            int changes = 0;
            bool isSimplified = false;

            do
            {
                changes = 0;

                if (this._combine_mtext)
                    changes += this.CombineWithNext(ref document, "//mml:math/mml:mtext | //mml:mstyle/mml:mtext | //mml:mtr/mml:mtext | //mml:mtd/mml:mtext | //mml:mrow/mml:mtext", includeSpace: true);
                else
                    changes += this.Split(ref document, "//mml:mtext");

                if (this._combine_mi)
                    changes += this.CombineWithNext(ref document, "//mml:math/mml:mi | //mml:mstyle/mml:mi | //mml:mtr/mml:mi | //mml:mtd/mml:mi | //mml:mrow/mml:mi");
                else
                    changes += this.Split(ref document, "//mml:mi");

                if (this._combine_mn)
                    changes += this.CombineWithNext(ref document, "//mml:math/mml:mn | //mml:mstyle/mml:mn | //mml:mtr/mml:mn | //mml:mtd/mml:mn | //mml:mrow/mml:mn", includeDot: true);
                else
                    changes += this.Split(ref document, "//mml:mn");

                if (this._combine_symbols != null && this._combine_symbols.Count > 0)
                {
                    int l = this._combine_symbols.Select(k => k.Key.Length).Max();

                    foreach (XElement element in document.XPathSelectElements("//mml:math/mml:mo | //mml:mstyle/mml:mo | //mml:mtr/mml:mo | //mml:mtd/mml:mo | //mml:mrow/mml:mo", this._nsm).Reverse())
                    {
                        string symbol = element.Value;

                        Stack<XNode> nodes = new Stack<XNode>();

                        XNode NN = element.NextNode;

                        while (NN != null)
                        {
                            if (NN.NodeType != XmlNodeType.Element) break;

                            XElement NE = NN as XElement;
                            if (!NE.Name.Equals(element.Name)) break;

                            nodes.Push(NN);
                            if (nodes.Count >= l) break;

                            symbol = string.Concat(symbol, NE.Value);
                            string value = string.Empty;

                            if (this._combine_symbols.TryGetValue(symbol, out value))
                            {
                                element.SetValue(value);

                                while (nodes.Count > 0)
                                    nodes.Pop().Remove();

                                ++changes;
                                break;
                            }

                            NN = NN.NextNode;
                        }
                    }
                }

                foreach (XElement element in document.XPathSelectElements("//mml:math/mml:mo | //mml:mstyle/mml:mo | //mml:mtr/mml:mo | //mml:mtd/mml:mo | //mml:mrow/mml:mo", this._nsm).Reverse())
                {
                    bool del = false;

                    if (element.Value == "\u2061")
                    {
                        XNode PN = element.PreviousNode;
                        if (PN != null)
                        {
                            if (PN.NodeType == XmlNodeType.Element)
                            {
                                XElement PE = PN as XElement;
                                if (!Regex.IsMatch(PE.Name.LocalName, "^(mi|mn|mo|mtext|mrow|mstyle)$")) del = true;
                            }
                        }

                        XNode NN = element.NextNode;
                        if (NN != null)
                        {
                            if (NN.NodeType == XmlNodeType.Element)
                            {
                                XElement NE = NN as XElement;
                                if (!Regex.IsMatch(NE.Name.LocalName, "^(mi|mn|mo|mtext|mrow|mstyle)$")) del = true;
                            }
                        }
                    }

                    if (del)
                    {
                        element.Remove();
                        ++changes;
                    }
                    else if (!Regex.IsMatch(element.Value, "^(" + MathML._stretchy_p + "|" + MathML._trigonometry + ")$"))
                    {
                        bool canRemoveSpace = true;
                        if (_retain_Space && Regex.IsMatch(element.Value, @"^(\.)$")) //Stamps #: 329268
                        {
                            XNode NN = element.NextNode;
                            if (NN != null)
                            {
                                if (NN.NodeType == XmlNodeType.Element)
                                {
                                    XElement NE = NN as XElement;
                                    if(NE.Name.LocalName == "mspace")
                                    {
                                        XNode NN1 = NE.NextNode;
                                        if (NN1 == null)
                                        { canRemoveSpace = false; }
                                        else if (_retain_Dot_Space) //STAMPS#: 509885
                                        {
                                            XElement NE1 = NN1 as XElement;
                                            if (Regex.IsMatch(NE1.Name.LocalName, @"^(mn|mtext)$"))
                                            { canRemoveSpace = false; }
                                        }
                                    }
                                }
                            }
                        }
                        if (canRemoveSpace)
                        {
                            /* space before */
                            XNode PN = element.PreviousNode;
                            if (PN != null)
                            {
                                if (PN.NodeType == XmlNodeType.Element)
                                {
                                    XElement PE = PN as XElement;
                                    float val = this.MSpaceWidth(PE);
                                    if (val != float.PositiveInfinity)
                                    {
                                        if (val <= 0.25)
                                        {
                                            PN.Remove();
                                            ++changes;
                                        }
                                    }
                                }
                            }

                            /* space after */
                            XNode NN = element.NextNode;
                            if (NN != null)
                            {
                                if (NN.NodeType == XmlNodeType.Element)
                                {
                                    XElement NE = NN as XElement;
                                    float val = this.MSpaceWidth(NE);
                                    if (val != float.PositiveInfinity)
                                    {
                                        if (val <= 0.25)
                                        {
                                            NN.Remove();
                                            ++changes;
                                        }
                                    }
                                }
                            }
                        }
                    }

                    // <mml:mrow><mml:mn>0</mml:mn><mml:mo>.</mml:mo><mml:mn>5</mml:mn></mml:mrow>
                    if (element.Value == ".")
                    {
                        XNode PN = element.PreviousNode, NN = element.NextNode;
                        if (PN != null && NN != null)
                        {
                            if (PN.NodeType == XmlNodeType.Element && NN.NodeType == XmlNodeType.Element)
                            {
                                XElement PE = PN as XElement, NE = NN as XElement;
                                if (PE.Name.LocalName == "mn" && NE.Name.LocalName == "mn")
                                {
                                    if (this.CheckForIdenticalAttributes(PE, NE))
                                    {
                                        PE.Add(element.Nodes(), NE.Nodes());
                                        NE.Remove();
                                        element.Remove();
                                        ++changes;
                                    }
                                }
                            }
                        }
                    }
                }


                foreach (XElement element in document.XPathSelectElements("//mml:math/mml:msup | //mml:mstyle/mml:msup | //mml:mtd/mml:msup | //mml:mrow/mml:msup | //mml:math/mml:msub | //mml:mstyle/mml:msub | //mml:mtd/mml:msub | //mml:mrow/mml:msub", this._nsm).Reverse())
                {
                    XNode nSibling = element.NextNode;
                    if (nSibling != null)
                    {
                        if (nSibling.NodeType == XmlNodeType.Element)
                        {
                            XElement eSibling = nSibling as XElement;
                            if (eSibling.Name == element.Name)
                            {
                                XNode nFirstChildSibling = eSibling.FirstNode, nLastChildSibling = eSibling.LastNode;
                                if (nFirstChildSibling != null && nLastChildSibling != null)
                                {
                                    if (nFirstChildSibling.NodeType == XmlNodeType.Element && nLastChildSibling.NodeType == XmlNodeType.Element)
                                    {
                                        XElement eFirstChildSibling = nFirstChildSibling as XElement;
                                        if (Regex.IsMatch(eFirstChildSibling.Value, @"^[\s\u00A0\u2009]*$"))
                                        {
                                            XNode nLastChild = element.LastNode;
                                            if (nLastChild != null)
                                            {
                                                if (nLastChild.NodeType == XmlNodeType.Element)
                                                {
                                                    nLastChild.ReplaceWith(new XElement(this._mml + "mrow", nLastChild, nLastChildSibling));
                                                    nLastChildSibling.Remove();
                                                    nFirstChildSibling.Remove();
                                                    if (WordtoXmlconversion.XML_Utility.IsEmptyElement(eSibling)) eSibling.Remove();
                                                }
                                            }
                                        }
                                    }
                                }
                            }
                        }
                    }
                }

                foreach (XElement element in document.XPathSelectElements("//mml:math/mml:msubsup | //mml:mstyle/mml:msubsup | //mml:mtd/mml:msubsup | //mml:mrow/mml:msubsup | //mml:math/mml:msup | //mml:mstyle/mml:msup | //mml:mtd/mml:msup | //mml:mrow/mml:msup | //mml:math/mml:msub | //mml:mstyle/mml:msub | //mml:mtd/mml:msub | //mml:mrow/mml:msub", this._nsm).Reverse())
                {
                    XNode N1 = element.FirstNode;
                    if (N1 != null)
                    {
                        if (N1.NodeType == XmlNodeType.Element)
                        {
                            XElement E1 = N1 as XElement;

                            if (E1.Name.LocalName == "mo")
                            {
                                if (!isSimplified && Regex.IsMatch(E1.Value, "^(" + MathML._stretchy_p + ")$"))
                                {
                                    element.AddBeforeSelf(E1);
                                    E1.ReplaceWith(new XElement(this._mml + "mrow"));
                                    changes++;
                                    continue;
                                }
                            }
                            else if (E1.Name.LocalName == "mrow")
                            {
                                XNode N2 = E1.LastNode;
                                if (N2 != null)
                                {
                                    // XNode N3 = N2.PreviousNode;
                                    // <mml:mo stretchy="true">(</mml:mo><mml:msup><mml:mrow><mml:mi>x</mml:mi><mml:mo stretchy="true">)</mml:mo></mml:mrow><mml:mn>0.5</mml:mn></mml:msup>
                                    XNode N3 = N2;
                                    while (N3 != null)
                                    {
                                        if (N3.NodeType == XmlNodeType.Element)
                                        {
                                            XElement E3 = N3 as XElement;
                                            if (E3.Name.LocalName == "mo")
                                            {
                                                if (Regex.IsMatch(E3.Value, "^(" + MathML._stretchy_p + ")$")) break;
                                            }
                                        }
                                        N3 = N3.PreviousNode;
                                    }
                                    while (N3 != null)
                                    {
                                        XNode N4 = E1.FirstNode;
                                        element.AddBeforeSelf(N4);
                                        changes++;
                                        if (N4.Equals(N3))
                                        {
                                            N4.Remove();
                                            break;
                                        }
                                        N4.Remove();
                                    }
                                }
                            }
                        }
                    }
                }

                #region better mml:mrow & mml:mstyle

                changes += this.CleanMStyleAndMRow(ref document);

                // Only Child
                foreach (XElement element in document.XPathSelectElements("//mml:mrow", this._nsm).Reverse())
                {
                    switch (element.Nodes().Count())
                    {
                        case 0: break;

                        case 1:
                            if (element.FirstNode.NodeType != XmlNodeType.Text)
                            {
                                element.ReplaceWith(element.FirstNode);
                                changes++;
                            }
                            break;

                        default:
                            string od = this.CanFence(element.FirstNode);
                            string cd = this.CanFence(element.LastNode);

                            if ((od != string.Empty) && (cd != string.Empty))
                            {
                                XElement mrow = new XElement(this._mml + "mrow");
                                XNode node = element.FirstNode.NextNode;
                                while (node != element.LastNode)
                                {
                                    mrow.Add(node);
                                    node = node.NextNode;
                                }
                                XElement mfenced = new XElement(this._mml + "mfenced", new XAttribute("open", od), new XAttribute("close", cd), mrow);
                            }
                            else if (od != string.Empty)
                            {
                                XElement mrow = new XElement(this._mml + "mrow");
                                XNode node = element.FirstNode.NextNode;
                                while (node != null)
                                {
                                    mrow.Add(node);
                                    node = node.NextNode;
                                }
                                XElement mfenced = new XElement(this._mml + "mfenced", new XAttribute("open", od), new XAttribute("close", "none"), mrow);
                            }
                            else if (cd != string.Empty)
                            {
                                XElement mrow = new XElement(this._mml + "mrow");
                                XNode node = element.FirstNode;
                                while (node != element.LastNode)
                                {
                                    mrow.Add(node);
                                    node = node.NextNode;
                                }
                                XElement mfenced = new XElement(this._mml + "mfenced", new XAttribute("open", "none"), new XAttribute("close", cd), mrow);
                            }
                            break;
                    }
                }
                #endregion

                #region prime
                foreach (XElement E1 in document.XPathSelectElements("//mml:msub[child::mml:msup]", this._nsm).Reverse())
                {
                    List<XNode> C1 = E1.Nodes().ToList();
                    if (C1.Count == 2)
                    {
                        XNode O1 = C1[0];
                        XNode S1 = C1[1];
                        if ((O1.NodeType == XmlNodeType.Element) && (S1.NodeType == XmlNodeType.Element))
                        {
                            XElement O11 = O1 as XElement;
                            XElement S11 = S1 as XElement;
                            if (O11.Name.LocalName == "msup")
                            {
                                List<XNode> C2 = O11.Nodes().ToList();
                                if (C2.Count == 2)
                                {
                                    XNode O2 = C2[0];
                                    XNode S2 = C2[1];
                                    if ((O2.NodeType == XmlNodeType.Element) && (S2.NodeType == XmlNodeType.Element))
                                    {
                                        XElement O22 = O2 as XElement;
                                        XElement S22 = S2 as XElement;
                                        if (S22.Name.LocalName == "mo")
                                        {
                                            if (Regex.IsMatch(this.GetInnerXML(S22), @"^([\u2032\u2033\u2034]+)$"))
                                            {
                                                XElement E2 = new XElement(_mml + "msubsup");
                                                E2.Add(O22);
                                                E2.Add(S11);
                                                E2.Add(S22);
                                                E1.ReplaceWith(E2);
                                                ++changes;
                                            }
                                        }
                                    }
                                }
                            }
                        }
                    }
                }

                
                #endregion

                #region remove empty script
                foreach (XElement element in document.XPathSelectElements("//mml:msubsup | //mml:munderover", this._nsm).Reverse())
                {
                    bool over = element.Name.LocalName.Contains("over");
                    List<XElement> nodes = element.Elements().ToList();
                    if (nodes.Count == 3)
                    {
                        XElement op = nodes[0], sb = nodes[1], sp = nodes[2];
                        if (this.IsEmptyElement(sb))
                        {
                            element.ReplaceWith(new XElement(over ? this._mml + "mover" : this._mml + "msup", op, sp));
                            ++changes;
                        }
                        else if (this.IsEmptyElement(sp))
                        {
                            element.ReplaceWith(new XElement(over ? this._mml + "munder" : this._mml + "msub", op, sb));
                            ++changes;
                        }
                    }
                }

                foreach (XElement element in document.XPathSelectElements("//mml:msup | //mml:msub | //mml:mover | //mml:munder", this._nsm).Reverse())
                {
                    List<XElement> nodes = element.Elements().ToList();
                    if (nodes.Count == 2)
                    {
                        XElement op = nodes[0], sb = nodes[1];
                        if (this.IsEmptyElement(sb))
                        {
                            element.ReplaceWith(new XElement(this._mml + "mrow", op));
                            ++changes;
                        }
                        else if (Regex.IsMatch(element.Name.LocalName, "^(mover|munder)$"))
                        {
                            string accent = Regex.IsMatch(element.Name.LocalName, "^(mover)$") ? "accent" : "accentunder";
                            XAttribute attribute = element.Attribute(accent);
                            if (attribute == null)
                            {
                                XAttribute stretchy = sb.Attribute("stretchy");
                                if (stretchy != null && string.Equals(stretchy.Value, "true"))
                                {
                                    element.SetAttributeValue(accent, "true");
                                    ++changes;
                                }
                            }
                        }
                    }
                    else if (nodes.Count == 1)
                    {
                        element.ReplaceWith(new XElement(this._mml + "mrow", element.Nodes()));
                        ++changes;
                    }
                }

                // 35364 | //mml:munderover[not(@accent='true' or @accentunder='true')] | //mml:mover[not(@accent='true')] | //mml:munder[not(@accentunder='true')] msubsup updated by karups mrow empty skip200B

                foreach (XElement element in document.XPathSelectElements("//mml:msubsup | //mml:msup | //mml:msub", this._nsm).Reverse())
                {
                    XNode N1 = element.FirstNode;
                    if (N1 != null)
                    {
                        if (N1.NodeType == XmlNodeType.Element)
                        {
                            XElement E1 = N1 as XElement;
                            if (this.IsEmptyElement(E1))
                            {
                                //if (Regex.IsMatch(E1.Name.LocalName, "^(mrow)$"))
                                //{
                                //    break;
                                //}
                                XElement E2 = null;
                                XNode N2 = element.PreviousNode;
                                if (N2 != null)
                                {
                                    if (N2.NodeType == XmlNodeType.Element)
                                    {
                                        E2 = N2 as XElement;
                                    }
                                }
                                if (E2 == null)
                                {
                                    XElement E3 = element.Parent;
                                    while (E3 != null)
                                    {
                                        if (Regex.IsMatch(E3.Name.LocalName, "^(mrow|mstyle|msubsup|msup|msub)$"))
                                        {
                                            XElement E4 = E3.Parent;
                                            if (E4 != null)
                                            {
                                                if (Regex.IsMatch(E4.Name.LocalName, "^(math|mstyle|mtd|mrow)$"))
                                                {
                                                    N2 = E3.PreviousNode;
                                                    if (N2 != null)
                                                    {
                                                        if (N2.NodeType == XmlNodeType.Element)
                                                        {
                                                            E2 = N2 as XElement;
                                                            break;
                                                        }
                                                    }
                                                    else
                                                    {
                                                        E3 = E3.Parent;
                                                        continue;
                                                    }
                                                }
                                            }
                                        }
                                        break;
                                    }
                                }
                                if (E2 != null)
                                {
                                    // |msubsup|msub|msup
                                    if (!Regex.IsMatch(E2.Name.LocalName, "^(mo)$") || Regex.IsMatch(E2.Value, "^(" + MathML._trigonometry + "|" + MathML._prod_sum_int + ")$"))
                                    {
                                        E1.ReplaceWith(E2);
                                        E2.Remove();
                                        ++changes;
                                    }
                                    else if (isSimplified && Regex.IsMatch(E2.Value, @"^(\u007C|\u2016)$"))
                                    {
                                        E1.ReplaceWith(E2);
                                        E2.Remove();
                                        ++changes;
                                    }
                                }
                            }
                        }
                    }
                }
                #endregion

                #region 34554
                // 35364  | //mml:munderover[not(@accent='true' or @accentunder='true')] | //mml:mover[not(@accent='true')] | //mml:munder[not(@accentunder='true')]
                foreach (XElement element in document.XPathSelectElements(this._avoid_subsup_symbol_mrow ? "//mml:msup | //mml:msub" : "//mml:msubsup | //mml:msup | //mml:msub", this._nsm).Reverse())
                {
                    XElement first = element.Elements().FirstOrDefault();
                    if (first != null && first.Name.LocalName == "mrow")
                    {
                        List<XName> names = first.Elements().OfType<XElement>().Select(n => n.Name).ToList();
                        if (names.Count > 1)
                        {
                            names = names.Distinct().ToList();
                            if (names.Count > 1)
                            {
                                XElement mrow = new XElement(this._mml + "mrow");
                                XNode last = first.LastNode;
                                if (last != null)
                                {
                                    while (last.PreviousNode != null)
                                    {
                                        mrow.AddFirst(last.PreviousNode);
                                        last.PreviousNode.Remove();
                                    }
                                    mrow.Add(element);
                                    element.ReplaceWith(mrow);
                                    ++changes;
                                }
                            }
                        }
                    }
                }
                #endregion

                foreach (XElement element in document.XPathSelectElements("//mml:msubsup/*[2] | //mml:msubsup/*[3] | //mml:msup/*[2] | //mml:msub/*[2]", this._nsm).Reverse())
                {
                    switch (element.Name.LocalName)
                    {
                        case "mspace":
                            if (this.RemoveMSpace(element, 0.5f)) ++changes;
                            break;

                        case "mrow":
                            if (this.RemoveMSpace(element.Elements().FirstOrDefault(), 0.5f)) ++changes;
                            if (this.RemoveMSpace(element.Elements().LastOrDefault(), 0.5f)) ++changes;
                            break;
                    }
                }

                #region Spirit #: 56080, 48727 mmultiscripts
                if (this._mmultiscripts)
                {
                    foreach (XElement element in document.XPathSelectElements("//mml:mmultiscripts", this._nsm).Reverse()) //Spirit #:59219
                    {
                        XNode N1 = element.NextNode;
                        if (N1 != null)
                        {
                            if (N1.NodeType == XmlNodeType.Element)
                            {
                                XElement sibling = N1 as XElement;

                                if (element.Elements().Count() >= 2)
                                {
                                    XNode N2 = element.FirstNode.NextNode;
                                    if (N2 != null)
                                    {
                                        if (N2.NodeType == XmlNodeType.Element)
                                        {
                                            XElement child = N2 as XElement;
                                            if (child.Name.LocalName == "mprescripts")
                                            {
                                                switch (sibling.Elements().Count())
                                                {
                                                    case 2:
                                                        switch (sibling.Name.LocalName)
                                                        {
                                                            case "msub":
                                                                child.AddBeforeSelf(sibling.Nodes());
                                                                child.AddBeforeSelf(new XElement(this._mml + "none"));
                                                                sibling.Remove();
                                                                break;

                                                            case "msup":
                                                                child.AddBeforeSelf(new XElement(this._mml + "none"));
                                                                child.AddBeforeSelf(sibling.Nodes());
                                                                sibling.Remove();
                                                                break;
                                                        }
                                                        break;

                                                    case 3:
                                                        switch (sibling.Name.LocalName)
                                                        {
                                                            case "msubsup":
                                                                child.AddBeforeSelf(sibling.Nodes());
                                                                child.AddBeforeSelf(sibling.NextNode);
                                                                sibling.Remove();
                                                                break;
                                                        }
                                                        break;
                                                }
                                            }
                                        }
                                    }
                                }
                            }
                        }
                    }
                    foreach (XElement element in document.XPathSelectElements("//mml:mmultiscripts", this._nsm).Reverse())
                    {
                        XNode N1 = element.NextNode;
                        if (N1 != null)
                        {
                            if (N1.NodeType == XmlNodeType.Element)
                            {
                                XElement sibling = N1 as XElement;
                                XElement parent = element.Parent;

                                if (element.Elements().Count() >= 2)
                                {
                                    XNode N2 = element.FirstNode.NextNode;
                                    if (N2 != null)
                                    {
                                        if (N2.NodeType == XmlNodeType.Element)
                                        {
                                            XElement child = N2 as XElement;
                                            if (child.Name.LocalName == "mprescripts")
                                            {
                                                switch (parent.Elements().Count())
                                                {
                                                    case 2:
                                                        switch (parent.Name.LocalName)
                                                        {
                                                            case "msub":
                                                                child.AddBeforeSelf(sibling);
                                                                child.AddBeforeSelf(new XElement(this._mml + "none"));
                                                                parent.ReplaceWith(element);
                                                                break;

                                                            case "msup":
                                                                child.AddBeforeSelf(new XElement(this._mml + "none"));
                                                                child.AddBeforeSelf(sibling);
                                                                parent.ReplaceWith(element);
                                                                break;
                                                        }
                                                        break;

                                                    case 3:
                                                        switch (parent.Name.LocalName)
                                                        {
                                                            case "msubsup":
                                                                child.AddBeforeSelf(sibling);
                                                                child.AddBeforeSelf(sibling.NextNode);
                                                                parent.ReplaceWith(element);
                                                                break;
                                                        }
                                                        break;
                                                }
                                            }
                                        }
                                    }
                                }
                            }
                        }
                    }
                    foreach (XElement element in document.XPathSelectElements("//mml:mmultiscripts/mml:mrow", this._nsm).Reverse())
                    {
                        if (WordtoXmlconversion.XML_Utility.IsEmptyElement(element))
                        { element.ReplaceWith(new XElement(this._mml + "none")); }
                    }
                }
                #endregion

                #region better mml:mo
                foreach (XElement E1 in document.XPathSelectElements("//mml:mrow/mml:mo[text()='.' and not(@mathvariant)]", this._nsm).Reverse())
                {
                    XNode N1 = E1.NextNode;
                    while (N1 != null)
                    {
                        if (N1.NodeType != XmlNodeType.Element) break;
                        XElement E2 = N1 as XElement;
                        if (!Regex.IsMatch(this.GetInnerXML(E2), @"^[\.]+$")) break;
                        E1.Add(E2.Nodes());
                        E2.Remove();
                        N1 = E1.NextNode;
                        changes++;
                    }
                }

                // 40021 
                //foreach (XElement element in document.XPathSelectElements("//mml:mtext | //mml:mi | //mml:mn", this._nsm).Reverse())
                //{
                //    if (Regex.IsMatch(this.GetInnerXML(element), @"^([\p{P}\p{Sm}]+|" + MathML._trigonometry + @")$"))
                //    {
                //        element.ReplaceWith(new XElement(this._mml + "mo", element.Attributes(), element.Nodes()));
                //        changes++;
                //    }
                //}
                #endregion

                if (changes == 0 && !isSimplified)
                {
                    #region better mml:mfenced
                    foreach (XElement element in document.XPathSelectElements("//mml:mrow/mml:mo[1] | //mml:mstyle/mml:mo[1] | //mml:mtd/mml:mo[1] | //mml:math/mml:mo[1]", this._nsm).Reverse())
                    {
                        Stack<string> ops = new Stack<string>();
                        //Stack<string> cps = new Stack<string>();

                        Stack<XNode> ons = new Stack<XNode>();
                        //Stack<XNode> cns = new Stack<XNode>();

                        int seq = 0;

                        XNode node = element as XNode;

                        while (node != null)
                        {
                            string op = this.CanFence(node);

                            if (op != string.Empty)
                            {
                                ++seq;

                                if (Regex.IsMatch(op, "^(" + MathML._stretchy_o + ")$"))
                                {
                                    ops.Push(op);
                                    ons.Push(node);
                                }
                                else if (Regex.IsMatch(op, "^(" + MathML._stretchy_c + ")$"))
                                {
                                    //cps.Push(op);
                                    //cns.Push(node);

                                    if (ops.Count > 0)
                                    {
                                        string od = ops.Peek();
                                        string cd = string.Empty;

                                        if (this._stretchys.TryGetValue(od, out cd))
                                        {
                                            if (cd == op || seq == 2)
                                            {
                                                seq -= 2;

                                                if (MFenced(ons.Pop(), node, ops.Pop(), op))
                                                    ++changes;
                                            }
                                        }
                                    }
                                }
                            }

                            node = node.NextNode;
                        }

                        //while (ons.Count > 0 && cns.Count == ons.Count && ops.Count > 0 && cps.Count == ops.Count)
                        //{
                        //    if (MFenced(ons.Pop(), cns.Pop(), ops.Pop(), cps.Pop()))
                        //        ++changes;
                        //}
                    }

                    foreach (string bar in new string[] { "\u007C", "\u2016" })
                    {
                        foreach (XElement element in document.XPathSelectElements(string.Format("//mml:mrow/mml:mo[text()='{0}'] | //mml:mstyle/mml:mo[text()='{0}'] | //mml:mtd/mml:mo[text()='{0}'] | //mml:math/mml:mo[text()='{0}']", bar), this._nsm).Reverse())
                        {
                            XNode NN = element.NextNode;
                            if (NN != null && NN.NodeType == XmlNodeType.Element)
                            {
                                XElement NE = NN as XElement;

                                if (Regex.IsMatch(NE.Name.LocalName, "^(msubsup|msub|msup)$"))
                                {
                                    XElement FC = NE.Elements().FirstOrDefault();

                                    if (FC != null && FC.Name.LocalName == "mrow" && (string.IsNullOrEmpty(FC.Value) && !FC.HasElements))
                                    {
                                        string od = "none";
                                        Stack<XNode> nds = new Stack<XNode>();

                                        XNode PN = element.PreviousNode;

                                        while (PN != null)
                                        {
                                            if (PN.NodeType == XmlNodeType.Element)
                                            {
                                                XElement PE = PN as XElement;

                                                if (PE.Name.LocalName == "mo")
                                                {
                                                    if (PE.Value == bar)
                                                    {
                                                        od = bar;
                                                        PN.Remove();
                                                        break;
                                                    }
                                                    //else if (!Regex.IsMatch(PE.Value, @"[\p{L}\u2202\u2206\u2207\d]"))
                                                    //{
                                                    //    break;
                                                    //}
                                                }
                                            }

                                            nds.Push(PN);
                                            PN = PN.PreviousNode;
                                        }

                                        if (nds.Count > 0)
                                        {
                                            XElement mrow = new XElement(this._mml + "mrow");
                                            while (nds.Count > 0)
                                            {
                                                XNode tn = nds.Pop();
                                                mrow.Add(tn);
                                                tn.Remove();
                                            }

                                            XElement mfenced = new XElement(this._mml + "mfenced", new XAttribute("open", od), new XAttribute("close", bar), mrow);
                                            element.ReplaceWith(mfenced);

                                            ++changes;
                                        }
                                    }
                                }
                            }
                        }
                    }

                    foreach (XElement element in document.XPathSelectElements("//mml:mfenced[@open and @close and child::mml:mfenced[@open and @close and not(@separators)]]", this._nsm).Reverse())
                    {
                        if (element.Nodes().Count() == 1)
                        {
                            XElement mfenced = element.Element(this._mml + "mfenced");
                            if (mfenced != null)
                            {
                                string o1 = element.Attribute("open").Value, c1 = element.Attribute("close").Value;
                                string o2 = mfenced.Attribute("open").Value, c2 = mfenced.Attribute("close").Value;

                                if ((o1 == "none") && (c2 == "none"))
                                {
                                    element.SetAttributeValue("open", o2);
                                    mfenced.ReplaceWith(mfenced.Nodes());
                                    changes++;
                                }
                                else if ((c1 == "none") && (o2 == "none"))
                                {
                                    element.SetAttributeValue("close", c2);
                                    mfenced.ReplaceWith(mfenced.Nodes());
                                    changes++;
                                }
                            }
                        }
                    }
                    #endregion

                    #region mml:mfenced/@separators
                    foreach (XElement mfenced in document.XPathSelectElements("//mml:mfenced[@separators]", this._nsm).Reverse())
                    { if (mfenced.Nodes().Count() == 1) mfenced.Attribute("separators").Remove(); }

                    foreach (XElement mfenced in document.XPathSelectElements("//mml:mfenced[not(@separators)]", this._nsm).Reverse())
                    {
                        if (this._mn_fenced_separators && Regex.IsMatch(mfenced.Value, @"\b((\d+|[a-z])(,|;)(\d+|[a-z]))\b", RegexOptions.IgnoreCase)) { continue; } //Spirit #: 54601
                        if (mfenced.Nodes().Count() == 1)
                        {
                            XNode node = mfenced.FirstNode;
                            if (node.NodeType == XmlNodeType.Element)
                            {
                                XElement mrow = node as XElement;

                                if (mrow.Name.LocalName == "mrow")
                                {
                                    Stack<XElement> stack = new Stack<XElement>();
                                    List<string> separator = new List<string>();

                                    stack.Push(new XElement(this._mml + "mrow"));

                                    foreach (XNode N1 in mrow.Nodes())
                                    {
                                        if (N1.NodeType == XmlNodeType.Element)
                                        {
                                            XElement E1 = N1 as XElement;
                                            if (Regex.IsMatch(E1.Value, "^[;,|]$"))
                                            {
                                                separator.Add(E1.Value);
                                                stack.Push(new XElement(this._mml + "mrow"));
                                            }
                                            else if (E1.Name.LocalName == "mrow")
                                            {
                                                XElement peek = stack.Peek();
                                                peek.Add(E1.Nodes());
                                            }
                                            else
                                            {
                                                XElement peek = stack.Peek();
                                                peek.Add(N1);
                                            }
                                        }
                                        else
                                        {
                                            XElement peek = stack.Peek();
                                            peek.Add(N1);
                                        }
                                    }

                                    if (stack.Count > 1)
                                    {
                                        while (stack.Count > 0) mfenced.AddFirst(stack.Pop());
                                        mfenced.SetAttributeValue("separators", string.Join(string.Empty, separator));
                                        mrow.Remove();
                                        changes++;
                                    }
                                }
                            }
                        }

                        if (!_default_fenced_separators) //Text & XML upstream feedback report
                        {
                            XAttribute separators = mfenced.Attribute("separators");
                            if (separators == null) mfenced.SetAttributeValue("separators", ",");
                        }
                        else if (Regex.IsMatch(mfenced.Value, @"(,)", RegexOptions.IgnoreCase))
                        {
                            XAttribute separators = mfenced.Attribute("separators");
                            if (separators == null) mfenced.SetAttributeValue("separators", ",");
                        }
                    }
                    #endregion
                }

                if (!allowFunctionSpace)
                {
                    foreach (XElement element in document.XPathSelectElements("//mml:mi[text()='\u2061'] | //mml:mo[text()='\u2061'] | //mml:mn[text()='\u2061'] | //mml:mtext[text()='\u2061']", this._nsm).Reverse())
                    {
                        element.ReplaceWith(new XElement(this._mml + "mrow"));
                        ++changes;
                    }
                }

                if (changes == 0)
                {
                    foreach (string attribute in new string[] { "mathbackground", "mathcolor" })
                    {
                        foreach (XElement element in document.XPathSelectElements(string.Format("//mml:mstyle[@{0}]", attribute), this._nsm).Reverse())
                        {
                            if (this.DissolveMStyle(element, element.Attribute(attribute))) ++changes;
                        }

                        foreach (XElement element in document.XPathSelectElements(string.Format("//mml:*[@{0} and ancestor::node()[@{0}]]", attribute), this._nsm).Reverse())
                        {
                            XAttribute att1 = element.Attribute(attribute);
                            XElement parent = element.Parent;
                            if (parent.Name.LocalName == "mfenced") { continue; } //PG4586::Vinothini - Spirit #: 66144
                            while (parent != null)
                            {
                                XAttribute att2 = parent.Attribute(attribute);
                                if (att2 != null)
                                {
                                    if (att1.Value == att2.Value)
                                    {
                                        att1.Remove();
                                        ++changes;
                                    }
                                    break;
                                }
                                parent = parent.Parent;
                            }
                        }
                    }

                    if (changes > 0)
                    {
                        this.CleanMStyleAndMRow(ref document);
                    }
                }

                if (changes == 0 && !this._use_mspace)
                {
                    foreach (XElement mspace in document.XPathSelectElements("//mml:mspace", this._nsm).Reverse())
                    {
                        float width = this.MSpaceWidth(mspace);
                        if (width != float.PositiveInfinity)
                        {
                            string space = string.Empty;
                            if (CommonMath.TryGetSpaceString(width, out space))
                            {
                                mspace.ReplaceWith(new XElement(this._mml + "mtext", space));
                                ++changes;
                            }
                        }
                    }

                    this._use_mspace = true;
                }

                if (changes == 0 && this._simplify)
                {
                    // mfenced
                    if (!this._retain_single_mfenced)
                    {
                        foreach (XElement E1 in document.XPathSelectElements("//mml:math[@display='inline']//mml:mfenced[@open='none' or @close='none']", this._nsm).Reverse())
                        {
                            XAttribute open = E1.Attribute("open");
                            XAttribute clos = E1.Attribute("close");

                            XElement E2 = new XElement(this._mml + "mrow");

                            if (open != null && !open.Value.Equals("none"))
                                E2.Add(new XElement(this._mml + "mo", new XAttribute("stretchy", "true"), open.Value));

                            E2.Add(E1.Nodes());

                            if (clos != null && !clos.Value.Equals("none"))
                                E2.Add(new XElement(this._mml + "mo", new XAttribute("stretchy", "true"), clos.Value));

                            E1.ReplaceWith(E2);
                        }
                    }

                    // limit
                    foreach (XElement E1 in document.XPathSelectElements("//mml:math[@display='block']//mml:msubsup | //mml:math[@display='block']//mml:msub | //mml:math[@display='block']//mml:msup", this._nsm).Reverse())
                    {
                        XElement E2 = E1.Elements().FirstOrDefault();
                        if (E2 != null)
                        {
                            if (Regex.IsMatch(this.GetInnerXML(E2), @"^(" + MathML._prod_sum + @")$"))
                            {
                                XName name = null;
                                switch (E1.Name.LocalName)
                                {
                                    case "msubsup": name = this._mml + "munderover"; break;
                                    case "msub": name = this._mml + "munder"; break;
                                    case "msup": name = this._mml + "mover"; break;
                                }
                                if (name != null)
                                {
                                    E1.ReplaceWith(new XElement(name, E1.Attributes(), E1.Nodes()));
                                    ++changes;
                                }
                            }
                        }
                    }

                    foreach (XElement E1 in document.XPathSelectElements("//mml:munderover | //mml:munder | //mml:mover", this._nsm).Reverse())
                    {
                        XElement E2 = E1.Elements().FirstOrDefault();
                        if (E2 != null)
                        {
                            if (Regex.IsMatch(this.GetInnerXML(E2), @"^(" + MathML._int + @")$"))
                            {
                                XName name = null;
                                switch (E1.Name.LocalName)
                                {
                                    case "munderover": name = this._mml + "msubsup"; break;
                                    case "munder": name = this._mml + "msub"; break;
                                    case "mover": name = this._mml + "msup"; break;
                                }
                                if (name != null)
                                {
                                    E1.ReplaceWith(new XElement(name, E1.Attributes(), E1.Nodes()));
                                    ++changes;
                                }
                            }
                        }
                    }

                    // fraction
                    if (_fraction_within_mfence) //Spirit #: 75620 - updated by Vinothini
                    {
                        foreach (XElement E1 in document.XPathSelectElements("//mml:mfrac", this._nsm).Reverse())
                        {
                            {
                                XElement N = E1.Elements().FirstOrDefault();

                                if (this.CanRemoveFence(N))
                                {
                                    N.ReplaceWith(N.Nodes());
                                    ++changes;
                                }
                            }

                            {
                                XElement D = E1.Elements().Last();

                                if (this.CanRemoveFence(D))
                                {
                                    D.ReplaceWith(D.Nodes());
                                    ++changes;
                                }
                            }
                        }
                    }

                    foreach (XElement E1 in document.XPathSelectElements("//mml:math[@display='inline']//mml:mfrac", this._nsm).Reverse())
                    {
                        if (this.DisolveFrac(E1))
                            ++changes;
                    }

                    if (this._change_slash_to_fraction) //spirit 46536
                    {
                        foreach (XElement E1 in document.XPathSelectElements("//mml:math[@display='block']/mml:mo[text()='/' and not(ancestor::mml:mfrac)] | //mml:math[@display='block']//mml:mrow/mml:mo[text()='/' and not(ancestor::mml:mfrac)] | //mml:math[@display='block']//mml:mtd/mml:mo[text()='/' and not(ancestor::mml:mfrac)] | //mml:math[@display='block']//mml:mstyle/mml:mo[text()='/' and not(ancestor::mml:mfrac)]", this._nsm).Reverse())
                        {
                            if (this.MakeFrac(E1))
                                ++changes;
                        }
                    }

                    do
                    {
                        XElement E1 = document.XPathSelectElement("//mml:mfrac//mml:mfrac", this._nsm);
                        if (E1 == null) break;

                        if (this.DisolveFrac(E1))
                            ++changes;
                    }
                    while (true);

                    // 	36554 - fraction
                    foreach (XElement E1 in document.XPathSelectElements("//mml:math[@display='inline']//mml:munderover[not(@accent='true' or @accentunder='true')] | //mml:math[@display='inline']//mml:mover[not(@accent='true')] | //mml:math[@display='inline']//mml:munder[not(@accentunder='true')] | //mml:mfrac//mml:munderover[not(@accent='true' or @accentunder='true')] | //mml:mfrac//mml:mover[not(@accent='true')] | //mml:mfrac//mml:munder[not(@accentunder='true')] | //mml:munderover[not(@accent='true' or @accentunder='true')]//mml:munderover[not(@accent='true' or @accentunder='true')] | //mml:munderover[not(@accent='true' or @accentunder='true')]//mml:mover[not(@accent='true')] | //mml:munderover[not(@accent='true' or @accentunder='true')]//mml:munder[not(@accentunder='true')] | //mml:mover[not(@accent='true')]//mml:munderover[not(@accent='true' or @accentunder='true')] | //mml:mover[not(@accent='true')]//mml:mover[not(@accent='true')] | //mml:mover[not(@accent='true')]//mml:munder[not(@accentunder='true')] | //mml:munder[not(@accentunder='true')]//mml:munderover[not(@accent='true' or @accentunder='true')] | //mml:munder[not(@accentunder='true')]//mml:mover[not(@accent='true')] | //mml:munder[not(@accentunder='true')]//mml:munder[not(@accentunder='true')]", this._nsm).Reverse())
                    {
                        XElement E2 = E1.Elements().FirstOrDefault();
                        if (E2 != null)
                        {
                            if (Regex.IsMatch(this.GetInnerXML(E2), @"^(" + MathML._prod_sum_int + @")$"))
                            {
                                XName name = null;
                                switch (E1.Name.LocalName)
                                {
                                    case "munderover": name = this._mml + "msubsup"; break;
                                    case "munder": name = this._mml + "msub"; break;
                                    case "mover": name = this._mml + "msup"; break;
                                }
                                if (name != null)
                                {
                                    E1.ReplaceWith(new XElement(name, E1.Attributes(), E1.Nodes()));
                                    ++changes;
                                }
                            }
                        }
                    }

                    // Ellipsis
                    foreach (XElement E1 in document.XPathSelectElements("//mml:mo[text()='\u2026' or text()='\u22EF']", this._nsm).Reverse())
                    {
                        XNode PN = E1.PreviousNode;
                        if (PN != null && PN.NodeType == XmlNodeType.Element)
                        {
                            XElement PE = PN as XElement;
                            if (PE.Name.LocalName == "mo")
                            {
                                bool mid = string.Equals(E1.Value, "\u22EF");

                                if (Regex.IsMatch(PE.Value, @"[\u2026\.,;]$"))
                                {
                                    if (mid) E1.Value = "\u2026";
                                }
                                else
                                {
                                    if (!mid) E1.Value = "\u22EF";
                                }
                            }
                        }
                    }

                    this._simplify = false;
                    isSimplified = true;
                }
            }
            while (changes > 0);

            #region Spirit #: 51617 & 50614
            if (!string.IsNullOrEmpty(this._change_under_sub))
            {
                foreach (XElement E1 in document.XPathSelectElements("//mml:munderover | //mml:munder | //mml:mover", this._nsm).Reverse())
                {
                    XElement E2 = E1.Elements().FirstOrDefault();
                    if (E2 != null)
                    {
                        if (Regex.IsMatch(this.GetInnerXML(E2), @"^(" + this._change_under_sub + @")$"))
                        {
                            XName name = null;
                            switch (E1.Name.LocalName)
                            {
                                case "munderover": name = this._mml + "msubsup"; break;
                                case "munder": name = this._mml + "msub"; break;
                                case "mover": name = this._mml + "msup"; break;
                            }
                            if (name != null)
                            {
                                E1.ReplaceWith(new XElement(name, E1.Attributes(), E1.Nodes()));
                                ++changes;
                            }
                        }
                    }
                }
            }
            #endregion

            if (this._trigonometric_functions_in_mi)
            {
                foreach (XElement E1 in document.XPathSelectElements("//mml:mo", this._nsm).Reverse())
                {
                    if (Regex.IsMatch(this.GetInnerXML(E1), @"^(" + MathML._trigonometry + @")$"))
                    {
                        E1.ReplaceWith(new XElement(this._mml + "mi", E1.Attributes(), E1.Nodes()));
                    }
                }
            }
            else
            {
                foreach (XElement E1 in document.XPathSelectElements("//mml:msubsup/mml:*[position()>1 and self::mml:mo] | //mml:msub/mml:*[position()>1 and self::mml:mo] | //mml:msup/mml:*[position()>1 and self::mml:mo]", this._nsm).Reverse())
                {
                    if (Regex.IsMatch(this.GetInnerXML(E1), @"^(" + MathML._trigonometry + @")$"))
                    {
                        E1.ReplaceWith(new XElement(this._mml + "mi", E1.Attributes(), E1.Nodes()));
                    }
                }
            }

            #region maligngroup
            this.MAlignGroup(ref document);
            #endregion

            #region @columnalign
            {
                List<string> columnalignment = document.XPathSelectElements("//mml:*[@columnalign]", this._nsm).Select(n => n.Attribute("columnalign").Value).Distinct().ToList();

                foreach (string columnalign in columnalignment)
                {
                    foreach (string path in new string[]
                                                    {
                                                        string.Format("//mml:mtr[@columnalign='{0}']/mml:mtd[@columnalign='{0}']", columnalign),
                                                        string.Format("//mml:mtable[@columnalign='{0}']/mml:mtr[not(@columnalign)]/mml:mtd[@columnalign='{0}']", columnalign),
                                                        string.Format("//mml:mtable[@columnalign='{0}']/mml:mtr[@columnalign='{0}']", columnalign)
                                                    })
                    {
                        foreach (XElement element in document.XPathSelectElements(path, this._nsm))
                        {
                            element.SetAttributeValue("columnalign", null);
                        }
                    }
                }
            }
            #endregion

            #region 26737 & 26764
            foreach (XElement element in document.XPathSelectElements("//mml:munderover[not(@accent='true' or @accentunder='true')] | //mml:mover[not(@accent='true')] | //mml:munder[not(@accentunder='true')]", this._nsm))
            {
                XNode N1 = element.FirstNode;
                if (N1 != null)
                {
                    if (N1.NodeType == XmlNodeType.Element)
                    {
                        XElement E1 = N1 as XElement;

                        if (E1.Name.LocalName == "mrow")
                        {
                            N1 = E1.FirstNode;

                            if (N1 == null) continue;
                            if (N1.NodeType != XmlNodeType.Element) continue;

                            E1 = N1 as XElement;
                        }

                        if (E1.Name.LocalName == "mo")
                        {
                            string ix = this.GetInnerXML(E1);

                            if (Regex.IsMatch(ix, @"^[\u220F\u2210\u2211\u22C0\u22C1\u22C2\u22C3\u2A00\u2A01\u2A02\u2A03\u2A04\u2A05\u2A06\u2A07\u2A08\u2A09\u2A0A\u2A10\u2A11\u2A12\u2A13\u2A14\u2AFC\u2AFF]$")) // "^(" + MathML._prod_sum + "|" + MathML._trigonometry + ")$"
                                E1.SetAttributeValue("movablelimits", "false");
                        }
                    }
                }
            }

            // 28948 
            foreach (XElement E1 in document.XPathSelectElements("//mml:math[@alttext='oMath']//mml:mo[@movablelimits='false']", this._nsm))
            {
                E1.SetAttributeValue("movablelimits", null);
            }

            // 40485
            if (this._avoid_movablelimits)
            {
                foreach (XElement E1 in document.XPathSelectElements("//mml:mo[@movablelimits='false']", this._nsm).Reverse())
                {
                    if (E1.Parent != null && E1.PreviousNode == null)
                    {
                        E1.SetAttributeValue("movablelimits", null);
                        if (Regex.IsMatch(E1.Parent.Name.LocalName, "^(mover|munder|munderover)$"))
                        {
                            E1.Parent.ReplaceWith(new XElement(this._mml + "mstyle", new XAttribute("displaystyle", "true"), E1.Parent));
                        }
                    }
                }
            }
            #endregion

            #region
            if (this._use_pre_post_in_fix)
            {
                Regex symbols = new Regex("^[\u00B1\u002B\u02D7\u0028\u2212\u2213]+$");
                Regex opening = new Regex(@"[\p{Ps}\p{Pi}]");
                Regex closing = new Regex(@"[\p{Pe}\p{Pf}]");

                foreach (XElement element in document.XPathSelectElements("//mml:mo", this._nsm))
                {
                    if (!string.IsNullOrEmpty(element.Value))
                    {
                        if (symbols.IsMatch(element.Value))
                        {
                            string form = null;

                            XNode pn = element.PreviousNode;
                            XNode nn = element.NextNode;

                            if (pn == null && nn == null)
                            { }
                            else
                            {
                                if (pn != null)
                                {
                                    if (pn.NodeType == XmlNodeType.Element)
                                    {
                                        XElement pe = pn as XElement;
                                        if (pe.Name.LocalName == "mo")
                                        {
                                            if (string.IsNullOrEmpty(pe.Value) || symbols.IsMatch(pe.Value) || closing.IsMatch(pe.Value))
                                            { }
                                            else
                                            {
                                                form = "prefix";
                                            }
                                        }
                                        else if (nn == null)
                                        {
                                            form = "postfix";
                                        }
                                    }
                                }
                                else if (!string.IsNullOrEmpty(form))
                                {
                                    form = null;
                                }

                                if (nn != null)
                                {
                                    if (nn.NodeType == XmlNodeType.Element)
                                    {
                                        XElement ne = nn as XElement;
                                        if (ne.Name.LocalName == "mo")
                                        {
                                            if (string.IsNullOrEmpty(ne.Value) || symbols.IsMatch(ne.Value) || opening.IsMatch(ne.Value))
                                            { }
                                            else
                                            {
                                                form = "postfix";
                                            }
                                        }
                                        else if (pn == null)
                                        {
                                            form = "prefix";
                                        }
                                    }
                                }
                                else if (!string.IsNullOrEmpty(form))
                                {
                                    form = null;
                                }
                            }

                            element.SetAttributeValue("form", form);
                        }
                    }
                }
            }
            #endregion
            
            //karups 12092025 condition

            foreach (XElement element in document.XPathSelectElements("//mml:mfenced", this._nsm).Reverse())
            {
                XElement mrow = this.DisolveSeparatorsInMFenced(element, true);

                XAttribute open = element.Attribute("open");
                if (open == null || string.IsNullOrEmpty(open.Value))
                {
                    mrow.AddFirst(new XElement(this._mml + "mo", new XAttribute("stretchy", "true"), "("));
                }
                else if (Regex.IsMatch(open.Value, @"^(none)$", RegexOptions.IgnoreCase))
                { }
                else
                {
                    mrow.AddFirst(new XElement(this._mml + "mo", new XAttribute("stretchy", "true"), open.Value));
                }

                XAttribute close = element.Attribute("close");
                if (close == null || string.IsNullOrEmpty(close.Value))
                {
                    mrow.Add(new XElement(this._mml + "mo", new XAttribute("stretchy", "true"), ")"));
                }
                else if (Regex.IsMatch(close.Value, @"^(none)$", RegexOptions.IgnoreCase))
                { }
                else
                {
                    mrow.Add(new XElement(this._mml + "mo", new XAttribute("stretchy", "true"), close.Value));
                }

                int D1 = mrow.Descendants(this._mml + "mtable").Count();
                int D2 = mrow.Descendants(this._mml + "mfrac").Count();
                int D3 = mrow.Descendants(this._mml + "msubsup").Count();
                int D4 = mrow.Descendants(this._mml + "msup").Count();
                int D5 = mrow.Descendants(this._mml + "msub").Count();

                if (D1 == 0 && D2 == 0 && D3 == 0 && D4 == 0 && D5 == 0)
                {
                    foreach (XElement mo in mrow.Elements(this._mml + "mo").Where(a => a.Attribute("stretchy") != null && a.Attribute("stretchy").Value == "true").Reverse())
                    {
                        mo.SetAttributeValue("stretchy", "false");
                    }
                }
                element.ReplaceWith(mrow);
            }

            #region 28957
            if (!this._use_mfenced)
            {
                foreach (XElement element in document.XPathSelectElements("//mml:mfenced", this._nsm).Reverse())
                {
                    XElement mrow = this.DisolveSeparatorsInMFenced(element, true);

                    XAttribute open = element.Attribute("open");
                    if (open == null || string.IsNullOrEmpty(open.Value))
                    {
                        mrow.AddFirst(new XElement(this._mml + "mo", new XAttribute("stretchy", "true"), "("));
                    }
                    else if (Regex.IsMatch(open.Value, @"^(none)$", RegexOptions.IgnoreCase))
                    { }
                    else
                    {
                        mrow.AddFirst(new XElement(this._mml + "mo", new XAttribute("stretchy", "true"), open.Value));
                    }

                    XAttribute close = element.Attribute("close");
                    if (close == null || string.IsNullOrEmpty(close.Value))
                    {
                        mrow.Add(new XElement(this._mml + "mo", new XAttribute("stretchy", "true"), ")"));
                    }
                    else if (Regex.IsMatch(close.Value, @"^(none)$", RegexOptions.IgnoreCase))
                    { }
                    else
                    {
                        mrow.Add(new XElement(this._mml + "mo", new XAttribute("stretchy", "true"), close.Value));
                    }

                    if (!_stretchy_mo_without_mfrac) //204947 [Spirit: 52500]
                    {
                        XElement mfrac = mrow.Element(this._mml + "mfrac");
                        if (mfrac == null)
                        {
                            foreach (XElement mo in mrow.Elements(this._mml + "mo").Where(a => a.Attribute("stretchy") != null && a.Attribute("stretchy").Value == "true").Reverse())
                            {
                                mo.SetAttributeValue("stretchy", "false");
                            }
                        }
                    }

                    element.ReplaceWith(mrow);
                }
            }
            else if (this._no_separators_for_mfenced)
            {
                foreach (XElement element in document.XPathSelectElements("//mml:mfenced", this._nsm).Reverse())
                {
                    XElement mrow = this.DisolveSeparatorsInMFenced(element);
                    element.RemoveNodes();
                    element.Add(mrow);
                }
            }

            foreach (XElement element in document.XPathSelectElements("//mml:mfenced[@separators]", this._nsm))
            {
                if (element.Nodes().Count() <= 1)
                    element.SetAttributeValue("separators", null);
            }
            #endregion

            #region Spirit 12101
            if (this._preferred_accent != null && this._preferred_accent.Count > 0)
            {
                foreach (XElement E1 in document.XPathSelectElements("//mml:mover[@accent='true']/mml:*[position()>1 and self::mml:mo]", this._nsm))
                {
                    string value = string.Empty;
                    if (this._preferred_accent.TryGetValue(E1.Value, out value))
                    {
                        E1.SetValue(value);
                        E1.SetAttributeValue("stretchy", MathML._stretchable.IsMatch(value) ? "true" : null);
                    }
                }
            }
            #endregion

            if (this._preferred_accent_under != null && this._preferred_accent_under.Count > 0)
            {
                foreach (XElement E1 in document.XPathSelectElements("//mml:munder[@accentunder='true']/mml:*[position()>1 and self::mml:mo]", this._nsm))
                {
                    string value = string.Empty;
                    if (this._preferred_accent_under.TryGetValue(E1.Value, out value))
                    {
                        E1.SetValue(value);
                        E1.SetAttributeValue("stretchy", MathML._stretchable.IsMatch(value) ? "true" : null);
                    }
                }
            }

            if (this._preferred_double_struck != null && this._preferred_double_struck.Count > 0)
            {
                foreach (XElement E1 in document.XPathSelectElements("//mml:mi[@mathvariant='double-struck' and @fontstyle]", this._nsm))
                {
                    string value = string.Empty;
                    if (this._preferred_double_struck.TryGetValue(E1.Value, out value))
                    {
                        E1.SetValue(value);
                        E1.SetAttributeValue("mathvariant", "double-struck");
                        XAttribute A1 = E1.Attribute("fontstyle");
                        if (A1 != null)
                        { A1.Remove(); }
                    }
                }
            }

            #region 30087
            if (this._preferred_script_symbols != null && this._preferred_script_symbols.Count > 0)
            {
                foreach (XElement E1 in document.XPathSelectElements("//mml:*[@mathvariant='script' or @mathvariant='bold-script']", this._nsm))
                {
                    string value = string.Empty;
                    if (this._preferred_script_symbols.TryGetValue(E1.Value, out value))
                    {
                        E1.SetValue(value);
                        switch (E1.Attribute("mathvariant").Value)
                        {
                            case "script": E1.SetAttributeValue("mathvariant", null); break;
                            case "bold-script": E1.SetAttributeValue("mathvariant", "bold"); break;
                        }
                    }
                    else if (Regex.IsMatch(E1.Value, @"^[\p{P}\p{Sm}]+$"))
                    {
                        E1.SetAttributeValue("mathvariant", null);
                    }
                }
            }

            if (this._preferred_open_symbols != null && this._preferred_open_symbols.Count > 0)
            {
                foreach (XElement E1 in document.XPathSelectElements("//mml:*[@mathvariant='double-struck']", this._nsm))
                {
                    string value = string.Empty;
                    if (this._preferred_open_symbols.TryGetValue(E1.Value, out value))
                    {
                        E1.SetValue(value);
                        E1.SetAttributeValue("mathvariant", null);
                    }
                    else if (Regex.IsMatch(E1.Value, @"^[\p{P}\p{Sm}]+$"))
                    {
                        E1.SetAttributeValue("mathvariant", null);
                    }
                }
            }
            #endregion

            #region  Spirit#: 65158
            if (_set_doublestruck_normal)
            {
                foreach (XElement E1 in document.XPathSelectElements("//mml:math[@alttext='oMath' and @display='inline']//mml:mi", this._nsm))
                {
                    if (Regex.IsMatch(E1.Value, "^(\u2102|\u210D|\u2115|\u2119|\u211A|\u211D|\u2124)$", RegexOptions.IgnoreCase))
                    {
                        E1.SetAttributeValue("mathvariant", "normal");
                    }
                }
            }
            #endregion

            #region Spririt #: 65746
            if (this._change_double_struck != null && this._change_double_struck.Count > 0)
            {
                foreach (XElement mi in document.XPathSelectElements("//mml:math[@display='inline']/mml:mi", this._nsm).Reverse())
                {
                    if (Regex.IsMatch(mi.Value, "^(\u2102|\u210D|\u2115|\u2119|\u211A|\u211D|\u2124|[𝔸𝔹𝔻𝔼𝔽𝔾𝕀𝕁𝕂𝕃𝕄𝕆𝕊𝕋𝕌𝕍𝕎𝕏𝕐]){2,}$", RegexOptions.IgnoreCase))
                    {
                        XElement pEle = mi.Parent;
                        if (pEle != null)
                        {
                            bool isRemove = false;
                            List<char> characters = mi.Value.ToCharArray().ToList();
                            if (characters.Count > 0)
                            {
                                foreach (char c in characters)
                                {
                                    XElement E2 = new XElement("inline-formula");
                                    E2.Add(new XElement(this._mml + "math", new XAttribute("display", "inline"), new XElement(this._mml + "mi", new XAttribute("mathvariant", "double-struck"), c)));
                                    pEle.AddBeforeSelf(E2);
                                    isRemove = true;
                                }
                            }
                            if (isRemove)
                            { pEle.Remove(); }
                        }
                    }
                }

                foreach (XElement E1 in document.XPathSelectElements("//mml:mi", this._nsm))
                {
                    string value = string.Empty;
                    if (this._change_double_struck.TryGetValue(E1.Value, out value))
                    {
                        E1.SetValue(value);
                        E1.SetAttributeValue("mathvariant", "double-struck");
                    }
                }
                foreach (XElement E1 in document.XPathSelectElements("//mml:mi", this._nsm))
                {
                    if (E1.Value.ToCharArray().Count() <= 1) continue;
                    if (Regex.IsMatch(E1.Value, string.Format("^({0})+$", string.Join("|", this._change_double_struck.Keys.ToList()))))
                    {
                        foreach (char c in E1.Value)
                        {
                            string str = c.ToString();
                            string value = string.Empty;
                            if (this._change_double_struck.TryGetValue(str, out value))
                            { E1.Value = Regex.Replace(E1.Value, string.Format("({0})", str), value); }
                        }
                        E1.SetAttributeValue("mathvariant", "double-struck");
                    }
                }
            }
            #endregion

            #region 30547
            if (this._preferred_symbols != null && this._preferred_symbols.Count > 0)
            {
                foreach (XElement E1 in document.XPathSelectElements("//mml:*[not(*) and text()]", this._nsm))
                {
                    string value = string.Empty;
                    if (this._preferred_symbols.TryGetValue(E1.Value, out value))
                    {
                        E1.SetValue(value);
                    }
                }
            }
            #endregion

            this.DissolveMStyle(ref document, "//mml:mstyle[@mathvariant]", false);
            this.FontFamilyAndMathVariant(ref document);
            if (!this._handl_mrow) { this.CleanMStyleAndMRow(ref document); }

            foreach (XElement element in document.XPathSelectElements("//mml:mrow[@mfenced]", this._nsm).Reverse())
            { element.SetAttributeValue("mfenced", null); }

            #region 27925
            if (this._need_mrow || type == CleanType.MML2OMath)
            {
                foreach (XElement element in document.XPathSelectElements("//mml:menclose | //mml:mfenced | //mml:mfrac | //mml:mmultiscripts | //mml:mover | //mml:mroot | //mml:msqrt | //mml:msub | //mml:msubsup | //mml:msup | //mml:munder | //mml:munderover", this._nsm).Reverse())
                {
                    foreach (XElement child in element.Elements().Reverse())
                    {
                        switch (child.Name.LocalName)
                        {
                            //case "mo":
                            case "mpadded":
                            case "mphantom":
                            case "mprescripts":
                            case "mrow":
                            case "mscarries":
                            case "mscarry":
                            case "msgroup":
                            case "msline":
                            case "msrow":
                            case "none":
                                break;

                            default:
                                child.ReplaceWith(new XElement(this._mml + "mrow", child));
                                break;
                        }
                    }
                }

                // 31691
                foreach (XElement element in document.XPathSelectElements("//mml:*[@accent='true' or @accentunder='true']/mml:mrow[count(*)=1 and child::mml:mo[@stretchy='true']]", this._nsm).Reverse())
                {
                    element.ReplaceWith(element.Nodes());
                }

                foreach (XElement element in document.XPathSelectElements("//mml:*[@accent='true' or @accentunder='true']/mml:mrow[count(*)=1 and child::mml:mo and position()>1]", this._nsm).Reverse())
                {
                    element.ReplaceWith(element.Nodes());
                }

                // 42098
                foreach (XElement element in document.XPathSelectElements("//mml:mo", this._nsm).Reverse())
                {
                    if (Regex.IsMatch(this.GetInnerXML(element), @"^(" + MathML._prod_sum + @")$"))
                    {
                        XElement reference = element;
                        XElement parent = element.Parent;
                        bool final = false;

                        while (parent != null)
                        {
                            if (this.IsGroupElement(parent))
                            {
                                if (reference.NextNode == null)
                                    reference = parent;
                                else
                                    final = true;
                            }
                            else if (this.IsLimitElement(parent))
                            {
                                if (reference.PreviousNode == null)
                                    reference = parent;
                                else
                                    break;
                            }
                            else if (this.IsFixedChildElement(parent))
                            {
                                break;
                            }
                            else
                            {
                                final = true;
                            }

                            if (final)
                            {
                                XNode N1 = reference.NextNode;
                                if (N1 != null && N1.NodeType == XmlNodeType.Element)
                                {
                                    XElement E1 = N1 as XElement;

                                    if (!this.IsEmptyElement(E1) && !Regex.IsMatch(E1.Name.LocalName, "^(mo|mrow)$"))
                                    {
                                        N1.ReplaceWith(new XElement(this._mml + "mrow", N1));
                                    }
                                }
                                break;
                            }
                            else
                            {
                                parent = parent.Parent;
                            }
                        }
                    }
                }
            }
            #endregion

            if (!this._allow_asterisk) //Spirit #:52957
            {
                foreach (XElement ast in document.XPathSelectElements("//mml:math", this._nsm))
                {
                    this.ReplaceText(ast, '\u002A', '\u2217');
                }
            }

            foreach (XElement E1 in document.XPathSelectElements("//mml:math/mml:mtable[not(@displaystyle)]", this._nsm))
            {
                E1.SetAttributeValue("displaystyle", "true");
            }

            foreach (XElement E1 in document.XPathSelectElements("//mml:math[@alttext='oMath']", this._nsm))
            {
                E1.SetAttributeValue("alttext", null);
            }

            // Always last
            foreach (XElement element in document.XPathSelectElements("//mml:mfenced[@open='none']", this._nsm))
            { element.SetAttributeValue("open", string.Empty); }

            foreach (XElement element in document.XPathSelectElements("//mml:mfenced[@close='none']", this._nsm))
            { element.SetAttributeValue("close", string.Empty); }

            foreach (XElement E1 in document.XPathSelectElements("//mml:mo[@stretchy='true']", this._nsm))
            {
                switch (this.GetInnerXML(E1))
                {
                    case "\u00A8":
                    case "\u02D9":
                        E1.SetAttributeValue("stretchy", "false");
                        break;
                }
            }

            foreach (XElement E1 in document.XPathSelectElements("//mml:mi[@mathvariant='italic' and not(@fontfamily)]", this._nsm))
            { if (this.IsItalicElement(E1)) E1.Attribute("mathvariant").Remove(); }

            //foreach (XElement E1 in document.XPathSelectElements("//mml:mi[@mathvariant='normal' and not(@fontfamily)]", this._nsm))
            //{ if (!this.IsItalicElement(E1)) E1.Attribute("mathvariant").Remove(); } math roman issue hidden by karups

            foreach (XElement E1 in document.XPathSelectElements("//mml:mo[@mathvariant='normal'] | //mml:mn[@mathvariant='normal'] | //mml:mtext[@mathvariant='normal']", this._nsm))
            { E1.Attribute("mathvariant").Remove(); }

            foreach (XElement E1 in document.XPathSelectElements("//mml:mo[@mathvariant and (@stretchy)]", this._nsm))
            { E1.Attribute("mathvariant").Remove(); }

            foreach (XElement E1 in document.XPathSelectElements("//mml:mo[@mathvariant='italic']", this._nsm))
            {
                if (!Regex.IsMatch(E1.Value, @"[\p{L}\u2202\u2206\u2207\d]")) E1.Attribute("mathvariant").Remove();
            }

            foreach (XElement E1 in document.XPathSelectElements("//mml:mo[@fontfamily]", this._nsm))
            {
                if (!Regex.IsMatch(E1.Value, @"[\p{L}\u2202\u2206\u2207\d]")) E1.Attribute("fontfamily").Remove();
            }

            foreach (XElement E1 in document.XPathSelectElements("//mml:*[@fontfamily and @mathvariant='sans-serif'] | //mml:*[@fontfamily and @mathvariant='monospace'] | //mml:*[@fontfamily and @mathvariant='double-struck'] | //mml:*[@fontfamily and @mathvariant='script'] | //mml:*[@fontfamily and @mathvariant='fraktur']", this._nsm))
            { E1.SetAttributeValue("mathvariant", "normal"); }

            foreach (XElement E1 in document.XPathSelectElements("//mml:*[@fontfamily and @mathvariant='bold-sans-serif'] | //mml:*[@fontfamily and @mathvariant='bold-fraktur'] | //mml:*[@fontfamily and @mathvariant='bold-script']", this._nsm))
            { E1.SetAttributeValue("mathvariant", "bold"); }

            foreach (XElement E1 in document.XPathSelectElements("//mml:*[@fontfamily and @mathvariant='sans-serif-italic']", this._nsm))
            { E1.SetAttributeValue("mathvariant", "italic"); }

            foreach (XElement E1 in document.XPathSelectElements("//mml:*[@fontfamily and @mathvariant='sans-serif-bold-italic']", this._nsm))
            { E1.SetAttributeValue("mathvariant", "bold-italic"); }

            foreach (XElement E1 in document.XPathSelectElements("//mml:mo[@mathvariant='sans-serif']", this._nsm))
            {
                if (!Regex.IsMatch(E1.Value, @"[\p{L}\u2202\u2206\u2207\d]")) E1.Attribute("mathvariant").Remove();
            }

            // causing prblem in limit -- 38395
            //foreach (XElement E1 in document.XPathSelectElements("//mml:mo[@movablelimits and not(ancestor::mml:mtable)]", this._nsm))
            //{ E1.Attribute("movablelimits").Remove(); }

            #region stretchy
            if (!_skip_stretchy_null)
            {
                foreach (XElement E1 in document.XPathSelectElements("//mml:mo[@stretchy='false']", this._nsm))
                {
                    E1.SetAttributeValue("stretchy", null);
                }
            }


            if (_set_stretchy_false)
            {
                foreach (XElement E1 in document.XPathSelectElements("//mml:mo[@stretchy='true']", this._nsm))
                {
                    if (MathML._stretchable.IsMatch(E1.Value))
                        E1.SetAttributeValue("stretchy", "false");
                }
            }

            foreach (XElement E1 in document.XPathSelectElements("//mml:mo[@stretchy='true']", this._nsm))
            {
                if (!MathML._stretchable.IsMatch(E1.Value))
                    E1.SetAttributeValue("stretchy", null);
            }

            foreach (XElement E1 in document.XPathSelectElements("//mml:mo[not(@stretchy)]", this._nsm))
            {
                switch (E1.Value)
                {
                    case "\u002D":
                    case "\u02D7":
                    case "\uFE63":
                    case "\uFF0D": E1.SetValue("\u2212"); break;
                }
            }
            #endregion

            #region emphasis for operators
            {
                // 40021 - \u2202\u2206\u2207 added
                Regex regex = new Regex(this._no_emphasis_for_operators ? @"[\p{L}\u2202\u2206\u2207\d]" : @"[\p{L}\u2202\u2206\u2207\d\[\]\{\}\(\)\.,:;\p{Sm}]");
                foreach (XElement E1 in document.XPathSelectElements("//mml:mo[@mathvariant]", this._nsm))
                {
                    if (!regex.IsMatch(E1.Value))
                        E1.SetAttributeValue("mathvariant", null);
                }
            }
            #endregion

            foreach (XElement element in document.XPathSelectElements("//mml:math", this._nsm).Reverse())
            { if (WordtoXmlconversion.XML_Utility.IsEmptyElement(element)) element.Remove(); }

           
        }

        private bool DisolveMultiscripts(XElement element, XNode FN)
        {
            if (element != null && element.Name.LocalName == "mmultiscripts")
            {
                if (FN != null && FN.NodeType == XmlNodeType.Element)
                {
                    bool preScript = false;
                    List<XNode> preSubSup = new List<XNode>();
                    List<XNode> posSubSup = new List<XNode>();

                    XNode NN = FN.NextNode;
                    while (NN != null)
                    {
                        if (NN.NodeType == XmlNodeType.Element)
                        {
                            XElement NE = NN as XElement;
                            switch (NE.Name.LocalName)
                            {
                                case "mprescripts":
                                    preScript = true;
                                    break;

                                case "none":
                                    if (preScript) preSubSup.Add(new XElement(this._mml + "mrow"));
                                    else posSubSup.Add(new XElement(this._mml + "mrow"));
                                    break;

                                default:
                                    if (preScript) preSubSup.Add(NN);
                                    else posSubSup.Add(NN);
                                    break;
                            }
                        }
                        else
                        {
                            if (preScript) preSubSup.Add(NN);
                            else posSubSup.Add(NN);
                        }
                        NN.Remove();
                        NN = FN.NextNode;
                    }

                    XElement mrow = new XElement(this._mml + "mrow");

                    while (preSubSup.Count > 0)
                    {
                        if (preSubSup.Count == 1)
                        {
                            mrow.Add(new XElement(this._mml + "msub", new XElement(this._mml + "mrow"), preSubSup[0]));
                        }
                        else
                        {
                            mrow.Add(new XElement(this._mml + "msubsup", new XElement(this._mml + "mrow"), preSubSup[0], preSubSup[1]));
                            preSubSup.RemoveAt(1);
                        }
                        preSubSup.RemoveAt(0);
                    }

                    mrow.Add(FN);

                    while (posSubSup.Count > 0)
                    {
                        if (posSubSup.Count == 1)
                        {
                            mrow.Add(new XElement(this._mml + "msub", new XElement(this._mml + "mrow"), posSubSup[0]));
                        }
                        else
                        {
                            mrow.Add(new XElement(this._mml + "msubsup", new XElement(this._mml + "mrow"), posSubSup[0], posSubSup[1]));
                            posSubSup.RemoveAt(1);
                        }
                        posSubSup.RemoveAt(0);
                    }

                    element.ReplaceWith(mrow);

                    return true;
                }
            }

            return false;
        }

        private bool DisolveFrac(XElement E1)
        {
            XElement E2 = new XElement(this._mml + "mrow");

            {
                XElement N = E1.Elements().FirstOrDefault();

                if (this.FenceRequired(N, false)) // (N.Name.LocalName == "mrow" && fenceRequired)
                    E2.Add(new XElement(this._mml + "mfenced", new XAttribute("open", "("), new XAttribute("close", ")"), new XElement(this._mml + "mrow", N)));
                else
                    E2.Add(N);
            }

            E2.Add(new XElement(this._mml + "mo", new XAttribute("stretchy", "true"), "/"));

            {
                XElement D = E1.Elements().Last();

                if (this.FenceRequired(D, false)) // (D.Name.LocalName == "mrow" && fenceRequired)
                    E2.Add(new XElement(this._mml + "mfenced", new XAttribute("open", "("), new XAttribute("close", ")"), new XElement(this._mml + "mrow", D)));
                else
                    E2.Add(D);
            }

            if (this.FenceRequired(E1, true))
                E1.ReplaceWith(new XElement(this._mml + "mfenced", new XAttribute("open", "("), new XAttribute("close", ")"), new XElement(this._mml + "mrow", E2)));
            else
                E1.ReplaceWith(E2);

            return true;
        }

        private bool MakeFrac(XElement element)
        {
            XElement parent = element.Parent;

            if (parent != null && !string.IsNullOrEmpty(parent.Value))
            {
                if (Regex.Matches(parent.Value, @"[/]").Count > 1) return false;
            }

            XNode pNode = element.PreviousNode;
            XNode nNode = element.NextNode;

            if (pNode != null && nNode != null)
            {
                if (pNode.NodeType == XmlNodeType.Element && nNode.NodeType == XmlNodeType.Element)
                {
                    XElement N = pNode as XElement;
                    XElement D = nNode as XElement;

                    if (!Regex.IsMatch(N.Name.LocalName, @"^(mo)$") && Regex.IsMatch(N.Value, @"[\p{L}\d]") && !Regex.IsMatch(D.Name.LocalName, @"^(mo)$") && Regex.IsMatch(D.Value, @"[\p{L}\d]"))
                    {

                        XElement E2 = new XElement(this._mml + "mfrac");

                        if (this.CanRemoveFence(N))
                            E2.Add(N.Nodes());
                        else
                            E2.Add(pNode);

                        if (this.CanRemoveFence(D))
                            E2.Add(D.Nodes());
                        else
                            E2.Add(nNode);

                        element.ReplaceWith(E2);

                        pNode.Remove();
                        nNode.Remove();

                        while (parent != null)
                        {
                            if (parent.Name.LocalName == "mrow")
                            {
                                parent = parent.Parent;
                            }
                            else if (this.CanRemoveFence(parent))
                            {
                                if (parent.Parent != null && !this.IsLimitElement(parent.Parent))
                                {
                                    parent.ReplaceWith(parent.Nodes());
                                }
                                break;
                            }
                            else
                            {
                                break;
                            }
                        }

                        return true;
                    }
                }
            }

            return false;
        }

        private bool CanRemoveFence(XElement element)
        {
            if (element != null)
            {
                if (element.Name.LocalName == "mfenced")
                {
                    List<XNode> CNs = element.Nodes().ToList();

                    // 36598
                    while (CNs.Count == 1)
                    {
                        if (CNs[0].NodeType != XmlNodeType.Element) return false;

                        XElement CE = CNs[0] as XElement;

                        if (CE.Name.LocalName != "mrow") break;

                        CNs = CE.Nodes().ToList();
                    }

                    if (CNs.Count == 1)
                    {
                        XAttribute open = element.Attribute("open");
                        XAttribute clos = element.Attribute("close");
                        if ((open == null || open.Value.Equals("(")) && (clos == null || clos.Value.Equals(")")))
                        {
                            return true;
                        }
                    }
                }
            }

            return false;
        }

        private bool FenceRequired(XElement element, bool siblingCheckRequired)
        {
            if (element != null)
            {
                if (element.Parent != null)
                {
                    if (this.IsFixedChildElementFencing(element.Parent))
                        return false;
                }

                if (element.Name.LocalName == "mfenced")
                {
                    XAttribute open = element.Attribute("open");
                    XAttribute clos = element.Attribute("close");
                    if (open != null && clos != null)
                    {
                        if (!open.Value.Equals("none") && !clos.Value.Equals("none"))
                            return false;

                        if (open.Value.Equals("none") || clos.Value.Equals("none"))
                            return true;
                    }
                }

                string val = element.Value;

                if (!string.IsNullOrEmpty(val))
                {
                    if (Regex.IsMatch(val, @"^(\p{L}|\d+)$")) return false;

                    if (Regex.IsMatch(val, @"^\(([^\(\)]*?)\)$")) return false;
                    if (Regex.IsMatch(val, @"^\[([^\[\]]*?)\]$")) return false;
                    if (Regex.IsMatch(val, @"^\{([^\{\}]*?)\}$")) return false;

                    if (Regex.IsMatch(val, @"^[\(\)\[\]\{\}]([^\(\)\[\]\{\}]*?)[\(\)\[\]\{\}]$")) return false;

                    XElement parent = element.Parent;
                    if (parent != null && parent.Name.LocalName == "mfenced")
                    {
                        if (parent.Value.Equals(val))
                        {
                            XAttribute open = parent.Attribute("open");
                            XAttribute clos = parent.Attribute("close");
                            if (open != null && clos != null)
                            {
                                if (!open.Value.Equals("none") && !clos.Value.Equals("none"))
                                    return false;
                            }
                        }
                    }
                }

                if (siblingCheckRequired)
                {
                    int sibling = 0;

                    XNode PN = element.PreviousNode;
                    if (PN != null && PN.NodeType == XmlNodeType.Element)
                    {
                        ++sibling;
                        XElement PE = PN as XElement;
                        if (PE.Name.LocalName == "mspace") --sibling;
                        // [,\.:;<>=\u2260\u2264\u2265\(\[\{]$
                        else if (!string.IsNullOrEmpty(PE.Value) && Regex.IsMatch(PE.Value, @"[,\.:;<>=\u2260\u2264\u2265\p{Ps}\p{Pi}\u2190-\u230B]$")) --sibling;
                    }

                    XNode NN = element.NextNode;
                    if (NN != null && NN.NodeType == XmlNodeType.Element)
                    {
                        ++sibling;
                        XElement NE = NN as XElement;
                        if (NE.Name.LocalName == "mspace") --sibling;
                        // [,\.:;<>=\u2260\u2264\u2265\)\]\}]$
                        else if (!string.IsNullOrEmpty(NE.Value) && Regex.IsMatch(NE.Value, @"^[,\.:;<>=\u2260\u2264\u2265\p{Pe}\p{Pf}\u2190-\u230B]")) --sibling;
                    }

                    return sibling != 0;
                }
            }

            return false;
        }

        private XElement DisolveSeparatorsInMFenced(XElement mFenced, bool use_mfence = false)
        {
            string separator = null;
            XAttribute separators = mFenced.Attribute("separators");

            if (separators != null)
            {
                separator = separators.Value;
                separators.Remove();
            }

            if (string.IsNullOrWhiteSpace(separator)) separator = ",";
            else separator = separator.Replace(" ", string.Empty);

            XElement mrow = new XElement(this._mml + "mrow");
            if (use_mfence) { mrow.SetAttributeValue("mfenced", "true"); }

            bool first = true;

            foreach (XNode CN in mFenced.Nodes())
            {
                if (CN.NodeType == XmlNodeType.Element)
                {
                    if (first)
                    {
                        first = false;
                    }
                    else if (separator.Length == 1)
                    {
                        mrow.Add(new XElement(this._mml + "mo", separator));
                    }
                    else
                    {
                        mrow.Add(new XElement(this._mml + "mo", separator.Substring(0, 1)));
                        separator = separator.Substring(1);
                    }

                    XElement CE = CN as XElement;

                    switch (CE.Name.LocalName)
                    {
                        case "mrow":
                            mrow.Add(CE.Nodes());
                            break;

                        default:
                            mrow.Add(CN);
                            break;
                    }
                }
                else
                {
                    mrow.Add(CN);
                }
            }

            return mrow;
        }

        private void TryCleanAccent(ref XDocument document)
        {
            foreach (XElement element in document.XPathSelectElements("//mml:*[not(*)]", this._nsm).Reverse())
            {
                string s1 = element.Value;

                if (!string.IsNullOrWhiteSpace(s1) && s1.Length == 1)
                {
                    string s2 = s1.Normalize(NormalizationForm.FormD);

                    if (s1 != s2 && s2.Length == 2)
                    {
                        if (Regex.IsMatch(s2.Substring(0, 1), "^[a-zA-Z]$"))
                        {
                            switch (s2.Substring(1, 1))
                            {
                                case "\u02C6":
                                case "\u02C7":
                                case "\u02C8":
                                case "\u02C9":
                                case "\u02CA":
                                case "\u02CB":
                                case "\u02D0":
                                case "\u02D1":
                                case "\u02D4":
                                case "\u02D5":
                                case "\u02D6":
                                case "\u02D8":
                                case "\u02D9":
                                case "\u02DA":
                                case "\u02DC":
                                case "\u02DD":
                                case "\u02DF":
                                case "\u02E4":
                                case "\u02ED":
                                case "\u02EE":
                                case "\u02F8":
                                case "\u0300":
                                case "\u0301":
                                case "\u0302":
                                case "\u0303":
                                case "\u0304":
                                case "\u0305":
                                case "\u0306":
                                case "\u0307":
                                case "\u0308":
                                case "\u0309":
                                case "\u030A":
                                case "\u030B":
                                case "\u030C":
                                case "\u030D":
                                case "\u030E":
                                case "\u030F":
                                case "\u0310":
                                case "\u0311":
                                case "\u0312":
                                case "\u0313":
                                case "\u0314":
                                case "\u0315":
                                case "\u031A":
                                case "\u031B":
                                case "\u0327":
                                case "\u033D":
                                case "\u033E":
                                case "\u033F":
                                case "\u0340":
                                case "\u0341":
                                case "\u0342":
                                case "\u0343":
                                case "\u0344":
                                case "\u0346":
                                case "\u034A":
                                case "\u034B":
                                case "\u034C":
                                case "\u0350":
                                case "\u0351":
                                case "\u0352":
                                case "\u0357":
                                case "\u0358":
                                case "\u035B":
                                case "\u035D":
                                case "\u035E":
                                case "\u0360":
                                case "\u0361":
                                    element.ReplaceWith(new XElement(element.Name.Namespace + "mover", new XAttribute("accent", "true"), new XElement(element.Name, element.Attributes(), s2.Substring(0, 1)), new XElement(element.Name.Namespace + "mo", new XAttribute("stretchy", "true"), s2.Substring(1, 1))));
                                    break;

                                case "\u02CC":
                                case "\u02CD":
                                case "\u02CE":
                                case "\u02CF":
                                case "\u02D2":
                                case "\u02D3":
                                case "\u02D7":
                                case "\u02DB":
                                case "\u02DE":
                                case "\u02EC":
                                case "\u02EF":
                                case "\u02F0":
                                case "\u02F1":
                                case "\u02F2":
                                case "\u02F3":
                                case "\u02F7":
                                case "\u02FD":
                                case "\u02FE":
                                case "\u02FF":
                                case "\u0316":
                                case "\u0317":
                                case "\u0318":
                                case "\u0319":
                                case "\u031C":
                                case "\u031D":
                                case "\u031E":
                                case "\u031F":
                                case "\u0320":
                                case "\u0321":
                                case "\u0322":
                                case "\u0323":
                                case "\u0324":
                                case "\u0325":
                                case "\u0326":
                                case "\u0328":
                                case "\u0329":
                                case "\u032A":
                                case "\u032B":
                                case "\u032C":
                                case "\u032D":
                                case "\u032E":
                                case "\u032F":
                                case "\u0330":
                                case "\u0331":
                                case "\u0332":
                                case "\u0333":
                                case "\u0339":
                                case "\u033A":
                                case "\u033B":
                                case "\u033C":
                                case "\u0345":
                                case "\u0347":
                                case "\u0348":
                                case "\u0349":
                                case "\u034D":
                                case "\u034E":
                                case "\u0353":
                                case "\u0354":
                                case "\u0355":
                                case "\u0356":
                                case "\u0359":
                                case "\u035A":
                                case "\u035C":
                                case "\u035F":
                                case "\u0362":
                                    element.ReplaceWith(new XElement(element.Name.Namespace + "munder", new XAttribute("accentunder", "true"), new XElement(element.Name, element.Attributes(), s2.Substring(0, 1)), new XElement(element.Name.Namespace + "mo", new XAttribute("stretchy", "true"), s2.Substring(1, 1))));
                                    break;
                            }
                        }
                    }
                }
            }
        }

        private void ReplaceText(XElement element, char from, char to)
        {
            if (element == null) return;
            if (string.IsNullOrEmpty(element.Value)) return;

            if (element.Value.Contains(from))
            {
                foreach (XText T1 in element.Nodes().OfType<XText>())
                {
                    if (T1.Value.Contains(from))
                        T1.Value = T1.Value.Replace(from, to);
                }

                foreach (XElement E1 in element.Elements())
                    this.ReplaceText(E1, from, to);
            }
        }

        private void MAlignGroup(ref XDocument document)
        {
            foreach (KeyValuePair<string, string> kvp in new Dictionary<string, string> { { "equal", @"[=<>\u2264-\u228B\u228F-\u2292]" }, { "decimalpoint", @"[\.]" } })
            {
                foreach (XElement element in document.XPathSelectElements(string.Format("//mml:mtable[@groupalign='{0}']/mml:mtr/mml:mtd/mml:maligngroup", kvp.Key), this._nsm).Reverse())
                {
                    XElement parent = element.Parent;

                    foreach (XElement mo in parent.Elements(this._mml + "mo"))
                    {
                        if (Regex.IsMatch(mo.Value, kvp.Value))
                        {
                            mo.AddBeforeSelf(element);
                            element.Remove();
                            break;
                        }
                    }
                }
            }

            foreach (XElement element in document.XPathSelectElements("//mml:mtable[@groupalign='equal']", this._nsm))
            {
                element.SetAttributeValue("groupalign", "{right left}");
            }
        }

        private void RemoveFontFamily(ref XDocument document)
        {
            foreach (XElement element in document.XPathSelectElements("//mml:*[@fontfamily]", this._nsm).Reverse())
            {
                if (element.HasElements) continue;

                string txt = this.GetInnerText(element), xml = this.GetInnerXML(element);

                if (Regex.IsMatch(element.Name.LocalName, "^(mglyph)$"))
                { }
                else if (string.IsNullOrEmpty(xml) || Regex.IsMatch(xml, @"^([^\p{L}\u2202\u2206\u2207\d]+)$"))
                {
                    element.Attribute("fontfamily").Remove();
                }
                else if (this._allow_fraktur && Regex.IsMatch(xml, @"^[\u212d|\u210c|\u2111|\u211c|\u2128]+$")) //PG4586::Vinothini - Spirit #: 55911
                { }
                //Script Like Symbols
                else if (Regex.IsMatch(xml, @"^[\u2102\u210A\u210B\u210C\u210D\u2110\u2111\u2112\u2113\u2115\u2118\u2119\u211A\u211B\u211C\u211D\u2124\u2128\u212C\u212D\u212F\u2130\u2131\u2133\u2134]+$"))
                {
                    element.Attribute("fontfamily").Remove();
                }
                // Symbols
                else if (Regex.IsMatch(xml, @"^[\u00A9\u00AE\u2122\u2135\u2202\u221D]+$"))
                {
                    element.Attribute("fontfamily").Remove();
                }
                else
                {
                    switch (element.Attribute("fontfamily").Value)
                    {
                        case "(Font)":
                        case "(font)":
                            element.Attribute("fontfamily").Remove();
                            break;

                        //case "DaunPenh":
                        //    if (Regex.IsMatch(xml, @"^\w+$")) E1.Attribute("fontfamily").Remove();
                        //    break;

                        //case "Euclid":
                        case "Times New Roman":
                        //case "Arial":
                        //case "Arial Unicode MS":
                        case "Palatino Linotype":
                            if (Regex.IsMatch(xml, @"^[\p{IsGreek}\p{L}]+$"))
                                element.Attribute("fontfamily").Remove();
                            break;

                        case "Symbol":
                        case "Euclid Symbol":
                        case "Symbol Tiger":        // 2013-09-12
                        case "Symbol Tiger Expert": // 2013-09-12
                            if (Regex.IsMatch(xml, @"^[\p{IsGreek}\u0192\u2202\u2206\u2207\d]+$"))
                                element.Attribute("fontfamily").Remove();
                            break;

                        case "Cambria Math":
                            if (Regex.IsMatch(xml, @"^[\p{IsGreek}\p{L}]+$"))
                                element.Attribute("fontfamily").Remove();
                            else if (Regex.IsMatch(xml, @"^[\p{S}]+$"))
                                element.Attribute("fontfamily").Remove();
                            else if (Regex.IsMatch(xml, @"^[\u2102\u210F\u2115\u211A\u211D\u2124]+$"))
                                element.Attribute("fontfamily").Remove();
                            break;

                        case "MT Extra":
                            if (Regex.IsMatch(xml, @"^[\u2102\u210F\u2115\u211A\u211D\u2124]+$"))
                                element.Attribute("fontfamily").Remove();
                            break;

                        case "Euclid Math One":
                            if (Regex.IsMatch(xml, @"^[\u00F0\u0131\u03F0\u03F1\u03F5\u210F\uED02]+$"))
                                element.Attribute("fontfamily").Remove();
                            else if (Regex.IsMatch(xml, @"^[\u0F01-\u0F0F\u52F1-\u52FF\u53F1-\u53FF\u54F1-\u54FF\u55F1-\u55FF\u55F1-\u55FF\u56F1-\u56FF\u57F1-\u57FF\u58F1-\u58FF\u59F1-\u59FF\u5AF1-\u5AFF\u5BF1-\u5BFF\u5CF1-\u5CFF\u5DF1-\u5DFF\u5EF1-\u5EFF\u5FF1-\u5FFF\u61F1-\u61FF\u62F1-\u62FF\u63F1-\u63FF\u64F1-\u64FF\u65F1-\u65FF\u65F1-\u65FF\u66F1-\u66FF\u67F1-\u67FF\u68F1-\u68FF\u69F1-\u69FF\u6AF1-\u6AFF]+$"))
                                element.Attribute("fontfamily").Remove();
                            break;

                        case "Euclid Extra":
                            if (Regex.IsMatch(xml, @"^[\u210F\u2113\u211D\u2124\u2102\u211A\u2115]+$"))
                                element.Attribute("fontfamily").Remove();
                            break;

                        case "Book Antiqua": // v is different
                            if (Regex.IsMatch(xml, @"^[\p{IsGreek}0-9A-Za-uw-z]+$"))
                                element.Attribute("fontfamily").Remove();
                            break;

                        case "Basemic Times": // 34679
                            if (Regex.IsMatch(xml, @"^[\p{IsGreek}a-zA-Z\d]+$"))
                                element.Attribute("fontfamily").Remove();
                            break;
                    }
                }
            }
        }

        private void FontFamilyAndMathVariant(ref XDocument document)
        {
            //this.RemoveFontFamily(ref document);

            foreach (XElement E1 in document.XPathSelectElements("//mml:*[@fontfamily and not(@mathvariant)]", this._nsm).Reverse())
            {
                string mvar = this.FontFamily2MathVariant(E1.Attribute("fontfamily").Value);
                if (mvar != null)
                {
                    E1.Attribute("fontfamily").Remove();
                    if (!string.IsNullOrWhiteSpace(mvar))
                    {
                        if (this.IsItalicElement(E1))
                        {
                            switch (mvar)
                            {
                                case "normal": mvar = "italic"; break;
                                case "bold": mvar = "bold-italic"; break;
                                case "sans-serif": mvar = "sans-serif-italic"; break;
                                case "bold-sans-serif": mvar = "sans-serif-bold-italic"; break;
                            }
                        }
                    }
                    E1.SetAttributeValue("mathvariant", mvar);
                }
            }

            foreach (string[] str in new string[][] {
                        new string[3] { "Symbol", "fraktur", "^(I|R)$" },
                        new string[3] { "MT Extra", "double-struck", "^(R|Z|C|Q|N)$" }
                    })
            {
                foreach (XElement E1 in document.XPathSelectElements(String.Format("//mml:*[(@fontfamily='{0}') and (@mathvariant='{1}')]", str[0], str[1]), this._nsm).Reverse())
                {
                    string xml = this.GetInnerXML(E1);
                    if (Regex.IsMatch(xml, str[1])) E1.Attribute("fontfamily").Remove();
                }
            }

            foreach (XElement E1 in document.XPathSelectElements("//mml:*[@fontfamily and @mathvariant]", this._nsm).Reverse())
            {
                string mvar1 = this.FontFamily2MathVariant(E1.Attribute("fontfamily").Value);
                if (mvar1 != null)
                {
                    string mvar0 = this.IsItalicElement(E1) ? "italic" : "normal";
                    string mvar2 = E1.Attribute("mathvariant").Value;
                    string mvar3 = this.MergeMathvariant(mvar1, mvar2, mvar0, false);
                    if (mvar3 != null)
                    {
                        E1.Attribute("fontfamily").Remove();
                        if (mvar2 != mvar3) E1.SetAttributeValue("mathvariant", mvar3);
                    }
                    else
                    {
                        E1.Attribute("fontfamily").Remove();
                        XElement mstyle = new XElement(this._mml + "mstyle", new XAttribute("mathvariant", mvar1));
                        XAttribute mvar4 = E1.Attribute("mathvariant2");
                        if (mvar4 != null)
                        {
                            string mvar5 = this.MergeMathvariant(mvar1, mvar4.Value, mvar0, false);
                            if (mvar5 != null)
                            {
                                E1.Attribute("mathvariant2").Remove();
                                mstyle.SetAttributeValue("mathvariant", mvar5);
                            }
                        }
                        mstyle.Add(new XElement(E1));
                        E1.ReplaceWith(mstyle);
                    }
                }
            }

            foreach (XElement E1 in document.XPathSelectElements("//mml:*[@mathvariant2]", this._nsm).Reverse())
            {
                bool need = true;

                XAttribute mvar1 = E1.Attribute("mathvariant");
                string mvar2 = E1.Attribute("mathvariant2").Value;

                if (mvar1 != null && !string.IsNullOrEmpty(mvar1.Value))
                {
                    string mvar3 = this.MergeMathvariant(mvar2, mvar1.Value, mvar2, true);
                    if (!string.IsNullOrEmpty(mvar3))
                    {
                        mvar1.Value = mvar3;
                        need = false;
                    }
                    else if (Regex.IsMatch(mvar1.Value, "(script|fraktur|double-struck|sans-serif|monospace)"))
                    {
                        if (mvar2.Contains("italic")) E1.SetAttributeValue("fontstyle", "italic");
                        if (mvar2.Contains("bold")) E1.SetAttributeValue("fontweight", "bold");
                        need = false;
                    }
                }

                if (need)
                {
                    XElement mstyle = new XElement(this._mml + "mstyle", new XAttribute("mathvariant", mvar2));
                    E1.Attribute("mathvariant2").Remove();
                    mstyle.Add(new XElement(E1));
                    E1.ReplaceWith(mstyle);
                }
                else
                {
                    E1.SetAttributeValue("mathvariant2", null);
                }
            }
        }

        private int CleanMStyleAndMRow(ref XDocument document)
        {
            int total = 0;

            do
            {
                int changes = 0;

                foreach (XElement element in document.XPathSelectElements("//mml:mstyle[@mathsize='normal' and not(ancestor::mml:mstyle[@mathsize])]", this._nsm))
                {
                    element.Attribute("mathsize").Remove();
                    ++changes;
                }

                foreach (XElement element in document.XPathSelectElements("//mml:mstyle[not(@*)]", this._nsm).Reverse())
                {
                    element.ReplaceWith(new XElement(this._mml + "mrow", element.Nodes()));
                    ++changes;
                }

                foreach (XElement element in document.XPathSelectElements("//mml:math/mml:mrow | //mml:mstyle/mml:mrow | //mml:mtd/mml:mrow | //mml:mrow/mml:mrow", this._nsm).Reverse())
                {
                    XAttribute att = element.Attribute("mfenced");
                    if (att != null && !string.IsNullOrEmpty(att.Value)) { continue; }
                    element.ReplaceWith(element.Nodes());
                    ++changes;
                }

                foreach (XElement element in document.XPathSelectElements("//mml:mrow[count(child::*)=1]", this._nsm).Reverse())
                {
                    XAttribute att = element.Attribute("mfenced");
                    if (att != null && !string.IsNullOrEmpty(att.Value)) { continue; }
                    element.ReplaceWith(element.Nodes());
                    ++changes;
                }

                if (changes == 0) return total;

                total += changes;
            }
            while (true);
        }

        private string GetInnerText(XElement element)
        {
            return element.Value;
        }

        private string GetInnerXML(XElement element)
        {
            // causing Invalid high surrogate character (0xDC65). A high surrogate character must have a value from range (0xD800 - 0xDBFF).
            //using (XmlReader reader = element.CreateReader())
            //{
            //    reader.MoveToContent();
            //    return reader.ReadInnerXml();
            //}

            StringBuilder innerXml = new StringBuilder();
            foreach (XNode node in element.Nodes())
            { innerXml.Append(node.ToString(SaveOptions.DisableFormatting)); }
            return innerXml.ToString();
        }

        private string GetOuterXML(XElement element)
        {
            return element.ToString(SaveOptions.DisableFormatting);
        }

        private string GetOuterXML(XNode Node)
        {
            return Node.ToString(SaveOptions.DisableFormatting);
        }

        private string CanFence(XNode node)
        {
            if (node != null)
            {
                if (node.NodeType == XmlNodeType.Element)
                {
                    XElement element = node as XElement;
                    if (element.Name.LocalName == "mo")
                    {
                        if (Regex.IsMatch(element.Value, "^(" + MathML._stretchy_p + ")$"))
                        { return element.Value; }
                    }
                }
            }
            return string.Empty;
        }

        private bool MFenced(XNode on, XNode cn, string od, string cd)
        {
            Stack<XNode> stack = new Stack<XNode>();
            string mathcolor = string.Empty;
            #region Spirit #: 66144
            if (this._retain_color)
            {
                if (on != null)
                {
                    if (on.NodeType == XmlNodeType.Element)
                    {
                        XElement mfen = on as XElement;
                        XAttribute mColor = mfen.Attribute("mathcolor");
                        if (mColor != null)
                        { mathcolor = mColor.Value; }
                    }
                }
            }
            #endregion
            XNode tn = cn.PreviousNode;
            while (tn != null)
            {
                if (tn.Equals(on))
                {
                    XElement mrow = new XElement(this._mml + "mrow");
                    while (stack.Count > 0)
                    {
                        tn = stack.Pop();
                        mrow.Add(tn);
                        tn.Remove();
                    }
                    XElement mfenced = new XElement(this._mml + "mfenced", new XAttribute("open", od), new XAttribute("close", cd), mrow);
                    if (!string.IsNullOrEmpty(mathcolor)) { mfenced.SetAttributeValue("mathcolor", mathcolor); } //66144
                    cn.Remove();
                    on.ReplaceWith(mfenced);
                    return true;
                }
                stack.Push(tn);
                tn = tn.PreviousNode;
            }
            return false;
        }

        private bool IsEmptyElement(XElement element)
        {
            if (WordtoXmlconversion.XML_Utility.IsEmptyElement(element))
            { return true; }
            else if (Regex.IsMatch(element.Name.LocalName, "^(mi|mn|mo|mtext|mspace|mrow)$"))
            { return Regex.IsMatch(element.Value, @"^[\s\u0020\u00A0\u2002\u2003\u2004\u2005\u2006\u2007\u2008\u2009\u200A\u200B]*$"); }
            else
            { return false; }
        }

        private bool IsGroupElement(XElement element)
        {
            if (element != null)
            {
                switch (element.Name.LocalName)
                {
                    case "math":
                    case "mrow":
                    case "mstyle":
                        return true;
                }
            }
            return false;
        }

        private bool IsLimitElement(XElement element)
        {
            if (element != null)
            {
                switch (element.Name.LocalName)
                {
                    case "mmultiscripts":
                    case "mover":
                    case "msub":
                    case "msubsup":
                    case "msup":
                    case "munder":
                    case "munderover":
                        return true;
                }
            }
            return false;
        }

        private bool IsFixedChildElement(XElement element)
        {
            if (element != null)
            {
                switch (element.Name.LocalName)
                {
                    case "mfenced":
                    case "mfrac":
                    case "mmultiscripts":
                    case "mover":
                    case "msub":
                    case "msubsup":
                    case "msup":
                    case "munder":
                    case "munderover":
                        return true;
                }
            }
            return false;
        }


        private bool IsFixedChildElementFencing(XElement element)
        {
            if (element != null)
            {
                switch (element.Name.LocalName)
                {
                    //case "mfenced":???
                    case "mfrac":
                    case "mmultiscripts":
                    case "mover":
                    case "msub":
                    case "msubsup":
                    case "msup":
                    case "munder":
                    case "munderover":
                        return true;
                }
            }
            return false;
        }

        private bool IsItalicElement(XElement element)
        {
            if (element == null) throw new ArgumentNullException();
            if (element.Name.LocalName == "mi")
            {
                List<XNode> childs = element.Nodes().ToList();
                if (childs.Count == 1)
                {
                    if (childs[0].NodeType == XmlNodeType.Text)
                    {
                        string xml = this.GetOuterXML(childs[0]);
                        if (!string.IsNullOrEmpty(xml))
                        {
                            //if (xml.Length > 1)
                            //{
                            //    return false;
                            //}
                            //else
                            //{
                            //    return true;                                
                            //}
                            if (Regex.IsMatch(xml, @"^([\p{L}]+)$")) // \w hidden by karups
                            { return xml.Length == 1; }
                        }
                    }
                }
            }
            return false;
        }

        private string FontFamily2MathVariant(string fontfamily)
        {
            if (!string.IsNullOrWhiteSpace(fontfamily))
            {
                if (this._fontsToRetain.Contains(fontfamily)) return null;

                string mathvariant = string.Empty;
                if (this._commonFontFamilyToMathVariant.TryGetValue(fontfamily, out mathvariant)) return mathvariant;

                if (this._dataRow != null)
                {
                    DataRow row = this._dataRow.Where(r => r.Field<string>("font") == fontfamily).FirstOrDefault();
                    if (row != null) return row.Field<string>("mathvariant");
                }
            }
            return null;
        }

        private void DissolveMStyle(ref XDocument document, string path, bool firstHasPriority)
        {
            foreach (XElement element in document.XPathSelectElements(path, this._nsm).Reverse())
            {
                this.DissolveMStyle(element, firstHasPriority);
            }
        }

        private bool DissolveMStyle(XElement element, XAttribute attribute)
        {
            List<XElement> E0 = new List<XElement>();

            foreach (XNode N1 in element.Nodes())
            {
                if (N1.NodeType != XmlNodeType.Element) return false;

                XElement E1 = N1 as XElement;
                switch (E1.Name.LocalName)
                {
                    case "mi":
                    case "mn":
                    case "mo":
                    case "mtext":
                        E0.Add(E1);
                        break;

                    default:
                        return false;
                }
            }

            foreach (XElement E1 in E0)
            {
                XAttribute A1 = E1.Attribute(attribute.Name);
                if (A1 == null) E1.Add(attribute);
            }

            attribute.Remove();

            return true;
        }

        //private bool DissolveMStyle(IEnumerable <XElement> elements, XAttribute attribute)
        //{
        //    int changes = 0;

        //    foreach (XElement element in elements)
        //    {
        //        XAttribute att1 = element.Attribute(attribute.Name);
        //        if (att1 == null)
        //        {
        //            switch (element.Name.LocalName)
        //            {
        //                case "mfrac":
        //                case "msqrt":
        //                case "mroot":
        //                case "merror":
        //                case "mpadded":
        //                case "mphantom":
        //                case "mfenced":
        //                case "menclose":
        //                case "msub":
        //                case "msup":
        //                case "msubsup":
        //                case "munder":
        //                case "mover":
        //                case "munderover":
        //                case "mmultiscripts":
        //                case "mtable":
        //                case "mstack":
        //                case "mlongdiv":
        //                case "maction":
        //                    element.Add(attribute);
        //                    ++changes;
        //                    break;

        //                case "mrow":
        //                case "mstyle":
        //                    if (this.DissolveMStyle(element.Elements(), attribute))
        //                    {
        //                        ++changes;
        //                    }
        //                    break;
        //            }
        //        }
        //    }

        //    return (changes > 0);
        //}

        private void DissolveMStyle(XElement element, bool firstHasPriority)
        {
            XAttribute mvar1 = element.Attribute("mathvariant");
            XAttribute ffam1 = element.Attribute("fontfamily");

            string mvar2 = (mvar1 == null ? string.Empty : mvar1.Value);
            string ffam2 = (ffam1 == null ? string.Empty : ffam1.Value);

            foreach (XElement child in element.Elements())
                this.DissolveMStyle(child, mvar2, ffam2, firstHasPriority);

            if (mvar1 != null) element.Attribute("mathvariant").Remove();
            if (ffam1 != null) element.Attribute("fontfamily").Remove();
        }

        private void DissolveMStyle(XElement element, string mvar1, string ffam1, bool firstHasPriority)
        {
            if (element.NodeType != XmlNodeType.Element) return;
            if (string.IsNullOrWhiteSpace(mvar1) && string.IsNullOrWhiteSpace(ffam1)) return;

            switch (element.Name.LocalName)
            {
                case "mi":
                case "mo":
                case "mn":
                case "mtext":
                case "mstyle":
                    if (mvar1 != null)
                    {
                        XAttribute mvar2 = element.Attribute("mathvariant");
                        if (mvar2 != null)
                        {
                            string mvar3 = this.MergeMathvariant(mvar1, mvar2.Value, this.IsItalicElement(element) ? "italic" : "normal", firstHasPriority);
                            if (!string.IsNullOrEmpty(mvar3))
                            {
                                mvar2.Value = mvar1 = mvar3;
                            }
                            else
                            {
                                element.SetAttributeValue("mathvariant2", mvar1);
                            }
                        }
                        else if (!string.IsNullOrWhiteSpace(mvar1))
                        {
                            element.SetAttributeValue("mathvariant", mvar1);
                        }
                    }
                    {
                        XAttribute ffam2 = element.Attribute("fontfamily");
                        if (ffam2 != null)
                            ffam1 = ffam2.Value;
                        else if (!string.IsNullOrWhiteSpace(ffam1))
                            element.SetAttributeValue("fontfamily", ffam1);
                    }

                    if (element.Name.LocalName == "mstyle")
                    {
                        this.DissolveMStyle(element, false);
                        return;
                    }
                    break;
            }

            foreach (XElement child in element.Elements())
                this.DissolveMStyle(child, mvar1, ffam1, false);
        }

        private string MergeMathvariant(string mvar1, string mvar2, string defaultValue, bool firstHasPriority)
        {
            if (string.IsNullOrEmpty(mvar1))
            {
                return string.IsNullOrEmpty(mvar2) ? defaultValue : mvar2;
            }
            else if (string.IsNullOrEmpty(mvar2))
            {
                return mvar1;
            }
            else if (mvar1 == mvar2)
            {
                return mvar1;
            }

            switch (mvar1)
            {
                case "normal":
                    switch (mvar2)
                    {
                        case "normal": return "normal";
                        case "bold": return "bold";
                        case "italic": return "italic";
                        case "bold-italic": return "bold-italic";
                        case "double-struck": return "double-struck";
                        case "bold-fraktur": return "bold-fraktur";
                        case "script": return "script";
                        case "bold-script": return "bold-script";
                        case "fraktur": return "fraktur";
                        case "sans-serif": return "sans-serif";
                        case "bold-sans-serif": return "bold-sans-serif";
                        case "sans-serif-italic": return "sans-serif-italic";
                        case "sans-serif-bold-italic": return "sans-serif-bold-italic";
                        case "monospace": return "monospace";
                        case "initial": return "initial";
                        case "tailed": return "tailed";
                        case "looped": return "looped";
                        case "stretched": return "stretched";
                    };
                    break;

                case "bold":
                    switch (mvar2)
                    {
                        case "normal": return "bold";
                        case "bold": return "bold";
                        case "italic": return "bold-italic";
                        case "bold-italic": return "bold-italic";
                        //case "double-struck": return "double-struck";
                        case "bold-fraktur": return "bold-fraktur";
                        case "script": return "bold-script";
                        case "bold-script": return "bold-script";
                        case "fraktur": return "bold-fraktur";
                        case "sans-serif": return "bold-sans-serif";
                        case "bold-sans-serif": return "bold-sans-serif";
                        case "sans-serif-italic": return "sans-serif-bold-italic";
                        case "sans-serif-bold-italic": return "sans-serif-bold-italic";
                            //case "monospace": return "monospace";
                            //case "initial": return "initial";
                            //case "tailed": return "tailed";
                            //case "looped": return "looped";
                            //case "stretched": return "stretched";
                    };
                    break;

                case "italic":
                    switch (mvar2)
                    {
                        case "normal": return "italic";
                        case "bold": return "bold-italic";
                        case "italic": return "italic";
                        case "bold-italic": return "bold-italic";
                        //case "double-struck": return "double-struck";
                        //case "bold-fraktur": return "bold-fraktur";
                        case "script": return "script"; // 2013-10-12
                        case "bold-script": return "bold-script"; // 2013-10-12
                        //case "fraktur": return "fraktur";
                        case "sans-serif": return "sans-serif-italic";
                        case "bold-sans-serif": return "bold-sans-serif-italic";
                        case "sans-serif-italic": return "sans-serif-italic";
                        case "sans-serif-bold-italic": return "sans-serif-bold-italic";
                            //case "monospace": return "monospace";
                            //case "initial": return "initial";
                            //case "tailed": return "tailed";
                            //case "looped": return "looped";
                            //case "stretched": return "stretched";
                    };
                    break;

                case "bold-italic":
                    switch (mvar2)
                    {
                        case "normal": return "bold-italic";
                        case "bold": return "bold-italic";
                        case "italic": return "bold-italic";
                        case "bold-italic": return "bold-italic";
                        //case "double-struck": return "double-struck";
                        //case "bold-fraktur": return "bold-fraktur";
                        case "script": return "bold-script";  // 2013-10-12
                        case "bold-script": return "bold-script";  // 2013-10-12
                        //case "fraktur": return "fraktur";
                        case "sans-serif": return "sans-serif-bold-italic";
                        case "bold-sans-serif": return "sans-serif-bold-italic";
                        case "sans-serif-italic": return "sans-serif-bold-italic";
                        case "sans-serif-bold-italic": return "sans-serif-bold-italic";
                            //case "monospace": return "monospace";
                            //case "initial": return "initial";
                            //case "tailed": return "tailed";
                            //case "looped": return "looped";
                            //case "stretched": return "stretched";
                    };
                    break;

                case "double-struck":
                    switch (mvar2)
                    {
                        //case "normal": return "normal";
                        //case "bold": return "bold";
                        //case "italic": return "italic";
                        //case "bold-italic": return "bold-italic";
                        case "double-struck": return "double-struck";
                            //case "bold-fraktur": return "bold-fraktur";
                            //case "script": return "script";
                            //case "bold-script": return "bold-script";
                            //case "fraktur": return "fraktur";
                            //case "sans-serif": return "sans-serif";
                            //case "bold-sans-serif": return "bold-sans-serif";
                            //case "sans-serif-italic": return "sans-serif-italic";
                            //case "sans-serif-bold-italic": return "sans-serif-bold-italic";
                            //case "monospace": return "monospace";
                            //case "initial": return "initial";
                            //case "tailed": return "tailed";
                            //case "looped": return "looped";
                            //case "stretched": return "stretched";
                    };
                    break;

                case "bold-fraktur":
                    switch (mvar2)
                    {
                        case "normal": return "bold-fraktur";
                        case "bold": return "bold-fraktur";
                        //case "italic": return "italic";
                        //case "bold-italic": return "bold-italic";
                        //case "double-struck": return "double-struck";
                        case "bold-fraktur": return "bold-fraktur";
                        //case "script": return "script";
                        //case "bold-script": return "bold-script";
                        case "fraktur": return "bold-fraktur";
                            //case "sans-serif": return "sans-serif";
                            //case "bold-sans-serif": return "bold-sans-serif";
                            //case "sans-serif-italic": return "sans-serif-italic";
                            //case "sans-serif-bold-italic": return "sans-serif-bold-italic";
                            //case "monospace": return "monospace";
                            //case "initial": return "initial";
                            //case "tailed": return "tailed";
                            //case "looped": return "looped";
                            //case "stretched": return "stretched";
                    };
                    break;

                case "script":
                    switch (mvar2)
                    {
                        case "normal": return "script";
                        case "bold": return "bold-script";
                        case "italic": return "script"; // 2013-10-12
                        case "bold-italic": return "bold-script"; // 2013-10-12
                        //case "double-struck": return "double-struck";
                        //case "bold-fraktur": return "bold-fraktur";
                        case "script": return "script";
                        case "bold-script": return "bold-script";
                            //case "fraktur": return "fraktur";
                            //case "sans-serif": return "sans-serif";
                            //case "bold-sans-serif": return "bold-sans-serif";
                            //case "sans-serif-italic": return "sans-serif-italic";
                            //case "sans-serif-bold-italic": return "sans-serif-bold-italic";
                            //case "monospace": return "monospace";
                            //case "initial": return "initial";
                            //case "tailed": return "tailed";
                            //case "looped": return "looped";
                            //case "stretched": return "stretched";
                    };
                    break;

                case "bold-script":
                    switch (mvar2)
                    {
                        case "normal": return "bold-script";
                        case "bold": return "bold-script";
                        case "italic": return "bold-script"; // 2013-10-12
                        case "bold-italic": return "bold-script"; // 2013-10-12
                        //case "double-struck": return "double-struck";
                        //case "bold-fraktur": return "bold-fraktur";
                        case "script": return "bold-script";
                        case "bold-script": return "bold-script";
                            //case "fraktur": return "fraktur";
                            //case "sans-serif": return "sans-serif";
                            //case "bold-sans-serif": return "bold-sans-serif";
                            //case "sans-serif-italic": return "sans-serif-italic";
                            //case "sans-serif-bold-italic": return "sans-serif-bold-italic";
                            //case "monospace": return "monospace";
                            //case "initial": return "initial";
                            //case "tailed": return "tailed";
                            //case "looped": return "looped";
                            //case "stretched": return "stretched";
                    };
                    break;

                case "fraktur":
                    switch (mvar2)
                    {
                        case "normal": return "fraktur";
                        case "bold": return "bold-fraktur";
                        //case "italic": return "italic";
                        //case "bold-italic": return "bold-italic";
                        //case "double-struck": return "double-struck";
                        case "bold-fraktur": return "bold-fraktur";
                        //case "script": return "script";
                        //case "bold-script": return "bold-script";
                        case "fraktur": return "fraktur";
                            //case "sans-serif": return "sans-serif";
                            //case "bold-sans-serif": return "bold-sans-serif";
                            //case "sans-serif-italic": return "sans-serif-italic";
                            //case "sans-serif-bold-italic": return "sans-serif-bold-italic";
                            //case "monospace": return "monospace";
                            //case "initial": return "initial";
                            //case "tailed": return "tailed";
                            //case "looped": return "looped";
                            //case "stretched": return "stretched";
                    };
                    break;

                case "sans-serif":
                    switch (mvar2)
                    {
                        case "normal": return "sans-serif";
                        case "bold": return "bold-sans-serif";
                        case "italic": return "sans-serif-italic";
                        case "bold-italic": return "sans-serif-bold-italic";
                        //case "double-struck": return "double-struck";
                        //case "bold-fraktur": return "bold-fraktur";
                        //case "script": return "script";
                        //case "bold-script": return "bold-script";
                        //case "fraktur": return "fraktur";
                        case "sans-serif": return "sans-serif";
                        case "bold-sans-serif": return "bold-sans-serif";
                        case "sans-serif-italic": return "sans-serif-italic";
                        case "sans-serif-bold-italic": return "sans-serif-bold-italic";
                            //case "monospace": return "monospace";
                            //case "initial": return "initial";
                            //case "tailed": return "tailed";
                            //case "looped": return "looped";
                            //case "stretched": return "stretched";
                    };
                    break;

                case "bold-sans-serif":
                    switch (mvar2)
                    {
                        case "normal": return "bold-sans-serif";
                        case "bold": return "bold-sans-serif";
                        case "italic": return "sans-serif-bold-italic";
                        case "bold-italic": return "sans-serif-bold-italic";
                        //case "double-struck": return "double-struck";
                        //case "bold-fraktur": return "bold-fraktur";
                        //case "script": return "script";
                        //case "bold-script": return "bold-script";
                        //case "fraktur": return "fraktur";
                        case "sans-serif": return "bold-sans-serif";
                        case "bold-sans-serif": return "bold-sans-serif";
                        case "sans-serif-italic": return "sans-serif-bold-italic";
                        case "sans-serif-bold-italic": return "sans-serif-bold-italic";
                            //case "monospace": return "monospace";
                            //case "initial": return "initial";
                            //case "tailed": return "tailed";
                            //case "looped": return "looped";
                            //case "stretched": return "stretched";
                    };
                    break;

                case "sans-serif-italic":
                    switch (mvar2)
                    {
                        case "normal": return "sans-serif-italic";
                        case "bold": return "sans-serif-bold-italic";
                        case "italic": return "sans-serif-italic";
                        case "bold-italic": return "sans-serif-bold-italic";
                        //case "double-struck": return "double-struck";
                        //case "bold-fraktur": return "bold-fraktur";
                        //case "script": return "script";
                        //case "bold-script": return "bold-script";
                        //case "fraktur": return "fraktur";
                        case "sans-serif": return "sans-serif-italic";
                        case "bold-sans-serif": return "sans-serif-bold-italic";
                        case "sans-serif-italic": return "sans-serif-italic";
                        case "sans-serif-bold-italic": return "sans-serif-bold-italic";
                            //case "monospace": return "monospace";
                            //case "initial": return "initial";
                            //case "tailed": return "tailed";
                            //case "looped": return "looped";
                            //case "stretched": return "stretched";
                    };
                    break;

                case "sans-serif-bold-italic":
                    switch (mvar2)
                    {
                        case "normal": return "sans-serif-bold-italic";
                        case "bold": return "sans-serif-bold-italic";
                        case "italic": return "sans-serif-bold-italic";
                        case "bold-italic": return "sans-serif-bold-italic";
                        //case "double-struck": return "double-struck";
                        //case "bold-fraktur": return "bold-fraktur";
                        //case "script": return "script";
                        //case "bold-script": return "bold-script";
                        //case "fraktur": return "fraktur";
                        case "sans-serif": return "sans-serif-bold-italic";
                        case "bold-sans-serif": return "sans-serif-bold-italic";
                        case "sans-serif-italic": return "sans-serif-bold-italic";
                        case "sans-serif-bold-italic": return "sans-serif-bold-italic";
                            //case "monospace": return "monospace";
                            //case "initial": return "initial";
                            //case "tailed": return "tailed";
                            //case "looped": return "looped";
                            //case "stretched": return "stretched";
                    };
                    break;

                case "monospace":
                    switch (mvar2)
                    {
                        case "normal": return "monospace";
                        //case "bold": return "bold";
                        //case "italic": return "italic";
                        //case "bold-italic": return "bold-italic";
                        //case "double-struck": return "double-struck";
                        //case "bold-fraktur": return "bold-fraktur";
                        //case "script": return "script";
                        //case "bold-script": return "bold-script";
                        //case "fraktur": return "fraktur";
                        //case "sans-serif": return "sans-serif";
                        //case "bold-sans-serif": return "bold-sans-serif";
                        //case "sans-serif-italic": return "sans-serif-italic";
                        //case "sans-serif-bold-italic": return "sans-serif-bold-italic";
                        case "monospace": return "monospace";
                            //case "initial": return "initial";
                            //case "tailed": return "tailed";
                            //case "looped": return "looped";
                            //case "stretched": return "stretched";
                    };
                    break;

                case "initial":
                    switch (mvar2)
                    {
                        case "normal": return "initial";
                        //case "bold": return "bold";
                        //case "italic": return "italic";
                        //case "bold-italic": return "bold-italic";
                        //case "double-struck": return "double-struck";
                        //case "bold-fraktur": return "bold-fraktur";
                        //case "script": return "script";
                        //case "bold-script": return "bold-script";
                        //case "fraktur": return "fraktur";
                        //case "sans-serif": return "sans-serif";
                        //case "bold-sans-serif": return "bold-sans-serif";
                        //case "sans-serif-italic": return "sans-serif-italic";
                        //case "sans-serif-bold-italic": return "sans-serif-bold-italic";
                        //case "monospace": return "monospace";
                        case "initial": return "initial";
                            //case "tailed": return "tailed";
                            //case "looped": return "looped";
                            //case "stretched": return "stretched";
                    };
                    break;

                case "tailed":
                    switch (mvar2)
                    {
                        case "normal": return "tailed";
                        //case "bold": return "bold";
                        //case "italic": return "italic";
                        //case "bold-italic": return "bold-italic";
                        //case "double-struck": return "double-struck";
                        //case "bold-fraktur": return "bold-fraktur";
                        //case "script": return "script";
                        //case "bold-script": return "bold-script";
                        //case "fraktur": return "fraktur";
                        //case "sans-serif": return "sans-serif";
                        //case "bold-sans-serif": return "bold-sans-serif";
                        //case "sans-serif-italic": return "sans-serif-italic";
                        //case "sans-serif-bold-italic": return "sans-serif-bold-italic";
                        //case "monospace": return "monospace";
                        //case "initial": return "initial";
                        case "tailed": return "tailed";
                            //case "looped": return "looped";
                            //case "stretched": return "stretched";
                    };
                    break;

                case "looped":
                    switch (mvar2)
                    {
                        case "normal": return "looped";
                        //case "bold": return "bold";
                        //case "italic": return "italic";
                        //case "bold-italic": return "bold-italic";
                        //case "double-struck": return "double-struck";
                        //case "bold-fraktur": return "bold-fraktur";
                        //case "script": return "script";
                        //case "bold-script": return "bold-script";
                        //case "fraktur": return "fraktur";
                        //case "sans-serif": return "sans-serif";
                        //case "bold-sans-serif": return "bold-sans-serif";
                        //case "sans-serif-italic": return "sans-serif-italic";
                        //case "sans-serif-bold-italic": return "sans-serif-bold-italic";
                        //case "monospace": return "monospace";
                        //case "initial": return "initial";
                        //case "tailed": return "tailed";
                        case "looped": return "looped";
                            //case "stretched": return "stretched";
                    };
                    break;

                case "stretched":
                    switch (mvar2)
                    {
                        case "normal": return "stretched";
                        //case "bold": return "bold";
                        //case "italic": return "italic";
                        //case "bold-italic": return "bold-italic";
                        //case "double-struck": return "double-struck";
                        //case "bold-fraktur": return "bold-fraktur";
                        //case "script": return "script";
                        //case "bold-script": return "bold-script";
                        //case "fraktur": return "fraktur";
                        //case "sans-serif": return "sans-serif";
                        //case "bold-sans-serif": return "bold-sans-serif";
                        //case "sans-serif-italic": return "sans-serif-italic";
                        //case "sans-serif-bold-italic": return "sans-serif-bold-italic";
                        //case "monospace": return "monospace";
                        //case "initial": return "initial";
                        //case "tailed": return "tailed";
                        //case "looped": return "looped";
                        case "stretched": return "stretched";
                    };
                    break;
            }

            return null;
        }

        protected bool IsTextSpace(XElement element)
        {
            if (element.Name.LocalName == "mtext")
            {
                return Regex.IsMatch(this.GetInnerXML(element), "^[\u00A0]+$");
            }
            return false;
        }

        private int CorrectElement(XElement element)
        {
            XAttribute type = element.Attribute("type");
            string pseudo_script = MathML._pseudo_script;//Remine#:84066 - add the MathML._pseudo_script
            if ((type != null) && (type.Value == "Spice3G")) type.Remove();
            if (!_normal_asterisk_to_superscript)
            {
                pseudo_script = MathML._pseudo_script.Replace("\u002A", string.Empty); //Spirit #:59473
                
                //MathML._pseudo_script.Replace("\u002A", string.Empty);
            }
            if (!skipsuperscriptforDegree)//501211
            {
                pseudo_script = MathML._pseudo_script.Replace("\u00B0", string.Empty);
            }
            if (!_prime_as_superscript)
            {
                pseudo_script = Regex.Replace(MathML._pseudo_script, "(\u2032|\u2033|\u2034|\u2035|\u2036|\u2037|\u2057|\u02B9|\u02BA)", string.Empty); //STAMS # 225114

            }
            #region Pseudo-script Characters (https://www.w3.org/TR/MathML3/chapter7.html#chars.pseudo-scripts)
            if (!string.IsNullOrWhiteSpace(pseudo_script))
            {
                Match ps = Regex.Match(element.Value, string.Format("^([^{0}]+)([{0}]+)$", pseudo_script));
                if (ps.Success)
                {

                    XElement msup = new XElement(this._mml + "msup");
                    msup.Add(new XElement(element.Name, new XAttribute("type", "Spice3G"), element.Attributes(), ps.Groups[1].Value));
                    msup.Add(new XElement(this._mml + "mo", element.Attributes(), ps.Groups[2].Value));
                    element.ReplaceWith(msup);

                    return 1;

                }
            }

            if (!string.IsNullOrWhiteSpace(pseudo_script)) //65743, 65744 - parsing "^([]+)$" - Unterminated [] set.
            {
                Match ps = Regex.Match(element.Value, string.Format("^([{0}]+)$", pseudo_script));
                if (ps.Success)
                {

                    bool check = true;

                    XNode previousNode = element.PreviousNode;

                    XElement parent = element.Parent;
                    while (parent != null)
                    {
                        if (previousNode == null) previousNode = parent.PreviousNode;
                        if (Regex.IsMatch(parent.Name.LocalName, @"^(msub|msup|msubsup|munderover|mover|munder)$"))
                        {
                            check = false;
                            break;
                        }
                        else if (Regex.IsMatch(parent.Name.LocalName, @"^(mrow|mstyle)$"))
                        { }
                        else
                        {
                            // 40217 - * for multi
                            if (element.Value.Equals("\u002A"))
                            {
                                if (previousNode != null && previousNode.NodeType == XmlNodeType.Element)
                                {
                                    XElement previousElement = previousNode as XElement;
                                    check = !Regex.IsMatch(previousElement.Name.LocalName, @"^(mfenced|mtable|mo)$");
                                }
                            }
                            break;
                        }
                        parent = parent.Parent;
                    }

                    if (check)
                    {
                        XElement msup = new XElement(this._mml + "msup");

                        msup.Add(new XElement(this._mml + "mrow"));
                        msup.Add(new XElement(this._mml + "mo", element.Attributes(), element.Nodes()));

                        element.ReplaceWith(msup);

                        return 1;
                    }
                }
            }
            #endregion

            if (Regex.IsMatch(element.Value, @"^([,\.]?\d+([,\.]\d+)*|[\u00BC-\u00BE\u2153-\u215E])$"))
            {
                if (element.Name.LocalName != "mn")
                {
                    element.ReplaceWith(new XElement(this._mml + "mn", new XAttribute("type", "Spice3G"), element.Attributes(), element.Nodes()));
                    return 1;
                }
                else
                {
                    Match match = Regex.Match(element.Value, @"^(\d+)(\.|,)$");
                    if (match.Success)
                    {
                        XElement mrow = new XElement(this._mml + "mrow");
                        mrow.Add(new XElement(element.Name, element.Attributes(), match.Groups[1].Value));
                        mrow.Add(new XElement(this._mml + "mo", element.Attributes(), match.Groups[2].Value));
                        element.ReplaceWith(mrow);
                    }
                    else
                    {
                        match = Regex.Match(element.Value, @"^(\.|,)(\d+)$");
                        if (match.Success)
                        {
                            XElement mrow = new XElement(this._mml + "mrow");
                            mrow.Add(new XElement(this._mml + "mo", element.Attributes(), match.Groups[1].Value));
                            mrow.Add(new XElement(element.Name, element.Attributes(), match.Groups[2].Value));
                            element.ReplaceWith(mrow);
                        }
                        else
                        {
                            match = Regex.Match(element.Value, @"^(\d{1,2})(,)(\d{1,2})$");
                            if (!match.Success) match = Regex.Match(element.Value, @"^(\d{4,})(,)(\d+)$");
                            if (!match.Success) match = Regex.Match(element.Value, @"^(\d+)(,)(\d{4,})$");
                            if (match.Success)
                            {
                                XElement mrow = new XElement(this._mml + "mrow");
                                mrow.Add(new XElement(element.Name, element.Attributes(), match.Groups[1].Value));
                                mrow.Add(new XElement(this._mml + "mo", element.Attributes(), match.Groups[2].Value));
                                mrow.Add(new XElement(element.Name, element.Attributes(), match.Groups[3].Value));
                                element.ReplaceWith(mrow);
                            }
                            else
                            {
                                match = Regex.Match(element.Value, @"^(\d+)(,)(.+)$");
                                if (match.Success)
                                {
                                    bool can = true;

                                    if (Regex.IsMatch(match.Groups[3].Value, @"\d+[,\d]*"))
                                    {
                                        can = false;
                                        {
                                            XNode NN = element.NextNode;
                                            if (NN != null && NN.NodeType == XmlNodeType.Element)
                                            {
                                                XElement NE = NN as XElement;
                                                if (Regex.IsMatch(NE.Value, @"^[\.,]?\d")) can = false;
                                            }
                                        }
                                        {
                                            XNode PN = element.PreviousNode;
                                            if (PN != null && PN.NodeType == XmlNodeType.Element)
                                            {
                                                XElement PE = PN as XElement;
                                                if (Regex.IsMatch(PE.Value, @"\d[\.,]?$")) can = false;
                                            }
                                        }
                                    }

                                    if (can)
                                    {
                                        XElement mrow = new XElement(this._mml + "mrow");
                                        mrow.Add(new XElement(element.Name, element.Attributes(), match.Groups[1].Value));
                                        mrow.Add(new XElement(this._mml + "mo", element.Attributes(), match.Groups[2].Value));
                                        mrow.Add(new XElement(element.Name, new XAttribute("type", "Spice3G"), element.Attributes(), match.Groups[3].Value));
                                        element.ReplaceWith(mrow);
                                        return 1;
                                    }
                                }
                            }
                        }
                    }
                }
                return 0;
            }

            if (Regex.IsMatch(element.Value, @"^([" + MathML._space + @"]+)$"))
            {
                float em = 0F;
                if (CommonMath.TryGetSpaceLength(element.Value, out em))
                    element.ReplaceWith(new XElement(this._mml + "mspace", new XAttribute("width", string.Format("{0}em", em))));
                else if (element.Name.LocalName != "mtext")
                    element.ReplaceWith(new XElement(this._mml + "mtext", element.Attributes(), element.Nodes()));
                return 0;
            }

            if (Regex.IsMatch(element.Value, @"^(\p{Sc})$"))
            {
                if (element.Name.LocalName != "mtext")
                    element.ReplaceWith(new XElement(this._mml + "mtext", element.Attributes(), element.Nodes()));
                return 0;
            }

            if (!Regex.IsMatch(element.Value, @"^[\u2202\u2206\u2207]+$"))
            {
                // <mml:mtext stretchy="true">&#x00AF;</mml:mtext> :: \p{Sk} added
                // <mml:mtext stretchy='true'>&#x2323;</mml:mtext> :: list added \u005E\u007E\u00A8\u00AF\u02D9\u02DC\u2061\u20DB\u20DC\u2190\u2192\u2194\u21BC\u21BD\u21C0\u21C1\u222B\u222C\u222D\u222E\u222F\u2230\u2232\u2233\u2322\u2323\u23B4\u23B5\u23DE\u23DF\u23E0
                // \u02B9\u02BA
                if (Regex.IsMatch(element.Value, @"^(" + MathML._trigonometry + @"|\p{P}|\p{Sm}|\p{Sk}|\p{P}|\p{M}|[\u005E\u007E\u00A8\u00AF\u02B9\u02BA\u02D9\u02DC\u2061\u20DB\u20DC\u2190\u2192\u2194\u21BC\u21BD\u21C0\u21C1\u222B\u222C\u222D\u222E\u222F\u2230\u2232\u2233\u2322\u2323\u23B4\u23B5\u23DE\u23DF\u23E0])$"))
                {
                    // if (element.Name.LocalName != "mo" && element.Value.Trim () != "‐")
                    if (element.Name.LocalName != "mo")
                        element.ReplaceWith(new XElement(this._mml + "mo", element.Attributes(), element.Nodes()));
                    return 0;
                }
            }

            if (Regex.IsMatch(element.Value, @"^[\p{L}\u2202]+$")) // Spirit :: 49231 :: removed \u2207 //STAMS::362316 removed \u2206
            {
                if ((element.Name.LocalName == "mo") || (element.Name.LocalName == "mn"))
                {
                    element.ReplaceWith(new XElement(this._mml + "mtext", new XAttribute("type", "Spice3G"), element.Attributes(), element.Nodes()));
                    return 1;
                }
                else if (string.IsNullOrWhiteSpace(this._common_text))
                { }
                else if (element.Name.LocalName == "mtext")
                {
                    if (Regex.IsMatch(element.Value, "^(" + this._common_text + ")$", RegexOptions.IgnoreCase))
                    { }
                    else if (element.Value.Length < 4)
                    {
                        XElement mi = new XElement(this._mml + "mi", new XAttribute("type", "Spice3G"), element.Attributes(), element.Nodes());
                        XAttribute mathvariant = mi.Attribute("mathvariant");
                        if (mathvariant == null) mi.SetAttributeValue("mathvariant", "normal");
                        element.ReplaceWith(mi);
                        return 1;
                    }
                }
                else if (element.Name.LocalName == "mi")
                {
                    if (Regex.IsMatch(element.Value, "^(" + this._common_text + ")$", RegexOptions.IgnoreCase))
                    {
                        element.ReplaceWith(new XElement(this._mml + "mtext", element.Attributes(), element.Nodes()));
                    }
                    else if (element.Value.Length > 3 && this._mi_as_mtext)
                    {
                        element.ReplaceWith(new XElement(this._mml + "mtext", new XAttribute("type", "Spice3G"), element.Attributes(), element.Nodes()));
                        return 1;
                    }
                }
                return 0;
            }

            switch (element.Name.LocalName)
            {
                case "mo":
                    if (Regex.IsMatch(element.Value, @"^[^\p{L}\u2202\d]$")) // Spirit :: 49231 :: removed \u2207 //STAMS::362316 removed \u2206
                    {
                        return 0;
                    }
                    else
                    {
                        element.ReplaceWith(new XElement(this._mml + "mtext", new XAttribute("type", "Spice3G"), element.Attributes(), element.Nodes()));
                        return 1;
                    }

                case "mn":
                    if (Regex.IsMatch(element.Value, @"^([\d\.]+|[\u00BC-\u00BE\u2153-\u215E])$"))
                    {
                        return 0;
                    }
                    else
                    {
                        element.ReplaceWith(new XElement(this._mml + "mtext", new XAttribute("type", "Spice3G"), element.Attributes(), element.Nodes()));
                        return 1;
                    }

                case "mi":
                case "mtext":
                    #region space around
                    {
                        Match match = Regex.Match(element.Value, @"^([" + MathML._space + @"]+)(.+?)$");
                        if (match.Success)
                        {
                            XElement mrow = new XElement(this._mml + "mrow");

                            float em = 0F;
                            if (CommonMath.TryGetSpaceLength(match.Groups[1].Value, out em))
                                mrow.Add(new XElement(this._mml + "mspace", new XAttribute("width", string.Format("{0}em", em))));
                            else
                                mrow.Add(new XElement(this._mml + "mtext", element.Attributes(), match.Groups[1].Value));

                            mrow.Add(new XElement(element.Name, new XAttribute("type", "Spice3G"), element.Attributes(), match.Groups[2].Value));

                            element.ReplaceWith(mrow);

                            return 1;
                        }
                        else
                        {
                            match = Regex.Match(element.Value, @"^(.+?)([" + MathML._space + @"]+)$");

                            if (match.Success)
                            {
                                XElement mrow = new XElement(this._mml + "mrow");

                                mrow.Add(new XElement(element.Name, new XAttribute("type", "Spice3G"), element.Attributes(), match.Groups[1].Value));

                                float em = 0F;
                                if (CommonMath.TryGetSpaceLength(match.Groups[2].Value, out em))
                                    mrow.Add(new XElement(this._mml + "mspace", new XAttribute("width", string.Format("{0}em", em))));
                                else
                                    mrow.Add(new XElement(this._mml + "mtext", element.Attributes(), match.Groups[2].Value));

                                element.ReplaceWith(mrow);

                                return 1;
                            }
                            else
                            {
                                match = Regex.Match(element.Value, @"^(.+?)([" + MathML._space + @"]+)(.+?)$");

                                if (match.Success)
                                {
                                    XElement mrow = new XElement(this._mml + "mrow");

                                    mrow.Add(new XElement(element.Name, new XAttribute("type", "Spice3G"), element.Attributes(), match.Groups[1].Value));

                                    float em = 0F;
                                    if (CommonMath.TryGetSpaceLength(match.Groups[2].Value, out em))
                                        mrow.Add(new XElement(this._mml + "mspace", new XAttribute("width", string.Format("{0}em", em))));
                                    else
                                        mrow.Add(new XElement(this._mml + "mtext", element.Attributes(), match.Groups[2].Value));

                                    mrow.Add(new XElement(element.Name, new XAttribute("type", "Spice3G"), element.Attributes(), match.Groups[3].Value));

                                    element.ReplaceWith(mrow);

                                    return 1;
                                }
                            }
                        }
                    }
                    #endregion
                    #region brace within Text for texttomathml update
                    Match match1 = Regex.Match(element.Value, @"(.*?)(\(|\[)(.*)");
                    if (match1.Success && !string.IsNullOrEmpty ( match1.Groups[3].Value) &&  !string.IsNullOrEmpty(match1.Groups[1].Value))
                    {
                        XElement mrow = new XElement(this._mml + "mrow");

                        mrow.Add(new XElement(element.Name, new XAttribute("type", "Spice3G"), element.Attributes(), match1.Groups[1].Value));
                        mrow.Add(new XElement(this._mml + "mo", new XAttribute("type", "Spice3G"), element.Attributes(), match1.Groups[2].Value));
                        mrow.Add(new XElement(element.Name, new XAttribute("type", "Spice3G"), element.Attributes(), match1.Groups[3].Value));
                        element.ReplaceWith(mrow);

                        return 1;
                    }
                    #endregion
                    // surrogate character
                    if (Regex.IsMatch(element.Value, "[\uD800-\uDBFF]")) return 0;

                    #region punctuations
                    {
                        Match match = Regex.Match(element.Value, @"^([^\p{L}\u2202\u2206\u2207\d])(.+?)$");
                        if (match.Success)
                        {
                            XElement mrow = new XElement(this._mml + "mrow");

                            mrow.Add(new XElement(this._mml + "mo", new XAttribute("type", "Spice3G"), element.Attributes(), match.Groups[1].Value));
                            mrow.Add(new XElement(element.Name, new XAttribute("type", "Spice3G"), element.Attributes(), match.Groups[2].Value));

                            element.ReplaceWith(mrow);

                            return 1;
                        }
                        else
                        {
                            match = Regex.Match(element.Value, @"^(.+?)([^\p{L}\u2202\u2206\u2207\d])$");

                            if (match.Success)
                            {
                                XElement mrow = new XElement(this._mml + "mrow");

                                mrow.Add(new XElement(element.Name, new XAttribute("type", "Spice3G"), element.Attributes(), match.Groups[1].Value));
                                mrow.Add(new XElement(this._mml + "mo", new XAttribute("type", "Spice3G"), element.Attributes(), match.Groups[2].Value));

                                element.ReplaceWith(mrow);

                                return 1;
                            }
                            else
                            {
                                match = Regex.Match(element.Value, @"^(.+?)(\P{L})(.+?)$");

                                if (match.Success)
                                {
                                    XElement mrow = new XElement(this._mml + "mrow");

                                    mrow.Add(new XElement(element.Name, new XAttribute("type", "Spice3G"), element.Attributes(), match.Groups[1].Value));
                                    mrow.Add(new XElement(this._mml + "mo", new XAttribute("type", "Spice3G"), element.Attributes(), match.Groups[2].Value));
                                    mrow.Add(new XElement(element.Name, new XAttribute("type", "Spice3G"), element.Attributes(), match.Groups[3].Value));

                                    element.ReplaceWith(mrow);
                                    return 1;
                                }
                                else
                                {
                                    if (Regex.IsMatch(element.Value, @"^[^\p{L}\u2202\u2206\u2207\d]$"))
                                    {
                                        element.ReplaceWith(new XElement(this._mml + "mo", new XAttribute("type", "Spice3G"), element.Attributes(), element.Nodes()));
                                        return 1;
                                    }
                                }
                            }
                        }
                    }
                    #endregion
                    
                    break;
            }

            return 0;
        }

        private int CorrectElement(ref XDocument document, string path = "//mml:*[text()]")
        {
            int count = 0;
            foreach (XElement element in document.XPathSelectElements(path, this._nsm).Reverse())
            {
                if (!WordtoXmlconversion.XML_Utility.IsEmptyElement(element) && !element.HasElements)
                {
                    switch (element.Name.LocalName)
                    {
                        case "mo":
                        case "mn":
                        case "mi":
                        case "mtext":
                            count += this.CorrectElement(element);
                            break;
                    }
                }
            }

            if (count > 0) count += this.CorrectElement(ref document, "//mml:*[text() and @type='Spice3G']");
            return count;
        }

        private bool CheckForIdenticalAttributes(XElement element1, XElement element2)
        {
            Dictionary<XName, string> attributes = new Dictionary<XName, string>();

            foreach (XAttribute attribute in element1.Attributes())
            { attributes.Add(attribute.Name, attribute.Value); }

            foreach (XAttribute attribute in element2.Attributes())
            {
                string value = string.Empty;
                if (attributes.TryGetValue(attribute.Name, out value))
                {
                    if (attribute.Value != value) return false;
                    attributes.Remove(attribute.Name);
                }
                else
                {
                    return false;
                }
            }

            return attributes.Count == 0;
        }

        private int CombineWithNext(ref XDocument document, string path, Regex skip = null, bool includeSpace = false, bool includeDot = false)
        {
            int count = 0;
            foreach (XElement element in document.XPathSelectElements(path, this._nsm).Reverse())
            {
                if (this.CombineWithNext(element, new Regex(@"^(\.)$"), includeSpace, includeDot))
                    ++count;
            }
            return count;
        }

        private bool CombineWithNext(XElement element, Regex skipValue, bool includeSpace, bool includeDot)
        {
            if (element == null) return false;

            XNode node = element.NextNode;
            if (node != null)
            {
                if (node.NodeType == XmlNodeType.Element)
                {
                    XElement sibling = node as XElement;
                    if (element.Name == sibling.Name)
                    {
                        if (skipValue != null)
                        {
                            if (skipValue.IsMatch(sibling.Value)) return false;
                        }
                        if (this.CheckForIdenticalAttributes(element, sibling))
                        {
                            element.Add(sibling.Nodes());
                            sibling.Remove();
                            return true;
                        }
                        //else if (element.Name.LocalName == "mtext")
                        //{
                        //    if (this.IsTextSpace(element) || this.IsTextSpace(sibling))
                        //    {
                        //        element.Add(sibling.Nodes());
                        //        sibling.Remove();
                        //        return true;
                        //    }
                        //}
                    }
                    else if (includeSpace)
                    {
                        if (sibling.Name.LocalName == "mspace")
                        {
                            float width = this.MSpaceWidth(sibling);
                            if (width != float.PositiveInfinity)
                            {
                                if (width <= 0.25)
                                {
                                    XNode nextNode = node.NextNode;
                                    if (nextNode != null)
                                    {
                                        if (nextNode.NodeType == XmlNodeType.Element)
                                        {
                                            XElement nextSibling = nextNode as XElement;
                                            if (element.Name == nextSibling.Name)
                                            {
                                                if (skipValue != null)
                                                {
                                                    if (skipValue.IsMatch(nextSibling.Value)) return false;
                                                }
                                                if (this.CheckForIdenticalAttributes(element, nextSibling))
                                                {
                                                    element.Add(sibling.Nodes());
                                                    string space = string.Empty;
                                                    if (CommonMath.TryGetSpaceString(width, out space))
                                                    {
                                                        if (space == "\u00A0" && element.Name.LocalName == "mtext")
                                                            element.Add(new XText(" "));
                                                        else
                                                            element.Add(new XText(space));
                                                    }
                                                    element.Add(nextSibling.Nodes());

                                                    sibling.Remove();
                                                    nextSibling.Remove();
                                                    return true;
                                                }
                                            }
                                        }
                                    }
                                }
                            }
                        }
                    }
                }
            }

            if (includeDot)
            {
                node = element.PreviousNode;
                if (node != null)
                {
                    if (node.NodeType == XmlNodeType.Element)
                    {
                        XElement sibling = node as XElement;
                        if (sibling.Value == ".")
                        {
                            bool add = true;

                            XNode PN = node.PreviousNode;
                            if (PN != null && PN.NodeType == XmlNodeType.Element)
                            {
                                XElement PE = PN as XElement;
                                add = PE.Name.LocalName.Equals("mo");
                            }

                            if (add && this.CheckForIdenticalAttributes(element, sibling))
                            {
                                element.AddFirst(sibling.Nodes());
                                sibling.Remove();
                                return true;
                            }
                        }
                    }
                }
            }

            return false;
        }

        private float MSpaceWidth(XElement element)
        {
            if (element != null)
            {
                if (element.Name.LocalName == "mspace")
                {
                    XAttribute width = element.Attribute("width");
                    if (width == null || string.IsNullOrWhiteSpace(width.Value))
                    {
                        return 0;
                    }
                    else
                    {
                        Match M1 = Regex.Match(width.Value, @"^(\P{L}+?)(em|)$", RegexOptions.IgnoreCase);
                        if (M1.Success)
                        {
                            float val = 0;
                            if (float.TryParse(M1.Groups[1].Value, out val)) return val;
                        }
                        else
                        {
                            M1 = Regex.Match(width.Value, @"^(\P{L}+?)(pt)$", RegexOptions.IgnoreCase);
                            if (M1.Success)
                            {
                                // 1 em = 11.955168 pt
                                float val = 0;
                                if (float.TryParse(M1.Groups[1].Value, out val)) return val / 11.955168f;
                            }
                        }
                    }
                }
            }

            return float.PositiveInfinity;
        }

        private bool RemoveMSpace(XElement element, float limit)
        {
            float width = this.MSpaceWidth(element);
            if (width != float.PositiveInfinity)
            {
                if (Math.Abs(width) < 0.5)
                {
                    element.ReplaceWith(new XElement(this._mml + "mrow"));
                    return true;
                }
            }
            return false;
        }

        private int Split(ref XDocument document, string path)
        {
            int count = 0;

            foreach (XElement element in document.XPathSelectElements(path, this._nsm).Reverse())
            {
                if (this.Split(element)) ++count;
            }

            return count;
        }

        private bool Split(XElement element)
        {
            int count = 0;

            if (element != null)
            {
                if (!string.IsNullOrEmpty(element.Value) && element.Value.Length > 1 && !Regex.IsMatch(element.Value, @"^(" + MathML._trigonometry + @")$") && !Regex.IsMatch(element.Value, @"^(" + this._common_text + @")$", RegexOptions.IgnoreCase))
                {
                    XAttribute attribute = element.Attribute("mathvariant");
                    if (attribute == null) element.SetAttributeValue("mathvariant", this.IsItalicElement(element) ? "italic" : "normal");

                    foreach (XNode child in element.Nodes().Reverse())
                    {
                        if (child.NodeType == XmlNodeType.Text)
                        {
                            XText text = child as XText;

                            XElement mrow = new XElement(this._mml + "mrow");

                            foreach (char c in text.Value)
                            {
                                mrow.Add(new XElement(element.Name, element.Attributes(), c));
                            }

                            foreach (XElement GC in mrow.Elements().Reverse())
                            {
                                switch (GC.Name.LocalName)
                                {
                                    case "mo":
                                    case "mn":
                                    case "mi":
                                    case "mtext":
                                        this.CorrectElement(GC);
                                        break;
                                }
                            }

                            mrow.Elements().Attributes("type").Remove();

                            child.ReplaceWith(mrow);

                            ++count;
                        }
                    }

                    if (count > 0) element.ReplaceWith(new XElement(this._mml + "mrow", element.Nodes()));
                }
            }

            return count != 0;
        }

        #region Spirit #: 54601
        private bool CheckFenced(XElement element)
        {
            bool pre = false, next = false;
            XNode pNode = element.PreviousNode;
            XNode nNode = element.NextNode;
            if (pNode != null)
            {
                if (pNode.NodeType == XmlNodeType.Element)
                {
                    XElement P1 = pNode as XElement;
                    if (P1.Name.LocalName == "mn") { pre = true; }
                }
            }
            if (nNode != null)
            {
                if (nNode.NodeType == XmlNodeType.Element)
                {
                    XElement N1 = nNode as XElement;
                    if (N1.Name.LocalName == "mn") { next = true; }
                }
            }
            if (!pre && !next)
            { return false; }
            else
            { return true; }
        }
        #endregion
    }
}
