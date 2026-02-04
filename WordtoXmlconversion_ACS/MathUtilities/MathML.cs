using Newtonsoft.Json;
using SkiaSharp;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.OleDb;
using System.Globalization;
using System.IO;
using System.Linq;



//using System.Data.SQLite;
using System.Xml;

namespace WordtoXmlconversion.MathUtilities
{
    public class MathML : WordtoXmlconversion.UMathUtilites.MathML
    {
        public MathML(string database, XmlNamespaceManager nsmgr, Dictionary<string, string> FontFamilyToMathVariant = null, List<string> fontsToRetain = null)
            : base(nsmgr, FontFamilyToMathVariant, fontsToRetain)
        {

            var csv = new List<string[]>();
            var lines = System.IO.File.ReadAllLines(database);
            foreach (string line in lines)
            {
                csv.Add(line.Split(','));
            }
            DataTable dt = new DataTable();
            DataColumn column = new DataColumn();
            column.ColumnName = "font";
            column.DataType = typeof(string);
            DataColumn column1 = new DataColumn();
            column1.ColumnName = "mathvariant";
            column1.DataType = typeof(string);
            dt.Columns.Add(column);
            dt.Columns.Add(column1);
            List<DataRow> rows = new List<DataRow>();
            foreach (string[] line in csv)
            {
                if (line != csv.First())
                {
                    DataRow dr = dt.NewRow();
                    dr[0] = line[0];
                    dr[1] = line[1];
                    dt.Rows.Add(dr);
                    rows.Add(dr);
                }
            }
            if (dt.Rows.Count > 0)
            {
                this._dataRow = rows.AsEnumerable();
            }

            // Preserve Elsevier MathML fence structure to reduce appendix mismatch noise.
            this.RetainSingleFenced = true;
            this.UseMFenced = true;
            this.NoSeparatorsForMFenced = false;

            #region oldcode
            //Note : need to convert to as json.
            //if (!string.IsNullOrWhiteSpace(database))
            //{
            //    using (SQLiteConnection connection = new SQLiteConnection(String.Format(Spice3G.Miscellaneous.Authentication._CONNECTION_STRING, database)))
            //    {
            //        using (DataSet dsFontFamilyToMathVariant = new DataSet())
            //        {
            //            try
            //            {
            //                if (connection.State == ConnectionState.Closed) connection.Open();

            //                SQLiteDataAdapter adapterFontFamilyToMathVariant = new SQLiteDataAdapter("SELECT * FROM FontFamilyToMathVariant", connection);
            //                adapterFontFamilyToMathVariant.Fill(dsFontFamilyToMathVariant);

            //                this._dataRow = dsFontFamilyToMathVariant.Tables[0].AsEnumerable();
            //            }
            //            finally
            //            {
            //                if (connection.State != ConnectionState.Closed) connection.Close();
            //            }
            //        }
            //    }
            //}
            #endregion
        }

        
    }
    public class MathML1
    {
        public void CSVToJson(string csvPath)
        {
            var csv = new List<string[]>();
            var lines = System.IO.File.ReadAllLines(csvPath);
            foreach (string line in lines)
            {
                csv.Add(line.Split(','));
            }
            DataTable dt = new DataTable();
            DataColumn column = new DataColumn();
            column.ColumnName = "font";
            column.DataType = typeof(string);
            DataColumn column1 = new DataColumn();
            column1.ColumnName = "mathvariant";
            column1.DataType = typeof(string);
            dt.Columns.Add(column);
            dt.Columns.Add(column1);
            string json = JsonConvert.SerializeObject(csv);
            foreach(string[] line in csv)
            {
                if (line != csv.First())
                {
                    DataRow dr = dt.NewRow();
                    dr[0] = line[0];
                    dr[1] = line[1];
                    dt.Rows.Add(dr);
                }
            }
            if(dt.Rows.Count > 0)
            {

            }

        }
    }
}
