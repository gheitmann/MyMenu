# Herkunft und Lizenz

Dieses Repository enthaelt einen Port fuer **MediaPortal 1.39** (x86 und x64).

* **Original:** siehe NOTICE
* **Lizenz des Originals:** keine Lizenzdatei im Original
* **Aenderungen hier:** Ziel-Framework auf .NET 4.7.2, Referenzen auf die
  1.39-Assemblies, Entfernen nicht mehr vorhandener Referenzen
  (`WindowPlugins`, `Microsoft.DirectX*`), Ersetzen von SVN-Platzhaltern
  (`$WCREV$`) in `AssemblyInfo.cs`, Abschalten der Build-Events, die eine
  SVN-/ILMerge-Kette voraussetzen.
* Der Originalcode steht unter der oben genannten Lizenz; diese Aenderungen
  werden unter derselben Lizenz weitergegeben.
