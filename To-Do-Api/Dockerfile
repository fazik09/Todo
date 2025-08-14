FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS base
WORKDIR /app
EXPOSE 80
EXPOSE 443

FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src
COPY ["To-Do-Api/To-Do-Api.csproj", "To-Do-Api/"]
RUN dotnet restore "To-Do-Api/To-Do-Api.csproj"
COPY . .
WORKDIR "/src/To-Do-Api"
RUN dotnet build "To-Do-Api.csproj" -c Release -o /app/build

FROM build AS publish
RUN dotnet publish "To-Do-Api.csproj" -c Release -o /app/publish /p:UseAppHost=false

FROM base AS final
WORKDIR /app
COPY --from=publish /app/publish .
ENTRYPOINT ["dotnet", "To-Do-Api.dll"]
