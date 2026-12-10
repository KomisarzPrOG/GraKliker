# Gra mobilna typu clicker

W pierwszej kolejności zadbaj o mechanikę gry! Użyj placeholderów dla tekstur gracza, potworów i broni np. kolorowe figury z painta.

### Założenia:

- [ ] klasa gracza 
- [ ] klasy potworów oparte o polimorfizm (min 2.)
- [ ] klasy broni oparte o polimorfizm (min 2.)
- [ ] losowość gry tj. zadawane obrażenia, celność trafień
- [ ] bieżąca aktualizacja interfejsu (np. hp)
- [ ] miejsce na logi (tj. informacja o turze) w postaci **CollectionView**

### Statystyki:

`gracz` - hp, siła

`potwor` - hp, siła uderzenia, szansa na unik

`bron` - obrażenia, mnożnik na typ potwora (standardowo 1.0) 

## Zadanie nr 1. Przygotuj diagram klas UML

<https://app.diagrams.net/>

![obraz.png](.attachments.7058/obraz.png)

### Rozgrywka:

- Program przydziela potwory według ustalonej kolejności
- Poziom trudności się zwiększa z każdym poziomem
- Komunikat po pokonaniu ostatniego przeciwnik

::: info
Zaproponuj sam balans gry tj. system odzyskiwania `hp` przez gracza lub wzrost siły broni na wyższych poziomach itp.

:::

# **Wymagania na oceny – Gra mobilna typu Clicker**

Ocena końcowa zależy od stopnia realizacji mechaniki gry, poprawności zastosowania programowania obiektowego oraz jakości interfejsu. Każdy kolejny poziom oceny rozszerza wymagania poprzedniego.

## **Ocena 2 – dopuszczająca**

- Utworzenie projektu aplikacji mobilnej.
- Przygotowanie podstawowego interfejsu gry.
- Utworzenie klasy `Gracz` zawierającej:
  - punkty życia (HP),
  - siłę ataku.
- Utworzenie przynajmniej jednej klasy potwora.
- Wyświetlanie podstawowych statystyk gracza i potwora.
- Możliwość zadawania obrażeń potworowi po naciśnięciu przycisku.
- Aktualizacja HP potwora po ataku.
- Zastosowanie `CollectionView` do wyświetlania historii walki.

## **Ocena 3 – dostateczna**

Wszystkie wymagania na ocenę 2 oraz:

- Utworzenie minimum dwóch klas potworów.
- Utworzenie klasy bazowej `Potwor`.
- Zastosowanie dziedziczenia w klasach potworów.
- Utworzenie minimum dwóch klas broni.
- Możliwość atakowania potworów z wykorzystaniem broni.
- Wprowadzenie losowości zadawanych obrażeń.
- Informacja o pokonaniu potwora.
- Automatyczne przejście do kolejnego przeciwnika.

## **Ocena 4 – dobra**

Wszystkie wymagania na ocenę 3 oraz:

- Zastosowanie polimorfizmu w klasach potworów.
- Zastosowanie polimorfizmu w klasach broni.
- Wprowadzenie różnych statystyk potworów:
  - HP,
  - siła uderzenia,
  - szansa na unik.
- Wprowadzenie różnych statystyk broni:
  - obrażenia,
  - mnożnik obrażeń dla określonego typu potwora.
- Uwzględnienie szansy na unik podczas ataku.
- Wprowadzenie losowej celności lub zmiennych obrażeń.
- Wyświetlanie bieżącego HP gracza i przeciwnika.
- Dodanie podstawowych komunikatów o przebiegu walki.

## **Ocena 5 – bardzo dobra**

Wszystkie wymagania na ocenę 4 oraz:

- Przygotowanie diagramu klas UML w diagrams.net.
- Implementacja kolejności pojawiania się przeciwników.
- Wprowadzenie systemu poziomów trudności.
- Zwiększanie statystyk przeciwników wraz z kolejnymi poziomami.
- Dodanie systemu odzyskiwania HP gracza, np. po pokonaniu przeciwnika.
- Obsługa sytuacji, w której HP gracza spadnie do zera.
- Zablokowanie możliwości atakowania po zakończeniu gry.
- Estetyczny i czytelny interfejs użytkownika.

## **Ocena 6 – celująca**

Wszystkie wymagania na ocenę 5 oraz:

- Rozbudowanie mechaniki gry o dodatkowe funkcjonalności, np.:
  - system ulepszania broni,
  - zdobywanie punktów doświadczenia,
  - system monet i zakupów,
  - możliwość wyboru broni,
  - dodatkowe umiejętności gracza,
  - przeciwnicy specjalni lub bossowie.
- Wprowadzenie dodatkowych efektów zależnych od typu broni lub potwora.
- Zastosowanie animacji ataków, obrażeń lub pokonania przeciwnika.
- Dodanie możliwości rozpoczęcia nowej rozgrywki bez ponownego uruchamiania aplikacji.
- Zachowanie poprawnej architektury aplikacji i czytelnego podziału odpowiedzialności pomiędzy klasy.
- Samodzielne zaprojektowanie i wdrożenie dodatkowej mechaniki, która realnie wpływa na rozgrywkę.

## **Zasady oceniania**

| Element                 | Wymaganie                                  |
|-------------------------|--------------------------------------------|
| Programowanie obiektowe | Dziedziczenie i polimorfizm                |
| Mechanika               | Walka, obrażenia, losowość                 |
| Interfejs               | Aktualizacja statystyk na bieżąco          |
| Kolekcje                | CollectionView – historia walki            |
| UML                     | Diagram klas                               |
| Rozgrywka               | Kolejność przeciwników i poziomy trudności |

**Ważne:**

- Ocena 2–3: podstawowa działająca gra.
- Ocena 4: poprawne zastosowanie programowania obiektowego i mechaniki walki.
- Ocena 5: kompletna gra zgodna z założeniami zadania.
- Ocena 6: własne pomysły i dodatkowe mechaniki wykraczające poza podstawowe wymagania.

**Zasada zaliczenia:** Sam interfejs graficzny bez działającej mechaniki walki nie spełnia wymagań na ocenę pozytywną.