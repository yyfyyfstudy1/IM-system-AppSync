output "http_api_url" {
  value = aws_apigatewayv2_api.http.api_endpoint
}
output "aurora_endpoint" {
  value = aws_rds_cluster.aurora.endpoint
}
output "db_secret_name" {
  value = aws_secretsmanager_secret.db_secret.name
}
