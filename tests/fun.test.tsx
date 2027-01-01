import { expect, mock, test } from 'claude-code/testing'

import { asking } from '../hooks/ask'
import { HOBBIES, LENGTHS } from '../hooks/hobby.js'
import { COLORS, DESK, EMOTES, LANGUAGES, PLACES, WEAR, dressed, emoteOf } from '../hooks/texts'
import { head, tall } from '../hooks/wear.js'

const beside = (columns: number, rows: number) =>
  ({
    plugin: 'clawd', surface: 'desktop', component: 'BesidePrompt', requestId: 'beside',
    props: { maxColumns: 10, floatRows: rows, floatColumns: columns, isWorking: false, view: {} },
  }) as const
type Ui = { drawn: (s: { in: string }) => Promise<unknown>; advance: (ms: number) => Promise<void> }
const drawn = async (ui: Ui) => JSON.stringify(await ui.drawn({ in: 'clawd' }))

const disk = (on: never) => {
  const files = new Map<string, string>()
  const at = on as unknown as (event: string, hook: (_: unknown, e: { path: string; text?: string }) => unknown) => void
  at('fs.exists', (_, e) => ({ value: files.has(e.path.replaceAll('\\', '/')) }))
  at('fs.read', (_, e) => ({ value: files.get(e.path.replaceAll('\\', '/')) ?? '' }))
  at('fs.write', (_, e) => {
    files.set(e.path.replaceAll('\\', '/'), e.text ?? '')
    return { value: undefined }
  })
  return files
}

test('each piece of clothing has a word in every language, and no word means two things', () => {
  for (const [id, words] of Object.entries(WEAR)) {
    expect(words.split(' ').length).toBe(LANGUAGES.length)
    for (const word of words.split(' ')) {
      expect(`${word} ${emoteOf(WEAR, word)}`).toBe(`${word} ${id}`)
      for (const list of [EMOTES, DESK, PLACES, COLORS]) expect(`${word} ${emoteOf(list, word)}`).toBe(`${word} undefined`)
    }
  }
})

test('he wears one thing of each kind, and the second time it comes off', () => {
  expect(dressed([], 'crown')).toEqual(['crown'])
  expect(dressed(['crown', 'shades'], 'cap')).toEqual(['shades', 'cap'])
  expect(dressed(['crown', 'shades', 'scarf'], 'shades')).toEqual(['crown', 'scarf'])
  expect(dressed(['crown', 'scarf'], 'bowtie')).toEqual(['crown', 'bowtie'])
  expect(dressed(['crown', 'scarf'], 'undress')).toEqual([])
})

test('every new emote runs to its end, in a wide place and in the smallest', async ($) => {
  expect(Object.keys(HOBBIES).sort()).toEqual(Object.keys(LENGTHS).sort())
  for (const [columns, rows] of [[100, 30], [20, 6]] as const) {
    const ui = (await $.ui.mount(beside(columns, rows))) as unknown as Ui & { unmount: () => Promise<void> }
    for (const [name, ms] of Object.entries(LENGTHS)) {
      await $.command.run({ command: 'clawd', args: name } as never)
      await ui.advance(40)
      const seen = new Set<string>()
      for (let t = 0; t < ms; t += 200) {
        await ui.advance(200)
        seen.add(await drawn(ui))
      }
      const all = [...seen].join()
      expect(`${name} ${seen.size > 12}`).toBe(`${name} true`)
      expect(all.includes('null') || all.includes('NaN')).toBe(false)
      await ui.advance(4000)
    }
    await ui.unmount()
  }
})

test('he moves at sixty frames a second', async ($) => {
  const ui = (await $.ui.mount(beside(100, 30))) as unknown as Ui
  await $.command.run({ command: 'clawd', args: 'jetpack' } as never)
  await ui.advance(1000)
  let before = await drawn(ui)
  let frames = 0
  for (let t = 0; t < 480; t += 16) {
    await ui.advance(16)
    const now = await drawn(ui)
    if (now !== before) frames++
    before = now
  }
  // 30 steps in 480 ms; now and then nothing moves by enough to be seen.
  expect(frames > 24).toBe(true)
})

test('a hat makes the picture over a question higher, and it is his colour he is asked in', () => {
  const skin = { '#D97757': '#112233', '#17130F': '#F5F1E8' }
  const bare = asking(skin, [])
  const dressedUp = asking(skin, ['wizard', 'glasses'])
  expect(bare.height).toBe(102)
  expect(dressedUp.height).toBe(102 + 6 * (tall(['wizard']) - 1))
  expect(dressedUp.source).toContain('#6A4BC0')
  expect(dressedUp.source).toContain('#112233')
  expect(dressedUp.source.includes('#17130F') || dressedUp.source.includes('undefined') || dressedUp.source.includes('NaN')).toBe(false)
})

test('every hat is drawn on his head and not beside it', () => {
  for (const id of Object.keys(WEAR)) {
    const px: number[][] = []
    const add = (...one: number[]) => px.push(one)
    head(add, [id], 20, false)
    head(add, [id], 20, true)
    if (['shades', 'glasses', 'stache', 'eyepatch', 'monocle', 'clownnose', 'beard', 'hearts', 'threed', 'bowtie', 'scarf', 'necktie', 'medal', 'bell', 'lei', 'bandana', 'undress'].includes(id)) expect(px.length).toBe(0)
    else {
      expect(px.length > 12).toBe(true)
      expect(Math.min(...px.map(p => p[0]!)) >= 8 && Math.max(...px.map(p => p[0]!)) <= 21).toBe(true)
      if (id !== 'phones') expect(20 - Math.min(...px.map(p => p[1]!))).toBe(id === 'halo' ? 4 : tall([id]))
    }
  }
})

test('/clawd crown puts it on here and on the desktop, what is chosen there shows here', async ($, on) => {
  const clock = mock.clock(on, { now: 1_000_000 })
  const files = disk(on as never)
  on('env.get', () => ({ value: 'C:/Users/x' }) as never)
  on('session.id', () => ({ value: 's1' }) as never)
  on('command.register', () => ({ value: { command: 'clawd' } }) as never)
  on('session.start', (_, e) => ({ cwd: e.cwd }))
  const WORN = 'C:/Users/x/.claude/clawd/kleidung.txt'
  files.set('C:/Users/x/.claude/clawd/sprache.txt', 'de')
  await $.session.start({ cwd: '/', surface: 'desktop', isInteractive: true } as never)
  const run = async (args: string) => ((await $.command.run({ command: 'clawd', args } as never)) as { text: string }).text
  const looks = async () => {
    const ui = (await $.ui.mount(beside(100, 30))) as unknown as Ui & { unmount: () => Promise<void> }
    const now = await drawn(ui)
    await ui.unmount()
    return now
  }
  expect(await run('Krone')).toBe('Clawd: krone')
  expect(files.get(WORN)).toBe('crown')
  expect(await looks()).toContain('#C99A2E')
  expect(await run('shades')).toBe('Clawd: shades')
  expect(files.get(WORN)).toBe('crown shades')
  expect(await run('wizard')).toBe('Clawd: wizard')
  expect(files.get(WORN)).toBe('shades wizard')
  expect((await looks()).includes('#C99A2E')).toBe(false)
  expect(await looks()).toContain('#6A4BC0')
  expect(await run('sonnenbrille')).toBe('Ausgezogen: sonnenbrille')
  expect(files.get(WORN)).toBe('wizard')
  files.set(WORN, 'santa scarf')
  await clock.advance(1500)
  expect(await looks()).toContain('#C0392B')
  expect(await looks()).toContain('#3E7CB1')
  // Half written or nonsense: he keeps what he has on.
  files.set(WORN, '{"x":1}')
  await clock.advance(1500)
  expect(await looks()).toContain('#C0392B')
  files.set(WORN, 'santa')
  await clock.advance(1500)
  expect(await run('ausziehen')).toBe('Clawd: Ausgezogen')
  expect(files.get(WORN)).toBe('')
  expect((await looks()).includes('#C0392B')).toBe(false)
})
