// Clawd, drawn as pixels out of coloured Boxes: he lives on top of the message box.

import { DESKS, GLYPHS, LONG, deskAt, hash, rain, stretchAt } from './beat.js'
import { HOBBIES, LENGTHS as FUN, ROOMS as SPACE } from './hobby.js'
import { LENGTHS as LONGER, ROOMS as WIDER, perform, together } from './more.js'
import { but, front, head, isHatted, spinning, tall, turning } from './wear.js'

const PX = 0.8 // columns one pixel takes
const TICK = 16 // ms per frame while he moves: 60 a second, where the person sets no other
const ROOMS = { ...SPACE, ...WIDER }

const BODY = '#D97757'
const SHADE = '#B65F43'
const NEAR = '#CC6B4C'
const EYE = '#17130F'
const CONFETTI = ['#F2C14E', '#5BC0EB', '#9BC53D', '#E55381', '#B388EB', '#FFFFFF']

// ---------------------------------------------------------------- the sprite

const GW = 30
const GH = 36
const GROUND = 28 // the line his feet stand on
const BL = 11 // the body's left column
const MID = 15 // his middle, the point he is placed and turned by

const PATTERNS = {
  z: ['1111', '0010', '0100', '1111'],
  heart: ['01010', '11111', '11111', '01110', '00100'],
  note: ['0011', '0010', '0010', '1110', '1110'],
  bang: ['11', '11', '11', '00', '11'],
}

function grid() {
  const cells = new Array(GW * GH).fill(null)
  const fill = (x, y, w, h, color) => {
    for (let j = Math.max(0, y); j < Math.min(GH, y + h); j++) {
      for (let i = Math.max(0, x); i < Math.min(GW, x + w); i++) cells[j * GW + i] = color
    }
  }
  return { cells, fill }
}

/** Bent over the laptop beside him, seen from the side. */
function leaning(pose, fill, extras) {
  const top = GROUND - 8
  const right = pose.turn > 0
  fill(BL, top, 8, 6, BODY)
  fill(right ? BL : BL + 6, top, 2, 6, SHADE)
  ;[0, 2, 5, 7].forEach((c, i) => {
    const color = i === (right ? 0 : 3) ? NEAR : BODY
    fill(BL + c, top + 6, 1, 1, color)
    extras.push([BL + c + (right ? -0.5 : 0.5), top + 7, 1, 1, color])
  })
  for (const x of right ? [3, 7] : [0, 4]) extras.push([BL + x, top + 1.5, 1, pose.eyes === 'tall' ? 1.6 : 1, EYE])
  const front = right ? BL + 8 : BL - 2
  const by = n => (right ? front : front + n)
  if (pose.tap === 0) extras.push([by(0.1), top + 3, 1.9, 2.4, BODY])
  else if (pose.tap === 1) extras.push([by(0.5), top + 2.6, 1.5, 2.2, BODY], [front, top + 5, 2, 1.8, NEAR])
  else extras.push([by(0.1), top + 2.6, 1.9, 2.7, NEAR], [by(0.5), top + 4.6, 1.5, 2.1, BODY])
}

/** Whirling about his own length: `pose.spin` degrees round, his legs spread to all sides.
    Of a box that turns one sees the front or the back, and one flank beside it. */
function spun(pose, fill, worn) {
  const top = GROUND - 8
  const a = (pose.spin * Math.PI) / 180
  const c = Math.cos(a)
  const s = Math.sin(a)
  const face = Math.round(8 * Math.abs(c))
  const flank = Math.round(6 * Math.abs(s))
  const x = MID - Math.round((face + flank) / 2)
  const first = c * s > 0 // the flank is on the left
  const arm = side => fill(MID - 1 + side * Math.round(5 * c), top + 1, 2, 2, side * s > 0 ? NEAR : BODY)
  arm(s > 0 ? -1 : 1)
  fill(first ? x + flank : x, top, face, 6, BODY)
  fill(first ? x : x + face, top, flank, 6, SHADE)
  arm(s > 0 ? 1 : -1)
  for (const way of [c, -c, s, -s]) {
    for (let k = 0; k < 3; k++) fill(MID - 1 + Math.round((3 + k) * way), top + 6 + k, 2, 1, BODY)
  }
  const at = first ? x + flank : x
  if (c >= 0.3) {
    fill(at + Math.round(c), top + 1, 1, 1, EYE)
    fill(at + Math.round(6 * c), top + 1, 1, 1, EYE)
  }
  spinning(fill, worn, top, x, face + flank, at, c)
}

/** The pose as pixels, and what is finer than a pixel (the eyes) as extras. */
function sprite(pose, clothes) {
  const { cells, fill } = grid()
  const extras = []
  const worn = but(clothes, pose.without)
  if (pose.lean) {
    leaning(pose, fill, extras)
    const top = GROUND - 8
    head(fill, worn, top, false)
    head(fill, worn, top, true)
    extras.push(...front(worn, BL + (pose.turn > 0 ? 3 : 0), BL + (pose.turn > 0 ? 7 : 4), top + 1.5, top))
    return { cells, extras }
  }
  if (pose.spin !== undefined) {
    spun(pose, fill, worn)
    return { cells: turned(cells, pose.angle, true), extras }
  }
  const sink = pose.sink ?? 0
  const top = GROUND - 8 + sink
  const turn = pose.turn ?? 0

  const arm = (side, how) => {
    const x = side < 0 ? BL - 2 : BL + 8
    const dy = how?.dy ?? 0
    if (how?.up) {
      fill(x, top - 1 + dy, 2, 2, BODY)
      fill(side < 0 ? BL - 1 : BL + 8, top + 1 + dy, 1, 1, BODY)
    } else {
      fill(x, top + 2 + dy, 2, 2, BODY)
    }
  }

  if (!pose.cap) head(fill, worn, top, false)
  if (turn <= 0) arm(-1, pose.left)
  if (turn >= 0) arm(1, pose.right)

  fill(BL, top, 8, 6, BODY)
  ;[0, 2, 5, 7].forEach((c, i) => {
    fill(BL + c, top + 6, 1, Math.max(0, 2 - sink - (pose.legs?.[i] ?? 0)), BODY)
  })

  if (pose.split) {
    for (let k = 0; k < 3; k++) {
      fill(BL - k, top + 6 + k, 2, 1, BODY)
      fill(BL + 6 + k, top + 6 + k, 2, 1, BODY)
    }
  }
  if (pose.kick) fill(pose.kick < 0 ? BL - 3 : BL + 7, top + 6, 4, 1, BODY)

  // Turned: the side he turns away from is in shade, the near arm in front.
  if (turn !== 0) {
    const c = turn > 0 ? 0 : 7
    fill(BL + c, top, 1, 6, SHADE)
    fill(BL + c, top + 6, 1, Math.max(0, 2 - sink - (pose.legs?.[c === 0 ? 0 : 3] ?? 0)), SHADE)
    fill(turn > 0 ? BL - 1 : BL + 6, top + 2 + (pose.left?.dy ?? 0), 3, 2, NEAR)
  }

  if (pose.cap) {
    const b = top - 1
    fill(BL, b, 8, 1, '#F4EFE6')
    fill(BL + 1, b - 1, 7, 1, '#4F6FBF')
    fill(BL + 2, b - 2, 7, 1, '#4F6FBF')
    fill(BL + 4, b - 3, 5, 1, '#4F6FBF')
    fill(BL + 8, b - 1, 2, 1, '#3E5AA3')
    fill(BL + 9, b, 1, 1, '#3E5AA3')
    fill(BL + 9, b + 1, 2, 2, '#F4EFE6')
  } else head(fill, worn, top, true)
  if (pose.angle) turning(fill, worn, top)

  const ex = [BL + 1 + turn, BL + 6 + turn]
  const ey = top + 1
  const lx = (pose.look?.x ?? 0) * 0.6
  const ly = (pose.look?.y ?? 0) * 0.5

  if (pose.angle) {
    ex.forEach(x => fill(x, ey, 1, 1, EYE))
  } else {
    ex.forEach((x, i) => {
      if (pose.wink === (i === 0 ? -1 : 1)) extras.push([x - 0.25, ey + 0.4, 1.5, 0.5, EYE])
      else if (pose.eyes === 'closed') extras.push([x - 0.1, ey + 0.65, 1.2, 0.35, EYE])
      else if (pose.eyes === 'half') extras.push([x + lx, ey + 0.5, 1, 0.6, EYE])
      else if (pose.eyes === 'wide') extras.push([x - 0.15, ey - 0.3, 1.3, 1.5, EYE])
      else if (pose.eyes === 'happy') {
        extras.push([x - 0.35, ey + 0.45, 0.6, 0.6, EYE])
        extras.push([x + 0.1, ey, 0.8, 0.6, EYE])
        extras.push([x + 0.75, ey + 0.45, 0.6, 0.6, EYE])
      } else if (pose.eyes === 'sad') {
        extras.push([x, ey + 0.4, 1, 0.9, EYE])
        extras.push([x + (i === 0 ? -0.4 : 0.2), ey - 0.3, 1.2, 0.35, SHADE])
      } else extras.push([x + lx, ey + ly, 1, 1, EYE])
    })
  }

  if (!pose.angle) extras.push(...front(worn, ex[0], ex[1], ey, top))

  if (pose.mouth) {
    const m = pose.mouth
    extras.push([MID - m / 2, top + 2.6, m, m, '#6E2F22'])
  }

  if (pose.prop === 'laptop') {
    fill(BL + 1, GROUND - 4, 6, 4, '#C5CAD1')
    fill(BL, GROUND - 1, 8, 1, '#8C939D')
    extras.push([MID - 0.5, GROUND - 3, 1, 1, '#FFFFFF'])
  }
  if (pose.prop === 'glass') {
    const gx = BL + 8 + Math.round(pose.glass?.x ?? 0)
    const gy = top + Math.round(pose.glass?.y ?? 0)
    fill(gx, gy - 3, 3, 3, '#BFE3F5')
    fill(gx, gy - 4, 3, 1, '#E3E6EA')
    fill(gx, gy, 3, 1, '#E3E6EA')
    fill(gx - 1, gy - 3, 1, 3, '#E3E6EA')
    fill(gx + 3, gy - 3, 1, 3, '#E3E6EA')
    fill(gx + 1, gy + 1, 1, 2, '#8A5A3C')
  }

  return { cells: pose.angle ? turned(cells, pose.angle, pose.floor) : cells, extras }
}

/** Rotates the pixels about his middle, in half pixels so his outline stays clean;
    on the `floor` whatever is lowest then touches the ground. */
function turned(cells, degrees, floor) {
  const out = new Array(GW * GH * 4).fill(null)
  const a = (degrees * Math.PI) / 180
  const cos = Math.cos(a)
  const sin = Math.sin(a)
  const cy = GROUND - 4
  for (let y = 0; y < GH * 2; y++) {
    for (let x = 0; x < GW * 2; x++) {
      const dx = (x + 0.5) / 2 - MID
      const dy = (y + 0.5) / 2 - cy
      const sx = Math.floor(MID + dx * cos + dy * sin)
      const sy = Math.floor(cy - dx * sin + dy * cos)
      if (sx >= 0 && sx < GW && sy >= 0 && sy < GH) out[y * GW * 2 + x] = cells[sy * GW + sx]
    }
  }
  if (!floor) return out
  const row = GW * 2
  const low = Math.floor(out.findLastIndex(Boolean) / row) + 1 - GROUND * 2
  return out.map((_, i) => out[i + low * row] ?? null)
}

/** Merges equal pixels into few rectangles: `[x, y, w, h, color]`, `fine` cells to a pixel. */
function rects(cells, fine) {
  const W = GW * fine
  const H = GH * fine
  const used = new Array(cells.length).fill(false)
  const list = []
  for (let y = 0; y < H; y++) {
    for (let x = 0; x < W; x++) {
      const color = cells[y * W + x]
      if (!color || used[y * W + x]) continue
      let w = 1
      while (x + w < W && cells[y * W + x + w] === color && !used[y * W + x + w]) w++
      let h = 1
      const fits = row => {
        for (let i = x; i < x + w; i++) {
          if (cells[row * W + i] !== color || used[row * W + i]) return false
        }
        return true
      }
      while (y + h < H && fits(y + h)) h++
      for (let j = y; j < y + h; j++) for (let i = x; i < x + w; i++) used[j * W + i] = true
      list.push([x / fine, y / fine, w / fine, h / fine, color])
    }
  }
  return list
}

function pattern(name, x, y, scale, color) {
  const list = []
  PATTERNS[name].forEach((row, j) => {
    for (let i = 0; i < row.length; i++) {
      if (row[i] !== '1') continue
      let w = 1
      while (row[i + w] === '1') w++
      list.push([x + i * scale, y + j * scale, w * scale, scale, color])
      i += w
    }
  })
  return list
}

// ------------------------------------------------------------------ the pet

/** How long each emote runs, in ms. `walk` ends where it arrives. */
const LENGTH = {
  flip: 1250,
  party: 4200,
  happy: 1500,
  wave: 2000,
  dance: 3800,
  breakdance: 7400,
  sad: 4200,
  startle: 900,
  yawn: 2200,
  love: 1500,
  look: 2200,
  stretch: 2000,
  matrix: 8000,
  ...FUN,
  ...LONGER,
}

const rand = (a, b) => a + Math.random() * (b - a)
/** Something of his own now and then: after a minute, or after five at most. */
/** How long until he does something of his own: as lively as the person wants him, never at "0 0". */
const rest = ({ lively } = {}) => {
  const [from, to] = (lively || '60 295').split(' ').map(Number)

  return to > 0 ? rand(from * 1000, to * 1000) : Infinity
}
/** He does not nod off so soon where the person wants him lively. */
const isLively = ({ lively }) => {
  const to = Number((lively ?? '').split(' ')[1])

  return to > 0 && to <= 120
}
/** The app draws no more than sixty a second, so more than that is for the desktop alone. */
const tickOf = ({ fps }) => (fps > 0 && fps < 60 ? 1000 / Math.max(30, fps) : TICK)
const pick = list => list[Math.floor(Math.random() * list.length)]

/** Whether the person switched this emote off, in the desktop's window. */
const isOff = (props, name) => ` ${props.off ?? ''} `.includes(` ${name === 'sleep' ? 'yawn' : name} `)
/** One of these by chance, but none that is switched off. */
const wanted = (props, names) => pick(names.filter(name => !isOff(props, name)))

function born(props) {
  return {
    props,
    things: [],
    behind: [],
    worn: [],
    ms: TICK,
    kind: '',
    desk: '',
    rain: [],
    typeAt: 0,
    typedAt: -1e9,
    side: 1,
    seen: props.nonce ?? 0,
    pinged: props.activity ?? 0,
    t: 0,
    now: Date.now(),
    shift: 0,
    cx: null,
    // In a session that has just begun he says hello.
    act: props.nonce || isOff(props, 'wave') ? null : { name: 'wave', at: 0, marks: {} },
    asleep: false,
    active: 0,
    blinkAt: 1500,
    blinks: 0,
    idleAt: rest(props),
    checkAt: 1500,
    parts: [],
    friends: [],
    company: [],
    slide: 0,
    isGone: false,
    paced: props.lively,
    focused: true,
    look: { x: 0, y: 0 },
    pose: {},
    lift: 0,
    sx: 1,
    sy: 1,
  }
}

function start(s, name, extra) {
  s.act = { name, at: s.t, marks: {}, ...extra }
}

function wake(s, gently) {
  s.active = s.t
  if (!s.asleep) return
  s.asleep = false
  s.idleAt = s.t + rest(s.props)
  if (!gently && !isOff(s.props, 'startle')) start(s, 'startle')
}

/** True once per emote, the first frame past `ms`. */
function once(s, mark, ms) {
  if (s.act.marks[mark] || s.t - s.act.at < ms) return false
  s.act.marks[mark] = true
  return true
}

function confetti(s, count) {
  for (let i = 0; i < count; i++) {
    const side = i % 2 ? 1 : -1
    s.parts.push({
      kind: 'confetti',
      x: s.cx + side * 5,
      y: 6,
      vx: side * rand(-6, 24),
      vy: rand(24, 52),
      g: 52,
      drag: 1.1,
      life: rand(1800, 3000),
      age: 0,
      spin: rand(0, 6),
      color: pick(CONFETTI),
    })
  }
}

function emit(s, kind, part) {
  s.parts.push({ kind, x: s.cx, y: 10, vx: 0, vy: 5, g: 0, drag: 0, life: 1600, age: 0, scale: 0.6, ...part })
}

/** Whether he would stand clear of text and of the interface at `cx`. */
function isFree(s, cx, world, [left, right, high] = [7, 7, 9]) {
  const x0 = (cx - left) * PX
  const x1 = (cx + right) * PX
  const y0 = world.rows - (high * PX) / world.ratio
  return !world.beneath.some(
    b => b.x < x1 && b.x + b.columns > x0 && b.y + b.rows > y0 + 0.1 && b.y < world.rows - 0.1,
  )
}

/** Whether there is room for a hobby where he stands, and nothing written in its way. */
function fits(s, name, world) {
  const [open, other, high] = ROOMS[name]
  const side = s.cx + open > world.width ? -1 : 1
  if (high > world.height || s.cx - 20 < 0) return false
  if (!isFree(s, s.cx, world, side > 0 ? [other, open, high] : [open, other, high])) return false
  if (name !== 'skate') return true
  // His way there and back.
  const to = s.cx > world.width / 2 ? s.cx - 62 : s.cx + 62
  return isFree(s, s.cx, world, to < s.cx ? [s.cx - Math.max(0, to), 7, high] : [7, Math.min(world.width, to) - s.cx, high])
}

/** Goes to `desk`, where there is room: for the PC he steps aside from text in its way,
    and only where all is full of it he stays. */
function sit(s, world, desk) {
  s.desk = desk
  s.typedAt = -1e9
  s.side = s.cx + 21 > world.width ? -1 : 1
  if (desk !== 'pc') return
  const sides = cx => [1, -1].filter(side => (side > 0 ? cx + 21 <= world.width : cx >= 21))
  const free = cx => isFree(s, cx, world) && sides(cx).some(side => isFree(s, cx + side * 14, world))
  const spots = [s.cx]
  for (let cx = world.width - 11; cx >= 11; cx -= 3) spots.push(cx)
  const to = spots.find(free) ?? spots.find(cx => sides(cx).length > 0) ?? s.cx
  s.side = sides(to).find(side => isFree(s, to + side * 14, world)) ?? sides(to)[0] ?? -1
  if (Math.abs(to - s.cx) > 2 && !isOff(s.props, 'walk')) start(s, 'walk', { to })
  else s.cx = to
}

/** Since when the green code runs, or 0 while it does not. */
function wetSince(s) {
  const p = s.props
  if (isOff(p, 'matrix')) return 0
  if (s.act?.name === 'matrix') return (s.act.marks.since ??= s.now)
  const since = p.codeSince + LONG + (p.isOwn ? s.shift : 0)
  return p.isWorking && p.codeSince > 0 && s.now >= since ? since : 0
}

function step(s, world, ms) {
  const dt = ms / 1000
  s.ms = ms
  s.t += ms
  // Apart from the one on the desktop he lives by a clock of his own.
  s.now = Date.now() + (s.props.isOwn ? s.shift : 0)
  const p = s.props
  s.worn = (p.wear ?? '').split(' ').filter(Boolean)
  if (p.isBirthday && !isHatted(s.worn)) s.worn = ['partyhat', ...s.worn]
  if (p.lively !== s.paced) {
    s.paced = p.lively
    s.idleAt = s.t + rest(p)
  }
  const home = world.width - 11
  if (s.cx === null) s.cx = home
  s.cx = Math.min(Math.max(s.cx, 11), Math.max(11, home))

  // What happened outside: a new emote, typing, the window coming back.
  if (p.activity !== s.pinged) {
    s.pinged = p.activity
    wake(s)
  }
  if (world.focused !== s.focused) {
    s.focused = world.focused
    if (world.focused) wake(s)
  }
  if (p.isWorking) wake(s)
  if (p.nonce !== s.seen) {
    s.seen = p.nonce
    s.active = s.t
    if (isOff(p, p.emote)) {
      s.asleep = false
    } else if (p.emote === 'sleep') {
      s.act = null
      s.asleep = true
    } else {
      s.asleep = false
      if (LENGTH[p.emote]) start(s, p.emote)
    }
    s.idleAt = s.t + rest(s.props)
  }

  if (s.act && isOff(p, s.act.name)) s.act = null
  if (s.asleep && isOff(p, 'yawn')) {
    s.asleep = false
    s.active = s.t
  }
  if (p.isWorking && !s.worked) {
    for (let i = 0; i < 9; i++) {
      s.shift = -Math.floor(rand(1e8, 1e10))
      if (deskAt(stretchAt(Date.now() + s.shift).n, DESKS) !== s.desk) break
    }
    s.desk = ''
  }
  s.worked = p.isWorking

  // Asleep after a while of nothing: a yawn first, then the cap.
  const isQuiet = !p.isWorking
  if (isQuiet && !isOff(p, 'yawn') && !s.asleep && s.act?.name !== 'yawn' && s.t - s.active > p.sleepAfter * (isLively(p) ? 6 : 1)) {
    start(s, 'yawn')
  }

  if (s.act && LENGTH[s.act.name] && s.t - s.act.at >= LENGTH[s.act.name]) {
    if (s.act.name === 'yawn') s.asleep = true
    s.act = null
  }

  // Alive while nothing goes on.
  if (isQuiet && !s.act && !s.asleep) {
    if (s.t > s.checkAt) {
      s.checkAt = s.t + 1200
      if (!isFree(s, s.cx, world)) {
        for (let cx = home; cx >= 11; cx -= 3) {
          if (isFree(s, cx, world)) {
            // Out of the way of text he goes also where he may not walk about.
            if (Math.abs(cx - s.cx) > 2) isOff(p, 'walk') ? (s.cx = cx) : start(s, 'walk', { to: cx })
            break
          }
        }
      }
    }
    if (!s.act && s.t > s.idleAt && world.focused && !world.still) {
      s.idleAt = s.t + rest(s.props)
      const next = wanted(p, ['look', 'look', 'stretch', 'stretch', 'walk', 'wave', 'flip', ...Object.keys(ROOMS).filter(name => fits(s, name, world))])
      if (next === 'walk') {
        const to = Math.min(home, Math.max(11, s.cx + pick([-1, 1]) * rand(12, 34)))
        if (Math.abs(to - s.cx) > 6 && isFree(s, to, world)) start(s, 'walk', { to })
      } else if (next) start(s, next)
    }
  }

  animate(s, world)
  // Where something is written his companions make themselves scarce.
  s.company = together(s, world, (p.friends ?? '').split(' ').filter(Boolean)).filter(f => isFree(s, f.at, world, [4, 4, f.high + 5]))

  // Behind him, but never over what is written there.
  const since = wetSince(s)
  s.rain = since === 0 ? [] : rain(world.still ? since + 9000 : s.now, since).filter(([x, y]) => {
    const x0 = (s.cx + x) * PX
    const y0 = world.rows + (y * PX) / world.ratio
    if (x0 < 0 || y0 < 0 || x0 + 1.5 * PX > world.width * PX) return false
    return !world.beneath.some(b => b.x < x0 + 1.5 * PX && b.x + b.columns > x0 && b.y < y0 + (2.5 * PX) / world.ratio && b.y + b.rows > y0)
  })

  for (const q of s.parts) {
    q.age += ms
    q.vy -= q.g * dt
    q.vx *= 1 - q.drag * dt
    if (q.kind === 'confetti') q.vy = Math.max(q.vy, -13)
    q.x += q.vx * dt
    q.y += q.vy * dt
  }
  s.parts = s.parts.filter(q => q.age < q.life && q.y > 0)
}

/** Something beside him: `x` from his middle, `y` from the ground, mirrored with his side. */
const put = (s, x, y, w, h, color) => s.things.push([s.side < 0 ? -x - w : x, y, w, h, color])
const hold = (s, pose, arm) => (pose[s.side > 0 ? 'right' : 'left'] = arm)

function computer(s, pose, tap) {
  hold(s, pose, { dy: 1 + tap })
  pose.look = { x: s.side, y: 0 }
  put(s, 9, -11, 11, 8, '#C5CAD1')
  put(s, 10, -10, 9, 6, '#1E2430')
  put(s, 13, -3, 3, 2, '#8C939D')
  put(s, 11, -1, 7, 1, '#8C939D')
  put(s, 5, -1, 5, 1, '#E3E6EA')
  // Lines of code, growing one by one.
  const widths = [5, 3, 6, 4, 2, 5, 7]
  const line = Math.floor(s.now / 900)
  for (let i = 0; i < 3; i++) {
    const n = line + i
    const w = i === 2 ? (widths[n % 7] * (s.now % 900)) / 900 : widths[n % 7]
    s.things.push([s.side > 0 ? 11 + (n % 2) : -18 + (n % 2), -9 + i * 2, Math.max(0.3, w), 0.9, CONFETTI[n % 5]])
  }
}

function atLaptop(s, pose, tap) {
  pose.prop = 'laptop'
  pose.left = { dy: tap }
  pose.right = { dy: 1 - tap }
  pose.look = { x: Math.floor(s.now / 700) % 2 ? 0.5 : -0.5, y: 1 }
  const bit = Math.floor(s.now / 550)
  if (bit === s.bit) return
  s.bit = bit
  emit(s, 'bit', { x: s.cx + (hash(bit, 3) % 101) / 10 - 5, y: 9, vy: 7, life: 1100, w: 0.8 + (hash(bit, 4) % 17) / 10, color: CONFETTI[hash(bit, 5) % 6] })
}

const METAL = '#9C9C98'
/** A wink, the laptop comes out from behind him, and off he types; `left` ms before the
    end he puts it away again. Answers how tall he is. */
function typing(s, pose, ms, left) {
  const metal = (...at) => put(s, ...at, METAL)
  const laptop = (open, up) => {
    metal(4.9, -0.6 - up, 2.6, 0.6)
    for (let i = 0; i < 6; i++) metal(7.2 + 0.45 * i, -1 - up - 0.5 * i * open, 0.6, 0.7)
  }
  const behind = () => {
    hold(s, pose, { dy: 1 })
    pose[s.side > 0 ? 'left' : 'right'] = { dy: -1 }
    return 0.94
  }
  const bend = (eyes, tap) => Object.assign(pose, { lean: true, turn: s.side, eyes, tap })
  pose.look = { x: 0, y: 0 }
  if (ms < 430) {
    if (ms < 100) return 1
    pose.wink = -s.side
    return behind()
  }
  if (ms < 720) {
    hold(s, pose, { up: true })
    metal(4.7, -9.6, 3, 0.6)
    metal(7.2, -12.2, 0.5, 3)
  } else if (ms < 820) {
    hold(s, pose, { dy: 1 })
    metal(5.2, -4.8, 2.6, 0.7)
    metal(7.2, -5.6, 1.4, 1.2)
    metal(7.9, -6.3, 1, 1)
  } else if (ms < 890) {
    hold(s, pose, { dy: 2 })
    laptop(1, 0)
  } else if (ms < 980) laptop(0.45, 0)
  else if (ms < 1060) {
    pose.left = { up: true, dy: -1 }
    pose.right = { up: true, dy: -1 }
    laptop(1, 0.4)
    return 1.06
  } else if (ms < 1150 || (left > 560 && left < 640)) {
    bend('tall', 2)
    laptop(1, 0)
    return 0.97
  } else if (left >= 640) {
    bend('open', Math.floor(s.now / 75) % 3)
    laptop(1, 0)
    return 0.92
  } else if (left > 450) {
    hold(s, pose, { dy: 1 })
    for (let i = 0; i < 5; i++) metal(5.4 + 0.6 * i, -5.4 + 0.45 * i, 1, 1.9 - 0.3 * i)
  } else if (left > 180) return behind()
  return 1
}

/** Sets this frame's pose, height and stretch from what he is doing. */
function animate(s, world) {
  const p = s.props
  const pose = { eyes: 'open', look: { ...s.look } }
  let lift = 0
  let sx = 1
  let sy = 1
  s.things = []
  s.behind = []
  s.kind = ''
  s.slide = 0
  s.isGone = false
  const breath = Math.sin(s.t / 520)
  const high = Math.max(4, Math.min(16, world.height - 13 - tall(s.worn)))

  const hop = (ms, height) => {
    const k = (ms % 420) / 420
    const up = Math.sin(Math.PI * k)
    lift = up * height
    sy = 1 + (up > 0.35 ? 0.06 : -0.14 * (1 - up / 0.35))
    sx = 2 - sy
  }
  const flip = ms => {
    if (ms < 200) {
      sy = 1 - 0.28 * Math.sin((ms / 200) * (Math.PI / 2))
      sx = 1.14
    } else if (ms < 980) {
      const k = (ms - 200) / 780
      lift = 4 * high * k * (1 - k)
      pose.angle = -Math.round((360 * k) / 15) * 15 || -1
    } else {
      const k = Math.min(1, (ms - 980) / 270)
      sy = 0.76 + 0.24 * k
      sx = 1.16 - 0.16 * k
      pose.eyes = 'happy'
    }
  }

  // Steps, a leg swept round on the floor, windmills, a spin on his head, and he freezes.
  const breakdance = ms => {
    const beat = Math.floor(ms / 200)
    const side = beat % 2 ? 1 : -1
    pose.eyes = 'happy'
    pose.without = 'hats'
    if (ms < 1400) {
      pose.kick = side
      pose.legs = side < 0 ? [2, 0, 0, 0] : [0, 0, 0, 2]
      pose.left = side < 0 ? { dy: 1 } : { up: true }
      pose.right = side < 0 ? { up: true } : { dy: 1 }
      lift = Math.sin((Math.PI * (ms % 200)) / 200) * 1.2
      s.cx += side * 0.0053 * s.ms
    } else if (ms < 2650) {
      const round = ((ms - 1400) / 500) * 2 * Math.PI
      const x = 7 * Math.cos(round)
      const near = Math.sin(round) > 0
      pose.sink = 1
      pose.legs = [1, 1, 1, 1]
      lift = 0.2
      pose.left = x > 0 ? { dy: 2 } : { up: true, dy: 1 }
      pose.right = x > 0 ? { up: true, dy: 1 } : { dy: 2 }
      pose.look = { x: Math.cos(round), y: 1 }
      s.things.push([Math.min(x, 0) - 1, -1.2, Math.abs(x) + 2, 1.2, near ? NEAR : BODY])
      s.things.push([x > 0 ? -6 : 4, -1.3, 2, 1.3, BODY])
    } else if (ms < 4600) {
      pose.floor = pose.split = true
      pose.angle = Math.max(15, Math.round((1260 * (ms - 2650)) / 1950 / 15) * 15)
    } else if (ms < 6100) {
      pose.angle = 180
      pose.spin = 720 * (1 - (1 - (ms - 4600) / 1500) ** 1.3)
    } else if (ms < 7150) {
      const k = Math.max(0, (ms - 6750) / 400)
      pose.floor = true
      pose.angle = ms < 6170 ? 195 : 210 + Math.round((150 * k) / 15) * 15
      pose.legs = [-1, 0, 1, 2]
      pose.kick = 1
      pose.left = { up: true, dy: 0 }
      lift = 4 * 6 * k * (1 - k)
    } else {
      const k = (ms - 7150) / 250
      sy = 0.78 + 0.22 * k
      sx = 1.16 - 0.16 * k
      pose.left = { up: true }
      pose.right = { up: true }
    }
    if (beat % 4 === 0 && act.note !== beat) {
      act.note = beat
      const to = beat % 8 ? 1 : -1
      emit(s, 'note', { x: s.cx + to * 9, y: 9, vx: to * 2, vy: 6, color: pick(CONFETTI) })
    }
  }

  // Blinking, now and then twice.
  if (s.t > s.blinkAt) {
    if (s.t > s.blinkAt + 130) {
      s.blinks = s.blinks ? 0 : Math.random() < 0.25 ? 1 : 0
      s.blinkAt = s.t + (s.blinks ? 140 : rand(2200, 5200))
    } else pose.eyes = 'closed'
  }

  const act = s.act
  const ms = act ? s.t - act.at : 0

  if (world.still) {
    // Less motion asked for: one still pose for each thing he does.
    pose.eyes = act?.name === 'sad' ? 'sad' : act ? 'happy' : 'open'
    if (s.asleep) Object.assign(pose, { eyes: 'closed', cap: true, sink: 2 })
    else if (p.isWorking && !act) {
      if (!isOff(p, 'code')) pose.prop = 'laptop'
      if (p.work === 'think' && !isOff(p, 'think')) s.kind = 'think'
    }
    if (act?.name === 'walk') {
      s.cx = act.to
      s.act = null
    }
    s.parts = []
  } else if (act) {
    // Big things stand on the side where there is room for them.
    if (ROOMS[act.name] && !act.marks.side) {
      act.marks.side = true
      s.side = s.cx + ROOMS[act.name][0] > world.width ? -1 : 1
    }
    switch (act.name) {
      case 'flip':
        flip(ms)
        break
      case 'party':
        if (once(s, 'a', 60)) confetti(s, 30)
        if (once(s, 'b', 1500)) confetti(s, 24)
        if (ms < 1250 && !isOff(p, 'flip')) flip(ms)
        else {
          hop(Math.abs(ms - 1250), 4.5)
          pose.eyes = 'happy'
          const wag = Math.floor(ms / 140) % 2
          pose.left = { up: true, dy: -wag }
          pose.right = { up: true, dy: wag - 1 }
        }
        break
      case 'happy':
        hop(ms, 3.5)
        pose.eyes = 'happy'
        pose.left = { up: true }
        pose.right = { up: true }
        break
      case 'wave':
        pose.right = { up: true, dy: Math.floor(ms / 170) % 2 ? -1 : 0 }
        pose.eyes = ms > 300 && ms < 1700 ? 'happy' : 'open'
        break
      case 'dance': {
        const beat = Math.floor(ms / 240)
        const side = beat % 2 ? 1 : -1
        pose.left = side < 0 ? { up: true } : { dy: 1 }
        pose.right = side > 0 ? { up: true } : { dy: 1 }
        pose.legs = side < 0 ? [1, 0, 0, 0] : [0, 0, 0, 1]
        pose.eyes = beat % 8 < 6 ? 'happy' : 'open'
        s.cx += side * 0.0053 * s.ms
        lift = beat % 4 === 3 ? 1 : 0
        if (beat % 3 === 0 && act.note !== beat) {
          act.note = beat
          emit(s, 'note', { x: s.cx + side * 9, y: 9, vx: side * 2, vy: 6, color: pick(CONFETTI) })
        }
        break
      }
      case 'breakdance':
        breakdance(ms)
        break
      case 'sad':
        pose.eyes = 'sad'
        pose.sink = 1
        pose.left = { dy: 1 }
        pose.right = { dy: 1 }
        sy = 0.97 + breath * 0.015
        if (Math.floor(ms / 900) !== act.tear) {
          act.tear = Math.floor(ms / 900)
          emit(s, 'tear', { x: s.cx + (act.tear % 2 ? 2.6 : -2.6), y: 5, vy: 0, g: 14, life: 900, color: '#7CC6F2' })
        }
        break
      case 'startle':
        lift = ms < 320 ? Math.sin((Math.PI * ms) / 320) * 4 : 0
        pose.eyes = 'wide'
        pose.left = { up: true }
        pose.right = { up: true }
        if (once(s, 'a', 0)) emit(s, 'bang', { x: s.cx - 0.6, y: 15 + above(s), vy: 1, life: 800, color: '#F2C14E' })
        break
      case 'yawn': {
        const k = Math.sin(Math.PI * Math.min(1, ms / 1500))
        pose.eyes = ms > 350 ? 'closed' : 'half'
        pose.mouth = ms < 1500 ? 2.2 * k : 0
        sy = 1 + 0.07 * k
        pose.right = ms < 1500 ? { up: true } : undefined
        pose.sink = ms > 1700 ? 1 : 0
        break
      }
      case 'love':
        pose.eyes = 'happy'
        sy = 1 + 0.04 * Math.sin(ms / 90)
        if (once(s, 'a', 0) || once(s, 'b', 450)) {
          emit(s, 'heart', { x: s.cx + rand(-6, 4), y: 11, vy: 7, color: '#E55381' })
        }
        break
      case 'stretch': {
        const k = Math.sin((Math.PI * ms) / 2000)
        sy = 1 + 0.24 * k
        sx = 1 - 0.1 * k
        pose.left = { up: true }
        pose.right = { up: true }
        pose.eyes = k > 0.45 ? 'closed' : 'half'
        break
      }
      case 'look':
        pose.look = { x: ms < 1000 ? -1 : 1, y: 0 }
        if (Math.abs(ms - 1000) < 90) pose.eyes = 'closed'
        break
      case 'matrix':
        atLaptop(s, pose, Math.floor(s.now / 150) % 2)
        break
      case 'walk': {
        const way = act.to - s.cx
        const dir = Math.sign(way)
        const stride = Math.floor(s.t / 130) % 2
        pose.turn = dir
        pose.legs = stride ? [1, 0, 1, 0] : [0, 1, 0, 1]
        pose.left = { dy: stride }
        lift = stride ? 0.4 : 0
        s.cx += dir * Math.min(Math.abs(way), 0.0152 * s.ms)
        if (Math.abs(way) <= 0.0152 * s.ms) s.act = null
        break
      }
      default: {
        const how = (LONGER[act.name] ? perform(s, pose, ms, world) : HOBBIES[act.name]?.(s, pose, ms, world)) ?? {}
        s.slide = how.slide ?? 0
        s.isGone = how.isGone ?? false
        lift = how.lift ?? 0
        sx = how.sx ?? 1
        sy = how.sy ?? 1
      }
    }
  } else if (s.asleep) {
    pose.eyes = 'closed'
    pose.cap = true
    pose.sink = 2
    pose.left = { dy: 1 }
    pose.right = { dy: 1 }
    sy = 1 + 0.045 * Math.sin(s.t / 900)
    if (!s.zAt || s.t > s.zAt) {
      s.zAt = s.t + 1500
      emit(s, 'z', { x: s.cx + 6, y: 10, vx: 2.2, vy: 4, life: 3200, scale: 0.45, grow: 0.15, color: '#AFC3F0' })
    }
  } else if (p.isWorking) {
    const tap = Math.floor(s.now / 150) % 2
    const stretch = stretchAt(s.now)
    if (p.work === 'code') {
      const turn = deskAt(stretch.n, DESKS.filter(name => !isOff(p, name)))
      // The PC needs its room; the narrowest box has none.
      const desk = turn === 'pc' && world.width < 32 ? (isOff(p, 'code') ? '' : 'code') : turn
      if (desk !== s.desk) sit(s, world, desk)
    }
    let kind = p.work === 'search' ? 'search' : p.work === 'code' ? s.desk : 'think'
    // Without what fits he thinks, and without that he just stands there.
    if (kind === '' || isOff(p, kind)) kind = 'think'
    if (isOff(p, kind)) kind = ''
    s.kind = kind
    if (kind === 'search') {
      const sweep = Math.sin(s.now / 480)
      pose.prop = 'glass'
      pose.glass = { x: 1 + sweep, y: 1 }
      pose.right = { dy: 0 }
      pose.look = { x: sweep, y: 0 }
    } else if (kind === 'pc') {
      computer(s, pose, tap)
    } else if (kind === 'type') {
      // Back from a look into a file he types on; after longer he gets it out again.
      if (s.t - s.typedAt > 300) s.typeAt = s.t - s.typedAt > 15_000 ? s.t : s.t - 1200
      s.typedAt = s.t
      sy = typing(s, pose, s.t - s.typeAt, stretch.till - s.now)
    } else if (kind === 'code') {
      atLaptop(s, pose, tap)
    } else {
      if (kind === 'think') {
        pose.right = { up: true, dy: 1 }
        pose.look = { x: 0.6, y: -1 }
      }
      sy = 1 + breath * 0.02
    }
  } else {
    sy = 1 + breath * 0.02
  }

  s.pose = pose
  s.lift = lift
  s.sx = sx
  s.sy = sy
}

/** How much higher than usual a sign over his head has to be, for his hat. */
const above = s => Math.max(0, tall(s.worn) - 1)

/** This frame as rectangles in pixels, `y` counted down from the region's top. */
function frame(s, height) {
  const list = []
  for (const [x, y, glyph, color] of s.rain) {
    for (const [i, j, w, h] of GLYPHS[glyph]) list.push([s.cx + x + i / 2, height + y + j / 2, w / 2, h / 2, color])
  }
  for (const [x, y, w, h, color] of s.behind) list.push([s.cx + x, height + y, w, h, color])
  for (const f of s.company) for (const [x, y, w, h, color] of f.pixels) list.push([s.cx + x, height + y, w, h, color])
  const { cells, extras } = s.isGone ? { cells: [], extras: [] } : sprite(s.pose, s.worn)
  const place = ([x, y, w, h, color]) => {
    list.push([
      s.cx + s.slide + (x - MID) * s.sx,
      height - s.lift - (GROUND - y) * s.sy,
      w * s.sx,
      h * s.sy,
      color,
    ])
  }
  // A hair of overlap, so no seam shows between two rectangles.
  if (!s.isGone) rects(cells, s.pose.angle ? 2 : 1).forEach(([x, y, w, h, color]) => place([x, y, w + 0.04, h + (y + h >= GROUND ? 0 : 0.04), color]))
  extras.forEach(place)
  for (const [x, y, w, h, color] of s.things) list.push([s.cx + x, height + y, w, h, color])

  if (s.kind === 'think') {
    const lit = Math.floor(s.now / 380) % 4
    for (let i = 0; i < 3; i++) {
      list.push([s.cx + 5 + i * 2.2, height - 12.5 - (lit === i ? 0.7 : 0), 1.3, 1.3, lit > i ? '#E8E3DA' : '#8D877E'])
    }
  }

  for (const q of s.parts) {
    const y = height - q.y
    if (q.kind === 'confetti') {
      const flat = Math.abs(Math.sin(q.age / 110 + q.spin))
      list.push([q.x, y, 1.1, 0.35 + 0.9 * flat, q.color])
    } else if (q.kind === 'tear') list.push([q.x, y, 0.8, 1.1, q.color])
    else if (q.kind === 'bit') list.push([q.x, y, q.w, 0.6, q.color])
    else if (q.kind === 'steam') {
      const w = q.w + q.age / 900
      list.push([q.x - w / 2 + Math.sin(q.age / 300), y, w, 0.8, q.color])
    }
    else {
      const scale = q.scale + (q.grow ?? 0) * (q.age / 1000)
      const sway = q.kind === 'z' ? Math.sin(q.age / 420) : 0
      list.push(...pattern(q.kind, q.x + sway, y, scale, q.color))
    }
  }
  return list
}

const round = n => Math.round(n * 1000) / 1000

export default function Clawd(props, surface) {
  const { Box } = surface.elements
  const ratio = props.ratio
  // The size comes with the props, so the first frame has one before layout.
  const columns = surface.columns || props.columns
  const rows = surface.rows || props.rows
  const width = columns / PX
  const height = (rows * ratio) / PX

  let s = surface.state?.s
  if (!s) {
    s = born(props)
    surface.setState({ s })
    let last = ''
    let waited = 0
    let at = Date.now()
    const run = () => {
      const tick = s.tick
      // Where the app calls less often than asked he catches up, bit by bit.
      at += tick
      const late = Date.now() - at
      if (late < -50 || late > 500) at = Date.now()
      const more = late > 1 && late <= 500 ? late / 4 : 0
      at += more
      waited += tick + more
      // Quick while he moves, unhurried while he types, and slow while he only breathes.
      const isBusy = s.act || s.props.nonce !== s.seen
      if (waited < (isBusy ? tick : s.props.isWorking || s.parts.length > 0 || s.friends.length > 0 ? Math.max(tick, 2 * TICK) : 4 * TICK) - 0.01) return
      const ms = Math.min(waited, 120)
      waited = 0
      const world = { ...s.world, beneath: surface.beneath ?? [], focused: surface.isWindowFocused, still: surface.isMotionReduced }
      step(s, world, ms)
      const drawn = frame(s, world.height)
      const next = JSON.stringify(drawn.map(r => r.map(n => (typeof n === 'number' ? Math.round(n * 12) : n))))
      if (next === last) return
      last = next
      s.drawn = drawn
      surface.setState({ s })
    }
    // Another number of frames a second counts from the next drawing on.
    s.pace = () => {
      if (s.tick === tickOf(s.props)) return
      s.stop?.()
      s.tick = tickOf(s.props)
      s.stop = surface.every(s.tick, run)
    }
    surface.onPointer(e => {
      if (e.type === 'down') {
        const slept = s.asleep
        wake(s)
        const does = s.props.isWorking || isOff(s.props, 'flip') ? 'happy' : 'flip'
        if (!slept && !isOff(s.props, does)) start(s, does)
      } else if (e.type === 'enter') {
        const slept = s.asleep
        wake(s)
        if (!slept && !s.act && !s.props.isWorking && !isOff(s.props, 'love')) start(s, 'love')
      } else if (e.type === 'move') {
        const x = (e.fine?.x ?? e.x + 0.5) / PX
        s.look = { x: Math.max(-1, Math.min(1, (x - s.cx) / 5)), y: 0 }
      } else if (e.type === 'leave') s.look = { x: 0, y: 0 }
    })
  }
  s.props = props
  s.pace()
  s.world = { width, height, rows, ratio, beneath: [], focused: true, still: false }
  if (!s.drawn) {
    if (s.cx === null) s.cx = width - 11
    s.worn = (props.wear ?? '').split(' ').filter(Boolean)
    s.drawn = frame(s, height)
  }

  return h(
    Box,
    { mono: true, position: 'relative', width: columns, height: rows, flexShrink: 0 },
    ...s.drawn.map(([x, y, w, hh, color]) =>
      h(Box, {
        position: 'absolute',
        left: round(x * PX),
        top: round((y * PX) / ratio),
        width: round(w * PX),
        height: round((hh * PX) / ratio),
        backgroundColor: props.skin?.[color] ?? color,
      }),
    ),
  )
}
