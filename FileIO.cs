using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.IO;

namespace FileCalc
{
    internal class FileIO
    {
        public static void WriteToFile(string filename, string text)
        {
            StreamWriter streamWriter = new StreamWriter(filename, true);
            streamWriter.WriteLine(text);
            streamWriter.Close();
        }
        public static string ReadFromFile(string filename)
        {
            string result = string.Empty;
            if (File.Exists(filename)) 
            {
                StreamReader streamReader = new StreamReader(filename);
                result = streamReader.ReadToEnd();
                streamReader.Close();
            }
            else
            {
                result = $"{filename} не существует";
            }
            return result;
        }
    }
}
