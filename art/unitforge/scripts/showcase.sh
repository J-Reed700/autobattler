#!/bin/zsh
# showcase.sh <name>: renders the four showcase units and the acolyte into renders/<name>/ (tier ladder, lineup, face crops).
F="$(dirname "$0")/forge.sh"; N="$1"
SK=u:skeleton:Sword_Idle:0.3; WZ=u:eclipse_pyromancer:Spell_Simple_Idle_Loop:0.3; GB=u:goblin:Sword_Idle:0.3; HD=u:rift_hound:Idle:0.2:-28
$F $N/ladder.png 150 2 ladder $SK $WZ $GB $HD >/dev/null
$F $N/lineup.png 180 2 mesh 4 $SK $WZ $GB $HD >/dev/null
$F $N/faces_hum.png 150 2 faces -36 $SK u:skeleton@elite:Sword_Idle:0.3 u:skeleton@champion:Sword_Idle:0.3 $WZ u:eclipse_pyromancer@elite:Spell_Simple_Idle_Loop:0.3 u:eclipse_pyromancer@champion:Spell_Simple_Idle_Loop:0.3 >/dev/null
$F $N/faces_gob.png 150 2 faces -48 $GB u:goblin@elite:Sword_Idle:0.3 u:goblin@champion:Sword_Idle:0.3 >/dev/null
$F $N/faces_hound.png 150 2 faces -48 $HD u:rift_hound@elite:Idle:0.2:-28 u:rift_hound@champion:Idle:0.2:-28 >/dev/null
$F $N/acolyte.png 150 2 ladder u:acolyte:Spell_Simple_Idle_Loop:0.3 >/dev/null
$F $N/acolyte_faces.png 150 2 faces -36 u:acolyte:Spell_Simple_Idle_Loop:0.3 u:acolyte@elite:Spell_Simple_Idle_Loop:0.3 u:acolyte@champion:Spell_Simple_Idle_Loop:0.3 >/dev/null
ls "$(dirname "$0")/../renders/$N"
