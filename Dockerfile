FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src

# Preserve the sibling layout expected by the existing ProjectReferences.
# Restore from project files first so source-only changes reuse this layer.
COPY vendor/Common/Entities.Common/Entities.Common.csproj Common/Entities.Common/
COPY vendor/Common/Services.Common/Services.Common.csproj Common/Services.Common/
COPY vendor/Common/Persistence.Common/Persistence.Common.csproj Common/Persistence.Common/
COPY vendor/Common/Web.Common/Web.Common.csproj Common/Web.Common/
COPY Entities/Entities.csproj RTS/Entities/
COPY Services/Services.csproj RTS/Services/
COPY Persistence/Persistence.csproj RTS/Persistence/
COPY RTS/RTS.csproj RTS/RTS/
# Keep downloaded packages across builds, including incomplete restore attempts.
RUN --mount=type=cache,id=rts-nuget-packages,target=/root/.nuget/packages,sharing=locked \
    --mount=type=cache,id=rts-nuget-http,target=/root/.local/share/NuGet/http-cache,sharing=locked \
    dotnet restore RTS/RTS/RTS.csproj -p:EnableEfDesignTools=false --verbosity normal

COPY vendor/Common/ Common/
COPY Entities/ RTS/Entities/
COPY Services/ RTS/Services/
COPY Persistence/ RTS/Persistence/
COPY RTS/ RTS/RTS/
RUN --mount=type=cache,id=rts-nuget-packages,target=/root/.nuget/packages,sharing=locked \
    dotnet publish RTS/RTS/RTS.csproj -c Release --no-restore -o /app/publish /p:UseAppHost=false -p:EnableEfDesignTools=false

FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS final
WORKDIR /app
ENV ASPNETCORE_ENVIRONMENT=Production \
    ASPNETCORE_HTTP_PORTS=8080 \
    DataProtection__KeyRingPath=/app/data/keys
COPY --from=build /app/publish .
RUN mkdir -p /app/data/keys /app/wwwroot/uploads/media \
    && chown -R app:app /app/data /app/wwwroot/uploads
USER app
EXPOSE 8080
ENTRYPOINT ["dotnet", "RTS.dll"]
