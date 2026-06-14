FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src

COPY Directory.Build.props ./
COPY src/BRB.SharedKernel/BRB.SharedKernel.csproj src/BRB.SharedKernel/
COPY src/BRB.Domain/BRB.Domain.csproj src/BRB.Domain/
COPY src/BRB.Contracts/BRB.Contracts.csproj src/BRB.Contracts/
COPY src/BRB.Application/BRB.Application.csproj src/BRB.Application/
COPY src/BRB.Infrastructure/BRB.Infrastructure.csproj src/BRB.Infrastructure/
COPY src/BRB.Api/BRB.Api.csproj src/BRB.Api/
RUN dotnet restore src/BRB.Api/BRB.Api.csproj

COPY . .
RUN dotnet build src/BRB.Api/BRB.Api.csproj -c Release --no-restore
RUN dotnet publish src/BRB.Api/BRB.Api.csproj -c Release -o /app/publish --no-build

FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS runtime
WORKDIR /app

RUN apt-get update && apt-get install -y curl && rm -rf /var/lib/apt/lists/*

EXPOSE 8080
EXPOSE 8081

COPY --from=build /app/publish .

HEALTHCHECK --interval=30s --timeout=3s --retries=3 \
    CMD curl -f http://localhost:8080/health || exit 1

ENTRYPOINT ["dotnet", "BRB.Api.dll"]
