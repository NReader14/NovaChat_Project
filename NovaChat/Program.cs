using NovaChat.Controllers;
using NovaChat.Controllers.Account;
using NovaChat.Controllers.Fonts;
using NovaChat.Controllers.Interfaces;
using NovaChat.Controllers.Login;
using NovaChat.Controllers.OfflineStorage;
using NovaChat.Controllers.ResetPassword;
using NovaChat.Controllers.Time;
using NovaChat.Fakes;
using NovaChat.Model.Account;
using NovaChat.Model.Fonts;
using NovaChat.Model.Interfaces;
using NovaChat.Model.Time;
using NovaChat.Views.Components;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddRazorComponents()
    .AddInteractiveServerComponents();

// Program.cs
builder.Services.AddScoped<IConverter<UserModel, Dictionary<string, object>>, FakeConvertUserModelToDict>();
builder.Services.AddScoped<IUpdateService<UserModel>, FakeUserRepository>();
builder.Services.AddScoped<GlobalViewModel, GlobalViewModel>();
builder.Services.AddScoped<IUserDialogViewModel, FakeUserDialogViewModel>();
builder.Services.AddScoped<ILanguageSelectDialogViewModel, FakeLanguageSelectDialogViewModel>();
builder.Services.AddScoped<IInputBoxViewModel, FakeInputBoxViewModel>();
builder.Services.AddSingleton<IOffsetRetrieverModel, OffsetRetrieverModel>();
builder.Services.AddSingleton<ITimeStorageModel, TimeStorageModel>();
builder.Services.AddScoped<ITimeCalculatorModel, TimeCalculatorModel>();
builder.Services.AddScoped<ITimeController, TimeController>();
builder.Services.AddScoped<ILoginController, LoginController>();

builder.Services.AddScoped<SaveButtonController>();
builder.Services.AddScoped<SettingsController, SettingsController>();
builder.Services.AddScoped<ChangePasswordController>();
builder.Services.AddScoped<ResetButtonController>();
builder.Services.AddScoped<SubmitResetEmailController>();
builder.Services.AddScoped<ISettingsViewModel, SettingsController>();
builder.Services.AddScoped<IFontViewModel, ChangeFontController>();
builder.Services.AddScoped<TranslateFont>();
var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error", createScopeForErrors: true);
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}

app.UseHttpsRedirection();

app.UseStaticFiles();
app.UseAntiforgery();

app.MapRazorComponents<App>()
    .AddInteractiveServerRenderMode();

app.Run();
