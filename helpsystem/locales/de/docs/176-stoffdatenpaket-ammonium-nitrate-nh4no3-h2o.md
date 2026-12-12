# Stoffdatenpaket Ammonium Nitrate (NH4NO3-H2O)

#### Flüssigkeit

Wasser und Ammonium Nitrate (AN) bilden eine Flüssigkeit von der verdünnten Lösung bis zur trockenen Schmelze, mit den reinen Flüssigkeiten als Referenz; unterhalb ihres Schmelzpunkts ist die Schmelze unterkühlt. Ein molekulares NRTL verfehlte die Wasseraktivitäten um 5 bis 10 %, weil die verdünnte Lösung die Wasseraktivität wie ein Salz senkt, das zwei Ionen liefert, während die Schmelze sich wie eine molekulare Flüssigkeit verhält. Das Stoffdatenpaket speziiert das Salz daher in freie Ionen und Ionenpaare,


\[
\ce{NH4+ + NO3- <=> NH4NO3}^{\circ},\qquad
K = \frac{x_{pair}}{x_+x_-} = \exp\left(K_A + \frac{K_B}{T}\right)
\]


mit $K_A = 1.8867$ und $K_B = -0.13247$ K. Für $n$ mol AN in $n_w$ mol Wasser löst der dissoziierte Anteil $\alpha$


\[
(K+1)\,n\,\alpha^2 + n_w\alpha - (n_w + n) = 0
\]


Die freien Ionen, die Paare und das Wasser mischen sich ideal, und die reine Schmelze mit ihrer eigenen Paarbildung ist die Referenz von AN, sodass $\ln a_{AN} = 2\ln(x_{ion}/x_{ion}^0)$ gilt. Eine Redlich-Kister-Reihe mit vier Termen auf den Formelmolanteilen fügt den Exzess hinzu:


\[
\frac{g^E}{RT} = x_1x_2\sum_{k=0}^{3}\left(A_k + \frac{B_k}{T}\right)(x_1-x_2)^k
\]


Seine Exzessenthalpie hängt nicht von der Temperatur ab, daher ist die Wärmekapazität der Lösungen die ideale. Ein NRTL mit Temperaturtermen ergab für die Lösungen mit 60 bis 90 % bei 150 °C 4 J/(g K), weshalb der Exzess diese Form hat.

#### Kristall und Schmelze

Der Kristall ist der NBS-1982-Kristall ($-365.56$ kJ/mol, 151.08 J/(mol K), $c_p$ 139.3 J/(mol K)) mit den Umwandlungen von Kiiski \[13\] beim Erhitzen, jede über 1 K verteilt, damit ein PH-Flash innerhalb einer Umwandlung anhalten kann:







| Umwandlung      | T (°C) | Wärme (J/mol) |
|:----------------|:-------|:--------------|
| IV nach III     | 32.3   | 1473          |
| III nach II     | 84.2   | 1241          |
| II nach I       | 125.2  | 4210          |
| I nach Schmelze | 169.6  | 5899          |



Die Wärmekapazität der Schmelze, 146.7 J/(mol K), stammt aus der Anpassung. Die Flüssigkeit ist gesättigt, wenn $\ln a_{AN} = -(G_l - G_s)/RT$ gilt, und der Flash kristallisiert dann AN aus, bis die Flüssigkeit gesättigt ist. Kalkstein und die anderen festen Komponenten bleiben fest, sodass ein Kalkammonsalpeter-Gemisch seinen Füllstoff behält.

#### Dampf

**Ammoniumnitrat:** NH<sub>4</sub>NO<sub>3</sub> verlässt die Flüssigkeit durch seine Dissoziation, $\ce{NH4NO3(l) <=> NH3(g) + HNO3(g)}$, mit $K$ aus den NBS-1982-Gasen und der Schmelze. Der Dampf trägt das Paar als Komponente AN. Freies Ammoniak in der Flüssigkeit senkt den HNO<sub>3</sub>-Druck, da $p_{HNO3}(p_{HNO3} + p_{NH3}) = K a_{AN}$ gilt.

**Ammoniak:** Freies NH<sub>3</sub> folgt dem Henry-Gesetz (Sander, 2015), wenn es verdünnt ist, und seinem Dampfdruck, wenn es rein ist, mit


\[
\ln\gamma_{NH3} = \ln\frac{H}{P^{sat}}\,(1-x_{NH3})^2
\]


dazwischen, sodass ein Ammoniakzulauf ein Gas oder eine Flüssigkeit bleibt, wie es reines Ammoniak tut. Allein mit dem Henry-Gesetz kam der gasförmige Ammoniakzulauf eines Neutralisators flüssig heraus, und der Kreislauf aus US 4,645,656 lief 12 K zu kalt.

**Salpetersäure:** HNO<sub>3</sub> verdampft in diesem Stoffdatenpaket nicht. Es verdünnt die Flüssigkeit ideal und trägt die NBS-1982-Verdünnungswärme von HNO<sub>3</sub> in $n$ H<sub>2</sub>O.

#### Regression und Prüfungen







| Daten | Punkte | Abweichung |
|:---|:---|:---|
| isopiestische Wasseraktivitäten bei 25 °C | 53 | rms 0.5 % |
| Campbell et al. (1956), 40, 60, 70 und 80 % | 29 | innerhalb von 1.8 % |
| Campbell et al. (1956), 90 % | 7 | 9 bis 10 % zu niedrig |
| Othmer und Frohlich (1960) | 35 | rms 2.5 % |
| Siedezustände aus US 4,645,656, 76.9 bis 98 % | 4 | innerhalb von 1.5 K |
| Löslichkeit nach Linke (1965), 0 bis 160 °C | 32 | innerhalb von 0.7 % bis 70 °C, 1.0 bis 1.4 % zu löslich von 80 bis 130 °C |
| Lösungswärmen nach NBS 1982, 3 bis 20 H<sub>2</sub>O | 12 | innerhalb von 0.42 kJ/mol |



Die Campbell-Reihe mit 90 % und der Patentzustand von 94.1 % bei 121 °C stimmen nicht miteinander überein, und die Anpassung behält die Patentzustände, die aus einer Anlage stammen.

- **Siedezustände:** Der BREF-Neutralisator bei 76 % und 180 °C siedet bei 4.22 bar (BREF 4 bar), und 73.5 % bei 169.5 °C bei 3.55 bar (BREF 3.5 bar).

- **Reaktionswärmen:** NH<sub>3</sub>(g) und HNO<sub>3</sub>(l) zum Kristall ergeben -145.56 kJ/mol (NBS -145.35), und mit 54%iger Säure zur Lösung -104.52 kJ/mol (US 4,645,656: etwa 104 MJ/kmol).

- **Kristallisation:** Die Kristallisationstemperaturen betragen 117.7, 133.2, 157.2 und 167.1 °C für 95, 97, 99 und 99.8 % AN, gegenüber 126, 141, 157 und 168 °C nach Linke und Kiiski.

- **Schmelze zu Prills:** Von einer Schmelze mit 175 °C zu Feststoff mit 30 °C setzt das AN 408 kJ/kg frei (etwa 420 kJ/kg, geschätzt aus der Wärmekapazität des Feststoffs).

- **Dissoziation:** Die reine Schmelze hält 99, 161 und 402 Pa jedes Gases bei 170, 180 und 200 °C. Über 97 % AN bei 160 °C trägt der Dampf 1284 ppm (mol) AN, und 0.1 % freies NH<sub>3</sub> senkt das auf 9 ppm.

