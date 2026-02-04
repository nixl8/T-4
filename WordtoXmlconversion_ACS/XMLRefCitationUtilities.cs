using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.IO;
using System.Xml.Linq;
using System.Xml.XPath;
using System.Xml;
using System.Data;
using System.Reflection.Emit;

namespace WordtoXmlconversion
{
    public class ReferenceCitationUtility : Crosslinking
    {
        protected XNamespace _ce = "http://www.elsevier.com/xml/common/dtd";
        protected XNamespace _sa = "http://www.elsevier.com/xml/common/struct-aff/dtd";
        protected XNamespace _sb = "http://www.elsevier.com/xml/common/struct-bib/dtd";
        protected XNamespace _tb = "http://www.elsevier.com/xml/common/table/dtd";
        protected XNamespace _bk = "http://www.elsevier.com/xml/bk/dtd";
        protected XNamespace _ja = "http://www.elsevier.com/xml/ja/dtd";
        public class references
        {
            public Dictionary<string, string> refContent = null;

            public string refRange = null;
            public string refLabel { get; set; } = null;
            public string label = String.Empty;
            public bool isPartLabel = false;
            public string ID = String.Empty;
            public XElement refEle = null;

            public references(Dictionary<string, string> text, string rRange, string label, string reflabel, bool partLabel, string id)
            {
                this.refContent = text;

                this.refRange = rRange;
                this.label = label;
                this.refLabel = reflabel;
                this.isPartLabel = partLabel;
                this.ID = id;
            }
            public references(Dictionary<string, string> text, XElement E0, string label, string reflabel, bool partLabel, string id)
            {
                this.refContent = text;

                this.refEle = E0;
                this.label = label;
                this.refLabel = reflabel;
                this.isPartLabel = partLabel;
                this.ID = id;
            }

            public static bool IsEqual(references R1, references R2)
            {
                int tot = 0, ide = 0;
                bool isPublisher = false;
                bool title = false; bool page = false; bool lastpage = false; bool vol = false; bool eLocat = false; //192306
                foreach (string key in new string[] { "full", "name", "title", "page", "edition", "volume", "year", "doi", "publisher-name", "chapter-title", "last-page", "article-id", "article-title" })//168546-include doi
                {
                    string s1 = string.Empty, s2 = string.Empty;

                    R1.refContent.TryGetValue(key, out s1);
                    R2.refContent.TryGetValue(key, out s2);

                    if (string.IsNullOrEmpty(s1) || string.IsNullOrEmpty(s2))
                    { }
                    else
                    {
                        ++tot;
                        if (string.Compare(s1, s2, true) == 0)
                        {

                            if (key == "full") return true; //spirit 32634
                            if (key == "doi") return true;
                            if (key == "title") { title = true; }
                            if (key == "page") { page = true; }
                            if (key == "last-page") { lastpage = true; }
                            if (key == "article-id") { eLocat = true; }
                            if (key == "volume") { vol = true; }
                            if (title && ((page && lastpage) || eLocat) && vol) return true;  //192306
                            if (key == "publisher-name")
                            {
                                isPublisher = true;
                            }
                            ++ide;
                        }
                        else
                        {
                            switch (key)
                            {
                                case "publisher-name":
                                    if (s1.StartsWith(s2))
                                    {
                                        isPublisher = true;
                                        ++ide;
                                    }
                                    break;

                                case "article-title": //spirit 36605, 47274
                                    if (_SkipArticleTitleInDuplicateRef)
                                    { return false; }
                                    else
                                    { }
                                    break;
                            }
                        }
                    }
                }

                if ((R1.refContent.Count == R2.refContent.Count || (R1.refContent.Count >= 4 && R2.refContent.Count >= 4)) && ide > 0)
                {
                    if (_DeleteDuplicateRefOnlyIfExactMatch)//Spirit 56293
                    {
                        if (ide == tot || ide == (tot - 1)) // Spirit 5886
                        {
                            return true;
                        }
                    }
                    else
                    {
                        if (ide == (tot - 1) || ((ide * 100) / tot) >= 75)
                        {
                            return true;
                        }
                        else if ((isPublisher || ide >= 4) && ((ide * 100) / (tot - 1)) >= 75) //spirit 32660, spirit 43349 
                        {
                            return true;
                        }
                    }
                }

                return false;
            }
        }

        public class referenceParts
        {
            public string label;
            public string year;
            public string firstPage;
            public string lastPage;
            public string referenceType;

            public referenceParts(string label, string years, string firstPage, string lastPage, string referenceType)
            {
                this.label = label;
                this.year = years;
                this.firstPage = firstPage;
                this.lastPage = lastPage;
                this.referenceType = referenceType;
            }
        }

        public List<string> _refernces = null;
        public Dictionary<XElement, string> _xmlRefernces = null;
        public List<string> _citations = null;
        public Dictionary<string, string> _bibs = null;
        public List<string> _ignoreRange = null;
        public List<LinkableObject> _objects = null;
        public string _labelFormat = "*";
        public List<String> _ids = null;
        public List<String> _linkIdsCollection = null;
        public string _endWithDot = string.Empty;
        public bool isExternRefrence = false;
        public List<string> referenceLink = null;
        public bool _insertQueryForNameDateSoting = false;
        public static bool _SkipArticleTitleInDuplicateRef = true; //spirit 36605, 47274
        public static bool _DeleteDuplicateRefOnlyIfExactMatch = false; // Spirit 56293

        public Dictionary<string, Dictionary<string, string>> refsIds = new Dictionary<string, Dictionary<string, string>>(); //Duplicate

        //Spice3G.FileInfos _fileInfo = null;
        //Spice3G.PathInfos _pathInfo = null;
        bool _value = true;

        bool _checkForSequenceLabel = true;
        public bool CheckForSequenceLabel
        {
            set { this._checkForSequenceLabel = value; }
            get { return this._checkForSequenceLabel; }
        }

        bool _unSequenceOrder = false;
        public bool UnSequenceOrder
        {
            set { this._unSequenceOrder = value; }
            get { return this._unSequenceOrder; }
        }

        public ReferenceCitationUtility(ref WordtoXmlconversion.JobInfo pathInfo, XDocument doc, string lang, LinkableObjectType type, bool interact, string dtd)
            : base(doc, lang, type, dtd, ref pathInfo)
        {
            this._citations = new List<string>();
            this._objects = new List<LinkableObject>();
        }

        public ReferenceCitationUtility(XDocument doc, string lang, LinkableObjectType type, bool interact, ref WordtoXmlconversion.JobInfo pathInfo, bool considerExternal = false, string dtd = null, bool isfurtherreading = false, bool isSecLink = false, string secRange = null)
            : base(doc, lang, type, dtd, ref pathInfo)
        {

            string bibControl = "";// this._doc.SelectContentControlsByTag("further-reading").OfType<Word.ContentControl>().FirstOrDefault();
                                   // if (this._secwiseLink) { bibControl = Spice3G.Utilities.ContentControles.CheckCc(this._doc.Application.Selection.Range, "further-reading"); }
            string bibCtrl = "";// this._doc.SelectContentControlsByTag("bibliography").OfType<Word.ContentControl>().FirstOrDefault();
            //if (this._secwiseLink) { bibCtrl = Spice3G.Utilities.ContentControles.CheckCc(this._doc.Application.Selection.Range, "bibliography"); }
            bool bDuplicateReferencefurtherreading = true;            //122092
            if (bibControl != null && bibCtrl != null)
            {
                bDuplicateReferencefurtherreading = false;
            }
            //string sDuplicateReferencefurtherreading = this._pathInfo.ClientPreferences.GetValue("DuplicateReference_furtherreading", bDuplicateReferencefurtherreading.ToString());
            //bool.TryParse(sDuplicateReferencefurtherreading, out bDuplicateReferencefurtherreading);
            if (bibControl != null) isfurtherreading = true;
            if ((isfurtherreading == true) && (bDuplicateReferencefurtherreading))
                this._refernces = new List<string>() { "" };// this.GetBibliography("further-reading", new Regex("frrd", RegexOptions.IgnoreCase), considerExternal);
            else
            {
                this._refernces = new List<string>() { "" };// this.GetBibliography("bibliography", new Regex("bib", RegexOptions.IgnoreCase), considerExternal);
                //this._citations = this.GetBibliographyCitation();
                //this._objects = new List<LinkableObject>();
                //this._labelFormat = this.GetLabelFormat();
                //this._bibs = new Dictionary<string, string>();
                //this._ids = new List<string>();
                //this._linkIdsCollection = new List<string>();
                //this._endWithDot = Spice3G.Utilities.Strings.DBSerialization(String.Format("{0}_EndWithDot.txt", Spice3G.Utilities.Miscellaneous.Today()), pathInfo.dbAutoEdit, "SELECT * FROM EndWithDot", "Items", true);
                //this.referenceLink = new List<string>();
            }
            this._xmlRefernces = new Dictionary<XElement, string>();
            #region updated based on the runtime execption received when docuemnt has both Bibliography and Further-reading for processing.
            this._citations = new List<string>() { "" };// this.GetBibliographyCitation();
            this._objects = new List<LinkableObject>();
            this._labelFormat = "";// this.GetLabelFormat();
            this._bibs = new Dictionary<string, string>();
            this._ids = new List<string>();
            this._linkIdsCollection = new List<string>();
            //this._endWithDot = WordtoXmlconversion.Strings.DBSerialization(String.Format("{0}_EndWithDot.txt", Spice3G.Utilities.Miscellaneous.Today()), pathInfo.dbAutoEdit, "SELECT * FROM EndWithDot", "Items", true);
            this.referenceLink = new List<string>();
            #endregion
        }

        public ReferenceCitationUtility(XDocument doc, string lang, bool interact, ref WordtoXmlconversion.JobInfo pathInfo)
            : base(doc, lang, ref pathInfo)
        {
            this._citations = new List<string>();
            this._objects = new List<LinkableObject>();
            //this._refernces = this.GetBibliography("bibliography", new Regex("bib", RegexOptions.IgnoreCase));
        }

        public ReferenceCitationUtility(string lang, LinkableObjectType type, ref WordtoXmlconversion.JobInfo pathInfo, XDocument doc, bool interact, bool considerExternal = false)
           : base(doc, lang, type, ref pathInfo)
        {
            this._refernces = new List<string>() { "" };// this.GetReferencesandFurtherReading(considerExternal);
        }

        public static void CitationFormatKey(string format, ref bool considerAllAuthors, ref bool includeGivenNames, ref bool includeLowerCasePrefix)
        {
            considerAllAuthors = Regex.IsMatch(format, "A", RegexOptions.IgnoreCase);
            includeGivenNames = Regex.IsMatch(format, "F", RegexOptions.IgnoreCase);
            includeLowerCasePrefix = Regex.IsMatch(format, "P", RegexOptions.IgnoreCase);
        }

        //public void RemoveInitial()
        //{
        //    Spice3G.Utilities.TrackChanges tc = new Spice3G.Utilities.TrackChanges(ref this._doc);
        //    tc.Track();
        //    tc.Hide();
        //    try
        //    {
        //        //bool bRemoveInitialInCitation = false;
        //        //string sRemoveInitialInCitation = this._pathInfo.ClientPreferences.GetValue("RemoveInitialInCitation", bRemoveInitialInCitation.ToString());
        //        //bool.TryParse(sRemoveInitialInCitation, out bRemoveInitialInCitation);
        //        //if (bRemoveInitialInCitation == false) return;

        //        List<Word.ContentControl> listCitations = this._doc.ContentControls.Cast<Word.ContentControl>().Where(x => x.Tag == "link-bib" && x.Title == "BibliographyNameDate").Select(x => x).ToList();
        //        foreach (Word.ContentControl eCitation in listCitations)
        //        {
        //            Word.Range fRange = eCitation.Range.Duplicate;
        //            Word.Range range = fRange.Duplicate;
        //            MatchCollection allMatches = Regex.Matches(range.Text, (@"\b([a-zA-Z](\.,|\.)[\s\u0020\u00A0\u2009]*?[a-zA-Z]?\.?[\u0020\u00A0\u2009\s]*?)"), RegexOptions.IgnoreCase);
        //            foreach (Match sMatch in allMatches)
        //            {
        //                range.Find.Text = sMatch.Value;
        //                range.Find.Format = true;
        //                range.Find.MatchCase = true;
        //                range.Collapse(Word.WdCollapseDirection.wdCollapseStart);

        //                if (range.Find.Execute2007())
        //                {
        //                    if (!range.InRange(fRange)) break;

        //                    if (range != null)
        //                    {
        //                        range.Text = string.Empty;
        //                        range.Delete();
        //                    }
        //                    range.Collapse(Word.WdCollapseDirection.wdCollapseEnd);
        //                }
        //            }
        //        }
        //    }
        //    catch (Exception ex)
        //    {
        //        this._msg.AddParagraph("RemoveInitialInCitation: " + ex.Message);
        //    }
        //    finally
        //    {
        //        tc.Show();
        //        tc.Release();
        //    }
        //}

        //public void RemoveArticleChapterTitle()
        //{
        //    Spice3G.Utilities.TrackChanges tc = new Spice3G.Utilities.TrackChanges(ref this._doc);
        //    tc.Track();
        //    tc.Hide();
        //    try
        //    {

        //        Spice3G.Results vbResu = Spice3G.Forms.Miscellaneous.AskQuestion("Do you want remove article-title and chapter-title from reference in the document?", false);
        //        if (vbResu == Results.No) return;
        //        string refType = string.Empty;
        //        int ArticleTitleCount = 0, ChapterTitleCount = 0;
        //        List<Word.ContentControl> listCitations = this._doc.ContentControls.Cast<Word.ContentControl>().Where(x => x.Tag == "citation").Select(x => x).ToList();
        //        foreach (Word.ContentControl eCitation in listCitations)
        //        {
        //            refType = string.Empty;
        //            if (eCitation.Range.ContentControls.Cast<Word.ContentControl>().Where(x => eCitation.Range.ContentControls.Cast<Word.ContentControl>().Any(yy => yy.Tag == "journal-title")).Count() > 0)
        //            {
        //                refType = "REF:JART";
        //            }
        //            else if (eCitation.Range.ContentControls.Cast<Word.ContentControl>().Where(x => eCitation.Range.ContentControls.Cast<Word.ContentControl>().Any(yy => yy.Tag == "book-title")).Count() > 0)
        //            { refType = "REF:BKCH"; }

        //            if (refType == "REF:JART")
        //            {
        //                List<Word.ContentControl> listArticleTtile = this._doc.ContentControls.Cast<Word.ContentControl>().Where(x => x.ParentContentControl != null && x.ParentContentControl.Tag == "citation" && x.Tag == "article-title").Select(x => x).ToList();
        //                foreach (Word.ContentControl LAT in listArticleTtile)
        //                {
        //                    Word.Range ranIssue = LAT.Range.Duplicate;
        //                    if (ranIssue.Next(Word.WdUnits.wdCharacter, 2).Text == "." || ranIssue.Next(Word.WdUnits.wdCharacter, 2).Text == ",")
        //                    {
        //                        ArticleTitleCount++;
        //                        ranIssue.Start = ranIssue.Start - 2;
        //                        ranIssue.End = ranIssue.End + 2;
        //                    }
        //                    else
        //                    {
        //                        ArticleTitleCount++;
        //                        ranIssue.Start = ranIssue.Start - 1;
        //                        ranIssue.End = ranIssue.End + 1;
        //                    }
        //                    ranIssue.Delete();
        //                }
        //            }
        //            else if (refType == "REF:BKCH")
        //            {
        //                List<Word.ContentControl> listChapterTitle = this._doc.ContentControls.Cast<Word.ContentControl>().Where(x => x.ParentContentControl != null && x.ParentContentControl.Tag == "citation" && x.Tag == "chapter-title").Select(x => x).ToList();
        //                foreach (Word.ContentControl LCT in listChapterTitle)
        //                {
        //                    Word.Range ranIssue = LCT.Range.Duplicate;
        //                    if (ranIssue.Next(Word.WdUnits.wdCharacter, 2).Text == "." || ranIssue.Next(Word.WdUnits.wdCharacter, 2).Text == ",")
        //                    {
        //                        ChapterTitleCount++;
        //                        ranIssue.Start = ranIssue.Start - 2;
        //                        ranIssue.End = ranIssue.End + 2;
        //                    }
        //                    else
        //                    {
        //                        ChapterTitleCount++;
        //                        ranIssue.Start = ranIssue.Start - 1;
        //                        ranIssue.End = ranIssue.End + 1;
        //                    }
        //                    ranIssue.Delete();
        //                }
        //            }
        //        }
        //        if (ChapterTitleCount == 0 && ArticleTitleCount != 0)
        //        {
        //           Console.WriteLine("ChapterTitle not found in the document and ArticleTitle removed in the document.");
        //        }
        //        else if (ArticleTitleCount == 0 && ChapterTitleCount != 0)
        //        {Console.WriteLine ("ArticleTitle not found in the document and ChapterTitle removed in the document"); }
        //        else if (ChapterTitleCount == 0 && ArticleTitleCount == 0)
        //        { Spice3G.Forms.Miscellaneous.ShowInformation("ChapterTitle and ArticleTitle not found in the document."); }
        //    }
        //    catch (Exception ex)
        //    {
        //        this._msg.AddParagraph("RemoveArticleChapterTitleInRef: " + ex.Message);
        //    }
        //    finally
        //    {
        //        tc.Show();
        //        tc.Release();
        //    }
        //}




        //public void DuplicateReferences(ref bool bPromptNoDuplicate, bool IsClientReferences = false)
        //{
        //    if (IsClientReferences)
        //    {
        //        Dictionary<XElement, string> bibReferences = new Dictionary<XElement, string>();
        //        XDocument xDoc = GetClientReferences(out bibReferences);
        //        if (bibReferences.Count > 0)
        //        { this.XMLDuplicateReferences(ref bPromptNoDuplicate, xDoc); return; }

        //    }

        //    #region 51145            
        //    bool bAskQuestionForRenumber = false;
        //    //string sAskQuestionForRenumber = this._pathInfo.ClientPreferences.GetValue("AskQuestionForRenumberCitation", bAskQuestionForRenumber.ToString());
        //    //bool.TryParse(sAskQuestionForRenumber, out bAskQuestionForRenumber);
        //    #endregion

        //    #region 64657
        //    bool bTrackOnForReferenceChanges = false;
        //    //string sTrackOnForReferenceChanges = this._pathInfo.ClientPreferences.GetValue("TrackOnForReferenceChanges", bTrackOnForReferenceChanges.ToString());
        //    //bool.TryParse(sTrackOnForReferenceChanges, out bTrackOnForReferenceChanges);
        //    #endregion

        //    bool isNumbered = IsNumberedCitation(), hasDuplicate = false;
        //    //StringBuilder duplicate = new StringBuilder();
        //    List<references> refs = new List<references>(); Dictionary<string, string> referenceLabel = new Dictionary<string, string>();
        //    Styles styles = new Styles(this._doc, this._lang, this._interact, ref this._pathInfo);

        //    bool bDeleteDuplicateReferences = true; // spirit 31849
        //    string sDeleteDuplicateReferences = this._pathInfo.ClientPreferences.GetValue("DeleteDuplicateReferences", bDeleteDuplicateReferences.ToString()); // spirit 31849
        //    bool.TryParse(sDeleteDuplicateReferences, out bDeleteDuplicateReferences); // spirit 31849


        //    string DuplicateRefQueryLoc = this._pathInfo.ClientPreferences.GetValue("DuplicateReferencesQueryLoc", "Common"); // spirit 31849           
        //    string sDuplicateReferencesQuery = this._pathInfo.ClientPreferences.ReadValue(this._StandardQuery, "SQ31849Q1"); // spirit 36550
        //    sDuplicateReferencesQuery = this._pathInfo.ClientPreferences.GetValue("SQ31849Q1", sDuplicateReferencesQuery); // spirit 36550

        //    string sDeleteDupilcateReferenceQuery = this._pathInfo.ClientPreferences.ReadValue(this._StandardQuery, "SQ31849Q2"); // spirit 36550
        //    sDeleteDupilcateReferenceQuery = this._pathInfo.ClientPreferences.GetValue("SQ31849Q2", sDeleteDupilcateReferenceQuery); // spirit 36550

        //    bool bShowMisMatchTagsInDuplicateReferences = false; // spirit 36605
        //    string sShowMisMatchTagsInDuplicateReferences = this._pathInfo.ClientPreferences.GetValue("ShowMisMatchTagsInDuplicateReferences", bShowMisMatchTagsInDuplicateReferences.ToString()); // spirit 36605
        //    bool.TryParse(sShowMisMatchTagsInDuplicateReferences, out bShowMisMatchTagsInDuplicateReferences); // spirit 36605

        //    bool bSkipArticleTitleInDuplicateReferences = true; // spirit 36605, 47274
        //    string sSkipArticleTitleInDuplicateReferences = this._pathInfo.ClientPreferences.GetValue("SkipArticleTitleInDuplicateReferences", bSkipArticleTitleInDuplicateReferences.ToString()); // spirit 36605, 47274
        //    bool.TryParse(sSkipArticleTitleInDuplicateReferences, out _SkipArticleTitleInDuplicateRef); // spirit 36605, 47274

        //    bool bPartLabelSeqInDuplicateReferences = true; //STAMS::326736
        //    string sPartLabelSeqInDuplicateReferences = this._pathInfo.ClientPreferences.GetValue("PartLabelSeqInDuplicateReferences", bPartLabelSeqInDuplicateReferences.ToString());
        //    bool.TryParse(sPartLabelSeqInDuplicateReferences, out bPartLabelSeqInDuplicateReferences);

        //    bool bDeleteDuplicateRefOnlyIfExactMatch = false;// Spirit 56293
        //    string sDeleteDuplicateRefOnlyIfExactMatch = this._pathInfo.ClientPreferences.GetValue("DeleteDuplicateRefOnlyIfExactMatch", bDeleteDuplicateRefOnlyIfExactMatch.ToString());
        //    bool.TryParse(sDeleteDuplicateRefOnlyIfExactMatch, out _DeleteDuplicateRefOnlyIfExactMatch);

        //    string stQuery = this._pathInfo.ClientPreferences.GetValue("NewWordingAndIDInStandardQuery", this._NewWordingInStandardQuery.ToString());
        //    bool.TryParse(stQuery, out this._NewWordingInStandardQuery);

        //    string style = this.GetStyle();
        //    bool space = style.Contains("#"), hyphen = style.Contains("-"), sup = false;

        //    #region 204947 [Spirit: 59893]
        //    bool bAddSpaceInReferenceCitation = true;
        //    string sAddSpaceInReferenceCitation = this._pathInfo.ClientPreferences.GetValue("AddSpaceInReferenceCitation", bAddSpaceInReferenceCitation.ToString());
        //    bool.TryParse(sAddSpaceInReferenceCitation, out bAddSpaceInReferenceCitation);
        //    space = bAddSpaceInReferenceCitation;
        //    #endregion

        //    try
        //    {
        //        foreach (Word.Paragraph range in this._refernces)
        //        {
        //            bool part = false;

        //            //foreach (Word.ContentControl c in range.Range.ContentControls.OfType<Word.ContentControl>().Where(s => s.Tag == "citation" && s.ParentContentControl != null && s.ParentContentControl.Tag == "bibliography"))//70225  
        //            foreach (Word.ContentControl c in range.Range.ContentControls.OfType<Word.ContentControl>().Where(s => s.Tag == "citation" && s.ParentContentControl != null && (s.ParentContentControl.Tag == "bibliography" || s.ParentContentControl.Tag == "further-reading")))
        //            {
        //                Word.Range referenceRange = c.Range.Duplicate;

        //                Dictionary<string, string> text = new Dictionary<string, string>();

        //                text.Add("full", Spice3G.Utilities.Strings.CleanStr(referenceRange.Text));

        //                string articleTitle = string.Empty;
        //                bool doi = false;

        //                foreach (Word.ContentControl cc in referenceRange.ContentControls)
        //                {
        //                    if (!cc.Range.InRange(referenceRange)) continue;
        //                    switch (cc.Tag)
        //                    {
        //                        case "author":
        //                        case "editor":
        //                        case "collab":

        //                            string name = cc.Range.Text;

        //                            //string snm = styles.GetStyleText(cc.Range, "surname");

        //                            string gnm = string.Empty, snm = string.Empty, par = string.Empty, suf = string.Empty, pre = string.Empty;
        //                            WordtoXmlconversion.Miscellaneous.GetNameParts(cc.Range.Duplicate, ref gnm, ref snm, ref par, ref suf, ref pre);

        //                            if (!string.IsNullOrEmpty(snm)) name = snm;

        //                            if (!text.ContainsKey("name"))
        //                            {
        //                                //string name = cc.Range.Text;

        //                                ////string snm = styles.GetStyleText(cc.Range, "surname");

        //                                //string gnm = string.Empty, snm = string.Empty, par = string.Empty, suf = string.Empty, pre = string.Empty;
        //                                //Spice3G.Utilities.Miscellaneous.GetNameParts(cc.Range.Duplicate, ref gnm, ref snm, ref par, ref suf, ref pre);

        //                                //if (!string.IsNullOrEmpty(snm)) name = snm;

        //                                text.Add("name", name);
        //                            }
        //                            else //spirit 44199 
        //                            {
        //                                text["name"] = (string.Concat(text["name"], name));
        //                            }
        //                            break;

        //                        case "article-title":  //spirit 35512
        //                            //articleTitle = Spice3G.Utilities.Strings.CleanStr(cc.Range.Text); //spirit 36605, 47274
        //                            text.Add("article-title", Spice3G.Utilities.Strings.CleanStr(cc.Range.Text));
        //                            break;

        //                        case "chapter-title":  //spirit 35380                           
        //                            if (!text.ContainsKey("chapter-title"))
        //                            {
        //                                text.Add("chapter-title", Spice3G.Utilities.Strings.CleanStr(cc.Range.Text));
        //                            }
        //                            break;

        //                        case "book-title":
        //                        case "journal-title":
        //                            if (!text.ContainsKey("title"))
        //                            {
        //                                text.Add("title", Spice3G.Utilities.Strings.CleanStr(cc.Range.Text));
        //                            }
        //                            break;

        //                        case "first-page":
        //                            if (!text.ContainsKey("page"))
        //                            {
        //                                text.Add("page", Spice3G.Utilities.Strings.CleanStr(cc.Range.Text));
        //                            }
        //                            break;

        //                        case "last-page":  //192306
        //                            if (!text.ContainsKey("last-page")) { text.Add("last-page", Spice3G.Utilities.Strings.CleanStr(cc.Range.Text)); }
        //                            break;

        //                        case "article-id": //192306
        //                            if (!text.ContainsKey("article-id")) { text.Add("article-id", Spice3G.Utilities.Strings.CleanStr(cc.Range.Text)); }
        //                            break;

        //                        case "edition":
        //                            if (!text.ContainsKey("edition"))
        //                            {
        //                                text.Add("edition", Spice3G.Utilities.Strings.CleanStr(cc.Range.Text));
        //                            }
        //                            break;

        //                        case "publisher-name": //spirit 32660
        //                            if (!text.ContainsKey("publisher-name"))
        //                            {
        //                                text.Add("publisher-name", Spice3G.Utilities.Strings.CleanStr(cc.Range.Text));
        //                            }
        //                            break;

        //                        case "volume":
        //                            if (!text.ContainsKey("volume"))
        //                            {
        //                                text.Add("volume", Spice3G.Utilities.Strings.CleanStr(cc.Range.Text));
        //                            }
        //                            break;

        //                        case "year":
        //                            if (!text.ContainsKey("year"))
        //                            {
        //                                string year = Regex.Replace(cc.Range.Text, @"^(\d{4})[a-z]$", "$1");
        //                                year = Regex.Replace(year, @"^(.*?)-[a-z]$", "$1");

        //                                text.Add("year", Spice3G.Utilities.Strings.CleanStr(year));
        //                            }
        //                            break;

        //                        case "label":
        //                            part = true;
        //                            break;

        //                        case "doi":
        //                            doi = true;
        //                            text.Add("doi", Spice3G.Utilities.Strings.CleanStr(cc.Range.Text));//168546
        //                            break;
        //                    }
        //                }
        //                //if (!doi && !string.IsNullOrEmpty(articleTitle) && !text.ContainsKey("volume") && !text.ContainsKey("page")) //spirit 36605, 47274 commented and moved above.
        //                //{
        //                //    text.Add("article-title", articleTitle);
        //                //}
        //                string refLabel = String.Empty, partLabel = String.Empty, BM = String.Empty;
        //                foreach (Word.ContentControl label in range.Range.ContentControls.OfType<Word.ContentControl>().Where(s => s.Tag == "label" && s.ParentContentControl != null && s.ParentContentControl.Tag == "bibliography"))
        //                {
        //                    refLabel = label.Range.Text;
        //                    //SonarQube Error fix
        //                    if (refLabel != null && refLabel != "")
        //                        break;
        //                }
        //                foreach (Word.Bookmark bookmark in range.Range.Bookmarks)
        //                {
        //                    BM = bookmark.Name;
        //                    if (!String.IsNullOrEmpty(BM) && Regex.IsMatch(BM, @"^(B\d+)$")) break;
        //                }
        //                if (part)
        //                {
        //                    Word.ContentControl label = referenceRange.ContentControls.OfType<Word.ContentControl>().FirstOrDefault(s => s.Tag == "label");
        //                    if (label != null)
        //                    {
        //                        partLabel = Spice3G.Functional.LinkableObject.CleanNumber(label.Range.Text);
        //                    }
        //                }
        //                refs.Add(new references(text, referenceRange.Duplicate, Spice3G.Functional.LinkableObject.CleanNumber(refLabel) + partLabel, refLabel, part, BM));
        //            }
        //        }

        //        int count = refs.Count;

        //        for (int i = 0; i <= count - 1; i++)
        //        {
        //            bool addquery = false;
        //            Dictionary<string, string> SimilarQuery = new Dictionary<string, string>();
        //            string query = string.Empty;
        //            for (int j = count - 1; j > i; j--)
        //            {
        //                if (references.IsEqual(refs[i], refs[j]))
        //                {
        //                    if (bDeleteDuplicateReferences)
        //                    {
        //                        string misMatchTagName = bShowMisMatchTagsInDuplicateReferences ? ReferenceCitationUtility.RefDifference(refs[i], refs[j]) : string.Empty; // spirit 36605
        //                        //switch (Spice3G.Forms.Miscellaneous.AskQuestion(String.Format("The following references seem to be identical:\r\r{2}{0}\r\r{3}{1}\r\rDelete it?", refs[i].refRange.Text, refs[j].refRange.Text, !String.IsNullOrEmpty(refs[i].refLabel) ? refs[i].refLabel + " " : String.Empty, !String.IsNullOrEmpty(refs[j].refLabel) ? refs[j].refLabel + " " : String.Empty)))
        //                        switch (Spice3G.Forms.Miscellaneous.AskQuestion(String.Format("The following references seem to be identical:\r\r{2}{0}\r\r{3}{1}\r\rDelete it?\r\r{4}", refs[i].refRange.Text, refs[j].refRange.Text, !String.IsNullOrEmpty(refs[i].refLabel) ? refs[i].refLabel + " " : String.Empty, !String.IsNullOrEmpty(refs[j].refLabel) ? refs[j].refLabel + " " : String.Empty, !String.IsNullOrEmpty(misMatchTagName) ? "Mismatch: " + misMatchTagName : String.Empty))) // spirit 36605
        //                        {
        //                            case Results.Yes:
        //                                hasDuplicate = true;
        //                                Word.Range range = refs[j].refRange;

        //                                if (isNumbered)
        //                                {
        //                                    string duplicateLabel = refs[j].label, originalLabel = refs[i].label;
        //                                    duplicateLabel = Regex.Replace(duplicateLabel, @"([\u002A\u2022]+)$", string.Empty);
        //                                    originalLabel = Regex.Replace(originalLabel, @"([\u002A\u2022]+)$", string.Empty);


        //                                    if (!(String.IsNullOrWhiteSpace(duplicateLabel) && !String.IsNullOrWhiteSpace(originalLabel)))
        //                                    {
        //                                        if (!referenceLabel.ContainsKey(duplicateLabel))
        //                                        { referenceLabel.Add(duplicateLabel, originalLabel); }
        //                                    }
        //                                }
        //                                else
        //                                {
        //                                    if (!referenceLabel.ContainsKey(refs[j].ID))
        //                                    { referenceLabel.Add(refs[j].ID, refs[i].ID); }
        //                                }
        //                                #region 36550 To insert query for the duplicate references
        //                                if (!string.IsNullOrWhiteSpace(sDeleteDupilcateReferenceQuery))
        //                                {
        //                                    query = sDeleteDupilcateReferenceQuery;
        //                                    Word.Range orginalRange = refs[i].refRange;
        //                                    Word.Range duplicateRange = refs[j].refRange;
        //                                    Word.Range refRange = orginalRange.Duplicate;
        //                                    string originalText = isNumbered ? refs[i].refLabel.TrimEnd('.') : this.NameDateFormatForDuplicateReference(orginalRange);
        //                                    string duplicateText = isNumbered ? refs[j].refLabel.TrimEnd('.') : this.NameDateFormatForDuplicateReference(duplicateRange);

        //                                    string multipleval = string.Empty;
        //                                    if (!SimilarQuery.ContainsKey(originalText))
        //                                    { SimilarQuery.Add(originalText, duplicateText); }
        //                                    else
        //                                    {
        //                                        SimilarQuery.TryGetValue(originalText, out multipleval);
        //                                        multipleval = duplicateText + ", " + multipleval;
        //                                        SimilarQuery[originalText] = multipleval;
        //                                        multipleval = multipleval.Remove(multipleval.LastIndexOf(','), 1).Insert(multipleval.LastIndexOf(','), " and");
        //                                    }
        //                                    if (!string.IsNullOrEmpty(multipleval))
        //                                    {
        //                                        query = query.Replace("{0} and {1}", (string.Format("{0}, {1}", originalText, multipleval)));
        //                                        query = string.Format(query, originalText, multipleval);
        //                                    }
        //                                    else
        //                                    {
        //                                        query = string.Format(query, originalText, duplicateText);
        //                                    }
        //                                    addquery = true;
        //                                }
        //                                #endregion



        //                                //duplicate.AppendLine();
        //                                //duplicate.AppendLine(String.Format("{0} {1}", refs[i].refLabel, refs[i].refRange.Text));
        //                                //duplicate.AppendLine(String.Format("{0} {1}", refs[j].refLabel, refs[j].refRange.Text));
        //                                //duplicate.AppendLine("# * # * #");

        //                                this._msg.AddParagraph(String.Format("{0} {1}", refs[i].refLabel, refs[i].refRange.Text));
        //                                this._msg.AddParagraph(String.Format("{0} {1}", refs[j].refLabel, refs[j].refRange.Text));
        //                                this._msg.AddParagraph("# * # * #");

        //                                int labelcount = 0;
        //                                if (bPartLabelSeqInDuplicateReferences)
        //                                {
        //                                    if (refs[j].isPartLabel)
        //                                    {
        //                                        Word.Range sRange = range.Paragraphs.First.Range.Duplicate;
        //                                        sRange.SetRange(Start: range.Paragraphs.First.Range.Start, End: range.Paragraphs.Last.Range.End);
        //                                        if (sRange != null) labelcount = sRange.ContentControls.OfType<Word.ContentControl>().Where(r => r.Tag == "label").Count();
        //                                    }
        //                                    if (refs[j].isPartLabel && labelcount > 2)
        //                                    {
        //                                        Word.ContentControl parent = range.ParentContentControl;
        //                                        if (parent != null && parent.Tag == "citation")
        //                                            parent.Delete();
        //                                    }
        //                                    else
        //                                    {
        //                                        range = range.Paragraphs.First.Range.Duplicate;
        //                                        try
        //                                        {
        //                                            foreach (Word.Bookmark bookmark in range.Bookmarks.OfType<Word.Bookmark>().Reverse())
        //                                            {
        //                                                bookmark.Delete();
        //                                            }
        //                                        }
        //                                        catch { }
        //                                    }
        //                                }
        //                                else
        //                                {
        //                                    if (refs[j].isPartLabel)
        //                                    {
        //                                        Word.ContentControl parent = range.ParentContentControl;
        //                                        if (parent != null && parent.Tag == "citation")
        //                                            parent.Delete();
        //                                    }
        //                                    else
        //                                    {
        //                                        range = range.Paragraphs.First.Range.Duplicate;
        //                                        try
        //                                        {
        //                                            foreach (Word.Bookmark bookmark in range.Bookmarks.OfType<Word.Bookmark>().Reverse())
        //                                            {
        //                                                bookmark.Delete();
        //                                            }
        //                                        }
        //                                        catch { }
        //                                    }
        //                                }
        //                                range.Text = String.Empty;

        //                                refs.RemoveAt(j);
        //                                count = refs.Count;
        //                                break;

        //                            case Results.Cancel: return;

        //                        }
        //                    }
        //                    #region spirit 31849 To insert duplicate reference as comment in document.
        //                    else if (!string.IsNullOrWhiteSpace(sDuplicateReferencesQuery))
        //                    {
        //                        switch (Spice3G.Forms.Miscellaneous.AskQuestion(String.Format("The following references seem to be identical:\r\r{2}{0}\r\r{3}{1}\r\r Do you want to insert as Query?", refs[i].refRange.Text, refs[j].refRange.Text, !String.IsNullOrEmpty(refs[i].refLabel) ? refs[i].refLabel + " " : String.Empty, !String.IsNullOrEmpty(refs[j].refLabel) ? refs[j].refLabel + " " : String.Empty)))
        //                        {
        //                            case Results.Yes:

        //                                if (isNumbered)
        //                                {
        //                                    string duplicateLabel = refs[j].label, originalLabel = refs[i].label;
        //                                    duplicateLabel = Regex.Replace(duplicateLabel, @"([\u002A\u2022]+)$", string.Empty);
        //                                    originalLabel = Regex.Replace(originalLabel, @"([\u002A\u2022]+)$", string.Empty);


        //                                    if (!(String.IsNullOrWhiteSpace(duplicateLabel) && !String.IsNullOrWhiteSpace(originalLabel)))
        //                                    {
        //                                        if (!referenceLabel.ContainsKey(duplicateLabel))
        //                                        { referenceLabel.Add(duplicateLabel, originalLabel); }
        //                                    }
        //                                }
        //                                else
        //                                {
        //                                    if (!referenceLabel.ContainsKey(refs[j].ID))
        //                                    { referenceLabel.Add(refs[j].ID, refs[i].ID); }
        //                                }
        //                                {
        //                                    Word.ContentControl control = this._doc.SelectContentControlsByTag("bibliography").OfType<Word.ContentControl>().FirstOrDefault();
        //                                    if (control == null) control = this._doc.SelectContentControlsByTag("further-reading").OfType<Word.ContentControl>().FirstOrDefault();//70225  
        //                                    if (control != null)
        //                                    {
        //                                        Word.Range orginalRange = refs[i].refRange;
        //                                        Word.Range duplicateRange = refs[j].refRange;
        //                                        Word.Range range = control.Range.Duplicate;

        //                                        string originalText = isNumbered ? refs[i].refLabel.TrimEnd('.') : this.NameDateFormatForDuplicateReference(orginalRange);
        //                                        string duplicateText = isNumbered ? refs[j].refLabel.TrimEnd('.') : this.NameDateFormatForDuplicateReference(duplicateRange);
        //                                        range.Collapse(Word.WdCollapseDirection.wdCollapseStart);
        //                                        range.Select();

        //                                        if (Regex.IsMatch(DuplicateRefQueryLoc, "EachReference"))
        //                                        {
        //                                            orginalRange.Collapse(Word.WdCollapseDirection.wdCollapseEnd);
        //                                            Word.Comment _cmt = orginalRange.Comments.Add(orginalRange.Duplicate, string.Format(sDuplicateReferencesQuery, originalText, duplicateText));
        //                                            if (this._NewWordingInStandardQuery) this.InsertFieldQueryID(orginalRange, _cmt, "SQ31849Q1"); //STAMS::472624

        //                                        }
        //                                        else
        //                                        {
        //                                            Word.Comment _cmt = range.Comments.Add(range.Duplicate, string.Format(sDuplicateReferencesQuery, originalText, duplicateText));
        //                                            if (this._NewWordingInStandardQuery) this.InsertFieldQueryID(range, _cmt, "SQ31849Q1"); //STAMS::472624

        //                                        }
        //                                    }
        //                                }

        //                                refs.RemoveAt(j);
        //                                count = refs.Count;
        //                                break;

        //                            case Results.Cancel:
        //                                return;
        //                        }
        //                    }
        //                    #endregion
        //                }
        //            }
        //            if (addquery && !string.IsNullOrEmpty(query))
        //            {
        //                Word.Range ccRange = refs[i].refRange.Duplicate;
        //                ccRange.Collapse(Word.WdCollapseDirection.wdCollapseStart);
        //                ccRange.Move(Word.WdUnits.wdCharacter, 1);
        //                Word.Comment cmt = ccRange.Comments.Add(ccRange.Duplicate, query);
        //                if (this._NewWordingInStandardQuery) this.InsertFieldQueryID(ccRange, cmt, "SQ31849Q2"); //STAMS::472624
        //            }
        //        }
        //        Spice3G.Utilities.Miscellaneous.SetDocVar(ref this._doc, Spice3G.Utilities.Mandatory._3G_Bib_Duplicate); //spirit 27963
        //    }
        //    catch (Exception err)
        //    {
        //        if (this._interact) { throw new Exception(String.Format("Duplicate Reference: {0}", err.Message)); }
        //        else
        //        {
        //            this._msg.AddWarning(String.Format("Error:Duplicate Reference: {0}", err.Message));
        //        }
        //    }
        //    finally
        //    {
        //        if (hasDuplicate)
        //        {
        //            Dictionary<string, string> updatedLabel = referenceLabel.ToDictionary(k => k.Key, k => k.Value);

        //            try
        //            {
        //                using (Spice3G.Forms.FormProgressSimple prog = new Spice3G.Forms.FormProgressSimple("Duplicate Reference..."))
        //                {
        //                    prog.Show();
        //                    Spice3G.Utilities.TrackChanges tc = new Spice3G.Utilities.TrackChanges(ref this._doc);
        //                    try
        //                    {
        //                        #region 51145
        //                        if (bAskQuestionForRenumber || bTrackOnForReferenceChanges)
        //                        {
        //                            tc.Track();
        //                            tc.Hide();
        //                        }
        //                        #endregion
        //                        //Dictionary<string, string> updatedLabel = referenceLabel.ToDictionary(k => k.Key, k => k.Value);
        //                        if (isNumbered) { UpdateReferenceLabel(referenceLabel, ref updatedLabel); }
        //                        UpdateTextCitation(updatedLabel, referenceLabel, space, hyphen, sup, isNumbered);
        //                    }

        //                    #region 51145
        //                    catch { }
        //                    finally
        //                    {
        //                        if (bAskQuestionForRenumber || bTrackOnForReferenceChanges)
        //                        {
        //                            tc.Show();
        //                            tc.Release();
        //                        }
        //                    }
        //                    #endregion
        //                }
        //            }
        //            catch { }

        //            if (this._interact) { Spice3G.Forms.Miscellaneous.ShowInformation("Duplicate check completed."); }
        //            else { this._msg.AddParagraph("Duplicate check completed."); }
        //            //File.WriteAllText(Path.Combine(this._doc.Path, "DuplicateReferences.txt"), duplicate.ToString(), Encoding.UTF8);
        //            this._msg.WriteLog(this._doc.FullName, "DuplicateReferences", Utilities.Log.LogType.HTML);

        //            #region Duplicate
        //            if (isNumbered)
        //            {
        //                this._msg.Reset();
        //                XElement Bibs = new XElement("duplicate", new XAttribute("bibscount", refsIds.Count));
        //                foreach (KeyValuePair<string, string> key in updatedLabel)
        //                {
        //                    Bibs.Add(new XElement("item", new XAttribute("oldnum", key.Key), new XAttribute("newnum", key.Value)));
        //                }
        //                this._msg.AddToRoot(Bibs);
        //                this._msg.WriteLogRefXml(this._doc.FullName, "Bibliography");

        //                #region 59360::Lakshmi
        //                if (updatedLabel.Count > 0)
        //                {
        //                    Spice3G.Utilities.Log logs = new Spice3G.Utilities.Log();
        //                    logs.AddHeading("REFERENCE RENUMBER");
        //                    logs.AddMessage("Please find below numbered reference Renumber Details:");
        //                    foreach (KeyValuePair<string, string> key in updatedLabel)
        //                    {
        //                        logs.AddParagraph(key.Key + "==>" + key.Value);
        //                    }
        //                    logs.WriteLog(this._doc.FullName, "ReferenceRenumber", Spice3G.Utilities.Log.LogType.HTML);
        //                }
        //                #endregion
        //            }
        //            #endregion
        //            bPromptNoDuplicate = true;
        //        }
        //        else if (bPromptNoDuplicate)
        //        {
        //            if (this._interact) { Spice3G.Forms.Miscellaneous.ShowInformation("No duplicate items found."); }
        //            else { this._msg.AddParagraph("No duplicate items found."); }
        //        }
        //    }
        //}




        //private List<Word.Paragraph> GetBibliography(string tag, Regex styleName, bool considerExternal = false)
        //{
        //    List<Word.Paragraph> bib = this.GetParagraphsInCC(tag, styleName, this.BibIdFormat).Select(s => s.Key).ToList();

        //    //foreach (Word.ContentControl control in this._doc.SelectContentControlsByTag("bibliography"))
        //    //{
        //    //    foreach (Word.Paragraph para in control.Range.Paragraphs)
        //    //    {
        //    //        bool isReference = false;
        //    //        Word.Style style = para.get_Style() as Word.Style;
        //    //        if (style != null)
        //    //        {
        //    //            if (styleName.IsMatch(style.NameLocal)) isReference = true;
        //    //        }
        //    //        if (!isReference)
        //    //        {
        //    //            foreach (Word.ContentControl cc in para.Range.ContentControls)
        //    //            {
        //    //                if (cc.Tag == "citation") { isReference = true; break; }
        //    //            }
        //    //        }
        //    //        if (!isReference) continue;
        //    //        bib.Add(para);
        //    //    }
        //    //}

        //    if (bib.Count == 0 && this._interact && !considerExternal) throw new Exception("Reference not available...");
        //    return bib;
        //}

        //public List<Word.ContentControl> GetBibliographyCitation(Regex citationType = null)
        //{
        //    List<Word.ContentControl> citations = new List<Word.ContentControl>();
        //    foreach (Word.Range range in this._doc.StoryRanges)
        //    {
        //        foreach (Word.ContentControl cc in range.ContentControls.OfType<Word.ContentControl>().Where(t => t.Tag == "link-bib"))
        //        {
        //            if (this.Interact) // updated based on the spirit request 48591 by Praveen.G
        //            {
        //                Word.Range Prange = cc.Range.Duplicate;
        //                if (string.IsNullOrEmpty(Prange.Text) || (Regex.IsMatch(Prange.Text, @"[\s\.,;:]+$") && !Regex.IsMatch(Prange.Text, @"(n\.d\.)$"))) //spirit 50738  && !Regex.IsMatch(Prange.Text, @"(n\.d\.)$") added
        //                {
        //                    //if (this._pathInfo.Client == "LWW" && Prange.Revisions.Count > 0)//394385 
        //                    //{

        //                    //}
        //                    //else
        //                    //{
        //                    Prange.Select();
        //                    Prange.Application.ActiveWindow.ScrollIntoView(Prange);
        //                    throw new Exception("Please check puncuation/space in cross-linking.");
        //                    //}
        //                }
        //            }
        //            if (citationType != null) { if (citationType.IsMatch(cc.Title)) citations.Add(cc); }
        //            else citations.Add(cc);
        //        }
        //    }
        //    //if (citations.Count == 0 && this._interact) throw new Exception("Citations not available...");

        //    if (citations.Count == 0 && this._interact && !isExternRefrence)
        //    {
        //        if (Spice3G.Forms.Miscellaneous.AskQuestion("Citations not available want to proceed") == Results.Yes) return citations;
        //        else throw new Exception("Citations not available...");
        //    }
        //    return citations;
        //}



        //private string GetLabelFormat()
        //{
        //    if (this._refernces.Count > 0)
        //    {
        //        foreach (Word.ContentControl control in this._refernces.OfType<Word.Paragraph>().FirstOrDefault().Range.ContentControls)
        //        {
        //            if (control.Tag == "label")
        //            {
        //                //Word.ContentControl parent = control.ParentContentControl;

        //                //if (parent != null && parent.Tag == "citation") continue;

        //                Word.Range lRange = control.Range.Duplicate;
        //                if (!String.IsNullOrEmpty(lRange.Text))
        //                {
        //                    if (Regex.IsMatch(lRange.Text, @"^(\s*\[[^\[\]]+\]\s*)$"))
        //                    { this._labelFormat = "[*]"; }
        //                    else if (Regex.IsMatch(lRange.Text, @"^(\s*\([^\(\)]+\)\s*)$"))
        //                    { this._labelFormat = "(*)"; }
        //                    else if (Regex.IsMatch(lRange.Text, @"^(\s*\{[^\{\}]+\}\s*)$"))
        //                    { this._labelFormat = "{*}"; }
        //                    else if (Regex.IsMatch(lRange.Text, @"^(\s*\d+\.\s*)$"))
        //                    { this._labelFormat = "*."; }
        //                    if (!string.IsNullOrWhiteSpace(this._labelFormat)) return this._labelFormat;
        //                }
        //            }
        //        }
        //    }
        //    return this._labelFormat;
        //}

        public bool CheckIsNumberedCitation()
        {
            //foreach (Word.Range range in this._doc.StoryRanges)
            //{
            //    if (range.ContentControls.OfType<Word.ContentControl>().Where(t => t.Tag == "link-bib" && t.Title == "BibliographyNameDate").ToList().Count > 0)
            //    { throw new Exception("Bibliography is in 'Name and Date' format."); }
            //}

            if (!this.IsNumberedCitation()) throw new Exception("Bibliography is in 'Name and Date' format.");
            return true;
        }

        public bool CheckIsNameAndDateCitation()
        {
            //foreach (Word.Range range in this._doc.StoryRanges)
            //{
            //    if (range.ContentControls.OfType<Word.ContentControl>().Where(t => t.Tag == "link-bib" && t.Title == "BibliographyNumbered").ToList().Count > 0)
            //    { throw new Exception("Bibliography is in 'Numbered' format."); }
            //}

            if (this.IsNumberedCitation()) throw new Exception("Bibliography is in 'Numbered' format.");
            return true;
        }

        public bool IsNumberedCitation()
        {
            //List<Word.ContentControl> linkTags = this._doc.SelectContentControlsByTag("link-bib").OfType<Word.ContentControl>().ToList();
            //if (this._secwiseLink)
            //{
            //    Word.ContentControl control = Spice3G.Utilities.ContentControles.CheckCc(this._secRange, "link-bib");
            //    if (control != null)
            //    { linkTags.Clear(); linkTags.Add(control); }
            //    else { linkTags.Clear(); }
            //}
            //List<Word.ContentControl> bibliographyTags = this._doc.SelectContentControlsByTag("bibliography").OfType<Word.ContentControl>().ToList();
            //if (this._secwiseLink)
            //{
            //    Word.ContentControl control = Spice3G.Utilities.ContentControles.CheckCc(this._secRange, "bibliography");
            //    if (control != null)
            //    { bibliographyTags.Clear(); bibliographyTags.Add(control); }
            //}

            //foreach (Word.ContentControl link in linkTags)
            //{
            //    if (Regex.IsMatch(link.Title, @"^(BibliographyNumbered|ExternalNumberedCitation)$"))
            //        return true;
            //    else if (Regex.IsMatch(link.Title, @"^(BibliographyNameDate)$"))
            //        return false;
            //}

            //foreach (Word.ContentControl bibliography in bibliographyTags)
            //{
            //    int round = 0;
            //    foreach (Word.Paragraph paragraph in bibliography.Range.Paragraphs)
            //    {
            //        List<string> names = paragraph.Range.ContentControls.OfType<Word.ContentControl>().Select(c => c.Tag).ToList();
            //        bool bcheckLabel = paragraph.Range.ContentControls.OfType<Word.ContentControl>().Where(c => c.Tag == "label" && (c.Range.Text == "*")).FirstOrDefault() != null;//204285 :: Spirit 50649
            //        if (names.Contains("citation"))
            //        {
            //            if (names.Contains("label") && !bcheckLabel) return true;
            //            if (round++ > 5) return false;
            //        }
            //    }
            //}

            return false;
        }

        public bool CheckIsNumberedCitationHeadTail(XDocument xdoc, XmlNamespaceManager _nsm)
        {
            bool isNumber = true;
            XElement E1 = xdoc.XPathSelectElement("//wl:bibliography[@style", _nsm);
            if (E1 != null)
            {
                XAttribute style = E1.Attribute("style");
                if (style != null)
                {
                    if (style.Value == "nameDate") { isNumber = false; }
                    else if (style.Value == "numbered") { isNumber = true; }
                }
            }
            if (!isNumber) throw new Exception("Bibliography is in 'Name and Date' format.");
            return true;
        }

        public bool CheckIsNameAndDateCitationHeadTail(XDocument xdoc, XmlNamespaceManager _nsm)
        {
            bool isNumber = true;
            XElement E1 = xdoc.XPathSelectElement("//wl:bibliography[@style]", _nsm);
            if (E1 != null)
            {
                XAttribute style = E1.Attribute("style");
                if (style != null)
                {
                    if (style.Value == "nameDate") { isNumber = false; }
                    else if (style.Value == "numbered") { isNumber = true; }
                }
            }
            if (isNumber) throw new Exception("Bibliography is in 'Numbered' format.");
            return true;
        }

        public bool CheckNumberRefSequence()  //STAMS::400249
        {
            bool bCheckNumberRefSequence = false;
            //string sCheckNumberRefSequence = this._pathInfo.ClientPreferences.GetValue("CheckNumberRefSequenceBG", bCheckNumberRefSequence.ToString());
            //bool.TryParse(sCheckNumberRefSequence, out bCheckNumberRefSequence);
            if (this.IsNumberedCitation() && bCheckNumberRefSequence)
            {
                //var labelNum = this._doc.ContentControls.Cast<Word.ContentControl>().Where(x => x.Tag == "label" && x.Title == "label" && x.ParentContentControl != null && x.ParentContentControl.Tag == "bibliography").Select(x => x.Range.Text.Replace(".", "").Replace("[", "").Replace("]", "").Replace("(", "").Replace(")", "")).Select(int.Parse).ToList();

                //if (labelNum.Count > 0)
                //{
                //    if (CheckMissinglabelInRefList(labelNum) || CheckRepetedlabelInRefList(labelNum)) return true;
                //}
            }
            return false;
        }

        public bool CheckRepetedlabelInRefList(List<int> listRefLabel)
        {
            int[] listLabel = new int[] { };
            listLabel = listRefLabel.Select(x => Convert.ToInt32(x)).ToArray();
            var duplicates = listLabel.GroupBy(x => x)
              .Where(g => g.Count() > 1)
              .Select(y => y.Key)
              .ToList();
            if (duplicates.Count() != 0)
                return true;
            return false;
        }

        public bool CheckMissinglabelInRefList(List<int> listRefLabel)
        {
            var listLabel = listRefLabel.Select(x => Convert.ToInt32(x)).ToArray();
            var mref = Enumerable.Range(listLabel.First(), listLabel.Last()).Except(listRefLabel).OrderBy(x => x).ToList();
            if (mref.Count() != 0)
                return true;
            return false;
        }

        public string GetReferenceStyle()
        {
            string style = "H";
            int iref = 1;
            //foreach (Word.ContentControl control in this._doc.SelectContentControlsByTag("bibliography"))
            //{
            //    style = control.Title;
            //    if (iref == 1) { break; }
            //}
            return style;
        }

        private void UpdateReferenceLabel(Dictionary<string, string> label, ref Dictionary<string, string> updatedLabel, bool updateLabel = false)
        {
            int c = 0;

            #region 51145
            bool bCan = true;
            bool bAskQuestionForRenumber = false;
            //string sAskQuestionForRenumber = this._pathInfo.ClientPreferences.GetValue("AskQuestionForRenumberCitation", bAskQuestionForRenumber.ToString());
            //bool.TryParse(sAskQuestionForRenumber, out bAskQuestionForRenumber);
            #endregion

            #region 64657
            bool bTrackOnForReferenceChanges = false;
            //string sTrackOnForReferenceChanges = this._pathInfo.ClientPreferences.GetValue("TrackOnForReferenceChanges", bTrackOnForReferenceChanges.ToString());
            //bool.TryParse(sTrackOnForReferenceChanges, out bTrackOnForReferenceChanges);
            #endregion

            //foreach (Word.Paragraph para in this.GetBibliography("bibliography", new Regex("bib", RegexOptions.IgnoreCase)))
            //{
            //    if (!String.IsNullOrEmpty(para.Range.Text) && Regex.IsMatch(para.Range.Text, @"^[\s]+$")) continue;
            //    string newLabel = String.Format("{0}", ++c), oldLabel = String.Empty;
            //    int part = 0;
            //    int count = para.Range.ContentControls.OfType<Word.ContentControl>().Where(r => r.Tag == "citation").Count();
            //    bool notPartLabel = false; //spirit 38853
            //    foreach (Word.ContentControl cc in para.Range.ContentControls)
            //    {
            //        if (cc.Tag == "label")
            //        {
            //            string lText = WordtoXmlconversion.LinkableObject.CleanNumber(cc.Range.Text);
            //            string oText = lText;

            //            //#region Duplicate
            //            //if (cc.ParentContentControl != null && cc.ParentContentControl.Tag != "citation")
            //            //{
            //            //    foreach (Word.Bookmark bkm in cc.Range.Paragraphs.First.Range.Bookmarks)
            //            //    {
            //            //        if (Regex.IsMatch(bkm.Name, @"^([B]\d+)$"))
            //            //        {
            //            //            refsIds.Add(lText, new Dictionary<string, string>() { { cc.ID, bkm.Name } });
            //            //        }
            //            //    }
            //            //}
            //            //#endregion

            //            #region spirit 56866
            //            string sOpen = string.Empty, sClose = string.Empty;
            //            if (Regex.IsMatch(cc.Range.Text, @"^(\[.+\])$"))
            //            {
            //                sOpen = "[";
            //                sClose = "]";
            //            }
            //            else if (Regex.IsMatch(cc.Range.Text, @"^(\(.+\))$"))
            //            {
            //                sOpen = "(";
            //                sClose = ")";
            //            }
            //            #endregion

            //            Match match = Regex.Match(lText, @"([A-Z\u002A\u2022]+)$");
            //            lText = Regex.Replace(lText, @"([A-Z\u002A\u2022]+)$", string.Empty);
            //            string  parent = cc.ParentContentControl;
            //            if (parent != null && parent == "citation" && count > 1)
            //            {
            //                int p = ++part;
            //                string part_Label = newLabel + _partLabel[p];
            //                lText = oldLabel + lText;
            //                lText = lText.Trim();
            //                if (lText != part_Label && !updatedLabel.ContainsKey(lText))
            //                {
            //                    updatedLabel.Add(lText, part_Label);
            //                    if (oText != _partLabel[p])
            //                    //    #region 51145
            //                    //    if (bAskQuestionForRenumber && this._interact && bCan)
            //                    //    {
            //                    //        bCan = false;
            //                    //        if (this.AskQuestion4Renumber()) return;
            //                    //    }
            //                    //#endregion

            //                    #region spirit 56866
            //                    //cc.Range.Text = _partLabel[p];
            //                    if (!string.IsNullOrWhiteSpace(sOpen) && !string.IsNullOrWhiteSpace(sClose) && (sOpen + _partLabel[p] + sClose == cc.Range.Text))
            //                    { }
            //                    else
            //                    {
            //                        cc.Range.Text = _partLabel[p];
            //                    }
            //                    #endregion
            //                }

            //                if (label != null)
            //                {
            //                    foreach (KeyValuePair<string, string> k in label.Where(k => k.Value == lText))
            //                    {
            //                        if (updatedLabel.ContainsKey(k.Value))
            //                        { updatedLabel[k.Key] = updatedLabel[k.Value]; label.Remove(k.Value); }
            //                    }
            //                }
            //            }
            //            else
            //            {
            //                oldLabel = lText;
            //                if (this._secwiseLink) { bAskQuestionForRenumber = false; } //161696
            //                if (!String.IsNullOrEmpty(lText) && Regex.IsMatch(lText, @"^(\d+)[A-Z\u002A\u2022]*$") && !notPartLabel) //spirit 38853 !notpartlabel added
            //                {
            //                    notPartLabel = true; //spirit 38853
            //                    if (updateLabel)
            //                    {
            //                        string str = string.Empty;
            //                        if (label.Count > 0 && label.TryGetValue(lText, out str))
            //                        {
            //                            //#region 51145
            //                            //if (bAskQuestionForRenumber && this._interact && bCan)
            //                            //{
            //                            //    bCan = false;
            //                            //    if (this.AskQuestion4Renumber()) return;
            //                            //}
            //                            //#endregion
            //                            cc.Range.Text = this._labelFormat.Replace("*", !string.IsNullOrWhiteSpace(str) ? str : newLabel + (match.Success ? match.Value : string.Empty));
            //                        }
            //                    }
            //                    else
            //                    {
            //                        if (!updatedLabel.ContainsKey(lText) && newLabel != lText)
            //                        {
            //                            updatedLabel.Add(lText, newLabel);
            //                        }
            //                        //cc.Range.Text = newLabel;                                

            //                        #region 51145
            //                        string nLabel = this._labelFormat.Replace("*", newLabel + (match.Success ? match.Value : string.Empty));
            //                        if (cc.Range.Text != nLabel)
            //                        {
            //                            //if (bAskQuestionForRenumber && this._interact && bCan)
            //                            //{
            //                            //    bCan = false;
            //                            //    if (this.AskQuestion4Renumber()) return;
            //                            //}
            //                            cc.Range.Text = nLabel;
            //                        }
            //                        #endregion

            //                        //if (label != null)
            //                        //{
            //                        //    foreach (KeyValuePair<string, string> k in label.Where(k => k.Value == lText))
            //                        //    {
            //                        //        if (updatedLabel.ContainsKey(k.Value))
            //                        //        { updatedLabel[k.Key] = updatedLabel[k.Value]; label.Remove(k.Value); }
            //                        //    }
            //                        //}
            //                    }
            //                }
            //            }
            //        }
            //    }
            //}
            //if (label != null)
            //{
            //    foreach (string refLabel in updatedLabel.Keys.ToList())
            //    {
            //        foreach (KeyValuePair<string, string> k in label.Where(k => k.Value == refLabel).ToList())
            //        {
            //            if (updatedLabel.ContainsKey(k.Key))
            //            { updatedLabel[k.Key] = updatedLabel[k.Value]; }
            //        }
            //    }
            //    label.Clear();
            //}
        }


        public List<string> GetCitationRange(string trimRange, Dictionary<string, string> citationSpecial = null)
        {
            string citationText = String.Empty, prefix = String.Empty;

            foreach (string text in trimRange.Split(new string[] { ", ", "," }, StringSplitOptions.RemoveEmptyEntries))
            {
                string temp = String.Empty;
                Match match = Regex.Match(text, @"^((\d+[A-Z\u002A\u2022]*(?:[\(]?(?:[p]{1,2}|[sS]ee[\s]*[Cc]hapters?)[\. ]+\d+(?:[\u2013]\d+)?[\)]?)?)[\-\u2013](\d+[A-Z\u002A\u2022]*(?:[\(]?(?:[p]{1,2}|[sS]ee[\s]*[Cc]hapters?)[\. ]+\d+(?:[\u2013]\d+)?[\)]?)?))$");
                if (match.Success)
                {
                    string fValue = Regex.Replace(Regex.Replace(match.Groups[2].Value, @"[\s]*([\(]?(?:[p]{1,2}|[sS]ee[\s]*[Cc]hapters?)[\. ]+\d+([\u2013]\d+)?[\)]?)$", string.Empty), @"([A-Z\u002A\u2022]+)$", string.Empty);
                    string lValue = Regex.Replace(Regex.Replace(match.Groups[3].Value, @"[\s]*([\(]?(?:[p]{1,2}|[sS]ee[\s]*[Cc]hapters?)[\. ]+\d+([\u2013]\d+)?[\)]?)$", string.Empty), @"([A-Z\u002A\u2022]+)$", string.Empty);
                    Match M1 = Regex.Match(match.Groups[2].Value, @"([A-Z\u002A\u2022]+)$");

                    int min = int.Parse(fValue), max = int.Parse(lValue);
                    //string temp = String.Empty;
                    for (int i = min; i <= max; i++)
                    {
                        temp += String.Format(" {0}{1}", i, (M1.Success ? M1.Value : string.Empty));
                    }
                    citationText += String.Format(" {0}", temp);
                }
                else
                {
                    match = Regex.Match(text, @"^(\d+)([a-z]+)[A-Z\u002A\u2022]*[\-\u2013](\d*)([a-z]+)[A-Z\u002A\u2022]*$");
                    if (match.Success)
                    {
                        string prefixNo = match.Groups[1].Value, startValue = match.Groups[2].Value, endValue = match.Groups[4].Value;
                        int min = _partLabel.Where(k => k.Value == startValue).Select(k => k.Key).FirstOrDefault();
                        int max = _partLabel.Where(k => k.Value == endValue).Select(k => k.Key).FirstOrDefault();

                        Match M1 = Regex.Match(match.Value, @"([A-Z\u002A\u2022]+)");
                        //string temp = String.Empty;
                        for (int i = min; i <= max; i++)
                        {
                            temp += String.Format(" {0}{1}{2}", prefixNo, _partLabel[i], (M1.Success ? M1.Value : string.Empty));
                        }
                        citationText += String.Format(" {0}", temp);
                    }
                    else
                    {
                        temp = Regex.Replace(text, @"[\s]*([\(]?(?:[p]{1,2}|[sS]ee[\s]*[Cc]hapters?)[\. ]+\d+([\u2013]\d+)?[\)]?)$", string.Empty);
                        temp = Regex.IsMatch(text, @"^(IEEE)") ? temp : Regex.Replace(temp, @"[A-Z\u002A\u2022]+$", string.Empty); //Redmine::90062

                        match = Regex.Match(temp, @"^(\d+)[a-z]+$");
                        if (match.Success)
                        {
                            prefix = match.Groups[1].Value;
                        }
                        citationText += String.Format(" {0}", Regex.IsMatch(text, @"^([a-z]+)$") ? prefix + temp : temp);
                    }
                }

                if (citationSpecial != null)
                {
                    Match M1 = Regex.Match(trimRange, @"^(\d+)([A-Z\u002A\u2022]*[,\s]*[\(]?(?:[p]{1,2}|[sS]ee[\s]*[Cc]hapters?)[\. ]+\d+([\u2013]\d+)?[\)]?)$");//PG0431::Selva - 74598 update from "text" to "trimRange.Text" and regex patter of this methods as well.
                    if (!M1.Success)
                    {
                        M1 = Regex.Match(trimRange, @"^(\d+[a-z]*)([A-Z\u002A\u2022]+)$");
                    }

                    if (M1.Success)
                    {
                        if (!citationSpecial.ContainsKey(M1.Groups[1].Value))
                        {
                            citationSpecial.Add(M1.Groups[1].Value, M1.Groups[2].Value.Trim());
                        }
                    }
                }
            }

            if (string.Compare(citationText.Trim(), trimRange) == 0) return new List<string>() { trimRange }; //39499

            return citationText.Split(new char[] { ' ' }, StringSplitOptions.RemoveEmptyEntries).ToList();
        }

        //private void UpdateTextCitation(Dictionary<string, string> label, Dictionary<string, string> duplicateLabel, bool space, bool hyphen, bool sup, bool isNumbered = true, List<string> citation = null)
        //{
        //    string newLabel = string.Empty;
        //    if (isNumbered)
        //    {
        //        foreach (Word.ContentControl cnt in this._citations)
        //        {
        //            if (!string.IsNullOrWhiteSpace(cnt.Range.Text))
        //            {
        //                Word.Range trimRange = this.TrimRange(cnt.Range.Duplicate);
        //                Dictionary<string, string> CitationPage = new Dictionary<string, string>();
        //                List<string> CitationNo = GetCitationRange(trimRange.Duplicate, CitationPage);
        //                // To check the part reference if reference is 20b=>19 duplicate change text citation [20]=>[19,20]
        //                if (duplicateLabel != null)
        //                {
        //                    foreach (KeyValuePair<string, string> cit in duplicateLabel)
        //                    {
        //                        if (Regex.IsMatch(cit.Key, @"^(\d+[a-z][A-Z\u002A\u2022]*[\s]*([\(]?[p]{1,2}[\. ]\d+([\u2013]\d+)?[\)]?)?)$") && Regex.IsMatch(cit.Value, @"^(\d+)$"))
        //                        {
        //                            string temp = Regex.Replace(cit.Key, "[\u002A\u2022]+$", String.Empty);
        //                            if (CitationNo.Contains(temp))
        //                            {
        //                                CitationNo.Add(cit.Value);
        //                            }
        //                        }
        //                    }
        //                }

        //                for (int i = 0; i < CitationNo.Count(); i++)
        //                {
        //                    string S1 = Regex.Replace(CitationNo[i], @"[\u002A\u2022]+$", string.Empty);
        //                    if (label.TryGetValue(S1, out newLabel))
        //                    {
        //                        CitationNo[i] = newLabel;
        //                    }
        //                    //else
        //                    //{
        //                    //    Match match = Regex.Match(CitationNo[i], @"[\u002A\u2022]+$");
        //                    //    if (match.Success)
        //                    //    {
        //                    //        if (label.TryGetValue(CitationNo[i].Replace(match.Value, string.Empty), out newLabel))
        //                    //        {
        //                    //            CitationNo[i] = newLabel + match.Value;
        //                    //        }
        //                    //    }
        //                    //}
        //                }

        //                bool isPart = false;
        //                Dictionary<string, List<string>> citationList = new Dictionary<string, List<string>>();
        //                foreach (string str in CitationNo)
        //                {
        //                    string key = str;
        //                    string value = string.Empty;
        //                    Match M1 = Regex.Match(str, @"^(\d+)([a-z]+)$");
        //                    if (M1.Success)
        //                    {
        //                        isPart = true;
        //                        key = M1.Groups[1].Value;
        //                        value = M1.Groups[2].Value;
        //                    }

        //                    if (!citationList.ContainsKey(key))
        //                    {
        //                        citationList.Add(key, string.IsNullOrEmpty(value) ? new List<string> { } : new List<string> { value });
        //                    }
        //                    else if (!string.IsNullOrEmpty(value))
        //                    {
        //                        citationList[key].Add(value);
        //                    }
        //                }

        //                if (isPart)
        //                {
        //                    citationList = citationList.OrderBy(s => s.Key.PadLeft(5, '0')).ToDictionary(k => k.Key, k => k.Value);

        //                    CitationNo.Clear();
        //                    foreach (KeyValuePair<string, List<string>> pair in citationList)
        //                    {
        //                        Dictionary<int, string> partNo = new Dictionary<int, string>();
        //                        if (pair.Value.Count > 0)
        //                        {
        //                            List<string> kValues = pair.Value;
        //                            foreach (string str in kValues)
        //                            {
        //                                if (!partNo.ContainsValue(str))
        //                                {
        //                                    partNo.Add(Spice3G.Utilities.Numbering.AlphabetCharacterToNumber(str), str);
        //                                }
        //                            }
        //                        }

        //                        CitationNo.Add(string.Concat(pair.Key, Spice3G.Utilities.Ranges.GetSequenceWithRange(partNo, partNo.Keys.ToList())));

        //                    }
        //                }
        //                else
        //                {
        //                    if (!CitationNo.Any(x => x.Contains("p."))) //65569
        //                        CitationNo = CitationNo.OrderBy(s => s.PadLeft(5, '0')).Distinct().ToList();
        //                }

        //                if (CitationPage.Count > 0)
        //                {
        //                    for (int i = 0; i < CitationNo.Count(); i++)
        //                    {
        //                        string page = string.Empty;
        //                        //33199                                
        //                        foreach (KeyValuePair<string, string> pair in CitationPage)
        //                        {
        //                            if (label.TryGetValue(pair.Key, out newLabel))
        //                            {
        //                                if (newLabel == CitationNo[i])
        //                                {
        //                                    if (CitationPage.TryGetValue(pair.Key, out page))
        //                                    {
        //                                        CitationNo[i] = CitationNo[i] + (Regex.IsMatch(page, @"[a-z]*[A-Z\u002A\u2022]+$") ? page : " " + page);
        //                                    }
        //                                    break;
        //                                }
        //                            }
        //                        }

        //                        if (string.IsNullOrEmpty(page))
        //                        {
        //                            if (CitationPage.TryGetValue(CitationNo[i], out page))
        //                            {
        //                                CitationNo[i] = CitationNo[i] + (Regex.IsMatch(page, @"[a-z]*[A-Z\u002A\u2022]+$") ? page : " " + page);
        //                            }
        //                        }
        //                    }
        //                }
        //                UpdateCitationText(trimRange.Duplicate, CitationNo, space, hyphen, sup, citation);
        //            }
        //        }
        //    }
        //    else
        //    {
        //        if (this._citations != null)
        //        {
        //            foreach (Word.ContentControl cnt in this._citations)
        //            {
        //                UpdateCitationLink(cnt.Range.Duplicate, duplicateLabel, label);
        //            }
        //        }
        //    }
        //}

        //private void UpdateCitationLink(Word.Range range, Dictionary<string, string> UpdateLinks, Dictionary<string, string> DeletedRefId)
        //{
        //    bool bClientJsonXML = false; //STAMS::459907
        //    string sClientJsonXML = this._pathInfo.ClientPreferences.GetValue("ClientJsonXML");
        //    bool.TryParse(sClientJsonXML, out bClientJsonXML);

        //    foreach (Word.Hyperlink hyperlink in range.Hyperlinks)
        //    {
        //        Word.Range hypRange = hyperlink.Range.Duplicate;
        //        string link = hyperlink.Name, newLink = String.Empty;
        //        if (UpdateLinks.TryGetValue(link, out newLink))
        //        {
        //            Word.Hyperlink hyperLink = this._doc.Hyperlinks.Add(hypRange, SubAddress: newLink);
        //            hyperLink.Range.Underline = Word.WdUnderline.wdUnderlineNone;
        //        }
        //        else if (bClientJsonXML)
        //        {
        //            string _delID = String.Empty;
        //            if (DeletedRefId.TryGetValue(link, out _delID) && (UpdateLinks.TryGetValue(_delID, out newLink)))
        //            {
        //                Word.Hyperlink hyperLink = this._doc.Hyperlinks.Add(hypRange, SubAddress: newLink);
        //                hyperLink.Range.Underline = Word.WdUnderline.wdUnderlineNone;
        //            }
        //        }
        //    }
        //}

        private void UpdateCitationText(string range, List<string> citationNo, bool space, bool hyphen, bool sup, List<string> citation = null)
        {
            int count = citationNo.Count() - 1, increment = 0;
            if (citationNo.Count == 0) return;//#54252
            string citationText = citationNo[0];
            while (count > increment)
            {
                if (Regex.IsMatch(citationNo[increment], @"^\d+$"))
                {
                    int sn = int.Parse(citationNo[increment]), temp = increment + 1;
                    while (temp <= count)
                    {
                        if (!Regex.IsMatch(citationNo[temp], @"^\d+$")) { temp--; break; }
                        int en = int.Parse(citationNo[temp]);
                        if (sn - increment != en - temp) { temp--; break; }
                        temp++;
                    }
                    if (temp > count) temp = count;
                    if (temp - increment < 2) { increment++; citationText += "," + citationNo[increment]; }
                    else { increment = temp; citationText += "\u2013" + citationNo[increment]; }
                }
                else
                {
                    increment++;
                    citationText += "," + citationNo[increment];
                }
            }
            if (space) citationText = citationText.Replace(",", ", ");
            if (hyphen) citationText = citationText.Replace("\u2013", "-");

            if (citation != null)
            {
                if (range.Replace(" ", string.Empty) != citationText.Replace(" ", string.Empty))
                {
                    //citation.Add(string.Format("{0} => {1}",range, citationText));
                }
            }
            if (range != citationText)
            {
                range = citationText;
            }


            //private string RemovePunctuation(string str)
            //{
            //    str = Regex.Replace(str, @"^(.+?)\.$", "$1");
            //    str = Regex.Replace(str, @"^\[(.+?)\]$", "$1");
            //    str = Regex.Replace(str, @"^\((.+?)\)$", "$1");
            //    return str;
            //}

            //public Word.Range TrimRange(Word.Range range)
            //{
            //    do
            //    {
            //        if (!String.IsNullOrEmpty(range.Characters.First.Text) && Regex.IsMatch(range.Characters.First.Text, @"^[\s\(\[\u2329]"))
            //        { range.Start++; }
            //        else break;
            //    } while (true);
            //    do
            //    {
            //        if (!String.IsNullOrEmpty(range.Characters.Last.Text) && Regex.IsMatch(range.Characters.Last.Text, @"^[\s\)\]\u232A]"))
            //        { range.End--; }
            //        else break;
            //    } while (true);
            //    return range;
            //}





            //private void SortBibliography(List<string> order, Spice3G.Forms.FormProgressSimple prog, bool updateLabelCitation = true)
            //{
            //    try
            //    {
            //        this._doc.Application.Options.SmartCutPaste = false;
            //        this._doc.Application.Options.PasteSmartCutPaste = false;
            //        bool bRequiredOutOfSequenceCommentsAfterRenumbered = false;
            //        string sRequiredOutOfSequenceCommentsAfterRenumbered = this._pathInfo.ClientPreferences.GetValue("RequiredOutOfSequenceCommentsAfterRenumbered");
            //        bool.TryParse(sRequiredOutOfSequenceCommentsAfterRenumbered, out bRequiredOutOfSequenceCommentsAfterRenumbered);
            //        //Word.Style style = null;
            //        if (this._refernces == null || this._refernces.Count == 0) return;
            //        Word.Range referenceRange = this._refernces.FirstOrDefault().Range.Duplicate;

            //        if (referenceRange == null) return;

            //        Word.ContentControl reference = referenceRange.ContentControls.OfType<Word.ContentControl>().Where(s => Regex.IsMatch(s.Tag, @"^(citation|bibliography-note)$")).FirstOrDefault();

            //        foreach (string citation in order)
            //        {
            //            prog.Increment("Citation Sorting (" + order.IndexOf(citation).ToString() + "/" + order.Count().ToString() + ")");
            //            if (reference == null) return;
            //            Word.Range rRange = reference.Range.Paragraphs.First.Range.Duplicate;

            //            while (reference != null && rRange != null && rRange.Characters.First.ParentContentControl != null && Regex.IsMatch(rRange.Characters.First.ParentContentControl.Tag, "^(bibliography|further-reading)$"))
            //            {
            //                bool isReference = false;
            //                //style = rRange.get_Style(); //commented for 33488
            //                //if (style != null && style.NameLocal == "bib")
            //                //{ isReference = true; }
            //                //if (!isReference)
            //                //{
            //                if (rRange.ContentControls.Cast<Word.ContentControl>().Where(M => M.Tag == "citation").FirstOrDefault() != null) isReference = true;
            //                //foreach (Word.ContentControl control in rRange.ContentControls)
            //                //{
            //                //    if (control.Tag == "citation")
            //                //    {
            //                //        isReference = true;
            //                //        break;
            //                //    }
            //                //}
            //                //}

            //                if (!isReference)
            //                {
            //                    rRange.Move(Word.WdUnits.wdParagraph);
            //                    rRange.End = rRange.Paragraphs.Last.Range.End;
            //                }
            //                else
            //                {
            //                    bool ordered = false;
            //                    //Word.ContentControl nextReferenceRange = rRange.ContentControls.OfType<Word.ContentControl>().Where(s => s.Tag == "label").FirstOrDefault();
            //                    //if (nextReferenceRange == null) break;

            //                    string bookmarkName = String.Empty;

            //                    Word.Bookmark bBMark = rRange.Bookmarks.Cast<Word.Bookmark>().Where(m => Regex.IsMatch(m.Name, @"^(B\d+)$")).Select(m => m).FirstOrDefault();
            //                    if (bBMark != null) bookmarkName = bBMark.Name;

            //                    //foreach (Word.Bookmark bookmark in rRange.Bookmarks)
            //                    //{
            //                    //    if (Regex.IsMatch(bookmark.Name, @"^(B\d+)$"))
            //                    //    {
            //                    //        bookmarkName = bookmark.Name;
            //                    //        break;
            //                    //    }
            //                    //}
            //                    if (bookmarkName == citation)
            //                    {
            //                        referenceRange = reference.Range.Paragraphs.First.Range.Duplicate;
            //                        if (rRange.IsEqual(referenceRange))
            //                        {
            //                            ordered = true;
            //                            //do
            //                            //{
            //                            //    referenceRange.Move(Word.WdUnits.wdParagraph);
            //                            //    referenceRange = referenceRange.Paragraphs.First.Range.Duplicate;
            //                            //    reference = referenceRange.ContentControls.OfType<Word.ContentControl>().Where(s => s.Tag == "citation").FirstOrDefault();

            //                            //    if (reference == null) break;
            //                            //    referenceRange = reference.Range.Paragraphs.First.Range.Duplicate;

            //                            //    if (referenceRange.Characters.First.ParentContentControl == null) break;
            //                            //    if (referenceRange.Characters.First.ParentContentControl.Tag != "bibliography") break;
            //                            //    if (referenceRange.End == this._doc.Paragraphs.Last.Range.End) break;
            //                            //    style = referenceRange.get_Style();
            //                            //    if (style == null) continue;
            //                            //}
            //                            do
            //                            {
            //                                referenceRange.Move(Word.WdUnits.wdParagraph);
            //                                referenceRange = referenceRange.Paragraphs.First.Range.Duplicate;
            //                                isReference = false;
            //                                //style = referenceRange.get_Style(); //commented for 33488
            //                                //if (style != null && style.NameLocal == "bib")
            //                                //{ isReference = true; }
            //                                //if (!isReference)
            //                                //{

            //                                if (referenceRange.ContentControls.Cast<Word.ContentControl>().Where(Y => Y.Tag == "citation").FirstOrDefault() != null) isReference = true;
            //                                //foreach (Word.ContentControl control in referenceRange.ContentControls)
            //                                //{
            //                                //    if (control.Tag == "citation")
            //                                //    {
            //                                //        isReference = true;
            //                                //        break;
            //                                //    }
            //                                //}
            //                                //}
            //                                if (isReference)
            //                                {
            //                                    reference = referenceRange.ContentControls.OfType<Word.ContentControl>().Where(s => Regex.IsMatch(s.Tag, @"^(citation|bibliography-note)$")).FirstOrDefault();

            //                                    if (reference == null) break;
            //                                    referenceRange = reference.Range.Paragraphs.First.Range.Duplicate;
            //                                }
            //                                if (referenceRange.Characters.First.ParentContentControl == null) break;
            //                                if (referenceRange.Characters.First.ParentContentControl.Tag != "bibliography") break;
            //                                if (referenceRange.End == this._doc.Paragraphs.Last.Range.End) break;
            //                            } while (!isReference);
            //                            break;
            //                        }
            //                        else
            //                        {
            //                            //problem remove bookmark
            //                            //do  
            //                            //{
            //                            //    rRange.Relocate(0);
            //                            //    if (rRange == null) break;
            //                            //    if (rRange.ParentContentControl == null) break;
            //                            //    if (rRange.ParentContentControl.Tag != "bibliography") break;
            //                            //} while (rRange.Start != referenceListRange.Start);
            //                            //rRange.Move(Word.WdUnits.wdParagraph);
            //                            //rRange.End = rRange.Paragraphs.Last.Range.End;
            //                            //referenceListRange = rRange.Duplicate;

            //                            List<string> orgBookMark = new List<string>();
            //                            foreach (Word.Bookmark bookMark in referenceRange.Bookmarks.OfType<Word.Bookmark>().Reverse())
            //                            {
            //                                orgBookMark.Add(bookMark.Name);

            //                                bookMark.Delete();
            //                                //break;
            //                                this._insertQueryForNameDateSoting = true;
            //                            }

            //                            List<string> moveBookMark = new List<string>();
            //                            foreach (Word.Bookmark bookMark in rRange.Bookmarks.OfType<Word.Bookmark>().Reverse())
            //                            {
            //                                moveBookMark.Add(bookMark.Name);
            //                                bookMark.Delete();
            //                                //break;
            //                            }

            //                            Word.Range r1 = rRange.Duplicate;
            //                            Word.Range range = reference.Range.Paragraphs.First.Range.Duplicate;
            //                            range.Collapse(Word.WdCollapseDirection.wdCollapseStart);

            //                            r1.Copy();
            //                            //range.PasteAndFormat(Word.WdRecoveryType.wdFormatOriginalFormatting); // Problem when paste style change as normal
            //                            range.Paste();
            //                            if (range != null)
            //                            {
            //                                Word.Range temp = range.Duplicate;
            //                                temp.Collapse(Word.WdCollapseDirection.wdCollapseStart);
            //                                foreach (string bookMark in moveBookMark)
            //                                {
            //                                    temp.Bookmarks.Add(bookMark);
            //                                }
            //                            }
            //                            r1.Delete(System.Type.Missing, System.Type.Missing);
            //                            rRange = reference.Range.Paragraphs.First.Range.Duplicate;
            //                            if (rRange != null)
            //                            {
            //                                Word.Range temp = rRange.Duplicate;
            //                                temp.Collapse(Word.WdCollapseDirection.wdCollapseStart);
            //                                foreach (string bookMark in orgBookMark)
            //                                {
            //                                    //rRange.Bookmarks.Add(bookMark);
            //                                    temp.Bookmarks.Add(bookMark);
            //                                }
            //                            }
            //                            this._doc.UndoClear();
            //                        }
            //                    }
            //                    else
            //                    {
            //                        rRange.Move(Word.WdUnits.wdParagraph);
            //                        rRange.End = rRange.Paragraphs.Last.Range.End;
            //                        #region 49868
            //                        string sQueryForReferenceSoting = this._pathInfo.ClientPreferences.GetValue("QueryForReferenceSorting", string.Empty);
            //                        string sStandardQueryForReferenceSoting = this._pathInfo.ClientPreferences.ReadValue(this._StandardQuery, sQueryForReferenceSoting, string.Empty);
            //                        if (!string.IsNullOrEmpty(sStandardQueryForReferenceSoting) && bRequiredOutOfSequenceCommentsAfterRenumbered)
            //                        {
            //                            Word.ContentControl ccbib = _citations.OfType<Word.ContentControl>().FirstOrDefault();
            //                            string val = citation.Replace("B", "");
            //                            if (ccbib.Range.Text.Contains("("))
            //                            {
            //                                ccbib = _citations.OfType<Word.ContentControl>().Where(a => a.Range.Text.Contains("(" + val) || a.Range.Text.Contains("(" + val + ",")).FirstOrDefault();

            //                            }
            //                            else if (ccbib.Range.Text.Contains("["))
            //                            {
            //                                ccbib = _citations.OfType<Word.ContentControl>().Where(a => a.Range.Text.Contains("[" + val) || a.Range.Text.Contains("[" + val + ",")).FirstOrDefault();
            //                            }
            //                            if (ccbib.Range.Comments.Count == 0)
            //                                ccbib.Range.Comments.Add(ccbib.Range.Duplicate, sStandardQueryForReferenceSoting);
            //                        }
            //                        #endregion
            //                    }
            //                    if (ordered) break;
            //                }
            //            }
            //        }
            //        if (IsNumberedCitation() == false && order.Count > 0) //61292
            //        {
            //            Spice3G.Utilities.Log logs = new Spice3G.Utilities.Log();
            //            logs.AddHeading("REFERENCE SORTING");
            //            logs.AddMessage("Please find below name and date reference sorting details:");
            //            foreach (string key in order)
            //            {
            //                if ("B" + Convert.ToInt32(order.IndexOf(key) + 1) != key)
            //                {
            //                    Word.Bookmark wBook = this._doc.Bookmarks.Cast<Word.Bookmark>().Where(x => x.Name == key).FirstOrDefault();
            //                    if (wBook != null && wBook.Range.Paragraphs.Count > 0)
            //                        logs.AddParagraph("B" + Convert.ToInt32(order.IndexOf(key) + 1) + "==>" + key + " :: " + wBook.Range.Paragraphs[1].Range.Text);
            //                }
            //            }
            //            //SpiceEMdashRef
            //            try
            //            {
            //                List<Word.Bookmark> listBook = this._doc.Bookmarks.Cast<Word.Bookmark>().Where(x => x.Name.Contains("SpiceEMdashRef")).ToList();
            //                if (listBook.Count > 0)
            //                {
            //                    logs.AddMessage("Mdash author reference(s) list below:");
            //                    listBook.ForEach(x => { logs.AddParagraph(x.Range.Paragraphs[1].Range.Text); });
            //                }
            //            }
            //            catch { }


            //            logs.WriteLog(this._doc.FullName, "ReferenceSorting", Spice3G.Utilities.Log.LogType.HTML);

            //        }
            //        Spice3G.Utilities.Miscellaneous.SetDocVar(ref this._doc, Spice3G.Utilities.Mandatory._3GT_BibSort); //spirit 23296 
            //    }
            //    catch (Exception err)
            //    {
            //        if (this._interact)
            //        { Spice3G.Forms.Miscellaneous.ShowInformation("Bibliography Sorting: " + err.Message); }
            //        else
            //        { Spice3G.Forms.Miscellaneous.ShowInformation("Bibliography Sorting: " + err.Message); }
            //    }
            //    finally
            //    {
            //        if (updateLabelCitation)
            //        { this.UpdateLabelandCitation(); }
            //    }
            //}

            //public bool UpdateLabelandCitation(List<string> citation = null)
            //{
            //    ////this._refernces.Clear();
            //    ////this._refernces = this.GetBibliography("bibliography", new Regex("bib", RegexOptions.IgnoreCase));
            //    #region 51145                
            //    bool bAskQuestionForRenumber = false;
            //    string sAskQuestionForRenumber = this._pathInfo.ClientPreferences.GetValue("AskQuestionForRenumberCitation", bAskQuestionForRenumber.ToString());
            //    bool.TryParse(sAskQuestionForRenumber, out bAskQuestionForRenumber);
            //    #endregion

            //    #region 64657
            //    bool bTrackOnForReferenceChanges = false;
            //    string sTrackOnForReferenceChanges = this._pathInfo.ClientPreferences.GetValue("TrackOnForReferenceChanges", bTrackOnForReferenceChanges.ToString());
            //    bool.TryParse(sTrackOnForReferenceChanges, out bTrackOnForReferenceChanges);
            //    #endregion

            //    #region 63831
            //    bool bMsPreparationTrackOn = false;
            //    string sMsPreparationTrackOn = this._pathInfo.ClientPreferences.GetValue("MsPreparationTrackOn", bMsPreparationTrackOn.ToString());
            //    bool.TryParse(sMsPreparationTrackOn, out bMsPreparationTrackOn);
            //    #endregion

            //    #region //eXCite client references
            //    bool IsClientRef = false;
            //    string sClientJsonXML = this._pathInfo.ClientPreferences.GetValue("ClientJsonXML", IsClientRef.ToString());
            //    bool.TryParse(sClientJsonXML, out IsClientRef);
            //    #endregion

            //    Spice3G.Utilities.TrackChanges tc = new Spice3G.Utilities.TrackChanges(ref this._doc);
            //    try
            //    {
            //        #region 51145                
            //        if (bAskQuestionForRenumber || bMsPreparationTrackOn || bTrackOnForReferenceChanges)
            //        {
            //            tc.Track();
            //            tc.Hide();
            //        }
            //        #endregion

            //        string bibStyle = this.GetStyle();
            //        bool space = bibStyle.Contains("#"), hyphen = bibStyle.Contains("-"), sup = false;

            //        #region spirit 53092
            //        bool bAddSpaceInReferenceCitation = true;
            //        string sAddSpaceInReferenceCitation = this._pathInfo.ClientPreferences.GetValue("AddSpaceInReferenceCitation", bAddSpaceInReferenceCitation.ToString());
            //        bool.TryParse(sAddSpaceInReferenceCitation, out bAddSpaceInReferenceCitation);
            //        space = bAddSpaceInReferenceCitation;
            //        #endregion

            //        #region 65396  
            //        ////Dictionary<string, string> updatedLabel = new Dictionary<string, string>();
            //        ////UpdateReferenceLabel(null, ref updatedLabel);
            //        ////UpdateTextCitation(updatedLabel, null, space, hyphen, sup, citation: citation);

            //        Dictionary<XElement, string> _refs = null;
            //        XDocument _xDoc = GetClientReferences(out _refs);
            //        Spice3G.Utilities.XML _xmlDoc = new Spice3G.Utilities.XML();

            //        bool PersonalComm = false;
            //        bool bSkipRenumberRefifPersonalCommPresent = false;
            //        string sSkipRenumberRefifPersonalCommPresent = this._pathInfo.ClientPreferences.GetValue("JaiGo_SkipRenumberRefifPersonalCommPresent", bSkipRenumberRefifPersonalCommPresent.ToString());
            //        bool.TryParse(sSkipRenumberRefifPersonalCommPresent, out bSkipRenumberRefifPersonalCommPresent);
            //        if (bSkipRenumberRefifPersonalCommPresent && !IsClientRef)
            //        {
            //            Word.ContentControl control = this._doc.ContentControls.Cast<Word.ContentControl>().Where(x => x.Tag == "bibliography").FirstOrDefault();
            //            if (control != null)
            //            {
            //                List<Word.Range> listCitations = this._doc.ContentControls.Cast<Word.ContentControl>().Where(x => x.Tag == "citation" && x.Range.Text != null && Regex.IsMatch(x.Range.Text, "personal communication", RegexOptions.IgnoreCase)).Select(x => x.Range).ToList();
            //                if (listCitations.Count > 0)
            //                {
            //                    PersonalComm = true;
            //                    ////string.Format("EPM: Reference {0} is personal communication. Please check and correct.",;
            //                }
            //            }
            //            ////string dummy = string.Empty; int BefNo = 0;

            //            ////Word.ContentControl control = this._doc.ContentControls.Cast<Word.ContentControl>().Where(x => x.Tag == "bibliography").FirstOrDefault();
            //            ////if (control != null)
            //            ////{
            //            ////    List<Word.Range> listPersonalComm = this._doc.ContentControls.Cast<Word.ContentControl>().Where(x => x.Tag == "citation" && x.Range.Text != null && Regex.IsMatch(x.Range.Text, "personal communication", RegexOptions.IgnoreCase)).Select(x => x.Range).ToList();
            //            ////    List<string> labelPersonalComm = this._doc.ContentControls.Cast<Word.ContentControl>().Where(x => x.Tag == "citation" && Regex.IsMatch(x.Title, @"B(\d+)_(.*)$") && Regex.IsMatch(x.Range.Text, "personal communication", RegexOptions.IgnoreCase)).Select(x => x.Title).ToList();
            //            ////    if (listPersonalComm.Count > 0)
            //            ////    {
            //            ////        for (int i = 0; i < listPersonalComm.Count; i++)
            //            ////        {
            //            ////            dummy = labelPersonalComm[i];
            //            ////            if (!string.IsNullOrEmpty(dummy))
            //            ////            {
            //            ////                dummy = Regex.Replace(dummy, @"_(.*)$", "", RegexOptions.IgnoreCase);
            //            ////                dummy = Regex.Replace(dummy, @"B", "", RegexOptions.IgnoreCase);
            //            ////                BefNo = Convert.ToInt32(dummy);
            //            ////                PersonalComm = true;
            //            ////                Spice3G.Forms.Miscellaneous.InserQuery(ref this._pathInfo, listPersonalComm[i], string.Format("EPM: Reference {0} is personal communication. Please check and correct.", BefNo), "QUERY", this._interact);
            //            ////            }
            //            ////        }
            //            ////    }
            //            ////}
            //        }

            //        Dictionary<string, string> updatedLabel = new Dictionary<string, string>();
            //        if (!PersonalComm)
            //        {
            //            if (IsClientRef)
            //            {
            //                string _dtd = this._pathInfo.DTD;
            //                if (_refs.Count > 0 && _xDoc != null)
            //                {
            //                    if (this._xmlRefernces != null && this._xmlRefernces.Count != 0) { this._xmlRefernces.Clear(); }
            //                    this._xmlRefernces = _refs;
            //                    string idSuf = string.Empty;
            //                    string[,] _SeqID1 = new string[,]
            //                    {
            //                        { Regex.IsMatch(_dtd, @"^(ART560|ART550|BOOK550|BOOK560)$") ? "//ce:bib-reference" : "//ref", "B{0}", true.ToString() },
            //                    };
            //                    Dictionary<string, string> _idList = new Dictionary<string, string>();
            //                    _xmlDoc.SequentialID(this._nsm, _xDoc, _SeqID1, 1, 1, idSuf, ref _idList);
            //                    if (_idList.Count > 0)
            //                    {
            //                        this._labelFormat = this.GetXMLLabelFormat(_xDoc);
            //                        UpdateXMLReferenceLabel(_xDoc, this._nsm, null, ref updatedLabel);
            //                    }
            //                }
            //            }
            //            else
            //            {
            //                UpdateReferenceLabel(null, ref updatedLabel);
            //            }

            //            UpdateTextCitation(updatedLabel, null, space, hyphen, sup, citation: citation);
            //            if (IsClientRef) { _xmlDoc.Reference_SaveXml(_xDoc, this._clientRefXML, this._pathInfo.DTD); }
            //        }
            //        #endregion

            //        if (updatedLabel.Count > 0 && !IsClientRef)
            //        {
            //            this.UpdatedLabelAndCitationFootnote();

            //            #region 37097
            //            string sQueryForReferenceSoting = this._pathInfo.ClientPreferences.GetValue("QueryForReferenceSoting", string.Empty);
            //            string sStandardQueryForReferenceSoting = this._pathInfo.ClientPreferences.ReadValue(this._StandardQuery, sQueryForReferenceSoting, string.Empty);
            //            if (!string.IsNullOrEmpty(sStandardQueryForReferenceSoting))
            //            {
            //                Word.ContentControl control = this._doc.SelectContentControlsByTag("bibliography").OfType<Word.ContentControl>().FirstOrDefault();
            //                if (control != null)
            //                {
            //                    Word.Range range = control.Range.Duplicate;
            //                    range.Collapse(Word.WdCollapseDirection.wdCollapseStart);
            //                    range.Comments.Add(range.Duplicate, sStandardQueryForReferenceSoting);
            //                }
            //            }
            //            #endregion
            //        }

            //        #region 59360::Lakshmi
            //        if (updatedLabel.Count > 0 && IsNumberedCitation())
            //        {
            //            Spice3G.Utilities.Log logs = new Spice3G.Utilities.Log();
            //            logs.AddHeading("REFERENCE RENUMBER");
            //            logs.AddMessage("Please find below numbered reference Renumber Details:");
            //            foreach (KeyValuePair<string, string> key in updatedLabel)
            //            {
            //                logs.AddParagraph(key.Key + "==>" + key.Value);
            //            }
            //            logs.WriteLog(this._doc.FullName, "ReferenceRenumber", Spice3G.Utilities.Log.LogType.HTML);

            //            #region spirit 61050
            //            string sQueryForNumberedReferenceRenumbering = this._pathInfo.ClientPreferences.GetValue("QueryForNumberedReferenceRenumbering");
            //            string sStandardQueryForNumberedReferenceRenumbering = this._pathInfo.ClientPreferences.ReadValue(this._StandardQuery, sQueryForNumberedReferenceRenumbering, string.Empty);
            //            if (!string.IsNullOrEmpty(sStandardQueryForNumberedReferenceRenumbering) && !IsClientRef)
            //            {
            //                Word.ContentControl control = this._doc.SelectContentControlsByTag("bibliography").OfType<Word.ContentControl>().FirstOrDefault();
            //                if (control != null)
            //                {
            //                    Word.Range range = control.Range.Duplicate;
            //                    range.Collapse(Word.WdCollapseDirection.wdCollapseStart);
            //                    range.Comments.Add(range.Duplicate, sStandardQueryForNumberedReferenceRenumbering);
            //                }
            //            }
            //            string sQueryInFirstCitationForNumberedReferenceRenumbering = this._pathInfo.ClientPreferences.GetValue("QueryInFirstCitationForNumberedReferenceRenumbering");//84449
            //            string sStandardQueryInFirstCitationForNumberedReferenceRenumbering = this._pathInfo.ClientPreferences.ReadValue(this._StandardQuery, sQueryInFirstCitationForNumberedReferenceRenumbering, string.Empty);
            //            Word.ContentControl controls = this._doc.SelectContentControlsByTag("bibliography").OfType<Word.ContentControl>().FirstOrDefault();
            //            if (!string.IsNullOrEmpty(sQueryInFirstCitationForNumberedReferenceRenumbering))
            //            {
            //                foreach (Word.ContentControl control in controls.Range.ContentControls)
            //                {
            //                    if (control.Tag == "citation")
            //                    {
            //                        Word.Range range = control.Range.Duplicate;
            //                        range.Collapse(Word.WdCollapseDirection.wdCollapseEnd);
            //                        range.Comments.Add(range.Duplicate, sStandardQueryInFirstCitationForNumberedReferenceRenumbering);
            //                        break;
            //                    }
            //                }
            //            }
            //            #endregion
            //        }
            //        #endregion

            //        if (updatedLabel.Count > 0) return true;
            //    }

            //    #region 51145
            //    catch { }
            //    finally
            //    {
            //        if (bAskQuestionForRenumber || bMsPreparationTrackOn || bTrackOnForReferenceChanges)
            //        {
            //            tc.Show();
            //            tc.Release();
            //        }
            //    }
            //    #endregion

            //    return false;

            //    //#region comment
            //    ////foreach(Word.Paragraph cc in _refernces)
            //    ////{
            //    ////    Word.ContentControl label = cc.Range.ContentControls.OfType<Word.ContentControl>().Where(s => s.Tag == "label").FirstOrDefault();

            //    ////    if (label != null)
            //    ////    {
            //    ////        Word.Range labelRange = this.TrimRange(label.Range.Duplicate);
            //    ////        do
            //    ////        {
            //    ////            if (labelRange.Characters.Last.Text == " " || labelRange.Characters.Last.Text == ".") labelRange.End--;
            //    ////            else break;
            //    ////        } while (true);

            //    ////        String labelText = labelRange.Text;
            //    ////        if (!String.IsNullOrEmpty(labelText) && referenceLink.Contains(labelText))
            //    ////        {
            //    ////            labelRange.Text = String.Format("{0}", referenceLink.IndexOf(labelText)+1);
            //    ////        }
            //    ////    }
            //    ////}


            //    ////foreach (Word.Range citationText in _citations.OfType<Word.ContentControl>().Select(s=>s.Range))
            //    ////{
            //    ////    List<string> labelValue = new List<string>();
            //    ////    this.TrimRange(citationText);
            //    ////    foreach (string s in citationText.Text.Split(new char[] { ',' }, StringSplitOptions.RemoveEmptyEntries))
            //    ////    {
            //    ////        string linkText = s.Trim();
            //    ////        Match match = Regex.Match(linkText, @"^(\d+)[a-z]?");
            //    ////        if (referenceLink.Contains(match.Groups[1].Value))
            //    ////        {
            //    ////            if (match.Success)
            //    ////            { labelValue.Add(Regex.Replace(linkText, match.Groups[1].Value, String.Format("{0}", referenceLink.IndexOf(match.Groups[1].Value) + 1))); }
            //    ////            else { labelValue.Add(String.Format("{0}", referenceLink.IndexOf(match.Groups[1].Value) + 1)); }
            //    ////        }
            //    ////        else
            //    ////        {
            //    ////            labelValue.Add(linkText);
            //    ////        }
            //    ////    }
            //    ////    citationText.Text = String.Join(",", labelValue.ToArray().OrderBy(s => s, new CompareStrings()));
            //    ////}
            //    //#endregion
            //}





            //private Dictionary<string, Word.Range> GetFloats()
            //{
            //    List<Word.Range> table = new List<Word.Range>(), figure = new List<Word.Range>();

            //    foreach (Word.Range sRange in this._doc.StoryRanges)
            //    {
            //        foreach (Word.ContentControl tableRange in sRange.ContentControls.OfType<Word.ContentControl>().Where(f => f.Range.Bookmarks.Count > 0 && f.Title == "tab" && f.Tag == "label" && f.Range.Bookmarks[1].Name.StartsWith("F")))
            //        {
            //            Word.Range tRange = tableRange.Range.Duplicate;
            //            Word.Range temp = tRange.Duplicate;

            //            do
            //            {
            //                temp.Move(Word.WdUnits.wdParagraph);
            //                temp = temp.Paragraphs.First.Range.Duplicate;
            //                if (temp == null || temp.End == this._doc.Paragraphs.Last.Range.End) break;
            //                if (Spice3G.Utilities.Ranges.WithInTable(temp.Duplicate) || temp.ContentControls.OfType<Word.ContentControl>().Where(s => s.Tag == "table-note").Count() > 0)
            //                { tRange.End = temp.Paragraphs.Last.Range.End; continue; }
            //                else break;

            //            } while (true);
            //            table.Add(tRange.Duplicate);
            //        }
            //        figure.AddRange(sRange.ContentControls.OfType<Word.ContentControl>().Where(f => f.Range.Bookmarks.Count > 0 && f.Title == "fig" && f.Tag == "label" && f.Range.Bookmarks[1].Name.StartsWith("F")).Select(f => f.Range.Paragraphs.First.Range));
            //    }
            //    IEnumerable<Word.Range> floatRange = figure.Union(table);
            //    return floatRange.ToDictionary(s => s.Bookmarks[1].Name, s => s.Paragraphs[1].Range);
            //}










            //public Dictionary<XElement, string> GetExternalBibElement(XDocument bDoc, XmlNamespaceManager nsm)
            //{
            //    Dictionary<XElement, string> elements = new Dictionary<XElement, string>();
            //    foreach (XElement xRef in bDoc.XPathSelectElements("//ref", nsm))
            //    {
            //        XAttribute att = xRef.Attribute("id");
            //        elements.Add(xRef, att.Value);
            //    }
            //    return elements;
            //}


        }
    }
}
