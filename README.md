# Behaviour Tree NPC

## Steuerung

| Taste                                | Funktion                           |
| ------------------------------------ | ---------------------------------- |
| **W, A, S, D**                       | Charakter bewegen                  |
| **Leertaste**                        | Springen                           |
| **E**                                | Mit Objekten und NPCs interagieren |
| **J**                                | Questliste öffnen                  |
| **Pfeil nach oben**                  | Nach oben schauen                  |
| **Pfeil nach unten**                 | Nach unten schauen                 |
| **Linke Maustaste / Touchpad-Klick** | Angreifen                          |
| **ESC**                              | Spiel pausieren                    |

## Bekannte Probleme

### Pause-Menü

Die Pause-Funktion ist derzeit noch nicht vollständig funktionsfähig. Der Pause-Button funktioniert aktuell nicht korrekt, da mehrere UI-Panels übereinander liegen. 

### Prompt
Der Convai Prompt befindet sich im ConvaiContextProvider bei >Scripts > NPC> Villagers. ConvaiNPC OnEnable(), OnDisable(), InitializeComponents(),InitializePlayerInteractionManager() wurden für das Projekt angepasst.

### Angriffssystem

Angriffe werden über die linke Maustaste ausgelöst. Die Funktion wurde mit dem Touchpad getestet und sollte auch mit einer normalen Maus funktionieren.

### Spielbare Quests

Aktuell sind nur 3 Quests spielbar, weitere können nicht abgeschlossen werden.

### Limited Convai Anfragen

Convai Dialogue ist im Monat auf eine bestimmte Anzahl (50?)beschränkt.

### Achtung!

In alter Präsentation ist von Eventgetriebenen Entscheidungen die Rede, um genau zu sein sind es aber vor allem state-driven Entscheidungen mit Polling und State Changes. Einige Mechaniken können als ereignisgesteuert betrachtet werden, da bestimmte Spielereignisse wie Questfortschritt oder Gegnerangriffe Zustände verändern, die anschließend von den Behaviour Trees ausgewertet werden.

## Versionsverwaltung

Das Projekt wurde ursprünglich mit GitHub Desktop verwaltet und auf GitHub hochgeladen.

Für die Abgabe wurde das Repository zusätzlich auf GitLab hochgeladen. Es ist möglich, dass das GitLab-Repository nicht den aktuellsten Stand des Projekts enthält.
