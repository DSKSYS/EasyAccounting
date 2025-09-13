using System.Collections.Generic;

namespace EasyAccounting.CrossCutting.Jwt
{
    public interface IJwtService
    {
        string GenerateToken(string userId, string username, IEnumerable<string>? roles = null);
    }
}
