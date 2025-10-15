#!/usr/bin/env python3
"""
数据库设置脚本
通过 CLI 连接 RDS SQL Server 并执行 SQL 脚本
"""

import pyodbc
import json
import boto3
import sys
import os

def get_db_credentials():
    """获取数据库凭据"""
    try:
        # 获取 Secrets Manager 客户端
        secrets_client = boto3.client('secretsmanager', region_name='ap-southeast-2')
        
        # 获取密码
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
        print(f"❌ 获取数据库凭据失败: {e}")
        sys.exit(1)

def create_connection(credentials):
    """创建数据库连接"""
    try:
        # 构建连接字符串
        conn_str = (
            f"DRIVER={{ODBC Driver 17 for SQL Server}};"
            f"SERVER={credentials['server']},{credentials['port']};"
            f"DATABASE=master;"  # 先连接到 master 数据库
            f"UID={credentials['username']};"
            f"PWD={credentials['password']};"
            f"Encrypt=yes;"
            f"TrustServerCertificate=yes;"
        )
        
        print(f"🔗 连接到数据库: {credentials['server']}")
        conn = pyodbc.connect(conn_str)
        print("✅ 数据库连接成功！")
        return conn
    except Exception as e:
        print(f"❌ 数据库连接失败: {e}")
        sys.exit(1)

def execute_sql_script(conn, script_path):
    """执行 SQL 脚本"""
    try:
        with open(script_path, 'r', encoding='utf-8') as file:
            sql_script = file.read()
        
        print(f"📝 执行 SQL 脚本: {script_path}")
        
        # 分割脚本为单独的语句
        statements = [stmt.strip() for stmt in sql_script.split('GO') if stmt.strip()]
        
        cursor = conn.cursor()
        
        for i, statement in enumerate(statements, 1):
            if statement:
                print(f"  执行语句 {i}/{len(statements)}...")
                try:
                    cursor.execute(statement)
                    conn.commit()
                except Exception as e:
                    print(f"  ⚠️  语句 {i} 执行警告: {e}")
                    # 继续执行其他语句
        
        print("✅ SQL 脚本执行完成！")
        
    except Exception as e:
        print(f"❌ 执行 SQL 脚本失败: {e}")
        sys.exit(1)

def verify_data(conn):
    """验证数据是否插入成功"""
    try:
        cursor = conn.cursor()
        
        # 检查各表的记录数
        tables = ['Cases', 'Prescriptions', 'DoctorVisits', 'Posts']
        
        print("\n📊 验证数据插入结果:")
        for table in tables:
            cursor.execute(f"SELECT COUNT(*) FROM {table}")
            count = cursor.fetchone()[0]
            print(f"  {table}: {count} 条记录")
        
        # 检查患者 p-001 的数据
        cursor.execute("SELECT COUNT(*) FROM Cases WHERE PatientId = 'p-001'")
        case_count = cursor.fetchone()[0]
        print(f"\n👤 患者 p-001 的数据:")
        print(f"  病例记录: {case_count} 条")
        
        if case_count > 0:
            print("✅ 数据库设置成功！")
        else:
            print("⚠️  未找到患者 p-001 的数据")
            
    except Exception as e:
        print(f"❌ 验证数据失败: {e}")

def main():
    print("🗄️  开始设置数据库...")
    
    # 获取凭据
    credentials = get_db_credentials()
    
    # 创建连接
    conn = create_connection(credentials)
    
    try:
        # 执行完整的 SQL 脚本
        script_path = os.path.join(os.path.dirname(__file__), '..', 'sql', 'complete-setup.sql')
        execute_sql_script(conn, script_path)
        
        # 验证数据
        verify_data(conn)
        
    finally:
        conn.close()
        print("🔐 数据库连接已关闭")

if __name__ == "__main__":
    main()


