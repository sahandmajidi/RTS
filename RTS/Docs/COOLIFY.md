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

Creating a PostgreSQL database does not create its application tables. Apply
migrations manually from the repository root in an SDK environment with network
access to the target database and its DB variables:

```sh
dotnet ef database update --project Persistence/Persistence.csproj --startup-project RTS/RTS.csproj
```

Alternatively, the published image supports `dotnet RTS.dll --migration-status`
and `dotnet RTS.dll --migrate`. These explicit commands exit without running the
website or startup seeders. Normal startup never applies migrations. Status lists
applied and pending migrations. Apply refuses a nonempty database without migration
history or a history incompatible with the image. Review migrations and back up
existing data before applying them.

If the application is crash-looping, run a separate one-off container from Bash
on the Docker host after deploying the new image. Get the current application
container name with `docker ps -a`, then replace the placeholder below. The command
reuses its environment without printing secrets. Use the same destination network:

```bash
APP_CONTAINER=YOUR_CURRENT_RTS_CONTAINER_NAME
IMAGE=$(docker inspect --format '{{.Image}}' "$APP_CONTAINER")
docker run --rm --network jachsutnyn6lcfzcifnlcxeh \
  --env-file <(docker inspect --format '{{range .Config.Env}}{{println .}}{{end}}' "$APP_CONTAINER") \
  "$IMAGE" --migration-status
docker run --rm --network jachsutnyn6lcfzcifnlcxeh \
  --env-file <(docker inspect --format '{{range .Config.Env}}{{println .}}{{end}}' "$APP_CONTAINER") \
  "$IMAGE" --migrate
```

After successful migration, restart the application in Coolify. Do not put these
commands in the application's start command or automatic deploy hooks.

Configure persistent storage at `/app/data/keys` and
`/app/wwwroot/uploads/media`. Both paths must be writable by the image's `app`
user (UID 1654). Keep the PostgreSQL service's own persistent volume and backups.

The image only starts `RTS.dll`: it does not run migrations or delete/recreate
the database. Apply reviewed migrations manually before the first application
start and when deploying schema changes. Existing application startup seeders
still run, including menu updates; Docker does not change this behavior.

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
