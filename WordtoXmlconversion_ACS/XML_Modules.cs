using System;
using System.IO;
using System.Text.RegularExpressions;
using System.Xml;
using System.Xml.Linq;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using System.Xml.XPath;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Runtime.CompilerServices;

namespace WordtoXmlconversion
{
    public class XML_Modules
    {

        public XNamespace _mml = "http://www.w3.org/1998/Math/MathML";
        public XNamespace _xlink = "http://www.w3.org/1999/xlink";
        public XNamespace _xml = "http://www.w3.org/XML/1998/namespace";
        public XNamespace _cals = "http://www.elsevier.com/xml/common/cals/dtd";

        protected XNamespace _ce = "http://www.elsevier.com/xml/common/dtd";
        protected XNamespace _sa = "http://www.elsevier.com/xml/common/struct-aff/dtd";
        protected XNamespace _sb = "http://www.elsevier.com/xml/common/struct-bib/dtd";
        protected XNamespace _tb = "http://www.elsevier.com/xml/common/table/dtd";
        protected XNamespace _bk = "http://www.elsevier.com/xml/bk/dtd";
        protected XNamespace _ja = "http://www.elsevier.com/xml/ja/dtd";

        public string ReadXmlToString(string file, ref WordtoXmlconversion.JobInfo pathInfo, ref string dtdName)
        {
            if (String.IsNullOrWhiteSpace(file)) throw new AggregateException();
            if (!File.Exists(file)) throw new FileNotFoundException();

            string xml = File.ReadAllText(file);

            Match match = Regex.Match(xml, @"<!DOCTYPE (\S+?)[\s]+PUBLIC ""(.*?)"" ""(.*?)""");

            if (match.Success)
            {
                string publicString = match.Groups[2].Value;
                string dtdPath = String.Empty;

                switch (publicString)
                {
                    //case "-//ES//DTD book DTD version 5.3.0//EN//XML":
                    //    dtdName = "BOOK530";
                    //    dtdPath = pathInfo.GetDtdPath(dtdName);
                    //    break;

                    //case "-//ES//DTD book DTD version 5.4.0//EN//XML":
                    //    dtdName = "BOOK540";
                    //    dtdPath = pathInfo.GetDtdPath(dtdName);
                    //    break;

                    //case "-//ES//DTD book DTD version 5.5.0//EN//XML":
                    //    dtdName = "BOOK550";
                    //    dtdPath = pathInfo.GetDtdPath(dtdName);
                    //    break;

                    //case "-//ES//DTD book DTD version 5.6.0//EN//XML":
                    //    dtdName = "BOOK560";
                    //    dtdPath = pathInfo.GetDtdPath(dtdName);
                    //    break;

                    //case "-//ES//DTD journal article DTD version 5.2.0//EN//XML":
                    //    dtdName = "ART520";
                    //    dtdPath = pathInfo.GetDtdPath(dtdName);
                    //    break;

                    //case "-//ES//DTD journal article DTD version 5.1.0//EN//XML":
                    //    dtdName = "ART510";
                    //    dtdPath = pathInfo.GetDtdPath(dtdName);
                    //    break;

                    //case "-//ES//DTD journal article DTD version 5.4.0//EN//XML":
                    //    dtdName = "ART540";
                    //    dtdPath = pathInfo.GetDtdPath(dtdName);
                    //    break;

                    //case "-//ES//DTD journal article DTD version 5.5.0//EN//XML":
                    //    dtdName = "ART550";
                    //    dtdPath = pathInfo.GetDtdPath(dtdName);
                    //    break;

                    //case "-//ES//DTD structured bibliographical reference DTD version 5.6.0//EN//XML":
                    //case "-//ES//DTD journal article DTD version 5.6.0//EN//XML":
                    //    dtdName = "ART560";
                    //    dtdPath = pathInfo.GetDtdPath(dtdName);
                    //    break;

                    //case "-//Springer-Verlag//DTD A++ V2.4//EN":
                    //    dtdName = "A++V2.4";
                    //    dtdPath = pathInfo.GetDtdPath(dtdName);
                    //    break;

                    //case "-//OASIS//DTD DocBook XML V5//EN":
                    //    dtdName = "DocBook_5.0";
                    //    dtdPath = pathInfo.GetDtdPath(dtdName);
                    //    break;
                    //case "-//NLM//DTD BITS Book Interchange DTD v2.0 20151225//EN":
                    //    dtdName = "Benjamins_BITS";
                    //    dtdPath = pathInfo.GetDtdPath(dtdName);
                    //    break;
                    //case "-//LEXISNEXIS//DTD Treatise-pub v021//EN//XML":
                    //    //dtdName = "treatiseV021-0000";
                    //    dtdName = "Treatise_v021";
                    //    dtdPath = pathInfo.GetDtdPath(dtdName);
                    //    break;

                    case "-//NLM//DTD Journal Publishing DTD v3.0 20080202//EN": //spirit 51040
                        dtdName = "JATS_SAE";
                        dtdPath = "";// pathInfo.GetDtdPath(dtdName);
                        break;

                    case "-//NLM//DTD BITS Book Interchange DTD v1.0 20130520//EN":
                        dtdName = "BITS";
                        dtdPath = "";// pathInfo.GetDtdPath(dtdName);
                        break;
                }

                if (!String.IsNullOrWhiteSpace(dtdPath))
                {
                    string replace = String.Format(@"<!DOCTYPE {0} PUBLIC ""{1}"" ""{2}""", match.Groups[1].Value, match.Groups[2].Value, dtdPath);
                    if (match.Value != replace) xml = xml.Replace(match.Value, replace);
                }
            }

            return xml;
        }

        public XmlDocument ReadXmlToXmlDocument(string file, ref WordtoXmlconversion.JobInfo pathInfo, ref string dtdName, out XmlNamespaceManager nsm, bool preserveSpace = false)
        {
            string xml = this.ReadXmlToString(file, ref pathInfo, ref dtdName);

            XmlDocument document = new XmlDocument();

            nsm = new XmlNamespaceManager(document.NameTable);
            this.AddNameSpace(ref nsm, dtdName);
            document.PreserveWhitespace = preserveSpace;
            document.LoadXml(xml);

            return document;
        }

        public XDocument ReadXmlToXDocument(string file, ref WordtoXmlconversion.JobInfo pathInfo, ref string dtdName, out XmlNamespaceManager nsm)  // spirit 71594 isQueryRemove added , bool isQueryRemove = false Removed
        {
            string xml = this.ReadXmlToString(file, ref pathInfo, ref dtdName);

            //if (isQueryRemove)  // spirit 71594
            //{
            //    xml = Regex.Replace(xml, @"<!--<(QUERY)(\s+[^<>]*|)>", "<$1>");
            //    xml = Regex.Replace(xml, @"</(QUERY)>-->", "</$1>");
            //}

            nsm = new XmlNamespaceManager(new NameTable());
            nsm.AddNamespace("mml", this._mml.NamespaceName);

            switch (dtdName)
            {
                case "BOOK530": this.AddNameSpace(ref nsm, dtdName); break;

                case "BOOK540": this.AddNameSpace(ref nsm, dtdName); break;

                case "BOOK550": this.AddNameSpace(ref nsm, dtdName); break;

                case "BOOK560": this.AddNameSpace(ref nsm, dtdName); break;

                case "ART520": this.AddNameSpace(ref nsm, dtdName); break;

                case "ART540": this.AddNameSpace(ref nsm, dtdName); break;

                case "ART550": this.AddNameSpace(ref nsm, dtdName); break;

                case "ART560": this.AddNameSpace(ref nsm, dtdName); break;

                case "ART510": this.AddNameSpace(ref nsm, dtdName); break;

                case "DocBook_5":
                case "DocBook_5.0": this.AddNameSpace(ref nsm, dtdName); break;
                case "WileyML3G_2.0":
                    this.AddNameSpace(ref nsm, dtdName);
                    WordtoXmlconversion.Strings.HtmlEntityToUnicode(ref xml, true);
                    break;
            }

            return XDocument.Parse(xml, LoadOptions.PreserveWhitespace);
        }

        private void AddNameSpace(ref XmlNamespaceManager nsm, string dtdName)
        {
            nsm.AddNamespace("mml", this._mml.NamespaceName);

            switch (dtdName.ToUpper())
            {
                case "BOOK530":
                    nsm.AddNamespace("ce", "http://www.elsevier.com/xml/common/dtd");
                    nsm.AddNamespace("sb", "http://www.elsevier.com/xml/common/struct-bib/dtd");
                    nsm.AddNamespace("ta", "http://www.elsevier.com/xml/common/table/dtd");
                    nsm.AddNamespace("ta", "http://www.w3.org/1999/xlink");
                    nsm.AddNamespace("bk", "http://www.elsevier.com/xml/bk/dtd");
                    break;

                case "BOOK540":
                    nsm.AddNamespace("ce", "http://www.elsevier.com/xml/common/dtd");
                    nsm.AddNamespace("sb", "http://www.elsevier.com/xml/common/struct-bib/dtd");
                    nsm.AddNamespace("ta", "http://www.elsevier.com/xml/common/table/dtd");
                    nsm.AddNamespace("ta", "http://www.w3.org/1999/xlink");
                    nsm.AddNamespace("bk", "http://www.elsevier.com/xml/bk/dtd");
                    nsm.AddNamespace("ja", "http://www.elsevier.com/xml/ja/dtd"); //41808 added for simple-article(part)
                    break;

                case "BOOK550":
                    nsm.AddNamespace("ce", "http://www.elsevier.com/xml/common/dtd");
                    nsm.AddNamespace("sb", "http://www.elsevier.com/xml/common/struct-bib/dtd");
                    nsm.AddNamespace("ta", "http://www.elsevier.com/xml/common/table/dtd");
                    nsm.AddNamespace("ta", "http://www.w3.org/1999/xlink");
                    nsm.AddNamespace("bk", "http://www.elsevier.com/xml/bk/dtd");
                    nsm.AddNamespace("ja", "http://www.elsevier.com/xml/ja/dtd"); //41808 added for simple-article(part)
                    break;

                case "BOOK560":
                    nsm.AddNamespace("ce", "http://www.elsevier.com/xml/common/dtd");
                    nsm.AddNamespace("sb", "http://www.elsevier.com/xml/common/struct-bib/dtd");
                    nsm.AddNamespace("ta", "http://www.elsevier.com/xml/common/table/dtd");
                    nsm.AddNamespace("ta", "http://www.w3.org/1999/xlink");
                    nsm.AddNamespace("bk", "http://www.elsevier.com/xml/bk/dtd");
                    nsm.AddNamespace("ja", "http://www.elsevier.com/xml/ja/dtd"); //41808 added for simple-article(part)
                    break;

                case "ART540":
                    nsm.AddNamespace("ce", "http://www.elsevier.com/xml/common/dtd");
                    nsm.AddNamespace("sb", "http://www.elsevier.com/xml/common/struct-bib/dtd");
                    nsm.AddNamespace("ta", "http://www.elsevier.com/xml/common/table/dtd");
                    nsm.AddNamespace("ta", "http://www.w3.org/1999/xlink");
                    nsm.AddNamespace("bk", "http://www.elsevier.com/xml/bk/dtd");
                    nsm.AddNamespace("ja", "http://www.elsevier.com/xml/ja/dtd"); //41808 added for simple-article(part)
                    break;

                case "ART550":
                    nsm.AddNamespace("ce", "http://www.elsevier.com/xml/common/dtd");
                    nsm.AddNamespace("sb", "http://www.elsevier.com/xml/common/struct-bib/dtd");
                    nsm.AddNamespace("ta", "http://www.elsevier.com/xml/common/table/dtd");
                    nsm.AddNamespace("ta", "http://www.w3.org/1999/xlink");
                    nsm.AddNamespace("bk", "http://www.elsevier.com/xml/bk/dtd");
                    nsm.AddNamespace("ja", "http://www.elsevier.com/xml/ja/dtd"); //41808 added for simple-article(part)
                    break;

                case "ART560":
                    nsm.AddNamespace("ce", "http://www.elsevier.com/xml/common/dtd");
                    nsm.AddNamespace("sb", "http://www.elsevier.com/xml/common/struct-bib/dtd");
                    nsm.AddNamespace("ta", "http://www.elsevier.com/xml/common/table/dtd");
                    nsm.AddNamespace("ta", "http://www.w3.org/1999/xlink");
                    nsm.AddNamespace("bk", "http://www.elsevier.com/xml/bk/dtd");
                    nsm.AddNamespace("ja", "http://www.elsevier.com/xml/ja/dtd"); //41808 added for simple-article(part)
                    break;

                case "ART520":
                    nsm.AddNamespace("ce", "http://www.elsevier.com/xml/common/dtd");
                    nsm.AddNamespace("sb", "http://www.elsevier.com/xml/common/struct-bib/dtd");
                    nsm.AddNamespace("ta", "http://www.elsevier.com/xml/common/table/dtd");
                    nsm.AddNamespace("ta", "http://www.w3.org/1999/xlink");
                    nsm.AddNamespace("bk", "http://www.elsevier.com/xml/bk/dtd");
                    break;

                case "ART510":
                    nsm.AddNamespace("ce", "http://www.elsevier.com/xml/common/dtd");
                    nsm.AddNamespace("sb", "http://www.elsevier.com/xml/common/struct-bib/dtd");
                    nsm.AddNamespace("ta", "http://www.elsevier.com/xml/common/table/dtd");
                    nsm.AddNamespace("ta", "http://www.w3.org/1999/xlink");
                    nsm.AddNamespace("bk", "http://www.elsevier.com/xml/bk/dtd");
                    break;

                case "DOCBOOK_5.0":
                    nsm.AddNamespace("xlink", "http://www.w3.org/1999/xlink");
                    nsm.AddNamespace("xml", "http://www.w3.org/XML/1998/namespace");
                    nsm.AddNamespace("docbook", "http://docbook.org/ns/docbook"); //spirit 	43609 
                    break;

                case "NIL":
                    nsm.AddNamespace("svg", "http://www.w3.org/2000/svg");
                    nsm.AddNamespace("xhtml", "http://www.w3.org/1999/xhtml");
                    break;

                case "WILEYML3G_2.0":
                    nsm.AddNamespace("wl", "http://www.wiley.com/namespaces/wiley");
                    nsm.AddNamespace("wiley", "http://www.wiley.com/namespaces/wiley/wiley");
                    break;
                //case "TREATISEV021-0000":
                case "TREATISE_V021":
                    nsm.AddNamespace("tr", "http://www.lexisnexis.com/namespace/sslrp/tr");
                    nsm.AddNamespace("form", "http://www.lexisnexis.com/namespace/sslrp/form");
                    nsm.AddNamespace("fn", "http://www.lexisnexis.com/namespace/sslrp/fn");
                    nsm.AddNamespace("se", "http://www.lexisnexis.com/namespace/sslrp/se");
                    nsm.AddNamespace("core", "http://www.lexisnexis.com/namespace/sslrp/core");
                    nsm.AddNamespace("em", "http://www.lexisnexis.com/namespace/sslrp/em");
                    nsm.AddNamespace("fm", "http://www.lexisnexis.com/namespace/sslrp/fm");
                    nsm.AddNamespace("in", "http://www.lexisnexis.com/namespace/sslrp/in");
                    nsm.AddNamespace("pnfo", "http://www.lexisnexis.com/namespace/sslrp/pnfo");
                    nsm.AddNamespace("lnci", "http://www.lexisnexis.com/namespace/common/lnci");
                    nsm.AddNamespace("lnbdig_case", "http://www.lexisnexis.com/namespace/digest/lnbdig-case");
                    nsm.AddNamespace("lnb_case", "http://www.lexisnexis.com/namespace/case/lnb-case");
                    nsm.AddNamespace("lnb_leg", "http://www.lexisnexis.com/namespace/sslrp/lnb-leg");
                    nsm.AddNamespace("lnb_bul", "http://www.lexisnexis.com/namespace/sslrp/lnb-bulletin");
                    nsm.AddNamespace("header", "http://www.lexisnexis.com/namespace/sslrp/header");
                    nsm.AddNamespace("fi", "http://www.lexisnexis.com/namespace/sslrp/fi");
                    nsm.AddNamespace("ps", "http://www.lexisnexis.com/namespace/sslrp/ps");
                    nsm.AddNamespace("di", "http://www.lexisnexis.com/namespace/sslrp/di");
                    nsm.AddNamespace("glph", "http://www.lexisnexis.com/namespace/sslrp/glph");
                    nsm.AddNamespace("pu", "http://www.lexisnexis.com/namespace/sslrp/pu");
                    nsm.AddNamespace("su", "http://www.lexisnexis.com/namespace/sslrp/su");
                    nsm.AddNamespace("nl", "http://www.lexisnexis.com/namespace/sslrp/nl");
                    nsm.AddNamespace("ls", "http://www.lexisnexis.com/namespace/sslrp/ls");
                    nsm.AddNamespace("lnb_prec", "http://www.lexisnexis.com/namespace/uk/precedent");
                    nsm.AddNamespace("a", "http://relaxng.org/ns/compatability/annotations/1.0");
                    nsm.AddNamespace("xi", "http://www.w3.org/2001/XInclude");
                    nsm.AddNamespace("lnb_prec_cp", "http://www.lexisnexis.com/namespace/uk/precedent-cp");
                    nsm.AddNamespace("atict", "http://www.arbortext.com/namespace/atict");
                    nsm.AddNamespace("m", "http://www.w3.org/1998/Math/MathML");
                    nsm.AddNamespace("meta", "http://www.lexisnexis.com/namespace/sslrp/meta");
                    break;

                case "BITS": //spirit 61880
                    nsm.AddNamespace("xi", "http://www.w3.org/2001/XInclude");
                    nsm.AddNamespace("xsi", "http://www.w3.org/2001/XMLSchema-instance");
                    nsm.AddNamespace("xml", "http://www.w3.org/XML/1998/namespace");
                    nsm.AddNamespace("xlink", "http://www.w3.org/1999/xlink");
                    break;
            }
        }

        public bool CheckJsonXML(string jsonFile, ref WordtoXmlconversion.JobInfo pathInfo, ref string dtdName, out string fileName, ref string errorString, int bibscount = 0)
        {
            fileName = string.Empty;
            if (string.IsNullOrEmpty(jsonFile)) { errorString = "Path not available!"; return false; }

            string jFile = string.Empty;
            FileInfo file = new FileInfo(jsonFile);
            if (file.Exists)
            {
                bool isCommon = false;
                string fName = Path.Combine(file.Directory.FullName, string.Format("{0}@ClientReferences.xml", Regex.Replace(file.Name, @"\.(doc|docx)$", string.Empty, RegexOptions.IgnoreCase)));
                List<string> jsonFiles = file.Directory.GetFiles("*.json").Select(f => Path.GetFileNameWithoutExtension(f.FullName)).ToList();
                if (jsonFiles.Count > 0)
                {
                    List<string> JF = new List<string>();
                    foreach (string S1 in jsonFiles)
                    {
                        if (Regex.IsMatch(S1, @"^(reference)\-", RegexOptions.IgnoreCase))
                        { JF.Add(S1 + ".json"); }
                        else if (Regex.IsMatch(S1, @"_(eXCiteRef)$", RegexOptions.IgnoreCase))
                        { JF.Add(S1 + ".json"); isCommon = true; }
                    }
                    if (JF.Count > 0) { jFile = Path.Combine(file.Directory.FullName, JF.FirstOrDefault()); }
                    else { errorString = "Client reference Json not available!"; return false; }
                }
                else { errorString = "Client reference Json not available!"; return false; }

                if (!string.IsNullOrEmpty(jFile))
                {
                    FileInfo jnFile = new FileInfo(jFile);
                    if (jnFile.Exists)
                    {
                        var json = File.ReadAllText(jnFile.FullName);
                        var jObject = new JObject();
                        JArray JArr = new JArray();
                        try
                        {
                            try
                            {
                                jObject = JObject.Parse(json);
                            }
                            catch (Exception err)
                            {
                                if (Regex.IsMatch(err.Message, @"^(Error reading JObject from JsonReader)"))
                                {
                                    try
                                    {
                                        jObject = null;
                                        JArr = JArray.Parse(json);
                                    }
                                    catch (Exception e1)
                                    {
                                        errorString = e1.Message;
                                        return false;
                                    }
                                }
                                else
                                {
                                    errorString = err.Message;
                                    return false;
                                }
                            }
                            if (jObject != null)
                            {
                                string filename = string.Empty;
                                JArray refArrary = (JArray)jObject["references"];
                                if (refArrary != null)
                                {
                                    FileInfo xfile = new FileInfo(fName);
                                    if (xfile.Exists)
                                    { fileName = fName; return true; }
                                    #region
                                    List<XElement> bibs = new List<XElement>();
                                    foreach (var item in refArrary)
                                    {
                                        JArray interArrary = (JArray)item["interpretations"];
                                        if (interArrary != null)
                                        {
                                            foreach (JObject valueObj in interArrary.Children()["manifestationResource"])
                                            {
                                                foreach (JProperty property in valueObj.Properties())
                                                {
                                                    if (property.Name.ToString() == "fileName")
                                                    { filename = property.Value.ToString(); break; }
                                                }
                                            }
                                        }
                                        if (!string.IsNullOrEmpty(filename))
                                        {
                                            string bibFile = Path.Combine(file.DirectoryName, filename);
                                            if (File.Exists(bibFile))
                                            {
                                                NameTable nt = new NameTable();
                                                XmlNamespaceManager nsm = new XmlNamespaceManager(nt);
                                                XmlDocument bibDo = this.ReadXmlToXmlDocument(bibFile, ref pathInfo, ref dtdName, out nsm, preserveSpace: true);
                                                XDocument bibDoc = XDocument.Parse(bibDo.OuterXml, LoadOptions.PreserveWhitespace); //STAMS::479942
                                                foreach (XElement E0 in bibDoc.XPathSelectElements("//ce:bib-reference", nsm))
                                                {
                                                    string refid = string.Empty;
                                                    XAttribute attid = E0.Attribute("id");
                                                    if (attid != null)
                                                    {
                                                        refid = attid.Value;
                                                        if (!Regex.IsMatch(refid, @"^(ref(\d+))$"))
                                                        {
                                                            Match m = Regex.Match(filename, @"(reference-(ref(\d+))\.xml)$");
                                                            if (m.Success)
                                                            {
                                                                attid.Value = "B" + m.Groups[3].Value;
                                                            }
                                                        }
                                                        else
                                                        { attid.Value = Regex.Replace(refid, @"^ref(\d+)$", "B$1"); }
                                                    }
                                                    else
                                                    {
                                                        Match m = Regex.Match(filename, @"(reference-(ref(\d+))\.xml)$");
                                                        if (m.Success)
                                                        {
                                                            XAttribute att = new XAttribute("id", "B" + m.Groups[3].Value);
                                                            E0.Add(att);
                                                        }
                                                    }

                                                    XAttribute A1 = E0.Attribute("isJaiGo");
                                                    if (A1 != null) A1.Remove();
                                                    A1 = E0.Attribute("isReference");
                                                    if (A1 != null) A1.Remove();
                                                    A1 = E0.Attribute("isVerified");
                                                    if (A1 != null) A1.Remove();
                                                    bibs.Add(E0);
                                                }
                                            }
                                        }
                                    }
                                    if (bibs.Count > 0)
                                    {
                                        if (bibscount == 0) { }
                                        else if (bibscount != bibs.Count) { errorString = "Json references xml count mismatch in document references count."; return false; }
                                        XDocument xDoc = new XDocument(new XElement("simple-article"));
                                        XElement root = xDoc.Element("simple-article");

                                        XAttribute xAttri = new XAttribute("Version", "5.6");
                                        root.Add(xAttri);
                                        XElement item = new XElement("item-info", new XElement("jid"), new XElement(this._ce + "pii"), new XElement(this._ce + "copyright", new XAttribute("type", "full-transfer"), new XAttribute("year", DateTime.Now.Year)), "Elsevier B.V.");
                                        XElement head = new XElement("simple-head", new XElement(this._ce + "title", new XText("References")));
                                        root.Add(item);
                                        root.Add(head);
                                        XElement tail = new XElement("simple-tail");
                                        XElement biblio = new XElement(this._ce + "bibliography");
                                        XElement heading = new XElement(this._ce + "section-title", new XText("References"));
                                        if (heading != null) { biblio.AddFirst(heading); }
                                        XElement sec = new XElement(this._ce + "bibliography-sec", new XAttribute("id", "bs0005"), bibs);
                                        biblio.Add(sec);
                                        tail.Add(biblio);
                                        root.Add(tail);
                                        Reference_SaveXml(xDoc, fName, dtdName);
                                        fileName = fName;
                                        //NameTable nt = new NameTable();
                                        //XmlNamespaceManager nsm = new XmlNamespaceManager(nt);
                                        //XmlDocument xmlDocument = this.ReadXmlToXmlDocument(fName, ref pathInfo, ref dtdName, out nsm);
                                        //XDocument xmlDoc = null;
                                        //xmlDoc = XDocument.Parse(xmlDocument.OuterXml);
                                        //List<Spice3G.Functional.LinkableObject> objs = GetBibliographyNumbered(xmlDoc, nsm);
                                        //if (objs.Count > 0)
                                        //{
                                        //    Spice3G.Utilities.Strings.SerializationCitation(fName.Replace(".xml", ".bibs"), ref objs);
                                        //}
                                    }
                                    #endregion
                                }
                            }
                            else if (JArr != null)
                            {
                                string filename = string.Empty;
                                FileInfo xfile = new FileInfo(fName);
                                if (xfile.Exists)
                                { fileName = fName; return true; }
                                List<XElement> bibs = new List<XElement>();
                                var jsonObjects = JArr.OfType<JObject>().ToList();
                                foreach (var jtoken in jsonObjects)
                                {
                                    JArray experiencesArrary = (JArray)jtoken["ref_items"];
                                    if (experiencesArrary != null)
                                    {
                                        #region ref items
                                        foreach (var item in experiencesArrary)
                                        {
                                            item["refout"] = Regex.Replace(item["refout"].ToString(), "( isVerified=\"(true|false)\")", "", RegexOptions.IgnoreCase);
                                            string xml = item["refout"].ToString();

                                            if (Regex.IsMatch(xml, @"^(<ref )"))
                                            {
                                                XDocument mDoc = XDocument.Parse(xml, LoadOptions.PreserveWhitespace);

                                                XElement E0 = mDoc.XPathSelectElement("//ref");
                                                if (E0 != null)
                                                {
                                                    string refid = string.Empty;
                                                    XAttribute attid = E0.Attribute("id");
                                                    if (attid != null)
                                                    {
                                                        refid = attid.Value;
                                                        //if (!Regex.IsMatch(refid, @"^(ref(\d+))$"))
                                                        //{
                                                        //    Match m = Regex.Match(filename, @"(reference-(ref(\d+))\.xml)$");
                                                        //    if (m.Success)
                                                        //    {
                                                        //        attid.Value = "B" + m.Groups[3].Value;
                                                        //    }
                                                        //}
                                                        //else
                                                        //{ attid.Value = Regex.Replace(refid, @"^ref(\d+)$", "B$1"); }
                                                    }
                                                    //else
                                                    //{
                                                    //    Match m = Regex.Match(filename, @"(reference-(ref(\d+))\.xml)$");
                                                    //    if (m.Success)
                                                    //    {
                                                    //        XAttribute att = new XAttribute("id", "B" + m.Groups[3].Value);
                                                    //        E0.Add(att);
                                                    //    }
                                                    //}
                                                    XAttribute A1 = E0.Attribute("isJaiGo");
                                                    if (A1 != null) A1.Remove();
                                                    A1 = E0.Attribute("isReference");
                                                    if (A1 != null) A1.Remove();
                                                    A1 = E0.Attribute("isVerified");
                                                    if (A1 != null) A1.Remove();
                                                    bibs.Add(E0);
                                                }
                                            }
                                        }
                                    }
                                }
                                if (bibs.Count > 0)
                                {
                                    if (bibscount == 0) { }
                                    else if (bibscount != bibs.Count) { errorString = "Json references xml count mismatch in document references count."; return false; }
                                    XDocument xDoc = new XDocument(new XElement("article"));
                                    XElement root = xDoc.Element("article");

                                    XAttribute xAttri = new XAttribute("dtd-version", "1.1");
                                    root.Add(xAttri);
                                    //XElement item = new XElement("item-info", new XElement("jid"), new XElement(this._ce + "pii"), new XElement(this._ce + "copyright", new XAttribute("type", "full-transfer"), new XAttribute("year", DateTime.Now.Year)), "Elsevier B.V.");
                                    XElement head = new XElement("front", new XElement("article-meta"));
                                    //root.Add(item);
                                    root.Add(head);
                                    XElement tail = new XElement("back");
                                    XElement biblio = new XElement("ref-list");
                                    XElement heading = new XElement("title", new XText("References"));
                                    if (heading != null) { biblio.AddFirst(heading); }
                                    biblio.Add(bibs);
                                    tail.Add(biblio);
                                    root.Add(tail);
                                    Reference_SaveXml(xDoc, fName, dtdName);
                                    fileName = fName;
                                    //NameTable nt = new NameTable();
                                    //XmlNamespaceManager nsm = new XmlNamespaceManager(nt);
                                    //XmlDocument xmlDocument = this.ReadXmlToXmlDocument(fName, ref pathInfo, ref dtdName, out nsm);
                                    //XDocument xmlDoc = null;
                                    //xmlDoc = XDocument.Parse(xmlDocument.OuterXml);
                                    //List<Spice3G.Functional.LinkableObject> objs = GetBibliographyNumbered(xmlDoc, nsm);
                                    //if (objs.Count > 0)
                                    //{
                                    //    Spice3G.Utilities.Strings.SerializationCitation(fName.Replace(".xml", ".bibs"), ref objs);
                                    //}
                                }
                                #endregion
                            }
                        }
                        catch (Exception err)
                        {
                            errorString = err.Message;
                            return false;
                        }
                    }
                }
                else { errorString = "Client reference Json not available!"; return false; }
            }
            return true;
        }

        public void Reference_SaveXml(XDocument doc, string file, string dtd)
        {
            Dictionary<string, XNode> replace = new Dictionary<string, XNode>()
            {
                { "\u00A0", new XElement(this._ce + "hsp", new XAttribute("sp", "0.25")) },
                { "\u2002", new XElement(this._ce + "hsp", new XAttribute("sp", "0.5")) },
                { "\u2003", new XElement(this._ce + "hsp", new XAttribute("sp", "1")) },
                { "\u2004", new XElement(this._ce + "hsp", new XAttribute("sp", "0.33")) },
                { "\u2005", new XElement(this._ce + "hsp", new XAttribute("sp", "0.25")) },
                { "\u2006", new XElement(this._ce + "hsp", new XAttribute("sp", "0.17")) },
                { "\u2007", new XElement(this._ce + "hsp", new XAttribute("sp", "0.15")) },
                { "\u2008", new XElement(this._ce + "hsp", new XAttribute("sp", "0.14")) },
                { "\u2009", new XElement(this._ce + "hsp", new XAttribute("sp", "0.12")) },
                { "\u200A", new XElement(this._ce + "hsp", new XAttribute("sp", "0.10")) },
                { "\u200B", new XElement(this._ce + "hsp", new XAttribute("sp", "0.0")) },
                { "\u202F", new XElement(this._ce + "hsp", new XAttribute("sp", "0.25")) },
                { "\u205F", new XElement(this._ce + "hsp", new XAttribute("sp", "0.12")) },
                { "\u3000", new XElement(this._ce + "hsp", new XAttribute("sp", "0.1")) },
                { "\uFEFF", new XElement(this._ce + "hsp", new XAttribute("sp", "0.0")) },
                { "\u02D9", new XElement(this._ce + "glyph", new XAttribute("name", "rad")) },
                { "\u2500", new XElement(this._ce + "glyph", new XAttribute("name", "sbnd")) },
                { "\u2550", new XElement(this._ce + "glyph", new XAttribute("name", "dbnd")) },
                //{ "\u2630", new XElement(this._ce + "glyph", new XAttribute("name", "tbnd")) },
                { WordtoXmlconversion.SpiceBase._sbond, new XElement(this._ce + "glyph", new XAttribute("name", "sbnd")) },
                { WordtoXmlconversion.SpiceBase._dbond, new XElement(this._ce + "glyph", new XAttribute("name", "dbnd")) },
                { WordtoXmlconversion.SpiceBase._tbond, new XElement(this._ce + "glyph", new XAttribute("name", "tbnd")) }
            };

            XDocumentType XDType = doc.DocumentType;
            if (XDType != null) { XDType.Remove(); }
            this.ReplaceCharacterWithNode(doc.Root, replace, new List<XName> { this._mml + "math", this._ce + "source-text" });

            XmlWriterSettings xws = new XmlWriterSettings();
            xws.Indent = false;
            xws.IndentChars = String.Empty;
            xws.NamespaceHandling = NamespaceHandling.OmitDuplicates;
            //xws.Encoding = new UTF8Encoding(false);
            xws.OmitXmlDeclaration = true;


            using (StreamWriter stream = new StreamWriter(file, false, new UTF8Encoding(false)))
            {
                stream.Write("<?xml version=\"1.0\" encoding=\"utf-8\"?>");

                switch (dtd)
                {
                    case "ART520":
                        stream.Write(String.Format("<!DOCTYPE {0} PUBLIC \"-//ES//DTD journal article DTD version 5.2.0//EN//XML\" \"art520.dtd\">", doc.Root.Name.LocalName));
                        break;

                    case "ART540":
                        stream.Write(String.Format("<!DOCTYPE {0} PUBLIC \"-//ES//DTD journal article DTD version 5.4.0//EN//XML\" \"art540.dtd\">", doc.Root.Name.LocalName));
                        break;

                    case "ART550":
                        stream.Write(String.Format("<!DOCTYPE {0} PUBLIC \"-//ES//DTD journal article DTD version 5.5.0//EN//XML\" \"art550.dtd\">", doc.Root.Name.LocalName));
                        break;

                    case "ART560":
                        stream.Write(String.Format("<!DOCTYPE {0} PUBLIC \"-//ES//DTD journal article DTD version 5.6.0//EN//XML\" \"art560.dtd\">", doc.Root.Name.LocalName));
                        break;

                    case "BOOK530":
                        stream.Write(String.Format("<!DOCTYPE {0} PUBLIC \"-//ES//DTD book DTD version 5.3.0//EN//XML\" \"book530.dtd\">", doc.Root.Name.LocalName));
                        break;

                    case "BOOK540":
                        stream.Write(String.Format("<!DOCTYPE {0} PUBLIC \"-//ES//DTD book DTD version 5.4.0//EN//XML\" \"book540.dtd\">", doc.Root.Name.LocalName));
                        break;

                    case "BOOK550":
                        stream.Write(String.Format("<!DOCTYPE {0} PUBLIC \"-//ES//DTD book DTD version 5.5.0//EN//XML\" \"book550.dtd\">", doc.Root.Name.LocalName));
                        break;

                    case "BOOK560":
                        stream.Write(String.Format("<!DOCTYPE {0} PUBLIC \"-//ES//DTD book DTD version 5.6.0//EN//XML\" \"book560.dtd\">", doc.Root.Name.LocalName));
                        break;

                }

                StringBuilder sb = new StringBuilder();

                using (XmlWriter writer = XmlWriter.Create(sb, xws))
                { doc.Save(writer); }

                sb.Replace("<!--[INS]--><!--[/INS]-->", string.Empty);
                sb.Replace(" />", "/>");

                if (Regex.IsMatch(dtd, @"^(ART560|ART550|BOOK550|BOOK560)$"))
                {
                    do
                    {
                        Match mat = Regex.Match(sb.ToString(), @"<ce:hsp sp=""([^<>]*)em""[\s]?/>");
                        if (mat.Success)
                        {
                            string str = sb.ToString();
                            sb.Replace(mat.Value, string.Format("<ce:hsp sp=\"{0}\"/>", mat.Groups[1].Value));
                            if (str == sb.ToString()) break;
                        }
                        else break;
                    }
                    while (true);

                    do
                    {
                        Match match = Regex.Match(sb.ToString(), @"<ce:hsp sp=""([^<>]*)""/><ce:hsp sp=""([^<>]*)""/>");
                        if (match.Success)
                        {
                            float f1 = 0F; float f2 = 0F;
                            if (float.TryParse(match.Groups[1].Value, out f1) && float.TryParse(match.Groups[2].Value, out f2))
                            {
                                sb.Replace(match.Value, string.Format("<ce:hsp sp=\"{0}\"/>", (f1 + f2)));
                            }
                            else break;
                        }
                        else break;
                    }
                    while (true);
                }

                string xml = this.Elsevier_RemoveNamespaceDeclaration(sb.ToString(), new List<string> { "article", "book-review", "exam", "simple-article", "index", "chapter", "bibliography", "examination", "fb-non-chapter", "glossary", "introduction" });

                xml = xml.Replace(" />", "/>");
                xml = Regex.Replace(xml, @"\r[\s]+<", "<");
                xml = Regex.Replace(xml, @"\n[ ]+<", "<");

                stream.Write(xml);
            }
        }

        protected string Elsevier_RemoveNamespaceDeclaration(string value, List<string> elements)
        {
            Regex regex = new Regex(String.Format(@"<({0})( [^<>]+)>", (elements == null || elements.Count <= 0) ? @"(?:\w+:|)\w+" : String.Join("|", elements)));
            return regex.Replace(value, delegate (Match match)
            {
                string val = match.Groups[2].Value;
                val = val.Replace(" xmlns:mml=\"http://www.w3.org/1998/Math/MathML\"", String.Empty);
                val = val.Replace(" xmlns:ce=\"http://www.elsevier.com/xml/common/dtd\"", String.Empty);
                val = val.Replace(" xmlns:sa=\"http://www.elsevier.com/xml/common/struct-aff/dtd\"", String.Empty);
                val = val.Replace(" xmlns:sb=\"http://www.elsevier.com/xml/common/struct-bib/dtd\"", String.Empty);
                val = val.Replace(" xmlns:tb=\"http://www.elsevier.com/xml/common/table/dtd\"", String.Empty);
                val = val.Replace(" xmlns:xlink=\"http://www.w3.org/1999/xlink\"", String.Empty);
                return String.Format("<{0}{1}>", match.Groups[1].Value, val);
            });
        }

        protected int ReplaceCharacterWithNode(XElement element, Dictionary<string, XNode> replace, List<XName> ignore = null)
        {
            if (replace.Count > 0)
            {
                if (ignore == null) ignore = new List<XName>();

                Regex pattern = new Regex(WordtoXmlconversion.RegularExpressions.BuildRegularExpression(replace.Keys.ToList()));

                return this.ReplaceCharacterWithNode(element, ref replace, ref ignore, ref pattern);
            }

            return 0;
        }

        private int ReplaceCharacterWithNode(XElement element, ref Dictionary<string, XNode> replace, ref List<XName> ignore, ref Regex pattern)
        {
            int count = 0;

            if (!ignore.Contains(element.Name) && pattern.IsMatch(element.Value))
            {
                foreach (XNode child in element.Nodes().Reverse())
                {
                    switch (child.NodeType)
                    {
                        case XmlNodeType.Text:
                            count += this.ReplaceCharacterWithNode(child as XText, ref replace, ref ignore, ref pattern);
                            break;

                        case XmlNodeType.Element:
                            count += this.ReplaceCharacterWithNode(child as XElement, ref replace, ref ignore, ref pattern);
                            break;
                    }
                }
            }

            return count;
        }

        private int ReplaceCharacterWithNode(XText text, ref Dictionary<string, XNode> replace, ref List<XName> ignore, ref Regex pattern)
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

        public List<WordtoXmlconversion.LinkableObject> GetBibliographyNumbered(XDocument bibDoc, XmlNamespaceManager nsm, bool splitPartReference = false, bool alphaNumeric = false)
        {
            List<WordtoXmlconversion.LinkableObject> obj = new List<WordtoXmlconversion.LinkableObject>();
            Dictionary<XElement, string> paragraphs = this.GetBibElement(bibDoc, nsm);

            foreach (KeyValuePair<XElement, string> kvp in paragraphs)
            {
                XElement para = kvp.Key;
                string id = kvp.Value;
                int count = 0;

                foreach (XElement control in para.Elements())
                {
                    if (control.Name.LocalName == "label")
                    {
                        string label = WordtoXmlconversion.LinkableObject.CleanNumber(control.Value);

                        Match match = Regex.Match(label, @"[\u002A\u2022]+$");

                        if (match.Success)
                        {
                            label = label.Replace(match.Value, string.Empty);
                        }

                        if (count > 2) break;
                        obj.Add(new WordtoXmlconversion.LinkableObject("#", label, id, 1, null, "en"));
                    }
                }

            }
            return obj;
        }

        public Dictionary<XElement, string> GetBibElement(XDocument bibDoc, XmlNamespaceManager nsm)
        {
            Dictionary<XElement, string> elements = new Dictionary<XElement, string>();

            foreach (XElement E0 in bibDoc.XPathSelectElements("//ce:bib-reference", nsm))
            {
                XAttribute att = E0.Attribute("id");
                elements.Add(E0, att.Value);
            }
            return elements;
        }

        public void SequentialID(XmlNamespaceManager xsnm, XDocument xdoc, string[,] seqID, int start, int increment, string id_suf, ref Dictionary<string, string> idList)
        {
            if (seqID == null) return;

            for (int c = (seqID.Length / 3) - 1; c >= 0; c--)
            {
                bool can = (seqID[c, 2] == true.ToString() ? true : false);
                long count = start;
                List<XElement> xList = xdoc.XPathSelectElements(seqID[c, 0], xsnm).ToList();
                if (xList.Count == 0) continue;
                foreach (XElement xNode in xList)
                {
                    string ostr = string.Empty;
                    string tstr = string.Format(seqID[c, 1], count) + id_suf;
                    XAttribute att = xNode.Attribute("id");
                    if (att != null)
                    {
                        ostr = att.Value;
                        att.Value = tstr;
                    }

                    if (can && !string.IsNullOrEmpty(ostr))
                    {
                        if (!idList.ContainsKey(ostr)) idList.Add(ostr, tstr);
                    }
                    count += increment;
                }
                //if (idList.Count > 0)
                //{
                //    CrossRefSequence(xdoc, ref idList, xsnm);
                //}
                //idList.Clear();
            }
        }

        public XDocument ProcessHeadTailXML(string path, ref WordtoXmlconversion.JobInfo pathInfo, ref string dtdName, ref XmlNamespaceManager nsm)
        {
            XDocument xDoc = null;
            if (!string.IsNullOrEmpty(path))
            {
                bool isVaild = false;
                string xml = File.ReadAllText(path);
                if (!Regex.IsMatch(xml, @"<!(DOCTYPE)\b") && !Regex.IsMatch(xml, @"<(component)\b"))
                {
                    isVaild = false;
                }
                else
                {
                    Match match = Regex.Match(xml, @"^([\s\S]*?)(<component(\s[^<>]*|)>)");
                    if (match.Success)
                    {
                        if (Regex.IsMatch(match.Value, @" version=""2\.0"""))
                        { isVaild = true; }
                        else if (Regex.IsMatch(match.Value, @" version=""1\.0\.3"""))
                        { isVaild = true; }
                    }
                }
                if (isVaild)
                {
                    try
                    {
                        XmlDocument xmlDoc = this.ReadXmlToXmlDocument(path, ref pathInfo, ref dtdName, out nsm, preserveSpace: true);
                        xDoc = XDocument.Parse(xmlDoc.OuterXml);
                        isVaild = true;
                    }
                    catch
                    { isVaild = false; }
                }
            }
            return xDoc;
        }
    }


}
