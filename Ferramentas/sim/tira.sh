#!/bin/bash
# tira.sh cena.json saida.png [parametros extras na url]
cd "$(dirname "$0")"; [ -f "../fake/$1" ] || { echo "nao achei a cena fake/$1"; exit 1; }
Q="?cena=$1&w=1920$3" timeout 170 node foto.js "$2" "maos(['Punho_direito','Punho_esquerdo']);const c=cena.camera;const q=new T.Quaternion(...c.q);const f=new T.Vector3(0,0,1).applyQuaternion(q);olha(c.p,Math.atan2(f.x,f.z)*180/Math.PI,-Math.asin(f.y)*180/Math.PI)" 2>&1 | grep -v '^$' | head -8
