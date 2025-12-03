using Microsoft.EntityFrameworkCore;
using LogisticsPOC.Data;
using LogisticsPOC.Services;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllersWithViews();

// Use In-Memory Database for development and testing
builder.Services.AddDbContext<LogisticsDbContext>(options =>
    options.UseInMemoryDatabase("LogisticsDb"));

// builder.Services.AddDbContext<LogisticsDbContext>(options =>
//     options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

// Register Service Layer
builder.Services.AddScoped<ILoadService, LoadService>();
builder.Services.AddScoped<ITruckService, TruckService>();
builder.Services.AddScoped<IRouteService, RouteService>();

var app = builder.Build();

// Seed the database with initial data
using (var scope = app.Services.CreateScope())
{
    var context = scope.ServiceProvider.GetRequiredService<LogisticsDbContext>();
    context.Database.EnsureCreated();
}

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
    app.UseHttpsRedirection();
}
else
{
    // In development, use the developer exception page
    app.UseDeveloperExceptionPage();
}

app.UseStaticFiles();

app.UseRouting();

app.UseAuthorization();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

app.Run();
