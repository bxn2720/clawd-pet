import { expect, mock, test } from 'claude-code/testing'

import { DESKS, GLYPHS, GREENS, deskAt, rain, stretchAt } from '../hooks/beat.js'

// What Clawd on the desktop (`Beat` in Pet.cs) comes to at these times: the two must agree.
const TABLE: [number, number, number, string, string, string, number, number][] = [
  [1798586000000, 17985859, 1798586021826, 'code', 'type', 'code', 39, -285],
  [1798593654321, 17985936, 1798593733651, 'pc', 'pc', 'code', 44, -2121],
  [1798601308642, 17986012, 1798601324983, 'type', 'pc', 'code', 34, -1690],
  [1798608962963, 17986089, 1798609018007, 'type', 'type', 'code', 70, -627],
  [1798616617284, 17986166, 1798616711842, 'type', 'pc', 'code', 41, -1872],
  [1798624271605, 17986242, 1798624301611, 'type', 'pc', 'code', 24, -442],
  [1798631925926, 17986319, 1798632023387, 'pc', 'type', 'code', 44, -636],
  [1798639580247, 17986395, 1798639637699, 'code', 'type', 'code', 56, -1170],
  [1798647234568, 17986472, 1798647338869, 'code', 'pc', 'code', 69, -1793],
  [1798654888889, 17986548, 1798654908268, 'pc', 'pc', 'code', 52, -3541],
  [1798662543210, 17986625, 1798662610391, 'type', 'type', 'code', 50, -620],
  [1798670197531, 17986701, 1798670209161, 'pc', 'type', 'code', 52, -699],
]

test('he comes to the same as the one on the desktop, at any time', () => {
  for (const [now, n, till, desk, two, one, count, sum] of TABLE) {
    const at = stretchAt(now)
    expect(at).toEqual({ n, till })
    expect([deskAt(n, DESKS), deskAt(n, ['pc', 'type']), deskAt(n, ['code']), deskAt(n, [])]).toEqual([desk, two, one, ''])
    const boxes = rain(now, now - 60_000).flatMap(([x, y, glyph, color]: any) =>
      GLYPHS[glyph]!.map(([i, j, w, h]: any) => (x + i / 2) * 3 + (y + j / 2) * 7 + (w / 2) * 11 + (h / 2) * 13 + GREENS.indexOf(color) * 17),
    )
    expect(boxes.length).toBe(count)
    expect(Math.round(boxes.reduce((a: number, b: number) => a + b, 0))).toBe(sum)
  }
})

const STAGE = {
  plugin: 'clawd',
  surface: 'desktop',
  component: 'BesidePrompt',
  requestId: 'beside',
  props: { maxColumns: 10, floatRows: 30, floatColumns: 100, isWorking: false, view: {} },
} as const
const isGreen = (drawn: string) => GREENS.some(color => drawn.includes(color))
const SEEN = { pc: '#1E2430', code: '#C5CAD1', type: '#9C9C98' }

for (const [minutes, wet] of [[8, false], [11, true]] as const) {
  test(`after ${minutes} minutes of coding the green code ${wet ? 'runs' : 'does not run'}`, async ($, on) => {
    mock.clock(on, { now: Date.now() - minutes * 60_000 })
    on('tool.call', () => ({ result: {} }) as never)
    on('turn.start', (_, e) => ({ turnId: e.turnId }))
    on('turn.complete', (_, e) => ({ text: e.answer }))
    const ui = await $.ui.mount(STAGE)
    const drawn = async () => JSON.stringify(await ui.drawn({ in: 'clawd' }))
    await ui.resize({ columns: 80, rows: 14 })
    await $.turn.start({ text: 'x', turnId: 't' })
    await $.tool.call({ tool: 'Bash', command: 'ls' })
    await ui.redraw({ ...STAGE.props, isWorking: true })
    await ui.advance(2600)
    expect(isGreen(await drawn())).toBe(wet)
    // The same desk as the clock names, unless it changed or he fetches it just now.
    const { n, till } = stretchAt(Date.now())
    if (till - Date.now() > 3000 && deskAt(n, DESKS) !== 'type') expect(await drawn()).toContain(SEEN[deskAt(n, DESKS) as 'pc'])
    // All full of text: he stays in step, but writes nothing over it.
    await ui.setBeneath([{ x: 0, y: 0, columns: 80, rows: 14, kind: 'conversation' }])
    await ui.advance(200)
    expect(isGreen(await drawn())).toBe(false)
    if (till - Date.now() > 3000 && deskAt(n, DESKS) !== 'type') expect(await drawn()).toContain(SEEN[deskAt(n, DESKS) as 'pc'])
    await $.turn.complete({ answer: 'ok', durationMs: 10, isAborted: false, turnId: 't', reason: 'answer' })
    await ui.redraw(STAGE.props)
    await ui.advance(200)
    expect(isGreen(await drawn())).toBe(false)
    await ui.unmount()
  })
}

test('the command shows him at the laptop', async $ => {
  const ui = await $.ui.mount(STAGE)
  await ui.resize({ columns: 80, rows: 14 })
  await $.command.run({ command: 'clawd', args: 'matrix' } as never)
  await ui.advance(300)
  expect(JSON.stringify(await ui.drawn({ in: 'clawd' }))).toContain(SEEN.code)
  await ui.unmount()
})

test('switched off, he keeps his own time and the green code still comes after 10 minutes', async ($, on) => {
  const clock = mock.clock(on, { now: Date.now() - 11 * 60_000 })
  const files = new Map([['C:/Users/x/.claude/clawd/gleich.txt', 'off']])
  on('env.get', () => ({ value: 'C:/Users/x' }) as never)
  on('session.id', () => ({ value: 's1' }) as never)
  on('fs.exists', (_, e) => ({ value: files.has(e.path.replaceAll('\\', '/')) }) as never)
  on('fs.read', (_, e) => ({ value: files.get(e.path.replaceAll('\\', '/')) }) as never)
  on('fs.write', () => ({ value: undefined }) as never)
  on('command.register', () => ({ value: { command: 'clawd' } }) as never)
  on('session.start', (_, e) => ({ cwd: e.cwd }))
  on('tool.call', () => ({ result: {} }) as never)
  on('turn.start', (_, e) => ({ turnId: e.turnId }))
  await $.session.start({ cwd: '/', surface: 'desktop', isInteractive: true } as never)
  await clock.advance(1500)
  await $.turn.start({ text: 'x', turnId: 't' })
  await $.tool.call({ tool: 'Bash', command: 'ls' })
  const others = new Set<string>()
  let wet = 0
  for (let i = 0; i < 24; i++) {
    const ui = await $.ui.mount({ ...STAGE, props: { ...STAGE.props, isWorking: true } })
    await ui.resize({ columns: 80, rows: 14 })
    await ui.advance(4000)
    const drawn = JSON.stringify(await ui.drawn({ in: 'clawd' }))
    others.add(drawn.includes(SEEN.pc) ? 'pc' : drawn.includes(SEEN.code) ? 'code' : 'type')
    if (isGreen(drawn)) wet++
    await ui.unmount()
  }
  expect([...others].sort()).toEqual(['code', 'pc', 'type'])
  expect(wet > 20).toBe(true)
})
