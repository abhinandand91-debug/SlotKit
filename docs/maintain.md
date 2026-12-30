# For makers of SlotKit

You do not need this to build a game.

## The most important rule

Unity (C#) and Cocos (TypeScript) have the same rules, written twice. `shared/test-spins` holds 4,500 recorded spins and a list of broken machine files. Both engines must give exactly these results. When you change a rule, change it in both.

## Run the tests

Cocos rules, menu tools and shared files:

```bash
cd cocos && npm test
```

Unity: **Window > General > Test Runner**, then run EditMode and PlayMode.

Cocos in a browser: see the first lines of `cocos/tests/browser/playTest.js`.

## After a change

| I changed | Do this |
| --- | --- |
| a file in `shared/` | Run `tools/sync-shared.sh` |
| a rule, on purpose | Record the test spins again: `dotnet run -c Release --project tools/MachineTool -- record <machine file> <test-spins file>`, then run `tools/sync-shared.sh` |
| how machines are built in Unity | **Tools > SlotKit > For Maintainers > Make Prefabs and Demo Scenes** |
| Cocos scripts, content or how machines are built | `cd cocos && node tools/make-content.mjs` |
| the art | Edit `tools/art/make_art.py` and run `tools/art/make-art.sh` (macOS only) |
