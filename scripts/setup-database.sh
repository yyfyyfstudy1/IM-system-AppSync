#!/bin/bash

# 数据库设置脚本
# 使用方法: ./scripts/setup-database.sh

set -e

echo "🗄️  设置数据库..."

# 获取数据库信息
RDS_ENDPOINT="clinic-demo-sqlserver.c0jnla4aqodu.ap-southeast-2.rds.amazonaws.com"
DB_USERNAME="sa_demo"
DB_PASSWORD=$(aws secretsmanager get-secret-value --secret-id clinic-demo-sqlserver-credentials --query 'SecretString' --output text | jq -r '.password')

echo "📍 RDS 端点: $RDS_ENDPOINT"
echo "👤 用户名: $DB_USERNAME"

# 检查是否安装了 sqlcmd
if ! command -v sqlcmd &> /dev/null; then
    echo "❌ 需要安装 sqlcmd 来连接 SQL Server"
    echo "请安装 Microsoft SQL Server Command Line Utilities"
    echo "或者使用 AWS 控制台的 Query Editor v2"
    echo ""
    echo "📝 手动设置步骤："
    echo "1. 打开 AWS 控制台"
    echo "2. 进入 RDS 服务"
    echo "3. 选择 clinic-demo-sqlserver 实例"
    echo "4. 点击 'Query Editor v2'"
    echo "5. 使用以下凭据连接："
    echo "   - 端点: $RDS_ENDPOINT"
    echo "   - 端口: 1433"
    echo "   - 用户名: $DB_USERNAME"
    echo "   - 密码: $DB_PASSWORD"
    echo "6. 执行 sql/complete-setup.sql 文件中的内容"
    exit 1
fi

# 执行 SQL 脚本
echo "📝 执行数据库设置脚本..."
sqlcmd -S "$RDS_ENDPOINT,1433" -U "$DB_USERNAME" -P "$DB_PASSWORD" -i ../sql/complete-setup.sql

echo "✅ 数据库设置完成！"


