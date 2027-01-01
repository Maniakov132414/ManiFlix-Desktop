"""Build a matching NSIS removal manifest for the self-contained Windows runtime."""
from pathlib import Path

root = Path(__file__).resolve().parent / 'target' / 'release'
base = root / 'Native'
if not (base / 'ManiFlix.dll').is_file():
    raise SystemExit('Publish the native project into target/release/Native first')
items = sorted(base.rglob('*'), key=lambda item: (-len(item.parts), item.name))
with (root / 'remove-native.nsh').open('w', encoding='utf-8-sig') as out:
    for item in items + [base]:
        if item.name == "ManiFlix.exe" or item.suffix == ".pdb": continue
        path = str(item.relative_to(root)).replace('$', '$$')
        verb = 'RMDir' if item.is_dir() else 'Delete'
        print(f'{verb} "$INSTDIR\\{path}"', file=out)
