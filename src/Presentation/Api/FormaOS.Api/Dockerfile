# Esta fase é usada durante a execução no VS no modo rápido (Padrão para a configuração de Depuração)
FROM mcr.microsoft.com/dotnet/aspnet:9.0 AS base
WORKDIR /app
EXPOSE 8080
# Pasta onde os vídeos são gravados (montada como volume no docker-compose).
RUN mkdir -p /mnt/videotv/videos && chown $APP_UID /mnt/videotv/videos
USER $APP_UID


# Esta fase é usada para compilar o projeto de serviço
FROM mcr.microsoft.com/dotnet/sdk:9.0 AS build
ARG BUILD_CONFIGURATION=Release
WORKDIR /src
COPY ["Directory.Build.props", "global.json", "./"]
COPY ["src/", "src/"]
RUN dotnet restore "./src/Presentation/Api/FormaOS.Api/FormaOS.Api.csproj"
WORKDIR "/src/src/Presentation/Api/FormaOS.Api"
RUN dotnet build "./FormaOS.Api.csproj" -c $BUILD_CONFIGURATION -o /app/build --no-restore

# Esta fase é usada para publicar o projeto de serviço a ser copiado para a fase final
FROM build AS publish
ARG BUILD_CONFIGURATION=Release
RUN dotnet publish "./FormaOS.Api.csproj" -c $BUILD_CONFIGURATION -o /app/publish /p:UseAppHost=false

# Esta fase é usada na produção ou quando executada no VS no modo normal (padrão quando não está usando a configuração de Depuração)
FROM base AS final
WORKDIR /app
COPY --from=publish /app/publish .
ENTRYPOINT ["dotnet", "FormaOS.Api.dll"]
