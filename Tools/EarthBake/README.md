# EarthBake

Builds the globe relief from a NASA elevation map.

- Input height map: `gebco_08_rev_elev_21600x10800.jpg` from https://science.nasa.gov/earth/earth-observatory/blue-marble-next-generation/topography-bathymetry-maps (NASA Earth Observatory, GEBCO data). Not stored in the repo.
- Input albedo: the original Solar System Scope `8k_earth_daymap.jpg` (CC BY 4.0), i.e. `Art/Globe/EarthDay.jpg` before relief shading (git history, commit 10676ae).
- Output: `Art/Globe/EarthNormal.png` (8192x4096 tangent-space normals) and `Art/Globe/EarthDay.jpg` (albedo with soft hillshade and valley shading).

```bash
python3 Tools/EarthBake/bake_relief.py --height gebco_08_rev_elev_21600x10800.jpg --albedo 8k_earth_daymap.jpg --normal-out Assets/_Project/Art/Globe/EarthNormal.png --albedo-out Assets/_Project/Art/Globe/EarthDay.jpg
```

Needs numpy and Pillow.
