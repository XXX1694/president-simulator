import argparse
import numpy as np
from PIL import Image, ImageFilter

Image.MAX_IMAGE_PIXELS = None
MAX_METERS = 6400.0
EARTH_RADIUS = 6371000.0
MIN_COS = 0.25


def box(values, radius, axis):
    if radius < 1:
        return values
    size = 2 * radius + 1
    if axis == 1:
        padded = np.concatenate([values[:, -radius - 1:], values, values[:, :radius]], axis=1)
    else:
        padded = np.concatenate([np.repeat(values[:1], radius + 1, 0), values, np.repeat(values[-1:], radius, 0)], axis=0)
    total = np.cumsum(padded, axis=axis, dtype=np.float64)
    if axis == 1:
        return ((total[:, size:] - total[:, :-size]) / size).astype(np.float32)
    return ((total[size:] - total[:-size]) / size).astype(np.float32)


def blur(values, sigma):
    radius = int(round(sigma * 0.85))
    for _ in range(3):
        values = box(box(values, radius, 1), radius, 0)
    return values


def load_height(path, width, height):
    image = Image.open(path).convert("L").resize((width, height), Image.BOX)
    image = image.filter(ImageFilter.GaussianBlur(1.0))
    return np.asarray(image, dtype=np.float32) / 255.0 * MAX_METERS


def gradients(meters, sigma):
    meters = blur(meters, sigma)
    rows, cols = meters.shape
    latitudes = (0.5 - (np.arange(rows) + 0.5) / rows) * np.pi
    step = 2.0 * np.pi * EARTH_RADIUS / cols
    east = step * np.maximum(np.cos(latitudes), MIN_COS)[:, None]
    dx = (np.roll(meters, -1, 1) - np.roll(meters, 1, 1)) / (2.0 * east)
    down = np.vstack([meters[1:], meters[-1:]]) - np.vstack([meters[:1], meters[:-1]])
    dy = down / (2.0 * step)
    return dx, dy


def relief(meters, exaggeration):
    fine = gradients(meters, 0)
    coarse = gradients(meters, 6)
    dx = fine[0] * 0.6 + coarse[0] * 0.4
    dy = fine[1] * 0.6 + coarse[1] * 0.4
    return dx * exaggeration, dy * exaggeration


def normal_map(dx, dy):
    nx, ny, nz = -dx, -dy, np.ones_like(dx)
    length = np.sqrt(nx * nx + ny * ny + nz * nz)
    rgb = np.stack([nx / length, ny / length, nz / length], axis=-1)
    return Image.fromarray(np.clip((rgb * 0.5 + 0.5) * 255.0 + 0.5, 0, 255).astype(np.uint8))


def shade(dx, dy, meters, strength, occlusion):
    light = np.array([-0.55, -0.55, 0.63])
    light /= np.linalg.norm(light)
    nx, ny, nz = -dx, dy, np.ones_like(dx)
    length = np.sqrt(nx * nx + ny * ny + nz * nz)
    lambert = (nx * light[0] + ny * light[1] + nz * light[2]) / length
    flat = light[2]
    hill = np.clip(1.0 + (lambert - flat) * strength, 0.55, 1.35)
    valley = np.clip((blur(meters, 24) - meters) / 900.0, 0.0, 1.0)
    return hill * (1.0 - valley * occlusion)


def main():
    parser = argparse.ArgumentParser()
    parser.add_argument("--height", required=True)
    parser.add_argument("--albedo", required=True)
    parser.add_argument("--normal-out", required=True)
    parser.add_argument("--albedo-out", required=True)
    parser.add_argument("--width", type=int, default=8192)
    parser.add_argument("--exaggeration", type=float, default=14.0)
    parser.add_argument("--shade", type=float, default=0.55)
    parser.add_argument("--occlusion", type=float, default=0.18)
    args = parser.parse_args()

    meters = load_height(args.height, args.width, args.width // 2)
    dx, dy = relief(meters, args.exaggeration)
    normal_map(dx, dy).save(args.normal_out, optimize=True)

    albedo = Image.open(args.albedo).convert("RGB")
    if albedo.size != (args.width, args.width // 2):
        albedo = albedo.resize((args.width, args.width // 2), Image.LANCZOS)
    factor = shade(dx, dy, meters, args.shade, args.occlusion)[..., None]
    pixels = np.asarray(albedo, dtype=np.float32) * factor
    Image.fromarray(np.clip(pixels + 0.5, 0, 255).astype(np.uint8)).save(args.albedo_out, quality=93, subsampling=0)


if __name__ == "__main__":
    main()
