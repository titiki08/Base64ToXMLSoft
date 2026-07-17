using System.Collections.Generic;

namespace Base64ToXMLSoft.DTO
{
    public class HoSoDTO
    {
        // Chứa toàn bộ sườn XML gốc (dùng cho tab Thông Tin và làm gốc để lưu)
        public string ThongTinGoc { get; set; }

        // Chứa dữ liệu chi tiết của từng tab (Key: XML1, Value: Nội dung đã giải mã)
        public Dictionary<string, string> DuLieuCacTab { get; set; }

        public HoSoDTO()
        {
            DuLieuCacTab = new Dictionary<string, string>();
        }
    }
}