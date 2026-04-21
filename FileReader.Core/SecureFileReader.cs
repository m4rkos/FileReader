using System;

namespace FileReader.Core;

public class SecureFileReader : IFileReader
{
    private readonly IFileReader _innerReader;
    private readonly IRoleBasedSecurityProvider _securityProvider;
    private readonly string _currentRole;

    public SecureFileReader(IFileReader innerReader, IRoleBasedSecurityProvider securityProvider, string currentRole)
    {
        _innerReader = innerReader;
        _securityProvider = securityProvider;
        _currentRole = currentRole;
    }

    public string Read(string filePath)
    {
        if (!_securityProvider.CanAccess(_currentRole, filePath))
        {
            throw new UnauthorizedAccessException($"Role '{_currentRole}' is not authorized to read the file '{filePath}'.");
        }

        return _innerReader.Read(filePath);
    }
}
