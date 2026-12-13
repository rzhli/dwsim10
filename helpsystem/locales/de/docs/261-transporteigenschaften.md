# Transporteigenschaften

#### Dichte

###### *Flüssigphase* {#flüssigphase-.unnumbered}

Für Stoffdatenpakete ohne Zustandsgleichung wird das molare Volumen der Flüssigphase mit der modifizierten Rackett-Gleichung berechnet, wenn keine experimentellen Daten vorliegen ,



<a id="eq:liqdens"></a>

\[
V_{s}=\frac{RT_{C}}{P_{C}}Z_{RA}^{\left[1+\left(1-T_{r}\right)^{2/7}\right]},\tag{1}
\]








wobei:

$V_{s}$ molares Sättigungsvolumen (m³/mol)

$T_{c}$ kritische Temperatur (K)

$P_{c}$ kritischer Druck (Pa)

$T_{r}$ reduzierte Temperatur

$Z_{RA}$ Rackett-Konstante der Komponente (oder des Gemischs)

$R$ universelle Gaskonstante (8,314 J/\[mol.K\])



> 
>
> | *<span class="image placeholder" original-image-src="dialog-information.png" original-image-title="">image</span>* | <span class="sans-serif">*Wenn $T\geqslant T_{cm},$ , liefert das Rackett-Verfahren keinen Wert für $V_{s}$ , und in diesem Fall verwendet DWSIM den von der Zustandsgleichung erzeugten Kompressibilitätsfaktor, um die Dichte der Flüssigphase zu berechnen.*</span> |
> |:---|:--:|

Für Gemische wird die Gleichung [1](#eq:liqdens) zu



\[
V_{s}=R\left(\sum\frac{x_{i}T_{c_{i}}}{P_{c_{i}}}\right)Z_{RA}^{\left[1+\left(1-T_{r}\right)^{2/7}\right]},
\]








mit $\:$ $T_{r}=T/T_{cm}$ , und





\[
T_{c_{m}}=\sum\sum\phi_{i}\phi_{j}T_{c_{ij}},
\]




\[
\phi_{i}=\frac{x_{i}V_{c_{i}}}{\sum x_{i}V_{c_{i}}},
\]




\[
T_{c_{ij}}=\left[\frac{8\left(V_{c_{i}}V_{c_{j}}\right)^{1/2}}{\left(V_{c_{i}}^{1/3}+V_{c_{j}}^{1/3}\right)^{3}}\right]\left(T_{c_{i}}T_{c_{j}}\right)^{1/2},
\]








wobei:

$x_{i}$ Molanteil

$V_{c_{i}}$ kritisches Volumen (m³/mol)



Wenn $Z_{RA}$ nicht verfügbar ist, wird es aus dem azentrischen Faktor der Komponente berechnet,



\[
Z_{RA}=0.2956-0.08775\omega,
\]


Wenn die Komponente (oder das Gemisch) nicht gesättigt ist, wird eine Korrektur angewendet, um den Einfluss des Drucks auf das Volumen zu berücksichtigen,



\[
V=V_{s}\left[1-\left(0.0861488+0.0344483\omega\right)\ln\frac{\beta+P}{\beta+P_{vp}}\right],
\]








mit





\[
\begin{eqnarray}
\frac{\beta}{P} & = & -1-9.070217\left(1-T_{r}\right)^{1/3}+62.45326\left(1-T_{r}\right)^{2/3}-135.1102\left(1-T_{r}\right)+ \\
 &  & +\exp\left(4.79594+0.250047\omega+1.14188\omega^{2}\right)\left(1-T_{r}\right)^{4/3},
\end{eqnarray}
\]








wobei:

$V$ Volumen der komprimierten Flüssigkeit (m³/mol)

$P$ Druck (Pa)

$P_{vp}$ Dampfdruck / Siedepunktsdruck (Pa)



Schließlich wird die Dichte aus dem molaren Volumen nach der folgenden Beziehung berechnet:



\[
\rho=\frac{MM}{1000V},
\]








wobei:

$\rho$ Dichte (kg/m³)

$V$ spezifisches Volumen des Fluids (m³/mol)

$MM$ Molekülvolumen der Flüssigphase (kg/kmol)



###### *Dampfphase* {#dampfphase-.unnumbered}

> 
>
> | *<span class="image placeholder" original-image-src="dialog-information.png" original-image-title="">image</span>* | <span class="sans-serif">*Für das Stoffdatenpaket* Ideal Gas *wird der Kompressibilitätsfaktor als gleich 1 angenommen.*</span> |
> |:---|:--:|

Die Dichte der Dampfphase wird aus dem Kompressibilitätsfaktor berechnet, den das Zustandsgleichungsmodell liefert, gemäß der folgenden Gleichung:



\[
\rho=\frac{MM\,P}{1000ZRT},
\]








wobei:

$\rho$ Dichte (kg/m³)

$MM$ Molmasse der Dampfphase (kg/kmol)

$P$ Druck (Pa)

$Z$ Kompressibilitätsfaktor der Dampfphase

$R$ universelle Gaskonstante (8,314 J/\[mol.K\])

$T$ Temperatur (K)



Für ideale Gase wird dieselbe Gleichung mit Z = 1 verwendet.

###### *Gemisch* {#gemisch-.unnumbered}

Wenn bei Systemtemperatur und Systemdruck zwei Phasen vorliegen, wird die Dichte des Gemischs mit dem folgenden Ausdruck berechnet:



\[
\rho_{m}=f_{l}\rho_{l}+f_{v}\rho_{v},
\]








wobei:

$\rho_{m,l,v}$ Dichte des Gemischs / der Flüssigphase / der Dampfphase (kg/m³)

$f_{l,v}$ Volumenanteil der Flüssig- / Dampfphase



#### Viskosität

###### *Flüssigphase* {#flüssigphase-1-.unnumbered}

Wenn keine experimentellen Gemischdaten vorliegen, wird die Viskosität des Gemischs in der Flüssigphase mit einer logarithmischen Mischungsregel abgeschätzt:



\[
\eta_{L}=\exp\left(\sum_{i}x_{i}\ln\eta_{i}\right),
\]


wobei $\eta_{i}$ die Flüssigkeitsviskosität der reinen Komponente bei der Systemtemperatur ist, ausgewertet aus der Korrelation



\[
\eta=\exp\left(A+B/T+C\ln T+DT^{E}\right),
\]


wobei *A, B, C, D* und *E* experimentelle Koeffizienten sind (oder von DWSIM im Fall von Pseudokomponenten oder hypothetischen Komponenten erzeugt werden).

###### *Dampfphase* {#dampfphase-1-.unnumbered}

Die Viskosität der Dampfphase wird in zwei Schritten berechnet. Zuerst, wenn keine experimentellen Daten vorliegen, ist die Temperaturabhängigkeit durch die *Lucas*-Gleichung gegeben,



\[
\eta\xi=\left[0,.807T_{r}^{0,618}-0.357\exp(-0.449T_{r})+0.34\exp(-4.058T_{r})+0.018\right]
\]




\[
\xi=0,176\left(\frac{T_{c}}{MM^{3}P_{c}^{4}}\right)^{1/6},
\]








wobei

$\eta$ Viskosität ( $\mu P$ )

$T_{c},P_{c}$ kritische Eigenschaften der Komponente (oder des Gemischs)

$T_{r}$ reduzierte Temperatur, $T/T_{c}$

$MM$ Molmasse (kg/kmol)



Im zweiten Schritt wird die experimentelle oder mit dem Lucas-Verfahren berechnete Viskosität mit dem Verfahren von *Jossi-Stiel-Thodos* korrigiert, um den Einfluss des Drucks zu berücksichtigen,



\[
\begin{eqnarray}
\left[\left(\eta-\eta_{0}\right)\left(\frac{T_{c}}{MM^{3}P_{c}^{4}}\right)^{1/6}+1\right]^{1/4} & = & 1.023+0.23364\rho_{r}+ \\
 & + & 0.58533\rho_{r}^{2}-0.40758\rho_{r}^{3}+0.093324\rho_{r}^{4},
\end{eqnarray}
\]








wobei

$\eta,\eta_{0}$ korrigierte Viskosität / mit dem Lucas-Verfahren berechnete Viskosität ( $\mu P$ )

$T_{c},P_{c}$ kritische Eigenschaften der Komponente

$\rho_{r}$ reduzierte Dichte, $\rho/\rho_{c}=V/V_{c}$

$MM$ Molmasse (kg/kmol)



Wenn die Dampfphase mehr als eine Komponente enthält, wird die Viskosität nach demselben Verfahren berechnet, wobei die benötigten Eigenschaften jedoch als molarer Mittelwert berechnet werden.

#### Oberflächenspannung

Wenn keine experimentellen Daten vorliegen, wird die Oberflächenspannung der Flüssigphase als molarer Mittelwert der Einzelspannungen der Komponenten berechnet, die mit der *Brock*-*Bird*-Gleichung ermittelt werden,



\[
\frac{\sigma}{P_{c}^{2/3}T_{c}^{1/3}}=\left(0.132\alpha_{c}-0.279\right)\left(1-T_{r}\right)^{11/9}
\]




\[
\alpha_{c}=0.9076\left[1+\frac{T_{br}\ln(P_{c}/1.01325)}{1-T_{br}}\right],
\]








wobei

$\sigma$ Oberflächenspannung (N/m)

$T_{c}$ kritische Temperatur (K)

$P_{c}$ kritischer Druck (Pa)

$T_{br}$ reduzierter Normalsiedepunkt, $T_{b}/T_{c}$



#### Isotherme Kompressibilität

Die isotherme Kompressibilität einer gegebenen Phase wird nach der thermodynamischen Definition berechnet:



\[
\beta=-\frac{1}{V}\frac{\partial V}{\partial P}
\]


Der obige Ausdruck wird mit den Zustandsgleichungen PR und SRK rigoros berechnet. Für die anderen Modelle wird eine numerische Näherung der Ableitung verwendet.

#### Kompressionsmodul

Das Kompressionsmodul einer Phase ist als Kehrwert der isothermen Kompressibilität definiert:



\[
K=\frac{1}{\beta}
\]

