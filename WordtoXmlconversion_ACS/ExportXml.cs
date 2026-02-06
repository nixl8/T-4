using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading;
using System.Xml.Linq;
using System.Xml.XPath;
using System.Diagnostics;
using System.Xml;
using Newtonsoft.Json.Linq;
using System.Collections;
using System.Xml.Schema;
using System.Net;
using System.Runtime.CompilerServices;
using RestSharp;
using System.IO.Compression;
using RestSharp.Extensions;
using ZipFile = System.IO.Compression.ZipFile;
using DocumentFormat.OpenXml.Vml;
using Path = System.IO.Path;
using System.Text.Json;
using static WordtoXmlconversion.ExportXml;
using DocumentFormat.OpenXml.Office2016.Drawing.ChartDrawing;
using System.ComponentModel;
using static WordtoXmlconversion.getfilecls;



namespace WordtoXmlconversion
{
    public partial class ExportXml : WordtoXmlconversion.SpiceBase
    {
        public enum XmlType { ODNB_OUP, OHO_OUP, ORC_OUP, ORO_OUP, ORE_OUP, OBO_OUP, BENZ_OUP, GAO_OUP, GMO_OUP, BITS_OUP, OUP, DocBook, DocBook_CABI, DocBook_KoganPage, JATS, JATS_AAAS, JATS_Akademiai, JATS_Brill, NLM_Brill, JATS_Hindawi, JATS_InTech, JATS_SCJATS, JATS_OUP, JATS_RCNi, JATS_LWW, JATS_ASHA, JATS_MIT, BITS, BITS_OASIS, BITS_Brill, BITS_TaylorAndFrancis, TBF_TaylorAndFrancis, Springer, Elsevier, BITS_CUP, Shoreline, CIndex, Cengage, CengageNOW, LexisNexis, ASM, WileyML3G, RSC, Pearson, Pearson_UK, HTML5, NLM3_InTech, NLM_LWW, NLM_MTS, NLM_MUP, NLM_INCE, BITS_Benjamins, JATS_Benjamins, NLM3_SAE, LWW_Books, JATS_SAE, JATS_ACS, SAE_Books, JATS_Frontiers, ASM_SCBITS, RSC_SCBITS, JATS_CUP, JLE, BITS_CABI, BITS_ACSBooks, JATS_PLOS, MCGRAWHILL, JBL, JATS_F1000, JATS_CABI, WTCO, Thieme, JATS_MTS, JATS_14 }
        XmlNamespaceManager _nsm = null;
        protected XNamespace _mml = "http://www.w3.org/1998/Math/MathML";

        public enum DocType { Xml2Doc, Doc2Xml }
        public enum DeltaType { Delete, Comments, ProcessingInstructions }
        public enum Position { FrontOutside, FrontInside, BackInside, BackOutside }
        public enum TableType { CALS, XHTML, NISO }
        public enum EmphasisType { Individual = 1, Joint = 2 }
        public enum ColumnWidthType { Points, Percentage, Asterisk }
        public enum EntityType { Decimal, Hexadecimal, UTF8 }
        public enum CellAlign { Cell, Column, Both }

        XDocument _doc = null;
        Version _3g_version = null;
        ExportXml_Ext ext = null;
        public static List<string> _retainCharacterStyle = new List<string>();

        public string Language
        {
            set { this._lang = value; }
        }

        string _dtd = String.Empty;
        public string DTD
        {
            set { this._dtd = value; }
        }

        string _user = string.Empty;
        public string UserType
        {
            set { this._user = value; }
        }

        string _client = string.Empty;
        public string Client
        {
            set { this._client = value; }
        }
        string _MtExtraMath = null;
        string _MtFunction = null;
        string _MtGreekLowerCase = null;
        string _MtGreekUppercaseCase = null;
        string _MtVariable = null;
        string _MtVector = null;
        string _MtUserOne = null;
        string _MtUserTwo = null;
        string _MtText = null;

        int _InlineShape = 0;
        int _MathType = 0;
        int _TextMath = 0;

        bool _headerOnly = false;
        public bool HeaderOnlyXml
        {
            get { return this._headerOnly; }
            set { this._headerOnly = value; }
        }

        bool _styletoXMLOnly = false;
        public bool StyletoXMLOnly
        {
            get { return this._styletoXMLOnly; }
            set { this._styletoXMLOnly = value; }
        }

        bool _AAHeader = false;
        public bool AAHeader
        {
            get { return this._AAHeader; }
            set { this._AAHeader = value; }
        }
        protected bool _addQueryCategory = false;
        protected bool _isNumbered = false;
        protected string _citationStyle = "[]";
        protected List<string> _externalBibliographyFile = new List<string>();
        protected List<string> _externalFile = new List<string>();
        protected List<string> _indexBookmark = new List<string>();

        protected string _fillAuthorAsInMs = string.Empty;
        protected string _operatorSpacingSymbol = "\u00A0";
        protected bool _bCaptureArticleCollection = false;//Spirit 56584
        protected bool _bLocSort = true;//Spirit 60020
        public bool _isS5Required = false; //STAMS #: 288516
        public bool CheckcommentinContrib;
        protected bool _isSpiceLiveExportXML = false;
        protected string _xsdError = string.Empty;
        protected List<string> _URSLog = new List<string>();


        public string AidValue()
        {
            string aid = this._pathInfo.ACID;
            return aid;
        }

        public string CidValue()
        {
            string cid = this._pathInfo.ISBN == "???" ? this._pathInfo.JBID : this._pathInfo.ISBN;
            return cid;
        }



        public ExportXml(XDocument xDoc, string Lang, ref WordtoXmlconversion.JobInfo pathInfo)
            : base(xDoc, Lang, ref pathInfo)
        {
            this._doc = xDoc;
            this._pathInfo = pathInfo;
            this.Client = pathInfo.Client;
            this.DTD = pathInfo.DTD;
        }

        //public ExportXml(Word._Application app, ref Spice3G.PathInfos pathInfo, string lang, bool interact, ref Spice3G.Utilities.Log log)
        //    : base(app.ActiveDocument, lang, interact, ref pathInfo, log)
        //{
        //    this._app = app;
        //    this._ranges = new Spice3G.Utilities.Ranges(this._doc, this._interact);
        //}

        public bool SaveAsXml(string xmlFileName)
        {

            try
            {

                switch (this._client)
                {
                    case "ACS":
                        switch (this._dtd)
                        {
                            case "ACS-v103f":
                            case "ACS-v103g":
                                return this.GetIt(xmlFileName, XmlType.JATS_ACS, TableType.CALS, EmphasisType.Individual, CellAlign.Column, ColumnWidthType.Percentage);
                        }
                        break;
                    case "JATS14":
                        switch (this._dtd)
                        {
                            case "JATS_JATS14":                            
                                return this.GetIt(xmlFileName, XmlType.JATS_14, TableType.CALS, EmphasisType.Individual, CellAlign.Column, ColumnWidthType.Percentage);
                        }
                        break;

                    case "FRONTIERS":
                        switch (this._dtd)
                        {
                            case "JATS_Frontiers":                            
                                return this.GetIt(xmlFileName, XmlType.JATS_Frontiers, TableType.XHTML, EmphasisType.Individual, CellAlign.Cell, ColumnWidthType.Percentage);
                        }
                        break;
                    case "AAAS":
                        switch (this._dtd)
                        {
                            case "JATS_ArchiveArticle":
                            case "JATS_ArticleAuthoring":
                            case "JATS_JournalPublishing":
                            case "JATS_ArchiveArticle_MathML":
                            case "JATS_JournalPublishing_MathML":
                                return this.GetIt(xmlFileName, XmlType.JATS_AAAS, TableType.XHTML, EmphasisType.Individual, CellAlign.Cell, ColumnWidthType.Percentage);
                        }
                        break;

                    case "Akadémiai":
                    case "Akademiai":
                        switch (this._dtd)
                        {
                            case "JATS_ArchiveArticle":
                            case "JATS_ArticleAuthoring":
                            case "JATS_JournalPublishing":
                            case "JATS_ArchiveArticle_MathML":
                            case "JATS_JournalPublishing_MathML":
                                return this.GetIt(xmlFileName, XmlType.JATS_Akademiai, TableType.XHTML, EmphasisType.Individual, CellAlign.Cell, ColumnWidthType.Percentage);
                        }
                        break;

                    case "ASHA":
                        switch (this._dtd)
                        {
                            case "JATS_ArchiveArticle":
                            case "JATS_ArticleAuthoring":
                            case "JATS_JournalPublishing":
                            case "JATS_ArchiveArticle_MathML":
                            case "JATS_JournalPublishing_MathML":
                                return this.GetIt(xmlFileName, XmlType.JATS_ASHA, TableType.XHTML, EmphasisType.Individual, CellAlign.Cell, ColumnWidthType.Percentage);
                        }
                        break;

                    case "ASM_Handbook":
                        switch (this._dtd)
                        {
                            case "HANDBK":
                                return this.GetIt(xmlFileName, XmlType.ASM, TableType.CALS, EmphasisType.Individual, CellAlign.Cell, ColumnWidthType.Percentage);

                            case "SC_BITS": //spirit 57814
                                return this.GetIt(xmlFileName, XmlType.ASM_SCBITS, TableType.XHTML, EmphasisType.Individual, CellAlign.Cell, ColumnWidthType.Percentage);
                        }
                        break;


                    case "BITS":
                        switch (this._dtd)
                        {
                            case "BITS_2":
                                return this.GetIt(xmlFileName, XmlType.BITS, TableType.XHTML, EmphasisType.Individual, CellAlign.Cell, ColumnWidthType.Percentage);

                            case "BITS_OASIS_2":
                                return this.GetIt(xmlFileName, XmlType.BITS_OASIS, TableType.XHTML, EmphasisType.Individual, CellAlign.Cell, ColumnWidthType.Percentage);
                        }
                        break;

                    case "Brill":
                    case "Brill_Journals":
                    case "Emerlad_Publishing":
                        switch (this._dtd)
                        {
                            case "JATS_ArchiveArticle":
                            case "JATS_ArticleAuthoring":
                            case "JATS_JournalPublishing":
                            case "JATS_ArchiveArticle_MathML":
                            case "JATS_JournalPublishing_MathML":
                                return this.GetIt(xmlFileName, XmlType.JATS_Brill, TableType.XHTML, EmphasisType.Individual, CellAlign.Cell, ColumnWidthType.Percentage);
                            case "NLM_JournalPublishing":
                                return this.GetIt(xmlFileName, XmlType.NLM_Brill, TableType.XHTML, EmphasisType.Individual, CellAlign.Cell, ColumnWidthType.Percentage);
                        }
                        break;

                    case "Brill_Book":
                        switch (this._dtd)
                        {
                            case "BITS":
                                return this.GetIt(xmlFileName, XmlType.BITS_Brill, TableType.XHTML, EmphasisType.Individual, CellAlign.Cell, ColumnWidthType.Percentage);
                        }
                        break;

                    case "CABI":
                        switch (this._dtd)
                        {
                            case "BITS":
                                return this.GetIt(xmlFileName, XmlType.BITS_CABI, TableType.XHTML, EmphasisType.Individual, CellAlign.Cell, ColumnWidthType.Percentage);
                            case "DocBook_5":
                            case "DocBook_5.0":
                                return this.GetIt(xmlFileName, XmlType.DocBook_CABI, TableType.CALS, EmphasisType.Individual, CellAlign.Cell, ColumnWidthType.Percentage);
                        }
                        break;
                    case "CABI_Journals":
                        switch (this._dtd)
                        {
                            case "JATS_ArchiveArticle":
                            case "JATS_ArticleAuthoring":
                            case "JATS_JournalPublishing":
                            case "JATS_ArchiveArticle_MathML":
                            case "JATS_Archiving_1_3_MathML": //235719
                            case "JATS_JournalPublishing_MathML":
                                return this.GetIt(xmlFileName, XmlType.JATS_CABI, TableType.XHTML, EmphasisType.Individual, CellAlign.Cell, ColumnWidthType.Percentage);
                        }
                        break;
                    case "CIndex": // 2014-09-14
                        switch (this._dtd)
                        {
                            case "BITS":                // 2016-11-26
                            case "DocBook_5":           // 2014-11-26
                            case "DocBook_5.0":         // 2014-11-26
                            case "NLM_Book_2.3":
                            case "NLM_Book_3.0":
                            case "LWW_BITS": //Redmine #:225934
                            case "LWW_Consolidated":    // 2016-02-25
                            case "OxChapML":            //29/5/2020
                            case "OUP_OxChapML":            //29/5/2020
                                return this.GetIt(xmlFileName, XmlType.CIndex, TableType.CALS, EmphasisType.Individual, CellAlign.Cell, ColumnWidthType.Percentage);
                            case "OUP_BITS_Index":
                            case "BITS_OASIS_2":        // 2016-11-26
                                return this.GetIt(xmlFileName, XmlType.CIndex, TableType.NISO, EmphasisType.Individual, CellAlign.Cell, ColumnWidthType.Percentage);
                            case "BITS_1.0":
                                return this.GetIt(xmlFileName, XmlType.CIndex, TableType.XHTML, EmphasisType.Individual, CellAlign.Cell, ColumnWidthType.Percentage);
                            case "xConstructDTD_v2.6":            //29/5/2020
                                return this.GetIt(xmlFileName, XmlType.CIndex, TableType.CALS, EmphasisType.Individual, CellAlign.Cell, ColumnWidthType.Percentage);
                            case "jblearning"://19 Apr 2021 Prema added
                                return this.GetIt(xmlFileName, XmlType.CIndex, TableType.CALS, EmphasisType.Individual, CellAlign.Cell, ColumnWidthType.Percentage);
                            case "A++V2.4":
                                return this.GetIt(xmlFileName, XmlType.CIndex, TableType.CALS, EmphasisType.Joint, CellAlign.Column, ColumnWidthType.Percentage);

                            case "ART540":
                            case "ART550":
                            case "ART560":
                            case "BOOK540":
                            case "BOOK550":
                            case "BOOK560":
                                return this.GetIt(xmlFileName, XmlType.CIndex, TableType.CALS, EmphasisType.Individual, CellAlign.Cell, ColumnWidthType.Percentage);
                            case "BOOK570":
                                return this.GetIt(xmlFileName, XmlType.CIndex, TableType.CALS, EmphasisType.Individual, CellAlign.Cell, ColumnWidthType.Percentage);
                            case "NIL":
                            case "XHTML5":
                                return this.GetIt(xmlFileName, XmlType.CIndex, TableType.XHTML, EmphasisType.Individual, CellAlign.Cell, ColumnWidthType.Asterisk);

                            case "WileyML3G_2.0":
                                return this.GetIt(xmlFileName, XmlType.CIndex, TableType.CALS, EmphasisType.Individual, CellAlign.Column, ColumnWidthType.Percentage);
                        }
                        break;

                    case "CUP":
                        switch (this._dtd)
                        {
                            case "BITS":
                            case "BITS_HE":
                            case "BITS_Books":
                            case "BITS_New":
                            case "BITS_HENew":
                                return this.GetIt(xmlFileName, XmlType.BITS_CUP, TableType.NISO, EmphasisType.Individual, CellAlign.Both, ColumnWidthType.Percentage);

                        }
                        break;
                    case "Cengage":
                        switch (this._dtd)
                        {
                            case "CenDocXML_2.4.2":
                                return this.GetIt(xmlFileName, XmlType.Cengage, TableType.CALS, EmphasisType.Individual, CellAlign.Cell, ColumnWidthType.Points);

                            case "CNOW":
                            case "CNOW_1.0":
                                return this.GetIt(xmlFileName, XmlType.CengageNOW, TableType.CALS, EmphasisType.Individual, CellAlign.Cell, ColumnWidthType.Points);
                        }
                        break;

                    case "CUP_Journals": //spirit 65884
                        switch (this._dtd)
                        {
                            case "CUP-JATS":
                            case "CUP-JATS_1.2":
                                return this.GetIt(xmlFileName, XmlType.JATS_CUP, TableType.XHTML, EmphasisType.Individual, CellAlign.Cell, ColumnWidthType.Percentage);
                        }
                        break;

                    case "Elsevier_Books":
                        switch (this._dtd)
                        {
                            case "BOOK540":
                            case "BOOK550":
                            case "BOOK560":
                            case "BOOK570":
                                this._addQueryCategory = true; //27070
                                return this.GetIt(xmlFileName, XmlType.Elsevier, TableType.CALS, EmphasisType.Individual, CellAlign.Cell, ColumnWidthType.Percentage);
                        }
                        break;

                    case "Elsevier_Conversion":
                    case "Elsevier_German":
                    case "Elsevier_French":
                        switch (this._dtd)
                        {
                            case "ART540":
                            case "ART550":
                            case "ART560":
                            case "BOOK540":
                            case "BOOK550":
                            case "BOOK560":
                                this._addQueryCategory = true;
                                return this.GetIt(xmlFileName, XmlType.Elsevier, TableType.CALS, EmphasisType.Individual, CellAlign.Cell, ColumnWidthType.Percentage);
                        }
                        break;

                    case "Elsevier_MRW":

                        switch (this._dtd)
                        {
                            case "BOOK540":
                            case "BOOK550":
                            case "BOOK560":
                                this._addQueryCategory = true;
                                return this.GetIt(xmlFileName, XmlType.Elsevier, TableType.CALS, EmphasisType.Individual, CellAlign.Cell, ColumnWidthType.Percentage);
                            case "BOOK570":
                                this._addQueryCategory = true;
                                return this.GetIt(xmlFileName, XmlType.Elsevier, TableType.CALS, EmphasisType.Individual, CellAlign.Cell, ColumnWidthType.Percentage);
                        }
                        break;

                    case "Elsevier_NAHS_Journals":
                    case "Elsevier_NAHS_Journals_IN":
                    case "Elsevier_SaT_Journals":
                    case "Elsevier_SaT_Journals_IN":


                        switch (this._dtd)
                        {
                            case "ART540":
                            case "ART550":
                            case "ART560":
                            case "ART570":
                                this._addQueryCategory = true;
                                return this.GetIt(xmlFileName, XmlType.Elsevier, TableType.CALS, EmphasisType.Individual, CellAlign.Cell, ColumnWidthType.Percentage);
                        }
                        break;

                    case "Elsevier_Serials":
                        switch (this._dtd)
                        {
                            case "ART540":
                            case "ART550":
                            case "ART560":
                                this._addQueryCategory = true;
                                return this.GetIt(xmlFileName, XmlType.Elsevier, TableType.CALS, EmphasisType.Individual, CellAlign.Cell, ColumnWidthType.Percentage);
                        }
                        break;

                    case "DocBook":
                        switch (this._dtd)
                        {
                            case "DocBook_5":
                            case "DocBook_5.0":
                                return this.GetIt(xmlFileName, XmlType.DocBook, TableType.CALS, EmphasisType.Individual, CellAlign.Cell, ColumnWidthType.Percentage);
                        }
                        break;

                    case "InTech":
                        switch (this._dtd)
                        {
                            case "JATS_InTech":
                                return this.GetIt(xmlFileName, XmlType.JATS_InTech, TableType.XHTML, EmphasisType.Individual, CellAlign.Cell, ColumnWidthType.Percentage);

                            case "NLM3_InTech":
                                return this.GetIt(xmlFileName, XmlType.NLM3_InTech, TableType.XHTML, EmphasisType.Individual, CellAlign.Cell, ColumnWidthType.Percentage);
                        }
                        break;

                    case "PLOS":
                        switch (this._dtd)
                        {
                            case "JATS_JournalPublishing_1.1d3":
                                return this.GetIt(xmlFileName, XmlType.JATS, TableType.XHTML, EmphasisType.Individual, CellAlign.Cell, ColumnWidthType.Percentage);
                        }
                        break;

                    case "JATS":
                        switch (this._dtd)
                        {
                            case "JATS_ArchiveArticle":
                            case "JATS_ArticleAuthoring":
                            case "JATS_JournalPublishing":
                            case "JATS_ArchiveArticle_MathML":
                            case "JATS_JournalPublishing_MathML":
                            case "JATS_JournalPublishing_MathML_1.3":
                            case "JLE_NLM_Archiving":
                                return this.GetIt(xmlFileName, XmlType.JATS, TableType.XHTML, EmphasisType.Individual, CellAlign.Cell, ColumnWidthType.Percentage);
                        }
                        break;
                    
                    case "Thieme":
                        switch (this._dtd)
                        {
                            case "ThiemeXSD":
                                return this.GetIt(xmlFileName, XmlType.Thieme, TableType.XHTML, EmphasisType.Individual, CellAlign.Cell, ColumnWidthType.Percentage);
                        }
                        break;
                    case "JLE":
                        switch (this._dtd)
                        {
                            case "NLM_Archiving":
                                return this.GetIt(xmlFileName, XmlType.JLE, TableType.XHTML, EmphasisType.Individual, CellAlign.Cell, ColumnWidthType.Percentage);
                        }
                        break;

                    case "LWW":
                        switch (this._dtd)
                        {
                            case "NLM_ArchiveArticle":
                            case "NLM_ArticleAuthoring":
                            case "NLM_JournalPublishing":
                                return this.GetIt(xmlFileName, XmlType.NLM_LWW, TableType.XHTML, EmphasisType.Individual, CellAlign.Cell, ColumnWidthType.Percentage);

                            case "JATS_ArchiveArticle":
                            case "JATS_ArticleAuthoring":
                            case "JATS_JournalPublishing":
                            case "JATS_ArchiveArticle_MathML":
                            case "JATS_JournalPublishing_MathML":
                                return this.GetIt(xmlFileName, XmlType.JATS_LWW, TableType.XHTML, EmphasisType.Individual, CellAlign.Cell, ColumnWidthType.Percentage);
                            case "LWW_Consolidated":
                                return this.GetIt(xmlFileName, XmlType.LWW_Books, TableType.XHTML, EmphasisType.Individual, CellAlign.Cell, ColumnWidthType.Percentage);
                        }
                        break;

                    case "LWW_Books":
                        switch (this._dtd)
                        {
                            case "LWW_Consolidated":
                            case "BITS":
                                return this.GetIt(xmlFileName, XmlType.LWW_Books, TableType.XHTML, EmphasisType.Individual, CellAlign.Cell, ColumnWidthType.Percentage);
                        }
                        break;

                    case "RCNi":
                        switch (this._dtd)
                        {
                            case "JATS_ArchiveArticle":
                            case "JATS_ArticleAuthoring":
                            case "JATS_JournalPublishing":
                            case "JATS_ArchiveArticle_MathML":
                            case "JATS_JournalPublishing_MathML":
                                return this.GetIt(xmlFileName, XmlType.JATS_RCNi, TableType.XHTML, EmphasisType.Individual, CellAlign.Cell, ColumnWidthType.Percentage);
                        }
                        break;

                    case "Hindawi":
                        switch (this._dtd)
                        {
                            case "HindawiXSD":
                                return this.GetIt(xmlFileName, XmlType.JATS_Hindawi, TableType.XHTML, EmphasisType.Individual, CellAlign.Cell, ColumnWidthType.Percentage);
                        }
                        break;

                    case "INCE":
                        switch (this._dtd)
                        {
                            case "NLM_Archiving":
                            case "NLM_ArchiveArticle":
                            case "NLM_ArticleAuthoring":
                            case "NLM_JournalPublishing":
                                return this.GetIt(xmlFileName, XmlType.NLM_INCE, TableType.XHTML, EmphasisType.Individual, CellAlign.Cell, ColumnWidthType.Percentage);
                        }
                        break;

                    case "KoganPage":
                        switch (this._dtd)
                        {
                            case "DocBook_5":
                            case "DocBook_5.0":
                                return this.GetIt(xmlFileName, XmlType.DocBook_KoganPage, TableType.CALS, EmphasisType.Individual, CellAlign.Cell, ColumnWidthType.Percentage);
                        }
                        break;

                    case "LexisNexis":


                        switch (this._dtd)
                        {
                            //case "EF&P":
                            //case "PSL":
                            case "PLUTO_v017":
                            case "PLUTO_v018":
                            case "Treatise_v021":
                            case "Precedent":
                                return this.GetIt(xmlFileName, XmlType.LexisNexis, TableType.CALS, EmphasisType.Joint, CellAlign.Cell, ColumnWidthType.Asterisk);
                        }
                        break;

                    case "MIT":
                        switch (this._dtd)
                        {
                            case "JATS_ArchiveArticle":
                            case "JATS_ArticleAuthoring":
                            case "JATS_JournalPublishing":
                            case "JATS_ArchiveArticle_MathML":
                            case "JATS_JournalPublishing_MathML":
                            case "SCJATS":
                                return this.GetIt(xmlFileName, XmlType.JATS_MIT, TableType.XHTML, EmphasisType.Individual, CellAlign.Cell, ColumnWidthType.Percentage);
                                //case "SCJATS":
                                //    return this.GetIt(xmlFileName, XmlType.JATS_SCJATS, TableType.XHTML, EmphasisType.Individual, CellAlign.Cell, ColumnWidthType.Percentage, bOneXml,  bprevalidation);
                        }
                        break;

                    case "SAE": //spirit 37984  
                    case "SAE_Journals": //spirit 54954
                        switch (this._dtd)
                        {
                            case "NLM_Archiving":
                            case "NLM_ArchiveArticle":
                            case "NLM_ArticleAuthoring":
                            case "NLM_JournalPublishing":
                            case "NLM3_SAE":
                            //case "JATS_SAE":
                            case "NLM_Book_3.0": //42838
                                return this.GetIt(xmlFileName, XmlType.NLM3_SAE, TableType.XHTML, EmphasisType.Individual, CellAlign.Cell, ColumnWidthType.Percentage);

                            case "JATS_SAE": //spirit 44598
                                return this.GetIt(xmlFileName, XmlType.JATS_SAE, TableType.XHTML, EmphasisType.Individual, CellAlign.Cell, ColumnWidthType.Percentage);
                        }
                        break;

                    case "SAE_Books": //spirit 44186
                        switch (this._dtd)
                        {
                            case "NLM_Book_3.0":
                                return this.GetIt(xmlFileName, XmlType.SAE_Books, TableType.CALS, EmphasisType.Individual, CellAlign.Cell, ColumnWidthType.Percentage);
                        }
                        break;

                    case "MTS":
                        switch (this._dtd)
                        {
                            case "NLM_Archiving":
                            case "NLM_ArchiveArticle":
                            case "NLM_ArticleAuthoring":
                            case "NLM_JournalPublishing":
                                return this.GetIt(xmlFileName, XmlType.NLM_MTS, TableType.XHTML, EmphasisType.Individual, CellAlign.Cell, ColumnWidthType.Percentage);
                            case "JATS_ArchiveArticle":
                                return this.GetIt(xmlFileName, XmlType.JATS_MTS, TableType.XHTML, EmphasisType.Individual, CellAlign.Cell, ColumnWidthType.Percentage);
                        }
                        break;

                    case "MUP":
                        switch (this._dtd)
                        {
                            case "NLM_Archiving":
                            case "NLM_ArchiveArticle":
                            case "NLM_ArticleAuthoring":
                            case "NLM_JournalPublishing":
                                return this.GetIt(xmlFileName, XmlType.NLM_MUP, TableType.XHTML, EmphasisType.Individual, CellAlign.Cell, ColumnWidthType.Percentage);
                        }
                        break;

                    case "OUP":
                        switch (this._dtd)
                        {
                            case "GMO_OxEncyclML":
                                return this.GetIt(xmlFileName, XmlType.GMO_OUP, TableType.CALS, EmphasisType.Individual, CellAlign.Cell, ColumnWidthType.Percentage);
                            case "GAO_OxEncyclML":
                                return this.GetIt(xmlFileName, XmlType.GAO_OUP, TableType.CALS, EmphasisType.Individual, CellAlign.Cell, ColumnWidthType.Percentage);
                            case "BENZ_OxEncyclML":
                                return this.GetIt(xmlFileName, XmlType.BENZ_OUP, TableType.CALS, EmphasisType.Individual, CellAlign.Cell, ColumnWidthType.Percentage);
                            case "ODNB_OxEncyclML":
                                return this.GetIt(xmlFileName, XmlType.ODNB_OUP, TableType.CALS, EmphasisType.Individual, CellAlign.Cell, ColumnWidthType.Percentage);
                            case "ORE_OxEncyclML":
                                return this.GetIt(xmlFileName, XmlType.ORE_OUP, TableType.CALS, EmphasisType.Individual, CellAlign.Cell, ColumnWidthType.Percentage);
                            case "ORO_OxEncyclML":
                                return this.GetIt(xmlFileName, XmlType.ORO_OUP, TableType.CALS, EmphasisType.Individual, CellAlign.Cell, ColumnWidthType.Percentage);
                            case "OHO_OxEncyclML":
                                return this.GetIt(xmlFileName, XmlType.OHO_OUP, TableType.CALS, EmphasisType.Individual, CellAlign.Cell, ColumnWidthType.Percentage);
                            case "ORC_OxEncyclML":
                                return this.GetIt(xmlFileName, XmlType.ORC_OUP, TableType.CALS, EmphasisType.Individual, CellAlign.Cell, ColumnWidthType.Percentage);

                            case "OxChapML":
                            case "OxEncyclML":
                            case "OxLawML":
                                return this.GetIt(xmlFileName, XmlType.OUP, TableType.CALS, EmphasisType.Individual, CellAlign.Cell, ColumnWidthType.Percentage);
                            case "OxStructML":
                                return this.GetIt(xmlFileName, XmlType.OBO_OUP, TableType.CALS, EmphasisType.Individual, CellAlign.Cell, ColumnWidthType.Percentage);

                            case "JATS_ArchiveArticle":
                            case "JATS_ArticleAuthoring":
                            case "JATS_JournalPublishing":
                            case "JATS_ArchiveArticle_MathML":
                            case "JATS_JournalPublishing_MathML":
                                return this.GetIt(xmlFileName, XmlType.JATS_OUP, TableType.XHTML, EmphasisType.Individual, CellAlign.Cell, ColumnWidthType.Percentage);
                            case "BITS_OASIS_2":
                                return this.GetIt(xmlFileName, XmlType.BITS_OUP, TableType.XHTML, EmphasisType.Individual, CellAlign.Cell, ColumnWidthType.Percentage);
                        }
                        break;

                    case "OUP_Journals":
                        switch (this._dtd)
                        {
                            case "SCJATS":
                            case "JATS_JournalPublishing_1.2":
                                return this.GetIt(xmlFileName, XmlType.JATS_SCJATS, TableType.XHTML, EmphasisType.Individual, CellAlign.Cell, ColumnWidthType.Percentage);
                        }
                        break;

                    case "F1000":
                        switch (this._dtd)
                        {
                            case "JATS_JournalPublishing_1.2":
                                return this.GetIt(xmlFileName, XmlType.JATS_F1000, TableType.XHTML, EmphasisType.Individual, CellAlign.Cell, ColumnWidthType.Percentage);
                        }
                        break;

                    case "RSC":
                        switch (this._dtd)
                        {
                            case "RSCART38":
                                return this.GetIt(xmlFileName, XmlType.RSC, TableType.CALS, EmphasisType.Individual, CellAlign.Cell, ColumnWidthType.Percentage);
                        }
                        break;
                    case "RSC_Books":
                        switch (this._dtd)
                        {
                            case "SC_BITS": ////179854
                                return this.GetIt(xmlFileName, XmlType.RSC_SCBITS, TableType.XHTML, EmphasisType.Individual, CellAlign.Cell, ColumnWidthType.Percentage);
                        }
                        break;

                    case "Springer_Journals":
                    case "Springer_BMC_Journals":
                    case "Springer_Books":
                    case "Springer_MRW":
                    case "Springer_Palgrave":
                    case "Springer_Apress":
                        switch (this._dtd)
                        {
                            case "A++V2.4":
                                this._addQueryCategory = true;
                                return this.GetIt(xmlFileName, XmlType.Springer, TableType.CALS, EmphasisType.Joint, CellAlign.Column, ColumnWidthType.Percentage);
                        }
                        break;
                    case "ACS_Books":
                        switch (this._dtd)
                        {
                            case "BITS_1.0":
                                return this.GetIt(xmlFileName, XmlType.BITS_ACSBooks, TableType.XHTML, EmphasisType.Individual, CellAlign.Cell, ColumnWidthType.Percentage);
                        }
                        break;
                    case "MCGRAWHILL":
                        switch (this._dtd)
                        {
                            case "xConstructDTD_v2.6":
                                return this.GetIt(xmlFileName, XmlType.MCGRAWHILL, TableType.CALS, EmphasisType.Individual, CellAlign.Cell, ColumnWidthType.Percentage);
                        }
                        break;
                    case "JBL":
                        switch (this._dtd)
                        {
                            case "jblearning":
                                return this.GetIt(xmlFileName, XmlType.JBL, TableType.CALS, EmphasisType.Individual, CellAlign.Cell, ColumnWidthType.Percentage);
                        }
                        break;
                    case "WTCO":
                        switch (this._dtd)
                        {
                            case "tei-epidoc":
                                return this.GetIt(xmlFileName, XmlType.WTCO, TableType.CALS, EmphasisType.Individual, CellAlign.Cell, ColumnWidthType.Percentage);
                        }
                        break;
                    case "TaylorAndFrancis":
                        switch (this._dtd)
                        {
                            case "TFB":
                                return this.GetIt(xmlFileName, XmlType.TBF_TaylorAndFrancis, TableType.CALS, EmphasisType.Individual, CellAlign.Column, ColumnWidthType.Percentage);
                            case "BITS":
                            case "BITS_OASIS_2":
                                return this.GetIt(xmlFileName, XmlType.BITS_TaylorAndFrancis, TableType.CALS, EmphasisType.Individual, CellAlign.Cell, ColumnWidthType.Percentage);//153876-Column to cell
                            case "BITS_BOOK2_1":
                                return this.GetIt(xmlFileName, XmlType.BITS_TaylorAndFrancis, TableType.XHTML, EmphasisType.Individual, CellAlign.Cell, ColumnWidthType.Percentage);
                        }
                        break;

                    case "WKAP_Shoreline": // 2014-09-02
                        switch (this._dtd)
                        {
                            case "Abstract_Judgment":
                            case "Case":
                            case "Case_Block":
                            case "Commentary_Block":
                            case "Commentary_Chapter":
                            case "Release":
                            case "Legislation":
                                return this.GetIt(xmlFileName, XmlType.Shoreline, TableType.CALS, EmphasisType.Joint, CellAlign.Cell, ColumnWidthType.Percentage);
                        }
                        break;

                    case "Wiley":
                    case "Wiley_AGU_Journals":
                    case "Wiley_Book":
                    case "Wiley_Book_PD":
                    case "Wiley_Book_GR":
                    case "Wiley_Book_GE":
                    case "Wiley_Book_PCG":
                    case "Wiley_Conversion":
                    case "Wiley_Journals_SPS":
                    case "Wiley_MRW":
                    case "Wiley_German":
                    case "Wiley_Dummies":
                    case "Wiley_Book_Conversion":
                        //this._track = DeltaType.Comments;

                        switch (this._dtd)
                        {
                            case "WileyML3G_1.0.3":
                            case "WileyML3G_2.0":
                                return this.GetIt(xmlFileName, XmlType.WileyML3G, TableType.CALS, EmphasisType.Individual, CellAlign.Column, ColumnWidthType.Percentage);
                        }
                        break;
                    case "Wiley_Journals":
                    case "Wiley_Journals_IN"://173622
                    case "Wiley_Journals_Conversion":
                        switch (this._dtd)
                        {
                            case "WileyML3G_1.0.3":
                            case "WileyML3G_2.0":
                                return this.GetIt(xmlFileName, XmlType.WileyML3G, TableType.CALS, EmphasisType.Individual, CellAlign.Column, ColumnWidthType.Percentage);
                        }
                        break;
                    case "Pearson":
                        switch (this._dtd)
                        {
                            case "NIL":
                            case "HTML5":
                            case "PXE_XHTML5":
                                return this.GetIt(xmlFileName, XmlType.Pearson, TableType.XHTML, EmphasisType.Individual, CellAlign.Cell, ColumnWidthType.Asterisk);
                        }
                        break;

                    case "Pearson_UK": //204947 [STAMS: 153222]
                        switch (this._dtd)
                        {
                            case "NIL":
                                return this.GetIt(xmlFileName, XmlType.Pearson_UK, TableType.CALS, EmphasisType.Individual, CellAlign.Cell, ColumnWidthType.Asterisk);
                        }
                        break;

                    case "Benjamins":
                        switch (this._dtd)
                        {
                            case "Benjamins_BITS":
                                return this.GetIt(xmlFileName, XmlType.BITS_Benjamins, TableType.XHTML, EmphasisType.Individual, CellAlign.Cell, ColumnWidthType.Percentage);
                            case "Benjamins_JATS":
                                return this.GetIt(xmlFileName, XmlType.JATS_Benjamins, TableType.XHTML, EmphasisType.Individual, CellAlign.Cell, ColumnWidthType.Percentage);
                        }
                        break;


                }

                Console.WriteLine("Yet to implement!");
            }
            catch(Exception ex)
            {
                Console.WriteLine(ex.StackTrace);
                return false;
            }

            return false;
        }



        private bool GetIt(string xmlFileName, XmlType xmlType, TableType tableType, EmphasisType emphasisType, CellAlign alignUsing, ColumnWidthType columnWidthTypeInColspec)
        {

            try
            {
                string xml = File.ReadAllText(xmlFileName);
                xml = xml.Replace("<ACPMML><math>", "<math>").Replace("</math></ACPMML>", "</math>");
                xml = xml.Replace("<math>", "<ACPMML><math>").Replace("<math ", "<ACPMML><math ").Replace("</math>", "</math></ACPMML>");
                #region Regex For Table Figure remove from Bold Tag
                
                xml = Regex.Replace(xml, @"(\<font)([^<>]+?)(\s+)(\/\>)(\1\2\>)", "$5 ", RegexOptions.IgnoreCase);
                xml = Regex.Replace(xml, @"(\<b\>)(s\d+([a-z])?)(\.|\,|\:|\;)(\<\/b\>)", "$1$2$5$4",RegexOptions.IgnoreCase);
                xml = Regex.Replace(xml, @"(\<\/font\>)(\<font)([^<>]+?)(\s+)(\/\>)", " $1", RegexOptions.IgnoreCase);
                xml = Regex.Replace(xml, @"(\<p([^<>]+?)\>)(\s*)(<(b|i)>)", "$1$4", RegexOptions.IgnoreCase);
                xml = Regex.Replace(xml, @"(?<!(\<p(\s*)((class|style)(\s*)=(\s*)""(Table|Figure)(_Caption""))?(\s*)(aid(\s*)=(\s*)""(\d+)"")(\s*)((class|style)(\s*)=(\s*)""(Table|Figure)(_Caption""))?\>))(\<b\>)((Tab|Fig|Sch|Eq(n)?)(\.)?(le|ure|eme|uation)?(s)?(\s*)(\.)?(\s*)(\(|\[)((\d+(\s*)((-|\,|(\,)?(\s*)and|\u2014|\u2013|\u2012|\u002D)(\s*)\d+)?)((\s*)(-|\,|(\,)?(\s*)and|\u2014|\u2013|\u2012|\u002D)(\s*)\d+((-|\,|(\,)?(\s*)and|\u2014|\u2013|\u2012|\u002D)(\s*)\d+)?)*)(\)|\]))", "$22$21", RegexOptions.IgnoreCase);
                xml = Regex.Replace(xml, @"(?<!(\<p(\s*)((class|style)(\s*)=(\s*)""(Table|Figure)(_Caption""))?(\s*)(aid(\s*)=(\s*)""(\d+)"")(\s*)((class|style)(\s*)=(\s*)""(Table|Figure)(_Caption""))?\>))(\<b\>)(\(|\[)?((Tab|Fig|Sch|Eq(n)?)(\.)?(le|ure|eme|uation)?(s)?(\s*)(\.)?(\s*)(\(|\[)?((\d+(\s*)((-|\,|(\,)?(\s*)and|\u2014|\u2013|\u2012|\u002D)(\s*)\d+)?)((\s*)(-|\,|(\,)?(\s*)and|\u2014|\u2013|\u2012|\u002D)(\s*)\d+((-|\,|(\,)?(\s*)and|\u2014|\u2013|\u2012|\u002D)(\s*)\d+)?)*))(\)|\])?", "$21$22</b>$23$21$50", RegexOptions.IgnoreCase);
                //xml = Regex.Replace(xml, @"(?<!(\<p(\s*)((class|style)(\s*)=(\s*)""(Table|Figure)(_Caption""))?(\s*)(aid(\s*)=(\s*)""(\d+)"")(\s*)((class|style)(\s*)=(\s*)""(Table|Figure)(_Caption""))?\>))(\<b\>)((\(|\[)?(Tab|Fig|Sch|Eq(n)?)(\.)?(le|ure|eme|uation)?(s)?(\s*)(\.)?(\s*)(\(|\[)?((\d+((-|\,|(\,)?(\s*)and|\u2014|\u2013|\u2012|\u002D)(\s*)\d+)?)((-|\,|(\,)?(\s*)and|\u2014|\u2013|\u2012|\u002D)(\s*)\d+((-|\,|(\,)?(\s*)and|\u2014|\u2013|\u2012|\u002D)(\s*)\d+)?)*)(\)|\])?)", "$22$21", RegexOptions.IgnoreCase);
                xml = Regex.Replace(xml, @"(?<!(\<p(\s*)((class|style)(\s*)=(\s*)""(Table|Figure)(_Caption""))?(\s*)(aid(\s*)=(\s*)""(\d+)"")(\s*)((class|style)(\s*)=(\s*)""(Table|Figure)(_Caption""))?\>))(\<b\>)((Competing interests|Data and Materials availability|Supporting Information|Supplementary Information|Supplemental Materials)?(\s*)(Tab|Fig|Sch|Eq(n)?)(\.)?(le|ure|eme|uation)?(s)?(\s*)(\.)?(\s*)(\(|\[)(((s)\d+[a-z]?(\s*)((-|\,|(\,)?(\s*)and|\u2014|\u2013|\u2012|\u002D)(\s*)(s)\d+[a-z]?)?)((\s*)(-|\,|(\,)?(\s*)and|\u2014|\u2013|\u2012|\u002D)(\s*)(s)\d+[a-z]?((-|\,|(\,)?(\s*)and|\u2014|\u2013|\u2012|\u002D)(\s*)(s)\d+[a-z]?)?)*)(\)|\]))", "$22$21", RegexOptions.IgnoreCase);
                xml = Regex.Replace(xml, @"(?<!(\<p(\s*)((class|style)(\s*)=(\s*)""(Table|Figure)(_Caption""))?(\s*)(aid(\s*)=(\s*)""(\d+)"")(\s*)((class|style)(\s*)=(\s*)""(Table|Figure)(_Caption""))?\>))(\<b\>)(\(|\[)?((Competing interests|Data and Materials availability|Supporting Information|Supplementary Information|Supplemental Materials)?(\s*)(Tab|Fig|Sch|Eq(n)?)(\.)?(le|ure|eme|uation)?(s)?(\s*)(\.)?(\s*)(\(|\[)?(((s)\d+[a-z]?(\s*)((-|\,|(\,)?(\s*)and|\u2014|\u2013|\u2012|\u002D)(\s*)(s)\d+[a-z]?)?)((\s*)(-|\,|(\,)?(\s*)and|\u2014|\u2013|\u2012|\u002D)(\s*)(s)\d+[a-z]?((-|\,|(\,)?(\s*)and|\u2014|\u2013|\u2012|\u002D)(\s*)(s)\d+[a-z]?)?)*))(\)|\])?", "$21$22</b>$23$21$58", RegexOptions.IgnoreCase);
                //xml = Regex.Replace(xml, @"(?<!(\<p(\s*)((class|style)(\s*)=(\s*)""(Table|Figure)(_Caption""))?(\s*)(aid(\s*)=(\s*)""(\d+)"")(\s*)((class|style)(\s*)=(\s*)""(Table|Figure)(_Caption""))?\>))(\<b\>)(\(|\[)?((Competing interests|Data and Materials availability|Supporting Information|Supplementary Information|Supplemental Materials)?(\s*)(Tab|Fig|Sch|Eq(n)?)(\.)?(le|ure|eme|uation)?(s)?(\s*)(\.)?(\s*)(\(|\[)?(((s)\d+[a-z]?((-|\,|(\,)?(\s*)and|\u2014|\u2013|\u2012|\u002D)(\s*)(s)\d+[a-z]?)?)((-|\,|(\,)?(\s*)and|\u2014|\u2013|\u2012|\u002D)(\s*)(s)\d+[a-z]?((-|\,|(\,)?(\s*)and|\u2014|\u2013|\u2012|\u002D)(\s*)(s)\d+[a-z]?)?)*))(\)|\])?", "$21$22</b>$23$21$56", RegexOptions.IgnoreCase);
                xml = Regex.Replace(xml, @"(?<!(\<p(\s*)((class|style)(\s*)=(\s*)""(Table|Figure)(_Caption""))?(\s*)(aid(\s*)=(\s*)""(\d+)"")(\s*)((class|style)(\s*)=(\s*)""(Table|Figure)(_Caption""))?\>))(\<b\>)((Competing interests|Data and Materials availability|Supporting Information|Supplementary Information|Supplemental Materials)?(\s*)(Tab|Fig|Sch|Eq(n)?)(\.)?(le|ure|eme|uation)?(s)?(\s*)(\.)?(\s*)(\(|\[)(((s)?\d+[a-z]?(\s*)((-|\,|(\,)?(\s*)and|\u2014|\u2013|\u2012|\u002D)(\s*)(s)?\d+[a-z]?)?)((\s*)(-|\,|(\,)?(\s*)and|\u2014|\u2013|\u2012|\u002D)(\s*)(s)?\d+[a-z]?((-|\,|(\,)?(\s*)and|\u2014|\u2013|\u2012|\u002D)(\s*)(s)?\d+[a-z]?)?)*)(\)|\]))", "$22$21", RegexOptions.IgnoreCase);
                xml = Regex.Replace(xml, @"(?<!(\<p(\s*)((class|style)(\s*)=(\s*)""(Table|Figure)(_Caption""))?(\s*)(aid(\s*)=(\s*)""(\d+)"")(\s*)((class|style)(\s*)=(\s*)""(Table|Figure)(_Caption""))?\>))(\<b\>)(\(|\[)?((Competing interests|Data and Materials availability|Supporting Information|Supplementary Information|Supplemental Materials)?(\s*)(Tab|Fig|Sch|Eq(n)?)(\.)?(le|ure|eme|uation)?(s)?(\s*)(\.)?(\s*)(\(|\[)?(((s)?\d+[a-z]?(\s*)((-|\,|(\,)?(\s*)and|\u2014|\u2013|\u2012|\u002D)(\s*)(s)?\d+[a-z]?)?)((\s*)(-|\,|(\,)?(\s*)and|\u2014|\u2013|\u2012|\u002D)(\s*)(s)?\d+[a-z]?((-|\,|(\,)?(\s*)and|\u2014|\u2013|\u2012|\u002D)(\s*)(s)?\d+[a-z]?)?)*))(\)|\])?", "$21$22</b>$23$21$58", RegexOptions.IgnoreCase);
                xml = Regex.Replace(xml, @"((Tab|Fig|Sch|Eq(n)?)(\.)?(le|ure|eme|uation)?(s)?(\s*))(\<b\>)((s)?(\d+))([a-z])?(\</b\>)(((\s*)((\,)?(\s*)and|-|\u2014|\u2013|\u2012|\u002D|\,|\;|\:)(\s*))(\<b\>)((s)?(\d+))([a-z])?(\<\/b\>))?", "$1$9$8$12$13$15$22$21$25$26", RegexOptions.IgnoreCase);
                xml = Regex.Replace(xml, @"((Tab|Fig|Sch|Eq(n)?)(\.)?(le|ure|eme|uation)?(s)?(\s*))(\<b\>)((s)?(\d+))([a-z])?((\s*)((\,)?(\s*)and|-|\u2014|\u2013|\u2012|\u002D|\,|\;|\:)(\s*))((s)?(\d+))([a-z])?(\<\/b\>)", "$1$9$8$12$23$13$19$8$22$23", RegexOptions.IgnoreCase);
                xml = Regex.Replace(xml, @"(?<!(\<p(\s*)((class|style)(\s*)=(\s*)""(Table|Figure)(_Caption""))?(\s*)(aid(\s*)=(\s*)""(\d+)"")(\s*)((class|style)(\s*)=(\s*)""(Table|Figure)(_Caption""))?\>))(\<b\>)(\(|\[)?(Competing interests|Data and Materials availability|Supporting Information|Supplementary Information|Supplemental Materials|Supplementary CIF data-(\d+)|Note(\s*)(\d+))(\)|\])?(\<\/b\>)", "$22$21$23$28$27", RegexOptions.IgnoreCase);
                //xml = Regex.Replace(xml, @"(\.|\,|\:|\;)(\s+)((\<sup\>)((\d+((\s*)(-|\,|\u2014|\u2013|\u2012|\u002D|(\,)?(\s*)and)?(\s*)(\d+))?)((\s*)(-|\,|\u2014|\u2013|\u2012|\u002D|(\,)?(\s*)and)?(\s*)(\d+)((\s*)(-|\,|\u2014|\u2012|\u002D|\u2013|(\,)?(\s*)and)?(\s*)(\d+))?)*)(\<\/sup\>)(\s+))", "$1$3");
                xml = Regex.Replace(xml, @"(\.|\,|\:|\;)(\s+)(\<sup\>\d+([^<>]+?)\<\/sup\>(\s+))", "$1$3");
                xml = Regex.Replace(xml, @"(\<(b|i)\>)((Tab|Fig|Sch|Eq(n)?)(\.)?(le|ure|eme|uation)?(s)?(\s*)(\.)?)(<\/\2>)", "$3");
                xml = Regex.Replace(xml, @"(\.|\,|\:|\;)(\<(b|i)\>)(\s+)", "$1$4$2");
                xml = Regex.Replace(xml, @"(\<(b|i|sc)\>)(\.|\,|\:|\;)(\s+)", "$3$4$1");
                xml = Regex.Replace(xml, @"(\d+)(\s*)(\u2013|\u2012)(\s*)(\d+)", "$1$3$5");
                xml = Regex.Replace(xml, @"(\<(b|i|sc)\>)(\t|\s+)?(\<\/\2\>)", "$3");
                xml = Regex.Replace(xml, @"(\<\/(b|i|sc)\>)(\.|\:|\,|\;)(\<\/p\>)", "$3$1$4");
                xml = Regex.Replace(xml, @"(\<\/(b|i|sc)\>)(\s+)(\<\2\>)", "$3");
                xml = Regex.Replace(xml, @"(\<\/(b|i|sc)\>)(\<\2\>)", "");
                xml = Regex.Replace(xml, @"(\<\/(b|i|sc)\>)(\<\2\>)", "");
                xml = Regex.Replace(xml, @"(\<(b|i|sc)\>)(\<\/\2\>)", "");
                xml = Regex.Replace(xml, @"(\<(b|i|sc)\>)(\<\/\2\>)", "");
                xml = Regex.Replace(xml, @"(\s+)(\<(b|i|sc)\>)", "$2$1");
                xml = Regex.Replace(xml, @"(\s+)(\<(b|i|sc)\>)", "$2$1");
                xml = Regex.Replace(xml, @"(\<(b|i|sc)\>)(\t)", "$3$1");
                xml = Regex.Replace(xml, @"(\<(b|i|sc)\>)([-]+)(\<\/\2>)", "$3");
                xml = Regex.Replace(xml, @"\<(math|b|i|sc)([^<>]+?)?\>\<\/\1\>", "");
                xml = Regex.Replace(xml, @"(\.|\:|\,|\;)(\s+)(\<\/p\>)", "$1$3");
                xml = Regex.Replace(xml, @"(?<!(\<p(\s*)((class|style)(\s*)=(\s*)""(Table|Figure)(_Caption""))?(\s*)(aid(\s*)=(\s*)""(\d+)"")(\s*)((class|style)(\s*)=(\s*)""(Table|Figure)(_Caption""))?\>))(\<b\>)((Tab|Fig|Sch|Eq(n)?)(\.)?(le|ure|eme|uation)?(s)?(\s*)(\.)?(\s*)(\(|\[)((\d+(\s*)((-|\,|(\,)?(\s*)and|\u2014|\u2013|\u2012|\u002D)(\s*)\d+)?)((\s*)(-|\,|(\,)?(\s*)and|\u2014|\u2013|\u2012|\u002D)(\s*)\d+((-|\,|(\,)?(\s*)and|\u2014|\u2013|\u2012|\u002D)(\s*)\d+)?)*)(\)|\]))", "$22$21", RegexOptions.IgnoreCase);
                xml = Regex.Replace(xml, @"(?<!(\<p(\s*)((class|style)(\s*)=(\s*)""(Table|Figure)(_Caption""))?(\s*)(aid(\s*)=(\s*)""(\d+)"")(\s*)((class|style)(\s*)=(\s*)""(Table|Figure)(_Caption""))?\>))(\<b\>)(\(|\[)?((Tab|Fig|Sch|Eq(n)?)(\.)?(le|ure|eme|uation)?(s)?(\s*)(\.)?(\s*)(\(|\[)?((\d+(\s*)((-|\,|(\,)?(\s*)and|\u2014|\u2013|\u2012|\u002D)(\s*)\d+)?)((\s*)(-|\,|(\,)?(\s*)and|\u2014|\u2013|\u2012|\u002D)(\s*)\d+((-|\,|(\,)?(\s*)and|\u2014|\u2013|\u2012|\u002D)(\s*)\d+)?)*))(\)|\])?", "$21$22</b>$23$21$52", RegexOptions.IgnoreCase);
                //xml = Regex.Replace(xml, @"(?<!(\<p(\s*)((class|style)(\s*)=(\s*)""(Table|Figure)(_Caption""))?(\s*)(aid(\s*)=(\s*)""(\d+)"")(\s*)((class|style)(\s*)=(\s*)""(Table|Figure)(_Caption""))?\>))(\<b\>)((\(|\[)?(Tab|Fig|Sch|Eq(n)?)(\.)?(le|ure|eme|uation)?(s)?(\s*)(\.)?(\s*)(\(|\[)?((\d+((-|\,|(\,)?(\s*)and|\u2014|\u2013|\u2012|\u002D)(\s*)\d+)?)((-|\,|(\,)?(\s*)and|\u2014|\u2013|\u2012|\u002D)(\s*)\d+((-|\,|(\,)?(\s*)and|\u2014|\u2013|\u2012|\u002D)(\s*)\d+)?)*)(\)|\])?)", "$22$21", RegexOptions.IgnoreCase);
                xml = Regex.Replace(xml, @"(?<!(\<p(\s*)((class|style)(\s*)=(\s*)""(Table|Figure)(_Caption""))?(\s*)(aid(\s*)=(\s*)""(\d+)"")(\s*)((class|style)(\s*)=(\s*)""(Table|Figure)(_Caption""))?\>))(\<b\>)((Competing interests|Data and Materials availability|Supporting Information|Supplementary Information|Supplemental Materials)?(\s*)(Tab|Fig|Sch|Eq(n)?)(\.)?(le|ure|eme|uation)?(s)?(\s*)(\.)?(\s*)(\(|\[)(((s)\d+[a-z]?(\s*)((-|\,|(\,)?(\s*)and|\u2014|\u2013|\u2012|\u002D)(\s*)(s)\d+[a-z]?)?)((\s*)(-|\,|(\,)?(\s*)and|\u2014|\u2013|\u2012|\u002D)(\s*)(s)\d+[a-z]?((-|\,|(\,)?(\s*)and|\u2014|\u2013|\u2012|\u002D)(\s*)(s)\d+[a-z]?)?)*)(\)|\]))", "$22$21", RegexOptions.IgnoreCase);
                xml = Regex.Replace(xml, @"(?<!(\<p(\s*)((class|style)(\s*)=(\s*)""(Table|Figure)(_Caption""))?(\s*)(aid(\s*)=(\s*)""(\d+)"")(\s*)((class|style)(\s*)=(\s*)""(Table|Figure)(_Caption""))?\>))(\<b\>)(\(|\[)?((Competing interests|Data and Materials availability|Supporting Information|Supplementary Information|Supplemental Materials)?(\s*)(Tab|Fig|Sch|Eq(n)?)(\.)?(le|ure|eme|uation)?(s)?(\s*)(\.)?(\s*)(\(|\[)?(((s)\d+[a-z]?(\s*)((-|\,|(\,)?(\s*)and|\u2014|\u2013|\u2012|\u002D)(\s*)(s)\d+[a-z]?)?)((\s*)(-|\,|(\,)?(\s*)and|\u2014|\u2013|\u2012|\u002D)(\s*)(s)\d+[a-z]?((-|\,|(\,)?(\s*)and|\u2014|\u2013|\u2012|\u002D)(\s*)(s)\d+[a-z]?)?)*))(\)|\])?", "$21$22</b>$23$21$58", RegexOptions.IgnoreCase);
                xml = Regex.Replace(xml, @"(?<!(\<p(\s*)((class|style)(\s*)=(\s*)""(Table|Figure)(_Caption""))?(\s*)(aid(\s*)=(\s*)""(\d+)"")(\s*)((class|style)(\s*)=(\s*)""(Table|Figure)(_Caption""))?\>))(\<b\>)((Competing interests|Data and Materials availability|Supporting Information|Supplementary Information|Supplemental Materials)?(\s*)(Tab|Fig|Sch|Eq(n)?)(\.)?(le|ure|eme|uation)?(s)?(\s*)(\.)?(\s*)(\(|\[)(((s)?\d+[a-z]?(\s*)((-|\,|(\,)?(\s*)and|\u2014|\u2013|\u2012|\u002D)(\s*)(s)?\d+[a-z]?)?)((\s*)(-|\,|(\,)?(\s*)and|\u2014|\u2013|\u2012|\u002D)(\s*)(s)?\d+[a-z]?((-|\,|(\,)?(\s*)and|\u2014|\u2013|\u2012|\u002D)(\s*)(s)?\d+[a-z]?)?)*)(\)|\]))", "$22$21", RegexOptions.IgnoreCase);
                xml = Regex.Replace(xml, @"(?<!(\<p(\s*)((class|style)(\s*)=(\s*)""(Table|Figure)(_Caption""))?(\s*)(aid(\s*)=(\s*)""(\d+)"")(\s*)((class|style)(\s*)=(\s*)""(Table|Figure)(_Caption""))?\>))(\<b\>)(\(|\[)?((Competing interests|Data and Materials availability|Supporting Information|Supplementary Information|Supplemental Materials)?(\s*)(Tab|Fig|Sch|Eq(n)?)(\.)?(le|ure|eme|uation)?(s)?(\s*)(\.)?(\s*)(\(|\[)?(((s)?\d+[a-z]?(\s*)((-|\,|(\,)?(\s*)and|\u2014|\u2013|\u2012|\u002D)(\s*)(s)?\d+[a-z]?)?)((\s*)(-|\,|(\,)?(\s*)and|\u2014|\u2013|\u2012|\u002D)(\s*)(s)?\d+[a-z]?((-|\,|(\,)?(\s*)and|\u2014|\u2013|\u2012|\u002D)(\s*)(s)?\d+[a-z]?)?)*))(\)|\])?", "$21$22</b>$23$21$58", RegexOptions.IgnoreCase);
                xml = Regex.Replace(xml, @"(\.|\,|\:|\;)(\<(b|i)\>)(\s+)", "$1$4$2");
                xml = Regex.Replace(xml, @"(\<(b|i|sc)\>)(\.|\,|\:|\;)(\s+)", "$3$4$1");
                xml = Regex.Replace(xml, @"(\d+)(\s*)(\u2013|\u2012)(\s*)(\d+)", "$1$3$5");
                xml = Regex.Replace(xml, @"(\<(b|i|sc)\>)(\t|\s+)(\<\/\2\>)", "$3");
                xml = Regex.Replace(xml, @"(\<\/(b|i|sc)\>)(\.|\:|\,|\;)(\<\/p\>)", "$3$1$4");
                xml = Regex.Replace(xml, @"(\<\/(b|i|sc)\>)(\s+)(\<\2\>)", "$3");
                xml = Regex.Replace(xml, @"(\<\/(b|i|sc)\>)(\<\2\>)", "");
                xml = Regex.Replace(xml, @"(\<\/(b|i|sc)\>)(\<\2\>)", "");
                xml = Regex.Replace(xml, @"(\<(b|i|sc)\>)(\<\/\2\>)", "");
                xml = Regex.Replace(xml, @"(\<(b|i|sc)\>)(\<\/\2\>)", "");
                xml = Regex.Replace(xml, @"(\s+)(\<(b|i|sc)\>)", "$2$1");
                xml = Regex.Replace(xml, @"(\s+)(\<(b|i|sc)\>)", "$2$1");
                xml = Regex.Replace(xml, @"(\<(b|i|sc)\>)(\t)", "$3$1");
                xml = Regex.Replace(xml, @"(\<sup\>)(\u2212|\u2013|\u002D|\,|\;)?(\d+((\u2212|\u2013|\u002D|\,|\;)\d+)?)(\s+)(\d+(\u2212|\u2013|\u002D|\,|\;))", "$1$2$3</sup>$6$1$7");
                xml = Regex.Replace(xml, @"(\d+)(\s+)(\d+((\u2212|\u2013|\u002D|\,|\;)\d+)?)(\u2212|\u2013|\u002D|\,|\;)?(\<\/sup\>)", "$1$7$2<sup>$3$6$7");
                xml = Regex.Replace(xml, @"(\<\/ACPMML\>)(\s*)(?:\<(b|i)\>)?(Eq(n)?(\.)?(\s*))?(?:\<(b|i)\>)?(\(|\[)?(?:\<(b|i)\>)?(Eq(n)?(\.)?(\s*))?(?:\<(b|i)\>)?(\d+)(?:\<\/(b|i)\>)?(\)|\])?(?:\<\/(b|i)\>)?(\<\/p\>)", "$1$2$4$9$11$16$18$20");
                xml = Regex.Replace(xml, @"(?:\<mi\>\s*\<\/mi>)?(?:\<mspace(?:[^<>]+?)\/\>)?(\<mrow\>)?(?:\<mo\>)(\(|\[)(?:\<\/mo\>\<mn\>)(\d+)(?:\<\/mn\>\<mo\>)(\)|\])(?:\<\/mo\>)(\<\/mrow\>)?(<\/math\>\<\/ACPMML\>)((\s*)\<\/p\>)", "$1$5$6 $2$3$4$7");
                xml = Regex.Replace(xml, @"(?:(?:\<mi\>\s*\<\/mi>)?\<mfenced(?:[^<>]+?)\>\<mn\>)(\d+)(?:\<\/mn\>\<\/mfenced>)(<\/math\>\<\/ACPMML\>)((\s*)\<\/p\>)", "$2 ($1)$3");
                xml = Regex.Replace(xml, @"(?:(?:\<mi\>\s*\<\/mi>)?\<mfenced(?:[^<>]+?)\>\<mrow\>\<mn\>)(\d+)(?:\<\/mn\>\<\/mrow\>\<\/mfenced>)(<\/math\>\<\/ACPMML\>)((\s*)\<\/p\>)", "$2 ($1)$3");
                xml = Regex.Replace(xml, @"(?:\<(mo|mtext)\>)(\()(?:\<\/(mo|mtext)\>\<(mn|mtext)\>)(\d+)(?:\<\/(mn|mtext)\>\<(mo|mtext)\>)(\))(?:\<\/(mo|mtext)\>)(\<\/mrow\>\<\/mtd\>\<\/mtr\>\<\/mtable\><\/math\>\<\/ACPMML\>)((\s*)\<\/p\>)", "$10 $2$5$8$11");
                xml = Regex.Replace(xml, @"(?:\<mtext\>)(\(\d+\))(?:\<\/mtext\>)(\<\/mrow\>\<\/mtd\>\<\/mtr\>\<\/mtable\><\/math\>\<\/ACPMML\>)((\s*)\<\/p\>)", "$2 $1$3");
                xml = Regex.Replace(xml, @"(?:(?:\<(mtext|mi|mo|mn)(?:[^<>]+?)?\>)(?:\s*)(?:<\/\1>))?(?:(?:\<(mtext|mi|mo|mn)(?:[^<>]+?)?\>)(?:\s*)(?:<\/\2>))?(?:\<(mtext|mi|mo|mn)(?:[^<>]+?)?\>)(\(\d+\))(?:\<\/\3\>)(<\/math\>\<\/ACPMML\>)((\s*)\<\/p\>)", "$5 $4$6");
                xml = Regex.Replace(xml, @"(\<(mtext|mi|mo|mn)(?:[^<>]+?)?\>)(?:\s*)(<\/\2>)", "$1 $3");
                xml = Regex.Replace(xml, @"\u207B", "<sup>-</sup>");
                xml = Regex.Replace(xml, @"\<\/sup\>\<sup\>", "");

                //xml =  Regex.Replace(xml, @"(?<!(\<p(\s*)((class|style)(\s*)=(\s*)""(Table|Figure)(_Caption""))?(\s*)(aid(\s*)=(\s*)""(\d+)"")(\s*)((class|style)(\s*)=(\s*)""(Table|Figure)(_Caption"")?)\>))(\<b\>)((Tab|Fig|Sch|Eq(n)?)(\.)?(le|ure|eme|uation)?(s)?(\s*)(\.)?(\s*)(\(|\[)?(s)?(\d+)(\)|\])?(\;|\;|\.|\,)?)", "$22$21", RegexOptions.IgnoreCase);
                //xml = Regex.Replace(xml, @"<b>(\.|\,|\:|\(|\[|\)|\])</b>", "$1", RegexOptions.IgnoreCase);
                #endregion
                //wml.ExtractXML(xmlFile, (int)emphasisType, bRetainColorInfoInTable ? 0 : 1, this._pathInfo.IsDeveloper, bSLOneXML, bStyleLog, xmlType, MoveBookmarkToCellInTable: bMoveBookmarkToCellInTable, pathInfo: this._pathInfo), this._fileInfo.Intermediate3G, (int)emphasisType, tableType, alignUsing, columnWidthTypeInColspec, docType, xmlType, this._lang, this._fileInfo, plainTextInDeletion, ref _queries, wml.FontFamily, wml.FontsToCheck, _SkipFieldCodeUnlink);
                //string xml, string file, int empType, TableType tblType, CellAlign alignUsing, ExportXml.ColumnWidthType columnWidthTypeInColspec, DocType docType, XmlType xmlType, string lang, WordtoXmlconversion.JobInfo docInfo, bool plainTextInDeletion, ref StringBuilder _queries, Dictionary< string, string> fontFamily, List<string> fontsToCheck, bool _SkipFieldCodeUnlink = false
                XDocument doc = this.PostProcess(xml, (int)emphasisType, tableType, alignUsing, columnWidthTypeInColspec, xmlType);
                WordtoXmlconversion.ComponentsCount component = new WordtoXmlconversion.ComponentsCount(this._pathInfo.JBID, this._pathInfo.JBDisplay, this._pathInfo.ACID, this._pathInfo.Client, "", this._user);
                switch (xmlType)
                {
                    case XmlType.JATS:
                    case XmlType.JATS_AAAS:
                    case XmlType.JATS_Akademiai:
                    case XmlType.JATS_Hindawi:
                    case XmlType.JATS_OUP:
                    case XmlType.JATS_InTech:
                    case XmlType.NLM3_InTech:
                    case XmlType.JATS_LWW:
                    case XmlType.NLM_LWW:
                    case XmlType.JATS_Frontiers:
                    case XmlType.JATS_ASHA:
                    case XmlType.JATS_MIT:
                    case XmlType.NLM_INCE:
                    case XmlType.NLM_MTS:
                    case XmlType.JATS_MTS:
                    case XmlType.NLM_MUP:
                    case XmlType.NLM3_SAE:
                    case XmlType.JATS_SAE:
                    case XmlType.JATS_Brill:
                    case XmlType.JATS_SCJATS:
                    case XmlType.JATS_ACS:
                    case XmlType.NLM_Brill:
                    case XmlType.JATS_CABI:
                    case XmlType.JATS_F1000:
                    case XmlType.Thieme:
                    case XmlType.JLE:
                    case XmlType.JATS_14:
                        ext = new WordtoXmlconversion.ExportXml_JATS(ref doc, ref this._pathInfo, ref component);
                        break;
                    case XmlType.Elsevier:
                        ext = new WordtoXmlconversion.ExportXml_Elsevier(ref doc, ref this._pathInfo, ref component);
                        break;


                    default:
                        throw new Exception("Not Implement!");
                }

                ext.XmlType = xmlType;
                ext.DTD = this._dtd;
                ext.Language = this._lang;
                ext.StandardQuery = this._StandardQuery;
                ext.StandardQuery_eMFC = this._StandardQuery_eMFC;
                ext.bNewWordingInStandardQuery = this._NewWordingInStandardQuery;
                ext.bNewWordingInStandardQueryConv = this._NewWordingInStandardQueryConv;
                ext.Background = !this._interact;
                ext.Interact = this._interact;
                ext.User = this._user;
                ext.Client = this._client;
                ext.EmphasisType = (int)emphasisType;

                ext.IsNumbered = this._isNumbered;
                ext.CitationStyle = this._citationStyle;
                ext.ExternalBibliographyFile = this._externalBibliographyFile;
                ext.ExternalFile = this._externalFile;
                ext.FillAuthorAsInMs = this._fillAuthorAsInMs;
                ext.CaptureArticleCollection = this._bCaptureArticleCollection;
                ext.LOCsort = this._bLocSort;
                ext.ClientReferenceXML = this._clientRefXML;
                ext.styletoXMLOnly = this._styletoXMLOnly;
                ext.URSLog = this._URSLog;
                ext.TuneXml();
                ext.CollectData();
                ext.FinalTouch(_SkipFieldCodeUnlink);
                ext.SaveXml(xmlFileName);
                ReadXMLwithDTD(Program._fileName.Replace("_out.xml", "_one.xml"));
                if(this._client.ToUpper()=="FRONTIERS")
                {
                    ParseXMLwithDTD(xmlType); //KarupsDTD
                }
                return true;
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
                Console.WriteLine(ex.StackTrace);
            }
            return false;
        }
        string parsefile = Program._fileName.Replace("_out.xml", "_dtdparser.log");
        public string ReadXMLwithDTD(string xmlfile)
        {
            try
            {
                //string strContents = string.Empty;
                ////<!DOCTYPE document SYSTEM "c:\123\dtd\ACSJournal-production-v103.dtd">
                //strContents = System.IO.File.ReadAllText(_pathInfo.XMLName);
                //string dtdPath = Path.Combine(_pathInfo.SupportingFilesPath, this._pathInfo.DTDPath);
                //String localdtd = "<!DOCTYPE document SYSTEM \"-//ACS//DTD ACS Journal DTD v1.03 Production 20100329//EN\" \"C:/wordxmlconversion_acs/WordtoXmlconversion_ACS/bin/Debug/net8.0/Supporting_files/DTD/ACS-v103g/ACSJournal-v103.dtd\">";
                //strContents = Regex.Replace(strContents,@"<\!DOCTYPE [^>]+>",localdtd);
                ////strContents = strContents.Replace("<!DOCTYPE document PUBLIC \"-//ACS//DTD ACS Journal DTD v1.03 Production 20100329//EN\" \"ACSJournal-production-v103.dtd\">", localdtd);
                //File.WriteAllText(_pathInfo.XMLName, strContents);
                //XmlReaderSettings settings = new XmlReaderSettings();
                //settings.XmlResolver = new XmlUrlResolver();
                //settings.DtdProcessing = DtdProcessing.Parse;
                //settings.ValidationType = ValidationType.DTD;
                //settings.ValidationEventHandler += new ValidationEventHandler(ValidationCallBack);
                //settings.IgnoreWhitespace = true;

                //XmlReader reader = XmlReader.Create(_pathInfo.XMLName, settings);
                //while (reader.Read())
                //{
                //    System.Console.WriteLine("{0}, {1}: {2} ", reader.NodeType, reader.Name, reader.Value);
                //}
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
            }
            return "";

        }
        public void ValidationCallBack(object sender, ValidationEventArgs e)
        {
            try
            {
                if (e.Severity == XmlSeverityType.Warning)
                    File.AppendAllText(parsefile, "Warning: Matching schema not found.  No validation occurred." + e.Message);
                else
                    File.AppendAllText(parsefile, "Validation error: " + e.Message);
                //File.AppendAllText(parsefile, "Validation Error: {0}" + " " + e.Message);
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
            }
        }
        private bool ParseXMLwithDTD(XmlType xmlType)
        {
            DirectoryInfo local = new DirectoryInfo(this._pathInfo.SupportingFilesPath + @"\parser");

            string parser;
            string viewer = Path.Combine(local.FullName, "LogView.exe");
            bool showLog = false;

            try
            {
                string dtdPath = Path.Combine(_pathInfo.SupportingFilesPath, this._pathInfo.DTDPath);

                if (string.IsNullOrWhiteSpace(dtdPath))
                {
                    Console.WriteLine("DTD/XSD/RNG information not found!");
                }
                else if (!File.Exists(dtdPath))
                {
                    Console.WriteLine("DTD/XSD/RNG not available!"); return true;
                }
                else if (this._client == "PLOS")
                {
                    parser = Path.Combine(local.FullName, @"Xmllint\xmllint.exe");

                    if (!File.Exists(parser))
                    {
                        Console.WriteLine(string.Format("{0} - exe not available!", parser));
                    }
                    else
                    {
                        #region STAMSP 380983 
                        string exeDir = parser;
                        string arg = string.Format(@"--dtdvalid ""{1}"" ""{0}"" --noout", _pathInfo.XMLName, dtdPath);

                        ProcessStartInfo procStartInfo = new ProcessStartInfo();

                        procStartInfo.FileName = exeDir;
                        procStartInfo.Arguments = arg;
                        procStartInfo.RedirectStandardError = true;
                        procStartInfo.UseShellExecute = false;
                        procStartInfo.CreateNoWindow = true;

                        using (Process process = new Process())
                        {
                            process.StartInfo = procStartInfo;
                            process.Start();

                            process.WaitForExit();

                            string result = process.StandardError.ReadToEnd();
                            File.WriteAllText(_pathInfo.ParserName, result);

                            if (String.IsNullOrWhiteSpace(result))
                            {
                                Console.WriteLine("XML File Parsed Successfully...");

                                return true;
                            }
                            else
                            {
                                showLog = this._interact;
                                Console.WriteLine("Parsed Error...");
                            }
                        }


                        #endregion
                    }
                }
                else if (Regex.IsMatch(dtdPath, @"\.(dtd)$", RegexOptions.IgnoreCase))
                {
                    parser = Path.Combine(local.FullName, "xmlvalid.exe");

                    if (!File.Exists(parser))
                    {
                        Console.WriteLine(string.Format("{0} - exe not available!", parser));
                    }
                    else
                    {
                        //////////The below code added due to Wiley offline XML validation////////////////
                        //Commented the DOCTYPE declaration
                        bool bParseXMLByOffline = false;
                        string strContents = string.Empty;
                        if (bParseXMLByOffline)
                        {
                            strContents = System.IO.File.ReadAllText(_pathInfo.XMLName);
                            strContents = Regex.Replace(strContents, @"(\<\!DOCTYPE ([^\]]+)(\]\>))", "<!--$1-->");
                            File.WriteAllText(_pathInfo.XMLName, strContents);
                        }

                        ////////////////////////////////////////////////////////////////////////////////////////
                        using (ShellWait sw = new ShellWait(parser, Path.GetDirectoryName(_pathInfo.XMLName), true))
                        {
                            sw.Start(String.Format(@"--warnings -c --dtd=""{1}"" ""{0}"" ", Path.GetFileName(_pathInfo.XMLName), dtdPath));

                            File.WriteAllText(_pathInfo.ParserName, sw.Output);

                            //////////////////UnCommented the DOCTYPE declaration//////////////////////////////////////////
                            if (bParseXMLByOffline)
                            {
                                strContents = Regex.Replace(strContents, @"<\!--(\<\!DOCTYPE ([^\]]+)(\]\>))-->", "$1");
                                File.WriteAllText(_pathInfo.XMLName, strContents);
                            }
                            ////////////////////////////////////////////////////////////////////////////////////

                            #region Spirit #:47845
                            if (xmlType == XmlType.JATS_ACS || xmlType == XmlType.JATS_14 || xmlType == XmlType.JATS_Frontiers)
                            {
                                List<string> errorCheck = this.CheckNonDeterministicError(sw.Output);
                                if (errorCheck.Count == 0)
                                {
                                    Console.WriteLine("XML File Parsed Successfully...");
                                    return true;
                                }
                            }
                            #endregion

                            if (String.IsNullOrWhiteSpace(sw.Output) || Regex.IsMatch(sw.Output, " is valid[\r\n]*$", RegexOptions.IgnoreCase))
                            {
                                Console.WriteLine("XML File Parsed Successfully...");

                                #region Spirit: 57331 

                                if (this._dtd == "Treatise_v021")
                                {
                                    //try
                                    //{
                                    //    var newPath = getXmlPath(this._fileInfo);
                                    //    File.Copy(this._fileInfo.XmlName, newPath, true);
                                    //    File.Delete(this._fileInfo.XmlName);
                                    //}
                                    //catch (CustomException ce)
                                    //{
                                    //    Console.WriteLine("renaming: " + ce.Message);
                                    //}
                                }

                                #endregion

                                return true;
                            }
                            else
                            {
                                showLog = this._interact;
                                Console.WriteLine("Parsed Error...");
                            }
                        }
                    }
                }
                else
                {
                    Console.WriteLine("Parser not configured!");
                    return true;
                }

                return false;
            }
            finally
            {

            }
        }
        
        public class ACS
        {
            public string FileName { get; set; }
            public string XMLGenerated { get; set; }
            public string Styled { get; set; }
            public int Unknown { get; set; }
            public int Uncertain { get; set; }
            public int UnknownChar { get; set; }
            public int SpixError { get; set; }
            public int DTDError { get; set; }
            public int DTDWarning { get; set; }
            public int FigureCount { get; set; }
            public int TableCount { get; set; }
            public int ClientError { get; set; }
            public int EquationCount { get; set; }
            public int ReferenceCount { get; set; }
            public int ReflabelandidMismatch { get; set; }
            public int UnknownMath { get; set; }
            public int strucReferCount { get; set; }
            public string Date { get; set; }
            public string XmlEXEVersion { get; set; }
            public string xml_status { get; set; }
            public string xmlremark_acs { get; set; }
            public int MathErrorVald { get; set; }
        }
        public class XMLStatus
        {
            public List<ACS> acs { get; set; }
        }
        public void XMLStatus_JsonCreation(string sxmlFilePath, bool bresult, ref WordtoXmlconversion.JobInfo pathInfo)
        {
            ACS lacs = new ACS();
            try
            {
                lacs.xmlremark_acs = string.Empty;
                this._nsm = new XmlNamespaceManager(new NameTable());

                this._nsm.AddNamespace("mml", this._mml.NamespaceName);
                this._nsm.AddNamespace("m", "http://www.w3.org/1998/Math/MathML");

                XMLStatus jxml = new XMLStatus();
                string sParserLog = Program._fileName.Replace("_out.xml", "_ACSDTD_Validation.log");
                string sSpixLog = Program._fileName.Replace("_out.xml", "_Spix_Validation.log");
                string sACSClientLog = Program._fileName.Replace("_out.xml", "_ACSClient_Validation.log");
                if(this._client.ToUpper() == "JATS14")
                {
                    sParserLog = Program._fileName.Replace("_out.xml", "_JATS14DTD_Validation.log");
                    sSpixLog = Program._fileName.Replace("_out.xml", "_JATS14Spix_Validation.log");//ACSClient_Validation
                    sACSClientLog = Program._fileName.Replace("_out.xml", "_JATS14Client_Validation.log");
                }
                if (this._client.ToUpper() == "FRONTIERS")
                {
                    sParserLog = Program._fileName.Replace("_out.xml", "_FRONTIERSDTD_Validation.log");
                    sSpixLog = Program._fileName.Replace("_out.xml", "_FRONTIERSSpix_Validation.log");//ACSClient_Validation
                    sACSClientLog = Program._fileName.Replace("_out.xml", "_FRONTIERSClient_Validation.log");
                }
                lacs.FileName = Path.GetFileNameWithoutExtension(Program._fileName);
                lacs.XmlEXEVersion = System.Reflection.Assembly.GetExecutingAssembly().GetName().Version.ToString();

                if (pathInfo.filenotstructured == false)
                {
                    lacs.Styled = "No";
                    lacs.xml_status = "Red";
                }
                else
                {
                    lacs.Styled = "Yes";
                }
                if (bresult == true & pathInfo.filenotstructured == true)
                {
                    lacs.XMLGenerated = "Yes";
                }
                else
                {
                    lacs.XMLGenerated = "No";
                    lacs.xml_status = "Red";
                }
                if (!string.IsNullOrEmpty(pathInfo.xmlremark))
                {
                    lacs.xmlremark_acs = pathInfo.xmlremark;
                }
                if (lacs.XMLGenerated == "Yes")
                {
                    string xmlxontent = File.ReadAllText(sxmlFilePath);
                    string xmlForParse = xmlxontent;
                    if (!string.IsNullOrWhiteSpace(this._client) &&
                        this._client.StartsWith("Elsevier", StringComparison.OrdinalIgnoreCase))
                    {
                        bool hasCe = Regex.IsMatch(xmlForParse, @"</?ce:", RegexOptions.IgnoreCase);
                        bool hasCeNs = Regex.IsMatch(xmlForParse, @"\bxmlns:ce\s*=", RegexOptions.IgnoreCase);
                        if (hasCe && !hasCeNs)
                        {
                            Match rootMatch = Regex.Match(xmlForParse, @"<(?<name>[A-Za-z0-9_.-]+)\b(?<attrs>[^>]*)>");
                            if (rootMatch.Success)
                            {
                                string rootName = rootMatch.Groups["name"].Value;
                                string attrs = rootMatch.Groups["attrs"].Value;
                                string nsAttrs = " xmlns:ce=\"http://www.elsevier.com/xml/common/dtd\"" +
                                                 " xmlns:sa=\"http://www.elsevier.com/xml/common/struct-aff/dtd\"" +
                                                 " xmlns:sb=\"http://www.elsevier.com/xml/common/struct-bib/dtd\"" +
                                                 $" xmlns:mml=\"{this._mml.NamespaceName}\"" +
                                                 " xmlns:xlink=\"http://www.w3.org/1999/xlink\"";
                                string replacement = "<" + rootName + attrs + nsAttrs + ">";
                                xmlForParse = xmlForParse.Substring(0, rootMatch.Index) + replacement + xmlForParse.Substring(rootMatch.Index + rootMatch.Length);
                            }
                        }
                    }
                    XDocument xDoc = XDocument.Parse(xmlForParse);
                    int Refcountmismatch = 0;
                    int Duplicatecommentcount = 0;
                    if (xmlxontent != null)
                    {
                        //lacs.Uncertain = Regex.Matches(xmlxontent, @"\<uncertain\/\>|Please refer to the elements that are uncertain", RegexOptions.IgnoreCase).Count();

                        MatchCollection matchUncertain = Regex.Matches(xmlxontent, @"\<uncertain\/\>|Please refer to the elements that are uncertain", RegexOptions.Singleline);
                        if (matchUncertain.Count > 0)
                        {
                            lacs.Uncertain = matchUncertain.Count();
                            foreach (Match emat in matchUncertain)
                            {
                                if(!lacs.xmlremark_acs.Contains(emat.Value))
                                {
                                    lacs.xmlremark_acs = lacs.xmlremark_acs + " | " + emat.Value;
                                }
                            }
                        }

                        MatchCollection MatchReferencelabel = Regex.Matches(xmlxontent, @"Please check Reference label mismatch", RegexOptions.Singleline);
                        if (MatchReferencelabel.Count > 0)
                        {
                            lacs.ReflabelandidMismatch = MatchReferencelabel.Count();
                            foreach (Match emat in MatchReferencelabel)
                            {
                                if (!lacs.xmlremark_acs.Contains(emat.Value))
                                {
                                    lacs.xmlremark_acs = lacs.xmlremark_acs + " | " + emat.Value;
                                }
                            }
                        }

                        //lacs.MathErrorVald = Regex.Matches(xmlxontent, @"\<(MathError|Text2MathML)\>|Math Given as Image", RegexOptions.IgnoreCase).Count();

                        MatchCollection MatchMathErrorVald = Regex.Matches(xmlxontent, @"\<(MathError|Text2MathML)\>|Math Given as Image", RegexOptions.Singleline);
                        if (MatchMathErrorVald.Count > 0)
                        {
                            lacs.MathErrorVald = MatchMathErrorVald.Count();
                            foreach (Match emat in MatchMathErrorVald)
                            {
                                if (!lacs.xmlremark_acs.Contains(emat.Value))
                                {
                                    lacs.xmlremark_acs = lacs.xmlremark_acs + " | " + emat.Value;
                                }
                            }
                        }
                        
                        lacs.Unknown = Regex.Matches(xmlxontent, @"\<(unknown|Unknown)\>", RegexOptions.IgnoreCase).Count();

                        if (lacs.Unknown > 0)
                        {
                            lacs.xmlremark_acs = lacs.xmlremark_acs + " | unknown tag presented";
                        }
                        
                        lacs.EquationCount = Regex.Matches(xmlxontent, @"(\<((m|mml)?(:)?math))", RegexOptions.IgnoreCase).Count();

                        Refcountmismatch = Regex.Matches(xmlxontent, @"Reference Count Not Matched", RegexOptions.IgnoreCase).Count();
                        
                        if (Refcountmismatch > 0)
                        {
                            lacs.xmlremark_acs = lacs.xmlremark_acs + @" | Reference Count Not Matched";
                        }
                        
                        Duplicatecommentcount = Regex.Matches(xmlxontent, @"DOCPREP: This Paraghrph is a duplicate Please Check", RegexOptions.IgnoreCase).Count();
                        
                        if (Duplicatecommentcount > 0)
                        {
                            lacs.xmlremark_acs = lacs.xmlremark_acs + " | Duplicate Paraghrph is available in this document Please Check";
                        }
                    }
                    int ref_misscount = 0;
                    int Mathtempcount = 0;
                    int Refsnlmcount = 0;
                    int xmlskippartial = 0;
                    int UnKnowBodyElemcount = 0;
                    int TabwithoutCaption = 0;
                    bool isArticleError = false;

                    if (xDoc != null)
                    {
                        lacs.UnknownChar = xDoc.XPathSelectElements("//unknownchar").Count();
                        if (lacs.UnknownChar > 0)
                        {
                            lacs.xmlremark_acs = lacs.xmlremark_acs + " | unknownchar";
                        }

                        lacs.TableCount = xDoc.XPathSelectElements("//table-wrap/caption").Count();

                        lacs.FigureCount = xDoc.XPathSelectElements("//fig/caption").Count();

                        lacs.ReferenceCount = xDoc.XPathSelectElements("//ref").Count();

                        TabwithoutCaption = xDoc.XPathSelectElements("//table-wrap[not(child::caption)]").Count();
                        if (TabwithoutCaption > 0)
                        {
                            lacs.xmlremark_acs = lacs.xmlremark_acs + " | Table with out Caption presented";
                        }

                        Mathtempcount = xDoc.XPathSelectElements("//disp-formula//sup|//disp-formula//sub").ToList().Count();
                        if (Mathtempcount == 0)
                        {
                            Mathtempcount = xDoc.XPathSelectElements("//inline-formula//sub|//inline-formula//sup").ToList().Count();
                            if (Mathtempcount > 0)
                            {
                                lacs.xmlremark_acs = lacs.xmlremark_acs + " | Math inbetween sup/sub tag presented";
                            }
                        }
                        if (Mathtempcount == 0)
                        {
                            Mathtempcount = xDoc.XPathSelectElements("//disp-formula[count(child::mml:math)>1]", this._nsm).ToList().Count();
                            if (Mathtempcount > 0)
                            {
                                lacs.xmlremark_acs = lacs.xmlremark_acs + " | Multiple Math presented in single disp-formula";
                            }
                        }

                        //Refsnlmcount = xDoc.XPathSelectElements("//ref").Where(x => x.Value.Any() && x.Value!=null && !string.IsNullOrEmpty(x.Value) && Regex.IsMatch(x.Value, @"From(\s*)NLM",RegexOptions.IgnoreCase)).ToList().Count();
                        UnKnowBodyElemcount = xDoc.XPathSelectElements("//body//contrib-group|//body//author-notes|//body//aff").ToList().Count();
                        if (UnKnowBodyElemcount > 0)
                        {
                            lacs.xmlremark_acs = lacs.xmlremark_acs + " | Header tag present in body element";
                        }

                        xmlskippartial = xDoc.XPathSelectElements("//p[@aid]").ToList().Count();
                        if (xmlskippartial > 0)
                        {
                            lacs.xmlremark_acs = lacs.xmlremark_acs + " | In complete process document";
                        }

                        List<string> Fixedmandatory = new List<string>() { "front", "body", "back", "floats-group"};

                        List<string> childs = xDoc.XPathSelectElements("//article").Elements().Select(r => r.Name.LocalName).ToList();
                        if (childs.Count > 0)
                        {
                            var FixedElements = childs.Where(i => !Fixedmandatory.Contains(i)).ToList();
                            string unknownarticleTags = string.Join(", ", FixedElements);
                            if (FixedElements.Count > 0)
                            {
                                isArticleError = true;
                                lacs.xmlremark_acs = lacs.xmlremark_acs + " | Unknown tag present in article element"  + unknownarticleTags;
                            }
                        }

                        lacs.UnknownMath = Mathtempcount;
                        lacs.strucReferCount = xDoc.XPathSelectElements("//ref//year").Count();

                        ref_misscount = lacs.ReferenceCount - lacs.strucReferCount;
                    }

                    int ref_errcount = 0;
                    lacs.DTDError = 0;
                    lacs.DTDWarning = 0;

                    if (File.Exists(sParserLog))
                    {
                        string sParContent = File.ReadAllText(sParserLog);
                        lacs.DTDError = Regex.Matches(sParContent, "\\s*\\:\\s*Error\\s*\\:").Count();
                        ref_errcount = Regex.Matches(sParContent, @"(The content of element type \u0022acs-titles\u0022 is incomplete)", RegexOptions.IgnoreCase).Count();
                        lacs.DTDWarning = Regex.Matches(sParContent, "\\s*\\:\\s*Warning\\s*\\:").Count();
                    }

                    lacs.xml_status = "Amber";
                    if (lacs.Unknown > 0 || lacs.ReflabelandidMismatch>0 || lacs.UnknownChar > 0 || isArticleError || xmlskippartial>0 || Refcountmismatch > 0 || lacs.DTDError > 20 || Refsnlmcount > 3 || UnKnowBodyElemcount > 0 || lacs.MathErrorVald > 0 || lacs.UnknownMath > 0 || (lacs.ReferenceCount > 0 && lacs.strucReferCount == 0))
                    {
                        lacs.xml_status = "Red";
                    }
                    else if (lacs.DTDError == 0)
                    {
                        lacs.xml_status = "Green";//000
                        if(lacs.ReferenceCount > 0 && lacs.strucReferCount == 0)
                        {
                            lacs.xml_status = "Red";
                        }
                        if (lacs.ReferenceCount > 0 && ref_misscount > lacs.strucReferCount)
                        {
                            lacs.xml_status = "Amber";
                        }
                        if (Duplicatecommentcount > 0 || TabwithoutCaption > 0)
                        {
                            lacs.xml_status = "Amber";
                        }
                    }

                    if (File.Exists(sSpixLog))
                    {
                        string spixLogPath = File.ReadAllText(sSpixLog);
                        if (spixLogPath != null)
                        {
                            string pat = @"(Total Error count\s*:\s*)(?<digit>\d+)";
                            Match m = Regex.Match(spixLogPath, pat, RegexOptions.IgnoreCase);
                            if (m.Success)
                            {
                                lacs.SpixError = Int32.Parse(m.Groups["digit"].Value);
                            }
                        }
                    }

                    if (File.Exists(sACSClientLog))
                    {
                        string AcsLogPath = File.ReadAllText(sACSClientLog);
                        lacs.ClientError = -1;
                        if (AcsLogPath != null && Regex.IsMatch(AcsLogPath, @"(\u0022success\u0022\:\s*true)", RegexOptions.IgnoreCase))
                        {
                            lacs.ClientError = Regex.Matches(AcsLogPath, @"(FATAL\:)", RegexOptions.IgnoreCase).Count();
                        }
                    }
                }
                lacs.Date = DateTime.Now.ToShortDateString();
                string jsonString = JsonSerializer.Serialize(lacs, new JsonSerializerOptions { WriteIndented = true });
                File.WriteAllText(Program._fileName.Replace("_out.xml", "_xmlstatusJSON.json"), jsonString);
                Console.WriteLine("XML Status JSON file created successfully.");
                 if (File.Exists(Program._fileName) && Program.MetaXml == null)
                {
                    //File.Delete(Program._fileName);
                    File.Move(Program._fileName, Program._fileName.Replace("_out.xml", "_Error.xml"));
                }
                else if(File.Exists(Program._fileName.Replace("_out.xml", "_one.xml")) && Program.MetaXml == null)
                {
                    File.Move(Program._fileName.Replace("_out.xml", "_one.xml"), Program._fileName.Replace("_out.xml", "_Error.xml"));
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error in XML Status JSON file creation." + ex.Message);
                lacs.xml_status = "Red";
                lacs.Date = DateTime.Now.ToShortDateString();
                string jsonString = JsonSerializer.Serialize(lacs, new JsonSerializerOptions { WriteIndented = true });
                File.WriteAllText(Program._fileName.Replace("_out.xml", "_xmlstatusJSON.json"), jsonString);
            }
        }
        private List<string> CheckNonDeterministicError(string error)
        {
            List<string> isError = new List<string>();
            try
            {
                if (string.IsNullOrEmpty(error)) return isError;


                foreach (string str in error.Split(new char[] { '\r' }))
                {
                    if (Regex.IsMatch(str, @"^[\r\n\s]*(Line|Col)")) continue;
                    else if (Regex.IsMatch(str, @"^[\r\n\s]+$")) continue;
                    else if (Regex.IsMatch(str, @"(\bWarning:|\bError: non-deterministic content model for element\b|\bError: element content invalid. Element 'body' is not expected here|Error: element content invalid. Element 'note' is not expected here)")) continue;
                    else if (Regex.IsMatch(str, " is valid[\r\n]*$")) continue;
                    else isError.Add(str);
                }
            }
            catch { }
            return isError;
        }
    }
}
