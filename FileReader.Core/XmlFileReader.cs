using System;
using System.IO;
using System.Xml.Linq;

namespace FileReader.Core;

public class XmlFileReader : IFileReader
{
    public string Read(string filePath)
    {
        if (!File.Exists(filePath))
        {
            throw new FileNotFoundException($"The file '{filePath}' was not found.");
        }
        
        // We ensure it can be parsed as XML, then return the text.
        // A more advanced implementation might return XDocument, but the interface dictates string.
        var doc = XDocument.Load(filePath);
        return doc.ToString();
    }
}
