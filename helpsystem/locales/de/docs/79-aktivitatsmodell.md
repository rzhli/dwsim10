# Aktivitätsmodell

Die Excess-Gibbs-Energie der Flüssigkeit ist das S-UNIFAC-Modell von Spiliotis und Tassios \[1\] für Wasser, Ethanol und die Zucker, plus Margules-Terme, die für Zuckerrohrlösungen angepasst wurden:



\[
\frac{G^{E}}{RT}=x_{U}\,\frac{G^{E}_{\text{S-UNIFAC}}}{RT}\Big|_{x'}+\sum_{\text{pairs }i,j}x_{i}x_{j}\left(A_{ji}x_{i}+A_{ij}x_{j}\right)
\]


S-UNIFAC ist UNIFAC-LLE mit zwei neuen Hauptgruppen: CHOH$_\text{sugar}$, mit den Untergruppen CH$_{2}$OH, CHOH$_\text{axial}$, CHOH$_\text{equatorial}$ und den COH-Untergruppen der Ketosen, und CH-O-CH für die glykosidische Bindung der Disaccharide. Es wird auf Wasser, Ethanol und die Zucker angewendet, untereinander renormiert ($x'$), und $x_{U}$ ist ihr gesamter Stoffmengenanteil. Die Asche und die organischen Nichtzucker gehen allein über die Margules-Terme ein. Jeder Paarparameter ändert sich mit der Temperatur gemäß



\[
A=a+b\,\tau,\qquad\tau=\frac{1000}{T}-\frac{1000}{348.15}
\]








| Paar $i$/$j$ | $a_{ij}$ | $b_{ij}$ | $a_{ji}$ | $b_{ji}$ |
|:---|:--:|:--:|:--:|:--:|
| Wasser / Saccharose | $-2.7108$ | $-4.1875$ | $1.0568$ | $0.1547$ |
| Wasser / Asche, Wasser / organische Nichtzucker | $-19.5941$ | $-9.4816$ | $-1.7995$ | 0 |
| Saccharose / Asche, Saccharose / organische Nichtzucker | $-32.3125$ | $-21.937$ | $-3.5614$ | 0 |



Die Wasser-Saccharose-Terme wurden angepasst an die Löslichkeit von Saccharose in Wasser von 0 bis 100 °C \[2\], an die Siedepunktserhöhung reiner Saccharosesirupe unter Kocherbedingungen (65 bis 85 °C und 3 bis 4.5 kg Saccharose je kg Wasser) \[3\] und an die Wasseraktivität verdünnter Lösungen \[4\]. Die Terme der Verunreinigungen wurden angepasst an den Löslichkeitskoeffizienten australischer Zuckerrohrmelasse (die Korrelation SC-1 von Miller und Beath, wie sie Broadfoot und Fraga \[6\] angeben) und an die Siedepunktserhöhung von Zuckerrohrsirupen der Reinheit 60 bis 90 \[3\]. Die Verunreinigung wird aufgeteilt in die Asche und die organischen Nichtzucker des Zuckerrohrs, und die reduzierenden Zucker je zur Hälfte in Glucose und Fructose.

#### Kristallisation {#kristallisation-.unnumbered}

Saccharose kristallisiert, wenn ihre Aktivität in der Flüssigkeit die des Feststoffs erreicht,



\[
\ln\left(x\gamma\right)=-\frac{\Delta H_{f}}{RT}\left(1-\frac{T}{T_{f}}\right)-\frac{\Delta c_{p}}{R}\left(\frac{T-T_{f}}{T}+\ln\frac{T_{f}}{T}\right)
\]


mit $T_{f}=459.15$ K, $\Delta H_{f}=57$ kJ/mol und $\Delta c_{p}=200.1$ J/(mol K), den Werten des S-UNIFAC-Modells. Der Standard-Flash behandelt den Feststoff, die Flüssigkeit und den Dampf gemeinsam: Ein Erhitzer bei der Siedetemperatur eines Kochers liefert die Füllmasse mit ihren Kristallen, ihrer Mutterlauge und dem Dampf, der sie verlässt.

