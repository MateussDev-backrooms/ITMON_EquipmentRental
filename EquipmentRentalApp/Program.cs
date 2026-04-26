using EquipmentRentalApp.Data;
using EquipmentRentalApp.Services.EquipmentServices;
using EquipmentRentalApp.Services.RentalServices;
using EquipmentRentalApp.Services.UserServices;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllersWithViews();
builder.Services.AddDbContext<ApplicationDbContext>();

builder.Services.AddTransient<IUserService, UserService>();
builder.Services.AddSingleton<LoggedUserService>();

builder.Services.AddTransient<IEquipmentService, EquipmentService>();
builder.Services.AddTransient<IRentalRequestService, RentalRequestService>();


var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseRouting();

app.UseAuthorization();

app.MapStaticAssets();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}").WithStaticAssets();


app.Run();
