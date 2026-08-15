using BaleMessenger.Services;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllersWithViews();

builder.Services.AddScoped<MessageService>();

builder.Services.AddHttpClient<HttpRequestClient>();

builder.Services.AddScoped<IBaleBotClient, BaleBotClient>();


var app = builder.Build();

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
    pattern: "{controller=message}/{action=Index}/{id?}")
    .WithStaticAssets();

app.Run();