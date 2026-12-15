# Scareware

**Das ist nur ein Fake-Virus, kein richtiger.** Für YouTuber oder einfach nur so zum Austesten. Er macht nichts kaputt, er erschreckt dich nur.

## So machst du ihn weg

| Tasten | Was passiert |
| --- | --- |
| **Esc** (einmal) | Sofort weg |
| **Umschalt + W** | Sofort weg |

Wenn du nichts drückst, hört er nach einer Minute von selbst auf.

## Was passiert?

1. Immer mehr Warnfenster tauchen auf.
2. Dein PC hängt sich auf, dann schmilzt der Bildschirm, die Farben drehen sich um und alles verzerrt sich.
3. Ein Absturz kommt, und ein Terminal tut so, als würde es Dateien löschen.
4. Was dann kommt, musst du selbst sehen.

> **Achtung:** enthält einen Jumpscare, einen **sehr lauten** Schrei und flackernde Bilder. Mit Kopfhörern vorher leiser drehen. Nicht starten, wenn du Epilepsie oder Herzprobleme hast.

## Ist das wirklich harmlos?

Ja. Der ganze Code steht in [Scareware.cs](Scareware.cs) und [Show.cs](Show.cs). Das Programm

- löscht und verändert keine Dateien (die Dateinamen in der Show sind erfunden)
- geht nicht ins Internet
- startet nicht automatisch mit Windows
- braucht keine Admin-Rechte
- macht ein Bildschirmfoto für den Glitch-Effekt, das nur im Arbeitsspeicher bleibt

Vor dem Start zeigt es ein Fenster mit den Tasten und fragt, ob du wirklich starten willst.

## Starten

Du brauchst nur Windows 10 oder 11.

1. Lade dieses Projekt herunter und entpacke es.
2. Doppelklick auf `build.bat`. Das baut `Scareware.exe`.
3. Doppelklick auf `Scareware.exe`.

## Eigenes Monster

Leg ein Bild mit dem Namen `monster.png` neben `Scareware.exe`, dann nimmt er das statt dem eingebauten Gesicht.

Bitte nur auf deinem eigenen PC starten oder bei Leuten, die Bescheid wissen.
