namespace FileReader.Core;

public class EncryptedFileReader : IFileReader
{
    private readonly IFileReader _innerReader;
    private readonly IEncryptionProvider _encryptionProvider;

    public EncryptedFileReader(IFileReader innerReader, IEncryptionProvider encryptionProvider)
    {
        _innerReader = innerReader;
        _encryptionProvider = encryptionProvider;
    }

    public string Read(string filePath)
    {
        var content = _innerReader.Read(filePath);
        return _encryptionProvider.Decrypt(content);
    }
}
