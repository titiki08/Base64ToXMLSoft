using DevExpress.XtraTab;
using System;
using System.Collections.Generic; // Thêm thư viện để dùng Dictionary (Từ điển)
using System.IO;
using System.Windows.Forms;
using System.Xml.Linq; // Thư viện cực mạnh để bóc tách thẻ XML
namespace Base64ToXMLSoft
{
    public partial class Form1 : Form
    {
        private Dictionary<string, string> duLieuCacTab = new Dictionary<string, string>();

        public Form1()
        {
            InitializeComponent();

            // Đăng ký sự kiện chuyển tab chuẩn của DevExpress
            xtraTabControl1.SelectedPageChanged += xtraTabControl1_SelectedPageChanged;
        }

        private void btnChooseFile_Click(object sender, EventArgs e)
        {
            using (OpenFileDialog ofd = new OpenFileDialog())
            {
                ofd.Filter = "XML files (*.xml)|*.xml|All files (*.*)|*.*";
                ofd.Title = "Chọn file XML";

                if (ofd.ShowDialog() == DialogResult.OK)
                {
                    txtFilePath.Text = ofd.FileName;
                }
            }
        }


        private void xtraTabControl1_SelectedPageChanged(object sender, TabPageChangedEventArgs e)
        {
            // e.Page trả về đúng cái XtraTabPage mà người dùng vừa click vào
            HienThiDuLieuLenTab(e.Page);
        }
        // --- 1. HÀM XỬ LÝ CHÍNH KHI ĐỔI TAB ---
        private void HienThiDuLieuLenTab(DevExpress.XtraTab.XtraTabPage selectedTab)
        {
            if (selectedTab == null) return;

            // Chuẩn hóa tên tab để làm chìa khóa (VD: XML1, XML2)
            string tenTab = selectedTab.Text.Replace(" ", "").ToUpper();
            if (tenTab == "THÔNGTIN" || tenTab == "THONGTIN")
                tenTab = "THONGTIN";

            // Lấy dữ liệu XML đã giải mã
            string duLieu = duLieuCacTab.ContainsKey(tenTab)
                ? duLieuCacTab[tenTab]
                : $"Hồ sơ này không có dữ liệu cho {selectedTab.Text}";

            // TÌM THEO TÊN: Tìm control có tên bắt đầu bằng "numberLinertb"
            Control khungHienThiCuaBan = TimControlTheoTen(selectedTab, "numberLinertb");

            if (khungHienThiCuaBan != null)
            {
                // Tìm lõi RichTextBox bên trong khung của bạn để bơm dữ liệu vào
                RichTextBox rtbLoi = TimRichTextBoxBenTrong(khungHienThiCuaBan);

                if (rtbLoi != null)
                {
                    rtbLoi.Text = duLieu;
                }
                else
                {
                    // Nếu không tìm thấy lõi, thử gán thẳng vào khung
                    khungHienThiCuaBan.Text = duLieu;
                }
            }
            else
            {
                // DỰ PHÒNG: Nếu tab này bạn quên chưa kéo numberLinertb vào, code tự sinh ra 1 cái
                RichTextBox rtbBackup = selectedTab.Controls.OfType<RichTextBox>().FirstOrDefault();
                if (rtbBackup == null)
                {
                    rtbBackup = new RichTextBox { Dock = DockStyle.Fill, ScrollBars = RichTextBoxScrollBars.Both };
                    selectedTab.Controls.Add(rtbBackup);
                }
                rtbBackup.Text = duLieu;
            }
        }

        // --- 2. HÀM QUÉT TÌM THEO TÊN (numberLinertb1, 2, 3...) ---
        private Control TimControlTheoTen(Control parent, string prefixName)
        {
            foreach (Control ctrl in parent.Controls)
            {
                // Chỉ cần tên bắt đầu bằng "numberLinertb" (không phân biệt hoa thường) là tóm ngay
                if (ctrl.Name.ToLower().StartsWith(prefixName.ToLower()))
                    return ctrl;

                // Đệ quy: Chui sâu vào các lớp bên trong để tìm
                Control found = TimControlTheoTen(ctrl, prefixName);
                if (found != null) return found;
            }
            return null;
        }

        // --- 3. HÀM MÓC VÀO LÕI ĐỂ BƠM CHỮ ---
        private RichTextBox TimRichTextBoxBenTrong(Control parent)
        {
            foreach (Control ctrl in parent.Controls)
            {
                if (ctrl is RichTextBox)
                    return (RichTextBox)ctrl;

                if (ctrl.Controls.Count > 0)
                {
                    RichTextBox found = TimRichTextBoxBenTrong(ctrl);
                    if (found != null) return found;
                }
            }
            return null;
        }

        private void btnStart_Click(object sender, EventArgs e)
        {
            string filePath = txtFilePath.Text.Trim();

            if (string.IsNullOrEmpty(filePath) || !File.Exists(filePath))
            {
                MessageBox.Show("Vui lòng chọn một file hợp lệ trước!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                // 1. Đọc nội dung gốc của file
                string rawContent = File.ReadAllText(filePath);
                duLieuCacTab.Clear();

                // 2. Parse XML tổng thể
                XDocument docTongThe;
                try
                {
                    docTongThe = XDocument.Parse(rawContent);
                }
                catch (Exception ex)
                {
                    MessageBox.Show("File gốc không đúng chuẩn XML!\n" + ex.Message, "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                // 3. Tiến hành quét để giải mã Base64 cho các tab XML1, XML2, XML3...
                foreach (var fileHoso in docTongThe.Descendants("FILEHOSO"))
                {
                    string loaiHoSo = fileHoso.Element("LOAIHOSO")?.Value;
                    XElement noiDungNode = fileHoso.Element("NOIDUNGFILE");
                    string noiDungBase64 = noiDungNode?.Value;

                    if (!string.IsNullOrEmpty(loaiHoSo) && !string.IsNullOrEmpty(noiDungBase64))
                    {
                        try
                        {
                            // BƯỚC 1: Lọc sạch khoảng trắng, dấu xuống dòng thừa trong Base64
                            string cleanBase64 = noiDungBase64.Replace(" ", "").Replace("\r", "").Replace("\n", "");

                            // BƯỚC 2: Giải mã
                            byte[] data = Convert.FromBase64String(cleanBase64);
                            string decodedXml = System.Text.Encoding.UTF8.GetString(data);

                            // BƯỚC 3: Xóa ký tự BOM (\uFEFF) tàng hình thường có trong file BHYT
                            if (decodedXml.StartsWith("\uFEFF"))
                            {
                                decodedXml = decodedXml.Substring(1);
                            }

                            // BƯỚC 4: Format làm đẹp (pretty-print) lại cấu trúc XML
                            try
                            {
                                decodedXml = XDocument.Parse(decodedXml).ToString();
                            }
                            catch { /* Bỏ qua nếu cấu trúc XML con bị lỗi, giữ nguyên chuỗi gốc */ }

                            // Lưu dữ liệu đã làm sạch vào tab tương ứng
                            duLieuCacTab[loaiHoSo.ToUpper()] = decodedXml;

                            // BƯỚC 5: CẬP NHẬT TAB "THÔNG TIN" 
                            // Thay thế chuỗi Base64 bằng cấu trúc XML thật để xem tổng thể dễ dàng hơn
                            try
                            {
                                noiDungNode.ReplaceAll(XElement.Parse(decodedXml));
                            }
                            catch
                            {
                                noiDungNode.Value = "\n" + decodedXml + "\n";
                            }
                        }
                        catch (Exception ex)
                        {
                            duLieuCacTab[loaiHoSo.ToUpper()] = "Lỗi giải mã Base64: " + ex.Message;
                        }
                    }
                }

                // 4. Lưu cấu trúc XML tổng thể (đã được thay máu 100% bằng XML thật) vào tab Thông tin
                duLieuCacTab["THONGTIN"] = docTongThe.ToString();

                // 5. Mặc định nhảy về tab "Thông tin" và hiển thị
                xtraTabControl1.SelectedTabPageIndex = 0;
                HienThiDuLieuLenTab(xtraTabControl1.SelectedTabPage);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi đọc file: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            string filePath = txtFilePath.Text.Trim();
            if (string.IsNullOrEmpty(filePath) || !File.Exists(filePath))
            {
                MessageBox.Show("Vui lòng chọn file trước!", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                XDocument doc = XDocument.Load(filePath);
                bool coThayDoi = false;

                // Duyệt qua tất cả các FILEHOSO trong XML
                foreach (var fileHoso in doc.Descendants("FILEHOSO"))
                {
                    string tenTab = fileHoso.Element("LOAIHOSO")?.Value?.ToUpper();
                    if (string.IsNullOrEmpty(tenTab)) continue;

                    // DÙNG CHÍNH HÀM LayChuTuTabTheoTen ĐỂ LẤY DỮ LIỆU
                    string noiDungMoi = LayChuTuTabTheoTen(tenTab);

                    // Chỉ cập nhật nếu có nội dung hợp lệ và là XML
                    if (!string.IsNullOrWhiteSpace(noiDungMoi) && noiDungMoi.Trim().Contains("<"))
                    {
                        byte[] bytes = System.Text.Encoding.UTF8.GetBytes(noiDungMoi.Trim());
                        string base64Moi = Convert.ToBase64String(bytes);

                        fileHoso.Element("NOIDUNGFILE").Value = base64Moi;
                        coThayDoi = true;
                    }
                }

                if (coThayDoi)
                {
                    doc.Save(filePath);
                    MessageBox.Show("Cập nhật thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    btnStart_Click(null, null); // Reload dữ liệu
                }
                else
                {
                    MessageBox.Show("Không tìm thấy nội dung để cập nhật.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        // --- 2. HÀM HỖ TRỢ: CHUYÊN ĐI MÓC DỮ LIỆU TỪ UI (DÁN XUỐNG DƯỚI CÙNG) ---
        private string LayChuTuTabTheoTen(string tenTabCanTim)
        {
            foreach (DevExpress.XtraTab.XtraTabPage tab in xtraTabControl1.TabPages)
            {
                string cleanName = tab.Text.Replace(" ", "").ToUpper();
                if (cleanName == "THÔNGTIN" || cleanName == "THONGTIN") cleanName = "THONGTIN";

                if (cleanName == tenTabCanTim)
                {
                    // Tìm tất cả các RichTextBox trong tab này
                    var rtbList = tab.Controls.OfType<RichTextBox>();

                    // Nếu không thấy, quét sâu vào các UserControl (NumberLineRTB của bạn)
                    if (!rtbList.Any())
                    {
                        foreach (Control ctrl in tab.Controls)
                        {
                            var foundRtb = TimRichTextBoxBenTrong(ctrl);
                            if (foundRtb != null) return foundRtb.Text;
                        }
                    }
                    else
                    {
                        return rtbList.FirstOrDefault().Text;
                    }
                }
            }
            return "";
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }
    }
}
