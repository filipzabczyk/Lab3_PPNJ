# Projekt przedstawia aplikację pogodową napisaną w języku C# z wykorzystaniem zewnętrznego API oraz bazy danych SQLite. Projekt realizowany w celach laboratorium Platform programistycznych .NET i Java.

## Został zrealizowany w dwóch częściach:

- aplikacja konsolowa,
- obsługa bazy danych z użyciem Entity Framework Core.

## Opis działania:

Program pobiera dane pogodowe dla wskazanego miasta z API OpenWeather, a następnie zapisuje je do lokalnej bazy danych SQLite.  
Jeżeli dane dla danego miasta zostały już pobrane tego samego dnia, program nie wysyła ponownego zapytania do API, tylko odczytuje dane zapisane wcześniej w bazie.

Program umożliwia:
- pobranie pogody dla miasta,
- zapis danych do bazy,
- wyświetlenie wszystkich rekordów,
- sortowanie rekordów po temperaturze,
- filtrowanie rekordów po wilgotności,
- usuwanie wszystkich rekordów.

## Struktura projektu

### Modele API:
- `WeatherResponse` – reprezentuje odpowiedź z API,
- `MainData` – przechowuje temperaturę i wilgotność,
- `WeatherData` – przechowuje opis pogody.

### Modele bazy danych:
- `City` – reprezentuje miasto,
- `WeatherRecord` – reprezentuje pojedynczy zapis pogody dla miasta.

### Obsługa API:
- `APITest` – odpowiada za wysłanie zapytania do OpenWeather API, pobranie odpowiedzi i deserializację JSON.

### Obsługa bazy danych:
- `WeatherDbContext` – kontekst bazy danych Entity Framework, odpowiada za połączenie z bazą SQLite i mapowanie tabel.

### Główna logika programu:
- `Program` – zawiera menu aplikacji oraz logikę pobierania, zapisu, filtrowania, sortowania i usuwania danych.

## Relacje w bazie danych

Projekt wykorzystuje relację:
- jedno miasto (`City`) → wiele rekordów pogodowych (`WeatherRecord`)

Dzięki temu możliwe jest przechowywanie wielu zapisów pogody dla jednego miasta.


## Jak działa algorytm programu

1. Użytkownik wybiera opcję z menu.
2. Po wybraniu pobrania pogody podaje nazwę miasta.
3. Program sprawdza w bazie, czy dane dla tego miasta istnieją już dla bieżącego dnia.
4. Jeśli nie:
   - pobiera dane z API,
   - deserializuje JSON do obiektów,
   - zapisuje dane do bazy.
5. Jeśli tak:
   - odczytuje dane z bazy,
   - wyświetla je bez ponownego pobierania z API.

## Jak uruchomić

1. Otworzyć projekt `Lab3_PPNJ`
2. Upewnić się, że zainstalowane są pakiety:
   - `Microsoft.EntityFrameworkCore`
   - `Microsoft.EntityFrameworkCore.Sqlite`
   - `Microsoft.EntityFrameworkCore.Tools`
3. Uruchomić projekt jako aplikację konsolową
4. Wybrać jedną z opcji w menu

## Dostępne opcje programu

1. Pobierz pogodę dla miasta  
2. Wyświetl wszystkie zapisane rekordy  
3. Pokaż rekordy posortowane po temperaturze  
4. Pokaż rekordy z wilgotnością powyżej 70%  
5. Usuń wszystkie rekordy  
0. Wyjście  

## Technologie:

- C#
- .NET 8
- OpenWeather API
- Entity Framework Core
- SQLite
