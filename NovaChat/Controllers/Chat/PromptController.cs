// Author: Connor Hay

using NovaChat.Model.Repository;
using NovaChat.Views.Components.Elements;

namespace NovaChat.Controllers.Chat;


public class PromptController
{
    private PromptBoxView _view;
    private PromptRepository _repository;

    public PromptController(PromptBoxView view, PromptRepository repository)
    {
        _view = view;
        _repository = repository;
    }

    public async Task SubmitPrompt()
    {
        throw new NotImplementedException();
    }
}