#!/bin/bash

echo "Building image on Azure"
az acr build \
  --registry btransfermarktregistry \
  --image council-spending:latest \
  --platform linux/amd64 \
  --file Dockerfile \
  .

echo "Deleting old container..."
az container delete \
  --resource-group transfermarkt-rg \
  --name council-spending-api \
  --yes

echo "Creating new container..."
az container create \
  --resource-group transfermarkt-rg \
  --name council-spending-api \
  --image btransfermarktregistry.azurecr.io/council-spending:latest \
  --registry-login-server btransfermarktregistry.azurecr.io \
  --registry-username btransfermarktregistry \
  --registry-password 9/3yS6LX7tlvFY1BOi5JmyThmNl5ZJE1caKxfpVOBA+ACRABGuQ0 \
  --dns-name-label council-spending \
  --ports 8080 \
  --os-type Linux \
  --cpu 1 \
  --memory 3 \
  --environment-variables \
    ASPNETCORE_ENVIRONMENT=Production \
    ConnectionStrings__Database="Host=council-spending-db.postgres.database.azure.com;Port=5432;Database=council_spending;Username=postgres;Password=Aikpokpo123!;SSL Mode=Require" \
  --location uksouth



echo "Done! Getting URL..."
az container show \
  --resource-group transfermarkt-rg \
  --name council-spending-api \
  --query "ipAddress.fqdn" \
  --output tsv

echo "Running migrations on Azure database..."
dotnet ef database update \
  --project src/CouncilSpending.Infrastructure \
  --startup-project src/CouncilSpending.Api \
  --connection "Host=council-spending-db.postgres.database.azure.com;Port=5432;Database=council_spending;Username=postgres;Password=Aikpokpo123!;SSL Mode=Require"

echo "Deployment complete!"

