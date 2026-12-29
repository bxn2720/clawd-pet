// What he does while he codes follows from the time of day alone: so the Clawd in the
// app and the one on the desktop (`Beat` in Pet.cs, the same sums) are always in step.

export const LONG = 10 * 60_000 // coding for so long, and the green code runs behind him
export const DESKS = ['pc', 'code', 'type']

/** A number that looks like chance and is the same for the same two numbers. */
export function hash(a, b) {
  let x = Math.imul(a | 0, 0x9e3779b1) ^ Math.imul(b | 0, 0x85ebca6b)
  x ^= x >>> 15
  x = Math.imul(x, 0x2c1b3c6d)
  x ^= x >>> 12
  x = Math.imul(x, 0x297a2d39)
  return (x ^ (x >>> 15)) >>> 0
}

const begins = n => n * 100_000 + (hash(n, 1) % 40_001)

/** The stretch of one to two and a half minutes that `now` lies in: its number and its end. */
export function stretchAt(now) {
  let n = Math.floor(now / 100_000)
  if (now < begins(n)) n--
  return { n, till: begins(n + 1) }
}

/** What he codes at in stretch `n`, of what he `can`: never the same twice running. */
export function deskAt(n, can) {
  if (can.length < 3) return can.length === 0 ? '' : can[n % can.length]
  const free = k => hash(k, 2) % 3
  if (n % 2 === 0) return can[free(n)]
  const others = [0, 1, 2].filter(i => i !== free(n - 1) && i !== free(n + 1))
  return can[others[hash(n, 2) % others.length]]
}

/** Digits and a sign, each as rectangles in half pixels, three wide and five high. */
export const GLYPHS = [
  [[0, 0, 1, 5], [2, 0, 1, 5], [1, 0, 1, 1], [1, 4, 1, 1]],
  [[1, 0, 1, 5], [0, 1, 1, 1]],
  [[0, 0, 1, 3], [2, 0, 1, 5], [1, 2, 1, 1]],
  [[0, 0, 3, 1], [2, 1, 1, 4]],
  [[0, 1, 3, 1], [0, 3, 3, 1]],
]
const PICKS = [0, 1, 0, 1, 0, 1, 2, 3, 4]
export const GREENS = ['#B6FFCB', '#4BE37F', '#2BB45E', '#1C8345', '#125730']

/** The green code at `now`, running since `since`: `[x, y, glyph, color]`, `x` from his
    middle and `y` from the ground, in pixels. */
export function rain(now, since) {
  const list = []
  for (let i = 0; i < 9; i++) {
    const round = 1800 + (hash(i, 6) % 900)
    const off = hash(i, 7) % round
    const n = Math.floor((now + off) / round)
    const from = n * round - off
    if (from < since) continue
    const head = Math.floor((now - from) / (90 + (hash(n, 8 + i) % 70)))
    for (let t = 0; t < GREENS.length; t++) {
      const row = head - t
      if (row >= 0 && row < 7) list.push([-13.5 + i * 3, -21 + row * 3, PICKS[hash(n, 100 + i * 10 + row) % PICKS.length], GREENS[t]])
    }
  }
  return list
}
