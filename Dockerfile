# Stage 1: Build
FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src

COPY TutorService.sln ./
COPY TutorService.Api/TutorService.Api.csproj TutorService.Api/
COPY TutorService.Application/TutorService.Application.csproj TutorService.Application/
COPY TutorService.Domain/TutorService.Domain.csproj TutorService.Domain/
COPY TutorService.Infrastructure/TutorService.Infrastructure.csproj TutorService.Infrastructure/

RUN dotnet restore TutorService.sln

COPY . .
WORKDIR /src/TutorService.Api
RUN dotnet publish -c Release -o /app/publish

# Stage 2: Runtime
FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS runtime
WORKDIR /app
COPY --from=build /app/publish .
EXPOSE 8080
ENV ASPNETCORE_URLS=http://0.0.0.0:8080
ENTRYPOINT ["dotnet", "TutorService.Api.dll"]