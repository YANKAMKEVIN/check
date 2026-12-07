#!/bin/bash
# Compile rapide des assemblies du jeu avec Roslyn, sans lancer Unity (8 Go de RAM : un seul éditeur à la fois).
# Réutilise les fichiers de réponse (.rsp) générés par Unity (références + defines) et remplace la liste des sources par
# l'état actuel du dossier de l'assembly (sans les sous-dossiers qui ont leur propre .asmdef). Les autres assemblies du
# projet sont prises dans Library/ScriptAssemblies (dernier import Unity).
# Il faut un dossier Library/ déjà importé par Unity.
# Usage : tools/csc-check.sh [Assembly...]     (défaut : Check.Game Check.Editor)
set -u
PROJ=$(cd "$(dirname "$0")/.." && pwd)
cd "$PROJ"
DOTNET=/Applications/Unity/Hub/Editor/6000.6.3f1/Unity.app/Contents/Resources/Scripting/DotNetSdk/dotnet
CSC=$(ls /Applications/Unity/Hub/Editor/6000.6.3f1/Unity.app/Contents/Resources/Scripting/DotNetSdk/sdk/*/Roslyn/bincore/csc.dll | head -1)
DAG=$(dirname "$(ls -t Library/Bee/artifacts/*E.dag/Check.Game.rsp | head -1)")
OUT=$(mktemp -d)
trap 'rm -rf "$OUT"' EXIT
ASMS=${*:-Check.Game Check.Editor}
for ASM in $ASMS; do
  RSP="$DAG/$ASM.rsp"
  [ -f "$RSP" ] || { echo "rsp introuvable : $RSP"; exit 2; }
  DEF=$(grep -l "\"name\": *\"$ASM\"" $(find Assets/Check -name '*.asmdef') | head -1)
  DIR=$(dirname "$DEF")
  # Sous-dossiers à exclure : ceux qui portent leur propre asmdef.
  EXCL=$(find "$DIR" -mindepth 2 -name '*.asmdef' -exec dirname {} \;)
  find "$DIR" -name '*.cs' | while read -r f; do
    skip=0; for e in $EXCL; do case "$f" in "$e"/*) skip=1;; esac; done
    [ $skip -eq 0 ] && echo "\"$f\""
  done > "$OUT/$ASM.src"
  {
    grep -v -e '^"Assets/' -e '^Assets/' -e '^-out:' -e '^-refout:' -e '^-analyzer:' -e '^/additionalfile:' -e '^/debug' "$RSP" \
      | sed -e "s#-r:\"Library/Bee/artifacts/[^/]*/\([^\"]*\)\.ref\.dll\"#-r:\"Library/ScriptAssemblies/\1.dll\"#"
    echo "-out:\"$OUT/$ASM.dll\""
    cat "$OUT/$ASM.src"
  } > "$OUT/$ASM.rsp"
  "$DOTNET" "$CSC" @"$OUT/$ASM.rsp" 2>&1 | grep -v "^$" | grep -v "warning CS"
  RC=${PIPESTATUS[0]}
  if [ $RC -eq 0 ]; then echo "OK : $ASM compile ($(wc -l < "$OUT/$ASM.src" | tr -d ' ') fichiers)"
  else echo "ÉCHEC : $ASM (code $RC)"; exit $RC; fi
done
