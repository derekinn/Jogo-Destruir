#!/bin/bash
# roda.sh: todos os testes, em partes ao mesmo tempo (uma por nucleo), cada uma na sua pasta.  roda.sh chefe, chegada, defesa, luta, arremesso, pistola, cenario, raiva ou provas: so essa parte
T=$(cd "$(dirname "$0")"; pwd)/bin/teste.dll; D=${TMPDIR:-/tmp}/roda.$$; mkdir -p $D; NUCLEOS=$(nproc)
r(){ while [ $(jobs -rp | wc -l) -ge $NUCLEOS ]; do wait -n; done; ( mkdir -p $D/$1; cd $D/$1; timeout 170 dotnet $T "${@:2}" >../saida.$1 2>&1 ) & }
quer(){ [ -z "$Q" ] || [ "$Q" = "$1" ]; }; Q=$1
[ -n "$Q" ] || r geral semchefe
quer defesa && for p in regras 0 1 2 fim; do r defesa_$p defesa $p; done
quer chefe && for p in 0 1 2 extra passeio; do r chefe_$p chefe $p; done
quer chegada && for p in 0 1 2 extra; do r chegada_$p chegada $p; done
quer luta && for p in 0 1 2 cantos40 cantos50 fuga desmaio tres; do r luta_$p luta $p; done
quer arremesso && for p in pega alvos chefe 0 1; do r arremesso_$p arremesso $p; done
quer pistola && for p in pega partes tiro chefe; do r pistola_$p pistola $p; done
quer cenario && for p in mira cabeca ar luminarias extintores chefe fumaca escuro partida; do r cenario_$p cenario $p; done
quer raiva && for p in encher portas sorteio0 sorteio1 sorteio2 sorteio3 chefe luta; do r raiva_$p raiva $p; done
quer provas && for p in pasta finais sorteio0 sorteio1 partida; do r provas_$p provas $p; done
wait; for f in $D/saida.*; do echo "### $(basename $f)"; if [ -n "$V" ]; then sed -n '/cena exportada\|nenhuma referencia/,$p' $f; else grep -E "FALHA|CERTO|CERTA|rror|xception|passeio|LOGERROR" $f || tail -5 $f; fi; done; rm -rf $D
