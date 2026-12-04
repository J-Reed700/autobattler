#!/bin/zsh
# Renders the static board still in token view: $1 = run name; writes renders/$1/board/f_000.png. The left army is mirrored to face right.
"$(dirname "$0")/forge.sh" $1/board 640 2 scene 360 1 0.028 \
 "-0.9,0.5,-26.565,1,0,1,1=u:skeleton@elite:Sword_Idle:0.3" "-1.9,-2.7,-26.565,1,0,1,1=u:skeleton:Sword_Idle:0.3" "-2.7,3.6,-26.565,1,0,1,1=u:skeleton@champion:Sword_Idle:0.3" \
 "-4.0,0.0,-26.565,1,0,1,1=u:eclipse_pyromancer@champion:Spell_Simple_Idle_Loop:0.3" "-5.3,-2.8,-26.565,1,0,1,1=u:eclipse_pyromancer@elite:Spell_Simple_Idle_Loop:0.3" "-5.5,2.8,-26.565,1,0,1,1=u:eclipse_pyromancer:Spell_Simple_Idle_Loop:0.3" \
 "1.9,0.8,-26.565,1=u:rift_hound@champion:Idle:0.2:-28" "3.4,-2.7,-26.565,1=u:rift_hound@elite:Idle:0.2:-28" "3.2,3.3,-26.565,1=u:rift_hound:Idle:0.2:-28" \
 "5.2,0.4,-26.565,1=u:goblin@champion:Sword_Idle:0.3" "6.5,-2.9,-26.565,1=u:goblin@elite:Sword_Idle:0.3" "6.1,3.2,-26.565,1=u:goblin:Sword_Idle:0.3" 2>&1 | tail -2
