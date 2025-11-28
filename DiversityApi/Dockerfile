
FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src


COPY ["DiversityApi.csproj", "./"]
RUN dotnet restore "DiversityApi.csproj"


COPY . .


RUN dotnet publish "DiversityApi.csproj" -c Release -o /app/publish


FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS final
WORKDIR /app


ENV ASPNETCORE_URLS=http://+:8080

ENV ASPNETCORE_ENVIRONMENT=Development


COPY --from=build /app/publish .

EXPOSE 8080

ENTRYPOINT ["dotnet", "DiversityApi.dll"]
