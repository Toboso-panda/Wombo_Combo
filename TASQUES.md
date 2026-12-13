# Wombo Combo — Pila de tasques (jam: dijous)

Survivor 2D: el jugador es mou amb WASD i dispara. Els combos (slots 1–4: Q, E, R, F) **carreguen efectes a la següent bala**. En disparar, la bala s'emporta tots els efectes i la pila es buida. El cost de fer combos és el temps que passes sense disparar.

---

## Decisions de disseny

- **Disparar a mig combo** trenca el combo.
- **Partida:** s'acaba quan mors. Puntuació arcade: cada tipus d'enemic dona X punts.
- **Onades:** el Timer controla l'aparició d'onades d'enemics.
- **Enemics:** 3 tipus (normal, ràpid, tanc). Fan mal en tocar el jugador.
- **Jugador:** vida per balancejar més endavant, sense invulnerabilitat de moment.
- **Mapa:** TileMap molt gran amb parets. La càmera segueix el jugador. El mapa infinit queda per més endavant.
- **Art:** només cal dibuixar el player, els enemics i la bala. Els efectes es fan amb color, mida i partícules.

### Acumulació d'efectes

- Cada efecte s'acumula **fins a 3 vegades** (valor `[Export]`, ajustable).
- Gairebé tots els efectes **sumen**. **Duplicar multiplica** (×2, ×4, com a molt ×8).
- Si fas un combo d'un efecte que ja és al màxim, el combo compta però no afegeix res.
- La bala sense efectes ha de servir (mata l'enemic normal en 1 o 2 tocs). L'enemic tanc és el que obliga a fer combos.

### Combo → efecte

| Combo | Efecte | Cada acumulació (fins a 3) |
|---|---|---|
| **3 tecles** | | |
| 1-2-3 | +2 bales en ventall | +2 bales |
| 1-2-4 | Més mal | +50% de mal |
| 1-3-2 | Ralentitza | Més lent o durant més temps |
| 1-3-4 | Perfora | Travessa un enemic més |
| **4 tecles** | | |
| 2-1-3-4 | Rebota a les parets | +1 rebot |
| 2-3-1-4 | Duplica totes les bales | ×2 (com a molt ×8) |
| 2-4-1-3 | Teledirigida | Gira més fort cap a l'enemic |
| **5 tecles** | | |
| 3-1-2-4-1 | Explota en tocar un enemic | Explosió més gran |
| 3-4-2-1-3 | Agrupa (atrau els enemics) | Atrau més fort o des de més lluny |

---

## ⚠️ Abans de començar

Acordeu entre tots:
- com rep mal un enemic (el fan servir C, C2 i A),
- com se sumen els punts (el fan servir A i F).

---

## Paquets

Agafa un paquet sencer i treballa'l en una sola branca. Marca't com a responsable.

### 🔴 A. Enemics — Responsable: ___
- [ ] Enemic base: persegueix el jugador
- [ ] Vida i mort
- [ ] Fa mal en tocar el jugador
- [ ] Dona punts en morir
- [ ] Enemic ràpid (poca vida, rapidesa)
- [ ] Enemic tanc (molta vida, lent)

### 🔴 B. Onades — Responsable: ___
- [ ] El Timer fa sortir onades
- [ ] Els enemics surten al voltant del jugador, fora de la pantalla
- [ ] La dificultat puja amb el temps (més enemics, més tancs)

### 🔴 C. Pila d'efectes — Responsable: ___
- [ ] Connectar `ComboDetector` amb la pila d'efectes
- [ ] En disparar, la bala s'emporta els efectes i la pila es buida
- [ ] Màxim d'acumulacions per efecte (`[Export]`)
- [ ] Disparar a mig combo trenca el combo

### 🟠 C2. Efectes — Responsable: ___
De més fàcil a més difícil. Amb 4 o 5 n'hi ha prou per dijous.
- [ ] Més mal
- [ ] +2 bales en ventall
- [ ] Perfora
- [ ] Ralentitza
- [ ] Rebota a les parets
- [ ] Duplica
- [ ] Teledirigida
- [ ] Explota
- [ ] Agrupa

### 🔴 D. Mapa — Responsable: ___
- [ ] TileMap gran amb parets amb col·lisió
- [ ] La càmera segueix el jugador
- [ ] Les bales s'esborren en xocar o al cap d'un temps

### 🔴 E. Jugador — Responsable: ___
- [ ] Vida i rebre mal
- [ ] Game over
- [ ] Reiniciar la partida

### 🟠 F. Interfície — Responsable: ___
- [ ] Punts i vida
- [ ] Efectes carregats a la pila
- [ ] Progrés del combo actual
- [ ] Pantalla de game over amb els punts
- [ ] (No prioritari) Llista de combos a la pantalla

### 🟡 G. Art i acabats — Responsable: ___
- [ ] Sprites del player, els enemics i la bala
- [ ] Partícules i colors dels efectes
- [ ] Sacsejada de pantalla
- [ ] So

### ⚪ H. Si sobra temps — Responsable: ___
- [ ] Progressió: millores en matar X enemics o algun enemic concret
- [ ] Mapa infinit
