#!/bin/bash
# roda.sh: todos os testes, em partes ao mesmo tempo, cada uma na sua pasta.  roda.sh chefe: so o chefe
T=$(cd "$(dirname "$0")"; pwd)/bin/teste.dll; D=${TMPDIR:-/tmp}/roda.$$; mkdir -p $D; r(){ mkdir -p $D/$1; (cd $D/$1; shift; timeout 170 dotnet $T "$@" >../saida.$N 2>&1); }
i=0; for p in 0 1 2 extra passeio; do N=chefe_$p r c$p chefe $p & done
[ "$1" = chefe ] || { N=geral r geral semchefe & }
wait; for f in $D/saida.*; do echo "### $(basename $f)"; if [ -n "$V" ]; then sed -n '/cena exportada\|nenhuma referencia/,$p' $f; else grep -E "FALHA|CERTO|rror|xception|passeio|LOGERROR" $f || tail -5 $f; fi; done; rm -rf $D
