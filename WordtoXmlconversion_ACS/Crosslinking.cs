using Aspose.Words;
using DocumentFormat.OpenXml.Drawing.Charts;
using DocumentFormat.OpenXml.Drawing.Diagrams;
using DocumentFormat.OpenXml.ExtendedProperties;
using DocumentFormat.OpenXml.Spreadsheet;
using Microsoft.VisualBasic;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Data;
using System.Data.OleDb;
using System.IO;
using System.Linq;
using System.Text.RegularExpressions;
using System.Xml;
using System.Xml.Linq;
using System.Xml.XPath;

using static WordtoXmlconversion.Program;

namespace WordtoXmlconversion
{
    public enum LinkableObjectType { BMNotes, Anchor, Appendix, AppendixUnNumbered, BibliographyNameDate, BibliographyUnstructured, BibliographyNumbered, BibliographyNumbered_Ref, Box, Clause, Equation, Floats, GenBank, AccessionID, GrantSponsor, LanguageType, Notes, NumberedCitationFormat, ExternalCitationFormat, SectionNumbered, SectionUnnumbered, SpecialSectionUnnumbered, Statements, TableFootNote, KeyTermEntry, Chapter, Part, ExternalFloats, Supplement, ExternalSectionsUnnumbered, ExternalSectionsNumbered, Feature, ExternalNumberedCitation, ExternalChapter, ExternalChapterNumbered, ExternalExcelChapterUnNumbered, ChapterUnNumbered, ExternalEquation, ExternalExample, Questions, Glossary, ExternalGlossary, FigureFootNote, ExternalStatements, ExternalAppendix, ExternalAppendixUnNumbered, ExternalFeature, FeatureLink, MixedSection, ExternalNumberedCitationChapterBased, ExternalExerciseNumberedCitation, ExternalFormalPara, CrosslinkChapterTitles, BibliographyTitles, GlossaryTerm, Sidebar, ExternalCitationOBO, CrossrefFootnote, CrossrefEndnote, CrossrefExternalFootnote, ExternalSubChapterNumbered, BibliographyJournalTitle, BibliographyOtherTitle, BibliographyChapterTitle, BibliographyBookTitle, BibliographyArticleTitle, WTCOExtLinks, Exercise, Exercisepart, ListTitle, CaseStudy, InternalFormalPara, ExternalListKeyword, ExternalLOCAuthor }

    public class Crosslinking : WordtoXmlconversion.SpiceBase
    {
        public XmlNamespaceManager _nsm = new XmlNamespaceManager(new NameTable());

        #region Use '_', else Word will use its own bookmark
        public const string _sec = "S{0}";
        public const string _bib = "B{0}"; // _bibID;
        public const string _flo = "F{0}";
        public const string _fea = "F{0}";
        public const string _grant = "GS{0}";
        public const string _tableFootNote = "TF{0}";
        public const string _anchor = "AN{0}";
        public const string _equation = "EQ{0}";
        public const string _appendix_bm = "A{0}";
        public const string _statement = "ST{0}";
        public const string _box = "BX{0}";
        public const string _clause = "SG{0}";
        public const string _keyTerm = "KT{0}";
        public const string _sidebar = "SB{0}";
        public const string _defTerm = "GL{0}";
        public const string _note = "N{0}";
        public const string _question = "QT{0}";
        public const string _figureFootNote = "FF{0}";
        public const string _appendix = "APP{0}"; //Spirit 50331
        public const string _feature = "FE{0}"; //Spirit 53029
        public const string _chap = "CHT{0}"; //Spirit::80216
        public const string _refsecwise = "S{0}_B{0}";
        public const string _bFootNote = "FN{0}";  //STAMS::440034
        public const string _bEndNote = "EN{0}";  //STAMS::440034
        public const string _listTitle = "LT{0}";
        public const string _exerciseParts = "EP{0}";
        public const string _casestudy = "CS{0}";
        public const string _InFormPara = "IFP{0}";//165657
        #endregion

        const string _regex_clause = @"^(Level \d+ (Heading|Number))$";
        public Regex _regex_chem = null;
        public string[] _extFiles = null;
        public bool _isAsterisk = false;
        public bool _chapterUnnumbered = false;
        public string _externalNumbered = string.Empty;
        public string _externalNameDate = string.Empty;
        public bool _isAlphaNumeric = false;
        public bool _chemicalCompoundCheck = true;
        public bool Bookmark = false;
        public bool singlefloatLWW = false;
        public List<string> CrossLinkList = new List<string>();
        public List<string> skipIDsList = new List<string>();
        public Dictionary<string, List<string>> refLists = new Dictionary<string, List<string>>();

        public bool CheckRefPubYearRange { get; set; }

        public bool ChemicalCompoundCheck
        {
            set { this._chemicalCompoundCheck = value; }
            get { return this._chemicalCompoundCheck; }
        }
        AuthorName.Parser _nameParser = null;
        LinkableObjectType _type = LinkableObjectType.SectionNumbered;
        public LinkableObjectType LinkType
        {
            set { this._type = value; }
            get { return this._type; }
        }
        string _format = null;
        public string CitationFormat
        {
            set { _format = value; }
            get { return this._format; }
        }
        public bool ChapterUnnumbered
        {
            set { this._chapterUnnumbered = value; }
            get { return this._chapterUnnumbered; }
        }

        public string BibIdFormat
        {
            get { return _bib; }
        }

        public string[] ExternalFile
        {
            set { this._extFiles = value; }
            get { return this._extFiles; }
        }


        public string ExternalNumbered
        {
            set { this._externalNumbered = value; }
            get { return this._externalNumbered; }
        }

        public string ExternalNameDate
        {
            set { this._externalNameDate = value; }
            get { return this._externalNameDate; }
        }

        string _names = null;

        List<LinkableObject> _objects = null;
        public List<LinkableObject> Objects
        {
            set { this._objects = value; }
            get { return this._objects; }
        }

        List<LinkableObject> _filterObjects = null;
        public List<LinkableObject> FilteredObjects
        {
            set { this._filterObjects = value; }
            get { return this._filterObjects; }
        }
        bool _linkInternal = false;//165657
        public bool InternalLink
        {
            set { this._linkInternal = value; }
            get { return this._linkInternal; }
        }
        bool _linkExternal = false;
        public bool ExternalLink
        {
            set { this._linkExternal = value; }
            get { return this._linkExternal; }
        }
        bool _nameYearMandatory = false;
        public bool NameYearMandatory
        {
            set { this._nameYearMandatory = value; }
            get { return this._nameYearMandatory; }
        }

        bool _checkPrefixSuffix = false;
        public bool IncludePrefixSuffix
        {
            set { this._checkPrefixSuffix = value; }
            get { return this._checkPrefixSuffix; }
        }

        public class CitationText
        {
            public string year;
            public string id;

            public CitationText(string year, string id)
            {
                this.year = year;
                this.id = id;
            }
        }

        bool _bCrossLinkMisMatchCitation = true;
        bool _bUseEtalEquivalent = true;
        bool _bUpdateSemicolonWithComma = true;
        bool _bReturnRefcitationCount = false; //spirit 52909

        bool _numbersContainsHyphen = false;
        List<string> _prefixes = null;

        string _link = "link";
        int _index = 1;

        public string Link { get { return this._link; } set { this._link = value; } }

        public bool IsAsterisk { get { return this._isAsterisk; } }

        Regex _regex_floats = null;

        Regex _regex_feature = null;
        Regex _regex_Equation = null;


        string _dtd = String.Empty;

        DirectoryInfo _dirInfo = null;

        public Crosslinking(XDocument doc, string lang, LinkableObjectType type, ref WordtoXmlconversion.JobInfo pathInfo)
            : base(doc, lang, ref pathInfo)
        {
            this._objects = new List<LinkableObject>();
            this._filterObjects = new List<LinkableObject>();
            this._type = type;
            this._prefixes = new List<string>();
            this.Initialize();


        }

        public Crosslinking(XDocument doc, string lang, LinkableObjectType type, string dtd, ref WordtoXmlconversion.JobInfo pathInfo)
            : base(doc, lang, ref pathInfo)
        {
            this._objects = new List<LinkableObject>();
            this._filterObjects = new List<LinkableObject>();
            this._type = type;
            this._dtd = dtd;
            this._prefixes = new List<string>();

            this.Initialize();
        }

        public Crosslinking(XDocument doc, string lang, ref WordtoXmlconversion.JobInfo pathInfo)
            : base(doc, lang, ref pathInfo)
        {
            this._objects = new List<LinkableObject>();
            this._filterObjects = new List<LinkableObject>();
            this.Initialize();
        }

        private void Initialize()
        {
            if (LinkableObjectType.BibliographyNameDate != this._type)
            {
                string set_regex_floats = null;
                this._regex_floats = !string.IsNullOrWhiteSpace(set_regex_floats) ? new Regex(string.Format(@"^\s*(((?i)(?:{3}|)({0}|{4})[s]?[\.]?(?-i))[ \u00A0\u2009]*({1})(?:{2}({1}))*\W?)\s*", SpiceBase.Const_Floats(this._lang), SpiceBase._num_simple, SpiceBase._seph, SpiceBase.Const_Supplement(this._lang), set_regex_floats)) : new Regex(string.Format(@"^\s*(((?i)(?:{3}|)({0})[s]?[\.]?(?-i))[ \u00A0\u2009]*({1})(?:{2}({1}))*\W?)\s*", SpiceBase.Const_Floats(this._lang), SpiceBase._num_simple, SpiceBase._seph, SpiceBase.Const_Supplement(this._lang)));
                this._regex_feature = new Regex(string.Format(@"^\s*(((?i)({0})[s]?[\.]?(?-i))[ \u00A0\u2009]*({1})(?:{2}({1}))?\W?)\s*", SpiceBase.Const_Feature(this._lang), SpiceBase._num, SpiceBase._seph));
                this._regex_Equation = new Regex(string.Format(@"^\s*(((?i)({0})[s]?[\.]?(?-i))[ \u00A0\u2009]*({1})(?:{2}({1}))?\W?)\s*", SpiceBase._eq_citation, SpiceBase._num_simple, SpiceBase._seph));
            }
        }

        public List<string> GetLabels(Boolean articlewiseCrosslink = false)
        {
            List<string> labels = new List<string>();

            foreach (LinkableObject obj in this._objects)
            {
                if (articlewiseCrosslink && obj.Label != "")
                    labels.Add(obj._id + "__" + obj.Label);
                else
                    labels.Add(obj.Label);
            }

            return labels;
        }


        public LinkableObject GetItem(int item)
        {
            if (this._objects.Count == 0 || item <= 0) return null;
            else return this._objects[item];
        }

        public LinkableObject GetItem(string id)
        {
            if (this._objects.Count == 0) return null;
            return this._objects.Where(o => o._id == id).FirstOrDefault();
        }

        private string GeneratePattern()
        {
            List<string> pat = new List<string>();
            foreach (LinkableObject obj in this._objects)
            {
                string str = obj.Prefix.Trim().ToLower();
                if (!pat.Contains(str))
                {
                    switch (str)
                    {
                        case "fig":
                        case "figs":
                        case "figure":
                        case "figures":
                            pat.Add("figure");
                            pat.Add("fig");
                            break;

                        case "eq.":
                        case "gl.":
                        case "formula":
                            //pat.Add("reaction equation"); // 36400
                            //pat.Add("summation");
                            //pat.Add("relation");
                            //pat.Add("regression");
                            //pat.Add("reaction");
                            //pat.Add("formula");
                            //pat.Add("expression");
                            //pat.Add("equ");
                            //pat.Add("equation");
                            //pat.Add("eqn");
                            //pat.Add("eq");
                            //pat.Add("condition");

                            List<string> equationList = SpiceBase.Eq_citations(this._lang).Split(new string[] { "|" }, StringSplitOptions.RemoveEmptyEntries).ToList(); // 36400
                            pat.AddRange(equationList);
                            break;

                        case "sec":
                        case "abs":
                            //pat.Add("section"); //36379
                            //pat.Add("sect");
                            //pat.Add("sec");
                            //pat.Add("heading");
                            //pat.Add("subheading");
                            //pat.Add("subsection");

                            List<string> sectionList = SpiceBase.Section_citations(this._lang).Split(new string[] { "|" }, StringSplitOptions.RemoveEmptyEntries).ToList(); //36379
                            pat.AddRange(sectionList);
                            break;

                        case "app":
                            pat.Add("appendices");
                            pat.Add("appendix");
                            break;

                        case "chapter":
                            pat.Add("chapter");
                            pat.Add("chap");
                            pat.Add("ch");
                            break;

                        case "scheme": // spirit 42728
                        case "schema":
                            pat.Add("scheme");
                            pat.Add("schema");
                            break;

                        case "example.":
                        case "example":
                            List<string> exampleList = SpiceBase.Example_citations(this._lang).Split(new string[] { "|" }, StringSplitOptions.RemoveEmptyEntries).ToList();
                            pat.AddRange(exampleList);
                            break;

                        default:
                            pat.Add(str);
                            break;
                    }
                }
            }
            if (pat.Count == 0) return String.Empty;
            return String.Join("|", pat.ToArray());
        }

        public string GenerateLinkPattern(List<string> numbers, bool part = false, bool direction = false, bool addSingularandPlural = false) //spirit 50331
        {
            string pattern = String.Empty;
            string directions = "";// this._pathInfo.ClientPreferences.GetValue("FloatDirections");
            foreach (string number in numbers.OrderByDescending(a => a.Length))
            {
                string temp = WordtoXmlconversion.RegularExpressions.BuildRegularExpression(number, false);
                if (part)
                {
                    if (Regex.IsMatch(temp, @"\d+$"))
                    { temp = String.Format("{0}{1}", temp, Crosslinking._prt1); }
                    else if (Regex.IsMatch(number, @"\w$"))
                    { temp = String.Format(@"{0}\b", temp); }
                    else
                    { temp = String.Format("{0}", temp); }
                }

                if (direction)
                {
                    #region 15158 :: Directions
                    {
                        if (!string.IsNullOrWhiteSpace(directions))
                        {
                            List<string> list = directions.Split(new char[] { ',' }).ToList();
                            if (list.Count > 0)
                            { temp = string.Format(@"{0}([,]\s({1})?[\s]?({1}))?\b", temp, String.Join("|", list.ToArray())); }
                        }
                    }
                    #endregion
                }

                pattern += "|" + temp;
                #region Single floats Table and figure without number for crosslinking //377817
                if (this._pathInfo.Client == "LWW")
                {
                    Match match1 = Regex.Match(temp, @"\b(Figure|Table|fig|tab)(?!((\.\d)+|(\.\s\d)+|(\d)+|(\s\d)+|[a-z]))", RegexOptions.IgnoreCase);
                    if (match1.Success) singlefloatLWW = true; else singlefloatLWW = false;
                }
                if (singlefloatLWW && Regex.IsMatch(temp, @"\b(Figure|Table|fig|tab)(?!((\.\d)+|(\.\s\d)+|(\d)+|(\s\d)+|[a-z]))", RegexOptions.IgnoreCase))
                {
                    Match M1 = Regex.Match(temp, @"\b(Figure)", RegexOptions.IgnoreCase);
                    Match M2 = Regex.Match(temp, @"\b(fig\.?)", RegexOptions.IgnoreCase);
                    Match M3 = Regex.Match(temp, @"\b(Table)", RegexOptions.IgnoreCase);
                    Match M4 = Regex.Match(temp, @"\b(tab\.?)", RegexOptions.IgnoreCase);
                    if (M1.Success)
                    { pattern += @"|fig\.?" + M1.Groups[2].Value; }
                    else if (M2.Success)
                    { pattern += @"|Figure" + M2.Groups[2].Value; }
                    if (M3.Success)
                    { pattern += @"|tab\.?" + M1.Groups[2].Value; }
                    else if (M4.Success)
                    { pattern += @"|Table" + M2.Groups[2].Value; }
                }
                #endregion
                #region Table and figure Supporting Info cross linking.
                if (this._type == LinkableObjectType.BMNotes)
                {

                }
                #endregion
                #region spirit 50331 to add appendix or appendices in UnNumbered Chapter crosslinking.
                if (addSingularandPlural && Regex.IsMatch(temp, @"^((appendix|appendices)([\s]+\w{1,2})?)$", RegexOptions.IgnoreCase))
                {
                    Match M1 = Regex.Match(temp, @"^(appendices([\s]+\w{1,2})?)$", RegexOptions.IgnoreCase);
                    Match M2 = Regex.Match(temp, @"^(appendix([\s]+\w{1,2})?)$", RegexOptions.IgnoreCase);
                    if (M1.Success)
                    { pattern += "|appendix" + M1.Groups[2].Value; }
                    else if (M2.Success)
                    { pattern += "|appendices" + M2.Groups[2].Value; }
                }
                #endregion
            }
            return (pattern == String.Empty ? String.Empty : pattern.Substring(1));
        }

        public string GenerateLinkPattern()
        {
            string pattern = String.Empty;
            this._numbersContainsHyphen = false;
            this._prefixes.Clear();

            Dictionary<string, List<string>> numbers = new Dictionary<string, List<string>>();
            List<string> secTitle = new List<string>();

            foreach (LinkableObject obj in this._objects)
            {
                string str = obj.Prefix.Trim().ToLower();
                switch (str)
                {
                    case "Competing interests": //nivetha
                    case "Data and Materials availability":
                    case "Supporting information": str = "notes"; break;
                    case "Box": str = "box"; break;
                    case "fig.":
                    case "fig":
                    case "figure":
                    case "figure.":
                    case "figs.":
                    case "figs":
                    case "figura"://Added due to the 68941 issue feedback
                    #region spirit::41294
                    case "vidéo":
                    case "vidéos":
                    case "photo":
                    case "photos":
                    case "animation":
                    case "animations":
                    #endregion
                    case "appendix fig.":      // spirit 33644
                    case "appendix fig":
                    case "appendix figs":
                    case "appendix figure.":
                    case "appendix figure":
                    case "appendix figures":
                    case "supplementary fig":  // spirit 34136
                    case "supplementary figs":
                    case "supplementary figure":
                    case "supplementary figures":
                    #region spirit 45449
                    case "Supplemental fig":
                    case "Supplemental figs":
                    case "Supplemental figure":
                    case "Supplemental figures":
                    case "Supplement fig":
                    case "Supplement figs":
                    case "Supplement figure":
                    case "Supplement figures":
                    #endregion
                    #region spirit 47388
                    case "fig preview":
                    case "fig. preview":
                    case "figs preview":
                    case "figs. preview":
                    case "figure preview":
                    case "figures preview":
                    #endregion  
                    case "figures": str = "fig"; break;
                    case "sect":
                    case "section":
                    case "abs": str = "sec"; break; // 36379
                    case "eq.":
                    case "equ": str = "eq"; break;//nivetha
                    case "gl.": str = "formula"; break; // 36400
                    case "h": str = "h"; break;
                    case "keys": str = "keyTerm"; break;
                    case "gls": str = "GlossaryTerm"; break;
                    case "question": str = "question"; break;
                    case "appendix tab":      // spirit 34136
                    case "appendix table":
                    case "appendix tables":
                    case "appendices tab":
                    case "appendices table":
                    case "appendices tables":
                    case "supplementary tab":
                    case "supplementary table":
                    case "supplementary tables":
                    #region spirit 45449
                    case "Supplemental tab":
                    case "Supplemental table":
                    case "Supplemental tables":
                    case "Supplement tab":
                    case "Supplement table":
                    case "Supplement tables":
                    #endregion
                    case "tab": // 36706 tab added
                    case "tableau": //spirit 49178
                    case "table": str = "table"; break;
                    case "scheme":
                    case "schema": str = "scheme"; break; // spirit 42728
                    case "appendix":
                    case "appendices":
                    case "appendixes":
                    case "app": str = "app"; break; // spirit 43271
                    case "example.":
                    case "example":
                        str = SpiceBase.Example_citations(this._lang);
                        break;

                    #region 54959::Lakshmi
                    case "abb.":
                    case "abb":
                    case "abbildung.":
                    case "abbildung":
                        str = "abb";
                        break;
                        #endregion

                        //case "mxdsec": str = "mxdsec"; secTitle.Add(LinkableObject.CleanTitle(obj.Para.Range.Text)); break;

                }
                if (!numbers.ContainsKey(str)) numbers.Add(str, new List<string>());
                numbers[str].Add(obj.Number);
                this._numbersContainsHyphen = (this._numbersContainsHyphen || obj.Number.Contains('-'));
            }

            if (numbers.Count == 0) return String.Empty;

            foreach (string str in numbers.Keys)
            {
                switch (str)
                {
                    case "fig":
                        #region spirit 33644
                        this._prefixes.Add("supplementary figures");  // spirit 34136
                        this._prefixes.Add("supplementary figure");
                        this._prefixes.Add("supplementary figs");
                        this._prefixes.Add("supplementary fig");
                        this._prefixes.Add("Supplemental figures"); //spirit 45449
                        this._prefixes.Add("Supplemental figure");
                        this._prefixes.Add("Supplemental figs");
                        this._prefixes.Add("Supplemental fig");
                        this._prefixes.Add("Supplement figures");
                        this._prefixes.Add("Supplement figure");
                        this._prefixes.Add("Supplement figs");
                        this._prefixes.Add("Supplement fig");
                        this._prefixes.Add("appendix figures");
                        this._prefixes.Add("appendix figure.");
                        this._prefixes.Add("appendix figure");
                        this._prefixes.Add("appendix figs");
                        this._prefixes.Add("appendix fig.");
                        this._prefixes.Add("appendix fig");
                        #endregion
                        #region spirit::41294
                        this._prefixes.Add("vidéo");
                        this._prefixes.Add("vidéos");
                        this._prefixes.Add("photo");
                        this._prefixes.Add("photos");
                        this._prefixes.Add("animation");
                        this._prefixes.Add("animations");
                        #endregion
                        #region spirit 47388
                        this._prefixes.Add("fig. preview");
                        this._prefixes.Add("figs. preview");
                        this._prefixes.Add("figure preview");
                        this._prefixes.Add("figures preview");
                        #endregion
                        this._prefixes.Add("figure");
                        this._prefixes.Add("fig");
                        if (this._pathInfo.ClientCode == 3501) //Spirit #: 	65747
                        { pattern += "|" + string.Format(@"\b(?:(?:appendi(?:ces|x)|inline supplementary|supplementary|supplemental|supporting|supplement|suppl)[ \u00A0\u2009\t\.]*)?(?:figure|animation|e?vidéo|photo|fig)[s]?[\. \u00A0\u2009\t]*(?:preview[\s]*)?[\(]?({0}){1}(({3}({0}){1})*({2}({0}){1})?)?[\)]?", this.GenerateLinkPattern(numbers[str], true, true), String.Empty, this._numbersContainsHyphen ? Crosslinking._seplm : Crosslinking._seplh, this._numbersContainsHyphen ? Crosslinking._sepm : Crosslinking._seph); }
                        else pattern += "|" + string.Format(@"\b(?:(?:appendi(?:ces|x)|inline supplementary|supplementary|supplemental|supporting|supplement|suppl)[ \u00A0\u2009\t\.]*)?(?:figure|animation|e?vidéo|photo|fig)[s]?[\. \u00A0\u2009\t]*(?:preview[\s]*)?({0}){1}(({3}({0}){1})*({2}({0}){1})?)?", this.GenerateLinkPattern(numbers[str], true, true), String.Empty, this._numbersContainsHyphen ? Crosslinking._seplm : Crosslinking._seplh, this._numbersContainsHyphen ? Crosslinking._sepm : Crosslinking._seph); //spirit::41294 added photo,video,animation // spirit 47388 (?:preview[\s]*)? added
                        break;

                    case "table": //spirit ID 13506 
                        this._prefixes.Add("supplementary tables");  // spirit 34136
                        this._prefixes.Add("supplementary table");
                        this._prefixes.Add("supplementary tab");
                        this._prefixes.Add("Supplemental tables"); // spirit 45449
                        this._prefixes.Add("Supplemental table");
                        this._prefixes.Add("Supplement table");
                        this._prefixes.Add("Supplemental tab");
                        this._prefixes.Add("Supplement tables");
                        this._prefixes.Add("Supplement tab");
                        this._prefixes.Add("appendices tables");
                        this._prefixes.Add("appendices table");
                        this._prefixes.Add("appendix tables");
                        this._prefixes.Add("appendix table");
                        this._prefixes.Add("appendices tab");
                        this._prefixes.Add("appendix tab");
                        this._prefixes.Add("tab");
                        this._prefixes.Add(str);
                        #region   spirit 49178
                        //pattern += "|" + string.Format(@"\b(?:(?:appendi(?:ces|x)|inline supplementary|supplementary|supplemental|supporting|supplement|suppl)[ \u00A0\u2009\t\.]*)?(?:{0}|tab)[s]?[\. \u00A0\u2009\t]*({1}){2}(({4}({1}){2})*({3}({1}){2})?)?", str, this.GenerateLinkPattern(numbers[str], true, true), String.Empty, this._numbersContainsHyphen ? Crosslinking._seplm : Crosslinking._seplh, this._numbersContainsHyphen ? Crosslinking._sepm : Crosslinking._seph); // spirit 34136 appendix added. // 36706 tab added
                        if (string.Compare(this._lang, "fr", true) == 0)
                        {
                            this._prefixes.Add("tableau");
                            this._prefixes.Add("tableaux");
                            pattern += "|" + string.Format(@"\b(?:(?:appendi(?:ces|x)|inline supplementary|supplementary|supplemental|supporting|supplement|suppl)[ \u00A0\u2009\t\.]*)?(?:{0}|tableau|tableaux|tab)[s]?[\. \u00A0\u2009\t]*({1}){2}(({4}({1}){2})*({3}({1}){2})?)?", str, this.GenerateLinkPattern(numbers[str], true, true), String.Empty, this._numbersContainsHyphen ? Crosslinking._seplm : Crosslinking._seplh, this._numbersContainsHyphen ? Crosslinking._sepm : Crosslinking._seph); // spirit 34136 appendix added. // 36706 tab added
                        }
                        else
                        {
                            pattern += "|" + string.Format(@"\b(?:(?:appendi(?:ces|x)|inline supplementary|supplementary|supplemental|supporting|supplement|suppl)[ \u00A0\u2009\t\.]*)?(?:{0}|tab)[s]?[\. \u00A0\u2009\t]*({1}){2}(({4}({1}){2})*({3}({1}){2})?)?", str, this.GenerateLinkPattern(numbers[str], true, true), String.Empty, this._numbersContainsHyphen ? Crosslinking._seplm : Crosslinking._seplh, this._numbersContainsHyphen ? Crosslinking._sepm : Crosslinking._seph); // spirit 34136 appendix added. // 36706 tab added
                        }
                        #endregion
                        break;
                    case "notes"://nivetha
                        this._prefixes.Add("Competing interests");
                        this._prefixes.Add("Data and Materials availability");
                        this._prefixes.Add("Supporting information");
                        this._prefixes.Add("Supplementary information");
                        this._prefixes.Add("Supplementary CIF data-\\d+");
                        this._prefixes.Add("Supplemental Materials");
                        this._prefixes.Add("Note(\\s*)(\\d+)");
                        pattern += "|" + string.Format(@"(\*|\#|\u2020|\u2020\u2020|\u0023|Competing interests|Data and Materials availability|(Supplemental|Supporting|Supplementary) (Materials|Information|CIF data-(\d+))|Note(\s*)(\d+)|(Tab|Fig|Sch|Eq(n)?|Chart|Movie|Text|Sect)(\.)?(ion|le|ure|eme|uation)?(s)?(\s*)(\.)?(\s*)(\(|\[)?(((s)\d+[a-z]?((-|,|(,)?(\s*)and)?(\s*)((s)\d+[a-z]?))?)((-|,|(,)?(\s*)and)?(\s*)((s)\d+[a-z]?)((-|,|(,)?(\s*)and)?(\s*)((s)\d+[a-z]?))?)*)(\)|\])?)", this.GenerateLinkPattern(numbers[str], true, true), String.Empty, this._numbersContainsHyphen ? Crosslinking._seplm : Crosslinking._seplh, this._numbersContainsHyphen ? Crosslinking._sepm : Crosslinking._seph);
                        break;
                    case "box":
                        this._prefixes.Add("boxes");
                        this._prefixes.Add("box");

                        pattern += "|" + string.Format(@"\b(?:boxes|box)[s]?[\. \u00A0\u2009\t]*({0}){1}(({3}({0}){1})*({2}({0}){1})?)?", this.GenerateLinkPattern(numbers[str], true, true), String.Empty, this._numbersContainsHyphen ? Crosslinking._seplm : Crosslinking._seplh, this._numbersContainsHyphen ? Crosslinking._sepm : Crosslinking._seph);
                        break;

                    case "ben":
                    case "bfn":
                        if (str == "ben") { this._prefixes.Add("endnote"); } else { this._prefixes.Add("footnote"); }
                        pattern = "|" + string.Format(@"\b(?<=({4}[\. \u00A0\u2009\t]*))({0}){1}(({3}({0}){1})*({2}({0}){1})?)?", this.GenerateLinkPattern(numbers[str], true, true), String.Empty, this._numbersContainsHyphen ? Crosslinking._seplm : Crosslinking._seplh, this._numbersContainsHyphen ? Crosslinking._sepm : Crosslinking._seph, str == "ben" ? "endnotes?" : "footnotes?");
                        break;
                    case "eq":
                        this._prefixes.Add("reaction equation"); // 36400
                        this._prefixes.Add("summation");
                        this._prefixes.Add("relation");
                        this._prefixes.Add("regression");
                        this._prefixes.Add("reaction");
                        this._prefixes.Add("formula");
                        this._prefixes.Add("expression");
                        this._prefixes.Add("equ");
                        this._prefixes.Add("equation");
                        this._prefixes.Add("eqn");
                        this._prefixes.Add("eq");
                        this._prefixes.Add("eq.");
                        this._prefixes.Add("eqs");
                        this._prefixes.Add("equ.");
                        this._prefixes.Add("condition");

                        List<string> lequation = SpiceBase.Eq_citations(this._lang).Split(new string[] { "|" }, StringSplitOptions.RemoveEmptyEntries).ToList();  // 36400
                        this._prefixes.AddRange(lequation);

                        ///pattern += "|" + string.Format(@"\b(?:reaction equation|summation|relation|regression|reaction|formula|expression|equ|equation|eqn|eq|condition)[s]?[\. \u00A0\u2009\t]*(({0})(({2}({0}))*{1}({0}))?", this.GenerateLinkPattern(numbers[str]), this._numbersContainsHyphen ? Crosslinking._seplm : Crosslinking._seplh, this._numbersContainsHyphen ? Crosslinking._sepm : Crosslinking._seph);
                        switch (this._lang.ToLower()) // 36400
                        {
                            case "de":
                                pattern += "|" + string.Format(@"\b(?:Gleichung|Gl)[\. \u00A0\u2009\t]*(({0})(({2}({0}))*{1}({0}))?)\b", this.GenerateLinkPattern(numbers[str]), Crosslinking._seplm_de, this._numbersContainsHyphen ? Crosslinking._sepm_de : Crosslinking._seph_de);
                                pattern += "|" + string.Format(@"\(({0})\)(({2}\(({0})\))*{1}\(({0})\))?", this.GenerateLinkPattern(numbers[str], true), Crosslinking._seplm_de, this._numbersContainsHyphen ? Crosslinking._sepm_de : Crosslinking._seph_de);
                                pattern += "|" + string.Format(@"\[({0})\](({2}\[({0})\])*{1}\[({0})\])?)", this.GenerateLinkPattern(numbers[str], true), Crosslinking._seplm_de, this._numbersContainsHyphen ? Crosslinking._sepm_de : Crosslinking._seph_de);

                                ///pattern += "|" + string.Format(@"\b(?:Gleichung|Gl)[\. \u00A0\u2009\t]*((({0})(({2}({0}))*{1}({0}))?)\b", this.GenerateLinkPattern(numbers[str]), this._numbersContainsHyphen ? Crosslinking._seplm_de : Crosslinking._seplm_de, this._numbersContainsHyphen ? Crosslinking._sepm_de : Crosslinking._seph_de);
                                ///pattern += "|" + string.Format(@"\(({0})\)(({2}\(({0})\))*{1}\(({0})\))?", this.GenerateLinkPattern(numbers[str], true), this._numbersContainsHyphen ? Crosslinking._seplm_de : Crosslinking._seplm_de, this._numbersContainsHyphen ? Crosslinking._sepm_de : Crosslinking._seph_de);
                                ///pattern += "|" + string.Format(@"\[({0})\](({2}\[({0})\])*{1}\[({0})\])?)", this.GenerateLinkPattern(numbers[str], true), this._numbersContainsHyphen ? Crosslinking._seplm_de : Crosslinking._seplm_de, this._numbersContainsHyphen ? Crosslinking._sepm_de : Crosslinking._seph_de);

                                if (this._interact)
                                {
                                    pattern += "|" + string.Format(@"\(({0})\)(({2}\(({0})\))*{1}\(({0})\))?", this.GenerateLinkPattern(numbers[str], true), this._numbersContainsHyphen ? Crosslinking._seplm_de : Crosslinking._seplh_de, this._numbersContainsHyphen ? Crosslinking._sepm_de : Crosslinking._seph_de);
                                }
                                break;

                            default:
                                pattern += "|" + string.Format(@"\b(?:reaction equation|regression|expression|summation|condition|relation|reaction|equation|formula|equ|eqn|eq)[s]?[\. \u00A0\u2009\t]*(({0})(({2}({0}))*{1}({0}))?\b", this.GenerateLinkPattern(numbers[str], true), this._numbersContainsHyphen ? Crosslinking._seplm : Crosslinking._seplh, this._numbersContainsHyphen ? Crosslinking._sepm : Crosslinking._seph); // spirit 30757 order re-arranged & * --> + // spirit 34800 \b added at last. // 37097 part label added


                                pattern += "|" + string.Format(@"(\()?({0})(\))?(({2}(\()?({0})(\))?)*{1}(\()?({0})(\))?)?", this.GenerateLinkPattern(numbers[str], true), this._numbersContainsHyphen ? Crosslinking._seplm : Crosslinking._seplh, this._numbersContainsHyphen ? Crosslinking._sepm : Crosslinking._seph); // 37097 part label added
                                pattern += "|" + string.Format(@"(\[)?({0})(\])?(({2}(\[)?({0})(\])?)*{1}(\[)?({0})(\])?)?)", this.GenerateLinkPattern(numbers[str], true), this._numbersContainsHyphen ? Crosslinking._seplm : Crosslinking._seplh, this._numbersContainsHyphen ? Crosslinking._sepm : Crosslinking._seph); // 37097 part label added

                                if (this._interact) //24670
                                {
                                    pattern += "|" + string.Format(@"\(({0})\)(({2}\(({0})\))*{1}\(({0})\))?", this.GenerateLinkPattern(numbers[str], true), this._numbersContainsHyphen ? Crosslinking._seplm : Crosslinking._seplh, this._numbersContainsHyphen ? Crosslinking._sepm : Crosslinking._seph); // 37097 part label added
                                }
                                break;
                        }

                        //if (!this._citationStyle.Contains("(")) pattern += "|" + string.Format(@"\(({0})\)(({2}\(({0})\))*{1}\(({0})\))?", this.GenerateLinkPattern(numbers[key]), CrossLinking._seplm, CrossLinking._sepm);
                        //if (!this._citationStyle.Contains("[")) pattern += "|" + string.Format(@"\[({0})\](({2}\[({0})\])*{1}\[({0})\])?", this.GenerateLinkPattern(numbers[key]), CrossLinking._seplm, CrossLinking._sepm);
                        break;

                    case "formula":
                        //this._prefixes.Add("reaction equation"); // 36400
                        //this._prefixes.Add("summation");
                        //this._prefixes.Add("relation");
                        //this._prefixes.Add("regression");
                        //this._prefixes.Add("reaction");
                        //this._prefixes.Add("formula");
                        //this._prefixes.Add("expression");
                        //this._prefixes.Add("equ");
                        //this._prefixes.Add("equation");
                        //this._prefixes.Add("eqn");
                        //this._prefixes.Add("eq");
                        //this._prefixes.Add("condition");

                        List<string> equationlist = SpiceBase.Eq_citations(this._lang).Split(new string[] { "|" }, StringSplitOptions.RemoveEmptyEntries).ToList();  // 36400
                        this._prefixes.AddRange(equationlist);

                        ///pattern += "|" + string.Format(@"\b(?:reaction equation|summation|relation|regression|reaction|formula|expression|equ|equation|eqn|eq|condition)[s]?[\. \u00A0\u2009\t]*(({0})(({2}({0}))*{1}({0}))?", this.GenerateLinkPattern(numbers[str]), this._numbersContainsHyphen ? Crosslinking._seplm : Crosslinking._seplh, this._numbersContainsHyphen ? Crosslinking._sepm : Crosslinking._seph);
                        switch (this._lang.ToLower()) // 36400
                        {
                            case "de":
                                pattern += "|" + string.Format(@"\b(?:Gleichung|Gl)[\. \u00A0\u2009\t]*((({0})(({2}({0}))*{1}({0}))?)\b", this.GenerateLinkPattern(numbers[str]), Crosslinking._seplm_de, this._numbersContainsHyphen ? Crosslinking._sepm_de : Crosslinking._seph_de);
                                pattern += "|" + string.Format(@"\(({0})\)(({2}\(({0})\))*{1}\(({0})\))?", this.GenerateLinkPattern(numbers[str], true), Crosslinking._seplm_de, this._numbersContainsHyphen ? Crosslinking._sepm_de : Crosslinking._seph_de);
                                pattern += "|" + string.Format(@"\[({0})\](({2}\[({0})\])*{1}\[({0})\])?)", this.GenerateLinkPattern(numbers[str], true), Crosslinking._seplm_de, this._numbersContainsHyphen ? Crosslinking._sepm_de : Crosslinking._seph_de);

                                ///pattern += "|" + string.Format(@"\b(?:Gleichung|Gl)[\. \u00A0\u2009\t]*((({0})(({2}({0}))*{1}({0}))?)\b", this.GenerateLinkPattern(numbers[str]), this._numbersContainsHyphen ? Crosslinking._seplm_de : Crosslinking._seplm_de, this._numbersContainsHyphen ? Crosslinking._sepm_de : Crosslinking._seph_de);
                                ///pattern += "|" + string.Format(@"\(({0})\)(({2}\(({0})\))*{1}\(({0})\))?", this.GenerateLinkPattern(numbers[str], true), this._numbersContainsHyphen ? Crosslinking._seplm_de : Crosslinking._seplm_de, this._numbersContainsHyphen ? Crosslinking._sepm_de : Crosslinking._seph_de);
                                ///pattern += "|" + string.Format(@"\[({0})\](({2}\[({0})\])*{1}\[({0})\])?)", this.GenerateLinkPattern(numbers[str], true), this._numbersContainsHyphen ? Crosslinking._seplm_de : Crosslinking._seplm_de, this._numbersContainsHyphen ? Crosslinking._sepm_de : Crosslinking._seph_de);

                                if (this._interact)
                                {
                                    pattern += "|" + string.Format(@"\(({0})\)(({2}\(({0})\))*{1}\(({0})\))?", this.GenerateLinkPattern(numbers[str], true), this._numbersContainsHyphen ? Crosslinking._seplm_de : Crosslinking._seplh_de, this._numbersContainsHyphen ? Crosslinking._sepm_de : Crosslinking._seph_de);
                                }
                                break;

                            default:
                                pattern += "|" + string.Format(@"\b(?:reaction equation|regression|expression|summation|condition|relation|reaction|equation|formula|equ|eqn|eq)[s]?[\. \u00A0\u2009\t]*(({0})(({2}({0}))*{1}({0}))?\b", this.GenerateLinkPattern(numbers[str], true), this._numbersContainsHyphen ? Crosslinking._seplm : Crosslinking._seplh, this._numbersContainsHyphen ? Crosslinking._sepm : Crosslinking._seph); // spirit 30757 order re-arranged & * --> + // spirit 34800 \b added at last. // 37097 part label added


                                pattern += "|" + string.Format(@"\(({0})\)(({2}\(({0})\))*{1}\(({0})\))?", this.GenerateLinkPattern(numbers[str], true), this._numbersContainsHyphen ? Crosslinking._seplm : Crosslinking._seplh, this._numbersContainsHyphen ? Crosslinking._sepm : Crosslinking._seph); // 37097 part label added
                                pattern += "|" + string.Format(@"\[({0})\](({2}\[({0})\])*{1}\[({0})\])?)", this.GenerateLinkPattern(numbers[str], true), this._numbersContainsHyphen ? Crosslinking._seplm : Crosslinking._seplh, this._numbersContainsHyphen ? Crosslinking._sepm : Crosslinking._seph); // 37097 part label added

                                if (this._interact) //24670
                                {
                                    pattern += "|" + string.Format(@"\(({0})\)(({2}\(({0})\))*{1}\(({0})\))?", this.GenerateLinkPattern(numbers[str], true), this._numbersContainsHyphen ? Crosslinking._seplm : Crosslinking._seplh, this._numbersContainsHyphen ? Crosslinking._sepm : Crosslinking._seph); // 37097 part label added
                                }
                                break;
                        }

                        //if (!this._citationStyle.Contains("(")) pattern += "|" + string.Format(@"\(({0})\)(({2}\(({0})\))*{1}\(({0})\))?", this.GenerateLinkPattern(numbers[key]), CrossLinking._seplm, CrossLinking._sepm);
                        //if (!this._citationStyle.Contains("[")) pattern += "|" + string.Format(@"\[({0})\](({2}\[({0})\])*{1}\[({0})\])?", this.GenerateLinkPattern(numbers[key]), CrossLinking._seplm, CrossLinking._sepm);
                        break;

                    case "sec":
                        //this._prefixes.Add("section"); // 36379
                        //this._prefixes.Add("sect");
                        //this._prefixes.Add("sec");
                        //this._prefixes.Add("heading");
                        //this._prefixes.Add("subheading");
                        //this._prefixes.Add("subsection");

                        List<string> sectionList = SpiceBase.Section_citations(this._lang).Split(new string[] { "|" }, StringSplitOptions.RemoveEmptyEntries).ToList();  // 36379
                        this._prefixes.AddRange(sectionList);

                        //pattern += "|" + string.Format(@"\b(?:sub[ ]?section|section|sect|sec|sub[ ]?heading)[s]?[\. \u00A0\u2009\t]*({0})(({2}({0}))*{1}({0}))?\b", this.GenerateLinkPattern(numbers[str]), this._numbersContainsHyphen ? Crosslinking._seplm : Crosslinking._seplh, this._numbersContainsHyphen ? Crosslinking._sepm : Crosslinking._seph);
                        switch (this._lang.ToLower()) // 36379
                        {
                            case "de":
                                pattern += "|" + string.Format(@"\b(?:Abschnitt|Abschn)[\. \u00A0\u2009\t]*({0})(({2}({0}))*{1}({0}))?\b", this.GenerateLinkPattern(numbers[str]), this._numbersContainsHyphen ? Crosslinking._seplm_de : Crosslinking._seplh_de, this._numbersContainsHyphen ? Crosslinking._sepm_de : Crosslinking._seph_de);
                                break;
                            default://karups 06032025
                                pattern += "|" + string.Format(@"\b(?:(sub|see(\s*)(the)?)?(\s*)(section|sect|sec|heading|see(\s*)(the)?)(s)?)[\. \u00A0\u2009\t]*({0})(({2}({0}))*{1}({0}))?\b", this.GenerateLinkPattern(numbers[str]), this._numbersContainsHyphen ? Crosslinking._seplm : Crosslinking._seplh, this._numbersContainsHyphen ? Crosslinking._sepm : Crosslinking._seph);
                                break;
                        }
                        break;

                    case "app":
                        this._prefixes.Add("appendices");
                        this._prefixes.Add("appendix");
                        this._prefixes.Add("appendixes");
                        //pattern += "|" + string.Format(@"\b(?:appendices|appendix)[\. \u00A0\u2009\t]*({0})(({2}({0}))*{1}({0}))?\b", this.GenerateLinkPattern(numbers[str]), this._numbersContainsHyphen ? Crosslinking._seplm : Crosslinking._seplh, this._numbersContainsHyphen ? Crosslinking._sepm : Crosslinking._seph);
                        pattern += "|" + string.Format(@"\b(?:appendices|appendixes|appendix)[\. \u00A0\u2009\t]*({0})({2}({0}))*\b", this.GenerateLinkPattern(numbers[str]), this._numbersContainsHyphen ? Crosslinking._seplm : Crosslinking._seplh, this._numbersContainsHyphen ? Crosslinking._sepm : Crosslinking._seph); // spirit 43271
                        break;

                    case "clause":
                        this._prefixes.Add("clause");

                        pattern += "|" + string.Format(@"\b(?:clause)[s]?[\. \u00A0\u2009\t]*[\[]?({0})[\]]?(({2}[\[]?({0})[\]]?)*{1}[\[]?({0})[\]]?)?", this.GenerateLinkPattern(numbers[str]), this._numbersContainsHyphen ? Crosslinking._seplm : Crosslinking._seplh, this._numbersContainsHyphen ? Crosslinking._sepm : Crosslinking._seph);
                        //pattern += "|" + string.Format(@"\b(?:clause)[s]?[\. \u00A0\u2009\t]*\[({0})(({2}({0}))*{1}({0}))?\]", this.GenerateLinkPattern(numbers[str]), this._numbersContainsHyphen ? Crosslinking._seplm : Crosslinking._seplh, this._numbersContainsHyphen ? Crosslinking._sepm : Crosslinking._seph);
                        break;
                    case "unnumbered":
                        if (singlefloatLWW)//377817
                        { pattern += "|" + string.Format(@"\b({0})", this.GenerateLinkPattern(numbers[str])); } //@"\b(Fig(?:ure|.?)|tab(?:le|.?))"
                        else
                        { pattern += "|" + string.Format(@"\b({0})\b", this.GenerateLinkPattern(numbers[str])); }
                        break;
                    case "sidebarxref":
                        pattern += "|" + string.Format(@"\b({0})\b", this.GenerateLinkPattern(numbers[str]));
                        break;

                    case "casestudyxref":
                        pattern += "|" + string.Format(@"\b({0})\b", this.GenerateLinkPattern(numbers[str]));
                        break;

                    case "mxdsec":
                        List<string> secList = SpiceBase.Section_citations(this._lang).Split(new string[] { "|" }, StringSplitOptions.RemoveEmptyEntries).ToList();  // 36379
                        this._prefixes.AddRange(secList);
                        pattern += "|" + string.Format(@"(\b(?:sub[ ]?section|section|sect|sec|sub[ ]?heading)[s]?[\. \u00A0\u2009\t]*(({0}) ({1}))(({3}(({0}) ({1})))*{2}(({0}) ({1})))?\b|\b(?:sub[ ]?section|section|sect|sec|sub[ ]?heading)[s]?[\. \u00A0\u2009\t]*({0})(({3}({0}))*{2}({0}))?\b|\b({1})\b)", this.GenerateLinkPattern(numbers[str]), this.GenerateLinkPattern(secTitle), this._numbersContainsHyphen ? Crosslinking._seplm : Crosslinking._seplh, this._numbersContainsHyphen ? Crosslinking._sepm : Crosslinking._seph);
                        break;

                    case "supplement":
                        this._prefixes.Add("supplement");
                        if (this._pathInfo.ClientCode == 3501)
                        {
                            string SupplementPattern = null; //_pathInfo.ClientPreferences.GetValue("SupplementPattern", string.Empty);//123709
                                                             // SupplementPattern=(Figure|Scheme|Table|Suppl. Fig.|Fig|Video|Equation|Movie)(s)?
                            if (!string.IsNullOrEmpty(SupplementPattern))
                            {
                                pattern += string.Format(@"|\b({0}[\. \u00A0\u2009\t]*(S[\.\-\u2013]*\d+[\s\u00A0\u2009A-Za-z]?(, [a-zA-Z])?|S[\.\-\u2013]*\d+[\s\u00A0\u2009]*[A-Za-z]|S[\.\-\u2013]*\d+([\.\-\u2013]\d+)*)([\s\u00A0\u2009]*in the supporting information|[\s\u00A0\u2009]*([\-\u2013]|&|,|and|to|through|,? or)[\s\u00A0\u2009]*({0})?[\. \u00A0\u2009\t]*(S[\.\-\u2013]*\d+[A-Za-z]|S[\.\-\u2013]*\d+([\.\-\u2013]\d+)*))*|supporting information|Supplementary Information|(Video|Text|Equation|Movie|Sec\.)[\. \u00A0\u2009\t]*S\d+ in supporting information|(Figures|Tables)[\. \u00A0\u2009\t]*S\d+[a-zA-Z]?([\s\--]| and )+[a-zA-Z]|(Figures|Tables)[\. \u00A0\u2009\t]*S\d+[a-zA-Z]?([\s\--]| and )+S\d+)\b", SupplementPattern);
                            }
                            else
                            {
                                pattern += "|" + @"\b((Figure|Scheme|Table|Suppl. Fig.|Fig)[\. \u00A0\u2009\t]*(S[\.\-\u2013]*\d+[\s\u00A0\u2009A-Za-z]?(, [a-zA-Z])?|S[\.\-\u2013]*\d+[\s\u00A0\u2009]*[A-Za-z]|S[\.\-\u2013]*\d+([\.\-\u2013]\d+)*)([\s\u00A0\u2009]*in the supporting information|[\s\u00A0\u2009]*([\-\u2013]|&|,|and|to|through|,? or)[\s\u00A0\u2009]*(Figure|Scheme|Table|Suppl. Fig.|Fig)?[\. \u00A0\u2009\t]*(S[\.\-\u2013]*\d+[A-Za-z]|S[\.\-\u2013]*\d+([\.\-\u2013]\d+)*))*|supporting information|Supplementary Information|(Video|Text|Equation|Movie|Sec\.)[\. \u00A0\u2009\t]*S\d+ in supporting information|(Figures|Tables)[\. \u00A0\u2009\t]*S\d+[a-zA-Z]?([\s\--]| and )+[a-zA-Z]|(Figures|Tables)[\. \u00A0\u2009\t]*S\d+[a-zA-Z]?([\s\--]| and )+S\d+)\b"; //STAMPS 395690
                            }

                        }
                        else
                        { pattern += "|" + string.Format(@"\b(?:{4}|{0})({1})[s]?[\. \u00A0\u2009\t]*({2})(?:{3}({2}))?", this.GenerateLinkPattern(numbers[str], true), SpiceBase.Const_Floats(this._lang), SpiceBase._num, SpiceBase._seph, SpiceBase.Const_Supplement(this._lang)); }
                        break;

                    case "#":
                        this._prefixes.Clear();

                        pattern += "|" + string.Format(@"({0}){2}\b{3}{4}({1}({0}){2}\b{3}{4})*", this.GenerateLinkPattern(numbers[str]), this._numbersContainsHyphen ? Crosslinking._sepm : Crosslinking._seph, this._isAlphaNumeric ? "[A-Za-z]?" : string.Empty, this._isAsterisk ? "[\\u002A\\u2022]*" : string.Empty, @"(\,? [\(]?([p]{1,2}|[sS]ee[\s]*[Cc]hapters?)[\. ]+\d+([\u2013]\d+)?[\)]?)?"); //spirit 33199 //spirit 33635 ( [\(]?[p]{1,2}[\. ]\d+([\u2013]\d+)?[\)]?)?{old}
                        pattern = Regex.Replace(pattern, @"\b(\d+)[a-z]\b", "$1" + Crosslinking._prt1);
                        pattern = pattern.Replace(@"\.", @"\.?");

                        break;

                    case "footnote":
                        pattern += "|" + string.Format(@"\b({0})({1}({0}))*\b", this.GenerateLinkPattern(numbers[str]), Crosslinking._ssps);
                        pattern = pattern.Replace(@"\.", @"\.?");
                        break;

                    case "chapter":
                        //this._prefixes.Add("chapter");
                        //this._prefixes.Add("chap");
                        //this._prefixes.Add("ch");
                        //this._prefixes.Add("capítulo");//Due to 68941 ticket feedback
                        bool sepLink = false; //ELS_GERMAN
                        string sChapterLink = null;// this._pathInfo.ClientPreferences.GetValue("SeparateExternalChapterLink", sepLink.ToString());
                        bool.TryParse(sChapterLink, out sepLink);

                        if (this._lang.ToLower() == "de")//German update - comment above four lines.
                        {
                            pattern += sepLink ? "|" + string.Format(@"\b(?:Kapitel|kap)[s]?[\. \u00A0\u2009\t]*({0})({2}[\. \u00A0\u2009\t]*({0}))*", this.GenerateLinkPattern(numbers[str]), this._numbersContainsHyphen ? Crosslinking._seplm : Crosslinking._seplh, this._numbersContainsHyphen ? Crosslinking._sepm : Crosslinking._seph) : "|" + string.Format(@"\b(?:Kapitel|kap)[s]?[\. \u00A0\u2009\t]*({0})({2}(?:Kapitel|kap)?[\. \u00A0\u2009\t]*({0}))*", this.GenerateLinkPattern(numbers[str]), this._numbersContainsHyphen ? Crosslinking._seplm : Crosslinking._seplh, this._numbersContainsHyphen ? Crosslinking._sepm : Crosslinking._seph);
                        }
                        else
                        {
                            pattern += "|" + string.Format(@"\b(?:capítulo|chapter|chap|ch)[s]?[\. \u00A0\u2009\t]*({0})({2}(?:capítulo|chapter|chap|ch)?[\. \u00A0\u2009\t]*({0}))*", this.GenerateLinkPattern(numbers[str]), this._numbersContainsHyphen ? Crosslinking._seplm : Crosslinking._seplh, this._numbersContainsHyphen ? Crosslinking._sepm : Crosslinking._seph);  // spirit 43271
                        }
                        break;

                    case "h":
                        this._prefixes.Add(str);
                        pattern += "|" + string.Format(@"\b({0})(({2}({0}))*{1}({0}))?\b", this.GenerateLinkPattern(numbers[str]), this._numbersContainsHyphen ? Crosslinking._seplm : Crosslinking._seplh, this._numbersContainsHyphen ? Crosslinking._sepm : Crosslinking._seph);
                        //pattern += "|" + string.Format(@"\b({0})({1}({0}))*\b", this.GenerateLinkPattern(numbers[str]), Crosslinking._ssps);
                        break;

                    case "keyTerm":
                        pattern += "|" + string.Format(@"({0})", this.GenerateLinkPattern(numbers[str]));
                        break;

                    case "GlossaryTerm":
                        pattern = "|" + string.Format(@"\b(?<=((see (also)?)[\. \u00A0\u2009\t]*))({0})({1}({0}))*\b", this.GenerateLinkPattern(numbers[str]), Crosslinking._ssps);
                        break;

                    case "question":
                        this._prefixes.Add(str);
                        pattern += "|" + string.Format(@"\b(?:question)[s]?[\. \u00A0\u2009\t]*({0}){1}(({3}({0}){1})*({2}({0}){1})?)?", this.GenerateLinkPattern(numbers[str]), String.Empty, this._numbersContainsHyphen ? Crosslinking._seplm : Crosslinking._seplh, this._numbersContainsHyphen ? Crosslinking._sepm : Crosslinking._seph);
                        break;

                    case "scheme": // spirit 42728
                        this._prefixes.Add("scheme");
                        this._prefixes.Add("schema");
                        pattern += "|" + string.Format(@"\b(?:scheme|schema)[s]?[\. \u00A0\u2009\t]*({0}){1}(({3}({0}){1})*({2}({0}){1})?)?", this.GenerateLinkPattern(numbers[str], true, true), String.Empty, this._numbersContainsHyphen ? Crosslinking._seplm : Crosslinking._seplh, this._numbersContainsHyphen ? Crosslinking._sepm : Crosslinking._seph);
                        break;

                    case "appendixunnumbered": //spirit 50331
                        this._prefixes.Add("appendices");
                        this._prefixes.Add("appendix");
                        this._prefixes.Add("appendixes");
                        pattern += "|" + string.Format(@"\b({0})\b", this.GenerateLinkPattern(numbers[str], addSingularandPlural: true));
                        break;

                    #region 54959::Lakshmi
                    case "abb":
                        this._prefixes.Add(str);

                        if (this._lang.ToLower() == "de")
                        {
                            pattern += "|" + string.Format(@"\b(?:Abbildung|Abb)[\. \u00A0\u2009\t]*({0})(({2}({0}))*{1}({0}))?\b", this.GenerateLinkPattern(numbers[str], true), this._numbersContainsHyphen ? Crosslinking._seplm_de : Crosslinking._seplh_de, this._numbersContainsHyphen ? Crosslinking._sepm_de : Crosslinking._seph_de);
                        }
                        else
                        {
                            pattern += "|" + string.Format(@"\b(?:{0})[s]?[\. \u00A0\u2009\t]*({1}){2}(({4}({1}){2})*({3}({1}){2})?)?\b", str, this.GenerateLinkPattern(numbers[str], true), String.Empty, this._numbersContainsHyphen ? Crosslinking._seplm : Crosslinking._seplh, this._numbersContainsHyphen ? Crosslinking._sepm : Crosslinking._seph);
                        }
                        break;
                    #endregion

                    case "part":
                        pattern += "|" + string.Format(@"\b(?:part)[\. \u00A0\u2009\t]*({0})({2}({0}))*\b", this.GenerateLinkPattern(numbers[str]), this._numbersContainsHyphen ? Crosslinking._seplm : Crosslinking._seplh, this._numbersContainsHyphen ? Crosslinking._sepm : Crosslinking._seph);
                        break;

                    default:

                        if (this._checkPrefixSuffix)
                        {
                            pattern += "|" + string.Format(@"(\bsection[s,]?[\s]*|\bearlier in[\s]*|\bsee[\s]*|\blater[,]? in the[\s]*|\bchapter[\u2019\']s[\s]*|\bsection called[\s]*|\band[\s*]|\bsidebar[\u00A0\u0020\u2009\t]*|\bsidebar entitled[\u00A0\u0020\u2009\t]*|\bsidebar titled[\u00A0\u0020\u2009\t]*|section about[\u00A0\u0020\u2009\t]*|\bSee[\u00A0\u0020\u2009\t]*)?[\u2018\u201C][\[]?({0})[\]]?[\.\,]?([\u2019\u201D]|[\u00A0\u0020\u2009\t]*section,[\u2019\u201D])([\u00A0\u0020\u2009\t]*section\b|[\u00A0\u0020\u2009\t]*earlier in this chapter\b|[\u00A0\u0020\u2009\t]*sidebar\b|[\u00A0\u0020\u2009\t]*later\b)?", string.Join("|", numbers[str].ToArray()));
                        }
                        else
                        {
                            this._prefixes.Add(str);
                            pattern += "|" + string.Format(@"\b(?:{0})[s]?[\. \u00A0\u2009\t]*({1}){2}(({4}({1}){2})*({3}({1}){2})?)?\b", str, this.GenerateLinkPattern(numbers[str]), String.Empty, this._numbersContainsHyphen ? Crosslinking._seplm : Crosslinking._seplh, this._numbersContainsHyphen ? Crosslinking._sepm : Crosslinking._seph);
                        }
                        break;
                }
            }

            return pattern.Substring(1);
        }




        public string GenerateLinkPattern(List<LinkableObject> _floatObjects)
        {
            string pattern = String.Empty;
            this._numbersContainsHyphen = false;
            this._prefixes.Clear();

            Dictionary<string, List<string>> numbers = new Dictionary<string, List<string>>();
            List<string> secTitle = new List<string>();

            foreach (LinkableObject obj in _floatObjects)
            {
                string str = obj.Prefix.Trim().ToLower();
                switch (str)
                {
                    case "fig.":
                    case "fig":
                    case "figure":
                    case "figure.":
                    case "figs.":
                    case "figs":
                    #region spirit::41294
                    case "vidéo":
                    case "vidéos":
                    case "photo":
                    case "photos":
                    case "animation":
                    case "animations":
                    #endregion
                    case "appendix fig.":      // spirit 33644
                    case "appendix fig":
                    case "appendix figs":
                    case "appendix figure.":
                    case "appendix figure":
                    case "appendix figures":
                    case "supplementary fig":  // spirit 34136
                    case "supplementary figs":
                    case "supplementary figure":
                    case "supplementary figures":
                    #region spirit 45449
                    case "Supplemental fig":
                    case "Supplemental figs":
                    case "Supplemental figure":
                    case "Supplemental figures":
                    case "Supplement fig":
                    case "Supplement figs":
                    case "Supplement figure":
                    case "Supplement figures":
                    #endregion
                    #region spirit 47388
                    case "fig preview":
                    case "fig. preview":
                    case "figs preview":
                    case "figs. preview":
                    case "figure preview":
                    case "figures preview":
                    #endregion  
                    case "figures": str = "fig"; break;
                    case "sect":
                    case "section":
                    case "abs": str = "sec"; break; // 36379
                    case "eq.":
                    case "equ": str = "eq"; break;
                    case "gl.": str = "formula"; break; // 36400
                    case "h": str = "h"; break;
                    case "keys": str = "keyTerm"; break;
                    case "question": str = "question"; break;
                    case "appendix tab":      // spirit 34136
                    case "appendix table":
                    case "appendix tables":
                    case "appendices tab":
                    case "appendices table":
                    case "appendices tables":
                    case "supplementary tab":
                    case "supplementary table":
                    case "supplementary tables":
                    #region spirit 45449
                    case "Supplemental tab":
                    case "Supplemental table":
                    case "Supplemental tables":
                    case "Supplement tab":
                    case "Supplement table":
                    case "Supplement tables":
                    #endregion
                    case "tab": // 36706 tab added
                    case "tableau": //spirit 49178
                    case "table": str = "table"; break;
                    case "scheme":
                    case "schema": str = "scheme"; break; // spirit 42728
                    case "appendix":
                    case "appendices":
                    case "appendixes":
                    case "app": str = "app"; break; // spirit 43271
                    case "example.":
                    case "example":
                        str = SpiceBase.Example_citations(this._lang);
                        break;

                    #region 54959::Lakshmi
                    case "abb.":
                    case "abb":
                    case "abbildung.":
                    case "abbildung":
                        str = "abb";
                        break;
                        #endregion

                        //case "mxdsec": str = "mxdsec"; secTitle.Add(LinkableObject.CleanTitle(obj.Para.Range.Text)); break;

                }
                if (!numbers.ContainsKey(str)) numbers.Add(str, new List<string>());
                numbers[str].Add(obj.Number);
                this._numbersContainsHyphen = (this._numbersContainsHyphen || obj.Number.Contains('-'));
            }

            if (numbers.Count == 0) return String.Empty;

            foreach (string str in numbers.Keys)
            {
                switch (str)
                {
                    case "fig":
                        #region spirit 33644
                        this._prefixes.Add("supplementary figures");  // spirit 34136
                        this._prefixes.Add("supplementary figure");
                        this._prefixes.Add("supplementary figs");
                        this._prefixes.Add("supplementary fig");
                        this._prefixes.Add("Supplemental figures"); //spirit 45449
                        this._prefixes.Add("Supplemental figure");
                        this._prefixes.Add("Supplemental figs");
                        this._prefixes.Add("Supplemental fig");
                        this._prefixes.Add("Supplement figures");
                        this._prefixes.Add("Supplement figure");
                        this._prefixes.Add("Supplement figs");
                        this._prefixes.Add("Supplement fig");
                        this._prefixes.Add("appendix figures");
                        this._prefixes.Add("appendix figure.");
                        this._prefixes.Add("appendix figure");
                        this._prefixes.Add("appendix figs");
                        this._prefixes.Add("appendix fig.");
                        this._prefixes.Add("appendix fig");
                        #endregion
                        #region spirit::41294
                        this._prefixes.Add("vidéo");
                        this._prefixes.Add("vidéos");
                        this._prefixes.Add("photo");
                        this._prefixes.Add("photos");
                        this._prefixes.Add("animation");
                        this._prefixes.Add("animations");
                        #endregion
                        #region spirit 47388
                        this._prefixes.Add("fig. preview");
                        this._prefixes.Add("figs. preview");
                        this._prefixes.Add("figure preview");
                        this._prefixes.Add("figures preview");
                        #endregion
                        this._prefixes.Add("figure");
                        this._prefixes.Add("fig");
                        pattern += "|" + string.Format(@"\b(?:(?:appendi(?:ces|x)|inline supplementary|supplementary|supplemental|supporting|supplement|suppl)[ \u00A0\u2009\t\.]*)?(?:figure|animation|e?vidéo|photo|fig)[s]?[\. \u00A0\u2009\t]*(?:preview[\s]*)?({0}){1}(({3}({0}){1})*({2}({0}){1})?)?", this.GenerateLinkPattern(numbers[str], true, true), String.Empty, this._numbersContainsHyphen ? Crosslinking._seplm : Crosslinking._seplh, this._numbersContainsHyphen ? Crosslinking._sepm : Crosslinking._seph); //spirit::41294 added photo,video,animation // spirit 47388 (?:preview[\s]*)? added
                        break;

                    case "table": //spirit ID 13506 
                        this._prefixes.Add("supplementary tables");  // spirit 34136
                        this._prefixes.Add("supplementary table");
                        this._prefixes.Add("supplementary tab");
                        this._prefixes.Add("Supplemental tables"); // spirit 45449
                        this._prefixes.Add("Supplemental table");
                        this._prefixes.Add("Supplement table");
                        this._prefixes.Add("Supplemental tab");
                        this._prefixes.Add("Supplement tables");
                        this._prefixes.Add("Supplement tab");
                        this._prefixes.Add("appendices tables");
                        this._prefixes.Add("appendices table");
                        this._prefixes.Add("appendix tables");
                        this._prefixes.Add("appendix table");
                        this._prefixes.Add("appendices tab");
                        this._prefixes.Add("appendix tab");
                        this._prefixes.Add("tab");
                        this._prefixes.Add(str);
                        #region   spirit 49178
                        //pattern += "|" + string.Format(@"\b(?:(?:appendi(?:ces|x)|inline supplementary|supplementary|supplemental|supporting|supplement|suppl)[ \u00A0\u2009\t\.]*)?(?:{0}|tab)[s]?[\. \u00A0\u2009\t]*({1}){2}(({4}({1}){2})*({3}({1}){2})?)?", str, this.GenerateLinkPattern(numbers[str], true, true), String.Empty, this._numbersContainsHyphen ? Crosslinking._seplm : Crosslinking._seplh, this._numbersContainsHyphen ? Crosslinking._sepm : Crosslinking._seph); // spirit 34136 appendix added. // 36706 tab added
                        if (string.Compare(this._lang, "fr", true) == 0)
                        {
                            this._prefixes.Add("tableau");
                            this._prefixes.Add("tableaux");
                            pattern += "|" + string.Format(@"\b(?:(?:appendi(?:ces|x)|inline supplementary|supplementary|supplemental|supporting|supplement|suppl)[ \u00A0\u2009\t\.]*)?(?:{0}|tableau|tableaux|tab)[s]?[\. \u00A0\u2009\t]*({1}){2}(({4}({1}){2})*({3}({1}){2})?)?", str, this.GenerateLinkPattern(numbers[str], true, true), String.Empty, this._numbersContainsHyphen ? Crosslinking._seplm : Crosslinking._seplh, this._numbersContainsHyphen ? Crosslinking._sepm : Crosslinking._seph); // spirit 34136 appendix added. // 36706 tab added
                        }
                        else
                        {
                            pattern += "|" + string.Format(@"\b(?:(?:appendi(?:ces|x)|inline supplementary|supplementary|supplemental|supporting|supplement|suppl)[ \u00A0\u2009\t\.]*)?(?:{0}|tab)[s]?[\. \u00A0\u2009\t]*({1}){2}(({4}({1}){2})*({3}({1}){2})?)?", str, this.GenerateLinkPattern(numbers[str], true, true), String.Empty, this._numbersContainsHyphen ? Crosslinking._seplm : Crosslinking._seplh, this._numbersContainsHyphen ? Crosslinking._sepm : Crosslinking._seph); // spirit 34136 appendix added. // 36706 tab added
                        }
                        #endregion
                        break;

                    case "box":
                        this._prefixes.Add("boxes");
                        this._prefixes.Add("box");

                        pattern += "|" + string.Format(@"\b(?:boxes|box)[s]?[\. \u00A0\u2009\t]*({0}){1}(({3}({0}){1})*({2}({0}){1})?)?", this.GenerateLinkPattern(numbers[str], true, true), String.Empty, this._numbersContainsHyphen ? Crosslinking._seplm : Crosslinking._seplh, this._numbersContainsHyphen ? Crosslinking._sepm : Crosslinking._seph);
                        break;

                    case "formula":
                        //this._prefixes.Add("reaction equation"); // 36400
                        //this._prefixes.Add("summation");
                        //this._prefixes.Add("relation");
                        //this._prefixes.Add("regression");
                        //this._prefixes.Add("reaction");
                        //this._prefixes.Add("formula");
                        //this._prefixes.Add("expression");
                        //this._prefixes.Add("equ");
                        //this._prefixes.Add("equation");
                        //this._prefixes.Add("eqn");
                        //this._prefixes.Add("eq");
                        //this._prefixes.Add("condition");

                        List<string> equationlist = SpiceBase.Eq_citations(this._lang).Split(new string[] { "|" }, StringSplitOptions.RemoveEmptyEntries).ToList();  // 36400
                        this._prefixes.AddRange(equationlist);


                        switch (this._lang.ToLower()) // 36400
                        {
                            case "de":
                                pattern += "|" + string.Format(@"\b(?:Gleichung|Gl)[\. \u00A0\u2009\t]*((({0})(({2}({0}))*{1}({0}))?)\b", this.GenerateLinkPattern(numbers[str]), Crosslinking._seplm_de, this._numbersContainsHyphen ? Crosslinking._sepm_de : Crosslinking._seph_de);
                                pattern += "|" + string.Format(@"\(({0})\)(({2}\(({0})\))*{1}\(({0})\))?", this.GenerateLinkPattern(numbers[str], true), Crosslinking._seplm_de, this._numbersContainsHyphen ? Crosslinking._sepm_de : Crosslinking._seph_de);
                                pattern += "|" + string.Format(@"\[({0})\](({2}\[({0})\])*{1}\[({0})\])?)", this.GenerateLinkPattern(numbers[str], true), Crosslinking._seplm_de, this._numbersContainsHyphen ? Crosslinking._sepm_de : Crosslinking._seph_de);

                                if (this._interact)
                                {
                                    pattern += "|" + string.Format(@"\(({0})\)(({2}\(({0})\))*{1}\(({0})\))?", this.GenerateLinkPattern(numbers[str], true), this._numbersContainsHyphen ? Crosslinking._seplm_de : Crosslinking._seplh_de, this._numbersContainsHyphen ? Crosslinking._sepm_de : Crosslinking._seph_de);
                                }
                                break;

                            default:
                                pattern += "|" + string.Format(@"\b(?:reaction equation|regression|expression|summation|condition|relation|reaction|equation|formula|equ|eqn|eq)[s]?[\. \u00A0\u2009\t]*(({0})(({2}({0}))*{1}({0}))?\b", this.GenerateLinkPattern(numbers[str], true), this._numbersContainsHyphen ? Crosslinking._seplm : Crosslinking._seplh, this._numbersContainsHyphen ? Crosslinking._sepm : Crosslinking._seph); // spirit 30757 order re-arranged & * --> + // spirit 34800 \b added at last. // 37097 part label added


                                pattern += "|" + string.Format(@"\(({0})\)(({2}\(({0})\))*{1}\(({0})\))?", this.GenerateLinkPattern(numbers[str], true), this._numbersContainsHyphen ? Crosslinking._seplm : Crosslinking._seplh, this._numbersContainsHyphen ? Crosslinking._sepm : Crosslinking._seph); // 37097 part label added
                                pattern += "|" + string.Format(@"\[({0})\](({2}\[({0})\])*{1}\[({0})\])?)", this.GenerateLinkPattern(numbers[str], true), this._numbersContainsHyphen ? Crosslinking._seplm : Crosslinking._seplh, this._numbersContainsHyphen ? Crosslinking._sepm : Crosslinking._seph); // 37097 part label added

                                if (this._interact) //24670
                                {
                                    pattern += "|" + string.Format(@"\(({0})\)(({2}\(({0})\))*{1}\(({0})\))?", this.GenerateLinkPattern(numbers[str], true), this._numbersContainsHyphen ? Crosslinking._seplm : Crosslinking._seplh, this._numbersContainsHyphen ? Crosslinking._sepm : Crosslinking._seph); // 37097 part label added
                                }
                                break;
                        }


                        break;

                    case "sec":
                        //this._prefixes.Add("section"); // 36379
                        //this._prefixes.Add("sect");
                        //this._prefixes.Add("sec");
                        //this._prefixes.Add("heading");
                        //this._prefixes.Add("subheading");
                        //this._prefixes.Add("subsection");

                        List<string> sectionList = SpiceBase.Section_citations(this._lang).Split(new string[] { "|" }, StringSplitOptions.RemoveEmptyEntries).ToList();  // 36379
                        this._prefixes.AddRange(sectionList);

                        //pattern += "|" + string.Format(@"\b(?:sub[ ]?section|section|sect|sec|sub[ ]?heading)[s]?[\. \u00A0\u2009\t]*({0})(({2}({0}))*{1}({0}))?\b", this.GenerateLinkPattern(numbers[str]), this._numbersContainsHyphen ? Crosslinking._seplm : Crosslinking._seplh, this._numbersContainsHyphen ? Crosslinking._sepm : Crosslinking._seph);
                        switch (this._lang.ToLower()) // 36379
                        {
                            case "de":
                                pattern += "|" + string.Format(@"\b(?:Abschnitt|Abschn)[\. \u00A0\u2009\t]*({0})(({2}({0}))*{1}({0}))?\b", this.GenerateLinkPattern(numbers[str]), this._numbersContainsHyphen ? Crosslinking._seplm_de : Crosslinking._seplh_de, this._numbersContainsHyphen ? Crosslinking._sepm_de : Crosslinking._seph_de);
                                break;
                            default:
                                pattern += "|" + string.Format(@"\b(?:sub[ ]?section|section|sect|sec|sub[ ]?heading)[s]?[\. \u00A0\u2009\t]*({0})(({2}({0}))*{1}({0}))?\b", this.GenerateLinkPattern(numbers[str]), this._numbersContainsHyphen ? Crosslinking._seplm : Crosslinking._seplh, this._numbersContainsHyphen ? Crosslinking._sepm : Crosslinking._seph);
                                break;
                        }
                        break;

                    case "app":
                        this._prefixes.Add("appendices");
                        this._prefixes.Add("appendix");
                        this._prefixes.Add("appendixes");
                        //pattern += "|" + string.Format(@"\b(?:appendices|appendix)[\. \u00A0\u2009\t]*({0})(({2}({0}))*{1}({0}))?\b", this.GenerateLinkPattern(numbers[str]), this._numbersContainsHyphen ? Crosslinking._seplm : Crosslinking._seplh, this._numbersContainsHyphen ? Crosslinking._sepm : Crosslinking._seph);
                        pattern += "|" + string.Format(@"\b(?:appendices|appendixes|appendix)[\. \u00A0\u2009\t]*({0})({2}({0}))*\b", this.GenerateLinkPattern(numbers[str]), this._numbersContainsHyphen ? Crosslinking._seplm : Crosslinking._seplh, this._numbersContainsHyphen ? Crosslinking._sepm : Crosslinking._seph); // spirit 43271
                        break;

                    case "clause":
                        this._prefixes.Add("clause");

                        pattern += "|" + string.Format(@"\b(?:clause)[s]?[\. \u00A0\u2009\t]*[\[]?({0})[\]]?(({2}[\[]?({0})[\]]?)*{1}[\[]?({0})[\]]?)?", this.GenerateLinkPattern(numbers[str]), this._numbersContainsHyphen ? Crosslinking._seplm : Crosslinking._seplh, this._numbersContainsHyphen ? Crosslinking._sepm : Crosslinking._seph);
                        //pattern += "|" + string.Format(@"\b(?:clause)[s]?[\. \u00A0\u2009\t]*+\[({0})(({2}({0}))*{1}({0}))?\]", this.GenerateLinkPattern(numbers[str]), this._numbersContainsHyphen ? Crosslinking._seplm : Crosslinking._seplh, this._numbersContainsHyphen ? Crosslinking._sepm : Crosslinking._seph);
                        break;

                    case "unnumbered":
                        pattern += "|" + string.Format(@"\b({0})\b", this.GenerateLinkPattern(numbers[str]));
                        break;

                    case "mxdsec":
                        List<string> secList = SpiceBase.Section_citations(this._lang).Split(new string[] { "|" }, StringSplitOptions.RemoveEmptyEntries).ToList();  // 36379
                        this._prefixes.AddRange(secList);
                        pattern += "|" + string.Format(@"(\b(?:sub[ ]?section|section|sect|sec|sub[ ]?heading)[s]?[\. \u00A0\u2009\t]*(({0}) ({1}))(({3}(({0}) ({1})))*{2}(({0}) ({1})))?\b|\b(?:sub[ ]?section|section|sect|sec|sub[ ]?heading)[s]?[\. \u00A0\u2009\t]*({0})(({3}({0}))*{2}({0}))?\b|\b({1})\b)", this.GenerateLinkPattern(numbers[str]), this.GenerateLinkPattern(secTitle), this._numbersContainsHyphen ? Crosslinking._seplm : Crosslinking._seplh, this._numbersContainsHyphen ? Crosslinking._sepm : Crosslinking._seph);
                        break;

                    case "supplement":
                        this._prefixes.Add("supplement");
                        //pattern += "|" + string.Format(@"\b(?:supplementary |suppl[\.]? |supplemental |supporting |{0})({1})[s]?[\. \u00A0\u2009\t]*({2})(?:{3}({2}))?", this.GenerateLinkPattern(numbers[str], true), SpiceBase._const_floats, SpiceBase._num, SpiceBase._seph);
                        if (this._pathInfo.ClientCode == 3501) //PG4586::Vinothini - Spirit #: 47898
                        { pattern += "|" + @"\b((Figure|Scheme|Table|Suppl. Fig.|Fig)[\. \u00A0\u2009\t]*(S[\.\-\u2013]*\d+[\s\u00A0\u2009A-Za-z]?|S[\.\-\u2013]*\d+[\s\u00A0\u2009]*[A-Za-z]|S[\.\-\u2013]*\d+([\.\-\u2013]\d+)*)([\s\u00A0\u2009]*in the supporting information|[\s\u00A0\u2009]*([\-\u2013]|&|,|and|to|through|,? or)[\s\u00A0\u2009]*(Figure|Scheme|Table|Suppl. Fig.|Fig)?[\. \u00A0\u2009\t]*(S[\.\-\u2013]*\d+[A-Za-z]|S[\.\-\u2013]*\d+([\.\-\u2013]\d+)*))*|supporting information|Supplementary Information)\b"; }
                        else
                        { pattern += "|" + string.Format(@"\b(?:{4}|{0})({1})[s]?[\. \u00A0\u2009\t]*({2})(?:{3}({2}))?", this.GenerateLinkPattern(numbers[str], true), SpiceBase.Const_Floats(this._lang), SpiceBase._num, SpiceBase._seph, SpiceBase.Const_Supplement(this._lang)); }
                        break;

                    case "#":
                        this._prefixes.Clear();

                        //pattern += "|" + string.Format(@"({0}){2}({1}({0}){2})*", this.GenerateLinkPattern(numbers[str]), this._numbersContainsHyphen ? Crosslinking._sepm : Crosslinking._seph, this._isAsterisk ? "[\\u002A\\u2022]*" : string.Empty);
                        //pattern += "|" + string.Format(@"({0})\b{2}{3}({1}({0})\b{2}{3})*", this.GenerateLinkPattern(numbers[str]), this._numbersContainsHyphen ? Crosslinking._sepm : Crosslinking._seph, this._isAsterisk ? "[\\u002A\\u2022]*" : string.Empty, @"( [\(]?[p]{1,2}[\. ]\d+([\u2013]\d+)?[\)]?)?"); //spirit 20038
                        pattern += "|" + string.Format(@"({0}){2}\b{3}{4}({1}({0}){2}\b{3}{4})*", this.GenerateLinkPattern(numbers[str]), this._numbersContainsHyphen ? Crosslinking._sepm : Crosslinking._seph, this._isAlphaNumeric ? "[A-Za-z]?" : string.Empty, this._isAsterisk ? "[\\u002A\\u2022]*" : string.Empty, @"(\,? [\(]?([p]{1,2}|[sS]ee[\s]*[Cc]hapters?)[\. ]+\d+([\u2013]\d+)?[\)]?)?"); //spirit 33199 //spirit 33635 ( [\(]?[p]{1,2}[\. ]\d+([\u2013]\d+)?[\)]?)?{old}
                        pattern = Regex.Replace(pattern, @"\b(\d+)[a-z]\b", "$1" + Crosslinking._prt1);
                        pattern = pattern.Replace(@"\.", @"\.?");
                        //([\(]?[p]{1,2}[\. ]\d+([\u2013]\d+)?[\)]?)?  //To link page number
                        break;

                    case "footnote":
                        pattern += "|" + string.Format(@"\b({0})({1}({0}))*\b", this.GenerateLinkPattern(numbers[str]), Crosslinking._ssps);
                        pattern = pattern.Replace(@"\.", @"\.?");
                        break;

                    case "chapter":
                    case "capítulo":
                        this._prefixes.Add("chapter");
                        this._prefixes.Add("chap");
                        this._prefixes.Add("ch");
                        this._prefixes.Add("capítulo");

                        //pattern += "|" + string.Format(@"\b(?:chapter|chap|ch)[s]?[\. \u00A0\u2009\t]*({0})(({2}(?:chapter|chap|ch)?[\. \u00A0\u2009\t]*({0}))*{1}(?:chapter|chap|ch)?[\. \u00A0\u2009\t]*({0}))?", this.GenerateLinkPattern(numbers[str]), this._numbersContainsHyphen ? Crosslinking._seplm : Crosslinking._seplh, this._numbersContainsHyphen ? Crosslinking._sepm : Crosslinking._seph);
                        pattern += "|" + string.Format(@"\b(?:chapter|chap|ch|capítulo)[s]?[\. \u00A0\u2009\t]*({0})({2}(?:chapter|chap|ch|capítulo)?[\. \u00A0\u2009\t]*({0}))*", this.GenerateLinkPattern(numbers[str]), this._numbersContainsHyphen ? Crosslinking._seplm : Crosslinking._seplh, this._numbersContainsHyphen ? Crosslinking._sepm : Crosslinking._seph);  // spirit 43271
                        break;

                    case "h":
                        this._prefixes.Add(str);
                        pattern += "|" + string.Format(@"\b({0})(({2}({0}))*{1}({0}))?\b", this.GenerateLinkPattern(numbers[str]), this._numbersContainsHyphen ? Crosslinking._seplm : Crosslinking._seplh, this._numbersContainsHyphen ? Crosslinking._sepm : Crosslinking._seph);
                        //pattern += "|" + string.Format(@"\b({0})({1}({0}))*\b", this.GenerateLinkPattern(numbers[str]), Crosslinking._ssps);
                        break;

                    case "keyTerm":
                        pattern += "|" + string.Format(@"({0})", this.GenerateLinkPattern(numbers[str]));
                        break;

                    case "question":
                        this._prefixes.Add(str);
                        pattern += "|" + string.Format(@"\b(?:question)[s]?[\. \u00A0\u2009\t]*({0}){1}(({3}({0}){1})*({2}({0}){1})?)?", this.GenerateLinkPattern(numbers[str]), String.Empty, this._numbersContainsHyphen ? Crosslinking._seplm : Crosslinking._seplh, this._numbersContainsHyphen ? Crosslinking._sepm : Crosslinking._seph);
                        break;

                    case "scheme": // spirit 42728
                        this._prefixes.Add("scheme");
                        this._prefixes.Add("schema");
                        pattern += "|" + string.Format(@"\b(?:scheme|schema)[s]?[\. \u00A0\u2009\t]*({0}){1}(({3}({0}){1})*({2}({0}){1})?)?", this.GenerateLinkPattern(numbers[str], true, true), String.Empty, this._numbersContainsHyphen ? Crosslinking._seplm : Crosslinking._seplh, this._numbersContainsHyphen ? Crosslinking._sepm : Crosslinking._seph);
                        break;

                    case "appendixunnumbered": //spirit 50331
                        this._prefixes.Add("appendices");
                        this._prefixes.Add("appendix");
                        this._prefixes.Add("appendixes");
                        pattern += "|" + string.Format(@"\b({0})\b", this.GenerateLinkPattern(numbers[str], addSingularandPlural: true));
                        break;

                    #region 54959::Lakshmi
                    case "abb":
                        this._prefixes.Add(str);

                        if (this._lang.ToLower() == "de")
                        {
                            pattern += "|" + string.Format(@"\b(?:Abbildung|Abb)[\. \u00A0\u2009\t]*({0})(({2}({0}))*{1}({0}))?\b", this.GenerateLinkPattern(numbers[str], true), this._numbersContainsHyphen ? Crosslinking._seplm_de : Crosslinking._seplh_de, this._numbersContainsHyphen ? Crosslinking._sepm_de : Crosslinking._seph_de);
                        }
                        else
                        {
                            pattern += "|" + string.Format(@"\b(?:{0})[s]?[\. \u00A0\u2009\t]*({1}){2}(({4}({1}){2})*({3}({1}){2})?)?\b", str, this.GenerateLinkPattern(numbers[str], true), String.Empty, this._numbersContainsHyphen ? Crosslinking._seplm : Crosslinking._seplh, this._numbersContainsHyphen ? Crosslinking._sepm : Crosslinking._seph);
                        }
                        break;
                    #endregion

                    default:
                        this._prefixes.Add(str);

                        pattern += "|" + string.Format(@"\b(?:{0})[s]?[\. \u00A0\u2009\t]*[\[\(]?({1})[\]\)]?{2}(({4}({1}){2})*({3}({1}){2})?)?\b", str, this.GenerateLinkPattern(numbers[str]), String.Empty, this._numbersContainsHyphen ? Crosslinking._seplm : Crosslinking._seplh, this._numbersContainsHyphen ? Crosslinking._sepm : Crosslinking._seph);
                        break;
                }
            }

            return pattern.Substring(1);
        }


        public int CrossReferObjects(List<string> tag = null, bool returnRefcitationCount = false)
        {
            try
            {
                bool bIncludePageForNumberReference = true;
                bool bIncludeNumberedRefCitationSubPanel = false;  //EMFC::BRX034
                this._bReturnRefcitationCount = returnRefcitationCount;

                int linkCount = 0;
                string pattern = this.GenerateLinkPattern();
                if (pattern == String.Empty) return 0;
                string format = this.CitationFormat;
                string search = String.Empty;

                //29771
                if (string.IsNullOrEmpty(format) && this._type == LinkableObjectType.ExternalNumberedCitation)
                {
                    format = this.ExternalNumbered;
                }
                bool bItalicWordBeforeNumberedCitation = false;

                if (!String.IsNullOrWhiteSpace(format))
                {
                    if (format.Contains("[") || format.Contains("]")) search = @"\[*\]";
                    else if (format.Contains("(") || format.Contains(")"))
                    {
                        //Spirit: 52909
                        //Else convn, parenthesis pattern of citation is applicable only for 'Style 9 (ACS (Numbered))'
                        bool allowParenthesisCitationACS = false;
                        if (this._pathInfo.ClientCode == 241 && allowParenthesisCitationACS == true)
                        {
                            if (Regex.IsMatch(_pathInfo.RefStyle, "(acs[ ]*numbered[ ]*style[ ]*\\(9\\)|acs[ ]*numbered[ ]*style|acs[ ]*style|acs|9)+", RegexOptions.IgnoreCase))
                            { search = @"\(*\)"; }
                        }
                        else search = @"\(*\)";
                    }
                    else if (format.Contains("\u2329") || format.Contains("\u232A")) search = @"\u2329*\u232A";
                    else if (format.Contains(@"Ref")) search = @"Ref <[0-9– ,]{1,}>";
                }
                else { search = @"\[*\]"; }
                string floatPattern = string.Empty;
                if (this._type == LinkableObjectType.BibliographyNumbered || this._type == LinkableObjectType.ExternalNumberedCitation)
                {
                    List<LinkableObject> _floatObjects = new List<LinkableObject>();
                    //this.GetFloats(_floatObjects);
                    if (_floatObjects.Count > 0)
                        floatPattern = this.GenerateLinkPattern(_floatObjects);
                }



                switch (this._type)
                {
                    case LinkableObjectType.Notes:

                        break;

                    case LinkableObjectType.ExternalNumberedCitation:
                    case LinkableObjectType.BibliographyNumbered:
                        int r1 = 0;
                        foreach (XElement xTag in this._doc.XPathSelectElements("//body//p").ToList())
                        {
                            Match match = Regex.Match(xTag.Value, string.Format(@"^\s*[\[\(\u2329]?({0})[\u232A\)\]]?\s*$|^\s*Ref\s*{0}\s*$", pattern));
                            if (!match.Success && bIncludeNumberedRefCitationSubPanel) { match = Regex.Match(xTag.Value, string.Format(@"^\s*[\[\(\u2329]?({0})[\u232A\)\]]?\s*$|^\s*Ref\s*{0}\s*$|^\s*[\[\(\u2329]?({0})[\u232A\)\]]?[\[\(](([p]{{1,2}}|chp[\s]?|chapters?|fig(\.?)(ures?)?|tab\.?(les?)?)[\s]?\d+([\u002D\u2010\u2013](([p]{{1,2}})?\d+))?)[\)\]]\s*$", pattern)); }
                            if (!match.Success && bIncludeNumberedRefCitationSubPanel) { match = Regex.Match(xTag.Value, string.Format(@"^\s*[\[\(\u2329]?({0})[\u232A\)\]]?\s*$|^\s*Ref\s*{0}\s*$|^\s*[\[\(\u2329]?({0})[\u232A\)\]]?[\[\(](([p]{{1,2}}|chp[\s]?|chapters?|fig(\.?)(ures?)?|tab\.?(les?)?)[\s]?\d+([\u002D\u2010\u2013](([p]{{1,2}})?\d+))?)[\)\]]\s*$", pattern)); }
                            //if (match.Success)
                            //{
                            //    bool can = true;

                            //    #region 15696 :: Exclude linking Equation & Floats followed by number
                            //    {

                            //            XElement  xTemp = xTag;                                        

                            //            if (!string.IsNullOrWhiteSpace(xTemp.Value ))
                            //            {

                            //                string str = WordtoXmlconversion.RegularExpressions.BuildRegularExpression(match.Value, false);
                            //                if (!string.IsNullOrWhiteSpace(floatPattern) && Regex.IsMatch(xTemp.Value, floatPattern) && search == @"\(*\)" && Regex.IsMatch(xTemp.Value, string.Format(@"\b({0}|{1})[s\.]*[\s]*{2}$", SpiceBase._eq_citation, SpiceBase.Const_Floats(this._lang), str), RegexOptions.IgnoreCase)) can = false; // search added for spirit 21195  //added floatPattern for Spirit 55922
                            //                else if (Regex.IsMatch(xTemp.Value, string.Format(@"\b({0})", SpiceBase._reference_citation_prefix), RegexOptions.IgnoreCase)) can = false; 
                            //                else if (Regex.IsMatch(xTemp.Value, @"χ", RegexOptions.IgnoreCase)) can = false; 
                            //                else if (Regex.IsMatch(xTemp.Value, @"\b(Ref|Reference)s?[\.:]?\s", RegexOptions.IgnoreCase)) can = false;
                            //                else
                            //                {


                            //                    #region :: avoid no citation linking in "[6,8,6]-ladde"
                            //                    temp = range.Duplicate;
                            //                    temp.Collapse(Word.WdCollapseDirection.wdCollapseEnd);
                            //                    temp.MoveEnd(Word.WdUnits.wdWord, 3);
                            //                    if (!string.IsNullOrEmpty(temp.Text))
                            //                    {
                            //                        if (search.Contains("[") || search.Contains("(") || search.Contains("\u2329"))
                            //                        {
                            //                            if (Regex.IsMatch(temp.Text, @"^[\u002D\w]"))
                            //                            {
                            //                                can = false;
                            //                            }
                            //                        }
                            //                    }
                            //                    #endregion
                            //                }
                            //            }

                            //    }
                            //    #endregion

                            //    if (can)
                            //    {
                            //        switch (this._interact ? this._ranges.CanDoItHere(range.Duplicate, false, "Link this occurrence?", removeFromExistingSkip: new List<string> { "quote", "Ignore_Bibliography" }, skipNoteType: true) : this._ranges.CanDoItHere(range.Duplicate, false, removeFromExistingSkip: new List<string> { "quote" }, skipNoteType: true))
                            //        {
                            //            case Spice3G.Results.Yes:

                            //                if (!this._interact)
                            //                {
                            //                    if (range.Font.Bold != 0) can = false;

                            //                    if (string.IsNullOrWhiteSpace(search))
                            //                    {
                            //                        //if (Regex.IsMatch(range.Text, @"[\p{Ps}\p{Pe}]+")) can = false;

                            //                        {
                            //                            Word.Style style = range.get_Style();
                            //                            if (style != null)
                            //                            {
                            //                                if (Regex.IsMatch(style.NameLocal, @"^(NLP_Units|NLP_Compound|pre\-superscript)$")) can = false;
                            //                            }

                            //                            if (can)
                            //                            {

                            //                                Word.Range sRange = range.Duplicate;
                            //                                sRange.Collapse(Word.WdCollapseDirection.wdCollapseStart);
                            //                                sRange.MoveStart(Word.WdUnits.wdWord, -1);

                            //                                Word.Range eRange = range.Duplicate;
                            //                                eRange.Collapse(Word.WdCollapseDirection.wdCollapseEnd);
                            //                                eRange.MoveEnd(Word.WdUnits.wdWord, 1);
                            //                                //37907
                            //                                Word.Range pRange = range.Duplicate;
                            //                                if (pRange.Words.Count == 1)
                            //                                    pRange = pRange.Words.First;
                            //                                Word.Range etRange = range.Duplicate;
                            //                                etRange.MoveStart(Word.WdUnits.wdWord, -2);
                            //                                if (pRange != null && !string.IsNullOrEmpty(pRange.Text) && Regex.IsMatch(pRange.Text, @"(^(\p{Ll}{2}\d+)|\d+\p{Ll}{1})") && (!Regex.IsMatch(etRange.Text, @"et\s+al\d+", RegexOptions.IgnoreCase))) //Spirit #: 60722 - modify code @"\p{Ll}{2}|\d+\p{Ll}{1}"  // Testing 6.4.1  !string.IsNullOrEmpty(pRange.Text) added
                            //                                { can = false; }
                            //                                if ((sRange != null && sRange.Font.Italic == -1) && (bItalicWordBeforeNumberedCitation))//104737 to include the italic words
                            //                                { can = false; }
                            //                                if (eRange != null && !string.IsNullOrEmpty(eRange.Text) && Regex.IsMatch(eRange.Text, @"[\(\[\u00A0]")) // Testing 6.4.1  !string.IsNullOrEmpty(eRange.Text) added
                            //                                { can = false; }

                            //                                if (!string.IsNullOrWhiteSpace(sRange.Text) && (Regex.IsMatch(sRange.Text.Trim(), @"^(\p{P})+$")))
                            //                                { }
                            //                                else if (!string.IsNullOrWhiteSpace(eRange.Text) && (Regex.IsMatch(eRange.Text.Trim(), @"^(\p{P})+$")))
                            //                                { }
                            //                                else
                            //                                {
                            //                                    if (!string.IsNullOrWhiteSpace(sRange.Text.Trim()))
                            //                                    {
                            //                                        if (this._regex_chem != null && this._regex_chem.IsMatch(sRange.Text))
                            //                                        { can = false; }
                            //                                        else if (Regex.IsMatch(sRange.Text, @"^[\s]*([\d]+|\p{L})$")) //spirit 41297 
                            //                                        { can = false; }
                            //                                    }

                            //                                    if (can)
                            //                                    {
                            //                                        if (!string.IsNullOrWhiteSpace(sRange.Text.Trim()))
                            //                                        {
                            //                                            if (this._regex_chem != null && this._regex_chem.IsMatch(sRange.Text))
                            //                                            { can = false; }
                            //                                            else if (Regex.IsMatch(sRange.Text, @"^[\d]+[\s]*$"))
                            //                                            { can = false; }
                            //                                        }
                            //                                    }
                            //                                }
                            //                            }
                            //                        }
                            //                    }
                            //                }
                            //                if (can)
                            //                {
                            //                    #region 50365::Lakshmi
                            //                    bool cando = true;
                            //                    if (Regex.IsMatch(range.Text, @"\b([p]{1,2}|[sS]ee[\s]*[Cc]hapters?)\b", RegexOptions.IgnoreCase) && !bIncludePageForNumberReference)
                            //                    {
                            //                        match = Regex.Match(range.Text, WordtoXmlconversion.RegularExpressions.BuildRegularExpression(match.Groups[2].Value), RegexOptions.IgnoreCase);

                            //                        Word.Range rRange = WordtoXmlconversion.Ranges.GetRegexRange(range, match, 0);

                            //                        if (match.Success && rRange != null)
                            //                        {
                            //                            linkCount += this.LinkObjects(match, rRange.Duplicate);
                            //                            cando = false;
                            //                        }
                            //                    }

                            //                    if (cando)
                            //                    {
                            //                        linkCount += this.LinkObjects(match, range.Duplicate);
                            //                    }
                            //                    #endregion
                            //                }

                            //                break;

                            //        }
                            //    }
                            //}



                        }


                        #region spirit id :: 45378 
                        bool alphaNumeric = false;
                        int alphaNumericTrueCount = 0;
                        int alphaNumericFalseCount = 0;

                        foreach (LinkableObject obj in this._objects)
                        {
                            string strPattern = LinkableObject.CleanNumber(obj.Number);
                            if (!string.IsNullOrWhiteSpace(strPattern))
                            {
                                strPattern = Regex.Replace(strPattern, @"([a-z\u002A\u2022]+)$", string.Empty);
                                if (!Regex.IsMatch(strPattern, @"^(\d+)$"))
                                {
                                    alphaNumeric = true;
                                    alphaNumericTrueCount++;

                                }
                                else
                                {
                                    alphaNumericFalseCount++;
                                }
                            }
                        }




                        #endregion


                        break;
                    case LinkableObjectType.KeyTermEntry:
                        break;
                    case LinkableObjectType.Sidebar:

                        break;
                    case LinkableObjectType.CaseStudy:
                        break;
                    case LinkableObjectType.GlossaryTerm:

                        break;

                    case LinkableObjectType.ExternalChapter:
                    case LinkableObjectType.ExternalExcelChapterUnNumbered:
                        break;

                    case LinkableObjectType.CrosslinkChapterTitles:
                        pattern = Regex.Replace(pattern, @"\(\?\:\)\[s\]\?\[\\. \\u00A0\\u2009\\t\]\*", string.Empty);
                        // this.LinkObjects(match, range.Duplicate); 
                        break;
                    case LinkableObjectType.ExternalLOCAuthor:
                        break;
                    case LinkableObjectType.BMNotes:
                        //foreach (XElement notes in this._doc.XPathSelectElements("//notes//p").ToList())
                        //{
                        //    foreach (XNode nodetext in notes.DescendantNodes().Where(x => x.NodeType == XmlNodeType.Text).ToList())
                        //    {
                        //        foreach (Match match in Regex.Matches(nodetext.ToString(), string.Format(@"({0})", pattern), RegexOptions.IgnoreCase))
                        //        {
                        //            bool can = true;
                        //            if (notes.Parent?.Descendants("head").FirstOrDefault() != null && notes.Parent?.Descendants("head")?.FirstOrDefault().Value.ToLower() == match.Value.ToLower())
                        //            {
                        //                can = false;
                        //            }
                        //            if (can)
                        //            {
                        //                this.LinkObjects(match, nodetext);
                        //                foreach (XElement xLinkfloat in this._doc.XPathSelectElements("//link-bmnotes").ToList())
                        //                {
                        //                    xLinkfloat.AddBeforeSelf(XElement.Parse(WordtoXmlconversion.Strings.HtmlEntityDecode(xLinkfloat.ToString(), false)));
                        //                    xLinkfloat.Remove();
                        //                }
                        //            }
                        //            break;
                        //        }
                        //    }
                        //}
                        //foreach (XElement si in this._doc.XPathSelectElements("//body//p").ToList())
                        //{
                        //    XNode Dummynodetex = null;
                        //    foreach (XNode nodetext in si.DescendantNodes().Where(x => x.NodeType == XmlNodeType.Text).ToList())
                        //    {
                        //        Dummynodetex = nodetext;
                        //        foreach (Match match in Regex.Matches(Dummynodetex.ToString(), string.Format(@"({0})", pattern), RegexOptions.IgnoreCase))
                        //        {
                        //            bool can = true;
                        //            if (si.Parent?.Descendants("head").FirstOrDefault() != null && si.Parent?.Descendants("head")?.FirstOrDefault().Value.ToLower() == match.Value.ToLower())
                        //            {
                        //                can = false;
                        //            }
                        //            if (can)
                        //            {
                        //                this.LinkObjects(match, Dummynodetex);
                        //                foreach (XElement xLinkfloat in this._doc.XPathSelectElements("//link-bmnotes").ToList())
                        //                {
                        //                    xLinkfloat.AddBeforeSelf(XElement.Parse(WordtoXmlconversion.Strings.HtmlEntityDecode(xLinkfloat.ToString(), false)));
                        //                    xLinkfloat.Remove();
                        //                    Dummynodetex = si.DescendantNodes().Where(node => node.NodeType == XmlNodeType.Element).FirstOrDefault();
                        //                }
                        //            }
                        //        }
                        //    }
                        //}
                        foreach (XElement si in this._doc.XPathSelectElements("//body//p|//entry").Where(x => x != null && x.Value != null && !string.IsNullOrEmpty(x.Value) && Regex.IsMatch(x.Value, string.Format(@"({0})", pattern), RegexOptions.IgnoreCase)).ToList())  //karups
                        {
                            foreach (XNode xNodeText in si.DescendantNodes().Where(x => x.NodeType == XmlNodeType.Text && x.Parent != null && x.Parent.Name.LocalName != "xref").Where(x => x != null && x.NodeType == XmlNodeType.Text && Regex.IsMatch(x.ToString(), string.Format(@"({0})", pattern), RegexOptions.IgnoreCase)).ToList())
                            {
                                int mCount = Regex.Matches(xNodeText.ToString(), string.Format(@"({0})", pattern), RegexOptions.IgnoreCase).Count;
                                if (mCount > 0)
                                {
                                    string outContent = LinkObjects_BMNew(mCount, xNodeText, pattern);
                                    if (string.IsNullOrEmpty(outContent)) outContent = xNodeText.ToString();
                                    outContent = Regex.Replace(outContent, @"\&lt\;\/xref\&gt\;\<\/link\-bmnotes\>((\s*)(-|\,|\;|(,)?(\s*)and|\u2014|\u2013|\u2012|\u002D|\s+)(\s*))\<link\-bmnotes\>", "$1&lt;/xref&gt;");
                                    //outContent = outContent.Replace("&lt;/xref&gt;</link-bmnotes> <link-bmnotes>", " &lt;/xref&gt;</link-bmnotes><link-bmnotes>");
                                    XElement newElement = XElement.Parse("<new>" + outContent + "</new>", LoadOptions.PreserveWhitespace);
                                    newElement = XElement.Parse(newElement.ToString(), LoadOptions.PreserveWhitespace);
                                    if (newElement != null) xNodeText.ReplaceWith(newElement.Nodes());

                                    foreach (XElement xLinkfloat in this._doc.XPathSelectElements("//link-bmnotes").ToList())
                                    {
                                        string tempxlink = Regex.Replace(xLinkfloat.ToString(), @"((\r)?\n)(\s*)(\t)?(\s*)", "");
                                        xLinkfloat.AddBeforeSelf(XElement.Parse(WordtoXmlconversion.Strings.HtmlEntityDecode(tempxlink, false), LoadOptions.PreserveWhitespace));
                                        xLinkfloat.Remove();
                                    }
                                }
                            }
                        }
                        break;
                    case LinkableObjectType.SectionNumbered:
                        //foreach (XElement si in this._doc.XPathSelectElements("//body//p").ToList())
                        //{
                        //    foreach (XNode nodetext in si.DescendantNodes().Where(x => x.NodeType == XmlNodeType.Text && x.Parent != null && x.Parent.Name.LocalName != "xref").ToList())
                        //    {
                        //        foreach (Match match in Regex.Matches(nodetext.ToString(), string.Format(@"({0})", pattern), RegexOptions.IgnoreCase))
                        //        {
                        //            bool can = true;
                        //            if (si.Parent?.Descendants("head").FirstOrDefault() != null && si.Parent?.Descendants("head")?.FirstOrDefault().Value.ToLower() == match.Value.ToLower())
                        //            {
                        //                can = false;
                        //            }
                        //            if (can)
                        //            {
                        //                this.LinkObjects(match, nodetext);
                        //                foreach (XElement xLinkfloat in this._doc.XPathSelectElements("//link-sec").ToList())
                        //                {
                        //                    xLinkfloat.AddBeforeSelf(XElement.Parse(WordtoXmlconversion.Strings.HtmlEntityDecode(xLinkfloat.ToString(), false)));
                        //                    xLinkfloat.Remove();
                        //                }
                        //            }
                        //        }
                        //    }
                        //}
                        foreach (XElement xTar in this._doc.XPathSelectElements("//body//p|//entry").ToList())  //karups
                        {
                            foreach (XNode xNodeText in xTar.DescendantNodes().Where(x => x.NodeType == XmlNodeType.Text && x.Parent != null && x.Parent.Name.LocalName != "xref").ToList())
                            {
                                int mCount = Regex.Matches(xNodeText.ToString(), string.Format(@"({0})", pattern), RegexOptions.IgnoreCase).Count;
                                if (mCount > 0)
                                {
                                    string outContent = LinkObjects_New(mCount, xNodeText, pattern);

                                    if (string.IsNullOrEmpty(outContent)) outContent = xNodeText.ToString();
                                    XElement newElement = XElement.Parse("<new>" + outContent + "</new>");
                                    newElement = XElement.Parse(newElement.ToString(), LoadOptions.PreserveWhitespace);
                                    if (newElement != null) xNodeText.ReplaceWith(newElement.Nodes());

                                    foreach (XElement xLinkfloat in this._doc.XPathSelectElements("//link-sec").ToList())
                                    {
                                        string tempxlink = Regex.Replace(xLinkfloat.ToString(), @"((\r)?\n)(\s*)(\t)?(\s*)", "");
                                        xLinkfloat.AddBeforeSelf(XElement.Parse(WordtoXmlconversion.Strings.HtmlEntityDecode(tempxlink, false)));
                                        xLinkfloat.Remove();
                                    }
                                }
                            }
                        }
                        break;
                    case LinkableObjectType.Floats:
                        foreach (XElement xTar in this._doc.XPathSelectElements("//body//p|//entry").ToList())  //karups
                        {
                            foreach (XNode xNodeText in xTar.DescendantNodes().Where(x => x.NodeType == XmlNodeType.Text && x.Parent != null && x.Parent.Name.LocalName != "xref").ToList())
                            {
                                /* below code modified for to link multiple float links in single paragraph by Saravanan on 12 Dec, 2024 */
                                int mCount = Regex.Matches(xNodeText.ToString(), string.Format(@"({0})", pattern), RegexOptions.IgnoreCase).Count;
                                if (mCount > 0)
                                {
                                    //foreach (Match match in Regex.Matches(xNodeText.ToString(), string.Format(@"({0})", pattern), RegexOptions.IgnoreCase))
                                    //{
                                    //this.LinkObjects(match, xNodeText);
                                    string outContent = LinkObjects_New(mCount, xNodeText, pattern);

                                    if (string.IsNullOrEmpty(outContent)) outContent = xNodeText.ToString();
                                    XElement newElement = XElement.Parse("<new>" + outContent + "</new>");
                                    newElement = XElement.Parse(newElement.ToString(), LoadOptions.PreserveWhitespace);
                                    if (newElement != null) xNodeText.ReplaceWith(newElement.Nodes());

                                    foreach (XElement xLinkfloat in this._doc.XPathSelectElements("//link-float").ToList())
                                    {
                                        string tempxlink = Regex.Replace(xLinkfloat.ToString(), @"((\r)?\n)(\s*)(\t)?(\s*)", "");
                                        xLinkfloat.AddBeforeSelf(XElement.Parse(WordtoXmlconversion.Strings.HtmlEntityDecode(tempxlink, false)));
                                        xLinkfloat.Remove();
                                    }
                                    //break;
                                    //}
                                }
                            }
                        }
                        break;
                    case LinkableObjectType.Box:
                        foreach (XElement xTar in this._doc.XPathSelectElements("//body//p").ToList())
                        {
                            foreach (XNode xNodeText in xTar.DescendantNodes().Where(x => x.NodeType == XmlNodeType.Text).ToList())
                            {
                                foreach (Match match in Regex.Matches(xNodeText.ToString(), string.Format(@"({0})", pattern), RegexOptions.IgnoreCase))
                                {

                                    this.LinkObjects(match, xNodeText);
                                    foreach (XElement xLinkfloat in this._doc.XPathSelectElements("//link-float").ToList())
                                    {
                                        xLinkfloat.AddBeforeSelf(XElement.Parse(WordtoXmlconversion.Strings.HtmlEntityDecode(xLinkfloat.ToString(), false)));
                                        xLinkfloat.Remove();
                                    }
                                    break;
                                }
                            }
                        }
                        break;
                    default:
                        //this.LinkObjects(match, range.Duplicate);
                        break;
                }

                return linkCount;
            }
            catch
            {

            }
            return 0;
        }


        private void GetFloatsPattern(string flabel, ref string pattern)
        {
            switch (flabel.ToLower().Trim())
            {
                case "fig.":
                case "fig":
                case "figure":
                case "figure.":
                case "figs.":
                case "figs":
                case "figures":
                    pattern = @"\b((?:figure|fig)[s\.]*)([\s\u00A0]?)"; break;
                case "tab":
                case "tableau":
                case "tables":
                case "table": pattern = @"\b((?:table|tab)[s\.]*)([\s\u00A0]?)"; break;
                case "scheme":
                case "schema": pattern = @"\b((?:scheme|sch)[s\.]*)([\s\u00A0]?)"; break;
            }
        }
        private List<string> Numberrange(string st, string end, string prefix = "")
        {
            List<string> rangeList = new List<string>();
            try
            {
                if (int.Parse(st) < int.Parse(end))
                {
                    while (int.Parse(st) <= int.Parse(end))
                    {
                        rangeList.Add(prefix == "" ? st : string.Concat(prefix, ".", st));
                        st = (int.Parse(st) + 1).ToString();
                    }
                }
                return rangeList;
            }
            catch
            {
                return null;
            }
        }

        public void CrossReferObjects(bool hyperlink)
        {
            Bookmark = true;
            this.CrossReferObjects();
        }
        public void CrossReferObjects(int selected, bool updateText, bool addQuery, bool checkYearPartLabel = false, string rangeOfBM = null)
        {
            if (selected < 0) return;
            if (selected > this._objects.Count) return;
            if (this._filterObjects != null && this._filterObjects.Count > 0)
            { if (selected > this._filterObjects.Count) return; }

            switch (this._type)
            {
                case LinkableObjectType.GrantSponsor:

                    break;

                case LinkableObjectType.GlossaryTerm:
                case LinkableObjectType.KeyTermEntry:

                    break;
                case LinkableObjectType.CrossrefFootnote:
                case LinkableObjectType.CrossrefEndnote:

                    break;
                case LinkableObjectType.ExternalCitationOBO:

                    break;
                case LinkableObjectType.SectionUnnumbered:
                    //this.AddLink(this._doc.Application.Selection.Range, this._objects[selected], Crosslinking._sec);
                    break;

                case LinkableObjectType.SpecialSectionUnnumbered:
                    //this.AddLink(this._doc.Application.Selection.Range, this._objects[selected], Crosslinking._sec);
                    break;
                case LinkableObjectType.InternalFormalPara:
                    //this.AddLink(this._doc.Application.Selection.Range, this._objects[selected], Crosslinking._InFormPara);
                    break;
                case LinkableObjectType.Anchor:
                    //this.AddLink(this._doc.Application.Selection.Range, this._objects[selected], Crosslinking._anchor, false);
                    break;

                case LinkableObjectType.BibliographyNameDate:
                    //CrossReferNameAndDateCitation(this._doc.Application.Selection.Range.Duplicate, selected, updateText, addQuery, checkYearPartLabel);

                    break;

                case LinkableObjectType.BibliographyUnstructured:

                    break;

                case LinkableObjectType.LanguageType:
                    //this.AddLink(this._doc.Application.Selection.Range, this._objects[selected]);
                    break;

                case LinkableObjectType.ExternalSectionsUnnumbered:
                    //this.AddLink(this._doc.Application.Selection.Range, this.Objects[selected]);
                    break;

                case LinkableObjectType.ExternalNumberedCitationChapterBased: //spirit 59493

                    break;

                case LinkableObjectType.CrosslinkChapterTitles:


                    break;
                case LinkableObjectType.BibliographyTitles:
                case LinkableObjectType.BibliographyChapterTitle:
                case LinkableObjectType.BibliographyArticleTitle:
                case LinkableObjectType.BibliographyBookTitle:

                    break;

                case LinkableObjectType.CrossrefExternalFootnote: //STAMS::496289
                case LinkableObjectType.ExternalFormalPara: // spirit 68718
                case LinkableObjectType.ExternalListKeyword:// 165657

                    break;


                default:

                    //     this.AddLink(range.Duplicate, this._objects[selected]);

                    break;
            }
        }


        public int LinkObjects(Match match, XNode xTextNode)
        {
            if (String.IsNullOrWhiteSpace(match.Value)) return 0;

            string str = match.Value.Trim(); int linkCount = 0;
            Dictionary<string, LinkableObject> IDs = new Dictionary<string, LinkableObject>(StringComparer.OrdinalIgnoreCase);

            switch (this._type)
            {
                case LinkableObjectType.Notes:

                    ++linkCount;
                    break;
                case LinkableObjectType.KeyTermEntry:
                    break;
                case LinkableObjectType.BibliographyNameDate:
                    break;
                case LinkableObjectType.ExternalNumberedCitation:
                    return ++linkCount;
                case LinkableObjectType.BibliographyNumbered:
                    return ++linkCount;
                case LinkableObjectType.SectionUnnumbered:
                    return 0;
                case LinkableObjectType.SpecialSectionUnnumbered:
                    return 0;
                case LinkableObjectType.InternalFormalPara:
                    return 0;
                case LinkableObjectType.BibliographyTitles:
                case LinkableObjectType.BibliographyChapterTitle:
                case LinkableObjectType.BibliographyArticleTitle:
                case LinkableObjectType.BibliographyBookTitle:
                    return 0;
                case LinkableObjectType.CrossrefFootnote:
                case LinkableObjectType.CrossrefEndnote:
                    return ++linkCount;
                case LinkableObjectType.MixedSection:
                    return 0;
                case LinkableObjectType.ExternalGlossary:
                    return 0;
                case LinkableObjectType.GlossaryTerm:

                    return ++linkCount;
                case LinkableObjectType.FigureFootNote:
                case LinkableObjectType.TableFootNote:

                    return ++linkCount;
                case LinkableObjectType.ChapterUnNumbered:
                    return ++linkCount;
                case LinkableObjectType.ExternalExcelChapterUnNumbered:
                    return ++linkCount;
                case LinkableObjectType.ExternalAppendixUnNumbered:
                    return ++linkCount;
                case LinkableObjectType.CrossrefExternalFootnote:
                    return ++linkCount;
                default:
                    string cat = str.Length > 3 ? str.Substring(0, 3) : str;
                    bool appcan = false; // spirit 34136                       
                    if (this._prefixes.Count > 0)
                    {
                        string pat = String.Format("({0})", String.Join("|", this._prefixes.OrderByDescending(a => a.Length)));
                        Match mat = Regex.Match(str, pat, RegexOptions.IgnoreCase);
                        if (mat.Success)
                        {
                            //if (Regex.IsMatch(mat.Value, @"^(reaction equation|summation|relation|regression|reaction|formula|expression|equ|equation|eqn|eq|condition)$", RegexOptions.IgnoreCase))
                            if (Regex.IsMatch(mat.Value, string.Format(@"^({0})$", SpiceBase.Eq_citations(this._lang)), RegexOptions.IgnoreCase)) // 36400
                            {
                                if (this._lang.ToLower() == "de") // 36400
                                {
                                    cat = "Gl.";
                                }
                                else
                                {
                                    cat = "Eq.";
                                    appcan = true;
                                }
                            }
                            else if (Regex.IsMatch(mat.Value, @"^(sub[ ]?section|sub[ ]?heading)$", RegexOptions.IgnoreCase))
                            {
                                cat = "sec";
                            }
                            else
                            {
                                Match M = Regex.Match(mat.Value, @"^((appendi(ces|x)[\s]?)(figures|figure|tables|table|figs|fig|tab))", RegexOptions.IgnoreCase); // spirit 34136 
                                if (M.Success)
                                {
                                    cat = "app" + M.Groups[4].Value.Substring(0, 3);
                                    appcan = true;
                                }
                                else
                                {
                                    M = Regex.Match(mat.Value, @"^((inline supplementary|supplementary|supplemental|supporting|supplement|suppl)[\s\.]?(figures|figure|tables|table|figs|fig|tab))", RegexOptions.IgnoreCase); //spirit 45449 supplement added
                                    if (M.Success)
                                    {
                                        cat = "supp" + M.Groups[3].Value.Substring(0, 3);
                                        appcan = true;
                                    }
                                    else
                                    {
                                        cat = mat.Value.Length > 3 ? mat.Value.Substring(0, 3) : mat.Value;
                                    }
                                }
                            }
                        }
                        else if (this._type == LinkableObjectType.Equation) //24670
                        {
                            if (this._lang.ToLower() == "de")
                            {
                                cat = "Gl.";
                            }
                            else
                            {
                                cat = "Eq.";
                            }
                        }
                        else if (this._type == LinkableObjectType.BMNotes)
                        {
                            if (Regex.IsMatch(str, @"(Competing interests|Data and Materials availability|(Supplementary|Supporting|Supplemental) (Information|Materials|CIF data-(\d+))|Note(\s*)(\d+)|(Tab|Fig|Sch|Eq(n)?|Chart|Movie|Text|Sect)(\.)?(ion|le|ure|eme|uation)?(s)?(\s*)(\.)?(\s*)(\(|\[)?(((s)\d+[a-z]?((-|,|(,)?(\s*)and)?(\s*)((s)\d+[a-z]?))?)((-|,|(,)?(\s*)and)?(\s*)((s)\d+[a-z]?)((-|,|(,)?(\s*)and)?(\s*)((s)\d+[a-z]?))?)*)(\)|\])?)", RegexOptions.IgnoreCase))
                            {
                                cat = "notes";
                            }
                        }
                    }

                    foreach (LinkableObject obj in this._objects)
                    {
                        #region spirit 34136
                        if (appcan)
                        {
                            if (Regex.IsMatch(obj._prefix, @"^((appendi(ces|x)|inline supplementary|supplementary|supplemental|supporting|supplement|suppl)[\s\.]?(figures|figure|tables|table|figs|fig|tab))", RegexOptions.IgnoreCase))
                            {
                                Match M = Regex.Match(obj._prefix, @"^((appendi(ces|x)[\s]?)(figures|figure|tables|table|figs|fig|tab))", RegexOptions.IgnoreCase);
                                if (M.Success)
                                {
                                    obj._prefix = "app" + M.Groups[4].Value;
                                }
                                else
                                {
                                    M = Regex.Match(obj._prefix, @"^((inline supplementary|supplementary|supplemental|supporting|supplement|suppl)[\s\.]?(figures|figure|tables|table|figs|fig|tab))", RegexOptions.IgnoreCase);
                                    obj._prefix = "supp" + M.Groups[3].Value;
                                }
                            }

                        }
                        #endregion

                        if (obj.Prefix.StartsWith(cat, true, null) || (str == obj.Number || String.Compare(str, obj.Number, true) == 0))
                        {
                            #region 51177
                            if (Regex.IsMatch(obj.Prefix, @"(proposition|property|properties|proof|problem)", RegexOptions.IgnoreCase))
                            {
                                string cat1 = str.Length >= 5 ? str.Substring(0, 5) : str;
                                if (obj.Prefix.StartsWith(cat1, true, null))
                                {
                                    if (!IDs.ContainsKey(obj.Number)) IDs.Add(obj.Number, obj);
                                }
                            }
                            #endregion
                            else if (this._pathInfo.ClientCode == 3501 && this._type == LinkableObjectType.Supplement) { } //Spirit #: 54793
                            else
                            {
                                if (!IDs.ContainsKey(obj.Number)) IDs.Add(obj.Number, obj);
                            }
                        }
                    }


                    break;
            }

            if (IDs.Count > 0)
            {
                string pattern = this.GenerateLinkPattern(IDs.Keys.ToList());

                if (pattern != String.Empty)
                {
                    #region  Roman numbers to capture
                    string pat = string.Empty;

                    Match M = Regex.Match(str, string.Format(@"\b({0})([a-zA-Z])?", SpiceBase._rom));
                    if (M.Success && this._type != LinkableObjectType.Appendix && this._type != LinkableObjectType.Statements && !Regex.IsMatch(str, @"^(appendix|appendices|app)", RegexOptions.IgnoreCase)) // spirit 43271
                    {
                        pat = string.Format(Regex.IsMatch(str, @"\w$") ? @"\b({0})(([a-zA-Z])?\b({1})?)?" : @"\b({0})(([a-zA-Z])?({1})?)?", pattern, SpiceBase._seph);
                    }
                    else if (this._pathInfo.Client.ToUpper() == "ACS" || this._pathInfo.Client.ToUpper() == "JATS14")
                    {
                        pat = string.Format(Regex.IsMatch(str, @"\w$") ? (this._type == LinkableObjectType.Appendix ? @"\b({0})[a-zA-Z]?[0-9]?\b" : @"({0})(([a-zA-Z][0-9a-z]?)({1}([a-zA-Z][0-9a-z]?))?)?\b") : @"\b({0})", pattern, this._numbersContainsHyphen ? Crosslinking._sepm : Crosslinking._seph);
                    }
                    else
                    {
                        pat = string.Format(Regex.IsMatch(str, @"\w$") ? (this._type == LinkableObjectType.Appendix ? @"\b({0})[a-zA-Z]?\b" : @"\b({0})(([a-zA-Z])({1}([a-zA-Z]))?)?\b") : @"\b({0})", pattern, this._numbersContainsHyphen ? Crosslinking._sepm : Crosslinking._seph);
                    }
                    #endregion
                    #region SI Figure and Table to capture
                    Match supinfo = Regex.Match(str, @"(\*|\#|\u2020|\u2020\u2020|\u0023|Competing interests|Data and Materials availability|(Supplemental|Supporting|Supplementary) (Materials|Information|CIF data-(\d+))|Note(\s*)(\d+)|(Tab|Fig|Sch|Eq(n)?|Chart|Movie|Text|Sect)(\.)?(ion|le|ure|eme|uation)?(s)?(\s*)(\.)?(\s*)(\(|\[)?(((s)\d+[a-z]?((-|,|(,)?(\s*)and)?(\s*)((s)\d+[a-z]?))?)((-|,|(,)?(\s*)and)?(\s*)((s)\d+[a-z]?)((-|,|(,)?(\s*)and)?(\s*)((s)\d+[a-z]?))?)*)(\)|\])?)", RegexOptions.IgnoreCase);
                    if (supinfo.Success && this._type == LinkableObjectType.BMNotes)
                    {
                        pattern = @"(\*|\#|\u2020|\u2020\u2020|\u0023|Competing interests|Data and Materials availability|Supplemental Materials|Supporting Information|Supplementary CIF data-(\d+)|Note(\s*)(\d+)|(Tab|Fig|Sch|Eq(n)?|Chart|Movie|Text|Sect)(\.)?(ion|le|ure|eme|uation)?(s)?(\s*)(\.)?(\s*)(\(|\[)?(((s)\d+[a-z]?((-|,|(,)?(\s*)and)?(\s*)((s)\d+[a-z]?))?)((-|,|(,)?(\s*)and)?(\s*)((s)\d+[a-z]?)((-|,|(,)?(\s*)and)?(\s*)((s)\d+[a-z]?))?)*)(\)|\])?)";
                        pat = string.Format(Regex.IsMatch(str, @"\w$") ?
                            (this._type == LinkableObjectType.Appendix ?
                            @"\b({0})[a-zA-Z]?[0-9]?\b" : @"({0})(([a-zA-Z][0-9a-z]?)({1}([a-zA-Z][0-9a-z]?))?)?\b")
                            : @"\b({0})", pattern, this._numbersContainsHyphen ? Crosslinking._sepm : Crosslinking._seph);
                        if (Regex.IsMatch(str, "(\\u2020|\\u2020\\u2020|\\u0023)", RegexOptions.IgnoreCase))
                        {
                            pat = string.Format(Regex.IsMatch(str, @"\w$") ?
                            (this._type == LinkableObjectType.Appendix ?
                            @"\b({0})[a-zA-Z]?[0-9]?\b" : @"({0})(([a-zA-Z][0-9a-z]?)({1}([a-zA-Z][0-9a-z]?))?)?\b")
                            : @"{0}", pattern, this._numbersContainsHyphen ? Crosslinking._sepm : Crosslinking._seph);
                        }
                    }
                    #endregion
                    MatchCollection matches = Regex.Matches(str, pat, RegexOptions.IgnoreCase);
                    if (matches.Count == 0) matches = Regex.Matches(str, pat, RegexOptions.IgnoreCase);  //Added to find pattern "supplementary file|electronic supplementary material"

                    if (matches.Count > 0)
                    {
                        bool change = false;
                        if (this._pathInfo.Client == "LWW" && singlefloatLWW && this._link == "link-float") { this._link = "single-float"; change = true; }
                        //<xref ref-type="hyperlink" refId="F1">
                        XElement xFloats = new XElement(this._link, "");
                        string sTemp = match.Value;


                        try
                        {
                            List<string> listduplabel = new List<string>();
                            for (int i = matches.Count - 1; i >= 0; i--)
                            {
                                Match mat = matches[i];
                                LinkableObject obj = null;
                                if (Regex.IsMatch(mat.Value, @"(?<!(s|S))\d+") && !listduplabel.Contains(mat.Value) && IDs.TryGetValue(mat.Value, out obj))
                                {
                                    XElement xXref = new XElement("xref", new XAttribute("rid", obj.ID));
                                    sTemp = sTemp.Replace(mat.Value, xXref.ToString());
                                    listduplabel.Add(mat.Value);
                                }
                                else if (!listduplabel.Contains(mat.Value) && IDs.TryGetValue(mat.Value, out obj))
                                {
                                    //if(xTextNode.Parent.HasAttributes == false && xTextNode.Parent.Value == mat.Value)
                                    //{
                                    //    xTextNode.Parent.Remove();
                                    //}
                                    XElement xXref = new XElement("xref", mat.Value, new XAttribute("rid", obj.ID));
                                    sTemp = sTemp.Replace(mat.Value, xXref.ToString());
                                    listduplabel.Add(mat.Value);
                                }
                                else if (!listduplabel.Contains(mat.Groups[1].Value) && IDs.TryGetValue(mat.Groups[1].Value, out obj))
                                {
                                    XElement xXref = null;
                                    Console.WriteLine(mat.Groups[1].Value);
                                    xXref = new XElement("xref", mat.Groups[1].Value, new XAttribute("rid", obj.ID));
                                    sTemp = sTemp.Replace(mat.Groups[1].Value, xXref.ToString());
                                    listduplabel.Add(mat.Groups[1].Value);
                                }
                                else if (!listduplabel.Contains(mat.Value) && Regex.IsMatch(mat.Value, @"((Tab|Fig|Sch)(\.)?(le|ure|eme)?(s)?(\s*)(\.)?(\s*)(s\d+([a-z])?)((?:(\,|\;)(\s*)(s\d+([a-z])?))*(\s*)(and|-|\u2013|\u002D|\,|\;)(\s*)(s\d+([a-z])?))?)|(Supplementary CIF data\u002D\d+)", RegexOptions.IgnoreCase) && (IDs.TryGetValue("Supporting Information", out obj) || IDs.TryGetValue("Notes", out obj)))
                                {
                                    XElement xXref = new XElement("xref", mat.Value, new XAttribute("rid", obj.ID));
                                    sTemp = sTemp.Replace(mat.Value, xXref.ToString());
                                    listduplabel.Add(mat.Value);
                                }
                            }
                        }
                        finally
                        {

                        }

                        try
                        {
                            //xFloats.Add(XElement.Parse( sTemp, System.Xml.Linq.LoadOptions.PreserveWhitespace));
                            xFloats.Add(sTemp);
                            XElement xNew = new XElement("new", xTextNode.ToString().Replace(match.Value, xFloats.ToString().Replace("&amp;lt;", "<").Replace("&amp;gt;", ">")));
                            //xNew = XElement.Parse(WordtoXmlconversion.Strings.HtmlEntityDecode(xNew.ToString(), false), System.Xml.Linq.LoadOptions.PreserveWhitespace);
                            //xNew = XElement.Parse(xNew.ToString().Replace("&amp;lt;", "&lt;").Replace("&amp;gt;", "&gt;").Replace("&lt;link-float&gt;", "<link-float>").Replace("&lt;/link-float&gt;", "</link-float>"), System.Xml.Linq.LoadOptions.PreserveWhitespace);
                            //xTextNode.ReplaceWith (xNew.Nodes ());

                            xNew = XElement.Parse(xNew.ToString().Replace("&amp;lt;", "&lt;").Replace("&amp;gt;", "&gt;").Replace("&lt;link-float&gt;", "<link-float>").Replace("&lt;/link-float&gt;", "</link-float>").Replace("&lt;link-bmnotes&gt;", "<link-bmnotes>").Replace("&lt;/link-bmnotes&gt;", "</link-bmnotes>").Replace("&lt;link-sec&gt;", "<link-sec>").Replace("&lt;/link-sec&gt;", "</link-sec>").Replace("&lt;link-table&gt;", "<link-table>").Replace("&lt;/link-table&gt;", "</link-table>"), System.Xml.Linq.LoadOptions.PreserveWhitespace);
                            xTextNode.ReplaceWith(xNew.Nodes());
                        }
                        catch { }
                    }
                }
            }


            return linkCount;
        }

        /* below code modified (LinkObjects-->LinkObjects_New) for to link multiple float links in single paragraph by Saravanan on 12 Dec, 2024 */
        public string LinkObjects_New(int mCount, XNode xTextNode, string linkPattern)
        {
            //if (String.IsNullOrWhiteSpace(m.Value)) return null;
            string outContent = xTextNode.ToString();
            foreach (Match match in Regex.Matches(xTextNode.ToString(), string.Format(@"({0})", linkPattern), RegexOptions.IgnoreCase))
            {
                string str = match.Value.Trim(); int linkCount = 0;
                Dictionary<string, LinkableObject> IDs = new Dictionary<string, LinkableObject>(StringComparer.OrdinalIgnoreCase);

                switch (this._type)
                {
                    case LinkableObjectType.Notes:

                        ++linkCount;
                        break;
                    case LinkableObjectType.KeyTermEntry:
                        break;
                    case LinkableObjectType.BibliographyNameDate:
                        break;
                    case LinkableObjectType.ExternalNumberedCitation:
                    //return ++linkCount;
                    case LinkableObjectType.BibliographyNumbered:
                    //return ++linkCount;
                    case LinkableObjectType.SectionUnnumbered:
                    //return 0;
                    case LinkableObjectType.SpecialSectionUnnumbered:
                    //return 0;
                    case LinkableObjectType.InternalFormalPara:
                    //return 0;
                    case LinkableObjectType.BibliographyTitles:
                    case LinkableObjectType.BibliographyChapterTitle:
                    case LinkableObjectType.BibliographyArticleTitle:
                    case LinkableObjectType.BibliographyBookTitle:
                    //return 0;
                    case LinkableObjectType.CrossrefFootnote:
                    case LinkableObjectType.CrossrefEndnote:
                    //return ++linkCount;
                    case LinkableObjectType.MixedSection:
                    //return 0;
                    case LinkableObjectType.ExternalGlossary:
                    //return 0;
                    case LinkableObjectType.GlossaryTerm:

                    //return ++linkCount;
                    case LinkableObjectType.FigureFootNote:
                    case LinkableObjectType.TableFootNote:

                    //return ++linkCount;
                    case LinkableObjectType.ChapterUnNumbered:
                    //return ++linkCount;
                    case LinkableObjectType.ExternalExcelChapterUnNumbered:
                    //return ++linkCount;
                    case LinkableObjectType.ExternalAppendixUnNumbered:
                    //return ++linkCount;
                    case LinkableObjectType.CrossrefExternalFootnote:
                    //return ++linkCount;
                    default:
                        string cat = str.Length > 3 ? str.Substring(0, 3) : str;
                        bool appcan = false; // spirit 34136                       
                        if (this._prefixes.Count > 0)
                        {
                            string pat = String.Format("({0})", String.Join("|", this._prefixes.OrderByDescending(a => a.Length)));
                            Match mat = Regex.Match(str, pat, RegexOptions.IgnoreCase);
                            if (mat.Success)
                            {
                                //if (Regex.IsMatch(mat.Value, @"^(reaction equation|summation|relation|regression|reaction|formula|expression|equ|equation|eqn|eq|condition)$", RegexOptions.IgnoreCase))
                                if (Regex.IsMatch(mat.Value, string.Format(@"^({0})$", SpiceBase.Eq_citations(this._lang)), RegexOptions.IgnoreCase)) // 36400
                                {
                                    if (this._lang.ToLower() == "de") // 36400
                                    {
                                        cat = "Gl.";
                                    }
                                    else
                                    {
                                        cat = "Eq.";
                                        appcan = true;
                                    }
                                }
                                else if (Regex.IsMatch(mat.Value, @"^(sub[ ]?section|sub[ ]?heading)$", RegexOptions.IgnoreCase))
                                {
                                    cat = "sec";
                                }
                                else
                                {
                                    Match M = Regex.Match(mat.Value, @"^((appendi(ces|x)[\s]?)(figures|figure|tables|table|figs|fig|tab))", RegexOptions.IgnoreCase); // spirit 34136 
                                    if (M.Success)
                                    {
                                        cat = "app" + M.Groups[4].Value.Substring(0, 3);
                                        appcan = true;
                                    }
                                    else
                                    {
                                        M = Regex.Match(mat.Value, @"^((inline supplementary|supplementary|supplemental|supporting|supplement|suppl)[\s\.]?(figures|figure|tables|table|figs|fig|tab))", RegexOptions.IgnoreCase); //spirit 45449 supplement added
                                        if (M.Success)
                                        {
                                            cat = "supp" + M.Groups[3].Value.Substring(0, 3);
                                            appcan = true;
                                        }
                                        else
                                        {
                                            cat = mat.Value.Length > 3 ? mat.Value.Substring(0, 3) : mat.Value;
                                        }
                                        cat = cat.Trim();
                                    }
                                }
                            }
                            else if (this._type == LinkableObjectType.Equation) //24670
                            {
                                if (this._lang.ToLower() == "de")
                                {
                                    cat = "Gl.";
                                }
                                else
                                {
                                    cat = "Eq.";
                                }
                            }
                            else if (this._type == LinkableObjectType.BMNotes)
                            {
                                if (Regex.IsMatch(str, @"(Competing interests|Data and Materials availability|(Supplemental|Supporting|Supplementary) (Materials|Information|CIF data-(\d+))|Note(\s*)(\d+)|(Tab|Fig|Sch|Eq(n)?|Chart|Movie|Text|Sect)(\.)?(ion|le|ure|eme|uation)?(s)?(\s*)(\.)?(\s*)(\(|\[)?(((s)\d+[a-z]?((-|,|(,)?(\s*)and)?(\s*)((s)\d+[a-z]?))?)((-|,|(,)?(\s*)and)?(\s*)((s)\d+[a-z]?)((-|,|(,)?(\s*)and)?(\s*)((s)\d+[a-z]?))?)*)(\)|\])?)", RegexOptions.IgnoreCase))
                                {
                                    cat = "notes";
                                }
                            }
                        }

                        foreach (LinkableObject obj in this._objects)
                        {
                            #region spirit 34136
                            if (appcan)
                            {
                                if (Regex.IsMatch(obj._prefix, @"^((appendi(ces|x)|inline supplementary|supplementary|supplemental|supporting|supplement|suppl)[\s\.]?(figures|figure|tables|table|figs|fig|tab))", RegexOptions.IgnoreCase))
                                {
                                    Match M = Regex.Match(obj._prefix, @"^((appendi(ces|x)[\s]?)(figures|figure|tables|table|figs|fig|tab))", RegexOptions.IgnoreCase);
                                    if (M.Success)
                                    {
                                        obj._prefix = "app" + M.Groups[4].Value;
                                    }
                                    else
                                    {
                                        M = Regex.Match(obj._prefix, @"^((inline supplementary|supplementary|supplemental|supporting|supplement|suppl)[\s\.]?(figures|figure|tables|table|figs|fig|tab))", RegexOptions.IgnoreCase);
                                        obj._prefix = "supp" + M.Groups[3].Value;
                                    }
                                }

                            }
                            #endregion

                            if (obj.Prefix.StartsWith(cat, true, null) || (str == obj.Number || String.Compare(str, obj.Number, true) == 0))
                            {
                                #region 51177
                                if (Regex.IsMatch(obj.Prefix, @"(proposition|property|properties|proof|problem)", RegexOptions.IgnoreCase))
                                {
                                    string cat1 = str.Length >= 5 ? str.Substring(0, 5) : str;
                                    if (obj.Prefix.StartsWith(cat1, true, null))
                                    {
                                        if (!IDs.ContainsKey(obj.Number)) IDs.Add(obj.Number, obj);
                                    }
                                }
                                #endregion
                                else if (this._pathInfo.ClientCode == 3501 && this._type == LinkableObjectType.Supplement) { } //Spirit #: 54793
                                else
                                {
                                    if (!IDs.ContainsKey(obj.Number)) IDs.Add(obj.Number, obj);
                                }
                            }
                        }


                        break;
                }

                if (IDs.Count > 0)
                {
                    string pattern = this.GenerateLinkPattern(IDs.Keys.ToList());

                    if (pattern != String.Empty)
                    {
                        #region  Roman numbers to capture
                        string pat = string.Empty;

                        Match M = Regex.Match(str, string.Format(@"\b({0})([a-zA-Z])?", SpiceBase._rom));
                        if (M.Success && this._type != LinkableObjectType.Appendix && this._type != LinkableObjectType.Statements && !Regex.IsMatch(str, @"^(appendix|appendices|app)", RegexOptions.IgnoreCase)) // spirit 43271
                        {
                            pat = string.Format(Regex.IsMatch(str, @"\w$") ? @"\b({0})(([a-zA-Z])?\b({1})?)?" : @"\b({0})(([a-zA-Z])?({1})?)?", pattern, SpiceBase._seph);
                        }
                        else if (this._pathInfo.Client.ToUpper() == "ACS" || this._pathInfo.Client.ToUpper() == "JATS14")
                        {
                            pat = string.Format(Regex.IsMatch(str, @"\w$") ? (this._type == LinkableObjectType.Appendix ? @"\b({0})[a-zA-Z]?[0-9]?\b" : @"({0})(([a-zA-Z][0-9a-z]?)({1}([a-zA-Z][0-9a-z]?))?)?\b") : @"\b({0})", pattern, this._numbersContainsHyphen ? Crosslinking._sepm : Crosslinking._seph);
                        }
                        else
                        {
                            pat = string.Format(Regex.IsMatch(str, @"\w$") ? (this._type == LinkableObjectType.Appendix ? @"\b({0})[a-zA-Z]?\b" : @"\b({0})(([a-zA-Z])({1}([a-zA-Z]))?)?\b") : @"\b({0})", pattern, this._numbersContainsHyphen ? Crosslinking._sepm : Crosslinking._seph);
                        }
                        #endregion
                        #region SI Figure and Table to capture
                        Match supinfo = Regex.Match(str, @"(\*|\#|\u2020|\u2020\u2020|\u0023|Competing interests|Data and Materials availability|(Supplemental|Supporting|Supplementary) (Materials|Information|CIF data-(\d+))|Note(\s*)(\d+)|(Tab|Fig|Sch|Eq(n)?|Chart|Movie|Text|Sect)(\.)?(ion|le|ure|eme|uation)?(s)?(\s*)(\.)?(\s*)(\(|\[)?(((s)\d+[a-z]?((-|,|(,)?(\s*)and)?(\s*)((s)\d+[a-z]?))?)((-|,|(,)?(\s*)and)?(\s*)((s)\d+[a-z]?)((-|,|(,)?(\s*)and)?(\s*)((s)\d+[a-z]?))?)*)(\)|\])?)", RegexOptions.IgnoreCase);
                        if (supinfo.Success && this._type == LinkableObjectType.BMNotes)
                        {
                            pattern = @"(\*|\#|\u2020|\u2020\u2020|\u0023|Competing interests|Data and Materials availability|Supplemental Materials|Supporting Information|Supplementary CIF data-(\d+)|Note(\s*)(\d+)|(Tab|Fig|Sch|Eq(n)?|Chart|Movie|Text|Sect)(\.)?(ion|le|ure|eme|uation)?(s)?(\s*)(\.)?(\s*)(\(|\[)?(((s)\d+[a-z]?((-|,|(,)?(\s*)and)?(\s*)((s)\d+[a-z]?))?)((-|,|(,)?(\s*)and)?(\s*)((s)\d+[a-z]?)((-|,|(,)?(\s*)and)?(\s*)((s)\d+[a-z]?))?)*)(\)|\])?)";
                            pat = string.Format(Regex.IsMatch(str, @"\w$") ?
                                (this._type == LinkableObjectType.Appendix ?
                                @"\b({0})[a-zA-Z]?[0-9]?\b" : @"({0})(([a-zA-Z][0-9a-z]?)({1}([a-zA-Z][0-9a-z]?))?)?\b")
                                : @"\b({0})", pattern, this._numbersContainsHyphen ? Crosslinking._sepm : Crosslinking._seph);
                            if (Regex.IsMatch(str, "(\\u2020|\\u2020\\u2020|\\u0023)", RegexOptions.IgnoreCase))
                            {
                                pat = string.Format(Regex.IsMatch(str, @"\w$") ?
                                (this._type == LinkableObjectType.Appendix ?
                                @"\b({0})[a-zA-Z]?[0-9]?\b" : @"({0})(([a-zA-Z][0-9a-z]?)({1}([a-zA-Z][0-9a-z]?))?)?\b")
                                : @"{0}", pattern, this._numbersContainsHyphen ? Crosslinking._sepm : Crosslinking._seph);
                            }
                        }
                        #endregion
                        MatchCollection matches = Regex.Matches(str, pat, RegexOptions.IgnoreCase);
                        if (matches.Count == 0) matches = Regex.Matches(str, pat, RegexOptions.IgnoreCase);  //Added to find pattern "supplementary file|electronic supplementary material"

                        if (matches.Count > 0)
                        {
                            bool change = false;
                            if (this._pathInfo.Client == "LWW" && singlefloatLWW && this._link == "link-float") { this._link = "single-float"; change = true; }
                            //<xref ref-type="hyperlink" refId="F1">
                            XElement xFloats = new XElement(this._link, "");
                            string sTemp = match.Value;


                            try
                            {
                                List<string> listduplabel = new List<string>();
                                for (int i = matches.Count - 1; i >= 0; i--)
                                {
                                    Match mat = matches[i];
                                    LinkableObject obj = null;
                                    if (Regex.IsMatch(mat.Value, @"(?<!(s|S))\d+") && !listduplabel.Contains(mat.Value) && IDs.TryGetValue(mat.Value, out obj))
                                    {
                                        XElement xXref = new XElement("xref", new XAttribute("rid", obj.ID));
                                        if(this._pathInfo.Client.ToUpper() == "JATS14"|| this._pathInfo.Client.ToUpper() == "FRONTIERS")
                                        {
                                            xXref.Add(mat.Value);
                                        }
                                        sTemp = sTemp.Replace(mat.Value, xXref.ToString());
                                        listduplabel.Add(mat.Value);
                                    }
                                    else if (!listduplabel.Contains(mat.Value) && IDs.TryGetValue(mat.Value, out obj))
                                    {
                                        //if(xTextNode.Parent.HasAttributes == false && xTextNode.Parent.Value == mat.Value)
                                        //{
                                        //    xTextNode.Parent.Remove();
                                        //}
                                        XElement xXref = new XElement("xref", mat.Value, new XAttribute("rid", obj.ID));
                                        //if (this._pathInfo.Client.ToUpper() == "JATS14")
                                        //{
                                        //    xXref.Add(mat.Value);
                                        //}
                                        sTemp = sTemp.Replace(mat.Value, xXref.ToString());
                                        listduplabel.Add(mat.Value);
                                    }
                                    else if (!listduplabel.Contains(mat.Groups[1].Value) && IDs.TryGetValue(mat.Groups[1].Value, out obj))
                                    {
                                        XElement xXref = null;
                                        Console.WriteLine(mat.Groups[1].Value);
                                        xXref = new XElement("xref", mat.Groups[1].Value, new XAttribute("rid", obj.ID));
                                        //if (this._pathInfo.Client.ToUpper() == "JATS14")
                                        //{
                                        //    xXref.Add(mat.Groups[1].Value);
                                        //}
                                        sTemp = sTemp.Replace(mat.Groups[1].Value, xXref.ToString());
                                        listduplabel.Add(mat.Groups[1].Value);
                                    }
                                    else if (!listduplabel.Contains(mat.Value) && Regex.IsMatch(mat.Value, @"\b(Figure\s*s\d+|Tab(le)?\s*s\d+)", RegexOptions.IgnoreCase) && IDs.TryGetValue("Supporting Information", out obj))
                                    {
                                        XElement xXref = new XElement("xref", mat.Value, new XAttribute("rid", obj.ID));
                                        //if (this._pathInfo.Client.ToUpper() == "JATS14")
                                        //{
                                        //    xXref.Add(mat.Value);
                                        //}
                                        sTemp = sTemp.Replace(mat.Value, xXref.ToString());
                                        listduplabel.Add(mat.Value);
                                    }
                                }
                                if(!string.IsNullOrEmpty(sTemp))
                                {
                                    sTemp = Regex.Replace(sTemp, @"(\<xref rid=""(fig|tbl)(\d+)""\>\3\<\/xref\>)([A-z])\1", "$1$4$3");
                                }
                            }
                            finally
                            {

                            }

                            try
                            {
                                xFloats.Add(sTemp);
                                outContent = outContent.ToString().Replace(match.Value, xFloats.ToString().Replace("&amp;lt;", "<").Replace("&amp;gt;", ">"));
                                outContent = outContent.Replace("&amp;lt;", "&lt;");
                                outContent = outContent.Replace("&amp;gt;", "&gt;");
                                outContent = outContent.Replace("&lt;link-float&gt;", "<link-float>");
                                outContent = outContent.Replace("&lt;/link-float&gt;", "</link-float>");
                                outContent = outContent.Replace("&lt;link-bmnotes&gt;", "<link-bmnotes>");
                                outContent = outContent.Replace("&lt;link-bmnotes&gt;", "<link-bmnotes>");
                                outContent = outContent.Replace("&lt;link-bmnotes&gt;", "<link-bmnotes>");
                                outContent = outContent.Replace("&lt;/link-bmnotes&gt;", "</link-bmnotes>");
                                outContent = outContent.Replace("&lt;link-table&gt;", "<link-table>");
                                outContent = outContent.Replace("&lt;/link-table&gt;", "</link-table>");
                                outContent = outContent.Replace("&lt;link-sec&gt;", "<link-sec>");
                                outContent = outContent.Replace("&lt;/link-sec&gt;", "</link-sec>");
                            }
                            catch { }
                        }
                    }
                }
            }
            return outContent;
        }     


        public bool GetLinkableObject()
        {
            try
            {
                switch (this._type)
                {
                    case LinkableObjectType.Feature:
                        this._link = "link-feature";
                        //this.GetFeature();
                        break;
                    case LinkableObjectType.Floats:
                        this._link = "link-float";
                        this.GetFloats();
                        break;
                    case LinkableObjectType.SectionNumbered:
                        this._link = "link-sec";
                        this.GetSectionNumbers();
                        break;

                    case LinkableObjectType.Clause:
                        this._link = string.Empty;
                        //this.GetClause();
                        break;

                    case LinkableObjectType.SectionUnnumbered:
                        this._link = "link-sec";
                        //this.GetSectionTitles();
                        break;

                    case LinkableObjectType.SpecialSectionUnnumbered:
                        this._link = "link-sec";
                        //this.GetSpecialSectionTitles();
                        break;

                    case LinkableObjectType.MixedSection:
                        this._link = "link-sec";
                        //this.GetMixedSectionNumbers();
                        break;

                    case LinkableObjectType.ExternalCitationFormat:
                    case LinkableObjectType.ExternalNumberedCitation:
                        //this.GetExternalBibliographyNumbered();
                        this._link = "link-bib";
                        break;

                    case LinkableObjectType.BibliographyNumbered:
                    case LinkableObjectType.NumberedCitationFormat:
                        this._link = "link-bib";
                        //this.GetBibliographyNumbered();
                        break;

                    case LinkableObjectType.BibliographyNameDate:
                        this._link = "link-bib";
                        if (this._linkExternal)
                        { //this.GetExternalBibliographyNameDate();
                        }
                        else
                        {
                            this.GetInternallBibliographyNameDate();
                        }
                        break;
                    case LinkableObjectType.BibliographyArticleTitle:
                        this._link = "link-bib";
                        //this.GetBibliographyTitles("Article");
                        break;
                    case LinkableObjectType.BibliographyChapterTitle:
                        this._link = "link-bib";
                        //this.GetBibliographyTitles("Chapter");
                        break;
                    case LinkableObjectType.BibliographyBookTitle:
                        this._link = "link-bib";
                        //this.GetBibliographyTitles("Book");
                        break;
                    case LinkableObjectType.BibliographyJournalTitle:
                        this._link = "link-bib";
                        //this.GetBibliographyTitles("Journal");
                        break;

                    case LinkableObjectType.BMNotes:
                        this._link = "link-bmnotes";
                        this.GetBM_Notes();
                        break;
                    case LinkableObjectType.GrantSponsor:
                        this._link = "grant-number";
                        //this.GetGrantSponsor("grant-sponsor", Crosslinking._grant);
                        break;

                    case LinkableObjectType.KeyTermEntry:
                        this._link = "key-term-entry";
                        //this.GetKeyTermEntries("key-term", Crosslinking._keyTerm);
                        break;
                    case LinkableObjectType.Sidebar:
                        this._link = "link-sidebar";
                        //this.GetSibebar();
                        break;
                    case LinkableObjectType.CaseStudy:
                        this._link = "link-case-study";
                        //this.GetCaseStudy();
                        break;
                    case LinkableObjectType.Anchor:
                        this._link = string.Empty;
                        //this.GetGrantSponsor("anchor", Crosslinking._anchor);
                        break;

                    case LinkableObjectType.CrosslinkChapterTitles:
                        this._link = "InternalRef";
                        //this.GetChapterTitles();
                        break;
                    case LinkableObjectType.BibliographyTitles:
                        this._link = "InternalRef";
                        //this.GetRefTitles();
                        break;
                    case LinkableObjectType.Equation:
                        this._link = "link-equation";
                        //this.GetFormula();
                        break;
                    case LinkableObjectType.AppendixUnNumbered:
                    case LinkableObjectType.Appendix:
                        this._link = "link-app";
                        //this.GetAppendix();
                        break;
                    case LinkableObjectType.ExternalCitationOBO:
                        this._link = "";
                        //this.GextExternalCitationOBO();
                        break;

                    case LinkableObjectType.GenBank:
                        this._link = string.Empty;
                        // this.GetGenBank();
                        break;
                    case LinkableObjectType.AccessionID:
                        this._link = string.Empty;
                        // this.GetAccessionID();
                        break;

                    case LinkableObjectType.GlossaryTerm:
                        this._link = "link-glossary-term";
                        //this.GetGlossaryTerm("def-term", Crosslinking._defTerm);
                        break;

                    case LinkableObjectType.CrossrefFootnote:
                        this._link = "link-note-ref";
                        //this.GetAllNotes(_bFootNote);
                        break;

                    case LinkableObjectType.CrossrefEndnote:
                        this._link = "link-note-ref";
                        // this.GetAllNotes(_bEndNote);
                        break;

                    case LinkableObjectType.LanguageType:
                        this._link = string.Empty;
                        //this.GetLanguageType(ref _pathInfo);
                        break;

                    case LinkableObjectType.Statements:
                        this._link = "link-statement";
                        // this.GetStatements();
                        break;

                    case LinkableObjectType.Box:
                        this._link = "link-float";
                        this.GetTextBox();
                        break;

                    case LinkableObjectType.Chapter:
                        this._link = "link-chapter";
                        //this.GetExternalObjects();
                        break;

                    case LinkableObjectType.Part:
                        this._link = "link-part";
                        //this.GetExternalObjects();
                        break;

                    case LinkableObjectType.ExternalFloats:
                        this._link = "link-float-external";
                        //this.GetExternalObjects();
                        break;

                    case LinkableObjectType.ExternalEquation:
                        this._link = "link-equation-external";
                        //this.GetExternalObjects();
                        break;

                    case LinkableObjectType.ExternalExample:
                        this._link = "link-equation-example";
                        //this.GetExternalObjects();
                        break;

                    case LinkableObjectType.BibliographyUnstructured:
                        this._link = "link-bib";
                        //this.GetExternalBibliographyNameDate(true);
                        break;

                    case LinkableObjectType.ExternalSectionsUnnumbered:
                    case LinkableObjectType.ExternalSectionsNumbered:
                    case LinkableObjectType.ExternalSubChapterNumbered:
                        this._link = "link-sections-external";
                        //this.GetExternalObjects();
                        break;

                    case LinkableObjectType.ExternalChapter:
                        this._link = "link-chapter";
                        //this.GetExternalObjects();
                        break;

                    case LinkableObjectType.ExternalChapterNumbered:
                        this._link = "link-chapter";
                        // this.GetExternalChapters();
                        break;

                    case LinkableObjectType.ChapterUnNumbered:
                        this._link = "link-chapter";
                        //this.GetExternalObjects();
                        break;

                    case LinkableObjectType.Notes:
                        this._link = "link-note";
                        //this.GetNotes();
                        break;

                    case LinkableObjectType.Questions:
                        this._link = "link-question";
                        //this.GetQuestions();
                        break;

                    case LinkableObjectType.Exercise:
                        this._link = "link-exercise";
                        //this.GetQuestions();
                        break;

                    case LinkableObjectType.Exercisepart:
                        this._link = "link-exercisepart";
                        //this.GetQuestions();
                        break;

                    case LinkableObjectType.FeatureLink:
                        this._link = "link-feature";
                        //this.GetFeatures();
                        break;

                    case LinkableObjectType.ListTitle:
                        this._link = "link-list-title";
                        //this.GetListTitle();
                        break;

                    case LinkableObjectType.ExternalGlossary:
                        this._link = "link-glossary-external";
                        //this.GetExternalObjects();
                        break;

                    case LinkableObjectType.ExternalStatements:
                        this._link = "link-statements-external";
                        //this.GetExternalObjects();
                        break;

                    case LinkableObjectType.ExternalAppendix:
                        this._link = "link-appendix-external";
                        //this.GetExternalObjects();
                        break;

                    case LinkableObjectType.ExternalAppendixUnNumbered:
                        this._link = "link-appendix-external";
                        //this.GetExternalObjects();
                        break;

                    case LinkableObjectType.ExternalFeature:
                        this._link = "link-feature-external";
                        //this.GetExternalObjects();
                        break;

                    case LinkableObjectType.ExternalNumberedCitationChapterBased:
                        //this.GetExternalBibliographyNumberedChapterBased();
                        this._link = "link-bib-chapter-based";
                        break;

                    case LinkableObjectType.ExternalExerciseNumberedCitation:
                        this._link = "link-exercise-external";
                        //this.GetExternalObjects();
                        break;

                    case LinkableObjectType.ExternalFormalPara: //Spirit #:64171
                        this._link = "link-formal-para";
                        //this.GetExternalObjects();
                        break;
                    case LinkableObjectType.ExternalListKeyword://165657
                        this._link = "link-Ext-Keyword";
                        //this.GetExternalObjects();
                        break;
                    case LinkableObjectType.InternalFormalPara: //165657
                        this._link = "link-In-formal-para";
                        //this.GetInternalFormPara();
                        break;
                    case LinkableObjectType.CrossrefExternalFootnote:  //STAMS::496289
                        this._link = "link-footnote-external";
                        //this.GetExternalObjects();
                        break;
                    case LinkableObjectType.ExternalLOCAuthor:
                        this._link = "link-ext-LOC";
                        //this.GetExternalObjects();
                        break;


                    default: throw new Exception("Yet to implement!");
                }

                return true;
            }
            catch (Exception err)
            {
                Console.WriteLine("Crosslinking: " + err.Message);

                if (this._nameYearMandatory && this._type == LinkableObjectType.BibliographyNameDate) throw err;
            }
            finally
            {

            }

            return false;
        }
        private void GetBM_Notes()
        {
            List<XElement> lbmnotes = this._doc.XPathSelectElements("//back/notes[@id]").ToList();
            foreach (XElement note in lbmnotes)
            {
                string id = note.Attribute("id").Value;
                XElement xhead = null;
                if (this._pathInfo.Client.ToUpper() == "JATS14")
                {
                    xhead = note.Descendants("title").FirstOrDefault();
                }
                else
                {
                    xhead = note.Descendants("head").FirstOrDefault();
                }
                if (xhead != null) this._objects.Add(new LinkableObject("notes", xhead.Value, id, 1, note, this._lang));
                XElement xlabel = note.Descendants("label").FirstOrDefault();
                if (xlabel != null) this._objects.Add(new LinkableObject("notes", xlabel.Value, id, 1, note, this._lang));
            }
        }

        public string LinkObjects_BMNew(int mCount, XNode xTextNode, string linkPattern)
        {
            string outContent = xTextNode.ToString();
            List<string> listduplabel = new List<string>();
            foreach (Match match in Regex.Matches(xTextNode.ToString(), string.Format(@"({0})", linkPattern), RegexOptions.IgnoreCase))
            {
                string str = match.Value.Trim(); int linkCount = 0;
                Dictionary<string, LinkableObject> IDs = new Dictionary<string, LinkableObject>(StringComparer.OrdinalIgnoreCase);

                switch (this._type)
                {
                    case LinkableObjectType.Notes:
                        ++linkCount;
                        break;
                    case LinkableObjectType.KeyTermEntry:
                        break;
                    case LinkableObjectType.BibliographyNameDate:
                        break;
                    case LinkableObjectType.ExternalNumberedCitation:
                    //return ++linkCount;
                    case LinkableObjectType.BibliographyNumbered:
                    //return ++linkCount;
                    case LinkableObjectType.SectionUnnumbered:
                    //return 0;
                    case LinkableObjectType.SpecialSectionUnnumbered:
                    //return 0;
                    case LinkableObjectType.InternalFormalPara:
                    //return 0;
                    case LinkableObjectType.BibliographyTitles:
                    case LinkableObjectType.BibliographyChapterTitle:
                    case LinkableObjectType.BibliographyArticleTitle:
                    case LinkableObjectType.BibliographyBookTitle:
                    //return 0;
                    case LinkableObjectType.CrossrefFootnote:
                    case LinkableObjectType.CrossrefEndnote:
                    //return ++linkCount;
                    case LinkableObjectType.MixedSection:
                    //return 0;
                    case LinkableObjectType.ExternalGlossary:
                    //return 0;
                    case LinkableObjectType.GlossaryTerm:

                    //return ++linkCount;
                    case LinkableObjectType.FigureFootNote:
                    case LinkableObjectType.TableFootNote:

                    //return ++linkCount;
                    case LinkableObjectType.ChapterUnNumbered:
                    //return ++linkCount;
                    case LinkableObjectType.ExternalExcelChapterUnNumbered:
                    //return ++linkCount;
                    case LinkableObjectType.ExternalAppendixUnNumbered:
                    //return ++linkCount;
                    case LinkableObjectType.CrossrefExternalFootnote:
                    //return ++linkCount;
                    default:
                        string cat = str.Length > 3 ? str.Substring(0, 3) : str;
                        bool appcan = false; // spirit 34136                       
                        if (this._prefixes.Count > 0)
                        {
                            string pat = String.Format("({0})", String.Join("|", this._prefixes.OrderByDescending(a => a.Length)));
                            Match mat = Regex.Match(str, pat, RegexOptions.IgnoreCase);
                            if (mat.Success)
                            {
                                //if (Regex.IsMatch(mat.Value, @"^(reaction equation|summation|relation|regression|reaction|formula|expression|equ|equation|eqn|eq|condition)$", RegexOptions.IgnoreCase))
                                if (Regex.IsMatch(mat.Value, string.Format(@"^({0})$", SpiceBase.Eq_citations(this._lang)), RegexOptions.IgnoreCase)) // 36400
                                {
                                    if (this._lang.ToLower() == "de") // 36400
                                    {
                                        cat = "Gl.";
                                    }
                                    else
                                    {
                                        cat = "Eq.";
                                        appcan = true;
                                    }
                                }
                                else if (Regex.IsMatch(mat.Value, @"(Competing interests|Data and Materials availability|(Supplemental|Supporting|Supplementary) (Materials|Information|CIF data-(\d+))|Note(\s*)(\d+)|(Tab|Fig|Sch|Eq(n)?|Chart|Movie|Text|Sect)(\.)?(ion|le|ure|eme|uation)?(s)?(\s*)(\.)?(\s*)(\(|\[)?(((s)\d+[a-z]?((-|,|(,)?(\s*)and)?(\s*)((s)\d+[a-z]?))?)((-|,|(,)?(\s*)and)?(\s*)((s)\d+[a-z]?)((-|,|(,)?(\s*)and)?(\s*)((s)\d+[a-z]?))?)*)(\)|\])?)", RegexOptions.IgnoreCase))
                                {
                                    cat = "notes";
                                }
                                else if (Regex.IsMatch(mat.Value, @"^(sub[ ]?section|sub[ ]?heading)$", RegexOptions.IgnoreCase))
                                {
                                    cat = "sec";
                                }
                                else
                                {
                                    Match M = Regex.Match(mat.Value, @"^((appendi(ces|x)[\s]?)(figures|figure|tables|table|figs|fig|tab))", RegexOptions.IgnoreCase); // spirit 34136 
                                    if (M.Success)
                                    {
                                        cat = "app" + M.Groups[4].Value.Substring(0, 3);
                                        appcan = true;
                                    }
                                    else
                                    {
                                        M = Regex.Match(mat.Value, @"^((inline supplementary|supplementary|supplemental|supporting|supplement|suppl)[\s\.]?(figures|figure|tables|table|figs|fig|tab))", RegexOptions.IgnoreCase); //spirit 45449 supplement added
                                        if (M.Success)
                                        {
                                            cat = "supp" + M.Groups[3].Value.Substring(0, 3);
                                            appcan = true;
                                        }
                                        else
                                        {
                                            cat = mat.Value.Length > 3 ? mat.Value.Substring(0, 3) : mat.Value;
                                        }
                                    }
                                }
                            }
                            else if (this._type == LinkableObjectType.Equation) //24670
                            {
                                if (this._lang.ToLower() == "de")
                                {
                                    cat = "Gl.";
                                }
                                else
                                {
                                    cat = "Eq.";
                                }
                            }
                            else if (this._type == LinkableObjectType.BMNotes)
                            {
                                if (Regex.IsMatch(str, @"(Competing interests|Data and Materials availability|(Supplemental|Supporting|Supplementary) (Materials|Information|CIF data-(\d+))|Note(\s*)(\d+)|(Tab|Fig|Sch|Eq(n)?|Chart|Movie|Text|Sect)(\.)?(ion|le|ure|eme|uation)?(s)?(\s*)(\.)?(\s*)(\(|\[)?(((s)\d+[a-z]?((-|,|(,)?(\s*)and)?(\s*)((s)\d+[a-z]?))?)((-|,|(,)?(\s*)and)?(\s*)((s)\d+[a-z]?)((-|,|(,)?(\s*)and)?(\s*)((s)\d+[a-z]?))?)*)(\)|\])?)", RegexOptions.IgnoreCase))
                                {
                                    cat = "notes";
                                }
                            }
                        }

                        foreach (LinkableObject obj in this._objects)
                        {
                            #region spirit 34136
                            if (appcan)
                            {
                                if (Regex.IsMatch(obj._prefix, @"^((appendi(ces|x)|inline supplementary|supplementary|supplemental|supporting|supplement|suppl)[\s\.]?(figures|figure|tables|table|figs|fig|tab))", RegexOptions.IgnoreCase))
                                {
                                    Match M = Regex.Match(obj._prefix, @"^((appendi(ces|x)[\s]?)(figures|figure|tables|table|figs|fig|tab))", RegexOptions.IgnoreCase);
                                    if (M.Success)
                                    {
                                        obj._prefix = "app" + M.Groups[4].Value;
                                    }
                                    else
                                    {
                                        M = Regex.Match(obj._prefix, @"^((inline supplementary|supplementary|supplemental|supporting|supplement|suppl)[\s\.]?(figures|figure|tables|table|figs|fig|tab))", RegexOptions.IgnoreCase);
                                        obj._prefix = "supp" + M.Groups[3].Value;
                                    }
                                }

                            }
                            #endregion

                            if (obj.Prefix.StartsWith(cat, true, null) || (str == obj.Number || String.Compare(str, obj.Number, true) == 0))
                            {
                                #region 51177
                                if (Regex.IsMatch(obj.Prefix, @"(proposition|property|properties|proof|problem)", RegexOptions.IgnoreCase))
                                {
                                    string cat1 = str.Length >= 5 ? str.Substring(0, 5) : str;
                                    if (obj.Prefix.StartsWith(cat1, true, null))
                                    {
                                        if (!IDs.ContainsKey(obj.Number)) IDs.Add(obj.Number, obj);
                                    }
                                }
                                #endregion
                                else if (this._pathInfo.ClientCode == 3501 && this._type == LinkableObjectType.Supplement) { } //Spirit #: 54793
                                else
                                {
                                    if (!IDs.ContainsKey(obj.Number)) IDs.Add(obj.Number, obj);
                                }
                            }
                        }


                        break;
                }

                if (IDs.Count > 0)
                {
                    string pattern = this.GenerateLinkPattern(IDs.Keys.ToList());

                    if (pattern != String.Empty)
                    {
                        #region  Roman numbers to capture
                        string pat = string.Empty;

                        Match M = Regex.Match(str, string.Format(@"\b({0})([a-zA-Z])?", SpiceBase._rom));
                        if (M.Success && this._type != LinkableObjectType.Appendix && this._type != LinkableObjectType.Statements && !Regex.IsMatch(str, @"^(appendix|appendices|app)", RegexOptions.IgnoreCase)) // spirit 43271
                        {
                            pat = string.Format(Regex.IsMatch(str, @"\w$") ? @"\b({0})(([a-zA-Z])?\b({1})?)?" : @"\b({0})(([a-zA-Z])?({1})?)?", pattern, SpiceBase._seph);
                        }
                        else if (this._pathInfo.Client.ToUpper() == "ACS" || this._pathInfo.Client.ToUpper() == "JATS14")
                        {
                            pat = string.Format(Regex.IsMatch(str, @"\w$") ? (this._type == LinkableObjectType.Appendix ? @"\b({0})[a-zA-Z]?[0-9]?\b" : @"({0})(([a-zA-Z][0-9a-z]?)({1}([a-zA-Z][0-9a-z]?))?)?\b") : @"\b({0})", pattern, this._numbersContainsHyphen ? Crosslinking._sepm : Crosslinking._seph);
                        }
                        else
                        {
                            pat = string.Format(Regex.IsMatch(str, @"\w$") ? (this._type == LinkableObjectType.Appendix ? @"\b({0})[a-zA-Z]?\b" : @"\b({0})(([a-zA-Z])({1}([a-zA-Z]))?)?\b") : @"\b({0})", pattern, this._numbersContainsHyphen ? Crosslinking._sepm : Crosslinking._seph);
                        }
                        #endregion
                        #region SI Figure and Table to capture
                        Match supinfo = Regex.Match(str, @"(\*|\#|\u2020|\u2020\u2020|\u0023|Competing interests|Data and Materials availability|(Supplemental|Supporting|Supplementary) (Materials|Information|CIF data-(\d+))|Note(\s*)(\d+)|(Tab|Fig|Sch|Eq(n)?|Chart|Movie|Text|Sect)(\.)?(ion|le|ure|eme|uation)?(s)?(\s*)(\.)?(\s*)(\(|\[)?(((s)\d+[a-z]?((-|,|(,)?(\s*)and)?(\s*)((s)\d+[a-z]?))?)((-|,|(,)?(\s*)and)?(\s*)((s)\d+[a-z]?)((-|,|(,)?(\s*)and)?(\s*)((s)\d+[a-z]?))?)*)(\)|\])?)", RegexOptions.IgnoreCase);
                        if (supinfo.Success && this._type == LinkableObjectType.BMNotes)
                        {
                            pattern = @"(\*|\#|\u2020|\u2020\u2020|\u0023|Competing interests|Data and Materials availability|(Supplemental|Supporting|Supplementary) (Materials|Information|CIF data-(\d+))|Note(\s*)(\d+)|(Tab|Fig|Sch|Eq(n)?|Chart|Movie|Text|Sect)(\.)?(ion|le|ure|eme|uation)?(s)?(\s*)(\.)?(\s*)(\(|\[)?(((s)\d+[a-z]?((-|,|(,)?(\s*)and)?(\s*)((s)\d+[a-z]?))?)((-|,|(,)?(\s*)and)?(\s*)((s)\d+[a-z]?)((-|,|(,)?(\s*)and)?(\s*)((s)\d+[a-z]?))?)*)(\)|\])?)";
                            pat = string.Format(Regex.IsMatch(str, @"\w$") ?
                                (this._type == LinkableObjectType.Appendix ?
                                @"\b({0})[a-zA-Z]?[0-9]?\b" : @"({0})(([a-zA-Z][0-9a-z]?)({1}([a-zA-Z][0-9a-z]?))?)?\b")
                                : @"\b({0})", pattern, this._numbersContainsHyphen ? Crosslinking._sepm : Crosslinking._seph);
                            if (Regex.IsMatch(str, "(\\u2020|\\u2020\\u2020|\\u0023)", RegexOptions.IgnoreCase))
                            {
                                pat = string.Format(Regex.IsMatch(str, @"\w$") ?
                                (this._type == LinkableObjectType.Appendix ?
                                @"\b({0})[a-zA-Z]?[0-9]?\b" : @"({0})(([a-zA-Z][0-9a-z]?)({1}([a-zA-Z][0-9a-z]?))?)?\b")
                                : @"{0}", pattern, this._numbersContainsHyphen ? Crosslinking._sepm : Crosslinking._seph);
                            }
                        }
                        #endregion
                        MatchCollection matches = Regex.Matches(str, pat, RegexOptions.IgnoreCase);
                        if (matches.Count == 0) matches = Regex.Matches(str, pat, RegexOptions.IgnoreCase);  //Added to find pattern "supplementary file|electronic supplementary material"

                        if (matches.Count > 0)
                        {
                            bool change = false;
                            if (this._pathInfo.Client == "LWW" && singlefloatLWW && this._link == "link-float") { this._link = "single-float"; change = true; }
                            //<xref ref-type="hyperlink" refId="F1">
                            XElement xFloats = new XElement(this._link, "");
                            string sTemp = match.Value;


                            try
                            {
                                for (int i = matches.Count - 1; i >= 0; i--)
                                {
                                    Match mat = matches[i];
                                    LinkableObject obj = null;
                                    if (Regex.IsMatch(mat.Value, @"(?<!(s|S))\d+") && !listduplabel.Contains(mat.Value) && IDs.TryGetValue(mat.Value, out obj))
                                    {
                                        XElement xXref = new XElement("xref", new XAttribute("rid", obj.ID));
                                        sTemp = sTemp.Replace(mat.Value, xXref.ToString());
                                        listduplabel.Add(mat.Value);
                                    }
                                    else if (!listduplabel.Contains(mat.Value) && IDs.TryGetValue(mat.Value, out obj))
                                    {
                                        XElement xXref = new XElement("xref", mat.Value, new XAttribute("rid", obj.ID));
                                        sTemp = sTemp.Replace(mat.Value, xXref.ToString());
                                        listduplabel.Add(mat.Value);
                                    }
                                    else if (!listduplabel.Contains(mat.Groups[1].Value) && IDs.TryGetValue(mat.Groups[1].Value, out obj))
                                    {
                                        XElement xXref = null;
                                        Console.WriteLine(mat.Groups[1].Value);
                                        xXref = new XElement("xref", mat.Groups[1].Value, new XAttribute("rid", obj.ID));
                                        sTemp = sTemp.Replace(mat.Groups[1].Value, xXref.ToString());
                                        listduplabel.Add(mat.Groups[1].Value);
                                    }
                                    else if (!listduplabel.Contains(mat.Value) && Regex.IsMatch(mat.Value, @"(Competing interests|Data and Materials availability|(Supplemental|Supporting|Supplementary)(\s*)(Materials|Information|CIF data-(\d+))|(Tab|Fig|Sch|Eq(n)?|Chart|Movie|Text|Sect)(\.)?(ion|le|ure|eme|uation)?(s)?(\s*)(\.)?(\s*)(\(|\[)?(((s)\d+[a-z]?((-|,|(,)?(\s*)and)?(\s*)((s)\d+[a-z]?))?)((-|,|(,)?(\s*)and)?(\s*)((s)\d+[a-z]?)((-|,|(,)?(\s*)and)?(\s*)((s)\d+[a-z]?))?)*)(\)|\])?)", RegexOptions.IgnoreCase) && (IDs.TryGetValue("Supporting Information", out obj) || IDs.TryGetValue("Supplementary Information", out obj) || IDs.TryGetValue("Supplementary Information", out obj) || IDs.TryGetValue("Notes", out obj)))
                                    {
                                        //doctoxml Supporting Information Heading Citation
                                        string checkmatval = match.Value.ToString().Trim();
                                        if ((!Regex.IsMatch(checkmatval, @"(\(|\[)") && Regex.IsMatch(checkmatval, @"(\)|\])")) || (Regex.IsMatch(checkmatval, @"(\(|\[)") && !Regex.IsMatch(checkmatval, @"(\)|\])")))
                                        {
                                            checkmatval = Regex.Replace(checkmatval, @"(\(|\[|\)|\])", "");
                                        }
                                        XElement xXref = new XElement("xref", checkmatval, new XAttribute("rid", obj.ID));
                                        sTemp = sTemp.Replace(checkmatval, xXref.ToString());
                                        listduplabel.Add(mat.Value);
                                    }
                                    else if (!listduplabel.Contains(mat.Value) && Regex.IsMatch(mat.Value, @"((Note(s)?)(\s*)(\(|\[)?(((s)\d+[a-z]?((-|,|(,)?(\s*)and)?(\s*)((s)\d+[a-z]?))?)((-|,|(,)?(\s*)and)?(\s*)((s)\d+[a-z]?)((-|,|(,)?(\s*)and)?(\s*)((s)\d+[a-z]?))?)*)(\)|\])?)", RegexOptions.IgnoreCase) && IDs.TryGetValue("Notes", out obj))
                                    {
                                        string checkmatval = match.Value.ToString().Trim();
                                        if((!Regex.IsMatch(checkmatval, @"(\(|\[)") && Regex.IsMatch(checkmatval, @"(\)|\])"))|| (Regex.IsMatch(checkmatval, @"(\(|\[)") && !Regex.IsMatch(checkmatval, @"(\)|\])")))
                                        {
                                            checkmatval = Regex.Replace(checkmatval, @"(\(|\[|\)|\])","");
                                        }
                                        XElement xXref = new XElement("xref", checkmatval, new XAttribute("rid", obj.ID));
                                        sTemp = sTemp.Replace(checkmatval, xXref.ToString());
                                        listduplabel.Add(mat.Value);
                                    }
                                }
                            }
                            finally
                            {

                            }

                            try
                            {
                                if(!listduplabel.Contains(sTemp))
                                {
                                    xFloats.Add(sTemp);
                                    outContent = outContent.ToString().Replace(match.Value, xFloats.ToString().Replace("&amp;lt;", "<").Replace("&amp;gt;", ">"));
                                    outContent = outContent.Replace("&amp;lt;", "&lt;");
                                    outContent = outContent.Replace("&amp;gt;", "&gt;");
                                    outContent = outContent.Replace("&lt;link-float&gt;", "<link-float>");
                                    outContent = outContent.Replace("&lt;/link-float&gt;", "</link-float>");
                                    outContent = outContent.Replace("&lt;link-bmnotes&gt;", "<link-bmnotes>");
                                    outContent = outContent.Replace("&lt;link-bmnotes&gt;", "<link-bmnotes>");
                                    outContent = outContent.Replace("&lt;link-bmnotes&gt;", "<link-bmnotes>");
                                    outContent = outContent.Replace("&lt;/link-bmnotes&gt;", "</link-bmnotes>");
                                    outContent = outContent.Replace("&lt;link-table&gt;", "<link-table>");
                                    outContent = outContent.Replace("&lt;/link-table&gt;", "</link-table>");
                                }
                            }
                            catch { }
                        }
                    }
                }
            }
            return outContent;
        }

        private void GetSectionNumbers()
        {
            List<XElement> lbmnotes = this._doc.XPathSelectElements("//body//sec[@id]").ToList();
            foreach (XElement note in lbmnotes)
            {//07032025 Karups Modified
                string id = note.Attribute("id").Value;
                XElement xhead = note.Descendants("head").FirstOrDefault();
                if (xhead != null && xhead.Parent.Name.LocalName == "sec") this._objects.Add(new LinkableObject("Sec", xhead.Value, id, 1, note, this._lang));
                XElement xlabel = note.Descendants("label").FirstOrDefault();
                if (xlabel != null && xlabel.Parent.Name.LocalName=="sec") this._objects.Add(new LinkableObject("Sec", xlabel.Value, id, 1, note, this._lang));
            }
        }

        private void GetFloats()
        {
            List<XElement> listBoxElements = this._doc.XPathSelectElements("//boxed-text[@id]").ToList();
            List<XElement> listSchElements = this._doc.XPathSelectElements("//scheme[@id]").ToList();
            List<XElement> listTabElements = this._doc.XPathSelectElements("//table-wrap[@id]").ToList();
            List<XElement> listElements = this._doc.XPathSelectElements("//fig[@id]").ToList();
            List<XElement> listequ = this._doc.XPathSelectElements("//disp-formula[@id]").ToList();
            foreach (XElement xTabEle in listTabElements)
            {
                string sId = xTabEle.Attribute("id").Value ?? string.Empty;
                XElement xLabel = xTabEle.Descendants("label")?.FirstOrDefault();
                if(xLabel!=null)
                {
                    string templabval = Regex.Replace(xLabel.Value, @"(Tab|Fig|Sch|Eq(n)?|Box)(\.)?(le|ure|eme|uation)?(s)?(\s*)(\.)?(\s*)", "", RegexOptions.IgnoreCase);
                    this._objects.Add(new LinkableObject("table", templabval, sId, 1, xTabEle, this._lang));
                }

            }
            foreach (XElement xeqnEle in listSchElements)
            {
                string sId = xeqnEle.Attribute("id").Value ?? string.Empty;
                XElement xLabel = xeqnEle.Descendants("label")?.FirstOrDefault();
                if (xLabel != null)
                {
                    string templabval = Regex.Replace(xLabel.Value, @"(Tab|Fig|Sch|Eq(n)?|Box)(\.)?(le|ure|eme|uation)?(s)?(\s*)(\.)?(\s*)", "", RegexOptions.IgnoreCase);
                    this._objects.Add(new LinkableObject("scheme", templabval, sId, 1, xeqnEle, this._lang));
                }

            }
            foreach (XElement xEle in listElements)
            {
                string sId = xEle.Attribute("id").Value ?? string.Empty;
                XElement xLabel = xEle.Descendants("label")?.FirstOrDefault();
                if (xLabel != null)
                {
                    string templabval = Regex.Replace(xLabel.Value, @"(Tab|Fig|Sch|Eq(n)?|Box)(\.)?(le|ure|eme|uation)?(s)?(\s*)(\.)?(\s*)", "", RegexOptions.IgnoreCase);
                    this._objects.Add(new LinkableObject("Fig", templabval, sId, 1, xEle, this._lang));
                }

            }
            foreach (XElement Equxele in listequ)
            {
                string sId = Equxele.Attribute("id").Value ?? string.Empty;
                XElement xLabel = Equxele.Descendants("label")?.FirstOrDefault();
                if (xLabel != null)
                {
                    string templabval = Regex.Replace(xLabel.Value, @"(Tab|Fig|Sch|Eq(n)?|Box)(\.)?(le|ure|eme|uation)?(s)?(\s*)(\.)?(\s*)", "", RegexOptions.IgnoreCase);
                    this._objects.Add(new LinkableObject("eq.", templabval, sId, 1, Equxele, this._lang));
                }
            }
            foreach (XElement Boxxele in listBoxElements)
            {
                string sId = Boxxele.Attribute("id").Value ?? string.Empty;
                XElement xLabel = Boxxele.Descendants("label")?.FirstOrDefault();
                if (xLabel != null)
                {
                    string templabval = Regex.Replace(xLabel.Value, @"(Tab|Fig|Sch|Eq(n)?|Box)(\.)?(le|ure|eme|uation)?(s)?(\s*)(\.)?(\s*)", "", RegexOptions.IgnoreCase);
                    this._objects.Add(new LinkableObject("box", templabval, sId, 1, Boxxele, this._lang));
                }
            }
        }
        private void GetTextBox()
        {
            List<XElement> lboxes = this._doc.XPathSelectElements("//boxed-text[@id]").ToList();
            foreach (XElement box in lboxes)
            {
                string id = box.Attribute("id").Value;
                XElement xlabel = box.Descendants("label")?.FirstOrDefault();

                if (xlabel != null) this._objects.Add(new LinkableObject("Box", xlabel.Value, id, 1, box, this._lang));
            }
        }
        public void CrossReferNameDate(List<string> listRanges = null, bool articlewiseCrosslink = false)
        {
            string sCrossLinkMisMatchCitation = "true";// this._pathInfo.ClientPreferences.GetValue("CrossLinkMisMatchCitation", this._bCrossLinkMisMatchCitation.ToString());
            bool.TryParse(sCrossLinkMisMatchCitation, out this._bCrossLinkMisMatchCitation);

            string sUseEtalEquivalent = "true";// this._pathInfo.ClientPreferences.GetValue("UseEtalEquivalent", this._bUseEtalEquivalent.ToString());
            bool.TryParse(sUseEtalEquivalent, out this._bUseEtalEquivalent);

            string sUpdateSemicolonWithComma = "true";// this._pathInfo.ClientPreferences.GetValue("UpdateSemicolonWithComma", this._bUpdateSemicolonWithComma.ToString());
            bool.TryParse(sUpdateSemicolonWithComma, out this._bUpdateSemicolonWithComma);
            bool bAuthorExactMatch = false;
            //string sbAuthorExactMatch = this._pathInfo.ClientPreferences.GetValue("CL_CitationAuthorNameExactMatchwithRefAuthor", this._bUpdateSemicolonWithComma.ToString());
            //bool.TryParse(sbAuthorExactMatch, out bAuthorExactMatch);

            #region spirit 57314
            bool bNameDateLinkForReferenceListAuthors = false;
            //string sNameDateLinkForReferenceListAuthors = this._pathInfo.ClientPreferences.GetValue("NameDateLinkForReferenceListAuthors");
            //bool.TryParse(sNameDateLinkForReferenceListAuthors, out bNameDateLinkForReferenceListAuthors);
            #endregion
            bool bCitationYearwithPage = false;// 102194
            //string sCitationYearwithPage = this._pathInfo.ClientPreferences.GetValue("CitationYearwithPage", bCitationYearwithPage.ToString());
            //bool.TryParse(sCitationYearwithPage, out bCitationYearwithPage);
            string sEtalFormat = "";//  this._pathInfo.ClientPreferences.GetValue("EtalFormats", string.Empty);//107836
            bool bSkipsingleAuthorWithyear = false;// this._pathInfo.Client == "Elsevier_SaT_Journals";//170275
            string sSkipsingleAuthorWithyear = "false";// this._pathInfo.ClientPreferences.GetValue("SkipsingleAuthorWithyear", bSkipsingleAuthorWithyear.ToString());
            bool.TryParse(sSkipsingleAuthorWithyear, out bSkipsingleAuthorWithyear);
            #region Spirit #:75363
            bool bNameAndDateLinkInAsInManuscript = false;
            //string sNameAndDateLinkInAsInManuscript = this._pathInfo.ClientPreferences.GetValue("NameAndDateLinkInAsInManuscript");
            //bool.TryParse(sNameAndDateLinkInAsInManuscript, out bNameAndDateLinkInAsInManuscript);
            //if (this._lang == "de" && this._pathInfo.ClientCode == 121 && Regex.IsMatch(this._fileInfo.RefStyle, "^(AS SUBMITTED|NON-STANDARD|NON STANDARD|NONSTANDARD|ASINMANUSCRIPT)$", RegexOptions.IgnoreCase)) bNameAndDateLinkInAsInManuscript = true;
            if (bNameAndDateLinkInAsInManuscript)
            {
                this.CheckDistinctYear(ref skipIDsList); //Spirit #:75363
            }
            #endregion


            
                
                //this._objects = this._objects.OrderByDescending(r => r.Prefix.Length).ToList();//38781

                for (int round = 1; round <= 3; round++)
                {
                    int l = 0, u = this._objects.Count - 1;

                    while (l <= u)
                    {
                        string tName = this._objects[l].Prefix, tYear1 = String.Empty, tYear2 = String.Empty, tfPage1 = String.Empty, tfPage2 = String.Empty;
                        // string allYear = string.Empty, tYear3=string.Empty;
                        string tYear3 = String.Empty;//Redmine: 116805
                        bool proceed = true;

                        List<string> years = new List<string>();
                        years.Add(this._objects[l].Number);

                        int i = l + 1;
                        while (i <= u)
                        {
                            if (string.Compare(tName, this._objects[i].Prefix, true) != 0) break;
                            years.Add(this._objects[i].Number);
                            i++;
                        }

                        switch (round)
                        {
                            case 1: if (tName.Contains("&") || !tName.Contains(" ")) proceed = false; break;
                            case 2: if (!tName.Contains("&")) proceed = false; break;
                            case 3: if (tName.Contains(" ")) proceed = false; break;
                        }

                        if (proceed)
                        {
                           // fps.Increment(tName.Replace(" & ", " and "));

                            for (int j = 0; j < years.Count; j++)
                            {
                                string year = years[j];

                                if (j != 0)
                                {
                                    if (year.Length > 4)
                                    {
                                        if (year.Substring(4, 1) == "a")
                                        {
                                            tYear1 += string.Format(@"([;,]?[ ]?{0}|)", WordtoXmlconversion.RegularExpressions.BuildRegularExpression(year, false));
                                            tYear2 += string.Format(@"([;,]?[ ]?\[{0}\]|)", WordtoXmlconversion.RegularExpressions.BuildRegularExpression(year, false));
                                        }
                                        else
                                        {
                                            if (Regex.IsMatch(year, @"^(in press\-[a-z])$", RegexOptions.IgnoreCase))
                                            {
                                                tYear1 += string.Format(@"([;,]?[ ]?{0}|[;,\-]?[ ]?{1}|)", WordtoXmlconversion.RegularExpressions.BuildRegularExpression(year, false), WordtoXmlconversion.RegularExpressions.BuildRegularExpression(year.Substring(9)));
                                                tYear2 += string.Format(@"([;,]?[ ]?\[{0}\]|[;,\-]?[ ]?\[{1}\]|)", WordtoXmlconversion.RegularExpressions.BuildRegularExpression(year, false),WordtoXmlconversion.RegularExpressions.BuildRegularExpression(year.Substring(9)));
                                            }
                                            else if (Regex.IsMatch(year, @"^(undated\-[a-z])$", RegexOptions.IgnoreCase)) // 37549 added to crosslink "undated-a" and "undated a"
                                            {
                                                Match mat = Regex.Match(year, @"^((undated)\-([a-z]))$", RegexOptions.IgnoreCase);

                                                if (mat.Success)
                                                {
                                                    tYear1 += string.Format(@"([;,]?[ ]?({0}[\s\-]{1})|[;,\-]?[ ]?{1}|)", mat.Groups[2].Value, mat.Groups[3].Value);
                                                    tYear2 += string.Format(@"([;,]?[ ]?(\[{0}[\s\-]{1}\])|[;,\-]?[ ]?\[{1}\]|)", mat.Groups[2].Value, mat.Groups[3].Value);
                                                }
                                            }
                                            else
                                            {
                                                tYear1 += string.Format(@"((?:[;,]| &)?[ ]?{0}|(?:[;,]| &)?[ ]?{1}|)", WordtoXmlconversion.RegularExpressions.BuildRegularExpression(year, false), WordtoXmlconversion.RegularExpressions.BuildRegularExpression(year.Substring(4))); //spirit 40967 :: added '&'
                                                tYear2 += string.Format(@"([;,]?[ ]?\[{0}\]|[;,]?[ ]?\[{1}\]|)", WordtoXmlconversion.RegularExpressions.BuildRegularExpression(year, false), WordtoXmlconversion.RegularExpressions.BuildRegularExpression(year.Substring(4)));
                                            }
                                        }
                                    }
                                    else
                                    {
                                        tYear1 += string.Format(@"([;,]?[ ]?{0}|)", WordtoXmlconversion.RegularExpressions.BuildRegularExpression(year, false));
                                        tYear2 += string.Format(@"([;,]?[ ]?\[{0}\]|)", WordtoXmlconversion.RegularExpressions.BuildRegularExpression(year, false));
                                        //allYear += Spice3G.Utilities.RegularExpressions.BuildRegularExpression(year, false) + "|";
                                        //tYear3 += string.Format(@"([;,]?[ ]?{0})", Spice3G.Utilities.RegularExpressions.BuildRegularExpression(year, false));
                                    }
                                }
                                else
                                {
                                    if (Regex.IsMatch(year, @"^(undated\-[a-z])$", RegexOptions.IgnoreCase)) // 37549 added to crosslink "undated-a" and "undated a"
                                    {
                                        Match mat = Regex.Match(year, @"^((undated)\-([a-z]))$", RegexOptions.IgnoreCase);

                                        if (mat.Success)
                                        {
                                            tYear1 = string.Format(@"({0}[\s\-]{1}|)", mat.Groups[2].Value, mat.Groups[3].Value);
                                            tYear2 = string.Format(@"(\[{0}[\s\-]{1}\]|)", mat.Groups[2].Value, mat.Groups[3].Value);
                                        }
                                    }
                                    else
                                    {
                                        tYear1 = string.Format(@"({0}|)",WordtoXmlconversion.RegularExpressions.BuildRegularExpression(year, false));
                                        tYear2 = string.Format(@"(\[{0}\]|)", WordtoXmlconversion.RegularExpressions.BuildRegularExpression(year, false));
                                        //Redmine: 116805 (Match Parentheses year)
                                        tYear3 = string.Format(@"((?:\()+{0}(?:\))+|)", WordtoXmlconversion.RegularExpressions.BuildRegularExpression(year, false));
                                        //allYear += Spice3G.Utilities.RegularExpressions.BuildRegularExpression(year, false) + "|";
                                    }
                                }
                            }

                            tName =WordtoXmlconversion.RegularExpressions.BuildRegularExpression(tName, false);
                            tName = Regex.Replace(tName, @"( & | and | und | et al| u\.)", ",$1");//SPIRIT 32501 - Selva - Updated after feedback received."(und|u.)"
                            tName = Regex.Replace(tName, @",\s*,", ",");
                            tName = Regex.Replace(tName, @"(,|\\\.)", "[$1]?");
                            tName = Regex.Replace(tName, @"\b(et al\[\\\.\]\?)", @"$1[\;]?");//#52409 et al end with .;(joshi et al.; (2003))//204949
                            tName = Regex.Replace(tName, @"( & | and | und | u\.)", @" (?:[&uand\.]{1,3} )?");//SPIRIT 32501 - Selva - Updated after feedback received."(und|u.)"
                                                                                                              //tName = Regex.Replace(tName, @"\b(et al)(\\\.)", "$1[$2]?");
                                                                                                              //tName = Regex.Replace(tName, @"\b(et al)", "(?:et al|and coworkers?|& coworkers?|and colleagues?|& colleagues?)");
                                                                                                              //tName = Regex.Replace(tName, @"\b(et al)", @"(?:[ea](?:tt?|l)[\.]?[ \u00A0]+a[lt][i]*|(?:&|and) coworkers?|(?:&|and) colleagues?)", RegexOptions.IgnoreCase);
                                                                                                              //tName = Regex.Replace(tName, @"\b(et al)", @"(?:(?:[ea](?:tt?|l)[\.]?[ \u00A0]+a[lt]|(?:&|and) coworkers?|(?:&|and) colleagues?)|(?:u[\.][ \u00A0\u2009]*a[\.]))", RegexOptions.IgnoreCase); //spirit 28413 //|(?:u[\.][ \u00A0\u2009]*a[\.]) added for 36393
                            if (bSkipsingleAuthorWithyear) //170275
                            {
                                tName = Regex.Replace(tName, @"\b(et al)", @"(?:(?:[ea](?:tt?|l)[\.]?[ \u00A0]+a[lt]|(?:&|and) coworkers?|(?:&|and) colleagues?)|(?:u[\.][ \u00A0\u2009]*a[\.]))", RegexOptions.IgnoreCase); //spirit 	68984 
                            }
                            else
                            {
                                tName = Regex.Replace(tName, @"\b(et al)", @"(?:(?:[ea](?:tt?|l)[\.]?[ \u00A0]+a[lt]|(?:&|and) coworkers?|(?:&|and) colleagues?)|(?:u[\.][ \u00A0\u2009]*a[\.])?)", RegexOptions.IgnoreCase); //spirit 	68984 
                            }
                            tName = Regex.Replace(tName, @"^(anonymous|anon)\b", @"(?:Anonymous|Anon)", RegexOptions.IgnoreCase);

                            List<string> pat = new List<string>();
                            if (bCitationYearwithPage) //102194
                            {
                                //pat.Add(@"\b" + tName + @"[\u0027\u2019]?[s]?[,;\.:]?[ ]+" + tYear1 + @"[:,][ ]?([p]{1,2}\.)?[ ]?\d+([\u002D\u2013]{1,2}\d+)?\b");
                                pat.Add(@"\b" + tName + @"[\u0027\u2019]?[s]?[,;\.:]?[ ]+" + tYear1 + @"[:,][ ]?\d+[\u002D\u2013]{1,2}\d+\b");// 2000:10-19
                                pat.Add(@"\b" + tName + @"[\u0027\u2019]?[s]?[,;\.:]?[ ]+" + tYear1 + @"[:,][ ]?\d+\b");//2000:10; 2000: 19
                                pat.Add(@"\b" + tName + @"[\u0027\u2019]?[s]?[,;\.:]?[ ]+" + tYear1 + @"[:,][ ]?[p]{1,2}\.[ ]?\d+[\u002D\u2013]{1,2}\d+\b");// 2000, pp. 10--19
                                pat.Add(@"\b" + tName + @"[\u0027\u2019]?[s]?[,;\.:]?[ ]+" + tYear1 + @"[:,][ ]?[p]{1,2}\.[ ]?\d+\b"); //2000, p. 10;
                            }
                            if (!string.IsNullOrEmpty(sEtalFormat))
                            {
                                pat.Add(@"\b" + tName + @"[\u0027\u2019]?[s]?[\.]?[,]?[ ]+\(" + tYear1 + @"\)");
                                pat.Add(@"\b" + tName + @"[\u0027\u2019]?[s]?[\.]?[,]?[ ]+" + tYear1);
                            }//107836
                            if (bAuthorExactMatch)
                            {
                                pat.Add(@"\b" + tName + @"[\u0027\u2019]?[ ]*\(\[" + tYear1 + @"\][^\)]*?\)");
                                pat.Add(@"\b" + tName + @"[\u0027\u2019]?[ ]*\(" + tYear2 + @"[^\)]*?\)");
                                pat.Add(@"\b" + tName + @"[\u0027\u2019]?[ ]*\(" + tYear1 + @"[^\)]*?\)");
                                pat.Add(@"\b" + tName + @"[\u0027\u2019]?[,;\.:]?[ ]+\[" + tYear1 + @"\]");
                                pat.Add(@"\b" + tName + @"[\u0027\u2019]?[,;\.:]?[ ]+" + tYear2);
                            }
                            else
                            {
                                pat.Add(@"\b" + tName + @"[\u0027\u2019]?[s]?[ ]*\(\[" + tYear1 + @"\][^\)]*?\)");
                                pat.Add(@"\b" + tName + @"[\u0027\u2019]?[s]?[ ]*\(" + tYear2 + @"[^\)]*?\)");
                                pat.Add(@"\b" + tName + @"[\u0027\u2019]?[s]?[ ]*\(" + tYear1 + @"[^\)]*?\)");
                                pat.Add(@"\b" + tName + @"[\u0027\u2019]?[s]?[,;\.:]?[ ]+\[" + tYear1 + @"\]");
                                pat.Add(@"\b" + tName + @"[\u0027\u2019]?[s]?[,;\.:]?[ ]+" + tYear2);
                            }
                            //pat.Add(@"\b" + tName + @"[\u0027\u2019]?[s]?[,;\.:]?[ ]*" + tYear2);//spirit 	68984 
                            //pat.Add(@"\b" + tName + @"[\u0027\u2019]?[s]?[,;\.:]?[ ]+" + tYear1 + @"\b");
                            //pat.Add(@"\b" + tName + @"[\u0027\u2019]?[s]?[,;\.:]?[ ]+" + tYear1 + (Regex.IsMatch(tYear1, @"(\w+)$") ? @"\b" : string.Empty)); //spirit 21887  
                            pat.Add(@"\b" + tName + @"[\u0027\u2019]?[s]?[,;\.:]?[ ]+" + tYear1 + (Regex.IsMatch(tYear1, @"(\w+)$") ? @"\b" : string.Empty) + "\\b"); //spirit 49838  
                                                                                                                                                                      //pat.Add(@"\b" + tName + @"[\u0027\u2019]?[s]?[,;\.:]?[ ]*" + tYear1 + (Regex.IsMatch(tYear1, @"(\w+)$") ? @"\b" : string.Empty) + "\\b"); //spirit 	68984 
                                                                                                                                                                      //if (!string.IsNullOrEmpty(allYear) && allYear.Contains("|"))
                                                                                                                                                                      //{ pat.Add(@"\b" + tName + @"[\u0027\u2019]?[s]?[,;\.:]?[ ]+" + "(" + allYear + ")([;,]?[ ]?(" + allYear + @"))\b"); }                            

                            //Redmine: 116805
                            bool bApplyCitationParentheses = true;
                            //string sApplyCitationParentheses = this._pathInfo.ClientPreferences.GetValue("ApplyCitationParentheses", bApplyCitationParentheses.ToString());
                            //bool.TryParse(sApplyCitationParentheses, out bApplyCitationParentheses);
                            if (bApplyCitationParentheses == true && this._pathInfo.Client.ToLower() == "taylorandfrancis")
                            {
                                pat.Add(@"\b" + tName + @"[\u0027\u2019]?[s]?[,;\.:]?[ ]+" + tYear3 + (Regex.IsMatch(tYear3, @"(\w+)$") ? @"\b" : string.Empty));
                            }
                            this.CrossReferNameDate(pat, false, l, null); //updated to link in press-a, in press-b

                            #region spirit 57314
                            if (this._interact && bNameDateLinkForReferenceListAuthors)
                            {
                                List<string> nameList = this._objects[l]._names;
                                if (nameList.Count > 1)
                                {
                                    pat = new List<string>();
                                    for (int acount = 1; acount <= nameList.Count - 1; acount++) // nameList.Count = 5
                                    {
                                        string authorsname = string.Empty;
                                        for (int bcount = 0; bcount <= acount; bcount++)
                                        {
                                            authorsname += nameList[bcount] + ", ";
                                        }

                                        if (!string.IsNullOrWhiteSpace(authorsname))
                                        {
                                            authorsname = Regex.Replace(authorsname, @"(, )$", " et al.");
                                            if (!string.IsNullOrWhiteSpace(authorsname))
                                            {
                                                authorsname = WordtoXmlconversion.RegularExpressions.BuildRegularExpression(authorsname, false);
                                                authorsname = Regex.Replace(authorsname, @"( & | and | und | et al| u\.)", ",$1");
                                                authorsname = Regex.Replace(authorsname, @",\s*,", ",");
                                                authorsname = Regex.Replace(authorsname, @"(,|\\\.)", "[$1]?");
                                                authorsname = Regex.Replace(authorsname, @"\b(et al\[\\\.\]\?)", @"$1[\;]?");
                                                authorsname = Regex.Replace(authorsname, @"( & | and | und | u\.)", @" (?:[&uand\.]{1,3} )?");
                                                authorsname = Regex.Replace(authorsname, @"\b(et al)", @"(?:(?:[ea](?:tt?|l)[\.]?[ \u00A0]+a[lt]|(?:&|and) coworkers?|(?:&|and) colleagues?)|(?:u[\.][ \u00A0\u2009]*a[\.]))", RegexOptions.IgnoreCase);
                                                authorsname = Regex.Replace(authorsname, @"^(anonymous|anon)\b", @"(?:Anonymous|Anon)", RegexOptions.IgnoreCase);

                                                pat.Add(@"\b" + authorsname + @"[\u0027\u2019]?[s]?[ ]*\(\[" + tYear1 + @"\][^\)]*?\)");
                                                pat.Add(@"\b" + authorsname + @"[\u0027\u2019]?[s]?[ ]*\(" + tYear2 + @"[^\)]*?\)");
                                                pat.Add(@"\b" + authorsname + @"[\u0027\u2019]?[s]?[ ]*\(" + tYear1 + @"[^\)]*?\)");
                                                pat.Add(@"\b" + authorsname + @"[\u0027\u2019]?[s]?[,;\.:]?[ ]+\[" + tYear1 + @"\]");
                                                pat.Add(@"\b" + authorsname + @"[\u0027\u2019]?[s]?[,;\.:]?[ ]+" + tYear2);
                                                pat.Add(@"\b" + authorsname + @"[\u0027\u2019]?[s]?[,;\.:]?[ ]+" + tYear1 + (Regex.IsMatch(tYear1, @"(\w+)$") ? @"\b" : string.Empty) + "\\b");

                                            }
                                        }
                                    }

                                    if (pat != null && pat.Count > 0)
                                    {
                                        this.CrossReferNameDate(pat, false, l, null, addInLog: true);
                                    }
                                }
                            }
                            #endregion
                        }

                        l = i;
                    }
                }
            

            if (this._interact && bNameDateLinkForReferenceListAuthors && CrossLinkList.Count > 0) //spirit 57314
            {
                Console.WriteLine("Based on Configuration below text citations are Linked:", 5);
                Console.WriteLine(CrossLinkList.Aggregate((x,y)=> x + " " +y));
                //logFile.WriteLog(this._doc.FullName, "Spice3G_NameDateLinkForReferenceListAuthors", Spice3G.Utilities.Log.LogType.HTML);
            }

            //this.CheckAndRemoveReferenceCitation();
        }
        private void CrossReferNameDate(List<string> patterns, bool fPage, int l, Dictionary<string, string> page, bool addInLog = false) //spirit 57314 addInLog added
        {
            //foreach (Word.Range StoryRange in this._doc.StoryRanges)
            //{
            //    Word.Range story = StoryRange;

            //    do
            //    {
            //        if (!Spice3G.Utilities.Ranges.CanProcessHere(story)) break;

            //        if (!String.IsNullOrWhiteSpace(story.Text))
            //        {
            //            foreach (string pattern in patterns)
            //            {
            //                //commented for spirit ID 58614
            //                //this._doc.Application.ActiveWindow.View.ShowAll = false;   //#44705 
            //                //this._doc.Application.ActiveWindow.View.ShowHiddenText = false;
            //                //end 
            //                Word.Range range = story.Duplicate;
            //                //range.Collapse(Word.WdCollapseDirection.wdCollapseStart);

            //                // 28846
            //                Regex regEx = this._bCrossLinkMisMatchCitation ? new Regex(pattern, RegexOptions.IgnoreCase) : new Regex(pattern);

            //                foreach (Match match in regEx.Matches(story.Text))
            //                {
            //                    if (this._pathInfo.Client == "OUP" && pattern.Contains("coworkers") && !Regex.IsMatch(match.Value, @"\b(et al|coworker|colleague)", RegexOptions.IgnoreCase))
            //                    {
            //                        continue;//87824
            //                    }
            //                    Dictionary<string, string> years = new Dictionary<string, string>();
            //                    bool italize = false;
            //                    for (int j = 1; j < match.Groups.Count; j++)
            //                    {
            //                        if (!string.IsNullOrEmpty(match.Groups[j].Value))
            //                        {
            //                            try
            //                            {
            //                                if (this._objects.Count >= (l + j - 1) && (!years.ContainsKey(this._objects[l + j - 1].ID)))
            //                                {
            //                                    italize = this._objects[l + j - 1].ItalizeName;
            //                                    //years.Add(this._objects[l + j - 1].ID, match.Groups[j].Value.Trim(new char[] { ',', ' ', ';', '.', ':', '&' }));
            //                                    years.Add(this._objects[l + j - 1].ID, Regex.IsMatch(match.Groups[j].Value, @"^((n\.[ad]\.)|(in prep\.))$", RegexOptions.IgnoreCase) ? match.Groups[j].Value.Trim(new char[] { ',', ' ', ';', ':', '&' }) : match.Groups[j].Value.Trim(new char[] { ',', ' ', ';', '.', ':', '&' })); //spirit 45156 '.' removed Ex: n.d.  //spirit 48908 in prep\. added
            //                                }
            //                            }
            //                            catch (Exception ex)
            //                            {

            //                            }
            //                        }
            //                    }
            //                    if (years.Count > 0)
            //                    {
            //                        #region To be added in function later
            //                        string find = match.Value;
            //                        if (find.Length > 200)
            //                        { find = find.Substring(0, 200); }
            //                        #endregion


            //                        range.Find.Text = find; // spirit 48418
            //                        range.Find.MatchCase = true; // spirit 48418

            //                        if (range.Find.Execute2007(Wrap: Word.WdFindWrap.wdFindStop, Replace: Word.WdReplace.wdReplaceNone)) // spirit 48418
            //                        //Word.Range fRange = Spice3G.Utilities.Ranges.GetTextRange(range.Duplicate, match);
            //                        //if(fRange != null)
            //                        {
            //                            #region 15310 :: Author contains hyperlink not linked
            //                            if (range.ContentControls.Count == 0 && range.Hyperlinks.Count > 0) // spirit 48418
            //                            //if (fRange.ContentControls.Count == 0 && fRange.Hyperlinks.Count > 0) // spirit 48418
            //                            {
            //                                bool can = true;
            //                                Word.ContentControl parent = range.ParentContentControl;
            //                                //Word.ContentControl parent = fRange.ParentContentControl; // spirit 48418
            //                                if (parent != null && parent.Tag == "link-bib") can = false;
            //                                if (can)
            //                                {
            //                                    try
            //                                    {
            //                                        foreach (Word.Hyperlink link in range.Hyperlinks.OfType<Word.Hyperlink>().Reverse())
            //                                        //foreach (Word.Hyperlink link in fRange.Hyperlinks.OfType<Word.Hyperlink>().Reverse()) // spirit 48418
            //                                        {
            //                                            if (!string.IsNullOrWhiteSpace(link.Name))
            //                                            {
            //                                                if (Regex.IsMatch(link.Name, @"^(B\d+)$")) can = false;
            //                                            }

            //                                            if (can)
            //                                            {
            //                                                link.Delete();
            //                                            }
            //                                        }
            //                                    }
            //                                    catch { }
            //                                }
            //                            }
            //                            #endregion

            //                            switch (this._ranges.CanDoItHere(range, false, removeFromExistingSkip: new List<string> { "quote", "inline-quotes" }, skipIndexField: true))
            //                            //switch (this._ranges.CanDoItHere(fRange, false, removeFromExistingSkip: new List<string> { "quote", "inline-quotes" }, skipIndexField: true)) // spirit 48418
            //                            {
            //                                case Spice3G.Results.Yes:
            //                                    if (addInLog) //spirit 57314
            //                                    {
            //                                        CrossLinkList.Add(match.Value);
            //                                    }

            //                                    #region Spirit #:75363
            //                                    bool canLink = true;
            //                                    if (skipIDsList.Count > 0 && years.Count > 0)
            //                                    {
            //                                        foreach (string ids in years.Keys)
            //                                        {
            //                                            if (skipIDsList.Contains(ids))
            //                                            {
            //                                                List<string> refData = new List<string>();
            //                                                if (refLists.TryGetValue(ids, out refData))
            //                                                {
            //                                                    string Qry1 = string.Format(@"There are more than one reference matching the citation {0}; Please confirm which of the following references the citation should be linked to:{2}{1}", range.Text, string.Join("\r", refData.ToArray()), Environment.NewLine);
            //                                                    if (range.StoryType != Word.WdStoryType.wdMainTextStory)
            //                                                    { Qry1 = Regex.Replace(Qry1, @"(\r\n|\r)", "\v"); }
            //                                                    Spice3G.Forms.Miscellaneous.InserQuery(ref this._pathInfo, range.Duplicate, Qry1, "QUERY", this._interact);
            //                                                    canLink = false;
            //                                                }
            //                                            }
            //                                        }
            //                                    }
            //                                    #endregion
            //                                    #region OUP OBO Citationcitedunder

            //                                    if (range.ParentContentControl != null && range.ParentContentControl.Tag == "CitationCitedUnder")
            //                                    {
            //                                        //S8_B1
            //                                        if (range.ParentContentControl.Range.Hyperlinks.Count == 0) canLink = false;
            //                                        Word.Hyperlink fhyp = range.ParentContentControl.Range.Hyperlinks.Cast<Word.Hyperlink>().Where(x => Regex.IsMatch(x.Name, @"^S[0-9]+"))?.FirstOrDefault();
            //                                        if (fhyp == null || !Regex.IsMatch(years.FirstOrDefault().Key, fhyp.Name + "_")) canLink = false;
            //                                    }
            //                                    #endregion
            //                                    #region OUP Skip Ref Range //157804
            //                                    if (_pathInfo.Client == "OUP")
            //                                    {
            //                                        List<string> listSkipParaStyle = new List<string>() { "BIP", "REF", "REF:JART", "REF:BK", "REF:ART", "REF:ARC", "REF:PER", "REF:LINK", "REF:BKCH", "REF:CONF", "REF:WORK" };
            //                                        if (listSkipParaStyle.Count > 0 && listSkipParaStyle.Exists(M => M == ((Word.Style)range.Paragraphs[1].get_Style()).NameLocal)) canLink = false;
            //                                    }
            //                                    #endregion
            //                                    if (canLink) this.LinkObjects(match, range.Duplicate, years, italizeText: italize);
            //                                    break;
            //                                //case Spice3G.Results.Yes: this.LinkObjects(match, fRange.Duplicate, years, italizeText: italize); break; // spirit 48418
            //                                case Spice3G.Results.Cancel: return;
            //                            }

            //                            range.Collapse(Word.WdCollapseDirection.wdCollapseEnd);
            //                            //range.Start = fRange.End; // spirit 48418
            //                        }
            //                    }
            //                }
            //            }
            //        }

            //        story = story.NextStoryRange;
            //    }
            //    while (story != null);
            //}

            patterns.Clear();
        }

        public void CheckDistinctYear(ref List<string> idList)
        {
            Dictionary<string, List<string>> checkRef = new Dictionary<string, List<string>>();
            Dictionary<string, string> refs = new Dictionary<string, string>();
            try
            {
                foreach (LinkableObject c0 in this._objects)
                {
                    if (!refs.ContainsKey(c0.ID)) refs.Add(c0.ID, c0.Control.Value);
                }
                int LL = 0, UL = this._objects.Count - 1;
                int l = LL;

                l = LL;
                while (l < UL)
                {
                    int i = l + 1;
                    LinkableObject c1 = this._objects[l];

                    while (i <= UL)
                    {
                        LinkableObject c2 = this._objects[i];

                        if (string.Compare(c1._prefix, c2._prefix, true) != 0) { i++; continue; }
                        if (string.Compare(c1._number, c2._number, true) != 0) { i++; continue; }

                        if ((c1._number.Length >= 4) && (c2._number.Length >= 4))
                        {
                            if (!checkRef.ContainsKey(c1.ID)) checkRef.Add(c1.ID, new List<string>());
                            if (!checkRef[c1.ID].Contains(c1.ID)) checkRef[c1.ID].Add(c1.ID);
                            if (!checkRef[c1.ID].Contains(c2.ID)) checkRef[c1.ID].Add(c2.ID);
                            if (!idList.Contains(c1.ID)) idList.Add(c1.ID);
                            if (!idList.Contains(c2.ID)) idList.Add(c2.ID);
                        }
                        i++;
                    }
                    l++;
                }
                foreach (KeyValuePair<string, List<string>> kvp in checkRef)
                {
                    if (!refLists.ContainsKey(kvp.Key)) { refLists.Add(kvp.Key, new List<string>()); }
                    foreach (string R1 in kvp.Value)
                    {
                        string S1 = string.Empty;
                        if (refs.TryGetValue(R1, out S1))
                        { refLists[kvp.Key].Add(S1); }
                    }
                }
            }
            catch (Exception Ex)
            {
                Console.WriteLine("CheckDistinctYear:" + Ex.Message);
            }
        }
        public void SetBibliographyNameDate(bool all = false, bool updateYear = true, bool updateYearSuffixInReference = false, bool isChangeNumbertoName = false)
        {
            bool includeFamilyName = false, includeLowerCasePrefix = false, distinct = false;

            if (this._linkExternal) //29771
            {
                ReferenceCitationUtility.CitationFormatKey(this.ExternalNameDate, ref distinct, ref includeFamilyName, ref includeLowerCasePrefix);
            }
            else if (this._IsClientReferences)
            {
                ReferenceCitationUtility.CitationFormatKey(this.ExternalNameDate, ref distinct, ref includeFamilyName, ref includeLowerCasePrefix);
            }
            else
            {
                ReferenceCitationUtility.CitationFormatKey(this.CitationFormat, ref distinct, ref includeFamilyName, ref includeLowerCasePrefix);
            }

            int min = 1, max = distinct ? 5 : 2;
            #region OUP ORE APA sorting
            bool bAPA7Edition = false;
            bool byearND = false;
            if (_pathInfo.Client.ToUpper() == "OUP" && _pathInfo.DTD.ToUpper() == "ORE_OXENCYCLML")
            {
                bAPA7Edition = true; byearND = true;
            }
            #endregion 

            LinkableObject.SetNameYear(ref this._objects, min, max, distinct, includeFamilyName, !includeLowerCasePrefix, all, updateYear, this._doc, ref this._pathInfo,  updateYearSuffixInReference, BibliographyStyle: this.CitationFormat, APA7Edition: bAPA7Edition, bYearND: byearND);

            if (isChangeNumbertoName)
            {
                WordtoXmlconversion.XML_Modules xmlObject = new WordtoXmlconversion.XML_Modules();
                //this.ChangeClientXML(xmlObject, this._clientRefXML, false);
            }
        }
        public void GetInternallBibliographyNameDate(bool bibUnstruct = false)
        {
            string fName = string.Empty;
            bool bClientJsonXML = false;
            string sTempPath = Path.Combine(Path.GetTempPath(), Path.GetTempFileName());
            XDocument xDocument = this._doc;
            xDocument.Save(sTempPath);
            fName = sTempPath;
           WordtoXmlconversion.XML_Modules xmlObject = new WordtoXmlconversion.XML_Modules();
            
           
            List<string> listFiles = new List<string>();
            if (!string.IsNullOrEmpty(fName)) listFiles.Add(fName);

            if (this._extFiles == null)
            {
                //if ((this._IsClientReferences || (this._pathInfo.Client == "Wiley_Journals_Conversion" && this._fileInfo.IsHeadTailXML)) && listFiles.Count > 0)
                //{ this._extFiles = listFiles.ToArray(); }
                //else { this._extFiles = this.GetFiles(false); }
                this._extFiles = listFiles.ToArray();
            }

            if (this._extFiles == null || this._extFiles.Length != 1) return;

            if (this._IsClientReferences)
            {
                if (!String.IsNullOrWhiteSpace(this._dtd))
                {
                    WordtoXmlconversion.XML_Modules xmlDoc = new WordtoXmlconversion.XML_Modules();
                   
                    switch (this._dtd)
                    {
                        case "BOOK540":
                        case "BOOK550":
                        case "BOOK560":
                        case "ART540":
                        case "ART550":
                        case "ART560":
                            this.GetExternalBibliographyNameDate(xmlDoc, this._extFiles, "//ce:bibliography//ce:bib-reference[@id] | //ce:further-reading//ce:bib-reference[@id]", "id", "//ce:doi", String.Empty, "id", bibUnstruct, format: "{0}_");
                            break;
                        default:
                            this.GetExternalBibliographyNameDate(xmlDoc, this._extFiles, "//ref-list//ref[@id]", "id", String.Empty, "//ref-list[@id]", "id", bibUnstruct, format: "{0}_");
                            break;
                    }
                }
            }           
            else
            {

                if (!String.IsNullOrWhiteSpace(this._dtd))
                {
                    WordtoXmlconversion.XML_Modules xmlDoc = new WordtoXmlconversion.XML_Modules();
                    
                    switch (this._dtd)
                    {
                        case "DocBook_5":
                        case "DocBook_5.0":
                            this.GetExternalBibliographyNameDate(xmlDoc, this._extFiles, "//bibliography//biblioentry[@xml:id] | //docbook:bibliography//docbook:biblioentry[@xml:id]", xmlDoc._xml + "id", String.Empty, "//bibliography[@xml:id] | //docbook:bibliography[@xml:id]", xmlDoc._xml + "id", bibUnstruct); //spirit 43609 doocbook: added
                            break;

                        case "A++V2.4":
                            this.GetExternalBibliographyNameDate(xmlDoc, this._extFiles, "//Bibliography//Citation[@ID]", "ID", String.Empty, "//Bibliography[@ID]", "ID", bibUnstruct);
                            break;

                        case "TFB":
                            this.GetExternalBibliographyNameDate(xmlDoc, this._extFiles, "//ref-list//ref[@id]", "id", "//book-id[@pub-id-type='doi']", String.Empty, "id", bibUnstruct, format: "{0}_");
                            break;

                        case "Benjamins_BITS":
                        case "BITS_OASIS_2":
                        case "BITS_BOOK2_1":
                        case "BITS_1.0":
                            this.GetExternalBibliographyNameDate(xmlDoc, this._extFiles, "//ref-list//ref[@id]", "id", "//book-id[@book-id-type='doi']", String.Empty, "id", bibUnstruct, format: "{0}_");
                            break;

                        case "BOOK540":
                        case "BOOK550":
                        case "BOOK560":
                        //204273 :: nithya
                        #region spirit :: 32912 
                        case "ART540":
                        case "ART550":
                        case "ART560":
                            #endregion

                            this.GetExternalBibliographyNameDate(xmlDoc, this._extFiles, "//ce:bibliography//ce:bib-reference[@id] | //ce:further-reading//ce:bib-reference[@id]", "id", "//ce:doi", String.Empty, "id", bibUnstruct, format: "{0}_");
                            break;

                        case "WileyML3G_2.0":
                            this.GetExternalBibliographyNameDate(xmlDoc, this._extFiles, "//wl:bibliography[@style='nameDate']//bib[@xml:id]", xmlDoc._xml + "id", string.Empty, "//wl:bibliography[@xml:id and @style='nameDate']", xmlDoc._xml + "id", bibUnstruct, format: "{0}_", WileyXDocument: true);
                            break;

                        case "BITS":
                            //this.GetExternalBibliographyNameDate(xmlDoc, this._extFiles, "//ref-list//ref[@id]", "id", "//book-part-id[@book-part-id-type='doi']", "ref-list", "id", bibUnstruct, format: "{0}_");
                            this.GetExternalBibliographyNameDate(xmlDoc, this._extFiles, "//ref-list//ref[@id]", "id", String.Empty, "//ref-list[@id]", "id", bibUnstruct, format: "{0}_");
                            break;

                        case "JATS_SAE": //spirit 51040
                            this.GetExternalBibliographyNameDate(xmlDoc, this._extFiles, "//ref-list//ref[@id]", "id", String.Empty, "//ref-list[@id]", "id", bibUnstruct, format: "{0}_");
                            break;

                        default: throw new Exception("Yet to implement!");
                    }
                }
            }
        }

        private void GetExternalBibliographyNameDate(WordtoXmlconversion.XML_Modules xmlDoc, string[] files, string xPath, XName idAttrib, string doiPath, string rootPath, XName rootAttr, bool bibUnstruct, string format = "{0}", bool WileyXDocument = false)
        {
            WordtoXmlconversion.XML_Modules xml = new WordtoXmlconversion.XML_Modules();
            List<string> ebf = new List<string>();
            List<string> xmlGuid = new List<string>();
            List<string> bibsGuid = new List<string>();

            foreach (string file in files)
            {
                FileInfo fi = new FileInfo(file);

                if (fi.Exists)
                {
                    XmlDocument xmlDocument = xml.ReadXmlToXmlDocument(fi.FullName, ref this._pathInfo, ref this._dtd, out this._nsm, preserveSpace: this._IsClientReferences);
                    //XDocument xDoc = XDocument.Parse(xmlDocument.OuterXml);
                    XDocument xDoc = null;
                    if (!WileyXDocument)
                    {
                        xDoc = XDocument.Parse(xmlDocument.OuterXml, LoadOptions.PreserveWhitespace);
                    }
                    else
                    {
                        xDoc = xmlDoc.ReadXmlToXDocument(fi.FullName, ref this._pathInfo, ref this._dtd, out this._nsm);
                    }
                    //XDocument xDoc = xmlDoc.ReadXmlToXDocument(fi.FullName, ref this._pathInfo, ref this._dtd, out this._nsm);
                    string prefix = this.GetPrefixID(xDoc, doiPath, rootPath, rootAttr, format);
                    if (!string.IsNullOrWhiteSpace(prefix))
                    {
                        if (bibUnstruct)
                        {
                            this.GetBibUnstructuredNames(xDoc, xPath, idAttrib, prefix);
                        }
                        else
                        {
                            this.GetNames(xDoc, xPath, idAttrib, prefix, file: file);
                        }
                    }
                    else if (this._IsClientReferences)
                    { this.GetNames(xDoc, xPath, idAttrib, prefix, file: file); }
                    //else if (this._pathInfo.Client == "Wiley_Journals_Conversion" && this._fileInfo.IsHeadTailXML)
                    //{ this.GetNamesWiley(xDoc, xPath, xmlDoc._xml + "id", string.Empty); }

                    string bibFile = Path.Combine(Path.GetDirectoryName(file), Path.GetFileName(file).Replace(".xml", ".bibs"));
                    if (!File.Exists(bibFile))
                    {
                        throw new FileNotFoundException(string.Format("{0} - File not found!", bibFile));
                    }
                    else
                    {
                        //xmlGuid.Add(XedUtilities.Miscellaneous.Cryptography.GetMD5HashFromFile(file));
                        //bibsGuid.Add(XedUtilities.Miscellaneous.Cryptography.GetMD5HashFromFile(bibFile));
                        
                    }
                    ebf.Add(fi.Name);
                }
            }

            //if (!this._IsClientReferences)
            //{
            //    string docBibsGIUD = Spice3G.Utilities.Miscellaneous.GetDocVar(ref this._doc, "GUID.BIBS");
            //    if (!string.IsNullOrEmpty(docBibsGIUD))
            //    {
            //        if (bibsGuid.Count == 0 || docBibsGIUD != string.Join("|", bibsGuid))
            //        {
            //            throw new Exception("Invalid external file");
            //        }
            //    }
            //    else if (bibsGuid.Count > 0)
            //    {
            //        Spice3G.Utilities.Miscellaneous.SetDocVar(ref this._doc, "GUID.BIBS", string.Join("|", bibsGuid));
            //    }

            //    string docXmlGIUD = Spice3G.Utilities.Miscellaneous.GetDocVar(ref this._doc, "GUID.XML");
            //    if (!string.IsNullOrEmpty(docXmlGIUD))
            //    {
            //        if (xmlGuid.Count == 0 || docXmlGIUD != string.Join("|", xmlGuid))
            //        {
            //            throw new Exception("Invalid external file");
            //        }
            //    }
            //    else if (xmlGuid.Count > 0)
            //    {
            //        //Spice3G.Utilities.Miscellaneous.SetDocVar(ref this._doc, "GUID.XML", string.Join("|", xmlGuid));
            //    }
            //}
            //if (ebf.Count > 0)
            //{
            //    //Spice3G.Utilities.Miscellaneous.SetDocVar(ref this._doc, "ExternalBibliographyFile", string.Join("|", ebf));
            //}

        }

        public void GetNames(XDocument xDoc, string xPath, XName idAttrib, string prefix, string prevId = null, bool truncateYear = false, string file = null)
        {
            if (file != null)
            {
                List<LinkableObject> obj = WordtoXmlconversion.Strings.DeSerializationCitation(file);
                if (obj != null)
                {
                    this._objects.AddRange(obj);
                    return;
                }
            }

            foreach (XElement E0 in xDoc.XPathSelectElements(xPath, this._nsm))
            {
                string id = String.Empty;
                XAttribute att = E0.Attribute(idAttrib);
                if (att != null) id = att.Value;
                if (!string.IsNullOrWhiteSpace(prevId)) id = prevId;

                if (!String.IsNullOrWhiteSpace(id))
                {
                    ////this.GetNames(E0.Elements(), idAttrib, id, prefix, truncateYear);
                    string _eVal = E0.Value; //STAMS::461879
                    XElement S1 = E0.Descendants().FirstOrDefault(x => x.Name.LocalName == "source-text");
                    if (S1 != null) { _eVal = S1.Value; }
                    if (!this.GetNames(E0.Elements(), idAttrib, id, prefix, truncateYear))
                    {
                        LinkableObject _obj = this._objects.FirstOrDefault(r => r.ID == id);
                        if (_obj == null) { throw new Exception("Author/year information missing!\n" + _eVal); }
                    }
                }
            }
        }

        public void GetNames(IEnumerable<XElement> Elements, XName idAttrib, bool truncateYear = false, List<WordtoXmlconversion.LinkableObject> extObjects = null)
        {
            foreach (XElement E0 in Elements)
            {
                string id = string.Empty;
                XAttribute att = E0.Attribute(idAttrib);
                if (att != null) id = att.Value;

                WordtoXmlconversion.LinkableObject objects = null;

                if (!string.IsNullOrEmpty(id) && extObjects != null)
                {
                    objects = extObjects.Where(r => Regex.IsMatch(r.ID, string.Format(@"(_{0})$", id))).FirstOrDefault();
                }

                this.GetNames(E0.Elements(), idAttrib, id, string.Empty, truncateYear, objects);
            }
        }

        public bool GetNames(IEnumerable<XElement> Elements, XName idAttrib, string id, string prefix, bool truncateYear, WordtoXmlconversion.LinkableObject objects = null)
        {
            bool structured = false;
            bool _objectInfo = true;  //STAMS::461879
            foreach (XElement element in Elements)
            {
                List<XElement> names = new List<XElement>(); string year = String.Empty, collectNames = string.Empty;
                switch (element.Name.LocalName)
                {
                    case "BibArticle":
                    case "BibIssue":
                    case "BibChapter":
                    case "BibBook":
                    case "bibliomset":
                    case "reference":
                    case "mixed-citation":
                    case "bib-reference":
                        structured = true;
                        string author = String.Empty; bool addMore = true, collab = false, title = false;
                        foreach (XNode node in element.Nodes())
                        {
                            switch (node.NodeType)
                            {
                                case XmlNodeType.Element:
                                    XElement child = node as XElement;
                                    if (collab)
                                    {
                                        if (!Regex.IsMatch(child.Name.LocalName, "^(authors?|editor|string-name|collab|BibAuthorName|BibEditorName|InstitutionalAuthorName|BibInstitutionalEditorName|person-group)$")) addMore = false;

                                    }
                                    switch (child.Name.LocalName)
                                    {
                                        case "person-group":
                                            foreach (XElement E2 in child.Elements())
                                            {
                                                string personName = string.Empty;
                                                XAttribute attrib = child.Attribute("person-group-type");

                                                if (attrib != null) { personName = attrib.Value; }
                                                else { personName = child.Name.LocalName; }

                                                if (author == String.Empty)
                                                {
                                                    author = personName;
                                                }

                                                if (author == personName)
                                                {
                                                    string fnm = String.Empty, suf = String.Empty, snm = String.Empty, par = String.Empty;
                                                    switch (E2.Name.LocalName)
                                                    {
                                                        case "string-name":
                                                        case "name":
                                                        case "author":
                                                            foreach (XElement CE in E2.Elements())
                                                            {
                                                                if (!string.IsNullOrWhiteSpace(CE.Value))
                                                                {
                                                                    switch (CE.Name.LocalName)
                                                                    {
                                                                        case "given-names":
                                                                        case "given-name":
                                                                            fnm = CE.Value.Trim(' ', ',');
                                                                            break;

                                                                        case "surname":
                                                                            snm = CE.Value.Trim(' ', ',');
                                                                            break;
                                                                    }
                                                                }
                                                            }

                                                            break;

                                                        case "collab":
                                                            snm = E2.Value.Trim(' ', ',');
                                                            break;
                                                    }

                                                    if (!String.IsNullOrWhiteSpace(snm)) names.Add(new XElement("name", new XAttribute("fnm", fnm), new XAttribute("suf", suf), new XAttribute("snm", snm), new XAttribute("par", par)));
                                                }
                                                else
                                                {
                                                    addMore = false;
                                                }
                                            }
                                            break;

                                        case "BibAuthorName":
                                        case "BibEditorName":
                                        case "author":
                                        case "editor":
                                        case "string-name":
                                            //case "authors":
                                            if (author == String.Empty)
                                                author = child.Name.LocalName;

                                            if (author == child.Name.LocalName && addMore)
                                            {
                                                string fnm = String.Empty, suf = String.Empty, snm = String.Empty, par = String.Empty;

                                                foreach (XElement CE in child.Elements())
                                                {
                                                    if (!string.IsNullOrWhiteSpace(CE.Value))
                                                    {
                                                        switch (CE.Name.LocalName)
                                                        {
                                                            case "personname":
                                                            case "author":
                                                                {
                                                                    foreach (XElement AN in CE.Elements())
                                                                    {
                                                                        if (!string.IsNullOrWhiteSpace(AN.Value))
                                                                        {
                                                                            switch (AN.Name.LocalName)
                                                                            {
                                                                                case "firstname":
                                                                                case "given-name":
                                                                                case "given-names":
                                                                                    fnm = AN.Value.Trim(' ', ',');
                                                                                    break;

                                                                                case "surname":
                                                                                    snm = AN.Value.Trim(' ', ',');
                                                                                    break;

                                                                                    //case "honorific": break;
                                                                            }
                                                                        }
                                                                    }
                                                                }
                                                                break;

                                                            case "given-names":
                                                            case "given-name":
                                                            case "Initials":
                                                                fnm = CE.Value.Trim(' ', ',');
                                                                break;

                                                            case "surname":
                                                            case "FamilyName":
                                                            case "collaboration":
                                                                snm = CE.Value.Trim(' ', ',');
                                                                break;

                                                            case "Particle":
                                                                par = CE.Value.Trim(' ', ',');
                                                                break;

                                                            case "Prefix":
                                                                suf = CE.Value.Trim(' ', ',');
                                                                break;
                                                        }
                                                    }
                                                }

                                                if (!String.IsNullOrWhiteSpace(snm)) names.Add(new XElement("name", new XAttribute("fnm", fnm), new XAttribute("suf", suf), new XAttribute("snm", snm), new XAttribute("par", par)));
                                            }
                                            else
                                            {
                                                addMore = false;
                                            }
                                            break;

                                        case "contribution":
                                        case "host":
                                            foreach (XElement E2 in child.Elements())
                                            {
                                                switch (E2.Name.LocalName)
                                                {
                                                    case "authors":
                                                        if (author == String.Empty) author = child.Name.LocalName;
                                                        if (author == child.Name.LocalName)
                                                        {
                                                            string fnm = String.Empty, suf = String.Empty, snm = String.Empty, par = String.Empty;

                                                            foreach (XElement CE in E2.Elements())
                                                            {
                                                                if (!string.IsNullOrWhiteSpace(CE.Value))
                                                                {
                                                                    switch (CE.Name.LocalName)
                                                                    {
                                                                        case "personname":
                                                                        case "author":
                                                                            {
                                                                                foreach (XElement AN in CE.Elements())
                                                                                {
                                                                                    if (!string.IsNullOrWhiteSpace(AN.Value))
                                                                                    {
                                                                                        switch (AN.Name.LocalName)
                                                                                        {
                                                                                            case "given-name":
                                                                                                fnm = AN.Value.Trim(' ', ',');
                                                                                                break;

                                                                                            case "surname":
                                                                                                snm = AN.Value.Trim(' ', ',');
                                                                                                break;

                                                                                                //case "honorific": break;
                                                                                        }
                                                                                    }
                                                                                }
                                                                            }
                                                                            break;

                                                                        case "collaboration":
                                                                            if (!string.IsNullOrWhiteSpace(CE.Value))
                                                                            {
                                                                                snm = CE.Value.Trim(' ', ',');
                                                                            }
                                                                            break;
                                                                    }
                                                                }
                                                                if (string.IsNullOrWhiteSpace(CE.Value) && CE.Name.LocalName == "et-al") { names.Add(new XElement("name", new XAttribute("snm", "et al"))); }
                                                                else if (!String.IsNullOrWhiteSpace(snm)) names.Add(new XElement("name", new XAttribute("fnm", fnm), new XAttribute("suf", suf), new XAttribute("snm", snm), new XAttribute("par", par)));
                                                            }
                                                        }
                                                        else
                                                        {
                                                            addMore = false;
                                                        }
                                                        break;

                                                    case "issue":
                                                    case "book":
                                                    case "edited-book":
                                                    case "e-host":
                                                        foreach (XElement E1 in E2.Elements())
                                                        {
                                                            if (E1.Name.LocalName == "date" && string.IsNullOrWhiteSpace(year))
                                                            {
                                                                year = E1.Value;
                                                            }

                                                            if (E1.Name.LocalName == "editors")
                                                            {
                                                                if (author == String.Empty) author = child.Name.LocalName;

                                                                if (author == child.Name.LocalName)
                                                                {
                                                                    foreach (XElement CE1 in E2.Elements())
                                                                    {
                                                                        string fnm = String.Empty, suf = String.Empty, snm = String.Empty, par = String.Empty;
                                                                        if (CE1.Name.LocalName == "date" && string.IsNullOrWhiteSpace(year))
                                                                        {
                                                                            year = CE1.Value;
                                                                        }

                                                                        if (CE1.Name.LocalName != "editors") { continue; }

                                                                        foreach (XElement CE in CE1.Elements())
                                                                        {
                                                                            if (!string.IsNullOrWhiteSpace(CE.Value))
                                                                            {
                                                                                switch (CE.Name.LocalName)
                                                                                {
                                                                                    case "personname":
                                                                                    case "editor":
                                                                                        {
                                                                                            foreach (XElement AN in CE.Elements())
                                                                                            {
                                                                                                if (!string.IsNullOrWhiteSpace(AN.Value))
                                                                                                {
                                                                                                    switch (AN.Name.LocalName)
                                                                                                    {
                                                                                                        case "given-name":
                                                                                                            fnm = AN.Value.Trim(' ', ',');
                                                                                                            break;

                                                                                                        case "surname":
                                                                                                            snm = AN.Value.Trim(' ', ',');
                                                                                                            break;
                                                                                                    }
                                                                                                }
                                                                                            }
                                                                                        }
                                                                                        break;

                                                                                    case "collaboration":
                                                                                        if (!string.IsNullOrWhiteSpace(CE.Value))
                                                                                        {
                                                                                            snm = CE.Value.Trim(' ', ',');
                                                                                        }
                                                                                        break;
                                                                                }
                                                                            }
                                                                            if (string.IsNullOrWhiteSpace(CE.Value) && CE.Name.LocalName == "et-al") { names.Add(new XElement("name", new XAttribute("snm", "et al"))); }
                                                                            else if (!String.IsNullOrWhiteSpace(snm)) names.Add(new XElement("name", new XAttribute("fnm", fnm), new XAttribute("suf", suf), new XAttribute("snm", snm), new XAttribute("par", par)));
                                                                        }
                                                                    }
                                                                }
                                                            }
                                                        }
                                                        break;
                                                }
                                            }
                                            break;


                                        case "collab":
                                        case "InstitutionalAuthorName":
                                        case "BibInstitutionalEditorName":
                                            if (addMore) { names.Add(new XElement("name", new XAttribute("snm", child.Value))); collab = true; }
                                            break;

                                        case "Etal":
                                            if (addMore) names.Add(new XElement("name", new XAttribute("snm", string.IsNullOrWhiteSpace(child.Value) ? "et al" : child.Value)));
                                            addMore = false;
                                            break;

                                        case "journal-title":
                                        case "JournalTitle":
                                        case "book-title":
                                        case "BookTitle":
                                        case "publisher-name":
                                        case "PublisherName":
                                        case "series-title":
                                        case "SeriesTitle":
                                        case "ChapterTitle": //spirit 23712  
                                        case "chapter-title":
                                            if (!collab && string.IsNullOrWhiteSpace(author) && !title)
                                            {
                                                title = true;
                                                names.Add(new XElement("name", new XAttribute("snm", child.Value)));
                                            }
                                            break;

                                        case "date":
                                        case "Year":
                                        case "year":
                                            year = child.Value;
                                            if (truncateYear)
                                            {
                                                Match match = Regex.Match(child.Value, @"\b([\d]{4})[a-z]\b");
                                                if (match.Success)
                                                {
                                                    year = match.Groups[1].Value;
                                                }
                                            }

                                            break;
                                    }
                                    break;

                                case XmlNodeType.Text:
                                    XText text = node as XText;
                                    if (text.Value.Contains("et al") && addMore && names.Count > 0)
                                    {
                                        names.Add(new XElement("name", new XAttribute("snm", "et al")));
                                        addMore = false;
                                    }
                                    else if (String.IsNullOrWhiteSpace(year))
                                    {
                                        Match match = Regex.Match(text.Value, @"\b([\d]{4})[a-z]?\b");
                                        if (match.Success)
                                        {
                                            year = truncateYear ? match.Groups[1].Value : match.Value;
                                        }
                                    }
                                    break;
                            }
                        }
                        if (names.Count > 0)
                        {
                            this._objects.Add(new WordtoXmlconversion.LinkableObject(null, names, null, String.Format("{0}{1}", prefix, id), year, collab, false, this._lang, string.Empty, string.Empty, string.Empty));
                        }
                        else
                        {
                            if (WordtoXmlconversion.Strings.GetNameYear(element.Value, ref names, ref year, ref collectNames, this._nameParser, this._dirInfo, truncateYear: truncateYear))
                            { this._objects.Add(new WordtoXmlconversion.LinkableObject(null, names, null, String.Format("{0}{1}", prefix, id), year, collab, false, this._lang, string.Empty, string.Empty, string.Empty)); }
                        }
                        break;

                    case "BibUnstructured":
                    case "other-ref":
                        if (!structured)
                        {
                            if (!string.IsNullOrWhiteSpace(element.Value) && Regex.IsMatch(element.Value.TrimStart(new char[] { ',', ' ' }), @"^[\s]*[\u2014]")) // spirit 17167
                            {
                                string bibYear = string.Empty;

                                XNode N1 = element.Parent.PreviousNode;
                                while (N1 != null)
                                {
                                    if (N1.NodeType == XmlNodeType.Element)
                                    {
                                        XElement E1 = N1 as XElement;
                                        XElement E2 = E1.Elements("BibUnstructured").FirstOrDefault();
                                        if (E2 != null)
                                        {
                                            if (Regex.IsMatch(E2.Value.TrimStart(new char[] { ',', ' ' }), @"^[\s]*[\u2014]"))
                                            {
                                                N1 = N1.PreviousNode;
                                                continue;
                                            }
                                            if (WordtoXmlconversion.Strings.GetNameYear(E2.Value, ref names, ref year, ref collectNames, this._nameParser, this._dirInfo, truncateYear: truncateYear))
                                            {
                                                List<XElement> bibNames = new List<XElement>();
                                                WordtoXmlconversion.Strings.GetNameYear(element.Value, ref bibNames, ref bibYear, ref collectNames, this._nameParser, this._dirInfo, truncateYear: truncateYear);

                                                if (truncateYear)
                                                {
                                                    Match match = Regex.Match(bibYear, @"\b([\d]{4})[a-z]\b");
                                                    if (match.Success)
                                                    {
                                                        bibYear = match.Groups[1].Value;
                                                    }
                                                }
                                                this._objects.Add(new LinkableObject(null, names, null, String.Format("{0}{1}", prefix, id), bibYear, false, false, this._lang, string.Empty, string.Empty, string.Empty));
                                            }
                                            else if (element.Name.LocalName == "other-ref") { _objectInfo = false; } //STAMS::461879
                                        }
                                        break;
                                    }
                                    N1 = N1.PreviousNode;
                                }
                            }
                            else
                            {
                                if (WordtoXmlconversion.Strings.GetNameYear(element.Value, ref names, ref year, ref collectNames, this._nameParser, this._dirInfo, truncateYear: truncateYear, objects: objects))
                                {
                                    if (truncateYear)
                                    {
                                        Match match = Regex.Match(year, @"\b([\d]{4})[a-z]\b");
                                        if (match.Success)
                                        {
                                            year = match.Groups[1].Value;
                                        }
                                    }
                                    this._objects.Add(new LinkableObject(null, names, null, String.Format("{0}{1}", prefix, id), year, false, false, this._lang, string.Empty, string.Empty, string.Empty));
                                }
                                else if (element.Name.LocalName == "other-ref") { _objectInfo = false; } //STAMS::461879
                            }
                        }
                        break;
                }
            }
            return _objectInfo;
        }


        private string GetPrefixID(XDocument xDoc, string doiPath, string rootPath, XName rootAttr, string format = "{0}")
        {
            if (!String.IsNullOrWhiteSpace(doiPath))
            {
                foreach (XElement E0 in xDoc.XPathSelectElements(doiPath, this._nsm))
                {
                    if (!string.IsNullOrWhiteSpace(E0.Value))
                    {
                        return String.Format(format, E0.Value);
                    }
                    else
                    {
                        return string.Empty;
                    }
                }
            }

            if (!String.IsNullOrWhiteSpace(rootPath))
            {
                foreach (XElement E0 in xDoc.XPathSelectElements(rootPath, this._nsm))
                {
                    if (rootAttr != null)
                    {
                        XAttribute att = E0.Attribute(rootAttr);
                        if (att != null)
                        {
                            return String.Format("{0}_", att.Value);
                        }
                    }
                }
            }
            return string.Empty;
        }
        private void GetBibUnstructuredNames(XDocument xDoc, string xPath, XName idAttrib, string prefix)
        {
            foreach (XElement E0 in xDoc.XPathSelectElements(xPath, this._nsm))
            {
                string id = String.Empty;
                XAttribute att = E0.Attribute(idAttrib);
                if (att != null) id = att.Value;

                if (!String.IsNullOrWhiteSpace(id))
                {
                    foreach (XElement element in E0.Elements())
                    {
                        switch (element.Name.LocalName)
                        {
                            case "BibUnstructured":
                                //this._objects.Add(new LinkableObject(element.Value, element.Value, string.Format("{0}{1}", prefix, id, this._lang)));
                                this._objects.Add(new LinkableObject(element.Value, string.Format("{0}{1}", prefix, id), this._lang)); //spirit 62137
                                break;
                        }
                    }
                }
            }
        }


    }
}
