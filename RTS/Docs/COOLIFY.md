# Docker deployment

Select the Dockerfile build pack in Coolify, base directory `/`, Dockerfile
`/Dockerfile`, and exposed port `8080`. Attach your HTTPS domain to this port.
No custom build or start command is needed.

Configure these runtime environment variables:

```text
ConnectionStrings__DefaultConnection=Host=INTERNAL_DATABASE_HOST;Port=5432;Database=rts;Username=postgres;Password=YOUR_PASSWORD
ForwardedHeaders__KnownProxies__0=TRUSTED_PROXY_IP
```

Use the database's internal hostname and the same destination network. Set the
trusted proxy IP to the address from which the application receives Coolify proxy
requests so HTTPS forwarding works. Never commit production credentials.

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

## Local image build

From the repository root with Docker installed:

```sh
docker build -t rts:local .
```

The build requires access to Microsoft container images and NuGet. Docker/buildx
installation problems on the Coolify host must be resolved separately.
