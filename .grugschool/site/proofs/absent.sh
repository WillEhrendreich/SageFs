#!/bin/sh
# A negative claim as a proof: absent.sh 'REGEX' PATH...
# Searches the given paths for the pattern. It prints "absent" only when the search ran cleanly and nothing matched.
# A match prints the matching lines and "present". A search that could not run (a path that is not there, a bad
# pattern) prints "error", so a typo can never read as a verified absence.
pattern="$1"
shift
output=$(grep -rIn -E -- "$pattern" "$@" 2>&1)
status=$?
if [ "$status" -eq 0 ]; then
  echo "$output"
  echo "present"
  exit 1
elif [ "$status" -eq 1 ]; then
  echo "absent"
else
  echo "$output"
  echo "error"
  exit 2
fi
