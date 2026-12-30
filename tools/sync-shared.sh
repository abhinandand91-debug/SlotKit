#!/bin/sh
# Copies the shared machine files, art and sounds into the Unity package and the Cocos project.
# Change the files in shared/ and run this, so both engines always have the same ones.
set -e
cd "$(dirname "$0")/.."
UNITY=unity/Packages/com.abhinandan.slotkit
COCOS=cocos/assets/slotkit
mkdir -p "$UNITY/Content/Machines" "$UNITY/Content/Art" "$UNITY/Content/Sounds" "$UNITY/Tests/Data"
mkdir -p "$COCOS/content/machines" "$COCOS/content/art" "$COCOS/content/sounds"
cp shared/machines/*.json "$UNITY/Content/Machines/"
cp shared/machines/*.json "$COCOS/content/machines/"
cp -R shared/art/. "$UNITY/Content/Art/"
cp -R shared/art/. "$COCOS/content/art/"
cp shared/sounds/*.wav "$UNITY/Content/Sounds/"
cp shared/sounds/*.wav "$COCOS/content/sounds/"
cp shared/test-spins/*.json "$UNITY/Tests/Data/"
