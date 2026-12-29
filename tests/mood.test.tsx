import { expect, mock, test } from 'claude-code/testing'

import { moodOf } from '../hooks/mood'

const lines = (text: string) => text.trim().split('\n').map(line => line.trim())
const wrong = (text: string, mood: 'good' | 'bad' | undefined) => lines(text).filter(line => moodOf(line) !== mood)

test('he knows praise', () => {
  expect(wrong(`
    du hast das gut gemacht
    Das hast du richtig gut gemacht!
    gut gemacht
    Super!
    mega geil danke
    perfekt, danke dir
    sehr gut
    ok sehr gut
    nicht schlecht
    das ist nicht schlecht
    das sieht super aus
    sieht mega aus
    du bist der beste
    Das gefällt mir
    ich liebe es
    schön gemacht
    du hast nichts falsch gemacht
    es funktioniert jetzt perfekt
    geil, mach noch einen hut dazu
    👍
    good job
    Well done, Claude!
    you did that really well
    that's perfect
    not bad
    I love it
    this looks amazing
    thanks, great work
    muy bien hecho
    ¡Buen trabajo!
    me encanta
    bien joué
    c'est parfait
    c'est pas mal
    ottimo lavoro
    hai fatto molto bene
    bom trabalho
    ficou perfeito
    goed gedaan
    dat is perfect
    dobra robota
    świetnie
    aferin
    çok güzel olmuş
    `, 'good')).toEqual([])
})

test('he knows blame', () => {
  expect(wrong(`
    du hast was falsch gemacht
    du hast etwas falsch gemacht
    Du hast das schlecht gemacht!
    das hast du nicht gut gemacht
    das ist falsch
    falsch
    nein, falsch!
    nein das ist falsch
    das ist nicht gut
    nicht gut
    gefällt mir nicht
    das gefällt mir gar nicht
    das funktioniert immer noch nicht
    das geht nicht
    du hast einen Fehler gemacht
    super, aber das ist falsch
    das sieht hässlich aus
    warum hast du das falsch gemacht?
    du bist dumm
    ich bin enttäuscht
    you did something wrong
    that's wrong
    It doesn't work
    this isn't good
    you made a mistake
    bad job
    I don't like it
    hiciste algo mal
    no funciona
    no me gusta
    c'est faux
    ça marche pas
    hai sbagliato
    non funziona
    não funciona
    está errado
    dat is fout
    het werkt niet
    źle to zrobiłeś
    nie działa
    yanlış yaptın
    çalışmıyor
    👎
    `, 'bad')).toEqual([])
})

test('work to do and talk of other things leave him calm', () => {
  expect(wrong(`
    mach das gut
    ok
    gut
    ja gut
    ok gut mach weiter
    danke
    mach das wenn etwas falsch gemacht wurde ein Fenster kommt
    wenn ich etwas falsch gemacht habe sag Bescheid
    ich habe was falsch gemacht
    I did something wrong
    hast du alles gemacht?
    ist das gut gemacht?
    hast du was falsch gemacht?
    was ist falsch daran?
    schon gemacht
    füg auf git hub eine MIT license hinzu
    schreib "das ist falsch" auf den Knopf
    schreib den Text „gut gemacht“ in das Fenster
    wie lange dauert das bis sich das auto updated
    mach auch das er sich automatisch akualisiert
    warum heisst clawd clawd
    füge einen Test für falsche Eingaben hinzu
    Zeig eine Fehlermeldung bei falschem Passwort
    fix the wrong import in main.ts
    add a good error message
    why is the sky blue?
    does it work?
    rename bad_words to blocked
    > das ist falsch
    mach die Farbe schöner
    haz una página para mi perro
    écris un test
    `, undefined)).toEqual([])
  expect(moodOf('Bau mir eine Seite.\n```\n// das ist falsch\n```')).toBe(undefined)
  expect(moodOf('')).toBe(undefined)
  // A long task mentions much; how it begins still counts.
  const task = ' Bau eine Liste mit Namen und Bildern und sortiere sie nach Datum'.repeat(6)
  expect(moodOf(`${task}. Zeig dort das ist falsch an.`)).toBe(undefined)
  expect(moodOf(`Das hast du super gemacht! Jetzt weiter:${task}`)).toBe('good')
})

const FILE = 'C:/Users/x/.claude/clawd/sessions/s1.json'
const setting = (on: any) => {
  const files = new Map<string, string>()
  const key = (e: { path: string }) => e.path.replaceAll('\\', '/')
  const seen: any[] = []
  on('env.get', () => ({ value: 'C:/Users/x' }))
  on('session.id', () => ({ value: 's1' }))
  on('fs.write', (_: unknown, e: any) => (files.set(key(e), e.text), { value: undefined }))
  on('fs.exists', (_: unknown, e: any) => ({ value: files.has(key(e)) }))
  on('fs.read', (_: unknown, e: any) => ({ value: files.get(key(e)) ?? '' }))
  on('prompt.submit', (_: unknown, e: any) => (seen.push(e), { text: e.text }))
  on('turn.start', (_: unknown, e: any) => ({ turnId: e.turnId }))
  on('turn.complete', (_: unknown, e: any) => ({ text: e.answer }))

  return { files, seen, told: () => JSON.parse(files.get(FILE) ?? '{}') as { emote: string; nonce: number; working: boolean } }
}

test('blame makes him cry, praise makes him glad, and Claude reads not a word more', async ($, on) => {
  const clock = mock.clock(on, { now: 1_000_000 })
  const { files, seen, told } = setting(on)
  const say = async (text: string) => {
    await $.prompt.submit({ text } as never)
    await $.turn.start({ text, turnId: 't' })
    await clock.advance(50)
  }
  const done = async () => {
    await $.turn.complete({ answer: 'ok', durationMs: 10, isAborted: false, turnId: 't', reason: 'answer' } as never)
    await clock.advance(50)
  }
  await say('du hast was falsch gemacht')
  expect(told().emote).toBe('sad')
  expect(told().working).toBe(true)
  // A quick answer leaves him his tears.
  await done()
  expect(told().emote).toBe('sad')
  expect(told().working).toBe(false)
  await clock.advance(10_000)
  const glad = new Set<string>()
  for (let i = 0; i < 40; i++) {
    await say('das hast du gut gemacht')
    glad.add(told().emote)
    await clock.advance(5000)
  }
  expect([...glad].sort()).toEqual(['dance', 'flip', 'party'])
  // Switched off on the desktop: he does something else, or nothing of it.
  files.set('C:/Users/x/.claude/clawd/aus.txt', 'flip dance sad')
  await $.command.run({ command: 'clawd', args: '?' } as never)
  for (let i = 0; i < 10; i++) {
    await say('super gemacht')
    expect(told().emote).toBe('party')
    await clock.advance(5000)
  }
  await say('das ist falsch')
  expect(told().emote).toBe('stretch')
  await clock.advance(5000)
  // What another session or a finished task reports was not said by the person.
  await $.prompt.submit({ text: 'super gemacht', origin: { kind: 'peer' } } as never).catch(() => undefined)
  await clock.advance(50)
  expect(told().emote).toBe('stretch')
  // Everything else as before.
  await say('bau eine Seite')
  expect(told().emote).toBe('stretch')
  await clock.advance(5000)
  await done()
  expect(told().emote).toBe('happy')
  // The prompt went on as it was typed, with nothing beside it.
  expect(seen[0].text).toBe('du hast was falsch gemacht')
  expect(seen.every(e => e.context === undefined)).toBe(true)
})

test('he listens to the person, whatever the app calls them, and to nobody else', async ($, on) => {
  const clock = mock.clock(on, { now: 1_000_000 })
  const { told } = setting(on)
  const hears = async (origin: unknown) => {
    const before = told().nonce ?? 0
    await $.prompt.submit({ text: 'das ist falsch', origin } as never)
    await clock.advance(5000)

    return (told().nonce ?? 0) > before
  }
  // What a test hands in as the sender reaches the hook, or this test proves nothing.
  expect(await hears({ kind: 'peer' })).toBe(false)
  for (const kind of ['human', 'composer', 'bridge', 'sdk', 'unclassified', 'something-new']) expect(`${kind} ${await hears({ kind })}`).toBe(`${kind} true`)
  for (const kind of ['task-notification', 'scheduled-trigger', 'coordinator', 'channel']) expect(`${kind} ${await hears({ kind })}`).toBe(`${kind} false`)
  expect(await hears({ kind: 'plugin', name: 'clawd', asUser: true })).toBe(true)
  expect(await hears({ kind: 'plugin', name: 'other' })).toBe(false)
})
