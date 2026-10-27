#!/usr/bin/env bash
# Prepares the server to run SquadForge (after bootstrap.sh). Run as root from a directory that holds the
# contents of deploy/ (deploy.sh setup uploads it and runs this). Every step is idempotent; secrets and keys
# that already exist are never replaced.
#
#   /opt/squadforge/.env                    generated secrets (0600); SMTP settings are filled in by hand
#   /opt/squadforge/compose.yml             deploy/docker-compose.prod.yml
#   /opt/squadforge/secrets/openiddict.pfx  token signing/encryption certificate (owned by the API's user)
#   /opt/squadforge/data/blobs              team logos
#   /etc/ssl/squadforge/origin.{key,csr}    key and CSR for the Cloudflare Origin CA certificate
#   /etc/ssl/squadforge/origin.pem          that certificate (self-signed placeholder until it is installed)
#   /var/www/squadforge/current             the web client release nginx serves
set -euo pipefail

HERE="$(cd "$(dirname "$0")" && pwd)"   # deploy/server
DEPLOY_ROOT="$(cd "$HERE/.." && pwd)" # deploy
APP_DIR=/opt/squadforge
WEB_DIR=/var/www/squadforge
TLS_DIR=/etc/ssl/squadforge
APP_UID=1654 # the unprivileged user of the .NET runtime image
DOMAIN=squadforge.com.tr

log() { printf '\n==> %s\n' "$*"; }
[[ $EUID -eq 0 ]] || { echo "run as root (sudo)" >&2; exit 1; }
secret() { openssl rand -hex 24; }

log "Packages"
DEBIAN_FRONTEND=noninteractive apt-get -o DPkg::Lock::Timeout=600 install -y -q nginx openssl >/dev/null

log "Directories"
install -d -m 755 "$APP_DIR" "$APP_DIR/data" "$WEB_DIR" "$WEB_DIR/releases"
install -d -m 700 "$APP_DIR/secrets" "$APP_DIR/backups" "$APP_DIR/build"
install -d -m 750 -o "$APP_UID" -g "$APP_UID" "$APP_DIR/data/blobs"
install -m 644 "$DEPLOY_ROOT/docker-compose.prod.yml" "$APP_DIR/compose.yml"

log "Secrets ($APP_DIR/.env)"
if [[ ! -f "$APP_DIR/.env" ]]; then
  umask 077
  # Hex only: the values end up in connection strings and command lines without any quoting.
  # The admin password also has to satisfy ABP's policy (upper, lower, digit, symbol).
  cat > "$APP_DIR/.env" <<EOF
POSTGRES_PASSWORD=$(secret)
REDIS_PASSWORD=$(secret)
RABBITMQ_PASSWORD=$(secret)
OPENIDDICT_CERT_PASSWORD=$(secret)
STRING_ENCRYPTION_PASSPHRASE=$(secret)
ADMIN_EMAIL=admin@$DOMAIN
ADMIN_PASSWORD=Sf-$(openssl rand -hex 10)-X9
MAIL_FROM_ADDRESS=noreply@$DOMAIN
SMTP_HOST=
SMTP_PORT=587
SMTP_USERNAME=
SMTP_PASSWORD=
API_TAG=latest
EOF
  umask 022
  echo "generated; the first admin password is in ADMIN_PASSWORD"
else
  echo "kept the existing file"
fi
chmod 600 "$APP_DIR/.env"

log "OpenIddict certificate"
if [[ ! -f "$APP_DIR/secrets/openiddict.pfx" ]]; then
  pass="$(grep '^OPENIDDICT_CERT_PASSWORD=' "$APP_DIR/.env" | cut -d= -f2-)"
  work="$(mktemp -d)"
  # One certificate signs and encrypts tokens, so it needs both key usages. Valid for two years.
  openssl req -x509 -newkey rsa:3072 -sha256 -days 730 -nodes -subj "/CN=SquadForge OpenIddict" \
    -addext "keyUsage=critical,digitalSignature,keyEncipherment" \
    -keyout "$work/key.pem" -out "$work/cert.pem" 2>/dev/null
  CERT_PASS="$pass" openssl pkcs12 -export -inkey "$work/key.pem" -in "$work/cert.pem" \
    -out "$APP_DIR/secrets/openiddict.pfx" -passout env:CERT_PASS
  rm -rf "$work"
  echo "created; expires $(date -d '+730 days' +%F)"
fi
chown "$APP_UID:$APP_UID" "$APP_DIR/secrets/openiddict.pfx"
chmod 400 "$APP_DIR/secrets/openiddict.pfx"

log "Origin TLS key and certificate request"
install -d -m 755 "$TLS_DIR"
if [[ ! -f "$TLS_DIR/origin.key" ]]; then
  openssl req -new -newkey rsa:2048 -nodes -subj "/CN=$DOMAIN" \
    -addext "subjectAltName=DNS:$DOMAIN,DNS:*.$DOMAIN" \
    -keyout "$TLS_DIR/origin.key" -out "$TLS_DIR/origin.csr" 2>/dev/null
fi
chmod 600 "$TLS_DIR/origin.key"
if [[ ! -f "$TLS_DIR/origin.pem" ]]; then
  # Lets nginx start before the Cloudflare certificate is installed (deploy.sh origin-cert).
  openssl x509 -req -days 30 -in "$TLS_DIR/origin.csr" -signkey "$TLS_DIR/origin.key" \
    -copy_extensions copy -out "$TLS_DIR/origin.pem" 2>/dev/null
  echo "placeholder certificate in place; install the Cloudflare Origin CA certificate for this CSR:"
  cat "$TLS_DIR/origin.csr"
fi

log "Web client directory"
if [[ ! -e "$WEB_DIR/current" ]]; then
  install -d -m 755 "$WEB_DIR/releases/initial"
  echo '<!doctype html><title>SquadForge</title><p>SquadForge is being deployed.</p>' > "$WEB_DIR/releases/initial/index.html"
  ln -sfn "$WEB_DIR/releases/initial" "$WEB_DIR/current"
fi

log "Helper scripts"
install -m 755 "$HERE/cloudflare-sync.sh" /usr/local/sbin/squadforge-cloudflare-sync
install -m 755 "$HERE/backup.sh" /usr/local/sbin/squadforge-backup
install -m 755 "$HERE/bootstrap.sh" /usr/local/sbin/squadforge-bootstrap
install -m 755 "$HERE/rotate-secrets.sh" /usr/local/sbin/squadforge-rotate-secrets
install -m 755 "$HERE/smtp-setup.sh" /usr/local/sbin/squadforge-smtp
install -m 755 "$HERE/turnstile-setup.sh" /usr/local/sbin/squadforge-turnstile
cat > /etc/cron.d/squadforge <<'EOF'
# Daily database and logo backup; weekly refresh of Cloudflare's address ranges (firewall + real client IP).
SHELL=/bin/bash
PATH=/usr/local/sbin:/usr/local/bin:/usr/sbin:/usr/bin:/sbin:/bin
30 3 * * * root /usr/local/sbin/squadforge-backup >> /var/log/squadforge-backup.log 2>&1
17 5 * * 1 root /usr/local/sbin/squadforge-cloudflare-sync >> /var/log/squadforge-cloudflare-sync.log 2>&1
EOF
chmod 644 /etc/cron.d/squadforge

log "nginx"
install -m 644 "$HERE/nginx/squadforge.conf" /etc/nginx/sites-available/squadforge.conf
install -m 644 "$HERE/nginx/squadforge-tls.conf" /etc/nginx/snippets/squadforge-tls.conf
install -m 644 "$HERE/nginx/squadforge-web-headers.conf" /etc/nginx/snippets/squadforge-web-headers.conf
install -m 644 "$HERE/nginx/squadforge-api-headers.conf" /etc/nginx/snippets/squadforge-api-headers.conf
install -m 644 "$HERE/nginx/squadforge-proxy.conf" /etc/nginx/snippets/squadforge-proxy.conf
ln -sfn /etc/nginx/sites-available/squadforge.conf /etc/nginx/sites-enabled/squadforge.conf
rm -f /etc/nginx/sites-enabled/default
sed -i 's/^\s*#\s*server_tokens off;/\tserver_tokens off;/' /etc/nginx/nginx.conf

log "Cloudflare ranges: firewall and real client IP"
/usr/local/sbin/squadforge-cloudflare-sync

nginx -t
systemctl enable --now nginx >/dev/null
systemctl reload nginx

log "Done"
echo "Next: deploy.sh api && deploy.sh web. E-mail: sudo squadforge-smtp; bot check: sudo squadforge-turnstile (both interactive)."
