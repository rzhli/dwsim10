# Moniteur de corrosion & d’entartrage

Le *Moniteur de corrosion & d’entartrage* (CSM) évalue les risques de corrosion et d’entartrage dans les conduites, les échangeurs de chaleur et les équipements métalliques à partir d’un courant de matière aqueux de DWSIM. C’est une extension d’opération unitaire : elle est rattachée à un segment de conduite, à un échangeur de chaleur ou à un échangeur à calandre et tubes avancé par **Outils** $\rightarrow$ **Gestionnaire d’extensions d’opérations unitaires**, et elle s’exécute chaque fois que l’opération unitaire hôte est calculée. Elle lit le courant d’entrée de l’hôte ainsi que ses profils calculés de température, de pression et de vitesse, et elle laisse chaque courant inchangé. Les résultats sont écrits comme propriétés supplémentaires de l’opération unitaire hôte (clés commençant par `CSA_`) et comme rapport Markdown dans `CSA_MarkdownReport`, qui s’ouvre dans la visionneuse de rapports Markdown.

Le calcul est organisé en quatre modules séquentiels : (1) spéciation ionique ; (2) vitesses de corrosion ; (3) indices d’entartrage ; (4) durée de vie résiduelle et dosage des inhibiteurs.

#### Spéciation ionique {#sec:csm:speciation}

La spéciation ionique détermine les concentrations et les activités des ions en solution à partir de la composition analytique (totale) du courant (concentrations totales de carbone, de sulfure, de sulfate et de cations métalliques) et des conditions de fonctionnement $T$ et $P$.

##### Force ionique {#force-ionique-2-.unnumbered}

La force ionique $I$ (mol kg$^{-1}$) est calculée par :


<a id="eq:ionic_strength"></a>

\[
I = \frac{1}{2}\sum_{i} m_i z_i^2\tag{1}
\]


où $m_i$ est la molalité de l’ion $i$ (mol kg$^{-1}$) et $z_i$ est son nombre de charge.

##### Coefficients d’activité {#coefficients-dactivité-2-.unnumbered}

Le modèle de Debye–Hückel étendu (EDHE) est utilisé avec des paramètres de taille ionique individuels $a_i$ :


<a id="eq:edhe"></a>

\[
\log_{10}\gamma_i
    = -\frac{A\,z_i^2\,\sqrt{I}}{1 + B\,a_i\,\sqrt{I}}\tag{2}
\]


Les paramètres de Debye–Hückel $A$ et $B$ varient avec la température selon les corrélations de :


<a id="eq:A_DH"></a><a id="eq:B_DH"></a>

\[
\begin{align}
  A(T) &= 1.131 + 1.335\times10^{-3}(T-298.15)
            + 1.164\times10^{-5}(T-298.15)^2
  \tag{3} \\
  B(T) &= 3.281 + 5.793\times10^{-3}(T-298.15)
  \tag{4}
\end{align}
\]


où $T$ est la température en kelvin. Pour des forces ioniques supérieures à 0.5 mol kg$^{-1}$, le modèle de Davies est utilisé à la place :


<a id="eq:davies"></a>

\[
\log_{10}\gamma_i
    = -A\,z_i^2
      \left(\frac{\sqrt{I}}{1+\sqrt{I}} - 0.3\,I\right)\tag{5}
\]


##### Constantes d’équilibre {#constantes-déquilibre-.unnumbered}

Toutes les constantes d’équilibre sont corrigées en fonction de la température. La constante d’ionisation de l’eau suit :


<a id="eq:Kw"></a>

\[
\ln K_w(T)
    = -\frac{4808.1}{T} - 7.077\ln T + 26.88\tag{6}
\]


Pour le système des carbonates, les première et deuxième constantes de dissociation de l’acide carbonique sont :


<a id="eq:Ka1"></a><a id="eq:Ka2"></a>

\[
\begin{align}
  \log_{10}K_{a1,\mathrm{CO_{2}}}(T)
    &\approx -6.35 + 5.0\times10^{-3}(T-298.15)
  \tag{7} \\
  \log_{10}K_{a2,\mathrm{CO_{2}}}(T)
    &\approx -10.33 - 1.4\times10^{-2}(T-298.15)
  \tag{8}
\end{align}
\]


et pour le système des sulfures :


<a id="eq:Ka1H2S"></a>

\[
\log_{10}K_{a1,\mathrm{H_{2}S}}(T)
    \approx -6.99 - 6.0\times10^{-3}(T-298.15)\tag{9}
\]


##### Procédure de résolution {#procédure-de-résolution-.unnumbered}

Le bilan des charges électriques de la solution est :


<a id="eq:charge_balance"></a>

\[
\sum_{\mathrm{cations}} z_i m_i
    = \sum_{\mathrm{anions}} |z_j| m_j\tag{10}
\]


Le pH est déterminé de façon itérative par la méthode de Newton–Raphson jusqu’à ce que $|\Delta\mathrm{pH}| < 10^{-8}$ et $|\Delta I| < 10^{-6}$, en recalculant les coefficients d’activité à chaque itération. L’activité de chaque espèce est alors :


<a id="eq:activity"></a>

\[
a_i = \gamma_i \, m_i\tag{11}
\]


Le Tableau [1](#tab:ion_params) donne les paramètres de taille ionique $a_i$ et les charges $z_i$ utilisés dans le modèle EDHE.



<a id="tab:ion_params"></a>



| Ion                | Formule         | $z_i$ | $a_i$ (Å) |
|:-------------------|:----------------|:-------:|:-----------:|
| Hydrogène          | H$^{+}$       |    1    |     9.0     |
| Hydroxyde          | OH$^{-}$      |   -1    |     3.5     |
| Calcium            | Ca$^{2+}$     |    2    |     6.0     |
| Magnésium          | Mg$^{2+}$     |    2    |     8.0     |
| Baryum             | Ba$^{2+}$     |    2    |     5.0     |
| Strontium          | Sr$^{2+}$     |    2    |     5.0     |
| Fer(II)            | Fe$^{2+}$     |    2    |     6.0     |
| Fer(III)           | Fe$^{3+}$     |    3    |     9.0     |
| Sodium             | Na$^{+}$      |    1    |     4.0     |
| Potassium          | K$^{+}$       |    1    |     3.0     |
| Chlorure           | Cl$^{-}$      |   -1    |     3.0     |
| Sulfate            | SO$_{4}^{2-}$ |   -2    |     4.0     |
| Hydrogénocarbonate | HCO$_{3}^{-}$ |   -1    |     4.0     |
| Carbonate          | CO$_{3}^{2-}$ |   -2    |     4.5     |
| Hydrogénosulfure   | HS$^{-}$      |   -1    |     3.5     |
| Sulfure            | S$^{2-}$      |   -2    |     5.0     |

Tableau 1: Paramètres ioniques du modèle de Debye–Hückel étendu .



#### Modèles de vitesse de corrosion {#sec:csm:corrosion}

Trois mécanismes de corrosion sont évalués indépendamment. La vitesse de corrosion totale est estimée de façon prudente comme la somme des contributions individuelles :


<a id="eq:CR_total"></a>

\[
\mathrm{CR}_{\mathrm{total}} = \mathrm{CR}_{\mathrm{CO_{2}}}
                               + \mathrm{CR}_{\mathrm{O_{2}}}
                               + \mathrm{CR}_{\mathrm{H_{2}S}}\tag{12}
\]


Le risque est classé selon les seuils de la NACE SP0775 (Tableau [2](#tab:corr_risk)).



<a id="tab:corr_risk"></a>



| Classification | $\mathrm{CR}_{\mathrm{total}}$ (mm/yr) |
|:---------------|:----------------------------------------:|
| Négligeable    |                $<0.025$                |
| Faible         |            $0.025$–$0.1$             |
| Modéré         |             $0.1$–$0.25$             |
| Élevé          |             $0.25$–$1.0$             |
| Sévère         |                 $>1.0$                 |

Tableau 2: Classification du risque de corrosion .



##### Corrosion par le CO$_{2}$ : modèle de de Waard & Milliams {#sec:csm:co2}

La vitesse de corrosion par le CO$_{2}$ est calculée avec le modèle de de Waard & Milliams , largement validé pour les systèmes de pétrole et de gaz :


<a id="eq:CR_CO2_base"></a>

\[
\log_{10}\mathrm{CR}_{\mathrm{base}}
    = 5.8 - \frac{1710}{T} + 0.67\,\log_{10}p_{\mathrm{CO_{2}}}\tag{13}
\]


où $T$ est la température en kelvin et $p_{\mathrm{CO_{2}}}$ est la pression partielle de CO$_{2}$ en bar. C’est l’équation qui sous-tend le nomogramme de de Waard–Milliams. Le résultat est en mm/an pour un acier au carbone nu dans la condition de référence ($\mathrm{pH} \approx 3.8$, sans film protecteur).

La vitesse corrigée est :


<a id="eq:CR_CO2"></a>

\[
\mathrm{CR}_{\mathrm{CO_{2}}}
    = \mathrm{CR}_{\mathrm{base}}\;
      f_{T}\; f_{\mathrm{pH}}\; f_{m}\; f_{\mathrm{mat}}\tag{14}
\]


**Facteur de température** $f_{T}$ : au-dessus d’environ 60 °C, une couche précipitée de FeCO$_{3}$ devient protectrice et réduit la vitesse de corrosion. Les valeurs reposent sur la NORSOK M-506 (Tableau [3](#tab:fT)).



<a id="tab:fT"></a>



| Température (°C) | $f_{T}$ |
|:----------------:|:---------:|
|     $<60$      |   1.00    |
|      60–80       |   0.80    |
|      80–100      |   0.60    |
|     100–120      |   0.30    |
|     $>120$     |   0.15    |

Tableau 3: Facteur de température $f_{T}$ pour la corrosion par le CO$_{2}$ .



**Facteur de pH** $f_{\mathrm{pH}}$ : correction par rapport au pH de référence d’une solution contenant uniquement du CO$_{2}$ (sans alcalinité ajoutée) :


<a id="eq:f_pH"></a>

\[
f_{\mathrm{pH}}
    = \min\!\left(10,\;
        10^{0.317\,(\mathrm{pH}_{\mathrm{ref}} - \mathrm{pH})}\right)\tag{15}
\]


La limite supérieure de 10 empêche le pH de réduire la vitesse de plus d’un ordre de grandeur par rapport à la référence.

**Facteur de transfert de matière** $f_{m}$ : la réaction à la surface de l’acier et le transport du CO$_{2}$ dissous vers la paroi agissent comme des résistances en série :


<a id="eq:resistances"></a><a id="eq:Vm"></a><a id="eq:fm"></a>

\[
\begin{align}
  \frac{1}{\mathrm{CR}} &= \frac{1}{V_{r}} + \frac{1}{V_{m}} \tag{16} \\
  V_{m} &= 2.45\,\frac{U^{0.8}}{d^{0.2}}\,p_{\mathrm{CO_{2}}} \tag{17} \\
  f_{m} &= \frac{V_{m}}{V_{r} + V_{m}} \tag{18}
\end{align}
\]


où $V_{r} = \mathrm{CR}_{\mathrm{base}}\,f_{\mathrm{pH}}$ est la vitesse limitée par la réaction (mm/an), $V_{m}$ est la vitesse limitée par le transfert de matière (mm/an), $U$ est la vitesse du liquide (m s$^{-1}$), $d$ est le diamètre interne (m) et $p_{\mathrm{CO_{2}}}$ est en bar. Le facteur tend vers 1 lorsque le transfert de matière est rapide ($V_{m} \gg V_{r}$) et diminue à mesure que l’écoulement ralentit. Lorsqu’aucune vitesse n’est disponible, le facteur vaut 1.

**Facteur de matériau** $f_{\mathrm{mat}}$ : les alliages résistant à la corrosion présentent des vitesses sensiblement plus faibles que l’acier au carbone (Tableau [4](#tab:fmat)).



<a id="tab:fmat"></a>



| Matériau                              | $f_{\mathrm{mat}}$ |
|:--------------------------------------|:--------------------:|
| Acier au carbone (API 5L X52/X65)     |        1.000         |
| Acier allié martensitique à 13% de Cr |        0.050         |
| Acier inoxydable duplex 2205          |        0.010         |
| Inconel 625                           |        0.001         |
| Titane grade 2                        |        0.000         |

Tableau 4: Facteur de matériau $f_{\mathrm{mat}}$ pour la corrosion par le CO$_{2}$.



##### Corrosion par l’O$_{2}$ dissous {#sec:csm:o2}

La corrosion par l’oxygène est contrôlée par le courant limite cathodique de réduction de l’O$_{2}$ :


<a id="eq:iL_O2"></a>

\[
i_{L} = 4F\,k_{m,\mathrm{O_{2}}}\,[\mathrm{O_{2}}]\tag{19}
\]


où $F = 96485$ C mol$^{-1}$, $k_{m,\mathrm{O_{2}}}$ est le coefficient de transfert de matière de l’O$_{2}$ (m s$^{-1}$) et $[\mathrm{O_{2}}]$ est la concentration molaire (mol L$^{-1}$). Conversion en vitesse de corrosion (facteur NACE RP0176 pour le fer, $n=2$) :


<a id="eq:CR_O2"></a>

\[
\mathrm{CR}_{\mathrm{O_{2}}}
    = i_{L}\,f_{T}\,f_{\mathrm{Cl}}\,f_{\mathrm{mat}}
      \times 1.16\times10^{-3}\tag{20}
\]


Le facteur de chlorure rend compte de la rupture du film passif :


<a id="eq:f_Cl"></a>

\[
f_{\mathrm{Cl}}
    = 1 + 0.5\,\log_{10}\!\left(1 + \frac{m_{\mathrm{Cl^{-}}}}{0.1}\right)\tag{21}
\]


##### Corrosion par l’H$_{2}$S et évaluation de la SSC {#sec:csm:h2s}

La vitesse uniforme de corrosion par l’H$_{2}$S suit :


<a id="eq:CR_H2S"></a>

\[
\mathrm{CR}_{\mathrm{H_{2}S}}
    = 0.1\,p_{\mathrm{H_{2}S}}^{0.36}\,
      \exp\!\left[-3200\!\left(\frac{1}{T}-\frac{1}{298.15}\right)\right]
      f_{v}\,f_{\mathrm{pH}}\,f_{\mathrm{mat}}\tag{22}
\]


où $p_{\mathrm{H_{2}S}}$ est en kPa et :


<a id="eq:fv_H2S"></a>

\[
f_{v} = 1 + 0.15\,v^{1.2}\tag{23}
\]


avec $v$ la vitesse du fluide en m s$^{-1}$.

**L’évaluation de la fissuration sous contrainte par les sulfures (SSC)** suit la NACE MR0175 / ISO 15156 . L’indice de sévérité est :


<a id="eq:SSC_IS"></a><a id="eq:pH_lim"></a>

\[
\begin{align}
  \mathrm{IS} &= \mathrm{pH}_{\mathrm{lim}} - \mathrm{pH}
  \tag{24} \\
  \mathrm{pH}_{\mathrm{lim}}
    &= 3.5 + 0.5\,\log_{10}\!\left(\frac{p_{\mathrm{H_{2}S}}}{100}\right)
  \tag{25}
\end{align}
\]


Le risque de SSC est signalé lorsque IS $>0$, $p_{\mathrm{H_{2}S}} \geq 0.3$ kPa, que la dureté dépasse 250 HB (22 HRC) ou que la contrainte de service dépasse 450 MPa, et que le matériau est sensible (acier au carbone ou à 13% de Cr).

#### Indices d’entartrage {#sec:csm:scaling}

L’indice de saturation général $\mathrm{SI}_{i}$ d’une espèce minérale $i$ est :


<a id="eq:SI"></a>

\[
\mathrm{SI}_{i} = \log_{10}\!\frac{Q_{i}}{K_{\mathrm{sp},i}(T)}\tag{26}
\]


où $Q_{i}$ est le produit ionique calculé à partir des activités ioniques et $K_{\mathrm{sp},i}(T)$ est le produit de solubilité. $\mathrm{SI} > 0$ indique une sursaturation (risque de précipitation) ; $\mathrm{SI} < 0$ indique une sous-saturation.

##### Produits de solubilité {#produits-de-solubilité-.unnumbered}

Les valeurs de $K_{\mathrm{sp}}$ dépendant de la température sont données dans le Tableau [5](#tab:Ksp).



<a id="tab:Ksp"></a>



| Minéral | Formule | $\log_{10}K_{\mathrm{sp}}(T)$ |
|:---|:---|:---|
| Calcite | CaCO$_{3}$ | $-171.91 - 0.0780\,T + 2839.3/T + 71.60\log_{10}T$ |
| Gypse | CaSO$_{4}{\cdot}2$H$_{2}$O | $-4.481 + 9.516\times10^{-3}T_{C} - 1.077\times10^{-4}T_{C}^{2}$ |
| Anhydrite | CaSO$_{4}$ | $-4.268 - 1.869\times10^{-3}T_{C} + 2.577\times10^{-7}T_{C}^{2}$ |
| Barytine | BaSO$_{4}$ | $-9.90 - 1.24\times10^{-2}T_{C} + 5.9\times10^{-5}T_{C}^{2}$ |
| Célestine | SrSO$_{4}$ | $-6.63 - 6.7\times10^{-3}T_{C}$ |
| Sidérite | FeCO$_{3}$ | $-10.89 + 3.0\times10^{-3}(T-298.15)$ |
| Mackinawite | FeS | $-3.60 - 8.0\times10^{-3}(T-298.15)$ |

Tableau 5: Corrélations de produit de solubilité pour les principales phases minérales.



$T$ en kelvin ; $T_{C} = T - 273.15$ en °C.

##### Indice de saturation de Langelier (LSI) {#indice-de-saturation-de-langelier-lsi-.unnumbered}

Le LSI quantifie la tendance à la précipitation du CaCO$_{3}$ :


<a id="eq:LSI"></a>

\[
\mathrm{LSI} = \mathrm{pH} - \mathrm{pH}_{s}\tag{27}
\]




<a id="eq:pHs"></a>

\[
\mathrm{pH}_{s}
    = \log_{10}\!\frac{K_{a2}}{K_{\mathrm{sp,calcite}}}
      - \log_{10}(a_{\mathrm{Ca^{2+}}})
      - \log_{10}(a_{\mathrm{HCO_{3}^{-}}})\tag{28}
\]


LSI $> 0$ : entartrant ; LSI $< 0$ : corrosif (sous-saturé).

##### Indice de stabilité de Ryznar (RSI) {#indice-de-stabilité-de-ryznar-rsi-.unnumbered}

Le RSI offre une meilleure corrélation avec le terrain que le LSI :


<a id="eq:RSI"></a>

\[
\mathrm{RSI} = 2\,\mathrm{pH}_{s} - \mathrm{pH}\tag{29}
\]


L’interprétation est donnée dans le Tableau [6](#tab:RSI).



<a id="tab:RSI"></a>



|   RSI    | Tendance                                |
|:--------:|:----------------------------------------|
| $<4.5$ | Entartrage sévère                       |
| 4.5–5.5  | Entartrage important                    |
| 5.5–6.5  | Entartrage modéré                       |
| 6.5–7.0  | Stable / légère tendance à l’entartrage |
| 7.0–8.0  | Stable / légèrement corrosif            |
| 8.0–9.0  | Corrosif                                |
| $>9.0$ | Très corrosif                           |

Tableau 6: Interprétation de l’indice de stabilité de Ryznar .



##### Indice de Stiff–Davis (SDI) {#indice-de-stiffdavis-sdi-.unnumbered}

Pour les solutions à force ionique élevée ($I > 0.5$ mol kg$^{-1}$, par exemple l’eau de mer et les saumures de production), le SDI corrige l’effet de la salinité sur la solubilité de la calcite :


<a id="eq:SDI"></a>

\[
\mathrm{SDI} = \mathrm{pH} - (p\mathrm{Ca} + p\mathrm{Alk} + K')\tag{30}
\]




<a id="eq:Kprime_SD"></a>

\[
K'(T,I)
    = \bigl[1.845 + 8.0\times10^{-3}\,T_{C}
            - 1.0\times10^{-4}\,T_{C}^{2}\bigr]
      - 0.45\,\sqrt{I} - 0.06\,I\tag{31}
\]


#### Durée de vie résiduelle {#sec:csm:rul}

L’analyse de la durée de vie résiduelle (RUL) suit l’API570 et l’API 579-1 / ASME FFS-1 .

##### Épaisseur de retrait {#épaisseur-de-retrait-.unnumbered}

L’épaisseur minimale requise selon l’ASME B31.3 §304.1.2 est :


<a id="eq:t_req"></a>

\[
t_{\mathrm{req}}
    = \frac{P\,D}{2(SE + PY)}\tag{32}
\]


où $P$ est la pression de calcul (MPa), $D$ le diamètre extérieur (mm), $S$ la contrainte admissible (MPa), $E$ l’efficacité du joint soudé, et $Y = 0.4$ pour l’acier au carbone/allié en dessous de 482 °C. L’épaisseur de retrait est $t_{\mathrm{ret}} = \max(t_{\min}, t_{\mathrm{req}})$.

##### Vitesse de corrosion de calcul {#vitesse-de-corrosion-de-calcul-.unnumbered}

La vitesse de calcul est la plus prudente des deux : celle du modèle mécaniste et celle issue de l’inspection :


<a id="eq:CR_design"></a>

\[
\mathrm{CR}_{\mathrm{design}}
    = \max(\mathrm{CR}_{\mathrm{model}},\;\mathrm{CR}_{\mathrm{measured}})\tag{33}
\]




<a id="eq:CR_measured"></a>

\[
\mathrm{CR}_{\mathrm{measured}}
    = \frac{t_{\mathrm{prev}} - t_{\mathrm{last}}}
           {\Delta t_{\mathrm{insp}}}\tag{34}
\]


##### Calcul de la RUL (API 570 Éq. 6.1) {#calcul-de-la-rul-api-570-éq.-6.1-.unnumbered}

L’épaisseur actuelle estimée est :


<a id="eq:t_current"></a>

\[
t_{\mathrm{current}}
    = t_{\mathrm{last}} - \mathrm{CR}_{\mathrm{design}}\,\Delta t\tag{35}
\]


et la durée de vie résiduelle :


<a id="eq:RUL"></a>

\[
\mathrm{RUL}
    = \frac{t_{\mathrm{current}} - t_{\mathrm{ret}}}
           {\mathrm{CR}_{\mathrm{design}}}\tag{36}
\]


La durée de vie projetée est plafonnée à 100 ans, car une vitesse de corrosion proche de zéro donnerait une valeur non bornée.

##### Base de composants dans l’exécution de l’extension {#base-de-composants-dans-lexécution-de-lextension-.unnumbered}

Lorsque le moniteur s’exécute comme extension, la durée de vie résiduelle est évaluée là où la vitesse de corrosion est la plus élevée : la section de conduite ayant la vitesse la plus élevée, ou le segment d’échangeur ayant la vitesse la plus élevée. La paroi est considérée comme neuve à son épaisseur nominale, parce que le schéma de procédé ne porte pas d’historique d’inspection, et la pression de calcul est la pression d’entrée de la conduite ou du côté procédé de l’échangeur. Pour une conduite, $t_{\min}$ est un minimum structurel selon la taille de la conduite (1.8 mm jusqu’au NPS 2, 2.0 mm pour le NPS 3, 2.3 mm pour le NPS 4, 2.8 mm pour les NPS 6 à 18 et 3.1 mm au-delà), limité à la moitié de la paroi nominale. Pour un tube d’échangeur, $t_{\min}$ vaut 60 % de la paroi nominale, ce qui correspond au critère usuel de bouchage de 40 % de perte de paroi. Lorsque l’échangeur n’a pas de géométrie à calandre et tubes, un tube de 19.05 mm $\times$ 2.11 mm est supposé.

##### MAWP et intervalle d’inspection {#mawp-et-intervalle-dinspection-.unnumbered}

La pression maximale admissible de service à l’épaisseur actuelle (ASME B31.3) est :


<a id="eq:MAWP"></a>

\[
\mathrm{MAWP}
    = \frac{2\,S\,E\,t_{\mathrm{current}}}{D - 2\,Y\,t_{\mathrm{current}}}\tag{37}
\]


Si $\mathrm{MAWP} < P_{\mathrm{design}}$, une alerte de déclassement est générée.

L’intervalle d’inspection est fixé au plus petit de deux termes : le maximum de la catégorie de risque et la moitié de la RUL :


<a id="eq:t_insp"></a>

\[
t_{\mathrm{insp}}
    = \min\!\bigl(t_{\mathrm{max,cat}},\;\tfrac{1}{2}\,\mathrm{RUL}\bigr)\tag{38}
\]




<a id="tab:insp_intervals"></a>



| Risque de corrosion | $t_{\mathrm{max,cat}}$ (années) |
|:--------------------|:---------------------------------:|
| Négligeable         |                15                 |
| Faible              |                10                 |
| Modéré              |                 5                 |
| Élevé               |                 2                 |
| Sévère              |                 1                 |

Tableau 7: Intervalles d’inspection maximaux par catégorie de risque .



#### Dosage des inhibiteurs chimiques {#sec:csm:inhibitors}

Dans l’exécution de l’extension, l’inhibiteur de corrosion est dimensionné au point où la vitesse de corrosion est la plus élevée et les inhibiteurs d’entartrage au point où le LSI est le plus élevé. Les volumes d’injection utilisent le débit volumique de liquide du courant d’entrée de l’hôte, avec les cibles par défaut du Tableau [9](#tab:params).

##### Inhibiteur de corrosion {#inhibiteur-de-corrosion-.unnumbered}

L’efficacité d’inhibition des amines filmantes et des phosphates suit le modèle d’adsorption de Langmuir :


<a id="eq:IE"></a>

\[
\eta = 100\,\bigl[1 - e^{-k_{\mathrm{ads}}\,C_{\mathrm{inh}}}\bigr]\tag{39}
\]




<a id="eq:kads"></a>

\[
k_{\mathrm{ads}}(T)
    = k_{\mathrm{ads}}^{0}\,
      \exp\!\left[-E_{a}\!\left(\frac{1}{T}-\frac{1}{298.15}\right)\right]\tag{40}
\]


Les paramètres par famille d’inhibiteurs sont listés dans le Tableau [8](#tab:inh_params).



<a id="tab:inh_params"></a>



| Type | Application | $k_{\mathrm{ads}}^{0}$ (L mg$^{-1}$) | $E_{a}$ (K) |
|:---|:--:|:--:|:--:|
| Imidazoline + amide | CO$_{2}$ | 0.060 | 1200 |
| Imidazoline quaternaire | CO$_{2}$/H$_{2}$S | 0.055 | 1500 |
| Sel de zinc + phosphate | O$_{2}$ | 0.040 | — |
| Phosphate de zinc filmogène | Général | 0.050 | — |

Tableau 8: Paramètres d’adsorption des principales familles d’inhibiteurs de corrosion .



La dose requise et le volume quotidien de produit sont :


<a id="eq:C_inh"></a>

\[
C_{\mathrm{inh}}
    = -\frac{1}{k_{\mathrm{ads}}}\,
       \ln(1 - \eta^{*}), \qquad
  \eta^{*} = 1 - \frac{\mathrm{CR}^{*}}{\mathrm{CR}_{\mathrm{total}}}\tag{41}
\]




<a id="eq:V_prod"></a>

\[
V_{\mathrm{prod}}
    = \frac{C_{\mathrm{inh}}\,Q}{1000\,\chi_{\mathrm{active}}}\tag{42}
\]


où $Q$ est le débit du fluide (m$^{3}$ jour$^{-1}$) et $\chi_{\mathrm{active}}$ est la fraction massique de principe actif dans le produit commercial.

##### Inhibiteurs d’entartrage : modèle de seuil {#inhibiteurs-dentartrage-modèle-de-seuil-.unnumbered}

L’inhibition de seuil repose sur des concentrations sous-stœchiométriques de phosphonate ou de polymère pour bloquer la croissance des cristaux . La dose de seuil pour le CaCO$_{3}$ est :


<a id="eq:Cth_CaCO3"></a>

\[
C_{\mathrm{th,CaCO_{3}}}
    = A\,
      \sqrt{\frac{c_{\mathrm{Ca^{2+}}}}{1000}
            \cdot
            \frac{c_{\mathrm{HCO_{3}^{-}}}}{1000}}\;
      (\mathrm{LSI})^{0.6}\;
      e^{0.02(T_{C} - 25)}\;
      (1 + 0.3\sqrt{I})\tag{43}
\]


où $c$ est en mg L$^{-1}$ et $A = 0.8$ pour l’HEDP (LSI $< 1.5$) ou $A = 1.8$ pour le DTPMP (LSI $\geq 1.5$).

Pour le BaSO$_{4}$ :


<a id="eq:Cth_BaSO4"></a>

\[
C_{\mathrm{th,BaSO_{4}}}
    = 0.45\,
      \sqrt{c_{\mathrm{Ba^{2+}}}}\;
      \mathrm{SI}_{\mathrm{Barite}}^{0.7}\;
      e^{0.025(T_{C} - 25)}\;
      (1 + 0.5\sqrt{I})\tag{44}
\]


Lorsque $\mathrm{SI}_{\mathrm{Barite}} > 2.0$, l’inhibition de seuil seule peut être insuffisante ; il faut évaluer l’élimination des sulfates par nanofiltration ou la dilution par de l’eau de production.

Pour le CaSO$_{4}$ (gypse / anhydrite), les mélanges d’ATMP et de polyacrylate sont préférés :


<a id="eq:Cth_CaSO4"></a>

\[
C_{\mathrm{th,CaSO_{4}}}
    = 1.5\,
      \sqrt{\frac{c_{\mathrm{Ca^{2+}}}}{1000}
            \cdot
            \frac{c_{\mathrm{SO_{4}^{2-}}}}{1000}}\;
      (\mathrm{SI}_{\mathrm{max}} + 1)^{0.7}\;
      e^{0.015(T_{C} - 25)}\tag{45}
\]


Le coût chimique quotidien estimé est :


<a id="eq:cost"></a>

\[
C_{\mathrm{chem}}
    = c_{\mathrm{unit}}\,
      \sum_{j} V_{\mathrm{prod},j}\tag{46}
\]


où $c_{\mathrm{unit}}$ est le coût unitaire du produit (USD L$^{-1}$ ; par défaut : 3.50 USD L$^{-1}$).

#### Analyse incrémentale dans les échangeurs de chaleur {#sec:csm:hx}

Le gradient de température le long d’un échangeur de chaleur modifie les constantes d’équilibre locales, les indices de saturation et les vitesses de corrosion. Le CSM divise l’échangeur en $N$ segments ($N = 20$ par défaut) avec une interpolation linéaire :


<a id="eq:T_segment"></a><a id="eq:Tw_segment"></a>

\[
\begin{align}
  T_{\mathrm{fluid},i}
    &= T_{\mathrm{in}} + \frac{i}{N-1}\,(T_{\mathrm{out}} - T_{\mathrm{in}})
  \tag{47} \\
  T_{\mathrm{wall},i}
    &= T_{w,\mathrm{in}} + \frac{i}{N-1}\,(T_{w,\mathrm{out}} - T_{w,\mathrm{in}})
  \tag{48}
\end{align}
\]


Dans chaque segment $i$, la spéciation est recalculée à la température locale tout en conservant les concentrations analytiques d’entrée (sans précipitation cumulée), et tous les modules de corrosion et d’entartrage sont évalués à la température de paroi locale $T_{\mathrm{wall},i}$.

Le front de précipitation est défini comme la position axiale relative $x_{f}$ où le LSI passe par zéro, ce qui indique le début du dépôt de CaCO$_{3}$ le long du faisceau tubulaire.

#### Paramètres de configuration {#sec:csm:params}

Tous les paramètres configurables et leurs valeurs par défaut sont listés dans le Tableau [9](#tab:params). Lorsque le moniteur s’exécute comme extension, la géométrie, la vitesse, la pression et le débit proviennent de l’opération unitaire hôte (Sections [Durée de vie résiduelle](#sec:csm:rul) et [Dosage des inhibiteurs chimiques](#sec:csm:inhibitors)) et les autres entrées conservent leurs valeurs par défaut.



<a id="tab:params"></a>



<table>
<caption>Tableau 9: Paramètres de configuration du Moniteur de corrosion &amp; d’entartrage.</caption>
<thead>
<tr>
<th style="text-align: left;">Paramètre</th>
<th style="text-align: center;">Unité</th>
<th style="text-align: center;">Défaut</th>
<th style="text-align: left;">Description</th>
</tr>
</thead>
<tbody>
<tr>
<td colspan="4" style="text-align: center;">Table <a href="#tab:params" data-reference-type="ref" data-reference="tab:params">85</a> (suite)</td>
</tr>
<tr>
<td style="text-align: left;">Paramètre</td>
<td style="text-align: center;">Unité</td>
<td style="text-align: center;">Défaut</td>
<td style="text-align: left;">Description</td>
</tr>
<tr>
<td colspan="4" style="text-align: right;">Suite page suivante…</td>
</tr>
<tr>
<td style="text-align: left;">Diamètre interne</td>
<td style="text-align: center;">m</td>
<td style="text-align: center;">0.1016</td>
<td style="text-align: left;">Diamètre interne de la conduite</td>
</tr>
<tr>
<td style="text-align: left;">Vitesse du fluide</td>
<td style="text-align: center;">m s<span class="math inline">\(^{-1}\)</span></td>
<td style="text-align: center;">1.0</td>
<td style="text-align: left;">Vitesse moyenne d’écoulement</td>
</tr>
<tr>
<td style="text-align: left;"><span class="math inline">\(p_{\mathrm{CO_{2}}}\)</span></td>
<td style="text-align: center;">bar</td>
<td style="text-align: center;">0</td>
<td style="text-align: left;">Pression partielle de CO<span class="math inline">\(_{2}\)</span> (0 = calculer)</td>
</tr>
<tr>
<td style="text-align: left;"><span class="math inline">\(p_{\mathrm{H_{2}S}}\)</span></td>
<td style="text-align: center;">kPa</td>
<td style="text-align: center;">0</td>
<td style="text-align: left;">Pression partielle d’H<span class="math inline">\(_{2}\)</span>S (0 = calculer)</td>
</tr>
<tr>
<td style="text-align: left;">O<span class="math inline">\(_{2}\)</span> dissous</td>
<td style="text-align: center;">ppb</td>
<td style="text-align: center;">0</td>
<td style="text-align: left;">Oxygène dissous</td>
</tr>
<tr>
<td style="text-align: left;">Matériau</td>
<td style="text-align: center;">—</td>
<td style="text-align: center;">Acier C.</td>
<td style="text-align: left;">Nuance du matériau</td>
</tr>
<tr>
<td style="text-align: left;">Contrainte de service</td>
<td style="text-align: center;">MPa</td>
<td style="text-align: center;">200</td>
<td style="text-align: left;">Contrainte de fonctionnement</td>
</tr>
<tr>
<td style="text-align: left;">Dureté</td>
<td style="text-align: center;">HB</td>
<td style="text-align: center;">200</td>
<td style="text-align: left;">Dureté Brinell</td>
</tr>
<tr>
<td style="text-align: left;">Épaisseur nominale</td>
<td style="text-align: center;">mm</td>
<td style="text-align: center;">9.53</td>
<td style="text-align: left;">Épaisseur nominale de la paroi</td>
</tr>
<tr>
<td style="text-align: left;">Épaisseur minimale</td>
<td style="text-align: center;">mm</td>
<td style="text-align: center;">3.0</td>
<td style="text-align: left;">Épaisseur minimale admissible</td>
</tr>
<tr>
<td style="text-align: left;">Diamètre extérieur</td>
<td style="text-align: center;">mm</td>
<td style="text-align: center;">114.3</td>
<td style="text-align: left;">Diamètre extérieur</td>
</tr>
<tr>
<td style="text-align: left;">Pression de calcul</td>
<td style="text-align: center;">MPa</td>
<td style="text-align: center;">5.0</td>
<td style="text-align: left;">Pression de calcul</td>
</tr>
<tr>
<td style="text-align: left;">Contrainte admissible</td>
<td style="text-align: center;">MPa</td>
<td style="text-align: center;">138.0</td>
<td style="text-align: left;">Contrainte admissible du matériau</td>
</tr>
<tr>
<td style="text-align: left;">Dernière ép. mesurée</td>
<td style="text-align: center;">mm</td>
<td style="text-align: center;">0</td>
<td style="text-align: left;">Épaisseur de la dernière inspection UT</td>
</tr>
<tr>
<td style="text-align: left;">Date dernière mesure</td>
<td style="text-align: center;">—</td>
<td style="text-align: center;">—</td>
<td style="text-align: left;">Date de la dernière inspection UT</td>
</tr>
<tr>
<td style="text-align: left;">Épaisseur précédente</td>
<td style="text-align: center;">mm</td>
<td style="text-align: center;">0</td>
<td style="text-align: left;">Épaisseur de l’inspection précédente</td>
</tr>
<tr>
<td style="text-align: left;">Date mesure précédente</td>
<td style="text-align: center;">—</td>
<td style="text-align: center;">—</td>
<td style="text-align: left;">Date de l’inspection précédente</td>
</tr>
<tr>
<td style="text-align: left;">Date d’installation</td>
<td style="text-align: center;">—</td>
<td style="text-align: center;">—</td>
<td style="text-align: left;">Date d’installation du composant</td>
</tr>
<tr>
<td style="text-align: left;">Débit du fluide</td>
<td style="text-align: center;">m<span class="math inline">\(^{3}\)</span> jour<span class="math inline">\(^{-1}\)</span></td>
<td style="text-align: center;">100</td>
<td style="text-align: left;">Débit volumique total</td>
</tr>
<tr>
<td style="text-align: left;">Vitesse de corr. cible</td>
<td style="text-align: center;">mm/an</td>
<td style="text-align: center;">0.10</td>
<td style="text-align: left;">Vitesse de corrosion cible après inhibition</td>
</tr>
<tr>
<td style="text-align: left;">LSI cible</td>
<td style="text-align: center;">—</td>
<td style="text-align: center;">0.0</td>
<td style="text-align: left;">Indice de Langelier cible</td>
</tr>
<tr>
<td style="text-align: left;">Coût du produit chimique</td>
<td style="text-align: center;">USD L<span class="math inline">\(^{-1}\)</span></td>
<td style="text-align: center;">3.50</td>
<td style="text-align: left;">Coût unitaire du produit chimique</td>
</tr>
</tbody>
</table>



#### Propriétés de sortie {#sec:csm:outputs}

Après le calcul, les résultats sont disponibles sous forme de `ExtraProperties` de l’opération unitaire hôte, accessibles par l’éditeur d’objet de DWSIM, la console IronPython et l’API CAPE-OPEN (Tableau [10](#tab:outputs)). Un segment de conduite porte aussi des clés par section (`CSA_Sec{n}_…`) et des profils par incrément (`CSA_Inc…`) ; un échangeur de chaleur porte les conditions de ses segments les plus défavorables en corrosion et en entartrage (`CSA_WorstCR_…`, `CSA_WorstLSI_…`).



<a id="tab:outputs"></a>



| Propriété | Unité | Description |
|:---|:---|:---|
| `CSA_MaxCR_mmyr` | mm/an | Vitesse de corrosion totale la plus élevée |
| `CSA_MaxLSI` | — | Indice de saturation de Langelier le plus élevé |
| `CSA_MaxSI_Barite` | — | Indice de saturation de la barytine le plus élevé |
| `CSA_MaxSI_Gypsum` | — | Indice de saturation du gypse le plus élevé |
| `CSA_HasSSCRisk` | — | 1 = risque de SSC ; 0 = pas de risque |
| `CSA_RUL_yr` | an | Durée de vie résiduelle |
| `CSA_CurrentThickness_mm` | mm | Épaisseur actuelle estimée |
| `CSA_RetirementThickness_mm` | mm | Épaisseur de retrait |
| `CSA_MAWP_MPa` | MPa | MAWP à l’épaisseur actuelle |
| `CSA_IntegrityStatus` | — | État d’intégrité (API 570) |
| `CSA_NextInspection` | — | Date de la prochaine inspection |
| `CSA_CorrInhib_Dose_ppm` | ppm | Dose d’inhibiteur de corrosion |
| `CSA_ChemCost_USD_day` | USD/jour | Coût chimique quotidien |
| `CSA_TreatmentStrategy` | — | Stratégie de traitement principale |
| `CSA_MarkdownReport` | — | Rapport complet (Markdown) |

Tableau 10: Principales propriétés de sortie du Moniteur de corrosion & d’entartrage.



