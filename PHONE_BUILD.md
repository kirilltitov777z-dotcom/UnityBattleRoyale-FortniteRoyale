# Сборка APK с телефона — без ПК

Никакого компьютера не надо. Всё делается в браузере телефона.
Лицензию активируешь один раз — дальше APK собирается сам при каждом пуше.

Репозиторий: https://github.com/kirilltitov777z-dotcom/UnityBattleRoyale-FortniteRoyale

## 1. Включи Actions

В репо: **Settings → Actions → General → Allow all actions and reusable workflows → Save**.

## 2. Возьми файл активации

**Actions → Get Unity Activation File → Run workflow → master → Run workflow**.

Через минуту открой этот run, внизу **Artifacts → Unity-2019.2.6f1-alf**.
Скачай архив и открой его в «Файлах» — внутри будет файл `.alf`.

## 3. Активируй лицензию в браузере

Открой https://license.unity3d.com/activation

- Выбери **I want to activate another product** / **Activate a new license**.
- Produkt: **Unity Personal** (бесплатная).
- Загрузи `.alf` из шага 2.
- Нажми **Get License**.
- Скачай `Unity_v2019.2.6f1.xlic` (или открой файл и скопируй весь текст).

Если просят аккаунт — зарегистрируйся на unity.com прямо в браузере телефона, это бесплатно.

## 4. Положи лицензию в Secrets

В репо: **Settings → Secrets and variables → Actions → New repository secret**.

- Name: `UNITY_LICENSE`
- Value: всё содержимое `.xlic` (открой файл текстовым редактором, Ctrl+A, Copy, вставь)

Ещё два secret, если попросит сборщик:

- `UNITY_EMAIL` — почта Unity-аккаунта
- `UNITY_PASSWORD` — пароль от него

## 5. Собери APK

**Actions → Build Fortnite Royale APK → Run workflow → master → Run workflow**.

Сборка идёт 10–25 минут. Готовый файл:

- **Artifacts → FortniteRoyale-APK**, или
- вкладка **Releases → v2.0-fortnite**.

Скачай `.apk` на телефон, разреши установку из неизвестных источников в
**Settings → Security → Install unknown apps**, поставь.

## Дальше

Каждый новый push в `master` сам собирает свежий APK. Лицензию повторно активировать не надо.
Подробности по игре — в `README_UPGRADE.md`.
