using System;
using System.IO.Compression;
using System.IO;
using System.Linq;
using System.Text.RegularExpressions;
using System.Text;
using RestSharp;
using System.Collections.Generic;

namespace WordtoXmlconversion
{
    internal class Program
    {
        public static string  fileName = null;        
        public static string journalid = null;
        public static string articleid = null;
        public static string project = null;
        public static string Workflow = null;
        public static string globalimagepath = null;
        public static string sLoc = null;
        public static string MetaXml = null;
        public static string jsonMetaXml = null;
        public static Stream metafile = null;
        public static Stream jsonmetafile = null;
        public static string Clientname { get; set; }
        // public static string Location { get; set; }
        public static Stream _metaFile
        {
            get { return metafile; }
            set { metafile = value; }
        }
        public static Stream _jsonmetaFile
        {
            get { return jsonmetafile; }
            set { jsonmetafile = value; }
        }
        public static string _fileName
        {
            get { return fileName; }
            set { fileName = value; }
        }

        public static string _Workflow
        {
            get { return Workflow; }
            set { Workflow = value; }
        }

        public static string _globalimagepath
        {
            get { return globalimagepath; }
            set { globalimagepath = value; }
        }

        public static string _journalid
        {
            get { return journalid; }
            set { journalid = value; }
        }
        public static string _articleid
        {
            get { return articleid; }
            set { articleid = value; }
        }
        public static string _metaXml
        {
            get { return MetaXml; }
            set { MetaXml = value; }
        }

        public static string _jsonmetaXml
        {
            get { return jsonMetaXml; }
            set { jsonMetaXml = value; }
        }

        public static string _sLoc
        {
            get { return sLoc; }
            set { sLoc = value; }
        }
        public static string _project
        {
            get { return project; }
            set { project = value; }
        }
        static void Main(string[] args)
        {
            try
            {
                string inputworddocname = null;
                string outputxmlname = null;
                if (args.Length == 0)
                {
                    _fileName =  "File path is missing!!!...";
                }                               
                else
                {
                    if (args.Length > 4)
                    {
                        _fileName = args[0].ToString();
                        _journalid = args[1];
                        _articleid = args[2];
                        _Workflow = args[3].ToString().ToLower();
                    }
                    if (args.Length == 5)
                    {
                        _project = args[4];
                    }
                    else if (args.Length == 6)
                    {
                        _project = args[4];
                        _globalimagepath = args[5].ToString().ToLower();
                    }
                    else if (args.Length == 7)
                    {
                        _project = args[4];
                        _globalimagepath = args[5];
                        _sLoc = args[6];
                    }
                }
                Console.WriteLine(_fileName);
                if (_fileName != null)
                {
                    MemoryStream memoryStream = new MemoryStream();
                    using (FileStream fs = new FileStream(_fileName, FileMode.Open, FileAccess.Read))
                    fs.CopyTo(memoryStream);
                    MemoryStream docstream = new MemoryStream();
                    string filenamestr = "";
                    MemoryStream metafile = null; //new MemoryStream();
                    MemoryStream jsonmetafile = null; //new MemoryStream();
                    bool isworddoc = false;
                    bool ishtmldoc = false;
                    using (ZipArchive archive = new ZipArchive(memoryStream))
                    {
                        if (archive.Entries.Count > 0)
                        {
                            foreach (ZipArchiveEntry entry in archive.Entries)
                            {
                                if (Path.GetExtension(entry.FullName).ToLower() == ".docx" || Path.GetExtension(entry.FullName).ToLower() == ".doc")
                                {
                                    filenamestr = entry.FullName;
                                    inputworddocname = filenamestr;
                                    outputxmlname = inputworddocname.Replace(@".docx", @"_out.xml").Replace(@".doc", @"_out.xml");
                                    string foldpath = Path.GetDirectoryName(fileName);
                                    outputxmlname = Path.Combine ( foldpath , inputworddocname.Replace(@".docx", @"_out.xml").Replace(@".doc", @"_out.xml"));
                                    _fileName = outputxmlname;
                                    using (var stream = entry.Open())
                                    {
                                        stream.CopyTo(docstream);
                                        docstream.Seek(0, SeekOrigin.Begin);
                                    }
                                    isworddoc = true;
                                }
                                if (Path.GetExtension(entry.FullName).ToLower() == ".html")
                                {
                                    filenamestr = entry.FullName;
                                    inputworddocname = filenamestr;
                                    outputxmlname = inputworddocname.Replace(@".html", @"_out.xml");
                                    string foldpath = Path.GetDirectoryName(fileName);
                                    outputxmlname = Path.Combine(foldpath, inputworddocname.Replace(@".html", @"_out.xml"));
                                    _fileName = outputxmlname;
                                    using (var stream = entry.Open())
                                    {
                                        stream.CopyTo(docstream);
                                        docstream.Seek(0, SeekOrigin.Begin);
                                    }
                                    ishtmldoc = true;
                                }
                                if (Path.GetExtension(entry.FullName).ToLower() == ".xml")
                                {
                                    using (var stream = entry.Open())
                                    {
                                        metafile = new MemoryStream();
                                        stream.CopyTo(metafile);
                                        metafile.Seek(0, SeekOrigin.Begin);
                                        _metaFile = metafile;
                                        _metaXml = entry.FullName;
                                    }
                                }
                                if (Path.GetExtension(entry.FullName).ToLower() == ".json")
                                {
                                    using (var stream = entry.Open())
                                    {
                                        jsonmetafile = new MemoryStream();
                                        stream.CopyTo(jsonmetafile);
                                        jsonmetafile.Seek(0, SeekOrigin.Begin);
                                        _jsonmetaFile = jsonmetafile;
                                        _jsonmetaXml = entry.FullName;
                                    }
                                }
                            }
                        }
                        else
                        {
                            Console.WriteLine("zip input error!!!...");
                        }
                    }

                    MainConversion ESConversion = new MainConversion();
                    MainConversion.Lincenseinitialize WrdLincese = new MainConversion.Lincenseinitialize();
                    //WrdLincese.applyasposeLicense();

                    Stream htmlstream = null;// ESConversion.convertdoctoxml(docstream, filenamestr, metafile,journalid,articleid,project);
                    if (isworddoc == true)
                    {
                        htmlstream = ESConversion.convertdoctoxml(docstream);
                    }
                    if (ishtmldoc == true)
                    {
                        htmlstream = ESConversion.converthtmltoxml(docstream);
                    }
                    if (htmlstream == null)
                    {
                        Console.WriteLine("Error in xml conversion");
                        return;
                    }
                    // Stream utfstream = new xmlutilities().utfentityConv(htmlstream, "X4");
                    htmlstream.Seek(0, SeekOrigin.Begin);
                    StreamReader reader = new StreamReader(htmlstream);// (utfstream);
                    string text = reader.ReadToEnd();

                    
                    if (File.Exists(outputxmlname)) { File.Delete(outputxmlname); }
                    try
                    {
                        File.WriteAllText(outputxmlname, text);
                        Console.WriteLine(outputxmlname + " - XML file Converted successfully!!!...");
                    }
                    catch (Exception ex)
                    {
                        Console.WriteLine(outputxmlname + " - XML file Conversion Failed!!!---");
                        Console.WriteLine(ex.Message);
                        Console.WriteLine(ex.StackTrace);
                    }

                }
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message.ToString());
                Console.WriteLine(ex.StackTrace);
            }
        }
        
        public class xmlutilities
        {

            public IEnumerable<string> ReadLines(Func<Stream> streamProvider,
                                        Encoding encoding)
            {
                using (var stream = streamProvider())
                using (var reader = new StreamReader(stream, encoding))
                {
                    string line;
                    while ((line = reader.ReadLine()) != null)
                    {
                        yield return line;
                    }
                }
            }
            public Stream utfentityConv(Stream filestream, string unicodeformat)
            {
                try
                {

                    var lines = ReadLines(() => filestream, Encoding.UTF8).ToArray();
                    for (int i = 0; i < lines.Length; i++)
                    {
                        string var = string.Empty;
                        var = lines[i];
                        var runes = var.EnumerateRunes();

                        //var = string.Join("", runes.Select(r => (r.Value <= 255) ? $"{r}" : $"&#x{r.Value.ToString("X").PadLeft(4, '0')};"));
                        var = string.Join("", runes.Select(r => (r.Value <= 127) ? $"{r}" : $"&#x{r.Value.ToString("X").ToLower()};"));

                        //var = Regex.Replace(var, @"([^\x00-\x7F\xFEFF])", match =>
                        var = Regex.Replace(var, @"([^\x00-\xFF\xFEFF])", match =>
                        {
                            int d = Convert.ToChar(match.Groups[1].Value);
                            //return "&#x" + d.ToString("X4") + ";";
                            return "&#x" + d.ToString(unicodeformat) + ";";
                        });

                        var = var.Replace(@"&#xFEFF;", "");

                        lines[i] = var;
                    }
                    //File.WriteAllLines(xmlPath, lines);
                    MemoryStream ms = new MemoryStream();
                    StreamWriter writer = new StreamWriter(ms, Encoding.UTF8);
                    lines.ToList().ForEach(x =>
                    {
                        writer.WriteLine(x);
                    });
                    writer.Flush();
                    ms.Position = 0;
                    return ms;
                }
                catch (Exception ex)
                {
                    return filestream;
                }
            }
           
        }
    }
    public class Common
    {
        public string Name { get; set; }
        public string Value { get; set; }
        public string Client { get; set; }
    }
    public class XMLData
    {
        public List<Common> Common { get; set; }
    }
    public class JXMLData
    {
        public XMLData XMLData { get; set; }
    }
}
