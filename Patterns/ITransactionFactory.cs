using DabManager.Models;

namespace DabManager.Patterns;

public interface ITransactionFactory
{
    Transaction CreateRetrait(string libelle, decimal montant, int compteId, int dabId, bool avecAgence);
    Transaction CreateTransfert(string libelle, decimal montant, int compteId, int dabId, string numeroCompteDestinataire);
}
