# Werkzeuge der dynamischen Simulation

#### Bedienfeldmodus

Der Bedienfeldmodus (*Control Panel Mode*) setzt das Fließbild auf schreibgeschützt und muss verwendet werden, wenn ein Zeitplan im Echtzeitmodus läuft. In diesem Fall können die Werte von Variablen über Eingabefelder geändert werden. Sie können auch einige Parameter des PID-Reglers (*PID Controller*) ändern, indem Sie im Fließbild auf sein Symbol klicken.




![Ein Fließbild, das im dynamischen Modus „Bedienfeld“ (Echtzeit) läuft.](images/screens60/cpmode.png)

*Ein Fließbild, das im dynamischen Modus „Bedienfeld“ (Echtzeit) läuft.*



#### PID-Reglerabstimmung

Das Werkzeug „PID-Reglerabstimmung“ (*PID Controller Tuning*) kann verwendet werden, um die Parameter (Kp, Ki und Kd) eines oder mehrerer PID-Regler (*PID Controllers*) abzustimmen. Es verwendet einen numerischen Optimierer (Simplex), um die PID-Parameter zu bestimmen, die die Summe der Fehlerquadrate (PV - SP) über einen gesamten Lauf des Zeitplans minimieren.




![Werkzeug zur Abstimmung von PID-Reglern](images/screens60/pidtuning.png)

*Werkzeug zur Abstimmung von PID-Reglern*



