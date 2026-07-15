using System;
using System.Text.Json;

public class UserDataParser
{
    public string ParsePayload(string json)
    {
        // INTENTIONAL BUG: Missing null-or-empty check on json string before parsing.
        // This causes a NullReferenceException or JsonException when blank data is sent.
        using (JsonDocument doc = JsonDocument.Parse(json))
        {
            JsonElement root = doc.RootElement;
            string name = root.GetProperty("Name").GetString();
            return $"User successfully parsed: {name}";
        }
    }
}
