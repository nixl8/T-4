using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Runtime.Serialization;
using Newtonsoft.Json.Linq;
using System.IO;
using Newtonsoft.Json;
using WordtoXmlconversion;

namespace WordtoXmlconversion_ACS
{
    public class Config
    {
        private string GetJsonContent
        {
            get
            {
                return System.IO.File.ReadAllText(Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Supporting_files", "Data.json"));
            }
        }
        public Config()
        {
            InitializeJson();
        }
        private void InitializeJson()
        {
            if (GetJsonContent != null)
            {
                Obj_LLM = JsonConvert.DeserializeObject<Root>(GetJsonContent);
            }
            //Obj_LLM = new DeSerialization<LLM>().Deserializer(null, InitialJsonObject);
        }
        Root _Obj_LLM;

        public Root Obj_LLM
        {
            get { return _Obj_LLM; }
            private set { _Obj_LLM = value; }
        }

        // Root myDeserializedClass = JsonConvert.DeserializeObject<Root>(myJsonResponse);
        public class LLM
        {
            public string LLM_VToken_API_Gemini { get; set; }
            public string LLM_VToken_ProductName_Gemini { get; set; }
            public string LLM_VToken_AToken_Gemini_Uat { get; set; }
            public string LLM_VToken_AToken_Gemini_Live { get; set; }
            public string LLM_VToken_UserId { get; set; }
            public string Gemini_Api { get; set; }
            public string Gemini_Environment { get; set; }
            public string Gemini_UAT_Environment { get; set; }
            public string Gemini_APIKey { get; set; }
            public string Service_UsageRecord { get; set; }
            public string Application_Name { get; set; }
            public string Service_Usage_Environment { get; set; }
            public string Developers_ID { get; set; }
            public string LLM_VToken_AToken_Gpt4oMini_UAT { get; set; }
            public string LLM_VToken_AToken_Gpt4oMini_Live { get; set; }
            public string LLM_VToken_ProductName_GPT { get; set; }
            public string GPT_Environment_UAT { get; set; }
            public string GPT_Environment_Live { get; set; }
            public string GPT_APIKey { get; set; }
            public string GPT_Api { get; set; }
        }
        public class Root
        {
            public LLM LLM { get; set; }
        }
        public class QueryColl
        {
            public string Name { get; set; }
            public string Value { get; set; }
            public string Model { get; set; }
            public string New_Model { get; set; }
        }
        public class AIQuery
        {
            public List<QueryColl> QueryColl { get; set; }
        }
        public class JPreformat
        {
            public AIQuery AIQuery { get; set; }
        }
        public class VTokenData
        {
            public string token { get; set; }
            public string session_key { get; set; }
            public string token_created_time { get; set; }
        }
        public class Result
        {
            public string status { get; set; }
            public VTokenData data { get; set; }
        }
        public class VTokenRoot
        {
            public Result result { get; set; }
        }
    }
}
