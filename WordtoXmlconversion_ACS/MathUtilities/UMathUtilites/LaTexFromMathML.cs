using System;
using System.IO;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Xml;
using System.Xml.Linq;
using System.Xml.Xsl;
using WordtoXmlconversion.UMathUtilites;

namespace XedUtilities.UMathUtilites
{
    public class LaTexFromMathML : LaTex
    {
        XslCompiledTransform _transform = null;
        XsltArgumentList _argList = null;

        StringBuilder _log = null;
        public string Log
        {
            get { return (this._log == null ? string.Empty : this._log.ToString()); }
        }

        bool _suspicious = false;
        public bool HasSuspicious
        {
            get { return this._suspicious; }
        }

        bool _AAASUpdates = false;
        public bool AAASLatexCodeUpdate
        {
            get { return this._AAASUpdates; }
            set { this._AAASUpdates = value; }
        }

        public LaTexFromMathML()
        {
            this._log = new StringBuilder();
        }

        public static XslCompiledTransform XSLComiledTranformProcess(string FileNAme)
        {
            XslCompiledTransform ct = new XslCompiledTransform(false);
            ct.Load(FileNAme);
            return ct;
        }

        public string Convert(XElement element, out bool usable, string id = null, bool isMathToTex = false, string clientName = null)
        {
            usable = false;

           // if (!this.IsAuthenticated()) throw new Exception("Undefined Procedure!");

            if (element == null) throw new Exception("Null or empty math!");
            else if (element.Name.LocalName != "math") throw new Exception("Element is not a math!");
            else if (WordtoXmlconversion.ExportXml_Common.IsEmptyElement(element)) return string.Empty;

            XElement merror = element.Descendants(element.Name.Namespace + "merror").FirstOrDefault();
            if (merror != null) return string.Empty;

            if (element.Descendants().Where(n => n.Attribute("mathbackground") != null).FirstOrDefault() != null) return string.Empty;
            if (element.Descendants().Where(n => n.Attribute("fontfamily") != null).FirstOrDefault() != null) return string.Empty;

            string mml = element.ToString(SaveOptions.DisableFormatting);

            if (string.IsNullOrEmpty(mml)) return string.Empty;
            else if (Regex.IsMatch(mml, "[\uD800-\uDBFF]"))
            {
                if (!string.IsNullOrEmpty(clientName) && clientName == "Wiley")
                {
                    if (!Regex.IsMatch(mml, "[\u1D434-\u1D467]")) { return string.Empty; }
                }
                else { return string.Empty; }
            }

            if (this._transform == null)
            {
                //Miscellaneous.Cryptography cryptography = new Miscellaneous.Cryptography();
                //cryptography.EnwordPhrase = this._key;
                //cryptography.SaltValue = this._key + this._key;

                XslCompiledTransform transform = new XslCompiledTransform(true);
                this._transform = XSLComiledTranformProcess(Path.Combine(@"C:\SoftWare\ACS\WordtoXmlconversion_ACS\Supporting_files\", "MML2LaTex.xslt"));

                this._argList = new XsltArgumentList();
            }

            //XPathDocument xpd = new XPathDocument(new XmlTextReader(new StringReader(mml)));
            XmlReader xpd = new XmlTextReader(new StringReader(mml));
            using (StringWriter sr = new StringWriter())
            {
                //this._transform.Transform(xpd.CreateNavigator(), this._argList, sr);
                this._transform.Transform(xpd, this._argList, sr);

                bool check = false;
                string tex = this.CleanTex(sr.ToString(), out check, out usable, isMathToTex, this._AAASUpdates, clientName);

                if (check || !usable)
                {
                    this._log.AppendLine(string.Format("---{0}---", id));
                    this._log.AppendLine("MathML:");
                    this._log.AppendLine(mml);
                    this._log.AppendLine();
                    this._log.AppendLine("LaTex:");
                    this._log.AppendLine(tex);
                    this._log.AppendLine("------");
                    this._log.AppendLine();

                    this._suspicious = true;
                }

                return tex;
            }
        }

    }
}
