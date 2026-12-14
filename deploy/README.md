# Running ryouapirate.com in production

The site runs on the shared `app-prod` droplet (DigitalOcean NYC1), the same way xriskbooks.com
does. The setup belongs to the Infra project; this page covers what is particular to this app.

| What | Where |
|---|---|
| The app | Compose project `ryap` in `/srv/ryap` on app-prod: one service, `web`, on port 8080, published to Caddy on `127.0.0.1:8102` |
| The image | `ghcr.io/xriskbooks/ryap`, tagged with the commit |
| The data | Docker volume `ryap_data`, mounted at `/data`: `ryap.db`, `email-templates/`, `keys/` |
| The secrets | `/srv/ryap/docker-compose.override.yaml`, from [`docker-compose.override.example.yaml`](docker-compose.override.example.yaml) |
| HTTPS | Caddy, with the site in [`Caddyfile.example`](Caddyfile.example) |
| Email | Resend, from `ahoy@ryouapirate.com` |
| Backups | A zip every night at 07:00 UTC to the app's Spaces bucket (NYC3), kept 30 days |
| Health | `https://ryouapirate.com/alive` answers `Healthy` |

## Deploys

Every push to `main` runs [`deploy.yml`](../.github/workflows/deploy.yml):

1. It builds and runs every test. A failing test stops the deploy.
2. `aspire do push` builds the image from the `Dockerfile` and pushes it to GHCR.
3. `aspire publish` writes `aspire-output/docker-compose.yaml`, which is copied to `/srv/ryap` over Tailscale.
4. app-prod pulls the image and restarts the container. On start-up the app applies any new
   database scripts, first copying the database to `ryap.db.bak-<utc timestamp>` beside it.
5. The deploy waits for the site to log that it started, then checks that `https://ryouapirate.com/alive`
   answers. If either fails, so does the run.

Pull requests run only the tests ([`test.yml`](../.github/workflows/test.yml)).

## Setting it up again

The site first went live on 2026-12-13; the Infra project's README records app-prod's side. To
stand it up on a fresh droplet:

1. The Infra project adds the app: the `/srv/ryap` folder, the Caddy site (copied in
   [`Caddyfile.example`](Caddyfile.example)), the Spaces bucket and its key, and the deploy secrets.
2. Copy the override template to `/srv/ryap/docker-compose.override.yaml` and fill in the Resend
   and Spaces keys. Leave the password hashes for step 4: the file has to exist before the first
   deploy, or Compose refuses to start. Copy [`set-crew-password.sh`](set-crew-password.sh) beside it.
3. Merge into `main`. The deploy starts the site, which creates the database and loads the jokes.
4. Set each crew member's password: `/srv/ryap/set-crew-password.sh marie` (or `louis`). It asks
   twice without showing it, saves the hash and restarts the site.
5. Take a backup to check the bucket and key: `docker compose -p ryap exec web dotnet RYAP.Web.dll backup`.
6. Point DNS at the droplet (below). Caddy gets the certificates once the names resolve to it.

## DNS and the domain (Cloudflare)

The domain is registered at Cloudflare Registrar, and Cloudflare serves its DNS.

| Type | Name | Content | Proxy |
|---|---|---|---|
| A | `ryouapirate.com` | app-prod's address | DNS only |
| CNAME | `www` | `ryouapirate.com` | DNS only |
| TXT, MX | as Resend lists them | Resend's DKIM, SPF and bounce records | DNS only |
| MX, TXT | `ryouapirate.com` | Cloudflare Email Routing's MX and SPF records, and its DKIM | DNS only |

"DNS only" lets Caddy get its own certificates. Email Routing has a catch-all that forwards every
address at the domain, `ahoy@` included, to Marie, so replies to the site's emails reach her.

## Day to day

Run these in `/srv/ryap` on app-prod.

```bash
# The log
docker compose -p ryap logs --tail 100 web

# Jokes waiting for the crew; approve or reject one (this never emails the teller)
docker compose -p ryap exec web dotnet RYAP.Web.dll jokes list
docker compose -p ryap exec web dotnet RYAP.Web.dll jokes approve 130

# A backup now
docker compose -p ryap exec web dotnet RYAP.Web.dll backup

# A crew member's new password
./set-crew-password.sh marie
```

## Restoring a backup

Each backup is a zip in the bucket under `backups/`, named `ryap-<yyyyMMddTHHmmssZ>.zip`, holding
`ryap.db` and `email-templates/`. It leaves out `keys/`: the data-protection keys, because anyone
holding them could forge a crew sign-in, and `network.key`. After a restore onto a fresh volume,
visitors' rating and "teller" cookies start afresh, old approve, reject and confirm links stop
working, and voters' networks are counted afresh; the jokes, ratings and email wording all come back.

1. Download the zip from the bucket and unzip it on app-prod, say into `/tmp/restore`.
2. Stop the site, copy the files into the volume, and start it again:

   ```bash
   cd /srv/ryap
   COMPOSE="docker compose -p ryap -f docker-compose.yaml -f docker-compose.override.yaml"
   $COMPOSE stop web
   docker run --rm -v ryap_data:/data -v /tmp/restore:/restore alpine sh -c \
     'cp /restore/ryap.db /data/ryap.db && rm -f /data/ryap.db-wal /data/ryap.db-shm \
      && mkdir -p /data/email-templates && cp -r /restore/email-templates/. /data/email-templates/ \
      && chown -R 1654:1654 /data'
   $COMPOSE start web
   ```

   `1654` is the `app` user the .NET images run as.
