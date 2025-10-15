-- 完整的数据库设置脚本
-- 在 RDS 建好后，用 Query Editor v2（控制台直接连）或 sqlcmd / SSMS 执行

-- 1. 创建数据库
IF DB_ID('clinic') IS NULL CREATE DATABASE clinic;
GO
USE clinic;
GO

-- 2. 删除现有表（如果存在）
IF OBJECT_ID('Cases') IS NOT NULL DROP TABLE Cases;
IF OBJECT_ID('Prescriptions') IS NOT NULL DROP TABLE Prescriptions;
IF OBJECT_ID('DoctorVisits') IS NOT NULL DROP TABLE DoctorVisits;
IF OBJECT_ID('Posts') IS NOT NULL DROP TABLE Posts;
GO

-- 3. 创建表结构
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

-- 4. 插入假数据（患者 p-001）
INSERT INTO Cases VALUES
('c-1001','p-001','Sydney General','2024-12-01','血常规检查，轻微贫血'),
('c-1002','p-001','Royal North Shore','2025-01-10','胃镜检查，轻度炎症'),
('c-1003','p-001','St Vincent','2025-02-05','年度体检'),
('c-1004','p-001','St Vincent','2025-03-20','复诊'),
('c-1005','p-001','Prince of Wales','2025-04-11','眼科检查');

INSERT INTO Prescriptions VALUES
('rx-2001','p-001','Omeprazole','20mg qd','2025-03-20'),
('rx-2002','p-001','Ferrous Sulfate','325mg qd','2025-01-12'),
('rx-2003','p-001','Vitamin D3','1000IU qd','2025-02-06');

INSERT INTO DoctorVisits VALUES
('d-3001','p-001','Dr. Alice','Gastroenterology','2025-03-20'),
('d-3002','p-001','Dr. Bob','Ophthalmology','2025-04-11'),
('d-3003','p-001','Dr. Carol','GP','2025-02-05');

INSERT INTO Posts VALUES
('post-4001','p-001','我的胃炎管理心得','饮食+作息调整','2025-03-21'),
('post-4002','p-001','体检复盘','指标变化与建议','2025-02-06'),
('post-4003','p-001','眼压偏高注意事项','定期复查','2025-04-12');

-- 5. 验证数据
SELECT 'Cases' as TableName, COUNT(*) as RecordCount FROM Cases
UNION ALL
SELECT 'Prescriptions', COUNT(*) FROM Prescriptions
UNION ALL
SELECT 'DoctorVisits', COUNT(*) FROM DoctorVisits
UNION ALL
SELECT 'Posts', COUNT(*) FROM Posts;

