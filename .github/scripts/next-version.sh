#!/usr/bin/env bash
# Prints the next semantic version, from the commit messages since the last v* tag.
#   "feat!:" / "fix!:" / "BREAKING CHANGE" -> major, "feat:" -> minor, anything else -> patch
set -euo pipefail

last="$(git tag --list 'v[0-9]*' --sort=-v:refname | head -n 1)"
if [ -z "$last" ]; then
    echo "1.0.0"
    exit 0
fi

IFS=. read -r major minor patch <<< "${last#v}"
log="$(git log "$last"..HEAD --format=%B)"

if grep -qE '^[a-z]+(\([^)]*\))?!:|^BREAKING CHANGE' <<< "$log"; then
    echo "$((major + 1)).0.0"
elif grep -qE '^feat(\([^)]*\))?:' <<< "$log"; then
    echo "$major.$((minor + 1)).0"
else
    echo "$major.$minor.$((patch + 1))"
fi
