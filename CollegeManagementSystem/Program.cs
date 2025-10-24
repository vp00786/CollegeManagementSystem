// Add these 'using' statements at the top with the others
using Microsoft.EntityFrameworkCore;
using CollegeManagementSystem.Data;

var builder = WebApplication.CreateBuilder(args);

// --- ADD YOUR CODE HERE ---
// 1. Get the connection string from appsettings.json
var connectionString = builder.Configuration.GetConnectionString("SchoolContext") ?? throw new InvalidOperationException("Connection string 'SchoolContext' not found.");

// 2. Add the SchoolContext to the services container.
builder.Services.AddDbContext<SchoolContext>(options =>
    options.UseSqlServer(connectionString));
// --- END OF CODE TO ADD ---


// Add services to the container. (This line was already here)
builder.Services.AddControllersWithViews();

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

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

app.Run();

