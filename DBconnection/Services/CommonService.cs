using Common.Helpers;
using Dapper;
using DBconnection.Model;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Routing;
using Microsoft.Extensions.Options;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.IO;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Text;

namespace DBconnection.Services
{
    public class CommonService
    {
        private static IHttpContextAccessor _httpContextAccessor;
        private static IOptions<AppSettingsModel> _appSetting;

        public static void Configure(IHttpContextAccessor httpContextAccessor, IOptions<AppSettingsModel> appSetting)
        {
            _httpContextAccessor = httpContextAccessor;
            _appSetting = appSetting;
        }

        public static HttpContext httpCurrentContext => _httpContextAccessor.HttpContext;



        public static DynamicParameters SetDefaultGridParamenter(int? PageNum, int? PageSize, string SortColumn, string SortDirection)
        {
            DynamicParameters parameters = new DynamicParameters();
            parameters.Add("p_PageNum", value: PageNum, dbType: System.Data.DbType.String, direction: System.Data.ParameterDirection.Input);
            parameters.Add("p_PageSize", value: PageSize, dbType: System.Data.DbType.String, direction: System.Data.ParameterDirection.Input);
            parameters.Add("p_SortColumn", value: SortColumn, dbType: System.Data.DbType.String, direction: System.Data.ParameterDirection.Input);
            parameters.Add("p_SortDirection", value: SortDirection, dbType: System.Data.DbType.String, direction: System.Data.ParameterDirection.Input);
            parameters.AddDynamicParams(CommonService.SetDefaultOutputParameter());
            return parameters;
        }

        public static DynamicParameters SetDefaultOutputParameter()
        {
            DynamicParameters parameters = new DynamicParameters();
            parameters.Add("op_IsError", dbType: System.Data.DbType.Int16, direction: System.Data.ParameterDirection.Output);
            parameters.Add("op_ErrorMessage", dbType: System.Data.DbType.String, direction: System.Data.ParameterDirection.Output);
            return parameters;
        }

        public class PropertyCopier<TParent, TChild> where TParent : class
                                             where TChild : class
        {
            public static void Copy(TParent parent, TChild child)
            {
                var parentProperties = parent.GetType().GetProperties();
                var childProperties = child.GetType().GetProperties();

                foreach (var parentProperty in parentProperties)
                {
                    foreach (var childProperty in childProperties)
                    {
                        if (parentProperty.Name == childProperty.Name && parentProperty.PropertyType == childProperty.PropertyType)
                        {
                            childProperty.SetValue(child, parentProperty.GetValue(parent));
                            break;
                        }
                    }
                }
            }
        }

        public static ApiResult CallWebAPIMethod(string URL, string data, string methodType, string token = null)
        {
            var apiresult = new ApiResult();
            string strResponse = "";
            try
            {

                if (string.IsNullOrEmpty(token))
                {
                    //token = httpCurrentContext.Session.GetString("token");
                    var allCookie = _httpContextAccessor.HttpContext.Request.Cookies;
                    token = allCookie["PropertyToken"];

                    //HttpCookie reqCookies = Request.Cookies["DisplayName"];
                }
                var urldata = string.Concat(_appSetting.Value.APIURL, URL);
                WebRequest webreq = (HttpWebRequest)WebRequest.Create(urldata);
                webreq.Credentials = CredentialCache.DefaultCredentials;
                webreq.Method = methodType;
                webreq.ContentType = "application/json";
               webreq.Headers.Add("Authorization", "Bearer " + token);
                webreq.Timeout = 10000000;

                if (methodType == clsCommon.GetEnumDescription(Enums.MethodType.Post))
                {
                    using (var streamWriter = new StreamWriter(webreq.GetRequestStream()))
                    {
                        streamWriter.Write(data);
                    }
                }

                HttpWebResponse httpResponse = (HttpWebResponse)webreq.GetResponse();
                using (var reader = new StreamReader(httpResponse.GetResponseStream()))
                {
                    strResponse = reader.ReadToEnd();
                    reader.Close();
                }
                httpResponse.Close();
                apiresult = JsonConvert.DeserializeObject<ApiResult>(strResponse); 
            }
            catch (Exception ex)
            {
                apiresult.Success = false;
                apiresult.Message = ex.Message;
                apiresult.Data = null;
            }
            return apiresult;
        }

        public static ApiResult FormDataPost(string URL, dynamic data, string methodType, List<string> files)
        {
            var apiresult = new ApiResult();
            string strResponse = "";
            try
            {
                string token = httpCurrentContext.Session.GetString("token");
                string boundary = "----------------------------" + DateTime.Now.Ticks.ToString("x");
                var urldata = string.Concat(_appSetting.Value.APIURL, URL);
                HttpWebRequest request = (HttpWebRequest)WebRequest.Create(urldata);
                request.ContentType = "multipart/form-data; boundary=" + boundary;
                request.Credentials = CredentialCache.DefaultCredentials;
                request.Method = methodType;
                request.Headers.Add("Authorization", "Bearer " + token);
                request.Timeout = 10000000;
                request.KeepAlive = true;

                Stream memStream = new System.IO.MemoryStream();
                var boundarybytes = System.Text.Encoding.ASCII.GetBytes("\r\n--" + boundary + "\r\n");
                var endBoundaryBytes = System.Text.Encoding.ASCII.GetBytes("\r\n--" + boundary + "--");

                string formdataTemplate = "\r\n--" + boundary + "\r\nContent-Disposition: form-data; name=\"{0}\";\r\n\r\n{1}";

                if (data != null)
                {
                    foreach (PropertyDescriptor prop in TypeDescriptor.GetProperties(data))
                    {
                        string formitem = string.Format(formdataTemplate, prop.Name, prop.GetValue(data));
                        byte[] formitembytes = System.Text.Encoding.UTF8.GetBytes(formitem);
                        memStream.Write(formitembytes, 0, formitembytes.Length);
                    }
                }
                string headerTemplate = "Content-Disposition: form-data; name=\"{0}\"; filename=\"{1}\"\r\n" +
                    "Content-Type: application/octet-stream\r\n\r\n";


                //if(files != null)
                //{
                //    for (int i = 0; i < files.Count; i++)
                //    {
                //        memStream.Write(boundarybytes, 0, boundarybytes.Length);
                //        var header = string.Format(headerTemplate, "uplTheFile", files[i]);
                //        var headerbytes = System.Text.Encoding.UTF8.GetBytes(header);

                //        memStream.Write(headerbytes, 0, headerbytes.Length);

                //        using (var fileStream = new FileStream(files[i], FileMode.Open, FileAccess.Read))
                //        {
                //            var buffer = new byte[1024];
                //            var bytesRead = 0;
                //            while ((bytesRead = fileStream.Read(buffer, 0, buffer.Length)) != 0)
                //            {
                //                memStream.Write(buffer, 0, bytesRead);
                //            }
                //        }
                //    }
                //}


                memStream.Write(endBoundaryBytes, 0, endBoundaryBytes.Length);
                request.ContentLength = memStream.Length;

                using (Stream requestStream = request.GetRequestStream())
                {
                    memStream.Position = 0;
                    byte[] tempBuffer = new byte[memStream.Length];
                    memStream.Read(tempBuffer, 0, tempBuffer.Length);
                    memStream.Close();
                    requestStream.Write(tempBuffer, 0, tempBuffer.Length);
                }
                HttpWebResponse httpResponse = (HttpWebResponse)request.GetResponse();
                using (var response = request.GetResponse())
                {
                    Stream stream2 = response.GetResponseStream();
                    StreamReader reader = new StreamReader(stream2);
                    strResponse = reader.ReadToEnd();
                    response.Close();
                }
                apiresult = JsonConvert.DeserializeObject<ApiResult>(strResponse);

                //HttpWebResponse httpResponse = (HttpWebResponse)request.GetResponse();
                //using (var reader = new StreamReader(httpResponse.GetResponseStream()))
                //{
                //    strResponse = reader.ReadToEnd();
                //    reader.Close();
                //}

            }
            catch (Exception ex)
            {
                apiresult.Success = false;
                apiresult.Message = ex.Message;
                apiresult.Data = null;
            }
            return apiresult;
        }

        public static string GetIconURL(DocumentModel input)
        {
            string extension = string.IsNullOrEmpty(input.DocumentType_Term) ? String.Empty : input.DocumentType_Term.ToLower();
            if (extension == ".pdf")
            {
                input.Icon = _appSetting.Value.PdfIconPath;
            }
            else if (extension == ".xls" || extension == ".xlsx" || extension == ".xlsb" || extension == ".xlsm")
            {
                input.Icon = _appSetting.Value.XlsIconPath;
            }
            else if (extension == ".doc" || extension == ".docx")
            {
                input.Icon = _appSetting.Value.DocIconPath;
            }
            else if (input.DocumentType_Term == ".zip")
            {
                input.Icon = _appSetting.Value.ZipIconPath;
            }
            else if (input.DocumentType_Term == ".ppt" || input.DocumentType_Term == ".pptx")
            {
                input.Icon = _appSetting.Value.PptIconPath;
            }
            else if (extension == ".jpeg" || extension == ".jpg" || extension == ".png" || extension == ".tiff" || extension == ".gif")
            {
                input.Icon = _appSetting.Value.ImgIconPath;
            }
            else
            {
                input.Icon = _appSetting.Value.EtcIconPath;
            }
            return input.Icon;
        }

        public static ApiResult CallAPIMethodFromAPI(string URL, string data, string methodType)
        {
            var apiresult = new ApiResult();
            string strResponse = "";
            try
            {

                var urldata = URL;
                WebRequest webreq = (HttpWebRequest)WebRequest.Create(urldata);
                webreq.Credentials = CredentialCache.DefaultCredentials;
                webreq.Method = methodType;
                webreq.ContentType = "application/json";
                webreq.Timeout = 10000000;

                if (methodType == clsCommon.GetEnumDescription(Enums.MethodType.Post))
                {
                    using (var streamWriter = new StreamWriter(webreq.GetRequestStream()))
                    {
                        streamWriter.Write(data);
                    }
                }

                HttpWebResponse httpResponse = (HttpWebResponse)webreq.GetResponse();
                using (var reader = new StreamReader(httpResponse.GetResponseStream()))
                {
                    strResponse = reader.ReadToEnd();
                    reader.Close();
                }
                httpResponse.Close();
                apiresult = JsonConvert.DeserializeObject<ApiResult>(strResponse);
            }
            catch (Exception ex)
            {
                apiresult.Success = false;
                apiresult.Message = ex.Message;
                apiresult.Data = null;
            }
            return apiresult;
        }

    }
}
