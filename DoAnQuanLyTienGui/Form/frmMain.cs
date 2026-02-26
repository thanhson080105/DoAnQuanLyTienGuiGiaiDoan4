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
    public partial class frmMain : System.Windows.Forms.Form
    {
        public frmMain()
        {
            InitializeComponent();
        }

        private void kháchHàngToolStripMenuItem_Click(object sender, EventArgs e)
        {
            this.Hide();               // Ẩn form main
            frmKhachHang kh = new frmKhachHang();
            kh.FormClosed += (s, args) => this.Close();  // Khi form khách hàng đóng → form main đóng theo
            kh.Show();                 // Show bình thường
        }

        private void nhânViênToolStripMenuItem_Click(object sender, EventArgs e)
        {
            this.Hide();
            frmNhanVien nv = new frmNhanVien();
            nv.FormClosed += (s, args) => this.Close();
            nv.Show();
        }

        private void mởSổTiếtKiệmToolStripMenuItem_Click(object sender, EventArgs e)
        {
            this.Hide();
            frmSoTietKiem stk = new frmSoTietKiem();
            stk.FormClosed += (s, args) => this.Close();
            stk.Show();
        }

        private void giaoDịchTổngHợpToolStripMenuItem_Click(object sender, EventArgs e)
        {
            this.Hide();
            frmGiaoDich gd = new frmGiaoDich();
            gd.FormClosed += (s, args) => this.Close();
            gd.Show();
        }

        private void gửiTiềnToolStripMenuItem_Click(object sender, EventArgs e)
        {
            this.Hide();
            frmGuiTien gt = new frmGuiTien();
            gt.FormClosed += (s, args) => this.Close();
            gt.Show();
        }

        private void rútTiềnToolStripMenuItem_Click(object sender, EventArgs e)
        {
            this.Hide();
            frmRutTien rt = new frmRutTien();
            rt.FormClosed += (s, args) => this.Close();
            rt.Show();
        }
    }
}
