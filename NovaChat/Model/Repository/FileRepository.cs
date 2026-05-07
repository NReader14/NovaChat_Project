// Author Zoe Gough 
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
namespace NovaChat.Model.Repository
{
    public class FileRepository : Interfaces.IFileRepository // Implementation of the IFileRepository interface for saving and loading JSON dialogue data to/from a file
    {
        private StreamWriter StreamWriter;
        private JsonTextWriter JsonTextWriter;
        private string FilePath;

        public void Save(JObject JsonDialogue) // Saves the provided JSON dialogue data to a file in the specified file path
        {
            FilePath = "C:\\Users\\Public\\Downloads";
            StreamWriter = File.CreateText(FilePath + "\\NovaChat.json");
            JsonTextWriter = new JsonTextWriter(StreamWriter);
            JsonDialogue.WriteTo(JsonTextWriter);
            JsonTextWriter.Close();
            StreamWriter.Close();
        }
        public void load()
        {

        }
    }
}
