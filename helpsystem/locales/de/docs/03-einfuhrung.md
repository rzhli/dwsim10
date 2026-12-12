# Einführung

Dieses Dokument ist ein umfassender Leitfaden für die Konfiguration, die Ausführung und die Analyse von stationären und dynamischen Prozesssimulationen in DWSIM. Der Inhalt folgt dem typischen Ablauf einer Simulation: Sie wählen thermodynamische Modelle, legen die Topologie des Fließbildes fest, geben die Betriebsbedingungen vor, lösen das Gleichungssystem und interpretieren die Ergebnisse. Jeder Schritt wird mit kommentierten Screenshots und ausführlichen Beschreibungen der betreffenden Elemente der Benutzeroberfläche erläutert.

DWSIM hat zwei grafische Benutzeroberflächen: die Klassische Oberfläche (*Classic UI*) und die Plattformübergreifende Oberfläche (*Cross-Platform UI*).

- Die Klassische Oberfläche basiert auf der grafischen Klassenbibliothek **Windows Forms** ([link](https://en.wikipedia.org/wiki/Windows_Forms)), der ursprünglichen Oberfläche, die seit den ersten Versionen von DWSIM verwendet wird. Weil Windows Forms ein natives Windows-Toolkit ist, steht diese Oberfläche nur unter Microsoft Windows zur Verfügung.




![Klassische Oberfläche unter Windows 10 + .NET Framework 4.8.](images/screens100/15.png)

*Klassische Oberfläche unter Windows 10 + .NET Framework 4.8.*



- Die Plattformübergreifende Oberfläche basiert auf **Avalonia** ([link](https://avaloniaui.net/)), einem plattformübergreifenden UI-Framework für .NET, das unter Windows, Linux und macOS auf x64- und ARM64-Prozessoren läuft. Anders als bei einem Toolkit-Wrapper greift Avalonia nicht auf die Steuerelemente des Betriebssystems zurück: Jedes Steuerelement wird von Avalonia selbst auf einer *Skia*-Zeichenfläche ([link](https://skia.org/)) gezeichnet, also mit derselben Grafikbibliothek, die DWSIM bereits zum Zeichnen des Fließbildes verwendet. Deshalb sieht die Oberfläche auf allen drei Betriebssystemen gleich aus und verhält sich gleich, und dieses Handbuch beschreibt sie nur einmal.

Bis DWSIM 9 basierte die Plattformübergreifende Oberfläche auf Eto.Forms und wurde unter Windows über WPF, unter Linux über GTK und unter macOS über Cocoa dargestellt. DWSIM 10 ersetzt diese Schicht durch Avalonia. Dadurch hat sich die Anordnung der Fenster geändert, denn Simulationen sind jetzt Dokumente mit Registerkarten in einer einzigen andockbaren Shell und keine getrennten Fenster der obersten Ebene mehr, und die verbliebenen Funktionslücken gegenüber der Klassischen Oberfläche wurden geschlossen.

Unter Windows sind beide Oberflächen installiert und Sie können jede von ihnen verwenden, wobei sich standardmäßig die Klassische Oberfläche öffnet. Unter Linux und macOS ist die Plattformübergreifende Oberfläche die einzige verfügbare Oberfläche. Sie wird als eigenständige Anwendung ausgeliefert: Die .NET-Laufzeitumgebung ist enthalten, sodass weder Mono noch eine separate Installation einer Laufzeitumgebung erforderlich ist.

