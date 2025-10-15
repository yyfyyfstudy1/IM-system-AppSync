terraform {
  required_version = ">= 1.5.0"
  required_providers {
    aws = {
      source  = "hashicorp/aws"
      version = "~> 5.51"
    }
    random = {
      source = "hashicorp/random"
      version = "~> 3.6"
    }
  }
}

provider "aws" {
  region = var.region
}

############################
# Random password & secret
############################
resource "random_password" "db_pwd" {
  length  = 16
  special = true
}

resource "aws_secretsmanager_secret" "db_secret" {
  name = "${var.name}-aurora-credentials"
}

resource "aws_secretsmanager_secret_version" "db_secret_value" {
  secret_id     = aws_secretsmanager_secret.db_secret.id
  secret_string = jsonencode({
    username = var.db_username
    password = random_password.db_pwd.result
    database = var.db_name
  })
}

############################
# Security Group (public demo)
############################
resource "aws_security_group" "rds_sg" {
  name        = "${var.name}-rds-sg"
  description = "Allow MySQL 3306 inbound (DEMO ONLY)"
  vpc_id      = data.aws_vpc.default.id

  ingress {
    from_port   = 3306
    to_port     = 3306
    protocol    = "tcp"
    cidr_blocks = ["0.0.0.0/0"] # 演示用途，生产请收紧
  }

  egress {
    from_port   = 0
    to_port     = 0
    protocol    = "-1"
    cidr_blocks = ["0.0.0.0/0"]
  }
}

data "aws_vpc" "default" {
  default = true
}

############################
# Aurora Serverless MySQL
############################
resource "aws_rds_cluster" "aurora" {
  cluster_identifier      = "${var.name}-aurora"
  engine                  = "aurora-mysql"
  engine_mode             = "provisioned"
  engine_version          = "8.0.mysql_aurora.3.10.1"
  database_name           = var.db_name
  master_username         = var.db_username
  master_password         = random_password.db_pwd.result
  backup_retention_period = 1
  preferred_backup_window = "07:00-09:00"
  skip_final_snapshot     = true
  deletion_protection     = false

  serverlessv2_scaling_configuration {
    max_capacity = 1
    min_capacity = 0.5
  }

  vpc_security_group_ids = [aws_security_group.rds_sg.id]
  db_subnet_group_name   = aws_db_subnet_group.rds_subnets.name

  tags = {
    Name = "${var.name}-aurora-cluster"
  }
}

resource "aws_rds_cluster_instance" "aurora_instance" {
  cluster_identifier = aws_rds_cluster.aurora.id
  instance_class     = "db.serverless"
  engine             = aws_rds_cluster.aurora.engine
  engine_version     = "8.0.mysql_aurora.3.10.1"
}

resource "aws_db_subnet_group" "rds_subnets" {
  name       = "${var.name}-rds-subnets"
  subnet_ids = data.aws_subnets.default.ids

  tags = {
    Name = "${var.name}-rds-subnets"
  }
}

data "aws_subnets" "default" {
  filter {
    name   = "vpc-id"
    values = [data.aws_vpc.default.id]
  }
}

############################
# IAM for Lambda
############################
data "aws_iam_policy_document" "assume_lambda" {
  statement {
    effect = "Allow"
    principals {
      type        = "Service"
      identifiers = ["lambda.amazonaws.com"]
    }
    actions = ["sts:AssumeRole"]
  }
}

resource "aws_iam_role" "lambda_role" {
  name               = "${var.name}-lambda-role"
  assume_role_policy = data.aws_iam_policy_document.assume_lambda.json
}

resource "aws_iam_role_policy_attachment" "lambda_basic" {
  role       = aws_iam_role.lambda_role.name
  policy_arn = "arn:aws:iam::aws:policy/service-role/AWSLambdaBasicExecutionRole"
}

resource "aws_iam_role_policy_attachment" "secrets_read" {
  role       = aws_iam_role.lambda_role.name
  policy_arn = "arn:aws:iam::aws:policy/SecretsManagerReadWrite"
}

############################
# Lambda function
############################
# 本地打包的 zip 路径（看下方构建步骤）
resource "aws_lambda_function" "api" {
  function_name = "${var.name}-api"
  role          = aws_iam_role.lambda_role.arn
  runtime       = "dotnet8"
  handler       = "ClinicProfile.Api::ClinicProfile.Api.LambdaEntryPoint::FunctionHandlerAsync"
  filename      = var.lambda_package_path
  timeout       = 30
  memory_size   = 1024
  architectures = ["arm64"]

  environment {
    variables = {
      SECRET_NAME = aws_secretsmanager_secret.db_secret.name
      REGION      = var.region
      AURORA_ENDPOINT = aws_rds_cluster.aurora.endpoint
    }
  }
}

############################
# API Gateway HTTP API → Lambda
############################
resource "aws_apigatewayv2_api" "http" {
  name          = "${var.name}-httpapi"
  protocol_type = "HTTP"
}

resource "aws_apigatewayv2_integration" "lambda_integration" {
  api_id                 = aws_apigatewayv2_api.http.id
  integration_type       = "AWS_PROXY"
  integration_uri        = aws_lambda_function.api.arn
  payload_format_version = "2.0"
}

# /graphql 路由
resource "aws_apigatewayv2_route" "graphql" {
  api_id    = aws_apigatewayv2_api.http.id
  route_key = "ANY /graphql"
  target    = "integrations/${aws_apigatewayv2_integration.lambda_integration.id}"
}

# 可选：GET / 健康检查
resource "aws_apigatewayv2_route" "root" {
  api_id    = aws_apigatewayv2_api.http.id
  route_key = "GET /"
  target    = "integrations/${aws_apigatewayv2_integration.lambda_integration.id}"
}

resource "aws_apigatewayv2_stage" "default" {
  api_id      = aws_apigatewayv2_api.http.id
  name        = "$default"
  auto_deploy = true
}

resource "aws_lambda_permission" "allow_apigw" {
  statement_id  = "AllowAPIGatewayInvoke"
  action        = "lambda:InvokeFunction"
  function_name = aws_lambda_function.api.arn
  principal     = "apigateway.amazonaws.com"
  source_arn    = "${aws_apigatewayv2_api.http.execution_arn}/*/*"
}
