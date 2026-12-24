using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.IO;
using System.Configuration;

namespace CDPStopEntry.CDP_BAL
{
    public class errorLogging
    {
        static string fileName;
        static string filePath;
        static errorLogging()
        {
            filePath = ConfigurationManager.AppSettings["loggind_path"];
            fileName = @"\CDPLog_" + DateTime.Now.ToString("d-M-yy") + ".js";
            if (!File.Exists(filePath + fileName))
                File.Create(filePath + fileName).Dispose();
        }

        public static void logError(string expDetails, string exSource = "")
        {
            try
            {
                using (StreamWriter sw = File.AppendText(filePath + fileName))
                {
                    sw.WriteLine(DateTime.Now.ToString() + " : " + expDetails);
                    sw.Flush();
                }
            }
            catch(Exception ex)
            {
                string detail = ex.Message;
            }
        }
    }
}