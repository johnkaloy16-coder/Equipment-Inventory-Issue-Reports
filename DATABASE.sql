IF DB_ID('CampusEquipmentsDB') IS NULL
    CREATE DATABASE CampusEquipmentsDB;
GO

USE CampusEquipmentsDB;
GO

-- Drop existing objects in dependency order so script can be re-run cleanly
IF OBJECT_ID('sp_AddDamageReport', 'P') IS NOT NULL DROP PROCEDURE sp_AddDamageReport;
IF OBJECT_ID('sp_ReturnEquipment', 'P') IS NOT NULL DROP PROCEDURE sp_ReturnEquipment;
IF OBJECT_ID('sp_IssueEquipment', 'P') IS NOT NULL DROP PROCEDURE sp_IssueEquipment;
IF OBJECT_ID('sp_DeleteEquipment', 'P') IS NOT NULL DROP PROCEDURE sp_DeleteEquipment;
IF OBJECT_ID('sp_UpdateEquipment', 'P') IS NOT NULL DROP PROCEDURE sp_UpdateEquipment;
IF OBJECT_ID('sp_AddEquipment', 'P') IS NOT NULL DROP PROCEDURE sp_AddEquipment;
GO

IF OBJECT_ID('vw_IssueReportSummary', 'V') IS NOT NULL DROP VIEW vw_IssueReportSummary;
IF OBJECT_ID('vw_IssueTransactions', 'V') IS NOT NULL DROP VIEW vw_IssueTransactions;
IF OBJECT_ID('vw_DamageReports', 'V') IS NOT NULL DROP VIEW vw_DamageReports;
IF OBJECT_ID('vw_DashboardCounts', 'V') IS NOT NULL DROP VIEW vw_DashboardCounts;
IF OBJECT_ID('vw_ReturnedSummary', 'V') IS NOT NULL DROP VIEW vw_ReturnedSummary;
IF OBJECT_ID('vw_ReturnedItems', 'V') IS NOT NULL DROP VIEW vw_ReturnedItems;
IF OBJECT_ID('vw_PendingReturns', 'V') IS NOT NULL DROP VIEW vw_PendingReturns;
IF OBJECT_ID('vw_AvailableEquipment', 'V') IS NOT NULL DROP VIEW vw_AvailableEquipment;
IF OBJECT_ID('vw_EquipmentRecords', 'V') IS NOT NULL DROP VIEW vw_EquipmentRecords;
GO

IF OBJECT_ID('DamageReports', 'U') IS NOT NULL DROP TABLE DamageReports;
IF OBJECT_ID('ReturnedEquipment', 'U') IS NOT NULL DROP TABLE ReturnedEquipment;
IF OBJECT_ID('IssuedEquipment', 'U') IS NOT NULL DROP TABLE IssuedEquipment;
IF OBJECT_ID('Equipment', 'U') IS NOT NULL DROP TABLE Equipment;
IF OBJECT_ID('Locations', 'U') IS NOT NULL DROP TABLE Locations;
IF OBJECT_ID('Borrowers', 'U') IS NOT NULL DROP TABLE Borrowers;
GO

-- Master Locations table (INTEGER primary key)
CREATE TABLE Locations (
    LocationID INT IDENTITY(1,1) NOT NULL PRIMARY KEY,
    LocationName VARCHAR(100) NOT NULL UNIQUE
);
GO

-- Borrowers directory (preserves alphanumeric Student/Employee IDs while maintaining integer internal PK)
CREATE TABLE Borrowers (
    BorrowerRecordID INT IDENTITY(1,1) NOT NULL PRIMARY KEY,
    StudentEmployeeID VARCHAR(50) NOT NULL UNIQUE,
    FullName VARCHAR(150) NOT NULL
);
GO

-- Equipment table (INTEGER auto-generated primary key + INTEGER LocationID foreign key)
CREATE TABLE Equipment (
    EquipmentID INT IDENTITY(1,1) NOT NULL PRIMARY KEY,
    EquipmentName VARCHAR(150) NOT NULL,
    Category VARCHAR(100) NOT NULL,
    LocationID INT NULL,
    Quantity INT NOT NULL CONSTRAINT DF_Equipment_Quantity DEFAULT 1,
    Condition VARCHAR(30) NOT NULL CONSTRAINT DF_Equipment_Condition DEFAULT 'Good',
    DateAcquired DATE NOT NULL CONSTRAINT DF_Equipment_DateAcquired DEFAULT CAST(GETDATE() AS DATE),
    Status VARCHAR(30) NOT NULL CONSTRAINT DF_Equipment_Status DEFAULT 'Available',
    CONSTRAINT FK_Equipment_Location FOREIGN KEY (LocationID) REFERENCES Locations(LocationID),
    CONSTRAINT CK_Equipment_Quantity CHECK (Quantity >= 0)
);
GO

-- Issue transactions table (INTEGER primary key + INTEGER EquipmentID foreign key)
CREATE TABLE IssuedEquipment (
    IssueID INT IDENTITY(1,1) NOT NULL PRIMARY KEY,
    EquipmentID INT NOT NULL,
    IssuedTo VARCHAR(150) NOT NULL,
    BorrowerID VARCHAR(50) NOT NULL,
    Quantity INT NOT NULL,
    IssueDate DATE NOT NULL CONSTRAINT DF_Issued_IssueDate DEFAULT CAST(GETDATE() AS DATE),
    ExpectedReturnDate DATE NOT NULL,
    Status VARCHAR(20) NOT NULL CONSTRAINT DF_Issued_Status DEFAULT 'Issued',
    CONSTRAINT FK_Issued_Equipment FOREIGN KEY (EquipmentID) REFERENCES Equipment(EquipmentID),
    CONSTRAINT CK_Issued_Quantity CHECK (Quantity > 0),
    CONSTRAINT CK_Issued_Dates CHECK (ExpectedReturnDate >= IssueDate)
);
GO

-- Returned items table (INTEGER primary key + INTEGER IssueID foreign key)
CREATE TABLE ReturnedEquipment (
    ReturnID INT IDENTITY(1,1) NOT NULL PRIMARY KEY,
    IssueID INT NOT NULL,
    Condition VARCHAR(30) NOT NULL,
    ReturnDate DATE NOT NULL CONSTRAINT DF_Returned_ReturnDate DEFAULT CAST(GETDATE() AS DATE),
    CONSTRAINT FK_Returned_Issued FOREIGN KEY (IssueID) REFERENCES IssuedEquipment(IssueID),
    CONSTRAINT UQ_Returned_Issue UNIQUE (IssueID)
);
GO

-- Damage / Issue Reports table (INTEGER primary key + INTEGER EquipmentID & LocationID foreign keys)
CREATE TABLE DamageReports (
    ReportID INT IDENTITY(1,1) NOT NULL PRIMARY KEY,
    EquipmentID INT NOT NULL,
    LocationID INT NULL,
    ReportedBy VARCHAR(150) NOT NULL,
    DateReported DATE NOT NULL CONSTRAINT DF_DamageReports_DateReported DEFAULT CAST(GETDATE() AS DATE),
    IssueType VARCHAR(100) NOT NULL,
    IssueDescription VARCHAR(MAX) NOT NULL,
    Status VARCHAR(30) NOT NULL CONSTRAINT DF_DamageReports_Status DEFAULT 'Open',
    CONSTRAINT FK_DamageReports_Equipment FOREIGN KEY (EquipmentID) REFERENCES Equipment(EquipmentID),
    CONSTRAINT FK_DamageReports_Location FOREIGN KEY (LocationID) REFERENCES Locations(LocationID)
);
GO

CREATE INDEX IX_Equipment_Status ON Equipment(Status);
CREATE INDEX IX_Equipment_Category ON Equipment(Category);
CREATE INDEX IX_Equipment_Location ON Equipment(LocationID);
CREATE INDEX IX_Issued_Equipment ON IssuedEquipment(EquipmentID);
CREATE INDEX IX_Issued_Status ON IssuedEquipment(Status);
CREATE INDEX IX_DamageReports_Equipment ON DamageReports(EquipmentID);
GO

-- Seed standard campus locations
INSERT INTO Locations (LocationName) VALUES
    ('Computer Laboratory 1'),
    ('Computer Laboratory 2'),
    ('Science Laboratory'),
    ('Audio-Visual Room'),
    ('Main Storage Room'),
    ('Library'),
    ('Faculty Room');
GO

-- Views
CREATE VIEW vw_EquipmentRecords AS
SELECT
    e.EquipmentID,
    e.EquipmentName,
    e.Category,
    e.LocationID,
    ISNULL(l.LocationName, 'Unassigned') AS Location,
    e.Quantity,
    e.Condition,
    e.DateAcquired,
    e.Status
FROM Equipment e
LEFT JOIN Locations l ON l.LocationID = e.LocationID;
GO

CREATE VIEW vw_AvailableEquipment AS
SELECT
    EquipmentID,
    EquipmentName,
    LocationID,
    Quantity AS AvailableStock
FROM Equipment
WHERE Status = 'Available' AND Quantity > 0;
GO

CREATE VIEW vw_PendingReturns AS
SELECT
    i.IssueID,
    i.EquipmentID,
    i.BorrowerID,
    i.IssuedTo AS Name,
    e.EquipmentName AS Equipment,
    i.Quantity,
    i.IssueDate,
    i.ExpectedReturnDate
FROM IssuedEquipment i
INNER JOIN Equipment e ON e.EquipmentID = i.EquipmentID
WHERE i.Status = 'Issued';
GO

CREATE VIEW vw_ReturnedItems AS
SELECT
    r.ReturnID,
    i.IssueID,
    i.IssuedTo AS Name,
    e.EquipmentName AS Equipment,
    r.Condition,
    r.ReturnDate AS ReturnedDate
FROM ReturnedEquipment r
INNER JOIN IssuedEquipment i ON i.IssueID = r.IssueID
INNER JOIN Equipment e ON e.EquipmentID = i.EquipmentID;
GO

CREATE VIEW vw_ReturnedSummary AS
SELECT
    COUNT(*) AS TotalReturned,
    ISNULL(SUM(CASE WHEN Condition = 'Good' THEN 1 ELSE 0 END), 0) AS GoodCondition,
    ISNULL(SUM(CASE WHEN Condition = 'Damaged' THEN 1 ELSE 0 END), 0) AS Damaged
FROM ReturnedEquipment;
GO

CREATE VIEW vw_DamageReports AS
SELECT
    d.ReportID,
    d.EquipmentID,
    e.EquipmentName,
    d.DateReported,
    d.ReportedBy,
    d.LocationID,
    ISNULL(l.LocationName, 'Unassigned') AS Location,
    d.IssueType,
    d.IssueDescription,
    d.Status
FROM DamageReports d
INNER JOIN Equipment e ON e.EquipmentID = d.EquipmentID
LEFT JOIN Locations l ON l.LocationID = d.LocationID;
GO

CREATE VIEW vw_IssueTransactions AS
SELECT
    i.IssueID,
    i.EquipmentID,
    e.EquipmentName AS Equipment,
    i.IssuedTo AS Name,
    i.BorrowerID,
    i.Quantity,
    i.IssueDate,
    i.ExpectedReturnDate,
    CASE
        WHEN i.Status = 'Issued' AND i.ExpectedReturnDate < CAST(GETDATE() AS DATE) THEN 'Overdue'
        ELSE i.Status
    END AS DisplayStatus
FROM IssuedEquipment i
INNER JOIN Equipment e ON e.EquipmentID = i.EquipmentID;
GO

CREATE VIEW vw_IssueReportSummary AS
SELECT
    ISNULL(SUM(Quantity), 0) AS TotalIssued,
    ISNULL(SUM(CASE WHEN Status = 'Returned' THEN Quantity ELSE 0 END), 0) AS Returned,
    ISNULL(SUM(CASE WHEN Status = 'Issued' AND ExpectedReturnDate < CAST(GETDATE() AS DATE) THEN Quantity ELSE 0 END), 0) AS Overdue
FROM IssuedEquipment;
GO

CREATE VIEW vw_DashboardCounts AS
SELECT
    (SELECT ISNULL(SUM(Quantity), 0) FROM Equipment)
    + (SELECT ISNULL(SUM(Quantity), 0) FROM IssuedEquipment WHERE Status = 'Issued')
    + (SELECT ISNULL(SUM(i.Quantity), 0) FROM ReturnedEquipment r INNER JOIN IssuedEquipment i ON i.IssueID = r.IssueID WHERE r.Condition = 'Damaged') AS TotalEquipment,
    (SELECT ISNULL(SUM(Quantity), 0) FROM Equipment WHERE Status = 'Available') AS AvailableEquipment,
    (SELECT ISNULL(SUM(Quantity), 0) FROM Equipment WHERE Condition = 'Damaged' OR Status = 'Damaged')
    + (SELECT ISNULL(SUM(i.Quantity), 0) FROM ReturnedEquipment r INNER JOIN IssuedEquipment i ON i.IssueID = r.IssueID WHERE r.Condition = 'Damaged') AS DamagedEquipment,
    (SELECT ISNULL(SUM(Quantity), 0) FROM IssuedEquipment WHERE Status = 'Issued') AS IssuedEquipment,
    (SELECT COUNT(*) FROM DamageReports) AS IssueReports;
GO

-- Stored Procedures
CREATE PROCEDURE sp_AddEquipment
    @EquipmentName VARCHAR(150),
    @Category VARCHAR(100),
    @LocationID INT = NULL,
    @Quantity INT,
    @Condition VARCHAR(30),
    @DateAcquired DATE,
    @Status VARCHAR(30)
AS
BEGIN
    SET NOCOUNT ON;
    INSERT INTO Equipment (EquipmentName, Category, LocationID, Quantity, Condition, DateAcquired, Status)
    VALUES (@EquipmentName, @Category, @LocationID, @Quantity, @Condition, @DateAcquired, @Status);

    SELECT CAST(SCOPE_IDENTITY() AS INT) AS EquipmentID;
END;
GO

CREATE PROCEDURE sp_UpdateEquipment
    @EquipmentID INT,
    @EquipmentName VARCHAR(150),
    @Category VARCHAR(100),
    @LocationID INT = NULL,
    @Quantity INT,
    @Condition VARCHAR(30),
    @DateAcquired DATE,
    @Status VARCHAR(30)
AS
BEGIN
    SET NOCOUNT ON;
    UPDATE Equipment
    SET EquipmentName = @EquipmentName,
        Category = @Category,
        LocationID = @LocationID,
        Quantity = @Quantity,
        Condition = @Condition,
        DateAcquired = @DateAcquired,
        Status = @Status
    WHERE EquipmentID = @EquipmentID;
END;
GO

CREATE PROCEDURE sp_DeleteEquipment
    @EquipmentID INT
AS
BEGIN
    SET NOCOUNT ON;
    DELETE FROM Equipment WHERE EquipmentID = @EquipmentID;
END;
GO

CREATE PROCEDURE sp_IssueEquipment
    @EquipmentID INT,
    @IssuedTo VARCHAR(150),
    @BorrowerID VARCHAR(50),
    @Quantity INT,
    @IssueDate DATE,
    @ExpectedReturnDate DATE
AS
BEGIN
    SET NOCOUNT ON;
    BEGIN TRY
        BEGIN TRANSACTION;

        DECLARE @Stock INT;
        SELECT @Stock = Quantity FROM Equipment WITH (UPDLOCK, ROWLOCK) WHERE EquipmentID = @EquipmentID;

        IF @Stock IS NULL
            THROW 50001, 'Equipment not found.', 1;

        IF @Stock < @Quantity
            THROW 50002, 'Not enough available stock.', 1;

        -- Upsert borrower record for future selection while preserving external alphanumeric ID
        IF EXISTS (SELECT 1 FROM Borrowers WHERE StudentEmployeeID = @BorrowerID)
            UPDATE Borrowers SET FullName = @IssuedTo WHERE StudentEmployeeID = @BorrowerID;
        ELSE
            INSERT INTO Borrowers (StudentEmployeeID, FullName) VALUES (@BorrowerID, @IssuedTo);

        INSERT INTO IssuedEquipment (EquipmentID, IssuedTo, BorrowerID, Quantity, IssueDate, ExpectedReturnDate, Status)
        VALUES (@EquipmentID, @IssuedTo, @BorrowerID, @Quantity, @IssueDate, @ExpectedReturnDate, 'Issued');

        UPDATE Equipment
        SET Quantity = Quantity - @Quantity,
            Status = CASE WHEN Quantity - @Quantity = 0 THEN 'Issued' ELSE Status END
        WHERE EquipmentID = @EquipmentID;

        SELECT CAST(SCOPE_IDENTITY() AS INT) AS IssueID;

        COMMIT TRANSACTION;
    END TRY
    BEGIN CATCH
        IF @@TRANCOUNT > 0 ROLLBACK TRANSACTION;
        THROW;
    END CATCH;
END;
GO

CREATE PROCEDURE sp_ReturnEquipment
    @IssueID INT,
    @Condition VARCHAR(30),
    @ReturnDate DATE
AS
BEGIN
    SET NOCOUNT ON;
    BEGIN TRY
        BEGIN TRANSACTION;

        DECLARE @EquipmentID INT, @Qty INT;
        SELECT @EquipmentID = EquipmentID, @Qty = Quantity
        FROM IssuedEquipment
        WHERE IssueID = @IssueID AND Status = 'Issued';

        IF @EquipmentID IS NULL
            THROW 50003, 'Issue record not found or already returned.', 1;

        INSERT INTO ReturnedEquipment (IssueID, Condition, ReturnDate)
        VALUES (@IssueID, @Condition, @ReturnDate);

        UPDATE IssuedEquipment SET Status = 'Returned' WHERE IssueID = @IssueID;

        IF @Condition = 'Damaged'
            UPDATE Equipment
            SET Condition = 'Damaged',
                Status = CASE WHEN Quantity = 0 THEN 'Damaged' ELSE Status END
            WHERE EquipmentID = @EquipmentID;
        ELSE
            UPDATE Equipment
            SET Quantity = Quantity + @Qty,
                Status = CASE WHEN Status IN ('Issued', 'Unavailable') THEN 'Available' ELSE Status END
            WHERE EquipmentID = @EquipmentID;

        SELECT CAST(SCOPE_IDENTITY() AS INT) AS ReturnID;

        COMMIT TRANSACTION;
    END TRY
    BEGIN CATCH
        IF @@TRANCOUNT > 0 ROLLBACK TRANSACTION;
        THROW;
    END CATCH;
END;
GO

CREATE PROCEDURE sp_AddDamageReport
    @EquipmentID INT,
    @LocationID INT = NULL,
    @ReportedBy VARCHAR(150),
    @DateReported DATE,
    @IssueType VARCHAR(100),
    @IssueDescription VARCHAR(MAX)
AS
BEGIN
    SET NOCOUNT ON;
    BEGIN TRY
        BEGIN TRANSACTION;

        IF NOT EXISTS (SELECT 1 FROM Equipment WHERE EquipmentID = @EquipmentID)
            THROW 50004, 'Selected equipment does not exist.', 1;

        INSERT INTO DamageReports (EquipmentID, LocationID, ReportedBy, DateReported, IssueType, IssueDescription, Status)
        VALUES (@EquipmentID, @LocationID, @ReportedBy, @DateReported, @IssueType, @IssueDescription, 'Open');

        DECLARE @NewReportID INT = CAST(SCOPE_IDENTITY() AS INT);

        IF @IssueType IN ('Hardware Damage', 'Power / Electrical Issue', 'Missing Parts / Accessories')
        BEGIN
            UPDATE Equipment
            SET Condition = 'Damaged',
                Status = CASE WHEN Status = 'Available' THEN 'Damaged' ELSE Status END
            WHERE EquipmentID = @EquipmentID;
        END

        SELECT @NewReportID AS ReportID;

        COMMIT TRANSACTION;
    END TRY
    BEGIN CATCH
        IF @@TRANCOUNT > 0 ROLLBACK TRANSACTION;
        THROW;
    END CATCH;
END;
GO
