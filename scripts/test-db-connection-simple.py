#!/usr/bin/env python3
"""
简单的数据库连接测试
"""

import boto3
import json
import requests

def test_api_health():
    """测试 API 健康状态"""
    try:
        response = requests.get("https://7kun80wvy4.execute-api.ap-southeast-2.amazonaws.com/")
        print(f"✅ API 健康检查: {response.status_code}")
        print(f"   响应: {response.json()}")
        return True
    except Exception as e:
        print(f"❌ API 健康检查失败: {e}")
        return False

def test_graphql_simple():
    """测试简单的 GraphQL 查询"""
    try:
        query = {
            "query": "query { __schema { types { name } } }"
        }
        
        response = requests.post(
            "https://7kun80wvy4.execute-api.ap-southeast-2.amazonaws.com/graphql",
            headers={"Content-Type": "application/json"},
            json=query
        )
        
        print(f"✅ GraphQL Schema 查询: {response.status_code}")
        if response.status_code == 200:
            data = response.json()
            if 'errors' in data:
                print(f"   GraphQL 错误: {data['errors']}")
            else:
                print(f"   GraphQL 成功: 找到 {len(data.get('data', {}).get('__schema', {}).get('types', []))} 个类型")
        else:
            print(f"   响应: {response.text}")
        
        return response.status_code == 200
    except Exception as e:
        print(f"❌ GraphQL 测试失败: {e}")
        return False

def test_patient_query():
    """测试患者查询"""
    try:
        query = {
            "query": "query { patientProfile(patientId: \"p-001\") { patientId } }"
        }
        
        response = requests.post(
            "https://7kun80wvy4.execute-api.ap-southeast-2.amazonaws.com/graphql",
            headers={"Content-Type": "application/json"},
            json=query
        )
        
        print(f"✅ 患者查询测试: {response.status_code}")
        data = response.json()
        print(f"   响应: {json.dumps(data, indent=2)}")
        
        if 'errors' in data:
            print("❌ 患者查询失败，可能是数据库连接问题")
            return False
        else:
            print("✅ 患者查询成功！")
            return True
            
    except Exception as e:
        print(f"❌ 患者查询测试失败: {e}")
        return False

def main():
    print("🧪 测试 API 和数据库连接...")
    print("=" * 50)
    
    # 测试 API 健康状态
    print("\n1. 测试 API 健康状态")
    api_ok = test_api_health()
    
    # 测试 GraphQL Schema
    print("\n2. 测试 GraphQL Schema")
    graphql_ok = test_graphql_simple()
    
    # 测试患者查询
    print("\n3. 测试患者查询")
    patient_ok = test_patient_query()
    
    print("\n" + "=" * 50)
    print("📊 测试结果总结:")
    print(f"   API 健康状态: {'✅ 通过' if api_ok else '❌ 失败'}")
    print(f"   GraphQL Schema: {'✅ 通过' if graphql_ok else '❌ 失败'}")
    print(f"   患者查询: {'✅ 通过' if patient_ok else '❌ 失败'}")
    
    if not patient_ok:
        print("\n💡 建议:")
        print("   1. 检查数据库是否已正确设置")
        print("   2. 使用 AWS 控制台的 Query Editor v2 手动执行 SQL 脚本")
        print("   3. 检查 Lambda 函数的数据库连接配置")

if __name__ == "__main__":
    main()


