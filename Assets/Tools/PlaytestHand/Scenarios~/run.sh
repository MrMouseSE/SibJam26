#!/bin/bash
# Runs one PlaytestHand scenario in the open Editor (Git Bash): run.sh <scenario.cs> <seconds> [recompile] [keep] [continue]
#   recompile — recompile scripts first; keep — leave the save for the next scenario (5a);
#   continue — start from the save the previous scenario kept (5b).
D="$(cd "$(dirname "$0")" && pwd)"
export UNITY_PROJECT_PATH="$(cd "$D/../../../.." && pwd)"
cd "$UNITY_PROJECT_PATH" || exit 1
FLAGS=" ${*:3} "
eval_cs() { unity command script eval --caller plugin --skill unity-cli "$@" --result-only 2>&1 | tail -1; }
unity command editor.playmode stop --caller plugin --skill unity-cli >/dev/null 2>&1; sleep 3
unity status --until-ready --project-path "$UNITY_PROJECT_PATH" --format json >/dev/null 2>&1
if [[ "$FLAGS" != *" continue "* ]]; then
  g=$(eval_cs --file "$D/guard.cs"); echo "$g"
  [[ "$g" == *REFUSED* ]] && exit 1
fi
if [[ "$FLAGS" == *" recompile "* ]]; then
  unity recompile --timeout 400 --format json >/dev/null 2>&1
  unity status --until-ready --project-path "$UNITY_PROJECT_PATH" --format json >/dev/null 2>&1
fi
unity command editor.playmode start --caller plugin --skill unity-cli >/dev/null 2>&1
for i in $(seq 1 30); do sleep 2
  r=$(eval_cs 'return UnityEditor.EditorApplication.isPlaying && UnityEngine.Object.FindAnyObjectByType<GameStartupScripts.LoadGameComponent>() != null;')
  [ "$r" = "true" ] && break; done
eval_cs --file "$1"
for i in $(seq 1 $(( $2 / 5 ))); do sleep 5; [ "$(eval_cs 'return PlaytestHand.Hand.Running;')" = "false" ] && break; done
unity command script eval --caller plugin --skill unity-cli 'return PlaytestHand.Hand.Report();' --result-only 2>&1 |
  PYTHONIOENCODING=utf-8 python -c "import sys,json; t=sys.stdin.read(); print(json.loads(t) if t.strip().startswith('\"') else t)"
unity command editor.playmode stop --caller plugin --skill unity-cli >/dev/null 2>&1
[[ "$FLAGS" != *" keep "* ]] && { sleep 3; eval_cs --file "$D/cleanup.cs"; }
