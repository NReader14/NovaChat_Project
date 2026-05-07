// Author Zoe Gough 
using NovaChat.Model.Fonts;
using NovaChat.Model.Interfaces;

namespace NovaChat.Model.Repository
{
    public class ConfigRepository : IUpdateService<ConfigModel> // Repository class for updating font configuration
    {
        public Task Update(ConfigModel input) // Method to update the font configuration
        {
            throw new NotImplementedException();
        }
    }
}
