-- 假数据（患者 p-001）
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

