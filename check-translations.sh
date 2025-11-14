#!/bin/bash
# Check for common English words that should be translated

echo "Checking for untranslated English in Swedish JSON files..."
echo ""

check_word() {
    word=$1
    echo "Searching for English word '$word':"
    grep -i "\"[^\"]*\b$word\b[^\"]*\"" LangFiles/sv/*.json | head -5
    echo ""
}

check_word "Save"
check_word "Load"
check_word "Continue"
check_word "New Game"
check_word "Options"
check_word "Tutorial"
check_word "Instructions"

echo "If you see English words above, those entries are not translated!"
