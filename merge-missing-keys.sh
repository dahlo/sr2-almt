#!/bin/bash
# Merge missing keys from English to Swedish JSON files

if [ -z "$1" ] || [ -z "$2" ]; then
    echo "Usage: ./merge-missing-keys.sh /path/to/english/jsons /path/to/swedish/jsons"
    echo ""
    echo "Example:"
    echo "  ./merge-missing-keys.sh ../../translation_script/en ../../translation_script/sv"
    echo ""
    echo "This will add missing keys from English files to Swedish files"
    echo "The missing entries will use English text as placeholder"
    exit 1
fi

EN_DIR="$1"
SV_DIR="$2"

echo "Merging missing keys from $EN_DIR to $SV_DIR"
echo ""

# Requires Python
if ! command -v python3 &> /dev/null; then
    echo "Error: python3 not found"
    exit 1
fi

# Create Python script to merge JSON
python3 - "$EN_DIR" "$SV_DIR" << 'PYTHON_SCRIPT'
import json
import sys
import os

en_dir = sys.argv[1]
sv_dir = sys.argv[2]

total_missing = 0

for filename in sorted(os.listdir(en_dir)):
    if not filename.endswith('.json'):
        continue
    
    en_file = os.path.join(en_dir, filename)
    sv_file = os.path.join(sv_dir, filename)
    
    if not os.path.exists(sv_file):
        print(f"Warning: {filename} not found in Swedish directory")
        continue
    
    # Load both files
    with open(en_file, 'r', encoding='utf-8') as f:
        en_data = json.load(f)
    
    with open(sv_file, 'r', encoding='utf-8') as f:
        sv_data = json.load(f)
    
    # Find missing keys
    missing_keys = set(en_data.keys()) - set(sv_data.keys())
    
    if missing_keys:
        print(f"{filename}: Adding {len(missing_keys)} missing keys")
        total_missing += len(missing_keys)
        for key in sorted(missing_keys):
            sv_data[key] = en_data[key]  # Use English as placeholder
        
        # Write back
        with open(sv_file, 'w', encoding='utf-8') as f:
            json.dump(sv_data, f, indent=2, ensure_ascii=False)
    else:
        print(f"{filename}: All keys present ✓")

print(f"\nDone! Added {total_missing} missing keys with English text as placeholder.")
print("You can translate them later.")
PYTHON_SCRIPT

echo ""
echo "Merge complete!"
echo "Copy the updated files from $SV_DIR to LangFiles/sv/"
