#!/usr/bin/env bash
# Usage : ./get-input.sh 3   -> télécharge Day3/input.txt
jour=$1
mkdir -p "Day$jour"
[ -f "Day$jour/input.txt" ] && { echo "Déjà téléchargé"; exit 0; }
curl -sf --cookie "session=$AOC_SESSION" \
  -A "github.com/<ton-compte>/adventofcode-2026" \
  "https://adventofcode.com/2026/day/$jour/input" -o "Day$jour/input.txt" \
  && echo "OK : Day$jour/input.txt"