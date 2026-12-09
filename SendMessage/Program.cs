using SendMessage.EmailService;
using SendMessage.Filters;
using SendMessage.Services;

var builder = WebApplication.CreateBuilder(args);

var emailConfig = builder.Configuration.GetSection("EmailConfiguration").Get<EmailConfiguration>();

builder.Services.AddSingleton(emailConfig);
builder.Services.AddScoped<IEmailSender, EmailSend>();
builder.Services.AddSingleton<LetterStore>();
builder.Services.AddHostedService<LetterSenderService>();

builder.Services.AddControllersWithViews(options =>
{
    options.Filters.Add(new EmailExceptionFilterAttribute());
});

var app = builder.Build();

app.UseStaticFiles();
app.UseRouting();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

app.Run();
