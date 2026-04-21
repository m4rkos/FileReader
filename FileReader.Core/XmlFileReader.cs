using System.IO;
using System.Xml.Linq;

namespace FileReader.Core;

public class XmlFileReader : IFileReader
{
    private readonly IFileReader _innerReader;

    public XmlFileReader(IFileReader innerReader = null)
    {
        _innerReader = innerReader ?? new TextFileReader();
    }

    public string Read(string filePath)
    {
        // Read content using the inner reader (which could be a plain TextFileReader, or an EncryptedFileReader)
        var content = _innerReader.Read(filePath);
        
        // Parse it to ensure it's valid XML
        var doc = XDocument.Parse(content);
        return doc.ToString();
    }
}
