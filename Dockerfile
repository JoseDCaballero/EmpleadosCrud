# ───────────── Etapa 1: compilación ─────────────
FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src

# Restaurar dependencias primero (aprovecha la caché de capas)
COPY EmpleadosCrud.csproj ./
RUN dotnet restore EmpleadosCrud.csproj

COPY . .
RUN dotnet publish EmpleadosCrud.csproj -c Release -o /app/publish --no-restore

# ───────────── Etapa 2: ejecución ─────────────
FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS final
WORKDIR /app
COPY --from=build /app/publish .

ENV ASPNETCORE_ENVIRONMENT=Production
EXPOSE 8080

# Render indica el puerto en la variable PORT; en local se usa 8080
CMD ["sh", "-c", "ASPNETCORE_HTTP_PORTS=${PORT:-8080} exec dotnet EmpleadosCrud.dll"]
