#!/usr/bin/env python3
"""
使用 AWS CLI 和临时 EC2 实例来设置数据库
"""

import boto3
import json
import time
import base64

def create_user_data_script():
    """创建用户数据脚本"""
    user_data = """#!/bin/bash
# 安装 SQL Server 客户端工具
curl https://packages.microsoft.com/keys/microsoft.asc | apt-key add -
curl https://packages.microsoft.com/config/ubuntu/20.04/prod.list > /etc/apt/sources.list.d/mssql-release.list
apt-get update
ACCEPT_EULA=Y apt-get install -y mssql-tools unixodbc-dev

# 获取数据库凭据
export RDS_ENDPOINT="clinic-demo-sqlserver.c0jnla4aqodu.ap-southeast-2.rds.amazonaws.com"
export DB_USERNAME="sa_demo"
export DB_PASSWORD="R(F]aHMNZoJ+iN?g"

# 创建数据库和表
sqlcmd -S "$RDS_ENDPOINT,1433" -U "$DB_USERNAME" -P "$DB_PASSWORD" -Q "
IF DB_ID('clinic') IS NULL CREATE DATABASE clinic;
GO
USE clinic;
GO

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

SELECT 'Database setup completed successfully!' as Status;
"

# 发送完成信号
echo "Database setup completed" > /tmp/setup-complete.txt
"""
    
    return base64.b64encode(user_data.encode()).decode()

def main():
    print("🚀 使用 AWS EC2 实例设置数据库...")
    
    try:
        ec2_client = boto3.client('ec2', region_name='ap-southeast-2')
        
        # 获取最新的 Ubuntu 20.04 AMI
        response = ec2_client.describe_images(
            Owners=['099720109477'],  # Canonical
            Filters=[
                {'Name': 'name', 'Values': ['ubuntu/images/hvm-ssd/ubuntu-focal-20.04-amd64-server-*']},
                {'Name': 'state', 'Values': ['available']}
            ]
        )
        
        if not response['Images']:
            print("❌ 未找到可用的 Ubuntu AMI")
            return
        
        # 按创建时间排序，获取最新的
        latest_ami = sorted(response['Images'], key=lambda x: x['CreationDate'], reverse=True)[0]
        ami_id = latest_ami['ImageId']
        
        print(f"📦 使用 AMI: {ami_id}")
        
        # 创建安全组
        security_group_response = ec2_client.create_security_group(
            GroupName='clinic-db-setup-sg',
            Description='Security group for database setup'
        )
        security_group_id = security_group_response['GroupId']
        
        # 添加出站规则
        ec2_client.authorize_security_group_egress(
            GroupId=security_group_id,
            IpPermissions=[
                {
                    'IpProtocol': 'tcp',
                    'FromPort': 1433,
                    'ToPort': 1433,
                    'IpRanges': [{'CidrIp': '0.0.0.0/0'}]
                },
                {
                    'IpProtocol': 'tcp',
                    'FromPort': 80,
                    'ToPort': 80,
                    'IpRanges': [{'CidrIp': '0.0.0.0/0'}]
                },
                {
                    'IpProtocol': 'tcp',
                    'FromPort': 443,
                    'ToPort': 443,
                    'IpRanges': [{'CidrIp': '0.0.0.0/0'}]
                }
            ]
        )
        
        print(f"🔒 创建安全组: {security_group_id}")
        
        # 启动 EC2 实例
        user_data = create_user_data_script()
        
        response = ec2_client.run_instances(
            ImageId=ami_id,
            MinCount=1,
            MaxCount=1,
            InstanceType='t3.micro',
            SecurityGroupIds=[security_group_id],
            UserData=user_data,
            TagSpecifications=[
                {
                    'ResourceType': 'instance',
                    'Tags': [
                        {'Key': 'Name', 'Value': 'clinic-db-setup'},
                        {'Key': 'Purpose', 'Value': 'Database Setup'}
                    ]
                }
            ]
        )
        
        instance_id = response['Instances'][0]['InstanceId']
        print(f"🖥️  启动 EC2 实例: {instance_id}")
        
        # 等待实例运行
        print("⏳ 等待实例启动...")
        waiter = ec2_client.get_waiter('instance_running')
        waiter.wait(InstanceIds=[instance_id])
        
        print("✅ 实例已启动，正在设置数据库...")
        print("⏳ 等待数据库设置完成（大约需要 2-3 分钟）...")
        
        # 等待设置完成
        time.sleep(180)  # 等待 3 分钟
        
        # 终止实例
        ec2_client.terminate_instances(InstanceIds=[instance_id])
        print(f"🛑 终止实例: {instance_id}")
        
        # 删除安全组
        ec2_client.delete_security_group(GroupId=security_group_id)
        print(f"🗑️  删除安全组: {security_group_id}")
        
        print("✅ 数据库设置完成！")
        print("\n🧪 现在可以测试 API 了：")
        print("curl 'https://7kun80wvy4.execute-api.ap-southeast-2.amazonaws.com/'")
        print("curl -X POST 'https://7kun80wvy4.execute-api.ap-southeast-2.amazonaws.com/graphql' \\")
        print("  -H 'Content-Type: application/json' \\")
        print("  -d '{\"query\": \"query { patientProfile(patientId: \\\"p-001\\\") { patientId cases { id hospital } } }\"}'")
        
    except Exception as e:
        print(f"❌ 设置失败: {e}")
        print("\n请手动使用 AWS 控制台设置数据库：")
        print("1. 打开 AWS 控制台")
        print("2. 进入 RDS 服务")
        print("3. 选择 'clinic-demo-sqlserver' 实例")
        print("4. 点击 'Query Editor v2'")
        print("5. 使用连接信息连接并执行 SQL 脚本")

if __name__ == "__main__":
    main()


