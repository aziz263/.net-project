# Projet DOTNET - Gestion des DAB

Ce projet est une application Web ASP.NET Core MVC pour la gestion des DAB.
Il respecte le sujet fourni : classes Banque, Compte, DAB, Transaction, TransactionRetrait, TransactionTransfert, authentification ASP.NET Core Identity, roles Admin/User, CRUD administrateur, recherche des transactions, statistiques et microservices API.

## Technologies

- ASP.NET Core MVC .NET 8
- ASP.NET Core Identity
- Entity Framework Core
- SQLite
- Bootstrap 5

## Comptes de test

- Administrateur : `admin@dab.local` / `Admin123!`
- Utilisateur : `user@dab.local` / `User123!`

## Fonctionnalites

### Utilisateur

- Inscription
- Connexion
- Consultation des transactions
- Recherche par libelle, date debut, date fin et type
- Creation de transactions retrait et transfert

### Administrateur

- Tableau de bord des statistiques
- CRUD des banques
- CRUD des DAB
- CRUD des comptes bancaires
- CRUD des cartes bancaires
- CRUD du journal audit
- Suppression des transactions

### Tables principales

- Banques
- Dabs
- ComptesBancaires
- Transactions
- CartesBancaires
- AuditLogs
- Tables ASP.NET Core Identity pour les utilisateurs et les roles

## Annotations et Fluent API

Les annotations sont placees dans les classes du dossier `Models` :
`Required`, `StringLength`, `Range`, `EmailAddress`, `RegularExpression`, `DataType`, etc.

La configuration Fluent API se trouve dans :
`Data/ApplicationDbContext.cs`.

Elle definit :
- les noms des tables ;
- les cles primaires ;
- les index uniques ;
- les relations entre tables ;
- les precisions decimal ;
- la strategie TPH pour les transactions.

## Patrons de conception utilises

- MVC : separation Model / View / Controller
- Repository Pattern : dossier `Repositories`
- Unit of Work : `IUnitOfWork`, `UnitOfWork`
- Factory Pattern : creation des transactions dans `Patterns/TransactionFactory.cs`
- Dependency Injection : configuration dans `Program.cs`

## Microservices simples

- `GET /api/transactions`
- `GET /api/stats`

## Installation

1. Installer le SDK .NET 8.
2. Ouvrir un terminal dans le dossier du projet.
3. Restaurer les packages :

```bash
dotnet restore
```

4. Lancer l application :

```bash
dotnet run
```

5. Ouvrir l URL affichee dans le terminal.

## Remarque

Le fichier SQLite `dabmanager.db` sera cree automatiquement apres la migration.
