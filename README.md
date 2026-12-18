<div align="center">

<a href="Docs/Screenshots/main-menu.png"><img src="Docs/Screenshots/preview/main-menu.jpg" alt="President Simulator: главное меню с глобусом и портретом президента" width="100%"></a>

# President Simulator

**Одна страна, четыре года — и каждое решение за вами**

Пошаговая политическая стратегия на живом 3D-глобусе.<br>
Бюджет, соседи, наука, законы, армия и кризисы, а в конце срока — выборы,<br>
и решать на них будут цифры, а не удача.

![Unity 6.6](https://img.shields.io/badge/Unity-6.6-000000?style=flat-square&logo=unity&logoColor=white)
![URP](https://img.shields.io/badge/%D1%80%D0%B5%D0%BD%D0%B4%D0%B5%D1%80-URP-2FB3C6?style=flat-square)
![C#](https://img.shields.io/badge/C%23-512BD4?style=flat-square)
![macOS и Windows](https://img.shields.io/badge/%D0%BF%D0%BB%D0%B0%D1%82%D1%84%D0%BE%D1%80%D0%BC%D1%8B-macOS%20%7C%20Windows-8B949E?style=flat-square)
![EditMode-тесты: 580+](https://img.shields.io/badge/%D1%82%D0%B5%D1%81%D1%82%D1%8B-580%2B-3FB950?style=flat-square)
![Язык: русский](https://img.shields.io/badge/%D1%8F%D0%B7%D1%8B%D0%BA-%D1%80%D1%83%D1%81%D1%81%D0%BA%D0%B8%D0%B9-F2B342?style=flat-square)
![Версия 0.1.0](https://img.shields.io/badge/%D0%B2%D0%B5%D1%80%D1%81%D0%B8%D1%8F-0.1.0-1F6FEB?style=flat-square)

[Об игре](#об-игре) · [Ход](#как-проходит-ход) · [Механики](#механики) · [Скриншоты](#скриншоты) · [Как устроено](#как-устроено) · [Запуск](#запуск) · [Документы](#документы)

<sub>🇬🇧 A turn-based political strategy game on a live 3D globe: lead one of 20 countries through a 48-month term and win re-election. Unity 6 · URP · C#.</sub>

</div>

---

## Об игре

Вас только что избрали президентом. Впереди 48 месяцев, казна, армия, соседи — и избиратели, которые помнят каждое решение.

Игрок выбирает одну из двадцати стран Центральной Азии и соседних регионов и правит ею один срок. Каждый ход — месяц. Чтобы остаться у власти, на выборах нужно набрать не меньше 50%, не обанкротиться и не уйти в отставку раньше времени.

Лидеры стран вымышленные, страны реальные. Ничего бесплатного: цена и эффект каждого действия видны до нажатия — прогноз рейтинга и роста, разбор бюджета по строкам.

> **Жанр:** глобальная стратегия и симулятор правителя · **Платформа:** PC (macOS, Windows) · одиночная игра

<table align="center">
  <tr>
    <td align="center" width="20%"><h3>20</h3>стран на выбор</td>
    <td align="center" width="20%"><h3>48</h3>месяцев в сроке</td>
    <td align="center" width="20%"><h3>27</h3>технологий</td>
    <td align="center" width="20%"><h3>3</h3>уровня сложности</td>
    <td align="center" width="20%"><h3>580+</h3>тестов правил</td>
  </tr>
</table>

## Как проходит ход

```mermaid
flowchart LR
    A["<b>Решения</b><br>налоги, расходы,<br>приказы, дипломатия"] --> B["<b>Цели</b><br>рост и рейтинг<br>складываются из факторов"]
    B --> C["<b>Шаг к цели</b><br>рейтинг проходит<br>25% пути за месяц"]
    C --> D{"Срок идёт<br>дальше?"}
    D -- "да" --> E["<b>Итоги месяца</b><br>событие раз в 2 месяца,<br>автосохранение"]
    E --> A
    D -- "48-й месяц" --> F(["Выборы: нужно 50%"])
    D -- "долг выше 60% ВВП" --> G(["Банкротство"])
    D -- "рейтинг ниже 20%" --> H(["Отставка"])
```

Решение действует не мгновенно. Бюджет, рост, долг, безопасность и пять групп общества задают цель, а рейтинг каждый месяц проходит к ней четверть оставшегося пути. На выборах считается средний рейтинг за срок, а не последний месяц: избиратель помнит всё.

Ход запускает `GameController.EndMonth`, все правила считает `TurnResolver.Advance` — обычный C# без привязки к сцене.

## Механики

| | Механика | Коротко |
|---|---|---|
| 💰 | **Экономика** | Налоги, расходы и их доли: экономика, соцсфера, оборона. Инфляция, безработица, мировой рынок с подъёмами и спадами, госзаём. |
| 📈 | **Рейтинг** | Идёт к цели, которую задают бюджет, рост, долг, безопасность и пять групп общества. Разбор рейтинга и роста по строкам. |
| 🤝 | **Дипломатия** | Помощь, торговля, пакт безопасности, давление. У каждого лидера свой характер и живой портрет. |
| 🔬 | **Наука** | Три направления (экономика, общество, армия), 27 технологий: в каждом три цепочки по три уровня. Очки идут от расходов на нужную сферу. |
| 🪖 | **Армия** | Сила, готовность и мощь в кризисе. Приказы: учения, перевооружение, парад, сокращение. Войска можно выдвинуть к границе соседа, и на глобусе встанет лагерь. |
| ⚖️ | **Законы и разведка** | У каждого закона есть и польза, и цена. Разведка показывает, что задумали соседи. |
| ⚡ | **События и кризисы** | Варианты решения с видимым исходом, пограничные кризисы с проверкой силы армии, предвыборное обещание. |
| 🌍 | **Глобус** | Рельеф 8K по данным NASA, чёткие границы, города со скайлайном, самолёты, суда, гарнизоны и радары. Зум к курсору: сверху при приближении, с наклоном издалека. |
| ✨ | **Интерфейс** | Панели появляются каскадом, изучаемая технология светится, по связям дерева бегут искры, шкалы меняются плавно. Есть режим «Меньше анимаций». |
| 💾 | **Удобство** | Три уровня сложности, автосохранение, журнал, итоги месяца, графики «История», переназначение клавиш, экраны от 4:3 до 21:9. |

Все правила описаны в [`Docs/GDD.md`](Docs/GDD.md).

## Скриншоты

<table>
  <tr>
    <td width="50%"><a href="Docs/Screenshots/game.png"><img src="Docs/Screenshots/preview/game.jpg" alt="Главный экран"></a><br><sub><b>Главный экран.</b> Политика, прогноз на месяц и глобус с соседями.</sub></td>
    <td width="50%"><a href="Docs/Screenshots/game-zoom.png"><img src="Docs/Screenshots/preview/game-zoom.jpg" alt="Страна вблизи"></a><br><sub><b>Страна вблизи.</b> Города, гарнизоны, границы и рельеф.</sub></td>
  </tr>
  <tr>
    <td><a href="Docs/Screenshots/tech.png"><img src="Docs/Screenshots/preview/tech.jpg" alt="Наука"></a><br><sub><b>Наука.</b> Три ветви, медальоны с кольцами прогресса, уровни 1–3.</sub></td>
    <td><a href="Docs/Screenshots/army.png"><img src="Docs/Screenshots/preview/army.jpg" alt="Армия"></a><br><sub><b>Армия.</b> Шкалы силы и готовности, приказы, позиция войск.</sub></td>
  </tr>
  <tr>
    <td><a href="Docs/Screenshots/diplomacy.png"><img src="Docs/Screenshots/preview/diplomacy.jpg" alt="Дипломатия"></a><br><sub><b>Дипломатия.</b> Отношения и действия с каждым соседом.</sub></td>
    <td><a href="Docs/Screenshots/economy.png"><img src="Docs/Screenshots/preview/economy.jpg" alt="Экономика"></a><br><sub><b>Экономика.</b> Бюджет, показатели и прогноз на месяц.</sub></td>
  </tr>
  <tr>
    <td><a href="Docs/Screenshots/event.png"><img src="Docs/Screenshots/preview/event.jpg" alt="Событие"></a><br><sub><b>События.</b> Исход каждого варианта виден заранее.</sub></td>
    <td><a href="Docs/Screenshots/end-of-term.png"><img src="Docs/Screenshots/preview/end-of-term.jpg" alt="Итоги срока"></a><br><sub><b>Конец срока.</b> Выборы и итоги правления.</sub></td>
  </tr>
</table>

<details>
<summary><b>Ещё девять экранов</b></summary>
<br>
<table>
  <tr>
    <td width="33%"><a href="Docs/Screenshots/new-game.png"><img src="Docs/Screenshots/preview/new-game.jpg" alt="Новая игра"></a><br><sub><b>Новая игра.</b> Двадцать стран и три сложности.</sub></td>
    <td width="33%"><a href="Docs/Screenshots/approval.png"><img src="Docs/Screenshots/preview/approval.jpg" alt="Разбор рейтинга"></a><br><sub><b>Рейтинг.</b> Разбор по строкам и пять групп общества.</sub></td>
    <td width="33%"><a href="Docs/Screenshots/negotiation.png"><img src="Docs/Screenshots/preview/negotiation.jpg" alt="Переговоры"></a><br><sub><b>Переговоры.</b> Разговор с лидером соседа.</sub></td>
  </tr>
  <tr>
    <td><a href="Docs/Screenshots/history.png"><img src="Docs/Screenshots/preview/history.jpg" alt="История"></a><br><sub><b>История.</b> Графики показателей за срок.</sub></td>
    <td><a href="Docs/Screenshots/laws.png"><img src="Docs/Screenshots/preview/laws.jpg" alt="Законы"></a><br><sub><b>Законы.</b> У каждого есть польза и цена.</sub></td>
    <td><a href="Docs/Screenshots/intel.png"><img src="Docs/Screenshots/preview/intel.jpg" alt="Разведка"></a><br><sub><b>Разведка.</b> Что задумали соседи.</sub></td>
  </tr>
  <tr>
    <td><a href="Docs/Screenshots/crisis.png"><img src="Docs/Screenshots/preview/crisis.jpg" alt="Кризис"></a><br><sub><b>Кризис.</b> Проверка силы армии на границе.</sub></td>
    <td><a href="Docs/Screenshots/promise.png"><img src="Docs/Screenshots/preview/promise.jpg" alt="Предвыборное обещание"></a><br><sub><b>Обещание.</b> Предвыборная цель на весь срок.</sub></td>
    <td><a href="Docs/Screenshots/globe-props.png"><img src="Docs/Screenshots/preview/globe-props.jpg" alt="Глобус вблизи"></a><br><sub><b>Глобус.</b> Модели городов, судов и техники.</sub></td>
  </tr>
</table>
</details>

<sub>Снимок открывается в полном размере по клику. Оригиналы 1920×1080 лежат в [`Docs/Screenshots`](Docs/Screenshots).</sub>

## Как устроено

| | |
|---|---|
| **Движок** | Unity 6.6 (`6000.6.0f1`), Universal Render Pipeline |
| **Код** | C#, около 280 файлов в `Assets/_Project/Scripts`, по областям: `Simulation`, `Economy`, `Diplomacy`, `Military`, `Technology`, `Society`, `Globe`, `UI` и другие |
| **Интерфейс** | uGUI и TextMeshPro, Input System |
| **Тесты** | Unity Test Framework, 580+ EditMode-тестов |

- **Правила отдельно от сцены.** Правила игры — обычные классы C# без `MonoBehaviour`; компоненты только связывают данные со сценой и интерфейсом. Поэтому экономику, рейтинг, дипломатию и выборы проверяют тесты без запуска сцены.
- **Данные вместо констант.** Страны, технологии, законы и события — это `ScriptableObject` в `Assets/_Project/Data`, все числа баланса собраны в одном `BalanceConfig`.
- **Баланс проверяют боты.** Балансные тесты прогоняют каждую стратегию не меньше чем на ста партиях, чтобы одной настройкой выиграть было нельзя.
- **Глобус.** Границы стран взяты из Natural Earth, рельеф 8K запечён из карты высот NASA скриптом `Tools/EarthBake`. Стеклянные панели, дуги договоров и салют на выборах — свои шейдеры.
- **Сохранения.** Автосохранение каждый месяц, старые сохранения переводятся в новый формат миграциями.

## Запуск

1. Установите Unity **6000.6.0f1** (Unity 6.6, URP).
2. Откройте папку репозитория через Unity Hub.
3. Откройте сцену главного меню `Assets/Scenes/SerikbayAbzal.unity` и нажмите **Play**.

| Сцена | Что это |
|---|---|
| `Assets/Scenes/SerikbayAbzal.unity` | Главное меню, с него начинается игра |
| `Assets/_Project/Scenes/Game.unity` | Игровая сцена |

## Управление

| Действие | Клавиша | Где работает |
|---|---|---|
| Меню, назад, закрыть окно | <kbd>Esc</kbd> | везде |
| Основная кнопка окна; на карте — следующий месяц | <kbd>Enter</kbd>, <kbd>Num Enter</kbd> | везде |
| Следующий месяц; закрыть итоги месяца | <kbd>Пробел</kbd> | карта, итоги |
| Вращать глобус | <kbd>W</kbd> <kbd>A</kbd> <kbd>S</kbd> <kbd>D</kbd>, стрелки | карта |
| Приблизить / отдалить | <kbd>E</kbd> / <kbd>Q</kbd>, колесо, <kbd>=</kbd> / <kbd>-</kbd> | карта |
| К своей стране | <kbd>F</kbd>, <kbd>Home</kbd> | карта |
| Политика, Дипломатия, Наука, Экономика, Армия, Законы, Разведка | <kbd>1</kbd>–<kbd>7</kbd> | карта |
| Журнал / Оповещения / История | <kbd>J</kbd> / <kbd>N</kbd> / <kbd>H</kbd> | карта |
| Слои: отношения / подписи / столицы | <kbd>R</kbd> / <kbd>L</kbd> / <kbd>C</kbd> | карта |
| Вариант 1–4 в событии, обещании, переговорах | <kbd>1</kbd>–<kbd>4</kbd>, <kbd>Num 1</kbd>–<kbd>4</kbd> | окно с вариантами |

Все клавиши, кроме <kbd>Esc</kbd>, <kbd>Enter</kbd>, стрелок, Num-цифр, <kbd>=</kbd> / <kbd>-</kbd> и <kbd>Home</kbd>, можно переназначить в настройках на вкладке «Управление».

## Сборка

**Из редактора:** меню **President Simulator → Build → macOS** или **Windows**.

**Из командной строки (macOS):**

```sh
/Applications/Unity/Hub/Editor/6000.6.0f1/Unity.app/Contents/MacOS/Unity \
  -batchmode -quit -projectPath . \
  -executeMethod PresidentSimulator.Editor.BuildScript.BuildMacOSBatch \
  -logFile build.log
```

Для Windows — `PresidentSimulator.Editor.BuildScript.BuildWindowsBatch`, нужен модуль Windows Build Support.

Готовая игра появится в папке `Build/`:

- `Build/macOS/President Simulator.app`
- `Build/Windows/President Simulator/President Simulator.exe`

## Тесты

Правила игры покрыты EditMode-тестами Unity Test Framework (`Assets/_Project/Tests/EditMode`): экономика, рейтинг, дипломатия, наука, армия, законы, глобус, сохранения и баланс.

- **В редакторе:** Window → General → Test Runner → EditMode → Run All.
- **Из командной строки:**

  ```sh
  /Applications/Unity/Hub/Editor/6000.6.0f1/Unity.app/Contents/MacOS/Unity \
    -batchmode -projectPath . -runTests -testPlatform EditMode \
    -testResults results.xml -logFile tests.log
  ```

Полный прогон с балансными симуляциями занимает около 10 минут. Тест `PolicySearchTests` помечен как Explicit (ручной подбор параметров) и в общем прогоне пропускается.

## Структура

```
Assets/
  Scenes/SerikbayAbzal.unity   главное меню
  _Project/
    Scripts/    код по областям: Simulation, Economy, Diplomacy, Military, Technology, Globe, UI…
    Data/       ScriptableObject: страны, баланс, технологии, законы, события, палитра
    Prefabs/    окна и элементы интерфейса, глобус
    Art/        шрифты, иконки, текстуры и шейдеры глобуса, модели
    Audio/      музыка и звуки
    Scenes/     Game.unity
    Tests/      EditMode-тесты
Docs/
  GDD.md        дизайн-документ и журнал решений
  PITCH.md      питч на 3 минуты
  ASSETS.md     источники и лицензии ассетов
  ROADMAP.md    этапы разработки
  Screenshots/  снимки экрана, в preview/ — облегчённые копии для этой страницы
Tools/
  EarthBake/    запекание рельефа Земли из данных NASA
```

## Документы

| Документ | О чём |
|---|---|
| [`Docs/GDD.md`](Docs/GDD.md) | Дизайн-документ: все правила и журнал решений |
| [`Docs/PITCH.md`](Docs/PITCH.md) | Питч на 3 минуты |
| [`Docs/ROADMAP.md`](Docs/ROADMAP.md) | Этапы разработки |
| [`Docs/ASSETS.md`](Docs/ASSETS.md) | Сторонние ассеты и их лицензии |

## Ассеты и лицензии

Каждый сторонний ассет записан в [`Docs/ASSETS.md`](Docs/ASSETS.md) с источником и лицензией. Основное:

- шрифты Oswald и PT Sans — SIL OFL 1.1;
- текстуры Земли — Solar System Scope, CC BY 4.0, на основе NASA Blue Marble;
- карта высот — данные GEBCO, изображение NASA Earth Observatory;
- границы стран — Natural Earth, общественное достояние;
- освещение — HDRI с Poly Haven, CC0.

## Команда

- **Абзал Серикбай** — соавтор идеи, ведущий разработчик.
- **Ыбрай Алмат** — соавтор идеи, ведущий разработчик.
