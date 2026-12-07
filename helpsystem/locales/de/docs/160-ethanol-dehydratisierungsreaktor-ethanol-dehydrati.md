# Ethanol-Dehydratisierungsreaktor (*Ethanol Dehydration Reactor*)

#### Reaktionen und Geschwindigkeiten

An saurem Aluminiumoxid dehydratisiert Ethanol direkt und über Diethylether zu Ethylen, und kleine Mengen Acetaldehyd, Wasserstoff, Butene, Ethan und CO<sub>2</sub> entstehen dabei. Der Block verwendet die neun Potenzgesetz-Geschwindigkeiten von Ovchinnikova et al. \[1\], angepasst von 350 bis 400 °C bei 1.03 bis 1.07 bar an einem gemahlenen Katalysator:



\[
w_j = k_j \prod_i P_i^{n_{ij}}\,\beta_j,\qquad k_j = k_{0j}\exp\left(-\frac{E_j}{RT}\right)
\]


mit den Partialdrücken in atm und $w_j$ in mol/(kg<sub>cat</sub> s).







|  | Reaktion | Geschwindigkeit | $k_{0j}$ | $E_j$ (kJ/mol) |
|:---|:---|:---|:---|:---|
| R1 | $\ce{C2H5OH <=> C2H4 + H2O}$ | $k_1 P_E$ | 1.412e10 | 141.5 |
| R2 | $\ce{2 C2H5OH <=> (C2H5)2O + H2O}$ | $k_2 P_E^2$ | 7.434e9 | 125.1 |
| R3 | $\ce{(C2H5)2O -> 2 C2H4 + H2O}$ | $k_3 P_D$ | 1.587e4 | 52.1 |
| R4 | $\ce{C2H5OH -> CH3CHO + H2}$ | $k_4 P_E$ | 2.069e7 | 119.7 |
| R5 | $\ce{2 C2H4 -> C4H8}$ | $k_5 P_{C2}^2$ | 0.9027 | 63.6 |
| R6 | $\ce{(C2H5)2O -> C4H8 + H2O}$ | $k_6 P_D$ | 9.041e5 | 95.2 |
| R7 | $\ce{CH3CHO + 3 H2O -> 2 CO2 + 5 H2}$ | $k_7 P_A P_W^3$ | 0.0195 | 1.0 |
| R8 | $\ce{C2H4 + H2 -> C2H6}$ | $k_8 P_{C2} P_H$ | 0.2254 | 1.0 |
| R9 | $\ce{C3H7OH -> C3H6 + H2O}$ | $k_9 P_P$ | 1.331e9 | 120.0 |



Der Faktor $\beta_j=(1+a_jP_P)/(1+b_jP_P)^2$, mit $a_j$ und $b_j$ der Arrhenius- Form, beschreibt, wie die Propanole des Fuselöls jede Geschwindigkeit hemmen \[1\]; ohne sie ist er 1. Propylen bildet sich aus 1-Propanol und aus Isopropanol mit denselben Konstanten. Jedes Buten-Isomer steht für die Butene.

**Reversibilität:** R1 und R2 sind reversibel:


\[
w_1 = k_1\beta_1\left(P_E - \frac{P_{C2}P_W}{K_1}\right),\qquad
w_2 = k_2\beta_2\left(P_E^2 - \frac{P_DP_W}{K_2}\right)
\]


Die Gleichgewichtskonstanten stammen aus den Bildungsenthalpien, Entropien und Wärmekapazitäten als ideales Gas des NIST WebBook, angepasst von 450 bis 900 K auf 0.0007 in $\ln K$ (Standardzustand 1 bar):


\[
\ln K_1 = 5.627532 - \frac{5195.3581}{T} + 1.604540\ln T - 1.444183\times10^{-3}\,T
\]




\[
\ln K_2 = -17.876046 + \frac{3362.6183}{T} + 2.284726\ln T - 1.255468\times10^{-3}\,T
\]


$K_1$ beträgt 2869 bei 450 °C, sodass die Dehydratisierung zu Ethylen vollständig abläuft, während $K_2$ 2.5 beträgt und der Ether nahe seinem Gleichgewicht bleibt.

**Wasser oberhalb des Anpassungsbereichs:** R7 ist von dritter Ordnung in Wasser, und die Daten reichen nur bis etwa 0.6 atm Wasser. Oberhalb dieses Drucks hält der Block den Wasserterm auf seinem Wert bei 0.6 atm. Wenn die dritte Potenz extrapoliert würde, würde ein Bett, das mit 3 kg Dampf je kg Ethanol bei 8.6 bar verdünnt ist, den größten Teil seines Ethylens über R7 und R8 in Ethan umwandeln.

#### Effektivitätsfaktor

Die Geschwindigkeiten sind intrinsisch, und ein handelsübliches Pellet arbeitet unter Kontrolle der inneren Diffusion. Jeder Reaktant $s$ erhält einen Effektivitätsfaktor aus einem verallgemeinerten Thiele-Modul mit seinem gesamten Verbrauch, und alle seine Reaktionen teilen ihn, weil sie alle dieselbe verarmte Konzentration im Inneren des Pellets sehen:


\[
\phi_s = L_c\sqrt{\frac{n_s+1}{2}\,\frac{\rho_p\sum_j(-\nu_{sj})w_j}{D_{e,s}\,C_s}},\qquad
\eta_s = \frac{\tanh\phi_s}{\phi_s}
\]


$L_c$ ist das Volumen des Pellets bezogen auf seine Oberfläche (Kugel, Zylinder oder Ring), $\rho_p$ die Dichte des Pellets, $C_s$ die Konzentration an der Oberfläche und $n_s$ die geschwindigkeitsgewichtete Ordnung. Die effektive Diffusivität kombiniert die molekulare Diffusivität nach Fuller in der Mischung und die Knudsen-Diffusivität in Poren mit dem Durchmesser $d_p$:


\[
D_{e,s} = \frac{\varepsilon_p}{\tau}\left(\frac{1}{D_{m,s}} + \frac{1}{D_{K,s}}\right)^{-1},\qquad
D_{K,s} = \frac{d_p}{3}\sqrt{\frac{8RT}{\pi M_s}}
\]


Der Durchlässigkeitsfaktor $\varepsilon_p/\tau$ beträgt 0.2, wie im Kornmodell von \[1\]. Der Standard-Porendurchmesser von 200 nm gibt die Umsätze wieder, die \[1\] für ihren mehrröhrigen Reaktor angeben, und er steht für die Makroporen zwischen den Körnern des geformten Aluminiumoxids. Mit einem Faktor je Reaktion statt einem je Reaktant lief die langsame Acetaldehyd-Reaktion mit voller Geschwindigkeit, während die Diffusion die Dehydratisierung begrenzte, und die Nebenprodukte fielen zehnmal zu hoch aus.

**Aktivität der Nebenprodukte:** Ein Faktor multipliziert R4 bis R8. Er ist 1 für die intrinsische Kinetik und standardmäßig 0.45, was die Ethylenselektivität von 98.1 % des mehrröhrigen Entwurfs von \[1\] wiedergibt. Adiabate Betten, die mit Dampf bei mehreren bar verdünnt sind, brauchen etwa 0.1, angepasst an Beispiel 13 von US 4,232,179 \[5\]. Ein Faktor für die Katalysatoraktivität multipliziert alle Geschwindigkeiten, für ein Bett später in seiner Betriebsperiode.

#### Bett

Der Block integriert ein eindimensionales pseudohomogenes Bett entlang seiner Länge mit einem adaptiven Dormand-Prince-Verfahren:


\[
\frac{dF_i}{dz} = \rho_bA\sum_j\nu_{ij}\eta_jw_j,\qquad
\frac{dT}{dz} = \frac{\rho_bA\sum_j(-\Delta H_j)\eta_jw_j + q}{\sum_iF_iC_{p,i}}
\]


Die Reaktionswärmen ergeben sich aus den Bildungsenthalpien und den Wärmekapazitäten als ideales Gas des Stoffdatenpakets. Der Druck folgt der Ergun-Gleichung mit dem Durchmesser einer Kugel desselben Verhältnisses von Volumen zu Oberfläche. In den drei Modi ist $q$ wie folgt:

- **Adiabates Bett:** $q=0$.

- **Isothermes Bett:** Das Bett bleibt auf der Zulauftemperatur, und der Block gibt die Wärmeleistung aus.

- **Beheizte Rohre:** $q = N_t U\pi d_t(T_m-T)$, mit dem Wandkoeffizienten von Li und Finlayson (1977) auf der Bettseite ($h_wd_p/\lambda = 0.17Re^{0.79}$ für Kugeln, $0.16Re^{0.93}$ für Zylinder und Ringe) in Reihe mit einem Koeffizienten auf der Mantelseite.

Der Katalysator ergibt sich aus seiner Masse, der WHSV (kg Ethanol je kg Katalysator und Stunde) oder der LHSV (m<sup>3</sup> flüssiges Ethanol bei 20 °C je m<sup>3</sup> Bett und Stunde), und der Bettdurchmesser ergibt die Höhe. Das Bett integriert ein ideales Gas, und der Austritt wird mit einem PH-Flash bei $H_{out}=H_{in}+Q-\sum_i\Delta F_i\Delta_fH_i$ geschrieben, sodass die Energiebilanz des Fließbildes des Pakets exakt schließt.

Die Ergebnisse sind der Ethanolumsatz, die Ethylenausbeute, die Selektivitäten auf C<sub>2</sub>-Basis, der Propanolumsatz, die Austritts-, niedrigste und höchste Temperatur, die Wärmeleistung, der Wandkoeffizient, die Katalysatormasse, das Bettvolumen und die Bettgröße, die WHSV und LHSV, der Druckverlust, der Effektivitätsfaktor von R1 am Eintritt und am Austritt und die Annäherung an das Ethergleichgewicht. Ein Hinweis warnt, wenn das Bett außerhalb von 350 bis 400 °C läuft.

#### Prüfungen







| Fall | Block | Referenz |
|:---|:---|:---|
| Labor-PFR, 400 °C, 1.112 g: Ethylenausbeute | 89.6 % | 88.5 % \[1\] |
| Dasselbe, 0.3 mol-% C3-Alkohole: Ethylenselektivität | 97.6 % | 97.6 % \[1\] |
| Mehrröhriger Reaktor, Zeile 1: Umsatz, Ausbeute | 99.06, 97.20 % | 99.0, 97.2 % \[1\] |
| Mehrröhriger Reaktor, Zeile 2: Umsatz, Ausbeute | 99.92, 97.87 % | 99.9, 98.0 % \[1\] |
| Pilotrohr: Umsatz, Selektivität | 99.9, 98.1 % | 98.9, 98.6 % \[3, 4\] |
| US 4,232,179 Beispiel 13: Austritt | 357 °C | 360 °C \[5\] |
| US 4,232,179 Beispiel 16, Reaktor 2: Austritt | 352 °C | 360 °C \[5\] |
| Vierbett-Straße mit 200 kt/a: Umsatz, Ausbeute | 99.23, 98.26 % | 99.86, 98.49 % \[2\] |



Das Pilotrohr verwendete ein anderes Aluminiumoxid, das über seine gesamte Länge reagiert, während das Aluminiumoxid von \[1\] die Reaktion in den ersten 0.2 m abschließt. Der Block setzt den kalten Punkt deshalb an die richtige Stelle (im ersten Fünftel des Rohrs), macht ihn aber 28 K tiefer. Jeder Fall schließt seine Massen-, Kohlenstoff- und Energiebilanzen.

