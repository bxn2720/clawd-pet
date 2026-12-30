import { expect, mock, test } from 'claude-code/testing'

import { deskAt, stretchAt } from '../hooks/beat.js'
import { COLORS, DESK, EMOTES, LANGUAGES, PLACES, emoteOf, plain, wordsIn } from '../hooks/texts'

const QUESTIONS = [
  { question: 'Welche Farbe?', header: 'Farbe', multiSelect: false, options: [{ label: 'Rot', description: '' }, { label: 'Blau', description: '' }] },
]

const key = (e: { path: string }) => e.path.replaceAll('\\', '/')

/** A folder in memory beneath the mod, as the desktop sees it. */
const disk = (on: any) => {
  const files = new Map<string, string>()
  on('env.get', () => ({ value: 'C:/Users/x' }))
  on('session.id', () => ({ value: 's1' }))
  on('fs.write', (_: unknown, e: any) => (files.set(key(e), e.text), { value: undefined }))
  on('fs.exists', (_: unknown, e: any) => ({ value: files.has(key(e)) }))
  on('fs.read', (_: unknown, e: any) => ({ value: files.get(key(e)) }))
  on('fs.remove', (_: unknown, e: any) => (files.delete(key(e)), { value: undefined }))

  return files
}
const FILE = 'C:/Users/x/.claude/clawd/sessions/s1.json'
const ANSWER = 'C:/Users/x/.claude/clawd/answers/q1.json'

test('an answer given on the desktop answers Claude', async ($, on) => {
  const clock = mock.clock(on, { now: 1_000_000 })
  const files = disk(on)
  on('tool.call', () => new Promise(() => {}) as never)
  const call = $.tool.call({ tool: 'AskUserQuestion', tool_use_id: 'q1', questions: QUESTIONS } as never) as Promise<any>
  await clock.advance(500)
  expect(JSON.parse(files.get(FILE)!).ask.id).toBe('q1')
  files.set(ANSWER, JSON.stringify({ id: 'q1', answers: { 'Welche Farbe?': 'Blau' } }))
  await clock.advance(1000)
  expect((await call).result.answers).toEqual({ 'Welche Farbe?': 'Blau' })
  expect(files.has(ANSWER)).toBe(false)
  await clock.advance(100)
  expect(JSON.parse(files.get(FILE)!).ask).toBe(null)
})

test('an answer given in Claude closes the one on the desktop', async ($, on) => {
  const clock = mock.clock(on, { now: 1_000_000 })
  const files = disk(on)
  on('tool.call', () => ({ result: { questions: QUESTIONS, answers: { 'Welche Farbe?': 'Rot' } } }) as never)
  const ran = (await $.tool.call({ tool: 'AskUserQuestion', tool_use_id: 'q1', questions: QUESTIONS } as never)) as any
  expect(ran.result.answers).toEqual({ 'Welche Farbe?': 'Rot' })
  await clock.advance(100)
  expect(JSON.parse(files.get(FILE)!).ask).toBe(null)
})

test('the desktop hears of work and of a task done', async ($, on) => {
  const clock = mock.clock(on, { now: 1_000_000 })
  const files = disk(on)
  on('tool.call', () => ({ result: {} }) as never)
  on('turn.start', (_, e) => ({ turnId: e.turnId }))
  on('turn.complete', (_, e) => ({ text: e.answer }))
  await $.turn.start({ text: 'x', turnId: 't' })
  await $.tool.call({ tool: 'Bash', command: 'ls' })
  await clock.advance(10)
  expect(JSON.parse(files.get(FILE)!)).toMatchObject({ working: true, work: 'code', codeSince: 1_000_000, emote: 'stretch', nonce: 1 })
  await $.turn.complete({ answer: 'ok', durationMs: 10, isAborted: false, turnId: 't', reason: 'answer' })
  await clock.advance(10)
  expect(JSON.parse(files.get(FILE)!)).toMatchObject({ working: false, codeSince: 0, emote: 'party', nonce: 2 })
})

test('the command reaches what only the desktop can do', async ($, on) => {
  const clock = mock.clock(on, { now: 1_000_000 })
  const files = disk(on)
  const ran = (await $.command.run({ command: 'clawd', args: 'Hula' } as never)) as { text: string }
  expect(ran.text).toContain('Desktop')
  await clock.advance(10)
  expect(JSON.parse(files.get(FILE)!)).toMatchObject({ emote: 'hula', nonce: 1 })
})

test('a prompt typed at the desktop is sent once, an old one never', async ($, on) => {
  const clock = mock.clock(on, { now: 1_000_000 })
  const files = disk(on)
  const sent: string[] = []
  on('command.register', () => ({ value: { command: 'clawd' } }) as never)
  on('session.start', (_, e) => ({ cwd: e.cwd }))
  on('prompt.submit', (_, e) => (sent.push(e.text), { text: e.text }) as never)
  await $.session.start({ cwd: '/', surface: 'desktop', isInteractive: true } as never)
  await clock.advance(100)
  const path = 'C:/Users/x/.claude/clawd/prompts/s1.json'
  files.set(path, JSON.stringify({ text: 'Hallo Claude', at: 1_000_000 }))
  await clock.advance(3000)
  expect(sent).toEqual(['Hallo Claude'])
  expect(files.has(path)).toBe(false)
  files.set(path, JSON.stringify({ text: 'von gestern', at: 1 }))
  await clock.advance(3000)
  expect(sent).toEqual(['Hallo Claude'])
})

test('he answers in the language chosen on the desktop', async ($, on) => {
  const files = disk(on)
  const run = async (args: string) => ((await $.command.run({ command: 'clawd', args } as never)) as { text: string }).text
  const choose = (text: string) => files.set('C:/Users/x/.claude/clawd/sprache.txt', text)
  choose('de')
  expect(await run('fliegen')).toContain('kennt Clawd nicht')
  choose('auto en')
  expect(await run('fliegen')).toContain("doesn't know that")
  expect(await run('crab')).toContain('on the desktop')
  choose('fr')
  expect(await run('fliegen')).toContain('ne connaît pas')
  choose('xx')
  expect(await run('fliegen')).toContain("doesn't know that")
})

test('every word is known, and means one thing in all languages', () => {
  const meant = new Map<string, string>()
  for (const [id, words] of Object.entries({ ...EMOTES, ...DESK, ...PLACES })) {
    expect(words.split(' ').length).toBe(LANGUAGES.length)
    for (const word of words.split(' ')) {
      expect(`${word}: ${meant.get(plain(word)) ?? id}`).toBe(`${word}: ${id}`)
      meant.set(plain(word), id)
    }
  }
  expect(emoteOf(EMOTES, 'Breakdance')).toBe('breakdance')
  expect(emoteOf(EMOTES, 'Üzgün')).toBe('sad')
  expect(emoteOf(DESK, 'sapka')).toBe('hat')
  expect(emoteOf(DESK, 'spielen')).toBe('game')
  expect(emoteOf(EMOTES, 'xyz')).toBe(undefined)
  expect(wordsIn(EMOTES, 'en')).toContain('confetti')
})

test('he leaves the app when wanted on the desktop alone, and comes back', async ($, on) => {
  const clock = mock.clock(on, { now: 1_000_000 })
  const files = disk(on)
  on('command.register', () => ({ value: { command: 'clawd' } }) as never)
  on('session.start', (_, e) => ({ cwd: e.cwd }))
  const PLACE = 'C:/Users/x/.claude/clawd/ort.txt'
  files.set('C:/Users/x/.claude/clawd/sprache.txt', 'de')
  await $.session.start({ cwd: '/', surface: 'desktop', isInteractive: true } as never)
  const stage = {
    plugin: 'clawd', surface: 'desktop', component: 'BesidePrompt', requestId: 'beside',
    props: { maxColumns: 10, floatRows: 30, floatColumns: 100, isWorking: false, view: {} },
  } as const
  const isThere = async () => {
    const ui = await $.ui.mount(stage)
    const found = (await ui.find({ type: 'Client' })) !== undefined
    await ui.unmount()
    return found
  }
  expect(await isThere()).toBe(true)
  const run = async (args: string) => ((await $.command.run({ command: 'clawd', args } as never)) as { text: string }).text
  expect(await run('desktop')).toContain('nur auf dem Desktop')
  expect(files.get(PLACE)).toBe('desktop')
  expect(await isThere()).toBe(false)
  expect(await run('Beides')).toContain('in der App und auf dem Desktop')
  expect(await isThere()).toBe(true)
  for (const [word, there] of [['app', true], ['desktop', false], ['both', true]] as const) {
    await run(word)
    expect(files.get(PLACE)).toBe(word)
    expect(await isThere()).toBe(there)
  }
  // Chosen in the menu on the desktop: he follows within moments.
  files.set(PLACE, 'desktop')
  await clock.advance(1500)
  expect(await isThere()).toBe(false)
  files.set(PLACE, 'app')
  await clock.advance(1500)
  expect(await isThere()).toBe(true)
})

test('he wears the colour chosen by command or on the desktop', async ($, on) => {
  const clock = mock.clock(on, { now: 1_000_000 })
  const files = disk(on)
  on('command.register', () => ({ value: { command: 'clawd' } }) as never)
  on('session.start', (_, e) => ({ cwd: e.cwd }))
  const DYE = 'C:/Users/x/.claude/clawd/farbe.txt'
  await $.session.start({ cwd: '/', surface: 'desktop', isInteractive: true } as never)
  const ui = await $.ui.mount({
    plugin: 'clawd', surface: 'desktop', component: 'BesidePrompt', requestId: 'beside',
    props: { maxColumns: 10, floatRows: 30, floatColumns: 100, isWorking: false, view: {} },
  } as const)
  await ui.resize({ columns: 80, rows: 14 })
  const drawn = async () => JSON.stringify(await ui.drawn({ in: 'clawd' }))
  const run = async (args: string) => ((await $.command.run({ command: 'clawd', args } as never)) as { text: string }).text
  expect(await drawn()).toContain('#D97757')
  expect(await run('Blau')).toBe('Clawd: blau')
  expect(files.get(DYE)).toBe('#5B8DEF')
  expect(await drawn()).toContain('#5B8DEF')
  expect(await drawn()).not.toContain('#D97757')
  // Chosen on the desktop; on a dark one the eyes are light.
  files.set(DYE, '#101010')
  await clock.advance(1500)
  expect(await drawn()).toContain('#101010')
  expect(await drawn()).toContain('#F5F1E8')
  files.set(DYE, 'nonsense')
  await clock.advance(1500)
  expect(await drawn()).toContain('#101010')
  await run('#12ab9f')
  expect(files.get(DYE)).toBe('#12AB9F')
  await run('orange')
  expect(await drawn()).toContain('#D97757')
  await ui.unmount()
})

test('no colour word means something else already', () => {
  for (const words of Object.values(COLORS)) {
    expect(words.split(' ').length).toBe(9)
    for (const word of words.split(' ')) for (const list of [EMOTES, DESK, PLACES]) expect(emoteOf(list, word)).toBe(undefined)
  }
})

test('what is switched off on the desktop never comes in the app', async ($, on) => {
  const clock = mock.clock(on, { now: 1_000_000 })
  const files = disk(on)
  on('command.register', () => ({ value: { command: 'clawd' } }) as never)
  on('session.start', (_, e) => ({ cwd: e.cwd }))
  on('tool.call', () => ({ result: {} }) as never)
  const OFF = 'C:/Users/x/.claude/clawd/aus.txt'
  files.set('C:/Users/x/.claude/clawd/sprache.txt', 'de')
  await $.session.start({ cwd: '/', surface: 'desktop', isInteractive: true } as never)
  await $.tool.call({ tool: 'Bash', command: 'ls' } as never)
  const stage = {
    plugin: 'clawd', surface: 'desktop', component: 'BesidePrompt', requestId: 'beside',
    props: { maxColumns: 10, floatRows: 30, floatColumns: 100, isWorking: true, view: {} },
  } as const
  const kinds = async (times: number) => {
    const seen = new Set<string>()
    for (let i = 0; i < times; i++) {
      const ui = await $.ui.mount(stage)
      await ui.resize({ columns: 80, rows: 14 })
      await ui.advance(4000)
      const drawn = JSON.stringify(await ui.drawn({ in: 'clawd' }))
      seen.add(drawn.includes('#1E2430') ? 'pc' : drawn.includes('#C5CAD1') ? 'code' : drawn.includes('#9C9C98') ? 'type' : /#8D877E|#E8E3DA/.test(drawn) ? 'think' : 'none')
      await ui.unmount()
    }
    return [...seen].sort()
  }
  const off = async (list: string) => {
    files.set(OFF, list)
    await clock.advance(1500)
  }
  // Whose turn it is the clock says; in its last moments he is changing over.
  const byTheClock = async (can: string[]) => {
    const { n, till } = stretchAt(Date.now())
    const seen = await kinds(3)
    if (till - Date.now() > 1500) expect(seen).toEqual([deskAt(n, can)])
  }
  await byTheClock(['pc', 'code', 'type'])
  await off('code')
  await byTheClock(['pc', 'type'])
  await off('code pc')
  await byTheClock(['type'])
  await off('code pc type')
  expect(await kinds(6)).toEqual(['think'])
  await off('code pc type think')
  expect(await kinds(6)).toEqual(['none'])
  // Nonsense in the file changes nothing.
  await off('{"x"')
  expect(await kinds(6)).toEqual(['none'])

  await off('flip yawn')
  const run = async (args: string) => ((await $.command.run({ command: 'clawd', args } as never)) as { text: string }).text
  expect(await run('Backflip')).toContain('Ausgeschaltet')
  expect(await run('')).toContain('Ausgeschaltet')
  expect(await run('schlafen')).toContain('Ausgeschaltet')
  expect(await run('winken')).toBe('Clawd: winken')
  const ui = await $.ui.mount({ ...stage, props: { ...stage.props, isWorking: false } })
  await ui.resize({ columns: 80, rows: 14 })
  await ui.advance(140_000)
  expect(JSON.stringify(await ui.drawn({ in: 'clawd' }))).not.toContain('#4F6FBF')
  await ui.unmount()
})

test('/clawd desktop and both start him again after he was quit, app does not', async ($, on) => {
  const files = new Map<string, string>([['C:/Users/x/.claude/clawd/sprache.txt', 'de']])
  const ran: string[][] = []
  let os = 'Windows_NT'
  let isShipped = false
  on('env.get', (_: unknown, e: any) => ({ value: e.name === 'OS' ? os : 'C:/Users/x' }))
  on('session.id', () => ({ value: 's1' }))
  on('fs.write', (_: unknown, e: any) => (files.set(key(e), e.text), { value: undefined }))
  on('fs.exists', (_: unknown, e: any) => ({ value: files.has(key(e)) || (isShipped && key(e).endsWith('/desktop/Clawd.exe')) }))
  on('fs.read', (_: unknown, e: any) => ({ value: files.get(key(e)) ?? '' }))
  on('process.run', (_: unknown, e: any) => (ran.push([...e.argv]), { value: { exitCode: 1, stdout: '', stderr: '' } }) as never)
  const run = async (args: string) => ((await $.command.run({ command: 'clawd', args } as never)) as { text: string }).text

  // No program anywhere: he says where to get it.
  expect(await run('both')).toContain('github.com/bxn2720/clawd-pet')
  expect(ran.length).toBe(0)
  // Installed through Claude alone: the one that came with the mod.
  isShipped = true
  expect(await run('both')).toBe('Clawd ist jetzt in der App und auf dem Desktop.')
  const shipped = ran.pop()!
  expect(shipped[0]).toBe('explorer.exe')
  expect(shipped[1]!).toContain('\\desktop\\Clawd.exe')
  expect(shipped[1]!.includes('/') || shipped[1]!.includes('undefined')).toBe(false)
  // Moved to his own place, then where he ran last.
  files.set('C:/Users/x/.claude/clawd/Clawd.exe', '')
  await run('desktop')
  expect(ran.pop()).toEqual(['explorer.exe', 'C:\\Users\\x\\.claude\\clawd\\Clawd.exe'])
  files.set('C:/Users/x/.claude/clawd/programm.txt', 'D:\\Spiele\\Clawd.exe\r\n')
  files.set('D:/Spiele/Clawd.exe', '')
  await run('desktop')
  expect(ran.pop()).toEqual(['explorer.exe', 'D:\\Spiele\\Clawd.exe'])
  // Gone from there, or something else named: the next place.
  files.delete('D:/Spiele/Clawd.exe')
  await run('desktop')
  expect(ran.pop()).toEqual(['explorer.exe', 'C:\\Users\\x\\.claude\\clawd\\Clawd.exe'])
  files.set('C:/Users/x/.claude/clawd/programm.txt', 'D:/boese.exe')
  files.set('D:/boese.exe', '')
  await run('desktop')
  expect(ran.pop()).toEqual(['explorer.exe', 'C:\\Users\\x\\.claude\\clawd\\Clawd.exe'])
  await run('app')
  os = 'Linux'
  expect(await run('both')).toContain('github.com/bxn2720/clawd-pet')
  expect(ran.length).toBe(0)
})
