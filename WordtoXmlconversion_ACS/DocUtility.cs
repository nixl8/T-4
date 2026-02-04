using Aspose.Words.Markup;
using Aspose.Words.Math;
using Aspose.Words.Replacing;
using Aspose.Words.Tables;
using Aspose.Words;
using System;
using System.Collections.Generic;
using System.Net;
using System.Text;
using System.Text.RegularExpressions;
using System.Xml.Linq;
using static WordtoXmlconversion.MainConversion;
using System.IO;
using System.Xml.XPath;
using System.Linq;
using System.Xml.Xsl;
using static WordtoXmlconversion.Program;
using Newtonsoft.Json.Linq;
using System.Data;
using System.Xml;
using Aspose.Words.Fields;
using Aspose.Words.Lists;
using RestSharp.Extensions;
using Aspose.Words.Layout;
using System.ComponentModel;
using System.Globalization;
using System.Diagnostics;
using Aspose.Words.Notes;
using Aspose.Words.Drawing;
using static System.Net.Mime.MediaTypeNames;
using System.Collections;



namespace WordtoXmlconversion
{
    static class DocUtility
    {
        public static string graphicAbsHead = @"^((\s*)?g(raphic))(al|s)?(\s)((abstract)(\u2019s|\(s\)|s)?\s?(\u002E|\u003A|\u002D\u003B|\u002E\u003A|\u002C)?)";
        public static FootnoteIndexGenerator footnoteIndexGenerator = null;
        public static FootnoteIndexGenerator endnoteIndexGenerator = null;
        public static XElement ConvertDoctoHtml(Aspose.Words.Document doc)
        {
            XElement root = new XElement("article");
            try
            {
                //root.SetAttributeValue("xml_lang", "en");
                doc.AcceptAllRevisions();
                fieldunlinkprocess(doc);
                Console.WriteLine("Aspose started!...");
                #region Aspose Main
                doc.UpdateListLabels();//for list label nivetha
                //doc.FirstSection.PageSetup.EndnoteOptions.NumberStyle = NumberStyle.Number;
                //doc.FirstSection.PageSetup.FootnoteOptions.NumberStyle  = NumberStyle.Number;
                LayoutCollector layoutCollector = new LayoutCollector(doc);
                footnoteIndexGenerator = new FootnoteIndexGenerator(layoutCollector);
                endnoteIndexGenerator = new FootnoteIndexGenerator(layoutCollector);

                foreach (Aspose.Words.Section section in doc.Sections)
                {

                    #region Basic cleanup
                    section.Range.Replace(new Regex("(\t)+"), char.ConvertFromUtf32(9), new FindReplaceOptions());
                    #endregion
                    #region affiliation
                    //
                    foreach (Paragraph Para in section.GetChildNodes(NodeType.Paragraph, true).ToList().Where(x => ((Paragraph)x).ParagraphFormat.Style.Name == "Corresponding_Author").Select(x => (Paragraph)x).ToList())
                    {
                        Node xNode = Para.Where(x => x.NodeType == NodeType.Run).FirstOrDefault();
                        if (xNode != null && xNode.NodeType == NodeType.Run)
                        {
                            Run runcur = xNode as Run;
                            if (Regex.IsMatch(runcur.Text, @"\*"))
                            {
                                Run xRun = SplitRun(ref runcur, 1);
                                if (!runcur.Font.Superscript) runcur.Font.Superscript = true;
                            }
                        }
                    }
                    foreach (Paragraph Para in section.GetChildNodes(NodeType.Paragraph, true).ToList().Where(x => ((Paragraph)x).ParagraphFormat.Style.Name == "Corresponding_Email").Select(x => (Paragraph)x).ToList())
                    {
                        Node xNode = Para.Where(x => x.NodeType == NodeType.Run).FirstOrDefault();
                        if (xNode != null && xNode.NodeType == NodeType.Run)
                        {
                            Run runcur = xNode as Run;
                            if (Regex.IsMatch(runcur.Text, @"\*"))
                            {
                                Run xRun = SplitRun(ref runcur, 1);
                                if (!runcur.Font.Superscript) runcur.Font.Superscript = true;
                            }
                        }
                    }
                    foreach (Paragraph Para in section.GetChildNodes(NodeType.Paragraph, true).ToList().Where(x => ((Paragraph)x).ParagraphFormat.Style.Name == "Affiliation").Select(x => (Paragraph)x).ToList())
                    {
                        Node xNode = Para.Where(x => x.NodeType == NodeType.Run).FirstOrDefault();
                        if (xNode != null && xNode.NodeType == NodeType.Run)
                        {
                            Run runcur = xNode as Run;
                            //Karups 28032025 if (Regex.IsMatch(runcur.Text, @"^([a-z0-9⊥†‡§]|\u22A5|\u007C\u007C){1}\.?\s?", RegexOptions.IgnoreCase) && !Regex.IsMatch(runcur.Text, @"^(Department|Division|Environmental|Public|State|key|Postal)", RegexOptions.IgnoreCase)) //todo add symbols nivetha.
                            if ( Regex.IsMatch(runcur.Text, @"^([a-z0-9⊥†‡§]|\u22A5|\u007C\u007C){1}\.?\s?", RegexOptions.IgnoreCase) && !Regex.IsMatch(runcur.Text, @"^([a-z0-9]){2,}", RegexOptions.IgnoreCase) && !Regex.IsMatch(Para.ToString(SaveFormat.Text), @"^([A-Z][a-z]{2,})") && !Regex.IsMatch(runcur.Text, @"^(Department|Division|Environmental|Public|State|key|Postal)", RegexOptions.IgnoreCase)) //todo add symbols nivetha.
                            {
                                if(runcur.ToString(SaveFormat.Text).Length==1)
                                {
                                    if (!runcur.Font.Superscript) runcur.Font.Superscript = true;
                                }
                                else
                                {
                                    Run xRun = SplitRun(ref runcur, 1);
                                    if (!runcur.Font.Superscript) runcur.Font.Superscript = true;
                                }
                            }
                        }
                    }
                    foreach (Paragraph Para in section.GetChildNodes(NodeType.Paragraph, true).ToList().Where(x => ((Paragraph)x).ParagraphFormat.Style.Name == "Author_Note").Select(x => (Paragraph)x).ToList())
                    {
                        Node xNode = Para.Where(x => x.NodeType == NodeType.Run).FirstOrDefault();
                        if (xNode != null && xNode.NodeType == NodeType.Run)
                        {
                            Run runcur = xNode as Run;
                            if (Regex.IsMatch(runcur.Text, @"^(\u0023|\u002A|\u2020|\u2020\u2020)\s?", RegexOptions.IgnoreCase))
                            {
                                Run xRun = SplitRun(ref runcur, 1);
                                if (!runcur.Font.Superscript) runcur.Font.Superscript = true;
                            }
                        }
                    }
                    foreach (Paragraph Para in section.GetChildNodes(NodeType.Paragraph, true).ToList().Where(x => ((Paragraph)x).ParagraphFormat.Style.Name == "Author_notes").Select(x => (Paragraph)x).ToList())
                    {
                        Node xNode = Para.Where(x => x.NodeType == NodeType.Run).FirstOrDefault();
                        if (xNode != null && xNode.NodeType == NodeType.Run)
                        {
                            Run runcur = xNode as Run;
                            if (Regex.IsMatch(runcur.Text, @"^(\u0023|\u002A|\u2020|\u2020\u2020)\s?", RegexOptions.IgnoreCase))
                            {
                                Run xRun = SplitRun(ref runcur, 1);
                                if (!runcur.Font.Superscript) runcur.Font.Superscript = true;
                            }
                        }
                    }
                    #endregion

                    List<Footnote> listFootnotes = section.GetChildNodes(NodeType.Footnote, true).Select(x => (Footnote)x).ToList();
                    FootnoteOptions footnoteOptions = section.PageSetup.FootnoteOptions;
                    EndnoteOptions endnoteOptions = section.PageSetup.EndnoteOptions;
                    //nivetha
                    List<BookmarkStart> listbookmarkstart = section.GetChildNodes(NodeType.BookmarkStart, true).Select(x => (BookmarkStart)x).ToList();
                    List<BookmarkEnd> listbookmarkend = section.GetChildNodes(NodeType.BookmarkEnd, true).Select(x => (BookmarkEnd)x).ToList();

                    NodeCollection paras = section.Body.GetChildNodes(NodeType.Any, false);

                    foreach (Node pNode in paras)
                    {
                        //Console.WriteLine(pNode.ToString(SaveFormat.Text));
                        if (pNode.Range.Text.Contains("The different strategies employed to immobilize "))
                        {
                            Console.WriteLine("dsd");
                        }

                        if (pNode.NodeType == NodeType.StructuredDocumentTag)
                        {
                            StructuredDocumentTag sdtag = (StructuredDocumentTag)pNode;
                            foreach (var stag in sdtag)
                            {
                                Paragraph stagpara = stag as Paragraph;
                                string stylename = "";
                                if (stagpara != null)
                                {
                                    if (stagpara.ParagraphFormat != null && stagpara.ParagraphFormat.StyleName != null)
                                    {
                                        stylename = stagpara.ParagraphFormat.StyleName;
                                    }

                                    XElement ptag = new XElement("p");
                                    ptag.Add(new XAttribute("class", stylename));
                                    List<tags> runtext = new List<tags>();

                                    foreach (Node node in stagpara.GetChildNodes(NodeType.Any, false))
                                    {
                                        if (node.NodeType == NodeType.Run)
                                        {
                                            Run run = node as Run;
                                            tags tags = new tags();

                                            if (run.Font.Bold && run.Font.Italic)
                                            {
                                                tags.name = "BoldItalic";
                                            }
                                            else if (run.Font.Bold)
                                            {
                                                tags.name = "Bold";
                                            }
                                            else if (run.Font.Italic)
                                            {
                                                tags.name = "Italic";
                                            }
                                            if (run.Font.Subscript)
                                            {
                                                tags.name += "Subscript";
                                            }
                                            else if (run.Font.Superscript)
                                            {
                                                tags.name += "Superscript";
                                            }                                            
                                            if (string.IsNullOrEmpty(tags.name))
                                            {
                                                tags.name = "Text";
                                            }
                                            tags.content = run.Text;
                                            runtext.Add(tags);
                                        }

                                        else if (node.NodeType == NodeType.OfficeMath)
                                        {
                                            tags tags = new tags();
                                            OfficeMath omath = node as OfficeMath;
                                            XElement math = MainConversion.eqnconvert(omath, doc);
                                            tags.name = "Math";
                                            tags.mathnode = math;
                                            runtext.Add(tags);
                                        }
                                    }

                                    if (runtext.Count > 0)
                                    {

                                        foreach (tags tag in runtext)
                                        {
                                            switch (tag.name)
                                            {
                                                case "BoldItalic":
                                                    XElement b1 = new XElement("b");
                                                    XElement i1 = new XElement("i");
                                                    XText text1 = new XText(tag.content);
                                                    i1.Add(text1);
                                                    b1.Add(i1);
                                                    ptag.Add(b1);
                                                    break;
                                                case "Bold":
                                                    XElement b2 = new XElement("b");
                                                    XText text2 = new XText(tag.content);
                                                    b2.Add(text2);
                                                    ptag.Add(b2);
                                                    break;
                                                case "Italic":
                                                    XElement i3 = new XElement("i");
                                                    XText text3 = new XText(tag.content);
                                                    i3.Add(text3);
                                                    ptag.Add(i3);
                                                    break;
                                                case "Subscript":
                                                    XElement sub4 = new XElement("sub");
                                                    XText text4 = new XText(tag.content);
                                                    sub4.Add(text4);
                                                    ptag.Add(sub4);
                                                    break;
                                                case "Superscript":
                                                    XElement sup5 = new XElement("sup");
                                                    XText text5 = new XText(tag.content);
                                                    sup5.Add(text5);
                                                    ptag.Add(sup5);
                                                    break;
                                                case "BoldItalicSubscript":
                                                    XElement sub6 = new XElement("sub");
                                                    XElement b6 = new XElement("b");
                                                    XElement i6 = new XElement("i");
                                                    XText text6 = new XText(tag.content);
                                                    i6.Add(text6);
                                                    b6.Add(i6);
                                                    sub6.Add(b6);
                                                    ptag.Add(sub6);
                                                    break;
                                                case "BoldItalicSuperscript":
                                                    XElement sup7 = new XElement("sup");
                                                    XElement b7 = new XElement("b");
                                                    XElement i7 = new XElement("i");
                                                    XText text7 = new XText(tag.content);
                                                    i7.Add(text7);
                                                    b7.Add(i7);
                                                    sup7.Add(b7);
                                                    ptag.Add(sup7);
                                                    break;
                                                case "BoldSubscript":
                                                    XElement sub8 = new XElement("sub");
                                                    XElement b8 = new XElement("b");
                                                    XText text8 = new XText(tag.content);
                                                    b8.Add(text8);
                                                    sub8.Add(b8);
                                                    ptag.Add(sub8);
                                                    break;
                                                case "ItalicSuperscript":
                                                    XElement sup9 = new XElement("sup");
                                                    XElement i9 = new XElement("i");
                                                    XText text9 = new XText(tag.content);
                                                    i9.Add(text9);
                                                    sup9.Add(i9);
                                                    ptag.Add(sup9);
                                                    break;
                                                case "BoldSuperscript":
                                                    XElement sup10 = new XElement("sup");
                                                    XElement b10 = new XElement("b");
                                                    XText text10 = new XText(tag.content);
                                                    b10.Add(text10);
                                                    sup10.Add(b10);
                                                    ptag.Add(sup10);
                                                    break;
                                                case "ItalicSubscript":
                                                    XElement sub11 = new XElement("sub");
                                                    XElement i11 = new XElement("i");
                                                    XText text11 = new XText(tag.content);
                                                    i11.Add(text11);
                                                    sub11.Add(i11);
                                                    ptag.Add(sub11);
                                                    break;
                                                case "Text":
                                                    XText text12 = new XText(tag.content);
                                                    ptag.Add(text12);
                                                    break;
                                                case "Math":
                                                    ptag.Add(tag.mathnode);
                                                    break;
                                            }

                                        }

                                    }

                                    try
                                    {
                                        // XElement temptag = XElement.Parse(WebUtility.HtmlDecode(ptag.ToString()));
                                        XElement temptag = XElement.Parse(ptag.ToString(), System.Xml.Linq.LoadOptions.PreserveWhitespace);
                                        root.Add(temptag);
                                    }
                                    catch (Exception ex)
                                    {
                                        root.Add(ptag);
                                        var err = ex.Message;
                                    }

                                }

                                //string mm = "";
                            }


                        }

                        #region old paragarph code
                        //if (pNode.NodeType == NodeType.Paragraph)
                        //{
                        //    Paragraph para = pNode as Paragraph;
                        //    string stylename = "";

                        //    if (para.ParagraphFormat != null && para.ParagraphFormat.StyleName != null)
                        //    {
                        //        stylename = para.ParagraphFormat.StyleName;
                        //    }
                        //    XElement pLbllist = GetListLabelText(para, doc);

                        //    //if (stylename == "Omath_With_No")
                        //    //{
                        //    //    string ss_ = "";
                        //    //}

                        //    XElement ptag = new XElement("p");
                        //    ptag.Add(new XAttribute("class", stylename));
                        //    List<tags> runtext = new List<tags>();

                        //    foreach (Node node in para.GetChildNodes(NodeType.Any , false))
                        //    {

                        //        if (node.NodeType == NodeType.Run)
                        //        {
                        //            Run run = node as Run;
                        //            tags tags = new tags();
                        //            if (run.Font.Bold && run.Font.Italic)
                        //            {
                        //                tags.name = "BoldItalic";
                        //            }
                        //            else if (run.Font.Bold)
                        //            {
                        //                tags.name = "Bold";
                        //            }
                        //            else if (run.Font.Italic)
                        //            {
                        //                tags.name = "Italic";
                        //            }
                        //            if (run.Font.Subscript)
                        //            {
                        //                tags.name += "Subscript";
                        //            }
                        //            else if (run.Font.Superscript)
                        //            {
                        //                tags.name += "Superscript";
                        //            }
                        //            if (string.IsNullOrEmpty(tags.name))
                        //            {
                        //                tags.name = "Text";
                        //            }
                        //            if (ElsevierConversion.lstSymbolFontName.Exists(x => x == run.Font.Name))
                        //            {
                        //                tags.name = "unknownchar";
                        //                tags.fontName = run.Font.Name;                                       
                        //                //if (run.Range.Fields.Count ()>0 && run.Range.Fields[0].Type  == FieldType.FieldSymbol)
                        //                //{
                        //                //    string stCode = ((FieldSymbol)(run.Range.Fields[0])).GetFieldCode();
                        //                //}

                        //            }

                        //            tags.content = run.Text;
                        //            runtext.Add(tags);
                        //        }
                        //        else if (node.NodeType == NodeType.OfficeMath)
                        //        {
                        //            tags tags = new tags();
                        //            OfficeMath omath = node as OfficeMath;
                        //            XElement math = ElsevierConversion.eqnconvert(omath, doc);
                        //            tags.name = "Math";
                        //            tags.mathnode = math;
                        //            runtext.Add(tags);
                        //        }
                        //        else if (node.NodeType == NodeType.StructuredDocumentTag)
                        //        {
                        //            StructuredDocumentTag sDTRun = (StructuredDocumentTag)node;
                        //            if (sDTRun.SdtType == SdtType.Checkbox)
                        //            {
                        //                //Run run = node as Run;
                        //                Run runN = new Run(doc);

                        //                if (sDTRun.Checked)
                        //                {
                        //                    runN.Text = char.ConvertFromUtf32(9746);
                        //                }
                        //                else
                        //                {
                        //                    runN.Text = char.ConvertFromUtf32(9744);
                        //                }
                        //                sDTRun.ParentNode.InsertAfter(runN, node);
                        //                sDTRun.Remove();

                        //            }
                        //        }
                        //    }

                        //    //ptag.Value= new string(ptag.Value.Where(ch => XmlConvert.IsXmlChar(ch)).ToArray());


                        //    if (runtext.Count > 0)
                        //    {

                        //        foreach (tags tag in runtext)
                        //        {
                        //            switch (tag.name)
                        //            {
                        //                case "BoldItalic":
                        //                    XElement b1 = new XElement("b");
                        //                    XElement i1 = new XElement("i");
                        //                    XText text1 = new XText(tag.content);
                        //                    i1.Add(text1);
                        //                    b1.Add(i1);
                        //                    ptag.Add(b1);
                        //                    break;
                        //                case "Bold":
                        //                    XElement b2 = new XElement("b");
                        //                    XText text2 = new XText(tag.content);
                        //                    b2.Add(text2);
                        //                    ptag.Add(b2);
                        //                    break;
                        //                case "Italic":
                        //                    XElement i3 = new XElement("i");
                        //                    XText text3 = new XText(tag.content);
                        //                    i3.Add(text3);
                        //                    ptag.Add(i3);
                        //                    break;
                        //                case "Subscript":
                        //                    XElement sub4 = new XElement("sub");
                        //                    XText text4 = new XText(tag.content);
                        //                    sub4.Add(text4);
                        //                    ptag.Add(sub4);
                        //                    break;
                        //                case "Superscript":
                        //                    XElement sup5 = new XElement("sup");
                        //                    XText text5 = new XText(tag.content);
                        //                    sup5.Add(text5);
                        //                    ptag.Add(sup5);
                        //                    break;
                        //                case "unknownchar":

                        //                    XElement sup16=new XElement("unknownchar", new XAttribute("class", tag.fontName), new XAttribute("style", "font-family:" + tag.fontName));
                        //                    XText text16 = new XText(tag.content);
                        //                    sup16.Add(text16);
                        //                    ptag.Add(sup16);
                        //                    break;
                        //                case "BoldItalicSubscript":
                        //                    XElement sub6 = new XElement("sub");
                        //                    XElement b6 = new XElement("b");
                        //                    XElement i6 = new XElement("i");
                        //                    XText text6 = new XText(tag.content);
                        //                    i6.Add(text6);
                        //                    b6.Add(i6);
                        //                    sub6.Add(b6);
                        //                    ptag.Add(sub6);
                        //                    break;
                        //                case "BoldItalicSuperscript":
                        //                    XElement sup7 = new XElement("sup");
                        //                    XElement b7 = new XElement("b");
                        //                    XElement i7 = new XElement("i");
                        //                    XText text7 = new XText(tag.content);
                        //                    i7.Add(text7);
                        //                    b7.Add(i7);
                        //                    sup7.Add(b7);
                        //                    ptag.Add(sup7);
                        //                    break;
                        //                case "BoldSubscript":
                        //                    XElement sub8 = new XElement("sub");
                        //                    XElement b8 = new XElement("b");
                        //                    XText text8 = new XText(tag.content);
                        //                    b8.Add(text8);
                        //                    sub8.Add(b8);
                        //                    ptag.Add(sub8);
                        //                    break;
                        //                case "ItalicSuperscript":
                        //                    XElement sup9 = new XElement("sup");
                        //                    XElement i9 = new XElement("i");
                        //                    XText text9 = new XText(tag.content);
                        //                    i9.Add(text9);
                        //                    sup9.Add(i9);
                        //                    ptag.Add(sup9);
                        //                    break;
                        //                case "BoldSuperscript":
                        //                    XElement sup10 = new XElement("sup");
                        //                    XElement b10 = new XElement("b");
                        //                    XText text10 = new XText(tag.content);
                        //                    b10.Add(text10);
                        //                    sup10.Add(b10);
                        //                    ptag.Add(sup10);
                        //                    break;
                        //                case "ItalicSubscript":
                        //                    XElement sub11 = new XElement("sub");
                        //                    XElement i11 = new XElement("i");
                        //                    XText text11 = new XText(tag.content);
                        //                    i11.Add(text11);
                        //                    sub11.Add(i11);
                        //                    ptag.Add(sub11);
                        //                    break;
                        //                case "Text":
                        //                    XText text12 = new XText(tag.content);
                        //                    ptag.Add(text12);
                        //                    break;
                        //                case "Math":
                        //                    ptag.Add(tag.mathnode);
                        //                    break;
                        //            }

                        //        }

                        //    }
                        //    //if (ptag.Value != "" && ptag.Value != null && ptag.Value.Contains("Educational Aims"))
                        //    //{
                        //    //    string mm1 = "";
                        //    //}
                        //    if (pLbllist != null)
                        //    {
                        //        ptag.AddFirst(pLbllist);
                        //    }
                        //    if (ptag.Value != "" && ptag.Value != null && (ptag.Value.Contains("\v") || ptag.Value.Contains("\u001f") || ptag.Value.Contains("\u001e")))
                        //    {
                        //        string st = WebUtility.HtmlDecode(ptag.Value);
                        //        ptag.Value = ptag.Value.Replace("\v", "");
                        //        ptag.Value = ptag.Value.Replace("\u001f", "");
                        //        ptag.Value = ptag.Value.Replace("\u001e", "");
                        //    }
                        //    try
                        //    {
                        //        //XElement temptag = XElement.Parse(WebUtility.HtmlDecode(ptag.ToString()));
                        //        root.Add(ptag);
                        //        //root.Add(temptag);
                        //    }
                        //    catch (Exception ex)
                        //    {
                        //        root.Add(ptag);
                        //        var err = ex.Message;
                        //    }

                        //}
                        #endregion


                        if (pNode.NodeType == NodeType.Paragraph)
                        {
                            GetParagraphNodes(ref doc, pNode, ref root, footnoteOptions, endnoteOptions);
                        }
                        else if (pNode.NodeType == NodeType.Table)
                        {
                            Table table = pNode as Table;
                            XElement xtable = MainConversion.tableconvert(table, doc);
                            //root.Add(xtable);
                            XElement MissTabLabel = new XElement("MissTabLabel");
                            bool isTable = true;
                            foreach (Row rw in table.Rows)
                            {
                                foreach (Cell cl in rw.Cells)
                                {
                                    foreach (Paragraph pr in cl.Paragraphs)
                                    {
                                        string prval = pr.ToString(SaveFormat.Text);
                                        string stytype = pr.ParagraphFormat.StyleName;

                                        if (pr.IsListItem)
                                        {
                                            ListLabel label = pr.ListLabel;
                                            if (label != null)
                                            {
                                                XElement listLabelElement = new XElement("label");
                                                listLabelElement.Add(new XText(label.LabelString));
                                                MissTabLabel.Add(listLabelElement);
                                            }
                                        }

                                        //string ss_ = "";

                                        //if (prval != null && prval != "" && prval.Contains("Training Procedure based"))
                                        //{
                                        //    string rr_ = "";
                                        //}
                                        List<tags> runtext = new List<tags>();                                        

                                        //foreach (Node node in pr.GetChildNodes(NodeType.Any, false))
                                        //{
                                        //    if (node.NodeType == NodeType.Shape)
                                        //    {
                                        //        Aspose.Words.Drawing.Shape shape = node as Aspose.Words.Drawing.Shape;
                                        //        if (shape.OleFormat == null)
                                        //        {
                                        //            tags tags = new tags();
                                        //            tags.name = "InlineImage";
                                        //            tags.content = "Inline Image";
                                        //            runtext.Add(tags);
                                        //        }
                                        //    }
                                        //}

                                        XElement ptag = new XElement("p");
                                        ptag.Add(new XAttribute("class", stytype));                                        

                                        if (stytype != null && stytype != "" && stytype.ToLower().ToString().Trim() != "normal" && prval != "" && prval != null && stytype.ToLower().ToString().Trim() != "no spacing" && stytype.ToLower().ToString().Trim() != "list paragraph" && stytype.ToLower().ToString().Trim() != "table head" && stytype.ToLower().ToString().Trim() != "tabhead" && stytype.ToLower().ToString().Trim() != "tabbody")
                                        {
                                            
                                            isTable = false;
                                            foreach (Node node in pr.GetChildNodes(NodeType.Any, false))
                                            {
                                                if (node.NodeType == NodeType.Run)
                                                {
                                                    Run run = node as Run;
                                                    tags tags = new tags();


                                                    if (run.Font.Bold && run.Font.Italic)
                                                    {
                                                        tags.name = "BoldItalic";
                                                    }
                                                    else if (run.Font.Bold)
                                                    {
                                                        tags.name = "Bold";
                                                    }
                                                    else if (run.Font.Italic)
                                                    {
                                                        tags.name = "Italic";
                                                    }
                                                    if (run.Font.Subscript)
                                                    {
                                                        tags.name += "Subscript";
                                                    }
                                                    else if (run.Font.Superscript)
                                                    {
                                                        tags.name += "Superscript";
                                                    }
                                                    if (string.IsNullOrEmpty(tags.name))
                                                    {
                                                        tags.name = "Text";
                                                    }
                                                    tags.content = run.Text;
                                                    runtext.Add(tags);
                                                }
                                                else if (node.NodeType == NodeType.OfficeMath)
                                                {
                                                    tags tags = new tags();
                                                    OfficeMath omath = node as OfficeMath;
                                                    XElement math = MainConversion.eqnconvert(omath, doc);
                                                    tags.name = "Math";
                                                    tags.mathnode = math;
                                                    runtext.Add(tags);
                                                }
                                            }
                                        }

                                            //ptag.Value= new string(ptag.Value.Where(ch => XmlConvert.IsXmlChar(ch)).ToArray());


                                            if (runtext.Count > 0)
                                            {
                                                foreach (tags tag in runtext)
                                                {
                                                    switch (tag.name)
                                                    {
                                                        case "BoldItalic":
                                                            XElement b1 = new XElement("b");
                                                            XElement i1 = new XElement("i");
                                                            XText text1 = new XText(tag.content);
                                                            i1.Add(text1);
                                                            b1.Add(i1);
                                                            ptag.Add(b1);
                                                            break;
                                                        case "Bold":
                                                            XElement b2 = new XElement("b");
                                                            XText text2 = new XText(tag.content);
                                                            b2.Add(text2);
                                                            ptag.Add(b2);
                                                            break;
                                                        case "Italic":
                                                            XElement i3 = new XElement("i");
                                                            XText text3 = new XText(tag.content);
                                                            i3.Add(text3);
                                                            ptag.Add(i3);
                                                            break;
                                                        case "Subscript":
                                                            XElement sub4 = new XElement("sub");
                                                            XText text4 = new XText(tag.content);
                                                            sub4.Add(text4);
                                                            ptag.Add(sub4);
                                                            break;
                                                        case "Superscript":
                                                            XElement sup5 = new XElement("sup");
                                                            XText text5 = new XText(tag.content);
                                                            sup5.Add(text5);
                                                            ptag.Add(sup5);
                                                            break;
                                                        case "BoldItalicSubscript":
                                                            XElement sub6 = new XElement("sub");
                                                            XElement b6 = new XElement("b");
                                                            XElement i6 = new XElement("i");
                                                            XText text6 = new XText(tag.content);
                                                            i6.Add(text6);
                                                            b6.Add(i6);
                                                            sub6.Add(b6);
                                                            ptag.Add(sub6);
                                                            break;
                                                        case "BoldItalicSuperscript":
                                                            XElement sup7 = new XElement("sup");
                                                            XElement b7 = new XElement("b");
                                                            XElement i7 = new XElement("i");
                                                            XText text7 = new XText(tag.content);
                                                            i7.Add(text7);
                                                            b7.Add(i7);
                                                            sup7.Add(b7);
                                                            ptag.Add(sup7);
                                                            break;
                                                        case "BoldSubscript":
                                                            XElement sub8 = new XElement("sub");
                                                            XElement b8 = new XElement("b");
                                                            XText text8 = new XText(tag.content);
                                                            b8.Add(text8);
                                                            sub8.Add(b8);
                                                            ptag.Add(sub8);
                                                            break;
                                                        case "ItalicSuperscript":
                                                            XElement sup9 = new XElement("sup");
                                                            XElement i9 = new XElement("i");
                                                            XText text9 = new XText(tag.content);
                                                            i9.Add(text9);
                                                            sup9.Add(i9);
                                                            ptag.Add(sup9);
                                                            break;
                                                        case "BoldSuperscript":
                                                            XElement sup10 = new XElement("sup");
                                                            XElement b10 = new XElement("b");
                                                            XText text10 = new XText(tag.content);
                                                            b10.Add(text10);
                                                            sup10.Add(b10);
                                                            ptag.Add(sup10);
                                                            break;
                                                        case "ItalicSubscript":
                                                            XElement sub11 = new XElement("sub");
                                                            XElement i11 = new XElement("b");
                                                            XText text11 = new XText(tag.content);
                                                            i11.Add(text11);
                                                            sub11.Add(i11);
                                                            ptag.Add(sub11);
                                                            break;
                                                        case "Text":
                                                            XText text12 = new XText(tag.content);
                                                            ptag.Add(text12);
                                                            break;
                                                        case "Math":
                                                            ptag.Add(tag.mathnode);
                                                            break;
                                                    case "InlineImage":
                                                        ptag.Add(new XElement("inline-graphic"));
                                                        break;
                                                    case "DisplayImage":
                                                        ptag.Add(new XElement("graphic"));
                                                        break;
                                                    case "UnKnownTag":
                                                        ptag.Add(new XElement("UnKnownTag", tag.content));
                                                        break;
                                                }

                                                }

                                            }
                                            if (ptag.Value != "" && ptag.Value != null && ptag.Value.Contains("\v"))
                                            {
                                                string st = WebUtility.HtmlDecode(ptag.Value);
                                                ptag.Value = ptag.Value.Replace("\v", "");
                                            }
                                            try
                                            {
                                            //XElement temptag = XElement.Parse(WebUtility.HtmlDecode(ptag.ToString()));
                                            root.Add(ptag);
                                                //root.Add(temptag);
                                            }
                                            catch (Exception ex)
                                            {
                                                root.Add(ptag);
                                                var err = ex.Message;
                                            }
                                    }
                                }
                            }
                            if(xtable.Descendants("list-item").ToList().Count()>0 && MissTabLabel.Descendants("label").ToList().Count()>0 && xtable.Descendants("list-item").ToList().Count() == MissTabLabel.Descendants("label").ToList().Count())
                            {
                                int lislabCount = 0;
                                List<XElement> Lcorrlabel = MissTabLabel.Descendants("label").ToList();
                                foreach (var lisitem in xtable.Descendants("list-item").ToList())
                                {
                                    if(!lisitem.Descendants("label").Any())
                                    {
                                        lisitem.AddFirst(Lcorrlabel[lislabCount]);
                                    }
                                    lislabCount++;
                                }
                            }
                            if (isTable == true)
                            {
                                try
                                {
                                    if (xtable != null)
                                    {
                                        string tblstr = xtable.ToString().Replace("&amp;", "&");

                                        XElement temptag = XElement.Parse(tblstr);// WebUtility.HtmlDecode(tblstr));
                                                                                  //root.Add(ptag);
                                        root.Add(temptag);
                                    }
                                    else
                                    {
                                        Console.WriteLine("table not conveted in doc to html.....");
                                    }
                                }
                                catch (Exception ex)
                                {
                                    root.Add(xtable);
                                    var err = ex.Message;
                                }
                            }

                        }
                        else if (pNode.NodeType == NodeType.Footnote)
                        {
                            Footnote fNote = (Footnote)pNode;
                            NodeCollection footNodes = fNote.GetChildNodes(NodeType.Any, false);
                            foreach (Node fNode in footNodes)
                            {
                                if (fNode.NodeType == NodeType.Paragraph) GetParagraphNodes(ref doc, pNode, ref root, footnoteOptions, endnoteOptions);
                            }
                        }
                    }
                    #region Footnote
                    footnoteIndexGenerator = new FootnoteIndexGenerator(layoutCollector);
                    endnoteIndexGenerator = new FootnoteIndexGenerator(layoutCollector);
                    foreach (Footnote fT in listFootnotes)
                    {
                        NodeCollection footNodes = fT.GetChildNodes(NodeType.Any, false);
                        if (fT.FootnoteType == FootnoteType.Footnote)
                        {
                            string dN = GetDisplayNumberofFootnote(fT, footnoteOptions, endnoteOptions, endnoteIndexGenerator, footnoteIndexGenerator);
                            root.Add(new XElement("FootnoteText", new XElement("label", dN)));
                        }
                        else
                        {
                            string dN = GetDisplayNumberofFootnote(fT, footnoteOptions, endnoteOptions, endnoteIndexGenerator, footnoteIndexGenerator);
                            root.Add(new XElement("EndnoteText", new XElement("label", dN)));
                        }
                        foreach (Node fNode in footNodes)
                        {
                            if (fNode.NodeType == NodeType.Paragraph) GetParagraphNodes(ref doc, fNode, ref root, footnoteOptions, endnoteOptions);
                        }
                    }
                    #endregion
                }
                #endregion
                Console.WriteLine("Aspose end");
                return root;
            }
            catch (Exception ex) { Console.WriteLine("Aspose Main Error:" + ex.Message); }
            return root;
        }


        public static void fieldunlinkprocess(Aspose.Words.Document doc)
        {
            doc.Range.Fields.ToList().ForEach(field =>
            {
                string fieldCode = field.GetFieldCode();
                if(field.Type == FieldType.FieldAddin && field.GetFieldCode().Contains("ADDIN EN.CITE.DATA"))
                {
                    field.Unlink();
                }
            });

        }

        public static string GetDisplayNumberofFootnote(Footnote footnote, FootnoteOptions footnoteOptions, EndnoteOptions endnoteOptions, FootnoteIndexGenerator endnoteIndexGenerator, FootnoteIndexGenerator footnoteIndexGenerator)
        {

            string displayNumber = string.Empty;
            try
            {
                if (footnote.IsAuto)
                {
                    if (footnote.FootnoteType == FootnoteType.Footnote)
                    {
                        displayNumber = footnoteIndexGenerator.GenerateNextFootnoteIndex(
                            footnote,
                            footnoteOptions.RestartRule,
                            footnoteOptions.NumberStyle,
                            footnoteOptions.StartNumber);
                    }
                    else
                    {
                        displayNumber = endnoteIndexGenerator.GenerateNextFootnoteIndex(
                            footnote,
                            endnoteOptions.RestartRule,
                            endnoteOptions.NumberStyle,
                            endnoteOptions.StartNumber);
                    }
                }
                else
                {
                    displayNumber = footnote.ReferenceMark;
                }
                return displayNumber;
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
            }
            return displayNumber;
        }
        public static void SetRunTags(List<tags> listRunText, ref XElement ptag)
        {

            if (listRunText.Count > 0)
            {
                foreach (tags tag in listRunText)
                {
                    switch (tag.name)
                    {
                        case "Text":

                            if (tag != null && tag.lstFormatTag != null && tag.lstFormatTag.Count > 0)
                            {
                                XElement xR = new XElement("R");
                                foreach (string str in tag.lstFormatTag)
                                {
                                    switch (str)
                                    {
                                        case "Bold":
                                            if (xR.HasElements)
                                            {
                                                xR.Add(new XElement("b", xR.Nodes()));
                                                xR.FirstNode.Remove();
                                            }
                                            else { xR.Add(new XElement("b", tag.content)); }
                                            break;
                                        case "sc":
                                            if (xR.HasElements)
                                            {
                                                xR.Add(new XElement("sc", xR.Nodes()));
                                                xR.FirstNode.Remove();
                                            }
                                            else { xR.Add(new XElement("sc", tag.content)); }
                                            break;
                                        case "ac":
                                            if (xR.HasElements)
                                            {
                                                xR.Add(new XElement("ac", xR.Nodes()));
                                                xR.FirstNode.Remove();
                                            }
                                            else { xR.Add(new XElement("ac", tag.content)); }
                                            break;
                                        case "Italic":
                                            if (xR.HasElements)
                                            {
                                                xR.Add(new XElement("i", xR.Nodes()));
                                                xR.FirstNode.Remove();
                                            }
                                            else { xR.Add(new XElement("i", tag.content)); }
                                            break;
                                        case "Subscript":
                                            if (xR.HasElements)
                                            {
                                                xR.Add(new XElement("sub", xR.Nodes()));
                                                xR.FirstNode.Remove();
                                            }
                                            else { xR.Add(new XElement("sub", tag.content)); }
                                            break;
                                        case "Superscript":
                                            if (xR.HasElements)
                                            {
                                                xR.Add(new XElement("sup", xR.Nodes()));
                                                xR.FirstNode.Remove();
                                            }
                                            else { xR.Add(new XElement("sup", tag.content)); }
                                            break;
                                        case "underline_single":
                                            if (xR.HasElements)
                                            {
                                                xR.Add(new XElement("underline", xR.Nodes()));
                                                xR.FirstNode.Remove();
                                            }
                                            else { xR.Add(new XElement("underline", tag.content)); }
                                            break;
                                        case "unknownchar":
                                            if (xR.HasElements)
                                            {
                                                xR.Add(new XElement("unknownchar", new XAttribute("class", tag.fontName), new XAttribute("style", "font-family:" + tag.fontName), xR.Nodes()));
                                                xR.FirstNode.Remove();
                                            }
                                            else { xR.Add(new XElement("unknownchar", new XAttribute("class", tag.fontName), new XAttribute("style", "font-family:" + tag.fontName), tag.content)); }

                                            break;
                                    }

                                }
                                ptag.Add(xR.Nodes());
                            }
                            else
                            { ptag.Add(new XText(tag.content)); }
                            break;
                        case "Math":
                            ptag.Add(tag.mathnode);
                            break;
                        case "Note":
                            ptag.Add(tag.notesnode);
                            break;
                        case "MathError":
                            ptag.Add(new XElement("MathError", tag.content));
                            break;
                        case "Text2MathML":
                            ptag.Add(new XElement ("Text2MathML",tag.content));
                            break;
                        case "ImageMath":
                            ptag.Add(new XElement("ImageMath", tag.content));
                            break;
                        case "ImageTable":
                            ptag.Add(new XElement("ImageTable", tag.content));
                            break;
                        case "MathImage":
                            ptag.Add(new XElement("MathImage", tag.content));
                            break;
                        case "InlineImage":
                            ptag.Add(new XElement("inline-graphic", tag.content));
                            break;
                        case "DisplayImage":
                            ptag.Add(new XElement("graphic", tag.content));
                            break; 
                        case "UnKnownTag":                            
                            ptag.Add(new XElement("UnKnownTag", tag.content));
                            break; 
                    }

                }

            }

        }
        public static tags GetRunTags(Run run)
        {
            tags tags = new tags();
            List<string> lstFormatTag = new List<string>();
            if (run.Font.Bold) lstFormatTag.Add("Bold");
            if (run.Font.Italic) lstFormatTag.Add("Italic");
            if (run.Font.Subscript) lstFormatTag.Add("Subscript");
            if (run.Font.Superscript) lstFormatTag.Add("Superscript");
            if (run.Font.AllCaps) lstFormatTag.Add("ac");
            if (run.Font.SmallCaps) lstFormatTag.Add("sc");
            if (run.Font.Underline.ToString() == "Single") lstFormatTag.Add("underline_single");
            if (GlobalV.lstSymbolFontName.Exists(x => x == run.Font.Name))
            {
                lstFormatTag.Add("unknownchar");
                tags.fontName = run.Font.Name;
            }
            if (lstFormatTag.Count > 0) tags.lstFormatTag = lstFormatTag;
            return tags;
        }
        public static void GetParagraphNodes(ref Aspose.Words.Document doc, Node pNode, ref XElement root, FootnoteOptions footnoteOptions, EndnoteOptions endnoteOptions)
        {
            if (pNode.NodeType == NodeType.Paragraph)
            {
                Paragraph para = pNode as Paragraph;
                string stylename = "";

                if (para.ParagraphFormat != null && para.ParagraphFormat.StyleName != null)
                {
                    stylename = para.ParagraphFormat.StyleName;
                }
                XElement pLbllist = GetListLabelText(para, doc);

                XElement ptag = new XElement("p");
                ptag.Add(new XAttribute("class", stylename));
                StampListMetadata(para, ptag);
                List<tags> runtext = new List<tags>();

                bool uncertainbookmark = false;
                foreach (Node node in para.GetChildNodes(NodeType.Any, false))
                {
                    if (node.NodeType == NodeType.Run)
                    {
                        Run run = node as Run;
                        tags tags = new tags();
                        tags = GetRunTags(run);
                        if (string.IsNullOrEmpty(tags.name))
                        {
                            tags.name = "Text";
                        }
                        //
                        //if (run.Font.Bold && run.Font.Italic)
                        //{
                        //    tags.name = "BoldItalic";
                        //}
                        //else if (run.Font.Bold)
                        //{
                        //    tags.name = "Bold";
                        //}
                        //else if (run.Font.Italic)
                        //{
                        //    tags.name = "Italic";
                        //}
                        //if (run.Font.Subscript)
                        //{
                        //    tags.name += "Subscript";
                        //}
                        //else if (run.Font.Superscript)
                        //{
                        //    tags.name += "Superscript";
                        //}
                        //if (string.IsNullOrEmpty(tags.name))
                        //{
                        //    tags.name = "Text";
                        //}
                        //if (GlobalV.lstSymbolFontName.Exists(x => x == run.Font.Name))
                        //{
                        //    tags.name = "unknownchar";
                        //    tags.fontName = run.Font.Name;
                        //}

                        tags.content = run.Text;
                        runtext.Add(tags);
                    }
                    else if (node.NodeType == NodeType.OfficeMath)
                    {
                        tags tags = new tags();
                        OfficeMath omath = node as OfficeMath;
                        XElement math = MainConversion.eqnconvert(omath, doc);
                        tags.name = "Math";
                        tags.mathnode = math;
                        runtext.Add(tags);
                    }
                    else if (node.NodeType == NodeType.Comment)
                    {
                        if (node.Range.Text.Contains("Math Given as Image. Please Check"))
                        {
                            tags tags = new tags();
                            tags.name = "ImageMath";
                            tags.content = "Image";
                            runtext.Add(tags);
                        }
                        else if (node.Range.Text.Contains("Inline Image given in Table. Please Check"))
                        {
                            tags tags = new tags();
                            tags.name = "ImageTable";
                            tags.content = "Image";
                            runtext.Add(tags);
                        }
                        else if (node.Range.Text.Contains("Table Given as Image"))
                        {
                            tags tags = new tags();
                            tags.name = "ImageTable";
                            tags.content = "Image";
                            runtext.Add(tags);
                        }
                        else if (node.Range.Text.Contains("Math Inserted by tool. Please Check"))
                        {
                            tags tags = new tags();
                            tags.name = "MathImage";
                            tags.content = "Image";
                            runtext.Add(tags);
                        }
                        else if (node.Range.Text.Contains("Box Text Available in the Image. Please Check"))
                        {
                            tags tags = new tags();
                            tags.name = "DisplayImage";
                            tags.content = "Display Image";
                            runtext.Add(tags);
                        }
                        else 
                        {
                            tags tags = new tags();
                            tags.name = "UnKnownTag";
                            tags.content = Regex.Replace(Regex.Replace(node.Range.Text.ToString(), @"\r(\n)?", ""), @"", "");
                            runtext.Add(tags);
                        }//Box Text Available in the Image. Please Check
                    }
                    else if (node.NodeType == NodeType.GroupShape)
                    {
                        tags tags = new tags();
                        tags.name = "DisplayImage";
                        tags.content = "Display Image";
                        runtext.Add(tags);
                    }
                    else if (node.NodeType == NodeType.Shape)
                    {
                        Aspose.Words.Drawing.Shape shape = node as Aspose.Words.Drawing.Shape;
                        if (shape.OleFormat != null
                            && shape.OleFormat.SuggestedExtension == ".bin"
                            && shape.OleFormat.ProgId.StartsWith("Equation"))
                        {
                            tags tags = new tags();
                            string dmoetAppPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Supporting_files", "Math", "DMOET.exe");
                            string MTPdllPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Supporting_files", "Math", "MT6.dll");
                            string path = Path.Combine(_pathinfo.FileDirectory, "Temp");
                            string mathtypeOutput = MathTypeEquationProcess(shape, path, dmoetAppPath);
                            if (!string.IsNullOrEmpty(mathtypeOutput))
                            {
                                XElement math = XElement.Parse(mathtypeOutput);
                                tags.name = "Math";
                                tags.mathnode = math;
                                runtext.Add(tags);
                                Console.WriteLine("Math Found outside Run" + "=>");
                            }
                            else
                            {
                                tags.name = "MathError";
                                tags.content = "Math Text Missing";
                                runtext.Add(tags);
                                Console.WriteLine("Error Math Found outside Run" + "=>");
                            }
                        }
                        //else if (shape.OleFormat==null && shape.ParentNode.GetChildNodes(NodeType.Comment, false).Count>0)
                        else if (shape.OleFormat == null)
                        {
                            if (stylename == "myPara")
                            {
                                tags tags = new tags();
                                tags.name = "InlineImage";
                                tags.content = "Inline Image";
                                runtext.Add(tags);
                            }
                            else
                            {
                                tags tags = new tags();
                                tags.name = "DisplayImage";
                                tags.content = "Display Image";
                                runtext.Add(tags);
                            }
                            //if (shape.ParentNode.GetChildNodes(NodeType.Comment, false).First().ToString(SaveFormat.Text).Contains("Math Given as Image. Please Check"))
                            //{                               
                            //    tags tags = new tags();
                            //    tags.name = "ImageMath";
                            //    tags.content = "Image";                                
                            //    runtext.Add(tags);
                            //}                            
                            //else if (shape.ParentNode.GetChildNodes(NodeType.Comment, false).First().ToString(SaveFormat.Text).Contains("Inline Image given in Table. Please Check"))
                            //{
                            //    tags tags = new tags();
                            //    tags.name = "ImageTable";
                            //    tags.content = "Image";
                            //    runtext.Add(tags);
                            //}
                            //else if (shape.ParentNode.GetChildNodes(NodeType.Comment, false).First().ToString(SaveFormat.Text).Contains("Table Given as Image"))
                            //{
                            //    tags tags = new tags();
                            //    tags.name = "ImageTable";
                            //    tags.content = "Image";
                            //    runtext.Add(tags);
                            //}
                        }
                        else if (stylename == "myPara")
                        {
                            //karups 13042025
                            tags tags = new tags();
                            tags.name = "InlineImage";
                            tags.content = "Inline Image";
                            runtext.Add(tags);
                        }
                    }
                    else if (node.NodeType == NodeType.StructuredDocumentTag)
                    {
                        StructuredDocumentTag sDTRun = (StructuredDocumentTag)node;
                        if (sDTRun.SdtType == SdtType.Checkbox)
                        {
                            //Run run = node as Run;
                            Run runN = new Run(doc);

                            if (sDTRun.Checked)
                            {
                                runN.Text = char.ConvertFromUtf32(9746);
                            }
                            else
                            {
                                runN.Text = char.ConvertFromUtf32(9744);
                            }
                            sDTRun.ParentNode.InsertAfter(runN, node);
                            sDTRun.Remove();

                        }
                        else if (sDTRun.SdtType == SdtType.RichText)
                        {

                            if (sDTRun.Tag == "Text2MathML")
                            {
                                foreach (Node sDTNode in sDTRun.GetChildNodes(NodeType.Run, false))
                                {
                                    Run run = sDTNode as Run;
                                    if (run == null) continue;
                                    tags tags = GetRunTags(run);
                                    tags.name = "Text2MathML";
                                    tags.content = run.Text;
                                    runtext.Add(tags);
                                }

                            }
                            else
                            {
                                foreach (Node sDTNode in sDTRun.GetChildNodes(NodeType.Run, false))
                                {
                                    Run run = sDTNode as Run;
                                    if (run == null) continue;
                                    tags tags = GetRunTags(run);
                                    tags.name = "Text";
                                    tags.content = run.Text;
                                    runtext.Add(tags);
                                }
                            }
                            //XElement xRun = SetRunTags(runtext);
                        }
                    }
                    else if (node.NodeType == NodeType.Footnote)
                    {
                        tags tags = new tags();
                        tags.name = "Note";
                        Footnote footnote = (Footnote)node;
                        string dN = GetDisplayNumberofFootnote(footnote, footnoteOptions, endnoteOptions, endnoteIndexGenerator, footnoteIndexGenerator);
                        if (footnote.FootnoteType == FootnoteType.Footnote)
                        {
                            tags.notesnode = new XElement("footnoteref", dN);
                        }
                        else
                        {
                            tags.notesnode = new XElement("endnoteref", dN);
                        }
                        runtext.Add(tags);
                    }
                    else if (node.NodeType == NodeType.BookmarkStart)
                    {
                        BookmarkStart bookmarkStart = (BookmarkStart)node;
                        Regex reg = new Regex(@"^(ace_)(\d+)(_uncertain)", RegexOptions.IgnoreCase);
                        if (reg.IsMatch(bookmarkStart.Name))
                        {
                            uncertainbookmark = true;
                        }
                    }
                }
                SetRunTags(runtext, ref ptag);
                #region old
                //if (runtext.Count > 0)
                //{

                //    foreach (tags tag in runtext)
                //    {
                //        switch (tag.name)
                //        {
                //            case "BoldItalic":
                //                XElement b1 = new XElement("b");
                //                XElement i1 = new XElement("i");
                //                XText text1 = new XText(tag.content);
                //                i1.Add(text1);
                //                b1.Add(i1);
                //                ptag.Add(b1);
                //                break;
                //            case "Bold":
                //                XElement b2 = new XElement("b");
                //                XText text2 = new XText(tag.content);
                //                b2.Add(text2);
                //                ptag.Add(b2);
                //                break;
                //            case "Italic":
                //                XElement i3 = new XElement("i");
                //                XText text3 = new XText(tag.content);
                //                i3.Add(text3);
                //                ptag.Add(i3);
                //                break;
                //            case "Subscript":
                //                XElement sub4 = new XElement("sub");
                //                XText text4 = new XText(tag.content);
                //                sub4.Add(text4);
                //                ptag.Add(sub4);
                //                break;
                //            case "Superscript":
                //                XElement sup5 = new XElement("sup");
                //                XText text5 = new XText(tag.content);
                //                sup5.Add(text5);
                //                ptag.Add(sup5);
                //                break;
                //            case "unknownchar":

                //                XElement sup16 = new XElement("unknownchar", new XAttribute("class",tag.fontName ), new XAttribute("style", "font-family:" + tag.fontName));
                //                XText text16 = new XText(tag.content);
                //                sup16.Add(text16);
                //                ptag.Add(sup16);
                //                break;
                //            case "BoldItalicSubscript":
                //                XElement sub6 = new XElement("sub");
                //                XElement b6 = new XElement("b");
                //                XElement i6 = new XElement("i");
                //                XText text6 = new XText(tag.content);
                //                i6.Add(text6);
                //                b6.Add(i6);
                //                sub6.Add(b6);
                //                ptag.Add(sub6);
                //                break;
                //            case "BoldItalicSuperscript":
                //                XElement sup7 = new XElement("sup");
                //                XElement b7 = new XElement("b");
                //                XElement i7 = new XElement("i");
                //                XText text7 = new XText(tag.content);
                //                i7.Add(text7);
                //                b7.Add(i7);
                //                sup7.Add(b7);
                //                ptag.Add(sup7);
                //                break;
                //            case "BoldSubscript":
                //                XElement sub8 = new XElement("sub");
                //                XElement b8 = new XElement("b");
                //                XText text8 = new XText(tag.content);
                //                b8.Add(text8);
                //                sub8.Add(b8);
                //                ptag.Add(sub8);
                //                break;
                //            case "ItalicSuperscript":
                //                XElement sup9 = new XElement("sup");
                //                XElement i9 = new XElement("i");
                //                XText text9 = new XText(tag.content);
                //                i9.Add(text9);
                //                sup9.Add(i9);
                //                ptag.Add(sup9);
                //                break;
                //            case "BoldSuperscript":
                //                XElement sup10 = new XElement("sup");
                //                XElement b10 = new XElement("b");
                //                XText text10 = new XText(tag.content);
                //                b10.Add(text10);
                //                sup10.Add(b10);
                //                ptag.Add(sup10);
                //                break;
                //            case "ItalicSubscript":
                //                XElement sub11 = new XElement("sub");
                //                XElement i11 = new XElement("i");
                //                XText text11 = new XText(tag.content);
                //                i11.Add(text11);
                //                sub11.Add(i11);
                //                ptag.Add(sub11);
                //                break;
                //            case "Text":
                //                XText text12 = new XText(tag.content);
                //                ptag.Add( text12);
                //                break;
                //            case "Math":
                //                ptag.Add(tag.mathnode);
                //                break;
                //        }

                //    }

                //}
                #endregion
                if (pLbllist != null)
                {
                    ptag.AddFirst(pLbllist);
                }
                if (ptag.Value != "" && ptag.Value != null && (ptag.Value.Contains("\v") || ptag.Value.Contains("\u001f") || ptag.Value.Contains("\u001e")))
                {
                    string st = WebUtility.HtmlDecode(ptag.Value);
                    ptag.Value = ptag.Value.Replace("\v", "");
                    ptag.Value = ptag.Value.Replace("\u001f", "");
                    ptag.Value = ptag.Value.Replace("\u001e", "");
                }
                try
                {
                    if (uncertainbookmark)
                    {
                        XElement uncertaintag = new XElement("uncertain");
                        ptag.Add(uncertaintag);
                    }

                    //XElement temptag = XElement.Parse(WebUtility.HtmlDecode(ptag.ToString()));
                    root.Add(ptag);
                    //root.Add(temptag);
                }
                catch (Exception ex)
                {
                    root.Add(ptag);
                    var err = ex.Message;
                }

            }
        }

        public static XElement GetListLabelText(Paragraph para, Aspose.Words.Document doc)
        {
            XElement xLabel = null;
            try
            {
                ListCollection lstColl = doc.Lists;
                if (para.ListFormat.IsListItem)
                {
                    //ListLevelCollection lstlevel = para.ListFormat.List.ListLevels;
                    //para.ListFormat.List.IsMultiLevel && 
                    if (lstColl.GetListByListId(para.ListFormat.List.ListId).ListLevels[para.ListFormat.ListLevelNumber].NumberStyle == NumberStyle.Bullet)
                    {
                        if (para.ListLabel != null)
                        {
                            xLabel = new XElement("label");
                            xLabel.Value = lstColl.GetListByListId(para.ListFormat.List.ListId).ListLevels[para.ListFormat.ListLevelNumber].NumberFormat;
                            xLabel.Add(new XAttribute("font", para.ListLabel.Font.Name));
                        }
                        xLabel.Add(new XAttribute("format", "bullet"));
                    }
                    else
                    {
                        if (para.ListLabel != null && lstColl.GetListByListId(para.ListFormat.List.ListId).ListLevels[para.ListFormat.ListLevelNumber].NumberStyle != NumberStyle.None)
                        {
                            xLabel = new XElement("label");
                            xLabel.Value = para.ListLabel.LabelString.ToString();
                        }

                    }
                    //lstColl.GetListByListId(para.ListFormat.List.ListId).ListLevels;
                }
                return xLabel;
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.Print(ex.Message);
                return xLabel;
            }

        }

        static string CleanAttributeValue(string value)
        {
            if (string.IsNullOrEmpty(value)) return string.Empty;
            StringBuilder builder = new StringBuilder(value.Length);
            foreach (char ch in value)
            {
                if (ch == '\t' || ch == '\n' || ch == '\r' || ch >= 0x20)
                {
                    builder.Append(ch);
                }
            }
            return builder.ToString();
        }

        static void StampListMetadata(Paragraph para, XElement target)
        {
            if (para == null || target == null) return;
            try
            {
                ListFormat format = para.ListFormat;
                if (format == null || !format.IsListItem) return;
                if (format.List != null)
                {
                    target.SetAttributeValue("numId", format.List.ListId.ToString());
                }
                target.SetAttributeValue("ilvl", format.ListLevelNumber.ToString());

                ListLevel level = format.ListLevel;
                if (level != null)
                {
                    string levelFormat = CleanAttributeValue(level.NumberFormat);
                    if (!string.IsNullOrWhiteSpace(levelFormat))
                    {
                        target.SetAttributeValue("lvlText", levelFormat);
                    }
                    string levelStyle = level.NumberStyle.ToString();
                    if (!string.IsNullOrWhiteSpace(levelStyle))
                    {
                        target.SetAttributeValue("numStyle", levelStyle);
                    }
                }

                string labelString = CleanAttributeValue(para.ListLabel?.LabelString);
                if (!string.IsNullOrWhiteSpace(labelString))
                {
                    target.SetAttributeValue("listLabel", labelString.Trim());
                }

                string listFont = CleanAttributeValue(para.ListLabel?.Font?.Name);
                if (!string.IsNullOrWhiteSpace(listFont))
                {
                    target.SetAttributeValue("listFont", listFont.Trim());
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"List metadata capture failed: {ex.Message}");
            }
        }
        public static XDocument updateGraphicalAbstractfromDocx(XDocument xDoc, string sGrAbsPath)
        {

            try
            {

                if (Path.GetExtension(sGrAbsPath).ToLower().Contains(".docx"))
                {
                    Aspose.Words.Document doc = new Aspose.Words.Document(sGrAbsPath);
                    XElement xArtic = ConvertDoctoHtml(doc);
                    XDocument xHtml = new XDocument();
                    xHtml.Add(xArtic);
                    if (xHtml != null)
                    {
                        xHtml = RemoveEmptypTag(xHtml);
                        XElement xGrapAabsHead = xHtml.XPathSelectElements("//p[@class]").Where(x => Regex.IsMatch(x.Value, graphicAbsHead, RegexOptions.IgnoreCase)).FirstOrDefault();
                        if (xGrapAabsHead != null)
                        {
                            xGrapAabsHead.Attribute("class").Value = "Graphical_Abstract_Head";
                        }


                        XElement xAuAbstract = xDoc.Descendants("ce_abstract").FirstOrDefault();
                        var KeywordTag = xDoc.Descendants("ce_keywords").FirstOrDefault();
                        if (KeywordTag == null) KeywordTag = xDoc.Descendants("ce_abstract").FirstOrDefault();
                        if (KeywordTag != null && xAuAbstract != null)
                        {
                            KeywordTag.AddBeforeSelf(xAuAbstract);
                        }
                    }
                }
                else
                {
                    XDocument xHtml = new XDocument();
                    xHtml.Add(new XElement("article"));
                    xHtml.Root.Add(new XElement("p", new XAttribute("class", "Graphical_Abstract_Head"), "Graphical abstract"));
                }

                return xDoc;
            }
            catch (Exception ex) { var err = ex; return xDoc; }
        }
        public static Run SplitRun(ref Run run, int position)
        {
            Run afterRun = (Run)run.Clone(true);
            afterRun.Text = run.Text.Substring(position);
            run.Text = run.Text.Substring((0), (0) + (position));
            run.ParentNode.InsertAfter(afterRun, run);
            return afterRun;
        }

        public static XDocument XSLTTransform(string sourceUri, string xsltUri)
        {
            try
            {
                XslCompiledTransform myXslTransform = new XslCompiledTransform();
                //myXslTransform.OutputSettings=
                myXslTransform.Load(xsltUri);
                //myXslTransform.Transform(sourceUri, outputFile);


                XsltArgumentList argList = new XsltArgumentList();

                argList.AddParam("EmphasisType", string.Empty, 1);
                argList.AddParam("TableAlignmentType", string.Empty, 2);
                XDocument tmp = new XDocument();
                XPathDocument xpd = new XPathDocument(new StringReader(sourceUri));
                using (StringWriter sr = new StringWriter())
                {
                    myXslTransform.Transform(xpd.CreateNavigator(), argList, sr);
                    tmp = XDocument.Parse(sr.ToString());
                    if (tmp != null) { return tmp; }
                }
                return null;
            }
            catch (Exception ex)
            { var err = ex; return null; }

        }
        enum THeadType { Unknown = 0, Shading = 1, Style = 2 }
        public const string _tableColumnHeadStyle = "tabHEAD";
        public const string _tableColumnHeadColor = "C0C0C0";
        public enum Status { Off = -1, Ideal = 0, On = 1 }
        public enum TableType { CALS, XHTML, NISO }
        public enum CellAlign { Cell, Column, Both }
        public enum ColumnWidthType { Points, Percentage, Asterisk }
        //public const Word.WdColor _tableColumnHead = Word.WdColor.wdColorSkyBlue;
        //public const Word.WdColor _tableRowHead = Word.WdColor.wdColorLightGreen;
        public static void TableProcess(ref XDocument doc, TableType tblType, CellAlign alignUsing, ColumnWidthType columnWidthTypeInColspec)
        {
            #region Table
            {
                foreach (XElement tgroup in doc.XPathSelectElements("//tgroup"))
                {
                    THeadType theadType = THeadType.Unknown;
                    string previous = "tbody";

                    while (true)
                    {
                        XElement row = tgroup.Element("row");
                        if (row == null) break;

                        string name = "tbody";

                        foreach (XElement entry in row.Elements("entry"))
                        {
                            XAttribute rowspan = entry.Attribute("rowspan");
                            if (rowspan != null)
                            {
                                if (rowspan.Value == "no")
                                {
                                    name = previous;
                                    goto identified;
                                }
                            }

                            if (theadType != THeadType.Style)
                            {
                                XAttribute fill = entry.Attribute("fill");
                                if (fill != null)
                                {
                                    if (fill.Value == _tableColumnHeadColor)
                                    {
                                        name = "thead";
                                        theadType = THeadType.Shading;
                                        goto identified;
                                    }
                                }
                            }

                            if (theadType != THeadType.Shading)
                            {
                                foreach (XElement p in entry.Descendants("p"))
                                {
                                    XAttribute style = p.Attribute("style");
                                    if (style != null)
                                    {
                                        if (style.Value == _tableColumnHeadStyle)
                                        {
                                            name = "thead";
                                            theadType = THeadType.Style;
                                            goto identified;
                                        }
                                    }
                                }
                            }
                        }

                    identified:
                        previous = name;

                        XElement parent = null;
                        XNode N1 = row.PreviousNode;
                        if (N1 != null)
                        {
                            if (N1.NodeType == XmlNodeType.Element)
                            {
                                XElement E1 = N1 as XElement;

                                if (E1.Name.LocalName == name) parent = E1;
                            }
                        }
                        if (parent == null)
                        {
                            row.ReplaceWith(new XElement(name, row));
                        }
                        else
                        {
                            parent.Add(row);
                            row.Remove();
                        }
                    }
                }

                foreach (XElement element in doc.XPathSelectElements("//tgroup[@direction='right_to_left' and @cols]"))
                {
                    int col = int.Parse(element.Attribute("cols").Value);

                    if (col > 0)
                    {
                        Dictionary<string, string> colnumb = new Dictionary<string, string>();
                        Dictionary<string, string> colname = new Dictionary<string, string>();

                        for (int i = 1; i <= col; ++i)
                        {
                            colnumb.Add(Convert.ToString(i), Convert.ToString(col - i + 1));
                            colname.Add(string.Format("col{0}", i), string.Format("col{0}", col - i + 1));
                        }

                        List<XElement> colspecs = new List<XElement>();

                        foreach (XElement table in element.Elements())
                        {
                            if ((table.Name == "thead") || (table.Name == "tbody"))
                            {
                                foreach (XElement row in table.Elements("row"))
                                {
                                    Stack<XElement> entries = new Stack<XElement>();
                                    foreach (XElement entry in row.Elements("entry").Reverse())
                                    {
                                        XAttribute cnum = entry.Attribute("colnum");
                                        XAttribute cnam = entry.Attribute("colname");
                                        XAttribute csta = entry.Attribute("namest");
                                        XAttribute cend = entry.Attribute("nameend");

                                        if (cnum != null) cnum.Value = colnumb[cnum.Value];
                                        if (cnam != null) cnam.Value = colname[cnam.Value];

                                        if ((csta != null) && (cend != null))
                                        {
                                            string temp = colname[csta.Value];
                                            csta.Value = colname[cend.Value];
                                            cend.Value = temp;
                                        }
                                        else if (csta != null)
                                        { csta.Remove(); }
                                        else if (cend != null)
                                        { cend.Remove(); }

                                        entries.Push(entry);

                                        entry.Remove();
                                    }

                                    while (entries.Count > 0)
                                    { row.AddFirst(entries.Pop()); }
                                }
                            }
                            else if (table.Name == "colspec")
                            {
                                colspecs.Add(table);
                            }
                        }

                        if (colspecs.Count > 0)
                        {
                            foreach (XElement colspec in colspecs)
                            {
                                XAttribute cnum = colspec.Attribute("colnum");
                                XAttribute cnam = colspec.Attribute("colname");

                                if (cnum != null) cnum.Value = colnumb[cnum.Value];
                                if (cnam != null) cnam.Value = colname[cnam.Value];

                                element.AddFirst(colspec);
                                colspec.Remove();
                            }
                        }
                    }

                    element.Attribute("direction").Remove();
                }

                bool bTableHeadRuleForSpannedCells = true;

                #region frame
                foreach (XElement tgroup in doc.XPathSelectElements("//tgroup"))
                {
                    string tableFrame = "none", tableColsep = "0", tableRowsep = "0";

                    Status tableTop = Status.Ideal, tableBottom = Status.Ideal, tableLeft = Status.Ideal, tableRight = Status.Ideal;

                    TableAttribute(tgroup, ref tableRowsep, ref tableColsep, ref tableTop, ref tableBottom, ref tableLeft, ref tableRight);

                    int entryLeftCount = 0, entryRightCount = 0;

                    List<XElement> rows = tgroup.Descendants("row").ToList();

                    int N1 = rows.Count;

                    for (int I1 = 1; I1 <= N1; ++I1)
                    {
                        XElement row = rows[I1 - 1];

                        bool isHead = (row.Parent.Name.LocalName == "thead") && bTableHeadRuleForSpannedCells;

                        string rowColsep = tableColsep, rowRowsep = tableRowsep;

                        int entryTopCount = 0, entryBottomCount = 0;

                        List<XElement> entries = row.Elements("entry").ToList();

                        int N2 = entries.Count;

                        for (int I2 = 1; I2 <= N2; ++I2)
                        {
                            XElement entry = entries[I2 - 1];

                            string entryColsep = tableColsep, entryRowsep = tableRowsep;

                            Status entryTop = Status.Ideal, entryBottom = Status.Ideal, entryLeft = Status.Ideal, entryRight = Status.Ideal;

                            TableAttribute(entry, ref entryRowsep, ref entryColsep, ref entryTop, ref entryBottom, ref entryLeft, ref entryRight);

                            #region cell with bottom rule
                            switch (entryBottom)
                            {
                                case Status.On:
                                    ++entryBottomCount;
                                    entryRowsep = "1";
                                    break;

                                case Status.Off:
                                    --entryBottomCount;
                                    entryRowsep = "0";
                                    break;
                            }

                            if (isHead && entryRowsep == "0")
                            {
                                XAttribute namest = entry.Attribute("namest");
                                XAttribute nameend = entry.Attribute("nameend");

                                if (namest != null && nameend != null)
                                {
                                    if (namest.Value != nameend.Value)
                                        entryRowsep = "1";
                                }
                            }
                            entry.SetAttributeValue("rowsep", entryRowsep);

                            #endregion

                            #region cell with top rule
                            switch (entryTop)
                            {
                                case Status.On:
                                    ++entryTopCount;

                                    if (I1 > 1)
                                    {
                                        XElement row2 = rows[I1 - 2];
                                        List<XElement> entries2 = row2.Elements("entry").ToList();
                                        if (entries2.Count == N2) entries2[I2 - 1].SetAttributeValue("rowsep", "1");
                                    }
                                    break;

                                case Status.Off:
                                    --entryTopCount;
                                    break;
                            }
                            #endregion

                            #region cell with left rule
                            switch (entryLeft)
                            {
                                case Status.On:
                                    if (I2 == 1)
                                    {
                                        ++entryLeftCount;
                                    }
                                    else
                                    {
                                        entries[I2 - 2].SetAttributeValue("colsep", "1");

                                    }
                                    break;
                            }
                            #endregion

                            #region cell with right rule
                            switch (entryRight)
                            {
                                case Status.On:
                                    entryColsep = "1";
                                    if (I2 == N2) ++entryRightCount;
                                    break;

                                case Status.Off:
                                    entryColsep = "0";
                                    break;
                            }
                            entry.SetAttributeValue("colsep", entryColsep);

                            #endregion
                        }

                        if (N2 == entryBottomCount)
                        {
                            rowRowsep = "1";
                            if (I1 == N1) tableBottom = Status.On;
                        }
                        else if (N2 + entryBottomCount == 0)
                        {
                            rowRowsep = "0";
                        }

                        UpdateAttribute(row, "rowsep", rowRowsep);

                        if (N2 == entryTopCount)
                        {
                            if (I1 == 1) // first row
                            {
                                tableTop = Status.On;
                            }
                            else
                            {
                                XElement row2 = rows[I1 - 2];

                                UpdateAttribute(row2, "rowsep", "1");

                                foreach (XElement entries2 in row2.Elements("entry"))
                                    UpdateAttribute(entries2, "rowsep", "1");
                            }
                        }
                    }

                    if (N1 == entryLeftCount) tableLeft = Status.On;
                    if (N1 == entryRightCount) tableRight = Status.On;

                    if (tableTop == Status.Ideal) tableTop = Status.Off;
                    if (tableBottom == Status.Ideal) tableBottom = Status.Off;
                    if (tableLeft == Status.Ideal) tableLeft = Status.Off;
                    if (tableRight == Status.Ideal) tableRight = Status.Off;

                    if (tableTop == Status.On && tableBottom == Status.On)
                    {
                        if (tableLeft == Status.On && tableRight == Status.On)
                        {
                            //if (tableRowsep != "0" && tableColsep != "0") //204273 nithya :: spirit 39694 updated for frame type border 
                            //{
                            //    tableFrame = "allBorder";
                            //}
                            //else
                            //{
                            tableFrame = "all";
                            //}
                        }
                        else tableFrame = "topbot";
                    }
                    else if (tableTop == Status.On)
                    {
                        tableFrame = "top";
                    }
                    else if (tableBottom == Status.On)
                    {
                        tableFrame = "bottom";
                    }
                    else if (tableLeft == Status.On && tableRight == Status.On)
                    {
                        tableFrame = "sides";
                    }
                    else if (tableLeft == Status.On)
                    {
                        tableFrame = "left";
                    }
                    else if (tableRight == Status.On)
                    {
                        tableFrame = "right";
                    }

                    UpdateAttribute(tgroup, "frame", tableFrame);
                    UpdateAttribute(tgroup, "rowsep", tableRowsep);
                    UpdateAttribute(tgroup, "colsep", tableColsep);
                }
                #endregion

                //#region  Remove rowsep attribute
                //{
                //    bool bRemoveAttributeRowsep = false;
                //    string sRemoveAttributeRowsep = this._pathInfo.ClientPreferences.GetValue("RemoveAttributeRowsep", bRemoveAttributeRowsep.ToString());
                //    bool.TryParse(sRemoveAttributeRowsep, out bRemoveAttributeRowsep);

                //    if (bRemoveAttributeRowsep)
                //        this.RemoveAttribute(ref doc, "//entry[@rowsep] | //row[@rowsep] | //tgroup[@rowsep]", "rowsep");
                //}
                //#endregion

                #region  Remove colsep attribute
                {
                    bool bRemoveAttributeColsep = false;
                    if (bRemoveAttributeColsep)
                        RemoveAttribute(ref doc, "//entry[@colsep] | //row[@colsep] | //tgroup[@colsep]", "colsep");
                }
                #endregion

                #region Hidden Columns
                {
                    bool hasHidden = false;

                    foreach (XElement element in doc.XPathSelectElements("//tgroup[@cols]"))
                    {
                        int col = int.Parse(element.Attribute("cols").Value);
                        int maxCol = 1, actCol = col;

                        while (actCol > maxCol)
                        {
                            Dictionary<int, int> span = new Dictionary<int, int>();
                            int rows = 0;

                            foreach (XElement table in element.Elements())
                            {
                                if ((table.Name == "thead") || (table.Name == "tbody"))
                                {
                                    foreach (XElement row in table.Elements("row"))
                                    {
                                        int entries = 0;

                                        foreach (XElement entry in row.Elements("entry").Reverse())
                                        {
                                            XAttribute csta = entry.Attribute("namest");
                                            XAttribute cend = entry.Attribute("nameend");
                                            XAttribute cspn = entry.Attribute("colspan");

                                            if (csta == null)
                                            {
                                                if (cend != null) cend.Remove();
                                                if (cspn != null) cspn.Remove();
                                            }
                                            else if (cend == null)
                                            {
                                                csta.Remove();
                                                if (cspn != null) cspn.Remove();
                                            }
                                            else
                                            {
                                                int sta = int.Parse(csta.Value.Substring(3));
                                                int end = int.Parse(cend.Value.Substring(3));

                                                for (int e = sta; e <= end; ++e)
                                                {
                                                    if (!span.ContainsKey(e)) span.Add(e, 0);
                                                    ++span[e];
                                                }
                                            }

                                            ++entries;
                                        }

                                        if (actCol == entries) goto TryNextTableForHiddenColumns;

                                        maxCol = Math.Max(maxCol, entries);
                                        ++rows;
                                    }
                                }
                            }

                            List<int> hidden = span.Where(p => p.Value == rows).OrderBy(p => p.Key).Select(p => p.Key).ToList();

                            if (hidden.Count > 0)
                            {
                                hasHidden = true;

                                Dictionary<string, string> newNum = new Dictionary<string, string>();
                                Dictionary<string, string> newSta = new Dictionary<string, string>();
                                Dictionary<string, string> newEnd = new Dictionary<string, string>();

                                for (int os = 1, ns = 1, ne = 0; os <= actCol; ++os)
                                {
                                    newNum.Add(os.ToString(), ns.ToString());
                                    newSta.Add(string.Format("col{0}", os), string.Format("col{0}", ns));
                                    // if (!hidden.Contains(os)) { ++ns; ++ne; }
                                    if (hidden[0] != os) { ++ns; ++ne; }
                                    newEnd.Add(string.Format("col{0}", os), string.Format("col{0}", ne));
                                }

                                List<string> colname = new List<string>();

                                foreach (XElement table in element.Elements().Reverse())
                                {
                                    if ((table.Name == "thead") || (table.Name == "tbody"))
                                    {
                                        foreach (XElement row in table.Elements("row"))
                                        {
                                            Stack<XElement> entries = new Stack<XElement>();
                                            foreach (XElement entry in row.Elements("entry").Reverse())
                                            {
                                                XAttribute cnum = entry.Attribute("colnum");
                                                XAttribute cnam = entry.Attribute("colname");
                                                XAttribute csta = entry.Attribute("namest");
                                                XAttribute cend = entry.Attribute("nameend");
                                                XAttribute cspn = entry.Attribute("colspan");

                                                if (cnum != null) cnum.Value = newNum[cnum.Value];
                                                if (cnam != null) cnam.Value = newSta[cnam.Value];

                                                if (csta != null)
                                                {
                                                    csta.Value = newSta[csta.Value];
                                                    cend.Value = newEnd[cend.Value];

                                                    if (csta.Value == cend.Value)
                                                    {
                                                        csta.Remove();
                                                        cend.Remove();

                                                        if (cspn != null) cspn.Remove();
                                                    }
                                                    else if (cspn != null)
                                                    {
                                                        cspn.Value = Convert.ToString(1 + int.Parse(cend.Value.Substring(3)) - int.Parse(csta.Value.Substring(3)));
                                                    }
                                                }
                                            }
                                        }
                                    }
                                    else if (table.Name == "colspec")
                                    {
                                        XAttribute cnum = table.Attribute("colnum");
                                        XAttribute cnam = table.Attribute("colname");

                                        if (cnum != null) cnum.Value = newNum[cnum.Value];
                                        if (cnam != null) cnam.Value = newSta[cnam.Value];

                                        if (colname.Contains(cnam.Value))
                                            table.Remove();
                                        else
                                            colname.Add(cnam.Value);
                                    }
                                }
                            }
                            else
                            {
                                break;
                            }
                        }

                    TryNextTableForHiddenColumns:
                        if (col != actCol) element.Attribute("cols").Value = Convert.ToString(actCol);
                    }

                    if (hasHidden) Console.WriteLine("Some hidden columns are removed in tables!");
                }
                #endregion

                #region spirit 52595
                bool bAddTableCharAlignInColSpec = true; // if "false" given then char align will be retained in the respective entry itself.

                bool bAddTableAlignIfEquals = true;

                #endregion


                #region Handling index bookmark in empty entry within table data.            
                foreach (XElement element in doc.XPathSelectElements("//entry//index-term-bookmark-end[not(parent::p) and (preceding-sibling::p)]").Reverse())
                {
                    XNode node = element.Parent;

                    XElement parent = node as XElement;

                    if (parent.Name.LocalName == "entry")
                    {
                        parent.AddAfterSelf(element);
                        element.Remove();
                    }
                }
                #endregion

                foreach (XElement element in doc.XPathSelectElements("//tgroup[@cols]"))
                {
                    string colsep = "0", rowsep = "0";

                    int col = int.Parse(element.Attribute("cols").Value);
                    if (col > 0)
                    {
                        XAttribute A1 = element.Attribute("colsep");
                        XAttribute A2 = element.Attribute("rowsep");

                        if (A1 != null) colsep = A1.Value;
                        if (A2 != null) rowsep = A2.Value;

                        Dictionary<string, int>[] colAligns = new Dictionary<string, int>[col];

                        for (int i = 0; i < col; i++)
                        { colAligns[i] = new Dictionary<string, int>(); }

                        List<XElement> colspecs = new List<XElement>();

                        foreach (XElement table in element.Elements())
                        {
                            if ((table.Name == "thead") || (table.Name == "tbody"))
                            {
                                List<XElement> rows = table.Elements("row").ToList();
                                int row = rows.Count;
                                if (row > 0)
                                {
                                    int[,] rowspans = new int[row, col];
                                    for (int r = row - 1; r >= 0; r--)
                                    {
                                        XElement rowNode = rows[r];
                                        List<XElement> cells = rowNode.Elements("entry").ToList();
                                        for (int c = cells.Count - 1; c >= 0; c--)
                                        {
                                            XElement entryNode = cells[c];
                                            string rowspan = string.Empty, alig = "left";
                                            int colnum = 0;
                                            foreach (XAttribute att in entryNode.Attributes())
                                            {
                                                switch (att.Name.LocalName)
                                                {
                                                    case "morerows":
                                                    case "rowspan": rowspan = att.Value; break;
                                                    case "colnum": colnum = int.Parse(att.Value); break;
                                                    case "align": if (att.Value != "char") alig = att.Value; break;
                                                    case "char":
                                                        //alig = att.Value;
                                                        if (bAddTableCharAlignInColSpec) alig = att.Value; // spirit 52595 bAddTableCharAlignInColSpec added
                                                        break;
                                                }
                                            }
                                            if (colnum != 0)
                                            {

                                                if ((rowspan == "no") && (r != 0))
                                                {
                                                    rowspans[r - 1, colnum - 1] += rowspans[r, colnum - 1] + 1;

                                                }
                                                else if (rowspan == "yes")
                                                {
                                                    entryNode.Attribute("morerows").Value = Convert.ToString(rowspans[r, colnum - 1]);
                                                    entryNode.Attribute("rowspan").Value = Convert.ToString(rowspans[r, colnum - 1] + 1);
                                                }

                                                if (colAligns[colnum - 1].ContainsKey(alig))
                                                    colAligns[colnum - 1][alig]++;
                                                else
                                                    colAligns[colnum - 1].Add(alig, 1);
                                            }
                                        }
                                    }
                                }
                            }
                            else if (table.Name == "colspec")
                            {
                                colspecs.Add(table);
                            }
                        }

                        string[] align = new string[col];

                        for (int i = 1; i <= col; ++i)
                        {
                            Dictionary<string, int> colAlign = colAligns[i - 1];
                            //string alig = colAlign.Count == 0 ? "left" : colAlign.Aggregate((c1, c2) => c1.Value > c2.Value ? c1 : c2).Key;
                            string alig = colAlign.Count == 0 ? "left" : bAddTableAlignIfEquals ? colAlign.Aggregate((c1, c2) => c1.Value >= c2.Value ? c1 : c2).Key : colAlign.Aggregate((c1, c2) => c1.Value > c2.Value ? c1 : c2).Key; //spirit 52595 bAddTableAlignIfEquals > to >= added
                            align[i - 1] = alig;

                            if (alignUsing == CellAlign.Column)
                            {
                                foreach (XElement entry in element.Descendants("entry").Where(e => e.Attribute("colnum") != null && e.Attribute("colnum").Value == Convert.ToString(i)))
                                {
                                    switch (alig)
                                    {
                                        case "left":
                                        case "center":
                                        case "right":
                                        case "justify":
                                            {
                                                XAttribute att1 = entry.Attribute("align");
                                                if (att1 != null)
                                                {
                                                    if (att1.Value == alig)
                                                    {
                                                        att1.Remove();
                                                        XAttribute att2 = entry.Attribute("char");
                                                        if (att2 != null) att2.Remove();
                                                    }
                                                }
                                            }
                                            break;

                                        default:
                                            {
                                                XAttribute att1 = entry.Attribute("char");
                                                if (att1 != null)
                                                {
                                                    if (att1.Value == alig)
                                                    {
                                                        att1.Remove();
                                                        XAttribute att2 = entry.Attribute("align");
                                                        if (att2 != null) att2.Remove();
                                                    }
                                                }
                                            }
                                            break;
                                    }
                                }
                            }
                        }

                        if (colspecs.Count > 0)
                        {
                            foreach (XElement colspec in colspecs)
                            {
                                XAttribute cnum = colspec.Attribute("colnum");
                                if (cnum != null)
                                {
                                    int i = 0;
                                    if (int.TryParse(cnum.Value, out i))
                                    {
                                        XAttribute att1 = colspec.Attribute("colsep");
                                        if (att1 == null) colspec.Add(new XAttribute("colsep", colsep));

                                        XAttribute att2 = colspec.Attribute("rowsep");
                                        if (att2 == null) colspec.Add(new XAttribute("rowsep", colsep));

                                        if (alignUsing != CellAlign.Cell)
                                        {
                                            if (1 <= i && i <= col)
                                            {
                                                switch (align[i - 1])
                                                {
                                                    case "left":
                                                    case "center":
                                                    case "right":
                                                    case "justify":
                                                        XAttribute att3 = colspec.Attribute("align");
                                                        if (att3 == null) colspec.Add(new XAttribute("align", align[i - 1]));
                                                        else att3.Value = align[i - 1];

                                                        XAttribute att4 = colspec.Attribute("char");
                                                        if (att4 != null) att4.Remove();
                                                        break;

                                                    default:
                                                        XAttribute att5 = colspec.Attribute("align");
                                                        if (att5 == null) colspec.Add(new XAttribute("align", "char"));
                                                        else att5.Value = "char";

                                                        XAttribute att6 = colspec.Attribute("char");
                                                        if (att6 == null) colspec.Add(new XAttribute("char", align[i - 1]));
                                                        else att6.Value = align[i - 1];
                                                        break;
                                                }
                                            }
                                        }
                                    }
                                }
                            }
                        }
                        else
                        {
                            for (int i = col; i >= 1; i--)
                            {
                                XElement ele = new XElement("colspec");
                                ele.Add(new XAttribute("colnum", i));
                                ele.Add(new XAttribute("colname", "col" + i));
                                ele.Add(new XAttribute("colwidth", "1*"));
                                ele.Add(new XAttribute("colsep", colsep));
                                ele.Add(new XAttribute("rowsep", rowsep));

                                if (alignUsing != CellAlign.Cell)
                                {
                                    switch (align[i - 1])
                                    {
                                        case "left":
                                        case "center":
                                        case "right":
                                        case "justify":
                                            ele.Add(new XAttribute("align", align[i - 1]));
                                            break;

                                        default:
                                            ele.Add(new XAttribute("align", "char"));
                                            ele.Add(new XAttribute("char", align[i - 1]));
                                            break;
                                    }
                                }

                                element.AddFirst(ele);
                            }
                        }
                    }
                }

                if (columnWidthTypeInColspec != ColumnWidthType.Points)
                {
                    foreach (XElement element in doc.XPathSelectElements("//tgroup"))
                    {
                        List<XElement> colspecs = element.Elements("colspec").ToList();

                        if (colspecs.Count > 0)
                        {
                            int total = 0, min = int.MaxValue;

                            foreach (XElement colspec in colspecs)
                            {
                                int width = 100;
                                XAttribute att = colspec.Attribute("width");
                                if (att == null)
                                {
                                    att = new XAttribute("width", width);
                                    colspec.Add(att);
                                }
                                else if (!int.TryParse(att.Value, out width))
                                {
                                    total = 0;
                                    break;
                                }
                                total += width;
                                min = Math.Min(min, width);
                            }

                            if (total > 0)
                            {
                                if (columnWidthTypeInColspec == ColumnWidthType.Percentage)
                                {
                                    int balance = 100;
                                    for (int i = colspecs.Count; i >= 1; i--)
                                    {
                                        XElement colspec = colspecs[i - 1];
                                        XAttribute att = colspec.Attribute("width");
                                        if (i == 1)
                                        {
                                            att.Value = string.Format("{0}%", balance);
                                        }
                                        else
                                        {
                                            int width = int.Parse(att.Value);
                                            int percent = (width * 100) / total;
                                            balance -= percent;
                                            att.Value = string.Format("{0}%", percent);
                                        }
                                    }
                                }
                                else
                                {
                                    for (int i = colspecs.Count; i >= 1; i--)
                                    {
                                        XElement colspec = colspecs[i - 1];
                                        XAttribute att = colspec.Attribute("width");

                                        int width = int.Parse(att.Value);

                                        string counts = string.Empty;

                                        if (width != total)
                                        {
                                            //int percent = (width * 100) / total;

                                            //if (percent > 90) counts = "9";
                                            //else if (percent > 80) counts = "8";
                                            //else if (percent > 70) counts = "7";
                                            //else if (percent > 60) counts = "6";
                                            //else if (percent > 50) counts = "5";
                                            //else if (percent > 40) counts = "4";
                                            //else if (percent > 30) counts = "3";
                                            //else if (percent > 20) counts = "2";

                                            int q = width / min;
                                            if (q > 1) counts = Convert.ToString(q);
                                        }

                                        att.Value = string.Format("{0}*", counts);
                                    }
                                }
                            }
                        }
                    }
                }
                else
                {
                    foreach (XElement colspec in doc.XPathSelectElements("//tgroup/colspec"))
                    {
                        XAttribute att = colspec.Attribute("width");
                        if (att != null)
                        {
                            if (Regex.IsMatch(att.Value, @"^(\d+)$")) att.Value += "pt";
                        }
                    }
                }


                #region set align left if not content in entry

                bool bSkipLeftAlignForInlineGraphic = false;

                foreach (XElement E0 in doc.XPathSelectElements("//entry[@align]"))
                {
                    if (E0.IsEmpty || string.IsNullOrWhiteSpace(E0.Value))
                    {
                        bool can = true;
                        if (bSkipLeftAlignForInlineGraphic && E0.Descendants("inline-figure").FirstOrDefault() != null)
                        { can = false; }

                        if (can)
                        {
                            E0.SetAttributeValue("align", "left");
                            if (E0.Attribute("char") != null)
                            {
                                E0.Attribute("char").Remove();
                            }
                        }
                    }
                }
                #endregion

                #region 42101
                {

                    string sFirstColumnAlignmentTHead = null;
                    string sFirstColumnAlignmentTBody = null;

                    if (!string.IsNullOrWhiteSpace(sFirstColumnAlignmentTHead))
                    {
                        if (Regex.IsMatch(sFirstColumnAlignmentTHead, "^(left|center|right|justify)$"))
                        {
                            AppendAttribute(ref doc, "//thead//entry[@colnum='1']", new XAttribute("align", sFirstColumnAlignmentTHead));
                        }
                        else
                        {
                            AppendAttribute(ref doc, "//thead//entry[@colnum='1']", new XAttribute("align", "char"));
                            AppendAttribute(ref doc, "//thead//entry[@colnum='1']", new XAttribute("char", sFirstColumnAlignmentTHead));
                        }
                    }

                    if (!string.IsNullOrWhiteSpace(sFirstColumnAlignmentTBody))
                    {
                        if (Regex.IsMatch(sFirstColumnAlignmentTBody, "^(left|center|right|justify)$"))
                        {
                            AppendAttribute(ref doc, "//tbody//entry[@colnum='1']", new XAttribute("align", sFirstColumnAlignmentTBody));
                        }
                        else
                        {
                            AppendAttribute(ref doc, "//tbody//entry[@colnum='1']", new XAttribute("align", "char"));
                            AppendAttribute(ref doc, "//tbody//entry[@colnum='1']", new XAttribute("char", sFirstColumnAlignmentTBody));
                        }
                    }
                }
                #endregion



                #region spirit :: Remove table entry align                {
                bool bxmlTableEntryAlignmentRequired = true;

                if (!bxmlTableEntryAlignmentRequired)
                {
                    RemoveAttribute(ref doc, "//entry[@char] | //colspec[@char]", "char");
                    RemoveAttribute(ref doc, "//entry[@align] | //colspec[@align] | //tgroup[@align]", "align");
                    RemoveAttribute(ref doc, "//entry[@valign] | //row[@valign] | //thead[@valign] | //tbody[@valign]", "valign"); //Based on mail commented
                }
                #endregion

                RemoveAttribute(ref doc, "//entry[@colnum]", "colnum");
                RemoveAttribute(ref doc, "//entry[@namest and not(@nameend)]", "namest");
                RemoveAttribute(ref doc, "//entry[not(@namest) and @nameend]", "nameend");
                RemoveAttribute(ref doc, "//entry[@namest and @colname]", "colname");

                RemoveAttribute(ref doc, "//row[@rowsep='1']/entry[@rowsep='1']", "rowsep");
                RemoveAttribute(ref doc, "//row[@rowsep='0']/entry[@rowsep='0']", "rowsep");

                RemoveAttribute(ref doc, "//tgroup[@rowsep='1']//row[@rowsep='1']", "rowsep");
                RemoveAttribute(ref doc, "//tgroup[@rowsep='0']//row[@rowsep='0']", "rowsep");

                bool bAutoRowSepInTHead = true;

                if (bAutoRowSepInTHead)
                {
                    AppendAttribute(ref doc, "//thead/row[last()]", new XAttribute("rowsep", "1"));
                    AppendAttribute(ref doc, "//thead/row[not(@rowsep='1')]/entry[@namest or @morerows]", new XAttribute("rowsep", "1"));
                    AppendAttribute(ref doc, "//thead/row[position() < last()]/entry[not(@rowsep='1')]", new XAttribute("rowsep", "1"));

                }



                RemoveAttribute(ref doc, "//tgroup[@colsep='1']//row[not(@colsep)]/entry[@colsep='1']", "colsep");
                RemoveAttribute(ref doc, "//tgroup[@colsep='0']//row[not(@colsep)]/entry[@colsep='0']", "colsep");

                #region  Remove rowsep attribute
                {

                    //if (bRemoveAttributeRowsep)
                    //{
                    //    RemoveAttribute(ref doc, "//entry[@rowsep] | //row[@rowsep] | //tgroup[@rowsep]", "rowsep");
                    //}
                }
                #endregion

                #region  remove Valign attribute
                //{
                //        if (bRemoveAttributeValign)
                //        {
                //            RemoveAttribute(ref doc, "//entry[@valign] | //row[@valign] | //thead[@valign] | //tbody[@valign]", "valign");
                //        }
                //}
                #endregion


                switch (tblType)
                {
                    case TableType.CALS:
                        RemoveAttribute(ref doc, "//entry[@colspan]", "colspan");
                        RemoveAttribute(ref doc, "//entry[@rowspan]", "rowspan");
                        break;

                    case TableType.XHTML:
                    case TableType.NISO:

                        RemoveAttribute(ref doc, "//entry[@morerows]", "morerows");

                        RenameElement(ref doc, "//entry", "td");
                        RenameElement(ref doc, "//row", "tr");

                        foreach (XElement element in doc.XPathSelectElements("//tgroup[@frame]"))
                        {
                            XAttribute attribute = element.Attribute("frame");
                            if (attribute != null)
                            {
                                switch (attribute.Value)
                                {
                                    case "none": attribute.Value = "void"; break;
                                }
                            }
                        }
                        break;
                }
            }
            #endregion
        }
        public static void UpdateAttribute(XElement elemant, string name, string value)
        {

            elemant.SetAttributeValue(name, value);
        }
        public static void RemoveAttribute(ref XDocument doc, string path, string name)
        {
            foreach (XElement E1 in doc.XPathSelectElements(path))
            {
                E1.SetAttributeValue(name, null);
            }
        }

        public static void RenameElement(ref XDocument doc, string path, string name)
        {
            foreach (XElement E1 in doc.XPathSelectElements(path).Reverse())
            {
                XElement E2 = new XElement(name, E1.Attributes(), E1.Nodes());
                E1.ReplaceWith(E2);
            }
        }
        public static void AppendAttribute(ref XDocument doc, string path, XAttribute attribute)
        {
            foreach (XElement E1 in doc.XPathSelectElements(path))
            {
                E1.SetAttributeValue(attribute.Name, attribute.Value);
            }
        }

        public static void TableAttribute(XElement element, ref string rowsep, ref string colsep, ref Status border_top, ref Status border_bottom, ref Status border_left, ref Status border_right)
        {
            XAttribute BT = element.Attribute("border_top");
            if (BT != null)
            {
                border_top = Regex.IsMatch(BT.Value, @"\b(none|nil|0)\b", RegexOptions.IgnoreCase) ? Status.Off : Status.On;
                BT.Remove();
            }

            XAttribute BB = element.Attribute("border_bottom");
            if (BB != null)
            {
                border_bottom = Regex.IsMatch(BB.Value, @"\b(none|nil|0)\b", RegexOptions.IgnoreCase) ? Status.Off : Status.On;
                BB.Remove();
            }

            XAttribute BL = element.Attribute("border_left");
            if (BL != null)
            {
                border_left = Regex.IsMatch(BL.Value, @"\b(none|nil|0)\b", RegexOptions.IgnoreCase) ? Status.Off : Status.On;
                BL.Remove();
            }

            XAttribute BR = element.Attribute("border_right");
            if (BR != null)
            {
                border_right = Regex.IsMatch(BR.Value, @"\b(none|nil|0)\b", RegexOptions.IgnoreCase) ? Status.Off : Status.On;
                BR.Remove();
            }

            XAttribute BH = element.Attribute("border_horizontal");
            if (BH != null)
            {
                rowsep = Regex.IsMatch(BH.Value, @"\b(none|nil|0)\b", RegexOptions.IgnoreCase) ? "0" : "1";
                BH.Remove();
            }

            XAttribute BV = element.Attribute("border_vertical");
            if (BV != null)
            {
                colsep = Regex.IsMatch(BV.Value, @"\b(none|nil|0)\b", RegexOptions.IgnoreCase) ? "0" : "1";
                BV.Remove();
            }
        }

        public static void ConvWMF(string inputBinFilePath, string outputWmfFilePath)
        {
            if (File.Exists(inputBinFilePath))
            {
                ConvertOleBinToWmf(inputBinFilePath, outputWmfFilePath);
            }
            else
            {
                Console.WriteLine($"Input file not found: {inputBinFilePath}");
            }
        }

        public static void ConvertOleBinToWmf(string inputBinFilePath, string outputWmfFilePath)
        {
            try
            {
                byte[] oleData = File.ReadAllBytes(inputBinFilePath);
                Stream stream = new MemoryStream(oleData);
                Document doc = new Document();
                DocumentBuilder builder = new DocumentBuilder(doc);
                // Insert the OLE object as a shape.
                Shape oleShape = builder.InsertOleObject(stream, "Package", true, null); // "Package" is a generic OLE type.
                using (MemoryStream imageStream = new MemoryStream())
                {
                    oleShape.ImageData.Save(imageStream);
                    File.WriteAllBytes(outputWmfFilePath, imageStream.ToArray());
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"An error occurred: {ex.Message}");
            }
        }

        public static string MathTypeEquationProcess(Aspose.Words.Drawing.Shape mathEquation, string mathTempPath, string mathToolPath)
        {
            try
            {
                string count = mathEquation.HRef;
                string binFile = System.IO.Path.Combine(mathTempPath, "binFile" + count.ToString() + ".bin");
                //string wmfFile = System.IO.Path.Combine(mathTempPath, "binFile" + count.ToString() + ".wmf");
                string outputFile = System.IO.Path.Combine(mathTempPath, "binFile" + count.ToString() + ".tex");
                if (!Directory.Exists(mathTempPath))
                {
                    Directory.CreateDirectory(mathTempPath);
                }
                byte[] oleData = mathEquation.OleFormat.GetRawData();
                File.WriteAllBytes(binFile, oleData);
                //ConvWMF(binFile, wmfFile);
                string output = string.Empty;
                //string wmfoutput = string.Empty;
                output = MathtypeConverter(mathToolPath, binFile, outputFile);
                //wmfoutput = MathtypeConverter(mathToolPath, wmfFile, outputFile);
                return output;
            }
            catch
            {
                return string.Empty;
            }
        }
        public static string MathtypeConverter(string appPath, string inputfile, string outputfile)
        {
            if (!File.Exists(outputfile))
            {
                if (File.Exists(inputfile))
                {
                    string result = Conversion(appPath, inputfile, outputfile);
                    DeleteFiles(inputfile);
                    return result;
                }
            }
            return string.Empty;
        }
        public static string Conversion(string ExePath, string Inputfilepath, string Outputfilepath)
        {
            try
            {
                string[] args = new string[]
                {
          "-i", Inputfilepath, "-o", Outputfilepath,"-t", "\"S5G_MathML3.tdl\""
                };

                string MathtypeConvertion = string.Empty;
                ProcessStartInfo objEquConvexeStart = new ProcessStartInfo(ExePath);
                objEquConvexeStart.Arguments = string.Join(" ", args);
                objEquConvexeStart.UseShellExecute = false;
                objEquConvexeStart.CreateNoWindow = true;
                objEquConvexeStart.WindowStyle = ProcessWindowStyle.Hidden;
                Process ObjRefShell = new Process();
                ObjRefShell.StartInfo = objEquConvexeStart;
                ObjRefShell.Start();
                ObjRefShell.WaitForExit();

                if (File.Exists(Outputfilepath))
                {
                    string texContent;
                    using (StreamReader objreader = new StreamReader(Outputfilepath))
                    {
                        texContent = objreader.ReadToEnd();
                        texContent = texContent.Trim();
                        texContent = texContent.Trim('$');
                    }
                    DeleteFiles(Outputfilepath);
                    return texContent;
                }
            }
            catch
            {
                return "";
            }
            return "";
        }
        public static void DeleteFiles(string Filestr)
        {
            try
            {
                File.Delete(Filestr);
            }
            catch
            {
                //File.AppendAllText(Globals.LogPath, "Problem in DeleteFiles Process\n");

            }
        }
    }
    #region Footnote aspose
    internal class FootnoteIndexGenerator
    {
        internal FootnoteIndexGenerator(LayoutCollector layoutCollector)
        {
            mLayoutCollector = layoutCollector;
        }

        internal string GenerateNextFootnoteIndex(Node footnote, FootnoteNumberingRule numberingRule,
            NumberStyle numberStyle, int startNumber)
        {
            // It seems MS Word uses Continuous numbering rule if start number is not 1.
            FootnoteNumberingRule rule = startNumber == 1
                ? numberingRule
                : FootnoteNumberingRule.Continuous;

            int index;

            switch (rule)
            {
                case FootnoteNumberingRule.RestartSection:
                    Node section = footnote.GetAncestor(NodeType.Section);
                    if (mLastSection != section)
                    {
                        mIndexInSection = 0;
                        mLastSection = section;
                    }

                    index = mIndexInSection;
                    break;
                case FootnoteNumberingRule.RestartPage:
                    int pageIndex = mLayoutCollector.GetStartPageIndex(footnote);
                    if (pageIndex != mLastPageIndex)
                    {
                        mIndexInPage = 0;
                        mLastPageIndex = pageIndex;
                    }

                    index = mIndexInPage;
                    break;
                case FootnoteNumberingRule.Continuous:
                default:
                    index = mIndexInDocument;
                    break;
            }

            mIndexInDocument++;
            mIndexInSection++;
            mIndexInPage++;

            index += startNumber;

            return NumberToString(index, numberStyle);
        }

        private static string NumberToString(int value, NumberStyle numberStyle)
        {
            switch (numberStyle)
            {
                case NumberStyle.Hex:
                    return value.ToString("X", CultureInfo.InvariantCulture);
                case NumberStyle.LeadingZero:
                    return value.ToString("D2", CultureInfo.InvariantCulture);
                case NumberStyle.LowercaseLetter:
                    return new string((char)('a' + value - 1), 1);
                case NumberStyle.LowercaseRoman:
                    return ToLowercaseRoman(value);
                case NumberStyle.UppercaseLetter:
                    return new string((char)('A' + value - 1), 1);
                case NumberStyle.UppercaseRoman:
                    return ToLowercaseRoman(value).ToUpperInvariant();
                case NumberStyle.Arabic:
                    return value.ToString();
                default:
                    throw new NotImplementedException();
            }
        }

        private static string ToLowercaseRoman(int value)
        {
            if (value >= 1000)
                throw new InvalidEnumArgumentException("value");

            List<int> digits = new List<int>();
            do
            {
                digits.Add(value % 10);
                value /= 10;
            }
            while (value > 0);

            StringBuilder stringBuilder = new StringBuilder();
            for (int i = digits.Count - 1; i >= 0; i--)
                stringBuilder.Append(RomanDigits[i, digits[i]]);

            return stringBuilder.ToString();
        }

        private static readonly string[,] RomanDigits =
        {
        { "", "i", "ii", "iii", "iv", "v", "vi", "vii", "viii", "ix" },
        { "", "x", "xx", "xxx", "xl", "l", "lx", "lxx", "lxxx", "xc" },
        { "", "c", "cc", "ccc", "cd", "d", "dc", "dcc", "dccc", "cm" }
    };

        private readonly LayoutCollector mLayoutCollector;

        private int mIndexInDocument;
        private int mIndexInSection;
        private Node mLastSection;
        private int mIndexInPage;
        private int mLastPageIndex;
    }
    #endregion 
}
