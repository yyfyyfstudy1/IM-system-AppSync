# API Gateway + Lambda(.NET 8 + Hot Chocolate GraphQL) + RDS for SQL Server + Secrets Manager

这是一个完整的**能直接跑起来**的最小可用示例，包含：

- **Terraform**：一键建好 API Gateway、Lambda、RDS(SQL Server Express)、Security Group、IAM、Secrets
- **.NET 8 代码**：Hot Chocolate GraphQL（`/graphql`），查询 `patientProfile(patientId)`，从 SQL Server 读数据
- **SQL 假数据脚本**：可用 AWS 控制台 Query Editor v2 或任何 SQL 客户端执行

> ⚠️ **安全提醒**：为了快速上手，RDS 被设为 **Publicly Accessible（仅演示环境用）**，安全组 1433 端口对外开放。上线前请务必改为私网 VPC + 精确放行。

## 📁 项目结构

```
demo-api-gw-lambda-graphql-sqlserver/
├─ terraform/                    # Terraform 基础设施代码
│  ├─ main.tf
│  ├─ variables.tf
│  └─ outputs.tf
├─ src/ClinicProfile.Api/        # .NET 8 Lambda 函数
│  ├─ ClinicProfile.Api.csproj
│  ├─ Program.cs
│  ├─ LambdaEntryPoint.cs
│  ├─ Graph/
│  │  ├─ Query.cs
│  │  └─ Types.cs
│  ├─ Data/
│  │  ├─ PatientRepository.cs
│  │  └─ DbModels.cs
│  └─ appsettings.json
├─ sql/                          # SQL 数据库脚本
│  ├─ 01-create-database.sql
│  ├─ 02-create-tables.sql
│  ├─ 03-insert-sample-data.sql
│  └─ complete-setup.sql
├─ scripts/                      # 构建和部署脚本
│  ├─ build.sh
│  ├─ deploy.sh
│  ├─ destroy.sh
│  └─ test-graphql.sh
└─ publish/                      # 构建输出目录
```

## 🚀 快速开始

### 前置要求

- **Terraform** v1.5+
- **.NET 8 SDK**
- **AWS CLI** 已配置凭证
- **jq**（用于测试脚本）

### 1. 构建 Lambda 包

```bash
./scripts/build.sh
```

### 2. 部署到 AWS

```bash
./scripts/deploy.sh
```

### 3. 设置数据库

部署完成后，Terraform 会输出 RDS 端点地址。使用 AWS 控制台的 Query Editor v2 连接到数据库，执行：

```sql
-- 执行完整设置脚本
-- 文件位置: sql/complete-setup.sql
```

### 4. 测试 API

```bash
# 使用部署输出的 API URL 进行测试
./scripts/test-graphql.sh https://your-api-url.execute-api.region.amazonaws.com
```

## 🔧 详细说明

### Terraform 配置

- **RDS SQL Server Express**：`db.t3.micro` 实例，20GB 存储
- **Lambda 函数**：.NET 8 运行时，ARM64 架构
- **API Gateway HTTP API**：支持 `/graphql` 和 `/` 路由
- **Secrets Manager**：存储数据库凭据
- **IAM 角色**：Lambda 执行和 Secrets 访问权限

### .NET 8 应用

- **Hot Chocolate GraphQL**：提供 GraphQL 端点
- **Dapper**：轻量级 ORM，用于 SQL Server 查询
- **AWS Secrets Manager**：安全获取数据库凭据
- **Lambda 集成**：通过 API Gateway 触发

### GraphQL Schema

```graphql
type Query {
  patientProfile(patientId: String!): PatientProfile
}

type PatientProfile {
  patientId: String!
  cases: [CaseItem!]!
  prescriptions: [PrescriptionItem!]!
  visitedDoctors: [DoctorVisitItem!]!
  posts: [PostItem!]!
  updatedAt: DateTime!
}

type CaseItem {
  id: String!
  hospital: String!
  date: DateTime
  summary: String
}

type PrescriptionItem {
  id: String!
  drug: String!
  dosage: String!
  issuedAt: DateTime
}

type DoctorVisitItem {
  doctorId: String!
  doctorName: String!
  department: String!
  lastVisitAt: DateTime
}

type PostItem {
  id: String!
  title: String!
  excerpt: String
  publishedAt: DateTime
}
```

### 示例查询

```graphql
query {
  patientProfile(patientId: "p-001") {
    patientId
    cases { 
      id 
      hospital 
      date 
      summary 
    }
    prescriptions { 
      id 
      drug 
      dosage 
      issuedAt 
    }
    visitedDoctors { 
      doctorId 
      doctorName 
      department 
      lastVisitAt 
    }
    posts { 
      id 
      title 
      excerpt 
      publishedAt 
    }
    updatedAt
  }
}
```

## 🛠️ 开发指南

### 本地开发

1. **修改代码**：编辑 `src/ClinicProfile.Api/` 下的文件
2. **重新构建**：运行 `./scripts/build.sh`
3. **重新部署**：运行 `./scripts/deploy.sh`

### 添加新的 GraphQL 查询

1. 在 `Graph/Query.cs` 中添加新方法
2. 在 `Graph/Types.cs` 中定义返回类型
3. 在 `Data/PatientRepository.cs` 中添加数据访问逻辑

### 数据库修改

1. 修改 `sql/` 目录下的脚本
2. 在 RDS 中执行新的 SQL 脚本
3. 更新 `Data/DbModels.cs` 中的模型类

## 🔒 安全注意事项

### 生产环境配置

1. **RDS 安全**：
   - 将 RDS 移到私有子网
   - 限制安全组只允许 Lambda 访问
   - 启用加密和备份

2. **Lambda 安全**：
   - 使用 VPC 配置
   - 最小权限原则
   - 启用 X-Ray 跟踪

3. **API Gateway 安全**：
   - 添加 API 密钥
   - 配置 CORS
   - 启用访问日志

### 环境变量

- `SECRET_NAME`：Secrets Manager 中的密钥名称
- `REGION`：AWS 区域
- `RDS_ENDPOINT`：RDS 数据库端点

## 🧪 测试

### 健康检查

```bash
curl https://your-api-url.execute-api.region.amazonaws.com/
```

### GraphQL Playground

访问：`https://your-api-url.execute-api.region.amazonaws.com/graphql`

### 自动化测试

```bash
./scripts/test-graphql.sh https://your-api-url.execute-api.region.amazonaws.com
```

## 🗑️ 清理资源

```bash
./scripts/destroy.sh
```

⚠️ **注意**：这将删除所有 AWS 资源，包括数据库中的数据。

## 📝 故障排除

### 常见问题

1. **Lambda 超时**：检查 RDS 连接和查询性能
2. **数据库连接失败**：验证安全组和网络配置
3. **GraphQL 错误**：检查 Lambda 日志和数据库数据

### 查看日志

```bash
# 查看 Lambda 日志
aws logs tail /aws/lambda/clinic-demo-api --follow

# 查看 API Gateway 日志
aws logs tail /aws/apigateway/clinic-demo-httpapi --follow
```

## 📚 相关文档

- [AWS Lambda .NET 开发指南](https://docs.aws.amazon.com/lambda/latest/dg/dotnet-programming-model.html)
- [Hot Chocolate GraphQL 文档](https://chillicream.com/docs/hotchocolate)
- [Terraform AWS Provider](https://registry.terraform.io/providers/hashicorp/aws/latest/docs)
- [AWS RDS SQL Server](https://docs.aws.amazon.com/AmazonRDS/latest/UserGuide/CHAP_SQLServer.html)

## 🤝 贡献

欢迎提交 Issue 和 Pull Request！

## 📄 许可证

MIT License