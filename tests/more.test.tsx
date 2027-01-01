import { expect, mock, test } from 'claude-code/testing'

import { birthdays } from '../hooks/day'
import { LENGTHS, ROOMS } from '../hooks/more.js'
import { COLORS, DESK, EMOTES, FRIENDS, LANGUAGES, PLACES, WEAR, emoteOf, joined, plain } from '../hooks/texts'

const beside = (columns: number, rows: number) =>
  ({
    plugin: 'clawd', surface: 'desktop', component: 'BesidePrompt', requestId: 'beside',
    props: { maxColumns: 10, floatRows: rows, floatColumns: columns, isWorking: false, view: {} },
  }) as const
type Ui = { drawn: (s: { in: string }) => Promise<unknown>; advance: (ms: number) => Promise<void>; unmount: () => Promise<void> }
const drawn = async (ui: Ui) => JSON.stringify(await ui.drawn({ in: 'clawd' }))
const ROOT = 'C:/Users/x/.claude/clawd/'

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

const names = Object.keys(LENGTHS)
for (const part of [0, 1, 2, 3, 4, 5, 6, 7]) {
  test(`the big bag of emotes runs to its end, part ${part + 1} of 8`, async ($) => {
    expect(names.length).toBe(69)
    expect(Object.keys(ROOMS)).toEqual(names)
    for (const [columns, rows] of [[100, 30], [20, 6]] as const) {
      const ui = (await $.ui.mount(beside(columns, rows))) as unknown as Ui
      for (const name of names.filter((_, i) => i % 8 === part)) {
        await $.command.run({ command: 'clawd', args: name } as never)
        await ui.advance(40)
        const seen = new Set<string>()
        for (let t = 0; t < LENGTHS[name as keyof typeof LENGTHS]; t += 200) {
          await ui.advance(200)
          seen.add(await drawn(ui))
        }
        const all = [...seen].join()
        // For the selfie he holds still, so it has the fewest pictures.
        expect(`${name} ${seen.size > 5}`).toBe(`${name} true`)
        expect(`${name} ${/null|NaN|undefined/.test(all)}`).toBe(`${name} false`)
      }
      await ui.unmount()
    }
  })
}

test('each companion has a word in every language, and it means nothing else', () => {
  for (const [id, words] of Object.entries(FRIENDS)) {
    expect(words.split(' ').length).toBe(LANGUAGES.length)
    for (const word of words.split(' ')) {
      expect(`${plain(word)} ${emoteOf(FRIENDS, word)}`).toBe(`${plain(word)} ${id}`)
      for (const list of [EMOTES, DESK, PLACES, COLORS, WEAR]) expect(`${word} ${emoteOf(list, word)}`).toBe(`${word} undefined`)
    }
  }
  expect(joined(['bee', 'frog', 'mini'], 'snail')).toEqual(['frog', 'mini', 'snail'])
  expect(joined(['bee', 'frog'], 'bee')).toEqual(['frog'])
})

test('whose birthday it is', () => {
  const text = '03-09 you\n06-24 clawd\n03-09 name Anna\nnonsense\n02-29 name Leo'
  expect(birthdays(text, new Date(2027, 2, 9))).toEqual([{ who: 'you', name: '' }, { who: 'name', name: 'Anna' }])
  expect(birthdays(text, new Date(2027, 5, 24))).toEqual([{ who: 'clawd', name: '' }])
  expect(birthdays(text, new Date(2027, 1, 28)).length).toBe(1)
  expect(birthdays(text, new Date(2028, 1, 28)).length).toBe(0)
  expect(birthdays(text, new Date(2027, 7, 1))).toEqual([])
})

test('companions, his birthday and how lively he is come from the desktop', async ($, on) => {
  const now = new Date(2027, 2, 9, 12).getTime()
  const clock = mock.clock(on, { now })
  const files = disk(on as never)
  const toasts: string[] = []
  on('env.get', () => ({ value: 'C:/Users/x' }) as never)
  on('session.id', () => ({ value: 's1' }) as never)
  on('command.register', () => ({ value: { command: 'clawd' } }) as never)
  on('session.start', (_, e) => ({ cwd: e.cwd }))
  on('ui.toast' as never, ((_: unknown, e: unknown) => {
    toasts.push(JSON.stringify(e))
    return { value: undefined }
  }) as never)
  files.set(`${ROOT}sprache.txt`, 'de')
  await $.session.start({ cwd: '/', surface: 'desktop', isInteractive: true } as never)
  const run = async (args: string) => ((await $.command.run({ command: 'clawd', args } as never)) as { text: string }).text
  const looks = async (ms = 400) => {
    const ui = (await $.ui.mount(beside(100, 30))) as unknown as Ui
    await ui.advance(ms)
    const is = await drawn(ui)
    await ui.unmount()
    return is
  }
  expect(await run('Marienkäfer')).toBe('Clawd + marienkäfer')
  expect(files.get(`${ROOT}begleiter.txt`)).toBe('ladybug')
  expect(await looks()).toContain('#D9434B')
  expect(await run('ladybug')).toBe('Clawd − ladybug')
  expect((await looks()).includes('#D9434B')).toBe(false)

  // The person's own Minecraft figure: only once there is one, and what is broken is not drawn.
  expect(await run('skin')).toContain('Minecraft')
  expect(files.get(`${ROOT}begleiter.txt`)).toBe('')
  const row = (color: string, n = 8) => color.repeat(n)
  const picture = [...Array(8).fill(row('ECB48C')), ...Array(7).fill(`......${row('3C9C5C', 6)}......`)].join('/')
  files.set(`${ROOT}skin.txt`, Array(4).fill(picture).join('\r\n'))
  expect(await run('skin')).toBe('Clawd + skin')
  const withHim = await looks()
  expect(withHim).toContain('#3C9C5C')
  expect(withHim).toContain('#ECB48C')
  files.set(`${ROOT}skin.txt`, 'broken')
  await clock.advance(1500)
  const without = await looks()
  expect(without.includes('#3C9C5C') || without.includes('undefined') || without.includes('NaN')).toBe(false)
  expect(await run('skin')).toBe('Clawd − skin')

  files.set(`${ROOT}geburtstage.txt`, '03-09 you')
  await clock.advance(1500)
  expect(toasts.join()).toContain('Alles Gute')
  expect(files.get(`${ROOT}gratuliertapp.txt`)).toContain('you')
  await clock.advance(5000)
  expect(toasts.length).toBe(1)
})

test('at 30 he moves half as often, and at 240 as often as the app can draw', async ($, on) => {
  const clock = mock.clock(on, { now: 1_000_000 })
  const files = disk(on as never)
  on('env.get', () => ({ value: 'C:/Users/x' }) as never)
  on('session.id', () => ({ value: 's1' }) as never)
  on('command.register', () => ({ value: { command: 'clawd' } }) as never)
  on('session.start', (_, e) => ({ cwd: e.cwd }))
  await $.session.start({ cwd: '/', surface: 'desktop', isInteractive: true } as never)
  const frames = async () => {
    const ui = (await $.ui.mount(beside(100, 30))) as unknown as Ui
    await $.command.run({ command: 'clawd', args: 'jetpack' } as never)
    await ui.advance(1000)
    let before = await drawn(ui)
    let n = 0
    for (let t = 0; t < 400; t += 4) {
      await ui.advance(4)
      const is = await drawn(ui)
      if (is !== before) n++
      before = is
    }
    await ui.unmount()
    return n
  }
  const at = async (fps: string) => {
    files.set(`${ROOT}fps.txt`, fps)
    await clock.advance(1500)
    return frames()
  }
  const [slow, usual, most] = [await at('30'), await at('60'), await at('240')]
  expect(`${slow} ${usual} ${most} ${slow < usual * 0.7 && Math.abs(most - usual) < 5}`).toBe(`${slow} ${usual} ${most} true`)
})

test('very lively he does something again and again, and never where he shall not', async ($, on) => {
  const clock = mock.clock(on, { now: 1_000_000 })
  const files = disk(on as never)
  on('env.get', () => ({ value: 'C:/Users/x' }) as never)
  on('session.id', () => ({ value: 's1' }) as never)
  on('command.register', () => ({ value: { command: 'clawd' } }) as never)
  on('session.start', (_, e) => ({ cwd: e.cwd }))
  await $.session.start({ cwd: '/', surface: 'desktop', isInteractive: true } as never)
  const moved = async (lively: string) => {
    files.set(`${ROOT}lebhaft.txt`, lively)
    await clock.advance(1500)
    const ui = (await $.ui.mount(beside(100, 30))) as unknown as Ui
    await ui.advance(4000)
    let [runs, was] = [0, false]
    for (let t = 0; t < 240_000; t += 1000) {
      await ui.advance(1000)
      const boxes = (await drawn(ui)).split('backgroundColor').length
      if (boxes > 45 && !was) runs++
      was = boxes > 45
    }
    await ui.unmount()
    return runs
  }
  const [often, never] = [await moved('10 50'), await moved('0 0')]
  expect(`${often} ${never} ${often >= 2 && never <= 1}`).toBe(`${often} ${never} true`)
})
