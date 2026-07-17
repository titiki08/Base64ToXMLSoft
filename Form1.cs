using DevExpress.XtraTab;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Windows.Forms;
using Base64ToXMLSoft.BLL;
using Base64ToXMLSoft.DTO;

namespace Base64ToXMLSoft
{
    public partial class Form1 : Form
    {
        private readonly XmlBLL _bll;
        private HoSoDTO _currentHoSo; // Biến toàn cục lưu trạng thái DTO hiện tại

        public Form1()
        {
            InitializeComponent();
            _bll = new XmlBLL();
            xtraTabControl1.SelectedPageChanged += xtraTabControl1_SelectedPageChanged;
        }

        // --- NÚT CHỌN FILE ---
        private void btnChooseFile_Click(object sender, EventArgs e)
        {
            using (OpenFileDialog ofd = new OpenFileDialog { Filter = "XML files (*.xml)|*.xml|All files (*.*)|*.*" })
            {
                if (ofd.ShowDialog() == DialogResult.OK) txtFilePath.Text = ofd.FileName;
            }
        }

        // --- NÚT BẮT ĐẦU (LOAD) ---
        private void btnStart_Click(object sender, EventArgs e)
        {
            string filePath = txtFilePath.Text.Trim();
            if (string.IsNullOrEmpty(filePath) || !File.Exists(filePath))
            {
                MessageBox.Show("Vui lòng chọn file hợp lệ!", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                // Giao việc đọc và giải mã cho BLL
                _currentHoSo = _bll.XuLyDocFileXml(filePath);

                // Cập nhật lên UI
                xtraTabControl1.SelectedTabPageIndex = 0;
                HienThiDuLieuLenTab(xtraTabControl1.SelectedTabPage);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi bóc tách dữ liệu: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // --- NÚT CẬP NHẬT (SAVE) ---
        private void btnUpdate_Click(object sender, EventArgs e)
        {
            if (_currentHoSo == null || string.IsNullOrEmpty(_currentHoSo.ThongTinGoc))
            {
                MessageBox.Show("Chưa có dữ liệu gốc để cập nhật. Vui lòng Bắt đầu trước!", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                // 1. Gom toàn bộ dữ liệu mới từ UI (Quét qua các tab)
                Dictionary<string, string> duLieuMoiTuUI = new Dictionary<string, string>();

                foreach (XtraTabPage tab in xtraTabControl1.TabPages)
                {
                    string tenTab = tab.Text.Replace(" ", "").ToUpper();
                    if (tenTab == "THÔNGTIN" || tenTab == "THONGTIN") continue;

                    string noiDung = LayChuTuTabTheoTen(tenTab);
                    if (!string.IsNullOrWhiteSpace(noiDung))
                    {
                        duLieuMoiTuUI[tenTab] = noiDung;
                    }
                }

                // 2. Đẩy xuống BLL để xử lý mã hóa và lưu
                bool isSuccess = _bll.XuLyCapNhatFile(txtFilePath.Text.Trim(), _currentHoSo.ThongTinGoc, duLieuMoiTuUI);

                if (isSuccess)
                {
                    MessageBox.Show("Đã đóng gói Base64 và cập nhật thành công vào file XML!", "Thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    // Nạp lại file để reset UI
                    btnStart_Click(null, null);
                }
                else
                {
                    MessageBox.Show("Không tìm thấy nội dung hợp lệ để cập nhật.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi lưu file: " + ex.Message, "Lỗi Hệ Thống", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // --- CÁC HÀM HỖ TRỢ XỬ LÝ GIAO DIỆN (GUI LOGIC) ---
        private void xtraTabControl1_SelectedPageChanged(object sender, TabPageChangedEventArgs e)
        {
            HienThiDuLieuLenTab(e.Page);
        }

        private void HienThiDuLieuLenTab(XtraTabPage selectedTab)
        {
            if (selectedTab == null || _currentHoSo == null) return;

            string tenTab = selectedTab.Text.Replace(" ", "").ToUpper();
            if (tenTab == "THÔNGTIN" || tenTab == "THONGTIN") tenTab = "THONGTIN";

            string duLieu = "";
            if (tenTab == "THONGTIN")
            {
                duLieu = _currentHoSo.ThongTinGoc;
            }
            else
            {
                duLieu = _currentHoSo.DuLieuCacTab.ContainsKey(tenTab)
                    ? _currentHoSo.DuLieuCacTab[tenTab]
                    : $"Hồ sơ này không có dữ liệu cho {selectedTab.Text}";
            }

            // Gán dữ liệu vào control
            Control khung = TimControlTheoTen(selectedTab, "numberLinertb");
            if (khung != null)
            {
                RichTextBox rtb = TimRichTextBoxBenTrong(khung);
                if (rtb != null) rtb.Text = duLieu;
                else khung.Text = duLieu;
            }
            else
            {
                RichTextBox rtbBackup = selectedTab.Controls.OfType<RichTextBox>().FirstOrDefault();
                if (rtbBackup == null)
                {
                    rtbBackup = new RichTextBox { Dock = DockStyle.Fill, ScrollBars = RichTextBoxScrollBars.Both };
                    selectedTab.Controls.Add(rtbBackup);
                }
                rtbBackup.Text = duLieu;
            }
        }

        private string LayChuTuTabTheoTen(string tenTabCanTim)
        {
            foreach (XtraTabPage tab in xtraTabControl1.TabPages)
            {
                string cleanName = tab.Text.Replace(" ", "").ToUpper();
                if (cleanName == tenTabCanTim)
                {
                    var rtbList = tab.Controls.OfType<RichTextBox>();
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

        private Control TimControlTheoTen(Control parent, string prefixName)
        {
            foreach (Control ctrl in parent.Controls)
            {
                if (ctrl.Name.ToLower().StartsWith(prefixName.ToLower())) return ctrl;
                Control found = TimControlTheoTen(ctrl, prefixName);
                if (found != null) return found;
            }
            return null;
        }

        private RichTextBox TimRichTextBoxBenTrong(Control parent)
        {
            foreach (Control ctrl in parent.Controls)
            {
                if (ctrl is RichTextBox box) return box;
                if (ctrl.Controls.Count > 0)
                {
                    RichTextBox found = TimRichTextBoxBenTrong(ctrl);
                    if (found != null) return found;
                }
            }
            return null;
        }

        private void txtFilePath_TextChanged(object sender, EventArgs e)
        {

        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }
    }
}