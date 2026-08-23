#!/bin/bash
set -e
cd "$(dirname "$0")"
REPO=../YamlDotNet
BUILDFLAGS="-p:EnforceCodeStyleInBuild=false -p:TreatWarningsAsErrors=false -p:WarningsAsErrors=false -p:AnalysisLevel=none"

run_version() {
    local label=$1 ref=$2
    git -C $REPO checkout -q $ref
    echo "=== $label ($ref) ==="
    dotnet build -c Release $BUILDFLAGS > /dev/null
    for tfm in $TFMS; do
        echo "--- $label / $tfm ---"
        local art="results/$label/$tfm"
        mkdir -p "$art"
        if [ "$tfm" = "net472" ]; then
            (cd bin/Release/net472 && ./YamlDotNet.Bench.exe "../../../$art")
        else
            dotnet bin/Release/$tfm/YamlDotNet.Bench.dll "$art"
        fi
    done
}

TFMS="${TFMS:-net472 net8.0 net10.0 net11.0}"
run_version base master
run_version opt perf/scanner-hot-path
echo ALL_RUNS_COMPLETE
