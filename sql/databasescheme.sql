-- SQL Server schema for Festival Manager (connect to the SQL Server instance on port 1433).
-- Run this script in SSMS, Azure Data Studio, or sqlcmd.
IF DB_ID(N'festival_ops') IS NULL
    CREATE DATABASE festival_ops;
GO

USE festival_ops;
GO

IF OBJECT_ID(N'dbo.people', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.people (
        person_id INT IDENTITY(1,1) NOT NULL CONSTRAINT pk_people PRIMARY KEY,
        name NVARCHAR(120) NOT NULL,
        telephone NVARCHAR(30) NOT NULL,
        email NVARCHAR(254) NOT NULL,
        role NVARCHAR(20) NOT NULL,
        fee DECIMAL(10,2) NULL,
        hourly_rate DECIMAL(8,2) NULL,
        employment_type NVARCHAR(20) NULL,
        weekly_hours TINYINT NULL,
        CONSTRAINT uq_people_email UNIQUE (email),
        CONSTRAINT chk_people_role CHECK (role IN (N'Performer', N'Crew', N'Vendor')),
        CONSTRAINT chk_role_details CHECK (
            (role=N'Performer' AND fee IS NOT NULL AND fee>=0 AND hourly_rate IS NULL AND employment_type IS NULL AND weekly_hours IS NULL) OR
            (role=N'Crew' AND fee IS NULL AND hourly_rate IS NOT NULL AND hourly_rate>=0 AND employment_type IN (N'FullTime',N'PartTime') AND weekly_hours IS NOT NULL AND
                ((employment_type=N'FullTime' AND weekly_hours BETWEEN 25 AND 40) OR (employment_type=N'PartTime' AND weekly_hours BETWEEN 1 AND 24))) OR
            (role=N'Vendor' AND fee IS NULL AND hourly_rate IS NULL AND employment_type IS NULL AND weekly_hours IS NULL)
        )
    );
END;
GO

IF OBJECT_ID(N'dbo.performer_genres', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.performer_genres (
        person_id INT NOT NULL,
        genre NVARCHAR(80) NOT NULL,
        CONSTRAINT pk_performer_genres PRIMARY KEY (person_id, genre),
        CONSTRAINT fk_genres_person FOREIGN KEY (person_id) REFERENCES dbo.people(person_id) ON DELETE CASCADE
    );
END;
GO

IF OBJECT_ID(N'dbo.vendor_categories', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.vendor_categories (
        person_id INT NOT NULL,
        category NVARCHAR(80) NOT NULL,
        CONSTRAINT pk_vendor_categories PRIMARY KEY (person_id, category),
        CONSTRAINT fk_categories_person FOREIGN KEY (person_id) REFERENCES dbo.people(person_id) ON DELETE CASCADE
    );
END;
GO
