-- MySQL 数据库设置脚本
-- 在 AWS 控制台的 Query Editor v2 中执行

-- 1. 创建数据库（如果不存在）
CREATE DATABASE IF NOT EXISTS clinic;
USE clinic;

-- 2. 删除现有表（如果存在）
DROP TABLE IF EXISTS Cases;
DROP TABLE IF EXISTS Prescriptions;
DROP TABLE IF EXISTS DoctorVisits;
DROP TABLE IF EXISTS Posts;

-- 3. 创建表结构
CREATE TABLE Cases (
  Id         VARCHAR(36) PRIMARY KEY,
  PatientId  VARCHAR(36) NOT NULL,
  Hospital   VARCHAR(100) NOT NULL,
  `Date`     DATETIME NULL,
  Summary    TEXT NULL
);

CREATE TABLE Prescriptions (
  Id         VARCHAR(36) PRIMARY KEY,
  PatientId  VARCHAR(36) NOT NULL,
  Drug       VARCHAR(100) NOT NULL,
  Dosage     VARCHAR(100) NOT NULL,
  IssuedAt   DATETIME NULL
);

CREATE TABLE DoctorVisits (
  DoctorId     VARCHAR(36) NOT NULL,
  PatientId    VARCHAR(36) NOT NULL,
  DoctorName   VARCHAR(100) NOT NULL,
  Department   VARCHAR(100) NOT NULL,
  LastVisitAt  DATETIME NULL,
  PRIMARY KEY (DoctorId, PatientId)
);

CREATE TABLE Posts (
  Id          VARCHAR(36) PRIMARY KEY,
  PatientId   VARCHAR(36) NOT NULL,
  Title       VARCHAR(200) NOT NULL,
  Excerpt     TEXT NULL,
  PublishedAt DATETIME NULL
);

-- 4. 插入假数据（患者 p-001）
INSERT INTO Cases VALUES
('c-1001','p-001','Sydney General','2024-12-01 00:00:00','血常规检查，轻微贫血'),
('c-1002','p-001','Royal North Shore','2025-01-10 00:00:00','胃镜检查，轻度炎症'),
('c-1003','p-001','St Vincent','2025-02-05 00:00:00','年度体检'),
('c-1004','p-001','St Vincent','2025-03-20 00:00:00','复诊'),
('c-1005','p-001','Prince of Wales','2025-04-11 00:00:00','眼科检查');

INSERT INTO Prescriptions VALUES
('rx-2001','p-001','Omeprazole','20mg qd','2025-03-20 00:00:00'),
('rx-2002','p-001','Ferrous Sulfate','325mg qd','2025-01-12 00:00:00'),
('rx-2003','p-001','Vitamin D3','1000IU qd','2025-02-06 00:00:00');

INSERT INTO DoctorVisits VALUES
('d-3001','p-001','Dr. Alice','Gastroenterology','2025-03-20 00:00:00'),
('d-3002','p-001','Dr. Bob','Ophthalmology','2025-04-11 00:00:00'),
('d-3003','p-001','Dr. Carol','GP','2025-02-05 00:00:00');

INSERT INTO Posts VALUES
('post-4001','p-001','我的胃炎管理心得','饮食+作息调整','2025-03-21 00:00:00'),
('post-4002','p-001','体检复盘','指标变化与建议','2025-02-06 00:00:00'),
('post-4003','p-001','眼压偏高注意事项','定期复查','2025-04-12 00:00:00');

-- 5. 验证数据
SELECT 'Cases' as TableName, COUNT(*) as RecordCount FROM Cases
UNION ALL
SELECT 'Prescriptions', COUNT(*) FROM Prescriptions
UNION ALL
SELECT 'DoctorVisits', COUNT(*) FROM DoctorVisits
UNION ALL
SELECT 'Posts', COUNT(*) FROM Posts;

SELECT 'Database setup completed successfully!' as Status;


