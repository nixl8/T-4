using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Xml;
using System.Xml.Linq;
using System.Xml.XPath;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using System.Data;
using DocumentFormat.OpenXml.Wordprocessing;
using System.Runtime.InteropServices;
using DocumentFormat.OpenXml.Spreadsheet;
using System.Reflection.Emit;
using DocumentFormat.OpenXml.Drawing.Diagrams;
using DocumentFormat.OpenXml.Drawing.Charts;
using System.Collections;
using DocumentFormat.OpenXml.ExtendedProperties;
using DocumentFormat.OpenXml.Bibliography;
using AuthorName;
using System.Security.Cryptography;
using Aspose.Words.Bibliography;
using System.Runtime.Intrinsics.X86;
using static WordtoXmlconversion.ExportXml_JATS;
using Aspose.Words.Rendering;
using Aspose.Words.Tables;
using static WordtoXmlconversion.ExportXml;
using DocumentFormat.OpenXml.Office2013.Drawing.ChartStyle;
using DocumentFormat.OpenXml.Presentation;
using static WordtoXmlconversion.MainConversion.references;

namespace WordtoXmlconversion
{
    partial class ExportXml_JATS
    {
        public class Journal
        {
            public string JournalID { get; set; }
            public string JournalName { get; set; }
            public string Coden { get; set; }
            public string Issn { get; set; }
            public string Eissn { get; set; }
        }

        public class Manuscript
        {
            public string E2e_provider { get; set; }
            public string MscId { get; set; }
            public string MscNo { get; set; }
            public string Doi { get; set; }
            public string MscPubTypeName { get; set; }
            public string NlmTypeName { get; set; }
            public int MscPriority { get; set; }
            public string AsapSkip { get; set; }
            public int LevelOfEffort { get; set; }
            public double LevelOfEffortProbability1 { get; set; }
            public double LevelOfEffortProbability2 { get; set; }
            public double LevelOfEffortProbability3 { get; set; }
            public string LicenseType { get; set; }
            public string VirtualSpecIssue { get; set; }
        }

        public class JATS_Journals
        {
            public List<JATS_Journal> JATS_journals { get; set; }
        }

        public class JATS_Journal
        {
            public string JATS_journal_id { get; set; }
            public string JATS_journal_name { get; set; }
            public string JATS_journal_acronyms { get; set; }
            public string JATS_expedite_non_expedite { get; set; }
        }

        public class LicenseType
        {
            public string? JATSLicenseType { get; set; }
            public string? copyright_statement { get; set; }
            public string? copyright_year { get; set; }
            public string? copyright_holder { get; set; }
            public string? ali_free_to_read { get; set; }
            public string? license { get; set; }
            public string? ail_license_ref { get; set; }
            public string? Text { get; set; }
        }

        public class LicenseTypesRoot
        {
            public List<LicenseType>? license_types { get; set; }
        }

        public class CompositionVariants
        {
            [JsonProperty("var_color_scheme")]
            public string VarColorScheme { get; set; }

            [JsonProperty("var_color_shading")]
            public string VarColorShading { get; set; }

            [JsonProperty("var_skip_h1_icons")]
            public string VarSkipH1Icons { get; set; }

            [JsonProperty("var_color_bar")]
            public string VarColorBar { get; set; }

            [JsonProperty("var_abs_1_col")]
            public string VarAbs1Col { get; set; }

            [JsonProperty("var_skip_h2")]
            public string VarSkipH2 { get; set; }

            [JsonProperty("var_contrib_as_end_byline")]
            public string VarContribAsEndByline { get; set; }

            [JsonProperty("var_sec_highlight")]
            public string VarSecHighlight { get; set; }

            [JsonProperty("var_suppress_doc_title")]
            public string VarSuppressDocTitle { get; set; }

            [JsonProperty("var_suppress_doc_contrib")]
            public string VarSuppressDocContrib { get; set; }

            [JsonProperty("jrnl_citation_disp_style")]
            public string JrnlCitationDispStyle { get; set; }

            [JsonProperty("page_columns")]
            public int PageColumns { get; set; }

            [JsonProperty("var_alt_rule")]
            public string VarAltRule { get; set; }

            [JsonProperty("var_alt_links")]
            public string VarAltLinks { get; set; }

            [JsonProperty("var_web_presentation_style")]
            public string VarWebPresentationStyle { get; set; }

            [JsonProperty("var_alt_captions")]
            public string VarAltCaptions { get; set; }

            [JsonProperty("var_partner_journal")]
            public string VarPartnerJournal { get; set; }
        }


        public class RootObject
        {
            public Journal Journal { get; set; }
            public Manuscript Manuscript { get; set; }
            [JsonProperty("composition_variants")]
            public CompositionVariants CompositionVariants { get; set; }
        }
        protected void SequentialID_JATS14(ref Dictionary<string, string> IDs, ref List<string> UsedID, bool all, int sCount, int inc)
        {
            this.SequentialID(ref IDs, ref UsedID, "//supplementary-material[child::label]", "id", "SM{0}", all, sCount, inc);
            this.SequentialID(ref IDs, ref UsedID, "//notes[@notes-type and not(child::label)]", "id", "notes{0}", all, sCount, inc);
            this.SequentialID(ref IDs, ref UsedID, "//notes[@notes-type and (child::label)]", "id", "Anote{0}", all, sCount, inc);
            this.SequentialID(ref IDs, ref UsedID, "//aff", "id", "aff{0}", all, sCount, inc);
            this.SequentialID(ref IDs, ref UsedID, "//corresp", "id", "cor{0}", all, sCount, inc);
            this.SequentialID(ref IDs, ref UsedID, "//contrib", "id", "ath{0}", all, sCount, inc);
            //this.SequentialID(ref IDs, ref UsedID, "//abstract", "id", "abs{0}", all, sCount, inc);
            this.SequentialID(ref IDs, ref UsedID, "//sig-block", "id", "sigb{0}", all, sCount, inc);
            this.SequentialID(ref IDs, ref UsedID, "//sig", "id", "sig{0}", all, sCount, inc);
            this.SequentialID(ref IDs, ref UsedID, "//collab[not(ancestor::ref)]", "id", "coll{0}", all, sCount, inc);
            this.SequentialID(ref IDs, ref UsedID, "//sec", "id", "sec{0:0}", all, 1, inc, child: "label", removeChild: false);
            //this.SequentialID(ref IDs, ref UsedID, "//sec", "id", "sec{0:0}", all, sCount, inc);

            this.SequentialID(ref IDs, ref UsedID, "//fig[child::label and not(@Spice3G='pla' or @Spice3G='sch' or @Spice3G='str' or @Spice3G='cha')]", "id", "fig{0}", all, sCount, inc);
            this.SequentialID(ref IDs, ref UsedID, "//fig[@Spice3G='cha' and child::label]", "id", "cht{0}", all, sCount, inc);
            this.SequentialID(ref IDs, ref UsedID, "//fig[@Spice3G='pla' and child::label]", "id", "plate{0}", all, sCount, inc);
            this.SequentialID(ref IDs, ref UsedID, "//fig[@Spice3G='sch' and child::label]", "id", "sch{0}", all, sCount, inc);
            //this.SequentialID(ref IDs, ref UsedID, "//fig[@Spice3G='str']", "id", "-abs{0}", all, count, inc);

            this.SequentialID(ref IDs, ref UsedID, "//ack", "id", "ack{0}", all, sCount, inc);
            this.SequentialID(ref IDs, ref UsedID, "//table-wrap", "id", "tbl{0}", all, sCount, inc);
            this.SequentialID(ref IDs, ref UsedID, "//boxed-text", "id", "box{0:0000}", all, sCount, inc);
            this.SequentialID(ref IDs, ref UsedID, "//ref", "id", "ref{0}", all, sCount, inc);
            this.SequentialID(ref IDs, ref UsedID, "//term", "id", "G{0}", all, sCount, inc);
            this.SequentialID(ref IDs, ref UsedID, "//disp-formula[child::label]", "id", "eq{0}", all, sCount, inc);
            //karups this.SequentialID(ref IDs, ref UsedID, "//disp-formula[child::label]", "id", "eq{0}", all, sCount, inc, child: "label", removeChild: false); //Spirit #: 58521
            this.SequentialID(ref IDs, ref UsedID, "//chem-struct", "id", "chem{0}", all, sCount, inc);
            this.SequentialID(ref IDs, ref UsedID, "//mixed-citation", "id", "cit{0}", all, sCount, inc);
            this.SequentialID(ref IDs, ref UsedID, "//table-wrap-foot//fn", "id", "tfn{0}", all, sCount, inc);
            this.SequentialID(ref IDs, ref UsedID, "//fn[not(ancestor::table-wrap-foot)]", "id", "fn{0}", all, sCount, inc);
            this.SequentialID(ref IDs, ref UsedID, "//QUERY", "id", "AQ{0}", all, sCount, inc);
            this.SequentialID(ref IDs, ref UsedID, "//def-list", "id", "dl{0}", all, sCount, inc);
            //this.SequentialID(ref IDs, ref UsedID, "//notes[@notes-type]", "id", "notes{0}", all, sCount, inc);
            //this.SequentialID(ref IDs, ref UsedID, "//abstract[@specific-use='toc-graphic']", "id", "tgr{0}", all, sCount, inc);
            //this.SequentialID(ref IDs, ref UsedID, "//abstract[@abstract-type='graphical' and not(@specific-use)]", "id", "agr{0}", all, sCount, inc);
            this.SequentialID(ref IDs, ref UsedID, "//graphic[not(@Type='DisplayImage')]", "id", "gr{0}", all, sCount, inc);
            this.SequentialID(ref IDs, ref UsedID, "//inline-graphic", "id", "igr{0}", all, sCount, inc);
            this.SequentialID(ref IDs, ref UsedID, "//app", "id", "app{0}", all, sCount, inc);
        }

        protected void PartialSequentialID_JATS14(ref Dictionary<string, string> IDs, ref List<string> UsedID, bool all, int sCount, int inc)
        {
            try 
            {
                this.SequentialID(ref IDs, ref UsedID, "//p", "id", "p{0:0000}", all, sCount, inc);
                this.SequentialID(ref IDs, ref UsedID, "//fig[not(child::label)]", "id", "unfig{0:0000}", all, sCount, inc);
                this.SequentialID(ref IDs, ref UsedID, "//table-wrap[not(child::label)]", "id", "untb1{0:0000}", all, sCount, inc);
                this.SequentialID(ref IDs, ref UsedID, "//sec/title", "id", "st{0:0000}", all, sCount, inc);
                this.SequentialID(ref IDs, ref UsedID, "//statement", "id", "stmt{0:0000}", all, sCount, inc);
                this.SequentialID(ref IDs, ref UsedID, "//list", "id", "list{0:0000}", all, sCount, inc);
                this.SequentialID(ref IDs, ref UsedID, "//disp-formula-group", "id", "eqgrp{0:0000}", all, sCount, inc);
                //this.SequentialID(ref IDs, ref UsedID, "//abstract[@specific-use='toc-graphic']", "id", "tgr{0}", all, sCount, inc);
                //this.SequentialID(ref IDs, ref UsedID, "//abstract[@abstract-type='graphical' and not(@specific-use)]", "id", "agr{0}", all, sCount, inc);
                this.SequentialID(ref IDs, ref UsedID, "//disp-formula[not(child::label)]", "id", "ueq{0:0000}", all, sCount, inc);
                //this.SequentialID(ref IDs, ref UsedID, "//abstract[@abstract-type='graphical' and not(@specific-use)]/fig/graphic", "id", "agr{0}", all, sCount, inc);
                //this.SequentialID(ref IDs, ref UsedID, "//abstract[@specific-use='toc-graphic']/fig/graphic", "id", "tgr{0}", all, sCount, inc);
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error occurred in JATS14 Sequential id:" + ex.Message);
                Console.WriteLine(ex.StackTrace);
            }
        }

        private static void AddPrefixElement(IEnumerable<XNode> nodes, XNamespace xMMLNS)
        {
            foreach (XNode node in nodes)
            {
                if (node.NodeType == XmlNodeType.Element && Regex.IsMatch(((XElement)node).Name.LocalName.ToString(), "(table|tgroup|thead|tbody|row|entry|colspec)", RegexOptions.IgnoreCase))
                {
                    ((XElement)node).Name = xMMLNS + ((XElement)node).Name.LocalName;
                    AddPrefixElement(((XElement)node).Nodes(), xMMLNS);
                }
            }
        }

        public static string GenerateStringfromSteam(Stream s)
        {
            StreamReader reader = new StreamReader(s);
            return reader.ReadToEnd();
        }

        public static JATS_Journal? GetJATSJournalName(string filePath, string journalId)
        {
            try
            {
                string jsonContent = File.ReadAllText(filePath);
                JATS_Journals data = JsonConvert.DeserializeObject<JATS_Journals>(jsonContent);
                var foundJournal = data.JATS_journals.FirstOrDefault(j => j.JATS_journal_id.ToUpper().Equals(journalId.ToUpper()));
                if(foundJournal!=null)
                {
                    return foundJournal;//.JATS_journal_acronyms.ToString();
                }
                else
                {
                    return null;
                }
            }
            catch (FileNotFoundException)
            {
                Console.WriteLine($"Error: The file at {filePath} was not found.");
                return null;
            }
            catch (JsonException)
            {
                Console.WriteLine("Error: The JSON file is invalid.");
                return null;
            }
        }

        public static LicenseType? GetJATSLicense(string filePath, string Licenseid)
        {
            try
            {
                if(string.IsNullOrEmpty(Licenseid)|| Licenseid==" ")
                {
                    Licenseid = "None";
                }
                string jsonContent = File.ReadAllText(filePath);
                LicenseTypesRoot data = JsonConvert.DeserializeObject<LicenseTypesRoot>(jsonContent);
                var foundJournal = data.license_types.FirstOrDefault(j => j.JATSLicenseType.Equals(Licenseid.ToUpper()));
                if (foundJournal != null)
                {
                    return foundJournal;
                }
                else
                {
                    return null;
                }
            }
            catch (FileNotFoundException)
            {
                Console.WriteLine($"Error: The file at {filePath} was not found.");
                return null;
            }
            catch (JsonException)
            {
                Console.WriteLine("Error: The JSON file is invalid.");
                return null;
            }
        }

        protected void TuneXml_JATS14()
        {
            try
            {
                string jsonString = null;
                RootObject data = null;
                string mscnoname = string.Empty;
                string specialIssue = string.Empty;

                if (Program._jsonmetaFile != null)
                {
                    jsonString = GenerateStringfromSteam(Program._jsonmetaFile);

                    if (!string.IsNullOrEmpty(jsonString))
                    {
                        data = JsonConvert.DeserializeObject<RootObject>(jsonString);

                        // Now you can access the data using the C# objects
                        Console.WriteLine($"Journal Name: {data.Journal.JournalName}");
                        Console.WriteLine($"Manuscript DOI: {data.Manuscript.Doi}");
                        //Console.WriteLine($"Composition Variant - Skip H2: {data.CompositionVariants.VarSkipH2}");
                        //Console.WriteLine($"Composition Variant - Page Columns: {data.CompositionVariants.PageColumns}");
                    }
                }

                if (string.IsNullOrEmpty(jsonString))
                {
                    Console.WriteLine("JSON not available!");
                }

                if (Program._jsonmetaFile != null)
                {
                    this._doc.Root.SetAttributeValue("article-type", data.Manuscript.NlmTypeName);//.MscPubTypeName
                    mscnoname = data.Manuscript.MscNo.ToLower();
                    specialIssue = data.Manuscript.VirtualSpecIssue;
                }
                else
                {
                    mscnoname = this._pathInfo.ACID.ToLower();
                }
                XElement fulljourtit = null;
                XElement Subjourtit = null;
                XElement Abbjourtit = null;
                if (this._pathInfo.MetaDocument != null)
                {
                    fulljourtit = this._pathInfo.MetaDocument.XPathSelectElements("//article//full_journal_title").FirstOrDefault();
                    Subjourtit = this._pathInfo.MetaDocument.XPathSelectElements("//article//site_short_name").FirstOrDefault();
                    Abbjourtit = this._pathInfo.MetaDocument.XPathSelectElements("//article//journal_abbreviation").FirstOrDefault();
                }

                if(!string.IsNullOrEmpty(specialIssue))
                {
                    specialIssue = specialIssue.Trim().TrimEnd('.');
                    specialIssue = Regex.Replace(specialIssue, @"(\s*)VSI(\s*)(\.)?(\s*)$", "",RegexOptions.IgnoreCase);
                    string xrefatt = "https://pubs.acs.org/curated-content?journal="+ data.Journal.Coden + @"&ref=feature";
                    XElement splnote = new XElement("notes", new XAttribute("id", "spn1"), new XAttribute("notes-type", "special-issue"));
                    XElement spltitle = new XElement("title");
                    spltitle.Value = "Special Issue";
                    XElement splp = new XElement("p");
                    splp.Value = "Published as part of " + fulljourtit.Value;
                    XElement splxref = new XElement("ext-link", new XAttribute(this._xlink + "href", xrefatt), new XAttribute(this._xlink + "type", "simple"));
                    splxref.Value = "special issue";
                    splp.Add (new XText(" "));
                    splp.Add (splxref);
                    splp.Add (new XText(" “" + specialIssue.ToString() + "”."));
                    splnote.Add(spltitle);
                    splnote.Add(splp);

                    XElement frontinfo = this._doc.XPathSelectElement("//front", this._nsm);
                    if(frontinfo!=null)
                    {
                        frontinfo.Add(splnote);
                    }
                }

                this.OrderAttribute("//article", new List<XName> { XNamespace.Xmlns + "mml", XNamespace.Xmlns + "xlink", XNamespace.Xmlns + "oasis", XNamespace.Xmlns + "xsi", XNamespace.Xmlns + "ali", "dtd-version", "article-type", this._xml + "lang" });

                foreach (XElement jele in this._doc.XPathSelectElements("//journal-meta/journal-id", this._nsm).ToList())
                {
                    if (Program._jsonmetaFile != null)
                    {
                        jele.Value = data.Journal.JournalID;
                    }
                    if (!jele.Attributes().Any() && jele.Value.Any())
                    {
                        jele.SetAttributeValue("journal-id-type", "publisher-id");
                    }
                    if (this._doc.XPathSelectElements("//journal-meta/journal-id", this._nsm).Count() == 1)
                    {
                        XElement Coden = new XElement("journal-id", new XAttribute("journal-id-type", "coden"));
                        if (Program._jsonmetaFile != null)
                        {
                            Coden.Value = data.Journal.Coden;
                            jele.AddAfterSelf(Coden);
                        }
                    }
                }

                JATS_Journal? JATAbbName = null;
                if (Program._jsonmetaFile != null)
                {
                    JATAbbName = GetJATSJournalName(this._pathInfo.JATS14_Full_Abb_Name_Path, data.Journal.JournalID);
                }
                else if (Abbjourtit != null)
                {
                    JATAbbName = GetJATSJournalName(this._pathInfo.JATS14_Full_Abb_Name_Path, Abbjourtit.Value);
                }

                LicenseType? JATSLicens = null;
                if (Program._jsonmetaFile != null)
                {
                    JATSLicens = GetJATSLicense(this._pathInfo.JATS14_License_Path, data.Manuscript.LicenseType);
                }

                XElement jourpubl = this._doc.XPathSelectElements("//journal-meta/publisher", this._nsm).FirstOrDefault();

                if (this._doc.XPathSelectElements("//journal-meta/journal-title-group", this._nsm).Count() == 0)
                {
                    XElement jourtitlgroup = new XElement("journal-title-group");
                    XElement jourtitl = new XElement("journal-title");
                    XElement joursubtitl = new XElement("journal-subtitle");
                    XElement Abbjourtitl = new XElement("abbrev-journal-title");

                    if (fulljourtit != null)
                    {
                        jourtitl.Value = fulljourtit.Value;
                        jourtitlgroup.Add(jourtitl);
                    }
                    if (Subjourtit != null)
                    {
                        joursubtitl.Value = Subjourtit.Value;
                        jourtitlgroup.Add(joursubtitl);
                    }
                    if (JATAbbName!=null)
                    {
                        Abbjourtitl.Value = JATAbbName.JATS_journal_acronyms;
                        jourtitlgroup.Add(Abbjourtitl);
                    }
                    if (jourpubl != null)
                    {
                        jourpubl.AddBeforeSelf(jourtitlgroup);
                    }
                }

                if (this._doc.XPathSelectElements("//journal-meta/issn", this._nsm).Count() == 0)
                {
                    XElement issnprnt = new XElement("issn", new XAttribute("publication-format", "print"));
                    XElement issnelec = new XElement("issn", new XAttribute("publication-format", "electronic"));
                    if (Program._jsonmetaFile != null)
                    {
                        issnprnt.Value = data.Journal.Issn;
                        issnelec.Value = data.Journal.Eissn;
                        if (jourpubl != null)
                        {
                            jourpubl.AddBeforeSelf(issnprnt);
                            jourpubl.AddBeforeSelf(issnelec);
                        }
                    }
                }

                if (this._doc.XPathSelectElements("//journal-meta/self-uri", this._nsm).Count() == 0)
                {
                    XElement jourmeta = this._doc.XPathSelectElements("//journal-meta", this._nsm).FirstOrDefault();
                    XElement selfuri = new XElement("self-uri");
                    if (JATAbbName != null)
                    {
                        //selfuri.Value = "pubs.acs.org/" + data.Journal.Coden;
                        selfuri.Value = JATAbbName.JATS_expedite_non_expedite;
                        jourmeta.Add(selfuri);
                    }
                }

                XElement historymeta = this._doc.XPathSelectElements("//history", this._nsm).FirstOrDefault();

                XElement pubday = new XElement("day");
                XElement pubmonth = new XElement("month");
                XElement pubyear = new XElement("year");

                XElement pubvol = new XElement("volume");
                XElement pubiss = new XElement("issue");
                XElement pubfpa = new XElement("fpage");
                XElement publpa = new XElement("lpage");

                if (historymeta!=null && this._doc.XPathSelectElements("//article-meta/pub-date", this._nsm).Count() == 0)
                {
                    pubday.Value = "00";
                    pubmonth.Value = "00";
                    pubyear.Value = "0000";
                    pubvol.Value = "00";
                    pubiss.Value = "00";
                    pubfpa.Value = "00";
                    publpa.Value = "00";
                    XElement pubdateprint = new XElement("pub-date", new XAttribute("date-type", "pub"), new XAttribute("publication-format", "print"));
                    XElement pubdateelectronic = new XElement("pub-date", new XAttribute("date-type", "pub"), new XAttribute("publication-format", "electronic"));
                    pubdateprint.Add(pubday);
                    pubdateprint.Add(pubmonth);
                    pubdateprint.Add(pubyear);
                    pubdateelectronic.Add(pubday);
                    pubdateelectronic.Add(pubmonth);
                    pubdateelectronic.Add(pubyear);
                    historymeta.AddBeforeSelf(pubdateprint);
                    historymeta.AddBeforeSelf(pubdateelectronic);
                    historymeta.AddBeforeSelf(pubvol);
                    historymeta.AddBeforeSelf(pubiss);
                    historymeta.AddBeforeSelf(pubfpa);
                    historymeta.AddBeforeSelf(publpa);
                }
                XElement Finhistory = null;
                XElement historyrece = null;
                XElement historyaccp = null;
                XElement historyrevi = null;
                var revIds = string.Empty;

                if (this._pathInfo.MetaDocument.XPathSelectElements("//history").Any())
                {
                    if (this._pathInfo.MetaDocument.XPathSelectElements("//history/ms_id[@ms_no]/rev_id").Any())
                    {
                        revIds = this._pathInfo.MetaDocument.XPathSelectElements("//history/ms_id[@ms_no]/rev_id").Select(e => int.Parse(e.Value)).Max().ToString();
                    }

                    if (!string.IsNullOrEmpty(revIds.ToString()))
                    {
                        if (this._pathInfo.MetaDocument.XPathSelectElements("//history/ms_id[@ms_no]").Any())
                        {
                            Finhistory = this._pathInfo.MetaDocument.XPathSelectElements("//history/ms_id[@ms_no]").Where(x => x.Descendants("rev_id").FirstOrDefault().Value == revIds.ToString()).FirstOrDefault();
                        }
                    }

                    if (Finhistory != null)
                    {
                        historyrece = Finhistory.Descendants("received_date").FirstOrDefault();
                        historyaccp = Finhistory.Descendants("submitted_date").FirstOrDefault();
                        historyrevi = Finhistory.Descendants("revised_date").FirstOrDefault();
                    }

                    if (this._doc.XPathSelectElements("//history/date[@date-type='received']", this._nsm).Count() == 0)
                    {
                        if (historyrece != null)
                        {
                            pubday.Value = historyrece.Descendants("day").FirstOrDefault().Value;
                            pubmonth.Value = historyrece.Descendants("month").FirstOrDefault().Value;
                            pubyear.Value = historyrece.Descendants("year").FirstOrDefault().Value;
                        }
                        else
                        {
                            pubday.Value = "00";
                            pubmonth.Value = "00";
                            pubyear.Value = "0000";
                        }
                        XElement recdate = new XElement("date", new XAttribute("date-type", "received"));
                        recdate.Add(pubday);
                        recdate.Add(pubmonth);
                        recdate.Add(pubyear);
                        historymeta.Add(recdate);
                    }

                    if (this._doc.XPathSelectElements("//history/date[@date-type='accepted']", this._nsm).Count() == 0)
                    {

                        if (historyaccp != null)
                        {
                            pubday.Value = historyaccp.Descendants("day").FirstOrDefault().Value;
                            pubmonth.Value = historyaccp.Descendants("month").FirstOrDefault().Value;
                            pubyear.Value = historyaccp.Descendants("year").FirstOrDefault().Value;
                        }
                        else
                        {
                            pubday.Value = "00";
                            pubmonth.Value = "00";
                            pubyear.Value = "0000";
                        }
                        XElement accdate = new XElement("date", new XAttribute("date-type", "accepted"));
                        accdate.Add(pubday);
                        accdate.Add(pubmonth);
                        accdate.Add(pubyear);
                        historymeta.Add(accdate);
                    }

                    if (this._doc.XPathSelectElements("//history/date[@date-type='rev-recd']", this._nsm).Count() == 0)
                    {
                        if (historyrevi != null)
                        {
                            pubday.Value = historyrevi.Descendants("day").FirstOrDefault().Value;
                            pubmonth.Value = historyrevi.Descendants("month").FirstOrDefault().Value;
                            pubyear.Value = historyrevi.Descendants("year").FirstOrDefault().Value;
                        }
                        else
                        {
                            pubday.Value = "00";
                            pubmonth.Value = "00";
                            pubyear.Value = "0000";
                        }
                        XElement revdate = new XElement("date", new XAttribute("date-type", "rev-recd"));
                        revdate.Add(pubday);
                        revdate.Add(pubmonth);
                        revdate.Add(pubyear);
                        historymeta.Add(revdate);
                    }
                }
                if (this._doc.XPathSelectElements("//article-meta/article-categories", this._nsm).Count() == 0)
                {
                    XElement artcat = this._doc.XPathSelectElement("//article-meta", this._nsm);
                    XElement Carticleid = new XElement("article-id", new XAttribute("pub-id-type", "doi"));//<article-id pub-id-type="doi">10.1021/acsestwater.4c01163</article-id> 
                    if (Program._jsonmetaFile != null)
                    {
                        Carticleid.Value = data.Manuscript.Doi;
                    }
                    else
                    {
                        if (Abbjourtit != null && !string.IsNullOrEmpty(Abbjourtit.Value))
                        {
                            Carticleid.Value = "10.1021/acs." + Abbjourtit.Value + "." + this._pathInfo.ACID;
                        }
                        else
                        {
                            Carticleid.Value = "10.1021/acs.ma." + this._pathInfo.ACID;
                        }
                    }
                    XElement Cattag = new XElement("article-categories");
                    XElement SubGtag = new XElement("subj-group", new XAttribute("subj-group-type", "document-type-name"));
                    XElement Subtag = new XElement("subject");
                    if (Program._jsonmetaFile != null)
                    {
                        Subtag.Value = data.Manuscript.MscPubTypeName;
                    }
                    XElement SubGtag1 = new XElement("subj-group", new XAttribute("subj-group-type", "document-subtype-name"));
                    XElement Subtag1 = new XElement("subject");
                    if (Program._jsonmetaFile != null)
                    {
                        Subtag1.Value = data.Manuscript.NlmTypeName;
                    }
                    XElement SubGtag2 = new XElement("subj-group", new XAttribute("subj-group-type", "toc-topic"));
                    XElement Subtag2 = new XElement("subject");
                    SubGtag.Add(Subtag);
                    SubGtag1.Add(Subtag1);
                    SubGtag2.Add(Subtag2);
                    Cattag.Add(SubGtag);
                    if (!string.IsNullOrEmpty(jsonString) && !Regex.IsMatch(data.Journal.JournalID.ToLower().ToString().Trim(), @"^(rm|se)$"))
                    {
                        Cattag.Add(SubGtag1);
                        Cattag.Add(SubGtag2);
                    }
                    artcat.AddFirst(Cattag);
                    artcat.AddFirst(Carticleid);
                }

                if (this._doc.XPathSelectElements("//article-meta/permissions", this._nsm).Count() == 0)
                {
                    XElement Perm = new XElement("permissions");
                    XElement CopStat = new XElement("copyright-statement");
                    XElement CopYea = new XElement("copyright-year");
                    XElement CopHol = new XElement("copyright-holder");
                    XElement aliLice = new XElement(this._ali + "free_to_read", this._nsm);
                    XElement Lice = new XElement("license");
                    XElement ailLice = new XElement(this._ali + "license_ref", this._nsm);
                    if (JATSLicens != null)
                    {
                        CopStat.Value = JATSLicens.copyright_statement;
                        CopYea.Value = JATSLicens.copyright_year;
                        CopHol.Value = JATSLicens.copyright_holder;

                        if (JATSLicens.ali_free_to_read != "None")
                        {
                            aliLice.Add(new XAttribute("content-type", JATSLicens.ali_free_to_read), this._nsm);
                            aliLice.Value = "";
                        }
                        if (JATSLicens.ail_license_ref != "None")
                        {
                            ailLice.Add(new XAttribute("content-type", JATSLicens.ail_license_ref), new XAttribute("specific-use", JATSLicens.license), this._nsm);
                            ailLice.Value = JATSLicens.Text;
                        }
                    }
                    Perm.Add(CopStat);
                    Perm.Add(CopYea);
                    Perm.Add(CopHol);
                    if (JATSLicens != null)
                    {
                        if (JATSLicens.ali_free_to_read != "None")
                        {
                            Perm.Add(aliLice);
                        }
                        if (JATSLicens.ail_license_ref != "None")
                        {
                            Lice.Add(ailLice);
                            Perm.Add(Lice);
                        }
                    }
                    historymeta.AddAfterSelf(Perm);
                }

                if (this._doc.XPathSelectElements("//article-meta/custom-meta-group", this._nsm).Count() == 0)
                {
                    XElement artcat = this._doc.XPathSelectElement("//article-meta", this._nsm);
                    XElement CustmetaG = new XElement("custom-meta-group");
                    XElement Custmeta = new XElement("custom-meta");
                    XElement meta = new XElement("meta-name");
                    XElement metaval = new XElement("meta-value");
                    Custmeta.Add(meta);
                    Custmeta.Add(metaval);
                    CustmetaG.Add(Custmeta);
                    artcat.Add(CustmetaG);
                }

                this.ElementRename("//fig[@Spice3G='box']", new XElement("boxed-text"), true);
                this.TextRemove("//boxed-text//label", new Regex(@"\b(box)\s?\b", RegexOptions.IgnoreCase), "");
                this.ElementRename("//fig[@Spice3G='sch']", new XElement("scheme"), true);
                this.ElementAppend("//scheme[not(descendant::graphic) and not(child::sub-fig)]", new XElement("graphic"));
                this.TextRemove("//scheme//label", new Regex(@"\b(Scheme)\s?\b"), "");  // Sprit 47915
                this.ElementRename("//fig[@Spice3G='cha']", new XElement("chart"), true);
                this.TextRemove("//chart//label", new Regex(@"\b(chart)\s?\b", RegexOptions.IgnoreCase), "");
                this.AttributeRemove("//node()[@Spice3G]", "Spice3G");
                this.ElementRename("//keep-together", new XElement("keep-together"));
                this.AttributeRemove("//keep-together[@id]", "id");
                this.AttributeRemove("//x[@id]", "id");
                this.AttributeRemove("//node()[@notes_notes-type]", "notes_notes-type");
                this.AttributeRemove("//ack[@sec_Type]", "sec_Type");
                this.AttributeRemove("//def-list[@display-style]", "display-style");
                this.AttributeRemove("//def-list[@delimiter-char]", "delimiter-char");
                this.AttributeRemove("//def-item/term[@id]", "id");

                this.SequentialID_Aff();

                this.ElementRename("//aff/department", new XElement("institution", new XAttribute("content-type", "dept")), false);

                List<XElement> ltitl = this._doc.XPathSelectElements("//article-meta//title-group").ToList();
                foreach (XElement xsec in ltitl)
                {
                    if (xsec.IsEmpty)
                    {
                        xsec.Remove();
                    }
                }

                this.ElementMergeTogether("//synopsis");

                foreach (XElement xele in this._doc.XPathSelectElements("//synopsis").ToList())
                {

                    XElement abs = this._doc.XPathSelectElement("//abstract");
                    if (abs != null)
                    {
                        abs.AddAfterSelf(xele);
                        xele.Remove();
                    }
                    else if (abs == null)
                    {
                        XElement his = this._doc.XPathSelectElement("//permissions");
                        if (his != null)
                        {
                            his.AddAfterSelf(xele);
                            xele.Remove();
                        }
                    }
                }

                foreach (XElement synpgrap in this._doc.XPathSelectElements("//synopsis/synoppara/p/graphic|//synopsis/fig/graphic").ToList())
                {
                    synpgrap.Parent.Remove();
                }

                this.ElementRename("//synopsis/synoppara", new XElement("p"));

                XElement SynopHead = this._doc.XPathSelectElements("//synopsis[@type='short']").FirstOrDefault();
                if (SynopHead != null)
                {
                    this.ElementRename("//synopsis[@type='short']", new XElement("abstract"));
                }

                this.ElementRename("//synopsis", new XElement("abstract", new XAttribute("abstract-type", "synopsis")));

                XElement FindFirseclab = this._doc.XPathSelectElements("//sec[@id]/label").FirstOrDefault();
                bool Sectlabelproces = false;
                if (FindFirseclab != null && FindFirseclab.Value.Any() && FindFirseclab.Value != null && !string.IsNullOrEmpty(FindFirseclab.Value))
                {
                    if (FindFirseclab.Parent.Attribute("id").Value.Replace("sec", "") == FindFirseclab.Value.Trim().TrimEnd('.'))
                    {
                        Sectlabelproces = true;
                    }
                }

                if (Sectlabelproces)
                {
                    foreach (XElement xFinlab in this._doc.XPathSelectElements("//sec[@id]/label").ToList())
                    {
                        string labval = string.Empty;
                        string secval = string.Empty;
                        bool lastdot = false;
                        if (xFinlab != null && xFinlab.Value.Any() && xFinlab.Value != null && !string.IsNullOrEmpty(xFinlab.Value))
                        {
                            labval = xFinlab.Value.Trim();
                            if (Regex.IsMatch(labval, @"\.$"))
                            {
                                labval = labval.TrimEnd('.');
                                lastdot = true;
                            }
                        }
                        if (!string.IsNullOrEmpty(labval))
                        {
                            secval = xFinlab.Parent.Attribute("id").Value.Replace("sec", "");
                            if (secval != labval)
                            {
                                //if(lastdot)
                                //{
                                //    secval = secval + ".";
                                //}
                                xFinlab.Value = secval;
                            }
                        }
                    }
                }

                try
                {
                    int num = 0;
                    string Findele = @"^(\s*)(\(|\[)?(\s*)((\W+|\S+)(\s*))?\s*((For|Figure)?(\s*)(as)?(\s*)(TOC|Graphic(al)?)(\s*)(for)?(\s*)((TOC|only|Abstract|Art|graphic(al)?|figure)(s)?)?|(Graphic(al)?|Entry)?(\s*)(For|Insert)?(\s*)(the)?(\s*)Table(\s*)of(\s*)Content(s)?(\:)?(\s*)(Use)?(\s*)((Only|artwork|Graphic(al)?)(s)?)?(\s*)(Only|here|abstract)?)(\s*)(\)|\]|\:)?(\s*)$";
                    XElement E2 = this._doc.XPathSelectElement("//processing-meta");
                    XElement tocAbst = new XElement("abstract", new XAttribute("abstract-type", "graphical"), new XAttribute("specific-use", "toc-graphic"));
                    //XElement FigAbst = new XElement("fig", new XAttribute("fig-type", "figure"), new XAttribute("position", "float"), new XAttribute("orientation", "portrait"));
                    XElement tocgraph = new XElement("graphic", new XAttribute(this._xlink + "href", ""), new XAttribute("orientation", "portrait"), new XAttribute(this._xlink + "type", "simple"));
                    //FigAbst.Add(tocgraph);
                    tocAbst.Add(tocgraph);
                    foreach (XElement toc in this._doc.Descendants("p").Where(x => x.Value != null && x.Value.Any() && x.HasAttributes && Regex.IsMatch(x.Value, Findele, RegexOptions.IgnoreCase)).ToList())
                    {
                        if (E2 != null)
                        {
                            E2.Add(new XElement("x", toc.Value));
                        }
                        toc.Remove();
                        XElement abs = this._doc.XPathSelectElement("//abstract");
                        XElement tocabs = this._doc.XPathSelectElement("//abstract[@specific-use='toc-graphic']");
                        if (abs != null && tocabs == null)
                        {
                            abs.AddAfterSelf(tocAbst);
                            num++;
                        }
                        else if (abs == null)
                        {
                            XElement abx = this._doc.XPathSelectElement("//permissions");
                            if (abx != null && tocabs == null)
                            {
                                abx.AddAfterSelf(tocAbst);
                                num++;
                            }
                        }
                    }
                    foreach (XElement sec in this._doc.XPathSelectElements("//sec/head[@class='s1']").Where(x => x.Value != null && x.Value.Any() && Regex.IsMatch(x.Value, Findele, RegexOptions.IgnoreCase)).ToList())
                    {
                        if (E2 != null)
                        {
                            E2.Add(new XElement("x", sec.Value));
                        }
                        sec.Remove();
                        XElement abs = this._doc.XPathSelectElement("//abstract");
                        XElement tocabs = this._doc.XPathSelectElement("//abstract[@specific-use='toc-graphic']");
                        if (abs != null && tocabs == null)
                        {
                            abs.AddAfterSelf(tocAbst);
                            num++;
                        }
                        else if (abs == null)
                        {
                            XElement abx = this._doc.XPathSelectElement("//permissions");
                            if (abx != null && tocabs == null)
                            {
                                abx.AddAfterSelf(tocAbst);
                                num++;
                            }
                        }
                    }
                    foreach (XElement xtoc in this._doc.Descendants("x").Where(x => x.Value != null && x.Value.Any() && Regex.IsMatch(x.Value, Findele, RegexOptions.IgnoreCase)).ToList())
                    {
                        XElement abs = this._doc.XPathSelectElement("//abstract");
                        XElement tocabs = this._doc.XPathSelectElement("//abstract[@specific-use='toc-graphic']");
                        if (abs != null && tocabs == null)
                        {
                            abs.AddAfterSelf(tocAbst);
                            num++;
                        }
                        else if (abs == null)
                        {
                            XElement abx = this._doc.XPathSelectElement("//permissions");
                            if (abx != null && tocabs == null)
                            {
                                abx.AddAfterSelf(tocAbst);
                                num++;
                            }
                        }
                    }
                }
                catch (Exception e)
                {
                    Console.WriteLine("Error occurred in Graphical abstract and TOC region:" + e.Message);
                }

                foreach (XElement lsi in this._doc.XPathSelectElements("//notes[@notes-type='author-present-addresses']/title").Where(h => h.Value.ToLower() == "present addresses").ToList())
                {
                    //foreach (XElement ele in lsi.XPathSelectElements("//notes[@notes-type='author-present-addresses']/p").Where(x => Regex.IsMatch(x.Value, @"^([\(\[]*([\u002A\u002B\u2020\u2021\u00A7\u00B6\u2551\u0023\u2225\u0024/*\d]+)[\)\]\.,\s]*)", RegexOptions.IgnoreCase)).ToList())
                    foreach (XElement ele in lsi.Parent.Descendants("p").Where(x => Regex.IsMatch(x.Value, @"^([\(\[]*([\u002A\u002B\u2020\u2021\u00A7\u00B6\u2551\u0023\u2225\u0024/*\d]+)[\)\]\.,\s]*)", RegexOptions.IgnoreCase)).ToList())
                    {
                        if (Regex.IsMatch(ele.ToString(), @"^(\s*)<p(?:>| [^><]*>)(\s*)<sup>"))
                        {
                            XElement suppval = ele.Descendants("sup").FirstOrDefault();
                            if (suppval != null && !string.IsNullOrEmpty(suppval.Value))
                            {
                                lsi.AddBeforeSelf(new XElement("label", suppval.Nodes()));
                                suppval.Remove();
                                break;
                            }
                        }
                        else if (Regex.IsMatch(ele.ToString(), @"^(\s*)<p(?:>| [^><]*>)(\s*)<b>"))
                        {
                            XElement suppval = ele.Descendants("b").FirstOrDefault();
                            if (suppval != null && !string.IsNullOrEmpty(suppval.Value))
                            {
                                lsi.AddBeforeSelf(new XElement("label", suppval.Nodes()));
                                suppval.Remove();
                                break;
                            }
                        }
                        else
                        {
                            if (ele.Nodes().Count() > 0)
                            {
                                foreach (XNode xTar in ele.Nodes().Where(x => x.NodeType == XmlNodeType.Text && Regex.IsMatch(x.ToString(), @"^([\(\[]*([\u002A\u002B\u2020\u2021\u00A7\u00B6\u2551\u0023\u2225/*\d]+)[\)\]\.,\s]*)")))
                                {
                                    string tarval = xTar.ToString();
                                    var MainReg = new Regex(@"^([\(\[]*([\u002A\u002B\u2020\u2021\u00A7\u00B6\u2551\u0023\u2225\u0024/*\d]+)[\)\]\.,\s]*)", RegexOptions.IgnoreCase);
                                    var figval = MainReg.Match(xTar.ToString()).Value;
                                    var labelfig = MainReg.Replace(figval, match => GetModifiedMatch(match, "Label", this._doc));
                                    tarval = tarval.Replace(figval, "");
                                    XText newXTar = new XText(tarval);
                                    var NewXmlItem = XElement.Parse(labelfig);
                                    xTar.AddBeforeSelf(NewXmlItem);
                                    xTar.ReplaceWith(newXTar);
                                }
                            }
                        }
                    }
                }

                foreach (XElement lsi in this._doc.XPathSelectElements("//notes[@notes-type='author-contributions']/title").Where(h => h.Value.ToLower() == "author contributions").ToList())
                {
                    //foreach (XElement ele in lsi.XPathSelectElements("//notes[@notes-type='author-contributions']/p").Where(x => Regex.IsMatch(x.Value, @"^([\(\[]*([\u002A\u002B\u2020\u2021\u00A7\u00B6\u2551\u0023\u2225\u0024/*\d]+)[\)\]\.,\s]*)", RegexOptions.IgnoreCase)).ToList())
                    foreach (XElement ele in lsi.Parent.Descendants("p").Where(x => Regex.IsMatch(x.Value, @"^([\(\[]*([\u002A\u002B\u2020\u2021\u00A7\u00B6\u2551\u0023\u2225\u0024/*\d]+)[\)\]\.,\s]*)", RegexOptions.IgnoreCase)).ToList())
                    {
                        if (Regex.IsMatch(ele.ToString(), @"^(\s*)<p(?:>| [^><]*>)(\s*)<sup>"))
                        {
                            XElement suppval = ele.Descendants("sup").FirstOrDefault();
                            if (suppval != null && !string.IsNullOrEmpty(suppval.Value))
                            {
                                lsi.AddBeforeSelf(new XElement("label", suppval.Nodes()));
                                suppval.Remove();
                                break;
                            }
                        }
                        else if (Regex.IsMatch(ele.ToString(), @"^(\s*)<p(?:>| [^><]*>)(\s*)<b>"))
                        {
                            XElement suppval = ele.Descendants("b").FirstOrDefault();
                            if (suppval != null && !string.IsNullOrEmpty(suppval.Value))
                            {
                                lsi.AddBeforeSelf(new XElement("label", suppval.Nodes()));
                                suppval.Remove();
                                break;
                            }
                        }
                        else
                        {
                            if (ele.Nodes().Count() > 0)
                            {
                                foreach (XNode xTar in ele.Nodes().Where(x => x.NodeType == XmlNodeType.Text && Regex.IsMatch(x.ToString(), @"^([\(\[]*([\u002A\u002B\u2020\u2021\u00A7\u00B6\u2551\u0023\u2225/*\d]+)[\)\]\.,\s]*)")))
                                {
                                    string tarval = xTar.ToString();
                                    var MainReg = new Regex(@"^([\(\[]*([\u002A\u2020\u2021\u00A7\u00B6\u2551\u0023\u2225\u0024/*\d]+)[\)\]\.,\s]*)", RegexOptions.IgnoreCase);
                                    var figval = MainReg.Match(xTar.ToString()).Value;
                                    var labelfig = MainReg.Replace(figval, match => GetModifiedMatch(match, "Label", this._doc));
                                    tarval = tarval.Replace(figval, "");
                                    XText newXTar = new XText(tarval);
                                    var NewXmlItem = XElement.Parse(labelfig);
                                    lsi.AddBeforeSelf(NewXmlItem);
                                    xTar.ReplaceWith(newXTar);
                                }
                            }
                        }
                    }
                }

                foreach (XElement ele in this._doc.XPathSelectElements("//notes[@notes-type='Author_notes']/p").Where(x => Regex.IsMatch(x.Value, @"^([\(\[]*([\u002A\u002B\u2020\u2021\u00A7\u00B6\u2551\u0023\u2225\u0024/*\d]+)[\)\]\.,\s]*)", RegexOptions.IgnoreCase)).ToList())
                {
                    if (Regex.IsMatch(ele.ToString(), @"^(\s*)<p(?:>| [^><]*>)(\s*)<sup>"))
                    {
                        XElement suppval = ele.Descendants("sup").FirstOrDefault();
                        if (suppval != null && !string.IsNullOrEmpty(suppval.Value))
                        {
                            ele.AddBeforeSelf(new XElement("label", suppval.Nodes()));
                            suppval.Remove();
                        }
                    }
                    else if (Regex.IsMatch(ele.ToString(), @"^(\s*)<p(?:>| [^><]*>)(\s*)<b>"))
                    {
                        XElement suppval = ele.Descendants("b").FirstOrDefault();
                        if (suppval != null && !string.IsNullOrEmpty(suppval.Value))
                        {
                            ele.AddBeforeSelf(new XElement("label", suppval.Nodes()));
                            suppval.Remove();
                        }
                    }
                    else
                    {
                        if (ele.Nodes().Count() > 0)
                        {
                            foreach (XNode xTar in ele.Nodes().Where(x => x.NodeType == XmlNodeType.Text && Regex.IsMatch(x.ToString(), @"^([\(\[]*([\u002A\u002B\u2020\u2021\u00A7\u00B6\u2551\u0023\u2225\u0024/*\d]+)[\)\]\.,\s]*)")))
                            {
                                string tarval = xTar.ToString();
                                var MainReg = new Regex(@"^([\(\[]*([\u002A\u002B\u2020\u2021\u00A7\u00B6\u2551\u0023\u2225\u0024/*\d]+)[\)\]\.,\s]*)", RegexOptions.IgnoreCase);
                                var figval = MainReg.Match(xTar.ToString()).Value;
                                var labelfig = MainReg.Replace(figval, match => GetModifiedMatch(match, "Label", this._doc));
                                tarval = tarval.Replace(figval, "");
                                XText newXTar = new XText(tarval);
                                var NewXmlItem = XElement.Parse(labelfig);
                                ele.AddBeforeSelf(NewXmlItem);
                                xTar.ReplaceWith(newXTar);
                            }
                        }
                    }
                }

                List<XElement> citations = this._doc.XPathSelectElements("//ref[count(child::mixed-citation)>1]", this._nsm).ToList();

                if (citations.Count > 0)
                {
                    this.JATSCitationNumbering();
                }

                Dictionary<string, string> objectsBib = new Dictionary<string, string>();
                foreach (XElement E0 in this._doc.XPathSelectElements("//ref[count(child::mixed-citation)>1]/mixed-citation[@id]", this._nsm))
                {
                    XAttribute att = E0.Attribute("id");
                    if (att != null && !objectsBib.ContainsKey(Regex.Replace(att.Value, "^(cit)", string.Empty)))
                    { objectsBib.Add(Regex.Replace(att.Value, "^(cit)", string.Empty), att.Value); }
                }

                if (objectsBib.Count > 0)
                {
                    foreach (XElement element in this._doc.XPathSelectElements("//link-bib/xref[@rid or @ref-type='bibr']", this._nsm))
                    {
                        XAttribute att = element.Attribute("rid");
                        if (att != null && Regex.IsMatch(att.Value, ""))
                        {
                            string ids = string.Empty;
                            if (objectsBib.TryGetValue(element.Value, out ids))
                            { att.Value = ids; }
                        }
                    }
                }
                Dictionary<string, int> objectsRefID = this.GetObjectsID("//ref-list//mixed-citation[@id]", "id", false);
                this.FillLinkIdInRangeWithNoSep("//link-bib", "xref", "rid", objectsRefID, addLast: true);

                foreach (XElement uncertaintag in this._doc.XPathSelectElements("//uncertain", this._nsm).ToList())
                {
                    /* changed this by Saravanan on 29 Nov, 2024 */
                    XElement xspanTag = CommentTag2SpanTag("Please refer to the elements that are uncertain");
                    uncertaintag.ReplaceWith(new XComment(this.GetOuterXML(xspanTag)));
                }

                foreach (XElement E0 in this._doc.XPathSelectElements("//app", this._nsm))
                {
                    XElement E1 = E0.Descendants("label").FirstOrDefault();
                    XElement E2 = E0.Descendants("title").FirstOrDefault();
                    string S1 = string.Empty;
                    if (E2 != null)
                    {
                        Match match = Regex.Match(E2.Value, @"^((Appendix?)(es)?)[\s\:\.]*");
                        if (match.Success)
                        { S1 = match.Groups[1].Value + " "; E2.Value = Regex.Replace(E2.Value, match.Value, string.Empty); }
                    }
                    if (E1 != null && !string.IsNullOrEmpty(S1))
                    { E1.AddFirst(S1); }
                }

                bool bAddedMROWInSuperscriptssSubscripts = false;
                if (bAddedMROWInSuperscriptssSubscripts)
                {
                    this.ElementCoverAbove("//mml:mi[@mathvariant='italic']", new XElement(this._mml + "mrow"));
                }

                //396074 Split italic into multiple tag 
                if (this._pathInfo.IsFrontEnd == true)
                {
                    foreach (XElement mi in this._doc.XPathSelectElements("//mml:mi[@mathvariant='italic'] | //mml:mo[@mathvariant='italic']", this._nsm).ToList())//.Reverse()) //mml:mi[@mathvariant='italic'] |
                    {
                        if (mi.Value.Length > 1)
                        {
                            if (Regex.IsMatch(mi.Value, "[^a-z]", RegexOptions.IgnoreCase)) continue;

                            string[] splitOut = Regex.Split(mi.Value, "([a-z])", RegexOptions.IgnoreCase);
                            if (splitOut.Count() > 1)
                            {

                                for (int i = splitOut.Count() - 1; i >= 0; i--)
                                {
                                    if (splitOut[i].ToString() != "")
                                    {
                                        mi.AddAfterSelf((new XElement(this._mml + "mi", splitOut[i].ToString())));
                                    }
                                }
                                mi.Remove();
                            }
                        }
                    }
                }
                //end

                //this.AttributeRemove("//m:mi[@mathvariant='italic']", "mathvariant");
                this.AttributeRemove("//m:mstyle[@mathsize='small']/m:mi[@mathvariant='normal']", "mathvariant");
                this.AttributeAdd("//m:mstyle[@mathsize='small']/m:mi", new XAttribute("mathsize", "small"));
                this.AttributeAdd("//m:mstyle[@mathsize='small']/m:mi[@mathsize='small']", new XAttribute("mathvariant", "normal"));
                this.ElementClean("//m:mstyle[@mathsize='small']");


                #region Front End Math Updates
                if (!this._pathInfo.IsFrontEnd)
                { 
                    //this.AttributeRemove("//mml:mo", "stretchy");
                    this.ElementClean("//genus-species");
                }
                else
                {
                    //foreach (XElement mo in this._doc.XPathSelectElements("//mml:mo[not(@accent)]", this._nsm).Reverse()) //Spirit #: 55570
                    foreach (XElement mo in this._doc.XPathSelectElements("//mml:mo[not(@accent) and count(ancestor::mml:msup)>1]", this._nsm).Reverse()) //Spirit #: 58562
                    {
                        if (Regex.IsMatch(mo.Value, @"^(\u0022|\u0027|\u002A|\u00B0|\u2018|\u2019|\u201C|\u201D|\u2032|\u2033|\u2034|\u2035|\u2036|\u2037|\u2057)$"))
                        {
                            XAttribute accent = mo.Attribute("accent");
                            if (accent == null)
                            { mo.SetAttributeValue("accent", "false"); }
                            else if (accent.Value == "true")
                            { accent.Value = "false"; }
                        }
                    }

                    foreach (XElement mo in this._doc.XPathSelectElements("//mml:mo[@stretchy]", this._nsm).Reverse()) //Spirit #: 55578
                    {
                        if (Regex.IsMatch(mo.Value, @"^(\u0028|\u0029|\u007b|\u007d|\u005b|\u005d|\u27e8|\u27e9|\u007c|\u2308|\u2309|\u230a|\u230b)$"))
                        {
                            XElement parent = mo.Parent; //PG4586::Vinothini - Spirit #: 55579
                            if (parent != null)
                            {
                                int D1 = parent.Descendants(this._mml + "mtable").Count();
                                int D2 = parent.Descendants(this._mml + "mfrac").Count();
                                int D3 = parent.Descendants(this._mml + "msubsup").Count();
                                int D4 = parent.Descendants(this._mml + "msup").Count();
                                int D5 = parent.Descendants(this._mml + "msub").Count();
                                if (D1 > 0 || D2 > 0 || D3 > 0 || D4 > 0 || D5 > 0) { continue; }
                            }
                            XAttribute A1 = mo.Attribute("stretchy");
                            if (A1 != null)
                            { A1.Value = "false"; }
                        }
                    }

                    #region Spirit #: 55659
                    foreach (XElement mo in this._doc.XPathSelectElements("//mml:mo", this._nsm).Reverse()) //Spirit #: 55578
                    {
                        if (Regex.IsMatch(mo.Value, @"^(\u222b|\u222e|\u222c|\u222d)$"))
                        {
                            XElement pNode = mo.Ancestors(this._mml + "math").FirstOrDefault();
                            if (pNode != null)
                            {
                                XElement node = pNode.Descendants(this._mml + "mfrac").FirstOrDefault();
                                if (node != null)
                                {
                                    XAttribute A1 = mo.Attribute("stretchy");
                                    if (A1 != null)
                                    { A1.Value = "true"; }
                                    else
                                    { mo.SetAttributeValue("stretchy", "true"); }
                                }
                            }
                        }
                    }
                    this.AttributeRemove("//mml:mo[@stretchy='false' and (text()='\u222b'or text()='\u222c' or text()='\u222d')]", "stretchy"); //Spirit #: 64238
                    #endregion

                    #region Spirit #: 55911
                    {
                        Dictionary<string, string> frakturInRoman = new Dictionary<string, string>
                    {
                        { "\u212D", "C" },
                        { "\u210C", "H" },
                        { "\u2111", "I" },
                        { "\u211C", "R" },
                        { "\u2128", "Z" }
                    };
                        foreach (XElement mi in this._doc.XPathSelectElements("//mml:mi[@mathvariant='fraktur']", this._nsm).Reverse()) //Spirit #: 55578
                        {
                            if (Regex.IsMatch(mi.Value, @"^(\u212D|\u210C|\u2111|\u211C|\u2128)$"))
                            {
                                string value = string.Empty;
                                if (frakturInRoman.TryGetValue(mi.Value, out value))
                                { mi.Value = value; }
                            }
                        }
                    }
                    #endregion

                    #region Spirit #: 55159
                    {
                        this.ElementClean("//genus-species/italic");
                        this.AttributeRemove("//genus-species[@id]", "id");
                    }
                    #endregion

                    #region Spirit #: 58545
                    List<XElement> spaces = this._doc.XPathSelectElements("//mml:mspace", this._nsm).ToList();
                    foreach (XElement E0 in spaces)
                    {
                        XNode N1 = E0.PreviousNode;
                        if (N1 != null)
                        {
                            if (N1.NodeType == XmlNodeType.Element)
                            {
                                XElement E1 = N1 as XElement;
                                if (E1.Name.LocalName == "mo" && Regex.IsMatch(E1.Value, @"^(Ad|Ai|arg|Bd|cl|Coker|cos|cosh|cot|coth|csc|csch|det|dim|div|erf|erfc|exp|GL|glb|grad|hom|Im|inf|int|ker|lim|lim|lim|ln|log|Log|lub|max|min|mod|P|Re|sec|sech|sign,|sin|sinh|SL|sp|Sp|sup|Sz(g)|tan|tanh|tr|wr)$"))
                                {
                                    XElement E2 = new XElement(this._mml + "mo", new XAttribute("linebreak", "nobreak"), new XAttribute("lspace", "0em"), new XAttribute("rspace", "0.25em"), "\u2061");
                                    E0.ReplaceWith(E2);
                                }
                            }
                        }
                    }
                    #endregion

                    #region Spirit #: 62183 - FRONT-END derivative-Space
                    List<XElement> derivativeSpacesList = this._doc.XPathSelectElements("//mml:math[descendant::mml:mo[text()='\u222B' or text()='\u222C' or text()='\u222D']]//mml:mspace", this._nsm).ToList();
                    foreach (XElement E0 in derivativeSpacesList)
                    {
                        XNode NN = E0.NextNode;
                        if (NN != null && NN.NodeType == XmlNodeType.Element)
                        {
                            XElement E2 = NN as XElement;
                            if (Regex.IsMatch(E2.Value, "^(d)$", RegexOptions.IgnoreCase))
                            {
                                XElement E3 = new XElement(this._mml + "mo", new XAttribute("linebreak", "nobreak"), new XAttribute("lspace", "0em"), new XAttribute("rspace", "0.25em"), "\u2061");
                                E0.ReplaceWith(E3);
                            }
                        }
                    }
                    #endregion

                    #region Spirit #: 62188 - FRONT-END Quad-Space
                    List<XElement> spacesList = this._doc.XPathSelectElements("//mml:mspace", this._nsm).ToList();
                    foreach (XElement E0 in spacesList)
                    {
                        XAttribute width = E0.Attribute("width");
                        if (width != null && !string.IsNullOrWhiteSpace(width.Value))
                        {
                            if (Regex.IsMatch(width.Value, @"^(\d+em)$"))
                            {
                                XElement E2 = new XElement(this._mml + "mo", new XAttribute("linebreak", "goodbreak"), new XAttribute("lspace", "0em"), new XAttribute("rspace", width.Value), "\u2063");
                                E0.ReplaceWith(E2);
                            }
                        }
                    }
                    #endregion

                    #region Spirit #: 58556
                    List<XElement> mtable = this._doc.XPathSelectElements("//mml:maligngroup", this._nsm).ToList();
                    foreach (XElement E0 in mtable)
                    {
                        XElement mtableEle = E0.Ancestors(this._mml + "mtd").FirstOrDefault();

                        if (mtableEle != null)//412928
                        {
                            foreach (XElement E1 in mtableEle.Elements())
                            {
                                if (!string.IsNullOrEmpty(E1.Value))
                                {
                                    if (Regex.IsMatch(E1.Value, "^(\u222a|\u228d|\u2282|\u2283|\u220b|\u2286|\u2287|\u2284|\u2285|\u2229|\u2227|\u00ac|\u2228|\u2264|\u2265|\u2a7d|\u2a7e|\u2272|\u2273|\u226a|\u226b|\u227a|\u227b|\u00f7|\u221d|\u2261|\u2262|\u2260|\u2263|\u003d|\u2259|\u2254|\u2255|\u2245|\u225c|\u2250|\u2243)$"))
                                    { E1.AddBeforeSelf(new XElement(this._mml + "malignmark")); }
                                }
                            }
                        }
                        XElement ans = E0.Ancestors(this._mml + "mtd").FirstOrDefault();
                        if (ans != null)
                        {
                            ans.AddFirst(E0);
                            E0.Remove();
                        }
                    }
                    #endregion

                    #region Spirit #: 58562 
                    List<XElement> Pseudoscript = this._doc.XPathSelectElements("//mml:msub/mml:mrow[count(*)=1 and child::mml:mo]/mml:mo | //mml:msubsup/mml:mrow[count(*)=1 and child::mml:mo]/mml:mo", this._nsm).ToList();
                    foreach (XElement E0 in Pseudoscript)
                    {
                        if (Regex.IsMatch(E0.Value, "^[\u2218|\u0022|\u0027|\u002A|\u00B0|\u2018|\u2019|\u201C|\u201D|\u2032|\u2033|\u2034|\u2035|\u2036|\u2037|\u2057]$"))
                        {
                            XElement pEle = E0.Parent;
                            if (pEle != null)
                            { pEle.ReplaceWith(pEle.Nodes()); }
                        }
                    }
                    #endregion
                }
                #endregion
                #region Math - Spirit #:50126
                foreach (XElement mo in this._doc.XPathSelectElements("//mml:mo[text()='Re']", this._nsm).Reverse())
                {
                    XNode pn = mo.NextNode;
                    if (pn != null && pn.NodeType == XmlNodeType.Element)
                    {
                        XElement pe = pn as XElement;
                        if (pe.Name.LocalName == "mi" && Regex.IsMatch(pe.Value, "^(ad)s?", RegexOptions.IgnoreCase))
                        {
                            pe.AddFirst(mo.Value);
                            mo.Remove();
                        }
                    }
                }
                foreach (XElement space in this._doc.XPathSelectElements("//mml:mspace[@width='0.12em']", this._nsm).Reverse())
                {
                    XAttribute width = space.Attribute("width");
                    if (width != null) { width.Value = "0.25em"; }
                }
                #region Spirit #: 64074  

                if (this._pathInfo.IsConversion)
                {
                    foreach (XElement E1 in this._doc.XPathSelectElements("//mml:mfrac[descendant::mml:msub or descendant::mml:msubsup or descendant::mml:msup]", this._nsm).Reverse())
                    {
                        XNode NN = E1.FirstNode;
                        while (NN != null)
                        {
                            if (NN.NodeType == XmlNodeType.Element)
                            {
                                XElement NE = NN as XElement;
                                if (Regex.IsMatch(NE.Name.LocalName, "^(msub|msubsup|msup)$"))
                                { }
                                else if (Regex.IsMatch(NE.Name.LocalName, "^(mrow)$")) { }
                                else
                                { if (NE.Value.ToCharArray().Count() > 1) { NE.ReplaceWith(new XElement(this._mml + "mrow", NE)); } }
                            }
                            NN = NN.NextNode;
                        }
                    }
                    this.ElementCoverAbove("//mml:mfrac/mml:msub[not(parent::mml:mrow)] | //mml:mfrac/mml:msubsup[not(parent::mml:mrow)] | //mml:mfrac/mml:msup[not(parent::mml:mrow)]", new XElement(this._mml + "mrow"));
                }
                #endregion

                //karups Math mfrac mrow added skip

                //foreach (XElement xmfrac in this._doc.XPathSelectElements("//mml:mfrac", this._nsm).ToList())
                //{
                //    List<XElement> infrac = xmfrac.Elements().ToList();
                //    if (infrac.Count() == 2)
                //    {
                //        foreach (XNode node in infrac)
                //        {
                //            if (node.NodeType == XmlNodeType.Element)
                //            {
                //                XElement nodeEle = node as XElement;
                //                XElement row = nodeEle.Parent;
                //                if (nodeEle != null && nodeEle.Name.LocalName != "mrow" && row.Name.LocalName != "mrow")
                //                {
                //                    nodeEle.ReplaceWith(new XElement(this._mml + "mrow", nodeEle));
                //                }
                //            }
                //        }
                //    }
                //}

                foreach (XElement melemenent in this._doc.XPathSelectElements("//mml:mi|//mml:mo|//mml:mn", this._nsm).Where(x => x.Value.Any() && x.Value!=null && Regex.IsMatch(x.Value,@"\t")).ToList())
                {
                    melemenent.Remove();
                }

                foreach (XElement xmfrac in this._doc.XPathSelectElements("//mml:mn[@fontfamily]", this._nsm).ToList())
                {
                    xmfrac.Attribute("fontfamily").Remove();
                }

                #region Spirit #:58562
                if (this._pathInfo.IsFrontEnd)
                {
                    foreach (XElement mi in this._doc.XPathSelectElements("//inline-formula//mml:mi", this._nsm).Reverse())
                    {
                        if (Regex.IsMatch(mi.Value, "^(\u210B)$", RegexOptions.IgnoreCase))
                        {
                            mi.Value = "H";
                        }
                    }
                }
                else
                {
                    //Spirit #: 50139
                    foreach (XElement mi in this._doc.XPathSelectElements("//inline-formula//mml:mi", this._nsm).Reverse())
                    {
                        if (Regex.IsMatch(mi.Value, "^([a-z]|\u2113|\u212F|\u2134|\u210A|\u1D4B6|\u1D4B7|\u1D4B8|\u1D4B9|\u1D4BB|\u1D4BD|\u1D4BE|\u1D4BF|\u1D4C0|\u1D4C1|\u1D4C2|\u1D4C3|\u1D4C5|\u1D4C6|\u1D4C7|\u1D4C8|\u1D4C9|\u1D4CA|\u1D4CB|\u1D4CC|\u1D4CD|\u1D4CE|\u1D4CF|\u1D4EA|\u1D4EB|\u1D4EC|\u1D4ED|\u1D4EE|\u1D4EF|\u1D4F0|\u1D4F1|\u1D4F2|\u1D4F3|\u1D4F4|\u1D4F5|\u1D4F6|\u1D4F7|\u1D4F8|\u1D4F9|\u1D4FA|\u1D4FB|\u1D4FC|\u1D4FD|\u1D4FE|\u1D4FF|\u1D500|\u1D501|\u1D502|\u1D503|\u210B|\u2110|\u2112|\u211B|\u212C|\u2130|\u2131|\u2133|\uA7AC|\u1D49C|\u1D49E|\u1D49F|\u1D4A2|\u1D4A5|\u1D4A6|\u1D4A9|\u1D4AA|\u1D4AB|\u1D4AC|\u1D4AE|\u1D4AF|\u1D4B0|\u1D4B1|\u1D4B2|\u1D4B3|\u1D4B4|\u1D4B5|\u1D4D0|\u1D4D1|\u1D4D2|\u1D4D3|\u1D4D4|\u1D4D5|\u1D4D6|\u1D4D7|\u1D4D8|\u1D4D9|\u1D4DA|\u1D4DB|\u1D4DC|\u1D4DD|\u1D4DE|\u1D4DF|\u1D4E0|\u1D4E1|\u1D4E2|\u1D4E3|\u1D4E4|\u1D4E5|\u1D4E6|\u1D4E7|\u1D4E8|\u1D4E9|(𝒶|𝒷|𝒸|𝒹|𝒻|𝒽|𝒾|𝒿|𝓀|𝓂|𝓃|𝓅|𝓆|𝓇|𝓈|𝓉|𝓊|𝓋|𝓌|𝓍|𝓎|𝓏|𝒜|𝒞|𝒟|𝒢|𝒥|𝒦|𝒩|𝒪|𝒫|𝒬|𝒮|𝒯|𝒰|𝒱|𝒲|𝒳|𝒴|𝒵))$", RegexOptions.IgnoreCase))
                        {
                            XAttribute mathvariant = mi.Attribute("mathvariant");
                            XAttribute fontfamily = mi.Attribute("fontfamily");
                            if (fontfamily != null && Regex.IsMatch(fontfamily.Value, "(Script)"))
                            {
                                fontfamily.Remove();
                                if (mathvariant != null) { mathvariant.Value = "script"; }
                                else mi.Add(new XAttribute("mathvariant", "script"));
                            }
                            //else if (mathvariant != null && Regex.IsMatch(mathvariant.Value, "^(normal)$")) //karups hidden
                            //{
                            //    mathvariant.Value = "script";
                            //}
                        }
                    }
                    //Spirit #: 61047
                    foreach (XElement munder in this._doc.XPathSelectElements("//mml:munder/mml:munder[1]", this._nsm).Reverse())
                    { munder.ReplaceWith(munder.Nodes()); }
                    this.ElementRename("//mml:munder", new XElement(this._mml + "munder"), false);
                }
                #endregion

                foreach (XElement mtext in this._doc.XPathSelectElements("//mml:mi[@mathvariant='italic']|//mml:mtext[@mathvariant='italic']|//mi[@mathvariant='italic']|//mtext[@mathvariant='italic']", this._nsm).ToList())
                {
                    if (mtext.Value.Length > 1)
                    {
                        string content = mtext.Value;
                        XElement mrowElement = new XElement(this._mml + "mrow");
                        foreach (char c in content)
                        {
                            XElement Newmi = new XElement(this._mml + "mi");
                            Newmi.Add(c.ToString());
                            mrowElement.Add(Newmi);
                        }
                        mtext.AddBeforeSelf(mrowElement);
                        mtext.Remove();
                    }
                    else if (mtext.Value.Length == 1)
                    {
                        if(mtext.Attributes("mathvariant").Any())
                        {
                            mtext.Attributes("mathvariant").Remove();
                        }
                        this.ElementRename(mtext, new XElement(this._mml + "mi"));
                    }
                    else if (string.IsNullOrEmpty(mtext.Value))
                    {
                        mtext.Remove();
                    }
                }

                #region Spirit #:52944
                foreach (XElement mtext in this._doc.XPathSelectElements("//mml:mtext|//mtext", this._nsm).ToList())
                {
                    if (mtext.Value.Length == 1 && !mtext.Attributes("mathvariant").Any())//karups
                    {
                        this.ElementRename(mtext, new XElement(this._mml + "mi", new XAttribute("mathvariant", "normal")));
                    }
                    else if (mtext.Value.Length == 1 && mtext.Attributes("mathvariant").Any() && mtext.Attribute("mathvariant").Value == "normal")//karups
                    {
                        this.ElementRename(mtext, new XElement(this._mml + "mi"));
                    }
                    else if (mtext.Value.Length > 1 && !mtext.Attributes("mathvariant").Any())//karups
                    {
                        this.ElementRename(mtext, new XElement(this._mml + "mi"));
                    }
                    else if (mtext.Value.Length > 1 && mtext.Attributes("mathvariant").Any() && mtext.Attribute("mathvariant").Value=="normal")//karups
                    {
                        mtext.Attribute("mathvariant").Remove();
                        this.ElementRename(mtext, new XElement(this._mml + "mi"));
                    }
                    else if (string.IsNullOrEmpty(mtext.Value))
                    {
                        mtext.Remove();
                    }
                }

                foreach (XElement mtext in this._doc.XPathSelectElements("//mml:mi[@mathvariant='normal']|//mi[@mathvariant='normal']", this._nsm).ToList())
                {
                    if (mtext.Value.Length > 1)//karups
                    {
                        mtext.Attribute("mathvariant").Remove();
                    }
                    else if (string.IsNullOrEmpty(mtext.Value))
                    {
                        mtext.Remove();
                    }
                }

                if (!this._pathInfo.IsFrontEnd)
                {
                    List<XElement> miElements = this._doc.XPathSelectElements("//mml:mi[@mathvariant='italic']", this._nsm).ToList();
                    foreach (XElement mi in miElements)
                    {
                        if (mi.Value.Length > 1)
                        {
                            this.Split(mi, new Regex(@"^(msub|msup)", RegexOptions.IgnoreCase));
                        }
                    }

                    //this.AttributeRemove("//mml:mi[@mathvariant='normal' and string-length(text()) > 1]", "mathvariant");
                }
                else
                {
                    #region Spirit #: 55186
                    List<XElement> L1 = this._doc.XPathSelectElements("//mml:*", this._nsm).ToList();
                    foreach (XElement E1 in L1)
                    {
                        if (Regex.IsMatch(E1.Value, "^(in order that|provided that|by the time|even though|as long as|as much as|as soon as|as though|although|but also|not only|provided|whenever|wherever|because|even if|for all|in case|neither|only if|so that|whether|before|either|though|unless|after|as if|order|since|until|where|while|also|both|case|even|lest|long|much|once|only|soon|than|that|till|time|what|when|all|and|but|for|nor|not|the|yet|as|by|if|in|or|so)$"))
                        {
                            if (E1.Name.LocalName != "mtext") { this.ElementRename(E1, new XElement(this._mml + "mtext"), false); }
                        }
                    }
                    foreach (XElement E1 in this._doc.XPathSelectElements("//mml:mtext", this._nsm))
                    {
                        if (Regex.IsMatch(E1.Value, "^(in order that|provided that|by the time|even though|as long as|as much as|as soon as|as though|although|but also|not only|provided|whenever|wherever|because|even if|for all|in case|neither|only if|so that|whether|before|either|though|unless|after|as if|order|since|until|where|while|also|both|case|even|lest|long|much|once|only|soon|than|that|till|time|what|when|all|and|but|for|nor|not|the|yet|as|by|if|in|or|so)$"))
                        {
                            XNode pNode = E1.PreviousNode;
                            XNode nNode = E1.NextNode;

                            if (pNode != null)
                            {
                                XElement pElement = pNode as XElement;
                                if (pElement.Name.LocalName == "mspace")
                                {
                                    XAttribute width = pElement.Attribute("width");
                                    if (width != null)
                                    { width.Value = "0.25em"; }
                                }
                            }
                            if (nNode != null)
                            {
                                XElement nElement = nNode as XElement;
                                if (nElement.Name.LocalName == "mspace")
                                {
                                    XAttribute width = nElement.Attribute("width");
                                    if (width != null)
                                    { width.Value = "0.25em"; }
                                }
                            }

                        }
                    }
                    #endregion
                    #region Spirit #: 59553
                    List<XElement> spaceElements = this._doc.XPathSelectElements("//mml:mspace[preceding-sibling::mml:mtext and following-sibling::mml:mtext]", this._nsm).Reverse().ToList();
                    foreach (XElement E1 in spaceElements)
                    {
                        bool next = false, prev = false;
                        XNode nextNode = E1.NextNode;
                        XNode prevNode = E1.PreviousNode;
                        if (nextNode != null)
                        {
                            if (nextNode.NodeType == XmlNodeType.Element)
                            {
                                XElement nextSibling = nextNode as XElement;
                                if (Regex.IsMatch(nextSibling.Value, "(as|if|as|long|as|as|much|as|as|soon|as|as|though|but|also|by|the|time|even|if|even|though|in|case|in|order|that|not|only|only|if|provided|that|so|that)"))
                                { next = true; }

                            }
                        }
                        if (prevNode != null)
                        {
                            if (prevNode.NodeType == XmlNodeType.Element)
                            {
                                XElement prevSibling = prevNode as XElement;
                                if (Regex.IsMatch(prevSibling.Value, "(as|if|as|long|as|as|much|as|as|soon|as|as|though|but|also|by|the|time|even|if|even|though|in|case|in|order|that|not|only|only|if|provided|that|so|that)"))
                                { prev = true; }
                            }
                        }
                        if (next && prev)
                        {
                            XElement E2 = new XElement(this._mml + "mtext", "\u0020");
                            E1.ReplaceWith(E2);
                        }
                    }
                    this.ElementMerge("//mml:mtext");
                    #endregion
                }
                #endregion
                #region Spirit #:53780
                string _pseudoscript = @"\u002A|\u00B0|\u2032|\u2033|\u2034|\u2057";
                foreach (XElement E1 in this._doc.XPathSelectElements("//mml:mo[ancestor::mml:msup]", this._nsm).Reverse())
                {
                    Match ps = Regex.Match(E1.Value, string.Format(@"^([{0}]+)$", _pseudoscript));
                    if (ps.Success)
                    {
                        XElement parent = E1.Parent;
                        if (parent != null && parent.Name.LocalName == "msup")
                        {
                            parent.ReplaceWith(parent.Nodes());
                        }
                    }
                }
                #endregion
                #region Spirit #: 53949
                foreach (XElement E1 in this._doc.XPathSelectElements("//mml:mo[text()='\u23df']", this._nsm).Reverse())
                {
                    E1.Value = "\uFE38";
                }
                #endregion

                foreach (XElement E1 in this._doc.XPathSelectElements("//mml:mi", this._nsm).Where(x => x.Value.Any() && x.Value != null && !string.IsNullOrEmpty(x.Value) && Regex.IsMatch(x.Value, "^([\u0394|\u03A9|\u03B1|\u03B2|\u03B3|\u03B4|\u03F5|\u03B6|\u03B7|\u03B8|\u03B9|\u03BA|\u03BB|\u03BC|\u03BD|\u03BE|\u03BF|\u03C0|\u03C1|\u03F1|\u03C3|\u03C4|\u03C5|\u03C6|\u03C7|\u03C8|\u03C9|\u2202|\u03B5|\u03D1|\u03F0||\u03C2|\u03D5|\u0391|\u0392|\u0393|\u0394|\u0395|\u0396|\u0397|\u0398|\u0399|\u039A|\u039B|\u039C|\u039D|\u039E|\u039F|\u03A0|\u03A1|\u03A3|\u03A4|\u03A5|\u03A6|\u03A7|\u03A8|\u2126]{1,})$")).ToList())
                {
                    XAttribute A1 = E1.Attribute("mathvariant");
                    if (A1 == null) { E1.SetAttributeValue("mathvariant", "normal"); }
                    XElement mrow = new XElement(this._mml + "mrow");
                    foreach (XNode child in E1.Nodes())
                    {
                        if (child.NodeType == XmlNodeType.Text)
                        {
                            XText text = child as XText;
                            if(text.Value.Length > 1)
                            {
                                foreach (char c in text.Value)
                                {
                                    mrow.Add(new XElement(E1.Name, E1.Attributes(), c));
                                }
                               E1.ReplaceWith(mrow.Elements());
                            }
                        }
                    }
                }

                #region Spirit #: 55232
                if (this._pathInfo.IsFrontEnd)
                {
                    List<XElement> T1 = this._doc.XPathSelectElements("//mml:*[not(*)]", this._nsm).ToList();
                    foreach (XElement E1 in T1)
                    {
                        if (Regex.IsMatch(E1.Value, "^(Al|Bi|Co|Da|Eu|Fo|Fr|Ga|Gr|Ha|Kn|Le|Ma|Nu|Pe|Pr|Ra|Re|Sc|Sh|Sr|St|We|Wi)$"))
                        {
                            this.ElementRename(E1, new XElement(this._mml + "mi", new XAttribute("mathvariant", "italic")), false);
                        }
                    }
                    foreach (XElement E1 in this._doc.XPathSelectElements("//mml:mo[text()='\u2218']", this._nsm).Reverse())
                    {
                        E1.Value = "\u00B0";
                    }
                    #region Spirit #: 59467
                    List<XElement> miEles = this._doc.XPathSelectElements("//mml:mi", this._nsm).ToList();
                    foreach (XElement E1 in miEles)
                    {
                        if (Regex.IsMatch(E1.Value, "^([\u0394|\u03A9|\u03B1|\u03B2|\u03B3|\u03B4|\u03F5|\u03B6|\u03B7|\u03B8|\u03B9|\u03BA|\u03BB|\u03BC|\u03BD|\u03BE|\u03BF|\u03C0|\u03C1|\u03F1|\u03C3|\u03C4|\u03C5|\u03C6|\u03C7|\u03C8|\u03C9|\u2202|\u03B5|\u03D1|\u03F0||\u03C2|\u03D5|\u0391|\u0392|\u0393|\u0394|\u0395|\u0396|\u0397|\u0398|\u0399|\u039A|\u039B|\u039C|\u039D|\u039E|\u039F|\u03A0|\u03A1|\u03A3|\u03A4|\u03A5|\u03A6|\u03A7|\u03A8|\u2126]{2,})$"))
                        {
                            XAttribute A1 = E1.Attribute("mathvariant");
                            if (A1 == null) { E1.SetAttributeValue("mathvariant", "normal"); }
                            XElement mrow = new XElement(this._mml + "mrow");
                            foreach (XNode child in E1.Nodes())
                            {
                                if (child.NodeType == XmlNodeType.Text)
                                {
                                    XText text = child as XText;

                                    foreach (char c in text.Value)
                                    {
                                        mrow.Add(new XElement(E1.Name, E1.Attributes(), c));
                                    }
                                }
                            }
                            E1.ReplaceWith(mrow.Elements());
                        }
                    }
                    #endregion

                    #region Spirit #: 61341
                    foreach (XElement E1 in this._doc.XPathSelectElements("//mml:mo[text()='\u2329']", this._nsm).Reverse())
                    {
                        E1.Value = "\u27E8";
                    }
                    foreach (XElement E1 in this._doc.XPathSelectElements("//mml:mo[text()='\u232A']", this._nsm).Reverse())
                    {
                        E1.Value = "\u27E9";
                    }
                    #endregion
                }
                #endregion
                this.AttributeRemove("//mml:mo[@movablelimits='false']", "movablelimits");
                this.AttributeRemove("//mml:mover[@accent]", "accent");
                #region Spirit #:51796
                bool bMathOperAtMO = !this._pathInfo.IsFrontEnd;
                //string sMathOperAtMO = this._pathInfo.ClientPreferences.GetValue("ChangeOpertorAsMO", bMathOperAtMO.ToString());
                //bool.TryParse(sMathOperAtMO, out bMathOperAtMO);
                if (bMathOperAtMO)
                { this.ListOfOpertor(); }
                #endregion

                #region Spirit #: 60149, 60147
                if (this._pathInfo.IsFrontEnd)
                {
                    foreach (XElement tr in this._doc.XPathSelectElements("//mml:mtable/mml:mtr[2]", this._nsm))
                    {
                        XElement mo = tr.Descendants(this._mml + "mo").FirstOrDefault();
                        if (mo != null)
                        {
                            XNode N1 = mo.PreviousNode;
                            if (N1 != null && N1.NodeType == XmlNodeType.Element)
                            {
                                XElement E1 = N1 as XElement;
                                if (E1.Name.LocalName == "malignmark")
                                {
                                    if (Regex.IsMatch(mo.Value, @"^(\u00b0|\u2032|\u002a|\u2033|\u2034|\u2057|\u21c0|\u21c1|\u21bd|\u21bc|\u21cc|\u21cb|\u2192|\u2190|\u21c4|\u21c6|\u2193|\u2191|\u21b6|\u2942|\u2943|\u21b7|\u21d2|\u21d0|\u21d4|\u2194|\u21ae|\u3030|\u21dd|\u2aab|\u2aaa|\u222a|\u228d|\u2282|\u2283|\u220b|\u2286|\u2287|\u2284|\u2285|\u2229|\u2227|\u00ac|\u2228|\u2264|\u2265|\u2a7d|\u2a7e|\u2272|\u2273|\u226a|\u226b|\u227a|\u227b|\u00f7|\u221d|\u2261|\u2262|\u2260|\u2263|\u003d|\u2259|\u2254|\u2255|\u2245|\u225c|\u2250|\u2243|\u2248|\u2249|\u2297|\u2295|\u2251|\u2299|\u2208|\u2209|\u2200|\u2203|\u2234|\u2235|\u220d|\u220f|\u2211|\u222b|\u222e|\u222c|\u222d|\u002f|\u00b7|\u003a|\u22a5|\u2225|\u2223|\u221a|\u005c|\u22ef|\u22ee|\u22f1|\u22f0|\u0021|\u2217|\u002b|\u29fa|\u2213|\u00b1|\u2212|\u003c|\u003e|\u223c|\u00d7|\u2061|\u2062|\u2063|\u002c|\u003b|\u002e|\u003f|\u0021|\u2010|\ue5f8|\ue5fb|\ue5fc|\u2af6)$"))
                                    {
                                        mo.SetAttributeValue("form", "infix");
                                        XNode P1 = mo.NextNode;
                                        if (P1 != null && P1.NodeType == XmlNodeType.Element)
                                        {
                                            XElement E2 = P1 as XElement;
                                            if (E2.Name.LocalName == "mspace")
                                            { E2.Remove(); }
                                        }
                                    }
                                }
                            }
                        }
                    }
                    foreach (XElement mo in this._doc.XPathSelectElements("//mml:mo", this._nsm).Reverse())
                    {
                        XNode N1 = mo.PreviousNode;
                        if (N1 != null && N1.NodeType == XmlNodeType.Element)
                        {
                            XElement E1 = N1 as XElement;
                            if (E1.Name.LocalName == "mo")
                            {
                                if (Regex.IsMatch(mo.Value, @"^(\u00b0|\u2032|\u002a|\u2033|\u2034|\u2057|\u21c0|\u21c1|\u21bd|\u21bc|\u21cc|\u21cb|\u2192|\u2190|\u21c4|\u21c6|\u2193|\u2191|\u21b6|\u2942|\u2943|\u21b7|\u21d2|\u21d0|\u21d4|\u2194|\u21ae|\u3030|\u21dd|\u2aab|\u2aaa|\u222a|\u228d|\u2282|\u2283|\u220b|\u2286|\u2287|\u2284|\u2285|\u2229|\u2227|\u00ac|\u2228|\u2264|\u2265|\u2a7d|\u2a7e|\u2272|\u2273|\u226a|\u226b|\u227a|\u227b|\u00f7|\u221d|\u2261|\u2262|\u2260|\u2263|\u003d|\u2259|\u2254|\u2255|\u2245|\u225c|\u2250|\u2243|\u2248|\u2249|\u2297|\u2295|\u2251|\u2299|\u2208|\u2209|\u2200|\u2203|\u2234|\u2235|\u220d|\u220f|\u2211|\u222b|\u222e|\u222c|\u222d|\u002f|\u00b7|\u003a|\u22a5|\u2225|\u2223|\u221a|\u005c|\u22ef|\u22ee|\u22f1|\u22f0|\u0021|\u2217|\u002b|\u29fa|\u2213|\u00b1|\u2212|\u003c|\u003e|\u223c|\u00d7|\u2061|\u2062|\u2063|\u002c|\u003b|\u002e|\u003f|\u0021|\u2010|\ue5f8|\ue5fb|\ue5fc|\u2af6)$"))
                                {
                                    mo.SetAttributeValue("form", "prefix");
                                }
                            }
                        }
                    }
                    foreach (XElement E0 in this._doc.XPathSelectElements("//mml:munderover[child::mml:mo[text()='\u2211']]", this._nsm).Reverse())
                    {
                        XElement temp = new XElement(this._mml + "mrow");
                        temp.Add(E0);
                        XNode N1 = E0.NextNode;
                        if (N1 != null && N1.NodeType == XmlNodeType.Element)
                        {
                            XElement E1 = N1 as XElement;
                            if (Regex.IsMatch(E1.Name.LocalName, "(menclose|mfenced|mfrac|mmultiscripts|mover|msqrt|msub|msup|msubsup|munder|munderover)"))
                            {
                                temp.Add(E1);
                                E1.Remove();
                            }
                        }
                        E0.ReplaceWith(temp);
                    }
                }
                else
                {
                    this.ElementRename("//mml:mtable", new XElement(this._mml + "mtable"), false); //Spirit #: 61046
                }
                #endregion
                #region Redmine 92969 
                bool bMultiscriptsInDisplayedEquation = false;
                if (bMultiscriptsInDisplayedEquation)
                {
                    foreach (XElement sub in this._doc.XPathSelectElements("//mml:math/mml:msub[not(child::mml:msub) and preceding-sibling::mml:msup]", this._nsm))
                    {
                        List<XElement> nodeList = sub.Elements().ToList();
                        foreach (XNode node in nodeList)
                        {
                            if (node.NodeType == XmlNodeType.Element)
                            {
                                XElement nodeEle = node as XElement;
                                XElement row = nodeEle.Parent;
                                if (nodeEle != null && nodeEle.Name.LocalName != "mrow" && row.Name.LocalName != "mrow")
                                {
                                    nodeEle.ReplaceWith(new XElement(this._mml + "mrow", nodeEle));
                                }
                            }
                        }

                        XElement sup = sub.PreviousNode as XElement;
                        if (sup != null && sup.Name.LocalName == "msup")
                        {
                            XElement mn = sup.Element(this._mml + "mn");
                            if (mn != null && mn.Name.LocalName == "mn")
                            {
                                mn.AddBeforeSelf(sub);
                                sub.Remove();
                            }
                        }
                    }

                    foreach (XElement sub in this._doc.XPathSelectElements("//mml:math/mml:msubsup[child::mml:msub and preceding-sibling::mml:msup]", this._nsm))
                    {
                        XElement sup = sub.PreviousNode as XElement;
                        if (sup != null && sup.Name.LocalName == "msup")
                        {
                            XElement mn = sup.Element(this._mml + "mn");
                            if (mn != null && mn.Name.LocalName == "mn")
                            {
                                mn.AddBeforeSelf(sub);
                                sub.Remove();
                            }
                        }
                    }

                    //this.ElementMoveInsidePrevNode("//mml:math/mml:msub[not(child::mml:msub) and preceding-sibling::mml:msup]", "mml:msup");
                    this.ElementRename("//mml:math/mml:msup[child::mml:mn and child::mml:msub] | //mml:math/mml:msup[child::mml:mn and child::mml:msubsup]", new XElement(this._mml + "mmultiscripts"));
                    this.CleanEmptyElement("//mml:math//mml:mmultiscripts/mml:mrow");

                    foreach (XElement ele in this._doc.XPathSelectElements("//mml:math//mml:mmultiscripts/mml:msub | //mml:math//mml:mmultiscripts/mml:msubsup", this._nsm))
                    {
                        XElement prescript = ele.NextNode as XElement;
                        if (prescript != null && prescript.Name.LocalName == "mn")
                        {
                            ele.AddAfterSelf(new XElement(this._mml + "mprescripts"));
                            prescript.AddBeforeSelf(new XElement(this._mml + "none"));
                        }
                    }

                    foreach (XElement multiScript in this._doc.XPathSelectElements("//mml:math//mml:mmultiscripts[child::mml:msub]", this._nsm))
                    {
                        List<XElement> nodeList = multiScript.Elements().ToList();
                        foreach (XNode node in nodeList)
                        {
                            if (node.NodeType == XmlNodeType.Element)
                            {
                                XElement nodeEle = node as XElement;
                                XElement row = nodeEle.Parent;
                                if (nodeEle != null && !string.IsNullOrEmpty(nodeEle.Value) && row.Name.LocalName != "mrow")
                                {
                                    nodeEle.ReplaceWith(new XElement(this._mml + "mrow", nodeEle));
                                }
                            }
                        }
                    }
                    this.ElementClean("//mml:math//mml:mmultiscripts/mml:msubsup");
                    this.ElementClean("//mml:math//mml:mrow/mml:mrow");
                }
                #endregion

                #endregion
                #region '359446'
                try
                {
                    foreach (XElement miEle in this._doc.XPathSelectElements("//mml:mi", this._nsm).Reverse())
                    {
                        if ((Regex.IsMatch(miEle.Value.Trim(), "^&#x[0-9]+;$", RegexOptions.IgnoreCase) | Regex.IsMatch(miEle.Value.Trim(), "[^a-z]+", RegexOptions.IgnoreCase) | Regex.IsMatch(miEle.Value.Trim(), "^[a-z]{1}$", RegexOptions.IgnoreCase)) &&
                                miEle.NextNode != null)
                        {
                            XNode N1 = miEle.NextNode;
                            if (N1 != null && N1.NodeType == XmlNodeType.Element &&
                                Regex.IsMatch(((System.Xml.Linq.XElement)N1).Value, "(\u0304|\u0305|| |¯)+") &&
                               Regex.IsMatch(((System.Xml.Linq.XElement)N1).Name.LocalName.ToLower(), "(mi|mo)+", RegexOptions.IgnoreCase))
                            {

                                if (miEle.Parent != null && miEle.Parent.Name.LocalName.ToString().ToLower() == "mover")
                                {
                                    if (miEle.Parent.Nodes().Count() == 2 && this._xml_type != ExportXml.XmlType.JATS_14)
                                    {
                                        if (!Regex.IsMatch(miEle.Value, @"(\u03C6)") && !Regex.IsMatch(((System.Xml.Linq.XElement)N1).Value, @"(\u007E)")) //Redmine 270173 
                                        {
                                            miEle.Value = miEle.Value.Trim() + ((System.Xml.Linq.XElement)N1).Value;
                                            miEle.NextNode.Remove();
                                            miEle.Parent.AddAfterSelf(miEle);
                                            miEle.Parent.Remove();
                                        }
                                    }

                                }
                            }
                        }
                    }

                }
                catch (Exception ex)
                {
                    string err = ex.Message;
                }

                //karups equation

                //foreach (XElement mimtextScript in this._doc.XPathSelectElements("//mml:mi", this._nsm).Where(x => x.Value.Any() && x.Value != null && !string.IsNullOrEmpty(x.Value) && x.Value.Length > 1 && Regex.IsMatch(x.Value, @"(sin|cos|tan|sec|cosec|min|max)")).ToList())
                //{
                //    string content = mimtextScript.Value;
                //    XElement mrowElement = new XElement(this._mml + "mrow");
                //    foreach (char c in content)
                //    {
                //        mrowElement.Add(new XElement(this._mml + "mi", c.ToString()));
                //    }
                //    mimtextScript.AddBeforeSelf(mrowElement);
                //    mimtextScript.Remove();
                //}

                var targetMrows = this._doc.XPathSelectElements("//mml:mrow", this._nsm).Where(mrow => mrow.Value.Any() && mrow.Elements().FirstOrDefault()?.Name == this._mml + "mo" && mrow.Elements().FirstOrDefault()?.Attribute("stretchy")?.Value == "false" && mrow.Elements().LastOrDefault()?.Name == this._mml + "mo" && mrow.Elements().LastOrDefault()?.Attribute("stretchy")?.Value == "false").ToList();
                foreach (XElement targetMrow in targetMrows)
                {
                    if (targetMrow.Descendants(this._mml + "mo").Count() > 1)
                    {
                        if(targetMrow.Parent.Name.LocalName != this._mml + "mtable" && targetMrow.Parent.Name.LocalName != this._mml + "mfrac" && targetMrow.Parent.Name.LocalName != this._mml + "msubsup" && targetMrow.Parent.Name.LocalName != this._mml + "msub" && targetMrow.Parent.Name.LocalName != this._mml + "msup" && targetMrow.Parent.Name.LocalName != "mtable" && targetMrow.Parent.Name.LocalName != "mfrac" && targetMrow.Parent.Name.LocalName != "msubsup" && targetMrow.Parent.Name.LocalName != "msub" && targetMrow.Parent.Name.LocalName != "msup")
                        {
                            targetMrow.AddBeforeSelf(targetMrow.Nodes());
                            Console.WriteLine("Mrow remove");
                            targetMrow.Remove();
                        }
                    }
                }

                #endregion

                foreach (XElement xGrap in this._doc.XPathSelectElements("//supplementary-material", this._nsm).ToList())
                {
                    if (xGrap.HasAttributes && xGrap.Attribute("mimetype") == null)
                    {
                        xGrap.Add(new XAttribute("mimetype", "graphic"));
                    }
                }
                this.SupportingInformationFloats();
                foreach (XElement exele in this._doc.XPathSelectElements("//xref/xref[@ref-type='disp-formula' or starts-with(@rid, 'fig') or starts-with(@rid, 'tbl') or starts-with(@rid, 'sch') or starts-with(@rid, 'cht') or starts-with(@rid, 'sec')]"))
                { exele.Value = string.Empty; }
                this.ElementClean("//bibref/*", true);
                this.ElementClean("//xref/xref/*", true);
                this.ElementCleanText("//bibref", new Regex(@"^(.+?)$"));
                this.ElementCleanText("//xref/xref", new Regex(@"^(.+?)$"));
                this.ElementClean("//xref[@ref-type='disp-formula']");

                #region Spirit #:59078
                if (this._pathInfo.IsFrontEnd)
                {
                    foreach (XElement E1 in this._doc.XPathSelectElements("//entry[@ZeroWidthSpace='true']/p", this._nsm))
                    {
                        XElement E2 = E1.Descendants("xref").FirstOrDefault();
                        if (E2 == null) E2 = E1.Descendants("bibref").FirstOrDefault();
                        if (E2 != null)
                        {
                            XNode pNode = E2.PreviousNode;
                            if (pNode != null && pNode.NodeType == XmlNodeType.Text)
                            {
                                XText text = pNode as XText;
                                Match M1 = Regex.Match(text.Value, @"^(\d+)$");
                                if (M1.Success)
                                {
                                    text.AddAfterSelf(new XText("\u200b"));
                                }
                                else
                                {
                                    M1 = Regex.Match(text.Value, @"^(\d+)([\.\·])(\d+)$");
                                    if (M1.Success)
                                    {
                                        text.Value = string.Format("{0}{1}\u200b{2}", M1.Groups[1].Value, M1.Groups[2].Value, M1.Groups[3].Value);
                                    }
                                }
                            }
                        }
                        else
                        {
                            Match M1 = Regex.Match(E1.Value, @"^(\d+)$");
                            if (M1.Success)
                            {
                                E1.Add(new XText("\u200b"));
                            }
                            else
                            {
                                M1 = Regex.Match(E1.Value, @"^(\d+)([\.\·])(\d+)$");
                                if (M1.Success)
                                {
                                    E1.Value = string.Format("{0}{1}\u200b{2}", M1.Groups[1].Value, M1.Groups[2].Value, M1.Groups[3].Value);
                                }
                            }
                        }
                    }
                }
                this.AttributeRemove("//entry", "ZeroWidthSpace");
                #endregion
                //Table            
                this.TakeDescendantAttribute("//table[not(@frame)]", "tgroup", new List<XName>() { "frame" });
                this.AttributeRemove("//table[@frame]", "frame"); //Spirit #:54219
                this.AttributeAdd("//table/thead/row[@straddle-head]", new XAttribute("row-type", "straddle-head"));//e402047 redmine::195364
                this.AttributeAdd("//table/thead/row[@straddle-head]/entry[not(@namest and @nameend)]", new XAttribute("morerows", "1"));//e402047 redmine::195364
                #region 60102
                if (this._pathInfo.IsFrontEnd)
                {
                    this.AttributeAdd("//table-wrap/table", new XAttribute("frame", "none")); // 60102  
                    this.AttributeAdd("//table-wrap/table", new XAttribute("colsep", "0")); // 60102  
                    this.AttributeAdd("//table-wrap/table", new XAttribute("rowsep", "0")); // 60102  
                }
                #endregion
                //this.AttributeRemove("//row[@rowsep]", "rowsep"); //Spirit #:54219
                this.AttributeRemove("//tgroup", "rowsep");
                this.AttributeRemove("//tgroup", "colsep");
                this.AttributeRemove("//entry[@fill]", "fill");
                this.AttributeRemove("//tbody//entry[@colname]", "colname");
                this.ElementClean("//entry[@morerows='no']");
                this.AttributeRemove("//tbody//entry[@align]", "align");
                this.AttributeRemove("//tbody//entry[@char]", "char");
                this.AttributeRemove("//entry[@charoff]", "charoff");
                this.AttributeRemove("//entry[@valign]", "valign");
                this.AttributeRemove("//entry[@indent-left]", "indent-left");
                this.AttributeRemove("//entry[@indent-left-style]", "indent-left-style");

                foreach (XElement entry in this._doc.XPathSelectElements("//entry"))
                {
                    var pTags = entry.Elements("p").ToList();
                    if (pTags.Any())
                    {
                        List<object> newContent = new List<object>();
                        for (int i = 0; i < pTags.Count; i++)
                        {
                            newContent.Add(pTags[i].Nodes());
                            if (i < pTags.Count - 1)
                            {
                                newContent.Add(new XElement("break"));
                            }
                        }
                        entry.ReplaceNodes(newContent);
                    }
                }

                this.ElementRename("//table//colspec", new XElement("colspec"), mappingAttributes: new Dictionary<XName, XName>() { { "align", "align" }, { "char", "char" }, { "colname", "colname" } });
                #region 59078
                //if (!this._pathInfo.IsFrontEnd)
                //{
                //    this.AttributeRemove("//table//colspec", "align");
                //    this.AttributeRemove("//table//colspec", "char");
                //}
                #endregion
                #region 64163::Lakshmi
                string tableHeadAlign = string.Empty;

                if (this._pathInfo.IsFrontEnd)
                { tableHeadAlign = "center"; }

                #endregion

                #region Spririt #:52126
                foreach (XElement tgroup in this._doc.XPathSelectElements("//tgroup", this._nsm))
                {
                    XAttribute cols = tgroup.Attribute("cols");
                    List<XElement> childElements = new List<XElement>();
                    List<XElement> tabels = tgroup.Descendants("tbody").ToList();
                    if (tabels.Count > 1)
                    {
                        bool isadded = false;
                        foreach (XElement E0 in tgroup.Elements())
                        {
                            if (!isadded && Regex.IsMatch(E0.Name.LocalName, "(colspec|thead|tbody)"))
                            { if (E0.Name.LocalName == "tbody") { isadded = true; } continue; }
                            else if (isadded)
                            { childElements.Add(E0); }
                        }

                        if (childElements.Count > 0)
                        {
                            XElement xEle = new XElement("tgroup");

                            foreach (XElement E0 in childElements)
                            {
                                if (Regex.IsMatch(E0.Name.LocalName, "(thead|colspec)"))
                                {
                                    xEle.Add(E0);
                                    E0.Remove();
                                }
                                else if (Regex.IsMatch(E0.Name.LocalName, "(tbody)"))
                                {
                                    xEle.Add(E0);
                                    E0.Remove();
                                    if (cols != null)
                                    {
                                        if (xEle.Attribute("cols") == null)///490877
                                            xEle.Add(new XAttribute("cols", cols.Value));

                                    }
                                    tgroup.AddAfterSelf(xEle);
                                }
                            }
                        }
                    }
                }
                foreach (XElement tgroup in this._doc.XPathSelectElements("//tgroup[@cols and not(child::colspec)]", this._nsm))
                {
                    List<XElement> colsep = new List<XElement>();
                    XAttribute attribute = tgroup.Attribute("cols");
                    if (!String.IsNullOrWhiteSpace(attribute.Value))
                    {
                        int col = int.Parse(attribute.Value);
                        if (col > 0)
                        {
                            for (int i = 1; i <= col; ++i)
                            { colsep.Add(new XElement("colspec", new XAttribute("colname", string.Format("col{0}", i)))); }

                            if (colsep.Count > 0)
                            {
                                tgroup.AddFirst(colsep);
                            }
                        }
                    }
                }
                #endregion
                #region Spirit #:56920
                this.SwapIfOnlyChild("sub[not(@arrange='stack')]", "bold");
                this.SwapIfOnlyChild("sup[not(@arrange='stack')]", "bold");
                this.ElementMerge("//bold");
                #endregion

                this.ElementRename("//mml:mi[text()='%']", new XElement(this._mml + "mo"));
                this.ElementRename("//mml:mi[text()='\u2329' or text()='\u232A']", new XElement(this._mml + "mo"));

                this.ElementCoverBelow("//xref[@ref-type='bibr']", new XElement("sup"));

                this.ElementCoverBelow("//contrib//xref", new XElement("sup"));
                this.ElementCoverAbove("//xref[@ref-type='bibr']", new XElement("named-content", new XAttribute("content-type", "bibref-group")));
                this.ElementMerge("//named-content", regexTextConnectors: @"^([\-\u2013]|[,;][\s]*|[\s]+|\s*&\s*)$");
                this.ElementMerge("//person-group", regexTextConnectors: @"^([\-\u2013]|[,;][\s]*|[\s]+|\s*&\s*)$");
                
                this.Jats14BasedOnAffiliationRingidFromMeta();

                this.JATS14SetORCIdFromMeta(true);

                this.ElementRename("//institution_id", new XElement("institution-id", new XAttribute("specific-use", "source:pplus")), true);
                this.AttributeRename("//institution-id[@institution_id_type]", "institution_id_type", "institution-id-type");
                this.OrderAttribute("//institution-id", new List<XName> { "institution_id_type", "specific-use" });

                ApplyURLTag1(_doc);

                ApplyEmailtag(_doc);

                ApplylabelFig(_doc);

                foreach (XElement ContMeta in this._doc.XPathSelectElements("//contrib/contrib-meta").ToList())
                {
                    XElement extid = ContMeta.XPathSelectElement("external-id");
                    string xidtype = null;
                    string xidval = null;
                    string xidsour = null;
                    foreach (XAttribute tematt in extid.Attributes().ToList())
                    {
                        if (tematt.Name.LocalName == "id_type")
                        {
                            xidtype = tematt.Value;
                        }
                        if (tematt.Name.LocalName == "id_value")
                        {
                            xidval = tematt.Value;
                        }
                        if (tematt.Name.LocalName == "source-system")
                        {
                            xidsour = tematt.Value;
                        }
                    }
                    if (xidtype != null && xidval != null && xidsour != null)
                    {
                        extid.Remove();
                        ContMeta.Parent.AddFirst(new XElement("contrib-id", new XAttribute("contrib-id-type", xidtype), new XAttribute("authenticated", "true"), xidval));
                        ContMeta.Remove();
                    }
                }

                foreach (XElement xEle in this._doc.XPathSelectElements("//bibref-group").ToList())
                {
                    xEle.AddAfterSelf(xEle.Nodes());
                    xEle.Remove();
                }

                foreach (XElement xEle in this._doc.XPathSelectElements("//named-content").Where(x => x.Elements().Count() == 1).ToList())
                {
                    xEle.AddAfterSelf(xEle.Nodes());
                    xEle.Remove();
                }

                foreach (XElement xEle in this._doc.XPathSelectElements("//named-content").Where(x => x.Value.Any() && x.Value!=null && !string.IsNullOrEmpty(x.Value) && Regex.IsMatch(x.Value, @"(\-|\u2013|\,|\;|\&)")).ToList())
                {
                    var nodesToProcess = xEle.Nodes().Reverse().OfType<XText>().Where(n => Regex.IsMatch(n.Value, @"(\-|\u2013|\,|\;|\&)")).ToList();
                    foreach (XText textNode in nodesToProcess)
                    {
                        XElement newSupElement = new XElement("sup",textNode.Value);
                        textNode.AddBeforeSelf(newSupElement);
                        textNode.Remove();
                    }
                }

                foreach (XElement xEle in this._doc.XPathSelectElements("//kwd-group//x").ToList())
                {
                    xEle.Remove();
                }

                foreach (XElement xEle in this._doc.XPathSelectElements("//contrib/email[@xlink:href]", this._nsm).ToList())
                {
                    xEle.Remove();
                }

                int corrcount = 1;
                foreach (XElement multcorr in this._doc.XPathSelectElements("//author-notes/corresp").Where(x => x.Value.Any() && x.Value != null && Regex.IsMatch(x.ToString(), @"(<label>)", RegexOptions.IgnoreCase) && Regex.IsMatch(x.ToString(), @"(<email>)", RegexOptions.IgnoreCase)).ToList())
                {
                    XElement E2 = this._doc.XPathSelectElement("//metadata/processing-meta");
                    XElement NewCorr = new XElement("corresp", new XAttribute("id", "cor" + corrcount));
                    int RunCorAutCorParCount = 0;
                    foreach (XElement emailcorr in multcorr.XPathSelectElements("//CorrAuth|//CorrPara").Where(x => x.Value.Any() && x.Value != null && !string.IsNullOrEmpty(x.Value)).ToList())
                    {
                        XElement labelcorr = emailcorr.Descendants("label").FirstOrDefault();
                        if (labelcorr != null)
                        {
                            emailcorr.Descendants("label").FirstOrDefault().Remove();
                        }
                        if (labelcorr==null && multcorr.Descendants("label").Any())
                        {
                            labelcorr = multcorr.Descendants("label").FirstOrDefault();
                            multcorr.Descendants("label").FirstOrDefault().Remove();
                        }
                        RunCorAutCorParCount++;
                        if (RunCorAutCorParCount>1 && Regex.IsMatch(emailcorr.ToString(), @"\<email\>"))
                        {
                            corrcount++;
                            NewCorr = new XElement("corresp", new XAttribute("id", "cor" + corrcount));
                        }
                        NewCorr.Add(emailcorr.Nodes());
                        if(labelcorr!=null)
                        {
                            NewCorr.AddFirst(labelcorr);
                        }
                        if (RunCorAutCorParCount == 1)
                        {
                            multcorr.AddBeforeSelf(NewCorr);
                        }
                        else if(RunCorAutCorParCount > 1 && Regex.IsMatch(emailcorr.ToString(), @"\<email\>"))
                        {
                            multcorr.AddBeforeSelf(NewCorr);
                        }
                        emailcorr.Remove();
                    }
                    multcorr.Remove();
                }

                this.ElementClean("//corresp/CorrAuth", false);
                this.ElementClean("//corresp/CorrPara", false);

                List<XElement> ToCorrAuthor = this._doc.XPathSelectElements("//contrib//xref[@rid='cor1']", this._nsm).Reverse().ToList();
                List<XElement> ToAuthCorr = this._doc.XPathSelectElements("//author-notes/corresp", this._nsm).Reverse().ToList();
                //int Tocorresp = 0;
                //if (ToCorrAuthor.Count > 1 && ToAuthCorr.Count > 1)
                //{
                //    foreach (XElement link in ToCorrAuthor.ToList())
                //    {
                //        XAttribute A1 = link.Attribute("rid");
                //        if (A1 != null && Regex.IsMatch(A1.Value, @"^(cor1)$"))
                //        {
                //            Tocorresp++;
                //            Regex match = new Regex(@"^(cor1)$");
                //            A1.Value = match.Replace(A1.Value, "cor" + Tocorresp);
                //        }
                //    }
                //}

                //foreach (XElement corrxerf in this._doc.XPathSelectElements("//contrib//xref[@rid]", this._nsm).ToList())
                //{
                //    XAttribute corA1 = corrxerf.Attribute("rid");
                //    if (Regex.IsMatch(corA1.Value, "^(cor)") && !corrxerf.Parent.Attributes("corresp").Any())
                //    {
                //        corrxerf.Parent.SetAttributeValue("corresp", "yes");
                //    }
                //}

                if(this._doc.XPathSelectElements("//aff").ToList().Count() == 1 && this._doc.XPathSelectElements("//aff/label").ToList().Count()==0)
                {
                    if (this._doc.XPathSelectElements("//contrib/xref").ToList().Count() == 0 || this._doc.XPathSelectElements("//contrib").ToList().Count() > this._doc.XPathSelectElements("//contrib/xref").ToList().Count())
                    {
                        if(this._doc.XPathSelectElements("//contrib").Where(x=>x.Attributes("xref").Any() && x.Attribute("xref") != null && !string.IsNullOrEmpty(x.Attribute("xref").Value) && Regex.IsMatch(x.Attribute("xref").Value,@"\d")).ToList().Count()==0)
                        {
                            foreach (XElement xcontrib in this._doc.XPathSelectElements("//contrib").ToList())
                            {
                                xcontrib.Add(new XElement("xref", (new XAttribute("rid", "aff1"))));
                            }
                        }
                    }
                }

                    foreach (XElement xEle in this._doc.XPathSelectElements("//contrib/xref").Reverse())
                    {
                    bool isCommented = false;

                    XElement xAff = this._doc.XPathSelectElements("//aff[@id]/label | //corresp[@id]/label | //notes[@id]//label").ToList().Where(x => x.Value.ToLower().Trim('.').Trim('[').Trim(']') == xEle.Value.ToLower()).FirstOrDefault();
                    if (xAff == null)
                    {
                        if (xEle.Attributes("rid").Any())
                        {
                            xAff = this._doc.Descendants("aff").Where(e => e.Attributes("id").Any() && e.Attribute("id").Value == xEle.Attribute("rid").Value)?.FirstOrDefault();
                            if (xAff == null)
                            {
                                XElement xspanTag = CommentTag2SpanTag("xref " + xEle.Value + " not present in the document.");
                                xEle.ReplaceWith(new XComment(this.GetOuterXML(xspanTag)));
                                isCommented = true;
                            }
                        }
                    }

                    if (xAff != null)
                    {
                        if (!xEle.Attributes("rid").Any())
                        {
                            if (xAff.Parent.Name.LocalName == "aff" || xAff.Parent.Name.LocalName == "corresp" | xAff.Parent.Name.LocalName == "notes")
                            {
                                xEle.Add(new XAttribute("rid", xAff.Parent.Attribute("id").Value));
                                if (xEle.Parent != null && xAff.Parent.Name.LocalName == "corresp" && xEle.Parent.Name.LocalName == "contrib" && !xEle.Parent.Attributes("corresp").Any())
                                {
                                    xEle.Parent.Add(new XAttribute("corresp", "yes"));
                                }
                            }
                            else if (xAff.Parent.Parent.Name.LocalName == "notes")
                            {
                                xEle.Add(new XAttribute("rid", xAff.Parent.Parent.Attribute("id").Value));
                            }
                        }
                    }
                    else if (xAff == null && !isCommented)
                    {
                        XElement xspanTag = CommentTag2SpanTag("xref " + xEle.Value + " not present in the document.");
                        XComment comSpan = new XComment(this.GetOuterXML(xspanTag));
                        //xEle.Add(comSpan);
                        if (this._client.ToUpper() == "JATS14" || this._client.ToUpper() == "FRONTIERS")
                        {
                            xEle.AddAfterSelf(comSpan);
                            xEle.Name = "sup";
                        }
                        else
                        {
                            xEle.ReplaceWith(comSpan);
                        }
                    }
                }

                XElement sinote = this._doc.XPathSelectElement("//notes[@notes-type='si']");
                string siArr = null;
                if (sinote != null)
                {
                    XAttribute A0 = sinote.Attribute("id");
                    if (A0 != null) { siArr = A0.Value; }
                    var DumPatter = @"\b((Tab|Fig|Sch|Eq(n)?|Text|Chap)(\.)?(le|ure|eme|uation|ter)?(s)?(\s*)(\.)?(\s*)(\d+([a-z])?)(?:(\s*)(-|,|\;|\u2013|\u002D|(,)?(\s*)and)?(\s*)(\d+([a-z])?))*)(((\s*)(-|,|\;|\u2013|\u002D|(,)?(\s*)and)?(\s*)((s)\d+[a-z]?)((\s*)(-|,|\;|\u2013|\u002D|(,)?(\s*)and)?(\s*)((s)\d+[a-z]?))?)*)";
                    foreach (XElement si in this._doc.XPathSelectElements("//body//p|//entry").Where(x => x != null && x.Value != null && !string.IsNullOrEmpty(x.Value) && Regex.IsMatch(x.Value, DumPatter, RegexOptions.IgnoreCase)).ToList())
                    {
                        foreach (XNode xNodeText in si.DescendantNodes().Where(x => x != null && x.NodeType == XmlNodeType.Text && Regex.IsMatch(x.ToString(), DumPatter, RegexOptions.IgnoreCase)).ToList())
                        {
                            string outContent = xNodeText.ToString();
                            List<string> listduplabel = new List<string>();
                            foreach (Match match in Regex.Matches(xNodeText.ToString(), string.Format(@"({0})", DumPatter), RegexOptions.IgnoreCase))
                            {
                                if (!listduplabel.Contains(match.Value) && match != null && !string.IsNullOrEmpty(match.Value) && match.Success && Regex.IsMatch(match.Value, @"(s\d+)", RegexOptions.IgnoreCase))
                                {
                                    string mainval = match.Value;
                                    string firval = match.Groups[2].Value;
                                    string secval = match.Groups[20].Value;
                                    string sepval = "";
                                    string nextval = "";

                                    if (!string.IsNullOrEmpty(secval))
                                    {
                                        foreach (Match matchd in Regex.Matches(secval, string.Format(@"({0})", @"^((\s*)(-|,|\;|\u2013|\u002D)?(\s*)(and)?(\s*))(.*?)$"), RegexOptions.IgnoreCase))
                                        {
                                            if (matchd.Success && !string.IsNullOrEmpty(matchd.Value))
                                            {
                                                sepval = matchd.Groups[2].Value;
                                                nextval = matchd.Groups[8].Value;
                                            }
                                        }
                                        if (mainval == firval + secval && mainval == firval + sepval + nextval)
                                        {
                                            XElement ParEle = new XElement("xref", new XAttribute("rid", siArr), nextval);
                                            XElement NewXmlItem = XElement.Parse(ParEle.ToString(), LoadOptions.PreserveWhitespace);
                                            string NodTex = firval + sepval + NewXmlItem.ToString();
                                            NodTex = Regex.Replace(NodTex.ToString(), @"((\r)?\n)(\s*)(\t)?(\s*)", "");
                                            XElement newElement = XElement.Parse("<new>" + NodTex.ToString() + "</new>", LoadOptions.PreserveWhitespace);
                                            if (newElement != null) outContent = outContent.Replace(match.Value, NodTex);
                                            listduplabel.Add(match.Value);
                                        }
                                    }
                                }
                            }
                            XElement xnewElement = XElement.Parse("<new>" + outContent + "</new>");
                            //xnewElement = XElement.Parse(xnewElement.ToString(), LoadOptions.PreserveWhitespace);
                            xnewElement = XElement.Parse(Regex.Replace(xnewElement.ToString(), @"((\r)?\n)(\s*)(\t)?(\s*)", ""), LoadOptions.PreserveWhitespace);
                            if (xnewElement != null) xNodeText.ReplaceWith(xnewElement.Nodes());
                        }
                    }

                    var DumPatterxb = @"((Tab|Fig|Sch|Eq(n)?|Text|Chap)(\.)?(le|ure|eme|uation|ter)?(s)?(\s*)(\.)?(\s*)((?!(0))\d+(\<b\>)?([a-z])?(\<\/b\>)?)(?:(\s*)(-|,|\;|\u2013|\u002D|(,)?(\s*)and)?(\s*)((\<b\>)?(?!(0))(?!(\d+.\d+))\d+(\<\/b\>)?(\<b\>)?([a-z])?(\<\/b\>)?))*)(((\s*)(-|,|\;|\u2013|\u002D|(,)?(\s*)and)?(\s*)((\<b\>)?(s)(\<\/b\>)?(\<b\>)?(?!(0))(?!(\d+.\d+))\d+(\<\/b\>)?(\<b\>)?([a-z])?(\<\/b\>)?(\<b\>)?(\,|\.|\;|\:)?(\<\/b\>)?)((\s*)(-|,|\;|\u2013|\u002D|(,)?(\s*)and)?(\s*)((\<b\>)?(s)(\<\/b\>)?(\<b\>)?(?!(0))(?!(\d+.\d+))\d+(\<\/b\>)?(\<b\>)?([a-z])?(\<\/b\>)?(\<b\>)?(\,|\.|\;|\:)?(\<\/b\>)?))?)*(\<\/b\>|\b))";
                    foreach (XElement si in this._doc.XPathSelectElements("//body//p").Where(x => x != null && x.Value != null && !string.IsNullOrEmpty(x.Value) && Regex.IsMatch(x.ToString(), DumPatterxb, RegexOptions.IgnoreCase)).ToList())
                    {
                            string outContent = si.ToString();
                            List<string> listduplabel = new List<string>();
                            foreach (Match match in Regex.Matches(si.ToString(), string.Format(@"({0})", DumPatterxb), RegexOptions.IgnoreCase))
                            {
                                if (!listduplabel.Contains(match.Value) && match != null && !string.IsNullOrEmpty(match.Value) && match.Success && Regex.IsMatch(match.Value, @"(\<b\>)?s(\<\/b\>)?(\<b\>)?\d+(\<\/b\>)?(\<b\>)?([a-z])?(\<\/b\>)?(\<b\>)?(\,|\.|\:|\;)?(\<\/b\>)?$", RegexOptions.IgnoreCase))
                                {
                                    string mainval = match.Value;
                                    string firval = match.Groups[2].Value;
                                    string secval = match.Groups[29].Value;
                                    string sepval = "";
                                    string nextval = "";

                                    if (!string.IsNullOrEmpty(secval))
                                    {
                                        foreach (Match matchd in Regex.Matches(secval, string.Format(@"({0})", @"^((\s*)(-|,|\;|\u2013|\u002D)?(\s*)(and)?(\s*))(.*?)$"), RegexOptions.IgnoreCase))
                                        {
                                            if (matchd.Success && !string.IsNullOrEmpty(matchd.Value))
                                            {
                                                sepval = matchd.Groups[2].Value;
                                                nextval = matchd.Groups[8].Value;
                                            }
                                        }
                                        if (mainval == firval + secval && mainval == firval + sepval + nextval)
                                        {
                                            XElement ParEle = new XElement("xref", new XAttribute("rid", siArr), nextval);
                                            XElement NewXmlItem = XElement.Parse(ParEle.ToString(), LoadOptions.PreserveWhitespace);
                                            string NodTex = firval + sepval + NewXmlItem.ToString();
                                            NodTex = Regex.Replace(NodTex.ToString(), @"((\r)?\n)(\s*)(\t)?(\s*)", "");
                                            XElement newElement = XElement.Parse("<new>" + NodTex.ToString() + "</new>", LoadOptions.PreserveWhitespace);
                                            if (newElement != null) outContent = outContent.Replace(match.Value, NodTex);
                                            listduplabel.Add(match.Value);
                                        }
                                    }
                                }
                            }
                        outContent = outContent.Replace("&amp;lt;", "&lt;");
                        outContent = outContent.Replace("&amp;gt;", "&gt;");
                        outContent = outContent.Replace("&lt;b&gt;", "<b>");
                        outContent = outContent.Replace("&lt;/b&gt;", "</b>");
                        XElement xnewElement = XElement.Parse("<new>" + outContent + "</new>");
                        //xnewElement = XElement.Parse(xnewElement.ToString(), LoadOptions.PreserveWhitespace);
                        xnewElement = XElement.Parse(Regex.Replace(xnewElement.ToString(), @"((\r)?\n)(\s*)(\t)?(\s*)", ""), LoadOptions.PreserveWhitespace);
                        if (xnewElement != null) si.ReplaceWith(xnewElement.Nodes());
                    }


                    var DumPatterfigxb = @"((Tab|Fig|Sch|Eq(n)?|Text|Chap|Box)(\.)?(le|ure|eme|uation|ter)?(s)?(\s*)(\.)?(\s*)((?!(0))(\d+)(\<b\>)([a-z])?(\<\/b\>)))(((\s*)(-|,|\;|\u2013|\u002D|(,)?(\s*)and)?(\s*)((\<b\>)?(?!(0))(?!(\d+.\d+))\d+(\<\/b\>)?(\<b\>)?([a-z])?(\<\/b\>)?(\<b\>)?)(\,|\.|\;|\:)?(\<\/b\>)?)*(\<\/b\>|\b))";
                    foreach (XElement si in this._doc.XPathSelectElements("//body//p|//entry").Where(x => x != null && x.Value != null && !string.IsNullOrEmpty(x.Value) && Regex.IsMatch(x.ToString(), DumPatterfigxb, RegexOptions.IgnoreCase)).ToList())
                    {
                            string outContent = si.ToString();
                            List<string> listduplabel = new List<string>();
                            foreach (Match match in Regex.Matches(si.ToString(), string.Format(@"({0})", DumPatterfigxb), RegexOptions.IgnoreCase))
                            {
                                if (!listduplabel.Contains(match.Value) && match != null && !string.IsNullOrEmpty(match.Value) && match.Success && Regex.IsMatch(match.Value, @"(\<b\>)?(\d+)(\<\/b\>)?(\<b\>)?([a-z])?(\<\/b\>)?(\<b\>)?(\,|\.|\:|\;)?(\<\/b\>)", RegexOptions.IgnoreCase))
                                {
                                    string mainval = match.Value;
                                    string firval = match.Groups[2].Value;
                                    string secval = match.Groups[17].Value;
                                    string sepval = "";
                                    string nextval = "";

                                    if (!string.IsNullOrEmpty(secval))
                                    {
                                        foreach (Match matchd in Regex.Matches(secval, string.Format(@"({0})", @"^((\s*)(-|,|\;|\u2013|\u002D)?(\s*)(and)?(\s*))(.*?)$"), RegexOptions.IgnoreCase))
                                        {
                                            if (matchd.Success && !string.IsNullOrEmpty(matchd.Value))
                                            {
                                                sepval = matchd.Groups[2].Value;
                                                nextval = matchd.Groups[8].Value;
                                            }
                                        }
                                        if (mainval == firval + secval && mainval == firval + sepval + nextval)
                                        {
                                        string elemname = "xref";
                                        if (Regex.IsMatch(firval, "Box", RegexOptions.IgnoreCase))
                                        {
                                            elemname = "tempboxxref";
                                        }
                                        if (Regex.IsMatch(firval,"Fig", RegexOptions.IgnoreCase))
                                        {
                                            elemname = "tempfigxref";
                                        }
                                        if (Regex.IsMatch(firval, "Tab", RegexOptions.IgnoreCase))
                                        {
                                            elemname = "temptabxref";
                                        }
                                        XElement ParEle = new XElement(elemname, nextval);
                                        XElement NewXmlItem = XElement.Parse(ParEle.ToString(), LoadOptions.PreserveWhitespace);
                                        string NodTex = firval + sepval + NewXmlItem.ToString();
                                        NodTex = Regex.Replace(NodTex.ToString(), @"((\r)?\n)(\s*)(\t)?(\s*)", "");
                                        XElement newElement = XElement.Parse("<new>" + NodTex.ToString() + "</new>", LoadOptions.PreserveWhitespace);
                                        if (newElement != null) outContent = outContent.Replace(match.Value, NodTex);
                                        listduplabel.Add(match.Value);
                                        }
                                    }
                                }
                            }
                        outContent = outContent.Replace("&amp;lt;", "&lt;");
                        outContent = outContent.Replace("&amp;gt;", "&gt;");
                        outContent = outContent.Replace("&lt;b&gt;", "<b>");
                        outContent = outContent.Replace("&lt;/b&gt;", "</b>");
                        XElement xnewElement = XElement.Parse("<new>" + outContent + "</new>", LoadOptions.PreserveWhitespace);
                        //string tempxlink = Regex.Replace(xnewElement.ToString(), @"((\r)?\n)(\s*)(\t)?(\s*)", "");
                        xnewElement = XElement.Parse(Regex.Replace(xnewElement.ToString(), @"((\r)?\n)(\s*)(\t)?(\s*)", ""), LoadOptions.PreserveWhitespace);
                        if (xnewElement != null) si.ReplaceWith(xnewElement.Nodes());
                    }

                    foreach (XElement si in this._doc.XPathSelectElements("//body//p|//entry").Where(x => x != null && x.Value != null && !string.IsNullOrEmpty(x.Value) && Regex.IsMatch(x.Value, @"((\(|\[)?(\bSupplementa(ry|l)|\bsi|\bSupporting(\s*)Information)(\)|\])?(\s*)(Tab|Fig|Sch|Eq(n)?|Chart|Movie|Text|Sect)(\.)?(ion|le|ure|eme|uation)?(s)?(\s*)(\.)?(\s*)(\(|\[)?((\d+[a-z]?((-|,|(,)?(\s*)and)?(\s*)(\d+[a-z]?))?)((-|,|(,)?(\s*)and)?(\s*)(\d+[a-z]?)((-|,|(,)?(\s*)and)?(\s*)(\d+[a-z]?))?)*)(\)|\])?)", RegexOptions.IgnoreCase)).ToList())
                    {
                        foreach (XNode xNodeText in si.DescendantNodes().Where(x => x != null && x.NodeType == XmlNodeType.Text && Regex.IsMatch(x.ToString(), @"((\(|\[)?(\bSupplementa(ry|l)|\bsi|\bSupporting(\s*)Information)(\)|\])?(\s*)(Tab|Fig|Sch|Eq(n)?|Chart|Movie|Text|Sect)(\.)?(ion|le|ure|eme|uation)?(s)?(\s*)(\.)?(\s*)(\(|\[)?((\d+[a-z]?((-|,|(,)?(\s*)and)?(\s*)(\d+[a-z]?))?)((-|,|(,)?(\s*)and)?(\s*)(\d+[a-z]?)((-|,|(,)?(\s*)and)?(\s*)(\d+[a-z]?))?)*)(\)|\])?)", RegexOptions.IgnoreCase)).ToList())
                        {
                            string outContent = xNodeText.ToString();
                            List<string> listduplabel = new List<string>();
                            foreach (Match match in Regex.Matches(xNodeText.ToString(), string.Format(@"({0})", @"((\(|\[)?(\bSupplementa(ry|l)|\bsi|\bSupporting(\s*)Information)(\)|\])?(\s*)(Tab|Fig|Sch|Eq(n)?|Chart|Movie|Text|Sect)(\.)?(ion|le|ure|eme|uation)?(s)?(\s*)(\.)?(\s*)(\(|\[)?((\d+[a-z]?((-|,|(,)?(\s*)and)?(\s*)(\d+[a-z]?))?)((-|,|(,)?(\s*)and)?(\s*)(\d+[a-z]?)((-|,|(,)?(\s*)and)?(\s*)(\d+[a-z]?))?)*)(\)|\])?)"), RegexOptions.IgnoreCase))
                            {
                                if (!listduplabel.Contains(match.Value) && match != null && !string.IsNullOrEmpty(match.Value) && match.Success && Regex.IsMatch(match.Value, @"((\(|\[)?(\bSupplementa(ry|l)|\bsi|\bSupporting(\s*)Information)(\)|\])?(\s*)(Tab|Fig|Sch|Eq(n)?|Chart|Movie|Text|Sect)(\.)?(ion|le|ure|eme|uation)?(s)?(\s*)(\.)?(\s*)(\(|\[)?((\d+[a-z]?((-|,|(,)?(\s*)and)?(\s*)(\d+[a-z]?))?)((-|,|(,)?(\s*)and)?(\s*)(\d+[a-z]?)((-|,|(,)?(\s*)and)?(\s*)(\d+[a-z]?))?)*)(\)|\])?)", RegexOptions.IgnoreCase))
                                {
                                    string mainval = match.Value;
                                    XElement ParEle = new XElement("xref", new XAttribute("rid", siArr), mainval);
                                    XElement NewXmlItem = XElement.Parse(ParEle.ToString(), LoadOptions.PreserveWhitespace);
                                    string NodTex = NewXmlItem.ToString();
                                    NodTex = Regex.Replace(NodTex.ToString(), @"((\r)?\n)(\s*)(\t)?(\s*)", "");
                                    XElement newElement = XElement.Parse("<new>" + NodTex.ToString() + "</new>", LoadOptions.PreserveWhitespace);
                                    if (newElement != null) outContent = outContent.Replace(match.Value, NodTex);
                                    listduplabel.Add(match.Value);
                                }
                            }
                            XElement xnewElement = XElement.Parse("<new>" + outContent + "</new>");
                            //xnewElement = XElement.Parse(xnewElement.ToString(), LoadOptions.PreserveWhitespace);
                            xnewElement = XElement.Parse(Regex.Replace(xnewElement.ToString(), @"((\r)?\n)(\s*)(\t)?(\s*)", ""), LoadOptions.PreserveWhitespace);
                            if (xnewElement != null) xNodeText.ReplaceWith(xnewElement.Nodes());
                        }
                    }

                    foreach (XElement si in this._doc.XPathSelectElements("//body//p").Where(x => x != null && x.Value != null && !string.IsNullOrEmpty(x.Value) && Regex.IsMatch(x.Value, @"\b(Supplementary|Supporting)(\s*)Information(\s*)(\d+)\b")).ToList())
                    {
                        foreach (XNode xNodeText in si.DescendantNodes().Where(x => x != null && x.NodeType == XmlNodeType.Text && x.Parent != null && x.Parent.Name.LocalName != "xref" && Regex.IsMatch(x.ToString(), @"\b(Supplementary|Supporting)(\s*)Information(\s*)(\d+)\b")).ToList())
                        {
                            string outContent = xNodeText.ToString();
                            List<string> listduplabel = new List<string>();
                            foreach (Match match in Regex.Matches(xNodeText.ToString(), string.Format(@"({0})", @"\b(Supplementary|Supporting)(\s*)Information(\s*)(\d+)\b")))
                            {
                                if (!listduplabel.Contains(match.Value) && match != null && !string.IsNullOrEmpty(match.Value) && match.Success && Regex.IsMatch(match.Value, @"(Supplementary|Supporting)(\s*)Information(\s*)(\d+)"))
                                {
                                    string mainval = match.Value;
                                    XElement ParEle = new XElement("xref", new XAttribute("rid", siArr), mainval);
                                    XElement NewXmlItem = XElement.Parse(ParEle.ToString(), LoadOptions.PreserveWhitespace);
                                    string NodTex = NewXmlItem.ToString();
                                    XElement newElement = XElement.Parse("<new>" + NodTex.ToString() + "</new>", LoadOptions.PreserveWhitespace);
                                    if (newElement != null) outContent = outContent.Replace(match.Value, NodTex);
                                    listduplabel.Add(match.Value);
                                }
                            }
                            XElement xnewElement = XElement.Parse("<new>" + outContent + "</new>");
                            xnewElement = XElement.Parse(xnewElement.ToString(), LoadOptions.PreserveWhitespace);
                            if (xnewElement != null) xNodeText.ReplaceWith(xnewElement.Nodes());
                        }
                    }


                    foreach (XElement si in this._doc.XPathSelectElements("//body//p|//entry").Where(x => x != null && x.Value != null && !string.IsNullOrEmpty(x.Value) && Regex.IsMatch(x.Value, @"\b(SI(\d+)?)\b")).ToList())
                    {
                        foreach (XNode xNodeText in si.DescendantNodes().Where(x => x != null && x.NodeType == XmlNodeType.Text && x.Parent != null && x.Parent.Name.LocalName != "xref" && Regex.IsMatch(x.ToString(), @"\b(SI(\d+)?)\b")).ToList())
                        {
                            string outContent = xNodeText.ToString();
                            List<string> listduplabel = new List<string>();
                            foreach (Match match in Regex.Matches(xNodeText.ToString(), string.Format(@"({0})", @"\b(SI(\d+)?)\b")))
                            {
                                if (!listduplabel.Contains(match.Value) && match != null && !string.IsNullOrEmpty(match.Value) && match.Success && Regex.IsMatch(match.Value, @"(SI(\d+)?)"))
                                {
                                    string mainval = match.Value;
                                    XElement ParEle = new XElement("xref", new XAttribute("rid", siArr), mainval);
                                    XElement NewXmlItem = XElement.Parse(ParEle.ToString(), LoadOptions.PreserveWhitespace);
                                    string NodTex = NewXmlItem.ToString();
                                    NodTex = Regex.Replace(NodTex.ToString(), @"((\r)?\n)(\s*)(\t)?(\s*)", "");
                                    XElement newElement = XElement.Parse("<new>" + NodTex.ToString() + "</new>", LoadOptions.PreserveWhitespace);
                                    if (newElement != null) outContent = outContent.Replace(match.Value, NodTex);
                                    listduplabel.Add(match.Value);
                                }
                            }
                            XElement xnewElement = XElement.Parse("<new>" + outContent + "</new>");
                            //xnewElement = XElement.Parse(xnewElement.ToString(), LoadOptions.PreserveWhitespace);
                            xnewElement = XElement.Parse(Regex.Replace(xnewElement.ToString(), @"((\r)?\n)(\s*)(\t)?(\s*)", ""), LoadOptions.PreserveWhitespace);
                            if (xnewElement != null) xNodeText.ReplaceWith(xnewElement.Nodes());
                        }
                    }
                }

                Crosslinking clbmnotes = new Crosslinking(this._doc, this._lang, LinkableObjectType.BMNotes, ref this._pathInfo);
                clbmnotes.GetLinkableObject();
                clbmnotes.CrossReferObjects();
                this.ElementClean("//link-bmnotes", false);

                foreach (XElement xele in this._doc.XPathSelectElements("//p|//entry").Where(x => x.Value.Any() && x.Value != null && Regex.IsMatch(x.ToString(), @"(\<xref rid=""notes(\d+)""\>)([^<>]+?)(\<\/xref\>)((\s*)((,)?(\s*)(and|in)|-|\u2013|\u002D|\,|\;)?(\s*)(\(|\[))(\<xref rid=""notes\2""\>)([^<>]+?)(\<\/xref\>)(\)|\])", RegexOptions.IgnoreCase)).ToList())
                {
                    String Lastbolxele = xele.ToString();
                    Lastbolxele = Regex.Replace(Lastbolxele, @"(\<xref rid=""notes(\d+)""\>)([^<>]+?)(\<\/xref\>)((\s*)((,)?(\s*)(and|in)|-|\u2013|\u002D|\,|\;)?(\s*)(\(|\[))(\<xref rid=""notes\2""\>)([^<>]+?)(\<\/xref\>)(\)|\])", "$1$3$5$14$16$4");
                    XElement NewXmlItem = XElement.Parse(Lastbolxele, LoadOptions.PreserveWhitespace);
                    xele.Value = string.Empty;
                    xele.Add(NewXmlItem.Nodes());
                }
                foreach (XElement xele in this._doc.XPathSelectElements("//p|//entry").Where(x => x.Value.Any() && x.Value != null && Regex.IsMatch(x.ToString(), @"(\<xref rid=""notes(\d+)""\>)([^<>]+?)(\<\/xref\>)((\s*)((,)?(\s*)(and|in)|-|\u2013|\u002D|\,|\;)?(\s*))(\<xref rid=""notes\2""\>)([^<>]+?)(\<\/xref\>)", RegexOptions.IgnoreCase)).ToList())
                {
                    String Lastbolxele = xele.ToString();
                    Lastbolxele = Regex.Replace(Lastbolxele, @"(\<xref rid=""notes(\d+)""\>)([^<>]+?)(\<\/xref\>)((\s*)((,)?(\s*)(and|in)|-|\u2013|\u002D|\,|\;)?(\s*))(\<xref rid=""notes\2""\>)([^<>]+?)(\<\/xref\>)", "$1$3$5$13$4");
                    XElement NewXmlItem = XElement.Parse(Lastbolxele, LoadOptions.PreserveWhitespace);
                    xele.Value = string.Empty;
                    xele.Add(NewXmlItem.Nodes());
                }
                foreach (XElement xele in this._doc.XPathSelectElements("//p|//entry").Where(x => x.Value.Any() && x.Value != null && Regex.IsMatch(x.ToString(), @"(\<xref rid=""notes(\d+)""\>)([^<>]+?)(\<\/xref\>)((\s*)((-|\,|\;|(,)?(\s*)(and|in)|\u2014|\u2013|\u2012|\u002D)?(\s*)((s\d+|[a-z])\b|(\(|\[)(s\d+|[a-z])(\)|\])))((-|\,|\;|(,)?(\s*)(and|in)|\u2014|\u2013|\u2012|\u002D)?(\s*)((\(|\[)(s\d+|[a-z])(\)|\])|(s\d+|[a-z])\b))?)", RegexOptions.IgnoreCase)).ToList())
                {
                    String Lastbolxele = xele.ToString();
                    Lastbolxele = Regex.Replace(Lastbolxele, @"(\<xref rid=""notes(\d+)""\>)([^<>]+?)(\<\/xref\>)((\s*)((-|\,|\;|(,)?(\s*)(and|in)|\u2014|\u2013|\u2012|\u002D)?(\s*)((s\d+|[a-z])\b|(\(|\[)(s\d+|[a-z])(\)|\])))((-|\,|\;|(,)?(\s*)(and|in)|\u2014|\u2013|\u2012|\u002D)?(\s*)((\(|\[)(s\d+|[a-z])(\)|\])|(s\d+|[a-z])\b))?)", "$1$3$5$4", RegexOptions.IgnoreCase);
                    XElement NewXmlItem = XElement.Parse(Lastbolxele, LoadOptions.PreserveWhitespace);
                    xele.Value = string.Empty;
                    xele.Add(NewXmlItem.Nodes());
                }
                foreach (XElement xele in this._doc.XPathSelectElements("//p|//entry").Where(x => x.Value.Any() && x.Value != null && Regex.IsMatch(x.ToString(), @"(\<xref rid=""notes(\d+)""\>)([^<>]+?)(\<\/xref\>)((\s*)((,)?(\s*)(and|in)|-|\u2013|\u002D|\,|\;)?(\s*))(\<xref rid=""notes\2""\>)([^<>]+?)(\<\/xref\>)", RegexOptions.IgnoreCase)).ToList())
                {
                    String Lastbolxele = xele.ToString();
                    Lastbolxele = Regex.Replace(Lastbolxele, @"(\<xref rid=""notes(\d+)""\>)([^<>]+?)(\<\/xref\>)((\s*)((,)?(\s*)(and|in)|-|\u2013|\u002D|\,|\;)?(\s*))(\<xref rid=""notes\2""\>)([^<>]+?)(\<\/xref\>)", "$1$3$5$13$4");
                    XElement NewXmlItem = XElement.Parse(Lastbolxele, LoadOptions.PreserveWhitespace);
                    xele.Value = string.Empty;
                    xele.Add(NewXmlItem.Nodes());
                }
                foreach (XElement xele in this._doc.XPathSelectElements("//p|//entry").Where(x => x.Value.Any() && x.Value != null && Regex.IsMatch(x.ToString(), @"(\<xref rid=""notes(\d+)""\>)([^<>]+?)(\<\/xref\>)((\s*)((-|\,|\;|(,)?(\s*)(and|in)|\u2014|\u2013|\u2012|\u002D)?(\s*)((s\d+|[a-z])\b|(\(|\[)(s\d+|[a-z])(\)|\])))((-|\,|\;|(,)?(\s*)(and|in)|\u2014|\u2013|\u2012|\u002D)?(\s*)((\(|\[)(s\d+|[a-z])(\)|\])|(s\d+|[a-z])\b))?)", RegexOptions.IgnoreCase)).ToList())
                {
                    String Lastbolxele = xele.ToString();
                    Lastbolxele = Regex.Replace(Lastbolxele, @"(\<xref rid=""notes(\d+)""\>)([^<>]+?)(\<\/xref\>)((\s*)((-|\,|\;|(,)?(\s*)(and|in)|\u2014|\u2013|\u2012|\u002D)?(\s*)((s\d+|[a-z])\b|(\(|\[)(s\d+|[a-z])(\)|\])))((-|\,|\;|(,)?(\s*)(and|in)|\u2014|\u2013|\u2012|\u002D)?(\s*)((\(|\[)(s\d+|[a-z])(\)|\])|(s\d+|[a-z])\b))?)", "$1$3$5$4", RegexOptions.IgnoreCase);
                    XElement NewXmlItem = XElement.Parse(Lastbolxele, LoadOptions.PreserveWhitespace);
                    xele.Value = string.Empty;
                    xele.Add(NewXmlItem.Nodes());
                }
                foreach (XElement xele in this._doc.XPathSelectElements("//p|//entry").Where(x => x.Value.Any() && x.Value != null && Regex.IsMatch(x.ToString(), @"(\<xref rid=""notes(\d+)""\>)([^<>]+?)(\<\/xref\>)((\s*)(-|\,|\;|(,)?(\s*)(and|in)|\u2014|\u2013|\u2012|\u002D)(\s*)((\<b\>)(s\d+|[a-z])(\<\/b\>)|(s\d+|[a-z])\b|(\<b\>)(\(|\[)(\<\/b\>)(s\d+|[a-z])(\<b\>)(\)|\])(\<\/b\>)|(\<b\>)(\(|\[)(s\d+|[a-z])(\)|\])(\<\/b\>)|(\(|\[)(\<b\>)(s\d+|[a-z])(\<\/b\>)(\)|\]))((-|\,|\;|(,)?(\s*)(and|in)|\u2014|\u2013|\u2012|\u002D)?(\s*)((\<b\>)(s\d+|[a-z])(\<\/b\>)|(s\d+|[a-z])\b|(\<b\>)(\(|\[)(\<\/b\>)(s\d+|[a-z])(\<b\>)(\)|\])(\<\/b\>)|(\<b\>)(\(|\[)(s\d+|[a-z])(\)|\])(\<\/b\>)|(\(|\[)(\<b\>)(s\d+|[a-z])(\<\/b\>)(\)|\])))?)", RegexOptions.IgnoreCase)).ToList())
                {
                    String Lastbolxele = xele.ToString();//error
                    Lastbolxele = Regex.Replace(Lastbolxele, @"(\<xref rid=""notes(\d+)""\>)([^<>]+?)(\<\/xref\>)((\s*)(-|\,|\;|(,)?(\s*)(and|in)|\u2014|\u2013|\u2012|\u002D)(\s*)((\<b\>)(s\d+|[a-z])(\<\/b\>)|(s\d+|[a-z])\b|(\<b\>)(\(|\[)(\<\/b\>)(s\d+|[a-z])(\<b\>)(\)|\])(\<\/b\>)|(\<b\>)(\(|\[)(s\d+|[a-z])(\)|\])(\<\/b\>)|(\(|\[)(\<b\>)(s\d+|[a-z])(\<\/b\>)(\)|\]))((-|\,|\;|(,)?(\s*)(and|in)|\u2014|\u2013|\u2012|\u002D)?(\s*)((\<b\>)(s\d+|[a-z])(\<\/b\>)|(s\d+|[a-z])\b|(\<b\>)(\(|\[)(\<\/b\>)(s\d+|[a-z])(\<b\>)(\)|\])(\<\/b\>)|(\<b\>)(\(|\[)(s\d+|[a-z])(\)|\])(\<\/b\>)|(\(|\[)(\<b\>)(s\d+|[a-z])(\<\/b\>)(\)|\])))?)", "$1$3$5$4", RegexOptions.IgnoreCase);
                    XElement NewXmlItem = XElement.Parse(Lastbolxele, LoadOptions.PreserveWhitespace);
                    xele.Value = string.Empty;
                    xele.Add(NewXmlItem.Nodes());
                }

                //Karups 06032025 Section Citation

                Crosslinking clsecttitl = new Crosslinking(this._doc, this._lang, LinkableObjectType.SectionNumbered, ref this._pathInfo);
                clsecttitl.GetLinkableObject();
                clsecttitl.CrossReferObjects();

                foreach (var linkFloat in this._doc.XPathSelectElements("//link-sec").ToList())
                {
                    XElement xref = linkFloat.Element("xref");
                    XNode prefixNode = linkFloat.Nodes().FirstOrDefault(n => n is XText && !string.IsNullOrWhiteSpace(((XText)n).Value));
                    if (xref != null && prefixNode is XText textNode)
                    {
                        string prefix = textNode.Value;
                        string number = xref.Value;
                        xref.Value = $"{prefix}{number}";
                        textNode.Remove();
                    }
                }

                this.ElementClean("//link-sec", false);

                ////Figure Citation
                Crosslinking cl = new Crosslinking(this._doc, this._lang, LinkableObjectType.Floats, ref this._pathInfo);
                cl.GetLinkableObject();
                cl.CrossReferObjects();

                foreach (var linkFloat in this._doc.XPathSelectElements("//link-float").ToList())
                {
                    XElement xref = linkFloat.Element("xref");
                    XNode prefixNode = linkFloat.Nodes().FirstOrDefault(n => n is XText && !string.IsNullOrWhiteSpace(((XText)n).Value));
                    if (xref != null && prefixNode is XText textNode)
                    {
                        string prefix = textNode.Value;
                        string number = xref.Value;
                        xref.Value = $"{prefix}{number}";
                        textNode.Remove();
                    }
                }

                //foreach (XElement xLinkfloat in this._doc.XPathSelectElements("//xref[@rid and parent::link-float]").ToList())
                //{
                //    if (xLinkfloat.Parent?.Attribute("rid")?.Value != xLinkfloat.Attribute("rid").Value)
                //    {
                //        if (xLinkfloat.Parent.Attribute("rid") == null)
                //        {
                //            xLinkfloat.Parent.Add(xLinkfloat.Attribute("rid"));
                //        }
                //    }
                //}
                //this.ElementRename("//link-float", new XElement("xref"));

                foreach (XElement inlinexele in this._doc.XPathSelectElements("//disp-formula/ACPMML/inline-formula").ToList())//nivetha
                {
                    this.ElementClean("//inline-formula", false);
                }

                foreach (XElement eletab in this._doc.XPathSelectElements("//table-wrap-foot/fn").ToList())//karups
                {
                    XElement tabp = new XElement("p", eletab.Nodes());
                    eletab.Nodes().Remove();
                    XElement labp = null;
                    if (tabp.Elements("sup").Any() && !string.IsNullOrEmpty(tabp.ToString()) && Regex.IsMatch(tabp.ToString(), @"(<p>(\\r\\n)?\s*<sup>)"))
                    {
                        labp = new XElement("label", tabp.Elements("sup").FirstOrDefault().Value);
                        tabp.Elements("sup").FirstOrDefault().Remove();
                    }
                    else if (tabp.Elements("label").Any() && !string.IsNullOrEmpty(tabp.ToString()) && Regex.IsMatch(tabp.ToString(), @"(<p>(\\r\\n)?\s*<label>)"))
                    {
                        labp = tabp.Elements("label").FirstOrDefault();
                        tabp.Elements("label").FirstOrDefault().Remove();
                    }
                    else
                    {
                        if (tabp.Nodes().Count() > 0)
                        {
                            foreach (XNode xTar in tabp.Nodes().Where(x => x.NodeType == XmlNodeType.Text && Regex.IsMatch(x.ToString(), @"^([\(\[]*([\u002A\u002B\u2020\u2021\u00A7\u00B6\u2551\u0023\u2225\u0024/*\d]+)[\)\]\.,\s]*)")))
                            {
                                string tarval = xTar.ToString();
                                var MainReg = new Regex(@"^([\(\[]*([\u002A\u002B\u2020\u2021\u00A7\u00B6\u2551\u0023\u2225\u0024/*\d]+)[\)\]\.,\s]*)", RegexOptions.IgnoreCase);
                                var figval = MainReg.Match(xTar.ToString()).Value;
                                var labelfig = MainReg.Replace(figval, match => GetModifiedMatch(match, "Label", this._doc));
                                tarval = tarval.Replace(figval, "");
                                XText newXTar = new XText(tarval);
                                labp = XElement.Parse(labelfig);
                                //tabp.AddBeforeSelf(NewXmlItem);
                                xTar.ReplaceWith(newXTar);
                            }
                        }
                    }
                    eletab.Add(tabp);
                    if (labp != null) { eletab.AddFirst(labp); }
                }
                foreach (XElement eletab in this._doc.XPathSelectElements("//scheme//fn/p | //fig//fn/p").ToList())//karups
                {
                    XElement labp = null;
                    if (eletab.Elements("sup").Any() && !string.IsNullOrEmpty(eletab.ToString()) && Regex.IsMatch(eletab.ToString(), @"(<p>(\\r\\n)?\s*<sup>)"))
                    {
                        labp = new XElement("label", eletab.Elements("sup").FirstOrDefault().Value);
                        eletab.Elements("sup").FirstOrDefault().Remove();
                        eletab.Parent.AddFirst(labp);
                    }
                    else if (eletab.Elements("label").Any() && !string.IsNullOrEmpty(eletab.ToString()) && Regex.IsMatch(eletab.ToString(), @"(<p>(\\r\\n)?\s*<label>)"))
                    {
                        labp = eletab.Elements("label").FirstOrDefault();
                        eletab.Elements("label").FirstOrDefault().Remove();
                        eletab.Parent.AddFirst(labp);
                    }
                }

                this.TableFootNoteCrossLink(ref this._doc);
                this.SchemeFigFootNoteCrossLink(ref this._doc);

                XElement Erratumarticle = this._doc.XPathSelectElements("//p[@class='Erratum_Para']").FirstOrDefault();
                XElement permisstag = this._doc.XPathSelectElements("//permissions").FirstOrDefault();

                if(Erratumarticle!=null && permisstag!=null)
                {
                    XElement RelatArt = new XElement("related-article");
                    RelatArt.Add(new XAttribute("related-article-type", "corrected-article"),new XAttribute("ext-link-type", "doi"));
                    if(Erratumarticle.Descendants("uri").Any())
                    {
                        string urlval = Erratumarticle.Descendants("uri").FirstOrDefault().Value.Trim();
                        urlval = Regex.Replace(urlval, @"^https\:\/\/pubs\.acs\.org\/doi\/", "", RegexOptions.IgnoreCase);
                        RelatArt.Add(new XAttribute("elocation-id", urlval));
                        Erratumarticle.Descendants("uri").FirstOrDefault().Remove();
                    }
                    RelatArt.Add(Erratumarticle.Nodes());
                    permisstag.AddAfterSelf(RelatArt);
                    Erratumarticle.Remove();
                }


                foreach (XElement xEle in this._doc.XPathSelectElements("//footnoteref").ToList())
                {
                    XElement xfn = this._doc.XPathSelectElements("//fn-group/fn[@id]/label").Where(x => x.Value.ToLower() == xEle.Value.ToLower()).FirstOrDefault();
                    if (xfn != null && xEle.Attribute("rid") == null)
                    {
                        XElement xXref = new XElement("xref", new XAttribute("rid", xfn.Parent.Attribute("id").Value));
                        xEle.ReplaceWith(xXref);
                    }
                    else if (xfn != null && xEle.Attribute("rid") != null)
                    {
                        xEle.Attribute("rid").Value = xfn.Parent.Attribute("id").Value;
                    }
                }
                //rename unknown
                ElementClean("//ACPMML", false);
                this.CleanEmptyElement("//Text2MathML");

                foreach (XElement InlineDisp in this._doc.XPathSelectElements("//disp-formula|//inline-formula").ToList())
                {
                    XElement IDGrap = new XElement("graphic", new XAttribute(_xlink + "href", ""), new XAttribute("position", "float"));
                    InlineDisp.AddFirst(IDGrap);
                }
                bool webtocgraphiccond = false;
                string samplemsc = APIValidation.JATS14MSCTYPE();
                if(!string.IsNullOrEmpty(samplemsc))
                {
                    samplemsc = Regex.Replace(Regex.Replace(samplemsc, "&", "&amp;"), "&amp;amp;", "&amp;");
                    XElement MyFindEl = XElement.Parse(samplemsc);
                    if (MyFindEl != null)
                    {
                        bool tocgraphic = false;
                        bool webtocgraphic = false;
                        bool abstractgraphic = false;
                        bool tocWebGrap = false;
                        string jrl_title = this._doc.XPathSelectElements("//article/front/journal-meta/journal-title-group/journal-title").FirstOrDefault().Value;
                        string jrl_id = this._doc.XPathSelectElements("//article/front/journal-meta/journal-id[@journal-id-type='publisher-id']").FirstOrDefault().Value;
                        string Art_title = this._doc.XPathSelectElements("//article/front/article-meta/article-categories/subj-group[@subj-group-type='document-type-name']").FirstOrDefault().Value;
                        foreach (XElement CElem in MyFindEl.Descendants("journal").Where(x => x.Attributes().Any() && x.Attributes("title").Any() && x.Attributes("type").Any() && x.Attribute("title").Value.Any() && x.Attribute("type").Value.Any() && x.Attribute("title").Value.Trim().ToLower() == jrl_title.Trim().ToLower() && x.Attribute("type").Value.Trim().ToLower() == jrl_id.Trim().ToLower()))
                        {
                            foreach (XElement AElem in CElem.Descendants("article").Where(x => x.Attributes().Any() && x.Attributes("title").Any() && x.Attribute("title").Value.Any() && x.Attribute("title").Value.Trim().ToLower() == Art_title.Trim().ToLower()))
                            {
                                if (AElem.Attributes("toc-graphic").Any() && AElem.Attribute("toc-graphic").Value.Any() && AElem.Attribute("toc-graphic").Value != null && !string.IsNullOrEmpty(AElem.Attribute("toc-graphic").Value) && AElem.Attribute("toc-graphic").Value.Trim().ToLower() == "y")
                                {
                                    tocgraphic = true;
                                }
                                if (AElem.Attributes("webtoc-graphic").Any() && AElem.Attribute("webtoc-graphic").Value.Any() && AElem.Attribute("webtoc-graphic").Value != null && !string.IsNullOrEmpty(AElem.Attribute("webtoc-graphic").Value) && AElem.Attribute("webtoc-graphic").Value.Trim().ToLower() == "y")
                                {
                                    webtocgraphic = true;
                                }
                                if (AElem.Attributes("abstract-graphic").Any() && AElem.Attribute("abstract-graphic").Value.Any() && AElem.Attribute("abstract-graphic").Value != null && !string.IsNullOrEmpty(AElem.Attribute("abstract-graphic").Value) && AElem.Attribute("abstract-graphic").Value.Trim().ToLower() == "y")
                                {
                                    abstractgraphic = true;
                                }
                            }
                        }

                        int Grapnum = 0;
                        XElement GrapAbst = new XElement("abstract", new XAttribute("abstract-type", "graphical"));
                        XElement GraptocAbst = new XElement("abstract", new XAttribute("abstract-type", "graphical"), new XAttribute("specific-use", "toc-graphic"));
                        XElement GrapFigAbst = new XElement("fig", new XAttribute("fig-type", "figure"), new XAttribute("position", "float"), new XAttribute("orientation", "portrait"));
                        XElement GrapFigTocAbst = new XElement("fig", new XAttribute("fig-type", "figure"), new XAttribute("position", "float"), new XAttribute("orientation", "portrait"));
                        XElement Graptocgraph = new XElement("graphic", new XAttribute("position", "float"), new XAttribute(this._xlink + "href", ""), new XAttribute(this._xlink + "type", "simple"), new XAttribute("orientation", "portrait"));
                        XElement GrapWebtocgraph = new XElement("graphic", new XAttribute("position", "float"), new XAttribute("specific-use", "not-for-print"), new XAttribute(this._xlink + "href", ""), new XAttribute(this._xlink + "type", "simple"), new XAttribute("orientation", "portrait"));


                        XElement abs = this._doc.XPathSelectElement("//abstract");
                        XElement tocabs = this._doc.XPathSelectElement("//abstract[@specific-use='toc-graphic']");
                        XElement Grapabs = this._doc.XPathSelectElement("//abstract[@abstract-type='graphical'and not(@specific-use)]");

                        if (tocgraphic && !webtocgraphic)
                        {
                            //GrapFigTocAbst.Add(Graptocgraph);
                            GraptocAbst.Add(Graptocgraph);
                            tocWebGrap = true;
                            if (abs != null && tocabs == null)
                            {
                                abs.AddAfterSelf(GraptocAbst);
                            }
                            else if (abs == null)
                            {
                                XElement abx = this._doc.XPathSelectElement("//permissions");
                                if (abx != null && tocabs == null)
                                {
                                    abx.AddAfterSelf(GraptocAbst);
                                }
                            }
                        }

                        if (tocgraphic && webtocgraphic)
                        {
                            //GrapFigTocAbst.Add(Graptocgraph);
                            GraptocAbst.Add(Graptocgraph);
                            tocWebGrap = true;
                            if (abs != null && tocabs == null)
                            {
                                abs.AddAfterSelf(GraptocAbst);
                            }
                            else if (abs == null)
                            {
                                XElement abx = this._doc.XPathSelectElement("//permissions");
                                if (abx != null && tocabs == null)
                                {
                                    abx.AddAfterSelf(GraptocAbst);
                                }
                            }
                        }

                        if (!tocgraphic && webtocgraphic)
                        {
                            //GrapFigTocAbst.Add(GrapWebtocgraph);
                            GraptocAbst.Add(GrapWebtocgraph);
                            tocWebGrap = true;
                            webtocgraphiccond = true;
                            if (abs != null && tocabs == null)
                            {
                                abs.AddAfterSelf(GraptocAbst);
                            }
                            else if (abs == null)
                            {
                                XElement abx = this._doc.XPathSelectElement("//permissions");
                                if (abx != null && tocabs == null)
                                {
                                    abx.AddAfterSelf(GraptocAbst);
                                }
                            }
                        }

                        if (abstractgraphic && !tocWebGrap)
                        {
                            GrapFigAbst.Add(Graptocgraph);
                            GrapAbst.Add(GrapFigAbst);
                            if (abs != null && Grapabs == null && tocabs == null)
                            {
                                abs.AddAfterSelf(GrapAbst);
                            }
                            else if (abs == null)
                            {
                                XElement abx = this._doc.XPathSelectElement("//permissions");
                                if (abx != null && Grapabs == null && tocabs == null)
                                {
                                    abx.AddAfterSelf(GrapAbst);
                                }
                            }
                        }
                    }
                }

                this.ExcludeText("//xref", new Regex(@"^((\s*)(see|(\(|\[))(\s*))", RegexOptions.IgnoreCase), false);

                AttributeRemove("//node()[@aid]", "aid");
                ElementRename("//p[@class='Unknown']", new XElement("Unknown"));
                ElementRename("//street-address", new XElement("addr-line"));
                ElementRename("//state-csu", new XElement("state"));
                AttributeRemove("//node()[@class]", "class");
                AttributeRemove("//node()[@valign]", "valign");
                ElementClean("//entry/p", false);
                ElementClean("//entry//color", false);
                ElementClean("//entry//font", false);
                ElementClean("//entry//shading", false);
                ElementClean("//bookmark", false);
                ElementClean("//bookmark-end", false);
                ElementClean("//bookmark-start", false);
                ElementRename("//b", new XElement("bold"));
                ElementRename("//i", new XElement("italic"));
                ElementRename("//table-wrap/caption/p", new XElement("title"));
                ElementRename("//boxed-text/caption/p", new XElement("title"));
                ElementClean("//table/tgroup/thead/row/entry/bold/italic/font | //table/tgroup/thead/row/entry/italic/sub/font | //table/tgroup/thead/row/entry/bold/sub/font  | //table/tgroup/thead/row/entry/sub/font | //table/tgroup/thead/row/entry/bold/font |//table/tgroup/thead/row/entry/italic/font|//table/tgroup/thead/row/entry/bold/sup/font/color|//table/tgroup/thead/row/entry/bold/sup/font|/table/tgroup/thead/row/entry/font", false);
                ElementClean("//table/tgroup/tbody/row/entry/bold/italic/font | //table/tgroup/tbody/row/entry/italic/sub/font | //table/tgroup/tbody/row/entry/bold/sub/font | //table/tgroup/tbody/row/entry/sub/font | //table/tgroup/tbody/row/entry/bold/font |//table/tgroup/tbody/row/entry/italic/font|//table/tgroup/tbody/row/entry/font", false);//tbody
                ElementClean("//table/tgroup/thead/row/entry/bold/italic/color |//table/tgroup/thead/row/entry/color | //table/tgroup/thead/row/entry/italic/sub/color | //table/tgroup/thead/row/entry/bold/sub/color  | //table/tgroup/thead/row/entry/sub/color | //table/tgroup/thead/row/entry/bold/color |//table/tgroup/thead/row/entry/italic/color|//table/tgroup/tbody/row/entry/bold/sup/font/color|//table/tgroup/tbody/row/entry/bold/sup/font", false);
                ElementClean("//table/tgroup/tbody/row/entry/bold/italic/color |//table/tgroup/tbody/row/entry/color| //table/tgroup/tbody/row/entry/italic/sub/color | //table/tgroup/tbody/row/entry/bold/sub/color | //table/tgroup/tbody/row/entry/sub/color | //table/tgroup/tbody/row/entry/bold/color |//table/tgroup/tbody/row/entry/italic/color", false);//tbody
                ElementClean("//label/bold", false);
                ElementClean("//article-title//bold", false);
                jats14updatefighref(_doc, mscnoname);
                this.CleanEmptyElement("//abstract");
                this.CleanEmptyElement("//Unknown", true);
                this.CleanEmptyElement("//p", true);
                this.CleanEmptyElement("//kwd-group");
                this.CleanEmptyElement("//url");
                this.CleanEmptyElement("//UnStructureRef");
                this.CleanEmptyElement("//UnStructureGroupRef");
                this.CleanEmptyElement("//floats-group");
                this.CleanEmptyElement("//namename");
                this.ElementCoverBelow("//disp-formula", new XElement("alternatives"));
                this.ElementCoverBelow("//inline-formula", new XElement("alternatives"));

                foreach (XElement AbsGrap in this._doc.XPathSelectElements("//abstract/graphic").ToList())
                {
                    if (webtocgraphiccond && !AbsGrap.Attributes("specific-use").Any())
                    {
                        AbsGrap.Add(new XAttribute("specific-use", "not-for-print"));
                    }
                    XElement GrapFigAbst = new XElement("fig", new XAttribute("fig-type", "figure"), new XAttribute("position", "float"), new XAttribute("orientation", "portrait"));
                    GrapFigAbst.Add(AbsGrap);
                    AbsGrap.Parent.Add(GrapFigAbst);
                    AbsGrap.Remove();
                }

                do//karups
                {
                    int xcount = 0;
                    xcount += this.CleanElementIfOnlyChild("//thead//entry//bold");
                    if (xcount == 0) break;
                }
                while (true);
                this.AttributeRemove("//table[@frame]", "frame");

                //foreach (XElement xLinkfloat in this._doc.XPathSelectElements("//xref[@rid and parent::link-float]").ToList())
                //{
                //    if (xLinkfloat.Parent?.Attribute("rid")?.Value != xLinkfloat.Attribute("rid").Value)
                //    {
                //        if (xLinkfloat.Parent.Attribute("rid") == null)
                //        {
                //            xLinkfloat.Parent.Add(xLinkfloat.Attribute("rid"));
                //        }
                //    }
                //}

                //this.ElementRename("//link-float", new XElement("xref"));

                foreach (XElement GrapTab in this._doc.XPathSelectElements("//table-wrap").ToList())
                {
                    if (GrapTab.Descendants("table").Count() == 0 && GrapTab.Descendants("graphic").Count() > 0)
                    {
                        XElement NTCaption = GrapTab.Descendants("caption").FirstOrDefault();
                        XElement NTab = new XElement("table");
                        XElement NTgroup = new XElement("tgroup", new XAttribute("cols", "1"));
                        XElement NTcol = new XElement("colspec", new XAttribute("colname", "col1"));
                        XElement NTbody = new XElement("tbody");
                        XElement NTrow = new XElement("row");
                        XElement NTentry = new XElement("entry");
                        foreach (XElement Grapentry in GrapTab.Descendants("graphic").ToList())
                        {
                            NTentry.Add(Grapentry);
                            Grapentry.Remove();
                        }
                        NTrow.Add(NTentry);
                        NTbody.Add(NTrow);
                        NTgroup.Add(NTcol);
                        NTgroup.Add(NTbody);
                        NTab.Add(NTgroup);
                        NTCaption.AddAfterSelf(NTab);
                    }
                }


                foreach (XElement xEle in this._doc.XPathSelectElements("//link-float").ToList())
                {
                    xEle.AddBeforeSelf(xEle.Nodes());
                    xEle.Remove();
                }

                foreach (XElement xEle in this._doc.XPathSelectElements("//p/title").ToList())
                {
                    xEle.Parent.AddBeforeSelf(xEle);
                    xEle.Remove();
                }

                foreach (XNode xNod in this._doc.XPathSelectElements("//p").Select(x => x.DescendantNodes().FirstOrDefault()).Where(x => x != null && x.NodeType == XmlNodeType.Text && Regex.IsMatch(x.ToString(), @"^\s*(\.)\s*")).ToList())
                {
                    xNod.ReplaceWith(xNod.ToString().TrimStart(' ').TrimStart('.').TrimStart(' '));
                }
                //def-item

                foreach (XElement xdef in this._doc.XPathSelectElements("//def-item/def").ToList())
                {
                    if (string.IsNullOrEmpty(xdef.Value))
                    {
                        XElement Term = xdef.Parent.Descendants("term").FirstOrDefault();
                        if (Term != null && !string.IsNullOrEmpty(Term.Value))
                        {
                            string termval = Regex.Replace(Term.ToString(), @"\<(\/)?term\>", "", RegexOptions.IgnoreCase);
                            int firstSpaceIndex = termval.IndexOf(' ');
                            string output1 = termval.Substring(0, firstSpaceIndex);
                            string output2 = termval.Substring(firstSpaceIndex + 1);
                            output2 = Regex.Replace(output2, @"^(\s*)(\:|\;|\-)?(\s*)", "");
                            if (!string.IsNullOrEmpty(output1) && !string.IsNullOrEmpty(output2))
                            {
                                try
                                {
                                    XElement xval1 = XElement.Parse("<new>" + output1 + "</new>");
                                    XElement xval2 = XElement.Parse("<new>" + output2 + "</new>");
                                    XElement dumpara = new XElement("p");
                                    if (xval1.Value != null && xval2.Value != null)
                                    {
                                        Term.Value = string.Empty;
                                        Term.Value = output1;
                                        dumpara.Value = output2;
                                        xdef.Add(dumpara);
                                    }
                                }
                                catch { }
                            }
                        }
                    }
                }


                this.CleanElementIfOnlyChild("//p/bold");
                this.CleanElementIfOnlyChild("//title/bold");
                this.CleanElementIfOnlyChild("//caption/p/bold");

                ElementRename("//mixed-citation//book-title", new XElement("source"));
                ElementRename("//mixed-citation//editor", new XElement("string-name"));
                ElementRename("//mixed-citation//author", new XElement("string-name"));
                ElementRename("//mixed-citation//name", new XElement("string-name"));
                ElementRename("//mixed-citation/eLocator", new XElement("elocation-id"));
                ElementRename("//mixed-citation/elocator", new XElement("elocation-id"));
                ElementRename("//mixed-citation/addition-author", new XElement("etal"));
                ElementRename("//ref-list/ref/mixed-citation/other-title", new XElement("source"));
                ElementRename("//ref-list/ref/mixed-citation/bookSeriesTitle", new XElement("source"));
                ElementRename("//ref-list/ref/mixed-citation/url", new XElement("uri"));

                ////////////////////xxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxx

                //this.MandatoryElemntInJornalRef();
                //this.ElementRename("//mixed-citation[@publication-type='journal']", new XElement("element-citation"), mappingAttributes: new Dictionary<XName, XName>() { { "id", "id" } });
                //if (WordtoXmlconversion.MainConversion.references.isContainsGroupRef)
                //{
                //this.ElementRename("//mixed-citation[@publication-type='journal']", new XElement("element-citation"), mappingAttributes: new Dictionary<XName, XName>() { { "id", "id" } });
                //}
                this.AttributeUpdate("//mixed-citation[@publication-type='other_journal']", "publication-type", "journal");
                this.AttributeUpdate("//mixed-citation[@publication-type='other']", "publication-type", "journal");
                this.ElementClean("//element-citation/person-group");
                this.AttributeUpdate("//person-group[@person-group-type='author']", "person-group-type", "allauthors");
                this.MoveUp("//person-group[@person-group-type='allauthors']/etal", "person-group", MoveType.After);//124524
                this.ElementCleanText("//element-citation|//element-citation/name", new Regex(@"^[\s\.,:;\-\u2013()\u2212]+$"));
                this.ElementCleanText("//element-citation|//element-citation/name", new Regex(@"^[)]?[,;:]?[ ]?(and|&|p(p)?(.)?)[ ]?$", RegexOptions.IgnoreCase));
                this.OrderElement("//element-citation", new List<XName> { "label", "name", "etal", "article-title", "source", "year", "volume", "issue", "fpage", "lpage", "elocation-id", "uri", "note", "doi", "pub-id", "issn" });

                foreach (XElement element in this._doc.XPathSelectElements("//mixed-citation/pub-id", this._nsm).Where(x => x.Value.Any() && Regex.IsMatch(x.Value, @"^(doi(\.|\:|\;|\,)?(\s*))?((http(s)?\:\/\/((www\.)?(dx\.)?(doi\.)?org(\/|\:))?)?(http(s)?\:\/\/)?((www\.)?(dx\.)?(doi\.)?org(\/)?)?|doi)((\.|\:|\;|\,)?(\s*)(doi(\.|\:|\;|\,)?\s*)?)", RegexOptions.IgnoreCase)))
                {
                    if (element != null && Regex.IsMatch(element.Value, @"^(doi(\.|\:|\;|\,)?(\s*))?((http(s)?\:\/\/((www\.)?(dx\.)?(doi\.)?org(\/|\:))?)?(http(s)?\:\/\/)?((www\.)?(dx\.)?(doi\.)?org(\/)?)?|doi)((\.|\:|\;|\,)?(\s*)(doi(\.|\:|\;|\,)?\s*)?)", RegexOptions.IgnoreCase))
                    {
                        element.Value = Regex.Replace(element.Value, @"^(doi(\.|\:|\;|\,)?(\s*))?((http(s)?\:\/\/((www\.)?(dx\.)?(doi\.)?org(\/|\:))?)?(http(s)?\:\/\/)?((www\.)?(dx\.)?(doi\.)?org(\/)?)?|doi)((\.|\:|\;|\,)?(\s*)(doi(\.|\:|\;|\,)?\s*)?)", string.Empty, RegexOptions.IgnoreCase);
                    }
                }

                foreach (XElement element in this._doc.XPathSelectElements("//mixed-citation/uri", this._nsm).Where(x => x.Value.Any() && Regex.IsMatch(x.Value, @"^(doi(\.|\:|\;|\,)?(\s*))?(10\.[0-9]{4,}/)", RegexOptions.IgnoreCase)))
                {
                    element.Name = "doi";
                    if (element != null && Regex.IsMatch(element.Value, @"^doi(\.|\:|\;|\,)?(\s*)", RegexOptions.IgnoreCase))
                    {
                        Match match = Regex.Match(element.Value, @"^doi(\.|\:|\;|\,)?(\s*)", RegexOptions.IgnoreCase);
                        if (match.Success)
                        {
                            element.Value = Regex.Replace(element.Value, @"^" + match.Value, string.Empty, RegexOptions.IgnoreCase);
                            XText doitext = new XText(match.Value);
                            element.AddBeforeSelf(doitext);
                        }
                    }
                }

                /////////////////////////////yyyyyyyyyyyyyyyyyyyyyyyyyyyyyyyyy

                ElementRename("//ref-list/ref/mixed-citation/doi", new XElement("pub-id", new XAttribute("pub-id-type", "doi")));
                ElementRename("//ref-list/ref/element-citation/uri", new XElement("pub-id", new XAttribute("pub-id-type", "doi")));

                this.ElementCoverAbove("//def-list", new XElement("glossary"));
                this.AttributeRemove("//inline-graphic[@alt]", "alt");
                this.AttributeRemove("//inline-graphic[@rid]", "rid");
                this.AttributeRemove("//label[@font]", "font");
                this.AttributeRemove("//label[@format]", "format");

                this.AttributeAdd("//fig[contains(@id,'fig')]", new XAttribute("fig-type", "figure"));
                this.AttributeAdd("//scheme[contains(@id,'sch')]", new XAttribute("fig-type", "scheme"));
                this.AttributeAdd("//boxed-text[contains(@id,'box')]", new XAttribute("fig-type", "box"));
                this.AttributeAdd("//chart[contains(@id,'cht')]", new XAttribute("fig-type", "chart"));

                this.AttributeAdd("//xref[contains(@rid,'notes') and not(parent::contrib)]", new XAttribute("ref-type", "supplementary-material"));

                this.CleanElementIfOnlyChild("//title/bold | //title/italic | //article-title/bold | //def-list/title/bold");
                this.CleanElementIfOnlyChild("//title/bold | //title/italic | //article-title/bold | //def-list/title/bold");

                #region ProcessGroupReference
                if (WordtoXmlconversion.MainConversion.references.isContainsGroupRef)
                {
                    //this.ProcessGroupReference();
                }
                #endregion

                foreach (XElement list in this._doc.XPathSelectElements("//list/list-item", this._nsm).ToList())
                {
                    string type = "";
                    XElement labelroot = list.Element("label");
                    if (labelroot != null)
                    {
                        XAttribute label = labelroot.Attribute("format");
                        if (label != null)
                        {
                            type = label.Value;
                            labelroot.Remove();
                        }
                    }
                    if (list.Parent.Attribute("list-type") == null && !string.IsNullOrEmpty(type))
                    {
                        list.Parent.SetAttributeValue("list-type", type);
                    }
                }

                List<XElement> listpara = this._doc.XPathSelectElements("//list/list-item/p").ToList(); // updated to avoid multiple p tag -- nivetha
                if (listpara.Count == 0)
                {
                    ElementCoverBelow("//list/list-item", new XElement("p"));
                }

                foreach (XElement list in this._doc.XPathSelectElements("//list/list-item/p").ToList())
                {
                    if (list.Parent.Descendants("label").Count() == 0)
                    {
                        if (Regex.IsMatch(list.Value, @"^[\(|\[]?(\d+)[\)|\]]?\.?", RegexOptions.IgnoreCase))
                        {
                            var MainReg = new Regex(@"^[\(|\[]?(\d+)[\)|\]]?\.?", RegexOptions.IgnoreCase);
                            var BodyString = list.ToString().Replace(@"</p>", "").Replace(@"<p>", "");
                            BodyString = MainReg.Replace(BodyString, match => GetModifiedMatch(match, "Label"));
                            if (BodyString != null && BodyString != "")
                            {
                                BodyString = $@"<p>{BodyString}</p>";
                                var NewXmlItem = XElement.Parse(BodyString);
                                list.ReplaceWith(NewXmlItem);
                            }
                            this.MoveUp("//list/list-item/p/label", "list-item", MoveType.Front);
                        }
                    }
                }

                foreach (XElement listitem in this._doc.XPathSelectElements("//list-item").Where(x => x.Value.Any() && x.Value != null && x.Descendants("p").Count() == 0).ToList())
                {
                    XElement lispara = new XElement("p");
                    lispara.Add(listitem.Nodes());
                    listitem.Value = string.Empty;
                    if (lispara.Descendants("label").Count() > 0)
                    {
                        listitem.Add(lispara.Descendants("label"));
                        lispara.Descendants("label").Remove();
                    }
                    listitem.Add(lispara);
                }

                foreach (XElement ellipse in this._doc.Descendants("ellipse").Reverse())
                {
                    ellipse.AddAfterSelf(ellipse.Nodes());
                    ellipse.Remove();
                }

                foreach (XElement unknown in this._doc.Descendants("unknown").Reverse())
                {
                    XElement xspanTag = CommentTag2SpanTag("Please check the unknown text below and replace it with the relevant content.");
                    unknown.AddFirst(new XComment(this.GetOuterXML(xspanTag)));
                    //unknown.AddAfterSelf(unknown.Nodes());
                    //unknown.Remove();
                }

                foreach (XElement unknown in this._doc.Descendants("symbol").Reverse())
                {
                    XElement xspanTag = CommentTag2SpanTag("Please check the symbol text.");
                    //unknown.AddFirst(new XComment(this.GetOuterXML(spanTag)));
                    unknown.AddAfterSelf(new XComment(this.GetOuterXML(xspanTag)));
                    //unknown.Remove();
                }

                foreach (XElement unknownChar in this._doc.Descendants("unknownchar").Reverse())
                {
                    XElement xspanTag = CommentTag2SpanTag("Please check the unknownChar text" + unknownChar.Value + " and replace it with the relevant content.");
                    //unknownChar.AddFirst(new XComment(this.GetOuterXML(spanTag)));
                    unknownChar.AddAfterSelf(new XComment(this.GetOuterXML(xspanTag)));
                    //unknownChar.Remove();
                }

                this.SequentialIDForTableFootnote();

                XmlNamespaceManager nsm = new XmlNamespaceManager(new NameTable());
                XNamespace xTabNS = "http://www.niso.org/standards/z39-96/ns/oasis-exchange/table"; ////This is for S5GMML update
                foreach (XElement xMath in this._doc.XPathSelectElements("//table[not (@xmlns:oasis)]", nsm).ToList())
                {
                    xMath.Add(new XAttribute(XNamespace.Xmlns + "oasis", "http://www.niso.org/standards/z39-96/ns/oasis-exchange/table"));
                    xMath.Name = xTabNS + xMath.Name.LocalName;
                    AddPrefixElement(xMath.Nodes(), xTabNS);
                }
                foreach (XElement xpro in this._doc.XPathSelectElements("//processing-meta", nsm).ToList())
                {
                    XElement xartic = this._doc.XPathSelectElements("//article").FirstOrDefault();
                    xartic.Add(xpro);
                    xpro.Remove();
                }
                foreach (XElement NoteTitle in this._doc.XPathSelectElements("//notes/title").ToList())
                {
                    if (NoteTitle.Parent.Descendants("p").ToList().Count() == 1)
                    {
                        XElement Notpara = NoteTitle.Parent.Descendants("p").FirstOrDefault();
                        if (Notpara.IsEmpty)
                        {
                            NoteTitle.Name = "p";
                            Notpara.Remove();
                        }
                    }
                }

                //foreach (XElement dxref in this._doc.XPathSelectElements("//xref/xref").ToList())
                //{
                //    if (dxref != null)
                //    {
                //        dxref.AddAfterSelf(dxref.Nodes());
                //        dxref.Remove();
                //    }
                //}

                foreach (XElement Specxref in this._doc.XPathSelectElements("//xref[@specific-use]").ToList())
                {
                    if (Specxref != null)
                    {
                        Specxref.Descendants("sup").Remove();
                    }
                }

                foreach (XElement namexref in this._doc.XPathSelectElements("//notes[@notes-type='Author_notes']").ToList())
                {
                    XElement Anote = this._doc.XPathSelectElements("//author-notes").FirstOrDefault();
                    if (Anote != null)
                    {
                        bool labelincontrib = false;
                        if(namexref.Descendants("label").Any())
                        {
                            string Anotelabel = namexref.Descendants("label").FirstOrDefault().Value.Trim();
                            labelincontrib = this._doc.XPathSelectElements("//contrib-group").Any(c => c.Descendants("xref").Any(x => x.Value.Trim() == Anotelabel));
                        }
                        if (labelincontrib)
                        {
                            string namattt = namexref.Attributes("id").FirstOrDefault().Value.ToString();
                            XElement Fnnote = new XElement("fn", new XAttribute("fn-type", "equal"), new XAttribute("id", namattt));
                            Fnnote.Add(namexref.Nodes());
                            Anote.Add(Fnnote);
                            namexref.Remove();
                        }
                        else
                        {
                            if(namexref.Descendants("p").Any())
                            {
                                if(Regex.IsMatch(namexref.Descendants("p").FirstOrDefault().Value.Trim(),@"Present(\s*)address"))
                                {
                                    namexref.Attributes("notes-type").FirstOrDefault().Value = "author-present-addresses";
                                }
                            }
                        }
                    }
                }

                foreach (XElement namexref in this._doc.XPathSelectElements("//notes//uri").Where(x => x.Value.Any() && x.Value!=null && !string.IsNullOrEmpty(x.Value) && Regex.IsMatch(x.Value, @"https\:\/\/pubs\.acs\.org\/doi")).ToList())
                {
                    XElement DumArtDoi = this._doc.XPathSelectElements("//article-meta/article-id").FirstOrDefault();
                    if (DumArtDoi != null)
                    {
                        namexref.Value= namexref.Value.Replace("doi", DumArtDoi.Value);
                    }
                }

                foreach (XElement reflab in this._doc.XPathSelectElements("//ref/label").ToList())
                {
                    if (reflab != null && !string.IsNullOrEmpty(reflab.Value))
                    {
                        reflab.Value = Regex.Replace(reflab.Value, @"(\(|\[|\)|\]|\.|\:)", "");
                    }
                }

                foreach (XElement reflab in this._doc.XPathSelectElements("//disp-formula//label").ToList())
                {
                    if (reflab != null)
                    {
                        if (reflab.Parent.Name == "disp-formula")
                        {
                            reflab.Parent.Add(reflab);
                            reflab.Remove();
                        }
                        else if(reflab.Parent.Parent.Name == "disp-formula")
                        {
                            reflab.Parent.Parent.Add(reflab);
                            reflab.Remove();
                        }
                    }
                }

                if (this._doc.XPathSelectElements("//sec").ToList().Count() == 1)
                {
                    XElement sectitl = this._doc.XPathSelectElements("//sec").FirstOrDefault();
                    if (sectitl != null)
                    {
                        if (sectitl.Descendants("title").ToList().Count() > 1)
                        {
                            if (Regex.IsMatch(sectitl.ToString(), @"\<sec([^<>]+?)\>((\r)?\n)?(\s*)\<p\>", RegexOptions.IgnoreCase))
                            {
                                foreach (XElement changetit in sectitl.Descendants("title").ToList())
                                {
                                    XElement boldpara = new XElement("bold");
                                    boldpara.Add(changetit.Nodes());
                                    changetit.Value = string.Empty;
                                    changetit.Add(boldpara);
                                    changetit.Name = "p";
                                }
                            }
                        }
                    }
                }

                List<XElement> AckPara = this._doc.XPathSelectElements("//ack/p").ToList();
                if (AckPara.Count > 1)
                {
                    for (int i = 1; i < AckPara.Count; i++)
                    {
                        AckPara[0].Add(new XText(" "));
                        AckPara[0].Add(AckPara[i].Nodes());
                        AckPara[i].Remove();
                    }
                }

                foreach (XElement si in this._doc.XPathSelectElements("//tempboxxref|//tempfigxref|//temptabxref").Where(x => x != null && x.Value != null && !string.IsNullOrEmpty(x.Value) && Regex.IsMatch(x.Value, @"\d+")).ToList())
                {
                    string floatvar = string.Empty;
                    int maxval = 0;

                    if (si.Name == "tempboxxref")
                    {
                        floatvar = "box";
                        maxval = this._doc.XPathSelectElements("//boxed-text").Count();
                    }
                    if (si.Name == "tempfigxref")
                    {
                        floatvar = "fig";
                        maxval = this._doc.XPathSelectElements("//fig").Count();
                    }
                    if (si.Name == "temptabxref")
                    {
                        floatvar = "tab";
                        maxval = this._doc.XPathSelectElements("//table-wrap").Count();
                    }
                    string outContent = si.ToString();
                    List<string> listduplabel = new List<string>();
                    foreach (Match match in Regex.Matches(si.ToString(), string.Format(@"({0})", @"\d+")))
                    {
                        if (!listduplabel.Contains(match.Value) && match != null && !string.IsNullOrEmpty(match.Value) && match.Success && Regex.IsMatch(match.Value, @"\d+") && int.Parse(match.Value) <= maxval)
                        {
                            string mainval = match.Value;
                            XElement ParEle = new XElement("xref", new XAttribute("rid", floatvar + mainval), new XAttribute("ref-type", floatvar), mainval);
                            XElement NewXmlItem = XElement.Parse(ParEle.ToString(), LoadOptions.PreserveWhitespace);
                            string NodTex = Regex.Replace(NewXmlItem.ToString(), @"((\r)?\n)(\s*)(\t)?(\s*)", "");
                            XElement newElement = XElement.Parse(NodTex.ToString(), LoadOptions.PreserveWhitespace);
                            if (newElement != null) outContent = outContent.Replace(match.Value, NodTex);
                            listduplabel.Add(match.Value);
                        }
                    }
                    XElement xnewElement = XElement.Parse("<new>" + outContent + "</new>", LoadOptions.PreserveWhitespace);
                    xnewElement = XElement.Parse(Regex.Replace(xnewElement.ToString(), @"((\r)?\n)(\s*)(\t)?(\s*)", ""), LoadOptions.PreserveWhitespace);
                    if (xnewElement != null) si.ReplaceWith(xnewElement.Nodes());
                }

                foreach (XElement reflab in this._doc.XPathSelectElements("//tempboxxref//bold|//tempfigxref//bold|//temptabxref//bold").Where(x=>x.Value.Any() && x.Value!=null && string.IsNullOrEmpty(x.Value) && Regex.IsMatch(x.ToString(),@"\<bold\>\<xref",RegexOptions.IgnoreCase)).ToList())
                {
                    if (reflab != null)
                    {
                        foreach(XElement tempxref in reflab.Descendants("xref").ToList())
                        {
                            if(tempxref.Parent.Name == "bold")
                            {
                                tempxref.Parent.AddBeforeSelf(tempxref);
                                tempxref.Remove();
                            }
                        }
                    }
                }

                foreach (XElement reflab in this._doc.XPathSelectElements("//sec[@id]").Where(x => x.Attribute("id").Value.Any() && x.Attribute("id").Value != null && !string.IsNullOrEmpty(x.Attribute("id").Value) && !Regex.IsMatch(x.Attribute("id").Value, @"\.", RegexOptions.IgnoreCase)).ToList())
                {
                    string TitleName = @"\b(EXPERIMENT(AL)?|METHOD|MATERIAL)(S)?\b";
                    if (reflab != null && reflab.Descendants("title").FirstOrDefault() != null)
                    {
                        if (Regex.IsMatch(reflab.Descendants("title").FirstOrDefault().Value.ToString(), @"EXPERIMENT(AL)?(S)?", RegexOptions.IgnoreCase))
                        {
                            reflab.Add(new XAttribute("sec-type", "experiments"));
                        }
                        else if (Regex.IsMatch(reflab.Descendants("title").FirstOrDefault().Value.ToString(), @"MATERIAL(S)?(\s*)AND(\s*)METHOD(S)?", RegexOptions.IgnoreCase))
                        {
                            reflab.Add(new XAttribute("sec-type", "methods|materials"));
                        }
                        else if (Regex.IsMatch(reflab.Descendants("title").FirstOrDefault().Value.ToString(), @"METHOD(S)?", RegexOptions.IgnoreCase))
                        {
                            reflab.Add(new XAttribute("sec-type", "methods"));
                        }
                        else if (Regex.IsMatch(reflab.Descendants("title").FirstOrDefault().Value.ToString(), @"MATERIAL(S)?", RegexOptions.IgnoreCase))
                        {
                            reflab.Add(new XAttribute("sec-type", "materials"));
                        }
                    }
                }

                foreach (XElement reflab in this._doc.XPathSelectElements("//bold").Where(x => x.Value.Any() && x.Value != null && !string.IsNullOrEmpty(x.Value) && Regex.IsMatch(x.ToString(), @"\<bold\>(\s*)\<xref", RegexOptions.IgnoreCase)).ToList())
                {
                    if (reflab != null)
                    {
                        if(reflab.Descendants("xref").Count()==1)
                        {
                            foreach (XElement tempxref in reflab.Descendants("xref").ToList())
                            {
                                if (tempxref.Parent.Name == "bold")
                                {
                                    tempxref.Parent.AddBeforeSelf(tempxref);
                                    tempxref.Remove();
                                }
                            }
                        }
                    }
                }

                foreach (XElement xrefbrac in this._doc.XPathSelectElements("//xref").Where(x => x.Value.Any() && x.Value != null && !string.IsNullOrEmpty(x.Value) && Regex.IsMatch(x.Value, @"\(", RegexOptions.IgnoreCase) && !Regex.IsMatch(x.Value, @"\)", RegexOptions.IgnoreCase)).ToList())
                {
                    if (xrefbrac != null)
                    {
                        XNode val = null;

                        if (xrefbrac.NextNode != null)
                        {
                            val = xrefbrac.NextNode;
                        }
                        
                        Regex reg = new Regex(@"^(\s*)(\t)?(\s*)(\.|\,|\;|\;)?(\s*)(\)|\]|\})", RegexOptions.IgnoreCase);
                        if (val != null && !string.IsNullOrEmpty(val.ToString()))
                        {
                            Match label = null;
                            string FindText = null;
                            if (val != null && val.NodeType == XmlNodeType.Element)
                            {
                                FindText = ((XElement)val).Value;
                            }
                            if (val != null && val.NodeType == XmlNodeType.Text)
                            {
                                FindText = ((XText)val).Value;
                            }
                            label = reg.Match(FindText);
                            if (label.Success)
                            {
                                string sLabel = Regex.Match(val.ToString(), @"(\s*)(\t)?(\s*)(\.|\,|\;|\;)?(\s*)(\)|\]|\})", RegexOptions.IgnoreCase).Value.TrimEnd();
                                if (val != null && !string.IsNullOrEmpty(sLabel))
                                {
                                    if (val != null && val.NodeType == XmlNodeType.Element)
                                    {
                                        ((XElement)val).Value = ((XElement)val).Value.Remove(((XElement)val).Value.Length - sLabel.Length, sLabel.Length);
                                    }
                                    if (val != null && val.NodeType == XmlNodeType.Text)
                                    {
                                        ((XText)val).Value = ((XText)val).Value.Remove(((XText)val).Value.Length - sLabel.Length, sLabel.Length);
                                    }
                                    xrefbrac.Add(new XText(sLabel));
                                }
                            }
                        }
                    }
                }

                XElement notexi = this._doc.XPathSelectElements("//notes[@notes-type='si']").FirstOrDefault();
                if (notexi!=null && this._doc.XPathSelectElements("//notes[@notes-type='si']//p").Where(x => x.Value.Any() && x.Value != null && !string.IsNullOrEmpty(x.Value) && Regex.IsMatch(x.Value, @"^(\s*)(\(|\[)?(\s*)(The)?(\s*)(Supporting|Supplemental)(\s*)(material|Information)(s)?(\s*)(is)?(\s*)(available|include|provides)(\s*)(\(|\[)?(SI)?(\)|\])?", RegexOptions.IgnoreCase)).Count()==0)
                {
                    string DummySIText = "The Supporting Information is available free of charge at ";
                    string sidoi = "https://pubs.acs.org/doi/";
                    XElement DumArtDoi = this._doc.XPathSelectElements("//article-meta/article-id").FirstOrDefault();
                    XElement xspanTag = CommentTag2SpanTag("Supporting Information Text missing in this document. Automated by Tool, Please Check.");
                    XElement parax = new XElement("p");
                    XElement siuri = new XElement("ext-link");
                    XElement notexsip = this._doc.XPathSelectElements("//notes[@notes-type='si']/p").FirstOrDefault();
                    if (DumArtDoi != null)
                    {
                        parax.Value = DummySIText;
                        siuri.Value = sidoi + DumArtDoi.Value;
                        siuri.Add(new XAttribute(this._xlink + "href", sidoi + DumArtDoi.Value));
                        parax.Add(siuri);
                        parax.Add(new XText("."));

                    }
                    else
                    {
                        parax.Value = DummySIText;
                    }
                    notexsip.AddBeforeSelf(parax);
                    notexsip.AddBeforeSelf(new XComment(this.GetOuterXML(xspanTag)));
                }

                //XElement procemata = this._doc.XPathSelectElements("//processing-meta").FirstOrDefault();
                //string headings = @"^(\s*)(\(|\[)?(\s*)((\W+|\S+)(\s*))?(Supporting Information|Conflicts of Interest)(\s*)(\.|\:|\u2013|\u002D|\u2014)?(\s*)(\)|\])?(\s*)$";
                //foreach (XElement titlnote in this._doc.XPathSelectElements("//notes/title").ToList())
                //{
                //    if (Regex.IsMatch(titlnote.Value.ToLower(), headings, RegexOptions.IgnoreCase))
                //    {
                //        if(procemata!=null)
                //        {
                //            procemata.Add(new XElement("x", titlnote.Nodes()));
                //            titlnote.Remove();
                //        }
                //    }
                //}

                List<XElement> lsec = this._doc.XPathSelectElements("//body//sec").ToList();
                foreach (XElement xsec in lsec)
                {
                    if (xsec.IsEmpty)
                    {
                        xsec.Remove();
                    }
                }
                ElementClean("//xref/bold", false);
                ElementClean("//temptabxref", false);
                ElementClean("//tempboxxref", false);
                ElementClean("//tempfigxref", false);
                this.CleanElementIfOnlyChild("//sec/title/ac");

                //int sicountval = 0;
                //foreach (XElement sixref in this._doc.XPathSelectElements("//xref[@ref-type='supplementary-material']").ToList())
                //{
                //    if(Regex.IsMatch(sixref.Attribute("rid").Value,"notes"))
                //    {
                //        sicountval++;
                //        sixref.SetAttributeValue("rid", "sifile1");
                //    }
                //    if(sicountval==1)
                //    {
                //        XElement xsinote = this._doc.XPathSelectElement("//notes[@notes-type='si']");
                //        xsinote.SetAttributeValue("id", "sifile1");
                //    }
                //}

                this.ElementRename("//scheme/caption/p", new XElement("title"));
                this.ElementRename("//chart/caption/p", new XElement("title"));


                this.ElementRename("//scheme", new XElement("fig"), true);
                this.ElementRename("//chart", new XElement("fig"), true);

                int DispCount = 0;  
                foreach (XElement BoxGrap in this._doc.XPathSelectElements("//graphic[@Type='Box']").ToList())
                {
                    if(BoxGrap.Attributes("position").Any())
                    {
                        BoxGrap.Attribute("position").Value= "anchor";
                    }
                    if (BoxGrap.Attributes("Type").Any())
                    {
                        BoxGrap.Attribute("Type").Remove();
                    }
                    if (BoxGrap.Attributes(this._xlink + "href").Any())
                    {
                        DispCount++;
                        BoxGrap.Attribute(this._xlink + "href").Value = BoxGrap.Attribute(this._xlink + "href").Value.Replace("_0000.", "_d" + string.Format("{000:000}", DispCount)+".");
                    }
                }
                int DispICount = 0;
                foreach (XElement BoxGrap in this._doc.XPathSelectElements("//graphic[@Type='DisplayImage']").ToList())
                {
                    XElement dumfig = new XElement("fig", new XAttribute("position", "float"));

                    if (BoxGrap.Attributes("Type").Any())
                    {
                        BoxGrap.Attribute("Type").Remove();
                    }
                    if (BoxGrap.Attributes("position").Any())
                    {
                        BoxGrap.Attribute("position").Remove();
                    }
                    if (BoxGrap.Attributes(this._xlink + "href").Any())
                    {
                        DispICount++;
                        BoxGrap.Attribute(this._xlink + "href").Value = BoxGrap.Attribute(this._xlink + "href").Value.Replace("_0000.", "_u" + string.Format("{000:000}", DispICount) + ".");
                    }
                    dumfig.Add(BoxGrap);
                    BoxGrap.AddBeforeSelf(dumfig);
                    BoxGrap.Remove();
                }
                foreach (XElement floatcoll in this._doc.XPathSelectElements("//floats-group/fig|//floats-group/table-wrap|//floats-group/boxed-text").Reverse().ToList())
                {
                    if(floatcoll != null && floatcoll.Attributes("id").Any())
                    {
                        string tempflotval = floatcoll.Attribute("id").Value;
                        XElement findxref = this._doc.XPathSelectElement($"//xref[@rid='{tempflotval}']");
                        if(findxref!=null)
                        {
                            if(findxref.Parent.Name.LocalName == "p")
                            {
                                findxref.Parent.AddAfterSelf(floatcoll);
                                floatcoll.Remove();
                            }
                        }
                    }
                }

                this.OrderElement("//back", new List<XName> { "supplementary-material", "end-notes-group", "fn-group", "glossary", "ack", "notes", "ref-list", "app", "app-group", "bio" });
                this.OrderIdenticalElementsBasedOnAttribute("//back/notes", "notes-type", new Dictionary<Regex, int>() { { new Regex("^(data-availability)$"), 1 }, { new Regex("^(si)$"), 2 }, { new Regex("^(author-contributions)$"), 3 }, { new Regex("^(conflict-of-interest)$"), 4 }, }, 1);


                foreach (XElement xsinote in this._doc.XPathSelectElements("//notes//glossary").ToList())
                {
                    xsinote.Parent.AddAfterSelf(xsinote);
                    xsinote.Remove();
                }

                //int sinotecountval = 0;
                //foreach (XElement xsinote in this._doc.XPathSelectElements("//notes[@id]").ToList())
                //{
                //    string noteoldid = string.Empty;
                //    if (Regex.IsMatch(xsinote.Attribute("id").Value, "notes"))
                //    {
                //        sinotecountval++;
                //        noteoldid = xsinote.Attribute("id").Value;
                //        xsinote.SetAttributeValue("id", "notes"+ sinotecountval);
                //        List<XElement> xnotexref = this._doc.XPathSelectElements($"//xref[@rid='{noteoldid}']").ToList();
                //        if (xnotexref.Count() > 0)
                //        {
                //            foreach (XElement xxref in xnotexref)
                //            {
                //                xxref.Add(new XAttribute ("Nid", "notes" + sinotecountval));
                //                xxref.Attributes("rid").Remove();
                //            }
                //        }
                //    }
                //}

                this.CleanEmptyElement("//floats-group");
                //this.AttributeRename("//xref[@Nid]", "Nid", "rid");
                this.ElementClean("//sup/sup", false);
                this.ElementClean("//p/p", false);

                var contributionNotes = this._doc.XPathSelectElements("//notes[@notes-type='author-contributions']").ToList();

                foreach (var noteElement in contributionNotes)
                {
                    var paragraphs = noteElement.Elements("p").ToList();
                    if (paragraphs.Count > 1)
                    {
                        XElement newP = new XElement("p");
                        foreach (XElement p in paragraphs)
                        {
                            newP.Add(p.Nodes());
                            newP.Add(new XText(" "));
                            p.Remove();
                        }
                        noteElement.Add(newP);
                    }
                }

                string ConflictText = string.Empty;
                string metavalisuu = string.Empty;
                XElement FindConfl = this._pathInfo.MetaDocument.XPathSelectElements("//custom_fields[@cd_code='Conflict of Interest']").FirstOrDefault();
                if (FindConfl != null)
                {
                    string conflictValue = (string)FindConfl.Attribute("cd_value");
                    if (!string.IsNullOrEmpty(conflictValue))
                    {
                        if(conflictValue.ToLower()== "no")
                        {
                            ConflictText = "The authors declare no competing financial interest.";
                        }
                        else if(conflictValue.ToLower() == "yes")
                        {
                            XElement FindConfDeta = this._pathInfo.MetaDocument.XPathSelectElements("//custom_fields[@cd_code='Conflict of Interest Details']").FirstOrDefault();
                            if(FindConfDeta != null)
                            {
                                string detailValue = (string)FindConfDeta.Attribute("cd_value");
                                if (!string.IsNullOrEmpty(detailValue))
                                {
                                    ConflictText = "The authors declare the following competing financial interest(s): " + detailValue;
                                }
                                else
                                {
                                    metavalisuu = "Conflict of Interest meta Yes, Conflict of Interest Details Meta issue";
                                }
                            }
                        }
                    }
                    else
                    {
                        metavalisuu = "Conflict of Interest Meta issue (cd_value missing or empty)";
                    }
                }
                XElement Mainback = this._doc.XPathSelectElement("//back");
                XElement EE2 = this._doc.XPathSelectElement("//processing-meta");
                XElement ErrorspanTag = CommentTag2SpanTag("conflict-of-interest Information Text fetch from metadata Issue. Please Check.");
                XElement spanTag = CommentTag2SpanTag("conflict-of-interest Information Text fetch from metadata. Automated by Tool, Please Check.");

                if (!string.IsNullOrEmpty(ConflictText))
                {
                    XElement existingNotes = this._doc.XPathSelectElements("//notes[@notes-type='conflict-of-interest']/title")
                        .Where(x => !string.IsNullOrEmpty(x.Value) && Regex.IsMatch(x.Value.ToLower(), @"notes")).Select(x => x.Parent).FirstOrDefault();
                    if (existingNotes != null)
                    {
                        XElement newnotePara = new XElement("p", ConflictText);
                        newnotePara.Add(new XAttribute("Meta", "yes"));
                        existingNotes.Add(newnotePara);
                        existingNotes.AddAfterSelf(new XComment(this.GetOuterXML(spanTag)));
                    }
                    else
                    {
                        int notecout = this._doc.XPathSelectElements("//notes").Count() + 1;
                        XElement MainHead = new XElement("notes",
                            new XAttribute("notes-type", "conflict-of-interest"),
                            new XAttribute("id", "notes" + notecout),
                            new XElement("title", "Notes"),
                            new XElement("p", ConflictText));
                        MainHead.Add(new XComment(this.GetOuterXML(spanTag)));
                        if (Mainback != null)
                        {
                            Mainback.AddFirst(MainHead);
                        }
                    }
                }
                else
                {
                    if (!string.IsNullOrEmpty(metavalisuu))
                    {
                        ErrorspanTag.Attribute("title").Value = ErrorspanTag.Attribute("title").Value + " " + metavalisuu;
                    }
                    if (Mainback != null)
                    {
                        Mainback.AddFirst(new XComment(this.GetOuterXML(ErrorspanTag)));
                    }
                }

                //omath to tex Conversion
                #region MML2Latex
                //bool bmmltolatex = false;
                //string sbmmltolatex = "true";
                //bool.TryParse(sbmmltolatex, out bmmltolatex);
                //if (bmmltolatex)
                //{
                //    List<XElement> mmls = this._doc.XPathSelectElements("//mml:math", this._nsm).ToList();
                //    if (mmls.Count > 0)
                //    {
                //        WordtoXmlconversion.MathUtilities.LaTexFromMathML lt2mml = new WordtoXmlconversion.MathUtilities.LaTexFromMathML();
                //        foreach (XElement mml in mmls)
                //        {
                //            XAttribute display = mml.Attribute("display");
                //            bool usable = false;
                //            lt2mml.AAASLatexCodeUpdate = true;
                //            string tex = lt2mml.Convert(mml, out usable);
                //            string format = (display != null && string.Equals(display.Value, "block")) ? "$$ {0} $$" : "$ {0} $";
                //            mml.AddAfterSelf(new XElement("tex-math", new XAttribute("notation", "LaTeX"), new XCData(string.Format(format, tex))));
                //        }
                //        if (lt2mml.HasSuspicious)
                //        {
                //            Console.WriteLine("LaTex", lt2mml.Log);
                //            //this.WriteLog("LaTex", lt2mml.Log);
                //        }
                //    }
                //}
                #endregion
                //End

                XElement AuthspanTag = CommentTag2SpanTag("Author Contributions Information Text fetch from metadata. Automated by Tool, Please Check.");

                XElement FindAuthorContrTax = this._pathInfo.MetaDocument.XPathSelectElements("//author_list//credit_taxonomy_role").FirstOrDefault();
                if (FindAuthorContrTax != null)
                {
                    XElement authorList = this._pathInfo.MetaDocument.XPathSelectElement("//author_list");
                    List<XNode> contributionNodes = new List<XNode>();
                    string separator = "; ";
                    int authorCount = authorList.Elements("author").Count();
                    int index = 0;
                    if (authorList != null)
                    {
                        foreach (XElement authorElement in authorList.Elements("author"))
                        {
                            string firstName = (string)authorElement.Element("first_name") ?? "";
                            string lastName = (string)authorElement.Element("last_name") ?? "";
                            string salutation = (string)authorElement.Element("salutation") ?? "";
                            string fullName = $"{firstName} {lastName}".Trim();
                            string formattedSalutation = string.IsNullOrEmpty(salutation) ? "" : $" ({salutation.Trim().TrimEnd('.')})";
                            IEnumerable<string> roles = authorElement.Descendants("credit_taxonomy_role")
                                                                     .Select(role => role.Value.Trim())
                                                                     .Where(role => !string.IsNullOrEmpty(role));
                            string rolesList = string.Join(", ", roles);
                            XElement boldName = new XElement("bold", fullName);
                            contributionNodes.Add(boldName);
                            if (!string.IsNullOrEmpty(formattedSalutation))
                            {
                                contributionNodes.Add(new XText(formattedSalutation));
                            }
                            contributionNodes.Add(new XText(", " + rolesList));
                            if (index < authorCount - 1)
                            {
                                contributionNodes.Add(new XText(separator));
                            }
                            index++;
                        }

                        XElement AuthPara = new XElement("p", "CRediT: ");
                        AuthPara.Add(contributionNodes);
                        AuthPara.Add(new XText("."));
                        XElement existingNotes = this._doc.XPathSelectElements("//notes[@notes-type='author-contributions']/title")
                        .Where(x => !string.IsNullOrEmpty(x.Value) && Regex.IsMatch(x.Value.ToLower(), @"author contributions")).Select(x => x.Parent).FirstOrDefault();
                        if (existingNotes != null)
                        {
                            XElement AuthParCon = existingNotes.Descendants("p").LastOrDefault();
                            if (AuthParCon != null)
                            {
                                AuthParCon.Add(new XText(" "));
                                AuthParCon.Add(AuthPara.Nodes());
                            }
                            AuthParCon.AddAfterSelf(new XComment(this.GetOuterXML(AuthspanTag)));
                        }
                        else
                        {
                            int notecout = this._doc.XPathSelectElements("//notes").Count() + 1;
                            XElement MainHead = new XElement("notes",
                                new XAttribute("notes-type", "author-contributions"),
                                new XAttribute("id", "notes" + notecout),
                                new XElement("title", "Author Contribution"));
                            MainHead.Add(AuthPara);
                            MainHead.Add(new XComment(this.GetOuterXML(AuthspanTag)));
                            if (Mainback != null)
                            {
                                Mainback.AddFirst(MainHead);
                            }
                        }
                    }
                }

                XElement FronttitleList = this._doc.XPathSelectElement("//front/article-meta/title-group");
                XElement FrontauthorList = this._doc.XPathSelectElement("//front/article-meta/contrib-group");
                XElement BodyauthorList = this._doc.XPathSelectElement("//body//contrib-group");
                XElement FrontnoteList = this._doc.XPathSelectElement("//front/article-meta/author-notes");
                XElement BodynoteList = this._doc.XPathSelectElement("//body//author-notes");

                if (FrontnoteList == null && BodynoteList != null)
                {
                    FronttitleList.AddAfterSelf(BodynoteList);
                    BodynoteList.Remove();
                }
                if (FrontauthorList==null && BodyauthorList!=null)
                {
                    FronttitleList.AddAfterSelf(BodyauthorList);
                    BodyauthorList.Remove();
                }

                foreach (XElement xlabel in this._doc.XPathSelectElements("//sec/label").Where(x => x.Value.Any() && x.Value != null && !string.IsNullOrWhiteSpace(x.Value) && Regex.IsMatch(x.Value.Trim(),@"\.$")).ToList())
                {
                    xlabel.Value = Regex.Replace(xlabel.Value.Trim(),@"\.$","");
                }

                foreach (XElement unknowlabel in this._doc.XPathSelectElements("//sec/label/unknownchar|//notes/label/unknownchar").ToList())
                {
                    unknowlabel.Remove();
                    
                }

                //id regenerated for pagination prepocess
                Dictionary<string, string> IDs = new Dictionary<string, string>();
                List<string> UsedID = new List<string>();

                this.PartialSequentialID_JATS14(ref IDs, ref UsedID, true, 1, 1);

            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
                Console.WriteLine(ex.StackTrace);
            }
        }
    }
}
