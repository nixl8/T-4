using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Xml;
using System.Xml.Linq;
using System.Runtime.InteropServices;
using DocumentFormat.OpenXml.ExtendedProperties;
using System.IO;

namespace WordtoXmlconversion
{
    public class LinkableObject
    {
        private readonly int _count = 0;

        int _level = 0;
        int _sequence = 0;

        public string _range = null;
        public string  _control = null;
        public List<XElement> _elements = null;
        public List<string> _names = null;
        public string _label { get; set; } = String.Empty;
        public string _prefix { get; set; } = String.Empty;
        public string _prefix_sort { get; set; } = string.Empty;
        public string _number { get; set; } = String.Empty;
        public string _id { get; set; } = String.Empty;        
        string _value { get; set; } = string.Empty;
        public string _firstPage { get; set; } = string.Empty;
        public string _lastPage { get; set; } = string.Empty;
        public string _referenceType { get; set; } = "other";
        public string _rTitle { get; set; } = string.Empty;
      
        XElement  _xElement = null;
       
        public bool _isInstitution { get; set; } = false;
        public bool _italizeName { get; set; } = false;
        public bool _isHyperlink { get; set; } = false;
        public string _lang { get; set; } = "en";
        public string _katritzkyLabel { get; set; } = string.Empty;
        public string _apaAuthorName { get; set; } = string.Empty;
        public string _apaFirstNameInitials { get; set; } = string.Empty;
        public string _xmlLabel { get; set; } = string.Empty;

        public string Label { get { return this._label; } }
        public string Prefix { get { return this._prefix; } }
        public string Number { get { return this._number; }  }
        public string ID { get { return this._id; } }
        public string Value { get { return this._value; } }
        public string FirstPage { get { return this._firstPage; } }
        public string LastPage { get { return this._lastPage; } }
        public string ReferenceType { get { return this._referenceType; } }

       
        public XElement Control { get { return this._xElement; } }
      
        public bool IsInstitution { get { return this._isInstitution; } }
        public bool ItalizeName { get { return this._italizeName; } }
        //public bool IsHyperlink { get { return this._isHyperlink; } }
        //public List<XElement> Elements { get { return this._elements; } }
        public string APAAuthorName { get { return this._apaAuthorName; } }

        public string APAFirstNameInitials { get { return this._apaFirstNameInitials; } }

        public string KatritzkyLabel { get { return this._katritzkyLabel; } }

        public string XMLLabel { get { return this._xmlLabel; } }

        public LinkableObject()
        { }

        public LinkableObject(List<string> names, string prefix, string number, string id, bool isInstitution, bool italizeName, string lang, string apaAuthorName = null, string apaFirstNameInitials = null)
        {
            this._prefix = this._prefix_sort = prefix;
            this._number = number;
            this._id = id;
            this._names = names;
            this._isInstitution = isInstitution;
            ///this._sequence = ++LinkableObject._count;
            this._italizeName = italizeName;
            this._lang = lang;
            this._apaAuthorName = apaAuthorName;
            this._apaFirstNameInitials = apaFirstNameInitials;
        }
        public LinkableObject( string prefix, string number, string id, XElement xEle)
        {
            this._prefix = this._prefix_sort = prefix;
            this._number = number;
            this._id = id.ToString();
        }
        public LinkableObject(XElement xEle , string rTitle, string id , string lang)
        {
            this._xElement = xEle;
            this._id = id;
            this._lang = lang;
            this._rTitle = rTitle;
        }
        public LinkableObject(XElement xEle, string rTitle, string id, string lang,string label)
        {
            this._xElement = xEle;
            this._id = id;
            this._lang = lang;
            this._rTitle = rTitle;
            this._label = label;
        }
        public LinkableObject(XElement xEle, List<XElement> prefixes, string id, string year, bool isInstitution, bool italizeName, string lang, string firstPage, string lastPage, string referenceType)
        {
            this._xElement = xEle;
            this._elements = prefixes;
            this._id = id;
            this._sequence = ++_count;
            this._number = year; 
            this._isInstitution = isInstitution; 
            this._italizeName = italizeName;
            this._lang = lang;
            this._firstPage = firstPage;
            this._lastPage = lastPage;
            this._referenceType = referenceType;
        }

        public LinkableObject(string prefix, string number, string id, int level, string lang, bool hyperlinkRequired = false)
        {
            this._prefix = this._prefix_sort = prefix;
            this._number = LinkableObject.CleanNumber(number);
            this._label = String.Format("{0} {1}", this._prefix, this._number).Trim();
            this._id = id;
            this._level = level;
            this._sequence = ++_count;
            this._isHyperlink = hyperlinkRequired;
            this._lang = lang;
            this._apaAuthorName = APAAuthorName;
            this._apaFirstNameInitials = APAFirstNameInitials;
        }

        public LinkableObject(string prefix, string number, string id, int level, XElement xEle, string lang)
        {
            this._prefix = this._prefix_sort = prefix;
            this._number = LinkableObject.CleanNumber(number);
            this._label = String.Format("{0} {1}", this._prefix, this._number).Trim();
            this._id = id;
            this._level = level;

            this._sequence = ++_count;
            this._xElement = xEle;
            this._lang = lang;
            this._apaAuthorName = APAAuthorName;
            this._apaFirstNameInitials = APAFirstNameInitials;
        }

        public LinkableObject(string prefix, string number, string lang)
        {
            this._prefix = this._prefix_sort = prefix;
            this._number = LinkableObject.CleanNumber(number);
            this._label = "";// String.Format("{0}\t{1}", this._number, LinkableObject.CleanTitle(para.Range.Text));
                      

            this._sequence = ++_count;
            this._lang = lang;
            this._apaAuthorName = APAAuthorName;
            this._apaFirstNameInitials = APAFirstNameInitials;
        }

       
        public LinkableObject(string label, string prefix, string id, string lang)
        {
            this._label = this._number = LinkableObject.CleanTitle(label);
            this._prefix = this._prefix_sort = prefix;
            this._id = id;
            this._lang = lang;
        }

        public LinkableObject(string label, string value, string prefix, string id, int i, string lang)
        {
            this._prefix = this._prefix_sort = prefix;
            this._value = label;
            this._number = value;
            this._label = String.Format("{0} {1}", this._number, this._value).Trim();
            this._id = id;
            this._lang = lang;
        }
        public LinkableObject(string control, List<XElement> prefixes, string number, string id, string year, bool isInstitution, bool italizeName, string lang, string firstPage, string lastPage, string referenceType)
        {
            this._control = control;
            this._elements = prefixes;
            this._range = number;
            this._id = id;
            this._sequence = ++_count;
            this._number = year; //added for external link
            this._isInstitution = isInstitution;
            this._italizeName = italizeName;
            this._lang = lang;
            this._firstPage = firstPage;
            this._lastPage = lastPage;
            this._referenceType = referenceType;
        }
        public LinkableObject(string label, string value, string prefix, string id, string lang)
        {
            this._prefix = prefix;
            this._value = LinkableObject.CleanTitle(label);
            this._number = value;
            this._label = String.Format("{0}\t{1}", this._number, this._value).Trim();
            this._id = id;
            this._lang = lang;
        }

        public LinkableObject(string label,string lang,string katritskyLabel,int i,string ID)//Spirit 59925
        {
            this._label = this._number = LinkableObject.CleanTitle(label);
            this._lang = lang;
            this._katritzkyLabel = katritskyLabel;
            this._id = ID;
        }

        
       
      

        public static string CleanTitle(string title)
        {
            if (String.IsNullOrWhiteSpace(title)) return String.Empty;
            title = Regex.Replace(title, @"[\r\n]+", String.Empty);
            title = Regex.Replace(title, @"[\s]+", " ");
            return title.Trim();
        }

        public static string CleanNames(string names, bool ignoreLowerCasePrefix)
        {
            names = WordtoXmlconversion.Strings.CleanString(names);
            ///names = Regex.Replace(names, @" (and|&) ", " ", RegexOptions.IgnoreCase);
            names = Regex.Replace(names, @"\b(et\s*al)\b\.?", "zzzzz", RegexOptions.IgnoreCase);
            names = Regex.Replace(names, @"[<>,; ]+", " ");
            //if (ignoreLowerCasePrefix) names = Regex.Replace(names, string.Format(@"^({0})", SpiceBase._particle), string.Empty);   //names = Regex.Replace(names, @"^[\p{Ll}\s']+", String.Empty); - 38306
            if (ignoreLowerCasePrefix) names = Regex.Replace(names, string.Format(@"^(({0})(([\s])({0}))?)\b", SpiceBase._particle), string.Empty); //updated based on the spirit request 65621 by praveen::203699
            return names.Trim();
        }

        public static string CleanNumber(string number)
        {
            if (String.IsNullOrEmpty(number)) return String.Empty;

            string tmp = number.Trim();

            tmp = Regex.Replace(tmp, @"[:\.]$", String.Empty);
            tmp = Regex.Replace(tmp, @"^\(?([^\(\)]*?)\)$", "$1");
            tmp = Regex.Replace(tmp, @"^\[?([^\[\]]*?)\]$", "$1");
            tmp = Regex.Replace(tmp, @"^\{?([^\{\}]*?)\}$", "$1");
            tmp = Regex.Replace(tmp, @"^\u2329?([^\u2329\u232A]*?)\u232A$", "$1");

            #region spirit 40122
            if (Regex.IsMatch(tmp, @"^(\[.+\]|\(.+\)|\{.+\}|[\u2329].+[\u232A])$"))
            {
                if (CheckIsPairedDelimiters(tmp, new List<string> {@"\(\)", @"\[\]", @"\{\}", @"\u2329\u232A" }))
                {
                    tmp = tmp.Substring(1, tmp.Length - 2);
                }
            }
            #endregion

            return tmp == number ? number : LinkableObject.CleanNumber(tmp);
        }

        public static bool CheckIsPairedDelimiters(string content, List<string> pairs)
        {
            content = Regex.Replace(content, string.Format(@"[^{0}]", string.Join("", pairs)), string.Empty);

            do
            {
                string tempString = content;
                content = Regex.Replace(content, string.Format(@"({0})+",  string.Join("|", pairs)), string.Empty);
                if (tempString == content) break;
            }
            while (true);

            return string.IsNullOrEmpty(content);
        }

        public static void CleanNumber(XElement number)
        {
            string temp = number.Value;

            string open = string.Empty;
            string clos = string.Empty;

            if (Regex.IsMatch(temp, @"^[ ]+"))
            {
                open = @"^[ ]+";
            }
            else if (Regex.IsMatch(temp, @"[ ]$"))
            {
                clos = @"[ ]+$";
            }
            else if (Regex.IsMatch(temp, @"[:\.]$"))
            {
                clos = @"[:\.]+$";
            }
            else if (Regex.IsMatch(temp, @"^\(?([^\(\)]*?)\)$"))
            {
                open = @"^[\(]+";
                clos = @"[\)]+$";
            }
            else if (Regex.IsMatch(temp, @"^\[?([^\[\]]*?)\]$"))
            {
                open = @"^[\[]+";
                clos = @"[\]]+$";
            }
            else if (Regex.IsMatch(temp, @"^\{?([^\{\}]*?)\}$"))
            {
                open = @"^[\{]+";
                clos = @"[\}]+$";
            }
            else if (Regex.IsMatch(temp, @"^\u2329?([^\u2329\u232A]*?)\u232A$"))
            {
                open = @"^[\u2329]+";
                clos = @"[\u232A]+$";
            }
            else
            {
                return;
            }

            if (!string.IsNullOrEmpty(open))
            {
                foreach (XText text in number.DescendantNodes().OfType<XText>().ToList())
                {
                    if (string.IsNullOrEmpty(text.Value)) continue;

                    Match match = Regex.Match(text.Value, open);
                    if (!match.Success)
                        break;
                    else if (text.Value == match.Value)
                        text.Remove();
                    else
                    {
                        text.Value = text.Value.Substring(match.Index + match.Length);
                        break;
                    }
                }
            }

            if (!string.IsNullOrEmpty(clos))
            {
                foreach (XText text in number.DescendantNodes().OfType<XText>().Reverse())
                {
                    if (string.IsNullOrEmpty(text.Value)) continue;

                    Match match = Regex.Match(text.Value, clos);
                    if (!match.Success)
                        break;
                    else if (text.Value == match.Value)
                        text.Remove();
                    else
                    {
                        text.Value = text.Value.Substring(0, match.Index);
                        break;
                    }
                }
            }

            if (temp == number.Value) return;

            LinkableObject.CleanNumber(number);
        }

        public static string CleanPrefix(string value)
        {
            if (String.IsNullOrWhiteSpace(value)) return string.Empty;

            string temp = value.Trim();
            ///temp = Regex.Replace(temp, @"^(equation\s*|eq\s*|formula\s*|step\s*)", string.Empty, RegexOptions.IgnoreCase);
            temp = Regex.Replace(temp, @"^(equation[\.\s]*|eq[\.\s]*|formula[\.\s]*|step[\.\s]*)", string.Empty, RegexOptions.IgnoreCase); // spirit 31654
            return temp.Trim();
        }

        static void SortByPrefix(ref List<LinkableObject> objs, bool ignoreLowerCasePrefix)
        {
            List<string> keys = new List<string>();
            
            foreach (LinkableObject obj in objs)
            {
                keys.Add(LinkableObject.CleanNames(obj._prefix_sort, ignoreLowerCasePrefix));
            }

            LinkableObject.Sort(ref objs, ref keys);
        }

        static void SortByNumber(ref List<LinkableObject> objs, bool bYND)
        {
            List<string> keys = new List<string>();
            foreach (LinkableObject obj in objs)
            {
                string s0 = WordtoXmlconversion.Strings.CleanString(obj._number);
                if (s0 == "n.d." && bYND) s0 = "1000";
                keys.Add(s0);
            }
            LinkableObject.Sort(ref objs, ref keys, true);
        }

        static void SortByNames(ref List<LinkableObject> objs, bool ignoreLowerCasePrefix = false)
        {
            List<string> keys = new List<string>();
            foreach (LinkableObject obj in objs)
            { keys.Add(LinkableObject.CleanNames(String.Join("; ", obj._names), ignoreLowerCasePrefix)); }
            LinkableObject.Sort(ref objs, ref keys);
        }

        static void Sort(ref List<LinkableObject> objs, ref List<string> keys, bool length = false)
        {
            int l = 0, u = objs.Count - 1;
            for (int i = (u - 1); i >= l; i--)
            {
                int p = l - 1;
                for (int j = l; j <= i; j++)
                {
                    if (string.Compare(keys[j], keys[j + 1], true) > 0)
                    {
                        bool can = true;

                        if (length && keys[j].Length < keys[j + 1].Length && (Regex.IsMatch(keys[j], @"^\d{4}\D+$") && Regex.IsMatch(keys[j + 1], @"^\d{4}\D+$")))
                        {
                            if (keys[j].Substring(0, 4) == keys[j + 1].Substring(0, 4))
                                can = false;
                        }

                        if (can)
                        {
                            LinkableObject obj = objs[j];
                            objs[j] = objs[j + 1];
                            objs[j + 1] = obj;

                            string key = keys[j];
                            keys[j] = keys[j + 1];
                            keys[j + 1] = key;
                        }
                        else
                        {
                            p++;
                        }
                    }
                    else
                    {
                        p++;
                    }
                }
                if (p == i) break;
            }
        }

        public static string GetCitationLabel(XDocument xDoc)
        {
            {
                Dictionary<string, string> properties = null; //Log.CustomXML.GetControlProperties(control, new List<string> { "id", "name", "year" });
                if (properties != null)
                {
                    string name = string.Empty, year = string.Empty;
                    properties.TryGetValue("name", out name);
                    properties.TryGetValue("year", out year);
                    if (!string.IsNullOrEmpty(name) && !string.IsNullOrEmpty(year))
                        return string.Format("{0} ({1})", name, year);
                }
            }

            {
               // Change author query formatting
                string label = null;// Regex.Replace(control.Title, @"^(B\d+_)", string.Empty).Replace(" & ", " and ");
                int i = label.LastIndexOf(",");
                if (i > 0)
                {
                    label = string.Format("{0} ({1})", label.Substring(0, i), label.Substring(i + 1).Trim());
                }
                return label;
            }
        }

        public static void SetNameYear(ref List<LinkableObject> objs, int min, int max, bool distinct, bool includeFamilyName, bool ignoreLowerCasePrefix, bool all, bool updateYear, XDocument doc, ref WordtoXmlconversion.JobInfo pathInfo,  bool updateYearSuffixInReference = false, string BibliographyStyle = "", bool APASpecial = false, bool APA7Edition = false, bool bYearND = false)
        {
            if (objs.Count == 0) return;
            string sEtalFormat = "";// pathInfo.ClientPreferences.GetValue("EtalFormats", string.Empty);
            #region Initialize
            foreach (LinkableObject obj in objs.ToList())
            {
                if (obj._names == null) obj._names = new List<string>(); else obj._names.Clear();

                if (obj._elements != null)
                {
                    foreach (XElement element in obj._elements)
                    {
                        if (element.Name.LocalName == "name")
                        {
                            string fnm = String.Empty, suf = String.Empty, snm = String.Empty, par = String.Empty;
                            foreach (XAttribute attribute in element.Attributes())
                            {
                                switch (attribute.Name.LocalName)
                                {
                                    case "fnm": fnm = WordtoXmlconversion.Strings.InitialsFormat(attribute.Value, true, false, false); break; //spirit 29969 :: included initial format 
                                    case "suf": if (pathInfo != null && pathInfo.Client.ToUpper() == "FRONTIERS") { if (!Regex.IsMatch(attribute.Value, @"^(sr\.|jr\.)$", RegexOptions.IgnoreCase)) suf = attribute.Value; } else suf = attribute.Value; break;//242207-Frontiers
                                    case "snm": snm = attribute.Value; break;
                                    case "par": par = attribute.Value; break;
                                }
                            }
                            ///obj._names.Add(LinkableObject.CleanTitle(String.Format(includeFamilyName ? "{1}, {0}" : "{1}", fnm, String.Format("{1} {2} {0}", pre, snm, par).Trim())));
                            obj._names.Add(LinkableObject.CleanTitle(String.Format(includeFamilyName ? "{1}< {0}>" : "{1}", fnm, String.Format("{1} {2} {0}", suf, par, snm).Trim())));
                        }
                    }
                    if (!string.IsNullOrEmpty(BibliographyStyle) && (BibliographyStyle != "H" && BibliographyStyle != "A"))   // spirit 48888
                    {
                        LinkableObject.SetNames(obj, min, max, all, sEtalFormat: sEtalFormat);
                    }
                    else
                        LinkableObject.SetNames(obj, 1, 2, all,  pathInfo, sEtalFormat);
                }
                //.Trim(' ', '(', ')', '[', ']', '-', ',', '.', ';', ':')–

                if (obj._range != null) { obj._number = obj._range; }
                if (String.IsNullOrEmpty(obj._number)) obj._number = "n.d."; //Updated to avoid empty year.

                if (!all) { obj._xmlLabel = String.Format("{0}, {1}", obj._prefix, obj._number); }

                if (!all && obj._control != null)
                {
                    string prefix = string.Empty;

                    Match match = Regex.Match(obj._control, "^" + string.Format(WordtoXmlconversion.Crosslinking._bib, @"\d+") + "_");
                    if (match.Success) prefix = match.Value;

                    ///string title = String.Format("{2}{0}, {1}", obj._prefix, obj._number, prefix).Trim(' ', '(', ')', '[', ']', '-', ',', '.', ';', ':');
                    ///obj._control.Title = title.Length > 64 ? title.Substring(0, 63) : title;

                    LinkableObject.SetCitationData(obj._control, prefix, obj._prefix, obj._number);

                    if (obj._control != null && obj._control == "further-reading")
                    { objs.Remove(obj); }

                }
            }
            #endregion


            LinkableObject.SortByNumber(ref objs, bYearND);

            if (distinct)
            {
                LinkableObject.SortByPrefix(ref objs, ignoreLowerCasePrefix);

                if (APASpecial) //Spirit #: 68052
                {
                    LinkableObject.APASameAuthor(ref objs, Math.Max(1, min), Math.Max(5, min));
                    LinkableObject.APASameAuthorInitials(ref objs, Math.Max(1, min), Math.Max(5, min));
                }

                LinkableObject.DistinctNames(ref objs, Math.Max(1, min), Math.Max(5, min), APA7Edition, sEtalFormat);

                LinkableObject.SortByNames(ref objs);
            }

            LinkableObject.SortByPrefix(ref objs, ignoreLowerCasePrefix);

            LinkableObject.DistinctYear(ref pathInfo, ref objs, updateYear, updateYearSuffixInReference, doc, BibliographyStyle);

            List<LinkableObject> updatedObjects = new List<LinkableObject>();

            string sExcludeYearSuffixPattern = "";// pathInfo.ClientPreferences.GetValue("ExcludeYearSuffixPattern"); //60188::Lakshmi

            foreach (LinkableObject obj in objs)
            {
                if (updateYear && !includeFamilyName) // it should be inside to update label, spirit 44358 :: !includeFamilyName included
                {
                    if ((obj._range != null) && (obj._range != obj._number))
                    {

                        try
                        {
                            string yRange = obj._range; //spirit 27722 :: 
                           // yRange.Revisions.RejectAll();
                            #region spirit 45916 to retain year Ex: 1995a–2012
                            ///obj._range.Text = obj.Number;
                            if (!string.IsNullOrEmpty(obj._range) && (Regex.IsMatch(obj._range, string.Format(@"^([12]\d{{3}}[a-z][{0}][12]\d{{3}})$", SpiceBase._dashes), RegexOptions.IgnoreCase) || Regex.IsMatch(obj._range, string.Format(@"^({0}[\.][a-z])$", SpiceBase._year_search_with_diff), RegexOptions.IgnoreCase) || (!string.IsNullOrWhiteSpace(sExcludeYearSuffixPattern) && Regex.IsMatch(obj._range, sExcludeYearSuffixPattern, RegexOptions.IgnoreCase)))) 
                            {
                                obj._number = obj._range;
                            }
                            else
                            {
                                obj._range = obj.Number;
                            }
                            #endregion
                            bool bProceedAsperMs = false;
                            string sProceedAsperMs = "";// pathInfo.ClientPreferences.GetValue("ProceedAsperMs", bProceedAsperMs.ToString());//390907 
                            bool.TryParse(sProceedAsperMs, out bProceedAsperMs);
                            if (bProceedAsperMs && pathInfo.Client == "Springer_Books")
                            {
                                string docProp = "";// Spice3G.Utilities.Miscellaneous.GetDocVar(ref doc, Spice3G.Utilities.Mandatory._3G_Fill_Author_AsInMs);
                                if (!string.IsNullOrWhiteSpace(docProp)) obj._number = obj._range;
                            }

                            updatedObjects.Add(obj);
                            ///obj._range.Revisions.RejectAll(); //Cause reject all track in doc
                            ///obj._range.Text = obj.Number;
                        }
                        catch
                        { } // Problem while year is in track                         
                    }
                }

                obj._label = String.Format("{0} ({1})", obj._prefix, obj._number);
            }

            //UpdateTextCitationYear(doc, ref updatedObjects);

        }


        static void DistinctNames(ref List<LinkableObject> objs, int min, int max, bool APA7Edition = false, string sEtalFormat = null)
        {
            int LL = 0, UL = objs.Count - 1;
            int l = LL;
            while (l < UL)
            {
                int i = l + 1, s = 1;
                LinkableObject c1 = objs[l];
                while (i <= UL)
                {
                    LinkableObject c2 = objs[i];
                    if (string.Compare(c1._prefix, c2._prefix, true) != 0) break;
                    if ((c1._number.Length >= 4) && (c2._number.Length >= 4))
                    {
                        if (string.Compare(c1._number.Substring(0, 4), c2._number.Substring(0, 4), true) != 0)
                            break;
                        s++;
                    }
                    else
                    { break; }
                    i++;
                }

                if (s > 1)
                {
                    int minD = min, maxD = max + 12;
                    string[,] name = new string[s, maxD];
                    int[] len = new int[s];
                    for (int j = 0; j < s; j++)
                    {
                        LinkableObject c2 = objs[l + j];
                        string[] nam = c2._names.ToArray();
                        len[j] = nam.Length;
                        ///int m = Math.Min(len[j], maxD);
                        ///int m = Math.Min(len[j], max); //spirit 12663
                        int m = APA7Edition ? Math.Min(len[j], maxD) : Math.Min(len[j], max); //PG4586::Vinothini - APA7thEdtion - Update
                        for (int k = 0; k < m; k++) name[j, k] = nam[k];
                        if (m < len[j]) name[j, m - 1] = "et al.";
                    }
                    int sc = 1;
                    string[] t = new string[s];
                    for (int j = 0; j < maxD; j++)
                    {
                        int nc = 0;
                        for (int k = 0; k < s; k++)
                        {
                            if (!string.IsNullOrEmpty(name[k, j]))
                            { t[k] += name[k, j].ToUpper() + " "; }
                            else
                            { ++nc; }
                        }
                        if (nc == s) break;
                        List<string> sn = new List<string>();
                        for (int k = 0; k < s; k++)
                        { if (!sn.Contains(t[k])) sn.Add(t[k]); }
                        if ((sc < sn.Count) && (j >= minD))
                        {
                            sc = sn.Count;
                            minD = j + 1;
                        }
                    }
                    if (minD > min)
                    {
                        for (int j = 0; j < s; j++)
                        { LinkableObject.SetNames(objs[l + j], minD, minD + 1, false, sEtalFormat: sEtalFormat); }
                    }
                }
                l = i;
            }
        }
        static void DistinctYear(ref WordtoXmlconversion.JobInfo pathInfo, ref List<LinkableObject> objs, bool updateYear, bool updateYearSuffixInReference, XDocument doc, string BibStyle = "")
        {
            string refStyle = pathInfo.RefStyle; //Spirit #:75363

            #region spirit 44109 :: Retain Year in MS
            bool bRetainYearInMS = false;
            string sRetainYearInMS = "";// pathInfo.ClientPreferences.GetValue("RetainYearInMS");
            bool.TryParse(sRetainYearInMS, out bRetainYearInMS);

            #region Spirit #:75363 - Vinothini
            string language = string.Empty;
            if (objs.Count > 0)
            { language = objs.First()._lang; }
            if (!string.IsNullOrEmpty(language) && language == "de" && pathInfo.ClientCode == 0121 && !string.IsNullOrEmpty(refStyle))
            { bRetainYearInMS = Regex.IsMatch(refStyle, "^(AS SUBMITTED|NON-STANDARD|NON STANDARD|NONSTANDARD|ASINMANUSCRIPT)$", RegexOptions.IgnoreCase); }
            #endregion

            if (bRetainYearInMS) return;
            #endregion

            #region spirit SpringerAPA
            ///bool bFullAPA = false;
            ///bool bSpringerAPA = false;
            ///bool bFullSpringerAPA = true;
            ///string sFullSpringerAPA = pathInfo.ClientPreferences.GetValue("FullSpringerAPA", bFullSpringerAPA.ToString());
            ///bool.TryParse(sFullSpringerAPA, out bFullSpringerAPA);
            ///if(bFullSpringerAPA)
            ///{                
            ///    string sCitationFormat = pathInfo.ClientPreferences.GetValue("BibliographyCitationFormat", fileInfo.RefStyle);
            ///    string sFullAPA = pathInfo.ClientPreferences.GetValue("FullAPAName");
            ///    string sSpringerAPA = pathInfo.ClientPreferences.GetValue("SpringerAPAName");

            ///    if (!string.IsNullOrWhiteSpace(sCitationFormat))
            ///    {
            ///        if(!string.IsNullOrWhiteSpace(sFullAPA) && Regex.IsMatch(sCitationFormat, sFullAPA, RegexOptions.IgnoreCase))
            ///        {
            ///            bFullAPA = true;
            ///        }
            ///        else if (!string.IsNullOrWhiteSpace(sSpringerAPA) && Regex.IsMatch(sCitationFormat, sSpringerAPA, RegexOptions.IgnoreCase))
            ///        {
            ///            bSpringerAPA = true;
            ///        }
            ///    }
            ///}      
            #endregion

            #region 54174 : Change reference list year(add a,b) when first author and year are same.

            #endregion

            int LL = 0, UL = objs.Count - 1;
            int l = LL;

            l = LL;

            #region addyearsuffix

            bool bRetainYearSuffixinRefListForCrosslink = true; // #54174
            //string sRetainYearSuffixinRefListForCrosslink = pathInfo.ClientPreferences.GetValue("RetainYearSuffixinRefListForCrosslink", bRetainYearSuffixinRefListForCrosslink.ToString());
            //bool.TryParse(sRetainYearSuffixinRefListForCrosslink, out bRetainYearSuffixinRefListForCrosslink);
            if (bRetainYearInMS) return;

            bool bCompareAllAuthorsForCrosslink = false; // Spirit 73351
            //string sCompareAllAuthorsForCrosslink = pathInfo.ClientPreferences.GetValue("CompareAllAuthorsForCrosslink");
            //bool.TryParse(sCompareAllAuthorsForCrosslink, out bCompareAllAuthorsForCrosslink);

            bool bCrossRefAddSuffixOnlyIfExactAuthors = false;  //STAMS::463078
            //string sCrossRefAddSuffixOnlyIfExactAuthors = pathInfo.ClientPreferences.GetValue("CrossRefAddSuffixOnlyIfExactAuthors", bCrossRefAddSuffixOnlyIfExactAuthors.ToString());
            //bool.TryParse(sCrossRefAddSuffixOnlyIfExactAuthors, out bCrossRefAddSuffixOnlyIfExactAuthors);

            List<string> IDs = new List<string>();
            if (!updateYearSuffixInReference)
            {
                Regex regx = new Regex(string.Format(@"^(\d{{4}}|{0})(?:[\-]?[a-z]{{1,2}})?$", WordtoXmlconversion.SpiceBase._year));
                foreach (LinkableObject obj in objs)
                {
                    if (!IDs.Contains(obj.ID))
                    {
                        Dictionary<string, string> idList = new Dictionary<string, string>();

                        Match m1 = regx.Match(obj.Number);
                        if (m1.Success)
                        {
                            foreach (LinkableObject objValues in objs.Where(r => r._prefix == obj._prefix))
                            {
                                Match m2 = regx.Match(objValues.Number);
                                if (m2.Success)
                                {
                                    Match match = Regex.Match(m1.Groups[1].Value, string.Format(@"^({0})$", Regex.Replace(m2.Groups[1].Value, @"([\-][a-z]{{1,2}})$", string.Empty)));
                                    if (match.Success)
                                    {
                                        if (!idList.ContainsKey(objValues.ID))
                                        {
                                            idList.Add(objValues.ID, objValues.Number);
                                        }
                                    }
                                }
                            }

                            if (idList.Count > 1 && idList.Count == idList.Values.Distinct().Count())
                            {
                                IDs.AddRange(idList.Keys);
                            }
                        }
                    }
                }
            }
            #endregion

            if (updateYear && bRetainYearSuffixinRefListForCrosslink)
            {
                #region spirit 33156 :: update year suffix
                {
                    //foreach (LinkableObject obj in objs) //addyearsuffix
                    foreach (LinkableObject obj in objs.OfType<LinkableObject>().Where(r => !IDs.Contains(r.ID)))
                    {
                        Match M1 = Regex.Match(obj.Number, string.Format(@"^(\d{{4}}|{0})[\-]?[a-z]{{1,2}}$", WordtoXmlconversion.SpiceBase._year));
                        if (M1.Success)
                        {
                            bool removeYearSuffix = true;
                            foreach (LinkableObject obj1 in objs.Where(r => r._prefix == obj._prefix && r._id != obj._id))
                            {
                                Match M2 = Regex.Match(obj1.Number, string.Format(@"^(\d{{4}}|{0})[\-]?([a-z]{{1,2}})?$", WordtoXmlconversion.SpiceBase._year));
                                if (M2.Success)
                                {
                                    Match match = Regex.Match(M1.Groups[1].Value, string.Format(@"^({0})$", Regex.Replace(M2.Groups[1].Value, @"([\-][a-z]{{1,2}})$", string.Empty)));
                                    if (match.Success)
                                    {
                                        removeYearSuffix = false;
                                    }
                                }
                            }

                            if (removeYearSuffix)
                            {
                                obj._number = M1.Groups[1].Value;
                            }
                        }
                    }
                }
                #endregion
            }

            while (l < UL)
            {
                string c1BeforeChange = "";
                string c2BeforeChange = "";
                int i = l + 1, suf = 0;
                LinkableObject c1 = objs[l];
                string orgYear = c1._number;

                bool bAddSuffixYear = false;
                //string sbAddSuffixYear = pathInfo.ClientPreferences.GetValue("CL_AddYearSuffixforYearWithSlash", bAddSuffixYear.ToString());
                //bool.TryParse(sbAddSuffixYear, out bAddSuffixYear);

                #region spirit 50392  :: In Year no suffix
                bool bInSectionNoSuffixInYear = false;
                //string sInSectionNoSuffixInYear = pathInfo.ClientPreferences.GetValue("InSectionNoSuffixInYear", bInSectionNoSuffixInYear.ToString());
                //bool.TryParse(sInSectionNoSuffixInYear, out bInSectionNoSuffixInYear);

                bool can = true;
                if (bInSectionNoSuffixInYear)
                {
                    //foreach (string bib in doc.SelectContentControlsByTag("bibliography"))
                    //{
                    //    List<string> ranBibHead =new List<string>() { "" };// bib.Range.Paragraphs.OfType<Word.Paragraph>().Where(xP => Regex.IsMatch(((Word.Style)xP.get_Style()).NameLocal, @"^(S\d+)$") && !String.IsNullOrEmpty(xP.Range.Text) && Regex.IsMatch(xP.Range.Text, @"^\p{Lu}", RegexOptions.IgnoreCase)).Select(x => x.Range).ToList();//53309 
                    //    if (ranBibHead != null && ranBibHead.Count > 1)
                    //    {
                    //        can = false;
                    //    }
                    //}

                    //List<Word.Range> ranBibHead = doc.Paragraphs.OfType<Word.Paragraph>().Where(xP => Regex.IsMatch(((Word.Style)xP.get_Style()).NameLocal, @"^(S\d+)$") && !String.IsNullOrEmpty(xP.Range.Text) && Regex.IsMatch(xP.Range.Text, @"\b(Primary Sources?|Secondary Sources?|Computer Architecture|Design|Hardware Design Languages|UML and Structured Design|Digital Design|Coding Theory|C Language|Data Structures|Software Engineering)\b", RegexOptions.IgnoreCase)).Select(x => x.Range).ToList();//53309 
                }
                #endregion

                while (i <= UL)
                {
                    LinkableObject c2 = objs[i];

                    if (IDs.Contains(c2.ID) || IDs.Contains(c1.ID)) break; //addyearsuffix

                    #region SpringerAPA
                    ///bool canprocess = true;

                    ///if(bFullAPA)
                    ///{
                    ///    if(string.Compare(c1._prefix, c2._prefix, true) == 0 && c1._elements.Count == c2._elements.Count)
                    ///    {
                    ///        for (int k = 0; k <= c1._elements.Count - 1; k++)
                    ///        {
                    ///            XElement E1 = c1._elements[k];
                    ///            XElement E2 = c2._elements[k];
                    ///            if(E1 != null && E2 != null)
                    ///            {
                    ///                XAttribute A1 = E1.Attribute("snm");
                    ///                XAttribute A2 = E1.Attribute("fnm");

                    ///                XAttribute B1 = E1.Attribute("snm");
                    ///                XAttribute B2 = E1.Attribute("fnm");

                    ///                if ((A1 != null && A2 != null) && (B1 != null && B2 != null))
                    ///                {
                    ///                    if(!string.IsNullOrWhiteSpace(A1.Value) && !string.IsNullOrWhiteSpace(B1.Value) && string.Compare(A1.Value, B1.Value, true) == 0)
                    ///                    {
                    ///                        canprocess = false;
                    ///                    }

                    ///                    if (!string.IsNullOrWhiteSpace(A2.Value) && !string.IsNullOrWhiteSpace(B2.Value) && string.Compare(A2.Value, B2.Value, true) == 0)
                    ///                    {
                    ///                        canprocess = false;
                    ///                    }                                        
                    ///                }
                    ///            }
                    ///        }
                    ///    }
                    ///}
                    #endregion

                    if (string.Compare(c1._prefix, c2._prefix, true) != 0) break;

                    if (can) //&& canprocess)
                    {
                        if ((c1._number.Length >= 4) && (c2._number.Length >= 4))
                        {
                            c1BeforeChange = c1._number;
                            c2BeforeChange = c2._number;

                            #region //STAMS::463078
                            if (bCrossRefAddSuffixOnlyIfExactAuthors && !string.IsNullOrEmpty(BibStyle) && (BibStyle == "A"))
                            {
                                if (c1BeforeChange == c2BeforeChange && c1._elements.Count == c2._elements.Count)
                                {
                                    for (int eleCnt = 0; eleCnt <= c1._elements.Count - 1; eleCnt++)
                                    {
                                        if (!Regex.IsMatch(c1._elements[eleCnt].ToString().Trim(), c2._elements[eleCnt].ToString().Trim(), RegexOptions.IgnoreCase))
                                        {
                                            break;
                                        }
                                    }
                                }
                                else if (string.Compare(c1._number.Substring(0, 4), c2._number.Substring(0, 4), true) != 0) break;
                            }
                            #endregion

                            if (string.Compare(c1._number.Substring(0, 4), c2._number.Substring(0, 4), true) != 0) break;

                            if (suf == 0)
                            {
                                if (Regex.IsMatch(c1._number, @"^([12]\d{3}[\/][\d]{1,2}[a-z])$", RegexOptions.IgnoreCase) || Regex.IsMatch(c2._number, string.Format(@"^([12]\d{{3}}[{0}][\d]{{1,2}})$", SpiceBase._dashes), RegexOptions.IgnoreCase) || Regex.IsMatch(c1._number, string.Format(@"^([12]\d{{3}}[{0}][\d]{{1,2}})$", SpiceBase._dashes), RegexOptions.IgnoreCase) || Regex.IsMatch(c1._number, string.Format(@"^([12]\d{{3}}[{0}][12]\d{{3}})$", SpiceBase._dashes), RegexOptions.IgnoreCase) || Regex.IsMatch(c2._number, string.Format(@"^([12]\d{{3}}[{0}][12]\d{{3}})$", SpiceBase._dashes), RegexOptions.IgnoreCase)) // spirit 41764, 37558 // spirit 46243 Ex: 2011-2015
                                { }
                                else if (c1._number.Contains("/") && c2._number.Contains("/") && c1._number == c2._number && bAddSuffixYear)//	67950 
                                {
                                    c1._number = c1._number + WordtoXmlconversion.Numbering.NumberToAlphabet(++suf);
                                }
                                else if (c1._number.Substring(0, 4).ToLower() == c1._number.Substring(0, 4).ToUpper() && bAddSuffixYear)
                                { }
                                else if (c1._number.Substring(0, 4).ToLower() == c1._number.Substring(0, 4).ToUpper())
                                {
                                    c1._number = c1._number.Substring(0, 4) + WordtoXmlconversion.Numbering.NumberToAlphabet(++suf);
                                }
                                else
                                {
                                    if (!Regex.IsMatch(c1._number, @"\-[a-z]{1,2}$") && bAddSuffixYear == false)
                                    {
                                        c1._number += "-" +WordtoXmlconversion.Numbering.NumberToAlphabet(++suf);
                                    }
                                }
                            }
                            if (Regex.IsMatch(c2._number, @"^([12]\d{3}[\/][\d]{1,2}[a-z])$", RegexOptions.IgnoreCase) || Regex.IsMatch(c1._number, string.Format(@"^([12]\d{{3}}[{0}][\d]{{1,2}})$", SpiceBase._dashes), RegexOptions.IgnoreCase) || Regex.IsMatch(c2._number, string.Format(@"^([12]\d{{3}}[{0}][\d]{{1,2}})$", SpiceBase._dashes), RegexOptions.IgnoreCase) || Regex.IsMatch(c1._number, string.Format(@"^([12]\d{{3}}[{0}][12]\d{{3}})$", SpiceBase._dashes), RegexOptions.IgnoreCase) || Regex.IsMatch(c2._number, string.Format(@"^([12]\d{{3}}[{0}][12]\d{{3}})$", SpiceBase._dashes), RegexOptions.IgnoreCase)) // spirit 41764, 37558  // spirit 46243 Ex: 2011-2015
                            { }
                            else if (c1._number.Contains("/") && c2._number.Contains("/") && c1._number == c2._number && bAddSuffixYear) //	67950 
                            {
                                c2._number = c2._number.Substring(0, 4) +WordtoXmlconversion.Numbering.NumberToAlphabet(++suf);
                            }
                            else if (c2._number.Substring(0, 4).ToLower() == c2._number.Substring(0, 4).ToUpper() && bAddSuffixYear)
                            { }
                            else if (c2._number.Substring(0, 4).ToLower() == c2._number.Substring(0, 4).ToUpper())
                            {
                                //Ticket ID: 73351
                                //Fixing issue of Adding "a" and "b" for same year reference but all author is not same
                                if (bCompareAllAuthorsForCrosslink && pathInfo.Client.ToLower() == "elsevier_books" && (c1BeforeChange == c2BeforeChange))
                                {
                                    bool elementMismatch = false;
                                    //Compare both node element and author are same
                                    if (c1._elements.Count == c2._elements.Count)
                                    {
                                        for (int eleCnt = 0; eleCnt <= c1._elements.Count - 1; eleCnt++)
                                        {
                                            if (!Regex.IsMatch(c1._elements[eleCnt].ToString().Trim(), c2._elements[eleCnt].ToString().Trim(), RegexOptions.IgnoreCase))
                                            {
                                                elementMismatch = true; break;
                                            }
                                        }
                                        if (elementMismatch == true) { suf = 0; }
                                    }
                                    else { suf = 0; }
                                    //End of compare nodes
                                }
                                //End of update

                                c2._number = c2._number.Substring(0, 4) + WordtoXmlconversion.Numbering.NumberToAlphabet(++suf);
                            }
                            else
                            {
                                if (!Regex.IsMatch(c2._number, @"\-[a-z]{1,2}$") && bAddSuffixYear == false)
                                {
                                    c2._number += "-" + WordtoXmlconversion.Numbering.NumberToAlphabet(++suf);
                                }
                            }
                        }
                    }
                    i++;
                }
                l = i;
            }
        }
        public static void SetCitationData(string control, string id, string name, string year)
        {
            //Log.CustomXML.SetControlProperties(control, new Dictionary<string, string> { { "id", id }, { "name", name }, { "year", year } });

            string title = String.Format("{2}{0}, {1}", name, year, string.IsNullOrWhiteSpace(id) ? string.Empty : id.Trim('_') + "_").Trim(' ', '(', ')', '[', ']', '-', ',', '.', ';', ':', '_');
            control = title.Length > 64 ? title.Substring(0, 63) : title;
        }
        public static void SetNames(LinkableObject obj, int min, int max, bool all = false,  WordtoXmlconversion.JobInfo pathInfo = null, string sEtalFormat = null)
        {
            if (obj._names == null) return;
            string name = String.Empty;
            int n = obj._names.Count;
            bool bUsingANDforNameDateCitation = false;
            //string sEtalFormat = string.Empty;//107836
            //if (pathInfo != null)
            //{
            //    sEtalFormat = pathInfo.ClientPreferences.GetValue("EtalFormats", string.Empty);
            //}            
            for (int k = 1; k <= n; k++)
            {
                if (k == 1)
                { name = obj._names[k - 1]; }
                else if (Regex.IsMatch(obj._names[k - 1], @"\b(et al|et coll)\b", RegexOptions.IgnoreCase))
                { name += " et al."; break; }
                else if (Regex.IsMatch(obj._names[k - 1], @"^(\u2026|\.[\s]?\.[\s]?\.)$", RegexOptions.IgnoreCase)) //spirit 12493
                { name += " et al."; break; }
                else if (k == n)
                { name += " \u266F " + obj._names[k - 1]; break; }
                else if (((n > max) && (k > min)) && !all)
                { if (string.IsNullOrEmpty(sEtalFormat)) { name += " et al."; break; } else { name = string.Format("{0} {1}", name, sEtalFormat); break; } }
                else if ((k == max) && !all)
                { name += ", " + obj._names[k - 1] + " et al."; break; }
                else
                { name += ", " + obj._names[k - 1]; }
            }

            if (name.Contains(",") || name.Contains(";"))
            {
                name = Regex.Replace(name, @"(?<![,;]) (et al)\b", ", $1");
                name = Regex.Replace(name, @"([,; ]+)$", string.Empty);
            }

            #region 79529

            if (pathInfo != null)
            {
                string sUsingANDforNameDateCitation = "";// pathInfo.ClientPreferences.GetValue("UsingANDforNameDateCitationExceptAPA", bUsingANDforNameDateCitation.ToString());
                bool.TryParse(sUsingANDforNameDateCitation, out bUsingANDforNameDateCitation);
            }
            if (bUsingANDforNameDateCitation)
            {
                if (pathInfo!= null && !string.IsNullOrEmpty(pathInfo.RefStyle) && Regex.IsMatch(pathInfo.RefStyle, @"^(APA[\s\u00A0\u2009]*Style[\s\u00A0\u2009]*\(?\d+\)?)$"))
                {
                    obj._prefix = Regex.Replace(name, @"<[^<>]*?>", string.Empty).Replace(" \u266F ", " & ");
                }
                else
                {
                    obj._prefix = Regex.Replace(name, @"<[^<>]*?>", string.Empty).Replace(" \u266F ", " and ");
                }
            }
            #endregion
            else
            {
                obj._prefix = Regex.Replace(name, @"<[^<>]*?>", string.Empty).Replace(" \u266F ", " & ");
            }
            obj._prefix_sort = Regex.Replace(name, @"[<>]", string.Empty).Replace(" \u266F ", ", ");
        }
        static void APASameAuthor(ref List<LinkableObject> objs, int min, int max)
        {
            int LL = 0, UL = objs.Count - 1;
            int l = LL;
            while (l < UL)
            {
                int i = l + 1, s = 1;
                LinkableObject c1 = objs[l];
                while (i <= UL)
                {
                    LinkableObject c2 = objs[i];
                    if (string.Compare(c1._prefix, c2._prefix, true) != 0) break;
                    if ((c1._number.Length >= 4) && (c2._number.Length >= 4))
                    {
                        if (string.Compare(c1._number.Substring(0, 4), c2._number.Substring(0, 4), true) != 0)
                            break;
                        s++;
                    }
                    else
                    { break; }
                    i++;
                }

                if (s > 1)
                {
                    int minD = min, maxD = max + 12;
                    string[,] name = new string[s, maxD];
                    string nameWithInitial = String.Empty;
                    int[] len = new int[s];
                    for (int j = 0; j < s; j++)
                    {
                        LinkableObject c2 = objs[l + j];
                        string[] nam = c2._names.ToArray();
                        len[j] = nam.Length;
                        int m = Math.Min(len[j], max);
                        for (int k = 0; k < m; k++) name[j, k] = nam[k];
                        if (m < len[j]) name[j, m - 1] = "et al.";
                    }
                    string[] t = new string[s];
                    for (int j = 0; j < maxD; j++)
                    {
                        int k = 0;
                        if (!string.IsNullOrEmpty(name[k, j]) && !string.IsNullOrEmpty(name[k + 1, j]))
                        {
                            if (string.Compare(name[k, j], name[k + 1, j], true) != 0)
                            { t[k] += name[k, j] + ", et al."; t[k + 1] += name[k + 1, j] + ", et al."; break; }
                            else { t[k] += name[k, j] + ", "; t[k + 1] += name[k + 1, j] + ", "; }
                        }
                    }

                    for (int j = 0; j < s; j++)
                    {
                        string N1 = String.Empty;
                        N1 = t[j];
                        if (!string.IsNullOrEmpty(N1))
                        {
                            if (N1.Contains(",") || N1.Contains(";"))
                            {
                                N1 = Regex.Replace(N1, @"(?<![,;]) (et al)\b", ", $1");
                                N1 = Regex.Replace(N1, @"([,; ]+)$", string.Empty);
                            }
                            objs[l + j]._apaAuthorName = Regex.Replace(N1, @"<[^<>]*?>", string.Empty).Replace(" \u266F ", " & ");
                        }
                    }
                }
                l = i;
            }
        }

        static void APASameAuthorInitials(ref List<LinkableObject> objs, int min, int max)
        {
            int LL = 0, UL = objs.Count - 1;
            int l = LL;
            while (l < UL)
            {
                int i = l + 1, s = 1;
                LinkableObject c1 = objs[l];
                s++;
                if (s > 1)
                {
                    int minD = min, maxD = max + 12;
                    string[,] name = new string[s, maxD];
                    string nameWithInitial = String.Empty;
                    int[] len = new int[s];
                    for (int j = 0; j < s; j++)
                    {
                        LinkableObject c2 = objs[l + j];
                        string[] nam = c2._names.ToArray();
                        len[j] = nam.Length;
                        int m = Math.Min(len[j], max);
                        for (int k = 0; k < m; k++) name[j, k] = nam[k];
                        if (m < len[j]) name[j, m - 1] = "et al.";
                    }

                    string[] t = new string[s];
                    List<string> tNames = new List<string>();
                    for (int j = 0; j < maxD; j++)
                    {
                        int k = 0;
                        if (!string.IsNullOrEmpty(name[k, j]) && !string.IsNullOrEmpty(name[k + 1, j]))
                        {
                            if (j == 1) { if (tNames.Count == 0) { break; } }
                            if (string.Compare(name[k, j], name[k + 1, j], true) == 0)
                            { tNames.Add(name[k, j]); t[k] += name[k, j] + ", "; t[k + 1] += name[k + 1, j] + ", "; }
                        }
                    }
                                        
                    if(tNames.Count()>0)
                    {
                        for (int j = 0; j < s; j++)
                        {
                            if (objs[l + j]._elements.Count > 0)
                            {
                                foreach (XElement element in objs[l + j]._elements)
                                {
                                    if (element.Name.LocalName == "name")
                                    {
                                        XAttribute att = element.Attribute("fnm");
                                        if (att != null)
                                        {
                                            objs[l + j]._apaFirstNameInitials = WordtoXmlconversion.Strings.InitialsFormat(att.Value, true, false, false);
                                            break;
                                        }
                                    }
                                }
                            }
                        }
                    }
                }
                l = i;
            }
        }
    }
}
