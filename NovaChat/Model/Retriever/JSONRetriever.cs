using NovaChat.Model.Interfaces;
using System.Text.Json;

public static class JSONRetriever
{
    //Retrieves information from JSON and returns it as needed 
    public static T Load<T>(string path)
    {
        return JsonSerializer.Deserialize<T>(File.ReadAllText(path))!;
    }
}