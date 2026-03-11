# Build stage
FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src

COPY HospitalManagement.sln ./
COPY src/HospitalManagement.API/HospitalManagement.API.csproj src/HospitalManagement.API/
COPY src/HospitalManagement.Application/HospitalManagement.Application.csproj src/HospitalManagement.Application/
COPY src/HospitalManagement.Core/HospitalManagement.Core.csproj src/HospitalManagement.Core/
COPY src/HospitalManagement.Infrastructure/HospitalManagement.Infrastructure.csproj src/HospitalManagement.Infrastructure/
COPY tests/HospitalManagement.Tests/HospitalManagement.Tests.csproj tests/HospitalManagement.Tests/

RUN dotnet restore

COPY . .
WORKDIR /src/src/HospitalManagement.API
RUN dotnet publish -c Release -o /app/publish --no-restore

# Runtime stage
FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS runtime
WORKDIR /app

RUN addgroup --system appgroup && adduser --system --ingroup appgroup appuser

COPY --from=build /app/publish .

ENV ASPNETCORE_URLS=http://+:8080
ENV ASPNETCORE_ENVIRONMENT=Production
EXPOSE 8080

USER appuser
ENTRYPOINT ["dotnet", "HospitalManagement.API.dll"]