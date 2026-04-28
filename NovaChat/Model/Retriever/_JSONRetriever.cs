using NovaChat.Model.Interfaces;
using System.Text.Json;

public static class JSONRetriever
{
    //Pulls information from JSON 
    public static T Load<T>(string path)
    {
        return JsonSerializer.Deserialize<T>(File.ReadAllText(path))!;
    }
}