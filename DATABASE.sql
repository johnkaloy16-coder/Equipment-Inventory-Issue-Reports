IF DB_ID('CampusEquipmentsDB') IS NULL
    CREATE DATABASE CampusEquipmentsDB;
GO

USE CampusEquipmentsDB;
GO

CREATE TABLE Equipment (
    EquipmentID VARCHAR(20) NOT NULL PRIMARY KEY,
    EquipmentName VARCHAR(150) NOT NULL,
    Category VARCHAR(100) NOT NULL,
    Quantity INT NOT NULL CONSTRAINT DF_Equipment_Quantity DEFAULT 1,
    Condition VARCHAR(30) NOT NULL CONSTRAINT DF_Equipment_Condition DEFAULT 'Good',
    DateAcquired DATE NOT NULL CONSTRAINT DF_Equipment_DateAcquired DEFAULT CAST(GETDATE() AS DATE),
    Status VARCHAR(30) NOT NULL CONSTRAINT DF_Equipment_Status DEFAULT 'Available',
    CONSTRAINT CK_Equipment_Quantity CHECK (Quantity >= 0)
);
GO

CREATE TABLE IssuedEquipment (
    IssueID INT IDENTITY(1,1) PRIMARY KEY,
    EquipmentID VARCHAR(20) NOT NULL,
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

CREATE TABLE ReturnedEquipment (
    ReturnID INT IDENTITY(1,1) PRIMARY KEY,
    IssueID INT NOT NULL,
    Condition VARCHAR(30) NOT NULL,
    ReturnDate DATE NOT NULL CONSTRAINT DF_Returned_ReturnDate DEFAULT CAST(GETDATE() AS DATE),
    CONSTRAINT FK_Returned_Issued FOREIGN KEY (IssueID) REFERENCES IssuedEquipment(IssueID),
    CONSTRAINT UQ_Returned_Issue UNIQUE (IssueID)
);
GO

CREATE INDEX IX_Equipment_Status ON Equipment(Status);
CREATE INDEX IX_Equipment_Category ON Equipment(Category);
CREATE INDEX IX_Issued_Equipment ON IssuedEquipment(EquipmentID);
CREATE INDEX IX_Issued_Status ON IssuedEquipment(Status);
GO

CREATE VIEW vw_EquipmentRecords AS
SELECT EquipmentID, EquipmentName, Category, Quantity, Condition, DateAcquired, Status
FROM Equipment;
GO

CREATE VIEW vw_AvailableEquipment AS
SELECT EquipmentID, EquipmentName, Quantity AS AvailableStock
FROM Equipment
WHERE Status = 'Available' AND Quantity > 0;
GO

CREATE VIEW vw_PendingReturns AS
SELECT i.IssueID, i.IssuedTo AS Name, e.EquipmentName AS Equipment, i.Quantity, i.IssueDate, i.ExpectedReturnDate
FROM IssuedEquipment i
INNER JOIN Equipment e ON e.EquipmentID = i.EquipmentID
WHERE i.Status = 'Issued';
GO

CREATE VIEW vw_ReturnedItems AS
SELECT r.ReturnID, i.IssuedTo AS Name, e.EquipmentName AS Equipment, r.Condition, r.ReturnDate AS ReturnedDate
FROM ReturnedEquipment r
INNER JOIN IssuedEquipment i ON i.IssueID = r.IssueID
INNER JOIN Equipment e ON e.EquipmentID = i.EquipmentID;
GO

CREATE VIEW vw_ReturnedSummary AS
SELECT
    COUNT(*) AS TotalReturned,
    SUM(CASE WHEN Condition = 'Good' THEN 1 ELSE 0 END) AS GoodCondition,
    SUM(CASE WHEN Condition = 'Damaged' THEN 1 ELSE 0 END) AS Damaged
FROM ReturnedEquipment;
GO

CREATE VIEW vw_DashboardCounts AS
SELECT
    (SELECT ISNULL(SUM(Quantity), 0) FROM Equipment)
    + (SELECT ISNULL(SUM(Quantity), 0) FROM IssuedEquipment WHERE Status = 'Issued')
    + (SELECT ISNULL(SUM(i.Quantity), 0) FROM ReturnedEquipment r INNER JOIN IssuedEquipment i ON i.IssueID = r.IssueID WHERE r.Condition = 'Damaged') AS TotalEquipment,
    (SELECT ISNULL(SUM(Quantity), 0) FROM Equipment WHERE Status = 'Available') AS AvailableEquipment,
    (SELECT ISNULL(SUM(Quantity), 0) FROM Equipment WHERE Condition = 'Damaged' OR Status = 'Damaged')
    + (SELECT ISNULL(SUM(i.Quantity), 0) FROM ReturnedEquipment r INNER JOIN IssuedEquipment i ON i.IssueID = r.IssueID WHERE r.Condition = 'Damaged') AS DamagedEquipment,
    (SELECT ISNULL(SUM(Quantity), 0) FROM IssuedEquipment WHERE Status = 'Issued') AS IssuedEquipment;
GO

CREATE PROCEDURE sp_AddEquipment
    @EquipmentID VARCHAR(20),
    @EquipmentName VARCHAR(150),
    @Category VARCHAR(100),
    @Quantity INT,
    @Condition VARCHAR(30),
    @DateAcquired DATE,
    @Status VARCHAR(30)
AS
BEGIN
    SET NOCOUNT ON;
    INSERT INTO Equipment (EquipmentID, EquipmentName, Category, Quantity, Condition, DateAcquired, Status)
    VALUES (@EquipmentID, @EquipmentName, @Category, @Quantity, @Condition, @DateAcquired, @Status);
END;
GO

CREATE PROCEDURE sp_UpdateEquipment
    @EquipmentID VARCHAR(20),
    @EquipmentName VARCHAR(150),
    @Category VARCHAR(100),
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
        Quantity = @Quantity,
        Condition = @Condition,
        DateAcquired = @DateAcquired,
        Status = @Status
    WHERE EquipmentID = @EquipmentID;
END;
GO

CREATE PROCEDURE sp_DeleteEquipment
    @EquipmentID VARCHAR(20)
AS
BEGIN
    SET NOCOUNT ON;
    DELETE FROM Equipment WHERE EquipmentID = @EquipmentID;
END;
GO

CREATE PROCEDURE sp_IssueEquipment
    @EquipmentID VARCHAR(20),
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

        INSERT INTO IssuedEquipment (EquipmentID, IssuedTo, BorrowerID, Quantity, IssueDate, ExpectedReturnDate, Status)
        VALUES (@EquipmentID, @IssuedTo, @BorrowerID, @Quantity, @IssueDate, @ExpectedReturnDate, 'Issued');

        UPDATE Equipment
        SET Quantity = Quantity - @Quantity,
            Status = CASE WHEN Quantity - @Quantity = 0 THEN 'Issued' ELSE Status END
        WHERE EquipmentID = @EquipmentID;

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

        DECLARE @EquipmentID VARCHAR(20), @Qty INT;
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
            SET Status = CASE WHEN Quantity = 0 THEN 'Unavailable' ELSE Status END
            WHERE EquipmentID = @EquipmentID;
        ELSE
            UPDATE Equipment
            SET Quantity = Quantity + @Qty,
                Status = CASE WHEN Status IN ('Issued', 'Unavailable') THEN 'Available' ELSE Status END
            WHERE EquipmentID = @EquipmentID;

        COMMIT TRANSACTION;
    END TRY
    BEGIN CATCH
        IF @@TRANCOUNT > 0 ROLLBACK TRANSACTION;
        THROW;
    END CATCH;
END;
GO