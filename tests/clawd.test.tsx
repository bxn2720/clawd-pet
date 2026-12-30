import { expect, mock, test } from 'claude-code/testing'

const STAGE = {
  plugin: 'clawd',
  surface: 'desktop',
  component: 'BesidePrompt',
  requestId: 'beside',
  props: { maxColumns: 10, floatRows: 30, floatColumns: 100, isWorking: false, view: {} },
} as const

const CAP = '#4F6FBF'
// The PC and the laptop before him, or the one at his side: which is chance.
const LAPTOP = /#C5CAD1|#9C9C98/
const BODY = '#D97757'

type Ui = { drawn: (s: { in: string }) => Promise<unknown>; advance: (ms: number) => Promise<void> }
const colors = async (ui: Ui) => JSON.stringify(await ui.drawn({ in: 'clawd' }))
const boxes = async (ui: Ui) => (await colors(ui)).split('backgroundColor').length - 1

test('he stands there, and falls asleep in his cap when nothing happens', async $ => {
  const ui = await $.ui.mount(STAGE)
  await ui.resize({ columns: 80, rows: 14 })
  expect(await colors(ui)).toContain(BODY)
  expect(await colors(ui)).not.toContain(CAP)
  await ui.advance(126_000)
  expect(await colors(ui)).toContain(CAP)
  await ui.pointer({ type: 'down', x: 70, y: 12, button: 'left' })
  await ui.advance(200)
  expect(await colors(ui)).not.toContain(CAP)
  await ui.unmount()
})

test('typing wakes him', async ($, on) => {
  mock.clock(on, { now: 1_000_000 })
  on('prompt.change', (_, e) => ({ text: e.text }))
  const ui = await $.ui.mount(STAGE)
  await ui.resize({ columns: 80, rows: 14 })
  await ui.advance(126_000)
  expect(await colors(ui)).toContain(CAP)
  await ($.prompt as unknown as { change: (e: unknown) => Promise<unknown> }).change({ text: 'h', cursor: 1, origin: { kind: 'edit' } })
  await ui.advance(200)
  expect(await colors(ui)).not.toContain(CAP)
  await ui.unmount()
})

test('a finished task is confetti, a tool is the laptop', async ($, on) => {
  on('tool.call', () => ({ result: {} }) as never)
  on('turn.start', (_, e) => ({ turnId: e.turnId }))
  on('turn.complete', (_, e) => ({ text: e.answer }))
  const ui = await $.ui.mount(STAGE)
  await ui.resize({ columns: 80, rows: 14 })
  await $.turn.start({ text: 'x', turnId: 't' })
  await $.tool.call({ tool: 'Bash', command: 'ls' })
  await ui.redraw({ ...STAGE.props, isWorking: true })
  await ui.advance(400)
  // The stretch comes first, whatever Claude does already.
  expect(await colors(ui)).not.toMatch(LAPTOP)
  await ui.advance(2200)
  expect(await colors(ui)).toMatch(LAPTOP)
  const before = await boxes(ui)
  await $.turn.complete({ answer: 'ok', durationMs: 10, isAborted: false, turnId: 't', reason: 'answer' })
  await ui.redraw(STAGE.props)
  await ui.advance(400)
  expect((await boxes(ui)) > before + 15).toBe(true)
  await ui.unmount()
})

test('the command plays an emote, and says what it does not know', async ($, on) => {
  const ui = await $.ui.mount(STAGE)
  await ui.resize({ columns: 80, rows: 14 })
  const run = (args: string) =>
    $.command.run({ command: 'clawd', args } as never) as Promise<{ text: string }>
  expect((await run('schlafen')).text).toContain('schlafen')
  await ui.advance(200)
  expect(await colors(ui)).toContain(CAP)
  expect((await run('fliegen')).text).toContain('Clawd')
  await ui.unmount()
})

test('a question keeps its dialog, with him on top', async $ => {
  const ui = await $.ui.mount({
    plugin: 'clawd',
    surface: 'desktop',
    component: 'AskUserQuestion',
    requestId: 'ask',
    props: { tool: 'AskUserQuestion', questions: [{}] },
  })
  expect(await ui.find({ type: 'Svg' })).toBeDefined()
  expect((await ui.find({ type: 'Text', text: /question for/ }))?.text).toContain('a question for you')
  expect(await ui.keepsBeneath()).toBe(true)
  await ui.unmount()
})

test('he breakdances: on his head one sees his flank, and then he stands again', async $ => {
  const ui = await $.ui.mount(STAGE)
  await ui.resize({ columns: 80, rows: 14 })
  const run = (args: string) =>
    $.command.run({ command: 'clawd', args } as never) as Promise<{ text: string }>
  expect((await run('breakdance')).text).toContain('breakdance')
  await ui.advance(1000)
  expect(await colors(ui)).not.toContain('#B65F43')
  // Spinning on his head, half a turn lasts less than this.
  let flank = 0
  await ui.advance(3800)
  for (let i = 0; i < 12; i++) {
    await ui.advance(100)
    if ((await colors(ui)).includes('#B65F43')) flank++
  }
  expect(flank > 5).toBe(true)
  await ui.advance(4500)
  expect(await colors(ui)).not.toContain('#B65F43')
  expect(await colors(ui)).toContain(BODY)
  await ui.unmount()
})
