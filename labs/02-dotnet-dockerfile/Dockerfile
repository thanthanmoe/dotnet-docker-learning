# Stage 1: Build & Publish
FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src

# Layer caching အတွက် .csproj ကို အရင် copy ပြီး restore လုပ်သည်
COPY TaskApi/TaskApi.csproj TaskApi/
RUN dotnet restore TaskApi/TaskApi.csproj

# ကျန် code များ copy ပြီး Release publish ထုတ်သည်
COPY TaskApi/ TaskApi/
WORKDIR /src/TaskApi
RUN dotnet publish TaskApi.csproj -c Release -o /app/publish /p:UseAppHost=false

# Stage 2: Runtime (chiseled-extra includes ICU/tzdata required by SQL Server SqlClient)
FROM mcr.microsoft.com/dotnet/aspnet:10.0-noble-chiseled-extra AS final
WORKDIR /app
EXPOSE 8080
ENV ASPNETCORE_HTTP_PORTS=8080

COPY --from=build /app/publish .
USER $APP_UID
ENTRYPOINT ["dotnet", "TaskApi.dll"]
