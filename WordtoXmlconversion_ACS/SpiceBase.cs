using System;
using System.IO;
using System.Text;
using System.Collections.Generic;
using System.Xml.Linq;
using System.Xml.XPath;
using System.Text.RegularExpressions;

using System.Data;
using System.Xml;
using DocumentFormat.OpenXml.ExtendedProperties;


namespace WordtoXmlconversion
{
    public enum ClientType { Common, Springer, Elsevier, NLM, Wiley }

    public enum CompType { None, JournalArticle, BookChapter, BookFrontMatter, BookBackMatter, BookUnit, BookSection, BookPart, MRWArticle, SerialArticle, BookAppendix, BookAcknowledgement, BookLetter } // 	27222 Appendix added //36757 Acknowledgement added //299793 BookLetter added

    public enum Results { Yes, No, Cancel }

    public enum Status { Off = -1, Ideal = 0, On = 1 }

    public enum MoveType { Before, After, Front, Back }

    public enum IntegerConstant { oTrue = -1, oFalse = 0, oMixed = 9999999 }

    public enum VAlign { none, top, center, bottom };

    public class CommonBase
    {
       
        protected bool _interact = true;
        public bool Interact
        {
            set { this._interact = value; }
            get { return this._interact; }
        }
    }

    public class SpiceBase : CommonBase
    {
        public const string _Title = "Spice3G";
       
        public const string _TestServer = "PCHNS-NS03|172.24.182.111";

        public const string _X2W_ID = "X2W";
        public const string _X2W_PREP = "X2WP_";
        public const string _X2W_PRET = "X2WT_";
        public const string _X2W_PREC = "X2WC_";
        public const char _X2W_SEP = '\u005F';
        public const char _X2W_ALT = '\u266F';
        public const string _XTW_PREF = "_XTW";
        public const string _XTW_ID = "S3GID";
        public const string _XTW = "XTW";

        public const string _sbond = "\u25AC"; // \u2500
        public const string _dbond = "\u3013"; // \u2550
        public const string _tbond = "\u2630"; // \u2630
        public const string _ssbond = "\u2212"; // \u2212

        public const bool _skipAbst = false, _skipQuot = true, _skipBibl = true;

      
        public const string _NS2007 = "http://schemas.microsoft.com/office/2006/01/customui";
        public const string _NS2010 = "http://schemas.microsoft.com/office/2009/07/customui";

       
        public const string _dashes = "\\-\u2010\u2011\u2012\u2013\u2014\u2212\u00AD\uFE63\uFF0D"; // spirit id 43517 (\u002D changed to \\-)
        public const string _hyphen = "\u002D";
        public const string _n_dash = "\u2013";
        public const string _minus = "\u2212";
        
        public const string _operator = "\u002B\u003C\u003D\u003E\u007E\u00B1\u00D7\u2190\u2192\u21A6\u21D0\u21D2\u2212\u2213\u223C\u2240\u2243\u2245\u2248\u2249\u224D\u2254\u2255\u2260\u2261\u2262\u2264\u2265\u226A\u226B\u226D\u227A\u227B\u2282\u2283\u2284\u2285\u2286\u2287\u228E\u2291\u2292\u2293\u2294\u2295\u2296\u2297\u2298\u2299";

        public const string _spaces = "\u0020\u00A0\u2002\u2003\u2004\u2005\u2006\u2007\u2008\u2009\u200A\u200B\u202F";

        public const string _particle = "";
        
        public const string _name_pattern = "("+ _particle + @"\s?|)\p{Lu}\p{Ll}+((\'\p{Ll}+)?[\-\s,]*(and\s|&\s)?("+ _particle + @"\s?|)\p{Lu}\'?\p{Ll}+(\'\p{Ll}+)?)*[,\s]+(et al\.?,?)?";

        public const string _active_reference_citation_suffix = "were|was|utilize|suggests?|states|stated|state|shows|showed|show|reveals|revealed|reveal|remarks|remarked|remark|refers|referred|refer|proves|proved|prove|points|pointed|point|mentions|mentioned|mention|is|indicates|indicated|indicate|have|has|had|found|expresses|expressed|express|exposes|exposed|expose|does|do|discusses|discussed|discuss|discloses|disclosed|disclose|did|declares|declared|declare|cites|cited|cite|asserts|asserted|assert|are|affirms|affirmed|affirm";

        public const string _active_reference_citation_prefix = "to|of|in|from|by";

        public const string ArylNames = "C6H5|phenyl|Ph|C6H4Me|tolyl|Tol|C6H4Br|bromophenyl|PhBr|C6H3Cl2|ichlorophenyl|PhCl2|C6H4NO2|nitrophenyl|PhNO2";

        public const string AlkylNames = "CH3|methyl|Me|C2H5|ethyl|Et|C3H7|propyl|Pr|C4H9|butyl|Bu|Ac|Ar|i-Bu|n-Bu|sec-Bu|t-Bu|Bz|Et|Ph|i-Pr|R,R'|acetyl|aryl|butyl|isobutyl|n-butyl|sec-butyl|tert-butyl|benzoyl|phenyl|isopropyl|alkyl|CH3CH2CH2CH2–|CH3CH2CH2−";

        public const string HalideNames = "fluorine|chlorine|bromine|iodine|astatine|tennessine";
        
        public const string _reference_citation_prefix = "pixel";

        public const string _rom = "M{0,4}(?:(?:CM|CD|DC{0,3}|D?C{1,3})(?:XC|XL|L?X{0,3})(?:IX|IV|V?I{0,3})|(?:CM|CD|D?C{0,3})(?:XC|XL|LX{0,3}|L?X{1,3})(?:IX|IV|V?I{0,3})|(?:CM|CD|D?C{0,3})(?:XC|XL|L?X{0,3})(?:IX|IV|VI{0,3}|V?I{1,3}))";

        public const string _num = @"\b(?:([A-Z]|EV)[\.]?|" + _rom + @"\.|)(?:[S]?\d+(?:[\.\-\u2013]\d+)*|" + _rom + @"|\d+[A-Za-z]|[A-Z])\b";

        //public const string _num_simple = @"(?:(?:[a-zA-Z][\.]?|" + _rom + @"\.|[A-Z]{2}|)[S]?\d+(?:[\.\-\u2013](?:[A-Z]?\d+|(?:M{0,4}(?:CM|CD|D?C{0,3})(?:XC|XL|L?X{0,3})(?:IX|IV|V?I{0,3}))))*[a-zA-Z]?(?:[\.\-\u2013]\d+)*|" + _rom + @"|[A-Z])\b";  // deleted initial boundry "\b" for spirit 11324. //spirit::41294 [a-z] added // spirit 41859 [a-zA-Z]?|" to [a-zA-Z]?(?:[\.\-\u2013]\d+)*|" // spirit 43030 roman added [\.\-\u2013]\d+)* to [\.\-\u2013](?:\d+|(?:M{0,4}(?:CM|CD|D?C{0,3})(?:XC|XL|L?X{0,3})(?:IX|IV|V?I{0,3}))))* // spirit 49202 (?:\d+| to (?:[A-Z]?\d+| //spirit 57310 |[A-Z]{2} added
        //public const string _num_simple = @"(?:(?:[a-zA-Z][\.]?|" + _rom + @"\.|[A-Z]{2}|)[S]?(?:\d+|[A-Z])(?:[\.\-\u2013](?:[A-Z]?\d+|(?:M{0,4}(?:CM|CD|D?C{0,3})(?:XC|XL|L?X{0,3})(?:IX|IV|V?I{0,3})))[A-Z]?)*[a-zA-Z]?(?:[\.\-\u2013]\d+)*|" + _rom + @"|[A-Z])\b";  //53133::Lakshmi// SPIRIT 72673 :: Vinothini - [A-Z]? included.        
        public const string _num_simple = @"(?:(?:[a-zA-Z][\.]?|" + _rom + @"\.|[A-Z]{2}|)[S]?(EV)?(?:\d+|[A-Z]|VII|VIII|XIII)(?:[\.\-\u2013](?:[A-Z]?\d+|(EV)?\d+|(?:M{0,4}(?:CM|CD|D?C{0,3})(?:XC|XL|L?X{0,3})(?:IX|IV|V?I{0,3})))[A-Z]?(EV)?)*[a-zA-Z]?(?:[\.\-\u2013]\d+)*|" + _rom + @"|[A-Z]|(EV))\b";  //53133::Lakshmi// SPIRIT 72673 :: Vinothini - [A-Z]? included.        

        //public const string _num_only = @"(?:(?:[A-Z][\.]?|" + _rom + @"\.|)[S]?\d+(?:[\.\-\u2013]\d+)*[a-zA-Z]?)\b";

        public const string _num_only = @"(?:(?:[A-Z][\.]?|" + _rom + @"\.|)[S]?\d+(?:[\.\-\u2013]\d+)*(\()?[a-zA-Z]?(\))?)\b";

        public const string _num_simple_ln = @"(?:(?:[A-Z][\.]?|" + _rom + @"\.|)[S]?\d+(?:[\.\-\u2013]\d+)*[a-zA-Z]?|" + _rom + @"|[A-Z]{1,2})\b"; //35572

        //public const string _year = @"under revision|under review|this volume|(?:in )?this issue|submitted for publication|submitted|in print|in press(?:\-[a-z])?|in preparation|forthcoming|\bn\.d\.";
        //public const string _year = @"\bn\.[ad]\.(?:\-[a-z])?|accepted\b|under revision\b|under review\b|this volume\b|(?:in )?this issue\b|submitted for publication\b|submitted\b|in print\b|in press(?:\-[a-z])?\b|in preparation\b|forthcoming\b|undated(?:\-[a-z])?\b";
        //public const string _year = @"\b(?:n\.[ad]\.|(?:under revision|under review|undated([\.][a-z])?|to appear|(?:in )?this volume|(?:in )?this issue|submitted|submitted for publication|in print|in press|in preparation|forthcoming|accepted|unpublished)\b)(?:\-[a-z]\b)?"; //spirit 46142 undated to undated([\.][a-z])?
        public const string _year = @"\b(?:(n\.[ady]\.)|(o\.j\.)|(?:under revision|under review|review-a|in review(-b)?|undated([\.][a-z])?|to appear|(?:in )?this volume|(?:in )?this issue|submitted|submitted for publication|in print|in press([\s][a-z])?|in prep(aration)?|forthcoming|accepted|unpublished( data)?|personal communication|in submitting|not dated|online|accepted for publication|this book|subm|in progress)\b)(?:\-[a-z]\b)?[\.]?"; //spirit 46142 undated to undated([\.][a-z])? //spirit 39783 ( data)?|personal communication added //spirit 33021 in press to in press([\s][a-z])? //spirit 47949 in submitting added // spirit 48908 in preparation to in prep(aration)? added [\.]? added //spirit 49446 not dated added //spirit 49869//spirit 55168 //spiri 59957 this book added //spirit 60021 (n\.[ady]\.) 'y' added //spirit 60676 subm added //spirit 64832 in progress added
        public const string _year_search = @"(?<!\.)\b((?:12|13|14|15|16|17|18|19|20)\d{2}[a-z]{0,2}(?:[ ]?[" + _dashes + @"\/\[\(](?:12|13|14|15|16|17|18|19|20)\d{2}[\)\]]*)?" + @"((?!\.)|(?=\.[^\d]))|" + _year + @")";
        public const string _year_search_with_next_year = @"(?<!\.)\b((?:12|13|14|15|16|17|18|19|20)\d{2}[a-z]{0,2}(?:[ ]?[" + _dashes + @"\/\[\(](?:12|13|14|15|16|17|18|19|20)?\d{1,2}[a-z]{0,2}[\)\]]*)?" + @"((?!\.)|(?=\.[^\d]))|" + _year + @")";
        public const string _year_search_with_diff = @"(undated)"; //spirit 46142
        public const string _match_year_other_than_numbers = @"(under revision|under review|review-a|in review(-b)?|undated([\.][a-z])?|to appear|(?:in )?this volume|(?:in )?this issue|submitted|submitted for publication|in print|in press([\s][a-z])?|in prep(aration)?|forthcoming|accepted|unpublished( data)?|personal communication|in submitting|not dated|online|accepted for publication)([\s]?\-[a-z])?[\.]?"; //spirit 49869//spirit 55168

        public const string _month = "January|February|March|April|May|June|July|August|September|October|November|December";
        public const string _month_abb = @"Jan[\.]?|Feb[\.]?|Mar[\.]?|Apr[\.]?|May|Jun[\.]?|Jul[\.]?|Aug[\.]?|Sept?[\.]?|Oct[\.]?|Nov[\.]?|Dec[\.]?";
        //public const string _seasons = "spring|summer|autumn|fall|winter";
        public const string _seasons = @"Spring|Summer|Pre\-Monsoon|Autumn|Winter|Monsoon|Rainy|Post\-Monsoon|Fall"; // spirit 30208
        //public const string _month_and_seasons = SpiceBase._seasons + "|" + SpiceBase._month + "|" + SpiceBase._month_abb;
       // public const string _month_and_seasons = SpiceBase._seasons + "|(?:" + SpiceBase._month + @")(?:[\s]*(?:[\,|\-|\u2013|\u2014]|and)[\s]*(?:" + SpiceBase._month + @"))?" + "|" + SpiceBase._month_abb;                  // 34936 :: (?:" + SpiceBase._month + @")(?:(?:[\,|\-|\u2013|\u2014]|and| and )(?:" + SpiceBase._month + @"))?"
        public const string _month_and_seasons = SpiceBase._seasons + "|(?:" + SpiceBase._month + @")(?:[\s]*(?:[\,|\-|\u2013|\u2014]|and)[\s]*(?:" + SpiceBase._month + @"))?|(?:" + SpiceBase._month_abb + @")(?:[\s]*(?:[\,|\-|\u2013|\u2014]|and)[\s]*(?:" + SpiceBase._month_abb + @"))?"; 
        public const string _month_exp_and_seasons = SpiceBase._seasons + "|" + SpiceBase._month;

        //public const string _nmr_data = @"1H|2H|3He|11B|13C|14N|15N|17O|19F|31P|35Cl|37Cl|43Ca|113Cd|195Pt|6Li|7Li|9Be|19F|21Ne|23Na|25Mg|27Al|29Si|31P|33S|39K|40K|41K|45Sc|47Ti|49Ti|50V|51V|53Cr|55Mn|57Fe|59Co|61Ni|63Cu|65Cu|67Zn|69Ga|71Ga|73Ge|75As|77Se|81Br|87Rb|87Sr|95Mo|109Ag|119Sn|125Te";
        public const string _nmr_data = @"113Cd|195Pt|109Ag|119Sn|125Te|35Cl|37Cl|43Ca|21Ne|23Na|25Mg|27Al|29Si|45Sc|47Ti|49Ti|53Cr|55Mn|57Fe|59Co|61Ni|63Cu|65Cu|67Zn|69Ga|71Ga|73Ge|75As|77Se|81Br|87Rb|87Sr|95Mo|6Li|7Li|9Be|3He|11B|13C|14N|15N|17O|19F|31P|19F|31P|33S|39K|40K|41K|50V|51V|1H|2H";

        public const string _deuterated_solvents = @"p\-Xylene\-a,a,a,a\u2032,a\u2032,a\u2032|2\-\(2\-Ethoxyethoxy\)ethanol|Lithium aluminium deuteride|Trichloroacetyl isocyanate|Decahydronaphthalene|Trifluoroacetic acid|trifluoroacetic acid|Sodium borodeuteride|Deuterium chloride|Sodium deuteroxide|Methylcyclohexane|methylcyclohexane|Lithium deuteride|Deuterium bromide|Dimethyl(?:\-)?formamide|Tetrachloroethane|Tetramethylsilane|Methyl sulfoxide|Paraformaldehyde|Deuterium oxide|Dichloromethane|Tetrahydrofuran|tetrahydrofuran|Tetramethylurea|Trifluoroacetic|Phosphoric acid|phosphoric acid|Methyl formate|Chlorobenzene|chlorobenzene|Sulfuric acid|sulfuric acid|Ethylbenzene|methacrylate|Acetaldehyde|Acetonitrile|acetonitrile|Bromobenzene|bromobenzene|Nitrobenzene|nitrobenzene|nitromethane|Nitromethane|Terephthalic|Cyclohexanol|acetic acid|Acetic acid|Formic acid|Bromoethane|Naphthalene|Cyclohexane|cyclohexane|Iodomethane|Isopropanol|isopropanol|Butanol\-O|Mesitylene|Anthracene|Chloroform|chloroform|Bromoform|Ethylene|Methanol|methanol|Ammonium|Dimethyl|Pyridine|pyridine|Acetone|acetone|Benzoic|Butanol|Dioxane|dioxane|Ethanol|ethanol|Malonic|Glycine|Toluene|toluene|Cumene|Methyl|Acetic|Decane|Hexane|Phenol|Xylene|Furan|Urea|acid|DMSO|benzene|trans\-decalin|decalin|diethyl ether|diglyme|dimethyl sulfoxide|ethylene glycol|fluorobenzene|methylene chloride|nitric acid|water|N\-methyl\-2\-pyrrolidinone|TMSP\-[0-9,]+|[0-9,nNop]+\-(?:dibromoethane|dichlorobenzene|dichloroethane|dioxane|Dioxane|dimethyl(?:\-)?formamide|Dimethyl(?:\-)?formamide|hexafluoroisopropanol|hexane|heptane|octane|pentane|tetrachloroethane|trifluoroethanol|xylene|xylene)";

        //public const string _year_search1 = @"\b((?:\p{Lu}\p{L}+(?:[,\s]*et\s?al[\.]?)?[,\s]*[\(\[]?(?i)(?:\d+[a-z]?|" + _year + @"))|\b[12]\d{3}[a-z]?|" + _year + @")\b";

        // 27699 # Example;
        public const string _const_floats = @"additional file|video|transcript|table|supplementary information|supporting information|structure|scheme|schema|plate|picture|photo(?:graph)?|online resource|movie|map|image|illustration|graph|fragment|file|figure|fig|exhibit|excerpt|example|esm|equation|eqn?|data|computer[ \-]code|chart|cartoon|box|audio|appendix(?:[ \-]table|[ \-]figure)?|annex|animation|listing|extract|compound table|anexo|appendix";
        public const string _const_floats_exp = @"additional file|video|transcript|table|supplementary information|supporting information|structure|scheme|schema|plate|picture|online resource|movie|map|image|illustration|graph|fragment|file|figure|exhibit|excerpt|esm|data|computer code|chart|box|audio|appendix|animation|extract";

        public const string _const_floats_only = @"additional file|video|transcript|table|supplementary information|supporting information|structure|scheme|schema|plate|picture|photo(?:graph)?|online resource|movie|map|image|illustration|graph|fragment|file|figure|fig|exhibit|excerpt|example|esm|equation|eqn?|data|computer[ \-]code|chart|cartoon|box|audio|appendix(?:[ \-]table|[ \-]figure)|annex|animation|listing|extract|anexo"; //spirit::40924

        public const string _const_feature = "listing";

        public const string _statements = "theorem|remark|proposition|properties|proof|problem|note|lemma|hypothes[ie]s|example|definition|corollaries|Corollary|conjecture|claim|case|axiom|assumption|algorithm|property|infobox";

        public const string _bibliography_title = @"web references?|selected references?|relevant websites?|references? (?:&|and) notes?|references? (?:&|and) bibliography|references?|reference list|literatures? cited|further readings?|chapter references|chapter further reading|chapter bibliography|bibliography|additional reading";
        public const string _further_reading_title = @"^([\s]*(Pour en savoir plus|Additional Reading|Literatures? Cited|Further Readings?|Chapter further reading|Web References?|Relevant Websites?|Suggested Resources?|Páginas web de interés)\W?)[\s]*$";////Changes due to the 68941 issue feedback//PG0431::Selva - updated "Pour en savoir plus" to handle for French

        public const string _bibliography_elements = @"author|editor|etal|ellipsis|collab|article-title|translated-title|journal-title|chapter-title|book-title|series-title|year|volume|edition|article-number|issue|first-page|last-page|publisher-name|publisher-loc|isbn|issn|doi|article-id|comment|conference|plaintiff|defendant|pmid|pmcid";

        public const string _citation = "citation";
        public const string _bibliography = "bibliography";
        public const string _furtherreading = "further-reading";

        public const string _linkbib = "link-bib";
        //public const string _bibID = "B{0}";
        public const string _appendix = "supplementary data|appendix|appendices|appendici?e?|apéndices?";//PG0431::Selva - SPIRIT 69314 - Included 'supplementary data' as appendix heading.
        public const string _chapter = "Chapter|Capítulo|Kapitel|Chapitre|Chap|Parte?|teil|Partie";
        public const string _chapter1 = "Chapter|Capítulo|Kapitel|Chapitre|Chap|Parte?|teil|Partie|Test";
        public const string _seph = @"(,[\s\u00A0\u2009]*| to | through | ou |,? or |,?[\u00A0\u0020]et[\u00A0\u0020]|,? and |,? y |,? und |,? u. | \u00E0 travers | \u00E0 |,? & | ?\u2212 ?| ?\u2013 ?|\u007E| ?\- ?|[\u00A0\u0020]à[\u00A0\u0020]|\u223C)"; //spirit::41294 à & space added //spirit 58516 //Spirit #:62472 - Added \u223C
        public const string _sepm = @"(,[\s\u00A0\u2009]*| to | through | ou |,? or |,?[\u00A0\u0020]et[\u00A0\u0020]|,? and |,? y |,? und |,? u. | \u00E0 travers | \u00E0 |,? & | ?\u2212 ?| ?\u2013 ?|\u007E|[\u00A0\u0020]à[\u00A0\u0020]|\u223C)"; //spirit::41294 à & space added //spirit 58516 //Spirit #:62472 - Added \u223C
        public const string _seplh = @"( to | through | ou |,? or |,? et |(\))?(\s*)(and|,)(\s*)(\()?|,? and |,? y |,? und |,? u. | \u00E0 travers | \u00E0 |,? & | ?\u2212 ?| ?\u2013 ?|\u007E| ?\- ?|\u223C)"; //spirit 58516 //Spirit #:62472 - Added \u223C
        public const string _seplm = @"( to | through | ou |,? or |,? et |(\))?(\s*)(and|,)(\s*)(\()?|,? and |,? y |,? und |,? u. | \u00E0 travers | \u00E0 |,? & | ?\u2212 ?| ?\u2013 ?|\u007E|\u223C)"; //spirit 58516 //Spirit #:62472 - Added \u223C //Spirit #:	65747 - Added \) and \(

        public const string _seph_de = @"(,[\s\u00A0\u2009]*| nach | durch | ou |,? oder |,? et |,? and |,? und |,? u. | \u00E0 travers | \u00E0 |,? & | ?\u2212 ?| ?\u2013 ?|\u007E| ?\- ?)"; // 36400 //spirit 58516
        public const string _sepm_de = @"(,[\s\u00A0\u2009]*| nach | durch | ou |,? oder |,? et |,? and |,? und |,? u. | \u00E0 travers | \u00E0 |,? & | ?\u2212 ?| ?\u2013 ?|\u007E)"; // 36400 //spirit 58516
        public const string _seplh_de = @"( nach | durch | ou |,? or |,? et |,? and |,? y |,? und |,? u. | \u00E0 travers | \u00E0 |,? & | ?\u2212 ?| ?\u2013 ?|\u007E|\-)"; // 36400 //spirit 58516
        public const string _seplm_de = @"( nach | durch | ou |,? or |,? et |,? and |,? y |,? und |,? u. | \u00E0 travers | \u00E0 |,? & | ?\u2212 ?| ?\u2013 ?|\u007E)"; // 36400 //spirit 58516

        public const string _sepr = @"( to | through |\u2013|\u007E|\-| à travers | attraverso | a través de | à | a )";
        public const string _ssps = @"(,[\s\u00A0\u2009]*|\u2013)";
        public const string _sepr_x = @"[\p{Pe} ]*(to|through|\u2013|\-|\u2212)[ \p{Ps}]*"; //Shajiya :: Added open & close params :: Spirit: 13849 
        public const string _sepr_xb = @"[\p{Pe}\u2022 ]*(to|through|\u2013|\u2212|\-|[\s\u00A0\u2009]?à[\s\u00A0\u2009]?)[ \p{Ps}]*"; //51340 //2212 added for 58516
        public const string _punctuation = "()[]{}.,:;";
        public const string _seplc = @", |,? & |,? and |,? y |,? und |,? u. |[" + SpiceBase._n_dash + "]";
        public const string _seph_e = @"[\p{Pe}]*(,[\s\u00A0\u2009]*| to | through | ou |,? or |,? et |,? and |,? y |,? und |,? u. | \u00E0 travers | \u00E0 |,? & |\u2212|\u2013|\u007E|\-)[\p{Ps}]*"; //26790 //spirit 58516

        public const string _seph_and = @"[\p{Pe}]*(,? or |,? et |,? and |,? y |,? und |,? & )[\p{Ps}]*"; // spirit 52134

        public const string _skip_words = @"(&|\b(zur|za|z|y|voor|ve|und|to|the|si|section|sec|part|on|of|nye|no|les|la|l|in|ihre|i|für|för|fur|from|for|et|és|en|e|di|des|der|den|dem|dello|della|dell|de|das|d|aus|au|and|a)\b)";

        public const string _prt1 = @"(\([a-z]\)(" + SpiceBase._seph + @"\([b-z]\)(?![@" + SpiceBase._operator + @"]))*|[a-z][0-9a-z]?\b(" + SpiceBase._seph + @"[b-z](?![@" + SpiceBase._operator + @"])\b)*|\b)";//Ramya :: changed _sepm to _seph for Spirit :: 15025 //PG4586::Vinothini Spirit #:46161 - added SpiceBase _operator //Spirit #:50825 - added [0-9a-z]?
        public const string _prt2 = @"(\([a-z]\)(" + SpiceBase._sepm + @"\([b-z]\)(?![@" + SpiceBase._operator + @"]))*|[a-z][0-9a-z]?\b(" + SpiceBase._sepm + @"[b-z](?![@" + SpiceBase._operator + @"])\b)*|)"; //PG4586::Vinothini Spirit #:46161 - added SpiceBase _operator //Spirit #:50825 - added [0-9a-z]?
       
        public const string _particle_uco = "Voor|Von|Ver|Vanden|Van|Uit|Uijt|Tot|Ter|Ten|Te|Over|Op|Onder|Le|La|In|Ibn|Het|El|Du|Do|Di|Der|Den|Dello|Dela|Del|De|Da|Bij|Al|Aan"; // Added 'do' based on spirit 10289
        public const string _particle_all = "Voor|voor|Von|von|Ver|ver|Vanden|vanden|Van|van|Uit|uit|Uijt|uijt|Tot|tot|Ter|ter|Ten|ten|Te|te|Over|over|Op|op|Onder|onder|los|Le|le|La|la|In|in|Ibn|ibn|Het|het|El|el|Du|du|Do|do|dos|Di|di|Der|der|Den|den|Dello|dello|Dela|dela|Del|del|De|de|Da|da|das|Bij|bij|Al|al|Aan|aan"; //das de los included for Spirit 27771
        public const string _particle_skip = "Voor|voor|Von|von|Ver|ver|Vanden|vanden|Uit|uit|Uijt|uijt|Tot|tot|Ter|ter|Te|te|Op|op|Onder|onder|los|Le|le|La|la|Ibn|ibn|Het|het|El|el|Du|du|dos|Di|di|Der|der|Den|den|Dello|dello|Dela|dela|Del|del|De|de|Da|da|das|Bij|bij|Al|al|Aan|aan";
        public const string _suffix = @"IV|III|II|Jn?r\.?|Sn?r\.?|2nd|3rd|4th";
        //public const string _endWithDot = @"a\.d\.|a\.k\.a\.|a\.m\.|acct\.|Apr\.|assn\.|assoc\.|attn\.|Aug\.|av\.|ave\.|avg\.|b\.c\.|b\.s\.|bal\.|bldg\.|blvd\.|bu\.|cf\.|Co\.|col\.|d\.a\.|d\.c\.|d\.d\.s\.|dbl\.|Dec\.|deg\.|dept\.|Dr\.|dz\.|e\.g\.|ea\.|eq\.|equiv\.|esp\.|est\.|etc\.|et al\.|ex\.|exp\.|ext\.|f\.|Feb\.|Fla\.|Fri\.|ft\.|G\.P\.|gov\.|govt\.|hp\.|hr\.|ht\.|i\.c\.v\.|i\.e\.|ib\.|ibid\.|Inc\.|int\.|inv\.|Jan\.|Jr\.|Jul\.|Jun\.|lb\.|lbs\.|Ltd\.|M\.D\.|M\.S\.|Mar\.|Messrs\.|mfg\.|mfr\.|min\.|misc\.|mkt\.|Mon\.|Mr\.|Mrs\.|Ms\.|Mt\.|Nov\.|o\.k\.|Oct\.|oz\.|p\.m\.|p\.o\.|p\.s\.|pd\.|pg\.|ph\.d\.|pkg\.|pkwy\.|pl\.|pmt\.|pp\.|ppd\.|pres\.|prob\.|proc\.|pt\.|pts\.|Pvt\.|q\.e\.d\.|qr\.|qty\.|Que\.|ques\.|r\.i\.p\.|r\.o\.t\.c\.|Rd\.|recd\.|ref\.|req\.|ret\.|Rev\.|rm\.|rnd\.|rt\.|S\.B\.|S\.D\.|s\.e\.m\.|s\.m\.|s\.p\.c\.a\.|Sat\.|Sep\.|Sept\.|soc\.|sp\.|spp\.|sq\.|Sr\.|St\.|std\.|Ste\.|Sun\.|tbs\.|tel\.|Thu\.|Thurs\.|tsp\.|Tue\.|Tues\.|u\.k\.|u\.s\.|u\.s\.a\.|u\.s\.a\.f\.|u\.s\.s\.|u\.s\.s\.r\.|univ\.|v\.p\.|var\.|viz\.|vol\.|vs\.|Wed\.|wk\.|wt\.|yd\.|yds\.|yr\.|yrs\.";

        //public const string _liter = "(da|h|k|M|G|T|P|E|Z|Y|d|c|m|µ|n|p|f|a|z|y|)(l|L)";
        public const string _liter = "(T|G|M|k|h|c|m|µ|n|d|p|)(l|L)";

        public const string _query_prefix = @"confirmation|information|compositor|typesetter|graphics|boolean|missing|comp|ts|art|gr|ce|au|aq"; //spirit ::50439 //SPIRIT 78774 - confirmation|information|missing - included for springer books.

        //public const string _postal_code = @"[^^]\b(?:(?:Post Box|PO Box)[ \:]+|[A-Z][0-9][A-Z][\s])?(\d{3,}(?:[\-\s]\d+)*)\b";
        //public const string _postal_code = @"[^^]\b(?:(?:Post Box|P\.?O[\. ]+Box|POB)[ \:\u002D]+|[A-Z][0-9][A-Z][\s])?(([A-Z]|\d{3,})(?:[\-\s]\d+)*)\b";
        //public const string _postal_code = @"[^^]\b(?:(?:(?:Post Box|P\.?O[\. ]+Box|POB|PF)[ \:\u002D]+|[A-Z][0-9][A-Z][\s])?((([A-Z]|\d{2,})(?:[\-\s]\d+)*|[A-Z]{2}\d+[ ]\d+[A-Z]{2}|[A-Z]{1}\d+[A-Z]{3}))|\p{Lu}\d\p{Lu}[\s]\d\p{Lu}\d)\b";  //spirit 29284, PF added for spirit :: 30694 | [A-Z]{1}\d+[A-Z]{3} :: added for demo ex(S3002GJC)    
        public const string _postal_code = @"[^^]([A-Z]-)?\b(?:(?:(?:Post Box|P\.?O[\. ]+Box|POB|PF)[ \:\u002D]+|[A-Z][0-9][A-Z][\s])?((([A-Z]|\d{2,})(?:[\-\s]\d+)*|[A-Z]{2}\d+[ ]\d+[A-Z]{2}|[A-Z]{1}\d+[A-Z]{3}))|\p{Lu}\d\p{Lu}[\s]\d\p{Lu}\d)\b";  //spirit 29284, PF added for spirit :: 30694 | [A-Z]{1}\d+[A-Z]{3} :: added for demo ex(S3002GJC)    //46348

        public const string _doi = @"10\.[0-9]{4,}/[\S]+[0-9a-z]\b";
        public const string _doi_uri = @"(https://doi\.org/|http://dx\.doi\.org/|)(" + _doi + @")\b";
        public const string _orcid = @"http://orcid.org/\d+\-\d+\-\d+\-\d+[A-Z]{0,1}\b"; //Spirit 51018 [A-Z]{0,1} added
        public const string _isbn = @"\bisbn:?[\s]+((978|979)?([\S]+[0-9x]+))\b";
        //public const string _eqLabel = @"[\(\[\{]?(Eq[n]?[\.]? |Formula |Step |Gl[\.]? |)(\w+[\.\u002D])*\w+[\S]?[\)\]\}]?"; //36400 gl
        //public const string _eqLabel1 = @"[\(\[\{](Eq[n]?[\.]? |Formula |Step |Gl[\.]? |)(\w+[\.\u002D])*\w+[\S]?[\)\]\}]"; //36400 gl
        //71232  
        public const string _eqLabel = @"[\(\[\{]?(Eq[n]?[\.]? |Equation |Formula |Step |Gl[\.]? |)(\w+[\.\u002D\u2013])*\w+[\S]?[\)\]\}]?";
        public const string _eqLabel1 = @"[\(\[\{](Eq[n]?[\.]? |Equation |Formula |Step |Gl[\.]? |)(\w+[\.\u002D])*\w+[\S]?[\)\]\}]";

        public const string _prepositions = "aboard|about|above|across|after|against|along|amid|among|anti|around|as|at|before|behind|below|beneath|beside|besides|between|beyond|but|by|concerning|considering|despite|down|during|except|excepting|excluding|following|for|from|in|inside|into|like|minus|near|of|off|on|onto|opposite|outside|over|past|per|plus|regarding|round|save|since|than|through|to|toward|towards|under|underneath|unlike|until|up|upon|versus|via|with|within|without";
        public const string _conjunctions = "and|but|for|nor|or|so|yet";
        public const string _adjectives = "a|an|any|some|the|this";
        //public const string _numbRef = @"^\s*(([\[\(]{0,1}(\d+)(\*+|\u2022+|\u204E+|[a-z]|)[\)\]\.]{0,2}|\[[A-Z]\w*(\*+|\u2022+|\u204E+|)\][\.]?|\[(\w+[\w\-]*\w+)(\*+|\u2022+|\u204E+|)\])(\*+|\u2022+|\u204E+|))\s+";
        public const string _numbRef = @"^\s*(([\[\(]{0,1}(\d+)(\*+|\u2022+|\u204E+|[a-z]|)[\)\]\.\-]{0,2}|\[[A-Z]\w*(\*+|\u2022+|\u204E+|)\][\.\-]?|\[(\w+[\w\-]*\w+)(\*+|\u2022+|\u204E+|)\])(\*+|\u2022+|\u204E+|))\s+";
        public const string _numbRefWithSpecialAlphaNo = @"^\s*(([\[\(]{0,1}(\d+)(\*+|\u2022+|\u204E+|[a-z]|)[\)\]\.\-]{0,2}|\[[A-Z]\w*(\*+|\u2022+|\u204E+|)\][\.\-]?|\[(\w+[\w\-]*\w+)(\*+|\u2022+|\u204E+|)\]|[\[\(]?([a-zA-Z]+)(\+?\d+)[\)\]]?)(\*+|\u2022+|\u204E+|))\s+"; //spirit 55500
        public const string _eq_citation = @"summation|relation|expression|regression|reaction|formula|equation|condition|eq[un]?";
        public const string _collab = @"Inter-Michinoku Dasatinib Study Group|Currency|Awards|International|Doll[\u2019']?s House|to|of|service|commission|department|institute|university|organization|organisation|united|associations?|global|council|collaboration|group|Adult Obesity Facts|Bank|Foundations?|Canada Newswire|PR Newswire|Core Team R|Navy U\.?\s?S\.?|Database|(?:Code Pink )?Staff|ben Israel, Menasseh"; //spirit 46926 ben Israel, Menasseh added//113884 Rcore team and us navy
        public const string _section = @"section|sect|sec|heading|subheading|subsection";

        public Dictionary<int, string> _partLabel = new Dictionary<int, string>(){ 
            { 1, "a" }, { 2, "b" }, { 3, "c" }, { 4, "d" }, { 5, "e" }, { 6, "f" }, { 7, "g" }, { 8, "h" }, { 9, "i" }, { 10, "j" }, { 11, "k" }, { 12, "l" }, { 13, "m" }, { 14, "n" }, { 15, "o" }, { 16, "p" }, { 17, "q" }, { 18, "r" }, { 19, "s" }, { 20, "t" }, { 21, "u" }, { 22, "v" }, { 23, "w" }, { 24, "x" }, { 25, "y" }, { 26, "z" },
	        { 27, "aa" }, { 28, "ab" }, { 29, "ac" }, { 30, "ad" }, { 31, "ae" }, { 32, "af" }, { 33, "ag" }, { 34, "ah" }, { 35, "ai" }, { 36, "aj" }, { 37, "ak" }, { 38, "al" }, { 39, "am" }, { 40, "an" }, { 41, "ao" }, { 42, "ap" }, { 43, "aq" }, { 44, "ar" }, { 45, "as" }, { 46, "at" }, { 47, "au" }, { 48, "av" }, { 49, "aw" }, { 50, "ax" }, { 51, "ay" }, { 52, "az" },
	        { 53, "ba" }, { 54, "bb" }, { 55, "bc" }, { 56, "bd" }, { 57, "be" }, { 58, "bf" }, { 59, "bg" }, { 60, "bh" }, { 61, "bi" }, { 62, "bj" }, { 63, "bk" }, { 64, "bl" }, { 65, "bm" }, { 66, "bn" }, { 67, "bo" }, { 68, "bp" }, { 69, "bq" }, { 70, "br" }, { 71, "bs" }, { 72, "bt" }, { 73, "bu" }, { 74, "bv" }, { 75, "bw" }, { 76, "bx" }, { 77, "by" }, { 78, "bz" },
	        { 79, "ca" }, { 80, "cb" }, { 81, "cc" }, { 82, "cd" }, { 83, "ce" }, { 84, "cf" }, { 85, "cg" }, { 86, "ch" }, { 87, "ci" }, { 88, "cj" }, { 89, "ck" }, { 90, "cl" }, { 91, "cm" }, { 92, "cn" }, { 93, "co" }, { 94, "cp" }, { 95, "cq" }, { 96, "cr" }, { 97, "cs" }, { 98, "ct" }, { 99, "cu" }, { 100, "cv" }, { 101, "cw" }, { 102, "cx" }, { 103, "cy" }, { 104, "cz" }
            };

        #region spirit 56866
        public Dictionary<int, string> _partLabelWithSquareBracket = new Dictionary<int, string>(){
            { 1, "[a]" }, { 2, "[b]" }, { 3, "[c]" }, { 4, "[d]" }, { 5, "[e]" }, { 6, "[f]" }, { 7, "[g]" }, { 8, "[h]" }, { 9, "[i]" }, { 10, "[j]" }, { 11, "[k]" }, { 12, "[l]" }, { 13, "[m]" }, { 14, "[n]" }, { 15, "[o]" }, { 16, "[p]" }, { 17, "[q]" }, { 18, "[r]" }, { 19, "[s]" }, { 20, "[t]" }, { 21, "[u]" }, { 22, "[v]" }, { 23, "[w]" }, { 24, "[x]" }, { 25, "[y]" }, { 26, "[z]" },
            { 27, "[aa]" }, { 28, "[ab]" }, { 29, "[ac]" }, { 30, "[ad]" }, { 31, "[ae]" }, { 32, "[af]" }, { 33, "[ag]" }, { 34, "[ah]" }, { 35, "[ai]" }, { 36, "[aj]" }, { 37, "[ak]" }, { 38, "[al]" }, { 39, "[am]" }, { 40, "[an]" }, { 41, "[ao]" }, { 42, "[ap]" }, { 43, "[aq]" }, { 44, "[ar]" }, { 45, "[as]" }, { 46, "[at]" }, { 47, "[au]" }, { 48, "[av]" }, { 49, "[aw]" }, { 50, "[ax]" }, { 51, "[ay]" }, { 52, "[az]" },
            { 53, "[ba]" }, { 54, "[bb]" }, { 55, "[bc]" }, { 56, "[bd]" }, { 57, "[be]" }, { 58, "[bf]" }, { 59, "[bg]" }, { 60, "[bh]" }, { 61, "[bi]" }, { 62, "[bj]" }, { 63, "[bk]" }, { 64, "[bl]" }, { 65, "[bm]" }, { 66, "[bn]" }, { 67, "[bo]" }, { 68, "[bp]" }, { 69, "[bq]" }, { 70, "[br]" }, { 71, "[bs]" }, { 72, "[bt]" }, { 73, "[bu]" }, { 74, "[bv]" }, { 75, "[bw]" }, { 76, "[bx]" }, { 77, "[by]" }, { 78, "[bz]" },
            { 79, "[ca]" }, { 80, "[cb]" }, { 81, "[cc]" }, { 82, "[cd]" }, { 83, "[ce]" }, { 84, "[cf]" }, { 85, "[cg]" }, { 86, "[ch]" }, { 87, "[ci]" }, { 88, "[cj]" }, { 89, "[ck]" }, { 90, "[cl]" }, { 91, "[cm]" }, { 92, "[cn]" }, { 93, "[co]" }, { 94, "[cp]" }, { 95, "[cq]" }, { 96, "[cr]" }, { 97, "[cs]" }, { 98, "[ct]" }, { 99, "[cu]" }, { 100, "[cv]" }, { 101, "[cw]" }, { 102, "[cx]" }, { 103, "[cy]" }, { 104, "[cz]" }
            };
        public Dictionary<int, string> _partLabelWithRoundBracket = new Dictionary<int, string>(){
            { 1, "(a)" }, { 2, "(b)" }, { 3, "(c)" }, { 4, "(d)" }, { 5, "(e)" }, { 6, "(f)" }, { 7, "(g)" }, { 8, "(h)" }, { 9, "(i)" }, { 10, "(j)" }, { 11, "(k)" }, { 12, "(l)" }, { 13, "(m)" }, { 14, "(n)" }, { 15, "(o)" }, { 16, "(p)" }, { 17, "(q)" }, { 18, "(r)" }, { 19, "(s)" }, { 20, "(t)" }, { 21, "(u)" }, { 22, "(v)" }, { 23, "(w)" }, { 24, "(x)" }, { 25, "(y)" }, { 26, "(z)" },
            { 27, "(aa)" }, { 28, "(ab)" }, { 29, "(ac)" }, { 30, "(ad)" }, { 31, "(ae)" }, { 32, "(af)" }, { 33, "(ag)" }, { 34, "(ah)" }, { 35, "(ai)" }, { 36, "(aj)" }, { 37, "(ak)" }, { 38, "(al)" }, { 39, "(am)" }, { 40, "(an)" }, { 41, "(ao)" }, { 42, "(ap)" }, { 43, "(aq)" }, { 44, "(ar)" }, { 45, "(as)" }, { 46, "(at)" }, { 47, "(au)" }, { 48, "(av)" }, { 49, "(aw)" }, { 50, "(ax)" }, { 51, "(ay)" }, { 52, "(az)" },
            { 53, "(ba)" }, { 54, "(bb)" }, { 55, "(bc)" }, { 56, "(bd)" }, { 57, "(be)" }, { 58, "(bf)" }, { 59, "(bg)" }, { 60, "(bh)" }, { 61, "(bi)" }, { 62, "(bj)" }, { 63, "(bk)" }, { 64, "(bl)" }, { 65, "(bm)" }, { 66, "(bn)" }, { 67, "(bo)" }, { 68, "(bp)" }, { 69, "(bq)" }, { 70, "(br)" }, { 71, "(bs)" }, { 72, "(bt)" }, { 73, "(bu)" }, { 74, "(bv)" }, { 75, "(bw)" }, { 76, "(bx)" }, { 77, "(by)" }, { 78, "(bz)" },
            { 79, "(ca)" }, { 80, "(cb)" }, { 81, "(cc)" }, { 82, "(cd)" }, { 83, "(ce)" }, { 84, "(cf)" }, { 85, "(cg)" }, { 86, "(ch)" }, { 87, "(ci)" }, { 88, "(cj)" }, { 89, "(ck)" }, { 90, "(cl)" }, { 91, "(cm)" }, { 92, "(cn)" }, { 93, "(co)" }, { 94, "(cp)" }, { 95, "(cq)" }, { 96, "(cr)" }, { 97, "(cs)" }, { 98, "(ct)" }, { 99, "(cu)" }, { 100, "(cv)" }, { 101, "(cw)" }, { 102, "(cx)" }, { 103, "(cy)" }, { 104, "(cz)" }
            };
        #endregion

        public const string _email = @"\b[\w\.\-%]+@[\w\.\-]+\.[a-z]{2,4}\b";
        //public const string _tel = @"(\+?\b(\d+[ \-]?\(\d+\)[ \-]?|\d+[ \-])?(\d(\d+[ \-]?){6,}\d)\b)";        
        //public const string _tel = @"((\+?\b(\d+[ \-]?\(\d+\)[ \-]?|\d+[ \-])|\((\+\d+[ \-]\d+|\d+)\)[ ]?)?(\+?\d(\d+[ \-]?){5,}\d)\b)";
        public const string _tel = @"((\+?\b(\d+[ \-]?\(\d+\)[ \-]?|\d+[ \-])|\((\+\d+[ \-]\d+|\+?\d+)\)[ ]?)?(\+?\d(\d+[ \-]?){5,}\d|(\d+[\.]){2,}\d+|(\d+[ \-]?){3,})\b)"; //Spirit #15358 // 37070 (\d+[\.]){2,}\d+ added
        public const string _fax = @"\bfax:?[\s]+" + _tel;
        public const string _orcidText = @"(\w{4}[\-]\w{4}[\-]\w{4}[\-]\w{4})";
        //public const string _url = @"\b((https?|ftps?|gopher|telnet|file|notes|ms-help|web):(\\\\|\/\/)|www\w*\.)[a-z\w\-]+(\.[\w\-]+[a-z])+(?:[^\u0022\,\'\[\]\(\)\^\s\r\`\;]+[^\u0022\,\'\[\]\(\)\^\s\r\`\.\;])?"; 
        public const string _url = @"\b((https?|ftps?|gopher|telnet|file|notes|ms-help|web):(\\\\|\/\/)|www\w*\.)[a-z\w\-]+(\.[\w\-]+[a-z])+(?:[^\u0022\,\'\[\]\(\)\^\s\r\`]+[^\u0022\,\'\[\]\(\)\^\s\r\`\.])?(/)?";
        //public const string _url2 = @"\b([\-\w]+)\.(com|org|net|gov|mil|biz|info|mobi|name|aero|jobs|museum|travel|[a-z]{2})(\.[a-z]{2})?(?:\/[^\u0022\,\'\[\]\(\)\^\s\r\`]*)*\b";
        // public const string _url2 = @"\b([\-\w]+)\.(museum|travel|info|mobi|name|aero|jobs|com|org|net|gov|mil|biz|ly)(\.[a-z]{2})?(?:\/[^\u0022\,\'\[\]\(\)\^\s\r\`]*)*\b"; //Removed |[a-z]{2} 2015-02-17 based on mail // Spirit 29607 :: ly added.
        public const string _url2 = @"\b([\-\w]+\.)+(museum|travel|info|mobi|name|aero|jobs|com|org|net|gov|mil|biz|ly|fr|sg)(\.[a-z]{2})?(?:\/[^\u0022\,\'\[\]\(\)\^\s\r\`]*)*\b"; //59289 
        public const string _url3 = @"(https?://|ftp://|rtsp://|www[0-9]?\.)[\w]+[\S]+[\w]+/?|\b(\w+\.){2,}(aero|asia|biz|cat|com|coop|info|int|jobs|mobi|museum|net|org|post|pro|tel|travel|edu|gov|mil|ac|ad|ae|af|ag|ai|al|am|an|ao|aq|ar|as|at|au|aw|ax|az|ba|bb|bd|be|bf|bg|bh|bi|bj|bm|bn|bo|br|bs|bt|bv|bw|by|bz|ca|cc|cd|cf|cg|ch|ci|ck|cl|cm|cn|co|cr|cs|cu|cv|cx|cy|cz|dd|de|dj|dk|dm|do|dz|ec|ee|eg|eh|er|es|et|eu|fi|fj|fk|fm|fo|fr|ga|gb|gd|ge|gf|gg|gh|gi|gl|gm|gn|gp|gq|gr|gs|gt|gu|gw|gy|hk|hm|hn|hr|ht|hu|id|ie|il|im|in|io|iq|ir|is|it|je|jm|jo|jp|ke|kg|kh|ki|km|kn|kp|kr|kw|ky|kz|la|lb|lc|li|lk|lr|ls|lt|lu|lv|ly|ma|mc|md|me|mg|mh|mk|ml|mm|mn|mo|mp|mq|mr|ms|mt|mu|mv|mw|mx|my|mz|na|nc|ne|nf|ng|ni|nl|no|np|nr|nu|nz|om|pa|pe|pf|pg|ph|pk|pl|pm|pn|pr|ps|pt|pw|py|qa|re|ro|rs|ru|rw|sa|sb|sc|sd|se|sg|sh|si|sj|sk|sl|sm|sn|so|sr|ss|st|su|sy|sz|tc|td|tf|tg|th|tj|tk|tl|tm|tn|to|tp|tr|tt|tv|tw|tz|ua|ug|uk|us|uy|uz|va|vc|ve|vg|vi|vn|vu|wf|ws|ye|yt|yu|za|zm|zw)\b";
        public const string _url3a = @"(https?://|ftp://|rtsp://|www[0-9]?\.)[\w]+[\S]+[\w]+/?|\b(\w+\.){2,}(aero|asia|biz|cat|com|coop|info|int|jobs|mobi|museum|net|org|post|pro|tel|travel|asp|edu|gov|mil|ac|ad|ae|af|ag|ai|al|am|an|ao|aq|ar|as|at|au|aw|ax|az|ba|bb|bd|be|bf|bg|bh|bi|bj|bm|bn|bo|br|bs|bt|bv|bw|by|bz|ca|cc|cd|cf|cg|ch|ci|ck|cl|cm|cn|co|cr|cs|cu|cv|cx|cy|cz|dd|de|dj|dk|dm|do|dz|ec|ee|eg|eh|er|es|et|eu|fi|fj|fk|fm|fo|fr|ga|gb|gd|ge|gf|gg|gh|gi|gl|gm|gn|gp|gq|gr|gs|gt|gu|gw|gy|hk|hm|hn|hr|ht|hu|id|ie|il|im|in|io|iq|ir|is|it|je|jm|jo|jp|ke|kg|kh|ki|km|kn|kp|kr|kw|ky|kz|la|lb|lc|li|lk|lr|ls|lt|lu|lv|ly|ma|mc|md|me|mg|mh|mk|ml|mm|mn|mo|mp|mq|mr|ms|mt|mu|mv|mw|mx|my|mz|na|nc|ne|nf|ng|ni|nl|no|np|nr|nu|nz|om|pa|pe|pf|pg|ph|pk|pl|pm|pn|pr|ps|pt|pw|py|qa|re|ro|rs|ru|rw|sa|sb|sc|sd|se|sg|sh|si|sj|sk|sl|sm|sn|so|sr|ss|st|su|sy|sz|tc|td|tf|tg|th|tj|tk|tl|tm|tn|to|tp|tr|tt|tv|tw|tz|ua|ug|uk|us|uy|uz|va|vc|ve|vg|vi|vn|vu|wf|ws|ye|yt|yu|za|zm|zw)([\S]+([\w]+[\S]+[\w]+\.)(aero|asia|biz|cat|com|coop|info|int|jobs|mobi|museum|net|org|post|pro|tel|travel|asp|edu|gov|mil|ac|ad|ae|af|ag|ai|al|am|an|ao|aq|ar|as|at|au|aw|ax|az|ba|bb|bd|be|bf|bg|bh|bi|bj|bm|bn|bo|br|bs|bt|bv|bw|by|bz|ca|cc|cd|cf|cg|ch|ci|ck|cl|cm|cn|co|cr|cs|cu|cv|cx|cy|cz|dd|de|dj|dk|dm|do|dz|ec|ee|eg|eh|er|es|et|eu|fi|fj|fk|fm|fo|fr|ga|gb|gd|ge|gf|gg|gh|gi|gl|gm|gn|gp|gq|gr|gs|gt|gu|gw|gy|hk|hm|hn|hr|ht|hu|id|ie|il|im|in|io|iq|ir|is|it|je|jm|jo|jp|ke|kg|kh|ki|km|kn|kp|kr|kw|ky|kz|la|lb|lc|li|lk|lr|ls|lt|lu|lv|ly|ma|mc|md|me|mg|mh|mk|ml|mm|mn|mo|mp|mq|mr|ms|mt|mu|mv|mw|mx|my|mz|na|nc|ne|nf|ng|ni|nl|no|np|nr|nu|nz|om|pa|pe|pf|pg|ph|pk|pl|pm|pn|pr|ps|pt|pw|py|qa|re|ro|rs|ru|rw|sa|sb|sc|sd|se|sg|sh|si|sj|sk|sl|sm|sn|so|sr|ss|st|su|sy|sz|tc|td|tf|tg|th|tj|tk|tl|tm|tn|to|tp|tr|tt|tv|tw|tz|ua|ug|uk|us|uy|uz|va|vc|ve|vg|vi|vn|vu|wf|ws|ye|yt|yu|za|zm|zw))?\b"; //Spirit::79315
        public const string _url4 = @"(https?://)(ftp://|rtsp://|www[0-9]?\.)\b(\w+\.)(aero|asia|biz|cat|com|coop|info|int|jobs|mobi|museum|net|org|post|pro|tel|travel|edu|gov|mil|ac|ad|ae|af|ag|ai|al|am|an|ao|aq|ar|as|at|au|aw|ax|az|ba|bb|bd|be|bf|bg|bh|bi|bj|bm|bn|bo|br|bs|bt|bv|bw|by|bz|ca|cc|cd|cf|cg|ch|ci|ck|cl|cm|cn|co|cr|cs|cu|cv|cx|cy|cz|dd|de|dj|dk|dm|do|dz|ec|ee|eg|eh|er|es|et|eu|fi|fj|fk|fm|fo|fr|ga|gb|gd|ge|gf|gg|gh|gi|gl|gm|gn|gp|gq|gr|gs|gt|gu|gw|gy|hk|hm|hn|hr|ht|hu|id|ie|il|im|in|io|iq|ir|is|it|je|jm|jo|jp|ke|kg|kh|ki|km|kn|kp|kr|kw|ky|kz|la|lb|lc|li|lk|lr|ls|lt|lu|lv|ly|ma|mc|md|me|mg|mh|mk|ml|mm|mn|mo|mp|mq|mr|ms|mt|mu|mv|mw|mx|my|mz|na|nc|ne|nf|ng|ni|nl|no|np|nr|nu|nz|om|pa|pe|pf|pg|ph|pk|pl|pm|pn|pr|ps|pt|pw|py|qa|re|ro|rs|ru|rw|sa|sb|sc|sd|se|sg|sh|si|sj|sk|sl|sm|sn|so|sr|ss|st|su|sy|sz|tc|td|tf|tg|th|tj|tk|tl|tm|tn|to|tp|tr|tt|tv|tw|tz|ua|ug|uk|us|uy|uz|va|vc|ve|vg|vi|vn|vu|wf|ws|ye|yt|yu|za|zm|zw)(?:[^\/\w])";
        public const string _url5 = @"(https?://)(ftp://|rtsp://|www[0-9]?\.)\b(\w+\.)(aero|asia|biz|cat|com|coop|info|int|jobs|mobi|museum|net|org|post|pro|tel|travel|edu|gov|mil|ac|ad|ae|af|ag|ai|al|am|an|ao|aq|ar|as|at|au|aw|ax|az|ba|bb|bd|be|bf|bg|bh|bi|bj|bm|bn|bo|br|bs|bt|bv|bw|by|bz|ca|cc|cd|cf|cg|ch|ci|ck|cl|cm|cn|co|cr|cs|cu|cv|cx|cy|cz|dd|de|dj|dk|dm|do|dz|ec|ee|eg|eh|er|es|et|eu|fi|fj|fk|fm|fo|fr|ga|gb|gd|ge|gf|gg|gh|gi|gl|gm|gn|gp|gq|gr|gs|gt|gu|gw|gy|hk|hm|hn|hr|ht|hu|id|ie|il|im|in|io|iq|ir|is|it|je|jm|jo|jp|ke|kg|kh|ki|km|kn|kp|kr|kw|ky|kz|la|lb|lc|li|lk|lr|ls|lt|lu|lv|ly|ma|mc|md|me|mg|mh|mk|ml|mm|mn|mo|mp|mq|mr|ms|mt|mu|mv|mw|mx|my|mz|na|nc|ne|nf|ng|ni|nl|no|np|nr|nu|nz|om|pa|pe|pf|pg|ph|pk|pl|pm|pn|pr|ps|pt|pw|py|qa|re|ro|rs|ru|rw|sa|sb|sc|sd|se|sg|sh|si|sj|sk|sl|sm|sn|so|sr|ss|st|su|sy|sz|tc|td|tf|tg|th|tj|tk|tl|tm|tn|to|tp|tr|tt|tv|tw|tz|ua|ug|uk|us|uy|uz|va|vc|ve|vg|vi|vn|vu|wf|ws|ye|yt|yu|za|zm|zw)";
        public const string _url6 = @"(https?://)?(ftp://|rtsp://|www[0-9]?\.)\b(\w+\.)(aero|asia|biz|cat|com|coop|info|int|jobs|mobi|museum|net|org|post|pro|tel|travel|edu|gov|mil|ac|ad|ae|af|ag|ai|al|am|an|ao|aq|ar|as|at|au|aw|ax|az|ba|bb|bd|be|bf|bg|bh|bi|bj|bm|bn|bo|br|bs|bt|bv|bw|by|bz|ca|cc|cd|cf|cg|ch|ci|ck|cl|cm|cn|co|cr|cs|cu|cv|cx|cy|cz|dd|de|dj|dk|dm|do|dz|ec|ee|eg|eh|er|es|et|eu|fi|fj|fk|fm|fo|fr|ga|gb|gd|ge|gf|gg|gh|gi|gl|gm|gn|gp|gq|gr|gs|gt|gu|gw|gy|hk|hm|hn|hr|ht|hu|id|ie|il|im|in|io|iq|ir|is|it|je|jm|jo|jp|ke|kg|kh|ki|km|kn|kp|kr|kw|ky|kz|la|lb|lc|li|lk|lr|ls|lt|lu|lv|ly|ma|mc|md|me|mg|mh|mk|ml|mm|mn|mo|mp|mq|mr|ms|mt|mu|mv|mw|mx|my|mz|na|nc|ne|nf|ng|ni|nl|no|np|nr|nu|nz|om|pa|pe|pf|pg|ph|pk|pl|pm|pn|pr|ps|pt|pw|py|qa|re|ro|rs|ru|rw|sa|sb|sc|sd|se|sg|sh|si|sj|sk|sl|sm|sn|so|sr|ss|st|su|sy|sz|tc|td|tf|tg|th|tj|tk|tl|tm|tn|to|tp|tr|tt|tv|tw|tz|ua|ug|uk|us|uy|uz|va|vc|ve|vg|vi|vn|vu|wf|ws|ye|yt|yu|za|zm|zw)(\/)(\w+)";
        public const string _url7 = @"((https|www)?)(?:[\S]+\.)+(com|net|org|edu|gov|htm)";
        public const string _arxiv = @"\b((arXiv[\:])(((?:hep[" + SpiceBase._dashes + @"]th)\/\d+)\b|(\d+[\.]\d+)\b))";
       
        public const string _unwanted_hyperlink_code = @"^((apps?|javascript):|[A-Z]:[/\\]|[\\]{3,}|[/]{2,})";

        // public const string _degrees = @"B[ ]Hlth[\. ]?Sc[ ]?\(Hons\)( \(Medical Radiation\))?|BEng \(Mech\., Hons\.\)|AssocDipRadTechn|DipRadTech|BMedSci|FIEAust|FHKCOS|FRACP|FRACS|FRSPH|FHKAM|FASCRS|URMITE|FRCSEd(\(Orth\))?|Sr\.|RD|Ph[\.]?D[\.]?|PharmD|ABPP|MSPT|MSPH|MSEd|MSCI|MSCE|BPhD|BSND|FACS|FRCS|MRCS|MSCS|DVM|FSB|M\.Sc\.H\.|MSc(?: DipEpidemiol|)|M\.Sc\.|MS|MRCPsych|M\.R\.C\.Psych\.|MRCPI|MRCP|M\.R\.C\.P\.|MPH \(Hons\.?\)|MPH \(Hons\)|MPH|M\.P\.H\.|MNAMS|M\.H\.Sc\.|MHS|MHA|M\.Med\.|ME|MD|M\.D\.|M[\.]?B[\.]?Ch[\.]?B[\.]?|MBBS|M\.B\.B\.S\.|MBA|MB|MA|LDN|JD|FRCPsych|FRCSC|FRCPC|F\.R\.C\.P\.C\.|FRCPath|FRCPA|FRCP\(C\)|FRCP \(London\)|FRCP \(Edin\)|FRCP|F\.R\.C\.P\.|FRCA|FMedSci|FFPMRCA|F\.A\.N\.Z\.C\.A\.|FFPHM|FCEM|FACR|FACP|FACMT|FAAP|FAAFP|FAACT|FADA|F\.A\.M\.S\.|DTMH|DTM&H|DSc|DrPH|DPhil|DO|DNB( \(Surgery\))?|DMD|DM|DDS|DA|D\.Sc\.|CSP|ChB|Ch B|BSc Pharm|BS|BM|BE|BChir|BCh|BA|B\.Soc\.Sci\.|B\.Sc\. Pharm|B\.Sc\.|LD|RN|CNSC|RDN|CD|CSCS|HFI|CHES|CNSD|FAAN|MPhys|FRAS|CBE|Pinto";
        //public const string _degrees = @"B[ ]Hlth[\. ]?Sc[ ]?\(Hons\)( \(Medical Radiation\))?|BEng \(Mech\., Hons\.\)|AssocDipRadTechn|DipRadTech|BMedSci|FIEAust|FHKCOS|FRACP|FRACS|FRSPH|FHKAM|FASCRS|URMITE|FRCSEd(\(Orth\))?|Sr\.|RD|Ph[\.]?D[\.]?|PharmD|ABPP|MSPT|MSPH|MSEd|MSCI|MSCE|BPhD|BSND|FACSM|FACS|FRCS|MRCS|MSCS|DVM|FSB|M\.Sc\.H\.|MSc(?: DipEpidemiol|)|MSc[ ]PHEC|M[\.]?Sc[\.]?|MSN|MS|MRCPsych|M\.R\.C\.Psych\.|MRCPI|MRCP|M\.R\.C\.P\.|MPH \(Hons\.?\)|MPH \(Hons\)|MPH|M\.P\.H\.|MNAMS|M\.H\.Sc\.|MHS|MHA|M[\.]?Med[\.]?(Sci)?|ME|MD|M\.D\.|M[\.]?B[\.]?Ch[\.]?B[\.]?|MBBS|M\.B\.B\.S\.|MBA|MB|MA|LDN|JD|FRCPsych|FRCSC|FRCPC|F\.R\.C\.P\.C\.|FRCPath|FRCPA|FRCP\(C\)|FRCP \(London\)|FRCP \(Edin\)|FRCP|F\.R\.C\.P\.|FRCA|FMedSci|FFPMRCA|F\.A\.N\.Z\.C\.A\.|FFPHM|FCEM|FACR|FACP|FACMT|FAAP|FAAFP|FAACT|FADA|F\.A\.M\.S\.|DTMH|DTM&H|DSc|DrPH|DPhil|DO|DNB( \(Surgery\))?|DMD|DM|DDS|DA|D\.Sc\.|CSP|ChB|Ch B|BSc Pharm|BS|BM|BE|BChir|BCh|BA|B[\.]?Soc[\.]?(Sc|Sci)[\.]?|B\.Sc\. Pharm|B\.Sc\.|LD|RN|CNSC|RDN|CD|CSCS|HFI|CHES|CNSD|FAAN|MPhys|FRAS|CBE|Pinto|FACEP|B[\.]?Optom|M[\.]?Optom|FAAO|FNSCA|EdD|BPhEd|SCS|OCS|DPT|ScD|FNP-[B]?C|AGN-BC|OD|BCACP";//added more degrees respt to Spirit 54000, 59547
        //public const string _degrees = @"B[ ]Hlth[\. ]?Sc[ ]?\(Hons\)( \(Medical Radiation\))?|M\.D\.|M[\.]?B[\.]?Ch[\.]?B[\.]?|B[\.]?Soc[\.]?(Sc|Sci)[\.]?|BEng \(Mech\., Hons\.\)|MSc(?: DipEpidemiol|)|M[\.]?Med[\.]?(Sci)?|F\.A\.N\.Z\.C\.A\.|DNB( \(Surgery\))?|FRCSEd(\(Orth\))?|AssocDipRadTechn|MPhil\(Ophthal\)|M\.R\.C\.Psych\.|FMH \(Plast\.\)|MPH \(Hons\.?\)|F\.R\.C\.P\.C\.|FRCP \(London\)|BNurs \(Hons\)|FAFRM \(RACP\)|MBBS \(Hons\)|Ph[\.]?D[\.]?|M[\.]?Sc[\.]?|FRCP \(Edin\)|B\.Sc\. Pharm|DNB \(Orth\)|M\.R\.C\.P\.|MPH \(Hons\)|M\.B\.B\.S\.|F\.R\.C\.P\.|F\.A\.M\.S\.|BSc\(Hons\)|MS \(Orth\)|B[\.]?Optom|M[\.]?Optom|DipRadTech|CPNP-PC/AC|M\.Sc\.H\.|MSc[ ]PHEC|M\.H\.Sc\.|BSc Pharm|AGPCNP-BC|AGACNP-BC|RT \(MR\)|M\.P\.H\.|FRCP\(C\)|FNP-[B]?C|FRCPsych|MRCPsych|PhysTher|FEBOPRAS|PPCNP-BC|AsFACAsM|MNursSci|RN\(NP\)|BMedSci|FFPMRCA|FIEAust|FMedSci|ACNP-BC|FRCPath|WHNP-BC|CPNP-PC|CPNP-AC|ACNS-BC|FRANZCR|CCC-SLP|D\.Sc\.|B\.Sc\.|AGN-BC|FASCRS|FHKCOS|PharmD|URMITE|MPharm|DAvMed|B\.Med|M\.S\.|MSocSc|FNP-BC|D’Orth|DFAAPA|FAHIMA|BCACP|BCCCP|BChir|BPhEd|DPhil|DTM&H|FAACT|FAAFP|FACEP|FACMT|FACSM|FFPHM|FHKAM|FNSCA|FRACP|FRACS|FRCPC|FRCSC|FRSPH|MNAMS|MPhys|MRCPI|Pinto|FACNM|CHPPN|BN-PC|BMTCN|MSHSC|CMSRN|MBChB|FNZSP|FRCPA|DABCC|MAACB|FAANP|CWOCN|ABPP|BPhD|BCPS|BSND|Ch B|CHES|CNSC|CNSD|CSCS|DrPH|DTMH|FAAN|FAAO|FAAP|FACP|FACR|FACS|FADA|FCEM|FRAS|FRCA|FRCP|FRCS|MBBS|MNZM|MNSc|MRCP|MRCS|MSCE|MSCI|MSCS|MSEd|MSPH|MSPT|PsyD|CNMT|CPNP|CCRC|CPON|CCRN|FPCN|MHPE|EBBI|FAHA|BMed|BHSc|FACB|FAMS|APRN|PCCN|MScN|BScN|CRNP|AE-C|NP-C|MMed|MHBA|CRRN|FSRU|FSAR|PA-C|AACC|RHIA|Sr\.|BCh|CBE|ChB|CSP|DDS|DMD|DPT|DSc|DVM|EdD|FSB|HFI|LDN|MBA|MHA|MHS|MPH|MSN|OCS|RDN|ScD|SCS|BSc|RPH|BSN|MRM|CPO|CBN|DNP|CPN|OCN|PHN|MEd|CNL|CNS|MLS|MPA|CPH|MsC|FNP|NCS|CCS|BA|BE|BM|BS|CD|DA|DM|DO|JD|LD|MA|MB|MD|ME|MN|MS|OD|RD|RN|PT|FAAHPM|MA|ScD|MC USA|MC USAF";//added more degrees respt to Spirit 54000, 59547, 61055, 62744
        //public const string _degrees = @"B[ ]Hlth[\. ]?Sc[ ]?\(Hons\)( \(Medical Radiation\))?|M\.D\.|M[\.]?B[\.]?Ch[\.]?B[\.]?|B[\.]?Soc[\.]?(Sc|Sci)[\.]?|BEng \(Mech\., Hons\.\)|MSc(?: DipEpidemiol|)|M[\.]?Med[\.]?(Sci)?|F\.A\.N\.Z\.C\.A\.|DNB( \(Surgery\))?|FRCSEd(\(Orth\))?|AssocDipRadTechn|MPhil\(Ophthal\)|M\.R\.C\.Psych\.|FMH \(Plast\.\)|MPH \(Hons\.?\)|F\.R\.C\.P\.C\.|FRCP \(London\)|BNurs \(Hons\)|FAFRM \(RACP\)|MBBS \(Hons\)|Ph[\.]?D[\.]?|M[\.]?Sc[\.]?|FRCP \(Edin\)|B\.Sc\. Pharm|DNB \(Orth\)|M\.R\.C\.P\.|MPH \(Hons\)|M\.B\.B\.S\.|F\.R\.C\.P\.|F\.A\.M\.S\.|BSc\(Hons\)|MS \(Orth\)|B[\.]?Optom|M[\.]?Optom|DipRadTech|CPNP-PC/AC|M\.Sc\.H\.|MSc[ ]PHEC|M\.H\.Sc\.|BSc Pharm|AGPCNP-BC|AGACNP-BC|RT \(MR\)|M\.P\.H\.|FRCP\(C\)|FNP-[B]?C|Pharm\.D candidate|PharmD candidate|FRCPsych|MBioStat|MRCPsych|PhysTher|FEBOPRAS|PPCNP-BC|AsFACAsM|MNursSci|RN\(NP\)|BMedSci|FFPMRCA|FIEAust|FMedSci|ACNP-BC|FRCPath|WHNP-BC|CPNP-PC|CPNP-AC|ACNS-BC|FRANZCR|CCC-SLP|D\.Sc\.|B\.Sc\.|AGN-BC|BOptom|FASCRS|FHKCOS|PharmD|URMITE|MPharm|DAvMed|B\.Med|M\.S\.|MSocSc|FNP-BC|D’Orth|DFAAPA|FAHIMA|BCACP|BCCCP|BChir|BPhEd|DPhil|DFAPA|DTM&H|FAACT|FAAEM|FAAFP|FACEP|FACMT|FACSM|FEBNM|FESER|FFPHM|FHKAM|FNSCA|FRACP|FRACS|FRCPC|FRCSC|FRSPH|MNAMS|MPhys|MRCPI|MTSBB|MStat|MPhil|Pinto|FACNM|CHPPN|BN-PC|BMTCN|MSHSC|CMSRN|MBChB|FNZSP|FRCPA|DABCC|MAACB|FAANP|CWOCN|ABPP|BPhD|BCPS|BMBS|BSND|Ch B|CHES|CNSC|CNSD|CSCS|DABR|DrPH|DTMH|EBCR|FAAN|FAAO|FAAP|FACP|FACR|FACS|FADA|FCEM|FRAS|FRCA|FRCP|FRCS|MBBS|MHCM|MMHC|MNZM|MNSc|MRCP|MRCS|MSCE|MSCI|MSCS|MSEd|MSPH|MSPT|PsyD|CNMT|CPNP|CCRC|CPON|CCRN|FPCN|MHPE|EBBI|FAHA|BMed|BHSc|FACB|FAMS|APRN|PCCN|MScN|BScN|CRNP|AE-C|NP-C|MMed|MHBA|CRRN|FSRU|FSAR|PA-C|AACC|RHIA|Sr\.|BCh|CBE|ChB|CSP|DDS|DHA|DNS|DMD|DPT|DSc|DVM|EdD|FSB|HFI|LDN|MBA|MBS|MCR|MHA|MHS|MPH|MSE|MSN|OCS|RDN|ScD|SCS|BSc|RPH|BSN|MRM|CPO|CBN|DNP|CPN|OCN|PHN|MEd|CNL|CNS|MLS|MPA|CPH|MsC|FNP|NCS|CCS|AB|BA|BE|BM|BS|CD|DA|DM|DO|JD|LD|MA|MB|MD|ME|MN|MM|MS|OD|RD|RN|PT|UD|FAAHPM|ScD|MC USA|MC USAF|Pharm\.[ ]?D[\.]?|BCOP|FCCP|CDE|BN|CIC";//added more degrees respt to Spirit 54000, 59547, 61055, 62744, 70914
        public const string _degrees = @"B[ ]Hlth[\. ]?Sc[ ]?\(Hons\)( \(Medical Radiation\))?|M\.D\.|M[\.]?B[\.]?Ch[\.]?B[\.]?|FRCS\s?\(Plast\)|MApplSc|MHSc|MB\sBch\sBAO|MBE|SRP\sMCSP|RDMS|MBBChBaO|MDiv|MScA|MSCR|MBBCh|MScN|MSC|BMSc|MHPEd|MBiostats|RNC-MNN|B[\.]?Soc[\.]?(Sc|Sci)[\.]?|BEng \(Mech\., Hons\.\)|MSc(?: DipEpidemiol|)|M[\.]?Med[\.]?(Sci)?|F\.A\.N\.Z\.C\.A\.|DNB( \(Surgery\))?|FRCSEd(\(Orth\))?|AssocDipRadTechn|MPhil\(Ophthal\)|M\.R\.C\.Psych\.|FMH \(Plast\.\)|MPH \(Hons\.?\)|F\.R\.C\.P\.C\.|FRCP \(London\)|BNurs \(Hons\)|FAFRM \(RACP\)|MBBS \(Hons\)|Ph(\s*)(\.)?(\s*)D(\s*)(\.)?(\s*)(?:(\s*)(in)?(\s*)Engineering|)|M[\.]?Sc[\.]?|MMHPE|FRCP \(Edin\)|B\.Sc\. Pharm|DNB \(Orth\)|M\.R\.C\.P\.|MPH \(Hons\)|M\.B\.B\.S\.|F\.R\.C\.P\.|F\.A\.M\.S\.|BSc[ ]?\(Hons\)|MSOphthal|MS \(Orth\)|B[\.]?Optom|M[\.]?Optom|RN-BC|CCRN-K|DipRadTech|CPNP-PC/AC|M\.Sc\.H\.|MSc[ ]PHEC|M\.H\.Sc\.|BSc Pharm|AGPCNP-BC|AGACNP-BC|RT \(MR\)|M\.P\.H\.|FRCP\(C\)|FNP-[B]?C|Pharm\.D candidate|PharmD candidate|FRCPsych|MBioStat|MRCPsych|PhysTher|FEBOPRAS|PPCNP-BC|AsFACAsM|MNursSci|RN\(NP\)|BMedSci|FFPMRCA|FIEAust|FMedSci|ACNP-BC|FRCPath|WHNP-BC|CPNP-PC|CPNP-AC|ACNS-BC|FRANZCR|CCC-SLP|D\.Sc\.|B\.Sc\.|AGN-BC|BOptom|FASCRS|FHKCOS|PharmD|URMITE|MPharm|DAvMed|B\.Med|M\.S\.|MSocSc|FNP-BC|D’Orth|DFAAPA|FAHIMA|BCACP|BCCCP|BChir|BPhEd|DPhil|DFAPA|DTM&H|FAACT|FAAEM|FAAFP|FACEP|FACMT|FACSM|FEBNM|FESER|FFPHM|FHKAM|FNSCA|FRACP|FRACS|FRCPC|FRCSC|FRSPH|MNAMS|MPhys|MRCPI|MTSBB|MStat|MPhil|FACNM|CHPPN|BN-PC|BMTCN|MSHSC|CMSRN|MBChB|FNZSP|FRCPA|DABCC|MAACB|FAANP|CWOCN|ABPP|BPhD|BCPS|BMBS|BSND|Ch B|CHES|CNSC|CNSD|CSCS|DABR|DrPH|DTMH|EBCR|FAAN|FAAO|FAAP|FACP|FACR|FACS|FADA|FCEM|FRAS|FRCA|FRCP|FRCS|MBBS|MHCM|MMHC|MNZM|MNSc|MRCP|MRCS|MSCE|MSCI|MSCS|MSEd|MSPH|MSPT|PsyD|CNMT|CPNP|CCRC|CPON|CCRN|FPCN|MHPE|EBBI|FAHA|BMed|BHSc|FACB|FAMS|APRN|PCCN|MScN|BScN|CRNP|AE-C|NP-C|MMed|MHBA|CRRN|FSRU|FSAR|PA-C|AACC|RHIA|Sr\.|BCh|CBE|ChB|CSP|DDS|DHA|DNS|DMD|DPT|DSc|DVM|EdD|FSB|HFI|LDN|MBA|MBS|MCR|MHA|MHS|MPH|MSE|MSN|OCS|RDN|ScD|SCS|BSc|RPH|BSN|MRM|CPO|CBN|DNP|CPN|OCN|PHN|MEd|CNL|CNS|MLS|MPA|CPH|MsC|FNP|NCS|CCS|AB|BA|BE|BM|BS|CD|DA|DM|DO|JD|LD|MA|MB|MD|ME|MN|MM|MS|OD|RD|RN|PT|UD|FAAHPM|ScD|MC USA|MC USAF|Pharm\.[ ]?D[\.]?|BCOP|FCCP|CDE|BN|CIC|AAHIVP|ACHPN|ACSM-CPT|ACSM-GEI|ANEF|ANP-BC|ANP|AOCNP|ARNP|ATR-BC|BC-DMT|BCIDP|Bsc|CCRN-K|CENP|CHPCN\(c\)|CHSE|CLC|CNE|CNM|CNRN|CPFT|CRE|CSG|CWCN|DRM|DrOphth|DTM&P|EBOPRAS|ENP-BC|FAARC|FACOG|FANMB|FCCM|FCOptom|FESUR|FHFES|FHFSA|FRANZCOG|FRANZCP|FRCR|FSSH|GNC\(c\)|iBSc|KBNM|LPC|MBiostats|MCh|MFM|MHPEd|MHSc|MKes|MMHPE|MPP|Msc|MSOphthal|MT-BC|NCC|NEA-BC|NPD-BC|OB/GYN|PHD|RDMS|RhMSUS|RN-BC|RPharm|RRT-NPS|SGz|SKM|SRP\sMCSP|FRCEM|FRCPCH|PGdip|OCNS|BA[ ]?\(hons\)";//FRCEM AS preediting request added this degree"; Removed Pinto
        public const string _pronouns = @"She|Her|He|Him|They|Them"; //STAMS::459285
        public const string _pronoun = @"she|her|he|him|they|them";
        public const string _prefix = @"dr\.|dr|miss\.|miss|mlle\.|mlle|signorina\.|signorina|señorita\.|señorita|mr\.|mr|mrs\.|mrs|mme\.|mme|signora\.|signora|señora\.|señora|professor|prof\.|prof|Ms\.";
        public const string _oupprefix = @"mr\.|mr|mrs\.|mrs|ms|ms\.|sir|madam|ma\'am|miss|miss\.|dr\.|dr";//|Lt Col|Col|Maj|LTC
        //public const string preposition = @"about|above|across|after|against|along|among|around|at|because of|before|behind|below|beneath|beside(s)|between|beyond|but|by|concerning|despite|down|during|except|excepting|for|from|in|in front of|in spite of|inside|instead of|into|like|near|of|off|on|onto|out|outside|over|past|regarding|since|through|throughout|to|toward|under|underneath|until|up|up to|upon|with|with regard to|with respect to|within|without|without";
        //public const string _preposition = @"aboard|about|above|across|after|against|along|amid|among|anti|around|as|at|before|behind|below|beneath|beside|besides|between|beyond|but|by|concerning|considering|despite|down|during|except|excepting|excluding|following|for|from|in|inside|into|like|minus|near|of|off|on|onto|opposite|outside|over|past|per|plus|regarding|round|save|since|than|through|to|toward|towards|under|underneath|unlike|until|up|upon|versus|via|with|within|without";
        public const string _keywords = @"^((PubChem\s)?key[\s\-]?words?|mots[\s\-]?clés?|schlüsselwörter|parole chiave|palabras clave|abbreviations?|abréviations?|abbreviazione?i?|abreviaturas|abreviación|jel([\s](code|balise|código|etiqueta|classification|classificazione|clasificación)s|codici|)|pacs|index[\s\-]terms?|inchikeys?|termes? d'index|indice dei termini|términos de índice|\[.{3,}\]|Chemical compounds studied in this article|mathematics? subject classification):?\s*"; //spirit 67620 \[\s\-]?
        public const string _keyword = @"^(key[\s\-]?words?\s?[\(]?IIW\s?Thesaurus[\)]?|((PubChem\s)?key[\s\-]?words?|Key Indexing Terms?|Keywords?/phrases?|Search Terms?|Keywords? and Phrases?|mots-clés|mots?[\s\-]?clés?|parole chiave|palabras clave|jel( ?codici| ?codes?| ?balises?| ?códigos| ?etiquetas| ?classifications?| ?classificazione| ?clasificación)?( ?codes?| ?balises| ?codici| ?códigos| ?etiquetas| ?numbers?|)|pacs|msc[^\u002D]$|index[\s\-](term|word)s?|inchikeys?|termes? d'index|indice dei termini|términos de índice|Chemical compounds studied in this article|OCIS|Chemical compounds and substances|Schlüsselwörter|Ключевые слова|关键词|Journal Subject Terms?)\b)[:\.\s\u2013\u002D]*"; //spirit 29716 added |Schlüsselwörter|Ключевые слова|关键词, 55593 //spirit 67620 \[\s\-]?
        public const string _keywordbolditalic = @"(<(b|i)>)?(key[\s\-]?words?\s?[\(]?IIW\s?Thesaurus[\)]?|((PubChem\s)?key[\s\-]?words?|Key Indexing Terms?|Keywords?/phrases?|Search Terms?|Keywords? and Phrases?|mots-clés|mots?[\s\-]?clés?|parole chiave|palabras clave|jel( ?codici| ?codes?| ?balises?| ?códigos| ?etiquetas| ?classifications?| ?classificazione| ?clasificación)?( ?codes?| ?balises| ?codici| ?códigos| ?etiquetas| ?numbers?|)|pacs|msc[^\u002D]$|index[\s\-](term|word)s?|inchikeys?|termes? d'index|indice dei termini|términos de índice|Chemical compounds studied in this article|OCIS|Chemical compounds and substances|Schlüsselwörter|Ключевые слова|关键词|Journal Subject Terms?))(</(b|i)>)?([:\.\s\u2013\u002D]*)(</(b|i)>)?"; 
        public const string _spelledNumbersAll = "(one|two|three|four|five|six|seven|eight|nine|ten|eleven|twelve|thirteen|fourteen|fifteen|sixteen|seventeen|eighteen|nineteen|twenty|thirt(?:y|ies)|fort(?:y|ies)|fift(?:y|ies)|sixt(?:y|ies)|sevent(?:y|ies)|eight(?:y|ies)|ninet(?:y|ies)|hundred|thousand|million|billion|lakh|crore)[s]?";
        public const string _spelledNumbers = "(ten|eleven|twelve|thirteen|fourteen|fifteen|sixteen|seventeen|eighteen|nineteen|twenty|thirt(?:y|ies)|fort(?:y|ies)|fift(?:y|ies)|sixt(?:y|ies)|sevent(?:y|ies)|eight(?:y|ies)|ninet(?:y|ies)|hundred|thousand|million|billion|lakh|crore)[s]?";

        public static string _bibliography_editions = @"editions?|edns?|eds?|Aufl";
        //public static string _bibliography_editors = @"(?:series )?(?:editors?|edits?|eds?|Hrsg[\.]?)|edited by";
        public static string _bibliography_editors = @"(?:series )?(?:editors?\b|edits?\b|eds?\b[\.]?|Hrsg[\.]?)(?: by)?|edited by\b";//PG0431::Selva - Spirit 76315 - Updated.
        //public static string _bibliography_free_word = @"volumes?|vols?|url|und|scopus|p{1,2}|pmid|pmcid|pages?|numbers?|nos?|issues?|issn|iss|isbn|in|http:\//dx\.doi\.org\/|et|edn|edition|aufl|doi|available at:?|article(?: id)?|and|S|Bd[\.]?|&|v\.|" + _bibliography_editors; //add available at:? based on Spirit ID 24204.
        public static string _bibliography_free_word = @"volumes?\b|vols?\b|url\b|und\b|scopus\b|p{1,2}\b|pmid\b|pmcid\b|pubmed pmid\b|pubmed central pmcid\b|pages?\b|numbers?\b|nos?\b|issues?\b|issn\b|iss\b|isbn\b|in\b|http:\//dx\.doi\.org\/\b|et\b|edn\b|edition\b|aufl\b|doi\b|available at:?\b|article(?: id)?\b|and\b|S\b|Bd[\.]?|&|v\.|n\.|" + _bibliography_editors; //add available at:? based on Spirit ID 24204.

        //public static Regex _bibliography_free_text = new Regex(@"^[\.,:;]?[\u00BB\u2019\u201D\u0022\u0027\)\]]?[\.,:;]?[\s\u00A0\u2009]*[\(\[]?([\.,:;\-\\/\u2013\u2010]+|in[:]?|and|&|doi[:]?|pages?[\-\u2013\u2010]?|[p]{1,2}[\.]?|eds?\.?|vols?\.?|nos?\.?)?[\]\)]?[\.,;]?[\s\u00A0\u2009]*[\u00AB\u2018\u201C\u0022\u0027\[\(]?$", RegexOptions.IgnoreCase);
        //public static string _bibliography_free_text = @"^[\.,:;]*[\u00BB\u2018\u2019\u201C\u201D\u0022\u0027\)\]]?([\.,:;][\s\u00A0\u2009]*)*([\.,;\u2026\u22FE][\s\u00A0\u2009]?|and |et |& |und |[ \t])*[\(\[]?([\.,:;\-\\/\u2013\u2010\u2212]+|in[\.]?[\s]?[:]?|and|et|&|und|doi[\s]?[:]?|http:\//dx\.doi\.org\/|pages?[\-\u2013\u2010\u2212]?|[p]{1,2}[\.]?([\s]doi[:])?|(and |et |& |und )?eds?[\.,]*|(and |et |& |und )?editors?|edited by|vols?\.?|volumes?|[v][l]?[\.]?|[n][\.]?|nos?\.?|issues?|article( id)?)?[\]\)]?[\.,:;]?[\s\u00A0\u2009]*[\u00AB\u2018\u201C\u0022\u0027\[\(]?$";
        //[. doi: .] public static string _bibliography_free_text = @"^([\.,:;\u00BB\u2018\u2019\u201C\u201D\u0022\u0027\)\]][\s\u00A0\u2009]*)*([\.,;\u2026\u22FE][\s\u00A0\u2009]*|and[\s\u00A0\u2009]+|et[\s\u00A0\u2009]+|&[\s\u00A0\u2009]+|und[\s\u00A0\u2009]+|[ \t])*[\(\[]?([\.,:;\-\\/\u2013\u2010\u2212]+|in[\.]?[\s]?[:]?|and|et|&|und|doi[\s]?[:]?|http:\//dx\.doi\.org\/|pages?[\-\u2013\u2010\u2212]?|[p]{1,2}[\.]?([\s]doi[:])?|(and[\s\u00A0\u2009]+|et[\s\u00A0\u2009]+|&[\s\u00A0\u2009]+|und[\s\u00A0\u2009]+)?eds?[\.,]*|(and[\s\u00A0\u2009]+|et[\s\u00A0\u2009]+|&[\s\u00A0\u2009]+|und[\s\u00A0\u2009]+)?editors?|edited by|vols?\.?|volumes?|[v][l]?[\.]?|[n][\.]?|nos?\.?|issues?|article( id)?)?[\]\)\.,:;]*[\s\u00A0\u2009]*[\u00AB\u2018\u201C\u0022\u0027\[\(\[]?$";

        const string _bibliography_free_text_a = @"([\u2026\.,:;\(\)\[\]\{\}\u0022\u0027\u00AB\u00BB\u2018\u2019\u201C\u201D]+[ \t\u00A0\u2009]*)?";
        const string _bibliography_free_text_o = @"([\u2026\.,:;\)\]\}\u0022\u0027\u00BB\u2018\u201C]+[ \t\u00A0\u2009]*)?";
        const string _bibliography_free_text_c = @"([ \t\u00A0\u2009]*[\(\[\{\u0022\u0027\u00AB\u2018\u201C]+)?";
        const string _bibliography_free_text_s = @"([\u2026\.,:;][ \t\u00A0\u2009]*|(und|et|and|&)[ \t\u00A0\u2009]*|[ \t\u00A0\u2009]+)?";
        const string _bibliography_free_text_t = @"([\\/\-\u2010\u2212\u2013]+|(volume|vol|vl?)s?|(pages?|[p]{1,2})|(number|no|n)s?|(issue|iss)s?|issn|isbn|in|http:\//dx\.doi\.org\/|(editors?|edits?|eds?|edited by)|doi|article( id)?|pmcid|pmid|scopus|(und|et|and|&))?[\.:]?";
        public static string _bibliography_free_text = string.Format(@"^{0}({1}{2}{4}{3})*{0}$", _bibliography_free_text_a, _bibliography_free_text_s, _bibliography_free_text_o, _bibliography_free_text_c, _bibliography_free_text_t);

        //public static Regex _free_text_expression = new Regex(@"^([\)\]\.]?)([\u201D\u2019\u0027]?)([,;:\.]?)(\s*)(and|#|doi[:]?|isbn[:]?|issn[:]?|\u2013|-|no[\.]?|[\(]?pp?[\.]?|in[:]?|[\(\[]?(ed|editor)s?[\.]?[\]\)]?|edited( by|)|vols?[\.]?|volume|(ed|edn|edition)s?[\.]?|)([,]?)(\s*)([:\(\[\u0027\u2018\u201C]?)$", RegexOptions.IgnoreCase); //Shajiya
        public static Regex _name_punctuation_expression = new Regex(@"^[\.]?\s*?[\.,;:]*\s*(and|und|et|&|)\s*$"); //, RegexOptions.IgnoreCase //38793
        //public static Regex _simple_punctuation_expression = new Regex(@"^[\.,:;]\s*$", RegexOptions.IgnoreCase);

        // 40050
        // public static Regex _emphasis_node = new Regex(@"^(bold|b|fc|fi|fr|italic|i|sc|span|sub|sup|emp|font)$", RegexOptions.IgnoreCase);  //spirit 14340 font added
        public static string _emphasis = @"underline|sup|sub|strike|span|shading|sc|sans-serif|roman|R2L|overline|outline|monospace|italic|i|fr|font|fi|fc|emp|color|caps|bold|b";
        public static string _emphasis1 = @"underline|sup|sub|strike|span|shading|sc|sans-serif|roman|R2L|overline|outline|monospace|italic|i|fr|font|fi|fc|emp|color|caps|bold|b|INS|DEL";

        public static string _emphasisPattern = string.Format(@"^({0})$", _emphasis);
        public static string _emphasisPattern1 = string.Format(@"^({0})$", _emphasis1);

        public static Regex _emphasis_node = new Regex(string.Format(@"^({0})$", _emphasis), RegexOptions.IgnoreCase);

        public const string _editionNumber = @"1st|2nd|3rd|4th|5th|6th|7th|8th|9th";
        public const string _editionText = @"first|second|third|fourth|fifth|sixth|seventh|eighth|ninth";

        public const string _sponsorPrefix = @"Special Funds for(?: the)?|Funding was provided by(?: the)?|supported by(?: the grants? from| research funds from|)(?: the)?|research is supported by(?: the)?|(?:The )authors? gratefully acknowledges?(?: the)?|(?:work is |study is |study was |work was |research is |research was )?supported by(?: the)|sponsored by(?: the)?|support from|financial assistance from|financial support from|received funding from|grant from|Funded by"; //spirit 58883
      //  public const string _sponsorPrefix = @"Special Funds for(?: the)?|Funding was provided by(?: the)?|supported by(?: the grants? from| research funds from|)(?: the)?|research is supported by(?: the)?|The authors gratefully acknowledge(?: the)?|supported by the|sponsored by(?: the)?|support from";
        //  public const string _sponsorPrefix = @"Special Funds for(?: the)?|Funding was provided by(?: the)?|supported by(?: the) grants? from| research funds from|)(?: the)?|research (?:is|was) supported by(?: the)?|The authors? gratefully acknowledges?(?: the)?|supported by the|sponsored by(?: the)?|support from|work (?:is|was) supported by(?: the)?|study (?:is|was) supported by(?: the)?"; //spirit 57588 

        public const string _BookFrontMatter = @"^(acknowledge?ments?|chronology|colophon|contents|copyright(?:[ \-]?page)?|dedication|epigraph|foreword|front[ \-]?matter|frontispiece|half[ \-]?title|half[ \-]?title[ \-]?page|introduction|list[ \-]?of[ \-]?abbreviations?|list[ \-]?of[ \-]?contributors?|list[ \-]?of[ \-]?illustrations?|list[ \-]?of[ \-]?tables?|preface|prologue|series[ \-]?title|series[ \-]?title[ \-]?page|table[ \-]?of[ \-]?contents|title[ \-]?page)$";
        public const string _BookBackMatter = @"^(addendum|afterword|appendix|appendix[ \-]?\w+|appendix[\s]?[\-]?[\s]?\w+|author[ \-]?index|back[ \-]?matter|bibliography|colophon|conclusion|epilogue|extro|glossary|index|notes?|outro|postface|postscript|references?|resources|subject[ \-]?index)$"; //spirit 55241 appendix[\s]?[ \-]?[\s]?\w+ added

        public const string _Indexing_Page_Style = "id";
        public const string _Indexing_Pattern_For_ID = "PatternForID";

        public const string _Crosslink_Figure = @"inline supplementary figures|supplemental figures|supporting figures|online figures|suppl. figures|inline supplementary figure.|supplemental figure.|supporting figure.|online figure.|suppl. figure.|inline supplementary figure|supplemental figure|supporting figure|online figure|suppl. figure|inline supplementary figs|supplemental figs|supporting figs|online figs|suppl. figs|inline supplementary fig.|supplemental fig.|supporting fig.|online fig.|suppl. fig.|inline supplementary fig|supplemental fig|supporting fig|online fig|suppl. fig|supplementary fig|supplementary figs|supplementary figure|supplementary figures|figures|appendix fig.|appendix fig|appendix figs|appendix figure.|appendix figure|appendix figures|fig.|fig|figure|figs.|figs"; //32759
        public const string _Crosslink_Table = @"inline supplementary tables|supplemental tables|supporting tables|online tables|suppl. tables|inline supplementary table.|supplemental table.|supporting table.|online table.|suppl. table.|inline supplementary table|supplemental table|supporting table|online table|suppl. table|inline supplementary tabs|supplemental tabs|supporting tabs|online tabs|suppl. tabs|inline supplementary tab.|supplemental tab.|supporting tab.|online tab.|suppl. tab.|inline supplementary tab|supplemental tab|supporting tab|online tab|suppl. tab|supplementary tab|supplementary tabs|supplementary table|supplementary tables|tables|appendix tab.|appendix tab|appendix tabs|appendix table.|appendix table|appendix tables|tab.|tab|table|tabs.|tabs"; //32759

        public const string _subCaption = @"(^[\s]*[\(\[]?[\s]*([0-9]+|[A-Za-z]|" + _rom + @")[\)\]])"; // 31486

        public const string _styleList = @"^(keyword|List|A1|A2|A3|A4|A5|A6|A7|S1|S2|S3|S4|S5|S6|S7|H1|H2|H3|H4|H5|H6|H7|Float-Caption)$"; // spirit 43510
        public const bool _retainColorInfoInTable = false;

        protected ClientType _clientType = ClientType.Common;
        public ClientType ClientsProfile
        {
            set { this._clientType = value; }
            get { return this._clientType; }
        }

        protected long _error = 0;
        public string ErrorCode
        {
            get { return String.Format("Code: {0}", this._error); }
        }

        protected string _log_string = Path.GetTempFileName();
        public string LogFile
        {
            set { this._log_string = value; }
        }

        public WordtoXmlconversion.JobInfo _pathInfo = null;
               
        public string _lang { get; set; }="en";

        public string _StandardQuery { get; set; }
        public string _StandardQuery_eMFC { get; set; }//222679
        protected bool _MandatoryMeta = false;
        protected bool _NewWordingInStandardQuery = false;
        protected bool _NewWordingInStandardQueryConv = false;
        protected bool _SkipFieldCodeUnlink = true;

        public bool _SkipMandatoryCheck = true;

        public string _clientRefXML = string.Empty;
        public bool _IsClientReferences = false;
        public bool _secwiseLink = false;
       
        public XDocument _xDocHT = null;
        public XmlNamespaceManager _nsmHT = null;

        protected XDocument _doc = null;
        public SpiceBase(XDocument  doc, string lang, ref WordtoXmlconversion.JobInfo pathInfo)
        {
            this._doc = doc;
            this._lang = lang;
           
            if (this._doc != null)
            {
                this._pathInfo = pathInfo;
                
            }
           
        }

       

       
        public class GenBank
        {
            public string patten = string.Empty;
            public string website = string.Empty;
            public string database = string.Empty;
            public GenBank(string pat, string web, string db)
            {
                this.patten = pat;
                this.website = web;
                this.database = db;
            }
        }

       
        public class accessionID
        {
            public string patten = string.Empty;
            public string website = string.Empty;
            public string database = string.Empty;
            public accessionID(string pat, string web, string db)
            {
                this.patten = pat;
                this.website = web;
                this.database = db;
            }
        }

        #region 29767 - Conversion for German & French
        public static string Const_Floats(string lang)
        {
            switch (lang)
            {
                case "fr": return @"supplémentaires information|équation|table|tableau|structure|animations?|encadré|planche|e?vidéos?|figure|projet|photos?|graphe|image|plan|fig|schème|tableaux"; //spirit::41294 added & rearranged  "tableau|e?vidéo|supplémentaires information|structure|planche|projet|plan|graphe|image|figure|fig|équation|encadré" 
                case "de": return @"tabelle|struktur|scheme|schema|platte|bild|abbildung|video|karte|abb|tab|box"; // spirit 32445 tab added //box added - Els_German
                case "it": return @"tabella|struttura|schema|ex-libris|immagine|figura|foto|fig|film|pellicola|casella|video|audio|esm|supplementare information";
                case "es": return @"cuadro|estructura|esquema|plancha|bandeja|imagen|figura|foto|fig|vídeo|esm|tabla";
                //default: return @"supplementary|additional file|video|transcript|table|supplementary information|supporting information|structure|scheme|schema|plate|picture|photo(?:graph|[\s]*image)?|online resource|movie|map|image|illustration|graph|fragment|file|figure|fig|exhibit|excerpt|example|esm|equation|eqn|data(?:\s*set)?|computer[ \-]code|(?:flow )?chart|cartoon|(?:highlight|case)?[\s]?box|audio|appendix(?:[ \-]table|[ \-]figure|[ \-]fig)|annex|anexo|animation|listing|algorithms?|extract|diagram|dataset|sequence|Fig(?:ure|.)?s?[\s]*preview|compound table|posters?|film stills?|case study|supplementary materials?|snippets?|flowcharts?|sheets?|schematic"; // spirit 31398 algorithm addeds. // spirit 33644 fig added in appendix // spirit 39000 diagram added. //spirit::41213 dataset added. //spirit 43972 sequence added // spirit 47388 |Fig(?:ure|.)?s?[\s]*preview added //spirit 48902 chart to (?:flow )?chart //spirit 50477 Posters?,Film stills? added //spirit 53029 (?:highlight|case)?[\s]?added //spirit 54853 (?:\s*set)? added //spirit 56952 case study //spirit 59155 supplementary materials? added //spirit 62007 snippets? added //spirit 62867 flowcharts? added //spirit 63603 |[\s]*image added //spirit 65432 sheets? added //spirit 66453 schematic added
                default: return @"appendix(?:[ \-]table|[ \-]figure|[ \-]fig)|(?:highlight|case)?[\s]?box|textbox|Note|Fig(?:ure|.)?s?[\s]*preview|photo(?:graph|[\s]*image)?|supplementary information|supplementary materials?|supporting information|computer[ \-]code|online resource|(?:flow )?chart|additional file|data(?:\s*set)?|compound table|supplementary|illustration|film stills?|flowcharts?|algorithms?|activity|text|task|case study|transcript|schematic|animation|structure|fragment|equation|sequence|exchanges?|snippets?|picture|cartoon|exhibit|excerpt|example|listing|extract|diagram|dataset|posters?|figure|scheme|schema|sheets?|table|video|plate|annex|audio|anexo|image|movie|graph|file|fig|map|esm|code|appendix|eqn?|eFigure";//PG0431::Selva - SPIRIT 69314 - Updated. // spirit 71965 exchanges? added //Spirit::81388 activity/task. //STAMS::410309 Note added /appendix -/80733
            }
        }

        public static string Const_Supplement(string lang)
        {
            switch (lang)
            {
                case "fr": return @"soutenir la |supplémentaire |supplementary ";
                case "de": return @"soutenir la |supplémentaire ";
                case "it": return @"supporto la |supplementare ";
                case "es": return @"complementarios |apoyo ";
                default: return @"supplementary |suppl[\.]? |supplemental |supporting |inline supplementary |supporting(?:[ \u00A0\u2009]*information)? ";
            }
        }

        public static string Const_Floats_Exp(string lang)
        {
            switch (lang)
            {
                case "fr": return @"vidéo|tableau|structure|table|projet|plan|figure|planche|image|cinéma|matériel|carte|graphe|exposé|matériaux supplémentaires éléctroniques|diagramme|organigramme|encadré|audio|supplémentaires information";
                case "de": return @"video|tabelle|tab|struktur|schema|platte|bild|film|material|karte|map|graph|abbildung|abb|zeigen|diagramm|kasten|box|audio";
                case "it": return @"tabella|struttura|schema|ex-libris|immagine|figura|foto|fig|film|pellicola|casella|video|audio|esm|supplementare information";
                case "es": return @"vídeo|cuadro|estructura|esquema|plancha|bandeja|imagen|película|material|mapa|gráfico|figura|foto|fig|exposición|esm|diagrama|esquema|tabla|caja|enmarcada|audio";
                default: return @"additional file|video|transcript|table|supplementary information|supporting information|structure|scheme|schema|plate|picture|online resource|movie|map|image|illustration|graph|fragment|file|figure|exhibit|excerpt|esm|data|computer code|chart|box|audio|appendix|animation";
            }
        }

        public static string Const_Statements(string lang)
        {
            switch (lang)
            {
                case "fr": return @"théorème|remarque|proposition|épreuve|note|lemme|hypothèse|définition|corollaries|corollaire";
                case "de": return @"aussage|beweis|lemma|hypothese|corollarie";
                case "it": return @"teorema|osservazione|proposta|prova|nota|lemma|ipotesi|definizione|corollario";
                case "es": return @"teorema|observación|propuesta|prueba|nota|lema|hipótesis|definició?o?ne?s?|corolario";
                default: return @"theorem|remark|proposition|properties|proof|problem|note|lemma|hypothes[ie]s|example|definition|corollaries|Corollary|conjecture|claim|case|axiom|assumption|algorithm|property";
            }
        }

        public static string Const_Feature(string lang)
        {
            switch (lang)
            {
                case "fr": return "inscription";
                case "de": return "Auflisten";
                case "it": return "listato";
                case "es": return "listado";
                default: return "listing|List";
            }
        }

        public static string Bibliography_Title(string lang)
        {
            switch (lang)
            {
                case "fr": return @"web références?|choisi références?|références?|litératures? citées|chapitre références?|bibliographie|bibliografia";
                case "de": return @"web referenze?n?|ausgewählt referenze?|referenze?|literatur zitiert|Kapitel referenze?|bibliographie|literatur";
                case "it": return @"web riferimento?|selezionato riferimento?|riferimento|letterature citato|capitolo riferimento?|bibliographie";
                case "es": return @"web referencias?|seleccionado referencias?|referencias|literaturas citadas|capítulo referencias?|bibliographie|bibliografía|páginas web de interés";////Changes due to the 68941 issue feedback
                default: return @"web references?|selected references?|relevant websites?|references? (?:&|and) notes?|references? (?:&|and) bibliography|references?|reference list|literatures? cited|further readings?|chapter references|chapter further reading|chapter bibliography|bibliography|additional reading|suggested resources?";
            }
        }

        //public static string Const_Bibliography(string lang)
        //{
        //    switch (lang)
        //    {
        //        case "fr": return "bibliographie";
        //        case "de": return "bibliographie";
        //        case "it": return "bibliografia";
        //        case "es": return "bibliografía";
        //        default: return "bibliography";
        //    }
        //}

        public static string Const_BookBackMatter(string lang)
        {
            switch (lang)
            {
                case "fr": return @"appendice|appendice[ \-]?\w|bibliographie|conclusion|note|références";
                case "de": return @"anhang|anhang[ \-]?\w+|bibliographie|schlussfolgerung|referenze";
                case "it": return @"appendice|appendice[ \-]?\w+|bibliografia|conclusione|nota|riferimento";
                case "es": return @"apéndice|apéndice[ \-]?\w+|bibliografía|conclusiones|nota|referencias";
                default: return @"^(addendum|afterword|appendix|appendix[ \-]?\w+|author[ \-]?index|back[ \-]?matter|bibliography|colophon|conclusion|epilogue|extro|glossary|index|notes?|outro|postface|postscript|references?|resources|subject[ \-]?index)$";
            }
        }

        public static void Const_Names(ref string names, string lang)
        {
            switch (lang)
            {
                case "fr":
                    names = Regex.Replace(names, @"\b(et al)\b", "et coll", RegexOptions.IgnoreCase);
                    names = Regex.Replace(names, " (and) ", " et ", RegexOptions.IgnoreCase);
                    names = Regex.Replace(names, " & ", " et ", RegexOptions.IgnoreCase);
                    break;

                case "de":
                    names = Regex.Replace(names, @"\b(et al)\b", "et al", RegexOptions.IgnoreCase);
                    names = Regex.Replace(names, " (and) ", " und ", RegexOptions.IgnoreCase);
                    break;

                case "it":
                   names = Regex.Replace(names, " (and) ", " et ", RegexOptions.IgnoreCase);
                    names = Regex.Replace(names, " & ", " et ", RegexOptions.IgnoreCase);
                    break;

                case "es":
                    names = Regex.Replace(names, @"\b(et al)\b", "et coll", RegexOptions.IgnoreCase);
                    names = Regex.Replace(names, " (and) ", " y ", RegexOptions.IgnoreCase);
                    names = Regex.Replace(names, " & ", " y ", RegexOptions.IgnoreCase);
                    break;
            }
        }

        public static string Const_Question(string lang) // spirit 30760
        {
            switch (lang)
            {
                case "fr": return @"des questions|question|Problème|problèmes|des exercices|exercice";
                case "de": return @"Fragen|Frage|Probleme|Problem|Übungen|Übung";
                case "it": return @"domanda|le domande|problema|i problemi|esercizi|esercizio";
                case "es": return @"pregunta|Preguntas|problemas|problema|ejercicio";
                default: return @"questions?|ques?|problems?|exercises?";
            }
        }

        public static string Eq_citations(string lang) // 36400
        {
            switch (lang)
            {
                case "de": return @"Gleichung|Gl";
                default: return @"reaction equation|summation|relation|regression|reaction|formula|expression|equ|equation|eqn|eqs|eq\.|eq|condition";
            }
        }

        public static string Section_citations(string lang) // 36379
        {
            switch (lang)
            {
                case "de": return @"Abschnitt|Abschn";
                default: return @"subheading|subsection|section|heading|sect|sec";
            }
        }

        public static string Example_citations(string lang) // 46811
        {
            switch (lang)
            {
                case "de": return @"beispiel";
                default: return @"example.|example|exa|examp|examples";
            }
        }

        #endregion

   
    }
}
