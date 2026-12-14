using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

public class NhanVienWSDTO
{
    [JsonPropertyName("maNhanVien")]
    [Range(1, int.MaxValue, ErrorMessage = "Mã nhân viên phải là số nguyên lớn hơn 0")]
    public int MaNhanVien { get; set; }

    [JsonPropertyName("tenNhanVien")]
    [Required(ErrorMessage = "Tên nhân viên không được để trống")]
    [RegularExpression(@"^[\p{L}\s]+$", ErrorMessage = "Tên chỉ được chứa chữ và khoảng trắng")]
    public string TenNhanVien { get; set; } = "";

    [JsonPropertyName("chucVu")]
    [Required(ErrorMessage = "Vui lòng chọn chức vụ")]
    public string ChucVu { get; set; } = "";

    [JsonPropertyName("heSoChucVu")]
    public double HeSoChucVu { get; set; }

    [JsonPropertyName("luongCoBan")]
    [Range(1000000.0, 20000000.0, ErrorMessage = "Lương cơ bản phải từ 1.000.000 đến 20.000.000")]
    public double LuongCoBan { get; set; }

    [JsonPropertyName("soGioLamTrongThang")]
    [Range(80.0, 200.0, ErrorMessage = "Số giờ làm trong tháng phải từ 80 đến 200")]
    public double SoGioLamTrongThang { get; set; }
}
