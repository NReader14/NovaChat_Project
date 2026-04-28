using NovaChat.Controllers;
using NovaChat.Controllers.Account;
using NovaChat.Controllers.Interfaces;
using NovaChat.Controllers.Login;
using NovaChat.Controllers.OfflineStorage;
using NovaChat.Controllers.Time;
using NovaChat.Fakes;
using NovaChat.Model.Account;
using NovaChat.Model.FakeAIProccessing;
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
builder.Services.AddScoped<IFakeAIProcessingModel, FakeAIProccessingModel>();
builder.Services.AddScoped<IFakeAIProcessingModel, InputFilterModel>();
builder.Services.AddScoped<IFakeAIProcessingModel, MoodIdentifierModel>();
builder.Services.AddScoped<IFakeAIProcessingModel, NounCheckerModel>();
builder.Services.AddScoped<IFakeAIProcessingModel, PresetCheckerModel>();
builder.Services.AddScoped<IFakeAIMessageProcessorModel, FakeAICalculationModel>();
builder.Services.AddScoped<IFakeAIRetrieverModel, FakeAIMessageRetrieverModel>();
builder.Services.AddScoped<InputFilterModel>();
builder.Services.AddScoped<MoodIdentifierModel>();
builder.Services.AddScoped<NounCheckerModel>();
builder.Services.AddScoped<PresetCheckerModel>();



builder.Services.AddScoped<SaveButtonController>();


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
