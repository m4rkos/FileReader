using System.IO;
using FileReader.Core;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace FileReader.Test;

[TestClass]
public class FileReaderTests
{
    private string TempXmlFile;
    private string TempTextFile;
    private string TempJsonFile;
    private string TempEncryptedJsonFile;

    [TestInitialize]
    public void Setup()
    {
        TempXmlFile = $"temp_test_{System.Guid.NewGuid()}.xml";
        TempTextFile = $"temp_test_{System.Guid.NewGuid()}.txt";
        TempJsonFile = $"temp_test_{System.Guid.NewGuid()}.json";
        TempEncryptedJsonFile = $"temp_test_{System.Guid.NewGuid()}.json";

        // XML is "<root>test</root>" reversed: ">toor/<tset>toor<"
        File.WriteAllText(TempXmlFile, ">toor/<tset>toor<");
        
        // Plain text for version 6 test
        File.WriteAllText(TempTextFile, "Hello World");

        // JSON text for version 7 test
        File.WriteAllText(TempJsonFile, "{\"key\":\"value\"}");

        // Encrypted JSON text for version 8 test
        File.WriteAllText(TempEncryptedJsonFile, "}\"eulav\":\"yek\"{");
    }

    [TestCleanup]
    public void Cleanup()
    {
        if (File.Exists(TempXmlFile)) File.Delete(TempXmlFile);
        if (File.Exists(TempTextFile)) File.Delete(TempTextFile);
        if (File.Exists(TempJsonFile)) File.Delete(TempJsonFile);
        if (File.Exists(TempEncryptedJsonFile)) File.Delete(TempEncryptedJsonFile);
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

    [TestMethod]
    public void V7_CanReadJsonFile()
    {
        // Arrange
        IFileReader jsonReader = new JsonFileReader();

        // Act
        var content = jsonReader.Read(TempJsonFile);

        // Assert
        StringAssert.Contains(content, "\"key\":\"value\"");
    }

    [TestMethod]
    public void V8_CanReadEncryptedJsonFile()
    {
        // Arrange
        IFileReader baseReader = new TextFileReader();
        IEncryptionProvider encryption = new ReverseEncryptionProvider();
        IFileReader encryptedReader = new EncryptedFileReader(baseReader, encryption);
        IFileReader jsonReader = new JsonFileReader(encryptedReader);

        // Act
        var content = jsonReader.Read(TempEncryptedJsonFile);

        // Assert
        StringAssert.Contains(content, "\"key\":\"value\"");
    }

    [TestMethod]
    public void V9_CanReadSecureJsonFile()
    {
        // Arrange
        IFileReader baseReader = new TextFileReader();
        IRoleBasedSecurityProvider security = new DummyRoleBasedSecurityProvider();
        IFileReader secureReader = new SecureFileReader(baseReader, security, "admin");
        IFileReader jsonReader = new JsonFileReader(secureReader);

        // Act
        var content = jsonReader.Read(TempJsonFile);

        // Assert
        StringAssert.Contains(content, "\"key\":\"value\"");
    }
}
