-- ============================================================================
-- 01_CreateDatabase.sql
-- Vintage Kıyafet Mağazası Otomasyonu - Veritabanı Oluşturma Betiği
-- ============================================================================

USE master;
GO

IF DB_ID(N'VintageMagazaDB') IS NULL
BEGIN
    CREATE DATABASE VintageMagazaDB
    COLLATE Turkish_CI_AS;
    PRINT N'VintageMagazaDB veritabanı Turkish_CI_AS collation ile oluşturuldu.';
END
ELSE
BEGIN
    PRINT N'VintageMagazaDB veritabanı zaten mevcut.';
END
GO
