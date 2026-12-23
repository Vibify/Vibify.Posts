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
COPY ["src/Services/Posts/Vibify.Posts.Presentation/Vibify.Posts.Presentation.csproj", "src/Services/Posts/Vibify.Posts.Presentation/"]
COPY ["src/Common/Vibify.Common.Presentation/Vibify.Common.Presentation.csproj", "src/Common/Vibify.Common.Presentation/"]
COPY ["src/Common/Vibify.Common.Application/Vibify.Common.Application.csproj", "src/Common/Vibify.Common.Application/"]
COPY ["src/Common/Vibify.Common.Domain/Vibify.Common.Domain.csproj", "src/Common/Vibify.Common.Domain/"]
COPY ["src/Common/Vibify.Common.Events/Vibify.Common.Events.csproj", "src/Common/Vibify.Common.Events/"]
COPY ["src/Common/Vibify.Common.Infrastructure/Vibify.Common.Infrastructure.csproj", "src/Common/Vibify.Common.Infrastructure/"]
COPY ["src/Services/Posts/Vibify.Posts.Application/Vibify.Posts.Application.csproj", "src/Services/Posts/Vibify.Posts.Application/"]
COPY ["src/Services/Posts/Vibify.Posts.Domain/Vibify.Posts.Domain.csproj", "src/Services/Posts/Vibify.Posts.Domain/"]
COPY ["src/Services/Posts/Vibify.Posts.Events/Vibify.Posts.Events.csproj", "src/Services/Posts/Vibify.Posts.Events/"]
COPY ["src/Services/Identity/Vibify.Identity.Events/Vibify.Identity.Events.csproj", "src/Services/Identity/Vibify.Identity.Events/"]
COPY ["src/Services/Posts/Vibify.Posts.Infrastructure/Vibify.Posts.Infrastructure.csproj", "src/Services/Posts/Vibify.Posts.Infrastructure/"]
RUN dotnet restore "./src/Services/Posts/Vibify.Posts.Presentation/Vibify.Posts.Presentation.csproj"
COPY . .
WORKDIR "/src/src/Services/Posts/Vibify.Posts.Presentation"
RUN dotnet build "./Vibify.Posts.Presentation.csproj" -c $BUILD_CONFIGURATION -o /app/build

FROM build AS publish
ARG BUILD_CONFIGURATION=Release
RUN dotnet publish "./Vibify.Posts.Presentation.csproj" -c $BUILD_CONFIGURATION -o /app/publish /p:UseAppHost=false

FROM base AS final
WORKDIR /app
COPY --from=publish /app/publish .
ENTRYPOINT ["dotnet", "Vibify.Posts.Presentation.dll"]
