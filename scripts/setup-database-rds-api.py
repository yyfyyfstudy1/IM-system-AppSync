#!/usr/bin/env python3
"""
使用 AWS RDS Data API 设置数据库
不需要安装 ODBC 驱动
"""

import boto3
import json
import sys
import os
import time

def get_rds_cluster_arn():
    """获取 RDS 集群 ARN"""
    try:
        rds_client = boto3.client('rds', region_name='ap-southeast-2')
        response = rds_client.describe_db_instances(DBInstanceIdentifier='clinic-demo-sqlserver')
        
        # 对于 SQL Server，我们需要使用 Data API
        # 但 SQL Server 不支持 Data API，所以我们需要使用其他方法
        print("❌ SQL Server 不支持 RDS Data API")
        print("请使用以下方法之一：")
        print("1. 使用 AWS 控制台的 Query Editor v2")
        print("2. 安装 SQL Server 客户端工具")
        print("3. 使用其他 SQL 客户端")
        return None
        
    except Exception as e:
        print(f"❌ 获取 RDS 信息失败: {e}")
        return None

def create_sql_script():
    """创建简化的 SQL 脚本用于手动执行"""
    script_content = """
-- 完整的数据库设置脚本
-- 在 AWS 控制台的 Query Editor v2 中执行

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
"""
    
    # 保存到文件
    script_path = os.path.join(os.path.dirname(__file__), '..', 'sql', 'manual-setup.sql')
    with open(script_path, 'w', encoding='utf-8') as f:
        f.write(script_content)
    
    print(f"📝 SQL 脚本已保存到: {script_path}")
    return script_path

def get_connection_info():
    """获取连接信息"""
    try:
        secrets_client = boto3.client('secretsmanager', region_name='ap-southeast-2')
        secret_response = secrets_client.get_secret_value(SecretId='clinic-demo-sqlserver-credentials')
        secret_data = json.loads(secret_response['SecretString'])
        
        return {
            'server': 'clinic-demo-sqlserver.c0jnla4aqodu.ap-southeast-2.rds.amazonaws.com',
            'port': 1433,
            'username': secret_data['username'],
            'password': secret_data['password'],
            'database': secret_data['database']
        }
    except Exception as e:
        print(f"❌ 获取连接信息失败: {e}")
        return None

def main():
    print("🗄️  准备数据库设置...")
    
    # 获取连接信息
    conn_info = get_connection_info()
    if not conn_info:
        return
    
    # 创建 SQL 脚本
    script_path = create_sql_script()
    
    print("\n📋 数据库连接信息:")
    print(f"  服务器: {conn_info['server']}")
    print(f"  端口: {conn_info['port']}")
    print(f"  用户名: {conn_info['username']}")
    print(f"  密码: {conn_info['password']}")
    print(f"  数据库: {conn_info['database']}")
    
    print("\n🔧 设置步骤:")
    print("1. 打开 AWS 控制台 (https://console.aws.amazon.com)")
    print("2. 进入 RDS 服务")
    print("3. 选择 'clinic-demo-sqlserver' 实例")
    print("4. 点击 'Query Editor v2'")
    print("5. 使用上述连接信息连接")
    print("6. 复制并执行以下脚本内容:")
    print("\n" + "="*50)
    
    # 显示 SQL 脚本内容
    with open(script_path, 'r', encoding='utf-8') as f:
        print(f.read())
    
    print("="*50)
    print("\n✅ 执行完脚本后，您的 API 就可以正常工作了！")
    print("\n🧪 测试 API:")
    print("curl 'https://7kun80wvy4.execute-api.ap-southeast-2.amazonaws.com/'")
    print("curl -X POST 'https://7kun80wvy4.execute-api.ap-southeast-2.amazonaws.com/graphql' \\")
    print("  -H 'Content-Type: application/json' \\")
    print("  -d '{\"query\": \"query { patientProfile(patientId: \\\"p-001\\\") { patientId cases { id hospital } } }\"}'")

if __name__ == "__main__":
    main()


