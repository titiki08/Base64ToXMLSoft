using System.IO;
using System.Xml.Linq;

namespace Base64ToXMLSoft.DAL
{
    public class XmlDAL
    {
        public string DocFile(string filePath)
        {
            if (!File.Exists(filePath))
                throw new FileNotFoundException("Không tìm thấy file trên hệ thống.");

            return File.ReadAllText(filePath);
        }

        public void LuuFile(string filePath, XDocument doc)
        {
            doc.Save(filePath);
        }
    }
}