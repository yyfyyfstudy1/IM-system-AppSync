#!/bin/bash

# GraphQL API 测试脚本
# 使用方法: ./scripts/test-graphql.sh <API_URL>

set -e

if [ -z "$1" ]; then
    echo "❌ 请提供 API URL"
    echo "使用方法: ./scripts/test-graphql.sh <API_URL>"
    echo "例如: ./scripts/test-graphql.sh https://abc123.execute-api.ap-southeast-2.amazonaws.com"
    exit 1
fi

API_URL="$1"
GRAPHQL_URL="${API_URL}/graphql"

echo "🧪 测试 GraphQL API..."
echo "📍 API URL: $GRAPHQL_URL"
echo ""

# 测试健康检查
echo "1️⃣ 测试健康检查..."
curl -s "${API_URL}/" | jq '.' || echo "健康检查失败"
echo ""

# 测试 GraphQL 查询
echo "2️⃣ 测试 GraphQL 查询..."
curl -X POST "${GRAPHQL_URL}" \
  -H "Content-Type: application/json" \
  -d '{
    "query": "query { patientProfile(patientId: \"p-001\") { patientId cases { id hospital date summary } prescriptions { id drug dosage issuedAt } visitedDoctors { doctorId doctorName department lastVisitAt } posts { id title excerpt publishedAt } updatedAt } }"
  }' | jq '.' || echo "GraphQL 查询失败"
echo ""

# 测试 GraphQL Playground
echo "3️⃣ GraphQL Playground 可用地址:"
echo "   $GRAPHQL_URL"
echo ""
echo "✅ 测试完成！"


