FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS base
WORKDIR /app
EXPOSE 8080


FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src

COPY ["RecruitHub.slnx", "."]
COPY ["src/RecruitHub.Api/RecruitHub.Api.csproj", "src/RecruitHub.Api/"]
COPY ["src/RecruitHub.Core/RecruitHub.Core.csproj", "src/RecruitHub.Core/"]
COPY ["src/RecruitHub.Infrastructure/RecruitHub.Infrastructure.csproj", "src/RecruitHub.Infrastructure/"]

RUN dotnet restore "src/RecruitHub.Api/RecruitHub.Api.csproj"

COPY . .
RUN dotnet publish "src/RecruitHub.Api/RecruitHub.Api.csproj" -c Release -o /app/publish /p:UseAppHost=false


FROM base AS final
WORKDIR /app
COPY --from=build /app/publish .
ENTRYPOINT [ "dotnet", "RecruitHub.Api.dll" ]
