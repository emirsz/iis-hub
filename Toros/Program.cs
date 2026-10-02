using System.IO;
using System.Reflection;
using log4net;
using log4net.Config;


var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllersWithViews();
builder.Services.AddScoped<Toros.Services.IIisService, Toros.Services.IisService>();
builder.Services.AddScoped<Toros.Services.IFileViewerService, Toros.Services.FileViewerService>();

var app = builder.Build();

// Host adını log4net pattern'ine aktar
GlobalContext.Properties["log4net:HostName"] = Environment.MachineName;

// log4net.config dosyasını oku ve yapılandır
var entryAssembly = Assembly.GetEntryAssembly() ?? typeof(Program).Assembly;
//var logRepository = LogManager.GetRepository(Assembly.GetEntryAssembly());
var logRepository = LogManager.GetRepository(entryAssembly);
XmlConfigurator.Configure(logRepository, new FileInfo(Path.Combine(AppContext.BaseDirectory, "log4net.config")));

// Açılış logunu bas
ILog startupLog = LogManager.GetLogger(typeof(Program));
startupLog.Info("Toros is now online. It's show time!");
app.UsePathBase("/Toros");
// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}

app.UseHttpsRedirection();

#if NET8_0
app.UseStaticFiles();
#endif

app.UseRouting();

app.UseAuthorization();

//app.MapStaticAssets();

//app.MapControllerRoute(
//    name: "default",
//    pattern: "{controller=Home}/{action=Index}/{id?}")
//    .WithStaticAssets();

#if NET8_0
app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");
#else
app.MapStaticAssets();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}")
    .WithStaticAssets();
#endif


app.Run();
