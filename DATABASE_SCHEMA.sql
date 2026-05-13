-- Schema indicatif. La base reelle est creee par Entity Framework Core.
CREATE TABLE Banques (
    Id INTEGER PRIMARY KEY,
    Code INTEGER NOT NULL UNIQUE,
    Nom TEXT NOT NULL,
    Email TEXT NOT NULL UNIQUE,
    Rue TEXT NOT NULL,
    Ville TEXT NOT NULL
);

CREATE TABLE Dabs (
    Id INTEGER PRIMARY KEY,
    DabId TEXT NOT NULL UNIQUE,
    Localisation TEXT NOT NULL
);

CREATE TABLE ComptesBancaires (
    Id INTEGER PRIMARY KEY,
    NumeroCompte TEXT NOT NULL UNIQUE,
    Proprietaire TEXT NOT NULL,
    Solde NUMERIC NOT NULL,
    Type TEXT NOT NULL,
    BanqueId INTEGER NOT NULL,
    FOREIGN KEY (BanqueId) REFERENCES Banques(Id)
);

CREATE TABLE Transactions (
    Id INTEGER PRIMARY KEY,
    Date TEXT NOT NULL,
    Libelle TEXT NOT NULL,
    Montant NUMERIC NOT NULL,
    CompteBancaireId INTEGER NOT NULL,
    DabIdRef INTEGER NOT NULL,
    TypeTransaction TEXT NOT NULL,
    AvecAgence INTEGER NULL,
    NumeroCompteDestinataire TEXT NULL,
    FOREIGN KEY (CompteBancaireId) REFERENCES ComptesBancaires(Id),
    FOREIGN KEY (DabIdRef) REFERENCES Dabs(Id)
);
