using System.IO;
using FileReader.Core;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace FileReader.Test;

[TestClass]
public class FileReaderTests
{
    private string TempXmlFile;
    private string TempTextFile;

    [TestInitialize]
    public void Setup()
    {
        TempXmlFile = $"temp_test_{System.Guid.NewGuid()}.xml";
        TempTextFile = $"temp_test_{System.Guid.NewGuid()}.txt";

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

    [TestMethod]
    public void V6_CanReadSecureTextFile()
    {
        // Arrange
        IFileReader baseReader = new TextFileReader();
        IRoleBasedSecurityProvider security = new DummyRoleBasedSecurityProvider();
        IFileReader secureReader = new SecureFileReader(baseReader, security, "admin");

        // Act
        var content = secureReader.Read(TempTextFile);

        // Assert
        Assert.AreEqual("Hello World", content);
    }
}
