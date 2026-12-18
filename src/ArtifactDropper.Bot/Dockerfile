FROM mcr.microsoft.com/dotnet/runtime:10.0 AS base
WORKDIR /app
# The SQLite file of the leads lives here. A named volume mounted over the directory takes its owner from the image the
# first time, so the bot, which runs without root, can write to it.
RUN mkdir /app/data && chown "$APP_UID" /app/data
USER $APP_UID

FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
ARG BUILD_CONFIGURATION=Release
# The number is not in the sources: the release workflow reads it off the tag and hands it in here, so an image built
# any other way carries the 0.0.0-dev of Directory.Build.props.
ARG VERSION=0.0.0-dev
ARG SOURCE_REVISION=
WORKDIR /src
COPY ["Directory.Build.props", "./"]
COPY ["src/ArtifactDropper.Bot/ArtifactDropper.Bot.csproj", "src/ArtifactDropper.Bot/"]
RUN dotnet restore "src/ArtifactDropper.Bot/ArtifactDropper.Bot.csproj"
COPY . .
WORKDIR "/src/src/ArtifactDropper.Bot"
RUN dotnet publish "./ArtifactDropper.Bot.csproj" -c $BUILD_CONFIGURATION -o /app/publish /p:UseAppHost=false \
    -p:Version=$VERSION -p:SourceRevisionId=$SOURCE_REVISION

FROM base AS final
WORKDIR /app
COPY --from=build /app/publish .
ENV ConnectionStrings__Database="Data Source=/app/data/artifact-dropper.db"
ENTRYPOINT ["dotnet", "ArtifactDropper.Bot.dll"]
