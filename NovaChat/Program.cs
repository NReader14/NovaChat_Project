using NovaChat.Controllers;
using NovaChat.Controllers.Chat;
using NovaChat.Controllers.ImportChat;
using NovaChat.Controllers.Interfaces;
using NovaChat.Controllers.OfflineStorage;
using NovaChat.Fakes;
using NovaChat.Model.Account;
using NovaChat.Model.Chat;
using NovaChat.Model.Dialog;
using NovaChat.Model.Interfaces;
using NovaChat.Views.Components;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddRazorComponents()
    .AddInteractiveServerComponents();

// Program.cs
builder.Services.AddScoped<IConverter<UserModel, Dictionary<string, object>>, FakeConvertUserModelToDict>();
builder.Services.AddScoped<IUpdateService<UserModel>, FakeUserRepository>();
builder.Services.AddScoped<IInsertService<DialogModel>, FakeDialogRepository>();
builder.Services.AddScoped<GlobalViewModel, GlobalViewModel>();
builder.Services.AddScoped<IUserDialogViewModel, FakeUserDialogViewModel>();
builder.Services.AddScoped<ILanguageSelectDialogViewModel, FakeLanguageSelectDialogViewModel>();
builder.Services.AddScoped<IInputBoxViewModel, FakeInputBoxViewModel>();
builder.Services.AddScoped<IChatListViewModel, FakeChatListViewModel>();
builder.Services.AddScoped<IConverter<string, DialogModel>, ConvertStringToDialog>();
builder.Services.AddScoped<IInsertService<ChatModel>, FakeChatRepository>();
builder.Services.AddScoped<IReadAllService<ChatModel>, FakeChatRepository>();
builder.Services.AddScoped<IConverter<string, ChatModel>, ConvertExportToChat>();
builder.Services.AddScoped<IChatListViewModel, ChatListViewModel>();
builder.Services.AddScoped<IChatViewModel, ChatViewModel>();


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
