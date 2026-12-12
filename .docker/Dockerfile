FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src
# Restore first so the package layer is cached until the .csproj changes
COPY AcademicAttendanceApi.csproj ./
RUN dotnet restore AcademicAttendanceApi.csproj
COPY . .
RUN dotnet publish AcademicAttendanceApi.csproj -c Release -o /app --no-restore /p:UseAppHost=false

FROM mcr.microsoft.com/dotnet/aspnet:8.0
WORKDIR /app
COPY --from=build /app .
ENV ASPNETCORE_URLS=http://+:8080
EXPOSE 8080
ENTRYPOINT ["dotnet", "AcademicAttendanceApi.dll"]
