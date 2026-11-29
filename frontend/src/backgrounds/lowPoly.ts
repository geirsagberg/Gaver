// Low-poly background: a jittered grid of points, triangulated and colored by
// blending a random ColorBrewer gradient across x and y.
//
// Based on the approach of Trianglify by Quinn Rohlf (https://github.com/qrohlf/trianglify),
// licensed under the GPLv3, like this project.

import Delaunator from 'delaunator'
import { colorbrewer } from './colorbrewer'
import { hexToLab, labToCss, mixLab, type Lab } from './lab'

const cellSize = 75
const variance = 0.75

type Point = [x: number, y: number]

export function lowPoly(width: number, height: number): HTMLCanvasElement {
  const points = jitteredGrid(width, height)
  const triangles = Delaunator.from(points).triangles
  const gradient = randomGradient()

  const canvas = document.createElement('canvas')
  const ratio = window.devicePixelRatio || 1
  canvas.width = width * ratio
  canvas.height = height * ratio
  canvas.style.width = `${width}px`
  canvas.style.height = `${height}px`

  const ctx = canvas.getContext('2d')!
  ctx.scale(ratio, ratio)
  ctx.lineJoin = 'round'
  ctx.lineWidth = 2

  const polys = []
  for (let i = 0; i < triangles.length; i += 3) {
    const vertices = [points[triangles[i]], points[triangles[i + 1]], points[triangles[i + 2]]]
    const cx = (vertices[0][0] + vertices[1][0] + vertices[2][0]) / 3
    const cy = (vertices[0][1] + vertices[1][1] + vertices[2][1]) / 3
    const color = labToCss(mixLab(gradient(clamp(cx / width)), gradient(clamp(cy / height)), 0.5))
    polys.push({ vertices, color })
  }

  // Stroke every triangle first so antialiasing leaves no gaps between fills.
  // See https://stackoverflow.com/q/19319963/381299
  for (const { vertices, color } of polys) {
    trace(ctx, vertices)
    ctx.strokeStyle = color
    ctx.stroke()
  }
  for (const { vertices, color } of polys) {
    trace(ctx, vertices)
    ctx.fillStyle = color
    ctx.fill()
  }

  return canvas
}

// A grid with two extra cells on each side, so jittered edges still cover the canvas.
function jitteredGrid(width: number, height: number): Point[] {
  const cols = Math.floor(width / cellSize) + 4
  const rows = Math.floor(height / cellSize) + 4
  const offsetX = (cols * cellSize - width) / 2 - cellSize / 2
  const offsetY = (rows * cellSize - height) / 2 - cellSize / 2
  const jitter = () => (Math.random() - 0.5) * cellSize * variance

  const points: Point[] = []
  for (let row = 0; row < rows; row++) {
    for (let col = 0; col < cols; col++) {
      points.push([col * cellSize - offsetX + jitter(), row * cellSize - offsetY + jitter()])
    }
  }
  return points
}

function randomGradient(): (t: number) => Lab {
  const palettes = Object.values(colorbrewer)
  const stops = palettes[Math.floor(Math.random() * palettes.length)].map(hexToLab)
  const segments = stops.length - 1
  return (t) => {
    const i = Math.min(Math.floor(t * segments), segments - 1)
    return mixLab(stops[i], stops[i + 1], t * segments - i)
  }
}

function trace(ctx: CanvasRenderingContext2D, [a, b, c]: Point[]) {
  ctx.beginPath()
  ctx.moveTo(a[0], a[1])
  ctx.lineTo(b[0], b[1])
  ctx.lineTo(c[0], c[1])
  ctx.closePath()
}

function clamp(t: number) {
  return Math.max(0, Math.min(1, t))
}
