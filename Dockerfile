FROM mcr.microsoft.com/dotnet/aspnet:9.0 AS base
WORKDIR /app
EXPOSE 5219

ENV ASPNETCORE_URLS=http://+:5219

USER app
FROM --platform=$BUILDPLATFORM mcr.microsoft.com/dotnet/sdk:9.0 AS build
ARG configuration=Release
WORKDIR /src
COPY ["PartnerTransactionAPI.csproj", "./"]
RUN dotnet restore "PartnerTransactionAPI.csproj"
COPY . .
WORKDIR "/src/."
RUN dotnet build "PartnerTransactionAPI.csproj" -c $configuration -o /app/build

FROM build AS publish
ARG configuration=Release
RUN dotnet publish "PartnerTransactionAPI.csproj" -c $configuration -o /app/publish /p:UseAppHost=false

FROM base AS final
WORKDIR /app
COPY --from=publish /app/publish .
ENTRYPOINT ["dotnet", "PartnerTransactionAPI.dll"]
