using System;
using System.Collections.Generic;
using System.Text;

namespace WordtoXmlconversion
{
    public static class GlobalV
    {
        public static string _tableColumnHeadStyle = "table-head";
        public static string _tableColumnHeadColor = "00CCFF";
        public static  string _sbond = "\u25AC";
        public static string _dbond = "\u3013"; // \u2550
        public static string _tbond = "\u2630"; // \u2630
        public static string _ssbond = "\u2212"; // \u2212
        //public static string oldreferenceapi = @"https://sps-apps.sps.co.in/refconv";
        //public static string affiliationapi = @"https://sps-apps.sps.co.in/grobid/api/processAffiliations";

        public static string referenceapi = @"https://sps-apps.straive.com/refconv";
        public static string affiliationapi = @"https://acp-uat.straive.com/api/processAffiliations";
        public static List<string> lstSymbolFontName = new List<string>() { "Symbol", "SSymbol", "TheSansMonoConSemiLight", "Wingdings", "Mathematical Pi", "Mathematical Pi 1", "MathematicalPi 1", "MathematicalPi-One", "Mathematical Pi 2", "MathematicalPi 2", "MathematicalPi-Two", "Mathematical Pi 3", "MathematicalPi 3", "MathematicalPi-Three", "Mathematical Pi 4", "MathematicalPi 4", "MathematicalPi-Four", "Mathematical Pi 5", "MathematicalPi 5", "MathematicalPi-Five", "Mathematical Pi 6", "MathematicalPi 6", "MathematicalPi-Six", "Map Symbols", "Math Ext", "MathPack", "Math Pack", "Monotype Sorts", "MS Mincho", "MT Extra", "SymbolPS", "Arial Narrow Special G1", "Arial Special G1", "Times New Roman Special G1", "Wingding2", "Wingding 2", "Wingdings 2", "Wingdings3", "Wingdings 3", "Zapf Dingbats", "ZapfDingbats", "Times NR Greek MT", "Symbol Tiger Expert", "Symbol Tiger", "WL GreekTimes Ancient", "Webdings", "Mathematica1" };
        public static List<string> lstConsecutiveTags = new List<string>() { "i", "b", "sup", "sub" };
        //public static string _regExFloat = string.Format(@"^\s*(?:\u007B\u007B(?:.*?[^\u007B\u007D])\u007D\u007D[\s]*)?(((?i)(?:{3}|)({0}|{4})[s]?[\.]?(?-i))[ \u00A0\u2009]*({1})(?:{2}({1}))?[^,;\w]?)([ \u00A0\u2009]*(above|below|top|bottom|left|right|[a-zA-Z])[\.]?)?(?:\s*$|\s+|\(|\:|\-)", WordtoXmlconversion.SpiceBase.Const_Floats("en"), WordtoXmlconversion.SpiceBase._num_simple, WordtoXmlconversion.SpiceBase._seph, WordtoXmlconversion.SpiceBase.Const_Supplement("en"), "Scheme|Tweet");
        public static string _regExFloat = string.Format(@"^\s*(?:\u007B\u007B(?:.*?[^\u007B\u007D])\u007D\u007D[\s]*)?(((?i)(?:{3}|)({0}|{4})[s]?[\.]?(?-i))[ \u00A0\u2009\u002D]*({1})(?:{2}({1}))?[^;\w]?)([ \u00A0\u2009]*(above|below|top|bottom|left|right)[\.]?)?(?:\s*$|\s+|\(|\:|\-)", WordtoXmlconversion.SpiceBase.Const_Floats("en"), WordtoXmlconversion.SpiceBase._num_simple, WordtoXmlconversion.SpiceBase._seph, WordtoXmlconversion.SpiceBase.Const_Supplement("en"), "Scheme|Tweet");
        public static string acsserver = @"https://nodijats.straive.com/bits-acs/cvservicexml";//@"https://ae2uat.straive.com/bits-acs/cvservice";//@"https://nodijats.straive.com/bits-acs/cvservice";
        public static string dtdserver = @"https://acp-uat.straive.com/acsparser/";//@"https://nodiuat.straive.com/acsparser";
        public static string spixserver = @"https://acp-uat.straive.com/global-api/spix_check_uat";//@"https://alison.straive.com/global-api/spix_check_uat";
        public static string jatsspixserver = @"https://soppdyvmapp021.straive.com/service/api/process/spix";
        public static string Frontierspixserver = @"https://acpdata-uat.straive.com/acp_support/spix_frontier";
        public static string jats14server = @"https://nodijats.straive.com/bits-acs/cvservicexml";//@"https://ae2uat.straive.com/bits-acs/cvservice";//@"https://nodijats.straive.com/bits-acs/cvservice";
        public static string jats14dtdserver = @"https://soppdyvmapp021.straive.com/service/api/process/parse";
        public static string jats14MSCTYPELlk = @"https://acp-qa.straive.com/acs_support/ACSJournal_Lookup";
        public static string Frontierdtdserver = @"https://acpdata-uat.straive.com/acp_support/parser_frontier";
        public static string sectionXpath = "//sec1/title/i/b | //sec1/title/b/i | //sec1/title/b | //sec1/title/i | //sec1/title | //sec2/title/i/b | //sec2/title/b/i | //sec2/title/b | //sec2/title/i | //sec2/title | //sec3/title/i/b | //sec3/title/b/i | //sec3/title/b | //sec3/title/i | //sec3/title | //sec4/title/i/b | //sec4/title/b/i | //sec4/title/b | //sec4/title/i | //sec4/title | //sec5/title/i/b | //sec5/title/b/i | //sec5/title/b | //sec5/title/i | //sec5/title | //sec6/title/i/b | //sec6/title/b/i | //sec6/title/b | //sec6/title/i | //sec6/title";
    }
}
