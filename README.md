# PasswordValidator (C#)

Ein einfacher Passwort-Validator in C#, der mehrere Regeln prüft und bei Verstößen eine eigene Exception mit einer Liste von Fehlermeldungen wirft.

## Features
- Mindestlänge
- Großbuchstabe(n) / Kleinbuchstabe(n)
- Ziffer(n)
- Sonderzeichen
- Keine Whitespaces
- Zusätzliche Regeln je nach Implementierung (z. B. keine Triple-Zeichen, keine verbotenen Wörter)

## Dateien
- `Program.cs` – Beispiel-Ausführung
- `PasswordValidator.cs` – Regel-Logik
- `PasswordException.cs` – Custom Exception (Fehlerliste)
- `Password.csproj` – Projektdatei

## Start
Voraussetzung: .NET SDK installiert

```bash
dotnet run