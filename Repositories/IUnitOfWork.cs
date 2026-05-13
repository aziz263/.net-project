using DabManager.Models;

namespace DabManager.Repositories;

public interface IUnitOfWork : IDisposable
{
    IRepository<Banque> Banques { get; }
    IRepository<Dab> Dabs { get; }
    IRepository<CompteBancaire> ComptesBancaires { get; }
    IRepository<CarteBancaire> CartesBancaires { get; }
    IRepository<Transaction> Transactions { get; }
    IRepository<AuditLog> AuditLogs { get; }
    Task<int> CompleteAsync();
}
