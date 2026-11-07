# Production deployment

One VPS (Ubuntu 24.04) behind Cloudflare. nginx on the host terminates TLS with a Cloudflare Origin CA certificate,
serves the web client from `/var/www/squadforge/current` and proxies `api.squadforge.com.tr` to the API container
on `127.0.0.1:8080`. PostgreSQL, Redis and the RabbitMQ management UI are published on the host's loopback
interface only, for SSH tunnels (commands in [SUNUCU-REHBERI.md](SUNUCU-REHBERI.md)); team logos live in
`/opt/squadforge/data/blobs`. ufw allows SSH and, for ports 80/443, Cloudflare's address ranges only.

| Host | Serves |
| --- | --- |
| `squadforge.com.tr` | web client (`squadforge-ui`, static) |
| `www.squadforge.com.tr` | redirect to the apex |
| `api.squadforge.com.tr` | REST API, `/connect/token`, SignalR, `/health` |

## Files

| Path | Purpose |
| --- | --- |
| `server/bootstrap.sh` | base hardening of a fresh server: updates, swap, admin user, SSH lockdown, ufw, fail2ban, unattended upgrades, Docker |
| `server/app-setup.sh` | nginx, directories, generated secrets, token-signing certificate, origin key + CSR, cron jobs |
| `server/cloudflare-sync.sh` | weekly: ufw rules and nginx real-IP list from cloudflare.com/ips |
| `server/backup.sh` | daily 03:30: `pg_dump` + logos into `/opt/squadforge/backups` (7 daily, 4 weekly) |
| `server/smtp-setup.sh` | interactive SMTP settings (`sudo squadforge-smtp`), restarts the API |
| `server/turnstile-setup.sh` | interactive Cloudflare Turnstile keys (`sudo squadforge-turnstile`), restarts the API |
| `server/rotate-secrets.sh` | new database/Redis/RabbitMQ passwords, passphrase and token-signing certificate, applied to the running stack |
| `server/nginx/` | site, TLS, proxy and security-header snippets |
| `docker-compose.prod.yml` | the stack, installed as `/opt/squadforge/compose.yml` |
| `deploy.sh` | runs from a developer machine: `setup`, `api`, `web`, `all`, `origin-cert FILE`, `status` |

## First installation

1. `ssh -p PORT root@SERVER 'bash -s -- base' < deploy/server/bootstrap.sh`, check that the admin user can log in,
   then `ssh -p PORT sfadmin@SERVER 'sudo bash -s -- lockdown' < deploy/server/bootstrap.sh`.
2. `deploy/deploy.sh setup`. It prints the certificate request (`/etc/ssl/squadforge/origin.csr`).
3. Cloudflare → SSL/TLS → Origin Server → Create Certificate → "Use my private key and CSR", paste the CSR,
   hostnames `squadforge.com.tr` and `*.squadforge.com.tr`. Save the certificate as a `.pem` file and run
   `deploy/deploy.sh origin-cert FILE`. Then set SSL/TLS mode to **Full (strict)**.
4. `deploy/deploy.sh all`.
5. Log in as `admin` with `ADMIN_PASSWORD` from `/opt/squadforge/.env` (`sudo grep ADMIN_PASSWORD ...`) and change
   the password and e-mail address right away.

## Everyday use

- `deploy/deploy.sh` ships the current working trees of both repositories. The API image is tagged with the
  commit; a database dump is taken before the new version starts, and a version that does not become healthy
  is rolled back to the previous tag automatically.
- E-mail (password reset): `ssh -t -p PORT sfadmin@SERVER "sudo squadforge-smtp"` asks for the SMTP settings
  (defaults for Resend; the key is not echoed), writes them to `/opt/squadforge/.env` and restarts the API.
- Bot check (sign-up, confirmation mail, forgot password): create a Turnstile widget for `squadforge.com.tr` in the
  Cloudflare dashboard (mode "Managed"), then `ssh -t -p PORT sfadmin@SERVER "sudo squadforge-turnstile"` asks for
  its site key and secret key. Without keys the check is off. Sign-ups not confirmed within 7 days that never signed
  in and joined no team are deleted automatically (`SquadForge__UnconfirmedUsers__*` to tune).
- Link previews: messaging apps' crawlers (WhatsApp, Telegram, ...) opening a team invitation link `/join/team/...`
  get the API's Open Graph page (`/link-previews/team-invitations/...`: team name, inviter, logo) instead of the web
  client; nginx tells them apart by user agent (`$sf_link_preview_crawler` in `server/nginx/squadforge.conf`).
- Cloudflare features that add scripts to the page (Web Analytics, Bot Fight Mode's JavaScript detections) are
  allowed by the CSP in `server/nginx/squadforge-web-headers.conf`. Bot Fight Mode's inline script gets the nonce
  nginx puts in every response's CSP, so `index.html` is served `no-store`. Another such feature (Zaraz, ...) needs
  its origin added there, then `deploy.sh setup`.
- Logs: `sudo docker compose -f /opt/squadforge/compose.yml --env-file /opt/squadforge/.env logs -f api`;
  nginx logs are in `/var/log/nginx/squadforge-*.log` (paths only, never query strings).
- The token-signing certificate (`/opt/squadforge/secrets/openiddict.pfx`) expires two years after it was made.
  Run `deploy/deploy.sh rotate-secrets` a month before (and whenever a secret may have leaked); everyone has to
  log in again.
- Never keep copies of `.env` or the certificate inside a repository folder; `.gitignore` refuses `*.tar.gz` and
  `.env`, but a password manager is the right place for them.
- Backups stay on the server's disk. Copy `/opt/squadforge/backups` somewhere else regularly.
