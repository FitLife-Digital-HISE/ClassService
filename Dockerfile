FROM mcr.microsoft.com/dotnet/sdk:10.0-alpine AS build
WORKDIR /src

COPY . .
RUN dotnet restore ClassService/ClassService.csproj
RUN dotnet publish ClassService/ClassService.csproj -c Release -o /app

FROM mcr.microsoft.com/dotnet/aspnet:10.0-alpine
WORKDIR /app

# Install certificate support
RUN apk add --no-cache ca-certificates

COPY --from=build /app .

EXPOSE 8080
ENTRYPOINT ["sh", "-c", "update-ca-certificates && exec dotnet ClassService.dll"]