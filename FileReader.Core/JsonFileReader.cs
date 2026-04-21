using System.IO;
using System.Text.Json;

namespace FileReader.Core;

public class JsonFileReader : IFileReader
{
    private readonly IFileReader _innerReader;

    public JsonFileReader(IFileReader innerReader = null)
    {
        _innerReader = innerReader ?? new TextFileReader();
    }

    public string Read(string filePath)
    {
        // Read content using the inner reader
        var content = _innerReader.Read(filePath);
        
        // Parse it to ensure it's valid JSON
        var doc = JsonDocument.Parse(content);
        return JsonSerializer.Serialize(doc.RootElement); // Returns minified JSON representation
    }
}
