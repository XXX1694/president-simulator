# Запекание 3D-моделей для глобуса

Скрипт превращает GLB-модели в файлы `Assets/_Project/Art/Globe/Models/*.bytes`, которые игра читает при запуске (`PropModel`).

Что он делает:
- собирает все узлы модели в один меш, части из `parts` (например, башня танка) кладёт отдельно со своей точкой вращения;
- запекает цвет материала и текстуры (палитра Kenney) в цвет вершин, варианты из `variants` — дополнительными наборами цветов;
- переводит оси в систему Unity: вперёд +Z, вверх +Y, основание на нуле, длина или ширина равна 1 (`fit`).

## Как пересобрать

1. Скачать исходники в одну папку (`<src>`), имена как в `models.json`:
   - Kenney City Kit Commercial 2.1, City Kit Suburban 2.0, City Kit Industrial 2.0, Watercraft Pack 2.0 — архивы с opengameart.org, распакованные в `x-kenney_<имя>/`;
   - модели poly.pizza в `pp/`: `tank.glb` (FA5daiyZQq), `jet.glb` (6fyLMORhgGK), `helicopter.glb` (hG2Qr0A3zR), `drone.glb` (3Eio09miiAF), `truck.glb` (y8lBpvMlim), `tent.glb` (vQANVbSE0v), `airliner.glb` (a3XrQkLNna9).
2. Python 3 с `numpy` и `pillow`:
   ```
   python3 bake_models.py models.json <src> ../../Assets/_Project/Art/Globe/Models
   ```

Источники и лицензии каждой модели — в `Docs/ASSETS.md`.
