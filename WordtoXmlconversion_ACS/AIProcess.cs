using DocumentFormat.OpenXml;
using Microsoft.VisualBasic;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using RestSharp;
using System;
using System.Net;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Xml.Linq;
using WordtoXmlconversion;
using WordtoXmlconversion_ACS;
using System.Threading;

namespace WordtoXmlconversion
{
    internal class AIProcess
    {
        public static void Initiate(string paraContent)
        {
            try
            {
                string LLMAuthOut = "";
                string DelvAuth = "";
                string json = CallLLMQueryApi(paraContent, 0, "ACEQuery_Author");
                string result = CallLLMapi(json);
                JObject ApiJsonRes = JsonConvert.DeserializeObject(result) as JObject;
                if (ApiJsonRes != null)
                {
                    JToken ApiJsonResContentText = ApiJsonRes["choices"][0]["message"]["content"];
                    if (!string.IsNullOrEmpty(ApiJsonResContentText.ToString()))
                    {
                        string sAPIoutput = ApiResCleanup(ApiJsonResContentText.ToString());

                        string CollAuth = @"(<authors>(.*?)</authors>)";
                        MatchCollection exemtn = Regex.Matches(sAPIoutput, CollAuth, RegexOptions.Singleline);
                        if (exemtn.Count > 0)
                        {
                            foreach (Match emat in exemtn)
                            {
                                LLMAuthOut = emat.Groups[1].Value;
                                LLMAuthOut = LLMAuthOut.Replace("<contrib>", "\n<contrib>");
                            }
                        }
                        DelvAuth = "Author Input : \n\n" + paraContent;
                        DelvAuth = DelvAuth + "\n\nLLM Output : \n\n" + LLMAuthOut;

                        File.WriteAllText(Program._fileName.Replace("_out.xml", "_LLMAuthor.txt"), DelvAuth);
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
            }
        }
        public static string AbbreviationQuery(string paraContent, string queryName)
        {
            try
            {
                string llmOut = string.Empty;
                string apiResult = string.Empty;
                #region Using Google LLM Service
                apiResult = CallGoogleAPI(GetParametersForGoogleService(2, queryName, paraContent));
                #endregion
                //string inputJson = CallLLMQueryApi(paraContent, 0, queryName);
                //string apiResult = CallLLMapi(inputJson);
                if(apiResult != null)
                {
                    try
                    {
                        Console.WriteLine("Reference citation Query ACE prompt....");
                        //var ApiJsonResContentText = GetTextContentFromGoogleServiceResult(apiResult);
                        JObject jsonResponse = JsonConvert.DeserializeObject(apiResult) as JObject;
                        JToken ApiJsonResContentText = jsonResponse["choices"][0]["message"]["content"];
                        if (!string.IsNullOrEmpty(ApiJsonResContentText.ToString()))
                        {
                            llmOut = ApiResCleanup(ApiJsonResContentText.ToString());
                            llmOut = Regex.Match(llmOut, "<p>(((?!</p>).)*)</p>", RegexOptions.IgnoreCase).Value.Trim();
                            XElement abbpara = XElement.Parse(llmOut);
                            abbpara.Descendants("x").Remove();

                            if (abbpara.Descendants("term").Count() == abbpara.Descendants("def").Count())
                            {
                                foreach (XElement item in abbpara.Descendants("term").Reverse())
                                {
                                    XElement defItem = new XElement("def-item");
                                    defItem.Add(item);

                                    XElement nextNode = (XElement)item.NextNode;
                                    if (nextNode.Name.LocalName == "def")
                                    {
                                        defItem.Add(nextNode);
                                    }
                                    else
                                    {
                                        XElement def = new XElement("def");
                                        defItem.Add(def);
                                    }

                                    if (nextNode.Name.LocalName == "def") nextNode.Remove();
                                    abbpara.AddFirst(defItem);
                                    item.Remove();
                                }
                            }

                            llmOut = abbpara.ToString();
                        }
                    }
                    catch (Exception ex) 
                    {
                        Console.WriteLine(Constants.vbCrLf + ex.Message + "ACE response error...!!!");
                    }
                }
                

                return llmOut;
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
                return string.Empty;
            }
        }
        public static string AuthorQuery(string paraContent, string queryName)
        {
            try
            {
                string llmOut = string.Empty;
                string apiResult = string.Empty;
                #region Using Google LLM Service
                apiResult = CallGoogleAPI(GetParametersForGoogleService(0, queryName, paraContent));
                #endregion
                //string inputJson = CallLLMQueryApi(paraContent, 0, queryName);
                //string apiResult = CallLLMapi(inputJson);
                //JObject jsonResponse = JsonConvert.DeserializeObject(apiResult) as JObject;
                //JToken ApiJsonResContentText = jsonResponse["choices"][0]["message"]["content"];
                //JToken ApiJsonResContentText = jsonResponse["candidates"][0]["content"]["parts"][0]["text"];
                if (apiResult != null)
                {
                    try
                    {
                        Console.WriteLine("Author Query ACE prompt....");
                        var ApiJsonResContentText = GetTextContentFromGoogleServiceResult(apiResult);
                        if (!string.IsNullOrEmpty(ApiJsonResContentText.ToString()))
                        {
                            llmOut = ApiResCleanup(ApiJsonResContentText.ToString());
                            string tempOut = Regex.Match(llmOut, "<(authors|contributors|contrib-group)>((?:(?!</(?:authors|contributors|contrib-group)>).)*)</(authors|contributors|contrib-group)>", RegexOptions.IgnoreCase).Value.Trim();
                            //if(string.IsNullOrEmpty(temp))
                            //{
                            //    temp = Regex.Match(llmOut, "<contributors>(((?!</contributors>).)*)</contributors>", RegexOptions.IgnoreCase).Value.Trim();
                            //}
                            if (!string.IsNullOrEmpty(tempOut))
                            {
                                tempOut = Regex.Replace(tempOut, "xlink:", "xlink_", RegexOptions.IgnoreCase);
                                tempOut = Regex.Replace(tempOut, @"(contrib-type=)(author)(\s*id=)(ath\d+)", "$1\"$2\"$3\"$4\"");
                                XElement authorPara = XElement.Parse(tempOut);
                                //authorPara.Descendants("x").Remove();
                                llmOut = authorPara.ToString();
                            }
                        }
                    }
                    catch (Exception ex)
                    {
                        Console.WriteLine(Constants.vbCrLf + ex.Message + "ACE response error...!!!");
                    }
                }
                return llmOut;
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
                return string.Empty;
            }
        }
        public static string AffilliationQuery(string paraContent, string queryName)
        {
            try
            {
                string llmOut = string.Empty;
                string apiResult = string.Empty;
                #region Using Google LLM Service
                apiResult = CallGoogleAPI(GetParametersForGoogleService(1, queryName, paraContent));
                #endregion
                //string inputJson = CallLLMQueryApi(paraContent, 0, queryName);
                //string apiResult = CallLLMapi(inputJson);
                if (apiResult != null)
                {
                    try
                    {
                        Console.WriteLine("Affiliation Query ACE prompt....");
                        var ApiJsonResContentText = GetTextContentFromGoogleServiceResult(apiResult);
                        //JObject jsonResponse = JsonConvert.DeserializeObject(apiResult) as JObject;
                        //JToken ApiJsonResContentText = jsonResponse["choices"][0]["message"]["content"];
                        if (!string.IsNullOrEmpty(ApiJsonResContentText.ToString()))
                        {
                            llmOut = ApiResCleanup(ApiJsonResContentText.ToString());
                            string tempOut = "";
                            if(!string.IsNullOrEmpty(llmOut))
                            {
                                tempOut = Regex.Match(llmOut, "<(aff)>((?:(?!</(?:aff)>).)*)</(aff)>", RegexOptions.IgnoreCase).Value.Trim();
                            }
                            if (!string.IsNullOrEmpty(tempOut))
                            {
                                //tempOut = Regex.Replace(tempOut, @"(\<label\>(.*?)\<\/label\>)", "", RegexOptions.IgnoreCase);
                                tempOut = Regex.Replace(tempOut, @"(\<(\/)?(organization|address|label)\>)", "", RegexOptions.IgnoreCase);
                                tempOut = Regex.Replace(tempOut, @"(\<([^<>]+?)(\/)\>)", "", RegexOptions.IgnoreCase);
                                XElement authorPara = XElement.Parse(tempOut);
                                llmOut = authorPara.ToString();
                            }
                        }
                    }
                    catch (Exception ex)
                    {
                        Console.WriteLine(Constants.vbCrLf + ex.Message + "ACE response error...!!!");
                    }
                }
                return llmOut; 
                
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
                return string.Empty;
            }
        }
        public static string ReferenceCitationQuery(string paraContent, string queryName)
        {
            try
            {
                string llmOut = string.Empty;
                string apiResult = string.Empty;
                #region Using Google LLM Service
                apiResult = CallGoogleAPI(GetParametersForGoogleService(3, queryName, paraContent));
                #endregion
                //string inputJson = CallLLMQueryApi(paraContent, 0, queryName);
                //string apiResult = CallLLMapi(inputJson);
                //JObject jsonResponse = JsonConvert.DeserializeObject(apiResult) as JObject;
                if (apiResult != null)
                {
                    try
                    {
                        Console.WriteLine("Reference citation Query ACE prompt....");
                        var ApiJsonResContentText = GetTextContentFromGoogleServiceResult(apiResult);
                        if (!string.IsNullOrEmpty(ApiJsonResContentText) && !Regex.IsMatch(ApiJsonResContentText, "(resource_exhausted|invalid_request_error|UNAVAILABLE)", RegexOptions.IgnoreCase))
                        {
                            llmOut = ApiResCleanup(ApiJsonResContentText.ToString());
                            if (Regex.IsMatch(llmOut, @"<p[^>]*>"))
                            {
                                llmOut = Regex.Match(llmOut, "<p[^>]*>(((?!</p>).)*)</p>", RegexOptions.IgnoreCase).Value.Trim();
                            }
                            if (Regex.IsMatch(llmOut, @"<table-note[^>]*>"))
                            {
                                llmOut = Regex.Match(llmOut, "<table-note[^>]*>(((?!</table-note>).)*)</table-note>", RegexOptions.IgnoreCase).Value.Trim();
                            }
                        }
                        else
                            llmOut = paraContent;

                        return llmOut;
                    }
                    catch (Exception ex)
                    {
                        Console.WriteLine(Constants.vbCrLf + ex.Message + "ACE response error...!!!");
                    }
                }
                #region commented
                //if (!Regex.IsMatch(jsonResponse.ToString(), "(resource_exhausted|invalid_request_error|UNAVAILABLE)", RegexOptions.IgnoreCase))
                //{
                //    //JToken ApiJsonResContentText = jsonResponse["choices"][0]["message"]["content"];
                //    //JToken ApiJsonResContentText = jsonResponse["candidates"][0]["content"]["parts"][0]["text"];
                //    if (!string.IsNullOrEmpty(ApiJsonResContentText.ToString()))
                //    {
                //        llmOut = ApiResCleanup(ApiJsonResContentText.ToString());
                //        llmOut = Regex.Match(llmOut, "<p[^>]*>(((?!</p>).)*)</p>", RegexOptions.IgnoreCase).Value.Trim();
                //    }
                //}
                //else
                //    llmOut = paraContent;
                #endregion
                return llmOut;
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
                return paraContent;
            }
        }
        public static string ReferenceNameDateCitationQuery(string paraContent, string queryName)
        {
            try
            {
                string llmOut = string.Empty;
                string apiResult = string.Empty;
                #region Using Google LLM Service
                apiResult = CallGoogleAPI(GetParametersForGoogleService(4, queryName, paraContent));
                #endregion
                //string inputJson = CallLLMQueryApi(paraContent, 0, queryName);
                //string apiResult = CallLLMapi(inputJson);
                //JObject jsonResponse = JsonConvert.DeserializeObject(apiResult) as JObject;
                if(apiResult != null)
                {
                    try
                    {
                        Console.WriteLine("Reference citation Query ACE prompt....");
                        var ApiJsonResContentText = GetTextContentFromGoogleServiceResult(apiResult);
                        if (!string.IsNullOrEmpty(ApiJsonResContentText) && !Regex.IsMatch(ApiJsonResContentText, "(resource_exhausted|invalid_request_error|UNAVAILABLE)", RegexOptions.IgnoreCase))
                        {
                            llmOut = ApiResCleanup(ApiJsonResContentText.ToString());
                            if(Regex.IsMatch(llmOut, @"<p[^>]*>"))
                            {
                                llmOut = Regex.Match(llmOut, "<p[^>]*>(((?!</p>).)*)</p>", RegexOptions.IgnoreCase).Value.Trim();
                            }
                            if (Regex.IsMatch(llmOut, @"<table-note[^>]*>"))
                            {
                                llmOut = Regex.Match(llmOut, "<table-note[^>]*>(((?!</table-note>).)*)</table-note>", RegexOptions.IgnoreCase).Value.Trim();
                            }
                        }
                        else
                            llmOut = paraContent;

                        return llmOut;
                    }
                    catch (Exception ex)
                    {
                        Console.WriteLine(Constants.vbCrLf + ex.Message + "ACE response error...!!!");
                    }
                }
                #region commented
                //if (!Regex.IsMatch(jsonResponse.ToString(), "(resource_exhausted|invalid_request_error|UNAVAILABLE)", RegexOptions.IgnoreCase))
                //{
                //    //JToken ApiJsonResContentText = jsonResponse["choices"][0]["message"]["content"];
                //    //JToken ApiJsonResContentText = jsonResponse["candidates"][0]["content"]["parts"][0]["text"];
                //    if (!string.IsNullOrEmpty(ApiJsonResContentText.ToString()))
                //    {
                //        llmOut = ApiResCleanup(ApiJsonResContentText.ToString());
                //        llmOut = Regex.Match(llmOut, "<p[^>]*>(((?!</p>).)*)</p>", RegexOptions.IgnoreCase).Value.Trim();
                //    }
                //}
                //else
                //    llmOut = paraContent;
                #endregion
                return llmOut;
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
                return paraContent;
            }
        }

        public static string GroupReferenceIdentificationQuery(string paraContent, string queryName)
        {
            try
            {
                string llmOut = string.Empty;
                string apiResult = string.Empty;
                #region Using Google LLM Service
                apiResult = CallGoogleAPI(GetParametersForGoogleService(5, queryName, paraContent));
                #endregion
                if (apiResult != null)
                {
                    try
                    {
                        Console.WriteLine("Group Reference Query ACE prompt....");
                        var ApiJsonResContentText = GetTextContentFromGoogleServiceResult(apiResult);
                        if (!string.IsNullOrEmpty(ApiJsonResContentText) && !Regex.IsMatch(ApiJsonResContentText, "(resource_exhausted|invalid_request_error|UNAVAILABLE)", RegexOptions.IgnoreCase))
                        {
                            llmOut = ApiResCleanup(ApiJsonResContentText.ToString());
                            string tempOut = "";
                            if (!string.IsNullOrEmpty(llmOut))
                            {
                                tempOut = Regex.Match(llmOut, "<reflist>(((?!</reflist>).)*)</reflist>", RegexOptions.IgnoreCase).Value.Trim();
                            }
                            if (!string.IsNullOrEmpty(tempOut))
                            {
                                tempOut = Regex.Replace(tempOut, @"\n", "", RegexOptions.IgnoreCase);
                                XElement GroupRef = XElement.Parse(tempOut);
                                llmOut = GroupRef.ToString();
                            }
                        }
                        else
                            llmOut = paraContent;

                        return llmOut;
                    }
                    catch (Exception ex)
                    {
                        Console.WriteLine(Constants.vbCrLf + ex.Message + "ACE response error...!!!");
                    }
                }
                #region commented
                //if (!Regex.IsMatch(jsonResponse.ToString(), "(resource_exhausted|invalid_request_error|UNAVAILABLE)", RegexOptions.IgnoreCase))
                //{
                //    //JToken ApiJsonResContentText = jsonResponse["choices"][0]["message"]["content"];
                //    //JToken ApiJsonResContentText = jsonResponse["candidates"][0]["content"]["parts"][0]["text"];
                //    if (!string.IsNullOrEmpty(ApiJsonResContentText.ToString()))
                //    {
                //        llmOut = ApiResCleanup(ApiJsonResContentText.ToString());
                //        llmOut = Regex.Match(llmOut, "<p[^>]*>(((?!</p>).)*)</p>", RegexOptions.IgnoreCase).Value.Trim();
                //    }
                //}
                //else
                //    llmOut = paraContent;
                #endregion
                return llmOut;
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
                return paraContent;
            }
        }

        /// <summary>
        /// To get the splitted text content from Google Service Result
        /// </summary>
        /// <param name="JsonData"></param>
        /// <returns></returns>
        public static string GetTextContentFromGoogleServiceResult(string JsonData)
        {
            try
            {
                JToken JtokenObj = "";
                if (!JsonData.StartsWith("[") && !JsonData.EndsWith("]")) JsonData = $"[{JsonData}]";

                JArray a = JArray.Parse(JsonData);

                List<JObject> ResultCollection = a.Children<JObject>().ToList();

                if (ResultCollection != null && ResultCollection.Count > 0)
                {
                    string CategoryCalue = string.Empty;
                    string TextContent = string.Empty;
                    foreach (JObject EachResult in ResultCollection)
                    {
                        if (EachResult != null)
                        {
                            JtokenObj = EachResult["candidates"][0]["content"]["parts"][0]["text"];

                            if (JtokenObj != null)
                            {
                                TextContent += JtokenObj.ToString();
                            }
                        }
                    }
                    return TextContent;
                }
                return "";
            }
            catch
            {
                return "";
            }
        }
        public static string CallLLMapi(string iText)
        {
            Console.WriteLine(Constants.vbCrLf + "ACE processing...!!!");
            string OutText = "";
            try
            {
                //RestClientOptions restClientOptions = new RestClientOptions();
                //restClientOptions.Timeout = Timeout.InfiniteTimeSpan;
                var client = new RestClient("https://labs.straive.com/llmfoundry/webservices.php/get_reference");

                client.Timeout = -1;
                var request = new RestRequest(Method.POST);

                request.AddHeader("Content-Type", "application/json");
                var body = iText;
                request.AddParameter("application/json", body, ParameterType.RequestBody);

                IRestResponse response = client.Execute(request);
                OutText = Decode(response.Content);
                if (Regex.IsMatch(OutText, "The request body is not valid JSON|Invalid JSON payload received", RegexOptions.IgnoreCase) || OutText.Contains("\"type\": \"text\", \"text\": \"4\""))
                {
                    Console.WriteLine(Constants.vbCrLf + "ACE JSON invalid...!!!");
                    OutText = "";
                }
            }
            catch
            {
                OutText = "";
                Console.WriteLine(Constants.vbCrLf + "ACE exception...!!!");
            }
            return OutText;
        }
        /// <summary>
        /// Google LLM service updated by nivetha on 04-04-2025.
        /// </summary>
        /// <param name="GParam"></param>
        /// <returns></returns>
        public static string CallGoogleAPI(GoogleParams GParam)
        {
            Console.WriteLine(Constants.vbCrLf + "ACE processing...!!!");
            string OutText = "";
            try
            {

                if (GParam == null || string.IsNullOrEmpty(GParam.prompt) || string.IsNullOrEmpty(GParam.api_url) || string.IsNullOrEmpty(GParam.content) || string.IsNullOrEmpty(GParam.token) || string.IsNullOrEmpty(GParam.api_name) || string.IsNullOrEmpty(GParam.session_key) || string.IsNullOrEmpty(GParam.environment)) return OutText;

                string responseContent = "";

                ServicePointManager.Expect100Continue = true;
                ServicePointManager.ServerCertificateValidationCallback = new System.Net.Security.RemoteCertificateValidationCallback(delegate { return true; });
                ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls12 | SecurityProtocolType.Tls11 | SecurityProtocolType.Tls;


                var client = new RestClient(GParam.api_url);

                client.Timeout = -1;
                var request = new RestRequest(Method.POST);

                request.AddHeader("Content-Type", "application/json");

                string BodyText = $"{{\"user_id\":\"{GParam.UserId}\",\"token\":\"{GParam.token}\",\"session_key\":\"{GParam.session_key}\",\"api_name\":\"{GParam.api_name}\",\"environment\":\"{GParam.environment}\",\"api_key\":\"{GParam.api_key}\",\"prompt\":\"{GParam.prompt}\",\"content\":\"{GParam.content}\"}}";

                var body = BodyText;
                request.AddParameter("application/json", body, ParameterType.RequestBody);

                int RetryCount = 0;

                while (RetryCount < 5)
                {
                    IRestResponse response = client.Execute(request);
                    if (string.IsNullOrEmpty(response.Content) || Regex.IsMatch(response.Content, @"(Session Time Out|Invalid Token)", RegexOptions.IgnoreCase))
                    {
                        RetryCount++;
                        Console.WriteLine(response.Content);
                    }
                    else
                    {
                        responseContent = response.Content;
                        break;
                    }
                }

                if (string.IsNullOrEmpty(responseContent)) return OutText;

                GeminiOutput OutputObj = new GeminiOutput();
                OutputObj = JsonConvert.DeserializeObject<GeminiOutput>(responseContent);
                OutText = OutputObj?.result != null ? UnZip(OutputObj.result.data) : responseContent;

                #region To update Service Usage Record in DataBase
                try
                {
                    JObject OutJson = JObject.Parse(OutText);

                    JToken InputToken = "";
                    JToken OutputToken = "";

                    if (GParam.api_name.ToLower().Contains("gemini"))
                    {
                        InputToken = OutJson["usageMetadata"]["promptTokenCount"];
                        OutputToken = OutJson["usageMetadata"]["candidatesTokenCount"];
                    }
                    else if (GParam.api_name.ToLower().Contains("gpt"))
                    {
                        InputToken = OutJson["usage"]["prompt_tokens"];
                        OutputToken = OutJson["usage"]["completion_tokens"];
                    }

                    bool Inserted = UpdateServiceUsageRecordInDB(GParam.api_url, GParam.api_name, InputToken?.ToString(), OutputToken?.ToString());

                    if (Inserted)
                    {
                        Console.WriteLine(Constants.vbCrLf + "Service Usage Record Updated Successfully");

                    }
                    else
                    {
                        Console.WriteLine(Constants.vbCrLf + "Service Usage Record Updation Failed");
                    }
                }
                catch { }
                #endregion 

                if (Regex.IsMatch(OutText, "The request body is not valid JSON|Invalid JSON payload received", RegexOptions.IgnoreCase) || OutText.Contains("\"type\": \"text\", \"text\": \"4\""))
                {
                    Console.WriteLine(Constants.vbCrLf + "ACE JSON invalid...!!!");
                    OutText = "";
                }
            }
            catch
            {
                OutText = "";
                Console.WriteLine(Constants.vbCrLf + "ACE exception...!!!");
            }
            return OutText;
        }
        public static bool UpdateServiceUsageRecordInDB(string URL, string Model, string InputToken, string OutputToken)
        {
            Console.WriteLine(Constants.vbCrLf + "Updating Service Usage Record in DB !!!");
            Config Config = new Config();
            try
            {
                if (string.IsNullOrEmpty(URL) || string.IsNullOrEmpty(Model) || string.IsNullOrEmpty(InputToken) || string.IsNullOrEmpty(OutputToken)) return false;

                string responseContent = "";

                ServicePointManager.Expect100Continue = true;
                ServicePointManager.ServerCertificateValidationCallback = new System.Net.Security.RemoteCertificateValidationCallback(delegate { return true; });
                ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls12 | SecurityProtocolType.Tls11 | SecurityProtocolType.Tls;

                var client = new RestClient(Config.Obj_LLM.LLM.Service_UsageRecord);
                client.Timeout = -1;
                var request = new RestRequest(Method.POST);
                request.AddHeader("Content-Type", "application/json");
                request.RequestFormat = DataFormat.Json;

                var requestBody = new
                {
                    process_date = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"),
                    client_name = Program.Clientname,
                    location = string.IsNullOrEmpty(Program.sLoc) ? "Default" : Program.sLoc,
                    app_name = Config.Obj_LLM.LLM.Application_Name,
                    machine_name = Dns.GetHostName(),
                    environment = IsUatEnvironment() ? "Dev" : Config.Obj_LLM.LLM.Service_Usage_Environment,
                    api_url = URL,
                    model_name = Model,
                    input_token = InputToken,
                    output_token = OutputToken
                };

                request.AddJsonBody(requestBody);

                int RetryCount = 0;

                while (RetryCount < 5)
                {
                    IRestResponse response = client.Execute(request);
                    if (response.Content == null || Regex.IsMatch(response.Content, @"(Session Time Out|Invalid Token)", RegexOptions.IgnoreCase))
                    {
                        RetryCount++;
                    }
                    else
                    {
                        responseContent = response.Content;
                        break;
                    }
                }

                if (string.IsNullOrEmpty(responseContent)) return false;

                GeminiOutput OutputObj = new GeminiOutput();
                OutputObj = JsonConvert.DeserializeObject<GeminiOutput>(responseContent);

                if (OutputObj?.result?.data?.Contains("Insert Successfully") == true) return true;

                return false;
            }
            catch
            {
                return false;
            }
        }
        public static GoogleParams GetParametersForGoogleService(int queryNumber, string sQName, string Input)
        {
            GoogleParams GParams = new GoogleParams();
            Config Config = new Config();
            try
            {
                string sModel = "";
                string sPrompt = "";
                string sToken = "";
                string ApiName = "";
                string environment = "";
                string api_key = "";
                string api_url = "";
                string CurrentUserName = Environment.UserName;
                string UserID = string.IsNullOrEmpty(CurrentUserName) ? "" : CurrentUserName;
                bool UatEnvironment = IsUatEnvironment();

                Config.JPreformat objPre = new Config.JPreformat();
                string jsonText = File.ReadAllText(Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Supporting_files", "AIQuery.json"));
                //System.IO.File.ReadAllText(Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Supporting_files", "StraightOnlineConfig.json"));
                objPre = JsonConvert.DeserializeObject<Config.JPreformat>(jsonText);

                if (objPre.AIQuery.QueryColl[queryNumber].Name == sQName)
                {
                    sModel = objPre.AIQuery.QueryColl[queryNumber].Model;
                    sPrompt = objPre.AIQuery.QueryColl[queryNumber].Value;
                }

                if (!string.IsNullOrEmpty(sPrompt)) sPrompt = Zip(TextClean(sPrompt));
                if (!string.IsNullOrEmpty(Input)) Input = Zip(TextClean(Input));

                if (string.IsNullOrEmpty(sModel)) return GParams;

                switch (sModel)
                {
                    case "gemini-1.5-flash-latest":
                        sToken = Config.Obj_LLM.LLM.LLM_VToken_AToken_Gemini_Live;
                        ApiName = Config.Obj_LLM.LLM.LLM_VToken_ProductName_Gemini;
                        environment = UatEnvironment ? Config.Obj_LLM.LLM.Gemini_UAT_Environment : Config.Obj_LLM.LLM.Gemini_Environment;
                        api_key = Config.Obj_LLM.LLM.Gemini_APIKey;
                        api_url = Config.Obj_LLM.LLM.Gemini_Api;
                        break;
                    case "gpt-4o-mini":
                        sToken = UatEnvironment ? Config.Obj_LLM.LLM.LLM_VToken_AToken_Gpt4oMini_UAT : Config.Obj_LLM.LLM.LLM_VToken_AToken_Gpt4oMini_Live;
                        ApiName = Config.Obj_LLM.LLM.LLM_VToken_ProductName_GPT;
                        environment = UatEnvironment ? Config.Obj_LLM.LLM.GPT_Environment_UAT : Config.Obj_LLM.LLM.GPT_Environment_Live;
                        api_key = Config.Obj_LLM.LLM.GPT_APIKey;
                        api_url = Config.Obj_LLM.LLM.GPT_Api;
                        break;
                    case "gemini-2.0-flash-001":
                        sToken = Config.Obj_LLM.LLM.LLM_VToken_AToken_Gemini_Uat;
                        ApiName = Config.Obj_LLM.LLM.LLM_VToken_ProductName_Gemini;
                        environment = UatEnvironment ? Config.Obj_LLM.LLM.Gemini_UAT_Environment : Config.Obj_LLM.LLM.Gemini_Environment;
                        api_key = Config.Obj_LLM.LLM.Gemini_APIKey;
                        api_url = Config.Obj_LLM.LLM.Gemini_Api;
                        break;
                    default:
                        sToken = Config.Obj_LLM.LLM.LLM_VToken_AToken_Gemini_Uat;
                        ApiName = Config.Obj_LLM.LLM.LLM_VToken_ProductName_Gemini;
                        environment = UatEnvironment ? Config.Obj_LLM.LLM.Gemini_UAT_Environment : Config.Obj_LLM.LLM.Gemini_Environment;
                        api_key = Config.Obj_LLM.LLM.Gemini_APIKey;
                        api_url = Config.Obj_LLM.LLM.Gemini_Api;
                        break;
                }

                Console.WriteLine(Constants.vbCrLf + "Getting Session Key and Token For Gemini APi");

                string BodyText = $"{{\"user_id\":\"{UserID}\",\"api_name\":\"{sModel}\",\"project_name\":\"{ApiName}\",\"access_token\":\"{sToken}\"}}";

                ServicePointManager.Expect100Continue = true;
                ServicePointManager.ServerCertificateValidationCallback = new System.Net.Security.RemoteCertificateValidationCallback(delegate { return true; });
                ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls12 | SecurityProtocolType.Tls11 | SecurityProtocolType.Tls;


                var client = new RestClient(Config.Obj_LLM.LLM.LLM_VToken_API_Gemini);
                client.Timeout = -1;

                var request = new RestRequest(Method.POST);

                request.AddHeader("Content-Type", "application/json");
                var body = BodyText;
                request.AddParameter("application/json", body, ParameterType.RequestBody);

                IRestResponse response = client.Execute(request);

                Config.VTokenRoot TokenObj = new Config.VTokenRoot();
                TokenObj = JsonConvert.DeserializeObject<Config.VTokenRoot>(response.Content);


                GParams.UserId = UserID;
                GParams.token = TokenObj.result.data.token;
                GParams.session_key = TokenObj.result.data.session_key;
                GParams.api_name = sModel;
                GParams.environment = environment;
                GParams.api_key = api_key;
                GParams.api_url = api_url;
                GParams.prompt = sPrompt;
                GParams.content = Input;

                return GParams;
            }
            catch
            {
                Console.WriteLine(Constants.vbCrLf + "Error Occured in Fetching Parameters For Gemini APi");
                return GParams;
            }
        }
        private static bool IsUatEnvironment()
        {
            Config Config = new Config();
            try
            {
                if (!string.IsNullOrEmpty(Config.Obj_LLM.LLM.Developers_ID) && !string.IsNullOrEmpty(Environment.UserName) && Config.Obj_LLM.LLM.Developers_ID.Split('|', StringSplitOptions.RemoveEmptyEntries).Any(DevUserName => DevUserName.ToLower() == Environment.UserName.ToLower()))
                {
                    return true;
                }
                //if (Program.project.ToUpper() == "FRONTIERS")
                //{
                //    return true;
                //}
            }
            catch { }

            return false;
        }
        public static string CallLLMQueryApi(string iText, int queryNumber, string sQName)
        {
            string oText = string.Empty;
            string sQuery = string.Empty;
            string sModel = string.Empty;

            string jsonText = File.ReadAllText(Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Supporting_files", "AIQuery.json"));
            AiRoot AI_Info = JsonConvert.DeserializeObject<AiRoot>(jsonText);
            //if (AI_Info.AIQuery.QueryColl[queryNumber].Name == sQName)
            if (AI_Info.AIQuery.QueryColl.Where(e => e.Name == sQName).FirstOrDefault().Name == sQName)
            {
                sQuery = AI_Info.AIQuery.QueryColl.Where(e => e.Name == sQName).FirstOrDefault().Value;
                sModel = AI_Info.AIQuery.QueryColl.Where(e => e.Name == sQName).FirstOrDefault().Model;
                //sQuery = AI_Info.AIQuery.QueryColl[queryNumber].Value;
                //sModel = AI_Info.AIQuery.QueryColl[queryNumber].Model;
            }

            try
            {
                if (iText != "")
                    // oText = "{\"base64\":\"true\",\"model\":\""+ sModel +"\",\"promt\":\"" + Zip(@"You will be provided with the front matter content of a journal article manuscript, formatted using `<p>` tags. Your task is to: 1. **Analyze each `<p>` tag's content:** Carefully examine the text within each paragraph to determine its role in the article's structure. 2. **Identify duplicates:** Look for any paragraphs that appear to be exact duplicates of other paragraphs within the front matter. 3. **Mark duplicates:** For any identified duplicate paragraphs, enclose the entire duplicate content within `<del>` tags. This indicates the text is redundant and should be removed. 4. **Assign a class name:** From the allowed style names ('article title', 'article subtitle', 'author', 'affiliation', 'correspondence', 'keywords', 'abstract title', 'abstract heading1', 'abstract heading2', 'abstract para', 'author notes'), choose the most fitting class for each paragraph (including those within `<del>` tags). If no suitable class is found, assign the class \""unknown\"". 5. **Apply confidence scores:** For each class assignment, provide a confidence score indicating how certain you are of your choice. Scores should be in percentages (e.g., '95%'). Aim for a minimum of 90% confidence for classifications that meet or exceed human expert judgment. 6. **Modify the `<p>` tags:** Insert the assigned class and confidence score directly into the `<p>` tag's attributes, even if the content is within `<del>` tags. For example:   `<p class=\""article title\"" confidence=\""99%\""><del>Original Title Text</del></p>` 7. **Handle remaining unwanted text:** If you encounter content outside of duplicate paragraphs that appears extraneous or redundant, enclose it within `<del>` tags rather than removing it. 8. **Maintain accuracy and precision:** Strive for human-level precision in your classifications. Do not alter or add any content beyond the assigned class, confidence score, and `<del>` tags for duplicates. **Important Considerations:** * **Context is key:** Use the surrounding content within the front matter to help discern the purpose of each paragraph and identify duplicates. * **Common patterns:** Familiarize yourself with typical phrasing and formatting conventions used in journal article front matter. * **Prioritize clarity:** Your modifications should enhance the structure and readability of the manuscript without introducing errors. **Example Input:** <p>Lung cancer after kidney transplantation: a 50-year experience at a single institution</p> <p>Hiroki Watanabe1*, Shuhei Hakiri2</p> <p>Lung cancer after kidney transplantation: a 50-year experience at a single institution</p>**Example Output:** <p class=\""article title\"" confidence=\""99%\"">Lung cancer after kidney transplantation: a 50-year experience at a single institution</p> <p class=\""author\"" confidence=\""98%\"">Hiroki Watanabe1*, Shuhei Hakiri2</p> <p class=\""article title\"" confidence=\""99%\""><del>Lung cancer after kidney transplantation: a 50-year experience at a single institution</del></p>" + ": " + TextClean(iText)) + "\"}";
                    oText = "{\"base64\":\"true\",\"model\":\"" + sModel + "\",\"promt\":\"" + Encode(TextClean(sQuery) + " : " + TextClean(iText)) + "\"}";
                else
                    oText = "";
            }
            catch
            {
                oText = "";
            }
            return oText;
        }
        public static string TextClean(string iText)
        {
            string oText = iText;
            try
            {
                oText = Regex.Replace(oText, Constants.vbCr, " ");
                oText = Regex.Replace(oText, Constants.vbCrLf, " ");
                oText = Regex.Replace(oText, Constants.vbFormFeed, " ");
                oText = Regex.Replace(oText, Constants.vbTab, " ");
                oText = Regex.Replace(oText, Constants.vbVerticalTab, " ");
                oText = Regex.Replace(oText, Constants.vbLf, " ");
                oText = Regex.Replace(oText, " ", " ");
                oText = Regex.Replace(oText, "  ", " ");
                oText = Regex.Replace(oText, "  ", " ");
                oText = Regex.Replace(oText, "  ", " ");
                oText = Regex.Replace(oText, "  ", " ");
                oText = Regex.Replace(oText, "  ", " ");
                oText = Regex.Replace(oText, "\u001f", " ");
                oText = Regex.Replace(oText, "\u001e", "-");
                oText = Regex.Replace(oText, " ", " ");

                oText = oText.Replace(char.ConvertFromUtf32(96), "'");
                oText = oText.Replace(char.ConvertFromUtf32(34), "'");
                oText = oText.Replace(char.ConvertFromUtf32(8289), " ");
                oText = oText.Replace(char.ConvertFromUtf32(30), " ");
                oText = oText.Replace(char.ConvertFromUtf32(21), " ");


                oText = oText.TrimEnd(' ');
            }
            catch
            {

            }
            return oText;
        }
        public static string Encode(string iText)
        {
            string oText = "";
            try
            {
                if (iText != "")
                    oText = System.Convert.ToBase64String(System.Text.Encoding.UTF8.GetBytes(iText));
                else
                    oText = "";
            }
            catch
            {
                oText = "";
            }
            return oText;
        }
        public static string Decode(string iText)
        {
            string oText = "";
            try
            {
                if (iText != "")
                    oText = System.Text.Encoding.UTF8.GetString(System.Convert.FromBase64String(iText));
                else
                    oText = "";
            }
            catch
            {
                oText = "";
            }
            return oText;
        }
        public static string ApiResCleanup(string iText)
        {
            string oText = iText;

            try
            {
                oText = oText.Replace("\n", "");
                oText = Regex.Replace(oText, @">(\s+)", "> ");
                oText = Regex.Replace(oText, @"&", "&amp;");
                oText = Regex.Replace(oText, @"&amp;amp;", "&amp;");
                oText = Regex.Replace(oText, @"(\s+)<", " <");
                //oText = Regex.Replace(oText, @"<xref>sup\s+", "<xref>");

                //oText = Regex.Replace(oText, @"<\?xml(.[^<>]*?)>", "", RegexOptions.IgnoreCase);
                //oText = Regex.Replace(oText, @"<\!DOCTYPE(.[^<>]*?)>", "", RegexOptions.IgnoreCase);
                //oText = Regex.Replace(oText, "<article (.[^<>]*?)>", "<article>", RegexOptions.IgnoreCase);
                // oText = Regex.Replace(oText, "Here is the JATS XML output for the provided front matter:", "", RegexOptions.IgnoreCase)

                //oText = Regex.Replace(oText, "^(.[^<>]*?)<article", "<article", RegexOptions.IgnoreCase);
                //oText = Regex.Replace(oText, @"</article>\r?\n?\r?\n?\r?\n?(.*?)$", "</article>", RegexOptions.IgnoreCase);
                //oText = Regex.Replace(oText, Constants.vbLf + Constants.vbLf, "", RegexOptions.IgnoreCase);
                //oText = Regex.Replace(oText, Constants.vbCr + Constants.vbCr, "", RegexOptions.IgnoreCase);
                //oText = Regex.Replace(oText, Constants.vbCrLf + Constants.vbCrLf, "", RegexOptions.IgnoreCase);
                //oText = Regex.Replace(oText, Constants.vbCrLf + Constants.vbCr, "", RegexOptions.IgnoreCase);
                //oText = Regex.Replace(oText, Constants.vbCr + Constants.vbCrLf, "", RegexOptions.IgnoreCase);
                //oText = Regex.Replace(oText, @"confidence='[a-z_]+[0-9]?'", "", RegexOptions.IgnoreCase);
                //oText = Regex.Replace(oText, @"confidence='[a-z_]+[0-9]?'", "", RegexOptions.IgnoreCase);
                //oText = Regex.Replace(oText, @"<author>(.*)</author>", "", RegexOptions.IgnoreCase);

                //oText = oText.Replace("```xml", "");
                //oText = oText.Replace("```", "");
                //oText = oText.Replace("```", "");
                //oText = oText.Replace("Here's the analysis of the manuscript's paragraphs along with the assigned styles and confidence scores:", "");
                //oText = oText.Replace("This output includes all paragraphs from the manuscript with appropriate style assignments and confidence scores based on the guidelines provided. Adjustments were made to ensure styles were applied correctly according to the content context, especially for headings, figures, and acknowledgments.", "");
                //oText = oText.Replace("This XML structure reflects careful analysis and the assignment of styles based on the specific requirements outlined in the input instructions. The paragraphs have been categorized accurately with assigned styles and confidence scores, ensuring that they meet the criteria for clarity and precision.", "");
                //oText = oText.Replace("Sure! Below is the conversion of the provided author information into the requested XML format.", "");
                //oText = oText.Replace("### Input XML:", "");
                //oText = oText.Replace("### Output XML:", "");
                //oText = oText.Replace("<authors>", "");
                //oText = oText.Replace("</authors>", "");
                //oText = oText.Replace("### Explanation:", "");
                //oText = oText.Replace("- Each author is represented by a `<contrib>` tag.", "");
                //oText = oText.Replace("- The given names and surnames of the authors are encapsulated within the `<name>`, `<given-names>`, and `<surname>` tags.", "");
                //oText = oText.Replace("- The asterisk after \"Wenju Liu\" is added in a separate `<xref>` tag inside the corresponding `<contrib>`. ", "");
                //oText = oText.Replace("- Email addresses were omitted as requested.", "");
                //oText = oText.Replace("Here's the converted XML format based on the provided author information:", "");
                //oText = oText.Replace("Please note that I've included placeholder email addresses and affiliations, as the original data did not provide these details. Adjust the email tags and xref content as necessary to ensure accuracy based on your actual data.", "");
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
            }
            return oText;
        }
        public static string Zip(string iText)
        {
            string oText = "";
            try
            {
                if (iText != "")
                    oText = System.Convert.ToBase64String(System.Text.Encoding.UTF8.GetBytes(iText));
                else
                    oText = "";
            }
            catch
            {
                oText = "";
            }
            return oText;
        }
        public static string UnZip(string iText)
        {
            string oText = "";
            try
            {
                if (iText != "")
                    oText = System.Text.Encoding.UTF8.GetString(System.Convert.FromBase64String(iText));
                else
                    oText = "";
            }
            catch
            {
                oText = "";
            }
            return oText;
        }
    }
    public class AIQuery
    {
        public List<QueryColl> QueryColl { get; set; }
    }
    public class QueryColl
    {
        public string Name { get; set; }
        public string Value { get; set; }
        public string Model { get; set; }
    }
    public class AiRoot
    {
        public AIQuery AIQuery { get; set; }
    }
    public class GeminiResult
    {
        public string status { get; set; }
        public string data { get; set; }
    }
    public class GeminiOutput
    {
        public GeminiResult result { get; set; }
    }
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
    public class GoogleParams
    {
        public string UserId { get; set; }
        public string token { get; set; }
        public string session_key { get; set; }
        public string api_name { get; set; }
        public string environment { get; set; }
        public string api_key { get; set; }
        public string prompt { get; set; }
        public string content { get; set; }
        public string api_url { get; set; }
    }
}
