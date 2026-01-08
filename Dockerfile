FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS base
WORKDIR /app
EXPOSE 80
EXPOSE 443

FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src
COPY ["LoginConcurrencyDemo/LoginConcurrencyDemo.csproj", "LoginConcurrencyDemo/"]
RUN dotnet restore "LoginConcurrencyDemo/LoginConcurrencyDemo.csproj"
COPY . .
WORKDIR "/src/LoginConcurrencyDemo"
RUN dotnet build "LoginConcurrencyDemo.csproj" -c Release -o /app/build

FROM build AS publish
RUN dotnet publish "LoginConcurrencyDemo.csproj" -c Release -o /app/publish

FROM base AS final
WORKDIR /app
COPY --from=publish /app/publish .
ENTRYPOINT ["dotnet", "LoginConcurrencyDemo.dll"]
