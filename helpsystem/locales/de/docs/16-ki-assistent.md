# KI-Assistent

#### Überblick

Der DWSIM-KI-Assistent ist eine in DWSIM integrierte Schnittstelle der künstlichen Intelligenz, mit der Benutzer in natürlicher Sprache mit ihren Prozesssimulationen interagieren können. Der Assistent beruht auf großen Sprachmodellen (LLMs) und kennt den aktuellen Zustand des geöffneten Fließbildes (Ströme, Grundoperationen, Zusammensetzungen und thermodynamische Bedingungen). Er kann Fragen beantworten, Parameter ändern, den Löser ausführen und professionelle Berichte erstellen, und zwar alles über eine Chat-Oberfläche, die im Hauptfenster von DWSIM erreichbar ist.




![DWSIM-KI-Assistent.](images/screens100/a11.png)

*DWSIM-KI-Assistent.*



#### LLM-Backends

Der Assistent unterstützt mehrere KI-Anbieter, zwischen denen zur Laufzeit gewechselt werden kann, ohne die Anwendung neu zu starten. Die Backends sind in zwei Gruppen gegliedert:

**Lokale Backends** (die gesamte Inferenz läuft auf dem Rechner des Benutzers, sodass keine Daten an externe Server gesendet werden):

- **Ollama**: kostenloser Open-Source-Modellausführer. Der Assistent erkennt den GPU-Speicher automatisch und empfiehlt Modelle, von leichtgewichtigen Modellen mit weniger als 1 Mrd. Parametern (nur CPU) bis zu Modellen mit 32 Mrd. Parametern, die mindestens 14 GB VRAM benötigen.

- **LM Studio**: beliebte lokale LLM-Engine mit grafischer Oberfläche (Standardport 1234). Der Assistent kann Modelle über die REST-API von LM Studio auflisten, herunterladen, laden und entladen.

- **llama.cpp (llama-server)**: leistungsstarke Inferenz-Engine. Der Assistent enthält einen **mitgelieferten (eingebetteten) llama-server**, der im Einstellungsfenster automatisch heruntergeladen und gestartet werden kann, ohne dass eine externe Installation erforderlich ist. Alternativ können sich Benutzer mit einer externen llama-server-Instanz verbinden. GGUF-Modelldateien können über den eingebauten Katalog direkt von Hugging Face heruntergeladen werden.

**Cloud-Backends** (erfordern einen API-Schlüssel oder Zugangsdaten):

- **OpenAI**: die Serien GPT-4.1, GPT-4o, o3 und o4-mini.

- **Anthropic Claude**: claude-sonnet-4-6, claude-opus-4-6, claude-haiku-4-5.

- **Google Gemini**: gemini-3-pro, gemini-3-flash, gemini-3-flash-lite.

- **AWS Bedrock**: verwendet die Converse-API und unterstützt die Modellfamilien Claude, Nova, Llama und Mistral.

- **Azure OpenAI**: erfordert eine gültige Lizenz DWSIM Premium Supporter und ein bereits konfiguriertes Azure-Deployment.

- **Custom Endpoint**: jeder OpenAI-kompatible Endpunkt, etwa vLLM oder NVIDIA NIM.




![Lokale LLMs mit Ollama.](images/screens100/06.png)

*Lokale LLMs mit Ollama.*






![Einstellungen für cloudbasierte LLMs.](images/screens100/07.png)

*Einstellungen für cloudbasierte LLMs.*



##### Einrichtung von Ollama für lokale KI (Offline-Modus)

###### Was ist Ollama?

Ollama ist ein kostenloses Open-Source-Werkzeug, mit dem Sie große Sprachmodelle (LLMs) vollständig auf Ihrem eigenen Rechner ausführen können, ohne Internetverbindung, ohne API-Schlüssel und ohne dass Daten an externe Server gesendet werden. Wenn Ollama im DWSIM-Assistenten als aktives Backend konfiguriert ist, findet die gesamte KI-Verarbeitung lokal statt: Die Daten Ihres Fließbildes, Ihre Eingaben und die Antworten verlassen Ihren Rechner nie. Deshalb ist Ollama die empfohlene Wahl für Benutzer, die in abgeschotteten Umgebungen (Air-Gap) oder mit vertraulichen Prozessdaten arbeiten oder die einfach auf Cloud-Dienste verzichten möchten.

###### Schritt 1: Ollama installieren

1.  Öffnen Sie einen Webbrowser und gehen Sie zu **https://ollama.com**.

2.  Klicken Sie auf **Herunterladen** (*Download*) und wählen Sie das Installationsprogramm für Ihr Betriebssystem (Windows, macOS oder Linux).

3.  Führen Sie das Installationsprogramm aus und folgen Sie den Anweisungen auf dem Bildschirm. Bei der Installation ist keine besondere Konfiguration erforderlich.

4.  Nach der Installation läuft Ollama automatisch als Hintergrunddienst. Standardmäßig lauscht es auf **http://localhost:11434**.

Um zu prüfen, ob Ollama läuft, öffnen Sie ein Terminal (unter Windows die Eingabeaufforderung oder PowerShell) und führen Sie Folgendes aus:

    ollama list

Wenn Ollama korrekt läuft, zeigt dieser Befehl alle Modelle an, die Sie bereits heruntergeladen haben (bei einer frischen Installation kann die Liste leer sein).

###### Schritt 2: Ein Modell herunterladen

Ollama benötigt mindestens ein heruntergeladenes Modell, bevor es Anfragen verarbeiten kann. Der DWSIM-Assistent funktioniert mit jedem Modell, das Tool Calling (Funktionsaufrufe) unterstützt. Die empfohlenen Modelle und ihre Hardwareanforderungen sind unten aufgeführt.

Um ein Modell herunterzuladen, öffnen Sie ein Terminal und führen Sie Folgendes aus:

    ollama pull <model-name>

Zum Beispiel:

    ollama pull qwen3.5:4b

Der Download kann je nach Ihrer Internetverbindung und der Größe des Modells mehrere Minuten dauern.

###### Empfohlene Modelle

Die folgenden Modelle werden offiziell unterstützt und mit dem DWSIM-Assistenten getestet. Modelle, die GPU-Beschleunigung unterstützen, laufen deutlich schneller, wenn eine kompatible NVIDIA- oder AMD-GPU verfügbar ist.



<a id="tab:ollama-models"></a>



| **Modell** | **Größe** | **Min. RAM** | **Min. VRAM** | **Hinweise** |
|:---|:--:|:--:|:--:|:---|
| `qwen3.5:0.8b` | $\sim$<!-- -->500 MB | 2 GB | 1 GB (optional) | Extrem leicht; läuft auf jeder Hardware, auch auf alten Laptops |
| `qwen3:1.7b` | $\sim$<!-- -->1.1 GB | 4 GB | 2 GB (optional) | Leichtgewichtiges Qwen3 mit nativem Tool Calling |
| `qwen3.5:2b` | $\sim$<!-- -->1.5 GB | 4 GB | 2 GB (optional) | Leicht und schnell auf der CPU |
| `ministral-3:3b` | $\sim$<!-- -->2 GB | 4 GB | 2 GB (optional) | Kompaktes Mistral, schnell |
| `qwen3.5:4b` | $\sim$<!-- -->2.3 GB | 8 GB | 4 GB (optional) | **Standard**: läuft auch nur mit der CPU gut; für die meisten Benutzer ein guter Kompromiss |
| `qwen3:4b` | $\sim$<!-- -->2.6 GB | 8 GB | 4 GB (optional) | Natives Tool Calling, 4 Milliarden Parameter |
| `mistral:7b` | $\sim$<!-- -->4 GB | 8 GB | 6 GB (optional) | Solides Allzweckmodell |
| `qwen3:8b` | $\sim$<!-- -->5 GB | 8 GB | 6 GB (optional) | Vielseitiges Qwen3, gute Qualität |
| `qwen3.5:8b` | $\sim$<!-- -->5 GB | 8 GB | 6 GB (optional) | Gutes Verhältnis von Geschwindigkeit und Qualität |
| `llama3.1:8b` | $\sim$<!-- -->5 GB | 8 GB | 6 GB (optional) | Llama 3.1 für den allgemeinen Gebrauch |
| `qwen3:14b` | $\sim$<!-- -->9 GB | 16 GB | 10 GB (erforderlich) | Hohe Qualität; erfordert eine dedizierte GPU |
| `qwen3:32b` | $\sim$<!-- -->20 GB | 32 GB | 20 GB (erforderlich) | Hervorragende Qualität; erfordert eine leistungsstarke GPU |

Tabelle 1: Empfohlene Ollama-Modelle für den DWSIM-Assistenten



**Hinweis:** Modelle, die mit „GPU optional“ gekennzeichnet sind, können nur mit der CPU und dem Arbeitsspeicher des Systems laufen, antworten dann aber langsamer. Modelle, die mit „GPU erforderlich“ gekennzeichnet sind, sind ohne eine kompatible GPU unpraktikabel langsam.

Wenn Sie nicht sicher sind, welches Modell Sie wählen sollen, ist `qwen3.5:4b` für die meisten Computer ein guter Ausgangspunkt. Benutzer mit einer dedizierten NVIDIA-GPU und 8 GB oder mehr VRAM erreichen mit `qwen3:8b` oder `qwen3.5:8b` spürbar bessere Leistung.

###### Schritt 3: DWSIM-Assistenten konfigurieren

Sobald Ollama installiert und ein Modell heruntergeladen ist:

1.  Öffnen Sie DWSIM und starten Sie den KI-Assistenten (über das Menü **Extras** oder die Schaltfläche des Assistenten in der Symbolleiste).

2.  Öffnen Sie im Fenster des Assistenten den Bereich **Einstellungen**.

3.  Wechseln Sie auf die Registerkarte **Allgemein**.

4.  Wählen Sie unter **Active Backend** den Eintrag **Local (Ollama)**.

5.  Die Modellauswahl füllt sich automatisch mit allen Modellen, die Sie installiert haben. Wählen Sie das Modell, das Sie in Schritt 2 heruntergeladen haben.

6.  Klicken Sie auf **Save Settings**.

Der Assistent verwendet nun Ihre lokale Ollama-Installation für alle KI-Anfragen.

###### Den Ollama-Port ändern {#den-ollama-port-ändern-.unnumbered}

Wenn Sie Ollama so konfiguriert haben, dass es auf einem anderen Port als dem Standardport 11434 läuft (zum Beispiel, um Konflikte mit anderer Software zu vermeiden), können Sie den Port auf der Registerkarte Ollama des Einstellungsbereichs ändern. Geben Sie die gewünschte Portnummer im Feld **Ollama Port** ein und klicken Sie auf **Save Settings**.

###### Modellverwaltung innerhalb von DWSIM

Die Registerkarte **Ollama** im Einstellungsbereich enthält einen eingebauten Modellmanager, mit dem Sie Modelle herunterladen, installieren und entfernen können, ohne DWSIM zu verlassen. Der Manager zeigt alle unterstützten Modelle mit ihrer Downloadgröße, ihrem Speicherbedarf und der Angabe, ob sie bereits installiert sind. Außerdem erkennt er den verfügbaren VRAM Ihrer GPU automatisch und hebt hervor, welche Modelle mit Ihrer Hardware kompatibel sind. Um ein Modell zu installieren, klicken Sie einfach auf die Schaltfläche „Install“ neben seinem Namen. Um ein Modell zu entfernen und Speicherplatz freizugeben, klicken Sie auf „Remove“.

###### Fehlerbehebung

###### Der Assistent zeigt „Server not running“ an oder kann keine Verbindung herstellen. {#der-assistent-zeigt-server-not-running-an-oder-kann-keine-verbindung-herstellen.-.unnumbered}

Prüfen Sie, ob Ollama läuft, indem Sie ein Terminal öffnen und `ollama list` ausführen. Wenn der Befehl nicht erkannt wird, installieren Sie Ollama neu. Wenn der Befehl funktioniert, DWSIM aber weiterhin keine Verbindung herstellen kann, prüfen Sie, ob eine Firewall oder Antivirensoftware den Port 11434 blockiert.

###### Das Modell antwortet sehr langsam. {#das-modell-antwortet-sehr-langsam.-.unnumbered}

Das ist normal, wenn nur die CPU verwendet wird. Laden Sie gegebenenfalls ein kleineres Modell wie `qwen3.5:0.8b` oder `qwen3.5:2b` herunter, oder wechseln Sie auf einen Computer mit einer kompatiblen GPU.

###### In der Modellauswahl erscheinen keine Modelle. {#in-der-modellauswahl-erscheinen-keine-modelle.-.unnumbered}

Mindestens ein Modell muss über\
`ollama pull <model-name>`\
heruntergeladen worden sein, bevor es in DWSIM erscheint. Der Modellmanager auf der Registerkarte Ollama der Einstellungen kann ebenfalls verwendet werden, um Modelle direkt zu installieren.

###### Ich erhalte eine Fehlermeldung, dass Tool Calling nicht unterstützt wird. {#ich-erhalte-eine-fehlermeldung-dass-tool-calling-nicht-unterstützt-wird.-.unnumbered}

Einige wenige Ollama-Modelle unterstützen die Funktion Tool Calling nicht, die der DWSIM-Assistent benötigt. Verwenden Sie eines der Modelle aus der Tabelle oben, für die alle geprüft ist, dass sie diese Fähigkeit unterstützen.

##### Einrichtung von LM Studio für lokale KI

LM Studio ist eine kostenlose Desktop-Anwendung mit grafischer Oberfläche, mit der sich lokale LLMs ausführen lassen. So verwenden Sie es mit dem DWSIM-Assistenten:

1.  Laden Sie LM Studio von **https://lmstudio.ai** herunter und installieren Sie es.

2.  Öffnen Sie LM Studio, laden Sie ein Modell aus dem eingebauten Katalog herunter und laden Sie es in den Speicher.

3.  Stellen Sie sicher, dass der lokale Server läuft (LM Studio startet ihn automatisch auf Port 1234).

4.  Öffnen Sie im DWSIM-Assistenten **Einstellungen → LM Studio**, prüfen Sie den Port, wählen Sie das geladene Modell und klicken Sie auf **Speichern**.

5.  Setzen Sie das aktive Backend auf der Registerkarte „General“ auf **LM Studio**.

Die Registerkarte LM Studio enthält einen Modellmanager, der verfügbare Modelle auflisten, neue herunterladen und Modelle direkt in DWSIM laden und entladen kann.

##### Einrichtung von llama.cpp (llama-server) für lokale KI {#einrichtung-von-llama.cpp-llama-server-für-lokale-ki}

llama.cpp ist eine leistungsstarke Inferenz-Engine in C/C++, die Modelle im GGUF-Format ausführt. Der DWSIM-Assistent bietet zwei Möglichkeiten, sie zu verwenden:

###### Option A: Eingebetteter Server (empfohlen)

Der Assistent kann die Binärdatei von llama-server und ein empfohlenes Modell automatisch herunterladen und den Serverprozess anschließend intern verwalten:

1.  Öffnen Sie **Einstellungen → llama.cpp**.

2.  Klicken Sie im Abschnitt **Embedded Server** auf **Download llama-server**, wenn die Binärdatei noch nicht vorhanden ist. Die richtige Version für Ihr Betriebssystem (Windows, Linux oder macOS) und Ihre GPU-Architektur wird automatisch ausgewählt.

3.  Klicken Sie auf **Download Recommended Model**, um ein kompaktes GGUF-Modell von Hugging Face zu laden.

4.  Wählen Sie das heruntergeladene Modell und klicken Sie auf **Start Server**.

5.  Setzen Sie das aktive Backend auf der Registerkarte „General“ auf **llama.cpp**.

Erweiterte Einstellungen (GPU-Schichten, Kontextgröße, Port) können Sie im aufklappbaren Bereich anpassen, bevor Sie den Server starten.

###### Option B: Externer Server

Wenn bereits eine llama-server- oder llamafile-Instanz extern läuft:

1.  Starten Sie llama-server mit dem Schalter `--jinja` (für Tool Calling erforderlich).

2.  Legen Sie unter **Einstellungen → llama.cpp** den Port (Standard 8080) und das GGUF-Verzeichnis fest.

3.  Wählen Sie das aktive Modell und klicken Sie auf **Speichern**.

Die Registerkarte llama.cpp enthält außerdem einen GGUF-Modellkatalog, mit dem Sie Modelle von Hugging Face direkt in das konfigurierte Modellverzeichnis herunterladen können.

#### Interaktion mit dem Fließbild

Der Assistent hat direkten Lese- und Schreibzugriff auf die aktive Simulation. Er kann eine vollständige Übersicht aller Objekte des Fließbildes abrufen, die Eigenschaften einzelner Ströme und Grundoperationen abfragen, Temperaturen, Drücke, Molenströme und Zusammensetzungen ändern, Stoffströmen chemische Komponenten hinzufügen und den DWSIM-Löser starten, und zwar alles im Rahmen eines Gesprächs in natürlicher Sprache. Ergebnisse und Änderungen sind sofort im geöffneten Fließbild zu sehen. Wenn der Benutzer eine Frage zur Leistung des Prozesses stellt (etwa zu Umsätzen, Ausbeuten, Reinheiten oder Energiebilanzen), fragt der Assistent die Daten des Fließbildes direkt ab, statt sich auf allgemeines Wissen zu stützen, sodass die Antworten immer auf dem aktuellen Zustand der Simulation beruhen.

#### Berichterstellung

Der Assistent kann professionelle Prozessberichte als Klartext (TXT), als PDF und im Format Microsoft Word (DOCX) exportieren. Die Berichte enthalten eine vollständige Übersicht aller Stoffströme (Temperatur, Druck, Mol- und Massenströme, Zusammensetzungen, Enthalpie, Entropie und Dampfanteil), alle Parameter und Dimensionierungsdaten der Grundoperationen, Leistungskennzahlen des Prozesses, Schätzungen des Energieverbrauchs, Optimierungsvorschläge sowie einen Abschnitt zur Kostenschätzung, der die Investitionskosten (CAPEX), die Betriebskosten (OPEX) und die jährlichen Gesamtkosten (TAC) umfasst. Außerdem kann ein PNG-Bildschirmfoto des Fließbildes (PFD) direkt exportiert werden.

#### Integration von Anlagendaten

Optional lässt sich der Assistent in OSIsoft/AVEVA PI Data Archive und in OPC-UA-Server integrieren, sodass Benutzer Echtzeit- und historische Anlagendaten als Teil ihres Simulationsablaufs abfragen können. Die PI-Integration unterstützt die Tag-Suche, Echtzeit-Momentaufnahmen, archivierte und interpolierte Zeitreihen sowie statistische Zusammenfassungen (Mittelwert, Minimum, Maximum, Standardabweichung). Die OPC-UA-Integration unterstützt das Durchsuchen von Knoten, das Lesen von Echtzeitwerten, den Abruf historischer Daten und die rekursive Knotensuche. Diese Integrationen werden nur aktiviert, wenn der Benutzer in seiner Anfrage ausdrücklich PI oder OPC UA erwähnt, und sie stören normale Simulationsabfragen nicht.

#### Konfiguration und Einstellungen

Alle Einstellungen sind über den eingebauten Einstellungsbereich erreichbar, der in zehn Registerkarten gegliedert ist:

- **General**: aktives Backend, Sprache und Modellauswahl.

- **Ollama**: Port, Modell und eingebauter Modellmanager (Herunterladen / Installieren / Entfernen).

- **LM Studio**: Port, aktives Modell und Modellmanager (Herunterladen, Laden/Entladen).

- **llama.cpp**: eingebetteter Server (automatischer Download der Binärdatei und des empfohlenen Modells), Port, aktives Modell, GGUF-Verzeichnis und Modellkatalog für den Download von Hugging Face.

- **Cloud APIs**: API-Schlüssel für OpenAI, Anthropic Claude, Google Gemini, AWS Bedrock und benutzerdefinierte Endpunkte.

- **License**: Zugangsdaten für DWSIM Premium Supporter, um Azure GPT und den Fließbild-Entwurfsmodus freizuschalten.

- **PI SDK**: Hostname des PI-Data-Archive-Servers und Windows-Zugangsdaten.

- **OPC UA**: URL des OPC-UA-Servers, Zugangsdaten und Sicherheitsrichtlinie.

- **Certificates**: CA-Bundle und Clientzertifikate für Unternehmensumgebungen mit internen Zertifizierungsstellen.

- **Erweitert** (*Advanced*): Token-Schätzung, Berichtsformatierung, Datenweitergabe, Skriptausführung, Komprimierung von Prompts und der Nur-Lokal-Modus (Privacy-Firewall).

Das aktive Backend und das Modell können jederzeit geändert werden. Die Oberfläche ist in zwölf Sprachen verfügbar: Englisch, Portugiesisch (pt-BR), Spanisch, Chinesisch, Französisch, Deutsch, Russisch, Arabisch, Hindi, Japanisch, Koreanisch und Italienisch.

#### MCP-Werkzeugerweiterungen

Fortgeschrittene Benutzer können die Fähigkeiten des Assistenten erweitern, indem sie externe Werkzeuge über das Model Context Protocol (MCP) anbinden, denselben offenen Standard, den Claude Desktop verwendet. Wenn Benutzer die Konfigurationsdatei mcp_servers.json bearbeiten, können sie den Assistenten mit jedem MCP-kompatiblen Server verbinden (etwa mit Datenbankanbindungen, Websuchwerkzeugen, Dateisystemzugriff oder eigenen unternehmensinternen Werkzeugen), und diese Werkzeuge stehen dem LLM dann während des Gesprächs automatisch zur Verfügung.

#### AWS-Bedrock-Backend

AWS Bedrock wird als vollständig streamendes Backend über die Converse-API unterstützt. Dadurch kann der Assistent jedes auf Bedrock verfügbare Modell verwenden, darunter Claude (Anthropic), Nova (Amazon), Llama (Meta) und Mistral, ohne dass eine lokale Infrastruktur betrieben werden muss. Die Authentifizierung verwendet die üblichen AWS-Zugangsdaten: eine Access Key ID und einen Secret Access Key, die auf der Registerkarte Cloud APIs eingegeben werden, oder die Standardkette der Zugangsdaten (IAM-Rollen auf EC2, ECS-Task-Rollen oder Umgebungsvariablen). Die AWS-Region ist standardmäßig **us-east-1**, kann aber in den Einstellungen geändert werden. Bedrock ist eine gute Wahl für Unternehmensteams, die bereits ein AWS-Konto haben und die API-Schlüssel einzelner Anbieter nicht verwalten möchten.

#### Google-Gemini-Backend

Der Assistent unterstützt Google-Gemini-Modelle über den OpenAI-kompatiblen Endpunkt. Es stehen drei Modellstufen zur Verfügung: **gemini-3-pro** (am leistungsfähigsten, am besten für komplexes Schlussfolgern), **gemini-3-flash** (schnell und effizient, Standard) und **gemini-3-flash-lite** (am schnellsten und am günstigsten). Um Gemini zu verwenden, geben Sie auf der Registerkarte Cloud APIs einen Google-AI-API-Schlüssel ein und wählen Sie das gewünschte Modell.

#### Wissensdatenbank (RAG)

Der Assistent enthält ein eingebautes RAG-System (Retrieval-Augmented Generation), das eine lokale Wissensdatenbank durchsucht, bevor es Fragen beantwortet, die fachspezifische Daten erfordern. Die Dokumente liegen im Verzeichnis `knowledge/` neben der ausführbaren Datei des Servers (oder im Quellbaum, wenn aus dem Quellcode gestartet wird). Die Wissensdatenbank wird mit vorbereitetem Referenzmaterial ausgeliefert, das physikalische und chemische Stoffeigenschaften, Regeln zur Dimensionierung von Apparaten, thermodynamische Korrelationen, Sicherheitsgrenzwerte und IronPython-Skriptbeispiele abdeckt.

Wenn der Benutzer eine Sachfrage zu Prozessdaten stellt, ruft der Assistent automatisch das Werkzeug `dwsim_search_knowledge` auf, das eine nach BM25 gerankte Suche über alle Dateien `.md` und `.txt` im Wissensverzeichnis durchführt und die relevantesten Textstellen zurückgibt. Dadurch beruhen die Antworten auf kuratierten Referenzdaten und nicht allein auf den Trainingsdaten des LLM. Benutzer können die Wissensdatenbank erweitern, indem sie eigene Markdown- oder Textdateien in den Ordner `knowledge/` legen. Der Assistent indiziert sie beim Start automatisch.

#### Dateianhänge

Die Chat-Oberfläche unterstützt Dateianhänge. Benutzer können Bilder, Dokumente oder andere Dateien an ihre Nachrichten anhängen, indem sie im Eingabebereich auf die Schaltfläche für Anhänge klicken. Angehängte Dateien werden als Chips mit Dateiname und Größe angezeigt, und ihr Inhalt wird in die Anfrage an das LLM aufgenommen, damit der Assistent in seiner Antwort darauf Bezug nehmen kann. Die Funktion zur Token-Schätzung (siehe Erweiterte Einstellungen) berücksichtigt die Größe der Anhänge, wenn sie die Gesamtkosten der Anfrage berechnet.

#### Verwaltung von SSL-/TLS-Zertifikaten

Für Organisationen, die Unternehmens-Proxys, interne Zertifizierungsstellen oder die gegenseitige TLS-Authentifizierung (mTLS) verwenden, bietet der Assistent im Einstellungsbereich eine eigene Registerkarte **Certificates**. Es stehen drei Felder zur Verfügung:

- **CA Bundle** (`.pem` / `.crt`): Pfad zu einer PEM-Datei mit vertrauenswürdigen CA-Zertifikaten. Erforderlich, wenn das Netzwerk einen Unternehmens-Proxy oder eine interne CA verwendet.

- **Client Certificate** (`.pem` / `.crt`): Pfad zu einer PEM-Datei mit dem Clientzertifikat. Erforderlich für Server, die gegenseitiges TLS erzwingen.

- **Client Private Key** (`.pem` / `.key`): Pfad zum privaten Schlüssel des Clientzertifikats. Kann weggelassen werden, wenn der Schlüssel in der Datei des Clientzertifikats eingebettet ist.

Jedes Feld hat eine Schaltfläche **Durchsuchen** (*Browse*), die einen systemeigenen Dialog zur Dateiauswahl öffnet. Nach dem Speichern werden alle MCP-Serververbindungen (SSE- und HTTP-Transporte) und ausgehende API-Aufrufe automatisch mit den neuen Zertifikaten neu konfiguriert. Außerdem werden die Umgebungsvariablen `SSL_CERT_FILE`, `REQUESTS_CA_BUNDLE` und `NODE_EXTRA_CA_CERTS` gesetzt, sodass jeder Kindprozess die Zertifikatskonfiguration erbt. Die Schaltfläche **Test Certificates** prüft, ob die konfigurierten Dateien korrekt geladen werden können.

#### Fließbild-Entwurfsmodus

Der Fließbild-Entwurfsmodus ist ein besonderer Betriebsmodus, in dem der Assistent anhand von Anweisungen in natürlicher Sprache vollständige Prozessfließbilder von Grund auf erstellen, ändern und optimieren kann. Er wird automatisch aktiviert, wenn der Benutzer den Assistenten bittet, ein neues Fließbild zu entwerfen, zu erstellen, aufzubauen oder zu optimieren, sofern eine gültige Lizenz DWSIM Premium Supporter aktiv ist. In diesem Modus hat der Assistent Zugriff auf zusätzliche Werkzeuge: `dwsim_build_flowsheet` (um Grundoperationen hinzuzufügen und zu verbinden), `dwsim_clear_flowsheet` (um die Simulation zurückzusetzen), `dwsim_add_section` (um das PFD in logische Anlagenabschnitte zu gliedern) und `dwsim_solve_and_score` (um das Fließbild zu lösen und seine Wirtschaftlichkeit mit Schätzungen für CAPEX und OPEX auf Grundlage der CEPCI-Kostenkorrelationen zu bewerten). Der Assistent arbeitet iterativ: Er baut das Fließbild schrittweise auf und stimmt es ab, löst es nach jeder Änderung und passt Parameter an, bis die vorgegebenen Entwurfsziele erreicht sind.

#### Erweiterte Einstellungen

Die Registerkarte **Erweitert** (*Advanced*) im Einstellungsbereich bietet über sechs Schalter eine feine Kontrolle über das Verhalten des Assistenten:

- **Confirm before sending**: Wenn diese Option aktiviert ist, erscheint vor dem Senden jeder Nachricht an das LLM ein Dialog mit der geschätzten Anzahl an Tokens und einer Aufschlüsselung der Kosten, sodass der Benutzer die Anfrage prüfen oder abbrechen kann.

- **Normalise AI response formatting**: entfernt die Tags `<think>` (die bei der Gedankenkette mancher Modelle entstehen) und vereinheitlicht Aufzählungspunkte und Überschriften in exportierten Berichten. Standardmäßig aktiviert.

- **Share anonymized conversation data**: Schalter zur freiwilligen Teilnahme, der anonymisierte Gesprächsprotokolle an die Supabase-Instanz des Entwicklungsteams sendet, um den Assistenten zu verbessern. Standardmäßig deaktiviert.

- **Enable IronPython script execution**: erlaubt dem Assistenten, über das Werkzeug `generic_script` beliebige IronPython-Skripte in DWSIM auszuführen. Aus Sicherheitsgründen standardmäßig deaktiviert. Sollte nur aktiviert werden, wenn der Benutzer den übermittelten Prompts vertraut.

- **Compact prompts**: verkürzt Werkzeugbeschreibungen, kürzt übergroße Werkzeugergebnisse und fasst ältere Gesprächsrunden zusammen, damit die Anfragen innerhalb der Token-Grenzen pro Aufruf bleiben. Standardmäßig aktiviert. Wenn Sie diesen Schalter deaktivieren, wird der vollständige unkomprimierte Kontext gesendet, der bei langen Gesprächen das Kontextfenster des Modells überschreiten kann.

- **Local-Only Mode (privacy firewall)**: Wenn diese Option aktiviert ist, blockiert sie jede ausgehende Internetkommunikation auf der Anwendungsebene. Es sind nur lokale Backends (Ollama, LM Studio, llama.cpp) erlaubt. Die Telemetrie an Supabase wird unterdrückt, die Lizenzprüfung wird übersprungen, und Aufrufe von Cloud-APIs werden abgelehnt. Ein Schild-Symbol in der Sitzungsleiste zeigt an, dass der Modus aktiv ist. Das ist die stärkste Datenschutzgarantie, die der Assistent bietet: Keine Daten verlassen den Rechner des Benutzers. Ideal für abgeschottete Umgebungen, sensible Prozesse oder Benutzer, die den Datenfluss vollständig kontrollieren möchten. Standardmäßig deaktiviert.

#### Chatverlauf und Protokollierung

Der Assistent protokolliert alle Gespräche lokal im JSONL-Format im Verzeichnis `logs/`. Dabei werden zwei Dateien geführt: `conversations.jsonl` (enthält jede Benutzernachricht, jede Antwort des Assistenten und jedes Paar aus Werkzeugaufruf und Ergebnis) und `feedback.jsonl` (enthält alle Bewertungen, die der Benutzer zu einzelnen Antworten abgegeben hat). Die lokale Protokollierung ist immer aktiv und funktioniert vollständig offline. Wenn der Schalter zur Datenweitergabe auf der Registerkarte Erweitert aktiviert ist, werden die Protokolle zusätzlich mit einer Supabase-Cloud-Datenbank synchronisiert. Das geschieht nur auf freiwilliger Basis und ist standardmäßig deaktiviert.

