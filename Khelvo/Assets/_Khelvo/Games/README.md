# Games

Each mini game gets its own folder and its own assembly here, for example
`Games/NumberMerge/` with `Khelvo.Games.NumberMerge.asmdef`.

- A game may reference only `Khelvo.Core`.
- A game must never reference `Khelvo.App` or another game.
- Adding a game must never require changing another game.

Games so far: Number Merge, Hand Cricket, Sky Stack (in `TowerStack/`), Dots and Boxes.

See "How to add a new game" in the main `CLAUDE.md`.
