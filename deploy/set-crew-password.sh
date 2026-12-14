#!/usr/bin/env bash
# Sets a crew member's password on ryouapirate.com without showing it or its hash.
#   /srv/ryap/set-crew-password.sh marie      or      /srv/ryap/set-crew-password.sh louis
set -euo pipefail
cd /srv/ryap
f=docker-compose.override.yaml
case "${1:-}" in
  marie) n=0 ;;
  louis) n=1 ;;
  *) echo "Say whose password: marie or louis"; exit 2 ;;
esac
read -rsp "New password for $1: " p1; echo
read -rsp "Same password again: " p2; echo
[ "$p1" = "$p2" ] || { echo "They don't match. Nothing changed."; exit 1; }
[ ${#p1} -ge 12 ] || { echo "Use at least 12 characters. Nothing changed."; exit 1; }
hash=$(printf '%s\n' "$p1" | docker compose -p ryap exec -T web dotnet RYAP.Web.dll crew hash)
unset p1 p2
case "$hash" in AQAAAA*) ;; *) echo "The site didn't make a hash. Nothing changed."; exit 1;; esac
HASH="$hash" N="$n" python3 - "$f" <<'PY'
import json, os, re, sys
path = sys.argv[1]
text = open(path, encoding="utf-8").read()
key = f"Crew__Members__{os.environ['N']}__PasswordHash: "
value = json.dumps(os.environ["HASH"].replace("$", "$$"))
new, count = re.subn(re.escape(key) + r".*", lambda m: key + value, text)
if count != 1:
    sys.exit("Couldn't find that crew member's line. Nothing changed.")
open(path, "w", encoding="utf-8").write(new)
PY
chmod 600 "$f"
docker compose -p ryap up -d >/dev/null 2>&1
echo "Saved. $1 can sign in at https://ryouapirate.com/crew/login in a few seconds."
