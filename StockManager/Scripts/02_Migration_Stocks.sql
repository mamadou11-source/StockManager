USE StockDB;
GO

-- Création de la table Stocks si elle n'existe pas
IF OBJECT_ID('dbo.Stocks') IS NULL
BEGIN
    CREATE TABLE dbo.Stocks
    (
        Id INT IDENTITY(1,1)
            CONSTRAINT PK_Stocks PRIMARY KEY,

        ProduitId INT NOT NULL
            CONSTRAINT FK_Stocks_Produits
            REFERENCES dbo.Produits(Id),

        Quantite INT NOT NULL
            CONSTRAINT CK_Stocks_Quantite
            CHECK (Quantite >= 0),

        Seuil INT NOT NULL
            CONSTRAINT CK_Stocks_Seuil
            CHECK (Seuil >= 0)
    );
END
GO

-- Insertion des données initiales si la table est vide
IF NOT EXISTS (SELECT 1 FROM dbo.Stocks)
BEGIN
    SET IDENTITY_INSERT dbo.Stocks ON;

    INSERT INTO dbo.Stocks (Id, ProduitId, Quantite, Seuil)
    VALUES
        (1, 1, 15, 5),
        (2, 2, 3, 10),
        (3, 3, 8, 4),
        (4, 4, 0, 20),
        (5, 5, 22, 6),
        (6, 6, 4, 4),
        (7, 8, 12, 5);

    SET IDENTITY_INSERT dbo.Stocks OFF;
END
GO

USE StockDB;
SELECT * FROM dbo.Stocks;
