
# Procedural Maze Game

## Projekta apraksts

Procedural Maze Game ir 2D labirinta spēle, kas izveidota Godot 4 vidē, izmantojot C# programmēšanas valodu.

Spēlētāja uzdevums ir pārvietoties pa nejauši ģenerētiem labirintiem, savākt kristālus, izvairīties no slazdiem un sasniegt zaļo izeju, lai pārietu uz nākamo līmeni.

## Spēles mērķis

- Sasniegt labirinta izeju.
- Savākt pēc iespējas vairāk kristālu.
- Izvairīties no slazdiem.
- Pabeigt pēc iespējas vairāk līmeņu.
- Uzkrāt pieredzes punktus (XP).

## Vadība

| Taustiņš | Funkcija |
|---|---|
| W / ↑ | Pārvietoties uz augšu |
| S / ↓ | Pārvietoties uz leju |
| A / ← | Pārvietoties pa kreisi |
| D / → | Pārvietoties pa labi |
| R | Sākt jaunu mēģinājumu pēc zaudējuma |

## Spēles funkcionalitāte

### Labirinta ģenerēšana
Katrs līmenis tiek ģenerēts automātiski. Labirintam ir sākuma punkts un izeja.

### Kristāli
Spēlētājs var savākt kristālus. Katrs kristāls dod 15 XP.

### Slazdi
Labirintā ir slazdi, no kuriem spēlētājam jāizvairās. Saskaroties ar slazdu, tiek zaudēta viena dzīvība.

### Līmeņi
Sasniedzot zaļo izeju, spēlētājs pāriet uz nākamo līmeni un saņem 25 XP.

### Dzīvības
Spēlētājam sākumā ir 3 dzīvības. Kad visas dzīvības ir zaudētas, mēģinājums beidzas.

### Progress un saglabāšana
Spēle saglabā:
- Kopējos XP.
- Rekorda līmeni.
- Pabeigto mēģinājumu skaitu.

Dati tiek saglabāti JSON formātā.

## Projekta struktūra

- `MazeGame.cs` – galvenā spēles loģika.
- `MazeGenerator.cs` – labirinta ģenerēšana.
- `Player.cs` – spēlētāja kustība.
- `SaveManager.cs` – spēles datu saglabāšana un ielāde.
- `ISaveable.cs` – saglabāšanas interfeiss.
- `PlayerProfile.cs` – spēlētāja profila dati.
- `ModuleInfo.cs` – moduļa informācija.
- `Benchmark.cs` – veiktspējas pārbaude.
- `FileDemo.cs` – failu darbības demonstrācija.
- `MazeDemo.cs` – labirinta demonstrācija.

## Izmantotās tehnoloģijas

- Godot Engine 4
- C#
- .NET
- JSON datu formāts

## Izmantotās programmēšanas tēmas

Projektā izmantotas šādas programmēšanas iespējas:

- Objektorientētā programmēšana.
- Klases un objekti.
- Interfeisi.
- Kolekcijas un saraksti.
- Nejaušo skaitļu ģenerēšana.
- Ciklus un nosacījumus.
- Notikumu apstrāde.
- Failu lasīšana un rakstīšana.
- Datu serializācija.
- Spēles stāvokļa saglabāšana.

## Secinājumi

Projekta izstrādes laikā tika apgūta praktiska C# izmantošana Godot vidē. Tika izveidota spēle ar automātiski ģenerētiem labirintiem, spēlētāja vadību, slazdiem, kristāliem, līmeņu sistēmu un progresa saglabāšanu.

Projekts palīdzēja nostiprināt zināšanas par objektorientēto programmēšanu, datu apstrādi un spēļu izstrādi.
