using System;
using System.Collections.Generic;
using System.Data;
using System.IO;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using HiQPdf;

namespace Common.Helpers
{
    public static class Utilities
    {
        public static string Encrypt(string clearText, string encryptionKey)
        {
            if (!string.IsNullOrWhiteSpace(clearText))
            {
                byte[] clearBytes = Encoding.Unicode.GetBytes(clearText);
                using (Aes encryptor = Aes.Create())
                {
                    Rfc2898DeriveBytes pdb = new Rfc2898DeriveBytes(encryptionKey, new byte[] { 0x49, 0x76, 0x61, 0x6e, 0x20, 0x4d, 0x65, 0x64, 0x76, 0x65, 0x64, 0x65, 0x76 });
                    encryptor.Key = pdb.GetBytes(32);
                    encryptor.IV = pdb.GetBytes(16);
                    using (MemoryStream ms = new MemoryStream())
                    {
                        using (CryptoStream cs = new CryptoStream(ms, encryptor.CreateEncryptor(), CryptoStreamMode.Write))
                        {
                            cs.Write(clearBytes, 0, clearBytes.Length);
                            cs.Close();
                        }
                        clearText = Convert.ToBase64String(ms.ToArray());
                    }
                }
            }
            return clearText;
        }

        public static string Decrypt(string cipherText, string encryptionKey)
        {
            if (!string.IsNullOrWhiteSpace(cipherText))
            {
                byte[] cipherBytes = Convert.FromBase64String(cipherText);
                using (Aes encryptor = Aes.Create())
                {
                    Rfc2898DeriveBytes pdb = new Rfc2898DeriveBytes(encryptionKey, new byte[] { 0x49, 0x76, 0x61, 0x6e, 0x20, 0x4d, 0x65, 0x64, 0x76, 0x65, 0x64, 0x65, 0x76 });
                    encryptor.Key = pdb.GetBytes(32);
                    encryptor.IV = pdb.GetBytes(16);
                    using (MemoryStream ms = new MemoryStream())
                    {
                        using (CryptoStream cs = new CryptoStream(ms, encryptor.CreateDecryptor(), CryptoStreamMode.Write))
                        {
                            cs.Write(cipherBytes, 0, cipherBytes.Length);
                            cs.Close();
                        }
                        cipherText = Encoding.Unicode.GetString(ms.ToArray());
                    }
                }
            }
            return cipherText;
        }

        public static string CreateRandomPassword(int length = 15)
        {
            // Create a string of characters, numbers, special characters that allowed in the password  
            string validChars = "ABCDEFGHJKLMNOPQRSTUVWXYZabcdefghijklmnopqrstuvwxyz0123456789@$!%*#?&";
            Random random = new Random();

            // Select one random character at a time from the string  
            // and create an array of chars  
            char[] chars = new char[length];
            for (int i = 0; i < length; i++)
            {
                chars[i] = validChars[random.Next(0, validChars.Length)];
            }
            return new string(chars);
        }

        public static string GenerateRandomPassword()
        {
            int RequiredLength = 10;
            int RequiredUniqueChars = 4;
            bool RequireDigit = true;
            bool RequireLowercase = true;
            bool RequireNonAlphanumeric = true;
            bool RequireUppercase = false;

            string[] randomChars = new[] {
                "ABCDEFGHJKLMNOPQRSTUVWXYZ",    // uppercase 
                "abcdefghijkmnopqrstuvwxyz",    // lowercase
                "0123456789",                   // digits
                "@$!%*#?&"                      // non-alphanumeric
            };
            Random rand = new Random(Environment.TickCount);
            List<char> chars = new List<char>();

            if (RequireUppercase)
                chars.Insert(rand.Next(0, chars.Count),
                    randomChars[0][rand.Next(0, randomChars[0].Length)]);

            if (RequireLowercase)
                chars.Insert(rand.Next(0, chars.Count),
                    randomChars[1][rand.Next(0, randomChars[1].Length)]);

            if (RequireDigit)
                chars.Insert(rand.Next(0, chars.Count),
                    randomChars[2][rand.Next(0, randomChars[2].Length)]);

            if (RequireNonAlphanumeric)
                chars.Insert(rand.Next(0, chars.Count),
                    randomChars[3][rand.Next(0, randomChars[3].Length)]);

            for (int i = chars.Count; i < RequiredLength
                || chars.Distinct().Count() < RequiredUniqueChars; i++)
            {
                string rcs = randomChars[rand.Next(0, randomChars.Length)];
                chars.Insert(rand.Next(0, chars.Count),
                    rcs[rand.Next(0, rcs.Length)]);
            }

            return new string(chars.ToArray());
        }

        public static DateTime GetCurrentDateTime()
        {
            return DateTime.Now;
        } 
        public static DateTime GetUTCDateTime()
        {
            return DateTime.UtcNow;
        }

        public static DataTable ToDynamicDataTable(IEnumerable<dynamic> items)
        {
            if (items == null) return null;
            var data = items.ToArray();
            if (data.Length == 0) return null;

            var dt = new DataTable();
            foreach (var pair in ((IDictionary<string, object>)data[0]))
            {
                dt.Columns.Add(pair.Key, (pair.Value ?? string.Empty).GetType());
            }
            foreach (var d in data)
            {
                dt.Rows.Add(((IDictionary<string, object>)d).Values.ToArray());
            }
            return dt;
        }

        public static byte[] GeneratePDF(string htmlContent)
        {
            byte[] pdfBuffer = null;

            HtmlToPdf htmlToPdfConverter = new HtmlToPdf();
            htmlToPdfConverter.BrowserWidth = 1200;
            //htmlToPdfConverter.SerialNumber = "OXFQaGld-X3VQW0tY-S0AAFwkZ-CBkLGQ0B-CwgZCggX-CAsXAAAA-AA==";
            //htmlToPdfConverter.SerialNumber = "TwcmHh8r-KQMmLT0u-PTZ+fWF/-b35vfm92-dnp4b3x+-YX59YXZ2-dnY=";
            htmlToPdfConverter.HtmlLoadedTimeout = 120;
            htmlToPdfConverter.Document.PageSize = PdfPageSize.A4;
            htmlToPdfConverter.Document.PageOrientation = PdfPageOrientation.Portrait;
            htmlToPdfConverter.Document.PdfStandard = PdfStandard.Pdf;
            htmlToPdfConverter.Document.Margins = new PdfMargins(10);
            htmlToPdfConverter.TriggerMode = ConversionTriggerMode.WaitTime;
            //htmlToPdfConverter.WaitBeforeConvert = 60;
            htmlToPdfConverter.Document.Header.Enabled = true;
            htmlToPdfConverter.Document.Header.Height = 25;
            htmlToPdfConverter.Document.Footer.Enabled = true;
            htmlToPdfConverter.Document.Footer.Height = 20;
            //htmlToPdfConverter.Document.Security.OpenPassword = Password;
            htmlToPdfConverter.Document.Security.AllowPrinting = true;
            htmlToPdfConverter.Document.Security.AllowCopyContent = true;
            //htmlToPdfConverter.Document.FontEmbedding = true;
            htmlToPdfConverter.ForceResourcesDownload = true;
            htmlToPdfConverter.RunJavaScript = true;

            float pdfPageWidth = 0;
            if (htmlToPdfConverter.Document.PageOrientation.ToString() == "Portrait")
            {
                pdfPageWidth =
                htmlToPdfConverter.Document.PageOrientation == PdfPageOrientation.Portrait ?
                htmlToPdfConverter.Document.PageSize.Width : htmlToPdfConverter.Document.PageSize.Height;
            }
            else if (htmlToPdfConverter.Document.PageOrientation.ToString() == "Landscape")
            {
                pdfPageWidth =
                htmlToPdfConverter.Document.PageOrientation == PdfPageOrientation.Landscape ?
                htmlToPdfConverter.Document.PageSize.Width : htmlToPdfConverter.Document.PageSize.Height;
            }

            float footerWidth = pdfPageWidth - htmlToPdfConverter.Document.Margins.Right;
            float footerHeight = htmlToPdfConverter.Document.Footer.Height;

            float HeaderWidth = pdfPageWidth;

            //Font pageNumberingFont = new Font(new FontFamily("Verdana"), 8, GraphicsUnit.Point);
            //PdfText pageNumberingText = new PdfText(5, footerHeight - 12, "Page {CrtPage} of {PageCount}", pageNumberingFont);
            //pageNumberingText.HorizontalAlign = PdfTextHAlign.Center;
            //htmlToPdfConverter.Document.Footer.Layout(pageNumberingText);

            htmlToPdfConverter.Document.FontEmbedding = true;

            pdfBuffer = htmlToPdfConverter.ConvertHtmlToMemory(htmlContent, "");

            //System.IO.File.WriteAllBytes(@"D:/hiq.pdf", pdfBuffer);

            return pdfBuffer;
        }

      
    }
}
