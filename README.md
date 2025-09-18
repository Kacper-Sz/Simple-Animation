# Symulacja Ruchu i Wybuchów Figur

Aplikacja Windows Forms, w której kolorowe kulki i trójkąty odbijają się lub zamieniają w animowane wybuchy przy dotknięciu krawędzi. Trzy różne animacje wybuchu są wybierane losowo. Można wstrzymywać/wznawiać symulację oraz zapisywać i wczytywać jej stan z pliku tekstowego.

## Zdjęcia

![Bounce](./images/bounce.png)

![Crash](./images/crash.png)

## Funkcje

- 3 zestawy animacji wybuchu (type1, type2, type3) wybierane losowo przy każdym wybuchu.
- 2 tryby pracy:
  - Odbijanie (Bounce) – obiekty odbijają się w oknie.
  - Wybuchy (Crash) – obiekty znikają, a w ich miejscu odtwarzana jest losowa animacja wybuchu.
- Start/Stop – sterowanie odtwarzaniem symulacji.
- Zapis i wczytanie stanu do/z pliku tekstowego (przykład poniżej).
- Płynne odświeżanie ~60 FPS (timer 17 ms).
- Automatyczne dopasowanie obiektów do zmiany rozmiaru okna.


## Struktura projektu

| Plik | Opis |
|------|------|
| `zajecia/Program.cs` | Punkt wejścia aplikacji; inicjalizacja i uruchomienie `Form1`. |
| `zajecia/Form1.cs` | Główna logika interfejsu i symulacji: rysowanie w `PictureBox`, timer (~60 FPS), tryby Odbijanie/Wybuchy, Start/Stop, Zapis/Wczytaj, dopasowanie do rozmiaru okna. |
| `zajecia/Form1.Designer.cs` | Automatycznie generowany projekt graficzny formularza Windows Forms (kontrolki i układ). |
| `zajecia/Form1.resx` | Zasoby formularza (ustawienia/teksty). |
| `zajecia/Animacja.cs` | Obsługa animacji wybuchów: ładowanie klatek z `klatki/type1..3`, obliczanie pozycji, odtwarzanie i zakończenie. |
| `zajecia/IObiekty.cs` | Interfejs obiektów sceny (rysowanie, aktualizacja, dopasowanie do rozmiaru, serializacja pomocnicza, pozycja/rozmiar). |
| `zajecia/Kulka.cs` | Implementacja `IObiekty` – kula: ruch, odbijanie/wybuch, rysowanie wypełnionego koła, zapis/odczyt. |
| `zajecia/Trojkat.cs` | Implementacja `IObiekty` – trójkąt: ruch, odbijanie/wybuch, rysowanie krawędzi, zapis/odczyt. |
| `zajecia/SaveLoad.cs` | Zapis/odczyt stanu do pliku tekstowego przy użyciu refleksji i atrybutów `Description` (format „opis# wartość”). |
| `zajecia/zajecia.csproj` | Konfiguracja projektu .NET (`net8.0-windows`, `UseWindowsForms`). |
| `zajecia.sln` | Plik rozwiązania Visual Studio. |

### Zasoby graficzne
3 różne animacje wybuchu:
- `klatki/type1` – 4 klatki animacji
- `klatki/type2` – 10 klatek animacji
- `klatki/type3` – 7 klatek animacji

## Format pliku zapisu

Plik jest zwykłym tekstem. Każdy obiekt zaczyna się od nazwy typu (`Kulka` lub `Trojkat`), następnie pary „opis# wartość”, a na końcu linia `End`.

Poniżej przykład zapisanego jednego stanu obiektu:


```
Kulka
predkosc x# 4
predkosc vy# -4
kolor# Color [A=255, R=181, G=67, B=5]
polozenie x# 152
polozenie y# 190
rozmiar# 25
szerokosc# 594
wysokosc# 444
End
```

---