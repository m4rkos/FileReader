using System;

namespace FileReader.Core;

public class DummyRoleBasedSecurityProvider : IRoleBasedSecurityProvider
{
    public bool CanAccess(string role, string filePath)
    {
        if (string.Equals(role, "admin", StringComparison.OrdinalIgnoreCase))
        {
            return true;
        }

        // Example logic: other roles can only read files with "_public" in the name
        return filePath.Contains("_public", StringComparison.OrdinalIgnoreCase);
    }
}
