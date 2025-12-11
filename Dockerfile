
FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src

COPY ElementoDetails.sln ./
COPY ElementoDetails/ElementoDetails.csproj ./ElementoDetails/
COPY ElementoDetails.API/ElementoDetails.API.csproj ./ElementoDetails.API/
COPY ElementoDetails.Shared/ElementoDetails.Shared.csproj ./ElementoDetails.Shared/


RUN dotnet restore ./ElementoDetails.API/ElementoDetails.API.csproj


COPY . .


WORKDIR /src/ElementoDetails.API
RUN dotnet publish -c Release -o /app/publish

#
FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS final
WORKDIR /app

COPY --from=build /app/publish ./

EXPOSE 80
ENTRYPOINT ["dotnet", "ElementoDetails.API.dll"]
