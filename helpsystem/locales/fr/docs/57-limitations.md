# Limitations

- Les équations d’état sont de type cubique. L’outil n’a pas de modèles d’association ou d’asphaltènes.

- L’équilibre est calculé entre deux phases fluides. L’eau, un deuxième liquide et les solides (cire, asphaltènes, hydrates) sont en dehors des calculs.

- La pression minimale de miscibilité suppose deux phases fluides à chaque contact. Le dioxyde de carbone avec des huiles lourdes à basse température peut former un deuxième liquide, et le résultat n’est alors pas fiable ; une courbe irrégulière de la plus courte ligne de conjugaison en fonction de la pression en est le signe.

- Le fluide envoyé au schéma de procédé ne porte pas le modèle de viscosité de l’étude : le schéma de procédé utilise les méthodes de viscosité de son paquet de propriétés.

- L’exportation compositionnelle suit les mots-clés des simulateurs de type Eclipse ; les autres formats ne sont pas écrits.

