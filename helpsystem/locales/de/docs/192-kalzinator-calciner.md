# Kalzinator (*Calciner*)

Der Kalzinator ist der Vorkalzinator mit seinem Zyklon. Das Mehl aus dem Vorwärmer kalziniert im Ofengas und in der Tertiärluft, in der der Brennstoff des Kalzinators verbrennt.

**Spezifikation:** Der Benutzer legt den Kalzinationsgrad des heißen Mehls fest, den Anteil seines Calciums, der kein Carbonat mehr ist (standardmäßig 94 %). Der Block kalziniert, was das Mehl und der Staub noch tragen, bis zu diesem Grad. Ein Anteil des eintretenden Carbonats würde ihn überschreiten, weil der Staub, der aus dem Zyklon des Kalzinators aufsteigt, Kalk in das Mehl zurückbringt. Die anderen Carbonate und Kaolinit zersetzen sich, und ein festgelegter Anteil des freien Siliciumdioxids kann Belit bilden.

**Wärmebilanz:** Im Standardmodus schreibt der Block den Brennstoffstrom, der die Austrittstemperatur hält (die Wärmebilanz ist bei festen Reaktionen linear im Brennstoffstrom); im anderen Modus nimmt er den Brennstoffstrom und bestimmt die Temperatur. Wenn der Luft für den Brennstoff weniger als die Hälfte des benötigten Sauerstoffs fehlt, schreibt der Block seine Austritte trotzdem, warnt im Fließbild und gibt das Defizit an, sodass ein Recycle durch einen Zustand mit Mangel laufen kann; ein größeres Defizit hält ihn an.

