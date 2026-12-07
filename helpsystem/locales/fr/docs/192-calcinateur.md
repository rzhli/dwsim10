# Calcinateur

Le Calcinateur (*Calciner*) est le précalcinateur avec son cyclone. La farine issue du préchauffeur se calcine dans le gaz du four et l’air tertiaire, là où brûle le combustible du calcinateur.

**Spécification :** l’utilisateur fixe le degré de calcination de la farine chaude, la part de son calcium qui n’est plus du carbonate (94 % par défaut). Le bloc calcine ce que la farine et les poussières contiennent encore jusqu’à ce degré. Une part du carbonate entrant le dépasserait, parce que la poussière qui remonte du cyclone du calcinateur ramène de la chaux dans la farine. Les autres carbonates et la kaolinite se décomposent, et une part fixée de la silice libre peut former de la bélite.

**Bilan thermique :** dans le mode par défaut, le bloc écrit le débit de combustible qui maintient la température de sortie (le bilan thermique est linéaire en fonction du débit de combustible à réactions fixées) ; dans l’autre mode, il prend le débit de combustible et détermine la température. Si l’air sortant du combustible manque d’oxygène de moins de la moitié de ce dont il a besoin, le bloc écrit quand même ses sorties, avertit sur le schéma de procédé et indique le déficit, de sorte qu’un recyclage puisse traverser un état déficitaire ; un déficit plus important l’arrête.

