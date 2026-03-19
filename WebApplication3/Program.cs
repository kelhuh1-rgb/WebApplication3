using Microsoft.EntityFrameworkCore;
using WebApplication3.Data;
using WebApplication3.Data.Service;
using WebApplication3.Data.Services;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllersWithViews();
builder.Services.AddScoped<IExpencesService ,ExpencesService >();

var connection = builder.Configuration.GetConnectionString("DefaultConnection");

builder.Services.AddDbContext<FinanceAppContext>(options => options.UseMySql(connection, ServerVersion.AutoDetect(connection)));

var app = builder.Build();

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
    pattern: "{controller=Expences}/{action=Index}/{id?}")
    .WithStaticAssets();


app.Run();
