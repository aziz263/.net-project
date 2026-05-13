using DabManager.Data;
using DabManager.Models;

namespace DabManager.Repositories;

public class UnitOfWork : IUnitOfWork
{
    private readonly ApplicationDbContext _context;

    public UnitOfWork(ApplicationDbContext context)
    {
        _context = context;
        Banques = new Repository<Banque>(_context);
        Dabs = new Repository<Dab>(_context);
        ComptesBancaires = new Repository<CompteBancaire>(_context);
        CartesBancaires = new Repository<CarteBancaire>(_context);
        Transactions = new Repository<Transaction>(_context);
        AuditLogs = new Repository<AuditLog>(_context);
    }

    public IRepository<Banque> Banques { get; }
    public IRepository<Dab> Dabs { get; }
    public IRepository<CompteBancaire> ComptesBancaires { get; }
    public IRepository<CarteBancaire> CartesBancaires { get; }
    public IRepository<Transaction> Transactions { get; }
    public IRepository<AuditLog> AuditLogs { get; }

    public Task<int> CompleteAsync() => _context.SaveChangesAsync();

    public void Dispose() => _context.Dispose();
}
