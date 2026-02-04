using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Xml;
using System.Xml.Linq;
using System.Xml.XPath;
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
using Aspose.Words.Tables;


namespace WordtoXmlconversion
{
    partial class ExportXml_JATS
    {

        Dictionary<string, string> CambriaScript = new Dictionary<string, string> {
            { "𝒸", "c" },
            { "𝒹", "d" },
            { "ℯ", "e" },
            { "𝒻", "f" },
            { "ℊ", "g" },
            { "𝒽", "h" },
            { "𝒾", "i" },
            { "𝒿", "j" },
            { "𝓀", "k" },
            { "ℓ", "l" },
            { "𝓂", "m" },
            { "𝓃", "n" },
            { "ℴ", "o" },
            { "𝓅", "p" },
            { "𝓆", "q" },
            { "𝓇", "r" },
            { "𝓈", "s" },
            { "𝓉", "t" },
            { "𝓊", "u" },
            { "𝓋", "v" },
            { "𝓌", "w" },
            { "𝓍", "x" },
            { "𝓎", "y" },
            { "𝓏", "z" }
        };
        protected void SequentialID_ACS(ref Dictionary<string, string> IDs, ref List<string> UsedID, bool all, int sCount, int inc)
        {
            this.SequentialID(ref IDs, ref UsedID, "//aff", "id", "aff{0}", all, sCount, inc);
            this.SequentialID(ref IDs, ref UsedID, "//bio", "id", "ath{0}", all, sCount, inc);
            this.SequentialID(ref IDs, ref UsedID, "//corresp", "id", "cor{0}", all, sCount, inc);
            this.SequentialID(ref IDs, ref UsedID, "//contrib", "id", "ath{0}", all, sCount, inc);
            //this.SequentialID(ref IDs, ref UsedID, "//abstract", "id", "abs{0}", all, sCount, inc);
            this.SequentialID(ref IDs, ref UsedID, "//sig-block", "id", "sigb{0}", all, sCount, inc);
            this.SequentialID(ref IDs, ref UsedID, "//sig", "id", "sig{0}", all, sCount, inc);
            this.SequentialID(ref IDs, ref UsedID, "//collab[not(ancestor::ref)]", "id", "coll{0}", all, sCount, inc);
            this.SequentialID(ref IDs, ref UsedID, "//sec", "id", "sec{0:0}", all, 1, inc, child: "label", removeChild: false);
            //this.SequentialID(ref IDs, ref UsedID, "//sec", "id", "sec{0:0}", all, sCount, inc);

            this.SequentialID(ref IDs, ref UsedID, "//fig[not(@Spice3G='pla' or @Spice3G='sch' or @Spice3G='str' or @Spice3G='cha')]", "id", "fig{0}", all, sCount, inc);
            this.SequentialID(ref IDs, ref UsedID, "//fig[@Spice3G='cha']", "id", "cht{0}", all, sCount, inc);
            this.SequentialID(ref IDs, ref UsedID, "//fig[@Spice3G='pla']", "id", "plate{0}", all, sCount, inc);
            this.SequentialID(ref IDs, ref UsedID, "//fig[@Spice3G='sch']", "id", "sch{0}", all, sCount, inc);
            //this.SequentialID(ref IDs, ref UsedID, "//fig[@Spice3G='str']", "id", "-abs{0}", all, count, inc);

            this.SequentialID(ref IDs, ref UsedID, "//ack", "id", "ack{0}", all, sCount, inc);
            this.SequentialID(ref IDs, ref UsedID, "//table-wrap", "id", "tbl{0}", all, sCount, inc);
            this.SequentialID(ref IDs, ref UsedID, "//boxed-text", "id", "box{0}", all, sCount, inc);
            this.SequentialID(ref IDs, ref UsedID, "//ref", "id", "ref{0}", all, sCount, inc);
            this.SequentialID(ref IDs, ref UsedID, "//term", "id", "G{0}", all, sCount, inc);
            this.SequentialID(ref IDs, ref UsedID, "//statement", "id", "state{0}", all, sCount, inc);
            this.SequentialID(ref IDs, ref UsedID, "//disp-formula[not(child::label)]", "id", "ueq{0}", all, sCount, inc); //Spirit #: 58521
            this.SequentialID(ref IDs, ref UsedID, "//disp-formula[child::label]", "id", "eq{0}", all, sCount, inc);
            //this.SequentialID(ref IDs, ref UsedID, "//disp-formula[child::label]", "id", "eq{0}", all, sCount, inc, child: "label", removeChild: false); //Spirit #: 58521
            this.SequentialID(ref IDs, ref UsedID, "//chem-struct", "id", "chem{0}", all, sCount, inc);
            this.SequentialID(ref IDs, ref UsedID, "//citation", "id", "cit{0}", all, sCount, inc);
            this.SequentialID(ref IDs, ref UsedID, "//table-wrap-foot//fn", "id", "tfn{0}", all, sCount, inc);
            this.SequentialID(ref IDs, ref UsedID, "//fn[not(ancestor::table-wrap-foot)]", "id", "fn{0}", all, sCount, inc);
            this.SequentialID(ref IDs, ref UsedID, "//QUERY", "id", "AQ{0}", all, sCount, inc);
            this.SequentialID(ref IDs, ref UsedID, "//def-list", "id", "dl{0}", all, sCount, inc);
            this.SequentialID(ref IDs, ref UsedID, "//notes[@notes-type]", "id", "notes{0}", all, sCount, inc);
            this.SequentialID(ref IDs, ref UsedID, "//abstract[@abstract-type='toc-graphic']", "id", "tgr{0}", all, sCount, inc);
            this.SequentialID(ref IDs, ref UsedID, "//abstract[@abstract-type='graphical']", "id", "agr{0}", all, sCount, inc);
            this.SequentialID(ref IDs, ref UsedID, "//graphic", "id", "gr{0}", all, sCount, inc);
            this.SequentialID(ref IDs, ref UsedID, "//inline-graphic", "id", "igr{0}", all, sCount, inc);

            this.SequentialID(ref IDs, ref UsedID, "//app", "id", "app{0}", all, sCount, inc);
        }


        protected void TuneXml_ACS()
        {
            try
            {
                this.ElementRename("//fig[@Spice3G='box']", new XElement("boxed-text"), true);
                this.ElementRename("//boxed-text//caption//p", new XElement("title"), true);
                this.TextRemove("//boxed-text//label", new Regex(@"\b(box)\s?\b", RegexOptions.IgnoreCase), "");
                this.ElementRename("//fig[@Spice3G='sch']", new XElement("scheme"), true);
                this.ElementAppend("//scheme[not(descendant::graphic) and not(child::sub-fig)]", new XElement("graphic"));
                this.ElementRename("//scheme//caption//p", new XElement("title"), true);
                this.TextRemove("//scheme//label", new Regex(@"\b(Scheme)\s?\b"), "");  // Sprit 47915
                this.ElementRename("//fig[@Spice3G='cha']", new XElement("chart"), true);
                this.ElementRename("//chart//caption//p", new XElement("title"), true);
                this.TextRemove("//chart//label", new Regex(@"\b(chart)\s?\b", RegexOptions.IgnoreCase), "");
                this.AttributeRemove("//node()[@Spice3G]", "Spice3G");
                this.ElementRename("//keep-together", new XElement("keep-together"));
                this.AttributeRemove("//keep-together[@id]", "id");
                this.AttributeRemove("//x[@id]", "id");
                this.AttributeRemove("//node()[@notes_notes-type]", "notes_notes-type");


                #region 66511
                // if (this._pathInfo.IsConversion)
                //{
                List<XElement> CorrAuthor = this._doc.XPathSelectElements("//contrib//xref[@rid='cor1']", this._nsm).Reverse().ToList();
                //70691
                //if (CorrAuthor.Count == 2)
                //{
                //    foreach (XElement link in CorrAuthor.ToList())
                //    {
                //        XAttribute A1 = link.Attribute("rid");
                //        if (A1 != null && Regex.IsMatch(A1.Value, @"^(cor1)$"))
                //        {
                //            Regex match = new Regex(@"^(cor1)$");
                //            A1.Value = match.Replace(A1.Value, "cor2");
                //            break;
                //        }
                //    }
                //}
                int corresp = 0;
                if (CorrAuthor.Count > 1)
                {
                    foreach (XElement link in CorrAuthor.ToList())
                    {
                        XAttribute A1 = link.Attribute("rid");
                        if (A1 != null && Regex.IsMatch(A1.Value, @"^(cor1)$"))
                        {
                            corresp++;
                            Regex match = new Regex(@"^(cor1)$");
                            A1.Value = match.Replace(A1.Value, "cor" + corresp);
                        }
                    }
                }
                this.MoveUp("//back//def-list[parent::notes]", "notes", MoveType.After); // 68651 
                                                                                         //}
                #endregion

                //remove elements
                this.CleanEmptyElement("//ref//x1");//remove empty x1 tag in reference.
                this.ElementClean("//article-meta/article-categories", true);
                this.ElementClean("//article-meta/title-group/alt-title", true);
                this.ElementClean("//article-meta/title-group/trans-title", true);
                this.ElementClean("//article-meta/title-group/trans-subtitle", true);
                this.ElementClean("//article-meta/title-group");
                #region Spirit #: 56916
                this.SequentialID_Aff();
                #endregion
                this.AffiliationMultiple();
                this.ElementEnclose("//aff/department | //aff/institution", new XElement("organization"), new List<XName> { "department", "institution" }, new Regex(@"^([,;\.]? |[,;]? and |[,;]? & |[,;\.][ ]?| [\-\u2013]? )$"), new List<XName> { "bold", "italic", "sc", "sub", "sup" });
                this.ElementRename("//state", new XElement("state-csu"), false);
                this.ElementRename("//addr-line", new XElement("street-address"), false);
                this.ElementClean("//aff/label/sup");
                this.ElementClean("//date-received", true);
                this.ElementClean("//app-group");
                this.AttributeRemove("//inline-graphic[@alt]", "alt");
                this.AttributeRemove("//ditto[@id]", "id");

                #region Spirit #: 58647
                foreach (XElement E0 in this._doc.XPathSelectElements("//fig[@id] | //scheme[@id]", this._nsm))
                {
                    int sch = 0;
                    string id = E0.Attribute("id").Value;
                    foreach (XElement child in E0.Descendants("fn").ToList())
                    {
                        XAttribute A1 = child.Attribute("id");
                        if (A1 != null)
                        {
                            string fnID = A1.Value;
                            string fn = A1.Value;//123707
                            if (E0.Name == "scheme") //Spirit #: 63098 //Spirit::70195
                            { fnID = "fn" + ++sch; }
                            A1.Value = id + "-" + fnID;
                            foreach (XElement xref in E0.Descendants("xref").ToList())
                            {
                                XAttribute A2 = xref.Attribute("rid");
                                if (A2 != null && Regex.IsMatch(A2.Value, fn))
                                {
                                    A2.Value = A1.Value;
                                    XElement sup = xref.Element("sup");
                                    if (sup != null)
                                    { sup.Remove(); }
                                }
                            }
                        }
                    }
                }
                #endregion

                #region Spirit #: 58012
                foreach (XElement element in this._doc.XPathSelectElements("//*[@table_row-type]", this._nsm))
                {
                    XAttribute attribute = element.Attribute("table_row-type");
                    if (attribute != null)
                    {
                        XElement E1 = element.Ancestors("row").FirstOrDefault();
                        if (E1 != null)
                        {
                            XAttribute A1 = E1.Attribute("table_row-type");
                            if (A1 == null)
                            { E1.SetAttributeValue("row-type", attribute.Value); }
                            attribute.Remove();
                        }
                    }
                }
                #endregion

                #region Special Attributes :: Spirit #51112: definition-list
                {

                    this.CleanSpecialAttributes("//*[@definition-list_display-style]", "definition-list_display-style", new List<XName> { "def-list" }, "display-style");
                    this.CleanSpecialAttributes("//*[@definition-list_delimiter-char]", "definition-list_delimiter-char", new List<XName> { "def-list" }, "delimiter-char");
                    this.AttributeRemove("//def-list[@display-style='definition-list']", "display-style");
                    this.AttributeRemove("//def-list[@delimiter-char='definition-list']", "delimiter-char");
                }
                #endregion

                #region Spirit #:51744 - Multiple citation type in a <ref>
                {
                    List<XElement> citations = this._doc.XPathSelectElements("//ref[count(child::citation)>1]", this._nsm).ToList();

                    if (citations.Count > 0)
                    {
                        this.CitationNumbering();
                    }
                }
                #endregion


                #region Spirit #:51746 - citation with sub label
                Dictionary<string, string> objectsBib = new Dictionary<string, string>();
                foreach (XElement E0 in this._doc.XPathSelectElements("//ref[count(child::citation)>1]/citation[@id]", this._nsm))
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
                Dictionary<string, int> objectsRefID = this.GetObjectsID("//ref-list//citation[@id]", "id", false);
                this.FillLinkIdInRangeWithNoSep("//link-bib", "xref", "rid", objectsRefID, addLast: true);
                #endregion
                #region change uncertain tag to comment
                /* below loop commented by Saravanan on 29 Nov, 2024 - Instead of this created after this */
                //foreach (XElement uncertaintag in this._doc.XPathSelectElements("//uncertain", this._nsm).ToList())
                //{
                //    uncertaintag.ReplaceWith(new XComment(this.GetOuterXML(uncertaintag)));
                //}

                /* change uncertain element into span tag for e.g. <!--<span id="guid" type="nodi" title="This is test query">IQ</span>--> */
                foreach (XElement uncertaintag in this._doc.XPathSelectElements("//uncertain", this._nsm).ToList())
                {
                    /* changed this by Saravanan on 29 Nov, 2024 */
                    XElement spanTag = CommentTag2SpanTag("Please refer to the elements that are uncertain");
                    uncertaintag.ReplaceWith(new XComment(this.GetOuterXML(spanTag)));
                }

                #endregion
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

                #region Praveen #64786.
                bool bRadicalDotToSuperscript = false;

                if (this._pathInfo.IsFrontEnd)
                { bRadicalDotToSuperscript = true; }

                //string sRadicalDotToSuperscript = this._pathInfo.ClientPreferences.GetValue("RadicalDotToSuperscript", bRadicalDotToSuperscript.ToString());
                //bool.TryParse(sRadicalDotToSuperscript, out bRadicalDotToSuperscript);

                if (bRadicalDotToSuperscript)
                {
                    foreach (XElement E0 in this._doc.XPathSelectElements("//p", this._nsm))
                    {
                        foreach (XNode N0 in E0.DescendantNodes().OfType<XText>().Reverse())
                        {
                            XText T1 = N0 as XText;
                            if (T1 != null && !string.IsNullOrWhiteSpace(T1.Value) && Regex.IsMatch(T1.Value, @"[\u02D9]"))
                            {
                                XElement ans = N0.Ancestors(this._mml + "math").FirstOrDefault();
                                if (ans == null)
                                {
                                    Regex dot = new Regex(@"[\u02D9]");
                                    this.ElementCoverWithSearchText(dot, T1, new XElement("sup"));
                                }
                            }
                        }
                    }
                }
                #endregion

                foreach (XElement E2 in this._doc.XPathSelectElements("//aff/addr-line", this._nsm))
                {
                    if (Regex.IsMatch(E2.Value, @"^([0-9\-]+)$")) { this.ElementRename(E2, new XElement("postal-code")); }
                }
                int count = 0;
                do
                {
                    count = 0;
                    count += this.ElementClean("//label/italic | //label/bold | //label/monospace | //label/overline | //label/strike | //label/sans-serif | //label/sc | //label/sup | //label/sub");
                    //count += this.ElementClean("//link-float/bold | link-float/italic | //link-float/monospace | //link-float/overline | //link-float/strike | //link-float/sans-serif | //link-float/sc"); //58498 // comment the code based on Spirit #:65747
                } while (count > 0);

                //Element changes
                this.ElementRename("//article", new XElement("document"));
                this.ElementRename("//front", new XElement("metadata"));
                this.ElementRename("//metadata/article-meta", new XElement("document-meta"));
                this.ElementRename("//document-meta/article-title", new XElement("document-title"));
                this.ElementRename("//document-meta/subtitle", new XElement("document-subtitle"));
                this.ElementRename("//sec/title", new XElement("head"));
                foreach (XElement E2 in this._doc.XPathSelectElements("//notes/p/title").ToList())
                {
                    this.MoveUp("//notes/p/title", "notes", MoveType.Front);
                    this.CleanEmptyElement("//notes/p");
                }
                this.ElementRename("//notes/title", new XElement("head"));
                this.ElementRename("//app/title", new XElement("head"));
                this.ElementMerge("//document-title");//nivetha
                this.ElementMerge("//document-title/bold");//nivetha
                #region 64956
                if (this._pathInfo.IsFrontEnd)
                {
                    this.ElementClean("//notes/head", true);
                    this.CleanParentIfOnlyChild("//bold/year");//70725  
                    this.CleanParentIfOnlyChild("//italic/volume");//70725  


                }
                #endregion
                this.ElementCoverWithBefore("//abstract[not(parent::abstract-group)]", "abstract-group");
                this.ElementRename("//abstract[@abstract-type='toc-graphic']", new XElement("toc-graphic", new XAttribute("href", "")), mappingAttributes: new Dictionary<XName, XName>() { { "id", "id" } });
                this.ElementRename("//abstract[@abstract-type='graphical']", new XElement("abstract-graphic", new XAttribute("href", "")), mappingAttributes: new Dictionary<XName, XName>() { { "id", "id" } });
                this.ElementMergeTogether("//synopsis");

                int xnum = 0;
                foreach (XElement xele in this._doc.XPathSelectElements("//synopsis").ToList())
                {

                    string pre = Path.GetFileNameWithoutExtension(this._pathInfo.XMLName);
                    pre = Regex.Match(pre, @"\b([a-z_0-9]+)", RegexOptions.IgnoreCase).Value;
                    XElement xtocgraph = new XElement("toc-graphic", new XAttribute("href", ""), new XAttribute("id", $"tgr{xnum + 1}"));
                    xnum++;
                    int id = 0;
                    if (Program.Workflow == "tnf")
                    {
                        xtocgraph.SetAttributeValue("href", string.Concat(pre, "_", string.Format("{000:0000}", ++id), ".tif"));
                    }
                    XElement Habs = this._doc.XPathSelectElement("//abstract-group");
                    XElement abs = this._doc.XPathSelectElement("//abstract-group/toc-graphic");
                    if(Habs!=null)
                    {
                        if (abs == null && Habs!=null)
                        {
                            Habs.Add(xele);
                            Habs.Add(xtocgraph);
                            xele.Remove();
                        }
                        else if (abs != null)
                        {
                            Habs.Add(xele);
                            xele.Remove();
                        }
                    }
                    else 
                    {
                        XElement hist = this._doc.XPathSelectElement("//history");
                        XElement NHabs = new XElement("abstract-group");
                        NHabs.Add(xele);
                        NHabs.Add(xtocgraph);
                        xele.Remove();
                        hist.AddAfterSelf(NHabs);
                    }

                }

                foreach (XElement synpgrap in this._doc.XPathSelectElements("//synopsis/synoppara/p/graphic|//synopsis/fig/graphic").ToList())
                {
                    synpgrap.Parent.Remove();
                }

                foreach (XElement xele in this._doc.XPathSelectElements("//synopsis/synoppara").ToList())
                {
                    xele.Parent.Add(xele.Nodes());
                    xele.Remove();
                }

                XElement FindFirseclab = this._doc.XPathSelectElements("//sec[@id]/label").FirstOrDefault();
                bool Sectlabelproces = false;
                if(FindFirseclab!= null && FindFirseclab.Value.Any() && FindFirseclab.Value != null && !string.IsNullOrEmpty(FindFirseclab.Value))
                {
                    if(FindFirseclab.Parent.Attribute("id").Value.Replace("sec", "") == FindFirseclab.Value.Trim().TrimEnd('.'))
                    {
                        Sectlabelproces = true;
                    }
                }

                if(Sectlabelproces)
                {
                    foreach (XElement xFinlab in this._doc.XPathSelectElements("//sec[@id]/label").ToList())
                    {
                        string labval = string.Empty;
                        string secval = string.Empty;
                        bool lastdot = false;
                        if (xFinlab != null && xFinlab.Value.Any() && xFinlab.Value != null && !string.IsNullOrEmpty(xFinlab.Value))
                        {
                            labval = xFinlab.Value.Trim();
                            if(Regex.IsMatch(labval,@"\.$"))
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
                

                XElement SynopHead = this._doc.XPathSelectElements("//synopsis[@type='short']").FirstOrDefault();
                if (SynopHead != null)
                {
                    this.ElementRename("//synopsis[@type='short']", new XElement("abstract"));
                }

                //LEA
                if (Program.Workflow == "lea")//24032025
                {
                    XElement xtocgraphs = new XElement("toc-graphic", new XAttribute("href", ""), new XAttribute("id", $"tgr{xnum + 1}"));
                    xnum++;

                    XElement Habs = this._doc.XPathSelectElement("//abstract-group");
                    XElement abs = this._doc.XPathSelectElement("//abstract-group/toc-graphic");
                    if (Habs != null)
                    {
                        if (abs == null && Habs != null)
                        {
                            Habs.Add(xtocgraphs);
                        }
                    }
                    else
                    {
                        XElement hist = this._doc.XPathSelectElement("//history");
                        XElement NHabs = new XElement("abstract-group");
                        NHabs.Add(xtocgraphs);
                        hist.AddAfterSelf(NHabs);
                    }
                }

                //karups 21022025

                foreach (XElement Anotepara in this._doc.XPathSelectElements("//notes[@notes-type='Author_notes']").ToList())
                {
                    XElement abs = this._doc.XPathSelectElement("//abstract-group");
                    XElement keys = this._doc.XPathSelectElement("//kwd-group");
                    if (abs != null)
                    {
                        abs.AddAfterSelf(Anotepara);
                        Anotepara.Remove();
                    }
                    if (abs == null && keys != null)
                    {
                        keys.AddBeforeSelf(Anotepara);
                        Anotepara.Remove();
                    }
                }

                //foreach (XElement syn in this._doc.XPathSelectElements("//synopsis"))
                //{
                //    XElement abs = this._doc.XPathSelectElement("//abstract-group");
                //    if (abs != null)
                //    {
                //        abs.Add(syn);
                //        syn.Remove();
                //    }
                //}
                //hidden by karups abstract inbetween section para position issue 
                //foreach (XElement abstractpara in this._doc.XPathSelectElements("//p[@class='Abstract_Para']").ToList())
                //{
                //    XElement abs = this._doc.XPathSelectElement("//abstract-group/abstract");
                //    if (abs != null)
                //    {
                //        abs.Add(abstractpara);
                //        abstractpara.Remove();
                //    }
                //}
                //karups 26032025

                foreach (XElement lsi in this._doc.XPathSelectElements("//notes[@notes-type='author-present-addresses']/head").Where(h => h.Value.ToLower() == "present addresses").ToList())
                {
                    foreach (XElement ele in lsi.Parent.Descendants("p").Where(x => Regex.IsMatch(x.Value, @"^([\(\[]*([\u002A\u002B\u2020\u2021\u00A7\u00B6\u2551\u0023\u2225\u0024/*\d]+)[\)\]\.,\s]*)", RegexOptions.IgnoreCase)).ToList())
                        //foreach (XElement ele in lsi.XPathSelectElements("//notes[@notes-type='author-present-addresses']/p").Where(x => Regex.IsMatch(x.Value, @"^([\(\[]*([\u002A\u002B\u2020\u2021\u00A7\u00B6\u2551\u0023\u2225\u0024/*\d]+)[\)\]\.,\s]*)", RegexOptions.IgnoreCase)).ToList())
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

                foreach (XElement lsi in this._doc.XPathSelectElements("//notes[@notes-type='author-contributions']/head").Where(h => h.Value.ToLower() == "author contributions").ToList())
                {
                    foreach (XElement ele in lsi.Parent.Descendants("p").Where(x => Regex.IsMatch(x.Value, @"^([\(\[]*([\u002A\u002B\u2020\u2021\u00A7\u00B6\u2551\u0023\u2225\u0024/*\d]+)[\)\]\.,\s]*)", RegexOptions.IgnoreCase)).ToList())
                    //foreach (XElement ele in lsi.XPathSelectElements("//notes[@notes-type='author-contributions']/p").Where(x => Regex.IsMatch(x.Value, @"^([\(\[]*([\u002A\u002B\u2020\u2021\u00A7\u00B6\u2551\u0023\u2225\u0024/*\d]+)[\)\]\.,\s]*)", RegexOptions.IgnoreCase)).ToList())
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

                if (this._xml_type == ExportXml.XmlType.JATS_ACS)//notes crosslink - nivetha.
                {
                    foreach (XElement xEle in this._doc.XPathSelectElements("//contrib/xref").Reverse())
                    {
                        bool isCommented = false;

                        XElement xAff = this._doc.XPathSelectElements("//aff[@id]/label | //corresp[@id]/label | //notes[@id]//label").ToList().Where(x => x.Value.ToLower().Trim('.').Trim('[').Trim(']') == xEle.Value.ToLower()).FirstOrDefault();
                        if (xAff == null)
                        {
                            /* changed this by Saravanan on 03 Jan, 2025 */
                            if (xEle.Attributes("rid").Any())
                            {
                                xAff = this._doc.Descendants("aff").Where(e => e.Attributes("id").Any() && e.Attribute("id").Value == xEle.Attribute("rid").Value)?.FirstOrDefault();
                                if (xAff == null)
                                {
                                    XElement spanTag = CommentTag2SpanTag("xref " + xEle.Value + " not present in the document.");
                                    xEle.ReplaceWith(new XComment(this.GetOuterXML(spanTag)));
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
                                    if (xEle.Parent != null && xAff.Parent.Name.LocalName == "corresp" && xEle.Parent.Name.LocalName == "contrib" && !xEle.Parent.Attributes("corresponding").Any())
                                    {
                                        xEle.Parent.Add(new XAttribute("corresponding", "yes"));
                                    }
                                }
                                else if (xAff.Parent.Parent.Name.LocalName == "notes")
                                {
                                    xEle.Add(new XAttribute("rid", xAff.Parent.Parent.Attribute("id").Value));
                                }
                            }
                        }
                        //else if (xAff == null && xEle.Value == "*")
                        //{
                        //    xEle.Parent.Add(new XAttribute("corresponding", "yes"));
                        //    xEle.Add(new XAttribute("rid", "corr1"));
                        //}
                        else if (xAff == null && !isCommented)
                        {
                            /* changed this by Saravanan on 29 Nov, 2024 */
                            XElement spanTag = CommentTag2SpanTag("xref " + xEle.Value + " not present in the document.");
                            XComment comSpan = new XComment(this.GetOuterXML(spanTag));
                            //xEle.Add(comSpan);
                            xEle.ReplaceWith(comSpan);

                            //xEle.ReplaceWith(new XComment("xref " + xEle.Value + " not present in the document."));
                        }
                    }
                }
                #region grapical abstract and TOC -- nivetha
                try
                {
                    int num = 0;
                    string Findele = @"^(\s*)(\(|\[)?(\s*)((\W+|\S+)(\s*))?\s*((For|Figure)?(\s*)(as)?(\s*)(TOC|Graphic(al)?)(\s*)(for)?(\s*)((TOC|only|Abstract|Art|graphic(al)?|figure)(s)?)?|(Graphic(al)?|Entry)?(\s*)(For|Insert)?(\s*)(the)?(\s*)Table(\s*)of(\s*)Content(s)?(\:)?(\s*)(Use)?(\s*)((Only|artwork|Graphic(al)?)(s)?)?(\s*)(Only|here|abstract)?)(\s*)(\)|\]|\:)?(\s*)$";
                    //string Findele = @"^(\d+(\.)?)?\s*(For TOC only|Toc|For Table of Content Use Only|Graphic for TOC|Table of content\:? Graphical abstract|Graphical Abstract|(Graphic|Entry)?\s*(for)?\s*(the)?\s*Table of Contents\s*(Graphic(s)?)?\s*(Only)?|(Figure as)?\s*TOC\s*(Art|graphic|figure)(s)?|Graphic|Insert Table of Contents artwork here)\b(\:?)$";
                    XElement E2 = this._doc.XPathSelectElement("//processing-meta");
                    XElement tocgraph = new XElement("toc-graphic", new XAttribute("href", ""), new XAttribute("id", $"tgr{num + 1}"));

                    XElement abs = this._doc.XPathSelectElement("//abstract-group/toc-graphic");
                    XElement abx = this._doc.XPathSelectElement("//abstract-group");
                    XElement hist = this._doc.XPathSelectElement("//history");
                    foreach (XElement toc in this._doc.Descendants("p").Where(x => x.Value != null && x.Value.Any() && x.HasAttributes && x.FirstAttribute.Value != "Table_Caption" && Regex.IsMatch(x.Value, Findele, RegexOptions.IgnoreCase)).ToList())
                    {
                        if (E2 != null)
                        {
                            E2.Add(new XElement("x", toc.Value));
                        }
                        toc.Remove();
                        if (abx != null)
                        {
                            if (abs == null)
                            {
                                abx.Add(tocgraph);
                                num++;
                            }
                        }
                        else
                        {
                            XElement Nabx = new XElement("abstract-group");
                            Nabx.Add(tocgraph);
                            num++;
                            hist.AddAfterSelf(Nabx);
                        }
                    }
                    foreach (XElement sec in this._doc.XPathSelectElements("//sec/head[@class='s1']").Where(x => x.Value != null && x.Value.Any() && Regex.IsMatch(x.Value, Findele, RegexOptions.IgnoreCase)).ToList())
                    {
                        if (E2 != null)
                        {
                            E2.Add(new XElement("x", sec.Value));
                        }
                        sec.Remove();
                        if (abx != null)
                        {
                            if (abs == null)
                            {
                                abx.Add(tocgraph);
                                num++;
                            }
                        }
                        else
                        {
                            XElement Nabx = new XElement("abstract-group");
                            Nabx.Add(tocgraph);
                            num++;
                            hist.AddAfterSelf(Nabx);
                        }
                    }
                    foreach (XElement xtoc in this._doc.Descendants("x").Where(x => x.Value != null && x.Value.Any() && Regex.IsMatch(x.Value, Findele, RegexOptions.IgnoreCase)).ToList())
                    {
                        if (abx != null)
                        {
                            if (abs == null)
                            {
                                abx.Add(tocgraph);
                                num++;
                            }
                        }
                        else
                        {
                            XElement Nabx = new XElement("abstract-group");
                            Nabx.Add(tocgraph);
                            num++;
                            hist.AddAfterSelf(Nabx);
                        }
                    }
                }
                catch (Exception e)
                {
                    Console.WriteLine("Error occurred in Graphical abstract and TOC region:" + e.Message);
                }
                #endregion
                #region Remove empty section tags
                List<XElement> lsec = this._doc.XPathSelectElements("//body//sec").ToList();
                foreach (XElement xsec in lsec)
                {
                    if (xsec.IsEmpty)
                    {
                        xsec.Remove();
                    }
                }
                #endregion

                //Stams: 363154,395638
                foreach (XElement notes in this._doc.XPathSelectElements("//metadata//notes").Reverse().ToList())
                {
                    XElement absGrp = this._doc.XPathSelectElement("//abstract-group");
                    if (absGrp != null)
                    {
                        absGrp.AddAfterSelf(notes);
                        notes.Remove();
                    }
                }
                foreach (XElement notes in this._doc.XPathSelectElements("//notes"))
                {
                    XElement kwdGrp = notes.XPathSelectElement(".//kwd-group");
                    if (kwdGrp != null)
                    {
                        notes.AddAfterSelf(kwdGrp);
                        kwdGrp.Remove();
                    }
                }

                foreach (XElement docMeta in this._doc.XPathSelectElements("//document-meta"))
                {
                    if (docMeta.NextNode != null && docMeta.NextNode.NodeType == XmlNodeType.Element &&
                        Regex.IsMatch(((System.Xml.Linq.XElement)docMeta.NextNode).Name.LocalName.ToString(), "kwd\\-group", RegexOptions.IgnoreCase))
                    {
                        docMeta.Add(docMeta.NextNode);
                        docMeta.NextNode.Remove();
                    }
                }
                //end

                this.OrderElementAfter("//abstract-group", new List<XName> { "abstract", "abstract-graphic", "ascii-abstract", "dek", "synopsis", "ascii-synopsis", "cover-desc", "web-abstract", "hot-news-description", "paper-of-week-blurb", "rss-description", "plain-language-summary", "toc-weo", "toc-graphic" });
                //(abstract?, abstract-graphic*, ascii-abstract?, dek*, synopsis?, ascii-synopsis?, cover-desc?, web-abstract?, hot-news-description?, paper-of-week-blurb?, rss-description?, plain-language-summary?, toc-weo*, toc-graphic*)

                //PG4586::Vinothini
                #region Spirit #: 47898 - Supporting information
                this.ElementClean("//notes/supplementary-material/label", true);
                this.ElementClean("//notes/supplementary-material/caption");
                this.ElementClean("//notes/supplementary-material");
                #endregion

                this.ElementClean("//ack/label | //ack/title", true);

                this.TakeUp("//ack/p/def-list");
                this.TakeUp("//ack/def-list");

                foreach (XElement def in this._doc.XPathSelectElements("//ack//def-list"))
                {
                    XElement ack = def.Ancestors("ack").FirstOrDefault();
                    if (ack != null)
                    {
                        ack.AddAfterSelf(def);
                        def.Remove();
                    }
                }

                #region Spirit #:52139
                foreach (XElement def in this._doc.XPathSelectElements("//body/p/def-list|//body/sec/def-list"))
                {
                    XElement back = this._doc.XPathSelectElement("//back");
                    if (back != null)
                    {
                        back.AddFirst(def);
                        def.Remove();
                    }
                }
                this.CleanEmptyElement("//p");
                #endregion
                bool bAddedMROWInSuperscriptssSubscripts = false;
                if (bAddedMROWInSuperscriptssSubscripts)
                {
                    this.ElementCoverAbove("//mml:mi[@mathvariant='italic']", new XElement(this._mml + "mrow"));
                }

                //396074 Split italic into multiple tag
                if (this._pathInfo.IsFrontEnd == true)
                {
                    foreach (XElement mi in this._doc.XPathSelectElements("//mml:mi[@mathvariant='italic'] | //mml:mo[@mathvariant='italic']", this._nsm).ToList())//.Reverse())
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
                //karups math

                foreach(XElement xmfrac in this._doc.XPathSelectElements("//mml:mfrac", this._nsm).ToList())
                {
                    List<XElement> infrac = xmfrac.Elements().ToList();
                    if(infrac.Count() == 2)
                    {
                        foreach (XNode node in infrac)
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
                    }
                }
                //karups

                foreach (XElement melemenent in this._doc.XPathSelectElements("//mml:mi|//mml:mo|//mml:mn", this._nsm).Where(x => x.Value.Any() && x.Value != null && Regex.IsMatch(x.Value, @"\t")).ToList())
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
                        if (mtext.Attributes("mathvariant").Any())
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
                    else if (mtext.Value.Length > 1 && mtext.Attributes("mathvariant").Any() && mtext.Attribute("mathvariant").Value == "normal")//karups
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
                        ++count;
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
                                    if (miEle.Parent.Nodes().Count() == 2 && this._xml_type != ExportXml.XmlType.JATS_ACS)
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

                //foreach (XElement mimtextScript in this._doc.XPathSelectElements("//mml:mi", this._nsm).Where(x=>x.Value.Any()&&x.Value!=null&&!string.IsNullOrEmpty(x.Value) && x.Value.Length>1 && Regex.IsMatch(x.Value,@"(sin|cos|tan|sec|cosec|min|max)")).ToList())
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

                //foreach (XElement mimtextScript in this._doc.XPathSelectElements("//mml:mi", this._nsm).Where(x => x.Value.Any() && x.Value != null && !string.IsNullOrEmpty(x.Value) && x.Value.Length > 1 && Regex.IsMatch(x.Value, @"([^A-z0-1\s\p{P}])")).ToList())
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


                #endregion
                //root element attaribute updates
                this._doc.Root.SetAttributeValue("dtd-version", "1.03P");
                if (this._dtd == "ACS-v103g") { this._doc.Root.SetAttributeValue("dtd-revision", "g"); }
                else if (this._dtd == "JATS_JATS14") { this._doc.Root.SetAttributeValue("dtd-revision", "g"); }
                else { this._doc.Root.SetAttributeValue("dtd-revision", "f"); }
                if (!string.IsNullOrWhiteSpace(this.articleType))
                { this._doc.Root.Add(new XAttribute("nlm-article-type", this.articleType)); }
                else
                { this._doc.Root.SetAttributeValue("nlm-article-type", "research-article"); }
                this._doc.Root.SetAttributeValue(this._xml + "lang", "EN");
                //sprit 47841
                this._doc.Root.SetAttributeValue(XNamespace.Xmlns + "ACS", "http://namespace.acs.org/2008/acs");
                //end sprit 47841
                this.AttributeRename("//document", XNamespace.Xmlns + "mml", XNamespace.Xmlns + "m");
                if (this._doc.Root.Attribute(XNamespace.Xmlns + "m") == null) this._doc.Root.Add(new XAttribute(XNamespace.Xmlns + "m", "http://www.w3.org/1998/Math/MathML"));
                this.AttributeRename("//graphic", this._xlink + "href", "href");
                bool bUpdateNullValueinHref = this._dtd == "ACS-v103f" ? true : false;
                string sUpdateNullValueinHref = "";
                bool.TryParse(sUpdateNullValueinHref, out bUpdateNullValueinHref);

                this.AttributeAdd("//graphic", new XAttribute("position", "float"));
                if (bUpdateNullValueinHref) { this.AttributeUpdate("//graphic", "href", ""); }
                this.AttributeRemove("//def-list[child::def-list and @delimiter-char]", "delimiter-char");
                this.TakeUp("//back//bio-group");
                this.OrderAttribute("//contrib-group/contrib", new List<XName> { "contrib-type", "id", "corresponding" });
                this.AttributeRemove("//label[@font]", "font");
                this.AttributeRemove("//label[@format]", "format");
                #region Spirit #: 66338
                if (this._pathInfo.IsConversion)
                {
                    this.AttributeRename("//inline-graphic", this._xlink + "href", "href");
                    if (bUpdateNullValueinHref) { this.AttributeUpdate("//inline-graphic", "href", ""); }
                }
                if (this._pathInfo.IsFrontEnd) //STAMPID 452426
                {
                    this.AttributeRename("//inline-graphic", this._xlink + "href", "href");
                    if (bUpdateNullValueinHref) { this.AttributeUpdate("//inline-graphic", "href", ""); }
                }
                else
                { 
                    if (this._client.ToUpper() != "ACS") 
                    { 
                        this.AttributeRemove("//inline-graphic[@id]", "id"); 
                    } 
                }
                #endregion
                #region Spirit #:49844 - bio
                this.ElementRename("//bio//inline-graphic", new XElement("bio-pic", string.Empty));
                this.AttributeRename("//bio-pic", this._xlink + "href", "href");
                if (bUpdateNullValueinHref) { this.AttributeUpdate("//bio-pic", "href", ""); }
                List<XElement> biolist = this._doc.XPathSelectElements("//bio[@BioPresent='back']").ToList();
                if (biolist.Count > 0)
                {
                    bool bBioLocation = false;//124522 & 124521 
                                              //string sBioLocation = this._pathInfo.ClientPreferences.GetValue("BioLocationinBack", bBioLocation.ToString());
                                              //bool.TryParse(sBioLocation, out bBioLocation);
                    bool bBioPic = false;
                    //string sbioPic = this._pathInfo.ClientPreferences.GetValue("BioPic", bBioPic.ToString());
                    //bool.TryParse(sbioPic, out bBioPic);

                    XElement back = this._doc.XPathSelectElement("//back");
                    XElement bGrp = this._doc.XPathSelectElement("//bio-group");
                    foreach (XElement bioGraphy in biolist)
                    {
                        if (bBioPic)
                        {
                            List<XElement> bPic = bioGraphy.Elements("bio-pic").ToList();
                            if (bPic.Count == 0)
                            { bioGraphy.AddFirst(new XElement("bio-pic", new XAttribute("href", ""))); }
                        }
                        else if (bBioLocation)//124522 & 124521 
                        {
                            List<XElement> bPics = bioGraphy.Elements("bio-pic").ToList();
                            XElement bPic = this._doc.XPathSelectElement("//bio-pic");
                            if ((bPic != null) && (bPics.Count == 0))
                            {
                                bioGraphy.AddFirst(bPic);
                                bPic.Remove();
                            }
                        }
                        XAttribute bioPresent = bioGraphy.Attribute("BioPresent");
                        XElement node = bioGraphy.Ancestors("contrib").FirstOrDefault();
                        if (node != null)
                        {
                            XAttribute A1 = node.Attribute("id");
                            if (A1 != null)
                            { bioGraphy.SetAttributeValue("rid", A1.Value); }
                        }
                        if ((!this._pathInfo.IsFrontEnd) && (!bBioLocation))
                        {
                            if (bGrp != null)
                            {
                                if (bioPresent != null) bioPresent.Remove();
                                bGrp.Add(bioGraphy);
                                bioGraphy.Remove();
                            }
                        }
                        else
                        {
                            if (back != null)
                            {
                                if (bioPresent != null) bioPresent.Remove();
                                back.Add(bioGraphy);
                                bioGraphy.Remove();
                            }
                        }

                    }
                }
                this.AttributeRemove("//node()[@BioPresent]", "BioPresent");
                this.TakeUpIfLastChild("//bio/p/bio-pic");
                this.OrderElement("//bio", new List<XName> { "title", "live-change", "bio-pic", "p" });
                this.ElementClean("//bio-group");
                this.CleanEmptyElement("//bio/p", true); //124522 & 124521           
                this.CleanEmptyElement("//bio", true);//124522 & 124521 
                #endregion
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
                this.AttributeRemove("//row[@rowsep]", "rowsep"); //Spirit #:54219
                this.AttributeRemove("//tgroup", "rowsep");
                this.AttributeRemove("//tgroup", "colsep");
                this.AttributeRemove("//entry[@fill]", "fill");
                this.AttributeRemove("//entry[@colname]", "colname");
                this.ElementClean("//entry[@morerows='no']");
                this.AttributeRemove("//entry[@align]", "align");
                this.AttributeRemove("//entry[@char]", "char");
                this.AttributeRemove("//entry[@charoff]", "charoff");
                this.AttributeRemove("//entry[@valign]", "valign");
                this.AttributeRemove("//entry[@indent-left]", "indent-left");
                this.AttributeRemove("//entry[@indent-left-style]", "indent-left-style");
                this.ElementClean("//entry/p");
                this.ElementRename("//table//colspec", new XElement("colspec"), mappingAttributes: new Dictionary<XName, XName>() { { "align", "align" }, { "char", "char" }, { "colname", "colname" } });
                #region 59078
                if (!this._pathInfo.IsFrontEnd)
                {
                    this.AttributeRemove("//table//colspec", "align");
                    this.AttributeRemove("//table//colspec", "char");
                }
                #endregion
                #region 64163::Lakshmi
                string tableHeadAlign = string.Empty;

                if (this._pathInfo.IsFrontEnd)
                { tableHeadAlign = "center"; }

                #endregion
                this.ElementRename("//table-wrap//caption/p", new XElement("title"));
                //this.ElementRename("//table-wrap//caption", new XElement("title"));
                //ElementCoverBelow("//table-wrap//caption", new XElement("title"));//nivetha- commented due to duplicate title tag.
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
                this.ElementRename("//abstract[@abstract-type='graphical']", new XElement("abstract-graphic"));
                #region reference
                // this.ElementClean("//citation/person-group");
                this.CleanEmptyElement("//UnStructureRef");
                this.CleanEmptyElement("//UnStructureGroupRef");
                ElementRename("//citation//book-title", new XElement("source"));
                if (this._client.ToUpper() == "ACS")
                {
                    ElementRename("//citation//editor//given-names", new XElement("initials"));
                }
                ElementRename("//citation//editor", new XElement("name"));
                //AttributeAdd("//citation//editor", new XAttribute("person-group-type", "editor"));
                //ElementRename("//citation//editor", new XElement("person-group"));
                ElementRename("//citation//dataTitle", new XElement("title"));//to clear parser error dataTitle changed to title.
                if (this._client.ToUpper() == "ACS")
                {
                    ElementRename("//citation//author//given-names", new XElement("initials"));
                }
                ElementRename("//citation//author", new XElement("name"));
                ElementRename("//ref-list/ref/citation/eLocator", new XElement("elocation-id"));
                ElementRename("//ref-list/ref/citation/elocator", new XElement("elocation-id"));
                //ElementRename("//ref//addition-author", new XElement("etal"));

                //AttributeAdd("//citation//author", new XAttribute("person-group-type", "author"));
                //ElementRename("//citation//author", new XElement("person-group"));
                #region Spirit #: 56144
                //this.ElementCleanText("//citation[@citation-type='journal']/person-group[child::name]|//citation[child::ditto]/person-group[child::name]", new Regex(@"^[\s\.,:;\-\u2013]+$"));
                //this.ElementCleanText("//citation[@citation-type='journal']/person-group[child::name]|//citation[child::ditto]/person-group[child::name]", new Regex(@"^[,;]?[ ]?(and|&)[ ]?$", RegexOptions.IgnoreCase));
                //this.ElementCleanText("//citation[@citation-type='journal']|//citation[child::ditto]", new Regex(@"^[\)\]]?[\s]*[\.,:;]?( in:? | p{1,2}[\.]?[ ]?| [\(]?(?:ed|editor)s?\.?[\)]?[\.,:;]?|[ ]*(PMID|PMCID|DOI|Scopus)[:]?)[\s]*[\[\(]?$", RegexOptions.IgnoreCase));
                //this.ElementCleanText("//citation[@citation-type='journal']|//citation[child::ditto]", new Regex(@"^[\s\.,:;\-\u2013\(\)\[\]]+$"));
                //this.ElementCleanText("//citation[@citation-type='journal']|//citation[child::ditto]", new Regex(WordtoXmlconversion.SpiceBase._bibliography_free_text, RegexOptions.IgnoreCase)); //spirit 25923, 25790 
                //this.ElementCleanText("//citation[@citation-type='journal']//name | //element-citation|//citation[child::ditto]", new Regex(@"^[\s;,–\.:\-]+$"));
                //this.OrderElementAfter("//citation[@citation-type='journal']//name|//citation[child::ditto]//name", new List<XName> { "surname", "given-names", "prefix", "suffix" });
                #endregion
                if (this._pathInfo.WORKFLOW != "tnf")
                {
                    this.MandatoryElemntInJornalRef();
                }
                this.ElementClean("//access-date//bold | //access-date//italic | //access-date//monospace | //access-date//overline | //access-date//sc | //access-date//strike | //access-date//underline | //access-date//sub | //access-date//sup");
                this.ElementClean("//conf-date//bold | //conf-date//italic | //conf-date//monospace | //conf-date//overline | //conf-date//sc | //conf-date//strike | //conf-date//underline | //conf-date//sub | //conf-date//sup");
                this.ElementClean("//conf-loc//bold | //conf-loc//italic | //conf-loc//monospace | //conf-loc//overline | //conf-loc//sc | //conf-loc//strike | //conf-loc//underline | //conf-loc//sub | //conf-loc//sup");
                this.ElementClean("//day//bold | //day//italic | //day//monospace | //day//overline | //day//sc | //day//strike | //day//underline | //day//sub | //day//sup");
                this.ElementClean("//edition//bold | //edition//italic | //edition//monospace | //edition//overline | //edition//sc | //edition//strike | //edition//underline | //edition//sub | //edition//sup");
                this.ElementClean("//publisher-loc//bold | //publisher-loc//italic | //publisher-loc//monospace | //publisher-loc//overline | //publisher-loc//sc | //publisher-loc//strike | //publisher-loc//underline | //publisher-loc//sub | //publisher-loc//sup");
                this.ElementClean("//publisher-name//bold | //publisher-name//italic | //publisher-name//monospace | //publisher-name//overline | //publisher-name//sc | //publisher-name//strike | //publisher-name//underline | //publisher-name//sub | //publisher-name//sup");
                this.ElementClean("//source//bold | //source//italic | //source//monospace | //source//overline | //source//sc | //source//strike | //source//underline | //source//sub | //source//sup");
                this.ElementClean("//volume//bold | //volume//italic | //volume//monospace | //volume//overline | //volume//sc | //volume//strike | //volume//underline | //volume//sub | //volume//sup");
                this.ElementClean("//year//bold | //year//italic | //year//monospace | //year//overline | //year//sc | //year//strike | //year//underline | //year//sub | //year//sup");
                this.ElementClean("//issue//bold | //issue//italic | //issue//monospace | //issue//overline | //issue//sc | //issue//strike | //issue//underline | //issue//sub | //issue//sup");
                this.ElementClean("//issn//bold | //issn//italic | //issn//monospace | //issn//overline | //issn//sc | //issn//strike | //issn//underline | //issn//sub | //issn//sup");
                this.ElementClean("//isbn//bold | //isbn//italic | //isbn//monospace | //isbn//overline | //isbn//sc | //isbn//strike | //isbn//underline | //isbn//sub | //isbn//sup");
                //this.AttributeUpdate("//citation[@citation-type and descendant::uri]", "citation-type", "weblink");
                this.ElementClean("//head/ac");
                //this.AttributeRemove("//citation[@citation-type='other']", "citation-type");
                //this.ElementRename("//citation[@citation-type='journal']", new XElement("acs-titles"), mappingAttributes: new Dictionary<XName, XName>() { { "id", "id" } });
                //this.ElementRename("//citation[@citation-type='journal' or @citation-type='book']", new XElement("acs-titles"), mappingAttributes: new Dictionary<XName, XName>() { { "id", "id" } });
                if (this._pathInfo.WORKFLOW != "tnf")
                {
                    this.ElementRename("//citation[@citation-type='journal']", new XElement("acs-titles"), mappingAttributes: new Dictionary<XName, XName>() { { "id", "id" } });
                }
                if (WordtoXmlconversion.MainConversion.references.isContainsGroupRef)
                {
                    if (this._pathInfo.WORKFLOW != "tnf")
                    {
                        this.ElementRename("//citation[@citation-type='journal']", new XElement("acs-titles"), mappingAttributes: new Dictionary<XName, XName>() { { "id", "id" } });
                    }
                }
                if (this._pathInfo.IsFrontEnd)
                {
                    if (this._pathInfo.WORKFLOW != "tnf")
                    {
                        this.ElementRename("//citation[child::ditto]", new XElement("acs-titles"), mappingAttributes: new Dictionary<XName, XName>() { { "id", "id" } });
                    }
                }
                else
                {
                    this.ElementClean("//ditto");
                }
                this.AttributeUpdate("//citation[@citation-type='other_journal']", "citation-type", "journal");
                this.AttributeUpdate("//citation[@citation-type='other']", "citation-type", "journal");


                //Author note attribute rename
                this.AttributeUpdate("//notes[@notes-type='Author_notes']", "notes-type", "author-contributions");

                this.ElementClean("//acs-titles/person-group");
                this.ElementRename("//acs-titles//name", new XElement("acs-cite-author"), false);
                this.ElementCoverAbove("//acs-titles/collab[not(parent::acs-cite-author)]", new XElement("acs-cite-author"));
                this.ElementRename("//acs-cite-author/given-names | //person-group/name/given-names", new XElement("initials"), false);
                //this.ElementRename("//acs-cite-author/prefix", new XElement("suffix"), false);//65632  
                this.ElementRename("//acs-cite-author/prefix", new XElement("prefix"), false);
                foreach (XElement bprefix in this._doc.XPathSelectElements("//acs-cite-author/prefix", this._nsm))
                {
                    if (bprefix.Ancestors().ToList().Elements("surname").FirstOrDefault() != null)
                    {
                        XElement xsurname = bprefix.Ancestors().ToList().Elements("surname").FirstOrDefault();
                        xsurname.AddFirst(new XText(bprefix.Value + " "));
                    }
                    bprefix.Remove();
                }
                //acstitle surname
                foreach (XElement acssurname in this._doc.XPathSelectElements("//acs-cite-author", this._nsm).ToList())
                {
                    foreach (XElement surname in acssurname.Descendants("surname").ToList())
                    {
                        acssurname.AddFirst(surname);
                        surname.Remove();
                    }
                }
                this.ElementClean("//acs-titles/bold | //acs-titles/italic | //acs-titles/monospace | //acs-titles/overline | //acs-titles/sc | //acs-titles/strike | //acs-titles/underline | //acs-titles/sub | //acs-titles/sup", true);
                if (!WordtoXmlconversion.MainConversion.references.isContainsGroupRef)
                {
                    this.ElementClean("//ref/label", true);
                }
                //this.IncludeText("//citation/person-group", new Regex(@"^[\.|\,|\;|(\,)?(\s*)and(\s*)]"), ExportXml.Position.BackOutside);
                //this.ElementMergeTogether("//citation/person-group");
                this.AttributeAdd("//ref-list", new XAttribute("auto-number", "yes"));
                this.AttributeAdd("//ref-list", new XAttribute("auto-numbering-enabled", "on"));
                this.AttributeUpdate("//person-group[@person-group-type='author']", "person-group-type", "allauthors");
                this.MoveUp("//person-group[@person-group-type='allauthors']/etal", "person-group", MoveType.After);//124524
                //foreach (XElement doi in this._doc.XPathSelectElements("//ref/acs-titles/pub-id[@pub-id-type='doi']", this._nsm).ToList())
                //{
                //    foreach (XNode node in doi.Nodes())
                //    {
                //        if (node.NodeType == XmlNodeType.Text)
                //        {
                //            XText text = node as XText;
                //            Match match = Regex.Match(text.Value, WordtoXmlconversion.SpiceBase._doi, RegexOptions.IgnoreCase);
                //            if(match.Success)
                //            {
                //                string tx = Regex.Replace(text.Value, match.Value, "<doi></doi>");
                //                string txt = Regex.Replace(text.Value, match.Value, "", RegexOptions.IgnoreCase);
                //            }
                //        }
                //    }
                //}
                this.ElementRename("//pub-id[@pub-id-type='doi']", new XElement("doi"), false);
                this.ElementRename("//acs-titles/uri", new XElement("doi"), false);
                this.ElementRename("//citation/patent", new XElement("patent"), false);
                this.MoveBefore("//acs-titles", new List<XName> { "article-title" }, new List<XName> { "year" }); //64736
                this.MoveBefore("//acs-titles", new List<XName> { "source" }, new List<XName> { "year" }); //64736
                this.MoveBefore("//acs-titles", new List<XName> { "year" }, new List<XName> { "volume" }); //64736 //395649
                this.ElementRename("//acs-titles//article-id", new XElement("elocation-id"), false);// 124530
                this.ElementCleanText("//acs-titles|//acs-cite-author", new Regex(@"^[\s\.,:;\-\u2013()\u2212]+$"));
                this.ElementCleanText("//acs-titles|//acs-cite-author", new Regex(@"^[)]?[,;:]?[ ]?(and|&|p(p)?(.)?)[ ]?$", RegexOptions.IgnoreCase));
                bool bOrderElementinRef = true;
                if (bOrderElementinRef)
                { this.OrderElement("//acs-titles", new List<XName> { "label", "acs-cite-author", "etal", "article-title", "source", "year", "volume", "issue", "fpage", "lpage", "elocation-id", "uri", "note", "doi", "pub-id", "issn" }); } //124526
                #region Spirit #: 58811
                
                foreach (XElement element in this._doc.XPathSelectElements("//acs-titles/doi", this._nsm).Where(x=>x.Value.Any() && Regex.IsMatch(x.Value, @"^(doi(\.|\:|\;|\,)?(\s*))?((http(s)?\:\/\/((www\.)?(dx\.)?(doi\.)?org(\/|\:))?)?(http(s)?\:\/\/)?((www\.)?(dx\.)?(doi\.)?org(\/)?)?|doi)((\.|\:|\;|\,)?(\s*)(doi(\.|\:|\;|\,)?\s*)?)", RegexOptions.IgnoreCase)))
                {
                    if (element != null && Regex.IsMatch(element.Value, @"^(doi(\.|\:|\;|\,)?(\s*))?((http(s)?\:\/\/((www\.)?(dx\.)?(doi\.)?org(\/|\:))?)?(http(s)?\:\/\/)?((www\.)?(dx\.)?(doi\.)?org(\/)?)?|doi)((\.|\:|\;|\,)?(\s*)(doi(\.|\:|\;|\,)?\s*)?)", RegexOptions.IgnoreCase))
                    {
                        element.Value = Regex.Replace(element.Value, @"^(doi(\.|\:|\;|\,)?(\s*))?((http(s)?\:\/\/((www\.)?(dx\.)?(doi\.)?org(\/|\:))?)?(http(s)?\:\/\/)?((www\.)?(dx\.)?(doi\.)?org(\/)?)?|doi)((\.|\:|\;|\,)?(\s*)(doi(\.|\:|\;|\,)?\s*)?)", string.Empty,RegexOptions.IgnoreCase);
                    }
                }

                foreach (XElement element in this._doc.XPathSelectElements("//citation/uri", this._nsm).Where(x => x.Value.Any() && Regex.IsMatch(x.Value, @"^(doi(\.|\:|\;|\,)?(\s*))?(10\.[0-9]{4,}/)", RegexOptions.IgnoreCase)))
                {
                    element.Name = "doi";
                    if (element != null && Regex.IsMatch(element.Value, @"^doi(\.|\:|\;|\,)?(\s*)", RegexOptions.IgnoreCase))
                    {
                        Match match = Regex.Match(element.Value, @"^doi(\.|\:|\;|\,)?(\s*)", RegexOptions.IgnoreCase);
                        if (match.Success)
                        {
                            element.Value = Regex.Replace(element.Value, @"^"+match.Value, string.Empty, RegexOptions.IgnoreCase);
                            XText doitext = new XText(match.Value);
                            element.AddBeforeSelf(doitext);
                        }
                    }
                }

                //foreach (XElement element in this._doc.XPathSelectElements("//acs-titles", this._nsm))
                //{
                //    foreach (XNode node in element.Nodes())
                //    {
                //        if (node.NodeType == XmlNodeType.Text)
                //        {
                //            XText text = node as XText;
                //            string txt = Regex.Replace(text.Value, @"^([\.,; ]+)", "");
                //            text.ReplaceWith(new XElement("comment", txt));
                //        }
                //    }
                //}

                //karups
                this.ElementRename("//comment", new XElement("note"), false);
                this.ElementCoverBelow("//note[not(child::p)]", new XElement("p"));
                #endregion

                #region Spirit #: 62160
                if (this._pathInfo.IsFrontEnd)
                {
                    foreach (XElement element in this._doc.XPathSelectElements("//acs-titles[child::ditto and not(@parent-citation)]", this._nsm))
                    {
                        XNode pNode = element.PreviousNode;
                        do
                        {
                            if (pNode == null) break;
                            if (pNode.NodeType == XmlNodeType.Element)
                            {
                                XElement PreElement = pNode as XElement;
                                if (Regex.IsMatch(PreElement.Name.LocalName, "^(acs-titles|citation)$"))
                                {
                                    XAttribute A1 = PreElement.Attribute("id");
                                    if (A1 != null)
                                    { element.SetAttributeValue("parent-citation", A1.Value); }
                                }
                                break;
                            }
                            pNode = pNode.PreviousNode;
                        } while (true);
                    }
                }
                #endregion

                #region  ACP Reference acstitle Parser error
                foreach (XElement acs in this._doc.XPathSelectElements("//ref-list/ref/acs-titles").ToList())
                {
                    List<XElement> lele = acs.Elements().ToList();
                    if (lele != null && lele.Count() == 1 && lele[0].Name.LocalName == "note")
                    {
                        this.MoveUp("//ref-list/ref/acs-titles/note", "ref", MoveType.Front);
                        this.ElementClean("//ref[child::note]/acs-titles", true);
                    }
                }
                #endregion

                foreach (XElement E2 in this._doc.XPathSelectElements("//ref[descendant::article-id]", this._nsm))
                {
                    XElement FP = E2.Element("fpage");
                    XElement LP = E2.Element("lpage");
                    
                    if (FP == null && LP == null)
                    {
                        XElement E1 = E2.Descendants("article-id").FirstOrDefault();
                        if (E1 != null)
                        {
                            if (Regex.IsMatch(E1.Value, @"^(e(\d)+)"))
                            { this.ElementRename(E1, new XElement("elocation-id"), false); }
                            else if (Regex.IsMatch(E1.Value, @"^(0)")) //Spirit #: 58896
                            { this.ElementRename(E1, new XElement("elocation-id"), false); }
                        }
                    }
                }
                #region Spirit #: 54856
                #region spirit 66811
                {
                    this.AttributeAdd("//ref//citation[descendant::patent]", new XAttribute("citation-type", "patent"), update: true);

                    foreach (XElement E1 in this._doc.XPathSelectElements("//citation/patent", this._nsm))
                    {
                        if (!string.IsNullOrWhiteSpace(E1.Value))
                        {
                            if (Regex.IsMatch(E1.Value, @"^(\s*\d+[\,\d\s*]+)$"))
                            {
                                E1.SetAttributeValue("number", E1.Value);
                                E1.SetAttributeValue("office-code", "US");
                            }
                        }
                    }
                }
                #endregion

                // commented based on spirit 66811
                //foreach (XElement E2 in this._doc.XPathSelectElements("//citation/patent", this._nsm))
                //{
                //    E2.SetAttributeValue("number", E2.Value);
                //    E2.SetAttributeValue("office-code", "US");
                //}
                #endregion

                #endregion

                //this.OrderElement("//back", new List<XName> { "ack", "app", "object-group", "def-list", "end-notes-group", "notes", "ref-list", "bio" });
                this.OrderElement("//document-meta", new List<XName> { "doi", "document-title", "web-title", "document-subtitle", "contrib-group", "aff", "author-notes", "pub-date", "volume", "issue", "special-issue", "fpage", "lpage", "elocation-id", "product", "history", "permissions", "abstract-group", "notes", "kwd-group", "db-link-group", "index-entry-group", "conference", "related-document", "si-group", "title-page-graphic", "add-correct", "live-change" });
                this.OrderElement("//document-meta", new List<XName> { "doi", "document-title", "web-title", "document-subtitle", "contrib-group", "aff", "author-notes", "pub-date", "volume", "issue", "special-issue", "fpage", "lpage", "elocation-id", "product", "history", "permissions", "abstract-group", "notes", "kwd-group", "db-link-group", "index-entry-group", "conference", "related-document", "si-group", "title-page-graphic", "add-correct", "live-change" });

                #region XREF
                this.SupportingInformationFloats(); //PG4586::Vinothini - Spirit #: 47898
                this.ElementClean("//link-sec[@Type='MixedSection']");

                #region //203699::Praveen - Spirit #:63099
                bool bRemoveRefStyleInTableEntry = false;
                //string sRemoveRefStyleInTableEntry = this._pathInfo.ClientPreferences.GetValue("RemoveRefStyleInTableEntry", bRemoveRefStyleInTableEntry.ToString());
                //bool.TryParse(sRemoveRefStyleInTableEntry, out bRemoveRefStyleInTableEntry);

                if (bRemoveRefStyleInTableEntry)
                {
                    foreach (XElement exe in this._doc.XPathSelectElements("//entry/link-bib[descendant::xref]//sup"))
                    {
                        exe.Parent.SetAttributeValue("ref-style", "super");
                    }
                }
                #endregion

                #region Spirit::70210
                bool bReferenceMovetoBackmatterEnd = false;
                //string sReferenceMovetoBackmatterEnd = this._pathInfo.ClientPreferences.GetValue("ReferenceLocationBackmatterEnd", bReferenceMovetoBackmatterEnd.ToString());
                //bool.TryParse(sReferenceMovetoBackmatterEnd, out bReferenceMovetoBackmatterEnd);
                if (bReferenceMovetoBackmatterEnd && this._pathInfo.IsFrontEnd)
                {
                    XElement brefs = this._doc.XPathSelectElements("//back[descendant::ref-list]").FirstOrDefault();
                    if (brefs != null)
                    {
                        XElement refs = this._doc.XPathSelectElements("//back//ref-list").FirstOrDefault();
                        if (refs != null) { brefs.Add(refs); refs.Remove(); }
                    }
                }
                #endregion

                this.ElementClean("//link-bib[descendant::xref]//italic | //link-bib[descendant::xref]//bold | //link-bib[descendant::xref]//monospace | //link-bib[descendant::xref]//overline | //link-bib[descendant::xref]//strike | //link-bib[descendant::xref]//sans-serif | //link-bib[descendant::xref]//sup | //link-bib[descendant::xref]//sub");
                #region ////67246
                foreach (XElement xEle in this._doc.XPathSelectElements("//link-bib", this._nsm))
                {
                    if (xEle.PreviousNode != null && Regex.IsMatch(xEle.PreviousNode.ToString(), @"Ref(s)?(\.)?( )?$", RegexOptions.IgnoreCase) && xEle.Value.Contains("[") && !xEle.Value.Contains("("))
                    {
                        foreach (XElement xREf in xEle.Descendants("xref").ToList())
                        {
                            xREf.Add(new XAttribute("ref-style", "base-text"));
                        }
                    }
                    else if (xEle.PreviousNode != null && xEle.PreviousNode.ToString() == " " && xEle.PreviousNode.PreviousNode != null && Regex.IsMatch(xEle.PreviousNode.PreviousNode.ToString(), @"Ref(s)?(\.)?$", RegexOptions.IgnoreCase) && xEle.Value.Contains("[") && !xEle.Value.Contains("("))
                    {
                        foreach (XElement xREf in xEle.Descendants("xref").ToList())
                        {
                            xREf.Add(new XAttribute("ref-style", "base-text"));
                        }
                    }
                }
                #endregion
                this.ElementCleanText("//link-bib[descendant::xref]", new Regex(@"^[\s\(\)\[\]]+$"));

                bool bFigureFloats = false; //Spirit #:62472 
                                            //string sFigureFloats = this._pathInfo.ClientPreferences.GetValue("FigureFloats");
                                            //bool.TryParse(sFigureFloats, out bFigureFloats);
                if (bFigureFloats) { this.FigureFloats(); }

                foreach (XElement exele in this._doc.XPathSelectElements("//link-float/xref[starts-with(@rid, 'fig') or starts-with(@rid, 'tbl') or starts-with(@rid, 'sch') or starts-with(@rid, 'cht')] | //link-equation//xref"))
                { exele.SetAttributeValue("EmptyText", "Yes"); } //Spirit #:52877

                #region Spirit::70146
                bool bFloatCitationLinkIncludeSubPanel = false;
                //string sFloatCitationLinkIncludeSubPanel = this._pathInfo.ClientPreferences.GetValue("FloatCitationLinkIncludeSubPanel", bFloatCitationLinkIncludeSubPanel.ToString());
                //bool.TryParse(sFloatCitationLinkIncludeSubPanel, out bFloatCitationLinkIncludeSubPanel);
                if (bFloatCitationLinkIncludeSubPanel)
                {
                    foreach (XElement L1 in this._doc.XPathSelectElements("//link-float[descendant::xref]", this._nsm).Reverse())
                    {
                        if (L1.Nodes().Count() > 1)
                        {
                            List<XElement> linkXref = L1.Descendants("xref").ToList();
                            if (linkXref.Count > 1 && this._pathInfo.IsConversion) //123712
                            {
                                XElement XL1 = L1.Descendants("xref").FirstOrDefault();
                                XElement newele = new XElement("p");
                                while (XL1 != null)
                                {
                                    XNode N1 = XL1.NextNode;
                                    if (N1 != null)
                                    {
                                        if (N1.NodeType == XmlNodeType.Element)
                                        {
                                            XElement E1 = N1 as XElement;
                                            if (E1 != null && !string.IsNullOrEmpty(E1.Value))
                                            {
                                                newele.Add(E1);
                                                E1.Remove();
                                            }
                                        }
                                        else if (N1.NodeType == XmlNodeType.Text)
                                        {
                                            XText T1 = N1 as XText;
                                            if (T1 != null && !string.IsNullOrEmpty(T1.Value))
                                            {
                                                newele.Add(T1);
                                                T1.Remove();
                                            }
                                        }
                                    }
                                    else break;
                                }
                                if (newele != null && !string.IsNullOrEmpty(newele.Value))
                                {
                                    L1.AddAfterSelf(newele.Nodes());
                                }
                            }
                            else
                            {
                                XElement XL1 = L1.Descendants("xref").FirstOrDefault();
                                if (XL1 != null)
                                {
                                    XNode N1 = XL1.NextNode;
                                    if (N1 != null)
                                    {
                                        if (N1.NodeType == XmlNodeType.Element)
                                        {
                                            XElement E1 = N1 as XElement;
                                            if (E1 != null && E1.Name.LocalName == "bold" && !string.IsNullOrWhiteSpace(E1.Value))
                                            {
                                                Match match = Regex.Match(E1.Value, string.Format(@"^\(?({0})\)?", SpiceBase._prt1), RegexOptions.IgnoreCase);
                                                if (match.Success)
                                                {
                                                    L1.AddAfterSelf(E1);
                                                    E1.Remove();
                                                }
                                            }
                                        }
                                        else if (N1.NodeType == XmlNodeType.Text)
                                        {
                                            XText T1 = N1 as XText;
                                            if (T1 != null && !string.IsNullOrWhiteSpace(T1.Value))
                                            {
                                                Match match = Regex.Match(T1.Value, string.Format(@"^\(?({0})\)?", SpiceBase._prt1), RegexOptions.IgnoreCase);
                                                if (match.Success)
                                                {
                                                    L1.AddAfterSelf(T1);
                                                    T1.Remove();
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

                //	62417
                this.ElementMerge("//link-bib[descendant::xref]", skipAttributes: new List<XName> { "id" }, regexTextConnectors: null);
                foreach (XElement link in this._doc.XPathSelectElements("//link-float[descendant::xref] | //link-bib[descendant::xref] | //link-statement[descendant::xref] | //link-equation[descendant::xref] | //link-sec[descendant::xref] | //link-app[descendant::xref]", this._nsm).Reverse())
                {
                    if (link.Name == "link-bib")
                    {
                        List<XElement> linkXref = link.Descendants("xref").ToList();
                        foreach (XElement xref in linkXref)
                        { this.ElementRename(xref, new XElement("bibref")); }

                        if (linkXref.Count > 1) //Spirit::68715
                        {
                            List<string> listStr = new List<string>();
                            linkXref.ForEach(x =>
                            {
                                string strText = string.Empty;
                                //strText = Regex.Replace(x.Attribute("rid").Value, @"^(cit(\d+[a-z]*))+[\s]?(\p{L}+)+", "$1", RegexOptions.IgnoreCase);
                                strText = x.Attribute("rid").Value;
                                if (Regex.IsMatch(strText, @"^(cit)(\d+)$")) { listStr.Add(strText); }
                            });
                            ///var uniq = listStr.Union(listStr).ToList();
                            if (listStr.Count() != 1)
                            {
                                { this.ElementRename(link, new XElement("bibref-group"), false); }
                            }
                        }
                        else
                        {
                            if (linkXref.Count > 1)
                            { this.ElementRename(link, new XElement("bibref-group"), false); }
                        }
                    }
                    else
                    {
                        XElement xref = link.Element("xref");
                        if (xref != null)
                        {
                            XAttribute rid = xref.Attribute("rid");
                            XAttribute pmt = link.Attribute("primary-float-target");
                            this.ElementRename(link, new XElement("xref", new XAttribute("rid", rid.Value), (this._pathInfo.IsFrontEnd && pmt != null) ? new XAttribute(pmt.Name, pmt.Value) : null), false);
                        }
                    }
                }

                //karuppaswamy

                this.AttributeUpdate("//citation[not(@citation-type='computer-program' or @citation-type='report' or @citation-type='thesis' or @citation-type='weblink' or @citation-type='book') and (child::book-title or child::source or child::other-title) and (child::publisher-name or child::publisher-loc) and (child::year)]", "citation-type", "book");
                //this.AttributeUpdate("//citation[not(@citation-type='computer-program' or @citation-type='report' or @citation-type='thesis' or @citation-type='weblink' or @citation-type='gov') and not(child::conf-name or child::source) and (child::publisher-name or child::publisher-loc) and (child::article-title)]", "citation-type", "gov");
                this.AttributeUpdate("//citation[not(@citation-type='computer-program' or @citation-type='report' or @citation-type='thesis' or @citation-type='weblink' or @citation-type='confproc') and (child::conf-name or child::conf-loc or child::conf-date or child::conf-sponsor)]", "citation-type", "confproc");
                this.AttributeUpdate("//citation[not(@citation-type='computer-program' or @citation-type='report' or @citation-type='thesis' or @citation-type='weblink') and (child::other-title or child::source) and (child::url)]", "citation-type", "weblink");


                foreach (XElement E1 in this._doc.XPathSelectElements("//citation", this._nsm).Where(x=> x.Value.Any() && x.Value!=null && !string.IsNullOrEmpty(x.Value) && Regex.IsMatch(x.Value, "\b(unpublished|in press)\b", RegexOptions.IgnoreCase)))
                {
                    if(E1.Attributes().Count()>0 && E1.Attribute("citation-type") != null && E1.Attribute("citation-type").Value.Any() && E1.Attribute("citation-type").Value != null && !string.IsNullOrEmpty(E1.Attribute("citation-type").Value))
                    {
                        E1.Attribute("citation-type").Value = "unpublished";
                    }
                }

                foreach (XElement E1 in this._doc.XPathSelectElements("//citation", this._nsm).Where(x => x.Value.Any() && x.Value != null && !string.IsNullOrEmpty(x.Value) && Regex.IsMatch(x.Value, "\b(report)\b", RegexOptions.IgnoreCase)))
                {
                    if (E1.Attributes().Count() > 0 && E1.Attribute("citation-type") != null && E1.Attribute("citation-type").Value.Any() && E1.Attribute("citation-type").Value != null && !string.IsNullOrEmpty(E1.Attribute("citation-type").Value))
                    {
                        E1.Attribute("citation-type").Value = "report";
                    }
                }

                foreach (XElement E1 in this._doc.XPathSelectElements("//citation", this._nsm).Where(x => x.Value.Any() && x.Value != null && !string.IsNullOrEmpty(x.Value) && Regex.IsMatch(x.Value, "\b(patent)\b", RegexOptions.IgnoreCase)))
                {
                    if (E1.Attributes().Count() > 0 && E1.Attribute("citation-type") != null && E1.Attribute("citation-type").Value.Any() && E1.Attribute("citation-type").Value != null && !string.IsNullOrEmpty(E1.Attribute("citation-type").Value))
                    {
                        E1.Attribute("citation-type").Value = "patent";
                    }
                }

                foreach (XElement E1 in this._doc.XPathSelectElements("//citation", this._nsm).Where(x => x.Value.Any() && x.Value != null && !string.IsNullOrEmpty(x.Value) && Regex.IsMatch(x.Value, "\b(thesis|dissertation)\b", RegexOptions.IgnoreCase)))
                {
                    if (E1.Attributes().Count() > 0 && E1.Attribute("citation-type") != null && E1.Attribute("citation-type").Value.Any() && E1.Attribute("citation-type").Value != null && !string.IsNullOrEmpty(E1.Attribute("citation-type").Value))
                    {
                        E1.Attribute("citation-type").Value = "thesis";
                    }
                }
                //\b(proceedings)\b \b(incollection)\b

                this.ExcludeTextEnd("//xref[descendant::xref]", new Regex(@"([A-Z]([, ]+[0-9]*[A-Z][\)]?)*$)"));
                this.ExcludeTextEnd("//xref[descendant::xref]", new Regex(@"((?i)[a-z][ ]*(to|through|or|and|\u00E0|&|\u2013|\u007E|\u2212|\u223c|\-)[ ]*([0-9]*[A-z])?$|((?-i)[A-Z]((<sup>)?[0-9](</sup>)?)*)$)"));
                this.ExcludeTextEnd("//xref[descendant::xref]", new Regex(@"((?i)[A-Z][\)\(]?[ ]*(,|to|through|or|and|\u00E0|&|\u2013|\u007E|\u2212|\u223c|\-)[ ]*[\)\(]?([0-9]*[A-z])?(\))$)"));
                this.ExcludeTextEnd("//xref[descendant::xref]", new Regex(@"([ ]*(,|to|through|or|and|\u00E0|&|\u2013|\u007E|\u2212|\u223c|\-)[ ]*[\)\(]+([0-9]*[A-z]*)?(\))$)", RegexOptions.IgnoreCase));
                if (!this._pathInfo.IsConversion && !this._pathInfo.IsFrontEnd) this.ExcludeTextEnd("//xref[descendant::xref]", new Regex(@"[ ]*(to|through|or|and|\u00E0|&|\u2013|\u007E|\u2212|\u223c|\-|\,\s+|\,)[ ]*([0-9A-Z]+)$"), false);//Spirit#:52877

                foreach (XElement exele in this._doc.XPathSelectElements("//xref[@EmptyText='Yes']"))
                { exele.Value = string.Empty; } //Spirit #:52877
                this.AttributeRemove("//node()[@EmptyText]", "EmptyText");

                this.ElementClean("//link-float[descendant::xref] | //link-bib[descendant::bibref] | //link-statement[descendant::xref] | //link-equation[descendant::xref] | //link-sec[descendant::xref] | //link-app[descendant::xref]", false);
                this.AttributeRemove("//bibref[@ref-type]", "ref-type");
                foreach (XElement exele in this._doc.XPathSelectElements("//xref/xref[@ref-type='disp-formula' or starts-with(@rid, 'fig') or starts-with(@rid, 'tbl') or starts-with(@rid, 'sch') or starts-with(@rid, 'cht') or starts-with(@rid, 'sec')]"))
                { exele.Value = string.Empty; } //Spirit #:52877
                this.ElementClean("//bibref/*", true);
                this.ElementClean("//xref/xref/*", true);
                this.ElementCleanText("//bibref", new Regex(@"^(.+?)$"));
                this.ElementCleanText("//xref/xref", new Regex(@"^(.+?)$"));
                this.ElementClean("//bibref-group//italic | //bibref-group//bold | //bibref-group//monospace | //bibref-group//overline | //bibref-group//strike | //bibref-group//sans-serif | //bibref-group//sup | //bibref-group//sub");
                this.ElementCleanText("//bibref-group", new Regex(@"^[\s]+$"));

                #region '363881'
                bool bAddAlignCenter = true;
                //string sAddAlignCenter = this._pathInfo.ClientPreferences.GetValue("AddAlignCenterInSubHead", bAddAlignCenter.ToString());
                //bool.TryParse(sAddAlignCenter, out bAddAlignCenter);
                if ((this._client.ToUpper() == "ACS") && bAddAlignCenter == true && this._pathInfo.IsFrontEnd)
                {
                    foreach (XElement rowEle in this._doc.XPathSelectElements("//row[@row-type='sub-head']").ToList())
                    {
                        if (rowEle.XPathSelectElements(".//entry").ToList().Count == 1)
                        {
                            foreach (XElement entryEle in rowEle.XPathSelectElements(".//entry").ToList())
                            {
                                if (entryEle.Attributes().Count() != 0)//entryEle.Attributes() != null)
                                { entryEle.Attributes().Remove(); }
                                entryEle.SetAttributeValue("align", "center");
                            }
                        }
                    }
                }
                #endregion

                #region Spirit #:64221
                if (this._pathInfo.IsFrontEnd)
                {
                    foreach (XElement F1 in this._doc.XPathSelectElements("//xref[descendant::anchor and descendant::xref[starts-with(@rid, 'fig') or starts-with(@rid, 'tbl') or starts-with(@rid, 'sch') or starts-with(@rid, 'cht')]]").Reverse())
                    {
                        bool sprlink = false;
                        XElement prvnode = new XElement("xp");
                        XElement nxtnode = new XElement("xn");
                        foreach (XNode node in F1.Nodes())
                        {
                            if (node.NodeType == XmlNodeType.Element && !sprlink)
                            {
                                XElement EE1 = node as XElement;
                                if (EE1 != null && EE1.Name.LocalName == "xref")
                                {
                                    prvnode.Add(EE1);
                                    XNode T1 = EE1.NextNode;
                                    if (T1 != null && T1.NodeType == XmlNodeType.Text)
                                    {
                                        XText T2 = T1 as XText;
                                        if (!string.IsNullOrWhiteSpace(T2.Value) && Regex.IsMatch(T2.Value, @"^(\u002D|\u2010|\u2011|\u2012|\u2013|\u2014|\u2212|\u00AD|\uFE63|\uFF0D)$", RegexOptions.IgnoreCase))
                                        { sprlink = true; }
                                    }
                                }
                            }
                            else if (node.NodeType == XmlNodeType.Text && !sprlink)
                            {
                                XText TE1 = node as XText;
                                if (TE1 != null) prvnode.Add(TE1);
                            }
                            else if (node.NodeType == XmlNodeType.Element && sprlink)
                            {
                                XElement EE2 = node as XElement;
                                if (EE2 != null) nxtnode.Add(EE2);
                            }
                            else if (node.NodeType == XmlNodeType.Text && sprlink)
                            {
                                XText TE2 = node as XText;
                                if (TE2 != null) nxtnode.Add(TE2);
                            }
                        }
                        if (sprlink && prvnode.Nodes().Count() > 0 && nxtnode.Nodes().Count() > 0)
                        {
                            XAttribute attr = F1.Attribute("rid");
                            if (attr != null)
                            {
                                F1.AddBeforeSelf(new XElement(F1.Name.LocalName, new XAttribute("rid", attr.Value), prvnode.Nodes()));
                                F1.AddAfterSelf(nxtnode.Nodes());
                                F1.Remove();
                            }
                        }
                    }
                }
                #endregion

                #region 64166::Lakshmi
                bool bRemoveCommaInBibRefGroup = false;

                if (this._pathInfo.IsFrontEnd)
                { bRemoveCommaInBibRefGroup = true; }

                //string sRemoveCommaInBibRefGroup = this._pathInfo.ClientPreferences.GetValue("RemoveCommaInBibRefGroup", bRemoveCommaInBibRefGroup.ToString());
                //bool.TryParse(sRemoveCommaInBibRefGroup, out bRemoveCommaInBibRefGroup);

                if (bRemoveCommaInBibRefGroup)
                {
                    this.ElementCleanText("//bibref-group", new Regex(@"^([\,])$"));
                }
                #endregion
                #endregion

                #region Spirit #: 65747
                {
                    count = 0;
                    do
                    {
                        count = 0;
                        count += this.ElementClean("//xref/bold | xref/italic | //xref/monospace | //xref/overline | //xref/strike | //xref/sans-serif | //xref/sc");
                    } while (count > 0);
                }
                #endregion
                #region ProcessGroupReference
                if (WordtoXmlconversion.MainConversion.references.isContainsGroupRef)
                {
                    this.ProcessGroupReference();
                }
                #endregion
                //Remove attribute
                this.AttributeRemove("//email", this._xlink + "href");

                bool bRenameURItoExt = false;//123710
                                             //string sRenameURItoExt = "";
                                             //bool.TryParse(sRenameURItoExt, out bRenameURItoExt);
                if (bRenameURItoExt)
                {
                    foreach (XElement uriEle in this._doc.XPathSelectElements("//uri[@xlink:href]", this._nsm).ToList())
                    {
                        XAttribute att = uriEle.Attribute(this._xlink + "href");
                        if (att != null && !string.IsNullOrEmpty(uriEle.Value) && (uriEle.Value == att.Value))
                        {
                            att.Remove();
                        }
                    }
                }
                else
                {
                    this.AttributeRemove("//uri", this._xlink + "href");
                }
                if (bRenameURItoExt)//123710
                {
                    this.AttributeRename("//uri", this._xlink + "href", "href");
                    Dictionary<XName, XName> mappingAttributes = new Dictionary<XName, XName>();
                    mappingAttributes.Add("href", "href");
                    this.ElementRename("//uri[@href]", new XElement("ext-link"), mappingAttributes: mappingAttributes);
                }
                this.ElementClean("//email/italic | //email/bold | //email/monospace | //email/overline | //email/strike | //email/sans-serif");
                this.AttributeRemove("//abstract[@abstract-type]", "abstract-type");
                this.AttributeRemove("//abstract[@id]", "id");
                this.AttributeRemove("//mml:math", XNamespace.Xmlns + "mml");
                this.AttributeRemove("//list[@list-type]", "list-type");
                this.AttributeRemove("//def-list[@list-type]", "list-type");
                this.AttributeRemove("//def-list[@list-content]", "list-content");
                this.AttributeRemove("//term[@id]", "id");
                this.AttributeRemove("//th[@rowsep] | //td[@rowsep] | //tr[@rowsep]", "rowsep");

                bool bAddpositionforGraphicTagforACS = false; ///492057
                //string sAddpositionforGraphicTagforACS = this._pathInfo.ClientPreferences.GetValue("XML_AddpositionforGraphicTagforACS", bAddpositionforGraphicTagforACS.ToString());
                //bool.TryParse(sAddpositionforGraphicTagforACS, out bAddpositionforGraphicTagforACS);
                if ((this._pathInfo.IsFrontEnd || this._pathInfo.IsConversion) && this._client.ToUpper() != "ACS" && bAddpositionforGraphicTagforACS)
                {
                    this.AttributeAdd("//scheme//graphic[not(@position)]", new XAttribute("position", "float"));
                }
                else
                {
                    if (this._client.ToUpper() != "ACS" )
                    {
                        this.AttributeRemove("//scheme//graphic", "position");//karups
                    }
                }
                this.ElementClean("//initials/italic | //initials/bold | //initials/monospace | //initials/overline | //initials/strike | //initials/sans-serif");
                this.ElementClean("//toc-graphic/*", true);
                this.ElementClean("//abstract-graphic/*", true);

                if (this._pathInfo.IsFrontEnd && (this._client.ToUpper() != "ACS" && this._client.ToUpper() != "JATS14"))
                {
                    this.AttributeAdd("//disp-formula[not(@pre-labeled) and (child::graphic)]", new XAttribute("pre-labeled", "yes"));
                }

                #region Front End
                if (this._pathInfo.IsFrontEnd)
                {
                    #region Spirit #: 59284
                    this.AttributeAdd("//notes[@notes-type='si']//list[1]", new XAttribute("id", "silist"));
                    this.AttributeAdd("//notes[@notes-type='si']//list[1]", new XAttribute("list-type", "label"));
                    this.ElementClean("//notes[@notes-type='si']/head", true);
                    #endregion

                    #region Spirit #:61849
                    foreach (XElement element in this._doc.XPathSelectElements("//sup/sup", this._nsm).Reverse())
                    {
                        if (Regex.IsMatch(element.Value, @"^(\u0022|\u0027|\u002A|\u00B0|\u2018|\u2019|\u201C|\u201D|\u2032|\u2033|\u2034|\u2035|\u2036|\u2037|\u2057)$"))
                        { this.ElementRename(element, new XElement("style", new XAttribute("class", "ACS:reduce"))); }
                    }
                    #endregion
                }
                #endregion

                #region Spirit #:61835
                foreach (XElement element in this._doc.XPathSelectElements("//entry/bibref[not(@ref-style)]", this._nsm).Reverse())
                {
                    if (element.Parent.Nodes().Count() == 1)
                    { element.SetAttributeValue("ref-style", "base-text"); }
                }
                #endregion
                #region Spirit #:198390 e403047
                foreach (XElement element in this._doc.XPathSelectElements("//entry/bibref[@ref-style='super']", this._nsm).Reverse())
                {
                    if (element.Parent.Nodes().Count() == 1)
                    { element.SetAttributeValue("ref-style", "base-text"); }
                }
                #endregion



                this.ElementRename("//mml:mi[text()='%']", new XElement(this._mml + "mo")); //Spirit #: 63212

                #region Spirit::77991
                bool blbibrefGroupSeparator = false;//karups 24032025
                if (blbibrefGroupSeparator)
                {
                    this.ElementCleanText("//bibref-group", new Regex(@"^([\,\s]+)$"));
                }
                #endregion
                #region 66195::Lakshmi
                bool bLeftRightBrokenToMo = false;

                if (this._pathInfo.IsFrontEnd || this._pathInfo.IsConversion)
                { bLeftRightBrokenToMo = true; }

                //string sLeftRightBrokenToMo = this._pathInfo.ClientPreferences.GetValue("LeftRightBrokenToMo", bLeftRightBrokenToMo.ToString());
                //bool.TryParse(sLeftRightBrokenToMo, out bLeftRightBrokenToMo);

                if (bLeftRightBrokenToMo)
                {
                    this.ElementRename("//mml:mi[text()='\u2329' or text()='\u232A']", new XElement(this._mml + "mo"));
                }
                #endregion

                if (bRemoveRefStyleInTableEntry)
                {
                    this.AttributeRemove("//entry/bibref[@ref-style = 'super']", "ref-style");
                }

                foreach (XElement exe in this._doc.XPathSelectElements("//entry/bibref").ToList())
                {
                    if(exe.Attributes("ref-style").Any())
                    {
                        exe.SetAttributeValue("ref-style", "superscript");
                    }
                    else
                    {
                        exe.Add(new XAttribute("ref-style", "superscript"));
                    }
                }

                #region sequential id for section
                {
                    List<XElement> secLabels = this._doc.XPathSelectElements("//sec/label", this._nsm).ToList();

                    if (secLabels.Count == 0)
                    {
                        this.SequentialIDForSection(new List<string> { "//sec[not(ancestor::sec)]", "//sec[not(ancestor::sec)]/sec", "//sec[not(ancestor::sec)]/sec/sec", "//sec[not(ancestor::sec)]/sec/sec/sec", "//sec[not(ancestor::sec)]/sec/sec/sec/sec", "//sec[not(ancestor::sec)]/sec/sec/sec/sec/sec", "//sec[not(ancestor::sec)]/sec/sec/sec/sec/sec/sec", "//sec[not(ancestor::sec)]/sec/sec/sec/sec/sec/sec/sec", "//sec[not(ancestor::sec)]/sec/sec/sec/sec/sec/sec/sec/sec" }, "//sec[not(ancestor::sec)]");
                    }
                }
                #endregion

                this.CleanSpace("//sec/label | //app/label", ExportXml.Position.BackInside, true, @"[\.,;\s\u00A0\u2009]", true);

                #region Spirit #: 63755
                foreach (XElement mi in this._doc.XPathSelectElements("//inline-formula//mml:mi", this._nsm).Reverse())
                {
                    string value = string.Empty;
                    if (this.CambriaScript.TryGetValue(mi.Value, out value))
                    { mi.SetValue(value); }
                }
                #endregion

                #region 64170::Lakshmi            
                bool bXTagPositionInFirstSection = false;

                if (this._pathInfo.IsFrontEnd)
                { bXTagPositionInFirstSection = true; }


                if (bXTagPositionInFirstSection)
                {
                    List<XElement> XList = this._doc.XPathSelectElements("//x[not(ancestor::sec[@id='sec1'])]").ToList();

                    XElement sec = this._doc.XPathSelectElement("//sec[@id='sec1']");
                    if (sec != null)
                    {
                        XElement para = sec.Descendants("p").FirstOrDefault();
                        if (para != null)
                        {
                            bool canAfter = false;
                            XNode node = para.FirstNode;
                            while (node != null && node.NodeType == XmlNodeType.Element)
                            {
                                XElement x = node as XElement;
                                if (x != null && x.Name.LocalName == "x")
                                {
                                    canAfter = true;
                                    XNode node1 = node.NextNode;
                                    if (node1 != null && node1.NodeType == XmlNodeType.Element)
                                    {
                                        XElement x1 = node as XElement;
                                        if (x1 != null && x1.Name.LocalName == "x")
                                        {
                                            node = node1;
                                        }
                                        else break;
                                    }
                                    else break;
                                }
                                else break;
                            }
                            if (node != null)
                            {
                                if (canAfter)
                                {
                                    node.AddAfterSelf(XList);
                                }
                                else
                                {
                                    para.AddFirst(XList);
                                }
                            }
                        }
                    }

                    foreach (XElement element in XList.OfType<XElement>().Reverse())
                    {
                        element.Remove();
                    }
                    this.CleanEmptyElement("//p");
                }
                #endregion

                this.SetContribMetaFromMeta();

                this.BasedOnAffiliationRingidFromMeta();

                foreach (var contribdata in this._doc.XPathSelectElements("//contrib-group/contrib"))//nivetha-- to combine contrib-meta in each author.
                {
                    List<XElement> cmeta = contribdata.Descendants("contrib-meta").ToList();
                    if (cmeta.Count > 1)
                    {
                        for (int i = 1; i < cmeta.Count; i++)
                        {
                            cmeta[0].Add(cmeta[i].Nodes());
                            cmeta[i].Remove();
                        }
                    }
                }

                #region Degree symbol 	66837 
                //string degUnit = @"(\u00BA|0|o|O|\u25E6|\u00B0|\u25CB)"; //Added 'E' for spirit 14977 
                //Regex degree = new Regex(String.Format(@"(?:(?<degDigit>\b\d+[\s]*)(?<degGroup><sup\>{0}\<\/sup\>[CFKE]))\b", degUnit));
                //foreach (XElement xEl in this._doc.XPathSelectElements("//p").ToList())
                //{
                //    // 
                //    foreach (Match Mat in degree.Matches(xEl.ToString ()).Cast<Match>().ToList())
                //    {
                //        if (!string.IsNullOrEmpty(Mat.Groups["degGroup"].Value))
                //        {
                //            ExportXml_Common.TextReplace(xEl, Mat.Value , Mat.Groups["degDigit"].Value +@"°" + Mat.Groups["degGroup"].Value.ToArray().Last(), false);
                //        }
                //    }
                //}
                #endregion

                #region ////67246
                foreach (XElement xEle in this._doc.XPathSelectElements("//bibref[@ref-style='base-text' and parent::bibref-group]", this._nsm))
                {
                    if (xEle.Parent.Name.LocalName == "bibref-group" && xEle.Parent.Attribute("ref-style") == null)
                    {
                        xEle.Parent.Add(new XAttribute("ref-style", "base-text"));
                    }
                }
                this.AttributeRemove("//bibref[@ref-style='base-text' and parent::bibref-group]", "ref-style");
                this.AttributeRemove("//table-wrap//bibref-group[@ref-style='base-text']", "ref-style");
                #endregion

                //The header “acknowledgements” should be always “acknowledgements” (US spelling) and “conclusion” should be “conclusions”. [FrontEnd]
                if ((this._client.ToUpper() != "ACS" && this._client.ToUpper() != "JATS14") && this._pathInfo.IsFrontEnd == true)
                {
                    foreach (XElement xEle in this._doc.XPathSelectElements("//head", this._nsm))
                    {
                        if (xEle.Value != "" && Regex.IsMatch(xEle.Value, "^acknowledgement(s)*$", RegexOptions.IgnoreCase))
                        {
                            xEle.Value = "acknowledgements";
                        }
                        else if (xEle.Value != "" && Regex.IsMatch(xEle.Value, "^conclusion$", RegexOptions.IgnoreCase))
                        {
                            xEle.Value = "conclusions";
                        }
                    }
                }

                #region '371627,403036'
                if ((this._client.ToUpper() != "ACS" && this._client.ToUpper() != "JATS14") && this._pathInfo.IsFrontEnd == true)
                {
                    foreach (XElement xEle in this._doc.XPathSelectElements("//bibref-group//bibref", this._nsm).ToList())
                    {
                        if (xEle.NextNode != null && xEle.NextNode.NodeType.ToString().ToLower() == "text"
                            && Regex.IsMatch(((System.Xml.Linq.XText)xEle.NextNode).Value, "^(\\–[ ]*|\\−[ ]*|\\-[ ]*|,[ ]*|&#x2212;|&#x2013;)+$", RegexOptions.IgnoreCase))

                        {
                            if (xEle.NextNode.NextNode != null && xEle.NextNode.NextNode.NodeType.ToString().ToLower() == "element" &&
                                ((System.Xml.Linq.XElement)xEle.NextNode.NextNode).Name.ToString().ToLower() == "bibref")
                            {
                                xEle.NextNode.Remove();
                            }
                            else if (xEle.NextNode.NextNode != null && xEle.NextNode.NextNode.NodeType.ToString().ToLower() == "text" &&
                                    Regex.IsMatch(((System.Xml.Linq.XText)xEle.NextNode.NextNode).Value, "^([ ]+)+$", RegexOptions.IgnoreCase))
                            {
                                xEle.NextNode.Remove();
                                xEle.NextNode.Remove();
                            }

                        }
                    }
                }
                #endregion

                if (this._pathInfo.IsFrontEnd)
                {
                    this.AttributeRemove("//x[@language]", "language");
                }

                this.AttributeRemove("//doi[@suppress-in-print]", "suppress-in-print");

                #region ACP Crosslink notes in author
                if (this._xml_type == ExportXml.XmlType.JATS_ACS)//notes crosslink - nivetha.
                {
                    foreach (XElement xEle in this._doc.XPathSelectElements("//contrib/xref").ToList())
                    {
                        XElement xAff = this._doc.XPathSelectElements("//notes[@id]/label").Where(x => x.Value.ToLower() == xEle.Value.ToLower()).FirstOrDefault();
                        if (xAff != null && xEle.Attribute("rid") == null)
                        {
                            xEle.Add(new XAttribute("rid", xAff.Parent.Attribute("id").Value));
                        }
                        else if (xAff != null && xEle.Attribute("rid") != null)
                        {
                            xEle.Attribute("rid").Value = xAff.Parent.Attribute("id").Value;
                        }
                    }

                }
                #endregion
                #region ACP Crosslink footnoteref -- nivetha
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
                #endregion
                #region ACP URI
                ApplyURLTag1(_doc);
                //karups
                //foreach (XElement URIEle in this._doc.XPathSelectElements("//uri"))
                //{
                //    XNode Mainnod = URIEle.FirstNode.NextNode;
                //    while (Mainnod != null && Mainnod.NodeType == XmlNodeType.Element)
                //    {
                //        XNode xtemp = Mainnod.NextNode;
                //        URIEle.AddAfterSelf(Mainnod);
                //        Mainnod.Remove();
                //        Mainnod = xtemp;
                //    }
                //}
                #endregion
                #region ACP table footnote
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
                this.SchemeFigFootNoteCrossLink(ref this._doc);//scheme footnote crosslink nivetha
                //this.ElementRename("//table-wrap-foot/fn/sup[1]", new XElement("label"));
                
                #endregion
                #region Email tagging
                ApplyEmailtag(_doc);
                ApplylabelFig(_doc);
                this.ElementClean("//email/phone", false);
                #endregion
                #region ACP Affiliation
                this.ElementMerge("//organization");
                //PunctuationAffiliation(ref this._doc);
                this.ElementClean("//aff/postBox", false);
                #endregion

                // karups corresponding 

                int corrcount = 0;
                foreach (XElement multcorr in this._doc.XPathSelectElements("//author-notes/corresp").Where(x => x.Value.Any() && x.Value != null && Regex.IsMatch(x.ToString(), @"(<label>)", RegexOptions.IgnoreCase) && Regex.IsMatch(x.ToString(), @"(<email>)", RegexOptions.IgnoreCase)).ToList())
                {
                    XElement labelcorr = multcorr.XPathSelectElement("label");
                    XElement E2 = this._doc.XPathSelectElement("//metadata/processing-meta");                    
                    foreach (XElement emailcorr in multcorr.XPathSelectElements("//CorrAuth|//CorrPara").Where(x=>x.Value.Any() && x.Value!=null && !string.IsNullOrEmpty(x.Value) && Regex.IsMatch(x.ToString(), @"\<email\>")).ToList())
                    {
                        corrcount++;
                        XElement NewCorr = new XElement("corresp", new XAttribute("id", "cor" + corrcount));
                        NewCorr.Add(labelcorr);
                        NewCorr.Add(emailcorr.Nodes());
                        multcorr.AddBeforeSelf(NewCorr);
                    }
                    if (E2 != null)
                    {
                        XElement xEle = new XElement("x", multcorr.Value);
                        //E2.Add(xEle);
                        multcorr.Remove();
                    }
                }

                this.ElementClean("//corresp/CorrAuth", false);

                this.SequentialIDForTableFootnote();

                List<XElement> ToCorrAuthor = this._doc.XPathSelectElements("//contrib//xref[@rid='cor1']", this._nsm).ToList();
                List<XElement> ToAuthCorr = this._doc.XPathSelectElements("//author-notes/corresp", this._nsm).ToList();
                int Tocorresp = 0;
                if (ToCorrAuthor.Count > 1 && ToAuthCorr.Count >1)
                {
                    foreach (XElement link in ToCorrAuthor.ToList())
                    {
                        XAttribute A1 = link.Attribute("rid");
                        if (A1 != null && Regex.IsMatch(A1.Value, @"^(cor1)$"))
                        {
                            Tocorresp++;
                            Regex match = new Regex(@"^(cor1)$");
                            A1.Value = match.Replace(A1.Value, "cor" + Tocorresp);
                        }
                    }
                }
                // karups corresponding 

                #region Notes cross link (Support information)
                //if (this._pathInfo.WORKFLOW != "lea")
                //{
                //Karups 16032025
                XElement sinote = this._doc.XPathSelectElement("//notes[@notes-type='si']");
                string siArr = null;
                if (sinote != null)
                {
                    XAttribute A0 = sinote.Attribute("id");
                    if (A0 != null) { siArr = A0.Value; }
                    var DumPatter = @"\b((Tab|Fig|Sch|Eq(n)?|Text|Chap)(\.)?(le|ure|eme|uation|ter)?(s)?(\s*)(\.)?(\s*)(\d+([a-z])?)(?:(\s*)(-|,|\;|\u2013|\u002D|(,)?(\s*)and)?(\s*)(\d+([a-z])?))*)(((\s*)(-|,|\;|\u2013|\u002D|(,)?(\s*)and)?(\s*)((s)\d+[a-z]?)((\s*)(-|,|\;|\u2013|\u002D|(,)?(\s*)and)?(\s*)((s)\d+[a-z]?))?)*)";
                    foreach (XElement si in this._doc.XPathSelectElements("//body//p").Where(x => x != null && x.Value != null && !string.IsNullOrEmpty(x.Value) && Regex.IsMatch(x.Value, DumPatter, RegexOptions.IgnoreCase)).ToList())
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
                                            XElement newElement = XElement.Parse("<new>" + NodTex.ToString() + "</new>", LoadOptions.PreserveWhitespace);
                                            if (newElement != null) outContent = outContent.Replace(match.Value, NodTex);
                                            listduplabel.Add(match.Value);
                                        }
                                    }
                                }
                            }
                            XElement xnewElement = XElement.Parse("<new>" + outContent + "</new>");
                            xnewElement = XElement.Parse(xnewElement.ToString(), LoadOptions.PreserveWhitespace);
                            if (xnewElement != null) xNodeText.ReplaceWith(xnewElement.Nodes());
                        }
                    }
                    
                    foreach (XElement si in this._doc.XPathSelectElements("//body//p").Where(x => x != null && x.Value != null && !string.IsNullOrEmpty(x.Value) && Regex.IsMatch(x.Value, @"((\(|\[)?(\bSupplementary|\bsi|\bSupporting(\s*)Information)(\)|\])?(\s*)(Tab|Fig|Sch|Eq(n)?|Chart|Movie|Text|Sect)(\.)?(ion|le|ure|eme|uation)?(s)?(\s*)(\.)?(\s*)(\(|\[)?((\d+[a-z]?((-|,|(,)?(\s*)and)?(\s*)(\d+[a-z]?))?)((-|,|(,)?(\s*)and)?(\s*)(\d+[a-z]?)((-|,|(,)?(\s*)and)?(\s*)(\d+[a-z]?))?)*)(\)|\])?)", RegexOptions.IgnoreCase)).ToList())
                    {
                        foreach (XNode xNodeText in si.DescendantNodes().Where(x => x != null && x.NodeType == XmlNodeType.Text && Regex.IsMatch(x.ToString(), @"((\(|\[)?(\bSupplementary|\bsi|\bSupporting(\s*)Information)(\)|\])?(\s*)(Tab|Fig|Sch|Eq(n)?|Chart|Movie|Text|Sect)(\.)?(ion|le|ure|eme|uation)?(s)?(\s*)(\.)?(\s*)(\(|\[)?((\d+[a-z]?((-|,|(,)?(\s*)and)?(\s*)(\d+[a-z]?))?)((-|,|(,)?(\s*)and)?(\s*)(\d+[a-z]?)((-|,|(,)?(\s*)and)?(\s*)(\d+[a-z]?))?)*)(\)|\])?)", RegexOptions.IgnoreCase)).ToList())
                        {
                            string outContent = xNodeText.ToString();
                            List<string> listduplabel = new List<string>();
                            foreach (Match match in Regex.Matches(xNodeText.ToString(), string.Format(@"({0})", @"((\(|\[)?(\bSupplementary|\bsi|\bSupporting(\s*)Information)(\)|\])?(\s*)(Tab|Fig|Sch|Eq(n)?|Chart|Movie|Text|Sect)(\.)?(ion|le|ure|eme|uation)?(s)?(\s*)(\.)?(\s*)(\(|\[)?((\d+[a-z]?((-|,|(,)?(\s*)and)?(\s*)(\d+[a-z]?))?)((-|,|(,)?(\s*)and)?(\s*)(\d+[a-z]?)((-|,|(,)?(\s*)and)?(\s*)(\d+[a-z]?))?)*)(\)|\])?)"), RegexOptions.IgnoreCase))
                            {
                                if (!listduplabel.Contains(match.Value) && match != null && !string.IsNullOrEmpty(match.Value) && match.Success && Regex.IsMatch(match.Value, @"((\(|\[)?(\bSupplementary|\bsi|\bSupporting(\s*)Information)(\)|\])?(\s*)(Tab|Fig|Sch|Eq(n)?|Chart|Movie|Text|Sect)(\.)?(ion|le|ure|eme|uation)?(s)?(\s*)(\.)?(\s*)(\(|\[)?((\d+[a-z]?((-|,|(,)?(\s*)and)?(\s*)(\d+[a-z]?))?)((-|,|(,)?(\s*)and)?(\s*)(\d+[a-z]?)((-|,|(,)?(\s*)and)?(\s*)(\d+[a-z]?))?)*)(\)|\])?)", RegexOptions.IgnoreCase))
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

                    foreach (XElement si in this._doc.XPathSelectElements("//body//p").Where(x => x != null && x.Value != null && !string.IsNullOrEmpty(x.Value) && Regex.IsMatch(x.Value, @"\b(Supplementary|Supporting)(\s*)Information(\s*)(\d+)\b")).ToList())
                    {
                        foreach (XNode xNodeText in si.DescendantNodes().Where(x => x != null && x.NodeType == XmlNodeType.Text && x.Parent!=null && x.Parent.Name.LocalName != "xref" && Regex.IsMatch(x.ToString(), @"\b(Supplementary|Supporting)(\s*)Information(\s*)(\d+)\b")).ToList())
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

                    foreach (XElement si in this._doc.XPathSelectElements("//body//p").Where(x => x != null && x.Value != null && !string.IsNullOrEmpty(x.Value) && Regex.IsMatch(x.Value, @"\b(SI(\d+)?)\b")).ToList())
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
                }
               
                Crosslinking clbmnotes = new Crosslinking(this._doc, this._lang, LinkableObjectType.BMNotes, ref this._pathInfo);
                clbmnotes.GetLinkableObject();
                clbmnotes.CrossReferObjects();
                this.ElementClean("//link-bmnotes", false);

                //this.MergeSubPanelWithLink("//xref[@rid='"+ siArr +"']", "xref", @"([\u002D\u2013\s*\,]|(\,)?(\s*)and )");

                foreach (XElement xele in this._doc.XPathSelectElements("//p").Where(x => x.Value.Any() && x.Value != null && Regex.IsMatch(x.ToString(), @"(\<xref rid=""notes(\d+)""\>)([^<>]+?)(\<\/xref\>)((\s*)((,)?(\s*)(and|in)|-|\u2013|\u002D|\,|\;)?(\s*)(\(|\[))(\<xref rid=""notes\2""\>)([^<>]+?)(\<\/xref\>)(\)|\])", RegexOptions.IgnoreCase)).ToList())
                {
                    String Lastbolxele = xele.ToString();
                    Lastbolxele = Regex.Replace(Lastbolxele, @"(\<xref rid=""notes(\d+)""\>)([^<>]+?)(\<\/xref\>)((\s*)((,)?(\s*)(and|in)|-|\u2013|\u002D|\,|\;)?(\s*)(\(|\[))(\<xref rid=""notes\2""\>)([^<>]+?)(\<\/xref\>)(\)|\])", "$1$3$5$14$16$4");
                    XElement NewXmlItem = XElement.Parse(Lastbolxele,LoadOptions.PreserveWhitespace);
                    xele.Value = string.Empty;
                    xele.Add(NewXmlItem.Nodes());
                }
                foreach (XElement xele in this._doc.XPathSelectElements("//p").Where(x => x.Value.Any() && x.Value != null && Regex.IsMatch(x.ToString(), @"(\<xref rid=""notes(\d+)""\>)([^<>]+?)(\<\/xref\>)((\s*)((,)?(\s*)(and|in)|-|\u2013|\u002D|\,|\;)?(\s*))(\<xref rid=""notes\2""\>)([^<>]+?)(\<\/xref\>)", RegexOptions.IgnoreCase)).ToList())
                {
                    String Lastbolxele = xele.ToString();
                    Lastbolxele = Regex.Replace(Lastbolxele, @"(\<xref rid=""notes(\d+)""\>)([^<>]+?)(\<\/xref\>)((\s*)((,)?(\s*)(and|in)|-|\u2013|\u002D|\,|\;)?(\s*))(\<xref rid=""notes\2""\>)([^<>]+?)(\<\/xref\>)", "$1$3$5$13$4");
                    XElement NewXmlItem = XElement.Parse(Lastbolxele, LoadOptions.PreserveWhitespace);
                    xele.Value = string.Empty;
                    xele.Add(NewXmlItem.Nodes());
                }
                foreach (XElement xele in this._doc.XPathSelectElements("//p").Where(x => x.Value.Any() && x.Value != null && Regex.IsMatch(x.ToString(), @"(\<xref rid=""notes(\d+)""\>)([^<>]+?)(\<\/xref\>)(((-|\,|\;|(,)?(\s*)(and|in)|\u2014|\u2013|\u2012|\u002D)?(\s*)((s\d+|[a-z])\b|(\(|\[)(s\d+|[a-z])(\)|\])))((-|\,|\;|(,)?(\s*)(and|in)|\u2014|\u2013|\u2012|\u002D)?(\s*)((\(|\[)(s\d+|[a-z])(\)|\])|(s\d+|[a-z])\b))?)", RegexOptions.IgnoreCase)).ToList())
                {
                    String Lastbolxele = xele.ToString();
                    Lastbolxele = Regex.Replace(Lastbolxele, @"(\<xref rid=""notes(\d+)""\>)([^<>]+?)(\<\/xref\>)(((-|\,|\;|(,)?(\s*)(and|in)|\u2014|\u2013|\u2012|\u002D)?(\s*)((s\d+|[a-z])\b|(\(|\[)(s\d+|[a-z])(\)|\])))((-|\,|\;|(,)?(\s*)(and|in)|\u2014|\u2013|\u2012|\u002D)?(\s*)((\(|\[)(s\d+|[a-z])(\)|\])|(s\d+|[a-z])\b))?)", "$1$3$5$4", RegexOptions.IgnoreCase);
                    XElement NewXmlItem = XElement.Parse(Lastbolxele, LoadOptions.PreserveWhitespace);
                    xele.Value = string.Empty;
                    xele.Add(NewXmlItem.Nodes());
                }
                foreach (XElement xele in this._doc.XPathSelectElements("//p").Where(x => x.Value.Any() && x.Value != null && Regex.IsMatch(x.ToString(), @"(\<xref rid=""notes(\d+)""\>)([^<>]+?)(\<\/xref\>)((\s*)((,)?(\s*)(and|in)|-|\u2013|\u002D|\,|\;)?(\s*))(\<xref rid=""notes\2""\>)([^<>]+?)(\<\/xref\>)", RegexOptions.IgnoreCase)).ToList())
                {
                    String Lastbolxele = xele.ToString();
                    Lastbolxele = Regex.Replace(Lastbolxele, @"(\<xref rid=""notes(\d+)""\>)([^<>]+?)(\<\/xref\>)((\s*)((,)?(\s*)(and|in)|-|\u2013|\u002D|\,|\;)?(\s*))(\<xref rid=""notes\2""\>)([^<>]+?)(\<\/xref\>)", "$1$3$5$13$4");
                    XElement NewXmlItem = XElement.Parse(Lastbolxele, LoadOptions.PreserveWhitespace);
                    xele.Value = string.Empty;
                    xele.Add(NewXmlItem.Nodes());
                }
                foreach (XElement xele in this._doc.XPathSelectElements("//p").Where(x => x.Value.Any() && x.Value != null && Regex.IsMatch(x.ToString(), @"(\<xref rid=""notes(\d+)""\>)([^<>]+?)(\<\/xref\>)(((-|\,|\;|(,)?(\s*)(and|in)|\u2014|\u2013|\u2012|\u002D)?(\s*)((s\d+|[a-z])\b|(\(|\[)(s\d+|[a-z])(\)|\])))((-|\,|\;|(,)?(\s*)(and|in)|\u2014|\u2013|\u2012|\u002D)?(\s*)((\(|\[)(s\d+|[a-z])(\)|\])|(s\d+|[a-z])\b))?)", RegexOptions.IgnoreCase)).ToList())
                {
                    String Lastbolxele = xele.ToString();
                    Lastbolxele = Regex.Replace(Lastbolxele, @"(\<xref rid=""notes(\d+)""\>)([^<>]+?)(\<\/xref\>)(((-|\,|\;|(,)?(\s*)(and|in)|\u2014|\u2013|\u2012|\u002D)?(\s*)((s\d+|[a-z])\b|(\(|\[)(s\d+|[a-z])(\)|\])))((-|\,|\;|(,)?(\s*)(and|in)|\u2014|\u2013|\u2012|\u002D)?(\s*)((\(|\[)(s\d+|[a-z])(\)|\])|(s\d+|[a-z])\b))?)", "$1$3$5$4", RegexOptions.IgnoreCase);
                    XElement NewXmlItem = XElement.Parse(Lastbolxele, LoadOptions.PreserveWhitespace);
                    xele.Value = string.Empty;
                    xele.Add(NewXmlItem.Nodes());
                }
                foreach (XElement xele in this._doc.XPathSelectElements("//p").Where(x => x.Value.Any() && x.Value != null && Regex.IsMatch(x.ToString(), @"(\<xref rid=""notes(\d+)""\>)([^<>]+?)(\<\/xref\>)((-|\,|\;|(,)?(\s*)(and|in)|\u2014|\u2013|\u2012|\u002D)(\s*)((\<b\>)(s\d+|[a-z])(\<\/b\>)|(s\d+|[a-z])\b|(\<b\>)(\(|\[)(\<\/b\>)(s\d+|[a-z])(\<b\>)(\)|\])(\<\/b\>)|(\<b\>)(\(|\[)(s\d+|[a-z])(\)|\])(\<\/b\>)|(\(|\[)(\<b\>)(s\d+|[a-z])(\<\/b\>)(\)|\]))((-|\,|\;|(,)?(\s*)(and|in)|\u2014|\u2013|\u2012|\u002D)?(\s*)((\<b\>)(s\d+|[a-z])(\<\/b\>)|(s\d+|[a-z])\b|(\<b\>)(\(|\[)(\<\/b\>)(s\d+|[a-z])(\<b\>)(\)|\])(\<\/b\>)|(\<b\>)(\(|\[)(s\d+|[a-z])(\)|\])(\<\/b\>)|(\(|\[)(\<b\>)(s\d+|[a-z])(\<\/b\>)(\)|\])))?)", RegexOptions.IgnoreCase)).ToList())
                {
                    String Lastbolxele = xele.ToString();//error
                    Lastbolxele = Regex.Replace(Lastbolxele, @"(\<xref rid=""notes(\d+)""\>)([^<>]+?)(\<\/xref\>)((-|\,|\;|(,)?(\s*)(and|in)|\u2014|\u2013|\u2012|\u002D)(\s*)((\<b\>)(s\d+|[a-z])(\<\/b\>)|(s\d+|[a-z])\b|(\<b\>)(\(|\[)(\<\/b\>)(s\d+|[a-z])(\<b\>)(\)|\])(\<\/b\>)|(\<b\>)(\(|\[)(s\d+|[a-z])(\)|\])(\<\/b\>)|(\(|\[)(\<b\>)(s\d+|[a-z])(\<\/b\>)(\)|\]))((-|\,|\;|(,)?(\s*)(and|in)|\u2014|\u2013|\u2012|\u002D)?(\s*)((\<b\>)(s\d+|[a-z])(\<\/b\>)|(s\d+|[a-z])\b|(\<b\>)(\(|\[)(\<\/b\>)(s\d+|[a-z])(\<b\>)(\)|\])(\<\/b\>)|(\<b\>)(\(|\[)(s\d+|[a-z])(\)|\])(\<\/b\>)|(\(|\[)(\<b\>)(s\d+|[a-z])(\<\/b\>)(\)|\])))?)", "$1$3$5$4", RegexOptions.IgnoreCase);
                    XElement NewXmlItem = XElement.Parse(Lastbolxele, LoadOptions.PreserveWhitespace);
                    xele.Value = string.Empty;
                    xele.Add(NewXmlItem.Nodes());
                }

                this.ElementClean("//xref/b", false);

                //}
                //Karups 06032025 Section Citation

                Crosslinking clsecttitl = new Crosslinking(this._doc, this._lang, LinkableObjectType.SectionNumbered, ref this._pathInfo);
                clsecttitl.GetLinkableObject();
                clsecttitl.CrossReferObjects();
                this.ElementClean("//link-sec", false);



                foreach (XElement ele in this._doc.XPathSelectElements("//fig/caption/p/label|//fig/caption/p/b/label|//fig/caption/p/i/label").ToList())
                {
                    this.MoveUp("//fig/caption/p/label|//fig/caption/p/b/label|//fig/caption/p/i/label", "fig", MoveType.Front);
                }
                RemoveEmptyboldtag(_doc);
                this.ElementClean("//sec/label[@format='bullet']", true);//to remove bullet in sec -- nivetha
                #endregion

                #region Unwanted span tag within corresponding author -- nivetha
                //List<XElement> Lcorrlabel = this._doc.XPathSelectElements("//corresp/label").Where(c=>c.Value == "*").ToList();
                //if(Lcorrlabel.Count > 1)
                //{
                //    for(int i = 1; i< Lcorrlabel.Count; i++)
                //    {
                //        Lcorrlabel[i].Remove();
                //    }
                //}
                #endregion
                #region Update para to list for SI in back matter -- nivetha
                //if (this._pathInfo.WORKFLOW == "lea")
                //{
                //    foreach (XElement lsi in this._doc.XPathSelectElements("//notes[@notes-type='si']/head").Where(h => h.Value.ToLower() == "supporting information").ToList())
                //    {
                //        List<XElement> lpara = lsi.XPathSelectElements("//notes[@notes-type='si']/p").ToList();
                //        XElement listele = new XElement("list", new XAttribute("list-type", "bullet"));
                //        XElement litem = new XElement("list-item");
                //        if (lpara.Count > 1)
                //        {
                //            for (int i = 1; i < lpara.Count; i++)
                //            {
                //                litem.Add(lpara[i]);
                //                lpara[i].Remove();
                //            }
                //            listele.Add(litem);
                //            lpara[0].AddAfterSelf(listele);
                //        }
                //        if (lpara.Count == 1)
                //        {
                //            litem.Add(lpara[0]);
                //            listele.Add(litem);
                //            lpara[0].AddAfterSelf(listele);
                //            lpara[0].Remove();
                //        }
                //    }
                //}
                //note label

                #endregion
                #region ACP Cross link 
                foreach (XElement inlinexele in this._doc.XPathSelectElements("//disp-formula/ACPMML/inline-formula").ToList())//nivetha
                {
                    this.ElementClean("//inline-formula", false);
                }
                ////Figure Citation
                Crosslinking cl = new Crosslinking(this._doc, this._lang, LinkableObjectType.Floats, ref this._pathInfo);
                cl.GetLinkableObject();
                cl.CrossReferObjects();
                
                //foreach (XElement xLinkfloat in this._doc.XPathSelectElements("//xref[@rid and parent::link-float]").ToList())
                //{
                //    xLinkfloat.Parent.Add(xLinkfloat.Attribute("rid"));

                //}
                //Crosslinking cl1 = new Crosslinking(this._doc, this._lang, LinkableObjectType.Equation, ref this._pathInfo);
                //cl1.GetLinkableObject();
                //cl1.CrossReferObjects();

                #region Box cross link
                List<XElement> lboxes = this._doc.XPathSelectElements("//boxed-text[@id]").ToList();
                foreach (XElement lbox in lboxes)
                {
                    XElement xlabel = lbox.Descendants("label")?.FirstOrDefault();
                    if (xlabel != null)
                    {
                        var val = Regex.Match(xlabel.Value, @"\d+", RegexOptions.IgnoreCase).Value;
                        xlabel.SetValue(val);
                    }
                }
                Crosslinking clbox = new Crosslinking(this._doc, this._lang, LinkableObjectType.Box, ref this._pathInfo);
                clbox.GetLinkableObject();
                clbox.CrossReferObjects();
                #endregion
                foreach (XElement xLinkfloat in this._doc.XPathSelectElements("//xref[@rid and parent::link-float]").ToList())
                {
                    if (xLinkfloat.Parent?.Attribute("rid")?.Value != xLinkfloat.Attribute("rid").Value)
                    {
                        if (xLinkfloat.Parent.Attribute("rid") == null)
                        {
                            xLinkfloat.Parent.Add(xLinkfloat.Attribute("rid"));
                        }
                    }
                }
                this.ElementRename("//link-float", new XElement("xref"));
                #endregion

                //xref figure table grouping Karups 18032025


                foreach (XElement lsi in this._doc.XPathSelectElements("//xref[@rid]").Where(h => h.Value != null && !string.IsNullOrEmpty(h.Value) && Regex.IsMatch(h.Value, "(fig|tab|sch|eq)",RegexOptions.IgnoreCase)).ToList())
                {
                    if (lsi.XPathSelectElements("xref").Count() > 0)
                    {
                        XElement element = new XElement("dummy");
                        bool FElem = false; bool Firstinst = false;
                        List<XNode> DumNode = lsi.DescendantNodes().ToList();
                        foreach (XNode xNodeText in lsi.DescendantNodes().ToList())
                        {
                            if (Firstinst)
                            {
                                Firstinst = false;
                                continue;
                            }
                            if (xNodeText!=null)
                            {
                                if (xNodeText.NodeType == XmlNodeType.Element)
                                {
                                    if (((XElement)xNodeText).Name.LocalName == "xref")
                                    {
                                        if (FElem)
                                        {
                                            element.Add(xNodeText);
                                            xNodeText.Remove();
                                        }
                                        FElem = true;
                                        if (((XElement)xNodeText).Value !=null && !string.IsNullOrEmpty(((XElement)xNodeText).Value))
                                        {
                                            Firstinst = true;
                                        }
                                    }
                                }
                                if (FElem && xNodeText.NodeType == XmlNodeType.Text)
                                {
                                    element.Add(xNodeText);
                                    xNodeText.Remove();
                                }
                            }
                        }
                        XElement xnewElement = XElement.Parse(element.ToString());
                        if (xnewElement != null) lsi.AddAfterSelf(xnewElement.Nodes());
                    }
                }

                #region ACP JATSACS

                foreach (XNode xNod in this._doc.XPathSelectElements("//p").Select(x => x.DescendantNodes().FirstOrDefault()).Where(x => x != null && x.NodeType == XmlNodeType.Text && Regex.IsMatch(x.ToString(), @"^\s*(\.)\s*")).ToList())
                {
                    xNod.ReplaceWith(xNod.ToString().TrimStart(' ').TrimStart('.').TrimStart(' '));
                }

                foreach (XElement xEle in this._doc.XPathSelectElements("//contrib/xref[@rid]").ToList())
                {
                    //if (Program._Workflow != "lea")
                    //{
                    //    if (xEle.Attribute("rid").Value != "cor1" && !xEle.Value.Contains('*'))
                    //    {
                    //        xEle.Nodes().Remove();
                    //    }
                    //}
                    //else
                    //{
                        xEle.Nodes().Remove();
                    //}
                }

                //rename unknown
                AttributeRemove("//node()[@aid]", "aid");
                ElementRename("//p[@class='Unknown']", new XElement("Unknown"));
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
                ElementClean("//acs-titles/person-group", false);
                ElementClean("//table/tgroup/thead/row/entry/bold/italic/font | //table/tgroup/thead/row/entry/italic/sub/font | //table/tgroup/thead/row/entry/bold/sub/font  | //table/tgroup/thead/row/entry/sub/font | //table/tgroup/thead/row/entry/bold/font |//table/tgroup/thead/row/entry/italic/font|//table/tgroup/thead/row/entry/bold/sup/font/color|//table/tgroup/thead/row/entry/bold/sup/font|/table/tgroup/thead/row/entry/font", false);
                ElementClean("//table/tgroup/tbody/row/entry/bold/italic/font | //table/tgroup/tbody/row/entry/italic/sub/font | //table/tgroup/tbody/row/entry/bold/sub/font | //table/tgroup/tbody/row/entry/sub/font | //table/tgroup/tbody/row/entry/bold/font |//table/tgroup/tbody/row/entry/italic/font|//table/tgroup/tbody/row/entry/font", false);//tbody
                ElementClean("//table/tgroup/thead/row/entry/bold/italic/color |//table/tgroup/thead/row/entry/color | //table/tgroup/thead/row/entry/italic/sub/color | //table/tgroup/thead/row/entry/bold/sub/color  | //table/tgroup/thead/row/entry/sub/color | //table/tgroup/thead/row/entry/bold/color |//table/tgroup/thead/row/entry/italic/color|//table/tgroup/tbody/row/entry/bold/sup/font/color|//table/tgroup/tbody/row/entry/bold/sup/font", false);
                ElementClean("//table/tgroup/tbody/row/entry/bold/italic/color |//table/tgroup/tbody/row/entry/color| //table/tgroup/tbody/row/entry/italic/sub/color | //table/tgroup/tbody/row/entry/bold/sub/color | //table/tgroup/tbody/row/entry/sub/color | //table/tgroup/tbody/row/entry/bold/color |//table/tgroup/tbody/row/entry/italic/color", false);//tbody
                ElementClean("//corresp/label/bold", false);
                ElementClean("//document-title//bold", false);//Doucument title - Unwanted bold presented -- UAT feedback fixed -- nivetha.
                updatefighref(_doc);
                this.CleanEmptyElement("//abstract");//nivetha
                this.CleanEmptyElement("//Unknown", true);
                this.CleanEmptyElement("//p", true);
                this.CleanEmptyElement("//kwd-group");
                this.CleanEmptyElement("//UnStructureRef");
                this.CleanEmptyElement("//floats-group");
                this.CleanEmptyElement("//namename");
                this.CleanEmptyElement("//Text2MathML");
                do//karups
                {
                    int xcount = 0;
                    xcount += this.CleanElementIfOnlyChild("//thead//entry//bold");
                    if (xcount == 0) break;
                }
                while (true);

                this.CleanElementIfOnlyChild("//abstract/p/bold");

                CleanElementIfOnlyChild("//sec/head/bold");
                CleanElementIfOnlyChild("//caption/title/bold");
                CleanElementIfOnlyChild("//caption/p/bold");

                CleanElementIfOnlyChild("//head/bold | //head/italic | //document-title/bold | //def-list/title/bold");

                CleanElementIfOnlyChild("//head/bold | //head/italic | //document-title/bold | //def-list/title/bold");

                AttributeRemove("//citation[@publication-type]", "publication-type");
                CleanEmptyElement("//acs-titles//volume | //kwd-group");
                ElementClean("//ACPMML", false);
                //ElementClean("//ref-list/title[1]", true);

                ElementClean("//list/list-item/italic", false);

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
                if(listpara.Count == 0)
                {
                    ElementCoverBelow("//list/list-item", new XElement("p"));
                }

                this.ElementClean("//p/p", false);
                AttributeRemove("//department[@type]", "type");
                AttributeRemove("//department[@key]", "key"); //to reduce parser errror removed key. -- nivetha
                ElementClean("//contrib/email |//contrib/name/email", true);
                ElementClean("//kwd-group/x", true);
                ElementCoverAbove("//bibref", new XElement("bibref-group"));
                this.ElementMerge("//bibref-group", regexTextConnectors: @"^([\-\u2013]|[,;][\s]*|[\s]+|\s*&\s*)$");
                foreach (XElement xEle in this._doc.XPathSelectElements("//bibref-group").Where(x => x.Elements().Count() == 1).ToList())
                {
                    xEle.AddAfterSelf(xEle.Nodes());
                    xEle.Remove();
                }
                foreach (XText xEle in this._doc.XPathSelectElements("//bibref-group").DescendantNodes().Where(x => x.NodeType == XmlNodeType.Text && x.ToString().Contains(", ")).ToList())
                {
                    xEle.ReplaceWith(xEle.ToString().Replace(", ", ","));
                }
                foreach (XElement xEle in this._doc.XPathSelectElements("//bibref-group").Where(x => x.Elements().Count() == 1).ToList())
                {
                    xEle.AddAfterSelf(xEle.Nodes());
                    xEle.Remove();
                }
                //ElementClean("//bibref-group[(count(child::.)==1]", false);
                #endregion
                #region ACP list label -- nivetha
                foreach (XElement list in this._doc.XPathSelectElements("//list/list-item/p").ToList())
                {
                    if(list.Parent.Descendants("label").Count() == 0)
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

                #endregion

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

                int DispCount = 0;
                foreach (XElement BoxGrap in this._doc.XPathSelectElements("//graphic[@Type='Box']").ToList())
                {
                    if (BoxGrap.Attributes("position").Any())
                    {
                        BoxGrap.Attribute("position").Value = "anchor";
                    }
                    if (BoxGrap.Attributes("Type").Any())
                    {
                        BoxGrap.Attribute("Type").Remove();
                    }
                    if (BoxGrap.Attributes(this._xlink + "href").Any())
                    {
                        DispCount++;
                        BoxGrap.Attribute(this._xlink + "href").Value = BoxGrap.Attribute(this._xlink + "href").Value.Replace("_0000.", "_d" + string.Format("{000:000}", DispCount) + ".");
                    }
                }
                int DispICount = 0;
                foreach (XElement BoxGrap in this._doc.XPathSelectElements("//graphic[@Type='DisplayImage']").ToList())
                {
                    if (BoxGrap.Attributes("position").Any())
                    {
                        BoxGrap.Attribute("position").Value = "anchor";
                    }
                    if (BoxGrap.Attributes("Type").Any())
                    {
                        BoxGrap.Attribute("Type").Remove();
                    }
                    if (BoxGrap.Attributes(this._xlink + "href").Any())
                    {
                        DispICount++;
                        BoxGrap.Attribute(this._xlink + "href").Value = BoxGrap.Attribute(this._xlink + "href").Value.Replace("_0000.", "_u" + string.Format("{000:000}", DispICount) + ".");
                    }
                }

                foreach (XElement floatcoll in this._doc.XPathSelectElements("//floats-group/fig|//floats-group/scheme|//floats-group/chart|//floats-group/table-wrap").Reverse().ToList())
                {
                    if (floatcoll != null && floatcoll.Attributes("id").Any())
                    {
                        string tempflotval = floatcoll.Attribute("id").Value;
                        XElement findxref = this._doc.XPathSelectElement($"//xref[@rid='{tempflotval}']");
                        if (findxref != null)
                        {
                            if (findxref.Parent.Name.LocalName == "p")
                            {
                                findxref.Parent.AddAfterSelf(floatcoll);
                                floatcoll.Remove();
                            }
                        }
                    }
                }

                this.CleanEmptyElement("//floats-group");

                #region ACP Ref Note match with URL pattern replace as uri tag
                foreach (XElement doiLink in this._doc.XPathSelectElements("//ref-list/ref/acs-titles/note/p").ToList())
                {
                    if (Regex.IsMatch(doiLink.Value, WordtoXmlconversion.SpiceBase._doi_uri))
                    {
                        XElement uri = new XElement("uri", doiLink.Value);
                        doiLink.Parent.AddBeforeSelf(uri);
                        doiLink.Parent.Remove();
                    }
                }
                #endregion
                #region ACP reference othertitle,url issue -- nivetha
                ElementRename("//ref-list/ref/citation/other-title", new XElement("source"));
                ElementRename("//ref-list/ref/citation/url", new XElement("uri"));
                ElementRename("//ref//x1", new XElement("x"));
                //AttributeRemove("//ref-list/ref/citation/uri[@xlink:href]", "xlink:href");
                this.AttributeRemove("//uri[@xlink:href]", this._xlink + "href");
                ElementClean("//ref-list/ref/citation/source/journalTitle", false);
                ElementRename("//ref-list/ref/citation/eLocator", new XElement("elocation-id"));
                ElementRename("//ref-list/ref/citation/elocator", new XElement("elocation-id"));
                #endregion
                #region create span tag for unknown and unknownchar for e.g. <!--<span id="guid" type="nodi" title="This is test query">IQ</span>-->
                /* by Saravanan on 06 Dec, 2024 */
                foreach (XElement unknown in this._doc.Descendants("unknown").Reverse())
                {
                    XElement spanTag = CommentTag2SpanTag("Please check the unknown text below and replace it with the relevant content.");
                    unknown.AddFirst(new XComment(this.GetOuterXML(spanTag)));
                }

                foreach (XElement unknownChar in this._doc.Descendants("unknownchar").Reverse())
                {
                    XElement spanTag = CommentTag2SpanTag("Please check the unknownChar text below and replace it with the relevant content.");
                    unknownChar.AddFirst(new XComment(this.GetOuterXML(spanTag)));
                }

                #endregion
                if (Program.Workflow.ToLower() == "tnf")
                {
                    this.ElementClean("//list-item/p/label[child:unknownchar]");
                    
                }
            }
            catch(Exception e)
            {
                Console.WriteLine("Error in Tunexml_Acs: " + e.Message + e.StackTrace);
            }
        }
        public XDocument RemoveEmptyboldtag(XDocument xDoc)
        {
            try
            {
                IEnumerable<XElement> emptyp = from test in xDoc.Descendants("b") where (test.Value == null || test.Value == "") select test;
                while (emptyp.Count() > 0)
                {
                    emptyp.First().Remove();
                    emptyp = from test in xDoc.Descendants("b") where (test.Value == null || test.Value == "") select test;
                }
                return xDoc;
            }
            catch (Exception ex)
            {
                Console.WriteLine("Remove empty bold tag: " + ex.Message);
                return xDoc;
            }
        }
        public XDocument ApplyEmailtag(XDocument root)
        {
            try
            {
                List<XElement> launotes = root.Descendants("author-notes").ToList();
                
                if (launotes.Descendants("CorrPara").Count()>0)
                {
                    launotes.ForEach(aunote =>
                    {
                        foreach (XElement xEmail in aunote.Descendants("CorrPara").Where(x => !Regex.IsMatch(x.ToString(), @"\<email\>") && Regex.IsMatch(x.Value, WordtoXmlconversion.SpiceBase._email)).ToList())
                        {
                            if (xEmail.Nodes().Count() > 0)
                            {
                                var MainReg = new Regex(WordtoXmlconversion.SpiceBase._email, RegexOptions.IgnoreCase);
                                var BodyString = xEmail.ToString();
                                BodyString = MainReg.Replace(BodyString, match => GetModifiedMatch(match, "Email", root));
                                if (BodyString != null && BodyString != "")
                                {
                                    var NewXmlItem = XElement.Parse(BodyString);
                                    xEmail.ReplaceWith(NewXmlItem);
                                }
                            }
                        }

                        foreach (XElement xphone in aunote.Descendants("CorrPara").Where(x => !Regex.IsMatch(x.ToString(), @"\<phone\>") && Regex.IsMatch(x.Value, @"((\+?\b(\d+[ \-]?\(\d+\)[ \-]?|\d+[ \-])|\((\+\d+[ \-]\d+|\+?\d+)\)[ ]?)?(\+?\d(\d+[ \-]?){5,}\d|(\d+[\.]){2,}\d+|(\d+[ \-]?){3,})\b)")).ToList())
                        {
                            if (xphone.Nodes().Count() > 0)
                            {
                                var MainReg = new Regex(@"((\+?\b(\d+[ \-]?\(\d+\)[ \-]?|\d+[ \-])|\((\+\d+[ \-]\d+|\+?\d+)\)[ ]?)?(\+?\d(\d+[ \-]?){5,}\d|(\d+[\.]){2,}\d+|(\d+[ \-]?){3,})\b)", RegexOptions.IgnoreCase);
                                if(MainReg.Match(xphone.Value).Length > 8)
                                {
                                    var BodyString = xphone.ToString();
                                    BodyString = MainReg.Replace(BodyString, match => GetModifiedMatch(match, "Tel", root));
                                    if (BodyString != null && BodyString != "")
                                    {
                                        var NewXmlItem = XElement.Parse(BodyString);
                                        xphone.ReplaceWith(NewXmlItem);
                                    }
                                }
                            }
                        }

                        //fax Fax: <phone>+82-61-659-7299</phone>
                        foreach (XElement xfax in aunote.Descendants("CorrPara").Where(x => !Regex.IsMatch(x.ToString(), @"\<fax\>") && x.Value.Any() && x.Value != null && Regex.IsMatch(x.ToString(), @"(\bfax(\:)?(\s*))(\<phone\>)((\+?\b(\d+[ \-]?\(\d+\)[ \-]?|\d+[ \-])|\((\+\d+[ \-]\d+|\+?\d+)\)[ ]?)?(\+?\d(\d+[ \-]?){5,}\d|(\d+[\.]){2,}\d+|(\d+[ \-]?){3,})\b)(\<\/phone\>)", RegexOptions.IgnoreCase)).ToList())
                        {
                            String Lastbolxele = xfax.ToString();
                            Lastbolxele = Regex.Replace(Lastbolxele, @"(\bfax(\:)?(\s*))(\<phone\>)((\+?\b(\d+[ \-]?\(\d+\)[ \-]?|\d+[ \-])|\((\+\d+[ \-]\d+|\+?\d+)\)[ ]?)?(\+?\d(\d+[ \-]?){5,}\d|(\d+[\.]){2,}\d+|(\d+[ \-]?){3,})\b)(\<\/phone\>)", "$1<fax>$5</fax>", RegexOptions.IgnoreCase);
                            XElement NewXmlItem = XElement.Parse(Lastbolxele);
                            xfax.Value = string.Empty;
                            xfax.Add(NewXmlItem.Nodes());
                        }

                        foreach (XElement xfax in aunote.Descendants("CorrPara").Where(x => x.Value.Any() && x.Value != null && Regex.IsMatch(x.ToString(), @"(orcid\.org\/)\<(phone|fax)\>([^<>]+?)\<\/\2\>")).ToList())
                        {
                            String Lastbolxele = xfax.ToString();
                            Lastbolxele = Regex.Replace(Lastbolxele, @"(orcid\.org\/)\<(phone|fax)\>([^<>]+?)\<\/\2\>", "$1$3", RegexOptions.IgnoreCase);
                            XElement NewXmlItem = XElement.Parse(Lastbolxele);
                            xfax.Value = string.Empty;
                            xfax.Add(NewXmlItem.Nodes());
                        }

                    });
                }
                if (launotes.Descendants("CorrAuth").Count() > 0)
                {
                    launotes.ForEach(aunote =>
                    {
                        foreach (XElement xEmail in aunote.Descendants("CorrAuth").Where(x => !Regex.IsMatch(x.ToString(), @"\<email\>") && Regex.IsMatch(x.Value, WordtoXmlconversion.SpiceBase._email)).ToList())
                        {
                            if (xEmail.Nodes().Count() > 0)
                            {
                                var MainReg = new Regex(WordtoXmlconversion.SpiceBase._email, RegexOptions.IgnoreCase);
                                var BodyString = xEmail.ToString();
                                BodyString = MainReg.Replace(BodyString, match => GetModifiedMatch(match, "Email", root));
                                if (BodyString != null && BodyString != "")
                                {
                                    var NewXmlItem = XElement.Parse(BodyString);
                                    xEmail.ReplaceWith(NewXmlItem);
                                }
                            }
                        }

                        foreach (XElement xphone in aunote.Descendants("CorrAuth").Where(x => !Regex.IsMatch(x.ToString(), @"\<phone\>") && Regex.IsMatch(x.Value, @"(\b|\+)(\d{1,2}\s?)?(1)?[\-\.\s\(]?(\d{2,})[\)\s\.\-]?(\d{2,})[\s\.\-]?(\d{2,})([\s\.\-]?(\d{2,}))?\b")).ToList())
                        {
                            if (xphone.Nodes().Count() > 0)
                            {
                                var MainReg = new Regex(@"(\b|\+)(\d{1,2}\s?)?(1)?[\-\.\s\(]?(\d{2,})[\)\s\.\-]?(\d{2,})[\s\.\-]?(\d{2,})([\s\.\-]?(\d{2,}))?\b", RegexOptions.IgnoreCase);
                                if (MainReg.ToString().Length > 8)
                                {
                                    var BodyString = xphone.ToString();
                                    BodyString = MainReg.Replace(BodyString, match => GetModifiedMatch(match, "Tel", root));
                                    if (BodyString != null && BodyString != "")
                                    {
                                        var NewXmlItem = XElement.Parse(BodyString);
                                        xphone.ReplaceWith(NewXmlItem);
                                    }
                                }
                            }
                        }

                        //fax Fax: <phone>+82-61-659-7299</phone>
                        foreach (XElement xfax in aunote.Descendants("CorrAuth").Where(x => x.Value.Any() && x.Value != null && !Regex.IsMatch(x.ToString(), @"\<fax\>") && Regex.IsMatch(x.ToString(), @"(\bfax(\:)?(\s*))(\<phone\>)((\+?\b(\d+[ \-]?\(\d+\)[ \-]?|\d+[ \-])|\((\+\d+[ \-]\d+|\+?\d+)\)[ ]?)?(\+?\d(\d+[ \-]?){5,}\d|(\d+[\.]){2,}\d+|(\d+[ \-]?){3,})\b)(\<\/phone\>)", RegexOptions.IgnoreCase)).ToList())
                        {
                            String Lastbolxele = xfax.ToString();
                            Lastbolxele = Regex.Replace(Lastbolxele, @"(\bfax(\:)?(\s*))(\<phone\>)((\+?\b(\d+[ \-]?\(\d+\)[ \-]?|\d+[ \-])|\((\+\d+[ \-]\d+|\+?\d+)\)[ ]?)?(\+?\d(\d+[ \-]?){5,}\d|(\d+[\.]){2,}\d+|(\d+[ \-]?){3,})\b)(\<\/phone\>)", "$1<fax>$5</fax>", RegexOptions.IgnoreCase);
                            XElement NewXmlItem = XElement.Parse(Lastbolxele);
                            xfax.Value = string.Empty;
                            xfax.Add(NewXmlItem.Nodes());
                        }

                        foreach (XElement xfax in aunote.Descendants("CorrAuth").Where(x => x.Value.Any() && x.Value != null && Regex.IsMatch(x.ToString(), @"(orcid\.org\/)\<(phone|fax)\>([^<>]+?)\<\/\2\>")).ToList())
                        {
                            String Lastbolxele = xfax.ToString();
                            Lastbolxele = Regex.Replace(Lastbolxele, @"(orcid\.org\/)\<(phone|fax)\>([^<>]+?)\<\/\2\>", "$1$3", RegexOptions.IgnoreCase);
                            XElement NewXmlItem = XElement.Parse(Lastbolxele);
                            xfax.Value = string.Empty;
                            xfax.Add(NewXmlItem.Nodes());
                        }
                    });
                }                
                launotes.ForEach(aunote =>
                {
                    foreach (XElement xEmail in aunote.Descendants("corresp").Where(x => !Regex.IsMatch(x.ToString(), @"\<email\>") && Regex.IsMatch(x.Value, WordtoXmlconversion.SpiceBase._email)).ToList())
                    {
                        if (xEmail.Nodes().Count() > 0)
                        {
                            var MainReg = new Regex(WordtoXmlconversion.SpiceBase._email, RegexOptions.IgnoreCase);
                            var BodyString = xEmail.ToString();
                            BodyString = MainReg.Replace(BodyString, match => GetModifiedMatch(match, "Email", root));
                            if (BodyString != null && BodyString != "")
                            {
                                var NewXmlItem = XElement.Parse(BodyString);
                                xEmail.ReplaceWith(NewXmlItem);
                            }
                        }
                    }

                    foreach (XElement xphone in aunote.Descendants("corresp").Where(x => !Regex.IsMatch(x.ToString(), @"\<phone\>") && Regex.IsMatch(x.Value, @"(\b|\+)(\d{1,2}\s?)?1?\-?\.?\s?\(?\d{2}\)?[\s.-]?\d{3,}[\s.-]?\d{3,}\b")).ToList())
                    {
                        if (xphone.Nodes().Count() > 0)
                        {
                            var MainReg = new Regex(@"(\b|\+)(\d{1,2}\s?)?1?\-?\.?\s?\(?\d{2}\)?[\s.-]?\d{3,}[\s.-]?\d{3,}\b", RegexOptions.IgnoreCase);
                            if (MainReg.ToString().Length > 8)
                            {
                                var BodyString = xphone.ToString();
                                BodyString = MainReg.Replace(BodyString, match => GetModifiedMatch(match, "Tel", root));
                                if (BodyString != null && BodyString != "")
                                {
                                    var NewXmlItem = XElement.Parse(BodyString);
                                    xphone.ReplaceWith(NewXmlItem);
                                }
                            }
                        }
                    }

                    //fax Fax: <phone>+82-61-659-7299</phone>
                    foreach (XElement xfax in aunote.Descendants("corresp").Where(x => x.Value.Any() && x.Value != null && !Regex.IsMatch(x.ToString(), @"\<fax\>") && Regex.IsMatch(x.ToString(), @"(\bfax(\:)?(\s*))(\<phone\>)((\+?\b(\d+[ \-]?\(\d+\)[ \-]?|\d+[ \-])|\((\+\d+[ \-]\d+|\+?\d+)\)[ ]?)?(\+?\d(\d+[ \-]?){5,}\d|(\d+[\.]){2,}\d+|(\d+[ \-]?){3,})\b)(\<\/phone\>)", RegexOptions.IgnoreCase)).ToList())
                    {
                        String Lastbolxele = xfax.ToString();
                        Lastbolxele = Regex.Replace(Lastbolxele, @"(\bfax(\:)?(\s*))(\<phone\>)((\+?\b(\d+[ \-]?\(\d+\)[ \-]?|\d+[ \-])|\((\+\d+[ \-]\d+|\+?\d+)\)[ ]?)?(\+?\d(\d+[ \-]?){5,}\d|(\d+[\.]){2,}\d+|(\d+[ \-]?){3,})\b)(\<\/phone\>)", "$1<fax>$5</fax>", RegexOptions.IgnoreCase);
                        XElement NewXmlItem = XElement.Parse(Lastbolxele);
                        xfax.Value = string.Empty;
                        xfax.Add(NewXmlItem.Nodes());
                    }

                    foreach (XElement xfax in aunote.Descendants("corresp").Where(x => x.Value.Any() && x.Value != null && Regex.IsMatch(x.ToString(), @"(orcid\.org\/)\<(phone|fax)\>([^<>]+?)\<\/\2\>")).ToList())
                    {
                        String Lastbolxele = xfax.ToString();
                        Lastbolxele = Regex.Replace(Lastbolxele, @"(orcid\.org\/)\<(phone|fax)\>([^<>]+?)\<\/\2\>", "$1$3", RegexOptions.IgnoreCase);
                        XElement NewXmlItem = XElement.Parse(Lastbolxele);
                        xfax.Value = string.Empty;
                        xfax.Add(NewXmlItem.Nodes());
                    }
                });

                return root;
            }
            catch (Exception ex)
            {
                Console.WriteLine("Email Tag:" + ex.Message);
            }
            return root;
        }
        public XDocument updatefighref(XDocument xDoc)
        {
            try
            {
                int id = 0;
                string pre =  Path.GetFileNameWithoutExtension(this._pathInfo.XMLName);
                pre = Regex.Match(pre, @"\b([a-z_0-9]+)", RegexOptions.IgnoreCase).Value.Replace("Styled_one", "");
                foreach (XElement xEle in this._doc.XPathSelectElements("//graphic[@href]").ToList())
                {
                    if (this._client.ToUpper() == "ACS" && Program.globalimagepath == "image")//karups
                    {
                        xEle.SetAttributeValue("href", string.Concat(pre, "", string.Format("{000:0000}", ++id), ".jpg"));
                    }
                    if (Program.Workflow == "tnf")
                    {
                        xEle.SetAttributeValue("href", string.Concat(pre, "", string.Format("{000:0000}", ++id), ".tiff"));
                    }
                }
                foreach (XElement xEle in this._doc.XPathSelectElements("//graphic[@xlink:href]", this._nsm).ToList())
                {
                    if ((this._client.ToUpper() == "ACS") && Program.globalimagepath == "image")//karups
                    {
                        xEle.SetAttributeValue(this._xlink + "href", string.Concat(pre, "", string.Format("{000:0000}", ++id), ".jpg"));
                    }
                }
                return xDoc;
            }
            catch (Exception e)
            {
                Console.WriteLine("Error in Update figure href:" + e.Message);
            }
            return xDoc;
        }

        public XDocument jats14updatefighref(XDocument xDoc, string mscnoname)
        {
            try
            {
                int id = 0;
                int fid = 0;
                int bid = 0;
                int sid = 0;
                int cid = 0;
                int tid = 0;
                int aid = 0;
                int mid = 0;
                int xid = 0;
                string pre = string.Empty;

                if (!string.IsNullOrEmpty(mscnoname))
                {
                    pre = mscnoname.ToLower() + "_";
                }
                else
                {
                    pre = this._pathInfo.ACID.ToLower() + "_";
                }
                foreach (XElement xEle in this._doc.XPathSelectElements("//graphic[@href]").ToList())
                {
                    string flotname = xEle.Parent.Name.LocalName.ToString().ToLower();
                    string flotvar = string.Empty;
                    int dumint = 0;
                    if (flotname.Contains("fig"))
                    {
                        flotvar = "f";
                        dumint = ++fid;
                    }
                    else if (flotname.Contains("sch"))
                    {
                        flotvar = "s";
                        dumint = ++sid;
                    }
                    else if (flotname.Contains("char"))
                    {
                        flotvar = "c";
                        dumint = ++cid;
                    }
                    else if (flotname.Contains("disp"))
                    {
                        flotvar = "m";
                        dumint = ++mid;
                    }
                    else if (flotname.Contains("inline"))
                    {
                        flotvar = "m";
                        dumint = ++mid;
                    }
                    else if (flotname.Contains("abs"))
                    {
                        flotvar = "toc";
                        dumint = ++aid;
                    }
                    else if (flotname.Contains("tab"))
                    {
                        flotvar = "t";
                        dumint = ++tid;
                    }
                    else if (flotname.Contains("box"))
                    {
                        flotvar = "b";
                        dumint = ++bid;
                    }

                    if (flotvar == "toc")
                    {
                        xEle.SetAttributeValue("href", string.Concat(pre, "", flotvar, ".tif"));
                    }
                    else if (flotvar == "m")
                    {
                        xEle.SetAttributeValue(this._xlink + "href", string.Concat(pre, "", flotvar + string.Format("{000:000}", dumint), ".gif"));
                    }
                    else
                    {
                        xEle.SetAttributeValue("href", string.Concat(pre, "", flotvar + string.Format("{000:0000}", dumint), ".tif"));
                    }
                    xEle.SetAttributeValue("position", "float");
                }
                foreach (XElement xEle in this._doc.XPathSelectElements("//graphic[@xlink:href]", this._nsm).ToList())
                {
                    string flotname = xEle.Parent.Name.LocalName.ToString().ToLower();
                    string flotvar = string.Empty;
                    int dumint = 0;
                    if (flotname.Contains("fig"))
                    {
                        flotvar = "f";
                        dumint = ++fid;
                    }
                    else if (flotname.Contains("sch"))
                    {
                        flotvar = "s";
                        dumint = ++sid;
                    }
                    else if (flotname.Contains("char"))
                    {
                        flotvar = "c";
                        dumint = ++cid;
                    }
                    else if (flotname.Contains("disp"))
                    {
                        flotvar = "m";
                        dumint = ++mid;
                    }
                    else if (flotname.Contains("inline"))
                    {
                        flotvar = "m";
                        dumint = ++mid;
                    }
                    else if (flotname.Contains("abs"))
                    {
                        flotvar = "toc";
                        dumint = ++aid;
                    }
                    else if (flotname.Contains("tab"))
                    {
                        flotvar = "t";
                        dumint = ++tid;
                    }
                    else if (flotname.Contains("box"))
                    {
                        flotvar = "b";
                        dumint = ++bid;
                    }
                    if (flotvar == "toc")
                    {
                        xEle.SetAttributeValue(this._xlink + "href", string.Concat(pre, "", flotvar, ".tif"));
                    }
                    else if (flotvar == "m")
                    {
                        xEle.SetAttributeValue(this._xlink + "href", string.Concat(pre, "", flotvar + string.Format("{000:000}", dumint), ".gif"));
                    }
                    else
                    {
                        xEle.SetAttributeValue(this._xlink + "href", string.Concat(pre, "", flotvar + string.Format("{000:0000}", dumint), ".tif"));
                    }
                    xEle.SetAttributeValue("position", "float");
                }
                foreach (XElement xEle in this._doc.XPathSelectElements("//inline-graphic[@xlink:href]", this._nsm).ToList())
                {
                    xEle.SetAttributeValue(this._xlink + "href", string.Concat(pre, "", "i" + string.Format("{000:0000}", ++xid), ".tif"));
                }
                return xDoc;
            }
            catch (Exception e)
            {
                Console.WriteLine("Error in Update figure href:" + e.Message);
            }
            return xDoc;
        }

        public XDocument ApplylabelFig(XDocument xDoc)
        {
            try
            {
                var Figreg = @"^(((Fig)u?r?e?)(\s*)(\.|\:)?(\d+)(\s*)(\.|\:)?)";
                bool label = false;
                foreach (XElement Xele in xDoc.XPathSelectElements("//fig/label").ToList())
                {
                    label = true;
                }
                if (label == false)
                {
                    foreach (XElement ele in xDoc.XPathSelectElements("//fig/caption/p|//fig/caption/p/b").Where(x => Regex.IsMatch(x.Value, Figreg, RegexOptions.IgnoreCase)).ToList())
                    {
                        if (ele.Nodes().Count() > 0)
                        {
                            foreach (XNode xTar in ele.Nodes().Where(x => x.NodeType == XmlNodeType.Text && Regex.IsMatch(x.ToString(), Figreg)))
                            {
                                string tarval = xTar.ToString();
                                var MainReg = new Regex(@"^(((Fig)u?r?e?)(\s*)(\.|\:)?(\d+)(\s*)(\.|\:)?)", RegexOptions.IgnoreCase);
                                var figval = MainReg.Match(xTar.ToString()).Value;
                                var labelfig = MainReg.Replace(figval, match => GetModifiedMatch(match, "Label", xDoc));
                                tarval = tarval.Replace(figval, "");
                                XText newXTar = new XText(tarval);
                                var NewXmlItem = XElement.Parse(labelfig);
                                xTar.AddBeforeSelf(NewXmlItem);
                                xTar.ReplaceWith(newXTar);
                            }
                        }
                    }
                }
                return xDoc;
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error in label figure tag:" + ex.Message);
            }
            return xDoc;
        }
        public XDocument ApplyURLTag1(XDocument root)
        {
            try
            {
                //foreach (var BodyTag in root.Descendants("ce_textref").Where(x => Regex.IsMatch(x.Value, WordtoXmlconversion.SpiceBase._url)).ToList())
                //{
                //    var MainReg = new Regex(WordtoXmlconversion.SpiceBase._url, RegexOptions.IgnoreCase);
                //    var BodyString = BodyTag.ToString();
                //    BodyString = MainReg.Replace(BodyString, match => GetModifiedMatch(match, "URL", root));
                //    if (BodyString != null && BodyString != "" && BodyString.Contains("</ce_textref></ce_inter-ref>"))
                //    {
                //        BodyString = BodyString.Replace("</ce_textref></ce_inter-ref>", "</ce_inter-ref></ce_textref>");
                //    }
                //    var NewXmlItem = XElement.Parse(BodyString);
                //    BodyTag.ReplaceWith(NewXmlItem);
                //}

                foreach (var BodyTag in root.Descendants("p").Where(x => Regex.IsMatch(x.Value, WordtoXmlconversion.SpiceBase._url)).ToList())
                {
                    var MainReg = new Regex(@"(\<([^<>]+?)\>)?" + WordtoXmlconversion.SpiceBase._url + @"(?=<|\s|$)", RegexOptions.IgnoreCase);
                    var BodyString = BodyTag.ToString();
                    BodyString = Regex.Replace(Regex.Replace(BodyString, @"(\<(\/)?p([^<>]+?)?\>)", ""),@"(\r)?\n","");
                    BodyString = MainReg.Replace(BodyString, match => GetModifiedMatch(match, "URL", root));
                    if (BodyString != null && BodyString != "")
                    {
                        var NewXmlItem = XElement.Parse(@"<temp>" + BodyString + "</temp>");
                        BodyTag.Value = string.Empty;
                        BodyTag.Add(NewXmlItem.Nodes());
                    }
                }

                foreach (var BodyTag in root.Descendants("p").Where(x => Regex.IsMatch(x.Value, WordtoXmlconversion.SpiceBase._doi_uri)).ToList())
                {
                    var MainReg = new Regex(WordtoXmlconversion.SpiceBase._doi_uri, RegexOptions.IgnoreCase);
                    var BodyString = BodyTag.ToString();
                    BodyString = Regex.Replace(BodyString, @"((\<p([^<>]+?)\>)|(\<\/p\>))", "");
                    string tempdoi = Regex.Match(BodyString, WordtoXmlconversion.SpiceBase._doi_uri).Value;
                    if(!Regex.IsMatch(tempdoi, @"\<\/uri"))
                    {
                        BodyString = MainReg.Replace(BodyString, match => GetModifiedMatch(match, "URL", root));
                        if (BodyString != null && BodyString != "")
                        {
                            var NewXmlItem = XElement.Parse(@"<temp>" + BodyString + "</temp>");
                            BodyTag.Value = string.Empty;
                            BodyTag.Add(NewXmlItem.Nodes());
                        }
                    }
                }

                //foreach (XElement xEl in root.XPathSelectElements("//ce_inter-ref[not(@xlink_href)]").ToList())
                //{
                //    if (Regex.IsMatch(xEl.Value, "(https?|ftps?|gopher|telnet|file|notes|ms-help|web):", RegexOptions.IgnoreCase))
                //    {
                //        xEl.Add(new XAttribute("xlink_href", xEl.Value));
                //    }
                //    else
                //    {
                //        xEl.Add(new XAttribute("xlink_href", xEl.Value));
                //    }
                //}

                return root;
            }
            catch (Exception ex)
            {
                Console.WriteLine("URL Tag:" + ex.Message);
            }
            return root;
        }
        public XDocument ApplyURLTag(XDocument root)
        {
            try
            {
                List<XElement> lbodyele = root.Descendants("body").ToList();
                lbodyele.ForEach(body =>
                {
                    foreach (var BodyTag in body.Descendants("p").Where(x => Regex.IsMatch(x.Value, WordtoXmlconversion.SpiceBase._url)).ToList())
                    {
                        if (BodyTag.Nodes().Count() > 0)
                        {
                            foreach (XNode xTar in BodyTag.Nodes().Where(x => x.NodeType == XmlNodeType.Text && Regex.IsMatch(x.ToString(), WordtoXmlconversion.SpiceBase._url)).ToList())
                            {
                                string tarval = xTar.ToString();
                                var uriReg = new Regex(WordtoXmlconversion.SpiceBase._url, RegexOptions.IgnoreCase);
                                var urlval = uriReg.Match(xTar.ToString()).Value;
                                var labelurl = uriReg.Replace(urlval, match => GetModifiedMatch(match, "URL", root));
                                tarval = tarval.Replace(urlval, "");
                                XText newXTar = new XText(tarval);
                                var NewXmlItem = XElement.Parse(labelurl);
                                xTar.AddAfterSelf(NewXmlItem);
                                xTar.ReplaceWith(newXTar);
                            }
                        }
                    }
                });
                return root;
            }
            catch (Exception ex)
            {
                Console.WriteLine("URL Tag:" + ex.Message);
            }
            return root;
        }
        public string GetModifiedMatch(Match match, string Flag, XDocument root = null)
        {
            try
            {
                if (Flag == "URL")
                {
                    var finalstring = $@"<uri>{match.Value.Trim()}</uri>";
                    return finalstring;
                }
                if (Flag == "Email")
                {
                    var finalstring = $@"<email>{match.Value.Trim()}</email>";
                    return finalstring;
                }
                if (Flag == "Tel")
                {
                    var finalstring = string.Empty;
                    if (match.Value.Length>8)
                    {
                        finalstring = $@"<phone>{match.Value.Trim()}</phone>";
                    }
                    else
                    {
                        finalstring = $@"match.Value.Trim()";
                    }
                    return finalstring;
                }
                if (Flag == "Fax")
                {
                    var finalstring = $@"<fax>{match.Value.Trim()}</fax>";
                    return finalstring;
                }
                if (Flag == "Label")
                {
                    var finalstring = $@"<label>{match.Value.Trim()}</label>";
                    return finalstring;
                }
                return match.Value;
            }
            catch (Exception ex)
            {
                var err = ex.Message;
                return match.Value;
            }
        }
        public void TableFootNoteCrossLink(ref XDocument xDoc)
        {
            try
            {
                #region table footNote crosslink
                List<XElement> ltblfn = xDoc.XPathSelectElements("//table-wrap-foot/fn").ToList();

                foreach (XElement tbfn in ltblfn)
                {
                    List<XElement> lsup = tbfn.Descendants("label").ToList();
                    foreach (XElement xEle in lsup)
                    {
                        if (Regex.IsMatch(xEle.Value, @"^(note|[a-z]+|[0-9]+|\*|&#x2A;|\#|\$)", RegexOptions.IgnoreCase))
                        {
                            string fnAtt = "";
                            if (string.IsNullOrEmpty(fnAtt) && xEle.Parent!=null && xEle.Parent.Name.LocalName == "fn" && xEle.Parent.Attribute("id") != null)
                            {
                                fnAtt = xEle.Parent.Attribute("id").Value;
                            }
                            if (string.IsNullOrEmpty(fnAtt) && xEle.Parent.Parent != null && xEle.Parent.Parent.Name.LocalName == "fn" && xEle.Parent.Parent.Attribute("id") != null)
                            {
                                fnAtt = xEle.Parent.Parent.Attribute("id").Value;
                            }
                            if (!string.IsNullOrEmpty(fnAtt))
                            {
                                List<XElement> lcaptionsup = tbfn.Parent.Parent.Descendants("caption").Descendants("title").Descendants("sup").ToList();
                                foreach (XElement xSup in lcaptionsup.Where(x => x.Value == xEle.Value).ToList())
                                {
                                    xSup.ReplaceWith(new XElement("xref", new XAttribute("rid", fnAtt), new XElement("sup", xSup.Value)));
                                }
                                if(tbfn.Parent.Parent.Descendants("table").Count()>0)
                                {
                                    List<XElement> ltblsup = tbfn.Parent.Parent.Descendants("table").LastOrDefault().Descendants("sup").ToList();
                                    foreach (XElement xSup in ltblsup.Where(x => x.Value == xEle.Value).ToList())
                                    {
                                        xSup.ReplaceWith(new XElement("xref", new XAttribute("rid", fnAtt), new XElement("sup", xSup.Value)));
                                    }
                                }
                            }
                        }
                    }
                }
                #endregion
            }
            catch(Exception e)
            {
                Console.WriteLine("Error in Table footnote: " + e.Message + e.StackTrace);
            }
        }
        public void SchemeFigFootNoteCrossLink(ref XDocument xDoc)
        {
            #region Scheme Fig footNote crosslink
            List<XElement> ltblfn = xDoc.XPathSelectElements("//scheme//fn|//fig//fn").ToList();

            foreach (XElement tbfn in ltblfn)
            {
                List<XElement> lsup = tbfn.Descendants("label").ToList();
                foreach (XElement xEle in lsup)
                {
                    if (Regex.IsMatch(xEle.Value, @"^(note|[a-z]+|[0-9]+|\*|&#x2A;|\#|\$)", RegexOptions.IgnoreCase))
                    {
                        List<XElement> lcaptionsup = tbfn.Parent.Parent.Descendants("caption").Descendants("title").Descendants("sup").ToList();
                        foreach (XElement xSup in lcaptionsup.Where(x => x.Value == xEle.Value).ToList())
                        {
                            xSup.ReplaceWith(new XElement("xref", new XAttribute("rid", xEle.Parent.Attribute("id").Value), new XElement("sup", xSup.Value)));
                        }
                    }
                }
            }
            #endregion
        }
        public void PunctuationAffiliation(ref XDocument xDoc)
        {
            try
            {
                //foreach (XElement affHead in xDoc.XPathSelectElements("//aff"))
                //{
                //    int depcont = affHead.XPathSelectElements("organization//department").Count();
                //    int instcont = affHead.XPathSelectElements("organization//institution").Count();

                //    if (depcont > 0 && instcont == 0)
                //    {
                //        XElement affdeptsLast = affHead.XPathSelectElements("organization//department").LastOrDefault();
                //        if (affdeptsLast != null)
                //        {
                //            affdeptsLast.Name = "institution";
                //        }
                //    }

                //    if (depcont == 0 && instcont > 1)
                //    {
                //        XElement affinstsfirt = affHead.XPathSelectElements("organization//institution").Where(f => !f.Descendants("external-id").Any()).FirstOrDefault();
                //        if (affinstsfirt != null)
                //        {
                //            affinstsfirt.Name = "department";
                //        }
                //    }
                                        
                //}

                //foreach (XElement affHead in xDoc.XPathSelectElements("//aff"))
                //{
                //    int depcont = affHead.XPathSelectElements("organization//department").Count();
                //    int instcont = affHead.XPathSelectElements("organization//institution").Count();

                //    XElement afforgts = affHead.XPathSelectElements("organization").FirstOrDefault();
                    
                //    int conval = 0;
                //    if (depcont > 0)
                //    {
                //        XElement NewDept = new XElement("department");
                //        foreach (XElement affdepts in affHead.Descendants("department").ToList())
                //        {
                //            if (conval > 0)
                //            {
                //                NewDept.Add(new XText(", "));
                //            }
                //            conval++;
                //            NewDept.Add(affdepts.Nodes());
                //            affdepts.Remove();
                //        }
                //        afforgts.Add(NewDept);
                //    }

                //    conval = 0;

                //    if (instcont > 0)
                //    {
                //        XElement NewInst = new XElement("institution");
                //        foreach (XElement affdepts in affHead.Descendants("institution").ToList())
                //        {
                //            if (conval > 0)
                //            {
                //                NewInst.Add(new XText(", "));
                //            }
                //            conval++;
                //            NewInst.Add(affdepts.Nodes());
                //            affdepts.Remove();
                //        }
                //        afforgts.Add(NewInst);
                //    }
                //}

                var afftag = xDoc.XPathSelectElements("//aff").ToList();
                if (afftag.Count > 0)
                {
                    foreach (XElement aff in afftag)
                    {
                        List<XNode> lnode = new List<XNode>();
                        var tags = aff.Elements().ToList();
                        tags.ForEach(x =>
                        {
                            if (x is XElement)
                            {
                                List<string> lname = new List<string>() { "organization", "city", "postal-code", "street-address", "state-csu" };
                                if (lname.Contains(((XElement)x).Name.ToString()) && x.NextNode != null)
                                {
                                    XElement nextTag = tags[tags.IndexOf(x) + 1];
                                    if ((x.Name == "city" || x.Name == "state-csu") && nextTag != null && nextTag.Name == "postal-code")
                                    {
                                        lnode.Add(x);
                                        lnode.Add(new XText(" "));
                                    }
                                    else
                                    {
                                        lnode.Add(x);
                                        lnode.Add(new XText(", "));
                                    }
                                }
                                else
                                {
                                    lnode.Add(x);
                                }
                            }
                        });
                        if (lnode.Count > 0)
                        {
                            aff.ReplaceNodes(lnode);
                        }
                    }
                }

                //var afforgtag = xDoc.XPathSelectElements("//aff/organization").ToList();
                //if (afforgtag.Count > 0)
                //{
                //    foreach (XElement aff in afforgtag)
                //    {
                //        List<XNode> lnode = new List<XNode>();
                //        var tags = aff.Elements().ToList();
                //        tags.ForEach(x =>
                //        {
                //            if (x is XElement)
                //            {
                //                List<string> lname = new List<string>() { "institution", "department" };
                //                if (lname.Contains(((XElement)x).Name.ToString()) && x.NextNode != null)
                //                {
                //                    XElement nextTag = tags[tags.IndexOf(x) + 1];
                //                    if (x.Name == "department" && nextTag != null && nextTag.Name == "institution")
                //                    {
                //                        lnode.Add(x);
                //                        lnode.Add(new XText(", "));
                //                    }
                //                }
                //                else
                //                {
                //                    lnode.Add(x);
                //                }
                //            }
                //        });
                //        if (lnode.Count > 0)
                //        {
                //            aff.ReplaceNodes(lnode);
                //        }
                //    }
                //}


            }
            catch (Exception ex)
            {
                var err = ex.Message;
                Console.WriteLine("Error in PunctuationAffiliation function: " + ex.Message.ToString());
            }
        }
        protected void SequentialIDForSection(List<string> secxPaths, string firstSection)
        {
            Dictionary<string, string> SecID = new Dictionary<string, string>();
            foreach (string xpath in secxPaths)
            {
                if (string.Compare(xpath, firstSection) == 0)
                {
                    int i = 0;
                    foreach (XElement E1 in this._doc.XPathSelectElements(xpath, this._nsm).ToList())
                    {
                        XAttribute A1 = E1.Attribute("id");
                        if (A1 != null)
                        {
                            i++;
                            string idvalue = "sec" + i;
                            if (!SecID.ContainsKey(idvalue))
                            { SecID.Add(idvalue, A1.Value); }
                            E1.SetAttributeValue("id", idvalue);
                        }
                    }
                }
                else
                {
                    int j = 0;
                    string prevalue = string.Empty;
                    string regexpat = @"^(sec(.+))$";

                    foreach (XElement E2 in this._doc.XPathSelectElements(xpath, this._nsm).ToList())
                    {
                        XElement E3 = E2.Ancestors("sec").FirstOrDefault();
                        if (E3 != null)
                        {
                            XAttribute A2 = E3.Attribute("id");
                            XAttribute A3 = E2.Attribute("id");
                            if (A2 != null && A3 != null)
                            {
                                Match m1 = Regex.Match(A2.Value, regexpat, RegexOptions.IgnoreCase);
                                if (m1.Success && !string.IsNullOrWhiteSpace(m1.Groups[2].Value))
                                {
                                    if (prevalue != m1.Groups[2].Value)
                                    {
                                        j = 0;
                                    }

                                    j++;
                                    string idvalue = "sec" + m1.Groups[2].Value + "." + j;
                                    if (!SecID.ContainsKey(idvalue))
                                    { SecID.Add(idvalue, A3.Value); }
                                    E2.SetAttributeValue("id", idvalue);
                                    prevalue = m1.Groups[2].Value;
                                }
                            }
                        }
                    }
                }
            }

            if (SecID.Count > 0)
            {
                Dictionary<string, string> SecIDs = new Dictionary<string, string>();
                foreach (KeyValuePair<string, string> kvp in SecID)
                {
                    SecIDs.Add(kvp.Value, kvp.Key);
                }

                this.SequentialID(ref SecIDs, "//xref[@rid]", "rid");
            }
        }

        public void SetContribMetaFromMeta()
        {
            if (this._pathInfo.MetaDocument != null)
            {
                foreach (XElement contributor in this._pathInfo.MetaDocument.XPathSelectElements("//document-meta/contributor-group/contributor[child::contrib-meta]/contributor-name"))
                {
                    XElement contribMeta = contributor.Parent.Element("contrib-meta"), extId = contributor.Parent.Element("affiliation");
                    XElement name = contributor.Descendants("full_name").FirstOrDefault();
                    if (extId != null) extId = extId.Descendants("external-id").FirstOrDefault();

                    if (name == null) continue;
                    if (contribMeta == null && extId == null) continue;
                    string S1 = Regex.Replace(name.Value, string.Format(@"\b({0}|{1})\s*\b", WordtoXmlconversion.SpiceBase._prefix, WordtoXmlconversion.SpiceBase._degrees), string.Empty, RegexOptions.IgnoreCase).Trim(' ', ',', ';', ':', '.');

                    XElement names = null;
                    try { names = XElement.Parse(WordtoXmlconversion.Strings.IdentifyNameParts(S1, false)); }
                    catch { names = null; }

                    if (names != null)
                    {
                        Dictionary<WordtoXmlconversion.Name, XElement> contribs = new Dictionary<WordtoXmlconversion.Name, XElement>();

                        foreach (XElement personName in this._doc.XPathSelectElements("//contrib-group/contrib[not(@contrib-meta)]/name"))
                        {
                            contribs.Add(new WordtoXmlconversion.Name(personName), personName);
                        }
                        if (contribs.Count > 0)
                        {
                            WordtoXmlconversion.Name N1 = new WordtoXmlconversion.Name(names);
                            WordtoXmlconversion.Name N2 = WordtoXmlconversion.Name.GetBestMatch(N1, contribs.Keys);
                            if (N2 != null)
                            {
                                if (contribMeta != null) contribs[N2].Parent.Add(contribMeta);

                                if (extId != null)
                                {
                                    string xref = string.Empty;
                                    XElement pNode = contribs[N2].Parent;
                                    if (pNode != null)
                                    {
                                        foreach (XElement M1 in pNode.Elements())
                                        {
                                            if (M1.Name.LocalName == "xref")
                                            {
                                                XAttribute A1 = M1.Attribute("rid");
                                                if (A1 != null && A1.Value.StartsWith("aff"))
                                                { xref = string.IsNullOrEmpty(xref) ? A1.Value : xref + " " + A1.Value; }//189653 XREF
                                            }
                                        }

                                        if (!string.IsNullOrEmpty(xref))
                                        {
                                            List<string> affIDs = new List<string>();
                                            affIDs.AddRange(xref.Split(' '));

                                            foreach (string aff in affIDs)
                                            {
                                                XElement X1 = this._doc.XPathSelectElement(string.Format("//aff[@id='{0}']//institution", aff));
                                                if (X1 != null && (extId.Parent != null && extId.Parent.Descendants("inst").FirstOrDefault() != null)) //189653 (extId.Parent != null && extId.Parent.Descendants("inst").FirstOrDefault() != null)
                                                {
                                                    if (Regex.IsMatch(X1.Value, extId.Parent.Descendants("inst").FirstOrDefault().Value, RegexOptions.IgnoreCase))
                                                    {
                                                        XElement X2 = X1.Element("external-id");
                                                        if (X2 != null)
                                                        {
                                                            XAttribute A1 = X2.Attribute("id_type");
                                                            XAttribute A2 = extId.Attribute("id_type");
                                                            if ((A1 != null && A2 != null) && A1.Value != A2.Value)
                                                            { X1.Add(extId); }
                                                        }
                                                        else if (X1.Value == extId.Parent.Descendants("inst").FirstOrDefault().Value)//e402047 redmine:189653
                                                        {
                                                            X1.Add(extId);
                                                        }
                                                        else
                                                        {
                                                            continue;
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
                }
            }
        }
        
        public void BasedOnAffiliationRingidFromMeta()
        {
            if (this._pathInfo.MetaDocument != null)
            {
                foreach (XElement docAff in this._doc.XPathSelectElements("//aff").Where(f=>!f.Descendants("external-id").Any()))
                {
                    foreach (XElement docinstit in docAff.Descendants("institution").ToList())
                    {
                        string valdocinst = docinstit.Value.ToLower();
                        bool updatedinstit = false;
                        foreach (XElement contributor in this._pathInfo.MetaDocument.XPathSelectElements("//document-meta/contributor-group/contributor/affiliation").Where(h => h.Descendants("inst").FirstOrDefault().Value.ToLower() == valdocinst))
                        {
                            XElement extId = contributor.Descendants("external-id").FirstOrDefault();
                            if (extId != null && docinstit!=null)
                            {
                                docinstit.Add(extId);
                                updatedinstit = true;
                                break;
                            }
                        }
                        if(!updatedinstit)
                        {
                            foreach (XElement contributor in this._pathInfo.MetaDocument.XPathSelectElements("//document-meta/contributor-group/contributor/affiliation").Where(h => h.Descendants("inst").FirstOrDefault().Value.ToLower().Contains(valdocinst)))
                            {
                                XElement extId = contributor.Descendants("external-id").FirstOrDefault();
                                if (extId != null && docinstit != null)
                                {
                                    docinstit.Add(extId);
                                    updatedinstit = true;
                                    break;
                                }
                            }
                        }
                        if (updatedinstit)
                        {
                            break;
                        }
                    }
                }
                
            }
        }

        public void Jats14BasedOnAffiliationRingidFromMeta()
        {
            if (this._pathInfo.MetaDocument != null)
            {
                foreach (XElement docAff in this._doc.XPathSelectElements("//aff").Where(f => !f.Descendants("institution_id").Any()))
                {
                    XElement instwrap = new XElement("institution-wrap");
                    foreach (XElement docinstit in docAff.Descendants("institution").ToList())
                    {
                        string valdocinst = docinstit.Value.ToLower();
                        bool updatedinstit = false;
                        foreach (XElement contributor in this._pathInfo.MetaDocument.XPathSelectElements("//article/author_list/author/affiliation").Where(h => h.Descendants("inst").FirstOrDefault().Value.ToLower() == valdocinst))
                        {
                            XElement extId = contributor.Descendants("institution_id").FirstOrDefault();
                            if (extId != null && docinstit != null)
                            {
                                instwrap.Add(extId);
                                instwrap.Add(docinstit);
                                docinstit.AddAfterSelf(instwrap);
                                docinstit.Remove();
                                updatedinstit = true;
                                break;
                            }
                        }
                        if (!updatedinstit)
                        {
                            foreach (XElement contributor in this._pathInfo.MetaDocument.XPathSelectElements("//article/author_list/contributor/affiliation").Where(h => h.Descendants("inst").FirstOrDefault().Value.ToLower().Contains(valdocinst)))
                            {
                                XElement extId = contributor.Descendants("institution_id").FirstOrDefault();
                                if (extId != null && docinstit != null)
                                {
                                    instwrap.Add(extId);
                                    instwrap.Add(docinstit);
                                    docinstit.AddAfterSelf(instwrap);
                                    docinstit.Remove();
                                    updatedinstit = true;
                                    break;
                                }
                            }
                        }
                        if (updatedinstit)
                        {
                            break;
                        }
                    }
                }

            }
        }

        public void FrontiersBasedOnAuthorRoleFromMeta()
        {
            if (this._pathInfo.MetaDocument != null)
            {
                foreach (XElement xdocContrib in this._doc.XPathSelectElements("//contrib").ToList())
                {
                    XElement xName = xdocContrib.Element("name");
                    if (xName == null) continue;
                    string contrb_surname = xName.Element("surname")?.Value.Trim() ?? "";
                    string contrb_givname = xName.Element("given-names")?.Value.Trim() ?? "";
                    var xmetaContrib = this._pathInfo.MetaDocument.XPathSelectElements("//contrib").FirstOrDefault(x =>
                    x.Element("name")?.Element("surname")?.Value.Trim().Equals(contrb_surname, StringComparison.OrdinalIgnoreCase) == true &&
                    x.Element("name")?.Element("given-names")?.Value.Trim().Equals(contrb_givname, StringComparison.OrdinalIgnoreCase) == true);

                    if (xmetaContrib != null)
                    {
                        foreach (XElement xmetarole in xmetaContrib.Elements("role").ToList())
                        {
                            if ((string)xmetarole.Attribute("vocab") == "credit")
                            {
                                string Dumattr = (string)xmetarole.Attribute("vocab-term-identifier");

                                if (!string.IsNullOrEmpty(Dumattr))
                                {
                                    Dumattr = Dumattr.ToLowerInvariant(); 
                                    Dumattr = Regex.Replace(Dumattr, "(–|—)", "-"); 
                                    Dumattr = Dumattr.Replace(@"\&amp\;", ""); 

                                    XElement nrole = new XElement("role", new XAttribute("content-type", Dumattr));
                                    xdocContrib.Add(nrole);
                                }
                            }
                        }
                    }
                }
            }
        }

        private void FigureFloats()
        {
            try
            {

                foreach (XElement exele in this._doc.XPathSelectElements("//link-float/xref[starts-with(@rid, 'fig') or starts-with(@rid, 'tbl') or starts-with(@rid, 'sch') or starts-with(@rid, 'cht')] | //link-equation//xref"))
                { exele.SetAttributeValue("EmptyText", "Yes"); } //Spirit #:52877

                List<XElement> figureFloats = this._doc.XPathSelectElements("//link-float[count(descendant::xref)>=2]").ToList();

                foreach (XElement linkFloat in figureFloats)
                {
                    List<string> att = new List<string>();
                    foreach (XElement E1 in linkFloat.Elements())
                    {
                        if (E1.Name.LocalName == "xref")
                        {
                            XAttribute A0 = E1.Attribute("rid");
                            if (!att.Contains(A0.Value)) { att.Add(A0.Value); }
                        }
                    }

                    if (att.Count == 1)
                    {
                        bool addFirst = true;
                        XElement L1 = new XElement("link-float");
                        XElement L2 = new XElement("tmp");
                        foreach (XNode node in linkFloat.Nodes())
                        {
                            if (node.NodeType == XmlNodeType.Text)
                            {
                                string S1 = node.ToString();
                                if (Regex.IsMatch(S1, @"(&amp;)")) S1 = Regex.Replace(S1, @"(&amp;)", "&");

                                if (addFirst) L1.Add(S1);
                                else L2.Add(S1);
                            }
                            else if (node.NodeType == XmlNodeType.Element)
                            {
                                if (addFirst) L1.Add(node);
                                else L2.Add(node);

                                XElement preElement = node as XElement;
                                if (preElement.Name.LocalName == "xref") addFirst = false;
                            }
                        }

                        linkFloat.AddAfterSelf(L2);
                        linkFloat.AddAfterSelf(L1);
                        linkFloat.Remove();
                        this.ElementClean("//tmp/xref/*", true);
                        this.ElementCleanText("//tmp/xref", new Regex(@"^(.+?)$"));
                        this.ElementClean("//tmp");
                    }
                }

                #region Spirit #:54316
                foreach (XElement linkFloat in this._doc.XPathSelectElements("//link-float"))
                {
                    Match ps = Regex.Match(linkFloat.Value, @"([A-Z][ ]*(to|through|or|and|\u00E0|&|\u2013|\u007E)[ ]*)([A-Z])$", RegexOptions.IgnoreCase);
                    if (ps.Success)
                    {
                        string att = string.Empty;
                        foreach (XElement E1 in linkFloat.Elements())
                        {
                            if (E1.Name.LocalName == "xref")
                            {
                                XAttribute A0 = E1.Attribute("rid");
                                if (!att.Contains(A0.Value)) { att = A0.Value; }
                            }
                        }

                        XElement L1 = new XElement("xref", new XAttribute("rid", att), string.Empty);
                        linkFloat.Add(L1);
                        string b = ps.Groups[3].Value;
                        XText Lt = linkFloat.DescendantNodes().OfType<XText>().LastOrDefault();
                        if (Lt != null)
                        {
                            string text = Lt.Value;
                            if (!string.IsNullOrEmpty(text))
                            {
                                if (text.EndsWith(b))
                                {
                                    linkFloat.AddAfterSelf(b);
                                    Lt.Value = text.Substring(0, text.Length - 1);
                                }
                            }
                        }
                    }
                    #region 57144
                    if (!ps.Success)
                    {
                        //Match rangecitation = Regex.Match(linkFloat.Value, @"([A-Z][ ]*(\u2212|\-)[ ]*([A-Z]))$", RegexOptions.IgnoreCase);
                        Match rangecitation = Regex.Match(linkFloat.Value, @"([A-Z][ ]*(\-)[ ]*([A-Z]))$", RegexOptions.IgnoreCase); //spirit 58516
                        if (rangecitation.Success)
                        {
                            string att = string.Empty;
                            foreach (XElement E1 in linkFloat.Elements())
                            {
                                if (E1.Name.LocalName == "xref")
                                {
                                    XAttribute A0 = E1.Attribute("rid");
                                    if (!att.Contains(A0.Value)) { att = A0.Value; }
                                }
                            }

                            XElement L1 = new XElement("xref", new XAttribute("rid", att), string.Empty);
                            linkFloat.Add(L1);
                            ExportXml_Common.TextReplace(linkFloat, rangecitation.Value, string.Empty, false);
                            linkFloat.AddAfterSelf(rangecitation.Value);

                        }
                    }
                    #endregion
                }
                #endregion
            }
            catch (Exception ex) { Console.WriteLine(ex.Message); }
        }

        private void MandatoryElemntInJornalRef()
        {
            try
            {
                /* below loop created and below old code region commented for acs-titles validation by Saravanan on 23 Dec, 2024 */
                foreach (XElement E1 in this._doc.XPathSelectElements("//citation[@citation-type='journal']|//mixed-citation[@publication-type='journal']", this._nsm))
                {
                    XAttribute A1 = E1.Attribute("citation-type");
                    string dummyval = E1.ToString();
                    if (A1 == null) continue;
                    dummyval = Regex.Replace(dummyval, @"((\r)?\n)", "", RegexOptions.IgnoreCase);
                    dummyval = Regex.Replace(dummyval, @"\<(label|person-group|name|etal|surname|initials|suffix|given-names|article-title|source|year|volume|issue|fpage|lpage|doi|uri|pub-id|elocation-id)([^<>]+?)?\/\>", "", RegexOptions.IgnoreCase);
                    dummyval = Regex.Replace(dummyval, @"(\<(person-group|citation|name)([^<>]+?)?\>|\<\/(person-group|citation|name)\>)", "", RegexOptions.IgnoreCase);
                    dummyval = Regex.Replace(dummyval, @"\<(label|etal|surname|initials|suffix|given-names|article-title|source|year|volume|issue|fpage|lpage|doi|uri|pub-id|elocation-id)([^<>]+?)?\>(.*?)\<\/\1\>", "", RegexOptions.IgnoreCase);
                    dummyval = Regex.Replace(dummyval, @"\s*(\&amp\;|and)\s*","",RegexOptions.IgnoreCase);
                    dummyval = Regex.Replace(dummyval, @"(p(p)?(\.)?|[\p{P}+\u2212\s*]+)", "",RegexOptions.IgnoreCase);
                    if (!string.IsNullOrEmpty(dummyval)) A1.Value = "other_journal";

                    List<string> Fixedmandatory = new List<string>() { "label", "person-group", "article-title", "source", "year", "volume", "issue", "fpage", "lpage", "uri", "doi", "pub-id", "elocation-id" };
                    //List<string> mandatory = new List<string>() { "person-group", "article-title", "source", "year", "volume", "fpage" };
                    List<string> mandatory = new List<string>() { "person-group", "source", "year", "fpage" };
                    List<string> mandatorynew = new List<string>() { "person-group", "source", "year", "elocation-id" };
                    //List<string> mandatorynew = new List<string>() { "person-group", "article-title", "source", "year", "volume", "elocation-id" };

                    if(E1.Descendants()!=null && E1.Descendants().Count() > 0)
                    {
                        E1.Descendants().Where(x => ExportXml_Common.IsEmptyElement(x)).ToList().ForEach(v =>
                        {
                            if(v.Name.LocalName!="etal") v.Remove();
                        });
                    }

                    bool isJournal = true;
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
                    else
                    {
                        isJournal = false;
                    }
                    if (!isJournal) { A1.Value = "other_journal"; }
                }
            }
            catch (Exception ex)
            {

            }

            return;

            #region Old Code
            //foreach (XElement E1 in this._doc.XPathSelectElements("//citation[@citation-type='journal']", this._nsm))
            //{
            //    XAttribute A1 = E1.Attribute("citation-type");
            //    if (A1 == null) continue;

            //    List<string> mandatory = new List<string>() { "person-group", "article-title", "source", "year", "volume", "fpage" };
            //    bool isJournal = true;
            //    List<string> childs = E1.Elements().Select(r => r.Name.LocalName).ToList();
            //    if (childs.Count > 0)
            //    {
            //        foreach (string M1 in mandatory)
            //        {
            //            if (!childs.Contains(M1))
            //            {
            //                isJournal = false;
            //                switch (M1)
            //                {
            //                    case "person-group":
            //                    case "source":
            //                    case "year":
            //                        if (!childs.Contains("ditto"))
            //                        { isJournal = false; }
            //                        break;

            //                    case "fpage":
            //                        bool iseId = true, doi = true;
            //                        XElement X1 = E1.Element("article-id");
            //                        if (X1 != null)
            //                        { if (!X1.Value.StartsWith("e")) { iseId = false; } }
            //                        else
            //                        {
            //                            iseId = false;
            //                            XElement X2 = E1.Element("pub-id");
            //                            if (X2 != null)
            //                            {
            //                                XAttribute att = X2.Attribute("pub-id-type");
            //                                if (att != null && att.Value == "doi") doi = true;
            //                                else doi = false;
            //                            }
            //                            else { doi = false; }
            //                            doi = false;
            //                        }
            //                        if (!iseId && !doi && !childs.Contains("incomplete-pub"))
            //                        { isJournal = false; }
            //                        break;
            //                    default:
            //                        isJournal = false;
            //                        break;

            //                }
            //            }
            //        }
            //        if (!isJournal) { A1.Value = "other_journal"; }
            //    }

            //}
            #endregion
        }

        protected void SequentialIDForTableFootnote()
        {
            Dictionary<string, string> fnID = new Dictionary<string, string>();
            foreach (XElement twf in this._doc.XPathSelectElements("//table-wrap-foot"))
            {
                int i = 0;
                foreach (XElement fn in twf.Elements("fn").ToList())
                {
                    XAttribute att = fn.Attribute("id");
                    if (att != null)
                    {
                        XElement tableWarp = fn.Ancestors("table-wrap").FirstOrDefault();
                        if (tableWarp != null)
                        {
                            string idValue = string.Empty;
                            XAttribute a1 = tableWarp.Attribute("id");
                            if (a1 != null)
                            { idValue = a1.Value.Replace("tbl", string.Empty); }

                            string replace = string.Format("t{0}fn{1}", idValue, ++i);

                            fnID.Add(replace, att.Value);
                            fn.SetAttributeValue("id", replace);
                        }
                    }
                }
            }

            if (fnID.Count > 0)
            {
                Dictionary<string, string> fnIDs = new Dictionary<string, string>();
                foreach (KeyValuePair<string, string> kvp in fnID)
                {
                    fnIDs.Add(kvp.Value, kvp.Key);
                }

                this.SequentialID(ref fnIDs, "//xref[@rid]", "rid");
            }
        }

        public void UpdateHierarchicalLabels()
        {
            var topLevelSections = this._doc.XPathSelectElements("//body//sec").ToList();

            for (int i = 0; i < topLevelSections.Count; i++)
            {
                XElement parentSec = topLevelSections[i];
                string parentLabel = (i + 1).ToString();

                // Update the top-level label (e.g., "1", "2")
                XElement pLabel = parentSec.Element("label");
                if (pLabel != null) pLabel.Value = parentLabel;

                // 2. Process subsections recursively
                UpdateSubSectionLabels(parentSec, parentLabel);
            }
        }

        private void UpdateSubSectionLabels(XElement parentElement, string parentLabel)
        {
            // Find immediate child sections
            var childSections = parentElement.Elements("sec").ToList();

            for (int j = 0; j < childSections.Count; j++)
            {
                XElement childSec = childSections[j];

                // Combine parent label + current index (e.g., "2" + "." + "1" = "2.1")
                string currentLabel = $"{parentLabel}.{j + 1}";

                XElement cLabel = childSec.Element("label");
                if (cLabel == null)
                {
                    // If label doesn't exist, create it and add it before the title
                    cLabel = new XElement("label", currentLabel);
                    XElement title = childSec.Element("title");
                    if (title != null) title.AddBeforeSelf(cLabel);
                    else childSec.AddFirst(cLabel);
                }
                else
                {
                    cLabel.Value = currentLabel;
                }

                // Recursive call to handle even deeper levels (e.g., 2.1.1)
                UpdateSubSectionLabels(childSec, currentLabel);
            }
        }

        private void SupportingInformationFloats()
        {
            try
            {
                List<XElement> supplement = this._doc.XPathSelectElements("//link-float[@ref-type='Supplement']").ToList();

                if (supplement.Count > 0)
                {
                    string id = string.Empty;
                    XElement note = this._doc.XPathSelectElement("//notes[@notes-type='si']");
                    if (note != null)
                    {
                        XAttribute A0 = note.Attribute("id");
                        if (A0 != null) { id = A0.Value; }
                    }
                    int count = 0;
                    do
                    {
                        count = 0;
                        count += this.ElementClean("//link-float[@ref-type='Supplement']/xref");
                        count += this.ElementClean("//link-float[@ref-type='Supplement']/italic | //link-float[@ref-type='Supplement']/bold | //link-float[@ref-type='Supplement']/monospace | //link-float[@ref-type='Supplement']/overline | //link-float[@ref-type='Supplement']/strike | //link-float[@ref-type='Supplement']/sans-serif | //link-float[@ref-type='Supplement']/sc | //link-float[@ref-type='Supplement']/sup | //link-float[@ref-type='Supplement']/sub");
                    } while (count > 0);

                    if (!string.IsNullOrEmpty(id))
                    {
                        foreach (XElement E1 in supplement)
                        { this.ElementRename(E1, new XElement("xref", new XAttribute("rid", id)), false); }
                    }
                    else
                    { this.ElementClean("//link-float[@ref-type='Supplement']"); }
                    MergeSupplementcitaion(id);
                }
            }
            catch (Exception ex) { Console.WriteLine(ex.Message); }
        }

        public void MergeSupplementcitaion(string id)//123760
        {
            string Merge = null;
            if (!string.IsNullOrEmpty(Merge))
            {
                foreach (XElement supelement in this._doc.XPathSelectElements(string.Format("//xref[@rid='{0}']", id), this._nsm))
                {
                    string idValue = supelement.Attribute("rid").Value;
                    XNode nnode = supelement.NextNode;
                    XElement NextElement = null;
                    if (nnode.NodeType == XmlNodeType.Text)
                    {
                        XText txt = nnode as XText;
                        if ((!string.IsNullOrEmpty(txt.Value)) && Regex.IsMatch(txt.Value, string.Format(@"(^[ ]*({0})[ ]*)$", Merge), RegexOptions.IgnoreCase))
                        {
                            if (nnode.NextNode != null)
                            {
                                XNode Pnode = nnode.NextNode;
                                //.Select(item => item.NextNode)
                                if (Pnode.NodeType == XmlNodeType.Element)
                                {
                                    NextElement = Pnode as XElement;
                                    if (NextElement.Name.LocalName == "xref")
                                    {
                                        XAttribute att1 = NextElement.Attribute("rid");
                                        if (att1 != null && att1.Value == idValue)
                                        {
                                            supelement.Add(nnode);
                                            supelement.Add(NextElement.Nodes());
                                            nnode.Remove();
                                            NextElement.Remove();
                                        }
                                    }
                                }
                            }
                        }
                        else
                        {
                            continue;
                        }
                    }
                    else
                    {
                        continue;
                    }
                }
            }
        }
        private void AuthorNotes()
        {
            try
            {
                List<XElement> aff = this._doc.XPathSelectElements("//aff").ToList();

                foreach (XElement E1 in aff)
                {
                    if (Regex.IsMatch(E1.Value, "^([a-z][ ]*((current|present) address))", RegexOptions.IgnoreCase))
                    {
                        string idValue = string.Empty;
                        XAttribute id = E1.Attribute("id");
                        if (id != null) idValue = id.Value;

                        XElement notes = new XElement("notes", new XAttribute("notes-type", "author-present-addresses"));
                        XElement pElm = new XElement("p");
                        foreach (XElement child in E1.Elements().ToList())
                        {
                            if (child.Name != "label")
                            {
                                Match m = Regex.Match(child.Value, @"^((current|present) address)[:\s]+", RegexOptions.IgnoreCase);
                                if (m.Success)
                                {
                                    XElement headElm = new XElement("head", m.Value.TrimEnd(' '));
                                    notes.Add(headElm);
                                    child.Value = Regex.Replace(child.Value, m.Value, string.Empty);
                                }
                                pElm.Add(child);
                            }
                            else notes.Add(child);
                        }
                        notes.Add(pElm);
                        if (!string.IsNullOrEmpty(idValue)) notes.SetAttributeValue("id", idValue);
                        E1.ReplaceWith(notes);
                    }
                }
                this.ElementClean("//notes//department | //notes//postal-code | //notes//division | //notes//institution | //notes//post-box | //notes//street | //notes//city |//notes//state | //notes//post-code | //notes//country |//notes//tel | //notes//fax | //notes//email | //notes//url |//notes//jobtitle | //notes//addr-line");

                this.ElementRename("//author-note[child::label='\u2020']", new XElement("notes", new XAttribute("notes-type", "author-contributions")), mappingAttributes: new Dictionary<XName, XName>() { { "id", "id" } });

            }
            catch (Exception ex) { Console.WriteLine(ex.Message); }
        }

        private void RemoveSectionlabelNumbering()
        {
            try
            {
                foreach (XElement E1 in this._doc.XPathSelectElements("//sec[child::label]/title"))
                {
                    XElement pNode = E1.Parent;
                    if (pNode == null) continue;
                    XElement label = E1.Parent.Element("label");
                    if (label == null) continue;
                    Match match = Regex.Match(label.Value, @"^((\d+|[A-z])(\.(\d+|[A-z]))+)"); //56141
                    if (match.Success)
                    {
                        label.Remove();
                    }
                }
            }
            catch (Exception ex) { Console.WriteLine(ex.Message); }
        }


        private void SectionNumbering()
        {
            try
            {
                foreach (XElement E1 in this._doc.XPathSelectElements("//sec[child::label]/head"))
                {
                    XElement pNode = E1.Parent;
                    if (pNode == null) continue;
                    XElement label = E1.Parent.Element("label");
                    if (label == null) continue;
                    Match match = Regex.Match(E1.Value, @"^((\d+|[A-Z])(\.\d+)*[\.:]?)(\s)+"); //56141
                    if (match.Success)
                    {
                        string noValue = match.Value;
                        noValue = Regex.Replace(noValue, @"[\s\.:]+$", String.Empty);
                        if (label.Value != noValue)
                        {
                            label.Value = noValue;
                            E1.Value = Regex.Replace(E1.Value, match.Value, string.Empty);
                        }
                    }
                }
            }
            catch (Exception ex) { Console.WriteLine(ex.Message); }
        }

        protected void CitationNumbering()
        {
            Dictionary<string, string> citID = new Dictionary<string, string>();
            foreach (XElement reference in this._doc.XPathSelectElements("//ref"))
            {
                string ref1 = string.Empty;
                XAttribute A1 = reference.Attribute("id");
                if (A1 != null)
                { ref1 = Regex.Replace(A1.Value, "ref", string.Empty, RegexOptions.IgnoreCase); }
                int count = 0;
                foreach (XElement child in reference.Elements("citation"))
                {
                    XAttribute A2 = child.Attribute("id");
                    if (A2 != null)
                    {
                        if (reference.Elements("citation").Count() > 1)
                        {
                            string idvalue = "cit" + ref1 + WordtoXmlconversion.Numbering.NumberToAlphabet(++count);
                            if (!citID.ContainsKey(idvalue))
                            { citID.Add(idvalue, A2.Value); }
                            child.SetAttributeValue("id", idvalue);
                        }
                        else
                        {
                            XElement label = child.Element("label");
                            if (label != null)
                            {
                                label.Value = Regex.Replace(label.Value, @"[\(\[\)\]]", string.Empty);
                                string value = Regex.Replace(label.Value, @"[\(\[\.\)\]]", string.Empty);
                                string idvalue = "cit" + ref1 + value;
                                if (!citID.ContainsKey(idvalue))
                                { citID.Add(idvalue, A2.Value); }
                                child.SetAttributeValue("id", idvalue);
                            }
                            else
                            {
                                string idvalue = "cit" + ref1;
                                if (!citID.ContainsKey(idvalue))
                                { citID.Add(idvalue, A2.Value); }
                                child.SetAttributeValue("id", idvalue);
                            }
                        }
                    }
                }
            }

            if (citID.Count > 0)
            {
                Dictionary<string, string> SecIDs = new Dictionary<string, string>();
                foreach (KeyValuePair<string, string> kvp in citID)
                {
                    SecIDs.Add(kvp.Value, kvp.Key);
                }

                this.SequentialID(ref SecIDs, "//xref[@rid]", "rid");
            }
        }

        protected void JATSCitationNumbering()
        {
            Dictionary<string, string> citID = new Dictionary<string, string>();
            foreach (XElement reference in this._doc.XPathSelectElements("//ref"))
            {
                string ref1 = string.Empty;
                XAttribute A1 = reference.Attribute("id");
                if (A1 != null)
                { ref1 = Regex.Replace(A1.Value, "ref", string.Empty, RegexOptions.IgnoreCase); }
                int count = 0;
                foreach (XElement child in reference.Elements("mixed-citation"))
                {
                    XAttribute A2 = child.Attribute("id");
                    if (A2 != null)
                    {
                        if (reference.Elements("mixed-citation").Count() > 1)
                        {
                            string idvalue = "cit" + ref1 + WordtoXmlconversion.Numbering.NumberToAlphabet(++count);
                            if (!citID.ContainsKey(idvalue))
                            { citID.Add(idvalue, A2.Value); }
                            child.SetAttributeValue("id", idvalue);
                        }
                        else
                        {
                            XElement label = child.Element("label");
                            if (label != null)
                            {
                                label.Value = Regex.Replace(label.Value, @"[\(\[\)\]]", string.Empty);
                                string value = Regex.Replace(label.Value, @"[\(\[\.\)\]]", string.Empty);
                                string idvalue = "cit" + ref1 + value;
                                if (!citID.ContainsKey(idvalue))
                                { citID.Add(idvalue, A2.Value); }
                                child.SetAttributeValue("id", idvalue);
                            }
                            else
                            {
                                string idvalue = "cit" + ref1;
                                if (!citID.ContainsKey(idvalue))
                                { citID.Add(idvalue, A2.Value); }
                                child.SetAttributeValue("id", idvalue);
                            }
                        }
                    }
                }
            }

            if (citID.Count > 0)
            {
                Dictionary<string, string> SecIDs = new Dictionary<string, string>();
                foreach (KeyValuePair<string, string> kvp in citID)
                {
                    SecIDs.Add(kvp.Value, kvp.Key);
                }

                this.SequentialID(ref SecIDs, "//xref[@rid]", "rid");
            }
        }

        private void ListOfOpertor()
        {
            string _moElements = @"\u0361|\u0301|\u0306|\u0311|\u030c|\u0327|\u0302|\u20e1|\u030b|\u0323|\u0324|\u20e8|\u033f|\u0300|\u030a|\u0307|\u0308|\u20db|\u0328|\u20d6|\u0303|\u20d7|\u0305|\u0332|\u0337|\u0335|\u00b0|\u2032|\u002a|\u2033|\u2034|\u2057|\u007b|\u007d|\u0028|\u0029|\u005b|\u005d|\u27e8|\u27e9|\u2308|\u2309|\u230a|\u230b|\u007c|\ufe37|\ufe38|\u21c0|\u21c1|\u21bd|\u21bc|\u21cc|\u21cb|\u2192|\u2190|\u21c4|\u21c6|\u2193|\u2191|\u21b6|\u2942|\u2943|\u21b7|\u21d2|\u21d0|\u21d4|\u2194|\u21ae|\u3030|\u21dd|\u2aab|\u2aaa|\u222a|\u228d|\u2282|\u2283|\u220b|\u2286|\u2287|\u2284|\u2285|\u2229|\u2227|\u00ac|\u2228|\u2264|\u2265|\u2a7d|\u2a7e|\u2272|\u2273|\u226a|\u226b|\u227a|\u227b|\u00f7|\u221d|\u2261|\u2262|\u2260|\u2263|\u003d|\u2259|\u2254|\u2255|\u2245|\u225c|\u2250|\u2243|\u2248|\u2249|\u2297|\u2295|\u2251|\u2299|\u2208|\u2209|\u2200|\u2203|\u2234|\u2235|\u220d|\u220f|\u2211|\u222b|\u222e|\u222c|\u222d|\u002f|\u00b7|\u003a|\u22a5|\u2225|\u2223|\u221a|\u005c|\u22ef|\u22ee|\u22f1|\u22f0|\u0021|\u2217|\u002b|\u29fa|\u2213|\u00b1|\u2212|\u003c|\u003e|\u223c|\u00d7|\u2061|\u2062|\u2063|\u002c|\u003b|\u002e|\u003f|\u0021|\u2010|\ue5f8|\ue5fb|\ue5fc|\u2af6|\u2e31|\u0387|\u2027|\u2219|\u22c5|\u22C5";
            foreach (XElement element in this._doc.XPathSelectElements("//mml:*[text()]", this._nsm).Reverse())
            {
                Match ps = Regex.Match(element.Value, string.Format(@"^([{0}]+)$", _moElements));
                if (ps.Success)
                {
                    if (element.Name.LocalName != "mo")
                    { element.ReplaceWith(new XElement(this._mml + "mo", element.Attributes(), element.Nodes())); }
                }
            }

            foreach (XElement element in this._doc.XPathSelectElements("//mml:mo", this._nsm).Reverse())
            {
                if (!Regex.IsMatch(element.Value, string.Format(@"^([{0}]+)$", _moElements)))
                { element.ReplaceWith(new XElement(this._mml + "mi", element.Nodes())); }
            }

            //Spirit #: 53946
            foreach (XElement element in this._doc.XPathSelectElements("//mml:mo", this._nsm).Reverse())
            {
                Match ps = Regex.Match(element.Value, @"^([\u221e]+)$");
                if (ps.Success)
                {
                    if (element.Name.LocalName != "mi")
                    { element.ReplaceWith(new XElement(this._mml + "mi", element.Nodes())); }
                }
            }
        }

        public void SpecialAttributes(string path, XName keyAttribute, string parentName, XName attributeName)
        {
            foreach (XElement element in this._doc.XPathSelectElements(path, this._nsm))
            {
                XAttribute attribute = element.Attribute(keyAttribute);

                if (attribute != null)
                {
                    XElement parent = element.Parent;

                    if (parentName == parent.Name)
                    {
                        parent.SetAttributeValue(attributeName, attribute.Value);
                        attribute.Remove();
                    }
                }
            }
        }

        private bool Split(XElement element, Regex reg)
        {
            int count = 0;

            if (element != null)
            {
                if (!string.IsNullOrEmpty(element.Value) && element.Value.Length > 1)
                {
                    bool isRow = true;
                    XElement parent = element.Parent;
                    if (parent != null && reg.IsMatch(parent.Name.LocalName)) { isRow = true; }

                    List<XElement> miEle = new List<XElement>();

                    foreach (char c in element.Value)
                    { miEle.Add(new XElement(element.Name, c)); }

                    if (isRow)
                    {

                        XElement mrow = new XElement(this._mml + "mrow", miEle);
                        element.ReplaceWith(mrow);
                    }
                    else
                    {
                        element.ReplaceWith(miEle);
                    }
                    ++count;

                }
            }

            return count != 0;
        }

        private void AffiliationMultiple()
        {
            Dictionary<string, string> AffID = new Dictionary<string, string>();

            List<XElement> affLink = new List<XElement>();
            Regex alpha = new Regex(@"^([\(\[]*([a-z]+)[\)\]\.,\s]*)$");
            Regex symbol = new Regex(@"^([\(\[]*([\u002A\u002B\u2020\u2021\u00A7\u00B6\u2551\u0023\u2225/*]+)[\)\]\.,\s]*)$");
            bool isAlpha = false;
            foreach (XElement element in this._doc.XPathSelectElements("//aff[@id]", this._nsm))
            {
                XElement label = element.Element("label");
                if (label != null)
                {
                    if (alpha.IsMatch(label.Value)) { isAlpha = true; continue; }
                    else if (isAlpha && symbol.IsMatch(label.Value))
                    {
                        affLink.Add(element);
                        XNode nextNode = label.NextNode;
                        if (nextNode != null)
                        {
                            if (nextNode.NodeType == XmlNodeType.Element)
                            {
                                XElement nextElement = nextNode as XElement;
                                if (nextElement.Name == "department")
                                {
                                    nextElement.AddFirst(label);
                                    label.Remove();
                                }
                            }
                        }
                    }
                }
            }

            if (affLink.Count > 0)
            {
                XElement aff = affLink[0];
                if (aff != null)
                {
                    string mId = string.Empty;
                    XAttribute A1 = aff.Attribute("id");
                    if (A1 != null)
                    { mId = A1.Value; }
                    int a = 0;
                    foreach (XElement E1 in affLink)
                    {
                        XElement E2 = E1.Descendants("department").FirstOrDefault();
                        if (E2 != null)
                        {
                            string att = string.Format("{0}d{1}", mId, ++a);
                            XAttribute A2 = E2.Attribute("id");
                            if (A2 == null)
                            { E2.Add(new XAttribute("id", att)); }

                            XAttribute A0 = E1.Attribute("id");
                            if (A0 != null)
                            { AffID.Add(A0.Value, att); }
                        }
                    }

                    for (int i = 1; i <= affLink.Count - 1; i++)
                    {
                        XElement aff1 = affLink[i];
                        if (aff1 != null)
                        {
                            aff.Add(aff1.Nodes());
                            aff1.Remove();
                        }
                    }
                }
            }

            if (AffID.Count > 0)
            { this.SequentialID(ref AffID, "//xref[@rid]", "rid"); }
        }

        public void MultipleAffiliation()
        {
            List<XElement> affLink = new List<XElement>();
            foreach (XElement element in this._doc.XPathSelectElements("//aff[count(child::label)>1]", this._nsm))
            {
                affLink.Add(element);
                List<XElement> labels = element.Elements("label").ToList();
                foreach (XElement label in labels)
                {
                    XNode nextNode = label.NextNode;
                    while (nextNode != null)
                    {
                        if (nextNode.NodeType == XmlNodeType.Element)
                        {
                            XElement nextElement = nextNode as XElement;
                            if (nextElement.Name == "department")
                            {
                                nextElement.AddFirst(label);
                                label.Remove();
                            }
                            break;
                        }
                        nextNode = nextNode.NextNode;
                    }
                }
            }

            if (affLink.Count > 0)
            {
                XElement aff = affLink[0];
                if (aff != null)
                {
                    string mId = string.Empty;
                    XAttribute A1 = aff.Attribute("id");
                    if (A1 != null)
                    { mId = A1.Value; }
                    int a = 0;
                    foreach (XElement E1 in affLink)
                    {
                        List<XElement> dept = E1.Descendants("department").ToList();
                        foreach (XElement E2 in dept)
                        {
                            string att = string.Format("{0}d{1}", mId, ++a);
                            XAttribute A2 = E2.Attribute("id");
                            if (A2 == null)
                            { E2.Add(new XAttribute("id", att)); }
                        }
                    }
                }
            }
        }

        public void GetDepartment(ref Dictionary<string, string> labels, XElement element)
        {
            List<XElement> department = element.Elements("department").ToList();
            foreach (XElement D1 in department)
            {
                XAttribute A1 = D1.Attribute("id");
                if (A1 != null)
                {
                    XElement pElement = D1.Element("label");
                    if (pElement != null)
                    {
                        string lab = pElement.Value.Trim(' ', ',', ';');
                        if (!string.IsNullOrWhiteSpace(lab) && !labels.ContainsKey(lab))
                        { labels.Add(lab, A1.Value); }
                    }
                }
            }
        }

        public void SequentialID_Aff()
        {
            Dictionary<string, string> AffID = new Dictionary<string, string>();
            foreach (XElement aff in this._doc.XPathSelectElements("//aff[@id and count(descendant::label)>1]", this._nsm))
            {
                XAttribute id = aff.Attribute("id");
                List<XElement> department = aff.Elements("department").ToList();
                foreach (XElement D1 in department)
                {
                    XAttribute dId = D1.Attribute("id");
                    if (dId != null)
                    {
                        string value = dId.Value;
                        value = Regex.Replace(dId.Value, "^([0-9]+)(d[0-9]+)$", string.Format("{0}{1}", id.Value, "$2"));
                        AffID.Add(dId.Value, value);
                        dId.Value = value;
                    }
                }
            }

            if (AffID.Count > 0)
            { this.SequentialID(ref AffID, "//xref[@rid]", "rid"); }
        }

        public void UnicodeToreqUnicode(ref string str)//189646
        {
            Dictionary<string, string> entity = new Dictionary<string, string>();
            entity.Add("&#xf0e0;", "&#x2192;");
            entity.Add("&#x2981;", "&#x2022;");
            entity.Add("&#x2534;", "&#x22a5;");
            entity.Add("&#xa4d5;", "&#x22a5;");
            entity.Add("&#x106;", "C&#x301;");
            entity.Add("&#x19e;", "&#x3b7;");
            entity.Add("&#x1a9;", "&#x3a3;");
            entity.Add("&#x2e9;", "&#x230b;");
            entity.Add("&#x1c1;", "&#x2225;");
            entity.Add("&#x2016;", "&#x2225;");
            entity.Add("&#x1fd;", "&#xe6;&#x301;");
            entity.Add("&#x1fe6;", "&#x3c5;&#x303;");
            entity.Add("&#x102;", "A&#x306;");
            entity.Add("&#x1d70b;", "<italic>&#x3c0;</italic>");
            entity.Add("&#x1d6fc;", "<italic>&#x3b1;</italic>");
            entity.Add("&#x2083;", "<sub>3</sub>");
            entity.Add("&#x2084;", "<sub>4</sub>");
            entity.Add("&#x10b6;", "&#x2229;");
            entity.Add("&#xf061;", "&#x3b1; ");
            entity.Add("&#x237a;", "&#x3b1;");
            entity.Add("&#x2794;", "&#x2192;");
            entity.Add("&#xf067;", "&#x3b3;");
            entity.Add("&#xf071;", "&#x3b8;");
            entity.Add("&#x3f4;", "&#x3b8;");
            entity.Add("&#x2662;", "&#x25ca;");
            entity.Add("&#xff;", "y&#x308;");
            entity.Add("&#x2e27;", "&#x2283;");
            entity.Add("&#x219;", "s&#x327;");
            entity.Add("&#x14d;", "o&#x305;");
            entity.Add("&#x163;", "t&#x327;");
            entity.Add("&#x1d70f;", "<italic>&#x3c4;</italic>");
            entity.Add("&#x2e31;", "&#xb7;");
            entity.Add("&#x387;", "&#xb7;");
            entity.Add("&#x2027;", "&#xb7;");
            entity.Add("&#x2219;", "&#xb7;");
            entity.Add("&#x22c5;", "&#xb7;");
            entity.Add("&#x22C5;", "&#xb7;");
            entity.Add("&#x457;", "i&#x308;");
            entity.Add("&#xff06;", "&#x26;");
            entity.Add("&#x472;", "&#x2296;");
            entity.Add("&#x171;", "u&#x30b;");
            entity.Add("&#xf4;", "o&#x302;");
            entity.Add("&#x146;", "n&#x323;");
            entity.Add("&#x113;", "e&#x305;");
            entity.Add("&#x100;", "A&#x305;");
            entity.Add("&#x218;", "S&#x328;");
            entity.Add("&#x2043;", "&#x2010;");
            entity.Add("&#x1e1e;", "F&#x307;");
            entity.Add("&#xc4;", "A&#x308;");
            entity.Add("&#x16f;", "u&#x30a;");
            entity.Add("&#x13d;", "L&#x301;");
            entity.Add("&#x105;", "a&#x328;");
            entity.Add("&#x1ce;", "a&#x30c;");
            entity.Add("&#x2a01;", "&#x2295;");
            //entity.Add("&#x30a;", "&#xb0;");
            entity.Add("&#x1e37;", "l&#x323;");
            entity.Add("&#x121;", "g&#x307;");
            entity.Add("&#x413;", "&#x393;");
            entity.Add("&#x279d;", "&#x2192;");
            entity.Add("&#x1d707;", "<italic>&#x3bc;</italic>");
            entity.Add("&#x1d70e;", "<italic>&#x3c3;</italic>");
            entity.Add("&#x424;", "&#x3a6;");
            entity.Add("&#x1d706;", "<italic>&#x3bb;</italic>");
            entity.Add("&#x2082;", "<sub>2</sub>");
            entity.Add("&#xc0;", "A&#x300;");
            entity.Add("&#x1d776;", "<bold>&#x3b7;</bold>");
            entity.Add("&#x1fa;", "&#xc5;&#x301;");
            entity.Add("&#x2053;", "&#x223c;");
            entity.Add("&#x229;", "e&#x327;");
            entity.Add("&#x17b;", "Z&#x307;");
            entity.Add("&#x2666;", "&#x25c6;");
            entity.Add("&#x2500;", "&#xe5f8;");
            entity.Add("&#x3008;", "&#x27e8;");
            entity.Add("&#x2329;", "&#x27e8;");
            entity.Add("&#x2c2;", "&#x3c;");
            entity.Add("&#x2c3;", "&#x3e;");
            entity.Add("&#x3009;", "&#x27e9;");
            entity.Add("&#x232A;", "&#x27e9;");
            entity.Add("&#x23de;", "&#xfe37;");
            entity.Add("&#x1c0;", "&#x7c;");
            entity.Add("&#xab4d;", "&#x222b;");
            entity.Add("&#x2ca;", "&#x2032;");
            entity.Add("&#xb4;", "&#x2032;");
            entity.Add("&#x4e7;", "o&#x308;");
            entity.Add("&#xce;", "I&#x301;");
            entity.Add("&#xc9;", "E&#x301;");
            entity.Add("&#x124;", "H&#x302;");
            entity.Add("&#x148;", "n&#x30c;");
            entity.Add("&#x2215;", "&#x2f;");
            entity.Add("&#x2dd;", "&#x2033;");
            entity.Add("&#x2014;", "&#xe5f8;");
            entity.Add("&#x1d6e5;", "<italic>&#x394;</italic>");
            entity.Add("&#x1d6f9;", "<italic>&#x3a8;</italic>");
            entity.Add("&#x1d6fe;", "<italic>&#x3b3;</italic>");
            entity.Add("&#x1d6fd;", "<italic>&#x3b2;</italic>");
            entity.Add("&#x2e26;", "&#x2282;");
            entity.Add("&#xe1;", "a&#x301;");
            entity.Add("&#xf1;", "n&#x303;");

            entity.Add("&#x15b;", "s&#x301;");
            entity.Add("&#x17a;", "z&#x301;");
            entity.Add("&#x25b;", "&#x3b5;");
            entity.Add("&#x2550;", "&#xe5fb;");
            entity.Add("&#x2205;", "&#xd8;");
            entity.Add("&#xd0;", "&#x110;");
            entity.Add("&#xc2;", "A&#x302;");
            entity.Add("&#xfb;", "u&#x302;");
            entity.Add("&#x127;", "&#x210f;");
            entity.Add("&#xd4;", "O&#x302;");
            entity.Add("&#xee;", "i&#x302;");
            entity.Add("&#xc1;", "A&#x301;");
            entity.Add("&#xC1;", "A&#x301;");
            entity.Add("&#xe4;", "a&#x308;");
            entity.Add("&#xE4;", "a&#x308;");
            entity.Add("&#xe9;", "e&#x301;");

            entity.Add("&#xF1;", "n&#x303;");
            entity.Add("&#xf3;", "o&#x301;");
            entity.Add("&#xF5;", "o&#x303;");
            entity.Add("&#xf5;", "o&#x303;");
            entity.Add("&#xf6;", "o&#x308;");
            entity.Add("&#xf8;", "o&#x337;");
            entity.Add("&#xF8;", "o&#x337;");
            entity.Add("&#xfc;", "u&#x308;");
            entity.Add("&#x101;", "a&#x305;");
            entity.Add("&#x10d;", "c&#x30c;");
            entity.Add("&#x10D;", "c&#x30c;");
            entity.Add("&#x10c;", "C&#x30c;");
            entity.Add("&#x117;", "e&#x307;");
            entity.Add("&#x159;", "r&#x30c;");
            entity.Add("&#x15e;", "S&#x327;");
            entity.Add("&#x15E;", "S&#x327;");
            entity.Add("&#x160;", "S&#x30c;");
            entity.Add("&#x161;", "s&#x30c;");
            entity.Add("&#x16b;", "u&#x305;");
            entity.Add("&#x22c6;", "&#x2605;");
            entity.Add("&#x22C6;", "&#x2605;");
            entity.Add("&#xf2;", "o&#x300;");
            entity.Add("&#xe7;", "c&#x327;");
            entity.Add("&#x17d;", "Z&#x30c;");
            entity.Add("&#xed;", "i&#x301;");
            entity.Add("&#xe8;", "e&#x300;");
            entity.Add("&#xc7;", "C&#x327;");
            entity.Add("&#x15f;", "s&#x327;");
            entity.Add("&#xe0;", "a&#x300;");
            entity.Add("&#xfa;", "u&#x301;");
            entity.Add("&#x144;", "n&#x301;");
            entity.Add("&#x17e;", "z&#x30c;");
            entity.Add("&#xec;", "i&#x300;");
            entity.Add("&#x11b;", "e&#x30c;");
            entity.Add("&#xfd;", "y&#x301;");
            entity.Add("&#x2206;", "&#x394;");
            entity.Add("&#x17c;", "z&#x307;");
            entity.Add("&#x107;", "c&#x301;");
            entity.Add("&#xe2;", "a&#x302;");
            entity.Add("&#xe3;", "a&#x303;");
            entity.Add("&#xeb;", "e&#x308;");
            entity.Add("&#xdc;", "U&#x308;");
            entity.Add("&#x13a;", "I&#x301;");
            entity.Add("&#xd6;", "O&#x308;");
            entity.Add("&#x11e;", "G&#x306;");
            entity.Add("&#xd3;", "O&#x301;");
            entity.Add("&#x15a;", "S&#x301;");
            entity.Add("&#x11f;", "g&#x306;");
            entity.Add("&#x119;", "e&#x328;");
            entity.Add("&#xc8;", "E&#x300;");
            entity.Add("&#xf9;", "u&#x300;");
            entity.Add("&#x151;", "o&#x30b;");
            entity.Add("&#x115;", "e&#x306;");
            entity.Add("&#x158;", "R&#x30c;");
            entity.Add("&#xea;", "e&#x302;");
            entity.Add("&#x130;", "I&#x307;");
            entity.Add("&#x1e7;", "g&#x30c;");
            entity.Add("&#x103;", "a&#x306;");
            entity.Add("&#xef;", "i&#x308;");
            entity.Add("&#x2236; =", "&#x2254;");//e402047 redmine:94951
            #region Tilde Redmine 257709 :: e408532
            entity.Add("&#xc3;", "A&#x303;");
            entity.Add("&#x1ebc;", "E&#x303;");
            entity.Add("&#x1ebd;", "e&#x303;");
            entity.Add("&#x1ef8;", "Y&#x303;");
            entity.Add("&#x1ef9;", "y&#x303;");
            entity.Add("&#xd5;", "O&#x303;");
            entity.Add("&#x168;", "U&#x303;");
            entity.Add("&#x169;", "u&#x303;");
            entity.Add("&#x1e7c;", "V&#x303;");
            entity.Add("&#x1e7d;", "v&#x303;");
            entity.Add("&#xd1;", "N&#x303;");
            #endregion
            #region cap symbols Redmine 264183 :: e408532
            entity.Add("&#x125;", "h&#x302;");
            entity.Add("&#x177;", "y&#x302;");
            #endregion
            #region symbols Redmine 261790 :: e408532
            entity.Add("&#x1d46f;", "<bold><italic>H</italic></bold>");
            entity.Add("&#x1d48e;", "<bold><italic>m</italic></bold>");
            entity.Add("&#x1d7ce;", "0");
            #endregion
            #region Redmine 268770 & 269539 :: e408532
            entity.Add("&#x443;", "y");
            entity.Add("&#x2375;", "&#x3c9;");
            entity.Add("&#x1d741;", "&#x3bc;");
            entity.Add("&#xff0c;", ",");
            entity.Add("&#xff1c;", "&#x3c;");
            entity.Add("&#xff1e;", "&#x3e;");
            entity.Add("&#x2026;", "&#xb7;&#xb7;&#xb7;");
            entity.Add("&#x1d703;", "&#x3b8;");
            entity.Add("&#xb5;", "&#x3bc;");
            entity.Add("&#x1d738;", "&#x3b3;"); //271417
            entity.Add("&#x27f7;", "&#x2194;"); //272040 
            entity.Add("&#x1d461;", "<italic>t</italic>"); //262215 
            entity.Add("&#x2502;", "&#x7c;"); //272335 
            #endregion
            #region Double Acute - Redmine 272489 ::
            entity.Add("&#x150;", "O&#x30b;");
            #endregion
            entity.Add("&#x251;", "&#x3b1;"); //Redmine 274062 :: 
            entity.Add("&#x278;", "&#x3a6;"); //Redmine 274081 ::
            foreach (KeyValuePair<string, string> kvp in entity) str = str.Replace(kvp.Key, kvp.Value);
        }

        public void startendEndSpaceRemovalProcess()
        {
            try
            {
                this.CleanSpace("//fig//caption//p//bold", ExportXml.Position.FrontInside);
            }
            catch(Exception e)
            {
                Console.WriteLine("Error in startendEndSpaceRemovalProcess: " + e.Message);
            }
        }
        
        public void removeEndDotinNoteSecHead()
        {
            try
            {
                foreach (XElement secHead in this._doc.XPathSelectElements("//notes//head"))
                {
                    XNode textNode = secHead.DescendantNodes().Where(node => node.NodeType == XmlNodeType.Text && node.ToString().EndsWith(".")).LastOrDefault();
                    if (textNode != null)
                    {
                        textNode.ReplaceWith(textNode.ToString().TrimEnd('.'));
                    }
                }
                foreach (XElement figtag in this._doc.XPathSelectElements("//fig").ToList())
                {
                    XNode NN = figtag.NextNode;
                    XNode PN = figtag.PreviousNode;
                    if (PN != null && PN.NodeType == XmlNodeType.Element && NN != null && NN.NodeType == XmlNodeType.Element)
                    {
                        XElement NexSibling = NN as XElement;
                        XElement PrevSibling = PN as XElement;
                        if (Regex.IsMatch(NexSibling.Value,"^[a-z0-9]") && Regex.IsMatch(PrevSibling.Value, "[a-z]$"))
                        {
                            if(PrevSibling.Name.LocalName == NexSibling.Name.LocalName)
                            {
                                if(PrevSibling.Name.LocalName=="p")
                                {
                                    PrevSibling.Add(new XText(" "));
                                    PrevSibling.Add(NexSibling.Nodes());
                                    NexSibling.Remove();
                                }
                            }
                        }
                    }
                }
            }
            catch (Exception e)
            {
                Console.WriteLine("Error in removeEndDotinSecHead: " + e.Message);
            }
        }

        public void Removeitalicboldintitlelabel()
        {
            try
            {
                this.ElementClean("//content/title-group/article-title//bold");
                this.ElementClean("//content/title-group/article-title//bold");
                this.ElementClean("//sec/title//bold");
                //this.ElementClean("//sec/title//italic");
                this.ElementClean("//label/bold");
                this.ElementClean("//label/italic");
                this.ElementClean("//kwd-group/title//bold");
                //this.ElementClean("//fig/title//bold|//fig/caption//bold|//table-wrap/title//bold|//table-wrap/caption//bold");
                this.CleanElementIfOnlyChild("//fig/title//bold|//fig/caption//bold|//table-wrap/title//bold|//table-wrap/caption//bold");
                this.CleanElementIfOnlyChild("//fig/title//b|//fig/caption//b|//table-wrap/title//b|//table-wrap/caption//b");
                //this.ElementClean("//fig/title//italic|//table-wrap/title//italic");
            }
            catch (Exception e)
            {
                Console.WriteLine("Error in Removeitalicboldintitlelabel: " + e.Message);
            }
        }


        public void removeEndDotinSecHead()
        {
            try
            {
                foreach (XElement secHead in this._doc.XPathSelectElements("//sec//head"))
                {
                    XNode textNode = secHead.DescendantNodes().Where(node => node.NodeType == XmlNodeType.Text && node.ToString().EndsWith(".")).LastOrDefault();
                    if (textNode != null)
                    {
                        textNode.ReplaceWith(textNode.ToString().TrimEnd('.'));
                    }
                }
            }
            catch (Exception e)
            {
                Console.WriteLine("Error in removeEndDotinSecHead: " + e.Message);
            }
        }

        public void ProcessGroupReference()
        {
            try
            {
                List<XElement> referenceColl = this._doc.XPathSelectElements("//ref").ToList();
                if (referenceColl.Count > 0)
                {
                    XElement firsref = null;
                    foreach (XElement reference in referenceColl)
                    {
                        XElement label = reference.Descendants("label").FirstOrDefault();
                        if (label != null && Regex.IsMatch(label.Value, @"^((?:\[|\()?\d+([a-z]){1}(?:\]|\))?)"))
                        {
                            string num = Regex.Match(label.Value, "\\d+").Value;
                            string alphabet = Regex.Match(label.Value, "([a-z]){1}").Value;
                            if (Regex.IsMatch(label.Value, "^(\\[\\d+([a]){1}\\])"))
                            {
                                firsref = reference;
                                XElement acsref = null;
                                if (reference.Descendants("acs-titles").Any())
                                {
                                    acsref = reference.Descendants("acs-titles").FirstOrDefault();
                                }
                                else if (reference.FirstNode.NodeType == XmlNodeType.Element && ((XElement)(reference.FirstNode)).Name == "note")
                                {
                                    acsref = reference.Elements().ToList()[0];
                                }
                                else
                                {
                                    acsref = reference;
                                }
                                if (acsref != null && acsref.Attributes("id").Any())
                                {
                                    acsref.Attribute("id").Value = "cit" + num + alphabet;
                                }
                            }
                            else
                            {
                                XElement acsref = null;
                                if (reference.Descendants("acs-titles").Any())
                                {
                                    acsref = reference.Descendants("acs-titles").FirstOrDefault();
                                }
                                else if (reference.FirstNode.NodeType == XmlNodeType.Element && ((XElement)(reference.FirstNode)).Name == "note")
                                {
                                    acsref = reference.Elements().ToList()[0];
                                }
                                else
                                {
                                    acsref = reference;
                                }
                                if (acsref != null)
                                {
                                    if (acsref.Attributes("id").Any())
                                    {
                                        acsref.Attribute("id").Value = "cit" + num + alphabet;
                                    }
                                    firsref.Add(acsref);
                                    reference.Remove();
                                }


                            }
                        }
                    }
                    this.ElementClean("//ref/label", true);
                    if (this._doc != null)
                    {
                        int count = 0;
                        this._doc.XPathSelectElements("//ref").ToList().ForEach(refe =>
                        {
                            count++;
                            refe.Attribute("id").Value = "ref" + count.ToString();
                        });
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
            }
        }
    }
}