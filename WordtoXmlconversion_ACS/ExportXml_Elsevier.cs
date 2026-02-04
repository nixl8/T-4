using System;
using System.Collections.Generic;
using System.Xml.Linq;
using System.Xml.XPath;

namespace WordtoXmlconversion
{
    internal class ExportXml_Elsevier : ExportXml_Ext
    {
        public ExportXml_Elsevier(ref XDocument doc, ref WordtoXmlconversion.JobInfo pathInfo, ref WordtoXmlconversion.ComponentsCount components)
            : base(ref doc, ref pathInfo, ref components)
        {
            _doc = doc;
            _pathInfo = pathInfo;

            this._nsm.AddNamespace("ce", this._ce.NamespaceName);
            this._nsm.AddNamespace("sa", this._sa.NamespaceName);
            this._nsm.AddNamespace("sb", this._sb.NamespaceName);
            this._nsm.AddNamespace("tb", this._tb.NamespaceName);
            this._nsm.AddNamespace("bk", this._bk.NamespaceName);
            this._nsm.AddNamespace("ja", this._ja.NamespaceName);
            this._nsm.AddNamespace("xlink", this._xlink.NamespaceName);
            this._nsm.AddNamespace("xi", this._xi.NamespaceName);
            this._nsm.AddNamespace("xml", this._xml.NamespaceName);
        }

        public override void TuneXml()
        {
            this.ElementPreClean();

            int paraId = 0;
            int sectionId = 0;
            Dictionary<string, string> ids = new Dictionary<string, string>();
            this.Elsevier_SequentialID(ref ids, ref paraId, ref sectionId);
            this.Elsevier_ReferencesSequentialID(ref ids, ref paraId, ref sectionId);
        }

        public override string RemoveNamespaceDeclaration(string value, List<string> elements = null)
        {
            return this.Elsevier_RemoveNamespaceDeclaration(value, elements);
        }

        public override void SaveXml(string file)
        {
            Dictionary<string, string> locators = null;
            IEnumerable<XElement> links = this._doc.XPathSelectElements("//ce:link[@locator]", this._nsm);
            if (links != null)
            {
                foreach (XElement link in links)
                {
                    XAttribute locator = link.Attribute("locator");
                    if (locator == null) continue;
                    string locatorValue = locator.Value?.Trim();
                    if (string.IsNullOrWhiteSpace(locatorValue)) continue;
                    if (locators == null) locators = new Dictionary<string, string>();
                    if (!locators.ContainsKey(locatorValue))
                    {
                        locators.Add(locatorValue, "image");
                    }
                }
            }

            this.Elsevier_SaveXml(file, this._pathInfo?.MetaName, locators);
        }
    }
}
