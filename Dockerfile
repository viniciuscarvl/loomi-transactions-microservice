FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src

COPY TransactionsMicroservice.slnx ./
COPY src/TransactionsMicroservice.Domain/TransactionsMicroservice.Domain.csproj src/TransactionsMicroservice.Domain/
COPY src/TransactionsMicroservice.Application/TransactionsMicroservice.Application.csproj src/TransactionsMicroservice.Application/
COPY src/TransactionsMicroservice.Infrastructure/TransactionsMicroservice.Infrastructure.csproj src/TransactionsMicroservice.Infrastructure/
COPY src/TransactionsMicroservice.Contracts/TransactionsMicroservice.Contracts.csproj src/TransactionsMicroservice.Contracts/
COPY src/TransactionsMicroservice.API/TransactionsMicroservice.API.csproj src/TransactionsMicroservice.API/

RUN dotnet restore src/TransactionsMicroservice.API/TransactionsMicroservice.API.csproj

COPY . .
RUN dotnet publish src/TransactionsMicroservice.API/TransactionsMicroservice.API.csproj \
    -c Release -o /app/publish --no-restore

FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS final
WORKDIR /app
EXPOSE 8080
ENV ASPNETCORE_URLS=http://+:8080
ENV ASPNETCORE_ENVIRONMENT=Production

COPY --from=build /app/publish .
ENTRYPOINT ["dotnet", "TransactionsMicroservice.API.dll"]
