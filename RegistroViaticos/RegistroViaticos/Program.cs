using RegistroViaticos.Aplicacion.Comun;
using RegistroViaticos.Aplicacion.ContextoComprobante;
using RegistroViaticos.Aplicacion.ContextoReintegro;
using RegistroViaticos.Aplicacion.ContextoUsuario;
using RegistroViaticos.Aplicacion.ContextoViaticos;
using RegistroViaticos.Dominio.Comun;
using RegistroViaticos.Dominio.ContextoComprobante;
using RegistroViaticos.Dominio.ContextoReintegro;
using RegistroViaticos.Dominio.ContextoUsuario;
using RegistroViaticos.Dominio.ContextoViaticos;
using RegistroViaticos.Infraestructura.Comun;
using RegistroViaticos.Infraestructura.ContextoComprobante;
using RegistroViaticos.Infraestructura.ContextoComprobante.AgregadoCLC;
using RegistroViaticos.Infraestructura.ContextoReintegro;
using RegistroViaticos.Infraestructura.ContextoUsuario;
using RegistroViaticos.Infraestructura.ContextoViaticos;

var builder = WebApplication.CreateBuilder(args);

// Configura los servicios
builder.Services.AddDistributedMemoryCache(); // Necesario para usar la sesión en memoria
builder.Services.AddSession(options =>
{
    options.IdleTimeout = TimeSpan.FromMinutes(30); // Tiempo de inactividad antes de que la sesión expire
    options.Cookie.HttpOnly = true;
    options.Cookie.IsEssential = true;
});

// Add services to the container.
builder.Services.AddControllersWithViews();

builder.Services.AddTransient<IAppSettings, AppSettings>();
builder.Services.AddTransient<IFabricaConexionBaseDatos, FabricaConexionBaseDatos>();
builder.Services.AddTransient<IUnidadDeTrabajo, UnidadDeTrabajoSql>();

builder.Services.AddTransient<IRepositorioViaticos, RepositorioViaticosSQL>();
builder.Services.AddTransient<IRepositorioComprobante, RepositorioComprobanteSQL>();
builder.Services.AddTransient<IRepositorioReintegro, RepositorioReintegroSQL>();
builder.Services.AddTransient<IRepositorioCAT_Direccion, RepositorioCAT_DireccionSQL>();
builder.Services.AddTransient<IRepositorioCAT_Capitulo, RepositorioCAT_CapituloSQL>();
builder.Services.AddTransient<IRepositorioConfronta,RepositorioConfrontaSQL>();
builder.Services.AddTransient<IRepositorioCLC,RepositorioCLCSQL>();
builder.Services.AddTransient<IRepositorioUsuario, RepositorioUsuarioSQL>();
builder.Services.AddTransient<IRepositorioRol, RepositorioRolSQL>();

builder.Services.AddTransient<IServicioViaticos, ServicioViaticos>();
builder.Services.AddTransient<IServicioComprobante, ServicioComprobante>();
builder.Services.AddTransient<IServicioReintegro, ServicioReintegro>();
builder.Services.AddTransient<IServicioCatalogos, ServicioCatalogos>();
builder.Services.AddTransient<IServicioCargaArchivos, ServicioCargaArchivos>();
builder.Services.AddTransient<IServicioDescargas, ServicioDescargas>();
builder.Services.AddTransient<IServicioUsuarios, ServicioUsuarios>();


var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}

if (!app.Environment.IsProduction())
{

}
app.UseSession();
app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();

app.UseAuthorization();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=InicioSesion}/{action=Login}/{id?}");

// Configura para escuchar en todas las interfaces de red
app.Urls.Add("https://*:7100");

app.Run();
