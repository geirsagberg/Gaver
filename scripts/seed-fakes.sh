#!/bin/sh
# Seeds a running fake-mode backend (`bun start:fake`) with two friends who share lists and chat.
# Log in as "Alice" or "Bob" in the browser afterwards. Safe to run more than once; it only adds data.
set -eu

api=${API:-http://localhost:5080/api}

call() {
  user=$1 method=$2 path=$3 body=${4:-}
  if [ "$method" = GET ]; then
    curl -sf -H "Authorization: Bearer $user" "$api$path"
  else
    curl -sf -X "$method" -H "Authorization: Bearer $user" -H 'Content-Type: application/json' -d "${body:-"{}"}" "$api$path"
  fi
}

json() { python3 -c "import json,sys; print(json.load(sys.stdin)$1)"; }

for user in Alice Bob; do
  call "$user" POST /User >/dev/null
done

for title in Skjerf Brettspill Kaffemaskin; do
  call Alice POST /MyList "{\"title\":\"$title\"}" >/dev/null
done
call Bob POST /MyList '{"title":"Bok","url":"https://example.com/bok"}' >/dev/null

# Alice shares her list with Bob, and Bob shares his with Alice.
token=$(call Alice POST /MyList/Share | json "['shareUrl']" | sed 's|.*/||')
call Bob POST "/Invitations/$token/Accept" >/dev/null
token=$(call Bob POST /MyList/Share | json "['shareUrl']" | sed 's|.*/||')
call Alice POST "/Invitations/$token/Accept" >/dev/null

alice_list=$(call Alice GET /User | json "['wishListId']")
call Bob POST "/Chat/$alice_list" '{"text":"Hei! Skal vi koordinere gavene her?"}' >/dev/null
call Bob POST "/Chat/$alice_list" '{"text":"Jeg tar skjerfet."}' >/dev/null

echo "Seeded. Log in as Bob and open /list/$alice_list"
