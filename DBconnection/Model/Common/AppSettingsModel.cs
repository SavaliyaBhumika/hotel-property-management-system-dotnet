using System;
using System.Collections.Generic;
using System.Text;

namespace DBconnection.Model
{
    public class AppSettingsModel
    {
        public string SmtpHost { get; set; }
        public string EmailRecipients { get; set; }
        public string APIURL { get; set; }
        public string WEBURL { get; set; }
        public string DefaultPropertyImagePath {get; set; }
        public string DefaultItemImagePath { get; set; }
        public string DefaultCompanyImagePath { get; set; }
        public string DefaultUserPath { get; set; }
        public string ImgIconPath { get; set; }
        public string XlsIconPath { get; set; }
        public string DocIconPath { get; set; }
        public string PdfIconPath { get; set; }
        public string ZipIconPath { get; set; }
        public string EtcIconPath { get; set; }
        public string PptIconPath { get; set; }
    }
}
