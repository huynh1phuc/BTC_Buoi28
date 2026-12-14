using System.Net.Http;
using System.Net.Http.Json;
using Microsoft.AspNetCore.SignalR;

public class NhanVienHub : Hub
{
    private readonly HttpClient _http;

    // Nâng cao 2: đếm số kết nối đang mở (mỗi trang 1 kết nối).
    // static vì mỗi lần gọi Hub là một đối tượng Hub mới.
    private static int soNguoiOnline = 0;

    public NhanVienHub(IHttpClientFactory f)
        => _http = f.CreateClient("api-nhanvien");

    public async Task GetAllNhanVien()
    {
        var ds = await _http.GetFromJsonAsync<NhanVienWSDTO[]>(
            "QuanLyNhanVienApi/LayDanhSachNhanVien");
        await Clients.All.SendAsync("ReceiveAllNhanVien", ds);
    }

    public async Task GetNhanVienById(int ma)
    {
        var res = await _http.GetAsync(
            $"QuanLyNhanVienApi/LayThongTinNhanVien?maNhanVien={ma}");

        // Bẫy 2: mã không tồn tại thì API trả 404 kèm chuỗi, không phải JSON
        if (!res.IsSuccessStatusCode)
        {
            await Clients.All.SendAsync("NhanVienNotFound", ma);
            return;
        }

        var nv = await res.Content.ReadFromJsonAsync<NhanVienWSDTO>();
        await Clients.All.SendAsync("ReceiveNhanVien", nv);
    }

    // Insert, Update, Delete trả về "" nếu thành công, ngược lại trả về câu báo lỗi cho trang gọi
    public async Task<string> InsertNhanVien(NhanVienWSDTO nv)
    {
        // Kiểm tra trùng mã: API trả 200 nghĩa là mã đã có
        var kiemTra = await _http.GetAsync(
            $"QuanLyNhanVienApi/LayThongTinNhanVien?maNhanVien={nv.MaNhanVien}");
        if (kiemTra.IsSuccessStatusCode)
        {
            return $"Mã nhân viên {nv.MaNhanVien} đã tồn tại, hãy nhập mã khác!";
        }

        var res = await _http.PostAsJsonAsync("QuanLyNhanVienApi/ThemNhanVien", nv);
        if (!res.IsSuccessStatusCode)
        {
            return $"Thêm thất bại (API trả mã {(int)res.StatusCode}).";
        }

        await GetAllNhanVien();
        return "";
    }

    public async Task<string> UpdateNhanVien(NhanVienWSDTO nv)
    {
        var res = await _http.PutAsJsonAsync(
            $"QuanLyNhanVienApi/CapNhatThongTinNhanVien?maNhanVien={nv.MaNhanVien}", nv);

        // Bẫy 2: PUT trả 204 không có body, nên chỉ kiểm tra mã trả về, không đọc JSON
        if (!res.IsSuccessStatusCode)
        {
            return $"Cập nhật thất bại (API trả mã {(int)res.StatusCode}).";
        }

        await GetNhanVienById(nv.MaNhanVien);
        await GetAllNhanVien();
        return "";
    }

    // Bẫy 1: API xoá dùng tham số maSinhVien, không phải maNhanVien
    public async Task<string> DeleteNhanVien(int ma)
    {
        var res = await _http.DeleteAsync(
            $"QuanLyNhanVienApi/XoaNhanVien?maSinhVien={ma}");

        if (!res.IsSuccessStatusCode)
        {
            return $"Xoá nhân viên {ma} thất bại (API trả mã {(int)res.StatusCode}).";
        }

        // Nâng cao 1: báo cho tab đang sửa nhân viên này
        await Clients.All.SendAsync("NhanVienDeleted", ma);
        await GetAllNhanVien();
        return "";
    }

    // Gửi kèm ConnectionId để tab đang gõ bỏ qua bản nháp của chính nó
    public async Task EditingNhanVien(NhanVienWSDTO nv)
    {
        await Clients.All.SendAsync("ReceiveEditingNhanVien",
            Context.ConnectionId, nv);
    }

    public override async Task OnConnectedAsync()
    {
        int so = Interlocked.Increment(ref soNguoiOnline);
        await Clients.All.SendAsync("SoNguoiOnline", so);
        await base.OnConnectedAsync();
    }

    public override async Task OnDisconnectedAsync(Exception? exception)
    {
        int so = Interlocked.Decrement(ref soNguoiOnline);
        await Clients.All.SendAsync("SoNguoiOnline", so);
        await base.OnDisconnectedAsync(exception);
    }
}
