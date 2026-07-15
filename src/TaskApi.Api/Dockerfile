##See https://aka.ms/containerfastmode to understand how Visual Studio uses this Dockerfile to build your images for faster debugging.
#
FROM mcr.microsoft.com/dotnet/aspnet:8.0-alpine AS base
WORKDIR /app
EXPOSE 8080

# Install cultures (same approach as Alpine SDK image)
RUN apk add --no-cache icu-libs

# Disable the invariant mode (set in base image)
ENV DOTNET_SYSTEM_GLOBALIZATION_INVARIANT=false

FROM mcr.microsoft.com/dotnet/sdk:8.0-alpine AS build
WORKDIR /src
COPY ["./Directory.Packages.props", "./"]
COPY ["src/TaskApi.Api/TaskApi.Api.csproj", "src/TaskApi.Api/"]
COPY ["src/TaskApi.Application/TaskApi.Application.csproj", "src/TaskApi.Application/"]
COPY ["src/TaskApi.Domain/TaskApi.Domain.csproj", "src/TaskApi.Domain/"]
COPY ["src/TaskApi.Infrastructure/TaskApi.Infrastructure.csproj", "src/TaskApi.Infrastructure/"]
COPY . .
WORKDIR "/src/src/TaskApi.Api"

FROM build AS publish
RUN dotnet publish "TaskApi.Api.csproj" -c Release -o /app/publish

FROM base AS final
WORKDIR /app
COPY --from=publish /app/publish .
USER $APP_UID 
ENTRYPOINT ["dotnet", "TaskApi.Api.dll"]