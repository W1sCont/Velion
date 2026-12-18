using System;
using Domain;

namespace Infastructure.Security;

public interface IAuthContext
{
    Task<User?> GetCurrentUserAsync(CancellationToken cancellationToken);
    
}