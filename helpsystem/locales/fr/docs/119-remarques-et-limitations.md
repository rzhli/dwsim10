# Remarques et limitations

- La vapeur est toujours un gaz parfait, quel que soit le réglage de vapeur du paquet.

- Si une alimentation sans $\ce{SO3}$ est plus forte que l’azéotrope et bout au-dessus d’environ 250 °C, sa vapeur est plus riche en $\ce{SO3}$ qu’en $\ce{H2SO4}$ lui-même. Le flash ne peut pas écrire cette vapeur avec seulement de l’eau et du $\ce{H2SO4}$, de sorte que les unités $\ce{SO3}$ de la vapeur sont en défaut.

- Les gaz dissous ($\ce{SO2}$, $\ce{O2}$, $\ce{N2}$) suivent la loi de Henry dans l’eau, sans rien de spécifique à l’acide fort.

- Le lit de conversion modélise l’équilibre avec un écart ; il n’intègre pas de loi de vitesse le long du catalyseur.

- Les bases de données de DWSIM n’ont pas de données utilisables pour le soufre élémentaire. Le cas donne au soufre qu’il intègre les données de $\ce{S8}$, de sorte que le brûleur dégage la chaleur que donne JANAF.

- L’enregistrement de la base de données de l’acide sulfurique porte une enthalpie de formation de gaz parfait de $-$<!-- -->801.14 kJ/mol, alors que JANAF donne $-$<!-- -->735.13 pour du gaz $\ce{H2SO4}$. Le paquet rapporte ses enthalpies à JANAF, de sorte qu’un réacteur DWSIM qui forme du $\ce{H2SO4}$ avec ce paquet obtient une chaleur de réaction qui s’écarte de 66 kJ/mol ; utilisez plutôt la Tour d’absorption d’acide fort pour l’absorption.

