#See https://aka.ms/containerfastmode to understand how Visual Studio uses this Dockerfile to build your images for faster debugging.
# syntax=docker/dockerfile:1

FROM mcr.microsoft.com/dotnet/aspnet:3.1 AS base
WORKDIR /app
EXPOSE 80
EXPOSE 443

FROM mcr.microsoft.com/dotnet/sdk:3.1 AS build
WORKDIR /src


COPY ["Converza/Converza.csproj", "Converza/"]
COPY ["ViewModels/ViewModels.csproj", "ViewModels/"]
COPY ["ChatModule/ChatModule.csproj", "ChatModule/"]
COPY ["HubService/HubService.csproj", "HubService/"]
COPY ["DataAccessLayer/DataAccessLayer.csproj", "DataAccessLayer/"]
RUN dotnet restore "Converza/Converza.csproj"
COPY . .
WORKDIR "/src/Converza"
RUN dotnet build "Converza.csproj" -c Release -o /app/build

FROM build AS publish
RUN dotnet publish "Converza.csproj" -c Release -o /app/publish

FROM base AS final
WORKDIR /app
COPY --from=publish /app/publish .
ENTRYPOINT ["dotnet", "Converza.dll"]