// What he can put on, in his own pixels. The one on the desktop wears the same (Clothes.cs).

const BL = 11 // his left edge
const EYE = '#17130F'

const INKS = {
  K: '#2B2B33', R: '#D9534F', B: '#3C78D8', D: '#2C5AA8', W: '#F4EFE6', Y: '#F2C14E', G: '#C99A2E', T: '#A9713F', N: '#6B4226',
  P: '#6A4BC0', V: '#4B3391', M: '#E55381', C: '#2E8C8C', E: '#E9E4DA', S: '#9AA3AD', L: '#C7CDD5', A: '#C0392B',
  O: '#FF9EC4', Q: '#F2A04E', b: '#5A8DEE', c: '#7FD6E8', d: '#44843A', g: '#69B45C', q: '#E07E2C', r: '#F0564A', t: '#DBB48C', v: '#9B7BE0', y: '#FFE8A8',
}

/** From his left edge; how far it reaches down beside his head; its rows. */
const HATS = {
  tophat: [-1, 0, '..KKKKKK..', '..KKKKKK..', '..KKKKKK..', '..RRRRRR..', 'KKKKKKKKKK'],
  cap: [0, 0, '..BBBBB....', '.BBBWBBB...', 'BBBBBBBDDDD'],
  crown: [0, 0, 'Y..YY..Y', 'YY.YY.YY', 'YYYYYYYY', 'GRGBBGRG'],
  cowboy: [-3, 0, '....TT..TT....', '....TTTTTT....', '....TTTTTT....', 'T...NNNNNN...T', 'TTTTTTTTTTTTTT'],
  wizard: [-1, 0, '......PP..', '.....PP...', '....PPPP..', '....PYPP..', '...PPPPPP.', '..PPPPYPP.', 'VVVVVVVVVV'],
  partyhat: [1, 0, '..WW..', '..MM..', '..YY..', '.MMMM.', '.YYYY.', 'MMMMMM'],
  beanie: [0, 0, '...EE...', '.CCCCCC.', 'CCCCCCCC', 'EEEEEEEE'],
  santa: [0, 2, '...AAAA....', '..AAAAAAA..', '.AAAAAAAAA.', 'WWWWWWWW.A.', '.........WW', '.........WW'],
  pirate: [-2, 0, '....KKKK....', '..KKKWWKKK..', '.KKKKWWKKKK.', 'KYYYYYYYYYYK'],
  viking: [-2, 0, 'E..........E', 'EE........EE', '.EE.SSSS.EE.', '..ESSLLSSE..', '..GGGGGGGG..'],
  phones: [-2, 3, '..KKKKKKKK..', '.KK......KK.', 'MM........MM', 'MM........MM'],
  halo: [0, 0, '.YYYYYY.', 'Y......Y', '.GGGGGG.', '........'],
  helmet: [-1, 0, '....GG....', '.YYYGGYYY.', '.YYYGGYYY.', 'YYYYYYYYYY'],
  catears: [0, 0, 'KK....KK', 'KOK..KOK', 'KKK..KKK'],
  bobble: [0, 0, '...WW...', '.MMMMMM.', 'MMMMMMMM', 'MOMOOMOM', 'WWWWWWWW'],
  chef: [-1, 0, '.WW.WW.WW.', 'WWWWWWWWWW', 'WWWWWWWWWW', '.WWWWWWWW.', '.LLLLLLLL.'],
  bunny: [0, 0, '.WW..WW.', '.WO..OW.', '.WO..OW.', '.WO..OW.', '.WW..WW.'],
  cone: [-1, 0, '....QQ....', '...QQQQ...', '...WWWW...', '..QQQQQQ..', '..WWWWWW..', 'QQQQQQQQQQ'],
  egg: [-1, 0, '....YY....', '...YYYy...', '.WWYYYYWW.', 'WWWWWWWWWW'],
  beret: [0, 0, '...K.....', '.rrrrrrr.', 'rrrrrrrrr', '.AAAAAA..'],
  flowers: [-1, 0, '.O..YY..v.', 'OYOYvvYvWv', 'gOggYYggvg'],
  cheese: [0, 0, '......YY', '....YYYY', '..YYyYYY', 'YYYYYYyY', 'YyYYYYYY'],
  bucket: [-1, 0, '..LLLLLL..', '.LLLLLLLL.', '.LSSSSSSL.', '.LLLLLLLL.', 'SLLLLLLLLS'],
  berry: [0, 0, '..gddg..', '.gggggg.', 'rryrryrr', 'rrrrrrrr', '.ryrrrr.', '..rrrr..'],
  fez: [0, 0, '..rrrrY.', '.rrrrrY.', '.rrrrrrY', '.rrrrrr.'],
  fishhat: [-1, 0, '...bbbb..b', '.bbbbbbbbb', 'bKbbcbbbb.', '.bbbbbb.bb', '...bb....b'],
  pumpkin: [-1, 0, '....gg....', '..QQQQQQ..', 'qqQKQQKQqq', 'qqQQQQQQqq', 'qqQKKKKQqq', '.qQQQQQQq.'],
  froghat: [-1, 0, '.WW....WW.', '.WK....KW.', 'gggggggggg', 'gddddddddg', 'gggggggggg'],
  cupcake: [0, 0, '...rr...', '..OOOO..', '.OOOOOO.', 'OOyOObOO', 'NTNTTNTN', '.TNTTNT.'],
  sombrero: [-3, 0, '.....tttt.....', '....tttttt....', '....rgYrgY....', 'tttttttttttttt', '.TTTTTTTTTTTT.'],
  cactus: [0, 0, '...MM...', '...gg...', 'g..gg..g', 'g..gg..g', 'gggggggg', '...gg...', '.TTTTTT.'],
  avocado: [1, 0, '..dd..', '.dggd.', 'dggggd', 'dgTTgd', 'dgTTgd', '.dddd.'],
  mushroom: [-1, 0, '...rrrr...', '.rrWWrrrr.', 'rrrWWrrWWr', 'rWrrrrrWWr', '..yyyyyy..'],
  radish: [0, 0, '.g....g.', 'ggg..ggg', '.gg..gg.', '...gg...', '.rrrrrr.', '..rrrr..'],
  feelers: [0, 0, 'gg....gg', 'gg....gg', '.g....g.', '.g....g.', '..g..g..'],
  sushi: [-1, 0, '.QQQQQQQQ.', 'QQyQQyQQyQ', 'WWWWWWWWWW', '.WWWKKWWW.'],
  captain: [-2, 0, '....KKKK....', '..KKKWWKKK..', '.KKKKWWKKKK.', 'KKKKKKKKKKKK', 'YYYYYYYYYYYY'],
  graduate: [-2, 0, '...KKKKKK...', 'KKKKKKKKKKKK', '.YKKKKKKKK..', '.Y.KKKKKK...'],
  propeller: [-1, 0, 'rrrr..bbbb', '....KK....', '...YYYY...', '..rYYbbr..', '.rrYYbbrr.', 'rrrYYbbrrr'],
  unicorn: [0, 0, '....y...', '...YY...', '...yY...', '..YYyY..', 'W.OvbO.W', 'WWOvbOWW'],
  sprout: [0, 0, '.gg...dd.', 'gggg.dddd', '.ggggddd.', '....gd...', '...gd....', '..TTTTT..'],
  duckhat: [-1, 0, '....YYY...', '...YYKYQQ.', '...YYYYQQ.', 'Y..YYYY...', 'YYYyyyYYY.', '.YYYYYYY..'],
  burger: [-1, 0, '..tttttt..', '.tytttytt.', 'tttytttytt', 'gggggggggg', 'NNNNNNNNNN', 'YYrrYYrrYY', '.tttttttt.'],
  donut: [-1, 0, '..OOOOOO..', '.ObOOYOOO.', 'OOOONNOgOO', 'OvOONNOOOO', 'tOOOOOObOt', '.tttttttt.'],
  jester: [-2, 0, 'YY........YY', 'PPP......rrr', '.PPPP..rrrr.', '..PPPPrrrr..', '..PPPPrrrr..', '..YYYYYYYY..'],
  bearears: [-1, 0, '.NN....NN.', 'NttN..NttN', 'NNNN..NNNN'],
  sharkfin: [0, 0, '...SS...', '..SSL...', '.SSSL...', '.SSSSL..', 'SSSSSSSS', 'W.WWWW.W'],
  antlers: [-2, 0, 'N..N....N..N', 'NN.N....N.NN', '.NNN....NNN.', '..NN....NN..', '...NN..NN...'],
  grassblock: [0, 0, 'gggggggg', 'gdggdggg', 'dNgdNdgN', 'NNTNNNNN', 'NTNNNTNN', 'NNNNTNNN'],
  pineapple: [0, 0, '..d..d..', 'd.dddd.d', '.dddddd.', '..QYYQ..', '.YQYYQY.', '.QYYQYY.', '.YYQYYQ.', '..YQYY..'],
  octopus: [-1, 0, '..vvvvvv..', '.vvvvvvvv.', '.vWKvvWKv.', 'vvvvvvvvvv', 'vPvPvvPvPv', 'v.v.vv.v.v'],
  ribbon: [0, 0, 'MM....MM', 'MMM..MMM', 'MMMAAMMM', 'MMM..MMM', 'MM....MM'],
  candle: [0, 0, '...Q....', '...QY...', '...yy...', '...WE...', '...WE...', '...WE...', '.GGGGGG.'],
}

const hatIn = worn => worn.find(id => HATS[id])

export const isHatted = worn => hatIn(worn) !== undefined

/** How far what is on his head rises above it. */
export const tall = worn => {
  const id = hatIn(worn)
  if (!id || id === 'phones') return 0
  const [, down, ...rows] = HATS[id]
  return rows.length - down
}

const FACE = ['shades', 'glasses', 'stache', 'eyepatch', 'monocle', 'clownnose', 'beard', 'hearts', 'threed']
const kind = id => (HATS[id] ? 'hats' : FACE.includes(id) ? 'face' : 'neck')

/** Without some of it: their names, or that of a whole kind: `hats`, `face`, `neck`. */
export const but = (worn, without) =>
  without === undefined ? worn : worn.filter(id => !without.split(' ').some(off => off === id || off === kind(id)))

/** Drawn twice: first what stays behind his hands, then what hangs down beside his head. */
export function head(fill, worn, top, isOver, left = BL) {
  const id = hatIn(worn)
  if (!id) return
  const [x, down, ...rows] = HATS[id]
  if (down > 0 !== isOver) return
  rows.forEach((row, j) => {
    for (let i = 0; i < row.length; i++) {
      if (row[i] !== '.') fill(left + x + i, top + down - rows.length + j, 1, 1, INKS[row[i]])
    }
  })
}

const DARK = '#1B1B22'
const FUR = '#3B2417'
const RED = '#C2303A'
const BLUE = '#3E7CB1'
const CREAM = '#F4EFE6'

/** On his nose and round his neck, `a` and `b` being where his eyes begin and `eye` their height. */
export function front(worn, a, b, eye, top, left = BL) {
  const list = []
  const mid = (a + b + 1) / 2
  const put = (...px) => list.push(px)
  for (const id of worn) {
    if (id === 'shades') {
      put(a - 0.9, eye - 0.35, b - a + 2.8, 0.6, DARK)
      for (const x of [a, b]) {
        put(x - 0.9, eye - 0.35, 2.8, 1.9, DARK)
        put(x - 0.5, eye + 0.1, 0.7, 0.5, '#5A6270')
      }
    } else if (id === 'glasses') {
      put(a + 1.8, eye + 0.2, b - a - 2.6, 0.4, EYE)
      for (const x of [a, b]) {
        put(x - 0.9, eye - 0.8, 2.8, 0.4, EYE)
        put(x - 0.9, eye + 1.4, 2.8, 0.4, EYE)
        put(x - 0.9, eye - 0.8, 0.4, 2.6, EYE)
        put(x + 1.5, eye - 0.8, 0.4, 2.6, EYE)
      }
    } else if (id === 'stache') {
      put(mid - 2, top + 2.8, 4, 0.8, FUR)
      put(mid - 0.3, top + 2.6, 0.6, 0.4, FUR)
      put(mid - 2.8, top + 2.4, 0.9, 0.8, FUR)
      put(mid + 1.9, top + 2.4, 0.9, 0.8, FUR)
    } else if (id === 'bowtie') {
      put(mid - 2.3, top + 3.9, 1.5, 1.9, RED)
      put(mid + 0.8, top + 3.9, 1.5, 1.9, RED)
      put(mid - 1.1, top + 4.3, 2.2, 1.1, RED)
      put(mid - 0.5, top + 4.2, 1, 1.3, '#8E2026')
    } else if (id === 'scarf') {
      put(left - 0.3, top + 3.9, 8.6, 1.3, BLUE)
      put(left + 5.2, top + 5, 1.9, 2.3, BLUE)
      put(left + 5.2, top + 6.3, 1.9, 0.5, CREAM)
      put(left + 1.2, top + 3.9, 0.7, 1.3, CREAM)
      put(left + 3.6, top + 3.9, 0.7, 1.3, CREAM)
    } else if (id === 'eyepatch') {
      put(mid - 4, eye - 1.1, 8, 0.5, '#1B1B22')
      put(a - 0.8, eye - 0.6, 2.6, 1.9, '#1B1B22')
      put(a - 0.3, eye + 1.3, 1.6, 0.4, '#1B1B22')
    } else if (id === 'monocle') {
      put(b - 0.9, eye - 0.8, 2.8, 0.4, '#C99A2E')
      put(b - 0.9, eye + 1.4, 2.8, 0.4, '#C99A2E')
      put(b - 0.9, eye - 0.8, 0.4, 2.6, '#C99A2E')
      put(b + 1.5, eye - 0.8, 0.4, 2.6, '#C99A2E')
      put(b + 1.6, eye + 1.8, 0.3, 2.4, '#C99A2E')
    } else if (id === 'clownnose') {
      put(mid - 0.7, top + 1.9, 1.4, 2, '#E23B3B')
      put(mid - 1, top + 2.2, 2, 1.4, '#E23B3B')
      put(mid - 0.5, top + 2.2, 0.6, 0.5, '#FFA3A3')
    } else if (id === 'beard') {
      put(mid - 3.6, top + 2.9, 7.2, 1.3, '#7A4A2B')
      put(mid - 3, top + 4.2, 6, 0.9, '#7A4A2B')
      put(mid - 2, top + 5.1, 4, 0.9, '#7A4A2B')
      put(mid - 0.9, top + 3.4, 1.8, 0.45, '#2B1A10')
    } else if (id === 'hearts') {
      put(mid - 1, eye - 0.1, 2, 0.5, '#E55381')
      put(a - 1.1, eye - 0.5, 1.3, 1.1, '#E55381')
      put(a + 0.8, eye - 0.5, 1.3, 1.1, '#E55381')
      put(a - 1.1, eye + 0.1, 3.2, 0.8, '#E55381')
      put(a - 0.5, eye + 0.9, 2, 0.6, '#E55381')
      put(a + 0.1, eye + 1.5, 0.8, 0.4, '#E55381')
      put(a - 0.7, eye - 0.2, 0.6, 0.5, '#FFC2D6')
      put(b - 1.1, eye - 0.5, 1.3, 1.1, '#E55381')
      put(b + 0.8, eye - 0.5, 1.3, 1.1, '#E55381')
      put(b - 1.1, eye + 0.1, 3.2, 0.8, '#E55381')
      put(b - 0.5, eye + 0.9, 2, 0.6, '#E55381')
      put(b + 0.1, eye + 1.5, 0.8, 0.4, '#E55381')
      put(b - 0.7, eye - 0.2, 0.6, 0.5, '#FFC2D6')
    } else if (id === 'threed') {
      put(a - 1.1, eye - 0.6, b - a + 3.2, 0.7, '#F4EFE6')
      put(a - 1.1, eye - 0.6, 3.2, 2.3, '#F4EFE6')
      put(b - 1.1, eye - 0.6, 3.2, 2.3, '#F4EFE6')
      put(a - 0.6, eye - 0.1, 2.2, 1.3, '#E23B3B')
      put(b - 0.6, eye - 0.1, 2.2, 1.3, '#39C6E0')
    } else if (id === 'necktie') {
      put(mid - 0.9, top + 3.8, 1.8, 0.9, '#2C5AA8')
      put(mid - 0.6, top + 4.7, 1.2, 0.5, '#3C78D8')
      put(mid - 0.9, top + 5.2, 1.8, 1.5, '#3C78D8')
      put(mid - 0.5, top + 6.7, 1, 0.6, '#3C78D8')
      put(mid - 0.9, top + 5.6, 1.8, 0.4, '#F4EFE6')
    } else if (id === 'medal') {
      put(mid - 2.4, top + 3.6, 1, 0.9, '#D9534F')
      put(mid - 1.7, top + 4.2, 1, 0.9, '#D9534F')
      put(mid + 1.4, top + 3.6, 1, 0.9, '#3C78D8')
      put(mid + 0.7, top + 4.2, 1, 0.9, '#3C78D8')
      put(mid - 1.1, top + 4.8, 2.2, 2.3, '#F2C14E')
      put(mid - 1.4, top + 5.2, 2.8, 1.5, '#F2C14E')
      put(mid - 0.5, top + 5.4, 1, 1.1, '#C99A2E')
    } else if (id === 'bell') {
      put(left - 0.2, top + 3.9, 8.4, 0.9, '#C2303A')
      put(mid - 0.8, top + 4.4, 1.6, 0.6, '#F2C14E')
      put(mid - 1.1, top + 4.9, 2.2, 1.5, '#F2C14E')
      put(mid - 0.3, top + 5.8, 0.6, 0.6, '#6B4226')
    } else if (id === 'lei') {
      put(left - 0.1, top + 3.8, 1.4, 1.4, '#FF9EC4')
      put(left + 0.4, top + 4.2, 0.5, 0.5, '#F4EFE6')
      put(left + 1.4 - 0.1, top + 4.3, 1.4, 1.4, '#F2C14E')
      put(left + 1.8, top + 4.7, 0.5, 0.5, '#F4EFE6')
      put(left + 2.8 - 0.1, top + 4.7, 1.4, 1.4, '#9B7BE0')
      put(left + 3.2, top + 5.1, 0.5, 0.5, '#F4EFE6')
      put(left + 4.2 - 0.1, top + 4.7, 1.4, 1.4, '#FF9EC4')
      put(left + 4.6, top + 5.1, 0.5, 0.5, '#F4EFE6')
      put(left + 5.6 - 0.1, top + 4.3, 1.4, 1.4, '#F2C14E')
      put(left + 6, top + 4.7, 0.5, 0.5, '#F4EFE6')
      put(left + 7 - 0.1, top + 3.8, 1.4, 1.4, '#9B7BE0')
      put(left + 7.4, top + 4.2, 0.5, 0.5, '#F4EFE6')
    } else if (id === 'bandana') {
      put(left - 0.2, top + 3.7, 8.4, 1, '#D9434B')
      put(mid - 2.7, top + 4.7, 5.4, 0.8, '#D9434B')
      put(mid - 1.8, top + 5.5, 3.6, 0.8, '#D9434B')
      put(mid - 0.8, top + 6.3, 1.6, 0.7, '#D9434B')
      put(mid - 1.5, top + 4.5, 0.6, 0.5, '#F4EFE6')
      put(mid + 0.9, top + 4.5, 0.6, 0.5, '#F4EFE6')
      put(mid - 0.3, top + 5.5, 0.6, 0.5, '#F4EFE6')
    }
  }
  return list
}

/** What the later things are in whole pixels: their row from the top, how wide, and the colour. */
const FLATS = {
  eyepatch: [1, 8, '#1B1B22'],
  clownnose: [2, 2, '#E23B3B'],
  beard: [3, 6, '#7A4A2B'],
  hearts: [1, 8, '#E55381'],
  threed: [1, 8, '#F4EFE6'],
  necktie: [4, 2, '#3C78D8'],
  medal: [4, 2, '#F2C14E'],
  bell: [4, 8, '#C2303A'],
  lei: [4, 8, '#FF9EC4'],
  bandana: [4, 8, '#D9434B'],
}

/** The same in whole pixels, for when he turns head over heels. */
export function turning(fill, worn, top) {
  for (const id of worn) {
    if (id === 'shades') fill(BL, top + 1, 8, 1, DARK)
    else if (id === 'stache') fill(BL + 2, top + 3, 4, 1, FUR)
    else if (id === 'bowtie') fill(BL + 2, top + 4, 4, 1, RED)
    else if (id === 'scarf') {
      fill(BL, top + 4, 8, 1, BLUE)
      fill(BL + 5, top + 5, 2, 2, BLUE)
    } else if (FLATS[id]) fill(BL + (8 - FLATS[id][1]) / 2, top + FLATS[id][0], FLATS[id][1], 1, FLATS[id][2])
  }
}

/** And for when he spins on his head: what goes round him from `x` on, and what is on his face,
 * which begins at `at` and is as wide as `c` says; below 0.3 one sees his back. */
export function spinning(fill, worn, top, x, wide, at, c) {
  const face = Math.round(8 * Math.abs(c))
  const part = Math.max(1, Math.round(4 * Math.abs(c)))
  const mid = at + Math.floor((face - part) / 2)
  for (const id of worn) {
    if (id === 'scarf') fill(x, top + 4, wide, 1, BLUE)
    else if (FLATS[id]?.[0] === 4 && FLATS[id][1] === 8) fill(x, top + 4, wide, 1, FLATS[id][2])
    else if (c < 0.3) continue
    else if (id === 'shades') fill(at, top + 1, face, 1, DARK)
    else if (id === 'stache') fill(mid, top + 3, part, 1, FUR)
    else if (id === 'bowtie') fill(mid, top + 4, part, 1, RED)
    else if (FLATS[id]) fill(FLATS[id][1] === 8 ? at : mid, top + FLATS[id][0], FLATS[id][1] === 8 ? face : part, 1, FLATS[id][2])
  }
}
