using BlogApplication.Context;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllersWithViews();
builder.Services.AddDbContext<BlogDbContext>();
builder.Services.AddAuthentication("MyCookieAuth") // uygulamaya bir kimlik doðrulama mekanizmasý ekler
    .AddCookie("MyCookieAuth", options =>// cookie tabanlý bir doðrulama olucak
    {
        options.LoginPath = "/Home/Login";//kullanýcý giriþ yapmadýðýnda yönlendireleceði sayfa
        options.AccessDeniedPath = "/Home/AccessDenied";
    });
var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();

app.UseAuthorization();
app.UseAuthentication();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Post}/{action=Index}/{id?}");

app.Run();
