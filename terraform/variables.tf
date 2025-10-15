variable "region" {
  type    = string
  default = "ap-southeast-2"
}
variable "name" {
  type    = string
  default = "clinic-demo"
}
variable "db_username" {
  type    = string
  default = "sa_demo"
}
variable "db_name" {
  type    = string
  default = "clinic"
}
variable "lambda_package_path" {
  type        = string
  description = "Path to Lambda ZIP, e.g. ../publish/ClinicProfile.Api.zip"
}

