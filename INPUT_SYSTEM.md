# Input System — branca `input-system`

Especificació del sistema d'input de **Wombo Combo**. Aquest document descriu *què* ha de fer el sistema, no *com* s'implementa.

---

## 1. Tecles

### 1.1 Moviment (fixes)

| Tecla | Acció |
|---|---|
| W | Amunt |
| A | Esquerra |
| S | Avall |
| D | Dreta |

- Aquestes tecles **no canvien mai**.
- S'han de suportar diagonals (dues tecles a la vegada) i el moviment no ha de ser més ràpid en diagonal.

### 1.2 Tecles de combo (pool)

Pool de tecles candidates: **Q, E, R, F, Z, X, C** (7 tecles).

### 1.3 Slots de combo

- El joc treballa amb **4 slots**: `Tecla 1`, `Tecla 2`, `Tecla 3`, `Tecla 4`.
- Cada slot s'assigna a una tecla del pool de forma **"aleatòria"**.
- Les 4 tecles assignades han de ser **diferents** entre elles.
- Les 3 tecles del pool que no s'han assignat **no fan res** (o compten com a error, vegeu §3.4).
- La resta del joc (combos, UI, etc.) **només parla de slots**, mai de tecles concretes. Així, si canvia l'assignació, no s'ha de tocar res més.

**A decidir:**
- Quan es fa el sorteig: a l'inici de la partida, a cada nivell, cada X temps, en completar un combo…
- Si és aleatori pur o té regles (p. ex. no repetir l'assignació anterior, evitar tecles massa juntes al teclat).
- Si cal una *seed* per poder reproduir partides o fer proves.

---

## 2. Fase 1 — Detecció de tecles (primera missió)

Objectiu: saber en tot moment què està prement el jugador.

- [ ] Registrar les accions a l'**Input Map** de Godot (no fer servir codis de tecla directament dins la lògica):
  - `move_up`, `move_left`, `move_down`, `move_right`
  - una acció per a cada tecla del pool (`combo_q`, `combo_e`, `combo_r`, `combo_f`, `combo_z`, `combo_x`, `combo_c`)
- [ ] Detectar per a cada tecla:
  - **Pressed** (just s'ha premut aquest frame)
  - **Held** (s'està mantenint)
  - **Released** (just s'ha deixat anar)
- [ ] Obtenir la **direcció de moviment** com a vector a partir de WASD.
- [ ] Traduir una tecla premuda del pool → **slot** (1–4) o "no assignada".
- [ ] Emetre un **event/signal** quan es prem un slot, perquè altres sistemes s'hi puguin subscriure sense dependre de l'Input System.
- [ ] Mode **debug**: mostrar per pantalla o consola quina tecla/slot s'ha premut i l'assignació actual de slots.

**Criteri d'acceptació:** prement qualsevol de les 11 tecles (WASD + pool) el sistema ho detecta i ho mostra en mode debug; prement una tecla assignada indica el slot correcte.

---

## 3. Fase 2 — Detecció de combos

### 3.1 Què és un combo

- Una **seqüència ordenada de slots**, p. ex. `1 → 3 → 2` o `4 → 4 → 1 → 2`.
- Els combos es defineixen en termes de **slots**, no de tecles.
- Cal una **llista de combos** definida en un lloc editable (resource / fitxer de dades) sense tocar codi.

### 3.2 Buffer d'input

- Guardar les últimes pulsacions de slots amb el **moment** en què s'han fet.
- Mida màxima del buffer = llargada del combo més llarg.
- El buffer es **buida** quan:
  - es completa un combo,
  - passa massa temps entre dues tecles (timeout),
  - es prem una tecla incorrecta (segons la regla de §3.4).

### 3.3 Intervals de temps

| Paràmetre | Descripció |
|---|---|
| **Interval màxim entre tecles** | Si entre dues pulsacions passa més d'aquest temps, el combo es trenca. |
| **Interval mínim entre tecles** *(opcional)* | Evita que pulsacions massa ràpides (o rebots) comptin. |
| **Temps total màxim del combo** *(opcional)* | Límit global per completar el combo sencer. |

- Tots els valors han de ser **configurables** (exportats a l'Inspector).
- Pot ser que cada combo tingui els seus propis intervals → a decidir.

### 3.4 Validació

- A cada pulsació, comprovar si el buffer és el **prefix** d'algun combo vàlid:
  - **Sí, i és complet** → combo detectat ✅
  - **Sí, però incomplet** → seguir esperant
  - **No** → combo trencat ❌
- **A decidir:** què passa amb una tecla incorrecta:
  - reinicia el buffer del tot, o
  - reinicia però fa servir la tecla incorrecta com a inici d'un nou combo.
- **A decidir:** si una tecla del pool **no assignada** trenca el combo o s'ignora.
- **A decidir:** si dos combos comparteixen inici (`1→2` i `1→2→3`), quin té prioritat (el més llarg? s'espera l'interval abans de confirmar el curt?).
- El moviment (WASD) **no** afecta els combos.

### 3.5 Events que ha d'emetre

| Event | Quan |
|---|---|
| `SlotPressed(slot)` | Es prem una tecla assignada |
| `ComboProgress(combo, pas)` | El buffer coincideix parcialment amb un combo |
| `ComboCompleted(combo)` | S'ha completat un combo |
| `ComboFailed(motiu)` | Combo trencat (tecla incorrecta / timeout) |
| `SlotsReassigned(assignació)` | Canvia el mapeig tecla ↔ slot |

**Criteri d'acceptació:** amb una llista de combos de prova, el sistema detecta correctament combos completats, combos trencats per tecla incorrecta i combos trencats per timeout, i ho mostra en mode debug.

---

## 4. Fase 3 — Integració amb altres branques (pendent)

Aquestes parts **no es fan en aquesta branca**: depenen de sistemes que es desenvoluparan en altres branques. Aquí només cal deixar preparats els events de §3.5 perquè s'hi puguin connectar.

- [ ] **Enemics morts** — comptar quants enemics mata cada combo o el jugador en total; possiblement relacionar combos amb kills.
- [ ] **Barra de combos** (UI) — mostrar:
  - les 4 tecles assignades als slots,
  - el progrés del combo actual,
  - el temps restant abans del timeout,
  - feedback d'èxit / error.

---

## 5. Preguntes obertes

1. Quan i cada quant es tornen a sortejar les tecles dels slots?
2. Quants combos hi haurà i de quina llargada?
3. Una tecla incorrecta reinicia el combo o en comença un de nou?
4. Les tecles no assignades del pool trenquen el combo?
5. Prioritat entre combos que comparteixen inici.
6. Intervals globals o per combo?
7. Cal suport per a **comandament** (gamepad) més endavant? Si és així, convé que tot passi per accions de l'Input Map des del principi.
