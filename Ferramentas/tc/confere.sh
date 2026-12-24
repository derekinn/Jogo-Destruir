#!/bin/bash
# Confere os scripts do jogo contra as classes de verdade do Unity 6.7. A primeira vez baixa o codigo de referencia.
# Esse codigo e so para consulta (licenca da Unity): fica em ref/, fora do repositorio, e nada dele vai para o jogo.
set -e
cd "$(dirname "$0")"; R=ref; U=https://github.com/Unity-Technologies; mkdir -p $R bin
[ -d $R/cs ]    || git clone -q --depth 1 -b 6000.7 $U/UnityCsReference $R/cs
[ -d $R/ugui ]  || git clone -q --depth 1 -b 6000.7 $U/uGUI $R/ugui
[ -d $R/gfx ]   || { git clone -q --depth 1 -b 6000.7/staging --filter=blob:none --sparse $U/Graphics $R/gfx; git -C $R/gfx sparse-checkout set Packages/com.unity.render-pipelines.core/Editor Packages/com.unity.render-pipelines.core/Runtime Packages/com.unity.render-pipelines.universal/Editor Packages/com.unity.render-pipelines.universal/Runtime ; }
[ -d $R/input ] || { git clone -q --depth 1 -b 1.20.2 --filter=blob:none --sparse $U/InputSystem $R/input; git -C $R/input sparse-checkout set Packages/com.unity.inputsystem/InputSystem; }
D=$(dirname "$(readlink -f "$(command -v dotnet)")"); C=$(ls -d $D/sdk/8*/Roslyn/bincore)
if [ Checker.cs -nt bin/checker.dll ]; then
  dotnet $C/csc.dll -nologo -nowarn:CS8632 -t:exe -out:bin/checker.dll $(ls $D/packs/Microsoft.NETCore.App.Ref/*/ref/net8.0/*.dll | sed 's/^/-r:/') -r:$C/Microsoft.CodeAnalysis.dll -r:$C/Microsoft.CodeAnalysis.CSharp.dll Checker.cs
  cp $C/Microsoft.CodeAnalysis*.dll bin/; cp checker.runtimeconfig.json bin/
fi
dotnet bin/checker.dll "${1:-../../Assets/Jogo}" $R
