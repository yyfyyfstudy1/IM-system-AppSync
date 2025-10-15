#!/bin/bash

# 测试数据库连接脚本
# 使用方法: ./scripts/test-db-connection.sh

set -e

echo "🔍 测试数据库连接..."

# 获取数据库信息
RDS_ENDPOINT="clinic-demo-sqlserver.c0jnla4aqodu.ap-southeast-2.rds.amazonaws.com"
DB_USERNAME="sa_demo"
DB_PASSWORD=$(aws secretsmanager get-secret-value --secret-id clinic-demo-sqlserver-credentials --query 'SecretString' --output text | jq -r '.password')

echo "📍 RDS 端点: $RDS_ENDPOINT"
echo "👤 用户名: $DB_USERNAME"
echo "🔑 密码: ${DB_PASSWORD:0:3}***"

# 使用 Python 测试连接
python3 -c "
import pyodbc
import sys

try:
    conn_str = f'DRIVER={{ODBC Driver 17 for SQL Server}};SERVER={RDS_ENDPOINT},1433;DATABASE=master;UID={DB_USERNAME};PWD={DB_PASSWORD};Encrypt=yes;TrustServerCertificate=yes;'
    conn = pyodbc.connect(conn_str)
    cursor = conn.cursor()
    cursor.execute('SELECT 1 as test')
    result = cursor.fetchone()
    print('✅ 数据库连接成功！')
    print(f'测试查询结果: {result[0]}')
    conn.close()
except Exception as e:
    print(f'❌ 数据库连接失败: {e}')
    sys.exit(1)
" 2>/dev/null || echo "❌ 需要安装 pyodbc: pip install pyodbc"


