// Minimal CIE Lab color math (D65 white point), enough to blend colors the
// way chroma-js does in 'lab' mode.

export type Lab = [l: number, a: number, b: number]

const white = [0.95047, 1, 1.08883]
const t0 = 4 / 29
const t1 = 6 / 29
const t2 = 3 * t1 * t1
const t3 = t1 * t1 * t1

export function hexToLab(hex: string): Lab {
  const n = parseInt(hex.slice(1), 16)
  const [r, g, b] = [n >> 16, (n >> 8) & 255, n & 255].map(toLinear)
  const x = labF((0.4124564 * r + 0.3575761 * g + 0.1804375 * b) / white[0])
  const y = labF((0.2126729 * r + 0.7151522 * g + 0.072175 * b) / white[1])
  const z = labF((0.0193339 * r + 0.119192 * g + 0.9503041 * b) / white[2])
  return [116 * y - 16, 500 * (x - y), 200 * (y - z)]
}

export function labToCss([l, a, b]: Lab): string {
  const fy = (l + 16) / 116
  const x = white[0] * labFInverse(fy + a / 500)
  const y = white[1] * labFInverse(fy)
  const z = white[2] * labFInverse(fy - b / 200)
  const rgb = [
    3.2404542 * x - 1.5371385 * y - 0.4985314 * z,
    -0.969266 * x + 1.8760108 * y + 0.041556 * z,
    0.0556434 * x - 0.2040259 * y + 1.0572252 * z,
  ].map(toSrgb)
  return `rgb(${rgb.join(',')})`
}

export function mixLab(from: Lab, to: Lab, t: number): Lab {
  return [from[0] + (to[0] - from[0]) * t, from[1] + (to[1] - from[1]) * t, from[2] + (to[2] - from[2]) * t]
}

function toLinear(channel: number) {
  const c = channel / 255
  return c <= 0.04045 ? c / 12.92 : ((c + 0.055) / 1.055) ** 2.4
}

function toSrgb(linear: number) {
  const c = linear <= 0.0031308 ? 12.92 * linear : 1.055 * linear ** (1 / 2.4) - 0.055
  return Math.round(Math.max(0, Math.min(1, c)) * 255)
}

function labF(t: number) {
  return t > t3 ? Math.cbrt(t) : t / t2 + t0
}

function labFInverse(t: number) {
  return t > t1 ? t * t * t : t2 * (t - t0)
}
