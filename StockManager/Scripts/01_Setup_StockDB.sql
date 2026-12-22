-- =====================================================================
-- 01_Setup_StockDB.sql  (fourni a l'etudiant)
-- Cree la base StockDB et la table Produits avec des donnees initiales.
-- A executer UNE FOIS dans SSMS, connecte a .\SQLEXPRESS
-- =====================================================================
IF DB_ID('StockDB') IS NULL
    CREATE DATABASE StockDB;
GO

USE StockDB;
GO

IF OBJECT_ID('dbo.Produits') IS NULL
BEGIN
    CREATE TABLE dbo.Produits
    (
        Id        INT IDENTITY(1,1) CONSTRAINT PK_Produits PRIMARY KEY,
        Nom       NVARCHAR(100)  NOT NULL,
        Prix      DECIMAL(10,2)  NOT NULL CONSTRAINT CK_Produits_Prix CHECK (Prix > 0),
        Categorie NVARCHAR(50)   NOT NULL
    );

    INSERT INTO dbo.Produits (Nom, Prix, Categorie) VALUES
    (N'Clavier mécanique',         89.99, N'Périphériques'),
    (N'Souris sans fil',           34.50, N'Périphériques'),
    (N'Écran 24 pouces',          219.00, N'Écrans'),
    (N'Câble HDMI 2 m',            12.75, N'Accessoires'),
    (N'Webcam HD',                 59.99, N'Périphériques'),
    (N'Station d''accueil USB-C', 149.00, N'Accessoires'),
    (N'Casque audio',              79.90, N'Audio'),
    (N'Disque SSD 1 To',           99.99, N'Stockage');
END
GO
