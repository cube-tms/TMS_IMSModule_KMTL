using System;
using System.IO;

namespace TMS_IMSModule.Models
{
    public class Global
    {
        public void CreateLog(string text)
        {
            string time = DateTime.Now.ToString();
            string Date = DateTime.Now.ToString("yyyy-MM-dd");
            string path = "C:\\TMS_LogFiles\\API_biTollIMS\\biTollIMS_" + Date + ".txt";
            try
            {
                if (!Directory.Exists(Path.GetDirectoryName(path)))
                {
                    DirectoryInfo di = Directory.CreateDirectory(Path.GetDirectoryName(path));
                }
                if (!File.Exists(path))
                {
                    File.Create(path).Close();
                }
                using (StreamWriter writer = new StreamWriter(path, true))
                {
                    writer.WriteLine(string.Format(time + " : " + text));
                    writer.Close();
                }
            }
            catch (IOException e)
            {
                using (StreamWriter writer = new StreamWriter(path, true))
                {
                    writer.WriteLine(string.Format(e + ": " + time));
                    writer.Close();
                }
            }
        }
    }
}