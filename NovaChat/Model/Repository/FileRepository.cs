// Author Zoe Gough 
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
namespace NovaChat.Model.Repository
{
    public class FileRepository : Interfaces.IFileRepository
    {
        private StreamWriter StreamWriter;
        private JsonTextWriter JsonTextWriter;
        private string FilePath;

        public void Save(JObject JsonDialogue) 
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
