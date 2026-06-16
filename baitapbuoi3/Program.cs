using System.Diagnostics;
using System.Text.Json.Serialization;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.EntityFrameworkCore;
using StudentManagement.Data;
using StudentManagement.Models;
using StudentManagement.Repositories;
using StudentManagement.Services;

var projectRoot = FindProjectRoot();
var builder = WebApplication.CreateBuilder(new WebApplicationOptions
{
    Args = args,
    ContentRootPath = projectRoot,
    WebRootPath = Path.Combine(projectRoot, "wwwroot")
});

builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseSqlite(builder.Configuration.GetConnectionString("SchoolDB")));

builder.Services.AddSingleton<IProductRepository, ProductRepository>();
builder.Services.AddScoped<IStudentRepository, StudentRepository>();
builder.Services.AddScoped<IProductService, ProductService>();
builder.Services.AddScoped<IStudentService, StudentService>();
builder.Services.AddHttpContextAccessor();
builder.Services.AddScoped<ICartService, CartService>();
builder.Services.AddSingleton<IQrPaymentService, QrPaymentService>();

builder.Services.AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme)
    .AddCookie(options =>
    {
        options.LoginPath = "/Account/Login";
        options.AccessDeniedPath = "/Account/AccessDenied";
        options.ExpireTimeSpan = TimeSpan.FromHours(8);
    });

builder.Services.AddAuthorization();
builder.Services.AddSession(options =>
{
    options.IdleTimeout = TimeSpan.FromHours(2);
    options.Cookie.HttpOnly = true;
    options.Cookie.IsEssential = true;
});

builder.Services.AddControllersWithViews()
    .AddJsonOptions(o => o.JsonSerializerOptions.ReferenceHandler = ReferenceHandler.IgnoreCycles);

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(c =>
{
    c.SwaggerDoc("v1", new() { Title = "StudentManagement API", Version = "v1" });
});

var app = builder.Build();

using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
    db.Database.Migrate();

    if (!db.Students.Any())
    {
        db.Students.AddRange(
            new Student { Name = "Nguyễn Văn A", Email = "nguyenvana@school.edu.vn", Age = 20 },
            new Student { Name = "Trần Thị B", Email = "tranthib@school.edu.vn", Age = 21 },
            new Student { Name = "Lê Văn C", Email = "levanc@school.edu.vn", Age = 19 },
            new Student { Name = "Phạm Thị D", Email = "phamthid@school.edu.vn", Age = 22 },
            new Student { Name = "Hoàng Văn E", Email = "hoangvane@school.edu.vn", Age = 20 },
            new Student { Name = "Vũ Thị F", Email = "vuthif@school.edu.vn", Age = 18 },
            new Student { Name = "Đặng Văn G", Email = "dangvang@school.edu.vn", Age = 23 }
        );
        db.SaveChanges();
    }
}

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI(c => c.SwaggerEndpoint("/swagger/v1/swagger.json", "StudentManagement API v1"));
}

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();
app.UseRouting();
app.UseSession();
app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();
app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

OpenBrowserWhenStarted(app);

app.Run();

static void OpenBrowserWhenStarted(WebApplication app)
{
    if (!OperatingSystem.IsWindows())
    {
        return;
    }

    app.Lifetime.ApplicationStarted.Register(() =>
    {
        var url = app.Urls.FirstOrDefault(u => u.StartsWith("http://", StringComparison.OrdinalIgnoreCase))
            ?? app.Urls.FirstOrDefault()
            ?? "http://localhost:5000";

        Process.Start(new ProcessStartInfo
        {
            FileName = url,
            UseShellExecute = true
        });
    });
}

static string FindProjectRoot()
{
    foreach (var startPath in new[] { Directory.GetCurrentDirectory(), AppContext.BaseDirectory })
    {
        var current = new DirectoryInfo(startPath);
        while (current != null)
        {
            if (File.Exists(Path.Combine(current.FullName, "baitapbuoi3.csproj"))
                && Directory.Exists(Path.Combine(current.FullName, "wwwroot")))
            {
                return current.FullName;
            }

            current = current.Parent;
        }
    }

    return Directory.GetCurrentDirectory();
}
