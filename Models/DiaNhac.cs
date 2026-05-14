using System.ComponentModel.DataAnnotations;

namespace ExamWeb_DangNguyenDuyKhanh.Models
{
    public class DiaNhac
    {
        public int Id { get; set; }
        [StringLength(250)]
        [Required(ErrorMessage = "Tựa CD không được để trống.")]
        public string TuaCD { get; set; }
        [StringLength(50)]
        [Required(ErrorMessage = "Tên nghệ sĩ không được để trống.")]
        public string NgheSi { get; set; }
        public bool TrongNuoc { get; set; }
        [Required(ErrorMessage = "Giá bán không được để trống.")]
        [Range(0.01, double.MaxValue, ErrorMessage = "Giá bán phải lớn hơn 0.")]
        public double GiaBan { get; set; }
        [Required(ErrorMessage = "Số lượng không được để trống.")]
        [Range(1,200, ErrorMessage = "Số lượng phải là số nguyên dương từ 1 đến 200.")]
        public int SoLuong { get; set; }
    }
}
