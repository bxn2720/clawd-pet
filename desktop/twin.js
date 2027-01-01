// His newer emotes and his companions. Everything below the line further down is made from
// desktop/Emotes.cs and desktop/Friends.cs by desktop/twin.pl: change it there.

import { isHatted, tall } from './wear.js'

const BODY = '#D97757'
const NEAR = '#CC6B4C'
const SHADE = '#B65F43'
const EYE = '#17130F'
const CONFETTI = ['#F2C14E', '#5BC0EB', '#9BC53D', '#E55381', '#B388EB', '#FFFFFF']

// What the emotes are written in; Stage.cs has the same words for the desktop.
let S, pose, world, X, T, side, lift, sx, sy, slide, vanished, layer

const Sin = Math.sin
const Cos = Math.cos
const Abs = Math.abs
const Sqrt = x => Math.sqrt(Math.max(0, x))
const Min = Math.min
const Max = Math.max
const I = Math.floor
const Way = (dx, dy) => (Math.atan2(dy, dx) * 180) / Math.PI
const Unit = x => (x < 0 ? 0 : x > 1 ? 1 : x)
const Ease = x => Unit(x) ** 2 * (3 - 2 * Unit(x))
const Arc = k => (k <= 0 || k >= 1 ? 0 : 4 * k * (1 - k))
const Rand = (a, b) => a + Math.random() * (b - a)
const Pick = list => list[Math.floor(Math.random() * list.length)]

const Back = () => (layer = S.behind)
const Fore = () => (layer = S.things)
const F = (x, y, w, h, c) => w > 0.01 && h > 0.01 && layer.push([x, y, w, h, c])
const P = (x, y, w, h, c) => F(side < 0 ? -x - w : x, y, w, h, c)
function Ball(x, y, r, c) {
  const by = r < 2.6 ? 0.5 : 1
  for (let d = -r; d < r - 0.1; d += by) {
    const w = Math.round(2 * Sqrt(r * r - (d + by / 2) ** 2)) / 2
    if (w > 0) F(x - w, y + d, 2 * w, by, c)
  }
}
const PBall = (x, y, r, c) => Ball(side * x, y, r, c)
function Line(x1, y1, x2, y2, w, c) {
  const dx = x2 - x1
  const dy = y2 - y1
  const n = Abs(dx) < 0.3 || Abs(dy) < 0.3 ? 1 : Math.ceil(Max(Abs(dx), Abs(dy)))
  for (let i = 0; i < n; i++) {
    const a = x1 + (dx * i) / n
    const b = y1 + (dy * i) / n
    F(Min(a, a + dx / n) - w / 2, Min(b, b + dy / n) - w / 2, Abs(dx) / n + w, Abs(dy) / n + w, c)
  }
}
const PLine = (x1, y1, x2, y2, w, c) => Line(side * x1, y1, side * x2, y2, w, c)
function Slab(x, y, w, h, degrees, c) {
  const cos = Cos((degrees * Math.PI) / 180)
  const sin = Sin((degrees * Math.PI) / 180)
  for (let i = 0.5 - w / 2; i < w / 2; i++) {
    for (let j = 0.5 - h / 2; j < h / 2; j++) F(x + i * cos - j * sin - 0.65, y + i * sin + j * cos - 0.65, 1.3, 1.3, c)
  }
}
const DYES = {
  K: '#2B2B33', W: '#F4EFE6', R: '#D9434B', r: '#A52F38', O: '#F08A3C', Y: '#F2C14E', y: '#C99A2E',
  G: '#6BB35A', g: '#4A8A3F', B: '#5B8DEF', b: '#3C5FB0', C: '#9AD8EE', P: '#E87FB0', p: '#B7558A',
  V: '#9B7BE0', v: '#6A4BC0', N: '#8A5A3C', n: '#5E3B26', T: '#D9A066', S: '#9AA3AD', s: '#5F6B7A', L: '#D5DAE0',
}
function Art(rows, x, y, z, isMirrored) {
  rows.forEach((row, j) => {
    for (let i = 0; i < row.length; i++) {
      if (row[i] === '.') continue
      let n = 1
      while (row[i + n] === row[i]) n++
      const at = (i - row.length / 2) * z
      F(x + (isMirrored ? -at - n * z : at), y + (j - rows.length) * z, n * z, z, DYES[row[i]])
      i += n - 1
    }
  })
}

/** The person's own Minecraft figure, as desktop/Steve.cs wrote it down. */
let figure = { text: '', frames: [] }
function Figure(x, y, face, frame) {
  const text = S.props.figure ?? ''
  if (text !== figure.text) figure = { text, frames: text.split('\n').map(one => one.split('/').map(row => row.match(/.{6}/g) ?? [])) }
  const rows = figure.frames[frame]
  if (!text || !rows) return
  const z = 0.5
  const isMirrored = face < 0 && (frame === 1 || frame === 2)
  rows.forEach((row, j) => {
    for (let i = 0; i < row.length; i++) {
      if (row[i] === '......') continue
      let n = 1
      while (row[i + n] === row[i]) n++
      const at = (i - row.length / 2) * z
      F(x + (isMirrored ? -at - n * z : at), y + (j - rows.length) * z, n * z, z, `#${row[i]}`)
      i += n - 1
    }
  })
}

const Eyes = how => (pose.eyes = how)
const LookAt = (x, y) => (pose.look = { x, y })
const Mouth = size => (pose.mouth = size)
const Left = (dy, up) => (pose.left = { dy, up })
const Right = (dy, up) => (pose.right = { dy, up })
const Hold = (dy, up) => (side > 0 ? Right(dy, up) : Left(dy, up))
const Other = (dy, up) => (side > 0 ? Left(dy, up) : Right(dy, up))
const Legs = (...legs) => (pose.legs = legs)
const Feet = beat => (beat % 2 === 1 ? Legs(1, 0, 1, 0) : Legs(0, 1, 0, 1))
const Sink = by => (pose.sink = by)
const Facing = to => (pose.turn = to)
const Wink = eye => (pose.wink = eye)
const Without = what => (pose.without = what)
const Tilt = degrees => (pose.angle = Math.round(degrees / 15) * 15)
const Lie = degrees => {
  Tilt(degrees)
  pose.floor = true
}
const Vanish = () => (vanished = true)
const Whirl = degrees => {
  pose.spin = degrees
  pose.angle ??= 0
}
const Hatted = () => isHatted(S.worn)
const Head = () => 8 + tall(S.worn)
const Wears = id => S.worn.includes(id)

const part = (kind, x, y, vx, vy, life, more) => S.parts.push({ kind, x: X + x, y, vx, vy, g: 0, drag: 0, life, age: 0, scale: 0.6, ...more })
const Bit = (x, y, vx, vy, g, life, w, color) => part('bit', x, y, vx, vy, life, { g, w, color })
const Puff = (x, y, vx, vy, life, w, color) => part('steam', x, y, vx, vy, life, { w, color })
const Sign = (kind, x, y, vx, vy, life, scale, color) => part(kind, x, y, vx, vy, life, { scale, color })
function Burst(n) {
  for (let i = 0; i < n; i++) {
    const way = i % 2 ? 1 : -1
    part('confetti', way * 5, 6, way * Rand(-6, 24), Rand(24, 52), Rand(1800, 3000), { g: 52, drag: 1.1, spin: Rand(0, 6), color: Pick(CONFETTI) })
  }
}
function Each(at, ms, from) {
  const n = I((at - from) / ms)
  if (at < from || n === S.act.beat) return false
  S.act.beat = n
  return true
}
function Once(n, ms) {
  if ((S.act.mark ?? 0) >= n || T - S.act.at < ms) return false
  S.act.mark = n
  return true
}
function Hop(ms, height) {
  const up = Sin((Math.PI * (ms % 420)) / 420)
  lift = up * height
  sy = 1 + (up > 0.35 ? 0.06 : -0.14 * (1 - up / 0.35))
  sx = 2 - sy
}

const Ceiling = () => world.height
const Reach = () => Max(12, Min(42, side > 0 ? world.width - X : X))
const Aside = () => Max(7, Min(42, side > 0 ? X : world.width - X))

const Heading = () => (S.act?.name === 'walk' ? (S.act.to > X ? 1 : -1) : 0)
const Shaken = () => false
const Performing = () => !!S.act && !['walk', 'yawn'].includes(S.act.name)
const Landing = () => {}

function enter(s, where) {
  S = s
  world = where
  X = s.cx
  T = s.t
  side = s.side
}

/** One frame of an emote: how high he is, how he is stretched, and how far beside his place. */
export function perform(s, stance, ms, where) {
  enter(s, where)
  pose = stance
  pose.left = { dy: 0, up: false }
  pose.right = { dy: 0, up: false }
  lift = slide = 0
  sx = sy = 1
  vanished = false
  Fore()
  MORE[s.act.name](ms)
  return { lift, sx, sy, slide, isGone: vanished }
}

/** His companions, each as the list of its pixels from his middle. */
export function together(s, where, ids) {
  enter(s, where)
  const were = s.friends ?? []
  s.friends = ids.map(id => were.find(f => f.Id === id) ?? { Id: id, At: 1e9, High: 0, Next: T + Rand(3000, 9000), Stray: 0, Jump: -1e9, Face: 1, Air: true, Walks: false })
  return s.friends.map((f, i) => {
    layer = []
    Follow(f, i, s.ms)
    return { at: f.At, top: f.High + (f.Id === 'skin' ? 8.5 : 5), pixels: layer }
  })
}

// ------------------------------------------------ made by twin.pl from here on
