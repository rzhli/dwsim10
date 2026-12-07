# AN-Neutralisator (*AN Neutralizer*)

Das Ammoniak, die Salpetersäure und gegebenenfalls Rücklauflösung oder Wasser mischen sich im Neutralisator, und $\ce{NH3 + HNO3 -> NH4NO3}$ setzt den limitierenden Zulauf bis zu dem im Block eingestellten Umsatz um. Die Reaktionswärme ergibt sich aus den Enthalpien des Stoffdatenpakets und den DWSIM-Bildungsenthalpien. Bei adiabater Fahrweise siedet die Lösung beim Druck des Neutralisators, und das Wasser verlässt ihn als Dampf mit dem Ammoniumnitrat aus der Dissoziation und dem freien Ammoniak. Bei fester Austrittstemperatur erhält der Energiestrom die Wärme.

Der Block gibt das erzeugte AN und seine Stärke an, den Dampf und den Dampf je t AN, das NH<sub>3</sub>, HNO<sub>3</sub> und AN des Dampfs, das NH<sub>3</sub> und den Stickstoff, die je t AN verloren gehen, die freie Säure oder das freie Ammoniak der Lösung, ihre Wasseraktivität, die Kristallisationstemperatur und den Abstand dazu, die Wärmeleistung und, mit einem Volumen, die Verweilzeit. Er warnt oberhalb der Temperaturgrenze (standardmäßig 180 °C), wenn die Lösung sauer wird und wenn der Abstand zur Kristallisation klein ist (standardmäßig 10 K).

**Prüfungen:** Die Prüfungen sind die Validierungsfälle der Quellen:

- **Kreislauf aus US 4,645,656:** 5.31 t/h NH<sub>3</sub> und 36.46 t/h 54%ige Säure bei 65 °C mit 299.52 t/h der 59.86%igen Lösung bei 155 °C verlassen den Neutralisator bei 177.7 °C (Patent 180 °C) und 59.85 %. Das Patent nennt 4.6 bar für den Kreislauf, aber bei 4.6 bar würde diese Lösung sieden (Blasenpunkt 5.98 bar), daher läuft die Prüfung bei 10 bar.

- **BREF-Zustände:** Bei 4 bar mit 55%iger Säure beträgt der Austritt 176.3 °C und 74.9 % mit den Zuläufen bei 25 °C, und 182.6 °C und 79.5 % mit den Zuläufen bei 65 °C. Der BREF-Zustand von 180 °C und 76 % liegt zwischen beiden, weil das BREF die Zulauftemperaturen nicht angibt. Ein Rohrreaktor mit 63%iger Säure bei 60 °C ergibt 96.7 % bei 1 atm (BREF 97 %).

- **Flashes aus US 4,645,656, Tabelle I:** Eine Lösung mit 180 °C, die in einer Stufe auf 0.085 bis 0.2 bar entspannt wird, erreicht 0.5 bis 1.1 % mehr als die angegebenen Stärken.

- **BREF-Anlage bei 4 bar mit 60%iger Säure:** Der Dampf des Neutralisators, abzüglich der Vorwärmung der Zuläufe und eines Verdampfers mit 0.3 bar bis 96 %, ergibt 218 kg Dampf mit 5 bar je t AN, wo das BREF netto 190 kg/t angibt.

- **Stickstoffverluste nach AP-42:** Bei stöchiometrischen Zuläufen bringt nur die Dissoziation NH<sub>3</sub> in den Dampf (277 mg/kg bei 4 bar). Mit 0.5 % Überschuss an NH<sub>3</sub> verliert der Neutralisator 1.0 kg NH<sub>3</sub> je t, innerhalb der 0.43 bis 18 kg/t von AP-42 \[14\]. Ein Verdampfer mit 0.3 bar von 76 auf 98 % verliert höchstens 0.63 kg NH<sub>3</sub> je t durch die Dissoziation (AP-42: 0.27 bis 16.7 kg/t).

