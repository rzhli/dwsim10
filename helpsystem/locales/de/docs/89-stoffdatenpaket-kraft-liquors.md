# Stoffdatenpaket Kraft Liquors

Das Paket baut auf der Aktivitätskoeffizienten-Basis von DWSIM auf, wie Sugar Solutions. Die gelösten Feststoffe einer Lauge werden nach ihrem Trockengehalt zusammengefasst.

#### Rollen der Komponenten {#rollen-der-komponenten-.unnumbered}

- **Wasser**.

- **Gelöste Feststoffe:** die Salze der Elektrolytdatenbank, die Pseudokomponenten *Pulp* und *Sugar* und jede Komponente, die oberhalb von 800 K siedet. Sie fallen nicht aus, sodass sie in der Lauge oder in der geschmolzenen Schmelze bleiben.

- **Feststoffe:** Holz, Zellstoff und Kalk sowie die Calciumsalze des Kalkschlamms. Sie sind erzwungene Feststoffe.

- **Flüchtige Komponenten:** alles Übrige (Methanol, die reduzierten Schwefelgase, Luft und Rauchgas), mit NRTL untereinander und mit Wasser.

#### Wasseraktivität und Siedepunktserhöhung {#wasseraktivität-und-siedepunktserhöhung-.unnumbered}

Der Trockengehalt $S$ ist die Masse der gelösten Feststoffe im Verhältnis zum Wasser und den gelösten Feststoffen der Flüssigkeit. Die Wasseraktivität ist diejenige, die den Normalsiedepunkt der Lauge auf die atmosphärische Siedepunktserhöhung der Korrelation setzt, und sie wird mit der partiellen Excess-Enthalpie von Wasser (Gibbs-Helmholtz) auf andere Temperaturen übertragen:



\[
\ln a_{w}(T)=\ln\frac{101325}{P^{sat}_{w}(T_{b})}+\frac{\bar{h}^{E}_{w}}{R}\left(\frac{1}{T}-\frac{1}{T_{b}}\right),\qquad T_{b}=373.124+\Delta T_{b}(S)
\]


Zwei Korrelationen für die Siedepunktserhöhung stehen zur Verfügung. **Eukalyptus** (*Eucalyptus*), die Standardeinstellung, ist die Korrelation von Ferreira et al. \[9\] für E.-globulus-Lauge bis 72 % Feststoffe, mit $X=S/(1-S)$:



\[
\Delta T_{b}=7.454\,X\quad(S<0.43),\qquad\Delta T_{b}=3.231+3.148\,X\quad(S\geq0.43)
\]


**Generic** ist $\Delta T_{b}=BPR_{50}\cdot9.1\,S/(8.1-7.1\,S)$ \[10\], mit standardmäßig $BPR_{50}=7.5$ K.

#### Enthalpie und andere Eigenschaften {#enthalpie-und-andere-eigenschaften-.unnumbered}

- **Wärmekapazität und Enthalpie:** die Form des Berichts IR3 von Fricke et al. \[8\], angepasst an die 32 Enthalpien seiner Tabelle 2 (10 bis 80 % Feststoffe, 45 bis 120 °C, rms 0.52 kJ/kg), mit $t$ in °C und $x$ als Massenanteil der Feststoffe:


\[
c_{p}=c_{p,w}(1-x)+(1.5420+0.009850\,t)\,x+(2.5611-0.047927\,t)(1-x)\,x^{2.5638}
\]


  Die Verdünnungswärme bis zur unendlichen Verdünnung bei 80 °C beträgt $Q(x)=222.23\,x-84.29\,x^{2}+43.34\,x^{3}$ kJ/kg Feststoffe, und die Excess-Enthalpie der Lauge ist $x\,(Q(x)-Q(1))$ bei 80 °C plus die Excess-Wärmekapazität, integriert ab 80 °C.

- **Dichte:** $\rho_{25}=997+649\,S$ (Frederick) bis 60 % Feststoffe und ein zweiter Abschnitt, der darüber an Karlsson et al. \[11\] angepasst ist, mit dem Temperaturfaktor von Frederick.

- **Viskosität:** $\ln(\mu/\mu_{w})=(6.6359\,S-14.8325\,S^{2}+25.5113\,S^{3})\left(1+1.3625\,(373.15/T-1)\right)$, angepasst an Karlsson et al. \[11\] und Clay \[10\]. Die Viskosität von Schwarzlauge schwankt von Werk zu Werk stark, sodass das Paket einen Viskositätsfaktor hat, um eine gemessene Lauge zu treffen.

- **Wärmeleitfähigkeit und Oberflächenspannung:** Clay \[10\] und Ferreira et al.

Die Einstellungen des Pakets (Korrelation der Siedepunktserhöhung, $BPR_{50}$ und der Viskositätsfaktor) werden im Fenster Analyse von Zellstoffströmen (*Pulp Stream Analysis*) bearbeitet.

#### Was zu erwarten ist {#was-zu-erwarten-ist-2-.unnumbered}







| Größe | Paket | Referenz |
|:---|:--:|:--:|
| Siedepunktserhöhung bei 1 atm, 15 bis 72 % Feststoffe | innerhalb von 0.02 K | \[9\] |
| Siedepunktserhöhung, generische Tabelle | innerhalb von 0.04 K | \[10\] |
| Dichte, 44 bis 85 % Feststoffe, 110 bis 175 °C | innerhalb von 1.4 % | \[11\] |
| Wärmekapazität bei 50 und 65 % Feststoffen, 104 °C | innerhalb von 1.3 und 3.2 % | IFRF |
| Enthalpieanstieg von 80 auf 100 °C, 20 bis 80 % Feststoffe | innerhalb von 0.4 kJ/kg | \[8\] |



