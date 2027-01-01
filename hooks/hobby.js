// What he does for fun: music, sport, tricks and something to eat. The one on the desktop
// does the same (Hobbies.cs). Each answers how high he is and how he is stretched.

import { isHatted, tall } from './wear.js'

const BODY = '#D97757'
const NEAR = '#CC6B4C'
const EYE = '#17130F'
const CONFETTI = ['#F2C14E', '#5BC0EB', '#9BC53D', '#E55381', '#B388EB', '#FFFFFF']
const rand = (a, b) => a + Math.random() * (b - a)
const pick = list => list[Math.floor(Math.random() * list.length)]
const odd = (ms, every) => Math.floor(ms / every) % 2 === 1
const UP = { up: true }

/** How long each runs, in ms. */
export const LENGTHS = { guitar: 6000, skate: 5600, pizza: 5600, juggle: 6200, magic: 6200, gum: 5400, jetpack: 6600, paint: 7000 }

/** The room each needs: to his open side, to the other, and upwards. */
export const ROOMS = { guitar: [12, 7, 14], skate: [7, 7, 16], pizza: [12, 7, 12], juggle: [8, 8, 21], magic: [16, 7, 16], gum: [7, 7, 10], jetpack: [8, 8, 25], paint: [20, 10, 15] }

const put = (s, x, y, w, h, color) => s.things.push([s.side < 0 ? -x - w : x, y, w, h, color])
const hold = (s, pose, arm) => (pose[s.side > 0 ? 'right' : 'left'] = arm)
const other = (s, pose, arm) => (pose[s.side > 0 ? 'left' : 'right'] = arm)
const emit = (s, kind, part) => s.parts.push({ kind, x: s.cx, y: 10, vx: 0, vy: 5, g: 0, drag: 0, life: 1600, age: 0, scale: 0.6, ...part })
const once = (s, mark, ms) => {
  if (s.act.marks[mark] || s.t - s.act.at < ms) return false
  return (s.act.marks[mark] = true)
}
const disc = (s, x, y, r, color) => {
  for (let d = -r; d < r - 0.1; d += 0.5) {
    const w = Math.round(2 * Math.sqrt(Math.max(0, r * r - (d + 0.25) ** 2))) / 2
    if (w > 0) s.things.push([x - w, y + d, 2 * w, 0.5, color])
  }
}

/** A few bars, a solo with the neck held high, and a jump for the last chord. */
function guitar(s, pose, ms) {
  const beat = Math.floor(ms / 190)
  const solo = ms > 3000 && ms < 5100
  const last = ms >= 5100
  const strum = Math.sin(ms / (solo ? 45 : 95))
  let lift = 0
  let sy = 1
  if (last) {
    const up = Math.sin((Math.PI * (Math.min(ms - 5100, 839) % 420)) / 420)
    lift = up * 4
    sy = 1 + (up > 0.35 ? 0.06 : -0.14 * (1 - up / 0.35))
    pose.eyes = 'happy'
  } else {
    pose.eyes = solo ? 'closed' : beat % 8 < 5 ? 'happy' : 'open'
    sy = 1 + 0.03 * Math.abs(Math.sin(((ms / 190) * Math.PI) / 2)) * (beat % 2 ? -1 : 1)
    pose.legs = beat % 2 ? (s.side > 0 ? [0, 0, 0, 1] : [1, 0, 0, 0]) : [0, 0, 0, 0]
  }
  const slope = solo ? 0.85 : last ? 0.6 : 0.3
  hold(s, pose, solo || last ? UP : { dy: -1 })
  other(s, pose, last ? UP : { dy: 1 })
  const at = (x, y, w, h, color) => put(s, x, y - lift, w, h, color)
  const red = '#C2303A'
  const dark = '#8E2026'
  at(-4.4, -5.3, 2.9, 4.2, red)
  at(-4.4, -1.6, 2.9, 0.5, dark)
  at(-1.5, -4.7, 1.1, 2.9, red)
  at(-1.5, -2.3, 1.1, 0.5, dark)
  at(-0.4, -5.1, 1.9, 3.5, red)
  at(-0.4, -2.1, 1.9, 0.5, dark)
  at(-3, -3.9, 3.2, 1.3, '#F4EFE6')
  for (let i = 0; i < 12; i++) at(1.4 + i * 0.6, -4.1 - i * 0.6 * slope, 0.8, 0.9, '#6B4226')
  at(8.5, -4.4 - 7.2 * slope, 1.6, 1.5, '#2B2B33')
  const fret = solo ? 2 + ((beat * 7) % 6) : 5 + (Math.floor(beat / 4) % 3) * 2
  at(1.2 + fret * 0.6, -4.4 - fret * 0.6 * slope, 1.5, 1.6, NEAR)
  if (!last) at(-2.4 + strum * 0.3, -4 + strum * 0.8, 1.6, 1.6, NEAR)
  if (!last && s.act.note !== beat && beat % (solo ? 2 : 3) === 0) {
    s.act.note = beat
    emit(s, 'note', { x: s.cx + s.side * rand(6, 11), y: 10 + 6 * slope, vx: s.side * rand(1, 4), vy: 6, life: 1500, color: pick(CONFETTI) })
  }
  if (once(s, 'a', 5160)) for (const i of [-1, 0, 1]) emit(s, 'note', { x: s.cx + i * 7, y: 13, vx: i * 4, vy: 8, life: 1500, color: pick(CONFETTI) })
  return { lift, sx: 2 - sy, sy }
}

/** Off with a push, a jump, round he goes, a flip of the board on his way back. */
function skate(s, pose, ms, world) {
  if (once(s, 'a', 0)) s.act.roll = s.cx > world.width / 2 ? -1 : 1
  const roll = s.act.roll
  const dir = ms < 2700 ? roll : -roll
  const pace = ms < 300 ? 0 : ms < 2300 ? 1 : ms < 3000 ? (2700 - ms) / 400 : ms < 4900 ? -1 : Math.min(0, (ms - 5300) / 400)
  // Where there is little room he rolls less far.
  s.cx += roll * pace * 0.028 * Math.min(1, (world.width - 22) / 64) * s.ms
  const ollie = (ms - 1200) / 620
  const flip = (ms - 3600) / 700
  const isFlip = flip > 0 && flip < 1
  const k = ollie > 0 && ollie < 1 ? ollie : isFlip ? flip : 0
  const high = 4 * (isFlip ? 9 : 6.5) * k * (1 - k)
  const board = high * (isFlip ? 0.72 : 0.9)
  let sy = 1
  pose.look = { x: dir, y: 0 }
  const sway = Math.sin(ms / 260)
  if (ms < 1100 && ms > 250 && !odd(ms - 250, 210)) {
    pose.kick = -dir
    pose.legs = dir > 0 ? [2, 0, 0, 0] : [0, 0, 0, 2]
  }
  if (k > 0) {
    pose.left = pose.right = UP
    pose.eyes = k < 0.5 ? 'wide' : 'happy'
    pose.legs = [1, 1, 1, 1]
  } else {
    pose.left = sway > 0.3 ? UP : { dy: sway < -0.3 ? 1 : 0 }
    pose.right = sway < -0.3 ? UP : { dy: sway > 0.3 ? 1 : 0 }
    if (Math.min(...[1120, 1900, 3520, 4380].map(at => Math.abs(ms - at))) < 90) sy = 0.86
    if (ms > 4400) pose.eyes = 'happy'
  }
  const turn = isFlip ? Math.sin(flip * 2 * Math.PI) : 0
  const tip = ollie > 0 && ollie < 1 ? Math.sin(ollie * 2 * Math.PI) * 1.6 * roll : 0
  const thick = Math.max(0.8, 2.4 * Math.abs(turn))
  const y = -1.5 - board - thick / 2
  for (let i = -6; i <= 6; i++) {
    s.things.push([i - 0.5, y - (i / 6) * tip - (Math.abs(i) === 6 ? 0.5 : 0), 1, thick, turn > 0.25 ? '#F2C14E' : '#2E8C8C'])
  }
  if (Math.abs(turn) < 0.3) {
    for (const i of [-4, 4]) {
      s.things.push([i - 0.8, -1.2 - board - (i / 6) * tip, 1.6, 1.2, '#F4EFE6'])
      s.things.push([i - 0.3, -0.9 - board - (i / 6) * tip, 0.6, 0.6, odd(ms, 90) ? '#5F6B7A' : '#8C939D'])
    }
  }
  return { lift: 1.9 + high, sx: 1 + (1 - sy) / 2, sy }
}

/** Three bites, and the cheese pulls its threads. */
function pizza(s, pose, ms) {
  const n = Math.floor(ms / 1500)
  const c = ms % 1500
  if (n >= 3) {
    pose.eyes = 'happy'
    pose.left = pose.right = { dy: 1 }
    if (once(s, 'a', 4650)) emit(s, 'heart', { x: s.cx - 1.5, y: 11, vy: 7, color: '#E55381' })
    return { sy: 1 + 0.03 * Math.sin(ms / 110) }
  }
  const k = c < 480 ? 0 : c < 720 ? (c - 480) / 240 : c < 980 ? 1 : c < 1220 ? (1220 - c) / 240 : 0
  const gone = (n + (c > 840 ? 1 : 0)) * 2
  hold(s, pose, { up: k < 0.5 })
  pose.look = { x: s.side * (1 - k), y: k > 0.5 ? 1 : 0 }
  if (k > 0.5) pose.mouth = c < 840 ? 2 : 0
  else if (c >= 1220 || (c < 400 && n > 0)) {
    pose.mouth = odd(ms, 130) ? 0.5 : 1.2
    pose.eyes = 'happy'
  }
  const x = 5.6 - 5 * k - 0.9 * (c > 840 ? 2 * n + 2 * (1 - k) : 2 * n)
  const y = -8.4 + 3.9 * k
  for (let i = gone; i < 6; i++) {
    const h = 1 + i * 0.62
    put(s, x + i * 0.9, y - h / 2, 0.9, h, i === 5 ? '#C98A4B' : '#F2C14E')
    if (i === 5) put(s, x + i * 0.9 + 0.5, y - h / 2, 0.4, h, '#A86B33')
  }
  if (gone <= 2) put(s, x + 2.4, y - 0.6, 1, 1, '#C2303A')
  if (gone < 4) {
    put(s, x + 3.7, y - 1.3, 0.9, 0.9, '#C2303A')
    put(s, x + 3.5, y + 0.4, 0.9, 0.9, '#C2303A')
  }
  if (gone === 2 && c > 980 && c < 1160) {
    for (let i = 0; i < 5; i++) put(s, 0.6 + ((x + 0.6) * i) / 5, -4.6 + ((y + 4.6) * i) / 5 + (i === 2 ? 0.5 : 0.2), Math.max(0.4, (x + 1.2) / 5), 0.35, '#F7E3A1')
  }
  return {}
}

const BALLS = ['#D9534F', '#F2C14E', '#3C78D8']
/** Three balls go round, until one comes down on his head. */
function juggle(s, pose, ms) {
  const END = 4900
  const t = Math.min(ms, END) / 900
  const top = 9 + tall(s.worn)
  const after = Math.max(0, ms - END) / 1000
  let sx = 1
  let sy = 1
  pose.look = { x: Math.sin(t * Math.PI * 1.5) * 0.7, y: -1 }
  pose.left = { up: true, dy: after === 0 && (t * 1.5) % 1 < 0.45 ? -1 : 0 }
  pose.right = { up: true, dy: after === 0 && (t * 1.5 + 0.5) % 1 < 0.45 ? -1 : 0 }
  BALLS.forEach((color, i) => {
    const u = t + (i * 2) / 3
    const k = u - Math.floor(u)
    let x = (Math.floor(u) % 2 ? 1 : -1) * 5.2 * (1 - 2 * k)
    let y = 10.6 + 36 * k * (1 - k)
    if (after > 0 && i > 0) {
      // These two he still catches.
      x += ((i === 1 ? 5.2 : -5.2) - x) * Math.min(1, after / 0.35)
      y = Math.max(10.6, y - 45 * after * after)
    } else if (after > 0) {
      const down = Math.sqrt((y - top - 1) / 45)
      if (after < down) y -= 45 * after * after
      else {
        const since = after - down
        x += s.side * since * 15
        y = Math.max(1, top + 1 + 15 * since - 45 * since * since)
        pose.eyes = since < 0.3 ? 'closed' : 'happy'
        pose.look = { x: since < 0.3 ? 0 : s.side, y: 0 }
        if (since < 0.3) [sx, sy] = [1.05, 0.9 + since / 3]
      }
    }
    disc(s, x, -y, 1, color)
  })
  return { sx, sy }
}

/** Two taps with the wand, and out of the hat looks a rabbit. */
function magic(s, pose, ms) {
  if (s.worn.includes('tophat')) pose.without = 'hats' // it is his own
  const shown = ms > 2300 && ms < 5300
  const r = ms < 2300 ? 0 : ms < 5300 ? Math.min(1, (ms - 2300) / 380) : Math.max(0, 1 - (ms - 5300) / 380)
  const ear = shown && Math.floor(ms / 420) % 4 === 1 ? 0.5 : 0
  const top = -11.8 + 7.2 * (1 - r) - (r === 1 ? Math.abs(Math.sin(ms / 300)) * 0.5 : 0)
  const rabbit = (x, y, w, h, color) => {
    const low = Math.min(y + h, -8)
    if (low > y) put(s, x, y, w, low - y, color)
  }
  rabbit(9.2, top - 3.4 + ear, 1.3, 3.6, '#F4F1EC')
  rabbit(11.6, top - 3.4, 1.3, 3.6, '#F4F1EC')
  rabbit(9.6, top - 2.7 + ear, 0.5, 2.3, '#F2A7B5')
  rabbit(12, top - 2.7, 0.5, 2.3, '#F2A7B5')
  rabbit(8.8, top, 4.5, 4, '#F4F1EC')
  rabbit(9.7, top + 1.1, 0.7, 0.9, '#2B2B33')
  rabbit(11.7, top + 1.1, 0.7, 0.9, '#2B2B33')
  rabbit(10.8, top + 2.1, 0.6, 0.5, '#E55381')
  put(s, 8.3, -7.5, 5.4, 4.5, '#2B2B33')
  put(s, 8.3, -6.7, 5.4, 1, '#D9534F')
  put(s, 6.8, -8.2, 8.4, 0.9, '#2B2B33')
  put(s, 8.3, -8.2, 5.4, 0.35, '#50505C')
  put(s, 6.8, -3, 8.4, 0.9, '#8A5A3C')
  put(s, 7.6, -2.1, 0.9, 2.1, '#6B4226')
  put(s, 13.5, -2.1, 0.9, 2.1, '#6B4226')
  pose.look = { x: s.side, y: -0.4 }
  if (ms < 2450) {
    const tap = (ms > 900 && ms < 1150) || (ms > 1500 && ms < 1750)
    const lean = ms > 1950 && ms < 2300 ? 0.95 : tap ? 0.05 : 0.5
    hold(s, pose, { up: true, dy: tap ? 0 : -1 })
    for (let i = 0; i < 7; i++) put(s, 5.3 + i * 0.6, -9.6 - i * 0.6 * lean + (tap ? 0.6 : 0), 0.8, 0.7, i > 4 ? '#FFFFFF' : '#2B2B33')
  } else {
    pose.left = pose.right = { up: true, dy: ms < 3600 && !odd(ms, 170) ? -1 : 0 }
    pose.eyes = 'happy'
  }
  if (once(s, 'a', 950) || once(s, 'b', 1550)) {
    for (let i = 0; i < 5; i++) emit(s, 'bit', { x: s.cx + s.side * 10.5 + rand(-3, 3), y: 9.5, vx: rand(-4, 4), vy: rand(5, 10), g: 8, life: 700, w: 0.6, color: pick(CONFETTI) })
  }
  if (once(s, 'c', 2280)) {
    for (let i = 0; i < 6; i++) emit(s, 'steam', { x: s.cx + s.side * 11 + rand(-3, 3), y: rand(8, 11), vx: rand(-4, 4), vy: rand(2, 6), life: 800, w: rand(1, 2.5), color: '#D9D3EA' })
  }
  return {}
}

/** He chews, he blows, it grows and grows, and then he has it all over his face. */
function gum(s, pose, ms) {
  const pink = '#F08FBA'
  const light = '#F9C4DC'
  const chew = odd(ms, 150) ? 0.6 : 1.3
  if (ms < 900) {
    pose.mouth = chew
    return {}
  }
  if (ms < 3400) {
    const k = (ms - 900) / 2500
    const r = Math.round(2 * (0.5 + 3.1 * Math.min(1, k * 1.15))) / 2 + (ms < 2700 ? 0.25 * Math.sin(ms / 130) : odd(ms, 50) ? 0.25 : 0)
    pose.eyes = ms < 2400 ? 'half' : 'wide'
    pose.look = { x: 0, y: 1 }
    if (ms > 2500) pose.left = pose.right = UP
    const y = -4.9 + r * 0.25
    disc(s, 0, y, r, pink)
    if (r > 1.2) {
      s.things.push([-r * 0.55, y - r * 0.6, r * 0.35, r * 0.35, light])
      s.things.push([-r * 0.62, y - r * 0.2, r * 0.2, r * 0.25, light])
    }
    return {}
  }
  if (once(s, 'a', 3400)) {
    for (let i = 0; i < 12; i++) emit(s, 'bit', { x: s.cx + rand(-2, 2), y: rand(4, 7), vx: rand(-16, 16), vy: rand(2, 16), g: 30, life: 700, w: rand(0.6, 1.3), color: i % 3 ? pink : light })
  }
  if (ms < 4300) {
    const lift = ms < 3600 ? Math.sin((Math.PI * (ms - 3400)) / 200) * 1.5 : 0
    const drip = Math.max(0, (ms - 3700) / 600)
    pose.eyes = 'closed'
    pose.left = pose.right = ms < 3700 ? UP : { dy: 1 }
    for (const [x, y, w, h, color] of [
      [-2, -6, 4, 2.2, pink], [-2.9, -5.2, 1, 1.4, pink], [1.9, -5.7, 1.2, 1.5, pink],
      [-1.3, -4, 0.8, 0.5 + drip, pink], [0.7, -4, 0.9, 0.4 + drip * 1.5, pink], [-1.4, -5.6, 1, 0.6, light],
    ]) s.things.push([x, y - lift, w, h, color])
    return { lift }
  }
  // All gone, and on he chews.
  pose.eyes = 'happy'
  pose.mouth = chew
  return {}
}

/** Two tanks on his back: they cough, and up he goes. */
function jetpack(s, pose, ms, world) {
  let k = ms < 900 ? 0 : ms < 2000 ? (ms - 900) / 1100 : ms < 4900 ? 1 : ms < 6100 ? 1 - (ms - 4900) / 1200 : 0
  k = k * k * (3 - 2 * k)
  const on = ms > 350 && ms < 6150
  const air = k > 0.02
  const high = Math.max(3, Math.min(15, world.height - 11 - tall(s.worn)))
  const lift = k * high + (air ? Math.sin(ms / 240) * 0.8 * k : 0)
  const shake = on && !air ? (odd(ms, 50) ? -0.3 : 0.3) : 0
  pose.eyes = !on ? 'open' : ms < 1800 ? 'wide' : ms < 4900 ? 'happy' : 'open'
  const paddle = odd(ms, 260) ? 1 : 0
  pose.left = !air ? { dy: 1 } : ms < 1800 ? UP : { dy: paddle }
  pose.right = !air ? { dy: 1 } : { up: true, dy: ms < 1800 ? 0 : 1 - paddle }
  if (air) pose.legs = odd(ms, 200) ? [0, 1, 0, 1] : [1, 0, 1, 0]
  pose.look = { x: Math.sin(ms / 700), y: ms < 2000 ? -1 : 1 }
  if (air) s.cx += Math.cos(ms / 650) * 0.006 * s.ms
  for (const i of [-1, 1]) {
    const x = i * 5.1 + shake
    const y = -lift
    const back = (...px) => s.behind.push(px)
    back(x - 1.5, y - 8.6, 3, 6.4, '#9AA3AD')
    back(x - 1.5, y - 8.6, 0.8, 6.4, '#C7CDD5')
    back(x - 1, y - 9.6, 2, 1, '#D9534F')
    back(x - 1, y - 2.2, 2, 0.8, '#5F6B7A')
    if (!on) continue
    const fire = Math.min((air ? 3.2 : 1.4) + (Math.floor(ms / 60 + i) % 3) * 0.6, lift + 1.4)
    back(x - 0.9, y - 1.4, 1.8, fire, '#EF4444')
    back(x - 0.6, y - 1.4, 1.2, fire * 0.7, '#F59E0B')
    back(x - 0.3, y - 1.4, 0.6, fire * 0.45, '#FDE047')
  }
  if (on && s.t >= (s.act.puff ?? 0)) {
    s.act.puff = s.t + 130
    const to = pick([-1, 1])
    emit(s, 'steam', { x: s.cx + to * 5.1, y: Math.max(0.6, lift - 2), vx: to * rand(1, 7), vy: rand(-1, 2), life: 900, w: rand(1, 2.2), color: '#B9BFC8' })
  }
  return ms > 6150 && ms < 6400 ? { lift, sx: 1.1, sy: 0.8 + (ms - 6150) / 1250 } : { lift }
}

const SKY = '#BFE3F5'
/** On a canvas of 9 by 7: what he paints, stroke by stroke. */
const STROKES = [
  [0, 0, 9, 1.5, SKY], [0, 1.5, 9, 1.5, SKY], [0, 3, 9, 1.5, SKY], [0, 4.5, 9, 1, SKY], [0, 5.5, 9, 1.5, '#9BC53D'],
  [6.9, 0.6, 1.4, 1.4, '#F2C14E'], [2.5, 2, 4, 1.6, BODY], [2.5, 3.6, 4, 1.4, BODY], [1.5, 3, 6, 1, BODY],
  [2.5, 5, 0.6, 1, BODY], [3.5, 5, 0.6, 1, BODY], [4.9, 5, 0.6, 1, BODY], [5.9, 5, 0.6, 1, BODY],
  [3.1, 2.6, 0.5, 0.6, EYE], [5.4, 2.6, 0.5, 0.6, EYE],
]
/** At his easel, with a beret: it becomes a picture of himself. */
function paint(s, pose, ms) {
  const wood = '#8A5A3C'
  put(s, 8.6, -4.6, 1, 4.6, wood)
  put(s, 17.4, -4.6, 1, 4.6, wood)
  put(s, 13, -14.4, 1, 1, wood)
  put(s, 8, -5.6, 11, 1, '#A9713F')
  put(s, 8.6, -13.4, 9.8, 7.8, '#D8D2C6')
  put(s, 9, -13, 9, 7, '#FFFFFF')
  const at = (ms - 400) / 360
  let [tx, ty, wet] = [3, 3, '#F4EFE6']
  STROKES.forEach(([x, y, w, h, color], i) => {
    if (i >= at) return
    const k = Math.min(1, at - i)
    put(s, 9 + x, -13 + y, w * k, h, color)
    if (k < 1) [tx, ty, wet] = [x + w * k, y + h / 2, color]
  })
  if (!isHatted(s.worn)) {
    s.things.push([-4.4, -9, 8, 1.2, '#B23B42'], [-3.6, -9.9, 6.4, 1, '#B23B42'], [-0.7, -10.6, 0.7, 0.8, '#8E2F35'])
  }
  if (at < STROKES.length) {
    pose.look = { x: s.side, y: -0.5 + ty / 7 }
    const hy = ty < 3 ? -8.6 : -6.4
    hold(s, pose, ty < 3 ? UP : { dy: -1 })
    for (let i = 0; i <= 8; i++) {
      const k = i / 8
      put(s, 5.1 + (3.6 + tx) * k, hy - 0.3 + (ty - 13 - hy) * k, 0.8, 0.7, i === 8 ? wet : i === 7 ? '#C5CAD1' : '#6B4226')
    }
    put(s, -8.6, -5.6, 3.2, 2.2, '#C98A4B')
    put(s, -8.2, -5.2, 0.7, 0.7, '#C2303A')
    put(s, -7.1, -5.3, 0.7, 0.7, '#3C78D8')
    put(s, -7.8, -4.3, 0.7, 0.7, '#F2C14E')
    return {}
  }
  pose.left = pose.right = { up: true, dy: odd(ms, 170) ? 0 : -1 }
  pose.eyes = 'happy'
  if (once(s, 'a', 500 + 360 * STROKES.length)) emit(s, 'heart', { x: s.cx - s.side * 5, y: 12, vy: 7, life: 1400, color: '#E55381' })
  return {}
}

export const HOBBIES = { guitar, skate, pizza, juggle, magic, gum, jetpack, paint }
