# Hinweise und Einschränkungen

- Der Dampf ist immer ein ideales Gas, unabhängig von der Dampfeinstellung des Pakets.

- Wenn ein Zulauf ohne $\ce{SO3}$ stärker als das Azeotrop ist und oberhalb von etwa 250 °C siedet, ist sein Dampf reicher an $\ce{SO3}$ als $\ce{H2SO4}$ selbst. Der Flash kann diesen Dampf nicht allein mit Wasser und $\ce{H2SO4}$ schreiben, sodass die $\ce{SO3}$-Einheiten des Dampfes zu niedrig ausfallen.

- Die gelösten Gase ($\ce{SO2}$, $\ce{O2}$, $\ce{N2}$) folgen in Wasser dem Henry-Gesetz, ohne etwas Spezifisches für starke Säure.

- Das Kontaktbett modelliert das Gleichgewicht mit einem Abstand; es integriert kein Geschwindigkeitsgesetz entlang des Katalysators.

- Die Datenbanken von DWSIM enthalten keine brauchbaren Daten für elementaren Schwefel. Der Fall gibt dem Schwefel, den er einbettet, die Daten von $\ce{S8}$, damit der Brenner die Wärme freisetzt, die JANAF angibt.

- Der Datenbankeintrag von Sulfuric acid trägt eine Idealgas-Bildungsenthalpie von $-$<!-- -->801.14 kJ/mol, während JANAF $-$<!-- -->735.13 für $\ce{H2SO4}$-Gas angibt. Das Paket bezieht seine Enthalpien auf JANAF, sodass ein DWSIM-Reaktor, der $\ce{H2SO4}$ mit diesem Paket bildet, eine um 66 kJ/mol abweichende Reaktionswärme erhält; verwenden Sie für die Absorption stattdessen den Starksäureturm (*Strong Acid Tower*).

