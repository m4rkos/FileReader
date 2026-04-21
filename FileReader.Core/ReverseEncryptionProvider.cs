using System.Linq;

namespace FileReader.Core;

public class ReverseEncryptionProvider : IEncryptionProvider
{
    public string Decrypt(string input)
    {
        if (string.IsNullOrEmpty(input))
            return input;
            
        return new string(input.Reverse().ToArray());
    }
}
