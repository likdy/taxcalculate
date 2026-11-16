-- ====================================================================
-- Cambodia Monthly Tax on Salary Database Schema Script
-- SQL Server 2019 / 2022 / Azure SQL Database
-- Database: CambodiaTaxDb
-- ====================================================================

IF NOT EXISTS (SELECT name FROM sys.databases WHERE name = N'CambodiaTaxDb')
BEGIN
    CREATE DATABASE [CambodiaTaxDb];
END
GO

USE [CambodiaTaxDb];
GO

-- 1. Tax Bracket Configurations Table
IF OBJECT_ID(N'dbo.TaxBracketConfigs', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.TaxBracketConfigs (
        Id INT IDENTITY(1,1) PRIMARY KEY,
        TierNumber INT NOT NULL,
        MinSalary DECIMAL(18,2) NOT NULL,
        MaxSalary DECIMAL(18,2) NULL,
        RatePercent DECIMAL(5,2) NOT NULL,
        RangeKhmer NVARCHAR(100) NOT NULL,
        RangeEnglish NVARCHAR(100) NOT NULL
    );

    -- Seed Default Progressive Brackets
    INSERT INTO dbo.TaxBracketConfigs (TierNumber, MinSalary, MaxSalary, RatePercent, RangeKhmer, RangeEnglish)
    VALUES 
    (1, 0, 1500000, 0, N'0 – 1,500,000', N'0 – 1,500,000'),
    (2, 1500000, 2000000, 5, N'1,500,001 – 2,000,000', N'1,500,001 – 2,000,000'),
    (3, 2000000, 8500000, 10, N'2,000,001 – 8,500,000', N'2,000,001 – 8,500,000'),
    (4, 8500000, 12500000, 15, N'8,500,001 – 12,500,000', N'8,500,001 – 12,500,000'),
    (5, 12500000, NULL, 20, N'លើសពី 12,500,000', N'Above 12,500,000');
END
GO

-- 2. Calculation History Table
IF OBJECT_ID(N'dbo.CalculationHistories', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.CalculationHistories (
        Id INT IDENTITY(1,1) PRIMARY KEY,
        ReferenceNumber NVARCHAR(50) NOT NULL,
        EmployeeName NVARCHAR(100) NULL,
        InputCurrency NVARCHAR(10) NOT NULL DEFAULT ('KHR'),
        InputBasicSalary DECIMAL(18,2) NOT NULL,
        InputAdditionalBenefits DECIMAL(18,2) NOT NULL DEFAULT (0),
        ExchangeRate DECIMAL(18,2) NOT NULL DEFAULT (4034),
        DependentsCount INT NOT NULL DEFAULT (0),
        GrossSalaryKHR DECIMAL(18,2) NOT NULL,
        TaxableSalaryKHR DECIMAL(18,2) NOT NULL,
        MonthlyTaxKHR DECIMAL(18,2) NOT NULL,
        MonthlyTaxUSD DECIMAL(18,2) NOT NULL,
        NetSalaryKHR DECIMAL(18,2) NOT NULL,
        NetSalaryUSD DECIMAL(18,2) NOT NULL,
        EffectiveTaxRate DECIMAL(5,2) NOT NULL,
        CalculationDate DATETIME2 NOT NULL DEFAULT (GETDATE()),
        Notes NVARCHAR(255) NULL
    );

    CREATE UNIQUE INDEX IX_CalculationHistories_ReferenceNumber ON dbo.CalculationHistories(ReferenceNumber);
    CREATE INDEX IX_CalculationHistories_CalculationDate ON dbo.CalculationHistories(CalculationDate DESC);
    CREATE INDEX IX_CalculationHistories_EmployeeName ON dbo.CalculationHistories(EmployeeName);
END
GO
