using DoAnQuanLyTienGui.Data;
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
    public partial class frmRutTien : System.Windows.Forms.Form
    {
        public frmRutTien()
        {
            InitializeComponent();
        }

        private void btnTimKiem_Click(object sender, EventArgs e)
        {
            if (!int.TryParse(txtMaSo.Text.Trim(), out int maSo))
            {
                MessageBox.Show("Mã sổ không hợp lệ!");
                return;
            }

            using (var db = new QLTGDbcontext())
            {
                var stk = db.SoTietKiem.FirstOrDefault(x => x.Id == maSo);

                if (stk == null)
                {
                    MessageBox.Show("Không tìm thấy sổ tiết kiệm!");
                    return;
                }

                txtLaiSuat.Text = stk.LaiSuat.ToString();
                txtKyHan.Text = stk.KyHan.ToString();
                txtSoDu.Text = stk.SoTien.ToString("N0");
                dtpNgayGD.Value = DateTime.Now;

                // Chỉ cho xem, không chỉnh sửa
                txtLaiSuat.ReadOnly = true;
                txtKyHan.ReadOnly = true;
                txtSoDu.ReadOnly = true;

                // Cho nhập số tiền rút
                txtSoTienRut.ReadOnly = false;

                // Load nhân viên
                cboNhanVien.DataSource = db.NhanVien.ToList();
                cboNhanVien.DisplayMember = "TenNV";
                cboNhanVien.ValueMember = "Id";
            }
        }

        private void btnRutTien_Click(object sender, EventArgs e)
        {
            if (!int.TryParse(txtMaSo.Text.Trim(), out int maSo))
            {
                MessageBox.Show("Mã sổ không hợp lệ!");
                return;
            }

            if (!decimal.TryParse(txtSoTienRut.Text.Replace(",", ""), out decimal soTienRut))
            {
                MessageBox.Show("Số tiền rút không hợp lệ!");
                return;
            }

            using (var db = new QLTGDbcontext())
            {
                var stk = db.SoTietKiem.FirstOrDefault(x => x.Id == maSo);

                if (stk == null)
                {
                    MessageBox.Show("Không tìm thấy sổ tiết kiệm!");
                    return;
                }

                if (soTienRut <= 0)
                {
                    MessageBox.Show("Số tiền rút phải lớn hơn 0!");
                    return;
                }

                if (soTienRut > stk.SoTien)
                {
                    MessageBox.Show("Số dư không đủ để rút!");
                    return;
                }

                // Trừ tiền khỏi sổ tiết kiệm
                stk.SoTien -= soTienRut;

                // Lấy loại giao dịch "Rút tiền"
                var loaiGD = db.LoaiGiaoDich.FirstOrDefault(x => x.TenLoai == "Rút tiền");
                if (loaiGD == null)
                {
                    MessageBox.Show("Không tìm thấy loại giao dịch 'Rút tiền'!");
                    return;
                }

                // Tạo giao dịch mới
                GiaoDich gd = new GiaoDich
                {
                    MaGD = Guid.NewGuid().ToString("N"), // hoặc bạn tự tạo
                    NgayGD = dtpNgayGD.Value,
                    SoTien = soTienRut,
                    SoTietKiemId = stk.Id,
                    LoaiGiaoDichId = loaiGD.Id,
                    NhanVienId = (int)cboNhanVien.SelectedValue
                };

                db.GiaoDich.Add(gd);
                db.SaveChanges();

                // Cập nhật lại số dư trên giao diện
                txtSoDu.Text = stk.SoTien.ToString("N0");

                MessageBox.Show("Rút tiền thành công!\nSố dư còn lại: " +
                                stk.SoTien.ToString("N0") + " VND");
            }
        }

        private void btnThoat_Click(object sender, EventArgs e)
        {
            this.Close();
        }
        // Tự động định dạng số tiền khi nhập
        private void txtSoTienRut_TextChanged(object sender, EventArgs e)
        {
            if (txtSoTienRut.Text == "")
                return;

            string s = txtSoTienRut.Text.Replace(",", "").Replace(".", "");

            if (decimal.TryParse(s, out decimal value))
            {
                txtSoTienRut.Text = string.Format("{0:N0}", value);
                txtSoTienRut.SelectionStart = txtSoTienRut.Text.Length;
            }
        }
        // Chỉ cho phép nhập số 
        private void txtSoTienRut_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsDigit(e.KeyChar) && !char.IsControl(e.KeyChar))
                e.Handled = true;
        }

        // Làm mờ các thông tin sau khi tìm kiếm để tránh chỉnh sửa
        private void SetThongTinReadOnly()
        {
            txtLaiSuat.ReadOnly = true;
            txtKyHan.ReadOnly = true;
            txtSoDu.ReadOnly = true;
            dtpNgayGD.Enabled = false;

            txtLaiSuat.BackColor = Color.White;
            txtKyHan.BackColor = Color.White;
            txtSoDu.BackColor = Color.White;
        }
        private void btnLamMoi_Click(object sender, EventArgs e)
        {
            txtMaSo.Clear();
            txtLaiSuat.Clear();
            txtKyHan.Clear();
            txtSoDu.Clear();
            txtSoTienRut.Clear();

            txtLaiSuat.ReadOnly = true;
            txtKyHan.ReadOnly = true;
            txtSoDu.ReadOnly = true;
            txtSoTienRut.ReadOnly = true;

            cboNhanVien.DataSource = null;
        }
    }
}
