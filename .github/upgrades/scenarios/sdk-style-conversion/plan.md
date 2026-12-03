# SDK-Style-Projektkonvertierung

## Overview

**Target**: `Tiremind/Tiremind.Desktop/Tiremind.Desktop.csproj`
**Scope**: Ein einzelnes Avalonia-Desktopprojekt, das bereits SDK-Style verwendet.

Die Bewertung hat ergeben, dass keine Konvertierung erforderlich ist. Die Aufgabe dokumentiert die Validierung und ordnet den Visual-Studio-Startfehler als Startprojekt-/Debugkonfigurationsproblem ein.

## Tasks

### 01-validate-sdk-style: SDK-Style-Format validieren

Prüfe, dass das Zielprojekt bereits SDK-Style verwendet, unverändert bleibt und erfolgreich gebaut wird. Dokumentiere außerdem die erforderliche Visual-Studio-Startkonfiguration.

**Done when**: Das Projekt verwendet weiterhin `<Project Sdk="Microsoft.NET.Sdk">`, `net10.0` bleibt unverändert, der Build ist erfolgreich und es wurden keine Projekt- oder Quellcodeänderungen vorgenommen.
