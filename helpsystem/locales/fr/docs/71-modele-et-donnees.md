# Modèle et données

Le modèle est COSMO-SAC \[1\] avec la paramétrisation GMHB1808 du Laboratoire virtuel de prédiction de propriétés de l’UFRGS (LVPP) \[2\]. La surface de chaque molécule est divisée en segments. Deux segments en contact ont une énergie qui croît avec l’écart entre leurs densités de charge $\sigma_{m}$ et $\sigma_{n}$,



\[
\Delta W_{mn}=\frac{f_{pol}\,\alpha}{2}\left(\sigma_{m}+\sigma_{n}\right)^{2}+c_{HB}\,\max\left(0,\sigma_{acc}-\sigma_{HB}\right)\min\left(0,\sigma_{don}+\sigma_{HB}\right)
\]


où le second terme est ajouté lorsqu’un segment appartient à un donneur de liaison hydrogène et l’autre à un accepteur. Les donneurs sont les atomes d’hydrogène liés à l’oxygène, avec une classe pour l’eau et une autre pour les autres composés. Les accepteurs sont les atomes d’oxygène, d’azote et de fluor, en quatre classes : l’eau, les atomes liés à l’hydrogène, les atomes liés à un seul atome (comme dans les cétones et les nitriles) et les atomes liés à deux atomes ou plus (comme dans les éthers, les esters et les amines tertiaires). Chaque couple de classes a sa propre constante $c_{HB}$. Le coefficient d’activité d’un composé est la somme, sur ses segments, de la différence entre les coefficients d’activité des segments dans le mélange et dans le composé pur, plus un terme de Flory-Huggins construit sur les volumes moléculaires.

Les profils sigma sont ceux de la base de profils sigma du LVPP, version 20.06, calculés avec GAMESS au niveau HF/TZVP \[2\]. La base de données est distribuée sous licence MIT et contient 1,755 molécules, parmi lesquelles les solvants courants, l’eau, les gaz légers, l’ibuprofène et le paracétamol.

La phase vapeur, les enthalpies et les autres propriétés sont calculées comme dans les autres paquets de coefficients d’activité. L’enthalpie d’excès provient de la dérivée en température des coefficients d’activité.

