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
    public partial class frmSoTietKiem : System.Windows.Forms.Form
    {
        QLTGDbcontext context = new QLTGDbcontext();
        bool xulythem = false;
        int id;
        public frmSoTietKiem()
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

            txtMaSo.Enabled = giaTri;
            txtSoTien.Enabled = giaTri;
            txtKyHan.Enabled = giaTri;
            txtLaiSuat.Enabled = giaTri;
            dtpNgayMo.Enabled = giaTri;
            cboKhachHang.Enabled = giaTri;
        }
        private void LoadComboboxKhachHang()
        {
            var dsKH = context.KhachHang
                              .Select(k => new { k.Id, k.TenKH })
                              .ToList();

            cboKhachHang.DataSource = dsKH;
            cboKhachHang.DisplayMember = "TenKH";
            cboKhachHang.ValueMember = "Id";
        }


        private void frmSoTietKiem_Load(object sender, EventArgs e)
        {
            dgvSoTietKiem.AutoGenerateColumns = true;
            dgvSoTietKiem.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            this.ActiveControl = btnThem;
            BatTatChucNang(false);

            // ======== LOAD COMBOBOX KHÁCH HÀNG ==========
            LoadComboboxKhachHang();

            // ========= LOAD DỮ LIỆU SỔ TIẾT KIỆM ==========
            var dsSTK = context.SoTietKiem
                    .Include(x => x.KhachHang)
                    .ToList();
            BindingSource binding = new BindingSource();
            binding.DataSource = dsSTK;
            dgvSoTietKiem.DataSource = binding;

            // TÙY CHỈNH ĐỘ RỘNG CỘT
            dgvSoTietKiem.Columns["TenKhachHang"].AutoSizeMode = DataGridViewAutoSizeColumnMode.AllCells;
            dgvSoTietKiem.Columns["SoTien"].AutoSizeMode = DataGridViewAutoSizeColumnMode.AllCells;
            dgvSoTietKiem.Columns["Id"].Width = 25;
            dgvSoTietKiem.Columns["MaSo"].Width = 38;
            dgvSoTietKiem.Columns["NgayMoSo"].Width = 75;
            dgvSoTietKiem.Columns["SoTien"].Width = 75;
            dgvSoTietKiem.Columns["SoTien"].DefaultCellStyle.Format = "#,##0 VND";
            dgvSoTietKiem.Columns["LaiSuat"].DefaultCellStyle.Format = "0.00'%'";
            dgvSoTietKiem.CellFormatting += (s, e) =>
            {
                if (dgvSoTietKiem.Columns[e.ColumnIndex].Name == "KyHan" && e.Value != null)
                {
                    e.Value = e.Value + " tháng";
                    e.FormattingApplied = true;
                }
            };


            // ẨN CÁC CỘT KHÔNG CẦN
            if (dgvSoTietKiem.Columns["GiaoDich"] != null)
                dgvSoTietKiem.Columns["GiaoDich"].Visible = false;

            if (dgvSoTietKiem.Columns["KhachHang"] != null)
                dgvSoTietKiem.Columns["KhachHang"].Visible = false;

            // ========== BINDING VÀO TEXTBOX ==========
            txtMaSo.DataBindings.Clear();
            txtSoTien.DataBindings.Clear();
            txtKyHan.DataBindings.Clear();
            txtLaiSuat.DataBindings.Clear();
            dtpNgayMo.DataBindings.Clear();
            cboKhachHang.DataBindings.Clear();

            txtMaSo.DataBindings.Add("Text", binding, "MaSo");
            txtSoTien.DataBindings.Add("Text", binding, "SoTien");
            txtKyHan.DataBindings.Add("Text", binding, "KyHan");
            txtLaiSuat.DataBindings.Add("Text", binding, "LaiSuat");
            dtpNgayMo.DataBindings.Add("Value", binding, "NgayMoSo");

        }

        private void btnThem_Click(object sender, EventArgs e)
        {
            xulythem = true;
            BatTatChucNang(true);

            txtMaSo.DataBindings.Clear();
            txtSoTien.DataBindings.Clear();
            txtKyHan.DataBindings.Clear();
            txtLaiSuat.DataBindings.Clear();
            dtpNgayMo.DataBindings.Clear();
            cboKhachHang.DataBindings.Clear();

            txtMaSo.Clear();
            txtSoTien.Clear();
            txtKyHan.Clear();
            txtLaiSuat.Clear();
        }

        private void btnSua_Click(object sender, EventArgs e)
        {
            xulythem = false;
            BatTatChucNang(true);

            id = Convert.ToInt32(dgvSoTietKiem.CurrentRow.Cells["Id"].Value.ToString());
        }

        private void btnXoa_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("Xóa sổ tiết kiệm này?", "Xóa",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                id = Convert.ToInt32(dgvSoTietKiem.CurrentRow.Cells["Id"].Value.ToString());
                var stk = context.SoTietKiem.Find(id);
                if (stk != null)
                {
                    context.SoTietKiem.Remove(stk);
                    context.SaveChanges();
                }

                frmSoTietKiem_Load(sender, e);
            }
        }

        private void btnLuu_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtMaSo.Text))
            {
                MessageBox.Show("Vui lòng nhập mã số!", "Lỗi");
                return;
            }
            if (cboKhachHang.SelectedValue == null)
            {
                MessageBox.Show("Vui lòng chọn khách hàng!", "Lỗi");
                return;
            }

            int khId = (int)cboKhachHang.SelectedValue;  // Lấy đúng Id khách hàng

            if (xulythem)
            {
                // 1 khách hàng chỉ có 1 sổ tiết kiệm → kiểm tra tồn tại
                var tonTai = context.SoTietKiem.FirstOrDefault(x => x.Id == khId);
                if (tonTai != null)
                {
                    MessageBox.Show("Khách hàng này đã có sổ tiết kiệm!");
                    return;
                }
                var stkiem = new SoTietKiem
                {
                    Id = khId,  // Vì Id = KhachHang.Id (1–1)
                    MaSo = txtMaSo.Text,
                    SoTien = decimal.Parse(txtSoTien.Text),
                    KyHan = int.Parse(txtKyHan.Text),
                    LaiSuat = decimal.Parse(txtLaiSuat.Text),
                    NgayMoSo = dtpNgayMo.Value
                };

                context.SoTietKiem.Add(stkiem);
            }
            else
            {
                var stkiem = context.SoTietKiem.Find(id);
                if (stkiem == null)
                {
                    MessageBox.Show("Không tìm thấy sổ để cập nhật!");
                    return;
                }

                stkiem.MaSo = txtMaSo.Text;
                stkiem.SoTien = decimal.Parse(txtSoTien.Text);
                stkiem.KyHan = int.Parse(txtKyHan.Text);
                stkiem.LaiSuat = decimal.Parse(txtLaiSuat.Text);
                stkiem.NgayMoSo = dtpNgayMo.Value;

                // KHÔNG CHO ĐỔI KHÁCH HÀNG (1–1)
            }

            context.SaveChanges();
            MessageBox.Show("Lưu thành công!");
            frmSoTietKiem_Load(sender, e);
        }


        private void btnLamMoi_Click(object sender, EventArgs e)
        {
            txtKyHan.Text = "";
            txtLaiSuat.Text = "";
            txtSoTien.Text = "";
            txtMaSo.Text = "";
            dtpNgayMo.Value = DateTime.Now;
            cboKhachHang.SelectedIndex = 0;
        }

        private void txtSoTien_TextChanged(object sender, EventArgs e)
        {
            if (txtSoTien.Text == "")
                return;

            // Lấy vị trí con trỏ
            int selectionStart = txtSoTien.SelectionStart;

            // Bỏ format cũ
            string text = txtSoTien.Text.Replace(",", "");

            // Chỉ cho phép số
            if (!decimal.TryParse(text, out decimal value))
                return;

            // Format lại
            txtSoTien.Text = value.ToString("N0");

            // Đặt lại con trỏ cuối text
            txtSoTien.SelectionStart = txtSoTien.Text.Length;
        }
    }
}
