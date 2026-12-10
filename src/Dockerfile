# syntax=docker/dockerfile:1
# Multi-stage build for the public site. Build from src/:  docker build -t bow-river-web .
# Versions match mise.toml (Node, pnpm) and global.json (.NET SDK 10.0.405, ASP.NET Core runtime 10.0.16).

# 1. Frontend: Tailwind CSS, fonts and icons into wwwroot.
FROM node:24.22.0-bookworm-slim AS frontend
WORKDIR /src/Web
RUN npm install --global pnpm@12.8.2
COPY Web/package.json Web/pnpm-lock.yaml Web/pnpm-workspace.yaml ./
RUN pnpm install --frozen-lockfile
COPY Web/Styles ./Styles
COPY Web/scripts ./scripts
COPY Web/Pages ./Pages
COPY Web/wwwroot/js ./wwwroot/js
RUN pnpm run build

# 2. .NET publish. Restore runs in locked mode against the committed lock file.
FROM mcr.microsoft.com/dotnet/sdk:10.0.405 AS build
WORKDIR /src
COPY global.json Directory.Build.props Directory.Packages.props ./
COPY Web/Web.csproj Web/packages.lock.json Web/
RUN dotnet restore Web/Web.csproj --locked-mode
COPY Web/ Web/
COPY --from=frontend /src/Web/wwwroot/css Web/wwwroot/css
COPY --from=frontend /src/Web/wwwroot/lib Web/wwwroot/lib
RUN dotnet publish Web/Web.csproj --configuration Release --no-restore --output /app \
    -p:SkipFrontendBuild=true -p:ContinuousIntegrationBuild=true

# 3. Runtime: ASP.NET Core only, running as the image's non-root "app" user.
FROM mcr.microsoft.com/dotnet/aspnet:10.0.16 AS runtime
WORKDIR /app
ENV ASPNETCORE_HTTP_PORTS=8080 \
    DOTNET_NOLOGO=1
COPY --from=build /app ./
USER $APP_UID
EXPOSE 8080
ENTRYPOINT ["dotnet", "BowRiver.Web.dll"]
