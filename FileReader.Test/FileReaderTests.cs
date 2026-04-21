using System.IO;
using FileReader.Core;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace FileReader.Test;

[TestClass]
public class FileReaderTests
{
    private const string TempXmlFile = "temp_test.xml";
    private const string TempTextFile = "temp_test.txt";

    [TestInitialize]
    public void Setup()
    {
        // XML is "<root>test</root>" reversed: ">toor/<tset>toor<"
        File.WriteAllText(TempXmlFile, ">toor/<tset>toor<");
        
        // Plain text for version 6 test
        File.WriteAllText(TempTextFile, "Hello World");
    }

    [TestCleanup]
    public void Cleanup()
    {
        if (File.Exists(TempXmlFile))
        {
            File.Delete(TempXmlFile);
        }
        if (File.Exists(TempTextFile))
        {
            File.Delete(TempTextFile);
        }
    }

    [TestMethod]
    public void V5_CanReadEncryptedXmlFile()
    {
        // Arrange
        IFileReader baseReader = new TextFileReader();
        IEncryptionProvider encryption = new ReverseEncryptionProvider();
        IFileReader encryptedReader = new EncryptedFileReader(baseReader, encryption);
        IFileReader xmlReader = new XmlFileReader(encryptedReader);

        // Act
        var content = xmlReader.Read(TempXmlFile);

        // Assert
        StringAssert.Contains(content, "<root>test</root>");
    }
}
