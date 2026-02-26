using DoAnQuanLyTienGui.Data;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace DoAnQuanLyTienGui.Form
{
    public partial class frmGiaoDich : System.Windows.Forms.Form
    {
        QLTGDbcontext context = new QLTGDbcontext();
        bool xulythem = false;
        int id;
        public frmGiaoDich()
        {
            InitializeComponent();
        }
        private void BatTatChucNang(bool giaTri)
        {
            btnLuu.Enabled = giaTri;
            btnLamMoi.Enabled = giaTri;

            btnThem.Enabled = !giaTri;
            btnSua.Enabled = !giaTri;
            btnXoa.Enabled = !giaTri;

            txtMaGD.Enabled = giaTri;
            txtSoTien.Enabled = giaTri;
            dtpNgayGD.Enabled = giaTri;

            cboLoaiGD.Enabled = giaTri;
            cboNhanVien.Enabled = giaTri;
            txtMaSo.Enabled = giaTri;
        }
        private void LoadComboboxNhanVien()
        {
            var dsNV = context.NhanVien
                              .Select(n => new { n.Id, n.TenNV })
                              .ToList();

            cboNhanVien.DataSource = dsNV;
            cboNhanVien.DisplayMember = "TenNV";
            cboNhanVien.ValueMember = "Id";

            if (dsNV.Count > 0)
                cboNhanVien.SelectedIndex = 0;
        }
        private void LoadLoaiGiaoDich()
        {
            var loaiGD = context.LoaiGiaoDich
                                .Select(l => new
                                {
                                    l.Id,
                                    l.TenLoai
                                })
                                .ToList();

            cboLoaiGD.DataSource = loaiGD;
            cboLoaiGD.DisplayMember = "TenLoai";
            cboLoaiGD.ValueMember = "Id";

            if (loaiGD.Count > 0)
                cboLoaiGD.SelectedIndex = 0;
        }



        private void frmGiaoDich_Load(object sender, EventArgs e)
        {
            LoadLoaiGiaoDich();        // Đổ Gửi – Rút vào ComboBox
            LoadComboboxNhanVien();   // Đổ danh sách nhân viên

            dgvGiaoDich.AutoGenerateColumns = true;
            dgvGiaoDich.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;

            this.ActiveControl = btnThem;
            BatTatChucNang(false);

            // LẤY DỮ LIỆU GIAO DỊCH + JOIN LOẠI & NHÂN VIÊN
            dgvGiaoDich.Columns.Clear();
            var data = context.GiaoDich
                .Select(g => new
                {
                    g.Id,
                    g.MaGD,
                    g.NgayGD,
                    g.SoTien,

                    // Lấy mã sổ tiết kiệm
                    MaSo = g.SoTietKiem.MaSo,

                    // Lấy tên loại GD
                    LoaiGiaoDich = g.LoaiGiaoDich.TenLoai,

                    // Lấy tên NV
                    NhanVien = g.NhanVien.TenNV
                })
                .ToList();

            dgvGiaoDich.DataSource = data;
            dgvGiaoDich.Columns["Id"].Width = 35;
            dgvGiaoDich.Columns["MaGD"].Width = 60;



            // Format
            if (dgvGiaoDich.Columns.Contains("SoTien"))
            {
                dgvGiaoDich.Columns["SoTien"].DefaultCellStyle.Format = "#,##0 VND";
            }

            if (dgvGiaoDich.Columns.Contains("NgayGD"))
            {
                dgvGiaoDich.Columns["NgayGD"].DefaultCellStyle.Format = "dd/MM/yyyy";
            }


            // CLEAR BINDINGS
            txtMaGD.DataBindings.Clear();
            txtSoTien.DataBindings.Clear();
            dtpNgayGD.DataBindings.Clear();
            cboLoaiGD.DataBindings.Clear();
            txtMaSo.DataBindings.Clear();
            cboNhanVien.DataBindings.Clear();

            // BIND LẠI
            txtMaGD.DataBindings.Add("Text", data, "MaGD");
            txtSoTien.DataBindings.Add("Text", data, "SoTien");
            dtpNgayGD.DataBindings.Add("Value", data, "NgayGD");

            // ComboBox → BIND VALUE ID
            cboLoaiGD.DataBindings.Add("Text", data, "LoaiGiaoDich");
            cboNhanVien.DataBindings.Add("Text", data, "NhanVien");

        }


        private void btnThem_Click(object sender, EventArgs e)
        {
            xulythem = true;
            BatTatChucNang(true);

            LoadLoaiGiaoDich();

            // Chỉ clear DataBindings, KHÔNG đụng tới DataSource
            txtMaGD.DataBindings.Clear();
            txtSoTien.DataBindings.Clear();
            dtpNgayGD.DataBindings.Clear();
            cboNhanVien.DataBindings.Clear();

            // Reset dữ liệu nhập
            txtMaGD.Clear();
            txtSoTien.Clear();
            dtpNgayGD.Value = DateTime.Now;

            // Set combobox mặc định
            if (cboLoaiGD.Items.Count > 0)
                cboLoaiGD.SelectedIndex = 0;

            if (cboNhanVien.Items.Count > 0)
                cboNhanVien.SelectedIndex = 0;
        }


        private void btnSua_Click(object sender, EventArgs e)
        {
            if (dgvGiaoDich.CurrentRow == null)
                return;

            xulythem = false;
            BatTatChucNang(true);

            // Lấy ID giao dịch đang chọn
            id = Convert.ToInt32(dgvGiaoDich.CurrentRow.Cells["Id"].Value);
        }

        private void dgvGiaoDich_RowPostPaint(object sender, DataGridViewRowPostPaintEventArgs e)
        {
            dgvGiaoDich.Rows[e.RowIndex].Cells["STT"].Value = (e.RowIndex + 1).ToString();
        }

        private void btnXoa_Click(object sender, EventArgs e)
        {
            if (dgvGiaoDich.CurrentRow == null)
            {
                MessageBox.Show("Vui lòng chọn giao dịch cần xóa!");
                return;
            }

            if (MessageBox.Show("Bạn có chắc muốn xóa giao dịch này?",
                                "Xác nhận",
                                MessageBoxButtons.YesNo,
                                MessageBoxIcon.Question) == DialogResult.No)
                return;

            try
            {
                // ⭐ Lấy ID giao dịch từ DGV
                int id = Convert.ToInt32(dgvGiaoDich.CurrentRow.Cells["Id"].Value);

                using (var db = new QLTGDbcontext())
                {
                    // ⭐ Lấy giao dịch
                    var gd = db.GiaoDich.FirstOrDefault(g => g.Id == id);
                    if (gd == null)
                    {
                        MessageBox.Show("Không tìm thấy giao dịch!");
                        return;
                    }

                    // ⭐ Lấy sổ tiết kiệm tương ứng
                    var stk = db.SoTietKiem.FirstOrDefault(s => s.Id == gd.SoTietKiemId);
                    if (stk == null)
                    {
                        MessageBox.Show("Không tìm thấy sổ tiết kiệm!");
                        return;
                    }

                    // ⭐ Trừ số dư
                    stk.SoTien -= gd.SoTien;

                    // ⭐ Xóa giao dịch
                    db.GiaoDich.Remove(gd);

                    // ⭐ Lưu thay đổi
                    db.SaveChanges();
                }

                MessageBox.Show("Xóa giao dịch thành công! Số dư đã được cập nhật.");

                frmGiaoDich_Load(sender, e); // Reload DGV

            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi: " + ex.Message);
            }
        }

        private void btnLamMoi_Click(object sender, EventArgs e)
        {
            txtMaGD.Clear();
            txtSoTien.Clear();
            txtMaSo.Clear();
            dtpNgayGD.Value = DateTime.Now;
            cboLoaiGD.SelectedIndex = 0;
            cboNhanVien.SelectedIndex = 0;
        }

        private void btnLuu_Click(object sender, EventArgs e)
        {
            // ==== KIỂM TRA DỮ LIỆU ====
            if (string.IsNullOrWhiteSpace(txtMaGD.Text))
            {
                MessageBox.Show("Vui lòng nhập mã giao dịch!", "Lỗi");
                return;
            }

            if (string.IsNullOrWhiteSpace(txtMaSo.Text))
            {
                MessageBox.Show("Vui lòng nhập mã sổ tiết kiệm!", "Lỗi");
                return;
            }


            var gdich = new GiaoDich();
            if (cboLoaiGD.SelectedIndex == -1)
            {
                MessageBox.Show("Bạn chưa chọn loại giao dịch!");
                return;
            }
            gdich.LoaiGiaoDichId = (int)cboLoaiGD.SelectedValue;

            if (cboNhanVien.SelectedValue == null)
            {
                MessageBox.Show("Vui lòng chọn nhân viên!");
                return;
            }

            // Lấy nhân viên
            int nvId = (int)cboNhanVien.SelectedValue;

            // ====== TÌM SỔ TIẾT KIỆM ======
            var so = context.SoTietKiem.FirstOrDefault(x => x.MaSo == txtMaSo.Text);

            if (so == null)
            {
                MessageBox.Show("Mã sổ tiết kiệm không tồn tại!", "Lỗi");
                return;
            }

            // ====== THÊM ======
            if (xulythem)
            {
                var gd = new GiaoDich
                {
                    MaGD = txtMaGD.Text,
                    NgayGD = dtpNgayGD.Value,
                    SoTien = decimal.Parse(txtSoTien.Text),
                    SoTietKiemId = so.Id,
                    LoaiGiaoDichId = (int)cboLoaiGD.SelectedValue,
                    NhanVienId = nvId
                };

                context.GiaoDich.Add(gd);
            }
            else // ====== SỬA ======
            {
                var gd = context.GiaoDich.Find(id);
                if (gd == null)
                {
                    MessageBox.Show("Không tìm thấy giao dịch!", "Lỗi");
                    return;
                }

                gd.MaGD = txtMaGD.Text;
                gd.NgayGD = dtpNgayGD.Value;
                gd.SoTien = decimal.Parse(txtSoTien.Text);
                gd.LoaiGiaoDichId = (int)cboLoaiGD.SelectedValue;
                gd.NhanVienId = nvId;
            }

            context.SaveChanges();
            MessageBox.Show("Lưu thành công!");

            frmGiaoDich_Load(sender, e);
        }
      
    }
}
