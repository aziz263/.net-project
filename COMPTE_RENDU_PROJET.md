# Compte rendu - Gestion des DAB

## Objectif

Realiser une application Web DOTNET pour la gestion des DAB, des comptes bancaires et des transactions.

## Analyse du besoin

L application doit permettre :

- l inscription et la connexion des utilisateurs ;
- la separation des roles Admin et User ;
- la consultation des transactions ;
- la recherche des transactions par date et par libelle ;
- le CRUD administrateur pour les tables de l application ;
- l affichage de statistiques ;
- l utilisation d annotations, Fluent API et patrons de conception.

## Modele de donnees

Classes implementees :

- Banque
- CompteBancaire
- Dab
- Transaction
- TransactionRetrait
- TransactionTransfert
- CarteBancaire
- AuditLog
- ApplicationUser pour ASP.NET Core Identity

## Patrons de conception

- MVC
- Repository Pattern
- Unit of Work
- Factory Pattern
- Injection de dependances

## Interfaces

- Accueil
- Connexion
- Inscription
- Liste des transactions avec filtres
- Creation de retrait
- Creation de transfert
- CRUD Admin
- Tableau de bord statistique

## Microservices API

- /api/transactions
- /api/stats

## Conclusion

Le projet repond aux besoins principaux du sujet et peut etre depose comme code source sur Blackboard.
