FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS base
WORKDIR /app
EXPOSE 80
EXPOSE 443

FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src

# copy solution and project files
COPY ["StudentManagement.sln", "./"]
COPY ["StudentManagement.API/StudentManagement.API.csproj", "StudentManagement.API/"]
COPY ["StudentManagement.Repository/StudentManagement.Repository.csproj", "StudentManagement.Repository/"]
COPY ["StudentManagement.Service/StudentManagement.Service.csproj", "StudentManagement.Service/"]
COPY ["StudentManagement.Core/StudentManagement.Core.csproj", "StudentManagement.Core/"]

RUN dotnet restore "StudentManagement.API/StudentManagement.API.csproj"

# copy everything else and build
COPY . .
WORKDIR "/src/StudentManagement.API"
RUN dotnet publish "StudentManagement.API.csproj" -c Release -o /app/publish /p:UseAppHost=false

FROM base AS final
WORKDIR /app
COPY --from=build /app/publish .
ENTRYPOINT ["dotnet", "StudentManagement.API.dll"]