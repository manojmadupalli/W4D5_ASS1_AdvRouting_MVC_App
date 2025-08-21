using System.Text.RegularExpressions;



var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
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

//  Products route
app.MapControllerRoute(
    name: "products",
    pattern: "products/{category}/{id:int}",
    defaults: new { controller = "Products", action = "Details" }
);

//  User Orders route
app.MapControllerRoute(
    name: "userOrders",
    pattern: "user/{username}/orders",
    defaults: new { controller = "Users", action = "Orders" }
);


app.MapControllerRoute(
    name: "dashboard",
    pattern: "dashboard/{role?}",   // role is optional
    defaults: new { controller = "Dashboard", action = "Index" }
);




//  Default route
app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

app.Run();


