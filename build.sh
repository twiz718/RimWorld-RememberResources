#!/usr/bin/env bash
# Builds the mod into 1.7/Assemblies.
set -euo pipefail
cd "$(dirname "$0")"
dotnet build Source/RememberResources.csproj -c Release
