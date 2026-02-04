using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.IO;
using System.Text.RegularExpressions;
using System.Xml.Linq;

namespace WordtoXmlconversion
{
    
    public class JobInfo
    {
        #region File informaton
        DirectoryInfo _path = null;

        //string _data_path = string.Empty;
        bool _doc_saved = true;

        string _base = string.Empty;
        string _base_doc = string.Empty;
        string _base_xml = string.Empty;
        string _base_log = string.Empty;
        string _base_json = string.Empty;

        string _docx = string.Empty;
        string _jbid = string.Empty;
        string _acid = string.Empty;
        string _org_acid = string.Empty;
        string _workflow = string.Empty;
        string _meta = string.Empty;
        string _alias = string.Empty;
        string _temp = string.Empty;
        string _registration_date = DateTime.Today.Year.ToString();
        string _isbn = string.Empty;
        string _njbid = string.Empty;
        string _category = string.Empty;
        private string _filedirectory = string.Empty;
        public  static string _xmlName = string.Empty;
        string _fontfamilytomathvariantDBpath = string.Empty;

        bool _isDeltaInternal = false;
        bool _IsCoreTDLConversion = false;
        public bool IsCoreTDLConversion
        {
            get { return this._IsCoreTDLConversion; }
            set { this._IsCoreTDLConversion = value; }
        }
        bool _filenotstructured = true;
        public bool filenotstructured
        {
            get { return this._filenotstructured; }
            set { this._filenotstructured = value; }
        }
        string _xmlremark="";
        public string xmlremark
        {
            get { return this._xmlremark; }
            set { this._xmlremark = value; }
        }
        public bool IsDeltaInternal
        {
            get { return this._isDeltaInternal; }
            set { this._isDeltaInternal = value; }
        }
        private string _SupportingFilesPath;
        public string SupportingFilesPath
        {
            get { return this._SupportingFilesPath; }
            set { this._SupportingFilesPath = value; }
        }

        bool _isDuckDucklings = false;//SPIRIT 19589 - included to handle D&D process for Elsevier.
        public bool IsDuckDucklings
        {
            get { return this._isDuckDucklings; }
            set { this._isDuckDucklings = value; }
        }

        int _sequence = 0;
        public int Sequence
        {
            get { return this._sequence; }
        }

        public XDocument MetaDocument = null;

        bool _isEncyclopaedia = false;
        public bool IsEncyclopaedia
        {
            get { return this._isEncyclopaedia; }
            set { this._isEncyclopaedia = value; }
        }

        bool _isFrontEnd = false; //PG4586::vinothini  - Spirit #:55579 
        public bool IsFrontEnd
        {
            get { return this._isFrontEnd; }
            set { this._isFrontEnd = value; }
        }

        bool _isConversion = false; //64072 
        bool _isIndexExtractProcess = false; ///109325
        public bool IsConversion
        {
            get { return this._isConversion; }
            set { this._isConversion = value; }
        }
        public bool IsIndexExtractProcess
        {
            get { return this._isIndexExtractProcess; }
            set { this._isIndexExtractProcess = value; }
        }

        CompType _type = CompType.JournalArticle;
        public CompType ComponentType
        {
            get { return this._type; }
            set { this._type = value; }
        }
        public string FileDirectory
        {
            get { return string.IsNullOrWhiteSpace(this._filedirectory) ? "???" : this._filedirectory; }
            set { this._filedirectory = value; }
        }
        public string FontFamilyToMathVariantDBPath
        {
            get { return string.IsNullOrWhiteSpace(this._fontfamilytomathvariantDBpath) ? "???" : this._fontfamilytomathvariantDBpath; }
            set { this._fontfamilytomathvariantDBpath = value; }
        }

        bool _isHeadTailXML = false;
        public bool IsHeadTailXML
        {
            get { return this._isHeadTailXML; }
            set { this._isHeadTailXML = value; }
        }

        string headTailXMLPath = string.Empty;
        public string HeadTailXMLPath
        {
            get { return this.headTailXMLPath; }
            set { this.headTailXMLPath = value; }
        }

        Dictionary<string, FileInfo> _supporting = new Dictionary<string, FileInfo>(StringComparer.OrdinalIgnoreCase);

        public string XMLName
        {
            get; set;
        }
        public string ParserName
        {
            get;set;
        }
        public string DTDPath
        {
            get; set;
        }

        public string JATS14_Full_Abb_Name_Path
        {
            get; set;
        }
        
        public string JATS14_License_Path
        {
            get; set;
        }

        
        public string BibData
        {
            get { return this._base_xml + ".bibs"; }
        }

       
        string Oup_ChpNum = "";
        public string _OUP_IndexPageMax { get; set; }
        public string _OUP_ChapNumber
        {
            get { return this.Oup_ChpNum; }
            set { this.Oup_ChpNum = value; }
        }
        public string _OUP_PartNumber { get; set; }

        public string Frontiers_ArticleType { get; set; }

        public string MetaName
        {           
            get { return this._meta; }
            set { this._meta = value; }
        }

        string Oup_FormMap = "";

        public string _Oup_FormMap
        {
            get { return this.Oup_FormMap; }
            set { this.Oup_FormMap = value; }
        }
        public string HtmlName
        {
            get { return this._base_xml + ".html"; }
        }

        public string DeltaName
        {
            get { return this._base_doc + "_delta.pdf"; }
            
        }

        public string RegistrationDate
        {
            get { return this._registration_date; }
        }

        public string GetPathFile(string fileName)
        {
            return Path.Combine(this._path.FullName, fileName);
        }

        public string LogNameDocBased(string ext = ".log")
        {
            return this._base_log + ext;
        }

        public string LogNameXmlBased(string ext = ".log")
        {
            return this._base_xml + ext;
        }

        public string TempLogName(string ext = ".log")
        {
            return this._temp + ext;
        }

        

        public string ParserNameS5
        {
            get { return this._base_xml + "_S5" + ".parser"; }
        }

        
        public string IntermediateFile
        {
            get { return this._temp; }
        }

        public string Intermediate3G
        {
            get { return this._temp + ".3gml"; }
        }

        public string DocName
        {
            get { return this._docx; }
        }

        public string S5XmlName
        {
            get { return Path.Combine(this._path.FullName, "s5_" + this._base + ".xml"); }
        }

        public string ImageXML
        {
            get { return this._base_xml + "_images.xml"; }
        }

        public string CopyrightTXT
        {
            get { return this._base_xml + "_copyright.txt"; }
        }

        public string JBID
        {
            get { return string.IsNullOrWhiteSpace(this._jbid) ? "???" : this._jbid; }
            set { this._jbid = value; }
        }

        public string WORKFLOW
        {
            get { return string.IsNullOrWhiteSpace(this._workflow) ? "???" : this._workflow; }
            set { this._workflow = value; }
        }

        public string NJBID
        {
            get { return string.IsNullOrWhiteSpace(this._njbid) ? "???" : this._njbid; }
            set { this._njbid = value; }
        }
        public string ISBN
        {
            get { return string.IsNullOrWhiteSpace(this._isbn) ? "???" : this._isbn; }
            set { this._isbn = value; }
        }

        public string Alias
        {
            get { return this._alias; }
        }

        public string JBDisplay
        {
            get
            {
                return (string.IsNullOrWhiteSpace(this._alias)
                        || string.Compare(this._alias, this._jbid, true) == 0 || string.Compare(this._alias, "???") == 0
                        || this._jbid.StartsWith(string.Concat(this._alias, "_"), StringComparison.CurrentCultureIgnoreCase)
                        || this._alias.StartsWith(string.Concat(this._jbid, "_"), StringComparison.CurrentCultureIgnoreCase)) ? this._jbid : string.Concat(this._jbid, " / ", this._alias);
            }
        }

        public string ACID
        {
            get { return string.IsNullOrWhiteSpace(this._acid) ? "000" : this._acid; }
            set { this._acid = value; }
        }

        public string ORGACID
        {
            get { return string.IsNullOrWhiteSpace(this._org_acid) ? "000" : this._org_acid; }
            set { this._org_acid = value; }
        }

        public string ID
        {
            get { return this._base; }
        }

        public string CopyEditingCategory
        {
            get { return this._category; }
        }

        public DirectoryInfo FilePath
        {
            get { return this._path; }
        }

        public string Json
        {
            get { return this._base_json + ".json"; }
        }

        string _referenceStyle = "unknown";
        public string RefStyle
        {
            get { return this._referenceStyle; }
        }

        string _citationStyle = "unknown";
        public string CitationStyle
        {
            get { return this._citationStyle; }
        }

        string _layout = "unknown";
        public string TypesettingLayout
        {
            get { return this._layout; }
        }

        string _dtd = null;
        string _client = null;

        public bool _SkipMandatoryCheck = true;

        bool _isMRWWithFM = false;  //spirit 56762
        public bool IsMRWWithFM
        {
            get { return this._isMRWWithFM; }
            set { this._isMRWWithFM = value; }
        }

        #region 63965::Lakshmi

        public META_INFO meta_info = null;

        public class META_INFO
        {
            [JsonProperty("bam:jid")]
            public string JID { get; set; }

            [JsonProperty("bam:aid")]
            public string AID { get; set; }

            [JsonProperty("ecm:identifier")]
            public string ID_PII { get; set; }

            [JsonProperty("bam:formattedPII")]
            public string PII { get; set; }

            [JsonProperty("prism:doi")]
            public string DOI { get; set; }

            [JsonProperty("bam:subtype")]
            public string PIT { get; set; }

            [JsonProperty("bam:revised")]
            public dynamic Date_Revised { get; set; }//PG0431::Selva - SPIRIT 69936 updated from "string" to "List<string>" in order to handle multiple value when json file has such information.

            [JsonProperty("dct:created")]
            public string Date_Received { get; set; }

            [JsonProperty("dct:modified")]
            public string Date_Accepted { get; set; }

            [JsonProperty("bam:dochead")]
            public string Doc_Head { get; set; }

            [JsonProperty("cpi:ptsCopyrightType")]
            public string Copyright_Status { get; set; }

            [JsonProperty("cp:copyrightNotice")]
            public List<COPY> Copyright_Notice { get; set; }

            [JsonProperty("cp:copyrightYear")]
            public string Copyright_Year { get; set; }

            [JsonProperty("dct:title")]
            public string Meta_Info_Title { get; set; }
        }

        public class COPY
        {
            [JsonProperty("@value")]
            public string Copyright_Notice_Value { get; set; }
        }

        #endregion
        string _orderStage = string.Empty; //PG4586::Vinothini - eMFC 4.0 
        public string OrderStage
        {
            get { return this._orderStage; }
        }

        #endregion 

        private const string _CLIENT_CODE = "{0:0000}";
        private const string _CLIENT_FILE_NAME = "{0:0000}.{1}";
        private const string _CLIENT_SUF_FILE_NAME = "{0:0000}_{1}.{2}";

       
        private int _client_code = 0;
        private string _usr_type = string.Empty; 

        private bool _developer = false;
        private bool _collect = false;

      
        private string _java = "java.exe";
        private string _server = null;

        private string _log_path = string.Empty;
        private string _ref_path = string.Empty;

        private string _ref_repo = string.Empty;
        private string _ref_dump = string.Empty;

        private DirectoryInfo _home = null;
        private DirectoryInfo _sett = null;

        public string Client
        {
            get { return this._client; }
            set { this._client = value; }
            
        }

        public int ClientCode
        {
            get { return this._client_code; }
            set { this._client_code = value; }
        }

        public string ClientCodeString
        {
            get { return string.Format(JobInfo._CLIENT_CODE, this._client_code); }

        }

        public string ClientKey
        {
            get
            {
                string key = string.Format(JobInfo._CLIENT_CODE, this._client_code);
                return key.Length > 2 ? key.Remove(key.Length - 2) : key;
            }
        }

        public string DTD
        {
            get { return this._dtd; }
            set { this._dtd = value; }
        }

        public bool CollectData
        {
            get { return this._collect; }
        }        
        public string UserTypeInfo
        {
            get { return this._usr_type; }
        }

        public bool IsDeveloper
        {
            set { this._developer = value; }
            get { return this._developer; }
        }

        public string Server
        {
            get { return this._server; }
        }

       
    }
}
