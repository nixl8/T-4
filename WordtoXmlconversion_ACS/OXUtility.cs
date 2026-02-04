using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Text.RegularExpressions;
using DocumentFormat.OpenXml;
using DocumentFormat.OpenXml.Packaging;
using DocumentFormat.OpenXml.Wordprocessing;
using static WordtoXmlconversion.getfilecls;
using System.Diagnostics;
using System.Xml.Linq;
namespace WordtoXmlconversion
{
    public static class OXUtility
    {
        private static XNamespace w = "http://schemas.openxmlformats.org/wordprocessingml/2006/main";
        public static string AFFILIATION_REGEX_PATTERN = @"(^(((\u0028)?([\d](\s)?(\u0029)?(\u002E)?(\s)?){1,5})|((\u0028)?([ivx](\s)?(\u0029)?(\u002E)?(\s)?){1,5})|((\u0028)?([A-Z]((\s)|(\u0029)|(\u002E))(\s)?){1,5}))?(((JEL|psycinfo|Mathematics(\s)Subject)(\s)?(classification|code))|(Nomenclature|List of Symbol|List(s|(\u0028s\u0029))? of Abbreviation|Notation|Key Notation|List of Notation|Abbreviation)|(\*correspoding Author)|(abstract|summary|zusammenfassung)|((research(\s+)highlight(s)?)|(highlight(s)?))|(introduction)|((key)(\s)?(\s|\u002D)?(\s)?(word|work))|Schlüsselwörter|(graphic)(al)?(\s)?(abstract)|(A(c)?knowledg(e)?ment)|((Conflicts)(s)?(\s)(of interest)(s)?)|((short|running)(\s)?(title))|(re(\s|\u002D)?submitted)|(Article note)|(glossary)|((dedicated|in memory|on the occasion|(this (work|article|paper|study) is dedicated)|(on the (\d)(st|nd|rd|th)(\s)?(birthday|anniversary)))(\s)?(of|to))|((presented)(\s)?(by|to)))|(^((\*)?(Email|Corresponding|Correspondence|Telephone|Tel|Tele|phone|no|number|Fax no|Address)))|((((\*(\s)?|\#(\s)?|\†(\s)?|\§(\s)?)?\b(\d+)?(|send|for\s|to\swhom|address\s|author\sto\swhom\s)\s?correspond)((ing)|(ence))+\s?(concerning\sthis\sarticle\s)?(authors?|and\sreprint\srequests|should\sbe|to|address)\s?(ed|addressed|directed|sent)?\s?(to)?\s?(at)?(\u2019s|\(s\))?\s?(\u002E|\u003A|\u003A\u002D|\u002D\u003A|\u002E\u003A|\u002C|\u003B|\u2014|\u2013)?)(\s+)?|(^((for\s|\#|\*|\†|\§)(\s)?correspond)([a-z])+|^((\#|\*|\†|\§)?(\s)?correspondence)(\s)?(\u002E|\u003A|\u003A\u002D|\u002D\u003A|\u002E\u003A|\u002C|\u003B|\u2014|\u2013)?(\s)?)))";
        public static void OpenXMLMainProcess( ref Stream strem)
        {
            try
            {
                using (WordprocessingDocument myDoc = WordprocessingDocument.Open(strem, true))
                {
                    #region Table
                        myDoc.GetAllElements<Table>().ToList().ForEach(table =>
                        {
                            StrutureTable(table);
                        });
                    #endregion

                    #region affiliation

                    AffiliationProcess(myDoc);
                    #endregion

                    myDoc.Save();
                    strem.Position = 0;
                    
                }
            }
            catch (Exception e)
            {
                Console.WriteLine("OX error:"+e.Message);
            }
        }
        public static void AffiliationProcess(WordprocessingDocument myDoc)
        {
            int affParaCnt = 0;
            bool isAlphabetic = false;
            bool isNumeric = false;
            bool RemoveAlphabetic = false;
            List<Paragraph> AFFParaColl = new List<Paragraph>();
            AFFParaColl = myDoc.GetAll("Affiliation");
            if ( AFFParaColl.Count > 0)
            {
                ///===================================================
                AFFParaColl.ForEach(AFFPara =>
                {
                    Paragraph _affiliationparagraph = AFFPara;
                    if (_affiliationparagraph.InnerText != string.Empty)
                    {

                        Run runFir = _affiliationparagraph.Descendants<Run>().FirstOrDefault();

                        if (runFir !=null && !ContainsSuperscript(runFir) && (Regex.Match(runFir.InnerText, @"^[a-z0-9]{1}\.?\s").Success) && runFir.InnerText.Length <5)
                        {
                            runFir.InsertSuperScript();
                        }
                    }
                });

               
               
            }
        }

        
        public static bool ContainsSuperscript( Run run)
        {
            return run.IsPlain()
                && run.Descendants<VerticalTextAlignment>().Count() != 0
                && run.Descendants<VerticalTextAlignment>().FirstOrDefault().Val.Value.Equals(VerticalPositionValues.Superscript) ? true : false;
        }
        public static void ApplyRunStyle(this Run run, string StyleName)
        {
            if (run.RunProperties == null)
            {
                run.RunProperties = new RunProperties();
            }

            run.RunProperties.RunStyle = new RunStyle()
            {
                Val = StyleName
            };
        }
        public static bool IsPlain(this OpenXmlElement element)
        {
            try
            {
                return element.Descendants<SymbolChar>().Any()
                             || element.Descendants<Drawing>().Any()
                             || element.Descendants<EmbeddedObject>().Any()
                             || element.Descendants<FootnoteReference>().Any()
                             || element.Descendants<FootnoteReferenceMark>().Any()
                             || element.Descendants<DocumentFormat.OpenXml.Math.OfficeMath>().Any()
                             || element.Descendants<EndnoteReference>().Any()
                             || element.Descendants<EndnoteReferenceMark>().Any()
                             || element.Descendants<DocumentFormat.OpenXml.Vml.Office.OleObject>().Any()
                             || element.Descendants<CommentReference>().Any()
                             || element.Descendants<Picture>().Any()
                             || element.Descendants<DeletedText>().Any()
                             || element.Descendants<DeletedRun>().Any() || element.Ancestors<DeletedRun>().Any()
                             || element.Descendants<InsertedRun>().Any() || element.Ancestors<InsertedRun>().Any()
                             || element.Descendants<Deleted>().Any()
                             || element.Descendants<Inserted>().Any()
                             || element.Descendants<Break>().Any()
                             || element.Descendants<NoBreakHyphen>().Any()
                             || element.Descendants<FieldChar>().Any()
                             || element.Descendants<FieldCode>().Any()
                             || element.Descendants<SimpleField>().Any()
                             || element.Ancestors<SimpleField>().Any() ? false : true;
            }
            catch (Exception ex) { System.Diagnostics.Debug.Print(ex.Message); return true; }
            /*|| !string.IsNullOrEmpty(element.InnerText)
           || run.Parent.LocalName == "hyperlink"*/
        }
        public static bool IsPlainRun(this XElement run)
        {
            return  /*run.Descendants(w + "vertAlign").Count() == 0 &&*/
                    run.Descendants(w + "footnoteReference").Any() ||
                    run.Descendants(w + "EndnoteReference").Any() ||
                    run.Descendants(w + "fldChar").Any() ||
                    run.Descendants(w + "Drawing").Any() ||
                    run.Descendants(w + "sym").Any() ||
                    run.Descendants(w + "object").Any() ||
                    run.Descendants(w + "commentReference").Any() ||
                    run.Descendants(w + "delText").Any() ||
                    run.Parent.Name == "ins" ||
                    run.Parent.Name == "del" ||
                    run.Parent.Name == "hyperlink" ? false : true;

        }
        public static void StrutureTable(Table table)
        {

            if (table.Descendants<TableRow>().Count() > 1)
            {
                TableHeader(table);
            }
            else if (table.Descendants<TableRow>().Count() == 1)
            {
                 ApplyTabBodyForSingleRow(table);
            }
            //else if (string.IsNullOrEmpty(table.GetText ()) && table.IsPlain())
            //{
            //    ///added by ram to remove empty table
            //    table.Remove();
            //}
        }
        public static void StrutureUnstyledTable(WordprocessingDocument document)
        {
            try
            {
                document.GetAllElements<Table>().Where(f => !(f.Descendants<ParagraphStyleId>().Any()
                && f.Descendants<ParagraphStyleId>().Any(s => s.Val.Value == "tabHEAD" || s.Val.Value == "tabBODY")) && f.Descendants<TableRow>().Any()).ToList().ForEach(table =>
                {
                    bool isFirstRow = true;//Table Head
                        table.Descendants<TableRow>().ToList().ForEach(trow =>
                        {
                            if (isFirstRow)
                            {
                                trow.Descendants<Paragraph>().ToList().ForEach(p => p.ApplyStyle("tabHEAD"));
                            }
                            else
                            {
                                trow.Descendants<Paragraph>().ToList().ForEach(p => p.ApplyStyle("tabBODY"));
                            }
                            isFirstRow = false;
                        });
                    });
            }
            catch (Exception ex) { System.Diagnostics.Debug.Print(ex.Message); }
        }
        public static void ApplyTabBodyForSingleRow(Table table)
        {
            table.Descendants<TableCell>().ToList().ForEach(tc => HeadBodyStyleApply(tc, "tabBODY"));
        }
        public static void InsertSuperScript(this Run run)
        {
            if (run.RunProperties == null)
            {
                run.RunProperties = new RunProperties();
            }

            if (run.Descendants<VerticalTextAlignment>().Count() == 0)
            {
                run.Descendants<RunProperties>().FirstOrDefault().AppendChild(new VerticalTextAlignment() { Val = VerticalPositionValues.Superscript });
            }
            else
            {
                run.Descendants<VerticalTextAlignment>().FirstOrDefault().Remove();
                run.Descendants<RunProperties>().FirstOrDefault().AppendChild(new VerticalTextAlignment() { Val = VerticalPositionValues.Superscript });
            }
        }
        private static bool IsAffiliation(Paragraph paragraph)
        {
            return (Regex.Match(paragraph.InnerText, AFFILIATION_REGEX_PATTERN, RegexOptions.IgnoreCase).Success
                    && !paragraph.GetStyleName().ToLower().StartsWith("stereochem")) ? false : true;
        }
        public static void Add_Alphabetic_SuperScriptRunInParaFirst(Paragraph para, int AlphaText)
        {
            try
            {
                Run FirstRun = para.Descendants<Run>().Where(run => run != null && run.InnerText.Trim().Length > 0).FirstOrDefault();
                Run SuperscriptRun = new Run(new Text(((char)AlphaText).ToString()));
                SuperscriptRun.InsertSuperScript();
                FirstRun.InsertBeforeSelf(SuperscriptRun);
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
            }
        }
        public static void TableHeader(Table Tab)
        {
            int Columncount = Tab.Descendants<GridColumn>().Count();
            TableCell TableCell1 = Tab.Descendants<TableCell>().First();
            if (TableCell1 != null)
            {
                if (TableCell1.Descendants<VerticalMerge>().Count() > 0)
                {
                    TableCell1 = NextRowCell(TableCell1);
                }
                if (TableCell1 != null)
                {
                    TableRow CRow = TableCell1.Ancestors<TableRow>().First();
                    if (CRow != null)
                    {
                        while (CRow != null && CRow.Descendants<TableCell>().Count() != Columncount)
                        {
                            CRow = CRow.NextSibling<TableRow>();
                        }
                        if (CRow == null) { CRow = TableCell1.Ancestors<TableRow>().First();}
                        List<OpenXmlElement> HeadRows = new List<OpenXmlElement>();
                        List<OpenXmlElement> HeadBody = new List<OpenXmlElement>();
                        var temprow = (OpenXmlElement)CRow;
                        while (temprow != null && temprow.LocalName == "tr")
                        {
                            HeadRows.Add(temprow);
                            temprow = temprow.PreviousSibling();
                        }

                        if (CRow != null) { temprow = (OpenXmlElement)CRow.NextSibling(); }
                        while (temprow != null && temprow.LocalName == "tr")
                        {
                            HeadBody.Add(temprow);
                            temprow = temprow.NextSibling();
                        }

                        foreach (var item in HeadRows)
                        {
                            foreach (var tc in item.Descendants<TableCell>().ToList())
                            {
                                HeadBodyStyleApply(tc, "tabHEAD");//table-head

                            }
                        }
                        foreach (var item in HeadBody)
                        {
                            foreach (var tc in item.Descendants<TableCell>().ToList())
                            {
                                HeadBodyStyleApply(tc, "tabBODY");
                            }
                        }
                    }
                }
            }
        }
        public static TableCell NextRowCell(TableCell TCell)
        {
            ///TableCell TableCell1 = new TableCell(); ///code review by ram
            TableCell TableCell1 = null;
            do
            {
                TableRow NextRow = TCell.Parent.NextSibling<TableRow>();
                TableCell1 = TCell;
                if (NextRow != null && NextRow.Descendants<TableCell>().Count() > 0)
                {
                    TCell = NextRow.Descendants<TableCell>().First();
                }
                if (NextRow == null) { break; }
            } while (TCell != null && TCell.Descendants<VerticalMerge>().Any() && TCell.Descendants<VerticalMerge>().FirstOrDefault().Val != "restart");

            if (TableCell1 != null)
            {
                return TableCell1;
            }
            else
            {
                if (TCell != null)
                {
                    return TCell;
                }
                else
                {
                    return null;
                }
            }


        }
        public static List<Paragraph> GetAll(this WordprocessingDocument document, string stylename)
        {
            return document.MainDocumentPart.Document.Descendants<Paragraph>().Where(para => para.GetStyleName().Equals(stylename)).ToList();
        }
        public static string GetStyleName(this Paragraph paragraph)
        {
            string styleName = string.Empty;
            if (paragraph.Descendants<ParagraphStyleId>().Count() > 1)
            {
                paragraph.Descendants<ParagraphStyleId>().ToList().ForEach(E =>
                {
                    if (E.Val.Value.Contains("DecimalComplex"))
                    {
                        E.Remove();
                    }
                });
            }
            if (paragraph != null)
            {
                //Code Review
              foreach ( ParagraphStyleId st in  paragraph.Descendants<ParagraphStyleId>())
              {
                    if (st != null)
                    {
                        styleName = st.Val.Value;
                    }
               }
            }
            return styleName;
        }
        public static void HeadBodyStyleApply(TableCell TCell, string style)
        {
            string Acolor = string.Empty;
            if (style == "tabHEAD")//Table Head
            {
                Acolor = "C0C0C0";
            }
            
            TableCellProperties TCellPr = TCell.TableCellProperties;
            if (TCellPr != null)
            {
                TCellPr.RemoveAllChildren<Shading>();
                TCell.RemoveAllChildren<ParagraphStyleId>();
                TCellPr.AppendChild<Shading>(new Shading() { Val = ShadingPatternValues.Clear, Color = "auto", Fill = Acolor }); //Val="clear", w:color="auto" w:fill="FFE0BA" 
            }
            if (TCell.Descendants<Paragraph>().Count() > 0)
            {
                foreach (Paragraph Para in TCell.Descendants<Paragraph>().ToList())
                {
                    if (Para.ParagraphProperties != null)
                    {

                        Para.ParagraphProperties.RemoveAllChildren<ParagraphStyleId>();
                        if (Para.ParagraphProperties.Justification == null)
                        {
                            Para.ParagraphProperties.PrependChild<ParagraphStyleId>(new ParagraphStyleId() { Val = style });
                            Para.ParagraphProperties.AppendChild<Justification>(new Justification() { Val = JustificationValues.Left });
                        }
                        else
                        {
                            Para.ParagraphProperties.PrependChild<ParagraphStyleId>(new ParagraphStyleId() { Val = style });
                            Para.ParagraphProperties.Justification.Val = JustificationValues.Left;
                        }
                    }
                    else
                    {
                        Para.PrependChild<ParagraphProperties>(new ParagraphProperties(new ParagraphStyleId() { Val = style }, new Justification() { Val = JustificationValues.Left }));

                    }
                }
            }
            else
            {
                TCell.AppendChild<Paragraph>(new Paragraph(new ParagraphProperties(new ParagraphStyleId() { Val = style }, new Justification() { Val = JustificationValues.Left })));

            }
        }
        public static void CommonHeadBodyStyleApply(TableCell TCell, string style)
        {
            string Acolor = string.Empty;
            if (style == "tabHEAD")//Table Head
            {
                Acolor = "99CCFF";
            }
            else
            {
                Acolor = "F3F3F3";

            }

            TableCellProperties TCellPr = TCell.TableCellProperties;
            if (TCellPr != null)
            {
                TCellPr.RemoveAllChildren<Shading>();
                TCell.RemoveAllChildren<ParagraphStyleId>();
                TCellPr.AppendChild<Shading>(new Shading() { Val = ShadingPatternValues.Clear, Color = "auto", Fill = Acolor }); //Val="clear", w:color="auto" w:fill="FFE0BA" 
            }
            if (TCell.Descendants<Paragraph>().Count() > 0)
            {
                foreach (Paragraph Para in TCell.Descendants<Paragraph>().ToList())
                {
                    if (Para.ParagraphProperties != null)
                    {
                        Para.ParagraphProperties.RemoveAllChildren<ParagraphStyleId>();
                        if (Para.ParagraphProperties.Justification == null)
                        {
                            Para.ParagraphProperties.AppendChild<Justification>(new Justification() { Val = JustificationValues.Left });
                        }
                        else
                        {
                            Para.ParagraphProperties.Justification.Val = JustificationValues.Left;
                        }
                    }
                    else
                    {
                        Para.PrependChild<ParagraphProperties>(new ParagraphProperties(new Justification() { Val = JustificationValues.Left }));
                    }
                }
            }
            else
            {
                TCell.AppendChild<Paragraph>(new Paragraph(new ParagraphProperties(new Justification() { Val = JustificationValues.Left })));

            }
        }
        public static void ApplyStyle(this Paragraph paragraph, string styleName)
        {
            //if (paragraph.InnerText.ToLower().Contains("conclusion") && styleName == Stylename.Para)
            //{
            //    System.Diagnostics.Debug.Print("OK");
            //}
            if (paragraph.ParagraphProperties == null)
            {
                paragraph.ParagraphProperties = new ParagraphProperties();
            }

            paragraph.ParagraphProperties.ParagraphStyleId = new ParagraphStyleId
            {
                Val = styleName
            };
        }
        public static IEnumerable<T> GetAllElements<T>(this WordprocessingDocument document) where T : OpenXmlElement
        {
            IEnumerable<T> allElements = document.MainDocumentPart.Document.Body.Descendants<T>();
            if (document.MainDocumentPart.FootnotesPart != null && document.MainDocumentPart.FootnotesPart.Footnotes != null)
            {
                allElements = allElements.Concat(document.MainDocumentPart.FootnotesPart.Footnotes.Descendants<T>());
            }

            if (document.MainDocumentPart.EndnotesPart != null && document.MainDocumentPart.EndnotesPart.Endnotes != null)
            {
                allElements = allElements.Concat(document.MainDocumentPart.EndnotesPart.Endnotes.Descendants<T>());
            }
            return allElements;
        }
    }
}
