FROM mcr.microsoft.com/dotnet/aspnet:10.0-preview AS base
USER $APP_UID
WORKDIR /app
EXPOSE 8080
EXPOSE 8081

FROM mcr.microsoft.com/dotnet/sdk:10.0-preview AS build
ARG BUILD_CONFIGURATION=Release
WORKDIR /src
COPY ["src/FocaAi.WebApi/FocaAi.WebApi.csproj", "src/FocaAi.WebApi/"]
COPY ["src/FocaAi.Domain/FocaAi.Domain.csproj", "src/FocaAi.Domain/"]
COPY ["src/FocaAi.Infrastructure/FocaAi.Infrastructure.csproj", "src/FocaAi.Infrastructure/"]
RUN dotnet restore "src/FocaAi.WebApi/FocaAi.WebApi.csproj"
COPY . .
WORKDIR "/src/src/FocaAi.WebApi"
RUN dotnet build "./FocaAi.WebApi.csproj" -c $BUILD_CONFIGURATION -o /app/build

FROM build AS publish
ARG BUILD_CONFIGURATION=Release
RUN dotnet publish "./FocaAi.WebApi.csproj" -c $BUILD_CONFIGURATION -o /app/publish /p:UseAppHost=false

FROM base AS final
WORKDIR /app
COPY --from=publish /app/publish .
ENTRYPOINT ["dotnet", "FocaAi.WebApi.dll"]
