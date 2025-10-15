#!/bin/bash

# 构建 Lambda 包脚本
# 使用方法: ./scripts/build.sh

set -e

echo "🔨 开始构建 Lambda 包..."

# 确保在项目根目录
cd "$(dirname "$0")/.."

# 清理之前的构建
echo "🧹 清理之前的构建..."
rm -rf publish/out
rm -f publish/ClinicProfile.Api.zip

# 创建输出目录
mkdir -p publish/out

# 构建 .NET 项目
echo "📦 构建 .NET 项目..."
cd src/ClinicProfile.Api
dotnet restore
dotnet publish -c Release -r linux-arm64 --self-contained false -o ../../publish/out

# 打包 zip
echo "📦 打包 Lambda 部署包..."
cd ../../publish/out
zip -r ../ClinicProfile.Api.zip .

# 显示包信息
echo "✅ 构建完成！"
echo "📁 Lambda 包位置: $(pwd)/../ClinicProfile.Api.zip"
echo "📊 包大小: $(du -h ../ClinicProfile.Api.zip | cut -f1)"

cd ../..

