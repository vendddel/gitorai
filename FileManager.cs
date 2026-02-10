using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace gitorai
{
    public class FileManager
    {
        public static List<Diszno> ReadFile(string fileName)
        {
            List<Diszno> disznok = new List<Diszno>();
            try
            {
                foreach (string item in File.ReadAllLines(fileName, Encoding.UTF8).Skip(1))
                    disznok.Add(new Diszno(item.Replace('.',',').Split(';')));

            }
            catch (Exception error)
            {

                Console.WriteLine(error.Message);
            }
            return disznok;
        }
    }
}
