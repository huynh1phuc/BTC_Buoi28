var builder = WebApplication.CreateBuilder(args);

builder.Services.AddRazorPages();
builder.Services.AddServerSideBlazor();

builder.Services.AddHttpClient("api-nhanvien", client =>
{
    client.BaseAddress = new Uri("https://svcy.myclass.vn/api/");
});
builder.Services.AddSignalR();

var app = builder.Build();

app.UseStaticFiles();
app.UseRouting();

app.MapBlazorHub();
app.MapHub<NhanVienHub>("/nhanvien-hub");
app.MapFallbackToPage("/_Host");

app.Run();
