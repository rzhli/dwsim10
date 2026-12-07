# Integration von TEA und LCA

#### Überblick

Die Erweiterung **TEA/LCA-Integration** (*TEA/LCA Integration*) bietet eine einheitliche Oberfläche für die Einstellungen und eine automatische Ausführung nach dem Lösen für die Erweiterungen TEA und LCA. Wenn sie aktiviert ist, werden die Analysen TEA und/oder LCA nach jeder Lösung des Fließbilds automatisch aufgerufen, sodass alle Ergebnisse ohne manuelles Eingreifen aktuell bleiben.

Die Integration ist über das Menü **Bearbeiten** (*Edit*) des Fließbildfensters unter **TEA/LCA-Integration $\rightarrow$ Einstellungen der TEA/LCA-Integration** (*TEA/LCA Integration Settings*) erreichbar.

#### Einstellungen

Der Dialog mit den Einstellungen ist in vier Bereiche unterteilt:

- **Automatische Ausführung nach dem Lösen des Fließbilds** (*Auto-Run After Flowsheet Solve*): einzelne Kontrollkästchen, um die automatische Ausführung von TEA und LCA nach jeder Berechnung des Fließbilds zu aktivieren oder zu deaktivieren.

- **Gemeinsame Parameter** (*Common Parameters*): Einstellungen, die TEA und LCA gemeinsam haben: Auswahl des Produktstroms, Betriebsstunden pro Jahr und Satz der Kohlenstoffsteuer.

- **TEA-Parameter** (*TEA Parameters*): Diskontsatz, Lebensdauer der Anlage, Steuersatz, Bauzeit, Anteil des Betriebskapitals, Abschreibungsjahre, Restwert, Verkaufspreis des Produkts und Jahresproduktion (kg/Jahr).

- **LCA-Parameter** (*LCA Parameters*): Menge der funktionellen Einheit, Systemgrenze, Allokationsmethode, Region des Strommixes und Schalter für den Einschluss von Emissionen (vorgelagert, direkt, Betriebsmittel).

Alle Einstellungen werden mit der Fließbilddatei gespeichert und automatisch wiederhergestellt, wenn das Fließbild erneut geöffnet wird.

#### ExtraProperties für Optimierung und Sensitivitätsanalyse {#sec:tealca_extraprops}

Wenn die automatische Ausführung aktiviert ist, aktualisiert jede Lösung des Fließbilds automatisch alle Leistungskennzahlen (KPIs) von TEA und LCA in den `ExtraProperties` des Fließbilds. Dadurch stehen sie als Zielfunktionen oder Nebenbedingungen in den eingebauten Werkzeugen für Optimierung und Sensitivitätsanalyse von DWSIM zur Verfügung.

###### In ExtraProperties geschriebene KPIs der TEA

Die folgenden Schlüssel werden nach jeder Lösung aktualisiert, wenn die automatische Ausführung der TEA aktiviert ist (die vollständige Liste steht in §[Programmierschnittstelle](18-techno-okonomische-analyse-tea.md#sec:tea_api)):







| **Schlüssel** | **Typische Verwendung** |
|:---|:---|
| `TEA_NPV_USD` | Zielfunktion (maximieren) |
| `TEA_IRR` | Zielfunktion (maximieren) |
| `TEA_PaybackPeriod_Years` | Nebenbedingung (minimieren) |
| `TEA_ROI` | Zielfunktion (maximieren) |
| `TEA_ProductionCost_PerKg` | Zielfunktion (minimieren) |
| `TEA_TotalCapitalInvestment_USD` | Nebenbedingung (Budgetgrenze) |
| `TEA_AnnualOperatingCosts_USD` | Nebenbedingung oder Sensitivitätsvariable |
| `TEA_AnnualRevenue_USD` | Sensitivitätsvariable |



###### In ExtraProperties geschriebene KPIs der LCA

Die folgenden Schlüssel werden nach jeder Lösung aktualisiert, wenn die automatische Ausführung der LCA aktiviert ist (die vollständige Liste steht in §[Programmierschnittstelle](19-okobilanz-lca.md#sec:lca_api)):







| **Schlüssel**    | **Typische Verwendung**                       |
|:-----------------|:----------------------------------------------|
| `LCA_GWP_PerFU`  | Zielfunktion (minimieren) oder Nebenbedingung |
| `LCA_GWP_Annual` | Nebenbedingung (Obergrenze der Emissionen)    |
| `LCA_AP_PerFU`   | Mehrzieloptimierung                           |
| `LCA_EP_PerFU`   | Mehrzieloptimierung                           |
| `LCA_ADP_PerFU`  | Kennzahl der Energieeffizienz                 |



###### Verwendung in der Optimierung von DWSIM

In den Werkzeugen für Sensitivitätsanalyse (emphSensitivity Analysis) oder Optimierung von DWSIM können diese `ExtraProperties`-Schlüssel als Zielvariablen herangezogen werden. Um zum Beispiel die Herstellkosten zu minimieren und dabei die Temperatur eines Reaktors zu variieren:

1.  Aktivieren Sie die automatische Ausführung der TEA in den Einstellungen der Integration.

2.  Legen Sie im Optimierungswerkzeug von DWSIM als Ziel die Minimierung von `TEA_ProductionCost_PerKg` fest.

3.  Fügen Sie Entscheidungsvariablen hinzu (z. B. Reaktortemperatur, Druck).

4.  Jede Iteration der Optimierung löst das Fließbild, was die automatische Ausführung der TEA auslöst und die KPIs aktualisiert, bevor der Optimierer sie liest.

Studien mit mehreren Zielen können KPIs aus TEA und LCA kombinieren: Wenn sowohl `TEA_ProductionCost_PerKg` als auch `LCA_GWP_PerFU` minimiert werden, lassen sich Pareto-optimale Entwürfe finden.

#### Zusammenspiel von TEA und LCA {#sec:tea_lca_interop}

Wenn beide Erweiterungen aktiv sind, arbeiten sie automatisch zusammen:

- Die Erweiterung TEA liest GWP-Werte aus den Ergebnissen der LCA, um eine Zeile “Carbon Tax” in der Aufschlüsselung des OPEX zu berechnen, wobei der vom Benutzer angegebene Preis für Kohlenstoff (\$/Tonne CO$_2$-eq) verwendet wird.

- Der Ökoeffizienz-Index in der Ergebniszusammenfassung der TEA verbindet die Herstellkosten der TEA mit dem Treibhauspotenzial der LCA (siehe §[Ökoeffizienz-Index](18-techno-okonomische-analyse-tea.md#sec:tea_ecoeff)).

Beide Erweiterungen funktionieren eigenständig. Die Funktionen für das Zusammenspiel sind nur verfügbar, wenn beide ausgeführt wurden.

