# HS-001 — Functional Test Run

Passed: 25
Failed: 0
Blocked: 0
Not run: 0

| ID | Scenario | Expected | Status |
|---|---|---|---|
| TC-HS-01 | Запуск сцены | 100 HP, Alive, OnDeath = 0 | Pass |
| TC-HS-02 | 100 HP → Damage(30) | 70 HP, true | Pass |
| TC-HS-03 | 50 HP → Damage(49) | 1 HP, true | Pass |
| TC-HS-04 | 50 HP → Damage(50) | 0 HP, Dead, true | Pass |
| TC-HS-05 | 50 HP → Damage(51) | 0 HP, Dead, true | Pass |
| TC-HS-06 | 50 HP → Damage(0) | 50 HP, true | Pass |
| TC-HS-07 | 50 HP → Damage(-1) | 50 HP, false | Pass |
| TC-HS-08 | 50 HP → Damage(2147483647) | 0 HP, Dead, true | Pass |
| TC-HS-09 | 50 HP → Heal(20) | 70 HP, true | Pass |
| TC-HS-10 | 50 HP → Heal(49) | 99 HP, true | Pass |
| TC-HS-11 | 50 HP → Heal(50) | 100 HP, true | Pass |
| TC-HS-12 | 50 HP → Heal(51) | 100 HP, true | Pass |
| TC-HS-13 | 100 HP → Heal(20) | 100 HP, true | Pass |
| TC-HS-14 | 50 HP → Heal(0) | 50 HP, true | Pass |
| TC-HS-15 | 50 HP → Heal(-1) | 50 HP, false | Pass |
| TC-HS-16 | 50 HP → Heal(2147483647) | 100 HP, true | Pass |
| TC-HS-17 | 0 HP → Heal(50) | 0 HP, Dead, false | Pass |
| TC-HS-18 | 0 HP → Damage(30) | 0 HP, true, счётчик смерти не меняется | Pass |
| TC-HS-19 | Alive → Dead → Reset | 100 HP, Alive, OnDeath = 0 | Pass |
| TC-HS-20 | Alive → Dead → Reset → Dead | 0 HP, OnDeath = 1 | Pass |
| TC-HS-21 | Пустое поле | Отказ, HP не меняется | Pass |
| TC-HS-22 | Ввод abc | Отказ, HP не меняется | Pass |
| TC-HS-23 | Ввод 1.5 | Отказ, HP не меняется | Pass |
| TC-HS-24 | Ввод 2147483648 | Отказ, HP не меняется | Pass |
| TC-HS-25 | Ввод -2147483649 | Отказ, HP не меняется | Pass |

## Notes
