#!/bin/bash
# Rename Polish translation files by removing the MoreLanguagesMod.LangFiles.pl. prefix

if [ -z "$1" ]; then
    echo "Usage: ./rename-polish-files.sh /path/to/polish/files"
    echo ""
    echo "This will rename:"
    echo "  MoreLanguagesMod.LangFiles.pl.Actor.json -> Actor.json"
    echo "  MoreLanguagesMod.LangFiles.pl.UI.json -> UI.json"
    echo "  etc."
    exit 1
fi

DIR="$1"

echo "Renaming files in: $DIR"
echo ""

for file in "$DIR"/MoreLanguagesMod.LangFiles.pl.*.json; do
    if [ -f "$file" ]; then
        # Extract just the filename after the prefix
        basename=$(basename "$file")
        newname=$(echo "$basename" | sed 's/MoreLanguagesMod\.LangFiles\.pl\.//')
        
        echo "Renaming: $basename -> $newname"
        mv "$file" "$DIR/$newname"
    fi
done

echo ""
echo "Done! Files renamed."
