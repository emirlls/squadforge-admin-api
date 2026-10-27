#!/usr/bin/env bash
# Asks for the Cloudflare Turnstile keys (the secret without echo), writes them to /opt/squadforge/.env and restarts
# the API with them. The keys come from the Cloudflare dashboard: Turnstile -> the squadforge.com.tr widget.
# Empty keys turn the bot check off. Needs an interactive terminal: ssh -t ... "sudo squadforge-turnstile".
set -euo pipefail

APP_DIR=/opt/squadforge
ENV_FILE="$APP_DIR/.env"

[[ $EUID -eq 0 ]] || { echo "run as root (sudo)" >&2; exit 1; }
[[ -t 0 ]] || { echo "needs an interactive terminal (ssh -t)" >&2; exit 1; }

current() { grep "^$1=" "$ENV_FILE" | cut -d= -f2- || true; }
# Values reach awk through its environment, so no character needs escaping.
update() { # KEY VALUE
  KEY="$1" VALUE="$2" awk 'BEGIN { k = ENVIRON["KEY"]; v = ENVIRON["VALUE"] }
    index($0, k "=") == 1 { print k "=" v; found = 1; next } { print }
    END { if (!found) print k "=" v }' "$ENV_FILE" > "$ENV_FILE.tmp"
  chmod 600 "$ENV_FILE.tmp"
  mv "$ENV_FILE.tmp" "$ENV_FILE"
}

site_default="$(current TURNSTILE_SITE_KEY)"
read -rp "Turnstile site key (public) [${site_default:-none}]: " site_key
site_key="${site_key:-$site_default}"
read -rsp "Turnstile secret key (hidden; empty keeps the current one): " secret_key
echo

update TURNSTILE_SITE_KEY "$site_key"
[[ -z "$secret_key" ]] || update TURNSTILE_SECRET_KEY "$secret_key"

if [[ -n "$(current TURNSTILE_SITE_KEY)" && -n "$(current TURNSTILE_SECRET_KEY)" ]]; then
  state="on"
else
  state="off"
  echo "warning: both keys are needed; the bot check stays off" >&2
fi

echo "Restarting the API with the new settings..."
docker compose -f "$APP_DIR/compose.yml" --env-file "$ENV_FILE" up -d --wait --wait-timeout 180 api >/dev/null
echo "Done: the bot check is $state. Open the sign-up page in a private window to see it."
