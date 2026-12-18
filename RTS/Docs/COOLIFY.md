# Docker deployment

Select the Dockerfile build pack in Coolify, base directory `/`, Dockerfile
`/Dockerfile`, and exposed port `8080`. Attach your HTTPS domain to this port.
No custom build or start command is needed.

Configure these runtime environment variables:

```text
DB_HOST=INTERNAL_DATABASE_HOST
DB_PORT=5432
DB_NAME=rts
DB_USER=postgres
DB_PASSWORD=YOUR_PASSWORD
ForwardedHeaders__KnownProxies__0=TRUSTED_PROXY_IP
```

Use the database's internal hostname and the same destination network. Set the
trusted proxy IP to the address from which the application receives Coolify proxy
requests so HTTPS forwarding works. Never commit production credentials.

Remove the old `ConnectionStrings__DefaultConnection` variable. Enable Runtime
for DB variables; the build does not need them. Enter the raw password rather
than a URL-encoded value. Use Literal in Coolify for passwords containing `$`.

For local development, copy `.env.example` to `.env` in the repository root and
fill in the password. Root `.env` is loaded first, then optional `RTS/.env`, then
process environment variables override both. Use INI-style `KEY=value` lines,
double quotes to preserve surrounding spaces, and full-line comments. Shell
expansion and inline comments are not supported. The application and EF tooling
both use these DB variables; legacy connection strings are no longer used.

## Automatic migrations on deploy

The application checks migration history at startup, before seeders and HTTP
listening. Every deployment or restart applies only pending migrations. A push
without a new migration does not rerun previous migrations or the admin setup.
No custom start command or deploy hook is needed; keep `dotnet RTS.dll`.
The PostgreSQL database must already exist and DB_USER must have schema migration
permissions. Existing tables without migration history and incompatible history
are rejected; the application never deletes/recreates the database or rolls back.

All pending operations are validated before any migration is applied. The runtime
path allows additive schema operations and renames. Table/column drops, column
alterations, data updates/deletes and unreviewed raw SQL are blocked. A blocked or
failed migration stops startup with exit code 1 before seeders run. Resolve it by
writing a data-preserving migration, not deleting migration history. EF/Npgsql
provides migration locking and transaction management for concurrent deploys.
A rolling deployment can still overlap old application code with the new schema;
keep schema changes backward compatible.

Two existing SQL statements have pinned SHA-256 review exceptions: the legacy
conditional public copy refresh and the one-time `SeedSahandSuperAdmin` migration.
Changing their SQL invalidates approval. The latter sets the requested password
once; once recorded in `__EFMigrationsHistory` it does not run again, even if the
password is subsequently changed. Never remove applied migrations/history.
Other startup seeders remain unchanged, including menu/role updates.

`dotnet RTS.dll --migration-status` remains available for diagnosis without seeders.
`dotnet RTS.dll --migrate` uses the same validation as startup. SQL files and direct
`dotnet ef database update` bypass this runtime policy and are not the normal
deployment mechanism. Keep database backups: operation checks are conservative
protection, not proof against every possible custom migration or database trigger.

Configure persistent storage at `/app/data/keys` and `/app/wwwroot/uploads/media`.
Both must be writable by the image user (UID 1654). Keep the PostgreSQL service
volume and backups. These contain user data and must survive deployments.

Run the offline migration policy checks before deploying migration changes:

```sh
dotnet run --project tests/MigrationSafetyChecks/MigrationSafetyChecks.csproj
```

## Shared libraries

`vendor/Common` contains a source snapshot of the four shared projects from the
sibling Common repository. Docker copies it to `/src/Common`, alongside
`/src/RTS`, preserving the existing project references. Local development still
uses the original sibling repository. When changing Common, update this snapshot
as well and review the diff before deployment. No credentials or build outputs
should be copied into it.

The RTS copy intentionally omits the unused SQL Server registration overload and
`Microsoft.EntityFrameworkCore.SqlServer` dependency from Web.Common. RTS supplies
its PostgreSQL provider explicitly. Preserve this adjustment when refreshing the
snapshot to avoid restoring SqlClient and its Azure authentication dependencies.

Services.Common uses the ASP.NET Core shared framework instead of legacy Http
and WebUtilities packages. Web.Common's unused explicit Pkcs reference is removed.
Keep these RTS-specific changes when refreshing the vendored snapshot.

Docker restore and publish both set `EnableEfDesignTools=false` to omit EF design
tools and their Roslyn/MSBuild dependencies. Compiled migrations and the manual
`--migrate` command remain available. Local builds keep EF design tools enabled
by default for `dotnet ef`; do not disable them when creating migrations.

## Local image build

From the repository root with Docker installed:

```sh
docker build -t rts:local .
```

The build requires access to Microsoft container images and NuGet. Docker/buildx
installation problems on the Coolify host must be resolved separately.

The Dockerfile requires BuildKit for persistent NuGet package and HTTP cache
mounts. Restore and publish share the package cache. These caches belong to the
builder and may be removed by cache cleanup. Restore uses normal verbosity so
download requests, timings, and retries are visible in deployment debug logs.
If restore is slow, inspect those lines before changing package sources. Cache
mounts reduce repeat downloads but do not fix connectivity to NuGet.
