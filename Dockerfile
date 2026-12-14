# Используем официальный образ Windows Server Core с .NET 8 SDK для сборки
FROM mcr.microsoft.com/dotnet/sdk:8.0-windowsservercore-ltsc2022 AS build
WORKDIR /src

# Копируем файл проекта и восстанавливаем зависимости
COPY ["GreenProductivity.csproj", "."]
RUN dotnet restore "GreenProductivity.csproj"

# Копируем все остальные файлы и собираем приложение
COPY . .
RUN dotnet publish "GreenProductivity.csproj" -c Release -o /app/publish /p:UseAppHost=false

# Используем официальный образ .NET Runtime для финального контейнера
FROM mcr.microsoft.com/dotnet/runtime:8.0-windowsservercore-ltsc2022 AS final
WORKDIR /app
COPY --from=build /app/publish .

# Указываем точку входа (демонстрация упаковки)
ENTRYPOINT ["dotnet", "GreenProductivity.dll"]