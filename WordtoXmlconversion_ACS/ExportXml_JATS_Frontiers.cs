 using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.IO;
using System.Xml;
using System.Xml.Linq;
using System.Xml.XPath;
using Newtonsoft.Json.Linq;
using System.Text.RegularExpressions;
using DocumentFormat.OpenXml.Bibliography;
//using System.Web.UI.WebControls;
namespace WordtoXmlconversion
{
    partial class ExportXml_JATS
    {
        public bool bFrontierJatsDTD = true;
        public bool IsCitationTaggedCompletely(XElement xCitation)
        { 
            string S1 = xCitation.Value;
            if (!string.IsNullOrEmpty(S1))
            {

                foreach (XElement control in xCitation.Elements ())
                {
                    if (control.Name == "person-group")
                    {
                        foreach (XElement XNAME in control.Descendants("name").Elements())
                        {
                            string S2 = XNAME.Value;
                            if (!string.IsNullOrEmpty(S2))
                            {
                                int loc = S1.IndexOf(S2);
                                if (loc >= 0) S1 = S1.Remove(loc, S2.Length);
                            }
                        }
                        foreach (XElement XNAME in control.Descendants("collab").ToList ())
                        {
                            string S2 = XNAME.Value;
                            if (!string.IsNullOrEmpty(S2))
                            {
                                int loc = S1.IndexOf(S2);
                                if (loc >= 0) S1 = S1.Remove(loc, S2.Length);
                            }
                        }
                    }
                    else
                    {
                        string S2 = control.Value;
                        if (!string.IsNullOrEmpty(S2))
                        {
                            int loc = S1.IndexOf(S2);
                            if (loc >= 0) S1 = S1.Remove(loc, S2.Length);
                        }
                    }
                }
                S1 = Regex.Replace(string.Concat(" ", S1, " "), @"[^\p{L}\d]+", " ");

                return Regex.IsMatch(S1, string.Format("^ (({0}) )*$", SpiceBase._bibliography_free_word), RegexOptions.IgnoreCase);

            }
            return false;
        }
        protected void TuneXml_Frontiers()
        {
            try
            {
                bool bFrontierJatsDTD = true;
                XDocument aMeta = null; 
                if (this._pathInfo.MetaDocument != null)
                {
                    if (File.Exists(this._pathInfo.MetaName))
                    {
                        aMeta = XDocument.Load(this._pathInfo.MetaName, LoadOptions.None);
                    }
                    if (aMeta == null)
                    {
                        aMeta = this._pathInfo.MetaDocument;
                    }
                }
                //karups

                string mscnoname = this._doc.XPathSelectElements("//article-meta/article-id").FirstOrDefault().Value.ToString();
                
                if(this._doc.XPathSelectElements("//front//processing-meta").Count()==0)
                {
                    this._doc.XPathSelectElements("//front").FirstOrDefault().Add(new XElement("processing-meta"));
                }

                //<front>

                this.AttributeRemove("//x[@id]", "id");
                this.AttributeRemove("//node()[@notes_notes-type]", "notes_notes-type");
                this.AttributeRemove("//ack[@sec_Type]", "sec_Type");
                this.AttributeRemove("//def-list[@display-style]", "display-style");
                this.AttributeRemove("//def-list[@delimiter-char]", "delimiter-char");
                this.AttributeRemove("//def-item/term[@id]", "id");
                this.SequentialID_Aff();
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

                this.ElementRename("//synopsis", new XElement("abstract", new XAttribute("abstract-type", "synopsis")));

                try
                {
                    int num = 0;
                    string Findele = @"^(\s*)(\(|\[)?(\s*)((\W+|\S+)(\s*))?\s*((For|Figure)?(\s*)(as)?(\s*)(TOC|Graphic(al)?)(\s*)(for)?(\s*)((TOC|only|Abstract|Art|graphic(al)?|figure)(s)?)?|(Graphic(al)?|Entry)?(\s*)(For|Insert)?(\s*)(the)?(\s*)Table(\s*)of(\s*)Content(s)?(\:)?(\s*)(Use)?(\s*)((Only|artwork|Graphic(al)?)(s)?)?(\s*)(Only|here|abstract)?)(\s*)(\)|\]|\:)?(\s*)$";
                    XElement E2 = this._doc.XPathSelectElement("//processing-meta");
                    XElement tocAbst = new XElement("abstract", new XAttribute("abstract-type", "toc-graphic"));
                    XElement tocgraph = new XElement("graphic", new XAttribute(this._xlink + "href", ""), new XAttribute("id", $"tgr{num + 1}"), new XAttribute("orientation", "portrait"), new XAttribute(this._xlink + "type", "simple"));
                    tocAbst.Add(tocgraph);
                    foreach (XElement toc in this._doc.Descendants("p").Where(x => x.Value != null && x.Value.Any() && x.HasAttributes && Regex.IsMatch(x.Value, Findele, RegexOptions.IgnoreCase)).ToList())
                    {
                        if (E2 != null)
                        {
                            E2.Add(new XElement("x", toc.Value));
                        }
                        toc.Remove();
                        XElement abs = this._doc.XPathSelectElement("//abstract");
                        XElement tocabs = this._doc.XPathSelectElement("//abstract[@abstract-type='toc-graphic']");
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
                        XElement tocabs = this._doc.XPathSelectElement("//abstract[@abstract-type='toc-graphic']");
                        if (E2 != null)
                        {
                            E2.Add(new XElement("x", sec.Value));
                        }
                        sec.Remove();
                        XElement abs = this._doc.XPathSelectElement("//abstract");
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
                        XElement tocabs = this._doc.XPathSelectElement("//abstract[@abstract-type='toc-graphic']");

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
                            if (text.Value.Length > 1)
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
                        targetMrow.AddBeforeSelf(targetMrow.Nodes());
                        targetMrow.Remove();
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

                #region Spirit #:56920
                this.SwapIfOnlyChild("sub[not(@arrange='stack')]", "bold");
                this.SwapIfOnlyChild("sup[not(@arrange='stack')]", "bold");
                this.ElementMerge("//bold");
                #endregion

                this.ElementRename("//mml:mi[text()='%']", new XElement(this._mml + "mo"));
                this.ElementRename("//mml:mi[text()='\u2329' or text()='\u232A']", new XElement(this._mml + "mo"));

                //this.ElementCoverBelow("//xref[@ref-type='bibr']", new XElement("sup"));

                this.ElementCoverBelow("//contrib//xref", new XElement("sup"));
                //this.ElementCoverAbove("//xref[@ref-type='bibr']", new XElement("named-content", new XAttribute("content-type", "bibref-group")));
                //this.ElementMerge("//named-content", regexTextConnectors: @"^([\-\u2013]|[,;][\s]*|[\s]+|\s*&\s*)$");
                this.ElementMerge("//person-group", regexTextConnectors: @"^([\-\u2013]|[,;][\s]*|[\s]+|\s*&\s*)$");

                this.FrontiersBasedOnAuthorRoleFromMeta();

                //this.JATS14SetORCIdFromMeta(true);

                this.ElementRename("//institution_id", new XElement("institution-id", new XAttribute("specific-use", "source:pplus")), true);
                this.AttributeRename("//institution-id[@institution_id_type]", "institution_id_type", "institution-id-type");
                this.OrderAttribute("//institution-id", new List<XName> { "institution_id_type", "specific-use" });
                this.AttributeRemove("//country[@country]", "country");
                this.ElementRename("//license-p", new XElement("p"), true);
                foreach (XElement licens in this._doc.XPathSelectElements("//license").ToList())
                {
                    XElement licenseRef = licens.Descendants(_ali + "license_ref").FirstOrDefault();
                    if (licenseRef != null && !string.IsNullOrEmpty(licenseRef.Value))
                    {
                        licens.Add(new XAttribute(_xlink + "href", licenseRef.Value));
                        licenseRef.Remove();
                    }
                }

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

                //foreach (XElement xEle in this._doc.XPathSelectElements("//bibref-group").ToList())
                //{
                //    xEle.AddAfterSelf(xEle.Nodes());
                //    xEle.Remove();
                //}

                //foreach (XElement xEle in this._doc.XPathSelectElements("//named-content").Where(x => x.Elements().Count() == 1).ToList())
                //{
                //    xEle.AddAfterSelf(xEle.Nodes());
                //    xEle.Remove();
                //}

                //foreach (XElement xEle in this._doc.XPathSelectElements("//named-content").Where(x => x.Value.Any() && x.Value != null && !string.IsNullOrEmpty(x.Value) && Regex.IsMatch(x.Value, @"(\-|\u2013|\,|\;|\&)")).ToList())
                //{
                //    var nodesToProcess = xEle.Nodes().Reverse().OfType<XText>().Where(n => Regex.IsMatch(n.Value, @"(\-|\u2013|\,|\;|\&)")).ToList();
                //    foreach (XText textNode in nodesToProcess)
                //    {
                //        XElement newSupElement = new XElement("sup", textNode.Value);
                //        textNode.AddBeforeSelf(newSupElement);
                //        textNode.Remove();
                //    }
                //}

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
                        if (labelcorr == null && multcorr.Descendants("label").Any())
                        {
                            labelcorr = multcorr.Descendants("label").FirstOrDefault();
                            multcorr.Descendants("label").FirstOrDefault().Remove();
                        }
                        RunCorAutCorParCount++;
                        if (RunCorAutCorParCount > 1 && Regex.IsMatch(emailcorr.ToString(), @"\<email\>"))
                        {
                            corrcount++;
                            NewCorr = new XElement("corresp", new XAttribute("id", "cor" + corrcount));
                        }
                        NewCorr.Add(emailcorr.Nodes());
                        if (labelcorr != null)
                        {
                            NewCorr.AddFirst(labelcorr);
                        }
                        if (RunCorAutCorParCount == 1)
                        {
                            multcorr.AddBeforeSelf(NewCorr);
                        }
                        else if (RunCorAutCorParCount > 1 && Regex.IsMatch(emailcorr.ToString(), @"\<email\>"))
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

                if (this._doc.XPathSelectElements("//aff").ToList().Count() == 1 && this._doc.XPathSelectElements("//aff/label").ToList().Count() == 0)
                {
                    if (this._doc.XPathSelectElements("//contrib/xref").ToList().Count() == 0 || this._doc.XPathSelectElements("//contrib").ToList().Count() > this._doc.XPathSelectElements("//contrib/xref").ToList().Count())
                    {
                        if (this._doc.XPathSelectElements("//contrib").Where(x => x.Attributes("xref").Any() && x.Attribute("xref") != null && !string.IsNullOrEmpty(x.Attribute("xref").Value) && Regex.IsMatch(x.Attribute("xref").Value, @"\d")).ToList().Count() == 0)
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
                        if (this._client.ToUpper() == "JATS14")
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


                    var DumPatterfigxb = @"((Tab|Fig|Sch|Eq(n)?|Text|Chap)(\.)?(le|ure|eme|uation|ter)?(s)?(\s*)(\.)?(\s*)((?!(0))(\d+)(\<b\>)([a-z])?(\<\/b\>)))(((\s*)(-|,|\;|\u2013|\u002D|(,)?(\s*)and)?(\s*)((\<b\>)?(?!(0))(?!(\d+.\d+))\d+(\<\/b\>)?(\<b\>)?([a-z])?(\<\/b\>)?(\<b\>)?)(\,|\.|\;|\:)?(\<\/b\>)?)*(\<\/b\>|\b))";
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
                                        if (Regex.IsMatch(firval, "Fig", RegexOptions.IgnoreCase))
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

                if (Erratumarticle != null && permisstag != null)
                {
                    XElement RelatArt = new XElement("related-article");
                    RelatArt.Add(new XAttribute("related-article-type", "corrected-article"), new XAttribute("ext-link-type", "doi"));
                    if (Erratumarticle.Descendants("uri").Any())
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

                this.ExcludeText("//xref", new Regex(@"^((\s*)(see|(\(|\[))(\s*))", RegexOptions.IgnoreCase), false);

                AttributeRemove("//node()[@aid]", "aid");
                AttributeRemove("//node()[@class]", "class");
                AttributeRemove("//node()[@valign]", "valign");
                ElementRename("//p[@class='Unknown']", new XElement("Unknown"));
                ElementClean("//entry/p", false);
                ElementClean("//entry//color", false);
                ElementClean("//entry//font", false);
                ElementClean("//entry//shading", false);
                ElementClean("//bookmark", false);
                ElementClean("//bookmark-end", false);
                ElementClean("//bookmark-start", false);
                this.CleanElementIfOnlyChild("//p/bold");
                this.CleanElementIfOnlyChild("//title/bold");
                this.CleanElementIfOnlyChild("//caption/p/bold");
                this.CleanEmptyElement("//namename");
                ElementRename("//b", new XElement("bold"));
                ElementRename("//i", new XElement("italic"));
                ElementRename("//table-wrap/caption/p", new XElement("title"));
                ElementRename("//boxed-text/caption/p", new XElement("title"));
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
                //AttributeRemove("//pub-date[@publication-format]", "publication-format");
                //AttributeRemove("//pub-date[@iso-8601-date]", "iso-8601-date");
                //ElementRename("//license-p", new XElement("p"));
                //ElementRename("//ali:license_ref", new XElement("p"));

                do//karups
                {
                    int xcount = 0;
                    xcount += this.CleanElementIfOnlyChild("//thead//entry//bold");
                    if (xcount == 0) break;
                }
                while (true);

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
                bool bOrderElementinRef = true;
                if (bOrderElementinRef)
                { this.OrderElement("//element-citation", new List<XName> { "label", "name", "etal", "article-title", "source", "year", "volume", "issue", "fpage", "lpage", "elocation-id", "uri", "note", "doi", "pub-id", "issn" }); } //124526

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
                    XElement xspanTag = CommentTag2SpanTag("Please check the unknownChar text below and replace it with the relevant content.");
                    //unknownChar.AddFirst(new XComment(this.GetOuterXML(spanTag)));
                    unknownChar.AddAfterSelf(new XComment(this.GetOuterXML(xspanTag)));
                    //unknownChar.Remove();
                }

                this.SequentialIDForTableFootnote();

                XmlNamespaceManager nsm = new XmlNamespaceManager(new NameTable());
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

                //foreach (XElement Specxref in this._doc.XPathSelectElements("//xref[@specific-use]").ToList())
                //{
                //    if (Specxref != null)
                //    {
                //        Specxref.Descendants("sup").Remove();
                //    }
                //}

                foreach (XElement namexref in this._doc.XPathSelectElements("//notes[@notes-type='Author_notes']").ToList())
                {
                    XElement Anote = this._doc.XPathSelectElements("//author-notes").FirstOrDefault();
                    if (Anote != null)
                    {
                        XElement Fnnote = new XElement("fn", new XAttribute("fn-type", "equal"));
                        Fnnote.Add(namexref.Nodes());
                        Anote.Add(Fnnote);
                        namexref.Remove();
                    }
                }



                foreach (XElement namexref in this._doc.XPathSelectElements("//notes//uri").Where(x => x.Value.Any() && x.Value != null && !string.IsNullOrEmpty(x.Value) && Regex.IsMatch(x.Value, @"https\:\/\/pubs\.acs\.org\/doi")).ToList())
                {
                    XElement DumArtDoi = this._doc.XPathSelectElements("//article-meta/article-id").FirstOrDefault();
                    if (DumArtDoi != null)
                    {
                        namexref.Value = namexref.Value.Replace("doi", DumArtDoi.Value);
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
                        else if (reflab.Parent.Parent.Name == "disp-formula")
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

                foreach (XElement si in this._doc.XPathSelectElements("//tempfigxref|//temptabxref").Where(x => x != null && x.Value != null && !string.IsNullOrEmpty(x.Value) && Regex.IsMatch(x.Value, @"\d+")).ToList())
                {
                    string floatvar = string.Empty;
                    int maxval = 0;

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

                foreach (XElement reflab in this._doc.XPathSelectElements("//tempfigxref//bold|//temptabxref//bold").Where(x => x.Value.Any() && x.Value != null && string.IsNullOrEmpty(x.Value) && Regex.IsMatch(x.ToString(), @"\<bold\>\<xref", RegexOptions.IgnoreCase)).ToList())
                {
                    if (reflab != null)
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

                foreach (XElement reflab in this._doc.XPathSelectElements("//sec[@id]").Where(x => x.Attribute("id").Value.Any() && x.Attribute("id").Value != null && !string.IsNullOrEmpty(x.Attribute("id").Value) && !Regex.IsMatch(x.Attribute("id").Value, @"\.", RegexOptions.IgnoreCase)).ToList())
                {
                    string TitleName = @"\b(EXPERIMENT(AL)?|METHOD|MATERIAL)(S)?\b";
                    if (reflab != null && reflab.Descendants("title").FirstOrDefault() != null && !reflab.Attributes("sec-type").Any())
                    {
                        if (Regex.IsMatch(reflab.Descendants("title").FirstOrDefault()?.Value.ToString(), @"EXPERIMENT(AL)?(S)?", RegexOptions.IgnoreCase))
                        {
                            reflab.Add(new XAttribute("sec-type", "experiments"));
                        }
                        else if (Regex.IsMatch(reflab.Descendants("title").FirstOrDefault()?.Value.ToString(), @"MATERIAL(S)?(\s*)AND(\s*)METHOD(S)?", RegexOptions.IgnoreCase))
                        {
                            reflab.Add(new XAttribute("sec-type", "methods|materials"));
                        }
                        else if (Regex.IsMatch(reflab.Descendants("title").FirstOrDefault()?.Value.ToString(), @"METHOD(S)?", RegexOptions.IgnoreCase))
                        {
                            reflab.Add(new XAttribute("sec-type", "methods"));
                        }
                        else if (Regex.IsMatch(reflab.Descendants("title").FirstOrDefault()?.Value.ToString(), @"MATERIAL(S)?", RegexOptions.IgnoreCase))
                        {
                            reflab.Add(new XAttribute("sec-type", "materials"));
                        }
                    }
                }

                foreach (XElement reflab in this._doc.XPathSelectElements("//bold").Where(x => x.Value.Any() && x.Value != null && !string.IsNullOrEmpty(x.Value) && Regex.IsMatch(x.ToString(), @"\<bold\>(\s*)\<xref", RegexOptions.IgnoreCase)).ToList())
                {
                    if (reflab != null)
                    {
                        if (reflab.Descendants("xref").Count() == 1)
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
                if (notexi != null && this._doc.XPathSelectElements("//notes[@notes-type='si']//p").Where(x => x.Value.Any() && x.Value != null && !string.IsNullOrEmpty(x.Value) && Regex.IsMatch(x.Value, @"^(\s*)(\(|\[)?(\s*)(The)?(\s*)(Supporting|Supplemental)(\s*)(material|Information)(s)?(\s*)(is)?(\s*)(available|include|provides)(\s*)(\(|\[)?(SI)?(\)|\])?", RegexOptions.IgnoreCase)).Count() == 0)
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
                ElementClean("//tempfigxref", false);
                this.CleanElementIfOnlyChild("//sec/title/ac");

                this.ElementRename("//scheme/caption/p", new XElement("title"));
                this.ElementRename("//chart/caption/p", new XElement("title"));


                this.ElementRename("//scheme", new XElement("fig"), true);
                this.ElementRename("//chart", new XElement("fig"), true);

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
                    if (BoxGrap.Attributes("Type").Any())
                    {
                        BoxGrap.Attribute("Type").Remove();
                    }
                    if (BoxGrap.Attributes("position").Any())
                    {
                        BoxGrap.Attribute("position").Remove();
                    }
                    //if (BoxGrap.Attributes(this._xlink + "href").Any())
                    //{
                    //    DispICount++;
                    //    BoxGrap.Attribute(this._xlink + "href").Value = BoxGrap.Attribute(this._xlink + "href").Value.Replace("_0000.", "_u" + string.Format("{000:000}", DispICount) + ".");
                    //}
                }
                foreach (XElement floatcoll in this._doc.XPathSelectElements("//floats-group/fig|//floats-group/table-wrap").Reverse().ToList())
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

                foreach (XElement xsinote in this._doc.XPathSelectElements("//notes//glossary").ToList())
                {
                    xsinote.Parent.AddAfterSelf(xsinote);
                    xsinote.Remove();
                }

                //foreach (XElement xjmetagroup in this._doc.XPathSelectElements("//journal-title-group").ToList())
                //{
                //    xjmetagroup.AddAfterSelf(xjmetagroup.Nodes());
                //    xjmetagroup.Remove();
                //}

                this.CleanEmptyElement("//floats-group");
                this.ElementClean("//sup/sup", false);
                this.ElementClean("//p/p", false);

                if (this._doc.XPathSelectElements("//notes[@notes-type='author-contributions']/p").ToList().Count() > 1)
                {
                    XElement newP = new XElement("p");
                    foreach (XElement xnotautcont in this._doc.XPathSelectElements("//notes[@notes-type='author-contributions']/p").ToList())
                    {
                        newP.Add(xnotautcont.Nodes());
                        newP.Add(new XText(" "));
                        xnotautcont.Remove();
                    }
                    this._doc.XPathSelectElement("//notes[@notes-type='author-contributions']").Add(newP);
                }

                //karups

                //string app = this._pathInfo.BatExternalApps(true || false, false);
                //using (Spice3G.Miscellaneous.ShellWait sw = new Spice3G.Miscellaneous.ShellWait(app, null, false))
                //{
                //    sw.Start(string.Format(@" ""{0}"" ""{1}"" ""{2}"" ""{3}"" ""{4}"" ", docInfo.MetaName, "ALL", this._dtd, docInfo.ComponentType, docInfo.Alias), this._pathInfo.GetSpiceVariables());                
                //}

                bool bMiniReviewAlert = true;
                //string sMiniReviewAlert = "";//this._pathInfo.ClientPreferences.GetValue("XML_MiniReviewAlert", bMiniReviewAlert.ToString());
                //bool.TryParse(sMiniReviewAlert, out bMiniReviewAlert);
                if (bMiniReviewAlert)
                {
                    List<XElement> xList = this._doc.XPathSelectElements("//author-notes//fn/p[text()[contains(translate(., 'ABCDEFGHIJKLMNOPQRSTUVWXYZ', 'abcdefghijklmnopqrstuvwxyz'),'reviewed by:')]]", this._nsm).ToList();
                    if (xList.Count > 1)
                    {
                        if (aMeta != null)
                        {
                            XElement xRev = aMeta.XPathSelectElement("//article-categories//subj-group[@subj-group-type='article-type']//subject[text()='Mini Review']");
                            if (xRev != null)
                            {
                                throw new Exception("Warning: More than one reviewer tag in header part. Please check!");
                            }
                        }
                    }
                }
                this.OrderElement("//contrib", new List<XName> { "contrib-id", "anonymous", "collab", "collab-alternatives", "name", "name-alternatives", "degrees", "address", "aff", "aff-alternatives", "author-comment", "bio", "email", "ext-link", "on-behalf-of", "xref", "uri", "role", "url" });
                fneditedby(aMeta);

                bool bPresentAddressAttr = true;
                //string sPresentAddressAttr = "";// this._pathInfo.ClientPreferences.GetValue("XML_PresentAddressAttr", bPresentAddressAttr.ToString());
                //bool.TryParse(sPresentAddressAttr, out bPresentAddressAttr);
                if (bPresentAddressAttr)
                {
                    foreach (XElement xFn in this._doc.XPathSelectElements("//author-notes//fn[not(@fn-type)]//p", this._nsm).ToList())
                    {
                        if (Regex.IsMatch(xFn.Value, "((Present|Current) address(es)?)(:)?", RegexOptions.IgnoreCase))
                        {
                            xFn.Parent.Add(new XAttribute("fn-type", "present-address"));
                        }
                    }
                }

                bool bDeceasedAttr = true;
                //string sDeceasedAttr = ""; //this._pathInfo.ClientPreferences.GetValue("XML_DeceasedAttr", bDeceasedAttr.ToString());
                //bool.TryParse(sPresentAddressAttr, out bDeceasedAttr);
                if (bDeceasedAttr && bFrontierJatsDTD)
                {
                    foreach (XElement xFn in this._doc.XPathSelectElements("//author-notes//fn[not(@fn-type)]//p", this._nsm).ToList())
                    {
                        if (Regex.IsMatch(xFn.Value, "(Deceased?)(:)?", RegexOptions.IgnoreCase))
                        {
                            xFn.Parent.Add(new XAttribute("fn-type", "deceased"));
                        }
                    }
                }

                bool bAuthorContrText = false;
                //string sAuthorContrText = "";// this._pathInfo.ClientPreferences.GetValue("XML_AuthorContrText", bAuthorContrText.ToString());
                //bool.TryParse(sAuthorContrText, out bAuthorContrText);
                if (bAuthorContrText)
                {
                    if (!bFrontierJatsDTD)
                    {
                        foreach (XElement Xele in this._doc.XPathSelectElements("//contrib-group//contrib[@contrib-type='author']//role"))
                        {
                            Xele.Value = "";
                            if (Xele.Attribute("vocab-term-identifier") != null)
                                Xele.Add(new XAttribute("content-type", Xele.Attribute("vocab-term-identifier").Value.ToLower()));
                        }
                        this.AttributeRemove("//contrib-group//contrib[@contrib-type='author']//role[@vocab]", "vocab");
                        this.AttributeRemove("//contrib-group//contrib[@contrib-type='author']//role[@vocab-term-identifier]", "vocab-term-identifier");
                        this.AttributeRemove("//contrib-group//contrib[@contrib-type='author']//role[@vocab-term]", "vocab-term");
                        this.AttributeRemove("//contrib-group//contrib[@contrib-type='author']//role[@vocab-identifier]", "vocab-identifier");
                    }
                }

                //Jai commented below
                string sRelatedArticlebasedonArticletype = "";// this._pathInfo.ClientPreferences.GetValue("XML_InsRelatedArticleBasedonArticleCategory", string.Empty);//233536 
                //if (!string.IsNullOrEmpty(sRelatedArticlebasedonArticletype))
                //{
                //    try
                //    {
                //        XDocument originalDoc = null;
                //        XElement xRmeta = aMeta.XPathSelectElement("//related-article[@related-article-type]");
                //        if (xRmeta != null && xRmeta.Attribute(this._xlink + "href") != null)
                //        {
                //            string sDOI = xRmeta.Attribute(this._xlink + "href").Value;
                //            if (!string.IsNullOrEmpty(sDOI))
                //            {
                //                string[] s = sDOI.Split('/');
                //                if (s.Count() > 1)
                //                {
                //                    sDOI = s[1];
                //                }
                //            }
                //            sDOI = sDOI.Replace(".", "-") + ".xml";
                //            sDOI = Path.Combine(Path.GetDirectoryName(this._pathInfo.DocName), string.Format("OriginalArticle_{0}", sDOI));
                //            if (File.Exists(sDOI))
                //            {
                //                originalDoc = XDocument.Load(sDOI, LoadOptions.None);
                //            }
                //        }
                //        JArray ja = JArray.Parse(sRelatedArticlebasedonArticletype);
                //        foreach (JToken jt in ja)
                //        {
                //            string artcat = string.Empty;
                //            string note = string.Empty;
                //            JArray ja1 = jt as JArray;
                //            if (ja1 != null)
                //            {
                //                artcat = ja1[0].ToString();
                //                note = ja1[1].ToString();
                //            }
                //            if (!string.IsNullOrEmpty(artcat) && originalDoc != null && !string.IsNullOrEmpty(note) && !Regex.IsMatch(artcat, "Editorial", RegexOptions.IgnoreCase))
                //            {
                //                if (aMeta != null)
                //                {
                //                    XElement xRev = aMeta.XPathSelectElement("//article-categories//subj-group[@subj-group-type='article-type']//subject");
                //                    if (xRev != null && Regex.IsMatch(artcat, xRev.Value))
                //                    {
                //                        BibliographyStyling Bs = new BibliographyStyling(ref this._doc);//428963
                //                        string BibliographyStyles = this._pathInfo.ClientPreferences.GetValue("BibliographyStyle");
                //                        XElement xArticleMeta = originalDoc.XPathSelectElement("//front//article-meta//permissions");
                //                        XElement xRDocPage = this._doc.XPathSelectElement("//front//related-article//first-page");
                //                        string rFirstpage = string.Empty;
                //                        string ryear = string.Empty;
                //                        string rdoi = string.Empty;
                //                        XElement xVol = originalDoc.XPathSelectElement("//volume");
                //                        XElement xJmeta = originalDoc.XPathSelectElement("//journal-id[@journal-id-type='publisher-id']");
                //                        //XElement xRev = aMeta.XPathSelectElement("//article-categories//subj-group[@subj-group-type='article-type']//subject");
                //                        XElement xdoi = originalDoc.XPathSelectElement("//article-id[@pub-id-type='doi']");
                //                        if (xdoi != null)
                //                        {
                //                            List<string> lstdoival = xdoi.Value.Split('.').ToList();
                //                            rFirstpage = lstdoival[lstdoival.Count - 1];
                //                            ryear = lstdoival[lstdoival.Count - 2];
                //                            rdoi = xdoi.Value;
                //                        }
                //                        // XElement xRDoc = this._doc.XPathSelectElement("//body//related-article");
                //                        XElement xRDoc = new XElement("citationself");
                //                        List<XElement> xname = originalDoc.XPathSelectElements("//contrib-group//contrib[@contrib-type='author']/name|//contrib-group//contrib[@contrib-type='author']/collab").ToList();
                //                        //if (xRev != null && Regex.IsMatch(artcat, xRev.Value))
                //                        //{//related-article id="RA1" related-article-type="commentary-article" xlink:href="https://www.frontiersin.org/research-topics/36183/engineering-microalgal-chassis-cells" ext-link-type="uri">Editorial on the Research Topic <article-title>Engineering microalgal chassis cells</article-title></related-article>
                //                        XElement xa = this._doc.XPathSelectElement("//title-group/article-title");
                //                        string st = xa.Value;
                //                        st = Regex.Replace(xa.Value, string.Format(@"^{0}\s?:?\s?", xRev.Value), string.Empty, RegexOptions.IgnoreCase);
                //                        if (Regex.IsMatch(xRev.Value, "Correction", RegexOptions.IgnoreCase))
                //                        {
                //                            st = Regex.Replace(xa.Value, string.Format(@"^{0}\s?:?\s?", "Corrigendum"), string.Empty, RegexOptions.IgnoreCase);
                //                        }
                //                        //}
                //                        xRDoc.Add(new XElement("article-title", st));
                //                        xRDoc.Add(xname);
                //                        xRDoc.Add(new XElement("year", ryear));
                //                        xRDoc.Add(new XElement("journal-title", xJmeta.Value));
                //                        xRDoc.Add(new XElement("volume", xVol.Value));
                //                        xRDoc.Add(new XElement("first-page", rFirstpage));
                //                        xRDoc.Add(new XElement("doi", rdoi));
                //                        XElement xP = this._doc.XPathSelectElement("//front//article-meta//permissions");
                //                        xP.AddAfterSelf(xRDoc);
                //                        ElementRename("//citationself//name", new XElement("author"));
                //                        ElementCoverAbove("//citationself", new XElement("selfCitationGroup"));
                //                        Bs._relatedArticleRetainAllauthors = true;
                //                        Bs.StyleIt("//selfCitationGroup/citationself", this._pathInfo.BibliographyStyleFile(BibliographyStyles), ref this._pathInfo);
                //                        Bs._relatedArticleRetainAllauthors = false;
                //                        this.ElementRename("//selfCitationGroup/citationself", new XElement("related-article"));
                //                        this.ElementClean("//selfCitationGroup", false);
                //                        XElement xRA = this._doc.XPathSelectElement("//front//related-article");
                //                        xRA.Add(new XAttribute("id", "RA1"));
                //                        XNode ln = xRA.LastNode;
                //                        if (ln != null && ln.NodeType == XmlNodeType.Text)
                //                        {
                //                            XText txt = ln as XText;
                //                            if (Regex.IsMatch(txt.Value, @"^\,$")) { txt.Remove(); }
                //                        }
                //                        xRA.Add(new XAttribute("related-article-type", xRmeta.Attribute("related-article-type").Value));
                //                        if (xJmeta != null)
                //                        {
                //                            xRA.Add(new XAttribute("journal-id", xJmeta.Value));
                //                        }
                //                        xRA.Add(new XAttribute("journal-id-type", "nlm-ta"));
                //                        if (xVol != null)
                //                        {
                //                            xRA.Add(new XAttribute("vol", xVol.Value));
                //                        }
                //                        xRA.Add(new XAttribute("page", rFirstpage));
                //                        if (xRmeta.Attribute(this._xlink + "href") != null)
                //                        {
                //                            xRA.Add(new XAttribute(this._xlink + "href", xRmeta.Attribute(this._xlink + "href").Value));
                //                        }
                //                        if (xRmeta.Attribute("ext-link-type") != null)
                //                        {
                //                            xRA.Add(new XAttribute("ext-link-type", xRmeta.Attribute("ext-link-type").Value));
                //                        }
                //                        this.ElementRename("//related-article/emp[@style='italic']", new XElement("italic"), false);
                //                        XElement xvolume = this._doc.XPathSelectElement("//front//related-article/volume");
                //                        XElement xRDocatrtitle = this._doc.XPathSelectElement("//front//related-article/article-title");
                //                        this.ElementClean("//related-article//author", false);
                //                        XElement xRAcollab = this._doc.XPathSelectElement("//related-article//collab");
                //                        if (xRAcollab != null && !Regex.IsMatch(xRAcollab.Value, @"(\.)$", RegexOptions.IgnoreCase))//260364
                //                        {
                //                            xRAcollab.AddAfterSelf(".");
                //                        }
                //                        this.ElementClean("//related-article//collab", false);
                //                        this.ElementClean("//related-article//etal", false);
                //                        this.ElementClean("//related-article//surname", false);
                //                        this.ElementClean("//related-article//given-names", false);
                //                        XNode nod = xvolume.NextNode;
                //                        if (nod != null && nod.NodeType == XmlNodeType.Text)
                //                        {
                //                            XText txt = nod as XText;
                //                            txt.Value = ":";
                //                        }
                //                        XNode noda = xRDocatrtitle.NextNode;
                //                        if (nod != null && noda.NodeType == XmlNodeType.Text)
                //                        {
                //                            XText txt = noda as XText;
                //                            txt.Remove();
                //                        }
                //                        xRA.AddFirst(new XText(" by "));
                //                        xRA.AddFirst(xRDocatrtitle);
                //                        xRA.AddFirst(new XText(note));
                //                        xRDocatrtitle.Remove();
                //                        this.AttributeRemove("//related-article//article-title[@id]", "id");
                //                        this.AttributeRemove("//related-article//journal-title[@id]", "id");
                //                        this.AttributeRemove("//related-article//doi[@id]", "id");
                //                        this.AttributeRemove("//related-article//first-page[@id]", "id");
                //                        this.AttributeRemove("//related-article//volume[@id]", "id");
                //                        this.ElementClean("//related-article//first-page");
                //                        this.ElementClean("//related-article//volume");
                //                        this.ElementClean("//related-article//year");
                //                        this.ElementClean("//related-article//journal-title");
                //                        this.ElementRename("//related-article//doi", new XElement("object-id"));
                //                        this.ElementClean("//p[child::related-article]");
                //                        break;
                //                    }

                //                }
                //            }
                //            else if (!string.IsNullOrEmpty(artcat) && !string.IsNullOrEmpty(note) && Regex.IsMatch(artcat, "Editorial", RegexOptions.IgnoreCase))
                //            {
                //                XElement xRev = aMeta.XPathSelectElement("//article-categories//subj-group[@subj-group-type='article-type']//subject");
                //                if (xRev != null && Regex.IsMatch(artcat, xRev.Value))
                //                {//related-article id="RA1" related-article-type="commentary-article" xlink:href="https://www.frontiersin.org/research-topics/36183/engineering-microalgal-chassis-cells" ext-link-type="uri">Editorial on the Research Topic <article-title>Engineering microalgal chassis cells</article-title></related-article>
                //                    XElement x3 = new XElement("related-article", new XAttribute("id", "RA1"), new XAttribute("related-article-type", "commentary-article"));

                //                    XElement xl = aMeta.XPathSelectElement("//article-categories//series-text//named-content");
                //                    XElement xa = this._doc.XPathSelectElement("//title-group/article-title");
                //                    XElement xP = this._doc.XPathSelectElement("//front//article-meta//permissions");

                //                    if (xl != null && xl.Attribute(this._xlink + "href") != null && xa != null)
                //                    {
                //                        string str = xl.Attribute(this._xlink + "href").Value;
                //                        string st = xa.Value;
                //                        if (!string.IsNullOrEmpty(str) && !string.IsNullOrEmpty(st))
                //                        {
                //                            st = Regex.Replace(xa.Value, string.Format(@"^{0}\s?:?\s?", xRev.Value), string.Empty);
                //                            // st = st.ToLower().Replace(" ", "-");
                //                            //st = xa.Value;
                //                            str = Regex.Replace(str, "researchtopic", "research-topics");
                //                            str = Regex.Replace(str, "topicss", "topics");
                //                            str = string.Format("{0}/{1}", str, st.ToLower().Replace(" ", "-"));
                //                            x3.Add(new XAttribute(this._xlink + "href", str));
                //                        }
                //                        x3.Add(new XAttribute("ext-link-type", "uri"));
                //                        x3.Add(new XText(note));
                //                        x3.Add(new XElement("article-title", st));
                //                        if (xP != null)
                //                        {
                //                            xP.AddAfterSelf(x3);
                //                        }
                //                    }
                //                }
                //            }
                //        }
                //    }
                //    catch (Exception ex) { }
                //}

                bool bRelatedArticleupdate = true;
                //string sRelatedArticleupdate = "";// this._pathInfo.ClientPreferences.GetValue("XML_RelatedArticleupdate", bRelatedArticleupdate.ToString());
                //bool.TryParse(sRelatedArticleupdate, out bRelatedArticleupdate);
                if (bRelatedArticleupdate)
                {
                    //if (File.Exists(this._docInfo.MetaName))
                    //{
                    //XDocument aMeta = XDocument.Load(this._docInfo.MetaName, LoadOptions.None);
                    if (aMeta != null)
                    {
                        XElement xRmeta = aMeta.XPathSelectElement("//related-article[@related-article-type]");
                        XElement xVol = aMeta.XPathSelectElement("//volume");
                        XElement xJmeta = aMeta.XPathSelectElement("//journal-id[@journal-id-type='publisher-id']");
                        XElement xRDoc = this._doc.XPathSelectElement("//body//related-article");
                        XElement xRDocPage = this._doc.XPathSelectElement("//body//related-article//first-page");
                        XElement xArticleMeta = this._doc.XPathSelectElement("//front//article-meta//permissions");
                        if (xRmeta != null && xRDoc != null && xArticleMeta != null)
                        {
                            this.AttributeRemove("//related-article[@id]", "id");
                            xRDoc.Add(new XAttribute("id", "RA1"));
                            xRDoc.Add(new XAttribute("related-article-type", xRmeta.Attribute("related-article-type").Value));
                            if (xJmeta != null)
                            {
                                xRDoc.Add(new XAttribute("journal-id", xJmeta.Value));
                            }
                            xRDoc.Add(new XAttribute("journal-id-type", "nlm-ta"));
                            if (!bFrontierJatsDTD)
                            {
                                if (xVol != null)
                                {
                                    xRDoc.Add(new XAttribute("vol", xVol.Value));
                                }
                                if (xRDocPage != null) xRDoc.Add(new XAttribute("page", xRDocPage.Value));
                            }
                            if (xRmeta.Attribute(this._xlink + "href") != null)
                            {
                                xRDoc.Add(new XAttribute(this._xlink + "href", xRmeta.Attribute(this._xlink + "href").Value));
                            }
                            if (xRmeta.Attribute("ext-link-type") != null)
                            {
                                xRDoc.Add(new XAttribute("ext-link-type", xRmeta.Attribute("ext-link-type").Value));
                            }
                            this.AttributeRemove("//related-article//article-title[@id]", "id");
                            this.AttributeRemove("//related-article//journal-title[@id]", "id");
                            this.AttributeRemove("//related-article//doi[@id]", "id");
                            this.AttributeRemove("//related-article//first-page[@id]", "id");
                            this.AttributeRemove("//related-article//volume[@id]", "id");
                            this.ElementClean("//related-article//first-page");
                            this.ElementClean("//related-article//volume");
                            this.ElementClean("//related-article//year");
                            this.ElementClean("//related-article//journal-title");
                            this.ElementRename("//related-article//doi", new XElement("object-id"));
                            this.ElementClean("//p[child::related-article]");
                            xArticleMeta.AddAfterSelf(xRDoc);
                            this.ElementClean("//body//related-article", true);
                        }
                    }
                    // }
                }

                bool bInlineFiginTable = true;//204229
                //string sInlineFiginTable = "";// this._pathInfo.ClientPreferences.GetValue("XML_InlineFiginTable", bInlineFiginTable.ToString());
                //bool.TryParse(sInlineFiginTable, out bInlineFiginTable);
                if (bInlineFiginTable)
                {
                    if (bFrontierJatsDTD)
                    {
                        foreach (XElement xEle in this._doc.XPathSelectElements("//table[not(child::tbody)]/graphic", this._nsm))
                        {
                            xEle.Parent.Add(new XElement("tbody", new XElement("tr", new XElement("td", new XAttribute("align", "left"), new XAttribute("valign", "top"), xEle))));
                            xEle.Remove();
                        }
                    }
                    foreach (XElement xEle in this._doc.XPathSelectElements("//table[not(child::tbody)]/inline-graphic", this._nsm))
                    {
                        xEle.Parent.Add(new XElement("tbody", new XElement("tr", new XElement("td", new XAttribute("align", "left"), new XAttribute("valign", "top"), xEle))));
                        xEle.Remove();
                    }
                }

                bool bCustomMetaupdate = true;
                //string sCustomMetaupdate = "";// this._pathInfo.ClientPreferences.GetValue("XML_CustomMetaupdate", bCustomMetaupdate.ToString());
                //bool.TryParse(sCustomMetaupdate, out bCustomMetaupdate);
                if (bCustomMetaupdate)
                {
                    //if (File.Exists(this._docInfo.MetaName))
                    //{
                    //    XDocument aMeta = XDocument.Load(this._docInfo.MetaName, LoadOptions.None);
                    if (aMeta != null)
                    {
                        XElement xSubtit = aMeta.XPathSelectElement("//front//journal-title-group//journal-subtitle");
                        XElement xDocmeta = this._doc.XPathSelectElement("//article-meta");
                        if (xSubtit != null && xDocmeta != null)
                        {
                            if (!bFrontierJatsDTD)
                            {
                                XElement Xele = new XElement("custom-meta-wrap", new XElement("custom-meta", new XElement("meta-name", "section-at-acceptance"), new XElement("meta-value", xSubtit.Value)));
                                xDocmeta.Add(Xele);
                            }
                            else
                            {

                                XElement Xele = new XElement("custom-meta-group", new XElement("custom-meta", new XElement("meta-name", "section-at-acceptance"), new XElement("meta-value", xSubtit.Value)));
                                xDocmeta.Add(Xele);
                            }

                            //this._msg.AddParagraph("Info: Custom-Meta reflected in XML..."); //Jai
                        }
                    }
                    // }
                }

                bool bCOIFundingMetaupdate = false;//163770
                //string sCOIFundingMetaupdate = "";// this._pathInfo.ClientPreferences.GetValue("XML_COIFundingMetaupdate", bCOIFundingMetaupdate.ToString());
                //bool.TryParse(sCOIFundingMetaupdate, out bCOIFundingMetaupdate);
                if (bCOIFundingMetaupdate)
                {
                    //if (File.Exists(this._docInfo.MetaName))
                    //{
                    //    XDocument aMeta = XDocument.Load(this._docInfo.MetaName, LoadOptions.None);
                    if (aMeta != null)
                    {
                        XElement xESMconf = aMeta.XPathSelectElement("//author-notes//fn[@fn-type='EBMconflict']/p|//author-notes//fn[@fn-type='conflict']/p");
                        XElement xCOI = this._doc.XPathSelectElement("//sec[@sec-type='COI-statement']");
                        if (xESMconf != null && xCOI != null)
                        {
                            if (Regex.IsMatch(xESMconf.Value, "declared that they were an", RegexOptions.IgnoreCase))
                                xCOI.Add(xESMconf);
                            else if (!Regex.IsMatch(xESMconf.Value, "(declared that they were not an|null)", RegexOptions.IgnoreCase))
                            { }
                        }
                    }
                    // }
                }

                this.ElementClean("//sans-serif");
                this._nsm.AddNamespace("ali", "http://www.niso.org/schemas/ali/1.0/");
                this.ElementRename("//thead//tr/td", new XElement("th"));
                ////////////////////////////////////////////////////              
                this.AttributeRemove("//citation//article-id", "id");
                if (!bFrontierJatsDTD)
                {
                    this.AttributeRemove("//email[@xlink:href]", this._xlink + "href");//186475
                }

                this.AttributeRemove("//article-categories//subj-group[@subj-group-type='article-type']", "subj-group-type");//STAMS:185407 
                XAttribute xAt = new XAttribute("pub-id-type", "publisher-id");
                ////this.AttributeAdd("//citation//article-id", xAt, true);// commented for 	69315 
                ////this.ElementRename("//citation//article-id", new XElement("pub-id"));// commented for 	69315 
                this.ElementRename("//citation//article-id", new XElement("fpage")); //69315
                this.AttributeRemove("//citation//fpage[@language]", "language");
                //this.IncludeText("//xref", new Regex(@"([\)\]])?"), ExportXml.Position.BackOutside);//197716 
                foreach (XElement xDOI in this._doc.XPathSelectElements("//article-meta//xref/sup|//article-meta//corresp/label", this._nsm).ToList())
                {
                    ExportXml_Common.TextReplace(xDOI, "*", "&#x002A;", false);
                }

                bool bRemoveBGcolorinthead = true;//175330
                //string sRemoveBGcolorinthead = "";// this._pathInfo.ClientPreferences.GetValue("XML_RemoveBGcolorinthead", bRemoveBGcolorinthead.ToString());
                //bool.TryParse(sRemoveBGcolorinthead, out bRemoveBGcolorinthead);
                if (bRemoveBGcolorinthead)
                {
                    this.AttributeRemove("//table-wrap//thead//th[@content-type]", "content-type");
                    foreach (XElement Xele in this._doc.XPathSelectElements("//table-wrap//td[@content-type]"))
                    {
                        Xele.Attribute("content-type").Value = Xele.Attribute("content-type").Value.ToLower();
                    }
                    this.AttributeRemove("//table-wrap//td[@content-type='background-color:#ffffff']", "content-type");
                }

                bool bRemovedcitationfromTable = false;
                //string sRemovedcitationfromTable = "";// this._pathInfo.ClientPreferences.GetValue("RemovedcitationfromTable", bRemovedcitationfromTable.ToString());
                //bool.TryParse(sRemovedcitationfromTable, out bRemovedcitationfromTable);
                if (bRemovedcitationfromTable)
                {
                    foreach (XElement Tcitation in this._doc.XPathSelectElements("//table//td/citation")) //212436 ::e408532
                    {
                        if (Tcitation != null)
                        {
                            this.ElementClean("//table//td/citation");
                        }
                    }
                }
                //xAt = new XAttribute(XNamespace.Xmlns + "ali", "http://www.niso.org/schemas/ali/1.0/");
                //this.AttributeAdd("//article-meta//permissions", xAt, true);
                // 
                // 
                /////////////////////////////////////////////////////////////
                ///

                bool bChangePunctuationforFpage = true;
                //string sChangePunctuationforFpage = "";// this._pathInfo.ClientPreferences.GetValue("XML_ChangePunctuationforFpage", bChangePunctuationforFpage.ToString());
                //bool.TryParse(sChangePunctuationforFpage, out bChangePunctuationforFpage);
                if (bChangePunctuationforFpage)
                {
                    foreach (XElement FirstPg in this._doc.XPathSelectElements("//ref//citation[@citation-type='journal']//fpage", this._nsm).ToList())
                    {
                        XElement lPage = FirstPg.Parent.Descendants("lpage").FirstOrDefault();
                        if (lPage == null)
                        {
                            XNode xFPre = FirstPg.PreviousNode;
                            if (xFPre != null && xFPre.NodeType == XmlNodeType.Text)
                            {
                                xFPre.ReplaceWith(new XText(":"));
                            }
                        }
                    }
                }

                bool bAnnex14Updates = true;
                //string sAnnex14Updates = "";// this._pathInfo.ClientPreferences.GetValue("XML_Annex14Updates", bAnnex14Updates.ToString());
                //bool.TryParse(sAnnex14Updates, out bAnnex14Updates);
                if (bAnnex14Updates && this._client.ToUpper() == "FRONTIERS")
                {
                    if (bFrontierJatsDTD)
                    {

                        foreach (XElement xAuthorNotes in this._doc.XPathSelectElements("//author-notes//fn/p//ext-link[@xlink:href]|//author-notes//fn/p//uri[@xlink:href]", this._nsm))
                        {
                            if (Regex.IsMatch(xAuthorNotes.Attribute(this._xlink + "href").Value, @"((https://orcid.org/)|(http://orcid.org/)|(//orcid.org/))", RegexOptions.IgnoreCase))
                            {
                                XElement xEle = xAuthorNotes.Parent.Parent;
                                if (xEle.Name.LocalName == "fn")
                                {
                                    if (xEle.Attribute("fn-type") != null) xEle.Attribute("fn-type").Remove();
                                    xEle.Add(new XAttribute("fn-type", "other"));
                                }
                            }
                        }
                        this.ElementMerge("//author-notes//fn[@fn-type='other']//p");
                        foreach (XElement xFn in this._doc.XPathSelectElements("//author-notes//fn[@fn-type='other']/p/uri", this._nsm).ToList())
                        {
                            xFn.AddBeforeSelf(", ");
                            if (xFn.NextNode != null)
                                xFn.AddAfterSelf("; ");
                        }
                    }
                    else
                    {
                        foreach (XElement xHyp in this._doc.XPathSelectElements("//author-notes//fn//p/uri[@ref-type='hyperlink']", this._nsm).ToList())
                        {
                            xHyp.Parent.AddAfterSelf(new XElement("fn", xHyp.Parent, new XAttribute("fn-type", "equal")));
                            xHyp.Parent.Remove();
                        }
                        foreach (XElement xUri in this._doc.XPathSelectElements("//author-notes//fn/p[child::uri[@ref-type='hyperlink']]", this._nsm).ToList())
                        {
                            XNode xFPre = xUri.Parent.PreviousNode;
                            if (xFPre != null && xFPre.NodeType == XmlNodeType.Element)
                            {
                                XElement sPnode = xFPre as XElement;
                                if (sPnode.Name.LocalName == "p")
                                {
                                    xUri.Parent.AddFirst(sPnode);
                                    sPnode.Remove();
                                }
                            }
                        }
                        this.ElementMerge("//author-notes//fn//fn//p");
                        this.CleanEmptyElement("//author-notes//fn", true);

                        foreach (XElement xFn in this._doc.XPathSelectElements("//author-notes//fn//fn/p/uri", this._nsm).ToList())
                        {
                            xFn.AddBeforeSelf(", ");
                        }

                        foreach (XElement xFn in this._doc.XPathSelectElements("//author-notes//fn//fn", this._nsm).Reverse())
                        {
                            xFn.Parent.AddAfterSelf(xFn);
                            xFn.Remove();

                        }
                        this.CleanEmptyElement("//fn", true);
                    }
                }

                bool all = true;
                int inc = 1, sCount = 1;
                Dictionary<string, string> IDs = new Dictionary<string, string>();
                List<string> UsedID = new List<string>();
                if (bFrontierJatsDTD)
                {
                    this.SequentialID(ref IDs, ref UsedID, "//fn[not(ancestor::table-wrap-foot)]", "id", "fn{0:0000}", all, sCount, inc, removeExistingId: true);

                }
                else
                {
                    this.SequentialID(ref IDs, ref UsedID, "//fn[not(ancestor::table-wrap-foot or ancestor::fn-group)]", "id", "fn{0:0000}", all, sCount, inc, removeExistingId: true);

                }

                XElement SuppMat = this._doc.XPathSelectElement("//sec[@sec-type='supplementary-material']", this._nsm);
                if (SuppMat != null)
                {
                    foreach (XElement E0 in this._doc.XPathSelectElements("//sec[@sec-type='supplementary-material']//supplementary-material", this._nsm))
                    {
                        SuppMat.Add(E0);
                        E0.Remove();
                    }
                }
                this.AttributeRemove("//xref[@tag]", "tag");
                XElement SuppMatIDs = this._doc.XPathSelectElement("//supplementary-material[not(child::label)]", this._nsm);
                if (SuppMatIDs != null)
                {
                    this.AttributeRemove("//xref[contains(text(),'Supplementary Fig') and @rid] | //xref[contains(text(),'Supplementary Tab') and @rid]", "rid");
                    this.AttributeRename("//xref[contains(text(),'Supplementary Fig') and @id] | //xref[contains(text(),'Supplementary Tab') and @id]", "id", "rid");
                }
                foreach (XElement E0 in this._doc.XPathSelectElements("//supplementary-material[@xlink:href and not(@mimetype)]", this._nsm))
                {
                    string hrefValue = string.Empty;
                    string mimeValue = string.Empty;

                    if (E0 != null)
                    {
                        hrefValue = E0.Attribute(this._xlink + "href").Value;

                        Match match = Regex.Match(hrefValue, @"\.(xlsx|docx|tif|pdf)$", RegexOptions.IgnoreCase);
                        if (match.Success)
                        {
                            switch (match.Groups[1].Value.ToLower())
                            {
                                case "tif":
                                    mimeValue = "image/tiff";
                                    hrefValue = "(TIF)";
                                    break;
                                //case "doc":
                                case "docx":
                                    mimeValue = "application/vnd.openxmlformats-officedocument.wordprocessingml.document";
                                    hrefValue = "(DOCX)";
                                    break;

                                case "xlsx":
                                    mimeValue = "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet";
                                    hrefValue = "(XLSX)";
                                    break;

                                case "pdf":
                                    mimeValue = "application/pdf";
                                    hrefValue = "(PDF)";
                                    break;
                            }

                            E0.SetAttributeValue("mimetype", mimeValue);
                            if (E0.Attribute(XNamespace.Xmlns + "xxlink") == null)
                            {
                                xAt = new XAttribute(XNamespace.Xmlns + "Attlink", "http://www.w3.org/1999/xlink");
                                E0.Add(xAt);
                            }
                        }
                    }
                }

                bool bChangeCommentUriPlacement = true;
                //string sChangeCommentUriPlacement = "";// this._pathInfo.ClientPreferences.GetValue("XML_ChangeCommentUriPlacement", bChangeCommentUriPlacement.ToString());
                //bool.TryParse(sChangeCommentUriPlacement, out bChangeCommentUriPlacement);
                if (bChangeCommentUriPlacement)
                {
                    foreach (XElement xURI in this._doc.XPathSelectElements("//ref//citation//comment//uri", this._nsm).ToList())
                    {
                        if (xURI.Parent != null)
                        {
                            xURI.Parent.AddAfterSelf(xURI);
                            xURI.Remove();
                        }
                    }
                }
                
                bool bChangeUritoExtlink = true;
                //string sChangeUritoExtlink = "";// this._pathInfo.ClientPreferences.GetValue("XML_ChangeUritoExtlink", bChangeUritoExtlink.ToString());
                //bool.TryParse(sChangeUritoExtlink, out bChangeUritoExtlink);
                if (bChangeUritoExtlink)
                {
                    foreach (XElement XURi in this._doc.XPathSelectElements("//uri", this._nsm).Reverse())
                    {
                        if (Regex.IsMatch(XURi.Value, "https://clinicaltrials.gov/", RegexOptions.IgnoreCase))
                        {
                            XElement XExtlink = new XElement("ext-link", XURi.Value, new XAttribute(this._xlink + "href", XURi.Value), new XAttribute("ext-link-type", "uri"));
                            XURi.AddAfterSelf(XExtlink);
                            XURi.Remove();
                        }
                    }
                    //this.ElementRename("//uri", new XElement("ext-link", new XAttribute("ext-link-type", "uri")));
                }
                foreach (XElement XURi in this._doc.XPathSelectElements("//uri", this._nsm).Reverse())
                {
                    XAttribute att = XURi.Attribute(this._xlink + "href");
                    if (att != null && Regex.IsMatch(att.Value, "http://clinicaltrials.gov", RegexOptions.IgnoreCase))
                    {
                        att.Value = Regex.Replace(att.Value, "http:", "https:", RegexOptions.IgnoreCase);
                    }
                }

                bool bUpdCorrespEmailPunctaution = true;//260364
                //string sUpdCorrespEmailPunctaution = "";// this._pathInfo.ClientPreferences.GetValue("XML_UpdCorrespEmailPunctaution", bUpdCorrespEmailPunctaution.ToString());
                //bool.TryParse(sUpdCorrespEmailPunctaution, out bUpdCorrespEmailPunctaution);
                if (bUpdCorrespEmailPunctaution)
                {
                    foreach (XElement xAuthornotes in this._doc.XPathSelectElements("//corresp//email", this._nsm).ToList())
                    {
                        if (xAuthornotes.NextNode != null && xAuthornotes.NextNode.NodeType == XmlNodeType.Text)
                        {
                            XText text = xAuthornotes.NextNode as XText;
                            if (Regex.IsMatch(text.Value, @"^\s?(\,|and)", RegexOptions.IgnoreCase))
                            {
                                text.Value = Regex.Replace(text.Value, @"^\s?(\,|and)", ";", RegexOptions.IgnoreCase);
                            }
                            if (Regex.IsMatch(text.Value, @"(\.|;|:|,)$", RegexOptions.IgnoreCase))//260364
                            {
                                text.Value = Regex.Replace(text.Value, @"(\.|;|:|,)$", "", RegexOptions.IgnoreCase);
                            }
                        }
                    }
                }

                //124442
                bool bRemoveAuthorNotesEnddot = true;
                //string sRemoveAuthorNotesEnddot = "";// this._pathInfo.ClientPreferences.GetValue("XML_RemoveAuthorNotesEnddot", bRemoveAuthorNotesEnddot.ToString());
                //bool.TryParse(sRemoveAuthorNotesEnddot, out bRemoveAuthorNotesEnddot);
                if (bRemoveAuthorNotesEnddot)
                {
                    foreach (XElement xAuthornotes in this._doc.XPathSelectElements("//author-notes//fn//p | //corresp//email", this._nsm).ToList())
                    {
                        if (Regex.IsMatch(xAuthornotes.Value, @"(\.)$", RegexOptions.IgnoreCase))//248585
                        {
                            if (xAuthornotes.LastNode != null && xAuthornotes.LastNode.NodeType == XmlNodeType.Text)
                            {
                                XText text = xAuthornotes.LastNode as XText;
                                text.Value = Regex.Replace(text.Value, @"(\.)$", "", RegexOptions.IgnoreCase);
                            }
                        }
                    }
                }
                //235194 

                bool bepigraph = false;
                //string sepigraph = "";// this._pathInfo.ClientPreferences.GetValue("XML_epigraph", bepigraph.ToString());
                //bool.TryParse(sepigraph, out bepigraph);
                if (bepigraph)
                {
                    this.ElementRename("//disp-quote//p[@content-type='source']", new XElement("attrib"));
                    this.AttributeRemove("//disp-quote//attrib[@content-type='source']", "content-type");
                    //    this.ElementClean("//attrib/xref", false);
                }
                #region 77708
                bool bTerminateXmlonSpecificcondition = false;
                //string sTerminateXmlonSpecificcondition = "";// this._pathInfo.ClientPreferences.GetValue("XML_TerminateXmlonSpecificcondition", bTerminateXmlonSpecificcondition.ToString());
                //bool.TryParse(sTerminateXmlonSpecificcondition, out bTerminateXmlonSpecificcondition);
                if (bTerminateXmlonSpecificcondition)
                {
                    foreach (XElement xAuthornotes in this._doc.XPathSelectElements("//author-notes", this._nsm).ToList())
                    {
                        if (Regex.IsMatch(xAuthornotes.Value, "(Corresponding author)"))
                        {
                            if (this._interact)
                                throw new Exception("Warning: 'Corresponding author' is present in the Author note tag. Please check");
                            else
                                Console.WriteLine("Warning: 'Corresponding author' is present in the Author note tag. Please check");
                                //this._msg.AddError("Warning: 'Corresponding author' is present in the Author note tag. Please check");
                        }

                        MatchCollection collection = Regex.Matches(xAuthornotes.Value, @"Reviewed by");
                        if (collection.Count > 0 && collection.Count > 1)
                        {
                            if (this._interact)
                                throw new Exception("Warning: 'Reviewed by' is present in the Author note tag. Please check");
                            else
                                Console.WriteLine(("Warning: 'Reviewed by' is present in the Author note tag. Please check"));
                        }
                    }
                }
                #endregion

                bool bInsertKwdfromXML = false;
                //string sInsertKwdfromXML = "";// this._pathInfo.ClientPreferences.GetValue("XML_InsertKwdfromXML", bInsertKwdfromXML.ToString());
                //bool.TryParse(sInsertKwdfromXML, out bInsertKwdfromXML);
                if (bInsertKwdfromXML)
                {
                    //if (File.Exists(this._docInfo.MetaName))
                    //{
                    //    XDocument aMeta = XDocument.Load(this._docInfo.MetaName, LoadOptions.None);
                    if (aMeta != null)
                    {
                        XElement kwds = aMeta.XPathSelectElement("//front//kwd-group");
                        if (kwds != null)
                        {
                            this.ElementClean("//article-meta//kwd-group//kwd", true);
                            this.ElementAddAsFirstChils("//article-meta//kwd-group", kwds);
                            this.ElementClean("//article-meta//kwd-group//kwd-group", false);
                        }
                    }
                    //}
                }

                bool bRemoveMonospace = false;//234844
                string sRemoveMonospace = "";// this._pathInfo.ClientPreferences.GetValue("XML_RemoveMonospace", string.Empty);
                //data-availability|ethics-statement|author-contributions|funding-information|acknowledgments|COI-statement|disclaimer
                //bool.TryParse(sRemoveMonospace, out bRemoveMonospace);
                if (!string.IsNullOrEmpty(sRemoveMonospace))
                {
                    this.ElementClean("//kwd-group//kwd//monospace");
                    List<string> list = sRemoveMonospace.Split('|').ToList();
                    foreach (string s in list)
                    {
                        foreach (XElement xFunding in this._doc.XPathSelectElements(string.Format("//sec[@sec-type='{0}']", s), this._nsm).Reverse())
                        {
                            foreach (XElement back in xFunding.Descendants("monospace").ToList())
                            {
                                back.ReplaceWith(back.Nodes());
                            }
                        }
                    }
                }

                bool bFrontiersClientUpdate = false;
                //string sFrontiersClientUpdate = "";// this._pathInfo.ClientPreferences.GetValue("XML_FrontiersClientUpdate", bFrontiersClientUpdate.ToString());
                //bool.TryParse(sFrontiersClientUpdate, out bFrontiersClientUpdate);
                if (bFrontiersClientUpdate)
                {
                    this.ElementClean("//contrib[child::on-behalf-of]");
                    this.AttributeRemove("//on-behalf-of[@id]", "id");
                    this.CleanEmptyElement("//contrib", true);

                    this.ElementCoverWithBefore("//contrib-group//on-behalf-of", "contrib");

                    XElement onbehalf = this._doc.XPathSelectElement("//on-behalf-of[not(parent::contrib)]", this._nsm);
                    XElement xcontrib = this._doc.XPathSelectElement("//contrib-group", this._nsm);
                    if (onbehalf != null && xcontrib != null)
                    {
                        xcontrib.Add(onbehalf);
                        onbehalf.Remove();
                    }
                    this.OrderElementAfter("//collaborator-group//collaborator-name", new List<XName> { "surname", "given-names", "prefix", "suffix" });
                    XElement xcollaborator = this._doc.XPathSelectElement("//collaborator-group", this._nsm);
                    if (xcollaborator != null && xcontrib != null)
                    {
                        xcontrib.AddAfterSelf(xcollaborator);
                        xcollaborator.Remove();
                    }
                    this.ElementCleanText("//collaborator-name | //collaborator", new Regex(@"^[\s;,–\.:\-]+$"));
                    this.ElementCleanText("//collaborator", new Regex(@"^([ \s;,:\.:/\\]+|et|and|e|y|&amp|&)+$"));

                    this.CleanEmptyElement("//contrib", true);
                    this.CleanEmptyElement("//collaborator", true);
                    this.AttributeRemove("//collaborator-group[@id]", "id");
                    this.ElementRename("//collaborator-group", new XElement("contrib-group", new XAttribute("content-type", "collab-list")));
                    this.ElementRename("//collaborator", new XElement("contrib", new XAttribute("contrib-type", "collab")));
                    this.AttributeRemove("//collaborator-name[@id] | //collab[@id]", "id");
                    this.ElementRename("//collaborator-name", new XElement("name"));
                    this.AttributeAdd("//contrib[child::collab]", new XAttribute("id", "collab1"));
                    this.AttributeAdd("//contrib-group[@content-type='collab-list']//contrib", new XAttribute("rid", "collab1"));
                }

                bool bFrontiersSplitEqnValue = true;//85781
                //string sFrontiersSplitEqnValue = "";// this._pathInfo.ClientPreferences.GetValue("XML_FrontiersSplitEqnValue", bFrontiersSplitEqnValue.ToString());
                //bool.TryParse(sFrontiersSplitEqnValue, out bFrontiersSplitEqnValue);
                if (bFrontiersSplitEqnValue)
                {
                    foreach (XElement dispF in this._doc.XPathSelectElements("//xref[@ref-type='disp-formula']", this._nsm))
                    {
                        List<string> AffIDs = new List<string>();

                        XAttribute rid = dispF.Attribute("rid");
                        if (rid != null && rid.Value != null && Regex.IsMatch(rid.Value, " "))
                            AffIDs.AddRange(rid.Value.Split(' '));
                        string strVal = dispF.Value;

                        if (AffIDs.Count > 0 && strVal != null)
                        {
                            if (Regex.IsMatch(strVal, " and "))
                            {
                                strVal = strVal.Replace(" and ", "&");
                                string[] dValue = strVal.Split('&');

                                XElement xEle1 = new XElement("xref", new XAttribute("ref-type", "disp-formula"), dValue[0], new XAttribute("rid", AffIDs[0]));
                                XElement xEle2 = new XElement("xref", new XAttribute("ref-type", "disp-formula"), dValue[1], new XAttribute("rid", AffIDs[1]));

                                dispF.AddAfterSelf(xEle2);
                                dispF.AddAfterSelf(new XText(" and "));
                                dispF.AddAfterSelf(xEle1);
                                dispF.Remove();
                            }
                        }
                    }
                }
                if (bFrontierJatsDTD)
                {
                    this.MoveUp("//disp-formula/label", "disp-formula", MoveType.Back);
                }

                #region remove issue-number
                bool bFrontiersremoveIssueNumber = false;
                //string sFrontiersremoveIssueNumber = "";// this._pathInfo.ClientPreferences.GetValue("XML_FrontiersremoveIssueNumber", bFrontiersremoveIssueNumber.ToString());
                //bool.TryParse(sFrontiersremoveIssueNumber, out bFrontiersremoveIssueNumber);
                if (bFrontiersremoveIssueNumber)
                {
                    int count = 0;
                    this.IncludeText("//citation//issue", new Regex(@"(\()"), ExportXml.Position.FrontOutside);
                    this.IncludeText("//citation//issue", new Regex(@"(\))"), ExportXml.Position.BackOutside);
                    foreach (XElement element in this._doc.XPathSelectElements("//citation//issue", this._nsm).Reverse())
                    {
                        element.Remove(); count++;
                    }
                    if (count > 0)
                    {
                        Console.WriteLine("Info: Issue number deleted based on configuration...");
                        //this._msg.AddInformation("Info: Issue number deleted based on configuration...");
                    }
                }

                bool bFrontiersremoveSeclabel = false; //85767
                //string sFrontiersremoveSeclabel = "";// this._pathInfo.ClientPreferences.GetValue("XML_FrontiersremoveSeclabel", bFrontiersremoveSeclabel.ToString());
                //bool.TryParse(sFrontiersremoveSeclabel, out bFrontiersremoveSeclabel);
                if (bFrontiersremoveSeclabel)
                {
                    this.ElementClean("//sec/label", true);
                }
                #endregion

                bool bFrontiersTableAlignment = true;//karups modified meta front matter
                //string sFrontiersTableAlignment = "";// this._pathInfo.ClientPreferences.GetValue("XML_FrontiersTableAlignment", bFrontiersTableAlignment.ToString());
                //bool.TryParse(sFrontiersTableAlignment, out bFrontiersTableAlignment);
                if (bFrontiersTableAlignment)
                {
                    string str = null;

                    this.AttributeUpdate("//table-wrap/table/thead//th[@align]", "align", "left");

                    foreach (XElement tdd in this._doc.XPathSelectElements("//table/tbody//tr", this._nsm).ToList())
                    {
                        XElement trr = tdd.Descendants("td").FirstOrDefault();
                        if (trr.Attribute("align") != null)
                        {
                            trr.Attribute("align").Value = "left";
                        }
                    }
                }

                this.AttributeRemove("//abstract//sec[@id]", "id");

                this.ElementClean("//article-categories/series-text", true);
                this.ElementClean("//article-categories/series-title", true);
                this.AttributeRemove("//pub-date", "publication-format");
                this.AttributeRemove("//pub-date", "iso-8601-date");
                if (!bFrontierJatsDTD)
                {
                    this.AttributeRename("//pub-date", "date-type", "pub-type");
                    this.AttributeRemove("//pub-date", "publication-format");
                    this.AttributeRemove("//pub-date", "iso-8601-date");
                    this.AttributeRemove("//pub-date", "iso-8601-date");
                }
                else
                {
                    this.AttributeRemove("//pub-date[@date-type='collection']", "iso-8601-date");
                    this.AttributeUpdate("//pub-date[@date-type='epub']", "date-type", "pub");
                }
                this.AttributeUpdate("//table[@frame='bottom']", "frame", "hsides");
                this.AttributeUpdate("//table[@frame='all']", "frame", "hsides");
                this.AttributeUpdate("//table[@frame='void']", "frame", "hsides");
                this.AttributeRemove("//abstract[@abstract-type='section']", "abstract-type");
                this.AttributeRemove("//abstract", "id");
                this.AttributeRemove("//history/date", "iso-8601-date");

                this.ElementClean("//article-meta/issue", true);
                // this.ElementClean("//article-meta/author-notes/corresp", true);
                this.CleanEmptyElement("//article-meta//permissions/ali:free_to_read", true);
                this.ElementClean("//article-meta//permissions/ali:free_to_read", true);
                this.ElementClean("//article-meta//pub-date[@pub-type='ppub']", true);// 186476
                XElement xLic = this._doc.XPathSelectElement("//article-meta//permissions//license/ali:license_ref", this._nsm);
                if (!bFrontierJatsDTD)
                {
                    if (xLic != null)
                    {
                        XAttribute xAtt = new XAttribute(this._xlink + "href", xLic.Value);
                        this.AttributeAdd("//article-meta//permissions/license", xAtt);
                        this.ElementClean("//article-meta//permissions/license/ali:license_ref", true);
                    }
                    this.ElementRename("//article-meta/permissions/license/license-p", new XElement("p"));
                }
                else
                {
                    if (xLic != null)
                    {
                        xLic.Value = Regex.Replace(xLic.Value, @"http\:", @"https:");
                    }
                    XElement xLicp = this._doc.XPathSelectElement("//article-meta//permissions//license-p", this._nsm);

                    if (xLicp != null)
                    {
                        XNode nod = xLicp.FirstNode;
                        if (nod != null && nod.NodeType == XmlNodeType.Text)
                        {
                            XText txt = nod as XText;

                            Match m = Regex.Match(txt.Value, @"creative commons attribution.*\(CC BY.*\)\.", RegexOptions.IgnoreCase);
                            if (m.Success)
                            {
                                string str = m.Value;
                                str = Regex.Replace(str, @"\.$", "");
                                XElement extLink = new XElement("ext-link",
                        new XAttribute("ext-link-type", "uri"),
                        new XAttribute(this._xlink + "href", xLic.Value),
                      str);

                                string[] parts = txt.Value.Split(new[] { m.Value }, StringSplitOptions.None);
                                if (parts.Length == 2)
                                {
                                    // Rebuild the <license-p> content
                                    xLicp.RemoveNodes(); // Clear existing text
                                    xLicp.Add(
                                        parts[0], // Text before the link
                                        extLink, ".",
                                        parts[1]  // Text after the link
                                    );
                                }
                            }
                        }
                    }
                }

                this.ElementClean("//label/bold | //label/italic | //label/sc");
                //this.CleanEmptyElement("//article-meta//pub-date[@pub-type='epub']", true);
                this.ElementClean("//article-meta//pub-date[@pub-type='collection']/day", true);
                this.ElementClean("//article-meta//pub-date[@pub-type='collection']/month", true);
                this.ElementClean("//article-meta//pub-date[@date-type='collection']/day", true);
                this.ElementClean("//article-meta//pub-date[@date-type='collection']/month", true);
                this.ElementMoveFirst("//contrib", "uri", false);

                xLic = null;
                if (!bFrontierJatsDTD)
                {
                    xLic = this._doc.XPathSelectElement("//article-meta//pub-date[@pub-type='epub']");
                    if (xLic != null && !xLic.HasElements)
                    {
                        //XElement xchil = new XElement("year", "00");
                        //this.ElementAddAsFirstChils("//article-meta//pub-date[@pub-type='epub']", new XElement ("year","xxxx"));//67856  
                        this.ElementAddAsFirstChils("//article-meta//pub-date[@pub-type='epub']", new XElement("year", DateTime.Now.ToString("yyyy")));
                        this.ElementAddAsFirstChils("//article-meta//pub-date[@pub-type='epub']", new XElement("month", "xx"));
                        this.ElementAddAsFirstChils("//article-meta//pub-date[@pub-type='epub']", new XElement("day", "xx"));
                    }
                }
                else
                {
                    xLic = this._doc.XPathSelectElement("//article-meta//pub-date[@date-type='pub']");
                    if (xLic != null && !xLic.HasElements)
                    {
                        this.ElementAddAsFirstChils("//article-meta//pub-date[@date-type='pub']", new XElement("year", DateTime.Now.ToString("yyyy")));
                        this.ElementAddAsFirstChils("//article-meta//pub-date[@date-type='pub']", new XElement("month", "xx"));
                        this.ElementAddAsFirstChils("//article-meta//pub-date[@date-type='pub']", new XElement("day", "xx"));
                        XAttribute att = xLic.Attribute("iso-8601-date");
                        if (att != null && string.IsNullOrEmpty(att.Value))
                        {
                            att.Value = string.Format("{0}-xx-xx", DateTime.Now.ToString("yyyy"));
                        }
                    }
                    this.OrderAttribute("//article-meta//pub-date[@date-type='pub']", new List<XName> { "publication-format", "date-type", "iso-8601-date" });
                    foreach (XElement ele in this._doc.XPathSelectElements("//article-meta//pub-date[@date-type='pub']"))
                    {
                        XElement year = ele.Descendants("year").FirstOrDefault();
                        XElement month = ele.Descendants("month").FirstOrDefault();
                        XElement day = ele.Descendants("day").FirstOrDefault();
                        if (year != null && month != null && day != null)
                        {
                            XElement xLi = this._doc.XPathSelectElement("//article-meta//permissions//license/ali:license_ref", this._nsm);
                            if (xLi != null)
                            {
                                xLi.SetAttributeValue("start_date", string.Format("{0}-{1}-{2}", year.Value, month.Value, day.Value));
                            }
                        }
                    }
                }
                this.ElementCleanText("//table-wrap[@position='float']/label", new Regex(@"(\|)$"));
                this.ElementCleanText("//fig[@position='float']/label", new Regex(@"(\|)$"));

                bool bFloatcaptionLabelvalue = true;// 122848
                //string sFloatcaptionLabelvalue = "";// this._pathInfo.ClientPreferences.GetValue("XML_FloatcaptionLabelvalue", bFloatcaptionLabelvalue.ToString());
                //bool.TryParse(sFloatcaptionLabelvalue, out bFloatcaptionLabelvalue);
                if (bFloatcaptionLabelvalue)
                {
                    foreach (XElement element in this._doc.XPathSelectElements("//table-wrap[@position='float']/label|//fig[@position='float']/label", this._nsm).Reverse())
                    {
                        element.Value = Regex.Replace(element.Value, @"Figure\.?", "FIGURE", RegexOptions.IgnoreCase);
                        element.Value = Regex.Replace(element.Value, @"Table\.?", "TABLE", RegexOptions.IgnoreCase);
                        element.Value = Regex.Replace(element.Value, @"Fig\.", "FIGURE", RegexOptions.IgnoreCase);
                        element.Value = Regex.Replace(element.Value, @"Tab\.", "TABLE", RegexOptions.IgnoreCase);
                    }
                }
                //this.AttributeRename("//th[@rowsep] | //td[@rowsep]", "rowsep", "rowspan");
                this.AttributeRemove("//th[@rowsep] | //td[@rowsep] | //tr[@rowsep]", "rowsep");
                if (!bFrontierJatsDTD)
                    this.OrderElementAfter("//journal-meta", new List<XName> { "journal-id", "journal-title", "abbrev-journal-title", "issn", "publisher" });
                else
                {
                    this.OrderElementAfter("//journal-meta", new List<XName> { "journal-id", "journal-title-group", "journal-title", "abbrev-journal-title", "issn", "publisher" });
                }
                this.ElementClean("//citation//edition/italic", false);

                bool bRemoveFundingSection = false;
                //string sRemoveFundingSection = "";// this._pathInfo.ClientPreferences.GetValue("XML_RemoveFundingSection", bRemoveFundingSection.ToString());
                //bool.TryParse(sRemoveFundingSection, out bRemoveFundingSection);
                if (!bFrontierJatsDTD)
                {
                    this.ElementRename("//article-meta/funding-group", new XElement("contract-sponsor"));
                    this.AttributeRemove("//contract-sponsor[@xml:lang]", this._xml + "lang");
                    this.AttributeRemove("//contract-num[@language]", "language");
                   // this.ElementClean("//ack/title", true, querymove: true); // Jai
                }
                else
                {
                    //this.ElementClean("//kwd-group/title", true, querymove: true); // Jai
                    if (bRemoveFundingSection && bFrontierJatsDTD)
                    {
                        //foreach (XElement fundGroups in this._docInfo.MetaDocument.XPathSelectElements("//article-meta/funding-group"))
                        //{
                        //    XElement element = this._doc.XPathSelectElement("//article-meta//funding-group");
                        //    if (element == null) { element = this._doc.XPathSelectElement("//article-meta"); element.Add(fundGroups); }
                        //}
                        //foreach (XElement fc in this._doc.XPathSelectElements("//article-meta//funding-group//funding-statement-confirmation"))
                        //{ fc.Remove(); }
                        XElement element = this._doc.XPathSelectElement("//article-meta//funding-group");
                        if (element == null)
                        {
                            element = this._doc.XPathSelectElement("//article-meta");
                            element.Add(new XElement("funding-group"));
                        }
                    }
                    this.ElementRename("//award-group/funding-source/named-content", new XElement("institution-id"), true);
                    this.AttributeRename("//award-group/funding-source/institution-id[@content-type]", "content-type", "institution-id-type");
                    this.AttributeUpdate("//award-group/funding-source/institution-id[@institution-id-type]", "institution-id-type", "doi");

                    this.AttributeAdd("//award-group/funding-source/institution-id", new XAttribute("vocab", "open-funder-registry"));
                    foreach (XElement element in this._doc.XPathSelectElements("//award-group/funding-source/institution-id"))
                    {
                        string[] s = element.Value.Split('/');
                        if (s.Count() >= 0) element.Add(new XAttribute("vocab-identifier", string.Format("{0}/open_funder_registry", s[0])));
                    }

                    this.TakeUpIfLastChild("//award-group/funding-source/institution-id");
                    foreach (XElement element in this._doc.XPathSelectElements("//award-group/funding-source"))
                    {
                        XElement E2 = new XElement("institution");
                        E2.Add(element.Nodes());
                        element.ReplaceNodes(E2);
                    }
                    this.ElementCoverAbove("//award-group/institution-id", new XElement("funding-source"));
                    this.ElementMergeTogether("//funding-source");
                    this.ElementCoverAbove("//award-group//funding-source/institution-id", new XElement("institution-wrap"));
                    this.ElementCoverAbove("//award-group//funding-source/institution", new XElement("institution-wrap"));
                    this.ElementMergeTogether("//institution-wrap");
                    this.OrderElement("//institution-wrap", new List<XName> { "institution", "institution-id" });
                    this.SequentialID(ref IDs, ref UsedID, "//award-group", "id", "gs{0}", all, sCount, inc);
                    this.SequentialID(ref IDs, ref UsedID, "//funding-source", "id", "sp{0}", all, sCount, inc);
                    foreach (XElement awardGroup in this._doc.XPathSelectElements("//award-group"))
                    {
                        XElement fundingSource = awardGroup.Element("funding-source");
                        if (fundingSource != null)
                        {
                            string sourceId = fundingSource.Attribute("id")?.Value;

                            if (!string.IsNullOrEmpty(sourceId))
                            {
                                var awardIds = awardGroup.Elements("award-id");
                                foreach (var awardId in awardIds)
                                {
                                    XAttribute ridAttribute = awardId.Attribute("rid");
                                    if (ridAttribute != null)
                                    {
                                        ridAttribute.Value = sourceId;
                                    }
                                    else
                                    {
                                        awardId.Add(new XAttribute("rid", sourceId));
                                    }
                                }
                            }
                        }
                    }
                    this.OrderElement("//article-meta", new List<XName> { "article-id", "article-categories", "title-group", "contrib-group", "aff", "aff-alternatives", "author-notes", "pub-date", "volume", "volume-id", "volume-series", "issue", "issue-id", "issue-title", "issue-sponsor", "issue-part", "volume-issue-group", "isbn", "supplement", "fpage", "lpage", "page-range", "elocation-id", "email", "ext-link", "uri", "url", "product", "supplementary-material", "history", "copyright-statement", "copyright-year", "license", "permissions", "self-uri", "related-article", "related-object", "abstract", "trans-abstract", "kwd-group", "funding-group", "conference", "counts", "custom-meta-group" });

                }
                this.AttributeRemove("//ack[@id]", "id");//226799
                this.ElementClean("//table-wrap-foot/fn/label//sup", false);


                XElement xAut = this._doc.XPathSelectElement("//body//sec/title[text()[contains(translate(., 'ABCDEFGHIJKLMNOPQRSTUVWXYZ', 'abcdefghijklmnopqrstuvwxyz'),'author contribution')]]", this._nsm);
                if (xAut != null)
                {
                    XElement xDis = this._doc.XPathSelectElement("//body//sec/title[text()[contains(translate(., 'ABCDEFGHIJKLMNOPQRSTUVWXYZ', 'abcdefghijklmnopqrstuvwxyz'),'disclaimer')]]", this._nsm);
                    if (xDis != null)
                    {
                        xAut.Parent.Add(xDis.Parent);
                        xDis.Parent.Remove();
                    }
                    XElement xCon = this._doc.XPathSelectElement("//body//sec/title[text()[contains(translate(., 'ABCDEFGHIJKLMNOPQRSTUVWXYZ', 'abcdefghijklmnopqrstuvwxyz'),'conflict of interest')]]", this._nsm);
                    if (xCon != null)
                    {
                        xAut.Parent.Add(xCon.Parent);
                        xCon.Parent.Remove();
                    }
                }



                XElement xLsp = this._doc.XPathSelectElement("//author-notes/fn/p/sup");
                if (xLsp != null && xLsp.Value == "‡")
                {
                    foreach (XElement xReff in this._doc.XPathSelectElements("//xref[@rid='‡']", this._nsm).ToList())
                    {
                        xReff.Add(new XElement("sup", "&#x2021;"));

                    }
                    this.AttributeUpdate("//xref[@rid='‡']", "rid", xLsp.Parent.Parent.Attribute("id").Value);
                }

                //this.CleanEmptyElement("//xref[@rid]", true);//67857  
                this.AttributeRemove("//table//td[@content-type='background-color:#FFFFFF']", "content-type");//185456
                this.AttributeRename("//table//td[@content-type]", "content-type", "style");//185456
                this.AttributeRemove("//table//thead//th[@content-type='background-color:#FFFFFF']", "content-type");//185456

                #region //67857 $Prema
                foreach (XElement xfn in this._doc.XPathSelectElements("//author-notes//fn/p/sup", this._nsm).ToList())
                {
                    if (xfn != null)
                    {
                        foreach (XElement xRef in this._doc.XPathSelectElements("//xref[@rid]", this._nsm).ToList())
                        {
                            if (xRef.IsEmpty && (xfn.Value == xRef.Attribute("rid").Value))
                            {
                                xRef.Add(new XElement("sup", xRef.Attribute("rid").Value));
                                xRef.RemoveAttributes();
                                xRef.Add(new XAttribute("rid", xfn.Parent.Parent.Attribute("id").Value));
                                xRef.Add(new XAttribute("ref-type", "author-notes"));
                                // break;
                            }
                            else if (bFrontierJatsDTD)
                            {
                                bool can = false;
                                string att = xfn.Parent.Parent.Attribute("id").Value;
                                XAttribute xatt = xRef.Attribute("rid");
                                if (xatt != null)
                                {
                                    string rid = xatt.Value;
                                    if (!string.IsNullOrEmpty(att) && !string.IsNullOrEmpty(rid) && Regex.IsMatch(att, rid))
                                    { can = true; }
                                }
                                if ((xfn.Value == xRef.Value) && !can)
                                {
                                    //xRef.Add(new XElement("sup", xRef.Attribute("rid").Value));
                                    xRef.RemoveAttributes();
                                    xRef.Add(new XAttribute("rid", xfn.Parent.Parent.Attribute("id").Value));
                                    xRef.Add(new XAttribute("ref-type", "author-notes"));
                                    // break;
                                }
                            }
                        }
                    }
                }
                #endregion              

                this.AttributeAdd("//table", new XAttribute("rules", "groups"));//67944  
                                                                                //198651
                this.AttributeRemove("//sec[@sec-type and child::title[text()='Disclaimer']]", "sec-type");

                bool bRemoveExtraSpaceinAddrLine = true;// 122848
                //string sRemoveExtraSpaceinAddrLine = "";// this._pathInfo.ClientPreferences.GetValue("XML_RemoveExtraSpaceinAddrLine", bRemoveExtraSpaceinAddrLine.ToString());
                //bool.TryParse(sRemoveExtraSpaceinAddrLine, out bRemoveExtraSpaceinAddrLine);
                if (bRemoveExtraSpaceinAddrLine)
                {
                    this.CleanSpace("//aff//addr-line", ExportXml.Position.BackOutside, true, @" ");
                }

                //67856  :: Prema
                #region
                string sFntypeEqualAttribute = "";// this._pathInfo.ClientPreferences.GetValue("XML_FntypeEqualAttribute");
                if (!string.IsNullOrEmpty(sFntypeEqualAttribute))
                {
                    foreach (XElement xfnEq in this._doc.XPathSelectElements("//author-notes/fn/p", this._nsm).ToList())
                    {
                        if (Regex.IsMatch(xfnEq.Value, sFntypeEqualAttribute, RegexOptions.IgnoreCase))
                        {
                            xfnEq.Parent.Add(new XAttribute("fn-type", "equal"));
                        }
                    }
                }
                #endregion
                bool bRemoveEnddotAuthorNotesfntypeEqual = false;//260366
                //string sRemoveEnddotAuthorNotesfntypeEqual = "";// this._pathInfo.ClientPreferences.GetValue("XML_RemoveEndPuncInAuthorNotesfntypeEqual", bRemoveEnddotAuthorNotesfntypeEqual.ToString());
                //bool.TryParse(sRemoveEnddotAuthorNotesfntypeEqual, out bRemoveEnddotAuthorNotesfntypeEqual);
                if (bRemoveEnddotAuthorNotesfntypeEqual)
                {
                    this.ExcludeTextEnd("//author-notes/fn/p[@fn-type='equal']", new Regex(@"[\.,;:]+$"), false);//260366
                }
                #region
                string sContribtypeEqualAttribute = "";// this._pathInfo.ClientPreferences.GetValue("XML_ContribtypeEqualAttribute");
                if (!string.IsNullOrEmpty(sContribtypeEqualAttribute))
                {
                    XElement XelPar = null;

                    foreach (XElement xfnEq in this._doc.XPathSelectElements("//contrib-group//xref[@ref-type='author-notes']", this._nsm).ToList())
                    {
                        bool equalcontribExists = false;
                        XelPar = xfnEq.Parent;
                        foreach (XElement xEle in this._doc.XPathSelectElements("//author-notes//fn[@id]"))
                        {
                            if (xEle.Attribute("id").Value == xfnEq.Attribute("rid").Value && Regex.IsMatch(xEle.Value, sContribtypeEqualAttribute, RegexOptions.IgnoreCase))//216674 -! Regex.IsMatch to  Regex.IsMatch
                            {
                                ///if (xEle != null && !Regex.IsMatch(xEle.Value, sContribtypeEqualAttribute, RegexOptions.IgnoreCase))
                                ///{
                                equalcontribExists = true;
                                break;
                                ///}
                            }
                        }
                        if (!equalcontribExists && XelPar.Attribute("equal-contrib") == null)
                        {
                            //xfnEq.Parent.Add(new XAttribute("equal-contrib", "no"));
                        }
                        else if (equalcontribExists && XelPar.Attribute("equal-contrib") == null)
                        {
                            xfnEq.Parent.Add(new XAttribute("equal-contrib", "yes"));
                        }
                    }

                }
                #endregion

                //Reference
                //<pub-id pub-id-type="pmid">2781285</pub-id>  
                this.AttributeRemove("//citation/pmid[@id]", "id");
                this.ElementRename("//citation/pmid", new XElement("pub-id", new XAttribute("pub-id-type", "pmid")));
                this.CleanElementIfOnlyChild("//article-title/italic|//source/italic/italic");
                this.CleanElementIfOnlyChild("//article-title/italic|//source/italic");
                //this.CleanParentIfOnlyChild("//source/italic");//186479    
                this.CleanElementIfOnlyChild("//article-title/bold|//source/bold");
                this.AttributeRemove("//fn[@language]", "language");
                this.SwapIfOnlyChild("italic", "edition");
                List<XElement> xAFF = this._doc.XPathSelectElements("//front//aff", this._nsm).ToList();
                if (!bFrontierJatsDTD)
                {
                    if (xAFF.Count == 1)
                    {
                        this.AttributeRemove("//aff", "id");
                        this.ElementClean("//xref[@rid='aff1']");
                    }
                }
                else
                {
                    if (xAFF.Count == 1)
                    {
                        foreach (XElement ele in this._doc.XPathSelectElements("//contrib-group/contrib[not(descendant::xref[@ref-type='aff'])]"))
                        {
                            XElement xname = ele.Descendants("name").FirstOrDefault();
                            if (xname != null)
                            {
                                xname.AddAfterSelf(new XElement("xref", new XAttribute("ref-type", "aff"), new XAttribute("rid", "aff1")));
                            }

                        }
                    }
                }


                this.ElementClean("//p[child::list and parent::td]", false);
                this.MoveUp("//display-formula/label", "diplay-formula", MoveType.Front);
                this.ElementRename("//body//uri", new XElement("ext-link"));
                this.ElementRename("//back//uri", new XElement("ext-link"));
                if (!bFrontierJatsDTD)
                {
                    this.ElementClean("//aff/label", false);
                }
                else
                {
                    this.ElementClean("//aff/label//sup", false);
                }
                this.AttributeAdd("//body//ext-link", new XAttribute("ext-link-type", "uri"));
                this.AttributeAdd("//back//ext-link", new XAttribute("ext-link-type", "uri"));

                bool bFrontiersSkipPMIDPreviousupdate = false;
                //string sFrontiersSkipPMIDPreviousupdate = "";// this._pathInfo.ClientPreferences.GetValue("XML_FrontiersSkipPMIDPreviousupdate", bFrontiersSkipPMIDPreviousupdate.ToString());
                //bool.TryParse(sFrontiersSkipPMIDPreviousupdate, out bFrontiersSkipPMIDPreviousupdate);
                if (bFrontiersSkipPMIDPreviousupdate)
                {
                    this.IncludeText("//ref//pub-id[@pub-id-type='pmid']", new Regex(@"^(, PMID: )$"), ExportXml.Position.FrontOutside);
                    foreach (XElement xPMID in this._doc.XPathSelectElements("//ref//pub-id[@pub-id-type='pmid']", this._nsm).ToList())
                    {
                        while (xPMID.PreviousNode != null && xPMID.PreviousNode.NodeType == XmlNodeType.Text)
                        {
                            XText text = xPMID.PreviousNode as XText;
                            xPMID.AddFirst(new XText(text.Value));
                            text.Remove();
                        }
                        //ExportXml_Common.TextReplace(xPMID, ", PMID: ", string.Empty, false);
                        // ExportXml_Common.TextReplace(xPMID, ", PMID: ", "PMID:", false);//186477 
                        xPMID.ReplaceWith(new XComment(this.GetOuterXML(xPMID)));
                    }
                }
                string xConfigText = "";// this._pathInfo.ClientPreferences.GetValue("XML_ChangeCitationAttribeBasedonUntaggedText", null);
                //186547 // 190469
                foreach (XElement xCitation in this._doc.XPathSelectElements("//citation", this._nsm).ToList())
                {
                    ExportXml_Common.TextReplace(xCitation, "DOI:", "doi:", false);

                    if (!IsCitationTaggedCompletely(xCitation))
                    {
                        XAttribute att = xCitation.Attribute("citation-type"); //212436 ::e408532
                        if (att != null)
                        {
                            xCitation.Attribute("citation-type").Value = "other";
                        }
                    }

                }
                if (bFrontiersSkipPMIDPreviousupdate)
                {
                    this.IncludeText("//ref//pub-id[@pub-id-type='pmid']", new Regex(@"^(.*?)$"), ExportXml.Position.FrontOutside);
                }

                foreach (XElement xPMID in this._doc.XPathSelectElements("//ref//etal", this._nsm).Reverse())
                {
                    xPMID.ReplaceWith(new XElement("etal"));
                }
                //187014
                foreach (XElement xIns in this._doc.XPathSelectElements("//aff//institution", this._nsm).ToList())
                {
                    if (xIns.Ancestors().ToList().Elements("division").FirstOrDefault() != null)
                    {
                        XElement xDiv = xIns.Ancestors().ToList().Elements("division").FirstOrDefault();
                        xDiv.RemoveAttributes();
                        // this.IncludeText("//aff//institution", new Regex(@"^(,\s?)$"), ExportXml.Position.FrontOutside);
                        this.IncludeText("//aff//institution", new Regex(@"^(, )$"), ExportXml.Position.FrontOutside, chkprevtext: true);
                        xIns.AddFirst(xDiv);
                        xDiv.Remove();
                    }
                }
                this.ElementClean("//institution/division", false);
                this.ElementRename("//aff//division", new XElement("institution"));
                string addrline = "addr-line";
                if (!bFrontierJatsDTD)
                {

                    foreach (XElement xCty in this._doc.XPathSelectElements("//aff", this._nsm).ToList())
                    {
                        XElement xCc = xCty.Descendants("country").FirstOrDefault();
                        if (xCc != null)
                        {
                            xCc.AddBeforeSelf(new XElement(addrline));
                        }
                        else
                        {
                            xCty.Add(new XElement(addrline));
                        }
                    }

                    foreach (XElement x1 in this._doc.XPathSelectElements(string.Format("//aff//{0}", addrline), this._nsm).ToList())
                    {
                        while (x1.PreviousNode != null && x1.PreviousNode.NodeType == XmlNodeType.Text)
                        {
                            XText text = x1.PreviousNode as XText;
                            x1.AddFirst(new XText(text.Value));
                            text.Remove();
                        }
                    }
                    foreach (XElement xAddr in this._doc.XPathSelectElements(string.Format("//aff//{0}", addrline), this._nsm).ToList())
                    {
                        ExportXml_Common.TextReplace(xAddr, ", ", string.Empty, false);
                        xAddr.Value = Regex.Replace(xAddr.Value, ", $", string.Empty);
                    }
                    foreach (XElement xIns in this._doc.XPathSelectElements("//aff//institution", this._nsm).ToList())
                        xIns.AddAfterSelf(new XText(", "));

                    foreach (XElement xIns in this._doc.XPathSelectElements("//aff//country", this._nsm).ToList())
                        xIns.AddBeforeSelf(new XText(", "));
                }
                else
                {
                    addrline = "city";
                    foreach (XElement xIns in this._doc.XPathSelectElements("//aff//institution", this._nsm).ToList())
                    {
                        if (xIns.NextNode != null && xIns.NextNode.NodeType == XmlNodeType.Text)
                        {
                            XText text = xIns.NextNode as XText;

                            if (Regex.IsMatch(text.Value, "^(,)$") && text.NextNode != null)
                            {
                                if (text.NextNode.NodeType == XmlNodeType.Text)
                                {
                                    XText text1 = text.NextNode as XText;
                                    if (Regex.IsMatch(text.Value, ",") && (Regex.IsMatch(text1.Value, "^( )$"))) continue;
                                    else if (Regex.IsMatch(text.Value, "^(,)$") && !(Regex.IsMatch(text1.Value, "^( )$"))) xIns.AddAfterSelf(new XText(" "));
                                }
                                else if (text.NextNode.NodeType == XmlNodeType.Element)
                                { xIns.AddAfterSelf(new XText(" ")); }
                            }
                            else if (!Regex.IsMatch(text.Value, ", "))
                            {
                                xIns.AddAfterSelf(new XText(", "));
                            }
                        }
                        else
                            xIns.AddAfterSelf(new XText(", "));
                    }
                    foreach (XElement xIns in this._doc.XPathSelectElements("//aff//city", this._nsm).ToList())
                    {
                        if (xIns.NextNode != null && xIns.NextNode.NodeType == XmlNodeType.Text)
                        {
                            XText text = xIns.NextNode as XText;
                            if (Regex.IsMatch(text.Value, "^(,)$") && text.NextNode != null)
                            {
                                if (text.NextNode.NodeType == XmlNodeType.Text)
                                {
                                    XText text1 = text.NextNode as XText;
                                    if (Regex.IsMatch(text.Value, "^(,)$") && (Regex.IsMatch(text1.Value, "^( )$"))) continue;
                                    else if (Regex.IsMatch(text.Value, "^(,)$") && !(Regex.IsMatch(text1.Value, "^( )$"))) xIns.AddAfterSelf(new XText(" "));
                                }
                                else if (text.NextNode.NodeType == XmlNodeType.Element)
                                { xIns.AddAfterSelf(new XText(" ")); }
                            }
                            else if (!Regex.IsMatch(text.Value, ", "))
                            {
                                xIns.AddAfterSelf(new XText(", "));
                            }
                        }
                        else xIns.AddAfterSelf(new XText(", "));
                    }
                    foreach (XElement xIns in this._doc.XPathSelectElements("//aff//state", this._nsm).ToList())
                    {
                        if (xIns.NextNode != null && xIns.NextNode.NodeType == XmlNodeType.Text)
                        {
                            XText text = xIns.NextNode as XText;
                            if (Regex.IsMatch(text.Value, "^(,)$") && text.NextNode != null)
                            {
                                if (text.NextNode.NodeType == XmlNodeType.Text)
                                {
                                    XText text1 = text.NextNode as XText;
                                    if (Regex.IsMatch(text.Value, "^(,)$") && (Regex.IsMatch(text1.Value, "^( )$"))) continue;
                                    else if (Regex.IsMatch(text.Value, "^(,)$") && !(Regex.IsMatch(text1.Value, "^( )$"))) xIns.AddAfterSelf(new XText(" "));
                                }
                                else if (text.NextNode.NodeType == XmlNodeType.Element)
                                { xIns.AddAfterSelf(new XText(" ")); }
                            }
                            else if (!Regex.IsMatch(text.Value, ", "))
                            {
                                xIns.AddAfterSelf(new XText(", "));
                            }
                        }
                        else xIns.AddAfterSelf(new XText(", "));
                    }

                    foreach (XElement xIns in this._doc.XPathSelectElements("//aff//country", this._nsm).ToList())
                    {
                        if (xIns.PreviousNode != null && xIns.PreviousNode.NodeType == XmlNodeType.Text)
                        {
                            XText text = xIns.PreviousNode as XText;
                            if (Regex.IsMatch(text.Value, "^( )$") && text.PreviousNode != null)
                            {
                                if (text.PreviousNode.NodeType == XmlNodeType.Text)
                                {
                                    XText text1 = text.PreviousNode as XText;
                                    if (Regex.IsMatch(text.Value, "^( )$") && (Regex.IsMatch(text1.Value, "^(,)$"))) continue;
                                    else if (Regex.IsMatch(text.Value, "^( )$") && !(Regex.IsMatch(text1.Value, "^(,)$"))) xIns.AddBeforeSelf(new XText(","));
                                }
                                else if (text.NextNode.NodeType == XmlNodeType.Element)
                                { xIns.AddBeforeSelf(new XText(",")); }
                            }
                            else if (!Regex.IsMatch(text.Value, ", "))
                            {
                                xIns.AddBeforeSelf(new XText(", "));
                            }
                        }
                        else xIns.AddBeforeSelf(new XText(", "));
                    }
                    //this.GetCountryCode(this._pathInfo.dbCountry, "//aff//country[not(@country)]", "country", "country", true); // Jai
                }
                #region 187014
                #endregion
                //188993 
                string sSurname = string.Empty;
                string Lastname = string.Empty;
                string temName = string.Empty;

                bool bchangeCollabintoOnBehalfOf = false;//274338 
                //string schangeCollabintoOnBehalfOf = "";// this._pathInfo.ClientPreferences.GetValue("XML_changeCollabintoOnBehalfOf", bchangeCollabintoOnBehalfOf.ToString());
                //bool.TryParse(schangeCollabintoOnBehalfOf, out bchangeCollabintoOnBehalfOf);
                XElement conele = this._doc.XPathSelectElements("//contrib-group", this._nsm).FirstOrDefault();
                if (bchangeCollabintoOnBehalfOf)
                {
                    //this.ElementRename("//contrib-group//collab", new XElement("on-behalf-of"), false);
                    foreach (XElement x1 in this._doc.XPathSelectElements("//contrib-group//collab", this._nsm).Where(r => (Regex.IsMatch(r.Value, "on behalf of", RegexOptions.IgnoreCase))))
                    {
                        XElement temp = new XElement("on-behalf-of");
                        XNode ln = x1.LastNode;
                        if (ln != null && ln.NodeType == XmlNodeType.Text)
                        {
                            XText txt = ln as XText;
                            if (Regex.IsMatch(txt.Value, @"^(\s*on behalf of)")) { txt.Value = Regex.Replace(txt.Value, @"^(\s*on behalf of\s*)", string.Empty, RegexOptions.IgnoreCase); }
                        }
                        temp.Add(x1.Nodes());
                        if (x1.Parent != null)
                        {
                            XElement x3p = x1.Parent;
                            if (x3p != null && x3p.Name.LocalName == "contrib")
                            {// x3p.ReplaceWith(temp);
                                x3p.Remove();
                            }
                            conele.Add(temp);
                        }
                        else { x1.ReplaceWith(temp); }
                        //  conele.Add(temp);
                    }

                }
                if (this._doc.XPathSelectElements("//contrib-group//contrib/name/surname |//contrib-group//contrib/collab", this._nsm).Select(x => x.Value).ToList().Count > 0)
                { sSurname = this._doc.XPathSelectElements("//contrib-group//contrib/name/surname | //contrib-group//contrib/collab", this._nsm).Select(x => x.Value).ToList().Cast<string>().Aggregate((x, y) => x + ", " + y); }


                //67641
                if (sSurname != null && !string.IsNullOrEmpty(sSurname) && Regex.IsMatch(sSurname, ", "))
                {
                    Lastname = Regex.Match(sSurname, @"(\,)[^\,]*$").Value;
                    temName = Lastname.Replace(", ", " and ");
                    sSurname = Regex.Replace(sSurname, Lastname + "$", temName);//231410
                }
                XElement xCopyYear = this._doc.XPathSelectElement("//permissions/copyright-year", this._nsm);
                XElement xCopyState = this._doc.XPathSelectElement("//permissions/copyright-statement", this._nsm);
                if (xCopyYear != null && xCopyState != null && sSurname != string.Empty)
                {
                    //xCopyState.Value = "Copyright " + char.ConvertFromUtf32(169) + " " + xCopyYear.Value + " " + sSurname;
                    xCopyState.Value = "Copyright " + char.ConvertFromUtf32(169) + " " + xCopyYear.Value + " " + sSurname + ".";//197716 
                }
                XElement xCopyHolder = this._doc.XPathSelectElement("//permissions/copyright-holder", this._nsm);
                if (xCopyHolder != null && sSurname != string.Empty)
                {
                    xCopyHolder.Value = sSurname;
                }
                //content-type="footnotes"
                this.AttributeRemove("//article/back/fn-group", "content-type");
                if (!bFrontierJatsDTD)
                {
                    this.ElementClean("//fn-group/fn/label[child::sup]", false);
                }
                else
                {
                    this.ElementClean("//fn-group/fn//label//sup", false);
                }
                foreach (XElement x1 in this._doc.XPathSelectElements("//back//fn-group//fn/p[1]", this._nsm).ToList())
                {
                    XElement elemnt1 = x1.Parent.Descendants("sup").FirstOrDefault();
                    if (elemnt1 != null)
                    {
                        x1.AddFirst(elemnt1);
                        elemnt1.Remove();
                    }
                }
                this.AttributeRemove("//aff/institution", "id");
                foreach (XElement x1 in this._doc.XPathSelectElements("//article-meta/article-id|//journal-meta/journal-id", this._nsm).ToList())
                {
                    while (x1.PreviousNode != null && x1.PreviousNode.NodeType == XmlNodeType.Text)
                    {
                        XText text = x1.PreviousNode as XText;
                        text.Remove();
                    }
                }
                this.ElementClean("//dir");
                if (bFrontierJatsDTD)
                {
                    XElement x1 = this._doc.XPathSelectElements("//article-meta/article-id").FirstOrDefault();
                    if (x1 != null)
                    {
                        XElement version = new XElement("article-version", new XAttribute("article-version-type", "Version of Record"), new XAttribute("vocab", "NISO-RP-8-2008"));

                        x1.AddAfterSelf(version);
                    }
                }

                if (!bFrontierJatsDTD)
                {
                    //218427
                    this.ElementRename("//article-meta//corresp//uri[text()[contains(translate(., 'ABCDEFGHIJKLMNOPQRSTUVWXYZ', 'abcdefghijklmnopqrstuvwxyz'),'orcid.org')]]", new XElement("ext-link", new XAttribute("ext-link-type", "uri")), true);
                    this.ElementRename("//article-meta//author-notes//fn//uri[text()[contains(translate(., 'ABCDEFGHIJKLMNOPQRSTUVWXYZ', 'abcdefghijklmnopqrstuvwxyz'),'orcid.org')]]", new XElement("ext-link", new XAttribute("ext-link-type", "uri")), true);
                }
                //foreach(XElement xCorr in this._doc.XPathSelectElements("//article-meta/corresp/uri[text()[contains('orcid.org')]]", this._nsm).ToList())
                //{
                //    xCorr.
                //}                
                
                bool bremovesecforGraphicalAbstract = true; //FRON-1182  as per mail request 
                //string sremovesecforGraphicalAbstract = "";// this._pathInfo.ClientPreferences.GetValue("XML_RemoveSecforGraphicalAbstract", bremovesecforGraphicalAbstract.ToString());
                //bool.TryParse(sremovesecforGraphicalAbstract, out bremovesecforGraphicalAbstract);
                if (bremovesecforGraphicalAbstract)
                {
                    XElement xElesec = this._doc.XPathSelectElement("//abstract[@abstract-type='graphical']/sec");
                    if (xElesec != null)
                    {
                        xElesec.ReplaceWith(xElesec.Nodes());
                    }
                }
                if (bFrontierJatsDTD)
                {
                    foreach (XElement xElesec in this._doc.XPathSelectElements("//abstract[@abstract-type='graphical']//p[not(ancestor::fig or descendant::fig)]"))
                    {

                        if (xElesec != null && !string.IsNullOrEmpty(xElesec.Value))
                        {
                            XElement ele = new XElement("p", new XElement("fig", new XElement("caption", xElesec)));
                            xElesec.ReplaceWith(ele);
                        }
                        else if (xElesec != null && string.IsNullOrEmpty(xElesec.Value))
                        {
                            XElement ele = new XElement("p", new XElement("fig", xElesec.Nodes()));
                            xElesec.ReplaceWith(ele);
                        }
                    }
                    foreach (XElement elec in this._doc.XPathSelectElements("//abstract[@abstract-type='graphical']//p//fig//caption"))
                    {
                        XElement ele1 = elec.XPathSelectElement("//graphic");
                        if (ele1 != null)
                        {
                            elec.AddAfterSelf(ele1);
                            ele1.Remove();
                        }
                    }
                    // this.ElementClean("//list[@list-type='bullet' or @list-type='order' or @list-type='alpha-lower' or @list-type='alpha-upper' or @list-type='roman-lower']/list-item/label", true);//or @list-type='simple'
                    this.ElementCoverAbove("//boxed-text//title", new XElement("caption"));
                    //XElement mSubjGrp = this._doc.XPathSelectElement("//subj-group[@subj-group-type='heading']");
                    //XElement dJour_ID = aMeta.XPathSelectElement("//article-categories//subj-group[@subj-group-type='article-type']//subject");
                    //if (dJour_ID != null && mSubjGrp != null)
                    //{
                    //    mSubjGrp.ReplaceNodes(new XElement("subject", dJour_ID.Value));
                    //}
                }

                bool bSupSecID = false;
                //string sSupSecID = "";// this._pathInfo.ClientPreferences.GetValue("XML_SupSecID", bSupSecID.ToString());
                //bool.TryParse(sSupSecID, out bSupSecID);
                if (bSupSecID)
                {
                    XElement xEleMat = this._doc.XPathSelectElement("//sec[@sec-type='supplementary-material']//supplementary-material");
                    if (xEleMat != null)
                    {
                        XElement xElesupMat = this._doc.XPathSelectElement("//sec[@sec-type='supplementary-material']");
                        if (xElesupMat != null)
                        {
                            xElesupMat.Attribute("id").Remove();
                        }
                    }
                    else
                    {
                        XElement xElesupSM = this._doc.XPathSelectElement("//sec[@sec-type='supplementary-material' and @id='SM1']");
                        if (xElesupSM != null)
                        {
                            xElesupSM.Add(new XAttribute("supid", xElesupSM.Attribute("id").Value));
                        }
                    }
                    this.SequentialID(ref IDs, ref UsedID, "//sec[@sec-type='supplementary-material']", "id", "Sec{0}", all, sCount, inc);

                    XElement xElesup = this._doc.XPathSelectElement("//sec[@sec-type='supplementary-material' and @supid='SM1']");
                    if (xElesup != null && xElesup.Attribute("id") != null)
                    {
                        foreach (XElement xEle in this._doc.XPathSelectElements("//xref[@rid='SM1']", this._nsm))
                        {
                            xEle.Attribute("rid").Value = xElesup.Attribute("id").Value;
                        }
                    }

                    this.AttributeRemove("//sec[@sec-type='supplementary-material' and @supid]", "supid");

                }


                #region xref
                foreach (XElement xref in this._doc.XPathSelectElements("//xref[@rid and not(@ref-type)]", this._nsm))
                {
                    xref.SetAttributeValue("ref-type", this.GetRefType(xref.Attribute("rid")));
                }
                #endregion



                foreach (XElement xCorr in this._doc.XPathSelectElements("//contrib-group/contrib[@corresp='yes']//surname", this._nsm).ToList())
                {
                    XElement CorP = xCorr.Parent;
                    XElement xrefC = CorP.Parent.Descendants("xref").FirstOrDefault();
                    if (xrefC != null)
                    {
                        XElement exRef = CorP.Parent.Descendants().OfType<XElement>().Where(r => r.Name.LocalName == "xref" && r.Attribute("ref-type") != null && r.Attribute("ref-type").Value == "corresp").FirstOrDefault();
                        if (exRef != null)
                        {
                            foreach (XElement aucor in this._doc.XPathSelectElements("//author-notes/corresp", this._nsm).ToList())
                            {
                                if (Regex.IsMatch(aucor.ToString(), xCorr.Value))
                                {
                                    if (aucor.Attribute("id") != null)
                                    {
                                        string ID = aucor.Attribute("id").Value;
                                        exRef.Attribute("rid").Value = ID;
                                        break;
                                    }
                                }
                            }
                        }
                    }
                }


                foreach (XElement xFig in this._doc.XPathSelectElements("//xref[@ref-type='fig']", this._nsm).ToList())
                {
                    string rID = string.Empty;
                    if (xFig.Value != null && Regex.IsMatch(xFig.Value, @"figures [0-9]+[a-z](–)([a-z])", RegexOptions.IgnoreCase))
                    {
                        if (xFig.Attribute("rid") != null)
                            rID = xFig.Attribute("rid").Value;
                        if (rID != string.Empty)
                        {
                            XElement xFig1 = new XElement("xref", xFig.Value.Split(new char[] { '–' })[0]);
                            xFig1.Add(new XAttribute("rid", rID));
                            xFig1.Add(new XAttribute("ref-type", "fig"));
                            XElement xFig2 = new XElement("xref", xFig.Value.Split(new char[] { '–' })[1]);
                            xFig2.Add(new XAttribute("rid", rID));
                            xFig2.Add(new XAttribute("ref-type", "fig"));
                            if (xFig1 != null && xFig2 != null)
                            {
                                xFig.AddAfterSelf(xFig1);
                                xFig1.AddAfterSelf(xFig2);
                                xFig1.AddAfterSelf(new XText("–"));
                                xFig.Remove();
                            }

                        }
                        //
                    }
                }
                // doi comma issue //188996 
                foreach (XElement xCitation in this._doc.XPathSelectElements("//citation[@citation-type='journal']", this._nsm).ToList())
                {

                    if (xCitation.LastNode != null && xCitation.LastNode.PreviousNode != null && xCitation.LastNode.PreviousNode.NodeType == XmlNodeType.Element)
                    {
                        XElement xDoi = XElement.Load(xCitation.LastNode.PreviousNode.CreateReader());
                        if (xCitation.LastNode.NodeType == XmlNodeType.Text && xCitation.LastNode.ToString() == "," && xDoi.Name.LocalName == "pub-id" && xDoi.HasAttributes && xDoi.Attribute("pub-id-type").Value == "doi")
                        {
                            xCitation.LastNode.Remove();
                        }
                    }

                }

                #region 67682 :: Prema
                foreach (XElement xFig in this._doc.XPathSelectElements("//xref[@ref-type='fig']", this._nsm).ToList())
                {
                    string rID = string.Empty;
                    List<string> listFig = new List<string>();
                    XElement xFig1 = null;
                    XElement xFigDummy = new XElement("Dummy");
                    if (xFig.Value != null && Regex.IsMatch(xFig.Value, @"Figures[.]? ([0-9]+[a-z]?),\s?(([0-9]+)?[a-z]?)+", RegexOptions.IgnoreCase))
                    {
                        string delimiter = Regex.Match(xFig.Value, @"Figures[.]? ([0-9]+[a-z]?)(?<getdelimiter>,\s?)(([0-9]+)?[a-z]?)+", RegexOptions.IgnoreCase).Groups["getdelimiter"].Value;
                        if (!Regex.IsMatch(xFig.Value, @"(-|and|&)", RegexOptions.IgnoreCase))
                        {
                            if (xFig.Attribute("rid") != null)
                                rID = xFig.Attribute("rid").Value;
                            if (rID != string.Empty && !string.IsNullOrEmpty(delimiter))
                            {
                                //string[] FigPart = xFig.Value.Split(',');
                                listFig.AddRange(xFig.Value.Split(',').ToList());
                                if (listFig.Count() > 0)
                                {
                                    xFig1 = new XElement("xref", listFig[0]);
                                    xFig1.Add(new XAttribute("rid", rID));
                                    xFig1.Add(new XAttribute("ref-type", "fig"));
                                    //xFig.AddAfterSelf(xFig1);
                                    xFigDummy.Add(xFig1);
                                    // 243457
                                    xFigDummy.Add(new XText(delimiter));
                                }

                                foreach (string Figs in listFig)
                                {
                                    if (Figs != listFig[0])
                                    {
                                        //XElement xFig2 = new XElement("xref", Figs.Trim());
                                        //xFig2.Add(new XAttribute("rid", rID));
                                        //xFig2.Add(new XAttribute("ref-type", "fig"));
                                        ////xFig1.Add(xFig2);
                                        ////xFig1.Add(new XText(delimiter));
                                        //xFig1.AddAfterSelf(xFig2);
                                        //xFig1.AddAfterSelf(new XText(delimiter));

                                        //243457 
                                        XElement xFig2 = new XElement("xref", Figs.Trim());
                                        xFig2.Add(new XAttribute("rid", rID));
                                        xFig2.Add(new XAttribute("ref-type", "fig"));
                                        xFigDummy.Add(xFig2);
                                        if (listFig.IndexOf(Figs) != listFig.Count - 1) xFigDummy.Add(new XText(delimiter));
                                    }
                                }
                                xFig.AddAfterSelf(xFigDummy);
                                xFig.Remove();
                                this.ElementClean("//Dummy", false);
                            }
                        }
                    }
                }
                #endregion
                if (!bFrontierJatsDTD)
                {
                    this.ElementClean("//author-notes/corresp/label", false);//67857  
                }
                //fn[@fn-type='other']  

                string fntxt = "";
                foreach (XElement xFn in this._doc.XPathSelectElements("//author-notes//fn[@id]", this._nsm).ToList())
                {
                    fntxt = xFn.Attribute("id").Value;
                    xFn.Attribute("id").Remove();
                    xFn.Add(new XAttribute("id", fntxt));
                }

                bool bTableFnGroup = true;
                //string sTableFnGroup = "";// this._pathInfo.ClientPreferences.GetValue("XML_TableFnGroup", bTableFnGroup.ToString());
                //bool.TryParse(sTableFnGroup, out bTableFnGroup);
                if (bTableFnGroup && this._client.ToUpper() == "FRONTIERS")
                {
                    this.ElementClean("//table//xref[@ref-type='table-fn' and not(child::sup)]");
                }

                //198651
                string sUpdNewAbbRulesBasedonHeading = "";// this._pathInfo.ClientPreferences.GetValue("XML_UpdNewAbbRulesBasedonHeading", "(List of )?abbreviations?");
                if (!string.IsNullOrEmpty(sUpdNewAbbRulesBasedonHeading))
                {
                    XElement deflist = this._doc.XPathSelectElements("//def-list//title", this._nsm).Where(a => Regex.IsMatch(a.Value.TrimStart(), sUpdNewAbbRulesBasedonHeading, RegexOptions.IgnoreCase)).FirstOrDefault();

                    if (deflist != null)
                    {
                        bool bUpdNewAbbRules = false;
                        string sUpdNewAbbRules = "";// this._pathInfo.ClientPreferences.GetValue("XML_UpdNewAbbRules", bUpdNewAbbRules.ToString());
                        bool.TryParse(sUpdNewAbbRules, out bUpdNewAbbRules);

                        bool can = false;
                        if (bUpdNewAbbRules)
                        {
                            foreach (XElement deflist1 in this._doc.XPathSelectElements("//def-list", this._nsm))
                            {
                                XElement E1 = deflist1.Descendants().Where(a => (a.Name.LocalName == "title") && Regex.IsMatch(a.Value.TrimStart(), sUpdNewAbbRulesBasedonHeading, RegexOptions.IgnoreCase)).FirstOrDefault();
                                if (E1 != null)
                                {
                                    if (deflist1.XPathSelectElements("//def-item", this._nsm).Count() >= 20)
                                        can = true;
                                }
                            }
                        }
                        else
                        {
                            can = true;
                        }
                        if (can)
                        {
                            this.AttributeRemove("//def-item//term[@id]", "id");
                            XElement back = this._doc.XPathSelectElement("//back", this._nsm);
                            if (back != null)
                            {
                                XElement glo = new XElement("glossary");
                                glo.Add(deflist.Parent);
                                back.AddFirst(glo);

                                deflist.Parent.Remove();
                            }
                        }
                        else
                        {

                            foreach (XElement deflist1 in this._doc.XPathSelectElements("//def-list", this._nsm))
                            {
                                XElement E1 = deflist1.Descendants().Where(a => (a.Name.LocalName == "title") && Regex.IsMatch(a.Value.TrimStart(), sUpdNewAbbRulesBasedonHeading, RegexOptions.IgnoreCase)).FirstOrDefault();
                                if (E1 != null)
                                {
                                    this.ElementRename(deflist1, new XElement("fn-groupabb"));
                                    break;
                                }
                            }

                            XElement back = this._doc.XPathSelectElement("//ref-list", this._nsm);
                            if (back != null)
                            {
                                XElement glo = new XElement("fn", new XAttribute("fn-type", "abbr"), new XElement("p"));
                                XElement fnabb = this._doc.XPathSelectElement("//fn-groupabb", this._nsm);
                                fnabb.Add(glo);
                                glo = this._doc.XPathSelectElement("//fn[@fn-type='abbr']/p", this._nsm);
                                int i = 0, j = this._doc.XPathSelectElements("//fn-groupabb/def-item").Count();
                                foreach (XElement xTem in this._doc.XPathSelectElements("//fn-groupabb/def-item").ToList())
                                {
                                    i++;
                                    if (xTem.Descendants("term").FirstOrDefault() != null && xTem.Descendants("def").FirstOrDefault().Value != null)
                                    {
                                        if (i == j)
                                        { glo.Add(string.Format("{0}, {1}.", xTem.Descendants("term").FirstOrDefault().Value, xTem.Descendants("def").FirstOrDefault().Value)); }
                                        else { glo.Add(string.Format("{0}, {1}; ", xTem.Descendants("term").FirstOrDefault().Value, xTem.Descendants("def").FirstOrDefault().Value)); }
                                        xTem.Remove();
                                    }
                                }
                                this.ElementClean("//fn[@fn-type='abbr']//def-item/term");
                                this.ElementClean("//fn[@fn-type='abbr']//def-item/def");
                                this.ElementClean("//fn[@fn-type='abbr']//def-item/p");
                                this.ElementClean("//fn[@fn-type='abbr']//def-item");

                                if (bFrontierJatsDTD)
                                {
                                    if (this._doc.XPathSelectElements("//back/fn-group", this._nsm) != null)
                                    {
                                        back = this._doc.XPathSelectElements("//back/fn-group", this._nsm).LastOrDefault();

                                    }
                                    back.AddAfterSelf(fnabb);
                                }
                                else
                                    back.AddBeforeSelf(fnabb);
                                fnabb.Remove();
                                this.ElementRename("//fn-groupabb", new XElement("fn-group"));
                                if (bFrontierJatsDTD)
                                {
                                    //this.ElementRename("//fn-group//title[text()='Abbreviations']", new XElement("label"));
                                    //this.ElementRename("//fn-group//title[text()='List of abbreviations']", new XElement("label"));
                                    foreach (XElement deflist1 in this._doc.XPathSelectElements("//fn-group//title", this._nsm).Where(a => Regex.IsMatch(a.Value.TrimStart(), sUpdNewAbbRulesBasedonHeading, RegexOptions.IgnoreCase)))
                                    {
                                        XElement E1 = new XElement("label");
                                        E1.Add(deflist1.Nodes());
                                        deflist1.ReplaceWith(E1);
                                        break;
                                    }
                                    foreach (XElement ele in this._doc.XPathSelectElements("//fn-group//label").Where(a => Regex.IsMatch(a.Value.TrimStart(), sUpdNewAbbRulesBasedonHeading, RegexOptions.IgnoreCase)))
                                    {
                                        XNode nextnode = ele.NextNode;
                                        if (nextnode != null && nextnode.NodeType == XmlNodeType.Element)
                                        {
                                            XElement nex = nextnode as XElement;
                                            if (nex != null && nex.Name.LocalName == "fn")
                                            {
                                                nex.AddFirst(ele);
                                                ele.Remove();
                                            }
                                        }
                                    }
                                    this.SequentialID(ref IDs, ref UsedID, "//fn-group//fn[@fn-type='abbr']", "id", "abbrev{0}", all, sCount, inc, removeExistingId: true);
                                }
                            }
                        }
                    }
                }

                //236341 
                foreach (XElement cit in this._doc.XPathSelectElements("//citation[@citation-type='other']//comment/ext-link[@ext-link-type='uri'] |//citation[@citation-type='other']//ext-link[@ext-link-type='uri']").ToList())
                {
                    XElement xCit = null;
                    if (cit.Parent.Name.LocalName == "comment")
                    {
                        xCit = cit.Parent.Parent;
                    }
                    else
                    {
                        xCit = cit;
                    }

                    if (xCit.Value.ToLower().Contains("available online at") || xCit.Value.ToLower().Contains("accessed"))
                    {
                        xCit.SetAttributeValue("citation-type", "web");
                    }
                }



                this.OrderIdenticalElementsBasedOnAttribute("//back/sec", "sec-type", new Dictionary<Regex, int>() { { new Regex("^(funding-information)$"), 1 }, { new Regex("^(COI-statement)$"), 2 }, { new Regex("^(ai-statement)$"), 3 }, { new Regex("^(disclaimer)$"), 4 }, { new Regex("^(supplementary-material)$"), 5 }, }, 1);

                this.OrderAttribute("//sec", new List<XName> { "sec-type", "id" });
                if (!bFrontierJatsDTD)
                { this.OrderElement("//back", new List<XName> { "supplementary-material", "fn-group", "ref-list", "app", "app-group", "glossary" }); }
                else
                {
                    //    this.OrderIdenticalElementsBasedOnAttribute("//back/fn-group", "order", new Dictionary<Regex, int>() { { new Regex("^(1)$"), 1 }, { new Regex("^(2)$"), 2 }, { new Regex("^(3)$"), 3 }, }, 1);
                    this.OrderElement("//back", new List<XName> { "supplementary-material", "ref-list", "fn-group", "app", "app-group", "glossary" });
                }

                bool bFrontiersPlacementforBack = true;
                //string sFrontiersPlacementforBack = "";// this._pathInfo.ClientPreferences.GetValue("XML_FrontiersPlacementforBackElements", bFrontiersPlacementforBack.ToString());
                //bool.TryParse(sFrontiersPlacementforBack, out bFrontiersPlacementforBack);
                if (bFrontiersPlacementforBack)
                {
                    XElement xack = this._doc.XPathSelectElement("//back//ack", this._nsm);
                    XElement xCOI = this._doc.XPathSelectElement("//back//sec[@sec-type='COI-statement']", this._nsm);
                    if (xack != null && xCOI != null)
                    {
                        xack.AddAfterSelf(xCOI);
                        xCOI.Remove();
                    }
                }

                bool bRetainFundingSection = true;
                //string sRetainFundingSection = "";// this._pathInfo.ClientPreferences.GetValue("XML_RetainFundinginSectionHavingGraphic", bRetainFundingSection.ToString());
                //bool.TryParse(sRetainFundingSection, out bRetainFundingSection);
                if (bRemoveFundingSection && bFrontierJatsDTD)
                {
                    if (bRetainFundingSection) this.ElementRename("//sec[@sec-type='funding-information']//inline-graphic", new XElement("graphic"));

                    XElement delele = this._doc.XPathSelectElements("//sec[@sec-type='funding-information']", this._nsm).Reverse().FirstOrDefault();
                    if (delele != null)
                    {

                        XElement element = this._doc.XPathSelectElement("//article-meta//funding-group");
                        XElement xgraele = null;
                        if (bRetainFundingSection) xgraele = delele.Descendants("graphic").FirstOrDefault();
                        XElement xele = new XElement("funding-statement");
                        if (element != null && xgraele == null)
                        {
                            xele.Add(delele.Nodes());
                            element.Add(xele);
                            //this.ElementClean("//article-meta//funding-group//funding-statement//title", true, querymove: true); //Jai
                            foreach (XElement elements in this._doc.XPathSelectElements("//article-meta//funding-group//p"))
                            {
                                elements.ReplaceWith(elements.Nodes());
                            }
                            delele.Remove();
                        }
                        else if (xgraele != null)
                        {
                            this.CleanEmptyElement("//article-meta//funding-group", true);
                            foreach (XElement Xdisp in this._doc.XPathSelectElements("//sec[@sec-type='funding-information']//p/graphic", this._nsm))
                            {
                                Xdisp.Parent.AddAfterSelf(Xdisp);
                                Xdisp.Remove();
                            }
                        }
                    }
                }

                this.SequentialID(ref IDs, ref UsedID, "//sec", "id", "sec{0:0}", all, 1, inc, child: "label", removeChild: false);


                bool bNewSupplMatId = false;
                //string sNewSupplMatId = "";// this._pathInfo.ClientPreferences.GetValue("XML_NewSupplMatId", bNewSupplMatId.ToString());
                //bool.TryParse(sNewSupplMatId, out bNewSupplMatId);
                if (bNewSupplMatId)
                {
                    this.SequentialID(ref IDs, ref UsedID, "//sec[not(@sec-type='supplementary-material')]", "id", "sec{0}", all, sCount, inc);
                }
                else
                {
                    XElement xeleSupp = this._doc.XPathSelectElement("//sec[@sec-type='supplementary-material' and @id]");
                    if (xeleSupp != null && xeleSupp.Attribute("id") != null)
                    {
                        XElement xele = this._doc.XPathSelectElement("//xref[@rid='" + xeleSupp.Attribute("id").Value + "']");
                        if (xele != null)
                            xeleSupp.Add(new XAttribute("rid", xeleSupp.Attribute("id").Value));

                    }
                    if (bFrontierJatsDTD)
                    {
                        this.SequentialID(ref IDs, ref UsedID, "//sec[not(parent::abstract)]", "id", "sec{0}", all, sCount, inc);
                    }
                    else
                    {
                        //this.SequentialID(ref IDs, ref UsedID, "//sec", "id", "sec{0}", all, sCount, inc);
                    }

                    XElement xeleSuppNew = this._doc.XPathSelectElement("//sec[@sec-type='supplementary-material' and @rid]");

                    if (xeleSuppNew != null)
                    {

                        foreach (XElement xele in this._doc.XPathSelectElements("//xref[@rid='" + xeleSuppNew.Attribute("rid").Value + "']"))
                        {
                            xele.Attribute("rid").Value = xeleSuppNew.Attribute("id").Value;
                        }
                        xeleSuppNew.Attribute("rid").Remove();
                    }
                }


                bool bRemoveSectionLabelEndPeriod = false;//200032
                //string sRemoveSectionLabelEndPeriod = "";// this._pathInfo.ClientPreferences.GetValue("XML_RemoveSectionLabelEndPeriod", bRemoveSectionLabelEndPeriod.ToString());
                //bool.TryParse(sRemoveSectionLabelEndPeriod, out bRemoveSectionLabelEndPeriod);
                if (bRemoveSectionLabelEndPeriod)
                {
                    this.CleanSpace("//body//sec//label[not(ancestor::table)]", ExportXml.Position.BackInside, true, @"[\.]");
                }


                string sAddDefaultParaInGenerativeAI = "";// this._pathInfo.ClientPreferences.GetValue("XML_AddDefaultParaInGenerativeAI", string.Empty);
                if (!string.IsNullOrEmpty(sAddDefaultParaInGenerativeAI))
                {

                    XElement generativeAiStatementSection = this._doc.Descendants("sec")
                                                     .FirstOrDefault(sec =>
                                                     {
                                                         XElement titleElement = sec.Element("title");
                                                         return titleElement != null && Regex.IsMatch(titleElement.Value, @"^\s*(Generative AI( statements?)?)", RegexOptions.IgnoreCase);
                                                     });
                    // If the section is found, add the new paragraph
                    if (generativeAiStatementSection != null)
                    {
                        generativeAiStatementSection.Add(XElement.Parse(sAddDefaultParaInGenerativeAI));
                        //    Console.WriteLine("New paragraph added to 'Generative AI statement' section.");
                    }
                }

                bool bAddAttForGraphic = true;
                //string sAddAttForGraphic = "";// this._pathInfo.ClientPreferences.GetValue("XML_AddAttForGraphic", bAddAttForGraphic.ToString());
                //bool.TryParse(sAddAttForGraphic, out bAddAttForGraphic);
                if (bAddAttForGraphic)
                {
                    foreach (XElement element in this._doc.XPathSelectElements("//graphic[@xlink:href]|//inline-graphic[@xlink:href]", this._nsm))
                    {
                        XAttribute attribute = element.Attribute("mimetype");
                        if (attribute == null)
                        {
                            element.SetAttributeValue("mimetype", "image");
                        }
                        XAttribute attrimime = element.Attribute("mime-subtype");
                        if (attrimime == null)
                        {
                            element.SetAttributeValue("mime-subtype", "tiff");
                        }
                    }
                }
                if (bFrontierJatsDTD)
                {
                    foreach (XElement ele in this._doc.XPathSelectElements("//statement//label").Where(a => Regex.IsMatch(a.Value.TrimStart(), "Algorithm", RegexOptions.IgnoreCase)))
                    {
                        XElement parent = null;
                        if (ele.Parent != null) { parent = ele.Parent; }
                        while (parent != null)
                        {
                            if (parent != null && (parent.Name.LocalName == "statement"))
                            { parent.SetAttributeValue("content-type", "algorithm"); break; }
                            else if (parent.Parent != null) { parent = parent.Parent; continue; }
                            else parent = null;
                        }
                    }
                    this.ElementMerge("//statement/p");
                    this.SequentialID(ref IDs, ref UsedID, "//statement[@content-type='algorithm']", "id", "algo{0}", all, sCount, inc);
                    this.ElementRename("//author-notes//fn//p//sup", new XElement("label"));

                    this.MoveUp("//author-notes//fn//p//label", "p", MoveType.Before);
                    //        this.IncludeText("//aff//institution", new Regex(@"^(, )$"), ExportXml.Position.FrontOutside);
                    this.ElementMerge("//aff//institution", regexTextConnectors: @"^[, ]*$");

                    bool bRelatedObjectClinicalTrialRegistration = false;
                    //string sRelatedObjectClinicalTrialRegistration = "";// this._pathInfo.ClientPreferences.GetValue("XML_RelatedObjectClinicalTrialRegistration", bRelatedObjectClinicalTrialRegistration.ToString());
                    //bool.TryParse(sRelatedObjectClinicalTrialRegistration, out bRelatedObjectClinicalTrialRegistration);
                    if (bRelatedObjectClinicalTrialRegistration)
                    {
                        XElement eleCRC = this._doc.XPathSelectElements("//abstract//title").Where(a => Regex.IsMatch(a.Value.TrimStart(), "Clinical trial registration", RegexOptions.IgnoreCase)).FirstOrDefault();

                        if (eleCRC != null && eleCRC.Parent != null)
                        {
                            XElement eleCRCparent = eleCRC.Parent;
                            XElement ele = eleCRCparent.Descendants("p").FirstOrDefault();
                            if (ele != null)
                            {
                                Match m = Regex.Match(ele.Value, @"[A-Z]+\d{8,}");
                                if (m.Success)
                                {
                                    string number = m.Value;
                                    if (!string.IsNullOrEmpty(number))
                                    {
                                        XElement elclinic = new XElement("related-object", new XAttribute("source-type", "clinical-trials-registry"), new XAttribute("source-id", "ClinicalTrials.gov"), new XAttribute("source-id-type", "registry-name"),
                               new XAttribute("document-id", number), new XAttribute("document-id-type", "clinical-trial-number"),
                               new XAttribute(this._xlink + "href", string.Format("https://clinicaltrials.gov/show/{0}", number)), string.Format("This study is registered with ClinicalTrials.gov as {0}", number));
                                        ele.ReplaceWith(elclinic);
                                        this.SequentialID(ref IDs, ref UsedID, "//related-object", "id", "RO{0}", all, sCount, inc);
                                    }
                                }
                            }
                        }
                    }
                    try
                    {
                        XElement elCRC = this._doc.XPathSelectElements("//abstract//title").Where(a => Regex.IsMatch(a.Value.TrimStart(), "(Clinical trial registration|Systematic review registration)", RegexOptions.IgnoreCase)).FirstOrDefault();
                        if (elCRC != null && elCRC.Parent != null)
                        {
                            XElement eleCRparent = elCRC.Parent;
                            XElement ele = eleCRparent.Descendants("uri").FirstOrDefault();
                            if (ele != null)
                            {
                                this.ElementRename(ele, new XElement("ext-link", new XAttribute("ext-link-type", "uri")));

                            }
                        }
                    }
                    catch (Exception ex)
                    {

                    }
                    this.ElementRename("//citation", new XElement("mixed-citation"), mappingAttributes: new Dictionary<XName, XName>() { { "citation-type", "publication-type" } });
                    string sEditorial = "";// this._pathInfo.ClientPreferences.GetValue("NotesElementForEditorial", string.Empty);
                    if (!string.IsNullOrEmpty(sEditorial))
                    {
                        XElement pedi = this._doc.XPathSelectElements("//front/p").Where(a => Regex.IsMatch(a.Value.TrimStart(), string.Format("^({0})", sEditorial), RegexOptions.IgnoreCase)).FirstOrDefault();
                        if (pedi != null)
                        {
                            XElement elenot = new XElement("notes", new XAttribute("notes-type", "frontiers-research-topic"), pedi);
                            XElement front = this._doc.XPathSelectElement("//front");
                            if (front != null)
                            {
                                front.Add(elenot);
                                pedi.Remove();
                            }
                        }
                    }

                    bool bRemoveHTTPSInDOI = false;
                    //string sRemoveHTTPSInDOI = "";// this._pathInfo.ClientPreferences.GetValue("RemoveHTTPSInDOI", bRemoveHTTPSInDOI.ToString());
                    //bool.TryParse(sRemoveHTTPSInDOI, out bRemoveHTTPSInDOI);
                    if (bRemoveHTTPSInDOI)
                    {
                        List<XElement> xdoi = this._doc.XPathSelectElements("//mixed-citation//pub-id[@pub-id-type='doi']").ToList();
                        foreach (XElement di in xdoi)
                        {
                            if (Regex.IsMatch(di.Value, @"https://doi.org/", RegexOptions.IgnoreCase))
                            {
                                di.Value = Regex.Replace(di.Value, @"https://doi.org/", "", RegexOptions.IgnoreCase);
                            }
                        }
                    }

                    bool bMoveDispFormulaFromPara = true;
                    //string sMoveDispFormulaFromPara = "";// this._pathInfo.ClientPreferences.GetValue("XML_MoveDispFormulaFromPara", bMoveDispFormulaFromPara.ToString());
                    //bool.TryParse(sMoveDispFormulaFromPara, out bMoveDispFormulaFromPara);
                    if (bMoveDispFormulaFromPara)
                    {
                        //foreach (XElement Xdisp in this._doc.XPathSelectElements("//p/disp-formula", this._nsm))
                        foreach (XElement Xdisp in this._doc.XPathSelectElements("//p/disp-formula", this._nsm).Reverse().ToList())
                        {
                            Xdisp.Parent.AddAfterSelf(Xdisp);
                            Xdisp.Remove();
                        }
                    }

                    bool bMoveListFromPara = true;
                    //string sMoveListFromPara = "";// this._pathInfo.ClientPreferences.GetValue("XML_MoveListFromPara", bMoveListFromPara.ToString());
                    //bool.TryParse(sMoveListFromPara, out bMoveListFromPara);
                    if (bMoveListFromPara)
                    {
                        //foreach (XElement Xdisp in this._doc.XPathSelectElements("//p/list", this._nsm))
                        foreach (XElement Xdisp in this._doc.XPathSelectElements("//p/list", this._nsm).Reverse().ToList())
                        {
                            Xdisp.Parent.AddAfterSelf(Xdisp);
                            Xdisp.Remove();
                        }
                    }
                }

                try
                {
                    string sAcceptedCutOffDate = "";/// this._pathInfo.ClientPreferences.GetValue("AcceptedCutOffDate", "2025/11/04");
                    bool canf = true;
                    if (!string.IsNullOrEmpty(sAcceptedCutOffDate))
                    {
                        XElement E0 = this._doc.XPathSelectElement("//history//date[@date-type='accepted']", this._nsm);

                        if (E0 != null)
                        {
                            string accYear = string.Empty, accMonth = string.Empty, accDay = string.Empty;

                            foreach (XElement aNode in E0.Elements())
                            {
                                if (Regex.IsMatch(aNode.Name.LocalName.ToString(), "Year", RegexOptions.IgnoreCase))
                                { if (!string.IsNullOrEmpty(aNode.Value)) accYear = aNode.Value; }
                                else if (Regex.IsMatch(aNode.Name.LocalName.ToString(), "Month", RegexOptions.IgnoreCase))
                                { if (!string.IsNullOrEmpty(aNode.Value)) accMonth = aNode.Value; }
                                else if (Regex.IsMatch(aNode.Name.LocalName.ToString(), "Day", RegexOptions.IgnoreCase))
                                { if (!string.IsNullOrEmpty(aNode.Value)) accDay = aNode.Value; }
                            }

                            string accDate = string.Format("{0}/{1}/{2}", accYear, (accMonth == string.Empty ? "01" : accMonth), (accDay == string.Empty ? "01" : accDay));

                            DateTime dAcceptedCutOffDate, acceptedDate;
                            DateTime.TryParse(accDate, out acceptedDate);
                            DateTime.TryParse(sAcceptedCutOffDate, out dAcceptedCutOffDate);

                            if (acceptedDate >= dAcceptedCutOffDate)
                            {
                                canf = false;
                            }
                        }
                    }
                    if (canf)
                    {
                        XElement ele = this._doc.XPathSelectElement("//history//date[@date-type='rev-recd']");
                        if (ele != null) { ele.Remove(); }
                    }
                    this.OrderIdenticalElementsBasedOnAttribute("//history", new Dictionary<XName, Dictionary<XName, List<string>>>() { { "date", new Dictionary<XName, List<string>>() { { "date-type", new List<string> { "received", "rev-recd", "accepted" } } } } });

                    //retain jats14

                    

                    
                }
                catch (Exception ex)
                {

                }

            }
            catch (Exception ex)
            {
                Console.WriteLine("Error in  Fontier file: " + ex.Message);
                Console.WriteLine(ex.StackTrace);
            }
            //this._msg.AddError("Error in  Fontier file: " + ex.Message); }
        }
        public void ordersectionforfrontiers()
        {
            //163770 
            //bool bOrderSectionforFrontiers = false;
            bool bUpdateGroupMemberAttforSecOrder = true;
            //string sUpdateGroupMemberAttforSecOrder = "";// this._pathInfo.ClientPreferences.GetValue("XML_UpdateGroupMemberAttforSecOrder", bUpdateGroupMemberAttforSecOrder.ToString());
            //bool.TryParse(sUpdateGroupMemberAttforSecOrder, out bUpdateGroupMemberAttforSecOrder);
            string sOrderSectionforFrontiers = "";//this._pathInfo.ClientPreferences.GetValue("XML_OrderSectionforFrontiers", string.Empty);
            //bool.TryParse(sOrderSectionforFrontiers, out bOrderSectionforFrontiers);
            if (!string.IsNullOrEmpty(sOrderSectionforFrontiers) && this._xml_type == ExportXml.XmlType.JATS_Frontiers)
            {
                string sUpdSecattforDAS = "";// this._pathInfo.ClientPreferences.GetValue("UpdSecattforDAS", "^(Data Availability Statement)");
                if (!string.IsNullOrEmpty(sUpdSecattforDAS))
                {
                    XElement xBody1 = this._doc.XPathSelectElements("//sec/title").Where(a => Regex.IsMatch(a.Value.TrimStart(), sUpdSecattforDAS, RegexOptions.IgnoreCase)).FirstOrDefault();
                    if (xBody1 != null)
                    {
                        XAttribute att = xBody1.Parent.Attribute("Spice3G");
                        if (att == null) { xBody1.Parent.Add(new XAttribute("Spice3G", "dat_ava_sta")); }
                    }
                }
                //Spice3G = "gro_mem_of_sarc_hd_stu_gro"
                XElement xBack = this._doc.XPathSelectElement("//back", this._nsm);
                XElement xBody = this._doc.XPathSelectElement("//body", this._nsm);
                if(bUpdateGroupMemberAttforSecOrder)
                {
                     XElement xSecr = this._doc.XPathSelectElements("//sec[@Spice3G]").Where(a => a.Attribute("Spice3G") != null && !string.IsNullOrEmpty(a.Attribute("Spice3G").Value) && Regex.IsMatch(a.Attribute("Spice3G").Value, "^(gro_mem_of)", RegexOptions.IgnoreCase)).FirstOrDefault();
                    if (xSecr != null)
                    {
                        XAttribute att = xSecr.Attribute("Spice3G");
                        if (att != null)
                        { att.Value = "gro_mem_of"; }
                    }
                    else
                    {
                        XElement xgrp = this._doc.XPathSelectElements("//sec[not(@Spice3G)]//title").Where(a => Regex.IsMatch(a.Value, "^(Group member of)", RegexOptions.IgnoreCase)).FirstOrDefault();
                        if(xgrp!=null)
                        {
                          if(xgrp.Parent!=null && xgrp.Parent.Name.LocalName=="sec")
                            {
                                xgrp.Parent.SetAttributeValue("Spice3G", "gro_mem_of");
                            }
                        }                       
                    }
                }             
                if (xBack == null && xBody != null)
                {
                    List<XElement> ls = this._doc.XPathSelectElements(sOrderSectionforFrontiers, this._nsm).ToList();
                    if (ls.Count > 0)
                    { xBack = new XElement("back"); xBody.AddAfterSelf(xBack); }
                }
                if (xBody != null && xBack != null)
                {                  
                    foreach(XElement xSecodr in this._doc.XPathSelectElements(sOrderSectionforFrontiers, this._nsm).Reverse())
                    {
                        xBack.AddFirst(xSecodr);
                        xSecodr.Remove();
                    }                 
                }
                //this.OrderIdenticalElementsBasedOnAttribute("//body/sec", "Spice3G", new Dictionary<Regex, int>() { { new Regex("^(aut_not)$"), 1 }, { new Regex("^(dat_ava_sta)$"), 2 }, { new Regex("^(eth_sta)$"), 3 }, { new Regex("^(aut_con)$"), 4 }}, 1);
                this.OrderIdenticalElementsBasedOnAttribute("//back/sec", "Spice3G", new Dictionary<Regex, int>() { { new Regex("^(aut_not)$"), 1 }, { new Regex("^(dat_ava_sta)$"), 2 }, { new Regex("^(eth_sta)$"), 3 }, { new Regex("^(aut_con)$"), 4 }, { new Regex("^(gro_mem_of)$"), 5 }, { new Regex("^(fun)$"), 6 }, { new Regex("^(ack)$"), 7 }, { new Regex("^(in_mem)$"), 8 }, { new Regex("^(con_of_int)$"), 9 }, { new Regex("^(gen_ai_sta)$"), 10 }, { new Regex("^(pub_not)$"), 11 }, { new Regex("^(aut_dis)$"), 12 }, { new Regex("^(sup_mat)$"), 13 } }, 1);
                
            }
        }
        public void AddQueryCommentAfterElderlyTerms()
        {
            try
            {
                string sInsQA105ForElderlyinBody = "";// this._pathInfo.ClientPreferences.GetValue("XML_InsQA105ForElderlyinBody", string.Empty);
            if (!string.IsNullOrEmpty(sInsQA105ForElderlyinBody))
            {
                // Define the regex pattern to match "elder" or "elderly" with word boundaries
                Regex wordRegex = new Regex(@"\b(elderly|eldercare)\b", RegexOptions.IgnoreCase);

                // Define the target elements for the search
                XElement titleGroup = this._doc.Root?.Element("front")?.Element("article-meta")?.Element("title-group");
                XElement body = this._doc.Root?.Element("body");

                // Collect all relevant text nodes that need processing
                // Using a list to hold nodes that will be modified to avoid "collection modified" errors
                List<XText> textNodesToProcess = new System.Collections.Generic.List<XText>();

                if (titleGroup != null)
                {
                    textNodesToProcess.AddRange(titleGroup.DescendantNodes()
                        .OfType<XText>()
                        .Where(textNode =>
                            textNode.Parent != null &&
                            textNode.Parent.Name != "xref" && // Exclude xref parents
                            !textNode.Ancestors("table-wrap").Any() &&
                !textNode.Ancestors("fig").Any() &&
                !textNode.Ancestors("quote").Any() &&
                !textNode.Ancestors("inline-quote").Any() &&

                            wordRegex.IsMatch(textNode.Value) // Check for "elder" or "elderly"
                        ));
                }

                if (body != null && textNodesToProcess.Count==0)
                {
                    textNodesToProcess.AddRange(body.DescendantNodes()
                        .OfType<XText>()
                        .Where(textNode =>
                            textNode.Parent != null &&
                            textNode.Parent.Name != "xref" && // Exclude xref parents
                               textNode.Parent.Name != "xref" && // Exclude xref parents
                            !textNode.Ancestors("table-wrap").Any() &&
                !textNode.Ancestors("fig").Any() &&
                !textNode.Ancestors("quote").Any() &&
                !textNode.Ancestors("inline-quote").Any() &&
                            wordRegex.IsMatch(textNode.Value) // Check for "elder" or "elderly"
                        ));
                }

                // Process each identified text node
                foreach (XText textNode in textNodesToProcess)
                    {
                        string originalText = textNode.Value;
                        Match match = wordRegex.Match(originalText); // Find the first match
                        string extractedText = originalText.Substring(0, match.Index + match.Length);
                        XElement parent = null;
                        if (textNode.Parent != null) { parent = textNode.Parent; }
                        while (parent != null)
                        {

                            if (parent != null && (parent.Name.LocalName == "p" || parent.Name.LocalName == "sec" || parent.Name.LocalName == "body" || parent.Name.LocalName == "title-group" || parent.Name.LocalName == "article-title"))
                            { break; }
                            else if (parent.Parent != null) { parent = parent.Parent; continue; }
                            else parent = null;
                        }
                        if (parent != null) { parent.AddFirst(this.NewQuery((sInsQA105ForElderlyinBody), "p")); }
                        else textNode.AddAfterSelf(this.NewQuery((sInsQA105ForElderlyinBody), "p"));
                    break;
                   
                }
            }
            }
            catch(Exception ex)
        { }
        }
        public void queryformissingroles()
        {
            try
            {
                string sInsQA106ForMissingCreditRoles = "";// this._pathInfo.ClientPreferences.GetValue("XML_InsQA106ForMissingCreditRoles", string.Empty);
                if (!string.IsNullOrEmpty(sInsQA106ForMissingCreditRoles))
                {
                    var contributorsWithoutRole = this._doc.Descendants("contrib")
                                            .Where(c => !c.Elements("role").Any())
                                            .Select(c => new
                                            {
                                                FullName = $"{c.Element("name")?.Element("given-names")?.Value} {c.Element("name")?.Element("surname")?.Value}"
                                            })
                                            .ToList(); // Convert to List to use indexing or other list methods

                    if (contributorsWithoutRole.Any())
                    {
                        string consolidatedNames = string.Join(", ", contributorsWithoutRole.Select(c => c.FullName));
                        XElement name = this._doc.XPathSelectElements("//contrib-group//contrib[not(descendant::role)]/name").FirstOrDefault();
                        if (name != null)
                        {
                            sInsQA106ForMissingCreditRoles = string.Format(sInsQA106ForMissingCreditRoles, consolidatedNames);
                            name.Add(this.NewQuery(sInsQA106ForMissingCreditRoles, "p"));
                        }
                    }
                }
                
            }
            catch (Exception ex) { }
        }
        //public void Roles()
        //{
        //    List<XElement> Rrolelist = new List<XElement>();
        //    List<string> RoleStr = new List<string>();
        //    string RoleStr1 = "";

        //    string Removeval = "";// this._pathInfo.ClientPreferences.GetValue("XML_RemovesymbolsinAuthorwhileUpdRoles", string.Empty);//234467
        //    foreach (XElement name in this._docInfo.MetaDocument.XPathSelectElements("//article-meta/contrib-group/contrib/name"))
        //    {
        //        foreach (XElement child in name.Elements())
        //        {
        //            switch (child.Name.LocalName)
        //            {
        //                case "surname":
        //                case "given-names":
        //                    string val = child.Value;
        //                    if (!string.IsNullOrEmpty(Removeval)) { val = Regex.Replace(val, Removeval, string.Empty); }
        //                    break;
        //            }
        //        }
        //            string RoleValue = string.Empty;
        //            Rrolelist = name.Parent.XPathSelectElements("role").ToList();
        //            Rrolelist.Distinct();
        //            Rrolelist.Reverse();

        //            XElement Rolexml = new XElement("Rolexml");
        //            List<string> xle = new List<string>(); ;
        //            foreach (XElement XelRl in Rrolelist)
        //            {
        //                RoleStr1 = XelRl.ToString() + RoleStr1;
        //                if (xle != null && !xle.Contains(XelRl.Value))
        //                {
        //                string str = "";// this._pathInfo.ClientPreferences.ReadValue("ContribRoleSectionFromMeta", XelRl.Value);
        //                if (!string.IsNullOrWhiteSpace(str) && bFrontierJatsDTD)
        //                {
        //                    xle.Add(str);
        //                    XelRl.Value = str;
        //                    //if (str== "Formal analysis")
        //                    //{ }
        //                    XAttribute att = XelRl.Attribute("vocab-term-identifier");
        //                    if (att != null) {
        //                        // att.Value = att.Value.ToLower();
        //                        string strrole = att.Value.ToLower();
        //                        strrole = Regex.Replace(strrole, @"–", "-", RegexOptions.Singleline);
        //                        strrole = Regex.Replace(strrole, @"&#x0026;", "&amp;", RegexOptions.Singleline);
        //                        strrole = Regex.Replace(strrole, @"&amp;", "", RegexOptions.Singleline);
        //                        strrole = Regex.Replace(strrole, @"--", "-", RegexOptions.Singleline);
        //                        att.Value = strrole;
        //                    }
        //                    XAttribute att1 = XelRl.Attribute("vocab-term");
        //                    if (att1 != null)
        //                    {
        //                        string[] stra = str.Split(' ').ToArray();
                               
        //                        if (stra.Count() == 1)
        //                        {  
        //                            att1.Value = str.ToLower();
        //                        }
        //                        else
        //                        {
        //                              att1.Value = str;
        //                        }
        //                    }
        //                }
        //                else
        //                {
        //                    xle.Add(XelRl.Value);
        //                }                           
        //                    Rolexml.AddFirst(XelRl);
        //                }
        //            }
        //            if (Rrolelist.Count > 0)
        //            {
        //                //RoleValue = Rrole.Value;
        //                //if (!string.IsNullOrWhiteSpace(RoleValue))
        //                //{
        //                Dictionary<WordtoXmlconversion.Utilities.Name, XElement> contribs = new Dictionary<Utilities.Name, XElement>();
        //                foreach (XElement personName in this._doc.XPathSelectElements("//contrib-group/contrib/name"))
        //                {

        //                    contribs.Add(new Utilities.Name(personName, Removeval), personName);
        //                }
        //                if (contribs.Count > 0)
        //                {
        //                    Utilities.Name N1 = new Utilities.Name(name);
        //                    Utilities.Name N2 = Utilities.Name.GetBestMatch(ref _pathInfo, N1, contribs.Keys);
        //                    if (N2 != null)
        //                    {

        //                        contribs[N2].AddAfterSelf(Rolexml);

        //                    }
        //                }
        //                this.ElementClean("//Rolexml");                   
        //        }
        //        }
        //    }
        //public void UpdUrlEditedbyReviewby(string str)
        //{
        //    XElement UriList;
        //    List<string> RoleStr = new List<string>();
        //    List<XElement> metaNamesed = this._docInfo.MetaDocument.XPathSelectElements("//article-meta/contrib-group/contrib[@contrib-type='editors'/name").ToList();
            
        //    List<XElement> metaNamesrv = this._docInfo.MetaDocument.XPathSelectElements("//article-meta/contrib-group/contrib[@contrib-type='reviewers'/name").ToList();
        //    string Removeval = this._pathInfo.ClientPreferences.GetValue("XML_RemovesymbolsinAuthorwhileUpdRoles", string.Empty);//234467
        //     foreach (XElement name in this._docInfo.MetaDocument.XPathSelectElements("//article-meta/contrib-group/contrib[@contrib-type='" + str + "'/name"))
        //    {
        //        foreach (XElement child in name.Elements())
        //        {
        //            switch (child.Name.LocalName)
        //            {
        //                case "surname":
        //                case "given-names":
        //                    string val = child.Value;
        //                    if (!string.IsNullOrEmpty(Removeval)) { val = Regex.Replace(val, Removeval, string.Empty); }
        //                    break;
        //            }
        //        }
        //        string RoleValue = string.Empty;
        //        UriList = name.Parent.XPathSelectElements("uri").FirstOrDefault();
        //        if (UriList != null)
        //        {
        //            XElement urixml = new XElement("ext-link", new XAttribute("ext-link-type", "uri"), new XAttribute(this._xlink + "href", UriList.Value));
        //            //RoleValue = Rrole.Value;
        //            //if (!string.IsNullOrWhiteSpace(RoleValue))
        //            //{
        //            Dictionary<Utilities.Name, XElement> contribs = new Dictionary<Utilities.Name, XElement>();
        //            str = Regex.Replace(str, "(\u0005)+", string.Empty);
        //            XElement names = XElement.Parse(String.Format("{0}", Spice3G.Utilities.Strings.IdentifyNameParts(str, false)));
        //            List<XElement> metaNames = this._docInfo.MetaDocument.XPathSelectElements("//contrib-group/contrib[@contrib-type='author']/name").ToList();
        //            if (contribs.Count > 0)
        //            {
        //                Utilities.Name N1 = new Utilities.Name(name);
        //                Utilities.Name N2 = Utilities.Name.GetBestMatch(ref _pathInfo, N1, contribs.Keys);
        //                if (N2 != null)
        //                {
        //                 //   contribs[N2].AddAfterSelf(Rolexml);

        //                }
        //            }
        //           // this.ElementClean("//Rolexml");
        //        }
        //    }
        //}

        public void fneditedby(XDocument aMeta)
        {
            try
            {


                bool bSplitReviewedBySemicolon = false;
                //string sSplitReviewedBySemicolon = "";// this._pathInfo.ClientPreferences.GetValue("XML_SplitReviewedBySemicolon", bSplitReviewedBySemicolon.ToString());
                //bool.TryParse(sSplitReviewedBySemicolon, out bSplitReviewedBySemicolon);
                if (bSplitReviewedBySemicolon)
                {
                    bool semiclonExists = false;
                    List<XElement> xRev = this._doc.XPathSelectElements("//author-notes//fn/p[text()[contains(translate(., 'ABCDEFGHIJKLMNOPQRSTUVWXYZ', 'abcdefghijklmnopqrstuvwxyz'),'reviewed by:')]]", this._nsm).ToList();
                    foreach (XElement RevString in xRev)
                    {
                        semiclonExists = false;
                        foreach (string eName in RevString.Value.Split(new char[] { ';' }, StringSplitOptions.RemoveEmptyEntries).Reverse().ToList())
                        {
                            semiclonExists = true;
                            RevString.Parent.AddFirst(new XElement("p", eName.Trim()));
                        }
                        if (semiclonExists) RevString.Remove();
                    }
                }

                bool bSplitEditedBySemicolon = false;//192385 request in discussion 
                //string sSplitEditedBySemicolon = "";// this._pathInfo.ClientPreferences.GetValue("XML_SplitEditedBySemicolon", bSplitEditedBySemicolon.ToString());
                //bool.TryParse(sSplitEditedBySemicolon, out bSplitEditedBySemicolon);
                if (bSplitEditedBySemicolon)
                {
                    bool semiclonExists = false;
                    List<XElement> xedi = this._doc.XPathSelectElements("//author-notes//fn/p[text()[contains(translate(., 'ABCDEFGHIJKLMNOPQRSTUVWXYZ', 'abcdefghijklmnopqrstuvwxyz'),'edited by:')]]", this._nsm).ToList();//Based on 192385 
                    foreach (XElement RevString in xedi)
                    {
                        semiclonExists = false;
                        foreach (string eName in RevString.Value.Split(new char[] { ';' }, StringSplitOptions.RemoveEmptyEntries).Reverse().ToList())
                        {
                            semiclonExists = true;
                            RevString.Parent.AddFirst(new XElement("p", eName.Trim()));
                        }
                        if (semiclonExists) RevString.Remove();
                    }
                }
                XAttribute xAt = null;
                foreach (XElement xNotes in this._doc.XPathSelectElements("//author-notes/fn", this._nsm).ToList())
                {
                    if (Regex.IsMatch(xNotes.Value, @"^((edited by|reviewed by|Edited and Reviewed by)( )?\: )", RegexOptions.IgnoreCase))
                    {
                        xAt = new XAttribute("fn-type", "edited-by");
                        xNotes.Add(xAt);
                    }

                    if (Regex.IsMatch(xNotes.Value, "^(Specialty Section: )", RegexOptions.IgnoreCase))
                    {
                        xAt = new XAttribute("fn-type", "other");
                        xNotes.Add(xAt);
                    }
                }
                foreach (XElement xCorr in this._doc.XPathSelectElements("//author-notes/corresp", this._nsm).ToList())
                {
                    XElement x2 = this._doc.XPathSelectElement("//author-notes/fn[@fn-type='other']", this._nsm);
                    if (xCorr != null && x2 != null)
                    {
                        x2.AddBeforeSelf(xCorr);
                        xCorr.Remove();
                    }
                }

                bool bUpdateURLForReviewer = true; //FRON - 1310
                //string sUpdateURLForReviewer = "";// this._pathInfo.ClientPreferences.GetValue("XML_UpdateURLForReviewer", bUpdateURLForReviewer.ToString());
                //bool.TryParse(sUpdateURLForReviewer, out bUpdateURLForReviewer);
                if (bUpdateURLForReviewer)
                {
                    UpdateURLForReviewer();
                }

                bool bRelatedArticleApprovedby = false;
                //string sRelatedArticleApprovedby = "";// this._pathInfo.ClientPreferences.GetValue("XML_RelatedArticleApprovedby", bRelatedArticleApprovedby.ToString());
                //bool.TryParse(sRelatedArticleApprovedby, out bRelatedArticleApprovedby);
                if (bRelatedArticleApprovedby)
                {
                    XElement xRDoc = this._doc.XPathSelectElement("//related-article");
                    if (xRDoc != null)
                    {
                        foreach (XElement xNotes in this._doc.XPathSelectElements("//author-notes/fn", this._nsm).ToList())
                        {
                            if (Regex.IsMatch(xNotes.Value, @"^((Approved by:)( )?)", RegexOptions.IgnoreCase))
                            {
                                XAttribute xAttrApp = new XAttribute("fn-type", "edited-by");
                                xNotes.Add(xAttrApp);
                            }
                        }
                    }
                }

                bool bFrontiersFNOrderChange = true;
                //string sFrontiersFNOrderChange = "";// this._pathInfo.ClientPreferences.GetValue("XML_FrontiersFNOrderChange", bFrontiersFNOrderChange.ToString());
                //bool.TryParse(sFrontiersFNOrderChange, out bFrontiersFNOrderChange);
                if (bFrontiersFNOrderChange)
                {
                    this.OrderIdenticalElementsBasedOnAttribute("//author-notes", new Dictionary<XName, Dictionary<XName, List<string>>>() { { "fn", new Dictionary<XName, List<string>>() { { "fn-type", new List<string> { "edited-by", "other" } } } } });

                    foreach (XElement xEdBy in this._doc.XPathSelectElements("//author-notes/fn[@fn-type='edited-by']", this._nsm).Reverse())
                    {
                        XElement x2 = this._doc.XPathSelectElement("//author-notes", this._nsm);
                        if (xEdBy != null && x2 != null)
                        {
                            x2.AddFirst(xEdBy);
                            xEdBy.Remove();
                        }
                    }

                    foreach (XElement xCorr in this._doc.XPathSelectElements("//author-notes/corresp", this._nsm).ToList())
                    {
                        bool can = true;
                        XElement x2 = this._doc.XPathSelectElements("//author-notes/fn[@fn-type='edited-by']", this._nsm).LastOrDefault();
                        if (xCorr != null && x2 != null)
                        {
                            x2.AddAfterSelf(xCorr);
                            xCorr.Remove();
                            can = false;
                        }
                        string sANOrderbasedonArticletype = "";// this._pathInfo.ClientPreferences.GetValue("XML_UpdAutNoteOrderBasedonArticleCategory", string.Empty);
                        if (can && !string.IsNullOrEmpty(sANOrderbasedonArticletype))
                        {
                            JArray ja = JArray.Parse(sANOrderbasedonArticletype);
                            foreach (JToken jt in ja)
                            {
                                string artcat = string.Empty;
                                string artNote = string.Empty;
                                JArray ja1 = jt as JArray;
                                if (ja1 != null)
                                {
                                    artcat = ja1[0].ToString();
                                    artNote = ja1[1].ToString();
                                }
                                if (!string.IsNullOrEmpty(artcat) && !string.IsNullOrEmpty(artNote))
                                {
                                    XElement xRev = aMeta.XPathSelectElement("//article-categories//subj-group[@subj-group-type='article-type']//subject");
                                    if (xRev != null && Regex.IsMatch(artcat, xRev.Value))
                                    {
                                        XElement x3 = this._doc.XPathSelectElements("//author-notes/fn", this._nsm).Where(a => Regex.IsMatch(a.Value.TrimStart(), string.Format(@"^{0}", artNote), RegexOptions.IgnoreCase)).LastOrDefault();
                                        if (xCorr != null && x3 != null)
                                        {
                                            x3.AddAfterSelf(xCorr);
                                            xCorr.Remove();
                                        }
                                    }
                                }
                            }
                        }
                    }
                }
                if (bFrontierJatsDTD)
                {
                    XElement back = this._doc.XPathSelectElements("//back").FirstOrDefault();
                    XElement fngroup = this._doc.XPathSelectElements("//back//fn-group").FirstOrDefault();
                    XElement fngroupnew = new XElement("fn-group");
                    foreach (XElement xNotes in this._doc.XPathSelectElements("//author-notes/fn[@fn-type='edited-by']", this._nsm).Reverse().ToList())
                    {
                        if (Regex.IsMatch(xNotes.Value, @"^((edited by|Edited and Reviewed by)( )?\: )", RegexOptions.IgnoreCase))
                        {
                            xAt = xNotes.Attribute("fn-type");
                            if (xAt != null)
                            {
                                xAt.Value = "custom";
                            }
                            XAttribute xAt1 = new XAttribute("custom-type", "edited-by");
                            xNotes.Add(xAt1);
                        }
                        else if (Regex.IsMatch(xNotes.Value, @"^((reviewed by)( )?\: )", RegexOptions.IgnoreCase))
                        {
                            xAt = xNotes.Attribute("fn-type");
                            if (xAt != null)
                            {
                                xAt.Value = "custom";
                            }
                            XAttribute xAt1 = new XAttribute("custom-type", "reviewed-by");
                            xNotes.Add(xAt1);
                        }
                        else if (Regex.IsMatch(xNotes.Value, @"^((Approved by:)( )?)", RegexOptions.IgnoreCase))
                        {
                            xAt = xNotes.Attribute("fn-type");
                            if (xAt != null)
                            {
                                xAt.Value = "custom";
                            }
                            XAttribute xAt1 = new XAttribute("custom-type", "approved-by");
                            xNotes.Add(xAt1);
                        }
                        if (fngroupnew != null)
                        {
                            fngroupnew.AddFirst(xNotes);
                            xNotes.Remove();
                        }
                    }
                    fngroup = this._doc.XPathSelectElements("//back//fn-group").FirstOrDefault();
                    if (fngroup != null && fngroupnew.HasElements)
                    {
                        fngroup.AddBeforeSelf(fngroupnew);
                    }
                    else if (fngroupnew.HasElements)
                    {
                        back.Add(fngroupnew);
                    }
                    bool all = true;
                    int inc = 1, sCount = 1;
                    Dictionary<string, string> IDs = new Dictionary<string, string>();
                    List<string> UsedID = new List<string>();
                   

                    // inc = 1; sCount = 1;

                }
            }
            catch (Exception ex)
            {
            }
        }
        public void UpdateURLForReviewer()
        {
            var contributorData = new Dictionary<string, string>();

           var relevantContribGroups = this._pathInfo.MetaDocument.Descendants("contrib-group")
                .Where(cg => (string)cg.Attribute("content-type") == "editors" || (string)cg.Attribute("content-type") == "reviewers");
            foreach (var contribGroup in relevantContribGroups)
            {
                var contributors = contribGroup.Descendants("contrib");
                foreach (var contrib in contributors)
                {
                    var surname = contrib.Element("name")?.Element("surname")?.Value;
                    string S1 = Regex.Replace(surname, string.Format(@"\b({0}|{1})\s*$\b",WordtoXmlconversion.SpiceBase._prefix, WordtoXmlconversion.SpiceBase._degrees), string.Empty, RegexOptions.IgnoreCase);

                    var givenNames = contrib.Element("name")?.Element("given-names")?.Value;
                    var fullName = (givenNames + " " + surname).Trim();
                    var uri = contrib.Element("uri")?.Attribute(this._xlink + "href")?.Value;

                    if (!string.IsNullOrEmpty(fullName) && !string.IsNullOrEmpty(uri))
                    {
                        //if (!bFrontierJatsDTD)
                        {
                            contributorData[fullName] = uri + "/overview";
                        }
                        
                    }
                }
            }
            var relevantFns = this._doc.Descendants("fn")
                .Where(fn => (string)fn.Attribute("fn-type") == "edited-by");
            foreach (var fn in relevantFns)
            {
                var pElements = fn.Descendants("p").ToList();
                var newPElements = new List<XElement>();
                foreach (var p in pElements)
                {
                    var textContent = p.Value;
                    string prefix = "";
                    string nameAndAffiliation = textContent;
                    // Check for both "Edited by:" and "Reviewed by:" prefixes
                    if (textContent.StartsWith("Edited by:"))
                    {
                        prefix = "Edited by: ";
                        nameAndAffiliation = textContent.Substring(prefix.Length);
                    }
                    else if (textContent.StartsWith("Reviewed by:"))
                    {
                        prefix = "Reviewed by: ";
                        nameAndAffiliation = textContent.Substring(prefix.Length);
                    }
                    else if (textContent.StartsWith("Edited and Reviewed by:"))
                    {
                        prefix = "Edited and Reviewed by: ";
                        nameAndAffiliation = textContent.Substring(prefix.Length);
                    }
                    // If no prefix is found, it's a subsequent reviewer in a new <p> tag
                    else
                    {
                        // The nameAndAffiliation is the entire text content
                        nameAndAffiliation = textContent;
                    }
                    var nameAndAffiliationParts = nameAndAffiliation.Split(new[] { ',' }, 2);
                    var name = nameAndAffiliationParts[0].Trim();
                    var affiliation = nameAndAffiliationParts.Length > 1 ? ", " + nameAndAffiliationParts[1].Trim() : "";
                    var foundKey = FindKeyIgnoringCaseAndSpaces(contributorData, name);

                    if (foundKey != null)
                    {
                    //    if (contributorData.ContainsKey(name))
                    //{
                        var newExtLink = new XElement("ext-link",
                            new XAttribute("ext-link-type", "uri"),
                            new XAttribute(this._xlink + "href", contributorData[foundKey]),
                            name
                        );
                        if (!string.IsNullOrEmpty(prefix))
                        {
                            p.ReplaceNodes(new XText(prefix), newExtLink, new XText(affiliation));
                        }
                        else
                        {
                            p.ReplaceNodes(new XText(""), newExtLink, new XText(affiliation));
                        }
                    }
                    else 
                    { Console.WriteLine(string.Format("Please check the Editor or Reviwer name {0} mismatch with the Doc and Meta", name)); }
                }              
            }
        }
        public string FindKeyIgnoringCaseAndSpaces(Dictionary<string, string> dictionary, string nameToMatch)
        {
            var normalizedName = nameToMatch.ToLower();
            var snormalizedName = nameToMatch.Replace(" ", "").ToLower();
            foreach (var key in dictionary.Keys)
            {
                var normalizedKey = key.ToLower();
                var snormalizedKey = key.Replace(" ", "").ToLower();

                if (snormalizedKey == snormalizedName)
                {
                    return key;
                }
                else
                {
                    var  DnormalizedName = snormalizedName.Replace(".", "").ToLower();
                    var DnormalizedKey = snormalizedKey.Replace(".", "").ToLower();
                    if (DnormalizedKey == DnormalizedName)
                    {
                        return key;
                    }
                    else
                    {
                       var RnormalizedName=  Regex.Replace(normalizedName, string.Format(@"\b({0}|{1})\s*\b", WordtoXmlconversion.SpiceBase._prefix, WordtoXmlconversion.SpiceBase._degrees), string.Empty, RegexOptions.IgnoreCase);
                        var RnormalizedKey = Regex.Replace(normalizedKey, string.Format(@"\b({0}|{1})\s*\b", WordtoXmlconversion.SpiceBase._prefix, WordtoXmlconversion.SpiceBase._degrees), string.Empty, RegexOptions.IgnoreCase);
                        if (RnormalizedKey.Trim() == RnormalizedName.Trim())
                        {
                            return key;
                        }
                        else if (RnormalizedKey.Replace(" ", "").Replace(".", "").ToLower() == RnormalizedName.Replace(" ", "").Replace(".", "").ToLower())
                            {
                                return key;
                            }
                        else
                        {
                            var decodedName = DecodeUnicode(normalizedName);
                            var decodedkey = DecodeUnicode(normalizedKey);
                            if (decodedkey == decodedName)
                            {
                                return key;
                            }
                        }
                        
                    }
                }
            }
            return null;
        }
        private string DecodeUnicode(string text)
        {
            // Define a regular expression to find unicode escape sequences
            // Example: \u00e9
            return Regex.Replace(text, @"\\u([0-9a-fA-F]{4})", m => ((char)Convert.ToInt32(m.Groups[1].Value, 16)).ToString());
        }
       
        protected void ReferenceTypes()
            {

                this.AttributeUpdate("//citation[not(@altId='other')]", "altId", "other");  //spirit 29467

                bool bCheckMandatoryElementsReferenceCitationType = false;
            string sCheckMandatoryElementsReferenceCitationType = ""; //this._pathInfo.ClientPreferences.GetValue("CheckMandatoryElementsReferenceCitationType");
                bool.TryParse(sCheckMandatoryElementsReferenceCitationType, out bCheckMandatoryElementsReferenceCitationType);

                if (bCheckMandatoryElementsReferenceCitationType)
                {
                    this.AttributeUpdate("//citation[not(@altId='article') and child::journal-title and child::article-title]", "altId", "article");
                    this.AttributeUpdate("//citation[not(@altId='monograph') and not(child::editor) and child::book-title and child::publisher-name]", "altId", "monograph");
                    this.AttributeUpdate("//citation[not(@altId='edited-book') and child::editor and child::book-title and child::publisher-name]", "altId", "edited-book");
                }
                else
                {
                    this.AttributeUpdate("//citation[not(@altId='article') and (child::journal-title or child::issue or child::article-id)]", "altId", "article");
                    this.AttributeUpdate("//citation[not(@altId='monograph') and not(child::editor) and (child::book-title or child::series-title or child::publisher-name or child::publisher-loc or child::chapter-title)]", "altId", "monograph");
                    this.AttributeUpdate("//citation[not(@altId='edited-book') and child::editor and (child::book-title or child::series-title or child::publisher-name or child::publisher-loc or child::chapter-title)]", "altId", "edited-book");
                    this.AttributeUpdate("//citation[(@altId='article' or @altId='journal') and not(child::journal-title)]", "altId", "other");
                    this.AttributeUpdate("//citation[(@altId='monograph' or @altId='edited-book' or @altId='book') and (not(child::book-title) or not(child::series-title)) and (not(child::publisher-name) or not(child::publisher-loc))]", "altId", "other");
                }
            }
        }
        class ExportXml_NLM_Frontiers
    {
    }
}
