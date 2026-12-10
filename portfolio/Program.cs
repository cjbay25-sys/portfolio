var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllersWithViews();
builder.Services.AddScoped<portfolio.Data.CourseRepository>();
builder.Services.AddScoped<portfolio.Data.ProjectImageRepository>();
builder.Services.AddScoped<portfolio.Data.ProjectRepository>();

var app = builder.Build();

// Friendly page for anything unexpected (in every environment, so you can demo it)
app.UseExceptionHandler("/Home/Error");

// Friendly page for 404 and other status codes
app.UseStatusCodePagesWithReExecute("/Home/Status", "?code={0}");

if (!app.Environment.IsDevelopment())
{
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