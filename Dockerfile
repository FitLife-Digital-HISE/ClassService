
FROM mcr.microsoft.com/dotnet/sdk:10.0-alpine AS build
WORKDIR /app

COPY . .

RUN dotnet restore ClassService/ClassService.csproj

RUN dotnet publish ClassService/ClassService.csproj -c Release -o /app/published-app --no-restore


FROM mcr.microsoft.com/dotnet/aspnet:10.0-alpine AS runtime
WORKDIR /app

# Install certificate support
RUN apk add --no-cache ca-certificates

# Add Vault certificate as trusted certificate
COPY cert.pem /usr/local/share/ca-certificates/vault.crt
RUN update-ca-certificates

# Copy published application
COPY --from=build /app/published-app /app

ENTRYPOINT ["dotnet", "/app/ClassService.dll"]
