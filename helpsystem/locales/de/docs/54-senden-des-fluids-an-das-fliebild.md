# Senden des Fluids an das Fließbild

**An Fließbild senden** (*Send to flowsheet*) schreibt das Fluid des letzten Laufs oder der letzten Anpassung in das geöffnete Fließbild:

- Die definierten Komponenten werden zu Komponenten der Datenbank, und die Pseudokomponenten werden zu Erdöl-Pseudokomponenten, alle mit den kritischen Eigenschaften, azentrischen Faktoren und Molmassen des Fluids;

- ein Stoffdatenpaket mit der Zustandsgleichung der Studie, mit dem Tag `PVT Analysis`, erhält alle Wechselwirkungsparameter und die Volumentranslationen;

- ein Stoffstrom mit dem Tag `PVT fluid` erhält die Zusammensetzung bei der Lagerstättentemperatur und dem Sättigungsdruck.

Beim erneuten Senden werden dieselben Komponenten, dasselbe Paket und derselbe Strom aktualisiert. Der Flash-Algorithmus des Fließbildes wird nicht geändert. Ganz in der Nähe des kritischen Punkts des Fluids kann sich der Flash des Fließbildes von dem des Werkzeugs unterscheiden.

