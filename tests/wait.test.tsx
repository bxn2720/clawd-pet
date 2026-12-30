import { expect, mock, test } from 'claude-code/testing'

import { questionIn } from '../hooks/wait'

test('a question at the end of an answer is found, and only there', () => {
  expect(questionIn('Alles fertig.\n\nSoll ich das als 0.5.9 hochladen?')).toBe('Soll ich das als 0.5.9 hochladen?')
  expect(questionIn('Done.\n\n**Shall I push `main` to [GitHub](https://x.y/z)?** 🙂')).toBe('Shall I push main to GitHub? 🙂')
  expect(questionIn('Welche Farbe?\n\n- Rot\n- Blau')).toBe('Welche Farbe?')
  expect(questionIn('Which one?\n1. This\n2. That\n')).toBe('Which one?')
  expect(questionIn('続けますか？')).toBe('続けますか？')
  expect(questionIn('Warum das so war? Der Film lag davor.')).toBe('')
  expect(questionIn('Fertig.\n\n```\nwhat?\n```')).toBe('')
  expect(questionIn('- Punkt eins\n- Punkt zwei')).toBe('')
  expect(questionIn('')).toBe('')
  expect(questionIn(`${'Das ist ein langer Satz. '.repeat(20)}Weiter so?`)).toBe('Weiter so?')
  expect(questionIn(`${'x'.repeat(400)}?`).length).toBe(220)
})

const FILE = 'C:/Users/x/.claude/clawd/sessions/s1.json'
const key = (e: { path: string }) => e.path.replaceAll('\\', '/')

test('the desktop hears of it until the person writes again', async ($, on) => {
  const clock = mock.clock(on, { now: 1_000_000 })
  const files = new Map<string, string>()
  on('env.get', () => ({ value: 'C:/Users/x' }))
  on('session.id', () => ({ value: 's1' }))
  on('fs.write', (_, e: any) => (files.set(key(e), e.text), { value: undefined }) as never)
  on('fs.exists', (_, e: any) => ({ value: files.has(key(e)) }) as never)
  on('fs.read', (_, e: any) => ({ value: files.get(key(e)) }) as never)
  on('turn.start', (_, e) => ({ turnId: e.turnId }))
  on('turn.complete', (_, e) => ({ text: e.answer }))
  const now = () => JSON.parse(files.get(FILE)!)
  const end = (answer: string, reason: 'answer' | 'aborted') => $.turn.complete({ answer, durationMs: 10, isAborted: reason === 'aborted', turnId: 't', reason })
  await $.turn.start({ text: 'x', turnId: 't' })
  await end('Fertig.\n\nHochladen?', 'answer')
  await clock.advance(10)
  expect(now()).toMatchObject({ working: false, wait: { text: 'Hochladen?', at: 1_000_000 } })
  await $.turn.start({ text: 'ja', turnId: 't2' })
  await clock.advance(10)
  expect(now()).toMatchObject({ working: true, wait: null })
  await end('Ist hochgeladen.', 'answer')
  await clock.advance(10)
  expect(now().wait).toBe(null)
  await end('Hochladen?', 'aborted')
  await clock.advance(10)
  expect(now().wait).toBe(null)
})
