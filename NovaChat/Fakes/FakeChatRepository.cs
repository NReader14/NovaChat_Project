using NovaChat.Model.Chat;
using NovaChat.Model.Dialog;
using NovaChat.Model.Interfaces;

namespace NovaChat.Fakes;

public class FakeChatRepository : IInsertService<ChatModel>, IReadAllService<ChatModel>
{
    private List<ChatModel> _chats =
    [
        new ChatModel([
            new DialogModel("What is taters, precious?", "PO-TAY-TOES! Boil 'em, mash 'em, stick 'em in a stew!")
        ], "Cooked Niraj Recipes"),
        new ChatModel([], "Nathan's love for Minecraft"),
        new ChatModel([], "Rubber Duck Zoe"),
    ];

    public async Task Insert(ChatModel input)
    {
        _chats.Add(input);
    }

    public async Task<List<ChatModel>> ReadAll()
    {
        return _chats;
    }
}