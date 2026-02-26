using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DoAnQuanLyTienGui.Data;



namespace DoAnQuanLyTienGui.Data
{
    public class SoTietKiem
    {
        [Key, ForeignKey("KhachHang")]
        public int Id { get; set; }     // Id = KhachHang.Id (1-1)

        public string MaSo { get; set; }
        public DateTime NgayMoSo { get; set; }
        public decimal SoTien { get; set; }
        public decimal LaiSuat { get; set; }
        public int KyHan { get; set; }


        // NAVIGATION
        public KhachHang KhachHang { get; set; }

        public ICollection<GiaoDich> GiaoDich { get; set; }

        [NotMapped]
        public string TenKhachHang => KhachHang?.TenKH;
    }


}

