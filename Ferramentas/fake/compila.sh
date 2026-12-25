#!/bin/bash
# Fake.dll (o "Unity") -> Jogo.dll (scripts, C# 9) -> JogoEditor.dll (montador, C# 9) -> teste
set -e
cd "$(dirname "$0")"; J=${JOGO:-../../Assets/Jogo}; mkdir -p bin
D=$(dirname "$(readlink -f "$(command -v dotnet)")"); CSC="dotnet $(ls -d $D/sdk/8*/Roslyn/bincore/csc.dll)"
R=$(ls $D/packs/Microsoft.NETCore.App.Ref/*/ref/net8.0/*.dll | sed 's/^/-r:/')
$CSC -nologo -nowarn:CS0660,CS0661,CS0649,CS0169,CS0414,CS0108,CS8632 -t:library -out:bin/Fake.dll $R Fake.cs Harness.cs
$CSC -nologo -nowarn:CS0649 -langversion:9 -t:library -out:bin/Jogo.dll $R -r:bin/Fake.dll $J/Scripts/*.cs
$CSC -nologo -langversion:9 -t:library -out:bin/JogoEditor.dll $R -r:bin/Fake.dll -r:bin/Jogo.dll $J/Editor/*.cs
$CSC -nologo -nowarn:CS0436 -t:exe -out:bin/teste.dll $R -r:bin/Fake.dll -r:bin/Jogo.dll -r:bin/JogoEditor.dll Teste.cs Defesa.cs Luta.cs Arremesso.cs Pistola.cs Raiva.cs Provas.cs Cenario.cs
cp ../tc/checker.runtimeconfig.json bin/teste.runtimeconfig.json
