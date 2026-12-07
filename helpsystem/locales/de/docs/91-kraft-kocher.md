# Kraft-Kocher

Hackschnitzel, Weißlauge und eine optionale Verdünnungslauge durchlaufen die Zonen von einem kontinuierlichen Kocher: Hackschnitzelerwärmung mit dem Imprägnieralkali, Imprägnierung, Erwärmung, Kochen, eine optionale zweite Kochzone und eine optionale Waschzone. Jede Zone ist eine Temperaturrampe, und ein Anteil der Weißlauge tritt an ihrem Anfang ein. Der Block integriert die Kinetik im Pfropfenstrom und schreibt den Zellstoff und, wenn sein Austritt angeschlossen ist, die Schwarzlauge; der Zellstoff verlässt ihn dann mit der Austritts-Stoffdichte. Der Wärmeanschluss nimmt die Leistung auf, die die Austritte auf die Endtemperatur des Programms bringt.

**Spezifikation:** die Kochzeit wie angegeben, die Kochzeit, die eine Ziel-Kappazahl ergibt, oder diejenige, die einen Ziel-H-Faktor ergibt.

**Delignifizierung:** drei Phasen (Gustafson, nach Rantanen et al. \[4\]), mit der Zeit in Minuten und den Konzentrationen in mol/L der freien Lauge:



\[
\begin{align}
\text{initial:}\quad & k=\exp(17.5-8760/T)\quad\text{down to 82 \% of the wood lignin [2]}\\
\text{bulk:}\quad & k=F_{b}\,k_{150}\,e^{-\frac{E_{a}}{R}\left(\frac{1}{T}-\frac{1}{423.15}\right)}\left(\frac{[\ce{OH-}]}{1.129}\right)^{0.5636}\left(\frac{[\ce{HS-}]}{0.161}\right)^{0.4}\quad\text{down to 3 \%}\\
\text{residual:}\quad & k=2.2\,\exp(19.64-10804/T)\,[\ce{OH-}]^{0.7}
\end{align}
\]


mit $k_{150}=2.14\times10^{-2}$ min$^{-1}$, der Geschwindigkeit von E. urograndis bei 150 °C \[3\], $E_{a}=134$ kJ/mol und $F_{b}=1.0992$. Glucan und Xylan lösen sich nach erster Ordnung mit den Geschwindigkeiten von Santos et al. \[3\] (0.136 und $0.245\times10^{-2}$ min$^{-1}$ bei 150 °C), skaliert mit Faktoren und Alkaliexponenten, die an den Kochungen von Wedin et al. \[5\] und Gomide et al. \[1\] angepasst wurden. Die gelösten Kohlenhydrate werden zu Natriumlactat (2 NaOH je $\ce{C6}$), was ihren Alkaliverbrauch auf die 0.49 g/g bringt, die Kron et al. \[7\] gemessen haben. Die Kappazahl addiert die Hexenuronsäuren, 4.1 $\mu$mol/g je Prozent Hemicellulosen im Zellstoff \[5\]. Für Nadelholz werden Faktoren verwendet, die an einer Kochung von P. taeda \[25\] kalibriert wurden.

**Ergebnisse** (*Results*): Kappazahl (mit und ohne die Hexenuronsäuren), H-Faktor, Sortierausbeute, Lignin und Hemicellulosen im Zellstoff, Alkalizugaben und Restalkali, Feststoffe der Schwarzlauge, Wärmeleistung, die Wärme, die die Hackschnitzel und Laugen auf die Kochtemperatur bringt, Reaktionswärme und Zellstoffproduktion, mit dem Profil der Kochung in den Hinweisen.







| Fall | Modell | Gemessen |
|:---|:--:|:--:|
| Gomide, zehn Klone (angepasst): mittlere Abweichung von Kappa / Ausbeute | -0.70 / -0.33 Punkte | \[1\] |
| Segura AA 17.5 %, 151 °C (nicht angepasst): Kappa / Ausbeute | 16.3 / 55.1 | 17.7 / 56.1 \[6\] |
| Segura AA 19.0 %, 153 °C (nicht angepasst): Kappa / Ausbeute | 14.6 / 52.3 | 14.9 / 55.0 \[6\] |
| P. taeda, H-Faktor 1760 (kalibriert): Kappa / Ausbeute | 30.8 / 47.3 | 31.3 / 47.7 \[25\] |



