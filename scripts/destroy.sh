#!/bin/bash

# 销毁基础设施脚本
# 使用方法: ./scripts/destroy.sh

set -e

echo "🗑️  开始销毁 AWS 资源..."

# 确保在项目根目录
cd "$(dirname "$0")/.."

# 进入 terraform 目录
cd terraform

# 销毁资源
echo "⚠️  警告：这将删除所有 AWS 资源！"
read -p "确认继续？(y/N): " -n 1 -r
echo
if [[ $REPLY =~ ^[Yy]$ ]]; then
    echo "🗑️  销毁基础设施..."
    terraform destroy -auto-approve
    echo "✅ 资源已销毁"
else
    echo "❌ 操作已取消"
fi


