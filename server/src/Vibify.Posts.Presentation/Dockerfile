# syntax=docker/dockerfile:1
FROM mcr.microsoft.com/dotnet/aspnet:11.0-alpine AS base
USER $APP_UID
WORKDIR /app
EXPOSE 80

FROM mcr.microsoft.com/dotnet/sdk:11.0 AS build
ARG BUILD_CONFIGURATION=Release
WORKDIR /src
COPY ["Directory.Packages.props", "."]
COPY ["Directory.Build.props", "."]
COPY ["Directory.Build.*.props", "./"]
COPY ["Directory.Build.targets", "."]
COPY ["nuget.config", "."]
COPY ["src/Vibify.Posts.Presentation/Vibify.Posts.Presentation.csproj", "src/Vibify.Posts.Presentation/"]
COPY ["src/Vibify.Posts.Application/Vibify.Posts.Application.csproj", "src/Vibify.Posts.Application/"]
COPY ["src/Vibify.Posts.Domain/Vibify.Posts.Domain.csproj", "src/Vibify.Posts.Domain/"]
COPY ["src/Vibify.Posts.Events/Vibify.Posts.Events.csproj", "src/Vibify.Posts.Events/"]
COPY ["src/Vibify.Posts.Infrastructure/Vibify.Posts.Infrastructure.csproj", "src/Vibify.Posts.Infrastructure/"]
RUN --mount=type=secret,id=vibify_packages_token,env=VIBIFY_PACKAGES_TOKEN dotnet restore "./src/Vibify.Posts.Presentation/Vibify.Posts.Presentation.csproj"
COPY . .
WORKDIR "/src/src/Vibify.Posts.Presentation"
RUN dotnet build "./Vibify.Posts.Presentation.csproj" -c $BUILD_CONFIGURATION --no-restore -o /app/build

FROM build AS publish
ARG BUILD_CONFIGURATION=Release
RUN dotnet publish "./Vibify.Posts.Presentation.csproj" -c $BUILD_CONFIGURATION --no-restore -o /app/publish /p:UseAppHost=false

FROM base AS final
WORKDIR /app
COPY --from=publish /app/publish .
ENTRYPOINT ["dotnet", "Vibify.Posts.Presentation.dll"]
