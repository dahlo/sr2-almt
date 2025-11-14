#!/bin/bash
# Check if JSON files have proper UTF-8 encoding and contain å

echo "Checking JSON files for encoding and Swedish characters..."
echo ""

for file in LangFiles/sv/*.json; do
    if [ -f "$file" ]; then
        echo "File: $(basename $file)"
        
        # Check encoding
        encoding=$(file -b --mime-encoding "$file")
        echo "  Encoding: $encoding"
        
        # Check for Swedish characters
        has_a=$(grep -o "å" "$file" | wc -l)
        has_a_upper=$(grep -o "Å" "$file" | wc -l)
        has_ae=$(grep -o "ä" "$file" | wc -l)
        has_o=$(grep -o "ö" "$file" | wc -l)
        
        echo "  Contains: å($has_a) Å($has_a_upper) ä($has_ae) ö($has_o)"
        
        # Warning if not UTF-8
        if [ "$encoding" != "utf-8" ] && [ "$encoding" != "us-ascii" ]; then
            echo "  ⚠️  WARNING: Not UTF-8 encoded!"
        fi
        echo ""
    fi
done

echo "If encoding is not utf-8, convert with:"
echo "  iconv -f ISO-8859-1 -t UTF-8 file.json -o file.json"
