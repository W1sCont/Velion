using System;
using System.Collections.Generic;
using System.Text;

namespace Application.Repositories
{
    public interface IUnitOfWork
    {
        IUserRepository User { get; }
        IMediaContentRepository Media { get; }
        Task SaveChangesAsync();
    }
}
