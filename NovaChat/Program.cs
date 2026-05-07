using NovaChat;
using NovaChat.Controllers;
using NovaChat.Controllers.Account;
using NovaChat.Controllers.Chat;
using NovaChat.Controllers.Fonts;
using NovaChat.Controllers.ImportChat;
using NovaChat.Controllers.Interfaces;
using NovaChat.Controllers.Login;
using NovaChat.Controllers.OfflineStorage;
using NovaChat.Controllers.ResetPassword;
using NovaChat.Controllers.Time;
using NovaChat.Fakes;
using NovaChat.Model.Account;
using NovaChat.Model.Auth;
using NovaChat.Model.Chat;
using NovaChat.Model.Dialog;
using NovaChat.Model.Dialog;
using NovaChat.Model.FakeAIProccessing;
using NovaChat.Model.Fonts;
using NovaChat.Model.Interfaces;
using NovaChat.Model.Time;
using NovaChat.Views.Components;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddRazorComponents()
    .AddInteractiveServerComponents();
builder.Services.AddScoped<IAuthService, StubAuthService>();
builder.Services.AddScoped<IAtChecker, StubAtChecker>();
builder.Services.AddScoped<IDotChecker, StubDotChecker>();
builder.Services.AddScoped<RegistrationForm>(); 

//Register controller for Blazer to know how to build it. 
//Dependency Injection for the registration controller and the stub authentication service 
//Telling blazor to use the stub authentication service whenever it needs an instance of the IAuthService interface. 
builder.Services.AddScoped<RegistrationController>();
// adding services to the container
builder.Services.AddRazorPages();
builder.Services.AddServerSideBlazor();
builder.Services.AddScoped<ChatController>();

// Program.cs
builder.Services.AddScoped<UserModel, FakeUserModel>();
builder.Services.AddScoped<IConverter<UserModel, Dictionary<string, object>>, FakeConvertUserModelToDict>();
builder.Services.AddScoped<IUpdateService<UserModel>, FakeUserRepository>();
builder.Services.AddScoped<IInsertService<DialogModel>, FakeDialogRepository>();
builder.Services.AddScoped<GlobalViewModel, GlobalViewModel>();
builder.Services.AddScoped<IUserDialogViewModel, UserDialogViewModel>();
builder.Services.AddScoped<ILanguageSelectDialogViewModel, FakeLanguageSelectDialogViewModel>();
builder.Services.AddScoped<IInputBoxViewModel, FakeInputBoxViewModel>();
builder.Services.AddScoped<IChatListViewModel, FakeChatListViewModel>();
builder.Services.AddScoped<IConverter<string, DialogModel>, ConvertStringToDialog>();
builder.Services.AddScoped<IInsertService<ChatModel>, FakeChatRepository>();
builder.Services.AddScoped<IReadAllService<ChatModel>, FakeChatRepository>();
builder.Services.AddScoped<IConverter<string, ChatModel>, ConvertExportToChat>();
builder.Services.AddScoped<IChatListViewModel, ChatListViewModel>();
builder.Services.AddScoped<IAIService, FakeAiService>();
builder.Services.AddScoped<IChatViewModel, ChatViewModel>();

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
builder.Services.AddScoped<SettingsController, SettingsController>();
builder.Services.AddScoped<ChangePasswordController>();
builder.Services.AddScoped<ResetButtonController>();
builder.Services.AddScoped<ISubmitResetEmail, SubmitResetEmailController>();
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
