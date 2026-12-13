# Seitenkorrektur für die installierte AP25-Testfassung

Die Fotos vom 13.12. zeigen bei Sadie einen Streifen am oberen Rücken und bei Sigfier einen Keil über der Hüfte. Die Plattenform bei Sigfier entspricht Female_east. Thin erhielt zusätzlich eine kleine Reserve am Rücken (bis 5 px). Die bestehenden Seitenbilder wurden horizontal lokal gestreckt, ohne die Höhe zu ändern. West ist die Spiegelung. Male, Hulk, Nord, Süd, Helm, Inventar, separate Embleme, DLLs und Spielregeln bleiben bytegleich zum jeweiligen Eingabepaket.

Mit Python und Pillow: `python tools/sidefit/finalize.py ORIGINAL.zip AUSGABE.zip`. Akzeptiert nur die geprüften finalen AP25- oder AP26-Testpakete mit identischer Rüstung. Die CI-Basis allein enthält historische Grafiken und ist keine Installation. Das Overlay ist getrennt gespeichert. Der Finalizer prüft alle 29 Hashes und erlaubt genau drei PNG-Änderungen plus Hashmanifest.

`check.py` prüft die Zeilenkonturen der lokalen 1.7.5028-Referenzen Naked, ShirtBasic und ShirtButton (Alpha ab 128, auf 256 Pixel übertragen) in vier Größen. Orange im Vergleich markiert die darunterliegende Referenz. Thin zeigte offline bereits vorher keinen Überstand. Ingame-Nachprüfung der korrigierten Fassung, abweichende Fremdmod-Kleidung und visuelle 1.6-Prüfung offen.
