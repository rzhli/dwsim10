# Komponenten und Profile

Eine Komponente findet ihr Profil in der Datenbank über ihre CAS-Nummer oder über ihren Namen. Jede Komponente der Simulation braucht ein Profil. Wenn eine keines hat, bricht die Berechnung mit einer Meldung ab, die die Komponente nennt; entfernen Sie sie aus der Simulation oder verwenden Sie ein anderes Stoffdatenpaket.

Eine Komponente kann auch ihr eigenes Profil haben, das Vorrang vor der Datenbank hat. Ein Profil wird aus einer GAMESS-Ausgabedatei erstellt, die so erzeugt wird, wie LVPP seine eigenen erzeugt (die Anleitung steht im Repository der Datenbank), und über ein Skript in der Komponente gespeichert:

    DWSIM.Extensions.PropertyPackages.CosmoSac.SigmaProfileDatabase
        .ImportGamessOutput(compound, path)

