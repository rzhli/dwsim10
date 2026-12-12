# Viskosität

#### Lohrenz-Bray-Clark

Die Viskosität $\mu$ einer Phase ist die Viskosität $\mu^{*}$ des verdünnten Gases nach der Korrelation von Stiel und Thodos mit der Mischungsregel von Herning und Zipperer, plus ein Term in der reduzierten Dichte $\rho_{r}=\sum x_{i}v_{ci}/v$:


\[
\left[\left(\mu-\mu^{*}\right)\xi+10^{-4}\right]^{1/4}=a_{1}+a_{2}\rho_{r}+a_{3}\rho_{r}^{2}+a_{4}\rho_{r}^{3}+a_{5}\rho_{r}^{4},
\]


mit $\xi=T_{c}^{1/6}M^{-1/2}p_{c}^{-2/3}$ des Gemischs und den Koeffizienten 0.1023, 0.023364, 0.058533, $-$<!-- -->0.040758 und 0.0093324. Derselbe Ausdruck gilt für Gas und Flüssigkeit. Das Ergebnis hängt von der vierten Potenz eines Polynoms in der Dichte ab, daher reagiert es empfindlich auf die kritischen Volumina: Das kritische Volumen der schweren Fraktionen ist die naheliegende Variable für die Anpassung, und eine Anpassung hält es getrennt von dem kritischen Volumen, das die Wechselwirkungsparameter verwenden.

#### Korrespondierende Zustände

Das Modell von Pedersen und Fredenslund nimmt die Viskosität von Methan, dem Referenzfluid, bei einer korrespondierenden Temperatur und einem korrespondierenden Druck:


\[
\mu(T,p)=\left(\frac{T_{c,mix}}{T_{c0}}\right)^{-1/6}\left(\frac{p_{c,mix}}{p_{c0}}\right)^{2/3}\left(\frac{M_{mix}}{M_{0}}\right)^{1/2}\frac{\alpha_{mix}}{\alpha_{0}}\,\mu_{0}\!\left(T_{0},p_{0}\right),
\]




\[
T_{0}=T\,\frac{T_{c0}\,\alpha_{0}}{T_{c,mix}\,\alpha_{mix}},\qquad p_{0}=p\,\frac{p_{c0}\,\alpha_{0}}{p_{c,mix}\,\alpha_{mix}},
\]


wobei der Index 0 für Methan steht, die pseudokritischen Eigenschaften aus den Mischungsregeln der Autoren stammen und die Molmasse des Gemischs die schweren Komponenten über die Massen- und Zahlenmittel $M_{w}$ und $M_{n}$ gewichtet:


\[
M_{mix}=1.304\times10^{-4}\left(M_{w}^{2.303}-M_{n}^{2.303}\right)+M_{n}.
\]


Der Kopplungskoeffizient ist $\alpha=1+7.378\times10^{-3}\rho_{r}^{1.847}M^{0.5173}$, wobei $\rho_{r}$ die reduzierte Dichte von Methan im korrespondierenden Zustand ist. Die Viskosität von Methan ist die Korrelation von Hanley, Haynes und McCarty mit dem Tieftemperaturterm von Pedersen und Fredenslund, und seine Dichte stammt aus der Gleichung mit 32 Termen von McCarty. Der Koeffizient $1.304\times10^{-4}$ und der Exponent 2.303 sind die Anpassungsvariablen.

Das Modell braucht bei Ölen meist weniger Abstimmung als die Korrelation von Lohrenz-Bray-Clark. Bei Schwerölen fällt der korrespondierende Zustand von Methan unter dessen Erstarrungspunkt, und das Ergebnis ist dann eine Extrapolation.

