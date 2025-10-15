-- 创建表结构
IF OBJECT_ID('Cases') IS NOT NULL DROP TABLE Cases;
IF OBJECT_ID('Prescriptions') IS NOT NULL DROP TABLE Prescriptions;
IF OBJECT_ID('DoctorVisits') IS NOT NULL DROP TABLE DoctorVisits;
IF OBJECT_ID('Posts') IS NOT NULL DROP TABLE Posts;
GO

CREATE TABLE Cases (
  Id         VARCHAR(36) PRIMARY KEY,
  PatientId  VARCHAR(36) NOT NULL,
  Hospital   NVARCHAR(100) NOT NULL,
  [Date]     DATETIME NULL,
  Summary    NVARCHAR(400) NULL
);

CREATE TABLE Prescriptions (
  Id         VARCHAR(36) PRIMARY KEY,
  PatientId  VARCHAR(36) NOT NULL,
  Drug       NVARCHAR(100) NOT NULL,
  Dosage     NVARCHAR(100) NOT NULL,
  IssuedAt   DATETIME NULL
);

CREATE TABLE DoctorVisits (
  DoctorId     VARCHAR(36) NOT NULL,
  PatientId    VARCHAR(36) NOT NULL,
  DoctorName   NVARCHAR(100) NOT NULL,
  Department   NVARCHAR(100) NOT NULL,
  LastVisitAt  DATETIME NULL,
  CONSTRAINT PK_DoctorVisit PRIMARY KEY (DoctorId, PatientId)
);

CREATE TABLE Posts (
  Id          VARCHAR(36) PRIMARY KEY,
  PatientId   VARCHAR(36) NOT NULL,
  Title       NVARCHAR(200) NOT NULL,
  Excerpt     NVARCHAR(400) NULL,
  PublishedAt DATETIME NULL
);
GO

