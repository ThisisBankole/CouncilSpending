#!/bin/sh
set -e

# Optional Postgres tunnel sidecar: the API reaches the homelab database
# through a Cloudflare Access-locked TCP tunnel. Enabled when a tunnel
# hostname is configured (Cloudflare Containers deployment); local runs
# that reach the DB directly leave it unset.
if [ -n "$PG_TUNNEL_HOSTNAME" ]; then
  echo "Starting cloudflared tunnel to $PG_TUNNEL_HOSTNAME"
  cloudflared access tcp \
    --hostname "$PG_TUNNEL_HOSTNAME" \
    --url 127.0.0.1:5432 \
    --service-token-id "$CF_ACCESS_CLIENT_ID" \
    --service-token-secret "$CF_ACCESS_CLIENT_SECRET" > /tmp/cloudflared.log 2>&1 &

  i=0
  until grep -q "Start Websocket listener" /tmp/cloudflared.log 2>/dev/null; do
    i=$((i+1))
    if [ "$i" -gt 30 ]; then
      echo "cloudflared tunnel failed to start:"
      cat /tmp/cloudflared.log
      exit 1
    fi
    sleep 0.5
  done
  echo "Tunnel listener ready on 127.0.0.1:5432"
fi

exec dotnet CouncilSpending.Api.dll
