#!/usr/bin/env bash
# Replaces every generated secret of the running stack: the PostgreSQL, Redis and RabbitMQ passwords, the
# string-encryption passphrase, the seed admin password (used only when the admin user is first created) and
# the OpenIddict signing certificate. Data is kept. Tokens signed with the old certificate stop working, so
# everyone signs in once more. SMTP settings and other hand-edited values in .env are left alone.
# Use it when secrets may have leaked, and to renew the certificate before it expires. Run as root.
set -euo pipefail

APP_DIR=/opt/squadforge
ENV_FILE="$APP_DIR/.env"
PFX="$APP_DIR/secrets/openiddict.pfx"
APP_UID=1654
compose=(docker compose -f "$APP_DIR/compose.yml" --env-file "$ENV_FILE")

log() { printf '\n==> %s\n' "$*"; }
[[ $EUID -eq 0 ]] || { echo "run as root (sudo)" >&2; exit 1; }
secret() { openssl rand -hex 24; }
set_value() { # KEY VALUE FILE
  if grep -q "^$1=" "$3"; then sed -i "s|^$1=.*|$1=$2|" "$3"; else echo "$1=$2" >> "$3"; fi
}

work="$(mktemp -d /root/squadforge-rotate.XXXXXX)"
cp -a "$ENV_FILE" "$work/old.env"
cp -a "$PFX" "$work/old.pfx"
cp -a "$ENV_FILE" "$work/new.env"
trap 'echo >&2; echo "FAILED. Old .env and certificate: $work/old.*; the new values: $work/new.env. PostgreSQL and RabbitMQ may already use the new passwords." >&2' ERR

postgres_password="$(secret)"
rabbitmq_password="$(secret)"
cert_password="$(secret)"
set_value POSTGRES_PASSWORD "$postgres_password" "$work/new.env"
set_value REDIS_PASSWORD "$(secret)" "$work/new.env"
set_value RABBITMQ_PASSWORD "$rabbitmq_password" "$work/new.env"
set_value OPENIDDICT_CERT_PASSWORD "$cert_password" "$work/new.env"
set_value STRING_ENCRYPTION_PASSPHRASE "$(secret)" "$work/new.env"
set_value ADMIN_PASSWORD "Sf-$(openssl rand -hex 10)-X9" "$work/new.env"

# The containers only read these passwords when their data directories are first created, so the users
# inside them are changed first. New values go through stdin, never onto a command line of the host.
log "PostgreSQL password"
printf "ALTER USER squadforge WITH PASSWORD '%s';\n" "$postgres_password" \
  | "${compose[@]}" exec -T postgres psql -q -v ON_ERROR_STOP=1 -U squadforge -d squadforge

log "RabbitMQ password"
printf '%s\n' "$rabbitmq_password" \
  | "${compose[@]}" exec -T rabbitmq sh -c 'read -r password && rabbitmqctl -q change_password squadforge "$password"'

log "OpenIddict certificate"
openssl req -x509 -newkey rsa:3072 -sha256 -days 730 -nodes -subj "/CN=SquadForge OpenIddict" \
  -addext "keyUsage=critical,digitalSignature,keyEncipherment" \
  -keyout "$work/key.pem" -out "$work/cert.pem" 2>/dev/null
CERT_PASS="$cert_password" openssl pkcs12 -export -inkey "$work/key.pem" -in "$work/cert.pem" \
  -out "$work/new.pfx" -passout env:CERT_PASS
install -m 400 -o "$APP_UID" -g "$APP_UID" "$work/new.pfx" "$PFX"
install -m 600 "$work/new.env" "$ENV_FILE"

# Every service whose settings changed is recreated (volumes stay): Redis with its new password, the API with
# all of them.
log "Restarting the stack"
"${compose[@]}" up -d --wait --wait-timeout 240
echo "health: $(curl -fsS http://127.0.0.1:8080/health)"

trap - ERR
rm -rf "$work"
log "Done. Certificate valid until $(date -d '+730 days' +%F); everyone has to sign in again."
