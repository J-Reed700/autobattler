# Reference renders

The regression baseline for the showcase units. `scripts/showcase.sh <name>` and `scripts/board.sh <name>` write files
with the same names into `renders/<name>/` (the board as `board/f_000.png`); compare them with `cmp`. A change that
should not touch the showcase units must come out byte-identical.

- Baseline: 30 November, after the grip fix. `Hands.Curl` bends the fingers from the rig's rest pose (it used to stack on
  the sword idle's own grip and crumple the hand) and wraps the thumb; hafts are thin enough to sit inside the wrapped
  fingers; the goblin's hands scale as a whole with `Hands.Of`; the wizard has bare skin hands (`UnitBuild.Paint`).
  Then the goblin's final touches: thicker fingers (`Hands.Digits`) so no haft shows between them; the champion's off
  arm mirrors his axe arm (`Posing.Mirror`), so both axes are raised and clear his pauldrons; and the axe hafts are
  light wood (the `Wood` slot) so they no longer fuse with the leather bracers. Only goblin cells changed.
- `pre-grip/` holds the earlier approved round (open hands on the axe and staff), kept for comparison only.
