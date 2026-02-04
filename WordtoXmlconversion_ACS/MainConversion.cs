using Aspose.Words.Math;
using Aspose.Words.Tables;
using Aspose.Words;
using System.Collections.Generic;
using System.IO;
using System.Xml.Linq;
using System.Text;
using System.Xml.XPath;
using Aspose.Words.Saving;
using System.Linq;
using System.Xml;
using System.Text.RegularExpressions;
using RestSharp;
using Newtonsoft.Json.Linq;
using Newtonsoft.Json;
using System.Threading.Tasks;
using System.Net.Http;
using System.Net.Http.Headers;
using System;
using System.Net;
using System.Globalization;
using System.Data;
using System.Security.Cryptography;
using System.Text.Encodings.Web;
using Aspose.Words.Markup;
using System.Data.SqlTypes;
using System.Reflection.Metadata;
using System.Security.Cryptography.X509Certificates;
using Microsoft.VisualBasic;
using System.Diagnostics.CodeAnalysis;
using static WordtoXmlconversion.getcreditrolecls;
using static WordtoXmlconversion.MainConversion;
using static System.Net.Mime.MediaTypeNames;
using Aspose.Words.Drawing;
using static WordtoXmlconversion.MainConversion.references;
using System.Collections;
using Aspose.Words.Replacing;
using RestSharp.Extensions;
using static WordtoXmlconversion.getfilecls;
using System.Linq.Expressions;
using System.Reflection.Emit;
using System.Xml.Xsl;
using static WordtoXmlconversion.DocUtility;
using Aspose.Words.Rendering;
using RestSharp.Serialization.Json;
using DocumentFormat.OpenXml;



namespace WordtoXmlconversion
{

    public class MainConversion
    {
        public static JobInfo _pathinfo = null;
        public string xmlfilename = "";
        Dictionary<string, string> dicentityinfo = new Dictionary<string, string>();
        private static void ApplyProjectSettings(JobInfo pathInfo)
        {
            string project = Program.project ?? string.Empty;
            string projectTrim = project.Trim();
            if (string.Equals(projectTrim, "ACS_ACP", StringComparison.OrdinalIgnoreCase))
            {
                pathInfo.Client = "ACS";
                pathInfo.DTD = "ACS-v103g";
                return;
            }
            if (string.Equals(projectTrim, "JATS14", StringComparison.OrdinalIgnoreCase))
            {
                pathInfo.Client = "JATS14";
                pathInfo.DTD = "JATS_JATS14";
                return;
            }
            if (string.Equals(projectTrim, "FRONTIERS", StringComparison.OrdinalIgnoreCase))
            {
                pathInfo.Client = "FRONTIERS";
                pathInfo.DTD = "JATS_Frontiers";
                return;
            }
            if (projectTrim.StartsWith("Elsevier", StringComparison.OrdinalIgnoreCase))
            {
                ApplyElsevierProject(pathInfo, projectTrim);
                return;
            }
            pathInfo.Client = "ACS";
            pathInfo.DTD = "ACS-v103g";
        }

        private static void ApplyElsevierProject(JobInfo pathInfo, string project)
        {
            string clientPart = project;
            string dtdPart = null;
            int sepIndex = project.IndexOfAny(new[] { ':', '|', ';', ',' });
            if (sepIndex >= 0)
            {
                clientPart = project.Substring(0, sepIndex).Trim();
                dtdPart = project.Substring(sepIndex + 1).Trim();
            }
            else
            {
                Match match = Regex.Match(project, @"^(.*)_(ART\d+|BOOK\d+)$", RegexOptions.IgnoreCase);
                if (match.Success)
                {
                    clientPart = match.Groups[1].Value.Trim();
                    dtdPart = match.Groups[2].Value.Trim();
                }
            }

            string client = NormalizeElsevierClient(clientPart);
            string dtd = !string.IsNullOrWhiteSpace(dtdPart)
                ? dtdPart.ToUpperInvariant()
                : (client.IndexOf("BOOK", StringComparison.OrdinalIgnoreCase) >= 0
                    || client.IndexOf("MRW", StringComparison.OrdinalIgnoreCase) >= 0
                    ? "BOOK560"
                    : "ART560");

            pathInfo.Client = client;
            pathInfo.DTD = dtd;
        }

        private static string NormalizeElsevierClient(string client)
        {
            if (string.IsNullOrWhiteSpace(client))
            {
                return "Elsevier_Conversion";
            }

            string upper = client.Trim().ToUpperInvariant();
            switch (upper)
            {
                case "ELSEVIER":
                case "ELSEVIER_CONVERSION":
                    return "Elsevier_Conversion";
                case "ELSEVIER_GERMAN":
                    return "Elsevier_German";
                case "ELSEVIER_FRENCH":
                    return "Elsevier_French";
                case "ELSEVIER_BOOKS":
                    return "Elsevier_Books";
                case "ELSEVIER_MRW":
                    return "Elsevier_MRW";
                case "ELSEVIER_NAHS_JOURNALS":
                    return "Elsevier_NAHS_Journals";
                case "ELSEVIER_NAHS_JOURNALS_IN":
                    return "Elsevier_NAHS_Journals_IN";
                case "ELSEVIER_SAT_JOURNALS":
                    return "Elsevier_SaT_Journals";
                case "ELSEVIER_SAT_JOURNALS_IN":
                    return "Elsevier_SaT_Journals_IN";
                case "ELSEVIER_SERIALS":
                    return "Elsevier_Serials";
                default:
                    return client.Trim();
            }
        }

        private static string GetElsevierDtdPath(string dtd)
        {
            if (string.IsNullOrWhiteSpace(dtd)) return null;
            string upper = dtd.Trim().ToUpperInvariant();
            if (!Regex.IsMatch(upper, @"^(ART|BOOK)\d+$")) return null;
            string lower = upper.ToLowerInvariant();
            return Path.Combine("DTD", lower, lower + ".dtd");
        }

        private static void ApplyElsevierDtdPath(JobInfo pathInfo)
        {
            if (pathInfo == null || string.IsNullOrWhiteSpace(pathInfo.Client)) return;
            if (!pathInfo.Client.StartsWith("Elsevier", StringComparison.OrdinalIgnoreCase)) return;
            string dtdPath = GetElsevierDtdPath(pathInfo.DTD);
            if (!string.IsNullOrWhiteSpace(dtdPath))
            {
                pathInfo.DTDPath = dtdPath;
            }
        }

        private static bool IsElsevierClient(string client)
        {
            return !string.IsNullOrWhiteSpace(client)
                && client.StartsWith("Elsevier", StringComparison.OrdinalIgnoreCase);
        }

        public Stream convertdoctoxml(Stream docstream)
        {
            XDocument xmldoc = new XDocument();
            bool bResul = false;
            string texval = "";
            try
            {
                #region JobInfo
                _pathinfo = new JobInfo();
                ApplyProjectSettings(_pathinfo);
                _pathinfo.ACID = Program._articleid;
                _pathinfo.JBID = Program._journalid;
                _pathinfo.WORKFLOW = Program._Workflow;
                _pathinfo.MetaName = Program.MetaXml;
                _pathinfo.SupportingFilesPath = Path.Combine(Path.GetDirectoryName(System.Reflection.Assembly.GetExecutingAssembly().Location), "Supporting_files");
                _pathinfo.DTDPath = GetDatafromJson(Path.Combine(_pathinfo.SupportingFilesPath, "Data.Json"), _pathinfo.Client, "DTDPath");
                ApplyElsevierDtdPath(_pathinfo);
                _pathinfo.JATS14_Full_Abb_Name_Path = Path.Combine(_pathinfo.SupportingFilesPath, "JATS_Journal_Full_Abb_Name.Json");
                _pathinfo.JATS14_License_Path = Path.Combine(_pathinfo.SupportingFilesPath, "JATSLicense_Version.Json");
                _pathinfo.FileDirectory = Path.GetDirectoryName(Program.fileName);
                _pathinfo.FontFamilyToMathVariantDBPath = Path.Combine(_pathinfo.SupportingFilesPath, "Math", "FontFamilyToMathVariant.csv");

                #endregion
                //_pathinfo.IsFrontEnd = true;
                
                Console.WriteLine("111");
                MemoryStream ms = new MemoryStream();
                #region openxml cleanup and basic structure
                OXUtility.OpenXMLMainProcess(ref docstream);
                #endregion

                if (Program.MetaXml == null)
                {
                    _pathinfo.filenotstructured = false;
                    _pathinfo.xmlremark = _pathinfo.xmlremark + "Meta Missing in this Document.";
                }

                Console.WriteLine("123");
                #region Aspose doc to xml
                Aspose.Words.Document doc = new Aspose.Words.Document(docstream);
                XElement root = DocUtility.ConvertDoctoHtml(doc);

                #endregion
                Console.WriteLine("345");
                #region merge consecutive tags in asml html
                foreach (var tag in GlobalV.lstConsecutiveTags)
                {
                    root = MergeConsecutiveTags(root, tag);
                }
                #endregion
                xmldoc.Add(root);
                #region aspose xml post cleanup
                AsposePostProcess(ref xmldoc);
                XElement doctit = xmldoc.XPathSelectElements("//p[@class='DocTitle_En']").FirstOrDefault();
                XElement auth = xmldoc.XPathSelectElements("//p[@class='Authors']").FirstOrDefault();
                if (!IsElsevierClient(_pathinfo.Client) && doctit == null && auth == null)
                {
                    _pathinfo.filenotstructured = false;
                    _pathinfo.xmlremark = _pathinfo.xmlremark +  "Doctitle and author style not found in the document.";
                }

                //Document captured as sec not mypara should not considered as green channel --- nivetha.
                decimal totalpara = xmldoc.XPathSelectElements("//p").ToList().Count; //101
                decimal mypara = xmldoc.XPathSelectElements("//p[@class='myPara']").ToList().Count;  //10
                decimal sec1ct = xmldoc.XPathSelectElements("//p[@class='sec1']|//p[@class='sec2']").ToList().Count;
                int sec1 = xmldoc.XPathSelectElements("//p[@class='sec1']|//p[@class='sec2']").Select(x => x.Value.Length).Sum();
                //mypara = (10 / 101)*100% = 9%
                decimal percent = (mypara / totalpara) * 100;
                if(sec1 > 10000)
                {
                    _pathinfo.filenotstructured = false;
                    _pathinfo.xmlremark = _pathinfo.xmlremark + "Please check the styling in the document.";
                }

                #endregion
                #region Add id attribute for html para

                int I = 1;
                foreach (XElement xEle in xmldoc.XPathSelectElements("//p").ToList())
                {
                    xEle.Add(new XAttribute("aid", I.ToString()));
                    I += 1;
                    texval = texval + xEle.ToString();
                }
                #endregion
                File.WriteAllText(Program._fileName.Replace("_out.xml", "_asml.html"), xmldoc.ToString());
                xmldoc = GetFinalxml(xmldoc);
                xmldoc.Save(Program._fileName.Replace("_out.xml", "_one.xml"), System.Xml.Linq.SaveOptions.DisableFormatting);

                _pathinfo.XMLName = Program._fileName.Replace("_out.xml", "_one.xml");
                _pathinfo.ParserName = Program._fileName.Replace("_out.xml", "_parser.log");
                ExportXml exXML = new ExportXml(xmldoc, "en", ref _pathinfo);
                bResul = exXML.SaveAsXml(Program._fileName.Replace("_out.xml", "_one.xml"));
                //<publisher-name>American Chemical Society</publisher-name>
                if (bResul == true && _pathinfo.filenotstructured == true)
                {
                    if (_pathinfo.Client.ToUpper() == "ACS")
                    {
                        Console.WriteLine("Save as xml : " + bResul.ToString());
                        APIValidation.ACSClient_Validation_API(Program._fileName.Replace("_out.xml", "_one.xml"));
                        APIValidation.DTD_Validation_API(Program._fileName.Replace("_out.xml", "_one.xml"));
                        //ParseXMLwithDTD(exXML.xml)
                        APIValidation.SPIX_Validation_API(Program._fileName.Replace("_out.xml", "_one.xml"));
                        if (Program._Workflow == "tnf")
                        {
                            TandFsSaveXml(Program._fileName.Replace("_out.xml", "_one.xml"));
                        }
                        return GenerateStreamFromString(File.ReadAllText(Program._fileName.Replace("_out.xml", "_one.xml")));
                    }
                    else if (_pathinfo.Client.ToUpper() == "JATS14")
                    {
                        Console.WriteLine("Save as xml : " + bResul.ToString());
                        APIValidation.JATS14DTD_Validation_API(Program._fileName.Replace("_out.xml", "_one.xml"));
                        APIValidation.JATS14SPIX_Validation_API(Program._fileName.Replace("_out.xml", "_one.xml"));
                        return GenerateStreamFromString(File.ReadAllText(Program._fileName.Replace("_out.xml", "_one.xml")));
                    }
                    else if (_pathinfo.Client.ToUpper() == "FRONTIERS")//Karups09122025
                    {
                        Console.WriteLine("Save as xml : " + bResul.ToString());
                        APIValidation.FrontiersDTD_Validation_API(Program._fileName.Replace("_out.xml", "_one.xml"));
                        APIValidation.FrontiersSPIX_Validation_API(Program._fileName.Replace("_out.xml", "_one.xml"));
                        return GenerateStreamFromString(File.ReadAllText(Program._fileName.Replace("_out.xml", "_one.xml")));
                    }
                    else if (IsElsevierClient(_pathinfo.Client))
                    {
                        return GenerateStreamFromString(File.ReadAllText(Program._fileName.Replace("_out.xml", "_one.xml")));
                    }
                    else
                    {
                        return null;
                    }
                }
                else
                {
                    return null;
                }            
            }
            catch (Exception e)
            {
                File.WriteAllText(Program._fileName.Replace("_out.xml", "_textFile.txt"), texval);
                Console.WriteLine(e.Message);
                Console.WriteLine(e.StackTrace);
                return docstream;
            }
            finally
            {
                //jsonfunc 
                ExportXml export = new ExportXml(xmldoc, "en", ref _pathinfo);
                export.XMLStatus_JsonCreation(Program._fileName.Replace("_out.xml", "_one.xml"), bResul, ref _pathinfo);
            }
        }

        public void TandFsSaveXml(string file)
        {
            //string strContents = System.IO.File.ReadAllText(file);
            //XDocument docu = new XDocument(strContents);

            //XElement pubnam = docu.XPathSelectElements("//publisher-name").FirstOrDefault();
            //pubnam.Value = "";

            string xml = File.ReadAllText(file);

            xml = Regex.Replace(xml, @"<publisher-name>([\s\S]*?)</publisher-name>", "<publisher-name></publisher-name>");
            xml = Regex.Replace(xml, @"(\<processing-meta\>([\s\S]*?)\<\/processing-meta\>)", "<!--$1-->");
            //
            using (StreamWriter stream = new StreamWriter(file, false, new UTF8Encoding(false)))
            { stream.Write(xml); }

        }

        public XDocument GetFinalxml(XDocument htmlfile)
        {
            try
            {
                string xmlfilename = Path.GetFileNameWithoutExtension(Program._fileName);

                string metafilename = null;
                if (Program._metaFile != null)
                {
                    metafilename = GenerateStringfromSteam(Program._metaFile);
                    _pathinfo.MetaDocument = XDocument.Parse(metafilename);
                }

                XDocument xmldoc = new XDocument(htmlfile);
                xmldoc = RemoveEmptypTag(xmldoc);
                foreach (XElement xEle in xmldoc.XPathSelectElements("//node()[@class and not(@style)]").ToList())
                {
                    xEle.Add(new XAttribute("style", xEle.Attribute("class").Value));
                }


                // xmldoc = Preprocessing(xmldoc);
                //  xmldoc = UpdateParaid(xmldoc);
                //xmldoc = GetInitialCleanUp(xmldoc);
                //  xmldoc = Convertptagtodiv(xmldoc, asmlHTMLPath); 


                return xmldoc;

            }
            catch (Exception ex)
            {
                var err = ex.Message;
                throw;
            }
        }
        public Stream converthtmltoxml(Stream docstream)
        {
            XDocument xmldoc = new XDocument();
            bool bResul = false;
            try
            {
                _pathinfo = new JobInfo();
                ApplyProjectSettings(_pathinfo);
                _pathinfo.ACID = Program._articleid;
                _pathinfo.JBID = Program._journalid;
                _pathinfo.WORKFLOW = Program._Workflow;
                _pathinfo.MetaName = Program.MetaXml;
                _pathinfo.SupportingFilesPath = Path.Combine(Path.GetDirectoryName(System.Reflection.Assembly.GetExecutingAssembly().Location), "Supporting_files");
                _pathinfo.DTDPath = GetDatafromJson(Path.Combine(_pathinfo.SupportingFilesPath, "Data.Json"), _pathinfo.Client, "DTDPath");
                ApplyElsevierDtdPath(_pathinfo);
                _pathinfo.JATS14_Full_Abb_Name_Path = Path.Combine(_pathinfo.SupportingFilesPath, "JATS_Journal_Full_Abb_Name.Json");
                _pathinfo.JATS14_License_Path = Path.Combine(_pathinfo.SupportingFilesPath, "JATSLicense_Version.Json");
                _pathinfo.FileDirectory = Path.GetDirectoryName(Program.fileName);
                _pathinfo.FontFamilyToMathVariantDBPath = Path.Combine(_pathinfo.SupportingFilesPath, "Math", "FontFamilyToMathVariant.csv");

                if (Program.MetaXml == null)
                {
                    _pathinfo.filenotstructured = false;
                    _pathinfo.xmlremark = _pathinfo.xmlremark + "Meta Missing in this Document.";
                }
                Console.WriteLine("Meta Missing in this Document");

                MemoryStream ms = new MemoryStream();
                string htmlfile = GenerateStringfromSteam(docstream);

                htmlfile = Regex.Replace(htmlfile, @"\r\n(\s+)", "");

                xmldoc = XDocument.Parse(htmlfile, System.Xml.Linq.LoadOptions.PreserveWhitespace);

                xmldoc = GetFinalxml(xmldoc);

                xmldoc.Save(Program._fileName.Replace("_out.xml", "_one.xml"), System.Xml.Linq.SaveOptions.DisableFormatting);

                _pathinfo.XMLName = Program._fileName.Replace("_out.xml", "_one.xml");
                _pathinfo.ParserName = Program._fileName.Replace("_out.xml", "_parser.log");
                ExportXml exXML = new ExportXml(xmldoc, "en", ref _pathinfo);
                bResul = exXML.SaveAsXml(Program._fileName.Replace("_out.xml", "_one.xml"));

                if (bResul == true && _pathinfo.filenotstructured == true)
                {
                    if (_pathinfo.Client.ToUpper() == "ACS")
                    {
                        Console.WriteLine("Save as xml : " + bResul.ToString());
                        APIValidation.ACSClient_Validation_API(Program._fileName.Replace("_out.xml", "_one.xml"));
                        APIValidation.DTD_Validation_API(Program._fileName.Replace("_out.xml", "_one.xml"));
                        //ParseXMLwithDTD(exXML.xml)
                        APIValidation.SPIX_Validation_API(Program._fileName.Replace("_out.xml", "_one.xml"));
                        if (Program._Workflow == "tnf")
                        {
                            TandFsSaveXml(Program._fileName.Replace("_out.xml", "_one.xml"));
                        }
                        return GenerateStreamFromString(File.ReadAllText(Program._fileName.Replace("_out.xml", "_one.xml")));
                    }
                    else if (_pathinfo.Client.ToUpper() == "JATS14")
                    {
                        Console.WriteLine("Save as xml : " + bResul.ToString());
                        APIValidation.JATS14DTD_Validation_API(Program._fileName.Replace("_out.xml", "_one.xml"));
                        APIValidation.JATS14SPIX_Validation_API(Program._fileName.Replace("_out.xml", "_one.xml"));
                        return GenerateStreamFromString(File.ReadAllText(Program._fileName.Replace("_out.xml", "_one.xml")));
                    }
                    else if (_pathinfo.Client.ToUpper() == "FRONTIERS")//Karups09122025
                    {
                        Console.WriteLine("Save as xml : " + bResul.ToString());
                        APIValidation.FrontiersDTD_Validation_API(Program._fileName.Replace("_out.xml", "_one.xml"));
                        APIValidation.FrontiersSPIX_Validation_API(Program._fileName.Replace("_out.xml", "_one.xml"));
                        return GenerateStreamFromString(File.ReadAllText(Program._fileName.Replace("_out.xml", "_one.xml")));
                    }
                    else
                    {
                        return null;
                    }
                }
                else
                {
                    return null;
                }
            }
            catch (Exception e)
            {
                Console.WriteLine(e.Message);
                Console.WriteLine(e.StackTrace);
                return docstream;
            }
            finally
            {
                //jsonfunc 
                ExportXml export = new ExportXml(xmldoc, "en", ref _pathinfo);
                export.XMLStatus_JsonCreation(Program._fileName.Replace("_out.xml", "_one.xml"), bResul, ref _pathinfo);
            }

        }


        public void AsposePostProcess(ref XDocument xmldoc)
        {
            //<label
            //="Wingdings" format="bullet">1212nhch</label>
            XML_Utility.ElementCoverBelow(ref xmldoc, "//label[@font='Wingdings']", new XElement("unknownchar", new XAttribute("class", "Wingdings"), new XAttribute("style", "font-family:Wingdings")));
            XML_Utility.AttributeRemove(ref xmldoc, "//label[@font='Wingdings'and child ::unknownchar]", "font");
            XML_Utility.CleanEmptyElement(ref xmldoc, "//p[@class and not(ancestor::table)]", true);
            XML_Utility.CleanEmptyElement(ref xmldoc, "//span[@style]", true);
            foreach (XElement xele in xmldoc.XPathSelectElements("//tr/td").Where(x => x.Descendants("p")?.Count() > 1).ToList())
            {
                foreach (XElement xEle in xele.Descendants("p").ToList().SkipLast(1))
                {
                    xEle.AddAfterSelf(new XElement("br"));
                }
            }

            foreach (XElement xele in xmldoc.XPathSelectElements("//sup").Where(x => x.Value.Contains(" ")).ToList())
            {
                XNode xTe = xele.DescendantNodes().Where(x => x.NodeType == XmlNodeType.Text && x.ToString().Contains(" ")).LastOrDefault();
                if (xTe.ToString().Length == 1 && xTe.ToString() == " ")
                {
                    xele.AddAfterSelf(new XText(" "));
                    xTe.Remove();
                }
                else if (xTe.ToString().ToCharArray().Last() == ' ')
                {
                    xele.AddAfterSelf(new XText(" "));
                    xTe.ReplaceWith(xTe.ToString().TrimEnd(' '));
                }
            }
            #region unknown char in table 
            foreach (XElement xEle in xmldoc.XPathSelectElements("//font[@name='Webdings']").ToList())
            {
                xEle.Name = "unknownchar";
            }
            #endregion
            #region Reference styling issue fix.//nivetha
            
            int Refheadval = xmldoc.XPathSelectElements("//p[@class='Reference_Head']|//p[@class='Acknowledgement_Para']|//p[@class='s1']|//p[@class='sec1']").ToList().Count();
            int ParaCountval = xmldoc.XPathSelectElements("//p").ToList().Count();

            if(Refheadval>0 && ParaCountval>20)
            {
                XElement lastref = xmldoc.XPathSelectElements("//p[@class='Reference']").ToList().LastOrDefault();
                if (lastref != null)
                {
                    string reg = @"(Reference_Head|Acknowledgement_Para|s1|sec1)";
                    XNode node = lastref.PreviousNode;
                    while (node != null && node.NodeType == XmlNodeType.Element)
                    {
                        if (((XElement)node).HasAttributes && ((XElement)node).Attribute("class") != null && Regex.IsMatch(((XElement)node).Attribute("class").Value, reg))
                            break;
                        if (((XElement)node).HasAttributes && ((XElement)node).Attribute("class") != null && ((XElement)node).Attribute("class").Value != "Reference")
                            ((XElement)node).SetAttributeValue("class", "Reference");
                        node = node.PreviousNode;
                    }
                }
            }

            if (Program._Workflow == "tnf")
            {
                bool valu = false;
                foreach (XElement xele in xmldoc.XPathSelectElements("//p").ToList())
                {
                    if (valu == true)
                    {
                        if (((XElement)xele).HasAttributes && ((XElement)xele).Attribute("class") != null && ((XElement)xele).Attribute("class").Value == "Reference")
                            ((XElement)xele).SetAttributeValue("class", "myPara");
                        if (((XElement)xele).HasAttributes && ((XElement)xele).Attribute("style") != null && ((XElement)xele).Attribute("style").Value == "Reference")
                            ((XElement)xele).SetAttributeValue("style", "myPara");
                    }
                    if (Regex.IsMatch(xele.Value, @"^Reference(\s*)Annotation$"))
                    {
                        valu = true;
                        if (((XElement)xele).HasAttributes && ((XElement)xele).Attribute("class") != null)
                            ((XElement)xele).SetAttributeValue("class", "sec1");
                        if (((XElement)xele).HasAttributes && ((XElement)xele).Attribute("style") != null)
                            ((XElement)xele).SetAttributeValue("style", "sec1");
                    }
                }
            }

            #endregion
            #region Footnote and end note
            foreach (XElement xEle in xmldoc.XPathSelectElements("//FootnoteText").ToList())
            {
                XNode xNext = xEle.NextNode;
                while (xNext != null && xNext.NodeType == XmlNodeType.Element)
                {
                    if (((XElement)xNext).Name.LocalName == "FootnoteText") break;
                    if (((XElement)xNext).Name.LocalName == "EndnoteText") break;
                    if (((XElement)xNext).Name.LocalName == "Footnote Text") break;
                    if (((XElement)xNext).Name.LocalName == "Endnote Text") break;
                    xEle.Add(xNext);
                    XNode xTemp = xNext.NextNode;
                    xNext.Remove();
                    xNext = xTemp;
                }
            }
            foreach (XElement xEle in xmldoc.XPathSelectElements("//EndnoteText").ToList())
            {
                XNode xNext = xEle.NextNode;
                while (xNext != null && xNext.NodeType == XmlNodeType.Element)
                {
                    if (((XElement)xNext).Name.LocalName == "FootnoteText") break;
                    if (((XElement)xNext).Name.LocalName == "EndnoteText") break;
                    if (((XElement)xNext).Name.LocalName == "Footnote Text") break;
                    if (((XElement)xNext).Name.LocalName == "Endnote Text") break;
                    xEle.Add(xNext);
                    XNode xTemp = xNext.NextNode;
                    xNext.Remove();
                    xNext = xTemp;
                }
            }
            foreach (XElement xEle in xmldoc.XPathSelectElements("//inline-graphic").ToList())
            {
                if(string.IsNullOrEmpty(xEle.Value))
                {
                    xEle.Value = "Inline Image";
                }
            }

            foreach (XElement xEle in xmldoc.XPathSelectElements("//graphic").ToList())
            {
                if (string.IsNullOrEmpty(xEle.Value))
                {
                    xEle.Value = "Display Image";
                }
            }

            #endregion
            #region table present after footnote in document place arrangement
            foreach (XElement xEle in xmldoc.XPathSelectElements("//p[@class='Table_Caption']").ToList())
            {
                if(xEle.NextNode != null && xEle.NextNode.NodeType == XmlNodeType.Element)
                {
                    XElement nextElement = (XElement)xEle.NextNode;
                    if (nextElement != null && nextElement.Name == "p" && nextElement.Attributes("class").Any() && nextElement.Attribute("class").Value == "Table_Footnote")
                    {
                        XElement TableElement = (XElement)nextElement.NextNode;
                        if (TableElement != null && TableElement.Name == "table")
                        {
                            nextElement.AddBeforeSelf(TableElement);
                            TableElement.Remove();
                        }
                    }
                }
            }
            #endregion
        }
        public static XDocument RemoveEmptypTag(XDocument xdoc)
        {
            try
            {
                IEnumerable<XElement> emptyp = from test in xdoc.Descendants("p") where (test.Value == null || test.Value == "") select test;
                while (emptyp.Count() > 0)
                {
                    emptyp.First().Remove();
                    emptyp = from test in xdoc.Descendants("p") where (test.Value == null || test.Value == "") select test;
                }
                IEnumerable<XElement> emptyspan = from test in xdoc.Descendants("p") where (test.Value == null || test.Value == "") select test;
                while (emptyspan.Count() > 0)
                {
                    emptyspan.First().Remove();
                    emptyspan = from test in xdoc.Descendants("p") where (test.Value == null || test.Value == "") select test;
                }

                IEnumerable<XElement> spneles = from test in xdoc.Descendants("span") where (test.Attribute("style") != null && test.Attribute("style").Value.ToString() != null && test.Attribute("style").Value.ToString() != "" && test.Attribute("style").Value.ToString().Contains("font-weight:bold") && test.Attribute("style").Value.ToString().Contains("vertical-align:sub")) select test;
                while (spneles.Count() > 0)
                {
                    XElement newtag = new XElement("b", new XElement("sub", spneles.First().Nodes()));

                    spneles.First().ReplaceWith(newtag);
                    spneles = from test in xdoc.Descendants("span") where (test.Attribute("style") != null && test.Attribute("style").Value.ToString() != null && test.Attribute("style").Value.ToString() != "" && test.Attribute("style").Value.ToString().Contains("font-weight:bold") && test.Attribute("style").Value.ToString().Contains("vertical-align:sub")) select test;
                }

                spneles = from test in xdoc.Descendants("span") where (test.Attribute("style") != null && test.Attribute("style").Value.ToString() != null && test.Attribute("style").Value.ToString() != "" && test.Attribute("style").Value.ToString().Contains("weight:bold")) select test;
                while (spneles.Count() > 0)
                {
                    spneles.First().Name = "b";
                    spneles = from test in xdoc.Descendants("span") where (test.Attribute("style") != null && test.Attribute("style").Value.ToString() != null && test.Attribute("style").Value.ToString() != "" && test.Attribute("style").Value.ToString().Contains("weight:bold")) select test;
                }
                var CTLists = new Dictionary<string, string> { { "i", "ce_italic" }, { "b", "ce_bold" }, { "sup", "ce_sup" }, { "sub", "ce_inf" } };
                foreach (var item in CTLists)
                {
                    IEnumerable<XElement> emptytag = from test in xdoc.Descendants(item.Key) where (test.Value == "" || test.Value == "") select test;
                    while (emptytag.Count() > 0)
                    {
                        emptytag.First().Remove();
                        emptytag = from test in xdoc.Descendants(item.Key) where (test.Value == "" || test.Value == "") select test;
                    }

                    IEnumerable<XElement> continuetag = from test in xdoc.Descendants(item.Key) where (test.NodeType == XmlNodeType.Element && test.NodesAfterSelf().Count() > 0 && test.NodesAfterSelf().First().NodeType == XmlNodeType.Element && ((XElement)test.NodesAfterSelf().First()).Name == item.Key) select test;
                    while (continuetag.Count() > 0)
                    {
                        XElement nextnd = ((XElement)continuetag.First().NodesAfterSelf().First());
                        XElement newele = new XElement(item.Key);
                        newele.Add(continuetag.First().Nodes());
                        newele.Add(nextnd.Nodes());
                        continuetag.First().ReplaceWith(newele);
                        nextnd.Remove();
                        continuetag = from test in xdoc.Descendants(item.Key) where (test.NodeType == XmlNodeType.Element && test.NodesAfterSelf().Count() > 0 && test.NodesAfterSelf().First().NodeType == XmlNodeType.Element && ((XElement)test.NodesAfterSelf().First()).Name == item.Key) select test;
                    }
                }

                //Multiple whitespace characters (TAB, LF, space) may only appear at the beginning of a line.
                //var textNodes = xdoc.XPathSelectElements("//p[not(@class='Abbreviation')]").ToList().DescendantNodes().Cast<XNode>().Where(node => node.NodeType == XmlNodeType.Text).ToList();
                ////var textNodes = xdoc.Descendants("p").DescendantNodes().Cast<XNode>().Where(node => node.NodeType == XmlNodeType.Text).ToList();
                //foreach (var textnode in textNodes)
                //{
                //    var textval = textnode.ToString();
                //    bool isModified = false;
                //    if (textval != null && textval != "")
                //    {
                //        //if (textval.Contains("CIRI"))
                //        //{
                //        //    string ss = "";
                //        //}
                //        // tab-character
                //        var tab = '\u0009';
                //        if (textval.Contains(tab))
                //        {
                //            textval = textval.Replace(tab, ' ');
                //            isModified = true;
                //        }
                //        //var tab1 = '\u2192';
                //        var tab_ = Microsoft.VisualBasic.Strings.ChrW(2192);
                //        foreach (var ch in textval.ToCharArray().ToList())
                //        {
                //            //if (Microsoft.VisualBasic.Strings.AscW(ch) == 8594 || Microsoft.VisualBasic.Strings.AscW(ch) == 32)
                //            if (Microsoft.VisualBasic.Strings.AscW(ch) == 32)
                //            {
                //                textval = textval.Replace(ch, ' ');
                //                isModified = true;
                //            }
                //        }


                //        if (textval.Contains(System.Environment.NewLine))
                //        {
                //            textval = textval.Replace(System.Environment.NewLine, " ");
                //            isModified = true;
                //        }
                //        while (textval.Contains("  "))
                //        {
                //            textval = textval.Replace("  ", " ");
                //            isModified = true;
                //        }
                //    }
                //    if (isModified == true)
                //    {
                //        textnode.ReplaceWith(textval);
                //    }
                //}
                //textNodes = xdoc.Descendants("p").DescendantNodes().Cast<XNode>().Where(node => node.NodeType == XmlNodeType.Text).ToList();
                //foreach (var textnode in textNodes)
                //{
                //    var textval = textnode.ToString();
                //    if (textval != null && textval != "" && textval.Contains("  "))
                //    {
                //        while (textval.Contains("  "))
                //        {
                //            textval = textval.Replace("  ", " ");
                //        }
                //        textnode.ReplaceWith(textval);
                //    }
                //}


                return xdoc;
            }
            catch (Exception ex)
            {
                Console.WriteLine("Remove empty p tag: " + ex.Message);
                return xdoc;
            }
        }
        public XDocument Preprocessing(XDocument xdoc)
        {
            try
            {
                //Punctuation characters ".,;?!:" should not be preceded by a space character

                List<string> punctuationchar = new List<string>(new string[] { ".", ",", ";", "!", ":" });
                foreach (string punctuation in punctuationchar)
                {
                    string findval = @" " + punctuation;

                    var textNodes = xdoc.Descendants("p").DescendantNodes().Cast<XNode>().Where(node => node.NodeType == XmlNodeType.Text).ToList();
                    foreach (var textnode in textNodes)
                    {
                        var textval = textnode.ToString();
                        if (textval != null && textval != "" && textval.Contains(findval))
                        {
                            if (textval.Contains(findval + " "))
                            {
                                textval = textval.Replace(findval, punctuation);
                            }
                            else { textval = textval.Replace(findval, punctuation + " "); }
                            textnode.ReplaceWith(textval);

                        }

                        #region comment
                        //        foreach (XNode nd in ptag.Nodes().ToList())
                        //{
                        //    if (nd.NodeType == XmlNodeType.Element)
                        //    {
                        //        XElement newnd = XElement.Parse(nd.ToString());
                        //        foreach (XNode nd_ in newnd.Nodes().Where(x => x.NodeType == XmlNodeType.Text).ToList())
                        //        {
                        //            string ndstr = nd.ToString();
                        //            if (ndstr != "" && ndstr != null && ndstr.Contains(findval))
                        //            {
                        //                if (ndstr.Contains(findval + " "))
                        //                {
                        //                    ndstr = ndstr.Replace(findval, punctuation);
                        //                }
                        //                else { ndstr = ndstr.Replace(findval, punctuation + " "); }
                        //                XElement replaceelestr = XElement.Parse(ndstr);
                        //                nd.ReplaceWith(replaceelestr);
                        //            }
                        //        }
                        //    }
                        //    else if(nd.NodeType==XmlNodeType.Text)
                        //    {
                        //        string ndstr = nd.ToString();
                        //        if (ndstr != "" && ndstr != null && ndstr.Contains(findval))
                        //        {
                        //            if (ndstr.Contains(findval + " "))
                        //            {
                        //                ndstr = ndstr.Replace(findval, punctuation);
                        //            }
                        //            else { ndstr = ndstr.Replace(findval, punctuation + " "); }
                        //            nd.ReplaceWith(ndstr);
                        //        }
                        //    }

                        //}
                        #endregion
                    }
                }

                //Element 'i,b,sup,sub' begins or ends with a space

                List<string> formatlist = new List<string>(new string[] { "i", "b", "sub", "sup" });
                foreach (string fmtlist in formatlist)
                {
                    IEnumerable<XElement> ptags = from test in xdoc.Descendants("p") where (test.Value != null && test.Value != "" && test.Descendants(fmtlist).Count() > 0) select test;
                    foreach (XElement ptag in ptags)
                    {
                        IEnumerable<XElement> spacefmttags = from test in ptag.Descendants(fmtlist) where (test.Value != "" && test.Value != null && (test.Value.StartsWith(" ") || test.Value.EndsWith(" "))) select test;
                        if (spacefmttags.Count() > 0)
                        {
                            foreach (XNode nd in ptag.Nodes().Where(x => x.NodeType == XmlNodeType.Element && ((XElement)x).Name == fmtlist).ToList())
                            {
                                XElement tempnd = XElement.Parse(nd.ToString());
                                if (tempnd.Value != "" && tempnd.Value != null && tempnd.Value.StartsWith(" "))
                                {
                                    if (nd.PreviousNode != null)
                                    {
                                        if (nd.PreviousNode.NodeType == XmlNodeType.Text && nd.PreviousNode.ToString().EndsWith(" ") == false) { nd.AddBeforeSelf(" "); }
                                        else if (nd.PreviousNode.NodeType == XmlNodeType.Element && ((XElement)nd.PreviousNode).Value.ToString().EndsWith(" ") == false) { nd.AddBeforeSelf(" "); }
                                    }
                                }
                                if (tempnd.Value != "" && tempnd.Value != null && tempnd.Value.EndsWith(" "))
                                {
                                    if (nd.NextNode != null)
                                    {
                                        if (nd.NextNode.NodeType == XmlNodeType.Text && nd.NextNode.ToString().EndsWith(" ") == false) { nd.AddAfterSelf(" "); }
                                        else if (nd.NextNode.NodeType == XmlNodeType.Element && ((XElement)nd.NextNode).Value.ToString().EndsWith(" ") == false) { nd.AddAfterSelf(" "); }
                                    }
                                }
                                if (tempnd.Value == "")
                                {
                                    nd.AddAfterSelf(" ");
                                    nd.Remove();
                                }
                                if (tempnd.Value != "" && tempnd.Value != null && (tempnd.Value.StartsWith(" ") || tempnd.Value.EndsWith(" ")))
                                {
                                    XElement newnd = new XElement(fmtlist, tempnd.Value.ToString().Trim());
                                    nd.ReplaceWith(newnd);
                                }

                            }
                        }
                    }
                }

                //***************Identifying Author correspondence - 23Jul24 - Corresponding_Author
                var authcor = xdoc.Descendants("p").Where(e => e.Attribute("class") != null && e.Attribute("class").Value != "Corresponding_Author" && e.Value.Trim().Contains("Corresponding author")).ToList();
                if (authcor != null && authcor.Count() == 1)
                {
                    authcor.First().SetAttributeValue("class", "Corresponding_Author");
                }
                //**************** End of Identification
                //*************Identifing Author Footnote class for the author correspondence - 25Jun24
                IEnumerable<XElement> fntpeles = from test in xdoc.Descendants("p") where (test.Value != null && test.Value != "" && (test.Value.ToLower().Contains("authors contributed equally to this work") || test.Value.ToLower().Contains("author footnote") || test.Value.ToLower().Contains("authors have contributed equally to this work") || test.Value.ToLower().Contains("authors contributed equally")) && test.Attribute("class") != null && test.Attribute("class").Value != "Author_footnote") select test;
                while (fntpeles.Count() > 0)
                {
                    fntpeles.First().SetAttributeValue("class", "Author_footnote");
                    fntpeles = from test in xdoc.Descendants("p") where (test.Value != null && test.Value != "" && (test.Value.ToLower().Contains("authors contributed equally to this work") || test.Value.ToLower().Contains("author footnote") || test.Value.ToLower().Contains("authors have contributed equally to this work") || test.Value.ToLower().Contains("authors contributed equally")) && test.Attribute("class") != null && test.Attribute("class").Value != "Author_footnote") select test;
                }
                //*********************** end of Identification*****************

                //*************Identifing Table Footnote class for the author correspondence - 28Jun24
                fntpeles = from test in xdoc.Descendants("p") where (test.Value != null && test.Value != "" && ((test.Value.ToLower().Contains("table footnote"))) && test.Attribute("class") != null && test.Attribute("class").Value != "Table_Footnote" && test.NodesBeforeSelf().Count() > 0 && test.NodesBeforeSelf().Last().NodeType == XmlNodeType.Element && ((XElement)test.NodesBeforeSelf().Last()).Name == "table") select test;
                while (fntpeles.Count() > 0)
                {
                    fntpeles.First().SetAttributeValue("class", "Table_Footnote");
                    fntpeles = from test in xdoc.Descendants("p") where (test.Value != null && test.Value != "" && (test.Value.ToLower().Contains("table footnote")) && test.Attribute("class") != null && test.Attribute("class").Value != "Table_Footnote" && test.NodesBeforeSelf().Count() > 0 && test.NodesBeforeSelf().Last().NodeType == XmlNodeType.Element && ((XElement)test.NodesBeforeSelf().Last()).Name == "table") select test;
                }

                fntpeles = from test in xdoc.Descendants("p") where (test.Value != null && test.Value != "" && test.Attribute("class") != null && test.Attribute("class").Value != "Table_Footnote" && test.Attribute("class").Value == "Table_Legend" && test.Descendants("sup").Count() > 0 && test.NodesBeforeSelf().Count() > 0 && test.NodesBeforeSelf().Last().NodeType == XmlNodeType.Element && ((XElement)test.NodesBeforeSelf().Last()).Name == "table") select test;
                while (fntpeles.Count() > 0)
                {
                    fntpeles.First().SetAttributeValue("class", "Table_Footnote");
                    fntpeles = from test in xdoc.Descendants("p") where (test.Value != null && test.Value != "" && test.Attribute("class") != null && test.Attribute("class").Value != "Table_Footnote" && test.Attribute("class").Value == "Table_Legend" && test.Descendants("sup").Count() > 0 && test.NodesBeforeSelf().Count() > 0 && test.NodesBeforeSelf().Last().NodeType == XmlNodeType.Element && ((XElement)test.NodesBeforeSelf().Last()).Name == "table") select test;
                }
                //*********************** end of Identification*****************

                //*************Identifing Author class for the mislabeled class name - 25Jun24
                string autpat = @"(\>((((\w+\s\w+)\s*\<sup\>(.*?)\<\/sup\>),){1,}))";
                var autpeles = xdoc.Descendants("p").Where(e => e.Value != null && e.Value != "" && e.Attribute("class") != null && e.Attribute("class").Value != "Authors" && Regex.IsMatch(e.ToString(), autpat, RegexOptions.Singleline)).ToList();
                foreach (var autpele in autpeles)
                {
                    autpele.SetAttributeValue("class", "Authors");
                }
                //*********************** end of Identification*****************

                //********If para starts with "Figs" but class is "Figure_Caption" then rename is as myPara class - 28Jun24
                var figele = xdoc.Descendants("p").Where(e => e.Value != null && e.Value != "" && e.Attribute("class") != null && e.Attribute("class").Value == "Figure_Caption" && e.Value.StartsWith("Figs.")).ToList();
                foreach (var figele_ in figele)
                {
                    figele_.SetAttributeValue("class", "myPara");
                }
                //*********************** end of Rename*****************

                //************ if bold tag in Authors class then remove it - 28Jun24
                var AthBtags = xdoc.Descendants("p").Where(e => e.Attribute("class") != null && e.Attribute("class").Value == "Authors" && e.Descendants("b").Count() > 0).ToList();
                foreach (var AthBtag in AthBtags)
                {
                    foreach (var Btag in AthBtag.Descendants("b").ToList())
                    {
                        Btag.ReplaceWith(Btag.Nodes());
                    }
                }
                //*********************** end of Remove*****************

                //*********** Set Nomenclature head - 09Jul24
                var nomtags = xdoc.Descendants("p").Where(e => e.Value != null && e.Value != "" && e.Value.ToLower().Trim() == "nomenclature").ToList();
                if (nomtags != null && nomtags.Count() == 1)
                {
                    nomtags.First().SetAttributeValue("class", "Nomenclature_Head");
                }
                //*********************** end of Nomenclature******

                //************ Set Nomenclature table into def-term and def-description class as p tag - 17Jul24
                var tbleles = xdoc.Descendants("table").Where(x => x.PreviousNode != null && x.PreviousNode.NodeType == XmlNodeType.Element && ((XElement)x.PreviousNode).Name.LocalName == "p" && ((XElement)x.PreviousNode).HasAttributes && ((XElement)x.PreviousNode).Attribute("class") != null && ((XElement)x.PreviousNode).Attribute("class").Value == "Nomenclature_Head").ToList();
                // var tbleles = xdoc.Descendants("table").Where(e => e.NodesBeforeSelf() != null&& ((XElement)e.NodesBeforeSelf().Last())!=null && ((XElement)e.NodesBeforeSelf().Last()).Name.LocalName  == "p" && ((XElement)e.NodesBeforeSelf().Last()).Attribute("class")!=null &&  ((XElement)e.NodesBeforeSelf().Last()).Attribute("class").Value=="Nomenclature_Head").ToList();
                if (tbleles != null && tbleles.Count() > 0)
                {
                    foreach (var tblele in tbleles)
                    {
                        var treles = tblele.Descendants("tr").ToList();
                        if (treles != null && treles.Count() > 0)
                        {
                            foreach (var trele in treles)
                            {
                                var tdeles = trele.Descendants("td").ToList();
                                if (tdeles != null && tdeles.Count() == 2)
                                {
                                    XElement newpterm = new XElement("p", new XAttribute("class", "Def_Term"));
                                    XElement newpDes = new XElement("p", new XAttribute("class", "Def_Description"));
                                    var trmpeles = tdeles.First().Descendants("p").ToList();
                                    if (trmpeles != null && trmpeles.Count() > 0)
                                    {
                                        foreach (var trmpele in trmpeles)
                                        {
                                            newpterm.Add(trmpele.Nodes());
                                        }
                                    }
                                    trmpeles = tdeles.Last().Descendants("p").ToList();
                                    if (trmpeles != null && trmpeles.Count() > 0)
                                    {
                                        foreach (var trmpele in trmpeles)
                                        {
                                            newpDes.Add(trmpele.Nodes());
                                        }
                                    }
                                    tdeles.First().ReplaceWith(newpterm);
                                    tdeles.Last().ReplaceWith(newpDes);
                                }
                                else if (tdeles != null && tdeles.Count() == 1 && tdeles.First().Attribute("colspan") != null && tdeles.First().Attribute("colspan").Value == "2")
                                {
                                    XElement newpterm = new XElement("p", new XAttribute("class", "Def_Title"));
                                    var trmpeles = tdeles.First().Descendants("p").ToList();
                                    if (trmpeles != null && trmpeles.Count() > 0)
                                    {
                                        foreach (var trmpele in trmpeles)
                                        {
                                            newpterm.Add(trmpele.Nodes());
                                        }
                                    }
                                    tdeles.First().ReplaceWith(newpterm);
                                }
                            }
                        }
                    }
                    tbleles = xdoc.Descendants("table").Where(e => e.NodesAfterSelf() != null && ((XElement)e.NodesBeforeSelf().Last()).Name == "p" && ((XElement)e.NodesBeforeSelf().Last()).Attribute("class") != null && ((XElement)e.NodesBeforeSelf().Last()).Attribute("class").Value == "Nomenclature_Head").ToList();
                    if (tbleles != null && tbleles.Count() > 0)
                    {
                        foreach (var tblele in tbleles)
                        {
                            var treles = tblele.Descendants("tr").ToList();
                            if (treles != null && treles.Count() > 0)
                            {
                                foreach (var trele in treles)
                                {
                                    trele.ReplaceWith(trele.Nodes());
                                }
                            }
                            tblele.ReplaceWith(tblele.Nodes());
                        }
                    }
                    var deftermeles = xdoc.Descendants("p").Where(e => e.Attribute("class") != null && (e.Attribute("class").Value == "Def_Term" || e.Attribute("class").Value == "Def_Description") && e.Descendants("span").Count() > 0).ToList();
                    if (deftermeles != null && deftermeles.Count() > 0)
                    {
                        foreach (var deftermele in deftermeles)
                        {
                            var spneles = deftermele.Descendants("span").ToList();
                            if (spneles != null && spneles.Count() > 0)
                            {
                                foreach (var spnele in spneles)
                                {
                                    if (spnele.Attribute("style") != null && spnele.Attribute("style").Value.Contains("font-style:italic"))
                                    {
                                        if (spnele.Attribute("style").Value.Contains("font-style:italic; vertical-align:sub"))
                                        {
                                            XElement itlc = new XElement("i", new XElement("sub", spnele.Nodes()));
                                            spnele.ReplaceWith(itlc);
                                        }
                                        else
                                        {
                                            XElement itlc = new XElement("i", spnele.Nodes());
                                            spnele.ReplaceWith(itlc);
                                        }

                                    }
                                    if (spnele.Attribute("style") != null && spnele.Attribute("style").Value.Contains("font-style:bold"))
                                    {
                                        XElement bld = new XElement("b", spnele.Nodes());
                                        spnele.ReplaceWith(bld);
                                    }
                                    if (spnele.Attribute("style") != null && spnele.Attribute("style").Value.Contains("font-style:sub"))
                                    {
                                        XElement sub = new XElement("sub", spnele.Nodes());
                                        spnele.ReplaceWith(sub);
                                    }
                                }
                            }
                        }
                    }
                }
                //************ end of  Nomenclature table 

                //**************** check introduction in sec1 class****************
                var intropele = xdoc.Descendants("p").Where(e => e.Value != null && e.Value != "" && e.Value.ToLower().Contains("introduction") && e.Attribute("class") != null && e.Attribute("class").Value != "sec1").ToList();
                if (intropele != null && intropele.Count() > 0)
                {
                    var secintroele = xdoc.Descendants("p").Where(e => e.Attribute("class") != null && e.Attribute("class").Value == "sec1" && !String.IsNullOrEmpty(e.Value) && e.Value.ToLower().Contains("introduction")).ToList();
                    if (secintroele.Count() == 0)
                    {
                        intropele.First().SetAttributeValue("class", "sec1");
                    }

                }
                //**************** End of checking introduction ****************

                //************** change math element parent class as myPara if it name as sec - 23Jul24
                XNamespace ns = "http://www.w3.org/1998/Math/MathML";
                var mthsecs = xdoc.Descendants(ns + "math").ToList();
                if (mthsecs != null && mthsecs.Count() > 0)
                {
                    foreach (var mthsec in mthsecs)
                    {
                        if (mthsec.Parent != null && mthsec.Parent.Name == "p" && ((XElement)mthsec.Parent).Attribute("class") != null && ((XElement)mthsec.Parent).Attribute("class").Value.ToLower().StartsWith("sec"))
                        {
                            mthsec.Parent.SetAttributeValue("class", "myPara");
                        }

                    }
                }
                //************** end of the change math element

                var test_ = xdoc.Descendants("p").Where(e => e.Value != null && e.Value != "" && e.Value.Contains("Theoretically and experimentally")).ToList();
                //if (test_ != null && test_.Count() > 0)
                //{
                //    string ss = "";
                //}
                //*************** need to check ----------------------
                //*************** Abbreviation_Start and Abbreviation_end handling - 09Jul24
                //var abbstr = xdoc.Descendants("p").Where(e => e.Attribute("class") != null && e.Attribute("class").Value == "Abbreviation_Start").ToList();
                //if (abbstr != null && abbstr.Count()>0)
                //{
                //    var nextele = (XElement)abbstr.First().NodesAfterSelf();
                //    while (nextele != null && nextele.Attribute("class") != null && nextele.Attribute("class").Value != "Abbreviation_end")
                //    {
                //        if (nextele.Attribute("class").Value != "Abbreviation" && nextele.Attribute("class").Value!= "Abbreviation_Head")
                //        {
                //            nextele.SetAttributeValue("class", "Abbreviation");
                //        }
                //        nextele = (XElement)nextele.NodesAfterSelf();
                //    }
                //}
                ////*************** End of Abbreviation_Start and Abbreviation_end

                ////*************** Keyword_Start and Keyword_End handling - 09Jul24
                //var keystr = xdoc.Descendants("p").Where(e => e.Attribute("class") != null && e.Attribute("class").Value == "Keyword_Start").ToList();
                //if (abbstr != null && abbstr.Count() > 0)
                //{
                //    var nextele = (XElement)abbstr.First().NodesAfterSelf();
                //    while (nextele != null && nextele.Attribute("class") != null && nextele.Attribute("class").Value != "Keyword_End")
                //    {
                //        if (nextele.Attribute("class").Value != "Keyword" && nextele.Attribute("class").Value != "Keyword_End")
                //        {
                //            nextele.SetAttributeValue("class", "Keyword");
                //        }
                //        nextele = (XElement)nextele.NodesAfterSelf();
                //    }
                //}
                //*************** End of Keyword_Start and Keyword_End

                #region trim space
                foreach (XElement xEle in xdoc.XPathSelectElements("//p[@class='sec1']").ToList())
                {
                    if (xEle.Nodes().Count() > 0 && xEle.Nodes().First().NodeType == XmlNodeType.Text)
                    {
                        if (xEle.Nodes().First().ToString() == " ") { xEle.Nodes().First().Remove(); }
                        else
                        {
                            while (xEle.Nodes().First().ToString().StartsWith(' '))
                            {
                                xEle.Nodes().First().ReplaceWith(xEle.Nodes().First().ToString().TrimStart(' '));
                            }
                        }
                    }
                    if (xEle.Nodes().Count() > 0 && xEle.Nodes().Last().NodeType == XmlNodeType.Text)
                    {
                        if (xEle.Nodes().Last().ToString() == " ") { xEle.Nodes().Last().Remove(); }
                        else
                        {
                            while (xEle.Nodes().Last().ToString().EndsWith(' '))
                            {
                                xEle.Nodes().Last().ReplaceWith(xEle.Nodes().Last().ToString().TrimEnd(' '));
                            }
                        }
                    }
                }
                #endregion 

                return xdoc;
            }
            catch (Exception ex)
            {
                Console.WriteLine("Preprocessing: " + ex.Message);
                return xdoc;
                throw;
            }
        }

        public static string GetDatafromJson(string JPath, string sClient, string sInputText)
        {
            JXMLData objPre = new JXMLData();
            List<Common> objComm = new List<Common>();
            string jsonText = File.ReadAllText(JPath);
            objPre = JsonConvert.DeserializeObject<JXMLData>(jsonText);
            for (int I = 0; I < objPre.XMLData.Common.Count; I++)
            {
                if (objPre.XMLData.Common[I].Name == sInputText && objPre.XMLData.Common[I].Client.ToLower() == sClient.ToLower())
                {
                    return objPre.XMLData.Common[I].Value;
                }
            }

            return null;
        }

        public static XElement GetTrimedElement(XElement inputele, bool isTitle = false, bool isEntry = false)
        {
            try
            {
                var nobreakspace = Microsoft.VisualBasic.Strings.ChrW(160);
                var thinspace = Microsoft.VisualBasic.Strings.ChrW(2009);
                var enspace = Microsoft.VisualBasic.Strings.ChrW(2002);
                var emspace = Microsoft.VisualBasic.Strings.ChrW(2003);
                List<char> spacelist = new List<char>(new char[] { nobreakspace, thinspace, enspace, emspace });
                if (inputele.Value != null && inputele.Value != "")
                {
                    foreach (var space in spacelist)
                    {
                        int cnt = 0;
                        foreach (XNode nd in inputele.Nodes().Where(x => x.NodeType == XmlNodeType.Text).ToList())
                        {
                            var ndval = nd.ToString();
                            bool issp = false;
                            foreach (var ch in ndval.ToCharArray().ToList())
                            {
                                cnt++;
                                if (Microsoft.VisualBasic.Strings.AscW(ch) == space)
                                {
                                    ndval = ndval.Replace(ch, ' ');
                                    issp = true;
                                }
                            }
                            if (issp == true) { nd.ReplaceWith(ndval); }
                        }

                    }
                }
                int ndcnt = 0;
                int ndtotcnt = inputele.Nodes().Where(x => x.NodeType == XmlNodeType.Text).Count();
                if (isEntry == false)
                {
                    foreach (XNode nd in inputele.Nodes().Where(x => x.NodeType == XmlNodeType.Text).ToList())
                    {
                        ndcnt++;
                        if (ndcnt == 1 && ndcnt < ndtotcnt) { nd.ReplaceWith(nd.ToString().TrimStart()); }
                        if (ndcnt > 1 && ndcnt == ndtotcnt) { nd.ReplaceWith(nd.ToString().TrimEnd()); }
                        if (ndcnt == 1 && ndcnt == ndtotcnt) { nd.ReplaceWith(nd.ToString().Trim()); }
                    }
                }
                if (isEntry == true)
                {
                    IEnumerable<XNode> mynd = from test in inputele.Nodes() where (test.NodeType == XmlNodeType.Text) select test;
                    if (mynd.Count() > 0)
                    {
                        foreach (XNode nd in inputele.Nodes().Where(x => x.NodeType == XmlNodeType.Text).ToList())
                        {
                            ndcnt++;
                            if (ndcnt == 1 && ndcnt < ndtotcnt) { nd.ReplaceWith(nd.ToString().TrimStart()); }
                            if (ndcnt > 1 && ndcnt == ndtotcnt) { nd.ReplaceWith(nd.ToString().TrimEnd()); }
                            if (ndcnt == 1 && ndcnt == ndtotcnt) { nd.ReplaceWith(nd.ToString().Trim()); }
                        }
                    }
                    else
                    {
                        if (inputele.Descendants("span").Count() > 0 && inputele.Value.ToString().Trim() != null && inputele.Value.ToString().Trim() != "")
                        {
                            IEnumerable<XElement> myspnnd = from test in inputele.Descendants("span") select test;
                            if (myspnnd.Count() == 1)
                            {
                                if (inputele.Value.ToString().Trim() == myspnnd.First().Value.ToString().Trim())
                                {
                                    ndcnt = 0;
                                    ndtotcnt = myspnnd.First().Nodes().Where(x => x.NodeType == XmlNodeType.Text).Count();
                                    foreach (XNode nd in myspnnd.First().Nodes().Where(x => x.NodeType == XmlNodeType.Text).ToList())
                                    {
                                        ndcnt++;
                                        if (ndcnt == 1 && ndcnt < ndtotcnt) { nd.ReplaceWith(nd.ToString().TrimStart()); }
                                        if (ndcnt > 1 && ndcnt == ndtotcnt) { nd.ReplaceWith(nd.ToString().TrimEnd()); }
                                        if (ndcnt == 1 && ndcnt == ndtotcnt) { nd.ReplaceWith(nd.ToString().Trim()); }
                                    }
                                }
                            }
                        }
                    }
                }


                if (isTitle == true)
                {
                    ndcnt = 0;
                    ndtotcnt = inputele.Nodes().Where(x => x.NodeType == XmlNodeType.Text).Count();
                    foreach (XNode nd in inputele.Nodes().Where(x => x.NodeType == XmlNodeType.Text).ToList())
                    {
                        ndcnt++;
                        string ndval = nd.ToString().Trim();
                        if (ndcnt == ndtotcnt && ndval != null && ndval != "" && ndval.EndsWith(".")) { nd.ReplaceWith(ndval.Substring(0, ndval.Length - 1)); }
                    }
                }
                return inputele;
            }
            catch (Exception ex)
            {
                Console.WriteLine("trimed element: " + ex.Message);
                return inputele;
            }
        }

        public XDocument GetInitialCleanUp(XDocument root)
        {
            try
            {

                //var xmldoc = XDocument.Parse(root.ToString(),System.Xml.Linq.LoadOptions.PreserveWhitespace);

                // --- start: -- Removing unwanted tag 

                root.Descendants().Where(e => e.Name.LocalName == "p" && ((string)e.Attribute("class") == "Normal" || (string)e.Attribute("class") == "No Spacing") && !e.HasElements && string.IsNullOrWhiteSpace((string)e)).Remove();

                // --- End: -- Removing unwanted tag 

                // --- start: -- seperating front, body , back tags 

                XElement NewRoot = root.Root;
                XElement ANewRoot = null;
                foreach (var tag in GlobalV.lstConsecutiveTags)
                {
                    ANewRoot = MergeConsecutiveTags(NewRoot, tag);
                }

                var s1tles = NewRoot.Descendants("p").Where(e => e.Attribute("class") != null && e.Attribute("class").Value == "s1").ToList();
                if (s1tles != null && s1tles.Count() > 0)
                {
                    foreach (var s1tle in s1tles)
                    {
                        s1tle.SetAttributeValue("class", "sec1");
                    }
                }
                var s2tles = NewRoot.Descendants("p").Where(e => e.Attribute("class") != null && e.Attribute("class").Value == "s2").ToList();
                if (s2tles != null && s2tles.Count() > 0)
                {
                    foreach (var s2tle in s2tles)
                    {
                        s2tle.SetAttributeValue("class", "sec2");
                    }
                }

                XElement tailTag = new XElement("tail");
                XElement BodyTag = new XElement("body");
                XElement headTag = new XElement("head");
                var ABMelementsToWrap = NewRoot.Elements().SkipWhile(e => (string)e.Attribute("class") != "Reference_Head" && (string)e.Attribute("class") != "Reference").ToList();
                foreach (var element in ABMelementsToWrap)
                {
                    tailTag.Add(element);
                    element.Remove();
                }
                NewRoot.Add(tailTag);

                var seceles = tailTag.Descendants("p").Where(e => e.Attribute("class") != null && e.Attribute("class").Value.ToLower() != "reference" && e.PreviousNode != null && e.NextNode != null && e.PreviousNode.NodeType == XmlNodeType.Element && e.NextNode.NodeType == XmlNodeType.Element && ((XElement)e.PreviousNode).Attribute("class") != null && ((XElement)e.NextNode).Attribute("class") != null && ((XElement)e.PreviousNode).Attribute("class").Value.ToLower() == "reference" && ((XElement)e.NextNode).Attribute("class").Value.ToLower() == "reference").ToList();
                if (seceles != null && seceles.Count() > 0)
                {
                    foreach (var secele in seceles)
                    {
                        secele.SetAttributeValue("class", "Reference");
                    }
                }
                var BodyelementsToWrap = root.Root.Elements().SkipWhile(e => (string)e.Attribute("class") != "sec1").ToList();
                var flag = 0;
                foreach (var element in BodyelementsToWrap)
                {
                    string introStr = Regex.Replace(element.Value.Trim().ToLower(), @"[^a-zA-Z]", string.Empty);
                    if (flag == 0 && string.Equals(introStr, "introduction"))
                    {
                        flag = 1;
                    }
                    if (flag == 1 && element.Name.LocalName != "tail")
                    {
                        BodyTag.Add(element);
                        element.Remove();
                    }
                }
                if (!BodyTag.HasElements)
                {
                    foreach (var element in BodyelementsToWrap)
                    {
                        if (element.Name.LocalName != "tail")
                        {
                            BodyTag.Add(element);
                            element.Remove();
                        }
                    }
                }

                tailTag.AddBeforeSelf(BodyTag);
                var AHelementsToWrap = root.Root.Elements().ToList();
                foreach (var element in AHelementsToWrap)
                {
                    if (element.Name != "tail" && element.Name != "body")
                    {
                        headTag.Add(element);
                        element.Remove();
                    }
                }
                IEnumerable<XElement> figcap = from test in tailTag.Descendants("p") where (test.Attribute("class") != null && test.Attribute("class").Value == "Figure_Caption") select test;
                while (figcap.Count() > 0)
                {
                    headTag.Add(figcap.First());
                    figcap.First().Remove();

                    figcap = from test in tailTag.Descendants("p") where (test.Attribute("class") != null && test.Attribute("class").Value == "Figure_Caption") select test;
                }

                int figloop = 0;
                figcap = from test in BodyTag.Descendants("p") where (test.Attribute("class") != null && test.Attribute("class").Value == "Figure_Caption") select test;
                while (figcap.Count() > 0)
                {
                    figloop++;
                    if (figloop == 1000) { break; }
                    string figduplicatepatten = @"((^Figure \d+[a-z]+)|(^Figure \d+\([a-z]+)|(^Figures \d+\([a-z]+))";
                    string figval = figcap.First().Value.ToString().Trim();
                    if (Regex.IsMatch(figval, figduplicatepatten, RegexOptions.Singleline))
                    {
                        figcap.First().Attribute("class").Value = "myPara";
                    }

                    figcap = from test in BodyTag.Descendants("p") where (test.Attribute("class") != null && test.Attribute("class").Value == "Figure_Caption") select test;
                }
                IEnumerable<XElement> highlighteles = from test in tailTag.Descendants("p") where (test.Attribute("class") != null && test.Attribute("class").Value == "Highlights_Head") select test;
                if (highlighteles.Count() > 0)
                {
                    int highpid = 0;
                    int endpid = 0;
                    if (highlighteles.First().Attribute("pid") != null) { highpid = int.Parse(highlighteles.First().Attribute("pid").Value); }
                    if (tailTag.Descendants("p").Last().Attribute("pid") != null) { endpid = int.Parse(tailTag.Descendants("p").Last().Attribute("pid").Value); }
                    if (highpid > 0 && endpid > 0 && highpid < endpid)
                    {
                        headTag.Add(GetTrimedElement(highlighteles.First()));
                        highpid += 1;
                        IEnumerable<XElement> hlparaeles = from test in tailTag.Descendants("p") where (test.Attribute("pid") != null && int.Parse(test.Attribute("pid").Value) == highpid && test.Attribute("class") != null && (test.Attribute("class").Value == "myPara" || test.Attribute("class").Value == "List_Level1") && highpid <= endpid) select test;
                        while (hlparaeles.Count() > 0)
                        {
                            headTag.Add(GetTrimedElement(hlparaeles.First()));
                            hlparaeles.First().Remove();
                            highpid += 1;
                            hlparaeles = from test in tailTag.Descendants("p") where (test.Attribute("pid") != null && int.Parse(test.Attribute("pid").Value) == highpid && test.Attribute("class") != null && (test.Attribute("class").Value == "myPara" || test.Attribute("class").Value == "List_Level1") && highpid <= endpid) select test;
                        }
                        highlighteles.First().Remove();
                    }
                }

                var abbtags = headTag.Descendants("p").Where(e => e.Attribute("class") != null && e.Attribute("class").Value != "Abbreviation" && e.Value != null && e.Value != "" && e.Value.Trim().StartsWith("Abbreviations: ")).ToList();
                if (abbtags != null && abbtags.Count() > 0)
                {
                    foreach (var abbtag in abbtags)
                    {
                        abbtag.SetAttributeValue("class", "Abbreviation");
                    }
                }
                BodyTag.AddBeforeSelf(headTag);


                var TableTags = root.Descendants().Where(e => (string)e.Attribute("class") == "Table_Caption").ToList();
                var tbltags = root.Descendants().Where(e => e.Name == "table").ToList();

                var TableReg = new Regex($@"Table\s*\.?\s*(?<num>\d+)\s*\.?\s*", RegexOptions.IgnoreCase);

                if (TableTags.Count() == 0 && tbltags.Count() > 0)
                {
                    foreach (var tbltag in tbltags)
                    {
                        if (tbltag.PreviousNode != null)
                        {
                            var prevtag = tbltag.PreviousNode as XElement;
                            if (prevtag.Attribute("class") != null && prevtag.Attribute("class").Value.ToString() != "Table_Caption" && TableReg.Match(prevtag.Value.ToString().Trim()).Success)
                            {
                                prevtag.SetAttributeValue("class", "Table_Caption");
                            }
                        }
                    }
                }
                IEnumerable<XElement> emptptag = from test in root.Descendants("p") where (test.Value.ToString().Trim() == null || test.Value.ToString().Trim() == "") select test;
                while (emptptag.Count() > 0)
                {
                    emptptag.First().Remove();
                    emptptag = from test in root.Descendants("p") where (test.Value.ToString().Trim() == null || test.Value.ToString().Trim() == "") select test;
                }
                return root;
            }
            catch (Exception ex)
            {
                Console.WriteLine("initial cleanup: " + ex.Message);

                return root;
            }
        }
        public XElement MergeConsecutiveTags(XElement root, string tag)
        {
            try
            {
                var nodes = root.Nodes().ToList();
                for (int i = 0; i < nodes.Count - 1; i++)
                {
                    var current = nodes[i] as XElement;
                    if (current != null && current.Name == tag && !current.HasElements)
                    {
                        while (i + 1 < nodes.Count && nodes[i + 1] is XElement next && next != null && next.Name == tag && !next.HasElements)
                        {
                            current.Value += next.Value;
                            next.Remove();
                            nodes.RemoveAt(i + 1);
                        }
                    }
                }
                foreach (var element in root.Elements())
                {
                    MergeConsecutiveTags(element, tag);
                }
                return root;
            }
            catch (Exception ex)
            {
                Console.WriteLine("Merge consecutive tags: " + ex.Message);
                return root;
            }
        }

        public XElement StructureSectionRecursively(XElement root, int num)
        {
            try
            {
                var sections = root.Descendants($"ce_section{num}").ToList();
                if (sections.Count() > 0)
                {
                    int gID = 0;
                    foreach (XElement element in root.Elements())
                    {
                        if (element.Name == $"ce_section{num}")
                        {
                            gID++;
                        }
                        element.SetAttributeValue("gID", gID);
                    }
                    for (int gid = 1; gid <= gID; gid++)
                    {
                        var elements = root.DescendantsAndSelf().Where(e => (int?)e.Attribute("gID") == gid).Skip(1).ToList();
                        var FirstElement = root.DescendantsAndSelf().Where(e => (int?)e.Attribute("gID") == gid).FirstOrDefault();
                        foreach (var element in elements)
                        {
                            FirstElement.Add(element);

                        }
                        elements.Remove();
                        FirstElement.DescendantsAndSelf().Attributes("gID").ToList().Remove();
                        var innerSec = StructureSectionRecursively(FirstElement, num + 1);
                    }
                }
                return root;
            }
            catch (Exception ex)
            {
                var err = ex;
                return root;
            }
        }

        public static XElement eqnconvert(OfficeMath omath, Aspose.Words.Document docst)
        {
            try
            {
                Aspose.Words.Document doc = new Aspose.Words.Document();
                NodeImporter importer = new NodeImporter(docst, doc, ImportFormatMode.KeepSourceFormatting);
                Node newNode = importer.ImportNode(omath, true);
                doc.FirstSection.Body.FirstParagraph.AppendChild(newNode);
                MemoryStream stream = new MemoryStream();
                HtmlSaveOptions options = new HtmlSaveOptions { OfficeMathOutputMode = HtmlOfficeMathOutputMode.MathML };
                doc.Save(stream, options);
                stream.Position = 0;
                string mathout = MainConversion.GenerateStringfromSteam(stream);
                XDocument xmath = XDocument.Parse(mathout);
                XmlNamespaceManager oManager = new XmlNamespaceManager(new NameTable());
                oManager.AddNamespace("xxx", "http://www.w3.org/1998/Math/MathML");
                XElement newmath = xmath.XPathSelectElement("//xxx:math", oManager);
                return newmath;
            }
            catch (Exception ex)
            {
                var err = ex.Message;
                return null;
            }

        }
        public static XElement tableconvert(Table table, Aspose.Words.Document docst)
        {
            try
            {
                Aspose.Words.Document doc = new Aspose.Words.Document();
                NodeImporter importer = new NodeImporter(docst, doc, ImportFormatMode.KeepSourceFormatting);
                Node newNode = importer.ImportNode(table, true);
                doc.FirstSection.Body.AppendChild(newNode);
                MemoryStream stream = new MemoryStream();
                //HtmlSaveOptions options = new HtmlSaveOptions() { SaveFormat = SaveFormat.Html };
                #region xslttranform
                MemoryStream steam1 = new MemoryStream();
                OoxmlSaveOptions optWML = new OoxmlSaveOptions();
                optWML.SaveFormat = SaveFormat.FlatOpc;
                doc.Save(steam1, optWML);
                steam1.Position = 0;
                string mathout1 = GenerateStringfromSteam(steam1);
                string TempPath = Path.GetTempFileName();
                File.WriteAllText(TempPath, mathout1);
                WordML wml = new WordML(ref _pathinfo);

                XDocument xTabl = null;
                if (_pathinfo.Client.ToUpper() == "JATS14")
                {
                    xTabl = DocUtility.XSLTTransform(wml.ExtractXML(TempPath, 1, 1, false, false, false, ExportXml.XmlType.JATS_14), Path.Combine(_pathinfo.SupportingFilesPath, "WMLtoXML.xsl"));
                }
                else
                {
                    xTabl = DocUtility.XSLTTransform(wml.ExtractXML(TempPath, 1, 1, false, false, false, ExportXml.XmlType.JATS_ACS), Path.Combine(_pathinfo.SupportingFilesPath, "WMLtoXML.xsl"));
                }
                if (xTabl != null)
                {
                    XElement xTb = xTabl.XPathSelectElement("//tgroup");
                    if (xTabl != null)
                    {
                        xTabl.Root.ReplaceWith(xTb);
                    }
                    TableProcess(ref xTabl, DocUtility.TableType.CALS, DocUtility.CellAlign.Cell, DocUtility.ColumnWidthType.Percentage);
                }
                if (xTabl != null && xTabl.Root.Name.LocalName == "tgroup")
                {
                    return new XElement("table", xTabl.Root);
                }
                #endregion


                //HtmlSaveOptions options = new HtmlSaveOptions(SaveFormat.Html)
                //{
                //    ImageSavingCallback = new HandleImageSaving(stream)                   
                //};
                //options.ExportListLabels = ExportListLabels.ByHtmlTags;
                //doc.Save(stream, options);
                //stream.Position = 0;
                //string mathout = GenerateStringfromSteam(stream);
                //Match mat = Regex.Match(mathout, $@"<html>.*</html>");
                //if (mat.Success)
                //{
                //    mathout = mat.Value;
                //}
                //XDocument xmath = XDocument.Parse(mathout);
                //XElement newmath = xmath.XPathSelectElement("//table");
                //return newmath;
                return null;
            }
            catch (Exception ex)
            {
                var err = ex.Message;
                return null;
            }
        }
        public class HandleImageSaving : IImageSavingCallback
        {
            private readonly MemoryStream _stream;
            public HandleImageSaving(MemoryStream stream)
            {
                _stream = stream;
            }
            public void ImageSaving(ImageSavingArgs args)
            {
                args.ImageStream = _stream;
                args.KeepImageStreamOpen = true;
            }
        }

        public static string GenerateStringfromSteam(Stream s)
        {
            StreamReader reader = new StreamReader(s);
            return reader.ReadToEnd();
        }
        public Stream GenerateStreamFromString(string s)
        {
            var stream = new MemoryStream();
            var writer = new StreamWriter(stream);
            writer.Write(s);
            writer.Flush();
            stream.Position = 0;
            return stream;
        }
        public string sanitizedxml(XDocument xDoc)
        {
            try
            {
                StringBuilder sanitizedXml = new StringBuilder();

                var xmldoc = new XmlDocument();
                xmldoc.Load(xDoc.CreateReader());


                // Iterate through each character in the XML document
                foreach (char c in xmldoc.InnerXml)
                {
                    // Check if the character is a valid XML character
                    if (XmlConvert.IsXmlChar(c))
                    {
                        // If the character is valid, append it to the sanitized XML content
                        sanitizedXml.Append(c);
                    }
                    else
                    {
                        // If the character is invalid, replace it with a valid replacement character
                        sanitizedXml.Append(' '); // Or any other valid replacement character
                    }
                }
                return sanitizedXml.ToString();
            }
            catch (Exception ex)
            {
                var err = ex.Message;
                return xDoc.ToString();
            }

        }

        public class tags
        {
            public string name { get; set; }
            public string fontName { get; set; }
            public List<string> lstFormatTag { get; set; }
            string _content;
            public string content
            {
                get { return _content; }
                set
                {
                    _content = value.Replace("\f", "");
                }
            }
            public XElement mathnode { get; set; }
            public XElement notesnode { get; set; }
        }
        public class references
        {
            public static string RefmainLabel = string.Empty;
            public static bool isContainsGroupRef = false;
            public class RefItem
            {
                public string refml { get; set; }
                public string refout { get; set; }
                [JsonProperty("@id")]
                public string id { get; set; }
                public string arsmlver { get; set; }
                public string refin { get; set; }
            }

            public class Root
            {
                public string noml { get; set; }
                public List<RefItem> ref_items { get; set; }
                public string reftype { get; set; }
            }
            public class DARoot
            {
                [JsonProperty("@context")]
                public string context { get; set; }
                [JsonProperty("@type")]
                public string type { get; set; }

                [JsonProperty("edm:title")]
                public string edmtitle { get; set; }

                [JsonProperty("pub:editorialManagerManuscriptId")]
                public string pubeditorialManagerManuscriptId { get; set; }

                [JsonProperty("pub:partOfJournalGroup")]
                public List<PubPartOfJournalGroup> pubpartOfJournalGroup { get; set; }

                [JsonProperty("pub:researchDataAvailability")]
                public PubResearchDataAvailability pubresearchDataAvailability { get; set; }

                [JsonProperty("edm:hasAuthor")]
                public List<EdmHasAuthor> edmhasAuthor { get; set; }
            }
            public class PubResearchDataAvailability
            {
                [JsonProperty("pub:availabilityStatus")]
                public string pubavailabilityStatus { get; set; }

                [JsonProperty("edm:label")]
                public string edmlabel { get; set; }
            }
            public class OrcidRoot
            {
                [JsonProperty("ESubmission-ID")]
                public string ESubmissionID { get; set; }

                [JsonProperty("orcid-info")]
                public List<OrcidInfo> orcidinfo { get; set; }
            }
            public class OrcidInfo
            {
                [JsonProperty("e-address")]
                public string eaddress { get; set; }

                [JsonProperty("given-name")]
                public string givenname { get; set; }
                public string orcid { get; set; }
                public string surname { get; set; }
            }
            public async Task<IRestResponse> httpreq(string input)
            {
                try
                {
                    //string api = GlobalV.referenceapi;// @"https://sps-apps.sps.co.in/refconv";
                    string api = GlobalV.referenceapi;// @"https://sps-apps.straive.com/refconv";
                    ServicePointManager.ServerCertificateValidationCallback = new System.Net.Security.RemoteCertificateValidationCallback(delegate { return true; });
                    ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls12 | SecurityProtocolType.Tls11 | SecurityProtocolType.Tls;
                    RestClient client = new RestClient(api);
                    client.Timeout = -1;
                    var request = new RestRequest(Method.POST);

                    request.AddHeader("Content-Type", "text/plain");
                    request.AddParameter("text/plain", input, ParameterType.RequestBody);

                    IRestResponse response = client.Execute(request);


                    return response;

                }
                catch (Exception ex)
                {
                    var err = ex.Message;
                    return null;
                }
            }
            public async Task<IRestResponse> Httpreq2(string input)
            {
                try
                {
                    var NODIoptions = "https://nodi.straive.com";
                    var NODIclient = new RestClient(NODIoptions);
                    var NODIrequest = new RestRequest("/csl-client/CSLXMLinput", Method.POST);
                    NODIrequest.AddHeader("Content-Type", "application/x-www-form-urlencoded");
                    NODIrequest.AddParameter("content", @$"{input}");
                    //NODIrequest.AddParameter("cslstyle", "apa-7th-edition-withoutsort");
                    //NODIrequest.AddParameter("cslstyle", "jats-acs-withoutsort");// "pnas-1-withoutsort");
                    NODIrequest.AddParameter("customer", "elsevier");
                    IRestResponse NODIresponse = NODIclient.Execute(NODIrequest);
                    return NODIresponse;

                }
                catch (Exception ex)
                {
                    var err = ex.Message;
                    return null;
                }
            }

            public class APIValidation
            {
                public static string ACSClient_Validation_API(string XML)
                {
                    try
                    {
                        var options = new RestClient(GlobalV.acsserver);
                        options.Timeout = -1;
                        ServicePointManager.SecurityProtocol = (SecurityProtocolType)768 | (SecurityProtocolType)3072;
                        var request = new RestRequest(Method.POST);
                        request.AddHeader("Content-Type", "application/json");
                        var fileBytes = File.ReadAllBytes(XML);
                        string encode = Convert.ToBase64String(fileBytes);
                        string body = JsonConvert.SerializeObject(new
                        {
                            pri_id = "servicecheck",
                            sec_id = "reedreese",
                            cvInputContent = encode
                        });
                        request.AddParameter("application/json", body, ParameterType.RequestBody);
                        IRestResponse response = options.Execute(request);
                        string LogPath = Program._fileName.Replace("_out.xml", "_ACSClient_Validation.log");
                        File.WriteAllText(LogPath, response.Content);
                        return response.Content;
                    }
                    catch
                    {
                        Console.WriteLine("Error: While fetching datas from ACSClient_Validation_API.\n");
                        return "";
                    }
                }
                public static string JATS14MSCTYPE()
                {
                    try
                    {
                        var options = new RestClient(GlobalV.jats14MSCTYPELlk);
                        options.Timeout = -1;
                        ServicePointManager.SecurityProtocol = (SecurityProtocolType)768 | (SecurityProtocolType)3072;
                        var request = new RestRequest(Method.GET);
                        request.AddHeader("Content-Type", "application/json");
                        IRestResponse response = options.Execute(request);
                        return response.Content;
                    }
                    catch
                    {
                        Console.WriteLine("Error: While fetching datas from JATS14MSCTYPE.\n");
                        return "";
                    }
                }
                public static string ACSClient_Validation_API_Old(string XML)
                {
                    try
                    {
                        var options = new RestClient(GlobalV.acsserver);
                        options.Timeout = -1;
                        ServicePointManager.SecurityProtocol = (SecurityProtocolType)768 | (SecurityProtocolType)3072;
                        var request = new RestRequest(Method.POST);
                        request.AddHeader("Content-Type", "application/json");
                        var fileBytes = File.ReadAllBytes(XML);
                        string encode = Convert.ToBase64String(fileBytes);
                        string body = JsonConvert.SerializeObject(new
                        {
                            pri_id = "test",
                            sec_id = "123",
                            cvInputContent = encode
                        });
                        request.AddParameter("application/json", body, ParameterType.RequestBody);
                        IRestResponse response = options.Execute(request);
                        string LogPath = Program._fileName.Replace("_out.xml", "_ACSClient_Validation.log");
                        File.WriteAllText(LogPath, response.Content);
                        return response.Content;
                    }
                    catch
                    {
                        Console.WriteLine("Error: While fetching datas from ACSClient_Validation_API.\n");
                        return "";
                    }
                }
                public static string DTD_Validation_API(string XML)
                {
                    try
                    {
                        string LogPath = Program._fileName.Replace("_out.xml", "_ACSDTD_Validation.log");
                        var client = new RestClient(GlobalV.dtdserver);
                        //ServicePointManager.SecurityProtocol = (SecurityProtocolType)768 | (SecurityProtocolType)3072;
                        client.Timeout = -1;
                        var request = new RestRequest(Method.POST);
                        string filepath = Program._fileName.Replace("_out.xml", "_one.xml");
                        request.AddHeader("Content-Type", "application/json");
                        var fileBytes = File.ReadAllBytes(XML);
                        string encode = Convert.ToBase64String(fileBytes);
                        string body = JsonConvert.SerializeObject(new
                        {
                            filename = Path.GetFileName(filepath),
                            filecontent = encode
                        });
                        request.AddParameter("application/json", body, ParameterType.RequestBody);
                        IRestResponse response = client.Execute(request);
                        if (response.StatusCode == HttpStatusCode.OK)
                        {
                            dynamic api = JObject.Parse(response.Content);
                            string Log = api.result;
                            string returnValue = Base64Decode(Log);
                            if (File.Exists(LogPath))
                            {
                                File.Delete(LogPath);
                            }
                            if (returnValue != null)
                            {
                                File.AppendAllLines(LogPath, new List<string> { returnValue });
                            }
                        }
                        return response.Content;
                    }
                    catch
                    {
                        Console.WriteLine("Error: While fetching datas from DTD_Validation_API.\n");
                        return "";
                    }
                }

                public static string JATS14SPIX_Validation_API(string XML)
                {
                    try
                    {
                        string LogPath = Program._fileName.Replace("_out.xml", "_JATS14Spix_Validation.log");
                        var  client = new RestClient(GlobalV.jatsspixserver);
                        client.Timeout = -1;
                        var request = new RestRequest(Method.POST);
                        string filepath = Program._fileName.Replace("_out.xml", "_one.xml");
                        request.AddHeader("Content-Type", "application/json");
                        string strContents = System.IO.File.ReadAllText(XML);
                        string body = JsonConvert.SerializeObject(new
                        {
                            xml = strContents,
                            clientName = "ACSEE",
                            stage = "ED"
                        });
                        request.AddParameter("application/json", body, ParameterType.RequestBody);
                        IRestResponse response = client.Execute(request);
                        if (response.StatusCode == HttpStatusCode.OK)
                        {
                            dynamic api = JObject.Parse(response.Content);
                            string Log = api.remarks;
                            if (File.Exists(LogPath))
                            {
                                File.Delete(LogPath);
                            }
                            if (Log != null)
                            {
                                File.AppendAllLines(LogPath, new List<string> { Log });
                            }
                        }
                        return response.Content;
                    }
                    catch
                    {
                        Console.WriteLine("Error: While fetching datas from JATS14SPIX_Validation_API.\n");
                        return "";
                    }
                }

                public static string JATS14DTD_Validation_API(string XML)
                {
                    try
                    {
                        string LogPath = Program._fileName.Replace("_out.xml", "_JATS14DTD_Validation.log");
                        var client = new RestClient(GlobalV.jats14dtdserver);
                        client.Timeout = -1;
                        var request = new RestRequest(Method.POST);
                        string filepath = Program._fileName.Replace("_out.xml", "_one.xml");
                        request.AddHeader("Content-Type", "application/json");
                        string strContents = System.IO.File.ReadAllText(XML);
                        string body = JsonConvert.SerializeObject(new
                        {
                            xml = strContents
                        });
                        request.AddParameter("application/json", body, ParameterType.RequestBody);
                        IRestResponse response = client.Execute(request);
                        if (response.StatusCode == HttpStatusCode.OK)
                        {
                            dynamic api = JObject.Parse(response.Content);
                            string Log = api.remarks;
                            if (File.Exists(LogPath))
                            {
                                File.Delete(LogPath);
                            }
                            if (Log != null)
                            {
                                File.AppendAllLines(LogPath, new List<string> { Log });
                            }
                        }
                        return response.Content;
                    }
                    catch
                    {
                        Console.WriteLine("Error: While fetching datas from JATS14DTD_Validation_API.\n");
                        return "";
                    }
                }

                public static string FrontiersSPIX_Validation_API(string XML)
                {
                    try
                    {
                        string LogPath = Program._fileName.Replace("_out.xml", "_FrontiersSpix_Validation.log");
                        ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls12;
                        var client = new RestClient(GlobalV.Frontierspixserver);
                        client.Timeout = -1;
                        var request = new RestRequest(Method.POST);
                        string filepath = Program._fileName.Replace("_out.xml", "_one.xml");
                        request.AddHeader("Content-Type", "multipart/form-data");
                        request.AddFile("file", filepath);
                        IRestResponse response = client.Execute(request);
                        if (response.StatusCode == HttpStatusCode.OK)
                        {
                            string Log = response.Content;
                            if (File.Exists(LogPath))
                            {
                                File.Delete(LogPath);
                            }
                            if (Log != null)
                            {
                                File.AppendAllLines(LogPath, new List<string> { Log });
                            }
                        }
                        return response.Content;
                    }
                    catch
                    {
                        Console.WriteLine("Error: While fetching datas from FrontiersSPIX_Validation_API.\n");
                        return "";
                    }
                }

                public static string FrontiersDTD_Validation_API(string XML)
                {
                    try
                    {
                        string LogPath = Program._fileName.Replace("_out.xml", "_FrontiersDTD_Validation.log");
                        var client = new RestClient(GlobalV.Frontierdtdserver);
                        client.Timeout = -1;
                        var request = new RestRequest(Method.POST);
                        string filepath = Program._fileName.Replace("_out.xml", "_one.xml");
                        request.AddHeader("Content-Type", "multipart/form-data");
                        request.AddFile("file", filepath);
                        IRestResponse response = client.Execute(request);
                        if (response.StatusCode == HttpStatusCode.OK)
                        {
                            string Log = response.Content;
                            if (File.Exists(LogPath))
                            {
                                File.Delete(LogPath);
                            }
                            if (Log != null)
                            {
                                File.AppendAllLines(LogPath, new List<string> { Log });
                            }
                        }
                        return response.Content;
                    }
                    catch
                    {
                        Console.WriteLine("Error: While fetching datas from FrontiersDTD_Validation_API.\n");
                        return "";
                    }
                }

                public static string SPIX_Validation_API(string XML)
                {
                    try
                    {
                        string spixLogPath = Program._fileName.Replace("_out.xml", "_Spix_Validation.log");
                        ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls12;
                       // ServicePointManager.SecurityProtocol = (SecurityProtocolType)768 | (SecurityProtocolType)3072;
                        var client = new RestClient(GlobalV.spixserver);
                        client.Timeout = -1;
                        var request = new RestRequest(Method.POST);
                        string filepath = Program._fileName.Replace("_out.xml", "_one.xml");
                        request.AddHeader("Content-Type", "multipart/form-data");
                        request.AddFile("file", filepath);
                        request.AddParameter("options", "-c \"ACS\" -s \"TS\"");
                        request.AddParameter("download_log", true);
                        IRestResponse response = client.Execute(request);
                        if (response.StatusCode == HttpStatusCode.OK)
                        {
                            dynamic api = JObject.Parse(response.Content);
                            string Log = api.log;
                            string returnValue = Base64Decode(Log);
                            if (File.Exists(spixLogPath))
                            {
                                File.Delete(spixLogPath);
                            }
                            if (returnValue != null)
                            {
                                File.AppendAllLines(spixLogPath, new List<string> { returnValue });
                            }
                        }
                        return response.Content;
                    }
                    catch
                    {
                        Console.WriteLine("Error: While fetching datas from SPIX_Validation_API.\n");
                        return "";
                    }
                }
            }
            public static string EncodeBase64(string value)
            {
                var valueBytes = Encoding.UTF8.GetBytes(value);
                return Convert.ToBase64String(valueBytes);
            }
            public static string Base64Decode(string base64EncodedData)
            {
                var base64EncodedBytes = System.Convert.FromBase64String(base64EncodedData);
                return System.Text.Encoding.UTF8.GetString(base64EncodedBytes);
            }
            public string GetAffiliation(string input)
            {
                try
                {
                    string ArgsClean = "affiliations=" + input;//.Replace(" &amp; ", " and ");
                    ServicePointManager.ServerCertificateValidationCallback = new System.Net.Security.RemoteCertificateValidationCallback(delegate { return true; });
                    ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls12 | SecurityProtocolType.Tls11 | SecurityProtocolType.Tls;
                    //WebRequest request = WebRequest.Create(GlobalV.affiliationapi);// "https://sps-apps.sps.co.in/grobid/api/processAffiliations");
                    WebRequest request = WebRequest.Create(GlobalV.affiliationapi);// "https://sps-apps.straive.com/grobid/api/processAffiliations");
                    request.Method = "POST";
                    request.Timeout = -1;
                    byte[] byteArray = Encoding.UTF8.GetBytes(ArgsClean);
                    request.ContentType = "application/x-www-form-urlencoded";
                    request.ContentLength = byteArray.Length;
                    Stream dataStream = request.GetRequestStream();
                    dataStream.Write(byteArray, 0, byteArray.Length);
                    dataStream.Close();
                    WebResponse response = request.GetResponse();
                    dataStream = response.GetResponseStream();
                    StreamReader reader = new StreamReader(dataStream);
                    string responseFromServer = reader.ReadToEnd();
                    return responseFromServer;
                }
                catch (Exception ex)
                {
                    var err = ex.Message;
                    return null;
                }
            }
            public string GetReferences(List<string> Data)
            {
                try
                {
                    List<string> stringList = Data;

                    XElement RefEleList = new XElement("ref-list");
                    List<string> tempList = new List<string>();
                    for (int k = 0; k < stringList.Count(); k++)
                    {
                        string finddQ = @"""";
                        string replacedq = @"\""";
                        if (stringList[k].Contains(finddQ))
                        {
                            string tempcheck = stringList[k].Replace(finddQ, replacedq);
                            // string chk = "";
                        }
                        //Add for url in reference <url> - Replace("<","").Replace(">", "") :- nivetha
                        tempList.Add($@"{{ ""@id"": ""{k + 1}"",""refin"": ""{stringList[k].Replace("\t", "").Replace(finddQ, replacedq).Replace(@"\\", "").Replace(@"\%", "").Replace(@"\&", "").Replace(@"\", " ").Replace("<", "").Replace(">", "").Replace(char.ConvertFromUtf32(34), "'")}""}}");
                    }

                    string finalString = string.Join(',', tempList);
                    string tempForm = $@"{{""ref_items"": [{finalString}],""noml"": ""0"",""reftype"": ""3""}}";
                    var plainTextBytes = System.Text.Encoding.UTF8.GetBytes(tempForm);
                    var plain64str = System.Convert.ToBase64String(plainTextBytes);
                    var responsestr = httpreq(plain64str);
                    var decodeResponse = responsestr.Result.Content;

                    byte[] bytes = Convert.FromBase64String(decodeResponse);
                    string jsonString = Encoding.UTF8.GetString(bytes);
                    Root jsonStringClass = JsonConvert.DeserializeObject<Root>(jsonString);
                    if (jsonStringClass != null && jsonStringClass.ref_items.Count > 0)
                    {
                        for (int i = 0; i < jsonStringClass.ref_items.Count; i++)
                        {
                            string tempstr = jsonStringClass.ref_items[i].refout
                                                            .ToString()
                                                            .Replace("</ce:", "</ce_")
                                                            .Replace("<ce:", "<ce_")
                                                            .Replace("</sb:", "</sb_")
                                                            .Replace("<sb:", "<sb_")
                                                            .Replace("xlink:href", "xlink_href");

                            string doipat = @"(\<ce_doi\>(.*?)(?<tag>\<(.*?)\>)(.*?)\<\/ce_doi\>)";
                            if (Regex.Match(tempstr, doipat, RegexOptions.Singleline).Success == true)
                            {
                                MatchCollection doimat = Regex.Matches(tempstr, doipat, RegexOptions.Singleline);
                                foreach (Match doimt in doimat)
                                {
                                    string findstr = doimt.Groups["tag"].Value.ToString();
                                    string replacestr = findstr.Replace(@"<", @"&lt;").Replace(">", "&gt;");
                                    tempstr = tempstr.Replace(findstr, replacestr);
                                }
                            }
                            string openclsbrk = @"(\<\d+(.*?)\>)";
                            if (Regex.Match(tempstr, openclsbrk, RegexOptions.Singleline).Success)
                            {
                                MatchCollection opclsmat = Regex.Matches(tempstr, openclsbrk, RegexOptions.Singleline);
                                foreach (Match opcls in opclsmat)
                                {
                                    string findstr = opcls.Groups[0].Value.ToString();
                                    string replacestr = findstr.Replace(@"<", @"&lt;").Replace(">", "&gt;");
                                    tempstr = tempstr.Replace(findstr, replacestr);
                                }
                            }
                            //if (tempstr != null && tempstr != "" && tempstr.Contains("<3"))
                            //{
                            //    string mm = "";
                            //}
                            if (tempstr != null && tempstr != "" && tempstr.Contains(@"<CHECK></CHECK>"))
                            {
                                tempstr = tempstr.Replace(@"<CHECK></CHECK>", "");
                            }

                            try
                            {
                                XDocument jsonXml = XDocument.Parse(tempstr);
                                IEnumerable<XElement> xmlElements = jsonXml.Descendants();
                                int flag = 0;
                                for (int j = 0; j < xmlElements.Count(); j++)
                                {
                                    XElement element = xmlElements.ElementAt(j);

                                    if (element.Name == "nlm-citation")
                                    {
                                        element.Name = "mixed-citation";
                                        flag = j;
                                    }
                                    else if (element.Name == "CHECK")
                                    {

                                        xmlElements.ElementAt(flag).RemoveNodes();
                                        xmlElements.ElementAt(flag).SetValue(stringList[i]);
                                        break;
                                    }
                                }
                                RefEleList.Add(jsonXml.Root);
                            }
                            catch (Exception ex)
                            {
                                if (tempstr != null && tempstr != "" && tempstr.Contains("<ERROR><CHECK>"))
                                {

                                }
                                var err = ex.Message;
                            }


                        }
                    }

                    return $@"{RefEleList}";

                }
                catch (Exception ex)
                {
                    Console.WriteLine($"error: {ex.Message}");
                    return null;
                }
            }
            public string NewGetReferences(List<string> Data)
            {
                try
                {
                    List<string> labelIdColl = new List<string>();
                    List<string> stringList = Data;
                    string mainLabel = string.Empty;
                    XElement RefEleList = new XElement("ref-list");
                    bool containsGroupRef = false;
                    List<string> tempList = new List<string>();
                    for (int k = 0; k < stringList.Count(); k++)
                    {
                        string finddQ = @"""";
                        string replacedq = @"\""";
                        if (stringList[k].Contains(finddQ))
                        {
                            string tempcheck = stringList[k].Replace(finddQ, replacedq);
                            // string chk = "";
                        }
                        //Add for url in reference <url> - Replace("<","").Replace(">", "") :- nivetha
                        string refinInput = stringList[k].Replace("\t", "").Replace(finddQ, replacedq).Replace(@"\\", "").Replace(@"\%", "").Replace(@"\&", "").Replace(@"\", " ").Replace("<", "").Replace(">", "").Replace(char.ConvertFromUtf32(34), "'").Trim();

                        string idInput = string.Empty;
                        string refLabel = string.Empty;
                        /* Below commented lines pattern changed by Saravanan on 16 Dec, 2024 */
                        //if (Regex.IsMatch(refinInput, "^(\\[\\d+\\]\\s*)?(\\([a-z]{1}\\))"))
                        if (Regex.IsMatch(refinInput, @"^(?:(\s*)(\u002D|\u2212|\u2010|\u2013)?)?((\[|\()?(\s*)\d+(\s*)\.?(\s*)(\]|\))?\s*)?((\()?[a-z]{1}\))"))
                        {
                            //idInput = Regex.Match(refinInput, "^(\\[\\d+\\]\\s*)?(\\([a-z]{1}\\))").Value;
                            //idInput = Regex.Match(refinInput, @"^((?:\[|\()?\d+\.?(?:\]|\))?\s*)?(\([a-z]{1}\))").Value;
                            idInput = Regex.Match(refinInput, @"^(?:(\s*)(\u002D|\u2212|\u2010|\u2013)?)?((\[|\()?(\s*)\d+(\s*)\.?(\s*)(\]|\))?\s*)?").Value;
                            refLabel = idInput;
                            containsGroupRef = true;
                            isContainsGroupRef = true;
                        }
                        if (!isContainsGroupRef && Regex.IsMatch(refinInput, @"\bFrom(\s*)NLM(\.|\:)", RegexOptions.IgnoreCase))
                        {
                            containsGroupRef = true;
                            isContainsGroupRef = true;
                        }
                        string subGroupLabel = string.Empty;
                        if (!string.IsNullOrEmpty(idInput))
                        {
                            //if (Regex.IsMatch(idInput, "\\[\\d+\\]"))
                            if (Regex.IsMatch(idInput, @"(?:\[|\()?\d+(?:\[|\()?"))
                            {
                                //mainLabel = Regex.Match(idInput, "\\[\\d+\\]").Value.Replace("[", "").Replace("]", "");
                                mainLabel = Regex.Match(idInput, @"(?:(\s*)(\u002D|\u2212|\u2010|\u2013)?)?(?:\[|\()?\d+(?:\[|\()?").Value.Replace("(", "").Replace(")", "").Replace("[", "").Replace("]", "");
                                RefmainLabel = mainLabel;
                            }
                            if (string.IsNullOrEmpty(mainLabel))
                            {
                                mainLabel = RefmainLabel;
                            }
                            //Match mat = Regex.Match(refinInput, "^(\\[\\d+\\]\\s*)?(\\([a-z]{1}\\))");
                            Match mat = Regex.Match(refinInput, @"^(?:(\s*)(\u002D|\u2212|\u2010|\u2013)?)?((\[|\()?\d+\.?(\]|\))?\s*)?((\()?[a-z]{1}\))");
                            //idInput = mainLabel + Regex.Match(refinInput, "^(\\[\\d+\\]\\s*)?(\\([a-z]{1}\\))").Groups[2].Value.Replace("(", "").Replace(")", "");
                            idInput = mainLabel + Regex.Match(refinInput, @"^(?:(\s*)(\u002D|\u2212|\u2010|\u2013)?)?((?:\[|\()?\d+\.?(?:\]|\))?\s*)?(\([a-z]{1}\))").Groups[2].Value.Replace("(", "").Replace(")", "");
                            refinInput = refinInput.Substring(refLabel.Length);
                            //if (Regex.IsMatch(refLabel, "\\d"))
                            //{
                            //    refLabel = "[" + refLabel.Replace("[", "").Replace("]", "").Replace("(", "").Replace(")", "").Replace(" ", "") + "]";
                            //}
                            //else
                            //{
                            //    refLabel = "[" + mainLabel + refLabel.Replace("[", "").Replace("]", "").Replace("(", "").Replace(")", "").Replace(" ", "") + "] ";
                            //}
                            labelIdColl.Add(refLabel);
                            //tempList.Add($@"{{ ""@id"": ""{idInput}"",""refin"": ""{refLabel + refinInput}""}}");
                            tempList.Add($@"{{ ""@id"": ""{idInput}"",""refin"": ""{refinInput}""}}");
                        }
                        else
                        {
                            //idInput = Regex.Match(refinInput, "^\\[\\d+\\]").Value.Replace("[", "").Replace("]", "");
                            idInput = Regex.Match(refinInput, @"^(?:(\s*)(\u002D|\u2212|\u2010|\u2013)?)?((?:\[|\()?\d+\.?(?:\]|\)))").Value.Replace("[", "").Replace("]", "");
                            //labelIdColl.Add(Regex.Match(refinInput, "^\\[\\d+\\]").Value);
                            labelIdColl.Add(Regex.Match(refinInput, @"^(?:(\s*)(\u002D|\u2212|\u2010|\u2013)?)?((?:\[|\()?\d+\.?(?:\]|\)))").Value);
                            tempList.Add($@"{{ ""@id"": ""{idInput}"",""refin"": ""{refinInput}""}}");
                        }


                    }

                    string finalString = string.Join(',', tempList);
                    string tempForm = $@"{{""ref_items"": [{finalString}],""noml"": ""0"",""reftype"": ""3""}}";
                    var plainTextBytes = System.Text.Encoding.UTF8.GetBytes(tempForm);
                    var plain64str = System.Convert.ToBase64String(plainTextBytes);
                    var responsestr = httpreq(plain64str);
                    var decodeResponse = responsestr.Result.Content;

                    byte[] bytes = Convert.FromBase64String(decodeResponse);
                    string jsonString = Encoding.UTF8.GetString(bytes);
                    Root jsonStringClass = JsonConvert.DeserializeObject<Root>(jsonString);
                    if (jsonStringClass != null && jsonStringClass.ref_items.Count > 0)
                    {
                        for (int i = 0; i < jsonStringClass.ref_items.Count; i++)
                        {
                            string oldstr = jsonStringClass.ref_items[i].refin.ToString();
                            oldstr = Regex.Replace(oldstr, @"(\&amp\;|\&)(\#x(2212|2013)\;)", string.Empty);
                            oldstr = Regex.Replace(oldstr, @"^(?:(\s*)(\u002D|\u2212|\u2010|\u2013)?)?(\(|\[)?(\s*)(\(|\[)?(\s*)(\d+)(((\s*)(\)|\])?(\s*)(\(|\[)?(\s*)(\.)?(\d+)(\.)?(\s*)(\)|\])?(\s*))+)?(\.)?(\s*)(\)|\])?(\s*)", string.Empty, RegexOptions.IgnoreCase).Trim();
                            if (Regex.IsMatch(oldstr, @"(Doi|doi|DOI)\:"))//Program.Workflow=="lea" &&
                            {
                                oldstr = Regex.Replace(oldstr, @"(Doi|doi|DOI)\:", string.Empty);
                            }
                            oldstr = Regex.Replace(oldstr, @"\s*\,?\.?\;?\:?\-?\u2212?\u2010?\u2013?", string.Empty);
                            string tempstr = jsonStringClass.ref_items[i].refout
                                                        .ToString()
                                                        .Replace("</ce:", "</ce_")
                                                        .Replace("<ce:", "<ce_")
                                                        .Replace("</sb:", "</sb_")
                                                        .Replace("<sb:", "<sb_")
                                                        .Replace("xlink:href", "xlink_href").Replace("<CHECK></CHECK><ref", "<ref");

                            if (containsGroupRef)
                            {
                                if (tempstr.Contains("<comment><CHECK>[" + jsonStringClass.ref_items[i].id + "]</CHECK></comment>"))
                                {
                                    //<comment><CHECK>[2a]</CHECK></comment>
                                    tempstr = tempstr.Replace("<nlm-citation", "<label>[" + jsonStringClass.ref_items[i].id + "]</label>\r\n<nlm-citation");
                                    tempstr = tempstr.Replace("<comment><CHECK>[" + jsonStringClass.ref_items[i].id + "]</CHECK></comment>", "");
                                }
                                else if (tempstr.Contains("<comment><CHECK>[" + jsonStringClass.ref_items[i].id + "]</CHECK>DOI:"))
                                {
                                    //<comment><CHECK>[2f]</CHECK>DOI: 1016/j.ccr.2012.04.003</comment>
                                    tempstr = tempstr.Replace("<nlm-citation", "<label>[" + jsonStringClass.ref_items[i].id + "]</label>\r\n<nlm-citation");
                                    tempstr = tempstr.Replace("<CHECK>[" + jsonStringClass.ref_items[i].id + "]</CHECK>", "");
                                    if (Regex.IsMatch(tempstr, "<comment>DOI\\:.*</comment>"))
                                    {
                                        string wholematch = Regex.Match(tempstr, "<comment>(DOI\\:.*)</comment>").Value;
                                        string matchValue = Regex.Match(tempstr, "<comment>(DOI\\:.*)</comment>").Groups[1].Value;
                                        string doiTag = "<pub-id pub-id-type=\"doi\">" + matchValue.Replace("DOI:", "").Trim() + "</pub-id>";
                                        tempstr = tempstr.Replace(wholematch, doiTag);
                                    }
                                }
                            }

                            if (Program.project.ToUpper() == "JATS14")
                            {
                                tempstr = tempstr.Replace(@"</nlm-citation>", "<CHECK>Error</CHECK></nlm-citation>");
                            }
                            else
                            { 
                                string doipat = @"(\<ce_doi\>(.*?)(?<tag>\<(.*?)\>)(.*?)\<\/ce_doi\>)";
                                if (Regex.Match(tempstr, doipat, RegexOptions.Singleline).Success == true)
                                {
                                    MatchCollection doimat = Regex.Matches(tempstr, doipat, RegexOptions.Singleline);
                                    foreach (Match doimt in doimat)
                                    {
                                        string findstr = doimt.Groups["tag"].Value.ToString();
                                        string replacestr = findstr.Replace(@"<", @"&lt;").Replace(">", "&gt;");
                                        tempstr = tempstr.Replace(findstr, replacestr);
                                    }
                                }
                                string openclsbrk = @"(\<\d+(.*?)\>)";
                                if (Regex.Match(tempstr, openclsbrk, RegexOptions.Singleline).Success)
                                {
                                    MatchCollection opclsmat = Regex.Matches(tempstr, openclsbrk, RegexOptions.Singleline);
                                    foreach (Match opcls in opclsmat)
                                    {
                                        string findstr = opcls.Groups[0].Value.ToString();
                                        string replacestr = findstr.Replace(@"<", @"&lt;").Replace(">", "&gt;");
                                        tempstr = tempstr.Replace(findstr, replacestr);
                                    }
                                }
                                //if (tempstr != null && tempstr != "" && tempstr.Contains("<3"))
                                //{
                                //    string mm = "";
                                //}
                                if (tempstr != null && tempstr != "" && tempstr.Contains(@"<CHECK></CHECK>"))
                                {
                                    tempstr = tempstr.Replace(@"<CHECK></CHECK>", "");
                                }

                                XElement currXml = XElement.Parse(tempstr);

                                XElement DummGivSurRefOut = XElement.Parse(tempstr);
                                XElement DummSurGivRefOut = XElement.Parse(tempstr);

                                if (!string.IsNullOrEmpty(DummSurGivRefOut.Value.ToString()))
                                {
                                    if (DummGivSurRefOut.Descendants("etal").Any() && DummGivSurRefOut.Descendants("etal") != null && string.IsNullOrEmpty(DummGivSurRefOut.Descendants("etal").FirstOrDefault().Value))
                                    {
                                        DummGivSurRefOut.Descendants("etal").FirstOrDefault().Value = "et al";
                                    }
                                    foreach (XElement SurGivRef in DummSurGivRefOut.XPathSelectElements("//citation/author").ToList())
                                    {
                                        foreach (XElement surnam in SurGivRef.Descendants("surname").ToList())
                                        {
                                            SurGivRef.Add(surnam);
                                            surnam.Remove();
                                        }
                                    }
                                }
                                if (!string.IsNullOrEmpty(DummGivSurRefOut.Value.ToString()))
                                {
                                    if (DummSurGivRefOut.Descendants("etal").Any() && DummSurGivRefOut.Descendants("etal") != null && string.IsNullOrEmpty(DummSurGivRefOut.Descendants("etal").FirstOrDefault().Value))
                                    {
                                        DummSurGivRefOut.Descendants("etal").FirstOrDefault().Value = "et al";
                                    }
                                    foreach (XElement GivSurRef in DummGivSurRefOut.XPathSelectElements("//citation/author").ToList())
                                    {
                                        foreach (XElement givnam in GivSurRef.Descendants("given-names").ToList())
                                        {
                                            GivSurRef.Add(givnam);
                                            givnam.Remove();
                                        }
                                    }
                                }
                                string innerTextGivSurRef = DummGivSurRefOut.Value.Trim();
                                string innerTextSurGivRef = DummSurGivRefOut.Value.Trim();

                                string curstr = currXml.Value;
                                curstr = Regex.Replace(curstr, @"(\&amp\;|\&)(\#x(2212|2013)\;)", string.Empty);
                                curstr = Regex.Replace(curstr, @"^(?:(\s*)(\u002D|\u2212|\u2010|\u2013)?)?(\s*)(\(|\[)?(\s*)(\(|\[)?(\s*)(\d+)(((\s*)(\)|\])?(\s*)(\(|\[)?(\s*)(\.)?(\d+)(\.)?(\s*)(\)|\])?(\s*))+)?(\.)?(\s*)(\)|\])?(\s*)", string.Empty, RegexOptions.IgnoreCase).Trim();
                                if (Regex.IsMatch(curstr, @"(Doi|doi|DOI)\:"))//Program.Workflow == "lea" && 
                                {
                                    curstr = Regex.Replace(curstr, @"(Doi|doi|DOI)\:", string.Empty);
                                }
                                curstr = Regex.Replace(curstr, @"\s*\,?\.?\;?\:?\-?\u2010?\u2212?\u2013?", string.Empty);

                                innerTextGivSurRef = Regex.Replace(innerTextGivSurRef, @"(\&amp\;|\&)(\#x(2212|2013)\;)", string.Empty);
                                innerTextGivSurRef = Regex.Replace(innerTextGivSurRef, @"^(\s*)(\(|\[)?(\s*)(\(|\[)?(\s*)(\d+)(((\s*)(\)|\])?(\s*)(\(|\[)?(\s*)(\.)?(\d+)(\.)?(\s*)(\)|\])?(\s*))+)?(\.)?(\s*)(\)|\])?(\s*)", string.Empty, RegexOptions.IgnoreCase).Trim();
                                if (Regex.IsMatch(innerTextGivSurRef, @"(Doi|doi|DOI)\:"))//Program.Workflow == "lea" && 
                                {
                                    innerTextGivSurRef = Regex.Replace(innerTextGivSurRef, @"(Doi|doi|DOI)\:", string.Empty);
                                }
                                innerTextGivSurRef = Regex.Replace(innerTextGivSurRef, @"\s*\,?\.?\;?\:?\-?\u2010?\u2212?\u2013?", string.Empty);

                                innerTextSurGivRef = Regex.Replace(innerTextSurGivRef, @"(\&amp\;|\&)(\#x(2212|2013)\;)", string.Empty);
                                innerTextSurGivRef = Regex.Replace(innerTextSurGivRef, @"^(\s*)(\(|\[)?(\s*)(\(|\[)?(\s*)(\d+)(((\s*)(\)|\])?(\s*)(\(|\[)?(\s*)(\.)?(\d+)(\.)?(\s*)(\)|\])?(\s*))+)?(\.)?(\s*)(\)|\])?(\s*)", string.Empty, RegexOptions.IgnoreCase).Trim();
                                if (Regex.IsMatch(innerTextSurGivRef, @"(Doi|doi|DOI)\:"))//Program.Workflow=="lea" && 
                                {
                                    innerTextSurGivRef = Regex.Replace(innerTextSurGivRef, @"(Doi|doi|DOI)\:", string.Empty);
                                }
                                innerTextSurGivRef = Regex.Replace(innerTextSurGivRef, @"\s*\,?\.?\;?\:?\-?\u2010?\u2212?\u2013?", string.Empty);

                                if (currXml.Descendants("year").Any() && currXml.Descendants("year") != null && currXml.Descendants("year").FirstOrDefault().Value.Any())
                                {
                                    string skipfindyear = @"(\()?" + stringtopatternChange(currXml.Descendants("year").FirstOrDefault().Value) + @"(\))?";
                                    innerTextGivSurRef = Regex.Replace(innerTextGivSurRef, skipfindyear, "");
                                    innerTextSurGivRef = Regex.Replace(innerTextSurGivRef, skipfindyear, "");
                                    oldstr = Regex.Replace(oldstr, skipfindyear, "");
                                    curstr = Regex.Replace(curstr, skipfindyear, "");
                                }
                                if (currXml.Descendants("issue").Any() && currXml.Descendants("issue") != null && currXml.Descendants("issue").FirstOrDefault().Value.Any())
                                {
                                    string skipfindvolume = @"(\()?" + currXml.Descendants("issue").FirstOrDefault().Value + @"(\))?";
                                    innerTextGivSurRef = Regex.Replace(innerTextGivSurRef, skipfindvolume, "");
                                    innerTextSurGivRef = Regex.Replace(innerTextSurGivRef, skipfindvolume, "");
                                    oldstr = Regex.Replace(oldstr, skipfindvolume, "");
                                    curstr = Regex.Replace(curstr, skipfindvolume, "");
                                }
                                if (Regex.IsMatch(oldstr, @"HYPERLINK\""(.*?)\"""))
                                {
                                    innerTextGivSurRef = Regex.Replace(innerTextGivSurRef, @"HYPERLINK\""(.*?)\""", "");
                                    innerTextSurGivRef = Regex.Replace(innerTextSurGivRef, @"HYPERLINK\""(.*?)\""", "");
                                    oldstr = Regex.Replace(oldstr, @"HYPERLINK\""(.*?)\""", "");
                                    curstr = Regex.Replace(curstr, @"HYPERLINK\""(.*?)\""", "");
                                }
                                if (Regex.IsMatch(oldstr, @"(http(s)?\/\/((dx)?(doi)?org\/)?)?(http(s)?\/\/((dx)?(doi)?org\/)?)"))//Program.Workflow == "lea" && 
                                {
                                    innerTextGivSurRef = Regex.Replace(innerTextGivSurRef, @"(http(s)?\/\/((dx)?(doi)?org\/)?)?(http(s)?\/\/((dx)?(doi)?org\/)?)", "");
                                    innerTextSurGivRef = Regex.Replace(innerTextSurGivRef, @"(http(s)?\/\/((dx)?(doi)?org\/)?)?(http(s)?\/\/((dx)?(doi)?org\/)?)", "");
                                    oldstr = Regex.Replace(oldstr, @"(http(s)?\/\/((dx)?(doi)?org\/)?)?(http(s)?\/\/((dx)?(doi)?org\/)?)", "");
                                    curstr = Regex.Replace(curstr, @"(http(s)?\/\/((dx)?(doi)?org\/)?)?(http(s)?\/\/((dx)?(doi)?org\/)?)", "");
                                }

                                bool isJournal = true;
                                if (currXml.Descendants("pub-id").Any() && currXml.Descendants("pub-id") != null && !string.IsNullOrEmpty(currXml.Descendants("pub-id").FirstOrDefault().Value) && Regex.IsMatch(currXml.Descendants("pub-id").FirstOrDefault().Value, @"\s*(\()?(acccessed)", RegexOptions.IgnoreCase))
                                {
                                    isJournal = false;
                                }
                                if (currXml.Descendants("fpage").Any() && currXml.Descendants("fpage") != null && !string.IsNullOrEmpty(currXml.Descendants("fpage").FirstOrDefault().Value) && Regex.IsMatch(currXml.Descendants("fpage").FirstOrDefault().Value, @"\s*\(", RegexOptions.IgnoreCase))
                                {
                                    isJournal = false;
                                }
                                XElement validRef = currXml.XPathSelectElements("//nlm-citation[@citation-type='journal']").FirstOrDefault();

                                if (validRef != null && (!tempstr.Contains(@"<CHECK>") || !tempstr.Contains(@"<ERROR>")))
                                {
                                    foreach (XElement E1 in currXml.XPathSelectElements("//nlm-citation"))
                                    {
                                        List<string> Fixedmandatory = new List<string>() { "person-group", "article-title", "source", "year", "volume", "issue", "fpage", "lpage", "doi", "pub-id", "elocation-id" };
                                        List<string> mandatory = new List<string>() { "person-group", "source", "year", "fpage" };
                                        List<string> mandatorynew = new List<string>() { "person-group", "source", "year", "elocation-id" };

                                        if (E1.Descendants() != null && E1.Descendants().Count() > 0)
                                        {
                                            E1.Descendants().Where(x => ExportXml_Common.IsEmptyElement(x)).ToList().ForEach(v =>
                                            {
                                                if (v.Name.LocalName != "etal") v.Remove();
                                            });
                                        }
                                        List<string> childs = E1.Elements().Select(r => r.Name.LocalName).ToList();
                                        if (childs.Count > 0)
                                        {
                                            var FixedElements = childs.Where(i => !Fixedmandatory.Contains(i)).ToList();
                                            if (FixedElements.Count > 0) isJournal = false;
                                            if (isJournal)
                                            {
                                                var missedElements = mandatory.Where(i => !childs.Contains(i)).ToList();
                                                if (missedElements.Count > 0) isJournal = false;

                                                var missedElenew = mandatorynew.Where(i => !childs.Contains(i)).ToList();
                                                if (missedElenew.Count == 0)
                                                {
                                                    isJournal = true;
                                                }
                                            }
                                        }
                                    }
                                }
                                else
                                {
                                    isJournal = false;
                                }

                                if ((curstr == oldstr || innerTextSurGivRef == oldstr || innerTextGivSurRef == oldstr) && isJournal)
                                {
                                    //nothing
                                }
                                else
                                {
                                    tempstr = tempstr.Replace(@"</nlm-citation>", "<CHECK>Error</CHECK></nlm-citation>");
                                }
                            }
                            

                            try
                            {
                                XDocument jsonXml = XDocument.Parse(tempstr);
                                IEnumerable<XElement> xmlElements = jsonXml.Descendants();
                                int flag = 0;
                                for (int j = 0; j < xmlElements.Count(); j++)
                                {
                                    XElement element = xmlElements.ElementAt(j);

                                    if (element.Name == "nlm-citation")
                                    {
                                        element.Name = "mixed-citation";
                                        flag = j;
                                    }
                                    else if (element.Name == "CHECK")
                                    {
                                        string tempst = stringList[i];
                                        //if (xmlElements.ElementAt(flag).ToString().Contains("<label>"))
                                        //{
                                        //    tempst = Regex.Replace(tempst, @"^(\d+)", "");
                                        //    xmlElements.ElementAt(flag).AddBeforeSelf(new XElement("label", Regex.Match(tempst, @"^(\d+)").Value));
                                        //    xmlElements.ElementAt(2).RemoveNodes();
                                        //    xmlElements.ElementAt(2).SetValue(tempst);
                                        //}
                                        xmlElements.ElementAt(flag).RemoveNodes();
                                        xmlElements.ElementAt(flag).SetValue(tempst);
                                        break;

                                        //xmlElements.ElementAt(flag).RemoveNodes();
                                        ////if (containsGroupRef && Regex.IsMatch(stringList[i], "^(\\[\\d+\\])?(\\([a-z]{1}\\))"))
                                        //if (containsGroupRef && Regex.IsMatch(stringList[i], @"^((\[|\()?\d+\.?(\]|\))?\s*)?(\([a-z]{1}\))"))
                                        //{
                                        //    string label = labelIdColl[i];
                                        //    //string matchLabel = Regex.Match(stringList[i], "^(\\[\\d+\\])?(\\([a-z]{1}\\))").Value;
                                        //    string matchLabel = Regex.Match(stringList[i], @"^((\[|\()?\d+\.?(\]|\))?\s*)?(\([a-z]{1}\))").Value;
                                        //    //xmlElements.ElementAt(flag).SetValue(stringList[i].Replace(matchLabel, label));

                                        //}
                                        //else
                                        //{
                                        //xmlElements.ElementAt(flag).SetValue(stringList[i]);
                                        //}

                                        //xmlElements.ElementAt(flag).SetValue(element.Value);
                                        //break;
                                    }

                                }
                                 RefEleList.Add(jsonXml.Root);
                            }
                            catch (Exception ex)
                            {
                                if (tempstr != null && tempstr != "" && tempstr.Contains("<ERROR><CHECK>"))
                                {

                                }
                                var err = ex.Message;
                            }
                        }
                    }

                    return $@"{RefEleList}";
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"error: {ex.Message + " Position: " + ex.StackTrace}");
                    return null;
                }
            }

            public string stringtopatternChange(string Inputstring)
            {
                string pattern = "";
                foreach (char c in Inputstring)
                {
                    if (char.IsLetter(c))
                        pattern += c; // Uppercase Letter
                    else if (char.IsDigit(c))
                        pattern += c; // Number
                    else if (char.IsWhiteSpace(c))
                        pattern += @"\s"; // Space
                    else if ((int)c == 95)
                        pattern += c;
                    else
                        pattern += @"\" + c; // Punctuation/Symbol
                }
                return pattern;
            }

        }



        public interface ILincenseinitialize
        {
            public string licensevalue { get; set; }
            public License asposeLicense { get; set; }
            public void applyasposeLicense();
        }
        public class Lincenseinitialize : ILincenseinitialize
        {
            public string licensevalue { get; set; }
            public License asposeLicense { get; set; }
            public Lincenseinitialize()
            {
                // licensevalue = @"<License><Data><LicensedTo>Spi Technologies</LicensedTo><EmailTo>OnlinePurchaseIndia@spi-global.com</EmailTo><LicenseType>Developer Small Business</LicenseType><LicenseNote>Limited to one developer, limited to one physical location</LicenseNote><OrderID>200222060512</OrderID><UserID>135036603</UserID><OEM>This is not a redistributable license</OEM><Products><Product>Aspose.Total for .NET</Product></Products><EditionType>Enterprise</EditionType><SerialNumber>edb57660-56f8-468a-ac7b-44ffbe4784a4</SerialNumber><SubscriptionExpiry>20210222</SubscriptionExpiry><LicenseVersion>3.0</LicenseVersion><LicenseInstructions>https://purchase.aspose.com/policies/use-license</LicenseInstructions></Data><Signature>gXcbxXBGAq+WECkLGihT9yblHD9TAYrI5+Mk05iAcyNYLRTJuzQtK6gs48J7WXoV2RhI3HGgZtfujYwIAMU/R9IbzdhzbZnfdMzn4s+yorIRnllMDl1/EPTjfOetDx+Aas7JZKlC+eHpQ6lhNdH2NOU5web4pXbtrrXFY8TTWGQ=</Signature></License>";
                licensevalue = @"<License><Data><LicensedTo>SPI Technologies India Pvt. Ltd.</LicensedTo><EmailTo>softwarelicensing@straive.com</EmailTo><LicenseType>Developer OEM</LicenseType><LicenseNote>1 Developer And Unlimited Deployment Locations</LicenseNote> <OrderID>240516115857</OrderID><UserID>907967</UserID><OEM>This is a redistributable license</OEM><Products><Product>Aspose.Words for .NET</Product></Products><EditionType>Professional</EditionType><SerialNumber>33017cb8-d185-4e9a-b88b-d11c6b96e1a1</SerialNumber><SubscriptionExpiry>20250516</SubscriptionExpiry><LicenseVersion>3.0</LicenseVersion><LicenseInstructions>https://purchase.aspose.com/policies/use-license</LicenseInstructions></Data><Signature>h+4rBgUpA2a6AVYz8vJCqvEWf+lSlj55niGkSfimzLFpvpXCVtILNBgOtY7yVX1xP3R+FrpL9FE+XuBqj6q9RgqS1tC0xh8TczWnwskwLERlD/FbVxrNk4vtNqQiDc1CHnB/j3fBbM/x5aKfBcNRDQLm7HJexw0Ezct99k45i0j+OTriAjV9J9BPld/FMA8Fopk2F7OjJDNdnfIAROV7O6NRr6Fi/uZeRW+NvCa5AbYabhHwjSmDX9P1b+FtAiPGEkvC5RCJaY1aMTFL0y25cOPUPeHK2tm7SuNPiTXVWJvtQZpdnO9oOkj54VqdfEMD/Oc4Y7G7f7UFmgsNlGZRPg==</Signature></License>";
                asposeLicense = new License();
                applyasposeLicense();
            }
            public void applyasposeLicense()
            {
                XElement element = XElement.Parse(licensevalue);
                byte[] bytearray = Encoding.ASCII.GetBytes(element.ToString(System.Xml.Linq.SaveOptions.DisableFormatting));
                MemoryStream MS = new MemoryStream(bytearray);
                MS.Seek(0, SeekOrigin.Begin);
                asposeLicense.SetLicense(MS);
            }
        }
    }

    public static class XElementExtensions
    {
        public static void Rename(this XElement source, XName name)
        {
            source.Name = name;
            foreach (var element in source.Elements())
            {
                element.Rename("mml_" + element.Name.LocalName);
            }
        }
    }

    public class getfilecls
    {
        // Root myDeserializedClass = JsonConvert.DeserializeObject<Root>(myJsonResponse);
        public class Datum
        {
            public string type { get; set; }
            public string id { get; set; }
            public string path { get; set; }
            public string name { get; set; }
            public List<Datum> data { get; set; }
            public string modTime { get; set; }
            public string size { get; set; }
        }

        public class Result
        {
            public string type { get; set; }
            public string id { get; set; }
            public string path { get; set; }
            public string name { get; set; }
            public string modTime { get; set; }
            public string size { get; set; }
            public List<Datum> data { get; set; }
        }

        public class Root
        {
            public bool success { get; set; }
            public List<Result> result { get; set; }
        }

    }

    public class getcreditrolecls
    {
        // Root myDeserializedClass = JsonConvert.DeserializeObject<Root>(myJsonResponse);
        public class Context
        {
            public string edm { get; set; }
            public string idtype { get; set; }
            public string rdf { get; set; }
            public string pub { get; set; }
            public Id id { get; set; }
            public Type type { get; set; }
            public string value { get; set; }
        }

        public class EdmHasAuthor
        {
            public string type { get; set; }

            [JsonProperty("edm:identifier")]
            public List<EdmIdentifier> edmidentifier { get; set; }

            [JsonProperty("edm:givenName")]
            public string edmgivenName { get; set; }

            [JsonProperty("edm:familyName")]
            public string edmfamilyName { get; set; }

            [JsonProperty("edm:honorific")]
            public string edmhonorific { get; set; }

            [JsonProperty("edm:emailAddress")]
            public string edmemailAddress { get; set; }

            [JsonProperty("edm:hasRole")]
            public List<EdmHasRole> edmhasRole { get; set; }
        }

        public class EdmHasRole
        {
            [JsonProperty("rdf:type")]
            public RdfType rdftype { get; set; }
        }

        public class EdmIdentifier
        {
            public string type { get; set; }
            public string value { get; set; }
        }

        public class Id
        {
            [JsonProperty("@type")]
            public string type { get; set; }

            [JsonProperty("@id")]
            public string id { get; set; }
        }

        public class PubPartOfJournalGroup
        {
            public string type { get; set; }

            [JsonProperty("edm:identifier")]
            public EdmIdentifier edmidentifier { get; set; }
        }

        public class RdfType
        {
            public string id { get; set; }

            [JsonProperty("edm:label")]
            public string edmlabel { get; set; }
        }

        public class Root
        {
            [JsonProperty("@context")]
            public Context context { get; set; }
            public string type { get; set; }

            [JsonProperty("edm:title")]
            public string edmtitle { get; set; }

            [JsonProperty("pub:editorialManagerManuscriptId")]
            public string pubeditorialManagerManuscriptId { get; set; }

            [JsonProperty("pub:partOfJournalGroup")]
            public List<PubPartOfJournalGroup> pubpartOfJournalGroup { get; set; }

            [JsonProperty("edm:hasAuthor")]
            public List<EdmHasAuthor> edmhasAuthor { get; set; }
        }

        public class Type
        {
            [JsonProperty("@type")]
            public string type { get; set; }

            [JsonProperty("@id")]
            public string id { get; set; }
        }


    }
}
