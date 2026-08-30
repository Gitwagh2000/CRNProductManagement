# ================================
# Stage 1 - Build
# ================================

FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build

WORKDIR /src

# Copy solution
COPY CRN.ProductAPI.sln .

# Copy project files
COPY src/CRN.ProductAPI.API/CRN.ProductAPI.API.csproj src/CRN.ProductAPI.API/
COPY src/Application/Application.csproj src/Application/
COPY src/Domain/Domain.csproj src/Domain/
COPY src/Infrastructure/Infrastructure.csproj src/Infrastructure/

# Restore dependencies
RUN dotnet restore src/CRN.ProductAPI.API/CRN.ProductAPI.API.csproj

# Copy remaining source code
COPY src/ src/

# Build
RUN dotnet build src/CRN.ProductAPI.API/CRN.ProductAPI.API.csproj \
    -c Release \
    --no-restore

# Publish
RUN dotnet publish src/CRN.ProductAPI.API/CRN.ProductAPI.API.csproj \
    -c Release \
    -o /app/publish \
    --no-restore


# ================================
# Stage 2 - Runtime
# ================================

FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS final

WORKDIR /app

COPY --from=build /app/publish .

EXPOSE 8080

ENV ASPNETCORE_URLS=http://+:8080

ENTRYPOINT ["dotnet", "CRN.ProductAPI.API.dll"]