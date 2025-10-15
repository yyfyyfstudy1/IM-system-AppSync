#!/bin/bash

# 部署脚本
# 使用方法: ./scripts/deploy.sh

set -e

echo "🚀 开始部署到 AWS..."

# 确保在项目根目录
cd "$(dirname "$0")/.."

# 检查 Lambda 包是否存在
if [ ! -f "publish/ClinicProfile.Api.zip" ]; then
    echo "❌ Lambda 包不存在，请先运行 ./scripts/build.sh"
    exit 1
fi

# 进入 terraform 目录
cd terraform

# 初始化 Terraform
echo "🔧 初始化 Terraform..."
terraform init

# 应用 Terraform 配置
echo "🚀 部署基础设施..."
terraform apply -auto-approve \
  -var="lambda_package_path=../publish/ClinicProfile.Api.zip"

# 显示输出
echo "✅ 部署完成！"
echo ""
echo "📋 部署信息："
terraform output

echo ""
echo "📝 下一步："
echo "1. 使用 RDS_ENDPOINT 连接到数据库"
echo "2. 执行 sql/complete-setup.sql 创建表和插入数据"
echo "3. 使用 http_api_url 测试 GraphQL API"

