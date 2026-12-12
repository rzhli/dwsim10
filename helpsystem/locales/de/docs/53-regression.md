# Regression

#### Zielfunktion

Die Anpassung minimiert die Summe der Quadrate der gewichteten Abweichungen,


\[
F=\sum_{k}\left[w_{k}\,\frac{y_{k}^{\mathrm{calc}}-y_{k}^{\mathrm{meas}}}{y_{\max}}\right]^{2},
\]


wobei $y_{\max}$ der größte Messwert der Spalte des Punktes ist. Die Division durch den größten Wert der Spalte verhindert, dass die Punkte nahe Null (die erste Flüssigkeit unterhalb eines Taupunkts, das letzte gelöste Gas) dominieren. Ein Messwert, den die Simulation nicht erzeugen kann, zählt als Abweichung von 100 %. Bei einem Gewicht von Null wird die Größe in den Ergebnissen angezeigt, ohne angepasst zu werden.

Ein neues Experiment beginnt mit dem Gewicht 5 für den Sättigungsdruck und 3 für die Dichten. Das Lösungs-Gas-Öl-Verhältnis, Bo und Bt einer Differenzialentgasung hängen vom Restöl der letzten Stufe ab, das das Labor am ungenauesten misst; wenn der Bericht es zulässt, passen Sie das Ölvolumen und das abgeführte Gas an, bezogen auf den Blasenpunkt, und setzen Sie diese drei auf Null.

#### Variablen

Wechselwirkungsparameter von Methan (Multiplikator):  
bewegt den Sättigungsdruck am stärksten.

Volumentranslation der schweren Fraktionen (Multiplikator):  
bewegt die Flüssigkeitsdichten, ohne das Phasengleichgewicht zu ändern.

Tc, pc und azentrischer Faktor der schweren Fraktionen (Multiplikatoren):  
ändern das Gleichgewicht und die Volumina gemeinsam.

Form der Verteilung des Schwerendes:  
verteilt das Schwerende zwischen leichten und schweren Fraktionen um. Das braucht ein Gaskondensat oft, um seinen Flüssigkeitsausfall zu treffen.

Molmasse des Schwerendes (Multiplikator):  
Die gemessene Molmasse eines C7+ kann um mehrere Prozent abweichen, und die Grenzen dieser Variablen sollten das widerspiegeln.

Viskosität (LBC): kritisches Volumen der schweren Fraktionen (Multiplikator):  
die übliche Variable, um gemessene Viskositäten mit der Korrelation von Lohrenz-Bray-Clark zu treffen. Sie ändert allein die Viskosität.

Viskosität (LBC): Koeffizienten 2 bis 5 (Multiplikatoren):  
die Koeffizienten des Polynoms der Korrelation. Sie sind untereinander und mit dem kritischen Volumen stark korreliert: Verwenden Sie ein oder zwei davon.

Viskosität (korrespondierende Zustände): Molmassenkoeffizient und Exponent (Multiplikatoren):  
die beiden Parameter der Molmasse des Gemischs im Modell von Pedersen.

Gemessene Viskositäten gehen nur dann in die Zielfunktion ein, wenn eine Variable des Viskositätsmodells angepasst wird, damit sie das Phasenverhalten nicht beeinflussen. Wenn nur Viskositätsvariablen angepasst werden, geht nichts anderes ein.

Die Minimierung ist ein Levenberg-Marquardt-Verfahren auf den mit ihren Grenzen skalierten Variablen. Die vorgeschlagenen Schritte passen zuerst den Sättigungsdruck mit dem Methan-Wechselwirkungsmultiplikator an, dann die Dichten mit der Volumentranslation, dann jede Größe mit diesen beiden und Tc und zuletzt die Viskositäten mit dem kritischen Volumen der schweren Fraktionen (Lohrenz-Bray-Clark) oder dem Molmassenkoeffizienten (korrespondierende Zustände).

#### Was die Anpassung berichtet

Nach einer Anpassung führt die Registerkarte Zusammenfassung die Empfindlichkeit der Daten gegenüber jeder Variablen und die Warnungen auf:

- eine Variable, die an einer ihrer Grenzen geendet hat;

- eine Variable, auf die die Daten nicht reagieren;

- zwei Variablen mit einer Korrelation über 0.95 im Betrag: Die Daten legen eine Kombination der beiden fest, und eine von ihnen sollte aus der Anpassung herausbleiben.

Passen Sie so wenige Variablen an, wie die Daten verlangen. Wenn zum Beispiel die Volumentranslation und der kritische Druck beide frei sind, trennen Dichtedaten die beiden selten.

