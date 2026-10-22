#!/usr/bin/env bash
# Daily backup of the database (pg_dump custom format) and the team logos into /opt/squadforge/backups.
# Keeps 7 daily and 4 weekly (Sunday) copies. These stay on the same disk; copy them off the server as well.
# Restore: docker compose -f /opt/squadforge/compose.yml exec -T postgres \
#            pg_restore -U squadforge -d squadforge --clean --if-exists < squadforge-<date>.dump
set -euo pipefail

APP_DIR=/opt/squadforge
DIR="$APP_DIR/backups"
stamp="$(date +%F)"
compose=(docker compose -f "$APP_DIR/compose.yml" --env-file "$APP_DIR/.env")

umask 077
install -d -m 700 "$DIR/daily" "$DIR/weekly"

# exec forwards stdin to the container; keep it from swallowing the input of a script that called us.
"${compose[@]}" exec -T postgres pg_dump -U squadforge -Fc squadforge < /dev/null > "$DIR/daily/squadforge-$stamp.dump.tmp"
mv "$DIR/daily/squadforge-$stamp.dump.tmp" "$DIR/daily/squadforge-$stamp.dump"
tar -C "$APP_DIR/data" -czf "$DIR/daily/blobs-$stamp.tar.gz" blobs

if [[ "$(date +%u)" == 7 ]]; then
  cp "$DIR/daily/squadforge-$stamp.dump" "$DIR/daily/blobs-$stamp.tar.gz" "$DIR/weekly/"
fi

find "$DIR/daily" -type f -mtime +7 -delete
find "$DIR/weekly" -type f -mtime +28 -delete
echo "$(date -Is) backup $stamp: $(du -sh "$DIR/daily/squadforge-$stamp.dump" | cut -f1) database"
