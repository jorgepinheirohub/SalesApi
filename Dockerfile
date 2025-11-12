# build
FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src
COPY ["Sales/Sales.Api/Sales.Api.csproj", "Sales.Api/"]
COPY ["Sales/Sales.Domain/Sales.Domain.csproj", "Sales.Domain/"]
COPY ["Sales/Sales.Infrastructure/Sales.Infrastructure.csproj", "Sales.Infrastructure/"]
COPY ["Sales/Sales.Service/Sales.Service.csproj", "Sales.Service/"]
RUN dotnet restore "Sales.Api/Sales.Api.csproj"

COPY ["Sales/Sales.Api/.", "Sales.Api/"]
COPY ["Sales/Sales.Domain/.", "Sales.Domain/"]
COPY ["Sales/Sales.Infrastructure/.", "Sales.Infrastructure/"]
COPY ["Sales/Sales.Service/.", "Sales.Service/"]
RUN dotnet build "Sales.Api/Sales.Api.csproj" -c release -o /app/build

# publish
FROM build AS publish
RUN dotnet publish "Sales.Api/Sales.Api.csproj" -c release -o /app/publish

#run
FROM mcr.microsoft.com/dotnet/aspnet:8.0
ENV ASPNETCORE_HTTP_PORTS=5001
EXPOSE 5001
WORKDIR /app
COPY --from=publish /app/publish .
ENTRYPOINT ["dotnet", "Sales.Api.dll"]

