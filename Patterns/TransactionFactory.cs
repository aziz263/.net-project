using DabManager.Models;

namespace DabManager.Patterns;

public class TransactionFactory : ITransactionFactory
{
    public Transaction CreateRetrait(string libelle, decimal montant, int compteId, int dabId, bool avecAgence)
    {
        return new TransactionRetrait
        {
            Date = DateTime.Now,
            Libelle = libelle,
            Montant = montant,
            CompteBancaireId = compteId,
            DabIdRef = dabId,
            AvecAgence = avecAgence
        };
    }

    public Transaction CreateTransfert(string libelle, decimal montant, int compteId, int dabId, string numeroCompteDestinataire)
    {
        return new TransactionTransfert
        {
            Date = DateTime.Now,
            Libelle = libelle,
            Montant = montant,
            CompteBancaireId = compteId,
            DabIdRef = dabId,
            NumeroCompteDestinataire = numeroCompteDestinataire
        };
    }
}
