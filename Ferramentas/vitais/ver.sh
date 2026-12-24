#!/bin/bash
# ver.sh chefe.blend saida.png vista...: fotografa as vistas ao mesmo tempo e cola lado a lado
A=$(cd "$(dirname "$0")"; pwd); b=$1; o=$2; shift 2; D=$(mktemp -d); f=()
for v in "$@"; do python3 "$A/foto_chefe.py" "$b" "$D/$v.png" "$v" >/dev/null 2>&1 & f+=("$D/$v.png"); done; wait
python3 "$A/cola.py" "$o" "${f[@]}"; rm -r "$D"
