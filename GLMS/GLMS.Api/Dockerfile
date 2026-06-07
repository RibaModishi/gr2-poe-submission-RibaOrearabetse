FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS base
WORKDIR /app
EXPOSE 8080
ENV ASPNETCORE_URLS=http://+:8080

FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src
COPY GLMS.Api/GLMS.Api.csproj GLMS.Api/
RUN dotnet restore GLMS.Api/GLMS.Api.csproj
COPY GLMS.Api/ GLMS.Api/
WORKDIR /src/GLMS.Api
RUN dotnet publish GLMS.Api.csproj -c Release -o /app/publish /p:UseAppHost=false

FROM base AS final
WORKDIR /app
COPY --from=build /app/publish .
RUN mkdir -p Uploads/Contracts
ENTRYPOINT ["dotnet", "GLMS.Api.dll"]
