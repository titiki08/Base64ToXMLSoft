using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Xml.Linq;
using Base64ToXMLSoft.DAL;
using Base64ToXMLSoft.DTO;

namespace Base64ToXMLSoft.BLL
{
    public class XmlBLL
    {
        private readonly XmlDAL _dal = new XmlDAL();

        // --- XỬ LÝ ĐỌC VÀ GIẢI MÃ ---
        public HoSoDTO XuLyDocFileXml(string filePath)
        {
            HoSoDTO result = new HoSoDTO();
            string rawContent = _dal.DocFile(filePath);
            result.ThongTinGoc = rawContent;

            XDocument doc = XDocument.Parse(rawContent);

            foreach (var fileHoso in doc.Descendants("FILEHOSO"))
            {
                string loaiHoSo = fileHoso.Element("LOAIHOSO")?.Value?.ToUpper();
                string noiDungBase64 = fileHoso.Element("NOIDUNGFILE")?.Value;

                if (!string.IsNullOrEmpty(loaiHoSo) && !string.IsNullOrEmpty(noiDungBase64))
                {
                    try
                    {
                        // Dọn dẹp Base64 và Giải mã
                        string cleanBase64 = noiDungBase64.Replace(" ", "").Replace("\r", "").Replace("\n", "");
                        byte[] data = Convert.FromBase64String(cleanBase64);
                        string decodedXml = Encoding.UTF8.GetString(data);

                        // Xóa BOM tàng hình an toàn tuyệt đối
                        decodedXml = decodedXml.Trim('\uFEFF', '\u200B');

                        // Format lại cấu trúc cho đẹp (Lệnh này sẽ tự động xóa dòng <?xml cũ)
                        try { decodedXml = XDocument.Parse(decodedXml).ToString(); } catch { }

                        // BÍ QUYẾT TRỊ LỖI UI: 
                        // Bắt buộc chèn dòng khai báo này vào đầu để cái NumberLineRTB của bạn không bị lỗi "ăn chữ"
                        decodedXml = "<?xml version=\"1.0\" encoding=\"utf-8\"?>\r\n" + decodedXml;

                        result.DuLieuCacTab[loaiHoSo] = decodedXml;
                    }
                    catch (Exception ex)
                    {
                        result.DuLieuCacTab[loaiHoSo] = "Lỗi giải mã: " + ex.Message;
                    }
                }
            }
            return result;
        }

        // --- XỬ LÝ ĐÓNG GÓI VÀ LƯU ---
        public bool XuLyCapNhatFile(string filePath, string thongTinGoc, Dictionary<string, string> duLieuMoiTuUI)
        {
            XDocument docToSave = XDocument.Parse(thongTinGoc);
            bool coCapNhat = false;

            foreach (var fileHoso in docToSave.Descendants("FILEHOSO"))
            {
                string loaiHoSo = fileHoso.Element("LOAIHOSO")?.Value?.ToUpper();
                if (string.IsNullOrEmpty(loaiHoSo)) continue;

                if (duLieuMoiTuUI.ContainsKey(loaiHoSo))
                {
                    string noiDungMoi = duLieuMoiTuUI[loaiHoSo];

                    // DỌN DẸP RÁC TỪ UI: Khôi phục lại các dấu < và > nếu control tự ý biến thành &lt;
                    noiDungMoi = noiDungMoi.Replace("&lt;", "<").Replace("&gt;", ">");

                    if (!string.IsNullOrWhiteSpace(noiDungMoi) && noiDungMoi.Contains("<"))
                    {
                        try
                        {
                            // CHỐT CHẶN CUỐI CÙNG: Ép XDocument đọc thử nội dung.
                            // Nếu nội dung bị rách (VD: ONG_HOP>), dòng này sẽ văng lỗi ngay lập tức, ngăn không cho lưu file bậy!
                            XDocument testDoc = XDocument.Parse(noiDungMoi);

                            // Nếu đoạn code chạy qua được dòng trên, chứng tỏ XML 100% chuẩn, tiến hành mã hóa:
                            byte[] bytesToEncode = Encoding.UTF8.GetBytes(noiDungMoi.Trim());
                            string newBase64 = Convert.ToBase64String(bytesToEncode);

                            var noiDungNode = fileHoso.Element("NOIDUNGFILE");
                            if (noiDungNode != null)
                            {
                                noiDungNode.RemoveNodes();
                                noiDungNode.Value = newBase64;
                                coCapNhat = true;
                            }
                        }
                        catch (Exception ex)
                        {
                            // Ném lỗi ra Form1 để hiện thông báo chi tiết cho bạn
                            throw new Exception($"Tab [{loaiHoSo}] đang bị hỏng cấu trúc thẻ XML!\n\nChi tiết lỗi: {ex.Message}\n\n-> Hãy kiểm tra lại trên màn hình xem dòng đầu tiên có bị mất dấu < nào không nhé.");
                        }
                    }
                }
            }

            // Gọi DAL để lưu xuống ổ cứng
            if (coCapNhat)
            {
                _dal.LuuFile(filePath, docToSave);
                return true;
            }
            return false;
        }
    }
}