# Use the official .NET SDK image for building
FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src

# Copy csproj and restore as distinct layers
COPY src/FocaAi.WebApi/*.csproj ./FocaAi.WebApi/
RUN dotnet restore ./FocaAi.WebApi/FocaAi.WebApi.csproj

# Copy everything else and build
COPY . .
WORKDIR /src/FocaAi.WebApi
RUN dotnet publish -c Release -o /app/publish

# Build runtime image
FROM mcr.microsoft.com/dotnet/aspnet:8.0
WORKDIR /app
COPY --from=build /app/publish .
ENTRYPOINT ["dotnet", "FocaAi.WebApi.dll"]
