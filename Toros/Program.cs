using System.IO;
using System.Reflection;
using log4net;
using log4net.Config;


var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllersWithViews();
builder.Services.AddScoped<Toros.Services.IIisService, Toros.Services.IisService>();
builder.Services.AddScoped<Toros.Services.IFileViewerService, Toros.Services.FileViewerService>();

var app = builder.Build();

// Host adını log4net pattern'ine aktar
GlobalContext.Properties["log4net:HostName"] = Environment.MachineName;

// log4net.config dosyasını oku ve yapılandır
var logRepository = LogManager.GetRepository(Assembly.GetEntryAssembly());
XmlConfigurator.Configure(logRepository, new FileInfo(Path.Combine(AppContext.BaseDirectory, "log4net.config")));

// Açılış logunu bas
ILog startupLog = LogManager.GetLogger(typeof(Program));
startupLog.Info("Toros is now online. It's show time!");

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseRouting();

app.UseAuthorization();

app.MapStaticAssets();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}")
    .WithStaticAssets();


app.Run();
