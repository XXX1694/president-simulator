# Ассеты и лицензии

Игра платная (Steam), поэтому каждый сторонний ассет записываем сюда до использования.

| Ассет | Источник | Лицензия | Где используется | Дата |
|---|---|---|---|---|
| Oswald SemiBold (статический срез 600 из вариативного Oswald) | github.com/google/fonts/tree/main/ofl/oswald | SIL OFL 1.1 | Заголовки, цифры, кнопки | 2026-11-27 |
| PT Sans Regular, PT Sans Bold | github.com/google/fonts/tree/main/ofl/ptsans | SIL OFL 1.1 | Текст интерфейса | 2026-11-27 |
| MenuShade.png, Vignette.png | свои, сгенерированы скриптом | собственные | Затемнение меню и экрана | 2026-11-27 |
| Карта Центральной Азии (контуры стран) | своя, упрощённые координаты вручную | собственная | `Assets/_Project/Data/World` | 2026-11-27 |
| TMP Essential Resources (шейдеры, настройки, LiberationSans) | пакет com.unity.ugui (Unity) | Unity Companion License | `Assets/TextMesh Pro` | 2026-11-27 |
| RoundedPanel.png, RoundedBorder.png, Circle.png, Ring.png | свои, сгенерированы скриптом | собственные | Панели, кнопки, маркеры | 2026-11-27 |
| Текстуры Земли 8k_earth_daymap.jpg, 2k_earth_normal_map.tif, 2k_earth_specular_map.tif | solarsystemscope.com/textures (на основе NASA Blue Marble) | CC BY 4.0 — в титрах: «Earth texture: Solar System Scope, CC BY 4.0» | `Art/Globe/EarthDay.jpg` | 2026-11-27 |
| Карта высот Земли «Topography» gebco_08_rev_elev_21600x10800.jpg (данные GEBCO, изображение NASA Earth Observatory, Jesse Allen) — из неё собраны `EarthNormal.png` (8K) и отмывка рельефа в `EarthDay.jpg` скриптом `Tools/EarthBake/bake_relief.py`; сам исходник в проект не входит | science.nasa.gov/earth/earth-observatory/blue-marble-next-generation/topography-bathymetry-maps | Изображения NASA — без ограничений на использование, с указанием источника; в титрах: «Topography: NASA Earth Observatory, GEBCO data» | `Art/Globe/EarthNormal.png`, `Art/Globe/EarthDay.jpg` | 2026-12-18 |
| HDRI studio_small_08 (1k) | polyhaven.com | CC0 | `Art/Globe/StudioLight.hdr`, освещение | 2026-11-27 |
| Флаги KZ, RU, CN, KG, UZ, TM, TJ, AF, IR (PNG 320 px) | flagcdn.com (Flagpedia) | Public domain | `Art/Flags` | 2026-11-27 |
| Флаги MN, AZ, GE, AM, TR, PK, IN (PNG 320 px) | flagcdn.com (Flagpedia) | Public domain | `Art/Flags`, `Art/Globe/Materials/Flag_*.mat` | 2026-12-11 |
| Контуры Монголии, Азербайджана, Грузии, Армении, Турции, Пакистана, Индии (основной полигон, упрощение Дугласа — Пекера 0,02°, у Индии 0,03°; границы де-факто, как у Китая и Пакистана) | Natural Earth `ne_50m_admin_0_countries`, github.com/nvkelso/natural-earth-vector | Public domain | `Data/World`, `Art/Globe/Meshes` | 2026-12-11 |
| Границы стран (ne_50m_admin_0_countries, упрощены) | naturalearthdata.com | Public domain | `Data/World/*.asset` | 2026-11-27 |
| Портреты лидеров RUS, CHN, KGZ, UZB, TKM (512 px) | сгенерированы в Higgsfield Soul 2.0, вымышленные люди | AI-генерация, платный план Higgsfield Plus — перед релизом в Steam сверить условия коммерческого использования | `Art/Portraits` | 2026-11-27 |
| Иконки интерфейса (32 шт.), орнаментальная лента | сгенерированы в Higgsfield (GPT Image 2.6), нарезаны и приведены к одному цвету | AI-генерация, платный план Higgsfield Plus — перед релизом сверить условия | `Art/Icons`, `Art/UI/OrnamentBand.png` | 2026-11-27 |
| Иллюстрации событий, кризисов и обещаний (19 шт.) | сгенерированы в Higgsfield (GPT Image 2.6) | AI-генерация, платный план Higgsfield Plus — перед релизом сверить условия | `Art/Events` | 2026-11-27 |
| Портреты лидеров KAZ, TJK, AFG, IRN | сгенерированы в Higgsfield Soul 2.0, вымышленные люди | AI-генерация, платный план Higgsfield Plus — перед релизом сверить условия | `Art/Portraits` | 2026-11-27 |
| Облака 8k_earth_clouds.jpg (уменьшены до 4k) | solarsystemscope.com/textures | CC BY 4.0 — в титрах вместе с текстурой Земли | `Art/Globe/EarthClouds.png` | 2026-11-27 |
| Starfield.png, шейдеры атмосферы и облаков | свои | собственные | `Art/Globe` | 2026-11-27 |
| Музыка MenuTheme.mp3, GameAmbient.mp3 | сгенерирована в Higgsfield (ElevenLabs Music v2.5) | AI-генерация, платный план Higgsfield Plus — перед релизом сверить условия | `Audio/Music` | 2026-11-27 |
| Звуки интерфейса (10 шт.) | свои, синтезированы скриптом (алгоритм Карплуса — Стронга) | собственные | `Audio/Sfx` | 2026-11-27 |
| Орнаменты рамок: уголок и навершие (исходники для `WindowFrame.png`, `Crest.png`, `CrestBack.png`) | сгенерированы в Higgsfield (GPT Image 2.6), приведены к маске и собраны скриптом | AI-генерация, платный план Higgsfield Plus — перед релизом сверить условия | `Art/UI` | 2026-11-27 |
| `WindowPanel.png`, `WindowShadow.png`, `WindowShade.png`, `PanelFrame.png`, `Guilloche.png` | свои, сгенерированы скриптом | собственные | `Art/UI`, рамки и фон окон | 2026-11-27 |
| Спрайты контролов (12 шт.: паз, заливка, ручка-монета, свечение, поле, галочка, шеврон, кнопка) | свои, сгенерированы скриптом | собственные | `Art/UI/Controls` | 2026-11-27 |
| Звуки `Hover.wav`, `Tick.wav`, `SwitchOn.wav`, `SwitchOff.wav` | свои, синтезированы скриптом | собственные | `Audio/Sfx` | 2026-11-27 |
| Шейдеры глобуса `FlagBadge`, `PinPulse`, `PinShadow`, `BorderLine`, `Graticule` | свои | собственные | `Art/Globe` | 2026-11-27 |
| Иконки интерфейса, современный набор (40 шт., заменили гравюрные в тех же файлах + 8 новых) | сгенерированы в Higgsfield (GPT Image 2.6), нарезаны и приведены к белому | AI-генерация, платный план Higgsfield Plus — перед релизом сверить условия | `Art/Icons` | 2026-11-27 |
| Фото событий и обещаний (20 шт., заменили гравюры в тех же файлах) | сгенерированы в Higgsfield (GPT Image 2.6) | AI-генерация, платный план Higgsfield Plus — перед релизом сверить условия | `Art/Events` | 2026-11-27 |
| Фото сезонов `Season_Winter/Spring/Summer/Autumn.jpg` | сгенерированы в Higgsfield (GPT Image 2.6) | AI-генерация, платный план Higgsfield Plus — перед релизом сверить условия | `Art/UI` | 2026-11-27 |
| Рамки, фон, контролы в плоском стиле (перерисованы в тех же файлах), `MedallionRing.png`, `YearRing.png`, частицы `Snow/Petal/Leaf/Mote.png` | свои, сгенерированы скриптом | собственные | `Art/UI`, `Art/UI/Controls` | 2026-11-27 |
| Панели со срезанными углами, `HeaderGlow.png`, `WindowGlow.png`, шейдер `PanelGlass.shader` | свои, сгенерированы скриптом | собственные | `Art/UI`, `Art/UI/Shaders` | 2026-11-27 |
| Мягкое свечение карточек `SoftGlow.png` | своё, сгенерировано скриптом (numpy) | собственные | `Art/UI` | 2026-12-18 |
| Видео-портреты лидеров (9 шт., 12 с, 480×480, без звука) | сгенерированы в Higgsfield (Seedance 2.0 Mini) из своих портретов, перекодированы ffmpeg | AI-генерация, платный план Higgsfield Plus — перед релизом сверить условия | `Art/Portraits/Video` | 2026-11-27 |
| `Trend.png` (стрелка изменения), `Warning.png` (знак внимания), `Danger.png` (знак опасности) | свои, нарисованы скриптом (Pillow) | собственные | Шапка показателей, `Art/UI` | 2026-11-28 |
| Шейдеры эффектов глобуса `GlobeArc` (дуги дипломатии), `GlobeOverlay` (волна и рябь на поверхности), `GlobeSpark` (искры салюта, точка рисуется в шейдере без текстуры), материалы к ним; частицы салюта — встроенная система частиц Unity без сторонних пакетов | свои | собственные | `Art/Globe/Shaders`, `Art/Globe/Materials`, `Prefabs/Globe/Globe.prefab` (Effects) | 2026-12-11 |
| Портреты лидеров MNG, AZE, GEO, ARM, TUR, PAK, IND (512 px) | сгенерированы в Higgsfield (GPT Image 2.6), вымышленные люди | AI-генерация, платный план Higgsfield Plus — перед релизом сверить условия | `Art/Portraits` | 2026-12-11 |
| `Check.png` (галочка изученной технологии, белая, 128 px) | своя, нарисована скриптом (Pillow) | собственная | `Art/Icons`, экран «Наука» | 2026-12-11 |
| Флаги IQ, SY, NP, BD (PNG 320 px) | flagcdn.com (Flagpedia) | Public domain | `Art/Flags`, `Art/Globe/Materials/Flag_*.mat` | 2026-12-11 |
| Контуры Ирака, Сирии, Непала, Бангладеш (основной полигон, упрощение Дугласа — Пекера 0,02°) | Natural Earth `ne_50m_admin_0_countries`, github.com/nvkelso/natural-earth-vector | Public domain | `Data/World`, `Art/Globe/Meshes` | 2026-12-11 |
| Портреты лидеров IRQ, SYR, NPL, BGD (512 px) | сгенерированы в Higgsfield (GPT Image 2.6), вымышленные люди | AI-генерация, платный план Higgsfield Plus — перед релизом сверить условия | `Art/Portraits` | 2026-12-11 |
| Шейдеры `GlobeProp`, `GlobePropTrail`; модели городов, самолёта, судна, качалки, ветряка, радара (строятся кодом `PropMeshes` при запуске) | свои, процедурные | собственные | `Art/Globe/Shaders`, `Scripts/Globe/Props` | 2026-12-11 |
| Здания городов: небоскрёбы (skyscraper a–e), дома (building c, f, g, i, j, k, l, n) с цветовыми вариантами a и b | Kenney City Kit Commercial 2.1, kenney.nl/assets/city-kit-commercial (архив с opengameart.org) | CC0 | `Art/Globe/Models/Tower*.bytes`, `Block*.bytes` | 2026-12-18 |
| Частные дома (building-type a, b, e, f, h, j, n, t) с цветовыми вариантами a, b, c | Kenney City Kit Suburban 2.0, kenney.nl/assets/city-kit-suburban | CC0 | `Art/Globe/Models/House*.bytes` | 2026-12-18 |
| Ангар (building-j) | Kenney City Kit Industrial 2.0, kenney.nl/assets/city-kit-industrial | CC0 | `Art/Globe/Models/Hangar.bytes` | 2026-12-18 |
| Грузовые суда (ship-cargo a, b, c) | Kenney Watercraft Pack 2.0, kenney.nl/assets/watercraft-pack | CC0 | `Art/Globe/Models/Ship*.bytes` | 2026-12-18 |
| Танк «Tank» (перекрашен в оливковый) | Quaternius, poly.pizza/m/FA5daiyZQq | CC0 | `Art/Globe/Models/Tank.bytes` | 2026-12-18 |
| Истребитель «Jet» | jeremy, poly.pizza/m/6fyLMORhgGK | CC BY 3.0 — в титрах: «Jet by jeremy, CC BY 3.0, via Poly Pizza» | `Art/Globe/Models/Jet.bytes` | 2026-12-18 |
| Вертолёт «Helicopter» | Zsky, poly.pizza/m/hG2Qr0A3zR | CC BY 3.0 — в титрах: «Helicopter by Zsky, CC BY 3.0, via Poly Pizza» | `Art/Globe/Models/Helicopter.bytes` | 2026-12-18 |
| Беспилотник «Predator Drone» (перекрашен в серый) | sftwr314r8, poly.pizza/m/3Eio09miiAF | CC BY 3.0 — в титрах: «Predator Drone by sftwr314r8, CC BY 3.0, via Poly Pizza» | `Art/Globe/Models/Drone.bytes` | 2026-12-18 |
| Грузовик «M939 Truck» (без тента — шасси ЗРК) | J-Toastie, poly.pizza/m/y8lBpvMlim | CC BY 3.0 — в титрах: «M939 Truck by J-Toastie, CC BY 3.0, via Poly Pizza» | `Art/Globe/Models/Launcher.bytes` | 2026-12-18 |
| Палатка «Military Tent» (без растяжек) | KolosStudios, poly.pizza/m/vQANVbSE0v | CC BY 3.0 — в титрах: «Military Tent by KolosStudios, CC BY 3.0, via Poly Pizza» | `Art/Globe/Models/Tent.bytes` | 2026-12-18 |
| Авиалайнер «Airplane» | Poly by Google, poly.pizza/m/a3XrQkLNna9 | CC BY 3.0 — в титрах: «Airplane by Poly by Google, CC BY 3.0, via Poly Pizza» | `Art/Globe/Models/Airliner.bytes` | 2026-12-18 |
