# GraphQL Clinic Profile API with AI-Powered Page Generation

A production-ready **serverless healthcare API** built with .NET 8, GraphQL, AWS Lambda, and OpenAI integration.

## 🌟 Features

- **GraphQL API** - Hot Chocolate GraphQL server with queries and mutations
- **Patient Management** - Full CRUD operations for patient records
- **Personalized Widget System** 🎯 **NEW!** - Customizable dashboard widgets for each patient
- **AI Page Generation** - Generate custom pages using OpenAI GPT-4
- **AI Health Insights** - AI-powered health analysis and recommendations
- **AWS Serverless** - Lambda functions with API Gateway
- **Database** - AWS RDS for MySQL with Secrets Manager integration
- **Infrastructure as Code** - Terraform for complete AWS setup

## 📁 Project Structure

```
IM-system-AppSync/
├─ terraform/                    # Terraform infrastructure code
│  ├─ main.tf
│  ├─ variables.tf
│  └─ outputs.tf
├─ src/ClinicProfile.Api/        # .NET 8 Lambda function
│  ├─ ClinicProfile.Api.csproj
│  ├─ Program.cs
│  ├─ LambdaEntryPoint.cs
│  ├─ Graph/
│  │  ├─ Query.cs              # GraphQL queries
│  │  ├─ Mutation.cs           # GraphQL mutations
│  │  └─ Types.cs              # GraphQL type definitions
│  ├─ Data/
│  │  ├─ PatientRepository.cs  # Data access layer
│  │  ├─ WidgetRepository.cs   # Widget data access
│  │  └─ DbModels.cs           # Database models
│  ├─ Services/
│  │  ├─ OpenAIPageGeneratorService.cs  # AI page generation
│  │  └─ WidgetContentService.cs        # Widget content generator
│  └─ appsettings.json
├─ sql/                          # SQL database scripts
│  ├─ 01-create-database.sql
│  ├─ 02-create-tables.sql
│  ├─ 03-insert-sample-data.sql
│  ├─ 04-create-patients-table.sql
│  ├─ 05-create-widgets-table.sql
│  └─ mysql-setup.sql
├─ scripts/                      # Build and deployment scripts
│  ├─ build.sh
│  ├─ deploy.sh
│  ├─ destroy.sh
│  └─ test-graphql.sh
└─ publish/                      # Build output directory
```

## 🚀 Quick Start

### Prerequisites

- **Terraform** v1.5+
- **.NET 8 SDK**
- **AWS CLI** configured with credentials
- **OpenAI API Key** for AI features
- **jq** (for test scripts)

### 1. Build Lambda Package

```bash
./scripts/build.sh
```

### 2. Deploy to AWS

```bash
./scripts/deploy.sh
```

### 3. Configure OpenAI

Set the OpenAI API key as an environment variable:

```bash
# For Lambda deployment
aws lambda update-function-configuration \
  --function-name clinic-demo-api \
  --environment "Variables={OPENAI_API_KEY=your-api-key-here,SECRET_NAME=...,REGION=...}"

# For local development
export OPENAI_API_KEY=your-api-key-here
```

Or update `appsettings.json`:

```json
{
  "OpenAI": {
    "ApiKey": "your-api-key-here"
  }
}
```

### 4. Setup Database

After deployment, Terraform outputs the RDS endpoint. Use AWS Query Editor v2 to execute:

```sql
-- Execute the complete setup script
-- Location: sql/mysql-setup.sql
```

### 5. Test API

```bash
./scripts/test-graphql.sh https://your-api-url.execute-api.region.amazonaws.com
```

## 📊 GraphQL API

### Queries

#### Get Patient Profile
```graphql
query {
  patientProfile(patientId: "p-001") {
    patientId
    cases { id hospital date summary }
    prescriptions { id drug dosage issuedAt }
    visitedDoctors { doctorId doctorName department lastVisitAt }
    posts { id title excerpt publishedAt }
    updatedAt
  }
}
```

#### Get Single Patient
```graphql
query {
  patient(patientId: "p-001") {
    id
    name
    email
    phone
    dateOfBirth
    gender
    address
    createdAt
    updatedAt
  }
}
```

#### Get All Patients
```graphql
query {
  patients {
    id
    name
    email
    phone
  }
}
```

### Mutations

#### Create Patient
```graphql
mutation {
  createPatient(input: {
    name: "Jane Smith"
    email: "jane@example.com"
    phone: "+61-400-123-789"
    dateOfBirth: "1990-05-20"
    gender: "Female"
    address: "456 Kent St, Sydney NSW 2000"
  }) {
    patient {
      id
      name
      email
    }
    message
  }
}
```

#### Update Patient
```graphql
mutation {
  updatePatient(input: {
    id: "p-001"
    email: "newemail@example.com"
    phone: "+61-400-999-888"
  }) {
    patient {
      id
      name
      email
      updatedAt
    }
    message
  }
}
```

#### Delete Patient
```graphql
mutation {
  deletePatient(patientId: "p-001") {
    success
    message
  }
}
```

### 🤖 AI-Powered Features

#### Generate Custom Page
Generate HTML, Markdown, React, or Dashboard pages using AI:

```graphql
mutation {
  generatePage(input: {
    description: "Create a patient dashboard showing health metrics with charts"
    pageType: "html"  # Options: html, markdown, react, dashboard
  }) {
    success
    content
    pageType
    tokensUsed
    message
  }
}
```

**Supported Page Types:**
- `html` - Complete responsive HTML pages with inline CSS
- `markdown` - Well-structured Markdown content
- `react` - React functional components with hooks
- `dashboard` - Interactive dashboards with charts and metrics

#### Get Page Suggestions
Get AI-powered page suggestions based on patient data:

```graphql
mutation {
  getPageSuggestions(patientId: "p-001") {
    suggestions
    message
  }
}
```

**Example AI-Generated Pages:**
- Personal health timeline
- Medication tracker dashboard
- Doctor appointment calendar
- Health metrics visualization
- Medical records summary

### 🎯 Personalized Widget System

Create customizable dashboard profiles with modular widgets!

#### Get Personalized Profile with Widgets
```graphql
query {
  personalizedProfile(patientId: "p-001") {
    patientId
    patientName
    widgets {
      id
      type
      title
      size
      row
      column
      content
    }
    layoutConfig
  }
}
```

#### Available Widget Types

Get all available widget types:
```graphql
query {
  availableWidgets {
    type
    title
    description
    defaultSize
  }
}
```

**10 Widget Types Available:**
1. **QuickStats** - Health overview with key metrics
2. **RecentCases** - Recent medical cases
3. **PrescriptionReminder** - Active prescriptions
4. **DoctorCards** - Healthcare providers
5. **HealthTimeline** - Visual health journey
6. **AIInsights** - AI-powered analysis
7. **RecentPosts** - Patient posts
8. **HealthScore** - Overall health grade
9. **UpcomingAppointments** - Scheduled visits
10. **MedicationTracker** - Medication adherence

#### Add Widget to Profile
```graphql
mutation {
  addWidget(input: {
    patientId: "p-001"
    type: AIInsights
    title: "My Health Insights"
    size: FullWidth
    row: 0
    column: 0
  }) {
    widget {
      id
      type
      title
    }
    message
  }
}
```

#### Update Widget
```graphql
mutation {
  updateWidget(input: {
    widgetId: "w-001"
    title: "Updated Title"
    size: Large
    row: 1
    column: 0
  }) {
    widget {
      id
      title
      size
    }
    message
  }
}
```

#### Remove Widget
```graphql
mutation {
  removeWidget(widgetId: "w-001") {
    success
    message
  }
}
```

#### Reorder Widgets
```graphql
mutation {
  reorderWidgets(input: {
    patientId: "p-001"
    positions: [
      { widgetId: "w-001", row: 0, column: 0 },
      { widgetId: "w-002", row: 0, column: 2 },
      { widgetId: "w-003", row: 1, column: 0 }
    ]
  }) {
    widgets {
      id
      row
      column
    }
    message
  }
}
```

#### AI Widget Recommendations
Get personalized widget recommendations:
```graphql
mutation {
  recommendWidgets(patientId: "p-001") {
    recommendations {
      type
      title
      description
      suggestedSize
      priority
    }
    reasoning
    message
  }
}
```

**Widget Features:**
- 🎨 Drag-and-drop layout customization
- 📊 Dynamic content generation
- 🤖 AI-powered widget recommendations
- 📱 Responsive grid system
- 💾 Persistent user preferences
- ⚡ Real-time data updates

## 🔧 Technical Stack

### Backend
- **.NET 8** - Modern C# with minimal APIs
- **Hot Chocolate** - GraphQL server framework
- **Dapper** - Lightweight ORM for MySQL
- **OpenAI SDK** - GPT-4 integration for page generation

### AWS Services
- **Lambda** - Serverless compute (ARM64)
- **API Gateway** - HTTP API endpoint
- **RDS MySQL** - Managed database
- **Secrets Manager** - Secure credential storage
- **IAM** - Identity and access management

### Infrastructure
- **Terraform** - Infrastructure as Code
- **ARM64 Architecture** - Cost-effective Lambda execution

## 🛠️ Development Guide

### Local Development

1. **Modify code**: Edit files in `src/ClinicProfile.Api/`
2. **Rebuild**: Run `./scripts/build.sh`
3. **Redeploy**: Run `./scripts/deploy.sh`

### Adding New GraphQL Queries

1. Add method to `Graph/Query.cs`
2. Define return types in `Graph/Types.cs`
3. Implement data access in `Data/PatientRepository.cs`

### Adding New Mutations

1. Add method to `Graph/Mutation.cs`
2. Define input/output types in `Graph/Types.cs`
3. Implement business logic in repository or service

### Database Changes

1. Modify scripts in `sql/` directory
2. Execute new SQL scripts in RDS
3. Update models in `Data/DbModels.cs`

## 🔒 Security

### Production Configuration

**RDS Security:**
- Move to private subnet
- Restrict security group to Lambda only
- Enable encryption and backups
- Use SSL/TLS connections

**Lambda Security:**
- Configure VPC
- Apply principle of least privilege
- Enable X-Ray tracing
- Rotate secrets regularly

**API Gateway Security:**
- Add API keys or JWT authentication
- Configure CORS properly
- Enable access logging
- Implement rate limiting

**OpenAI Security:**
- Store API key in Secrets Manager
- Rotate API keys regularly
- Monitor token usage
- Implement request validation

### Environment Variables

- `SECRET_NAME` - Secrets Manager secret name
- `REGION` - AWS region
- `AURORA_ENDPOINT` - RDS database endpoint
- `OPENAI_API_KEY` - OpenAI API key

## 🧪 Testing

### Health Check
```bash
curl https://your-api-url.execute-api.region.amazonaws.com/
```

### GraphQL Playground
Visit: `https://your-api-url.execute-api.region.amazonaws.com/graphql`

### Automated Tests
```bash
./scripts/test-graphql.sh https://your-api-url.execute-api.region.amazonaws.com
```

## 🗑️ Cleanup

```bash
./scripts/destroy.sh
```

⚠️ **Warning**: This will delete all AWS resources including database data.

## 📝 Troubleshooting

### Common Issues

1. **Lambda Timeout**: Check RDS connection and query performance
2. **Database Connection Failed**: Verify security groups and network config
3. **GraphQL Errors**: Check Lambda logs and database data
4. **OpenAI Errors**: Verify API key and check rate limits

### View Logs

```bash
# Lambda logs
aws logs tail /aws/lambda/clinic-demo-api --follow

# API Gateway logs
aws logs tail /aws/apigateway/clinic-demo-httpapi --follow
```

## 📚 Documentation

- [AWS Lambda .NET Guide](https://docs.aws.amazon.com/lambda/latest/dg/dotnet-programming-model.html)
- [Hot Chocolate GraphQL](https://chillicream.com/docs/hotchocolate)
- [Terraform AWS Provider](https://registry.terraform.io/providers/hashicorp/aws/latest/docs)
- [OpenAI API Documentation](https://platform.openai.com/docs)

## 🎯 Use Cases

- **Healthcare Patient Portals** - Manage patient data and generate custom views
- **Medical Records Systems** - Store and retrieve patient information
- **AI-Powered Dashboards** - Generate personalized health dashboards
- **Telemedicine Platforms** - Backend for virtual care applications
- **Health Analytics** - Track and visualize patient health metrics

## 🤝 Contributing

Contributions are welcome! Please feel free to submit issues and pull requests.

## 📄 License

MIT License

---

**Built with ❤️ using .NET, GraphQL, and OpenAI**
