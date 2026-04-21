using System.IO;

namespace FileReader.Core;

public class TextFileReader : IFileReader
{
    public string Read(string filePath)
    {
        if (!File.Exists(filePath))
        {
            throw new FileNotFoundException($"The file '{filePath}' was not found.");
        }
        
        return File.ReadAllText(filePath);
    }
}
