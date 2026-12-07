# Einführung

Dynamische Prozessmodelle unterscheiden sich von stationären Modellen darin, dass sie zeitabhängiges Verhalten erfassen können. Der Unterschied geht über das bloße Hinzufügen einer Zeitdimension hinaus: Dynamische Modelle enthalten Akkumulationsterme für Stoff und Energie, die Dynamik von Regelkreisen und den Inhalt der Apparate, sodass sie den tatsächlichen Anlagenbetrieb realistischer abbilden.

Während die stationäre Analyse hauptsächlich für die Auslegung von Prozessfließbildern verwendet wird, in der Regel um Stoff- und Energiebilanzen und ungefähre Apparategrößen oder auch Stromeigenschaften zu bestimmen, eröffnet die Fähigkeit dynamischer Modelle, das transiente Verhalten abzubilden, ganz neue Anwendungsmöglichkeiten. Typische Anwendungen dynamischer Modelle sind die folgenden:

- Analyse des transienten Verhaltens, einschließlich des Verhaltens beim Anfahren, Abfahren und bei Laständerungen;

- Analyse und Entwurf regelungstechnischer Konzepte (d. h. PID-Regelung);

- Entwurf optimaler Fahrweisen, zum Beispiel um den Übergang zwischen Produktsorten zu optimieren;

- Entwurf von Chargenprozessen;

- Entwurf kontinuierlicher Prozesse, die von Natur aus dynamisch sind;

- Anpassung von Daten aus nicht stationärem Betrieb, zum Beispiel aus dynamischen Experimenten, die wesentlich mehr Informationen enthalten als stationäre Experimente, oder Schätzung von Prozessparametern aus transienten Anlagendaten;

- Sicherheitsanalyse;

- Bestandsführung und Abgleich von Anlagendaten;

- Online- oder Offline-Neuschätzung von Parametern, um wichtige Betriebsparameter zu bestimmen;

- Online-Soft-Sensing;

- Operatortraining.

Die dynamische Simulation ist rechenaufwendiger und mathematisch komplexer als die stationäre Analyse. Konzeptionell kann man sie als eine Folge quasistationärer Auswertungen zu diskreten Zeitschritten betrachten, bei der die Zustandsvariablen in jedem Schritt entsprechend den aufgelaufenen Stoff- und Energieänderungen aktualisiert werden.

Das dynamische Modell verwendet dieselben Stoffdatenpakete wie das stationäre Modell und simuliert das Verhalten des chemischen Systems auf ähnliche Weise. Dagegen verwendet das dynamische Modell einen anderen Satz von Erhaltungsgleichungen, die zeitliche Änderungen berücksichtigen.

Die Gleichungen für die Stoff-, Energie- und Zusammensetzungsbilanzen enthalten einen zusätzlichen Akkumulationsterm (Volumen), der nach der Zeit abgeleitet wird. Mit einer numerischen Integration wird das Prozessverhalten zu aufeinanderfolgenden Zeitschritten bestimmt. Je kleiner der Schritt ist, desto genauer stimmt die berechnete Lösung mit der analytischen Lösung überein. Dieser Gewinn an Genauigkeit wird jedoch durch die zusätzliche Rechenzeit aufgewogen, die nötig ist, um dieselbe reale Zeitspanne zu simulieren. Einen vernünftigen Kompromiss erreicht man, wenn man die größtmögliche Schrittweite verwendet, bei der eine akzeptable Genauigkeit erhalten bleibt, ohne dass die Rechnung instabil wird.

In DWSIM übernimmt der **Dynamik-Manager** (*Dynamics Manager*) die dynamische Modellierung. Zu den Komponenten der dynamischen Modellierung gehören **Ereignisse** (*Events*) und **Ereignissätze** (*Event Sets*), **Ursache-Wirkungs-Matrizen** (*Cause-and-Effect Matrices*), **Integratoren** (*Integrators*), **Überwachte Variablen** (*Monitored Variables*) und **Zeitpläne** (*Schedules*).

