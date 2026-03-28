# Uczelniana Wypożyczalnia Sprzętu (C#)

## Opis projektu
Aplikacja konsolowa symulująca działanie wypożyczalni sprzętu dla studentów i pracowników uczelni. System pozwala na rejestrację urządzeń, wypożyczanie ich z uwzględnieniem limitów (2 dla studenta, 5 dla pracownika), zwroty oraz generowanie raportów. W przypadku opóźnień w zwrocie naliczane są kary zależne od wartości sprzętu oraz czasu opóźnienia.

## Architektura i decyzje projektowe

Projekt został podzielony na wyraźne warstwy i foldery (`Domain`, `Services`, `Exceptions`). Taki podział uznałem za sensowny, ponieważ oddziela czyste modele danych od logiki biznesowej i obsługi błędów, co ułatwia ewentualną rozbudowę programu. Każda klasa znajduje się w osobnym pliku dla zachowania porządku.

### Dbałość o kohezję i odpowiedzialność klas
Starałem się, aby klasy robiły tylko to, do czego zostały stworzone:
* Modele domenowe (np. `Rental`, `Device`) odpowiadają wyłącznie za przetrzymywanie stanu. Klasa `Rental` potrafi sprawdzić, czy jest przeterminowana (`IsOverdue`), ale sama nie wypisuje tego na ekran ani nie oblicza skomplikowanych kar.
* `RentalService` zajmuje się czystą logiką biznesową (sprawdzanie limitów, zmiana statusów sprzętu).
* `ReportService` to jedyne miejsce, które odpowiada za formatowanie danych i wypisywanie ich na konsolę.

### Dbałość o niski coupling (luźne sprzężenie)
* **Wstrzykiwanie zależności:** Zamiast tworzyć bazy danych wewnątrz serwisów, `RentalService` przyjmuje gotowe listy (`List<Device>`, `List<User>`, `List<Rental>`) przez konstruktor. Serwis nie jest sztywno powiązany z miejscem, z którego pochodzą dane.
* **Podejście do kar:** Logikę naliczania opłat za opóźnienie wydzieliłem do interfejsu `IPenaltyCalculator`. `RentalService` korzysta z tego interfejsu i zupełnie nie interesuje go matematyczny wzór na karę. Dzięki temu, jeśli w przyszłości regulamin uczelni się zmieni, wystarczy napisać nową klasę kalkulatora, bez dotykania głównego kodu serwisu.

### Dziedziczenie i Polimorfizm
Dziedziczenia użyłem wyłącznie tam, gdzie naturalnie to pasowało:
* Klasy `Laptop`, `Projector` i `Camera` dziedziczą po abstrakcyjnej klasie `Device`, współdzieląc wspólne cechy (ID, nazwa, status), ale definiując własne w metodzie `GetSpecificDetails()`.
* Limity wypożyczeń obsłużyłem polimorficznie – abstrakcyjna klasa `User` ma właściwość `MaxActiveRentals`, którą klasy `Student` i `Employee` po prostu nadpisują. Dzięki temu w `RentalService` nie ma brzydkich instrukcji `if (user is Student)...`.