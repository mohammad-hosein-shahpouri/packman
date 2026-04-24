# See https://aka.ms/customizecontainer to learn how to customize your debug container and how Visual Studio uses this Dockerfile to build your images for faster debugging.
FROM mcr.microsoft.com/dotnet/aspnet:10.0-noble AS base
LABEL org.opencontainers.image.source=https://github.com/mohammad-hosein-shahpouri/packman
EXPOSE 8080
EXPOSE 8443
VOLUME /var/lib/packman/data
VOLUME /var/log/packman
RUN --mount=type=cache,target=/var/cache/apt,sharing=locked \
    --mount=type=cache,target=/var/lib/apt,sharing=locked \
    apt-get install --update --no-install-recommends --yes vim curl iputils-ping telnet

FROM oven/bun:1.3-slim AS build-ui
ARG BUILD_CONFIGURATION=Release
WORKDIR /src
COPY ["src/PackManServer/ClientApp/package.json", "./"]
COPY ["src/PackManServer/ClientApp/package-lock.json", "./"]
RUN bun install
COPY ["src/PackManServer/ClientApp/", "./"]
RUN --mount=type=cache,id=bun,target=/root/.bun \
    bun run build

FROM mcr.microsoft.com/dotnet/sdk:10.0-noble AS build-server
ARG BUILD_CONFIGURATION=Release
WORKDIR /src
COPY ["src/PackManCore/PackManCore.csproj", "PackManCore/"]
COPY ["src/PackManApplication/PackManApplication.csproj", "PackManApplication/"]
COPY ["src/PackManServer/PackManServer.csproj", "PackManServer/"]
RUN --mount=type=cache,id=nuget,target=/root/.nuget/packages \
    dotnet restore "PackManServer/PackManServer.csproj"
COPY ["src/PackManCore/", "PackManCore/"]
COPY ["src/PackManApplication/", "PackManApplication/"]
COPY ["src/PackManServer/", "PackManServer/"]
RUN --mount=type=cache,id=nuget,target=/root/.nuget/packages \
    dotnet build "PackManServer/PackManServer.csproj" --no-restore -c $BUILD_CONFIGURATION -o /app/build
RUN --mount=type=cache,id=nuget,target=/root/.nuget/packages \
    dotnet publish "PackManServer/PackManServer.csproj" -c $BUILD_CONFIGURATION -o /app/publish

FROM base AS final
WORKDIR /app
COPY --from=build-server /app/publish .
COPY --from=build-ui /src/dist ./ClientApp
HEALTHCHECK --interval=30s --timeout=10s --retries=3 CMD curl -Ssf http://localhost:8080/health
ENTRYPOINT ["dotnet", "PackManServer.dll"]