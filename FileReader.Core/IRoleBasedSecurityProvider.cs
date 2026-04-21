namespace FileReader.Core;

public interface IRoleBasedSecurityProvider
{
    bool CanAccess(string role, string filePath);
}
