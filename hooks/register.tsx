import { atom, read, update } from 'claude-code'
import type { EngineInterface, Register } from 'claude-code'

import type { Show, Work } from '../types'
import { asking } from './ask'
import { moodOf } from './mood'
import { birthdays } from './day'
import { COLORS, DESK, EMOTES, FRIENDS, LANGUAGES, PLACES, TEXTS, WEAR, WISHES, dressed, emoteOf, joined, wordsIn } from './texts'
import type { Language } from './texts'
import { questionIn } from './wait'

const FIRST: Show = { emote: 'wave', nonce: 0, activity: 0, work: 'think' }
const show = atom({ plugin: 'clawd', key: 'show' } as const, FIRST)

const SEARCHES = /^(Read|Grep|Glob|WebSearch|WebFetch|ToolSearch|LSP)$|search|fetch|read|find|list|get_/i

const CODES = /^(Edit|MultiEdit|Write|NotebookEdit|Bash|PowerShell)$/

const play = ($: EngineInterface, emote: string) =>
  update($, show, s => ({ ...s, emote, nonce: s.nonce + 1 }))
const doing = ($: EngineInterface, work: Work) =>
  update($, show, s => (s.work === work ? s : { ...s, work }))
/** Since when he codes in this turn, once he does; both Clawds count from there. */
const coding = async ($: EngineInterface) => {
  const before = (await read($, show)).codeSince ?? 0
  const codeSince = before > 0 ? before : await $.clock.now()
  if (before === 0) await update($, show, s => ({ ...s, codeSince }))

  return codeSince
}
/** The turn is over, or a new one begins. */
const rested = ($: EngineInterface) => update($, show, s => ((s.codeSince ?? 0) === 0 ? s : { ...s, codeSince: 0 }))


// ---- the line to Clawd on the desktop: he reads one small file for each
// session, and leaves the answer to a question in another.

type Told = {
  working: boolean
  work: Work
  codeSince: number
  permission: boolean
  emote: string
  nonce: number
  ask: { id: string; questions: readonly unknown[] } | null
  /** The question an answer ended with, until the person writes again. */
  wait: { text: string; at: number } | null
}
const told: Told = { working: false, work: 'think', codeSince: 0, permission: false, emote: '', nonce: 0, ask: null, wait: null }
let root: string | undefined
let file: string | undefined
let writing: Promise<unknown> = Promise.resolve()

let language: Language = 'en'

/** Finds the folder shared with the desktop; false where there is no home. */
const find = async ($: EngineInterface) => {
  if (root !== undefined) return true
  const home = (await $.env.get('USERPROFILE')) ?? (await $.env.get('HOME'))
  if (home === undefined) return false
  root = `${home}/.claude/clawd`

  return true
}

/** The language Clawd speaks on the desktop; without him there, the computer's own. */
const listen = async ($: EngineInterface) => {
  let code = ''
  try {
    const path = (await find($)) ? `${root}/sprache.txt` : ''
    if (path !== '' && (await $.fs.exists(path))) code = (await $.fs.read(path)).trim().split(' ').pop() ?? ''
    else code = Intl.DateTimeFormat().resolvedOptions().locale.slice(0, 2)
  } catch {
    // English it is.
  }
  language = LANGUAGES.find(known => known === code) ?? 'en'
}

const write = async ($: EngineInterface) => {
  if (file === undefined) {
    if (!(await find($))) return
    file = `${root}/sessions/${await $.session.id()}.json`
  }
  await $.fs.write(file, JSON.stringify({ ...told, at: await $.clock.now() }))
}

/** Writes what changed, one write after the other; never holds or fails a hook. */
const tell = ($: EngineInterface, change: Partial<Told> = {}) => {
  Object.assign(told, change)
  writing = writing.then(() => write($)).catch(() => undefined)
}

/** The answers left for question `id`, taken away as they are read. */
const take = async ($: EngineInterface, id: string): Promise<Record<string, string> | undefined> => {
  const path = `${root}/answers/${id}.json`
  if (root === undefined || !(await $.fs.exists(path))) return undefined
  const left = JSON.parse(await $.fs.read(path)) as { id: string; answers: Record<string, string> }
  await $.fs.remove(path)

  return left.id === id ? left.answers : undefined
}

const ORANGE = '#D97757'
/** What each of his own colours becomes; `Dye` in the desktop's Pet.cs does the same. */
const skin = (color = ORANGE): Record<string, string> => {
  const c = parseInt(color.slice(1), 16)
  const rgb = [c >> 16, (c >> 8) & 255, c & 255] as const
  const mix = (...by: number[]) =>
    '#' + rgb.map((n, i) => Math.floor(n * by[i]! + 0.5).toString(16).padStart(2, '0')).join('').toUpperCase()
  const isDark = 0.299 * rgb[0] + 0.587 * rgb[1] + 0.114 * rgb[2] < 80

  return {
    [ORANGE]: mix(1, 1, 1),
    '#B65F43': mix(0.84, 0.8, 0.77),
    '#CC6B4C': mix(0.94, 0.9, 0.87),
    '#17130F': isDark ? '#F5F1E8' : '#17130F',
    '#6E2F22': isDark ? '#B0655A' : mix(0.507, 0.395, 0.39),
  }
}

/** Once on the day itself, in the first session that sees it. */
const congratulate = async ($: EngineInterface, today: ReturnType<typeof birthdays>) => {
  if (today.length === 0) return
  const date = new Date(await $.clock.now()).toDateString()
  const path = `${root}/gratuliertapp.txt`
  const told = (await $.fs.exists(path)) ? (await $.fs.read(path)).split('\n') : []
  const next = today.find(day => told[0] !== date || !told.includes(`${day.who} ${day.name}`))
  if (next === undefined) return
  await $.fs.write(path, [date, ...(told[0] === date ? told.slice(1) : []), `${next.who} ${next.name}`].join('\n'))
  const say = WISHES[language]
  await $.ui.toast(next.who === 'name' ? say.name.replace('{0}', next.name) : say[next.who])
  await play($, 'cake')
}

let isPlacing = false
/** Where the person wants him, in which colour and clothes, and what he shall not do: the desktop's window and `/clawd` write the same files. */
/** Four pictures of the person's Minecraft figure, each its rows of colours. */
const FIGURE = /^(?:(?:[0-9A-F]{6}|\.{6}|\/){1,400}(?:\n|$)){4}$/

const place = async ($: EngineInterface) => {
  if (isPlacing) return
  isPlacing = true
  try {
    if (!(await find($))) return
    const note = async (name: string) => ((await $.fs.exists(`${root}/${name}.txt`)) ? (await $.fs.read(`${root}/${name}.txt`)).trim() : '')
    const isAway = (await note('ort')) === 'desktop'
    const left = (await note('farbe')).toUpperCase() || ORANGE
    const isOwn = (await note('gleich')) === 'off'
    const [muted, worn, along, pace, frames, days] = [await note('aus'), await note('kleidung'), await note('begleiter'), await note('lebhaft'), await note('fps'), await note('geburtstage')]
    const today = birthdays(days, new Date(await $.clock.now()))
    const friends = along.split(' ').filter(id => id in FRIENDS).slice(0, 3).join(' ')
    const drawn = friends.split(' ').includes('skin') ? (await note('skin')).replaceAll('\r', '') : ''
    await update($, show, s => {
      const now: Show = {
        ...s,
        isAway,
        isOwn,
        color: /^#[0-9A-F]{6}$/.test(left) ? left : (s.color ?? ORANGE),
        off: /^[a-z ]*$/.test(muted) ? muted : (s.off ?? ''),
        wear: /^[a-z ]*$/.test(worn) ? worn : (s.wear ?? ''),
        friends,
        figure: FIGURE.test(drawn) ? drawn : '',
        lively: /^\d{1,4} \d{1,4}$/.test(pace) ? pace : '',
        fps: Number(/^\d{2,3}$/.exec(frames)?.[0] ?? 60),
        isBirthday: today.some(day => day.who !== 'name'),
      }

      return JSON.stringify(now) === JSON.stringify(s) ? s : now
    })
    await congratulate($, today)
  } catch {
    // Half written: the next look has it whole.
  } finally {
    isPlacing = false
  }
}

const PROGRAM = 'https://github.com/bxn2720/clawd-pet/raw/main/desktop/Clawd.exe'

/** Starts Clawd on the desktop; one who runs already sees to it that he stays the only one. False where there is none. */
const start = async ($: EngineInterface) => {
  if ((await $.env.get('OS')) !== 'Windows_NT') return false
  const known = `${root}/programm.txt`
  const last = (await $.fs.exists(known)) ? (await $.fs.read(known)).trim() : ''
  // Where he ran last, the place he moves to, and the one that came with the mod.
  for (const path of [last, `${root}/Clawd.exe`, `${$.plugin.root}/desktop/Clawd.exe`]) {
    if (!/[\\/]Clawd\.exe$/i.test(path) || !(await $.fs.exists(path))) continue
    // By way of the Explorer, so that he does not end together with Claude. It
    // answers 1 also when all is well.
    await $.process.run(['explorer.exe', path.replaceAll('/', '\\')], { timeoutMs: 10_000 })

    return true
  }

  return false
}

let isHearing = false
/** A prompt the person typed at Clawd on the desktop, for this session. */
const hear = async ($: EngineInterface) => {
  if (root === undefined || isHearing) return
  isHearing = true
  try {
    const path = `${root}/prompts/${await $.session.id()}.json`
    if (!(await $.fs.exists(path))) return
    const left = JSON.parse(await $.fs.read(path)) as { text?: unknown; at?: unknown }
    await $.fs.remove(path)
    // One left lying from an earlier day is not sent any more.
    const isNew = typeof left.at === 'number' && (await $.clock.now()) - left.at < 120_000
    if (isNew && typeof left.text === 'string' && left.text.trim() !== '') {
      void $.prompt.submit({ text: left.text, asUser: true }).catch(() => undefined)
    }
  } catch {
    // Half written: the next look has it whole.
  } finally {
    isHearing = false
  }
}

let moodAt = 0
/** The work that goes on now was asked for with blame: no confetti at its end. */
let isScolded = false
/** Sent by a program or another session. Whatever else there is counts as the person: the
 *  Claude app calls them "human", the terminal "composer", and a new name must not deafen him. */
const FOREIGN = new Set(['task-notification', 'scheduled-trigger', 'peer', 'peer-send-message', 'projects-relay', 'channel', 'coordinator', 'observer', 'observer-activity', 'auto-continuation'])
const isForeign = (origin: { kind: string; asUser?: boolean } | undefined) =>
  origin !== undefined && (origin.kind === 'plugin' ? origin.asUser !== true : FOREIGN.has(origin.kind))

/** Praise or blame came a moment ago, and he still shows it. */
const isMoved = async ($: EngineInterface) => moodAt > 0 && (await $.clock.now()) - moodAt < 4500

export const register: Register = (on, options) => {
  const sleepAfter = Number(options.sleepMinutes ?? 2) * 60_000
  const ratio = Number(options.cellRatio ?? 2.2)
  let tools = 0
  let pingedAt = 0

  on('session.start', async ($, e, next) => {
    tell($)
    // A sign of life, so a session that broke off stops counting and one that is
    // here can be written to from the desktop.
    $.clock.every(30_000, () => tell($))
    $.clock.every(1000, () => hear($))
    $.clock.every(1000, () => place($))
    await place($)
    await listen($)
    await $.command.register({
      name: 'clawd',
      description: TEXTS[language].about,
      argumentHint: `[app | desktop | both | ${wordsIn(EMOTES, language).split(', ').slice(0, 4).join(' | ')} ...]`,
      immediate: true,
    })

    return next(e)
  })

  on('command.run', { command: 'clawd' }, async ($, e) => {
    const word = e.args.trim().toLowerCase()
    await listen($)
    const say = TEXTS[language]
    const where = emoteOf(PLACES, word) as 'app' | 'desktop' | 'both' | undefined
    if (where !== undefined && (await find($))) {
      await $.fs.write(`${root}/ort.txt`, where)
      await place($)

      const isHere = where === 'app' || (await start($).catch(() => false))

      return { text: isHere ? say[where] : `${say[where]} ${say.lost}: ${PROGRAM}` }
    }
    const color = /^#[0-9a-f]{6}$/.test(word) ? word.toUpperCase() : emoteOf(COLORS, word)
    if (color !== undefined && (await find($))) {
      await $.fs.write(`${root}/farbe.txt`, color)
      await place($)

      return { text: `Clawd: ${word}` }
    }
    const piece = emoteOf(WEAR, word)
    if (piece !== undefined && (await find($))) {
      await place($)
      const worn = ((await read($, show)).wear ?? '').split(' ').filter(id => id in WEAR)
      const now = dressed(worn, piece)
      await $.fs.write(`${root}/kleidung.txt`, now.join(' '))
      await place($)

      return { text: now.includes(piece) ? `Clawd: ${word}` : piece === 'undress' ? `Clawd: ${say.bare}` : `${say.bare}: ${word}` }
    }
    const friend = emoteOf(FRIENDS, word)
    if (friend !== undefined && (await find($))) {
      if (friend === 'skin' && !(await $.fs.exists(`${root}/skin.txt`))) return { text: say.noSkin }
      await place($)
      const now = joined(((await read($, show)).friends ?? '').split(' ').filter(Boolean), friend)
      await $.fs.write(`${root}/begleiter.txt`, now.join(' '))
      await place($)

      return { text: `Clawd ${now.includes(friend) ? '+' : '−'} ${word}` }
    }
    const atDesk = emoteOf(DESK, word)
    const does = atDesk ?? (word === '' ? 'flip' : emoteOf(EMOTES, word))
    await place($)
    if (does !== undefined && ` ${(await read($, show)).off ?? ''} `.includes(` ${does === 'sleep' ? 'yawn' : does} `)) {
      return { text: `${say.off}: ${word || 'backflip'}` }
    }
    if (atDesk !== undefined) {
      tell($, { emote: atDesk, nonce: told.nonce + 1 })

      return { text: `${say.desk}: ${word}` }
    }
    const emote = word === '' ? 'flip' : emoteOf(EMOTES, word)
    if (emote === undefined) {
      return { text: `${say.unknown}: ${wordsIn(EMOTES, language)}. ${say.deskOnly}: ${wordsIn(DESK, language)}. ${wordsIn(PLACES, language).replaceAll(', ', ' | ')}. ${wordsIn(WEAR, language).replaceAll(', ', ' | ')}. ${wordsIn(FRIENDS, language).replaceAll(', ', ' | ')}. ${wordsIn(COLORS, language).replaceAll(', ', ' | ')}` }
    }
    await play($, emote)
    tell($, { emote, nonce: told.nonce + 1 })

    return { text: `Clawd: ${word || 'backflip'}` }
  })

  // Typing wakes him. One write in a while is enough, not one for each key.
  on('prompt.change', async ($, e, next) => {
    const now = await $.clock.now()
    if (now - pingedAt > 10_000) {
      pingedAt = now
      await update($, show, s => ({ ...s, activity: s.activity + 1 }))
    }

    return next(e)
  })

  // Praise makes him happy, blame makes him cry. The words are looked up on this
  // PC and the prompt goes on as it came: no token is spent on it.
  on('prompt.submit', async ($, e, next) => {
    if (!isForeign(e.origin) && e.command === undefined && e.isMeta !== true) {
      try {
        const mood = moodOf(e.text)
        isScolded = mood === 'bad'
        if (mood !== undefined) {
          const off = ` ${(await read($, show)).off ?? ''} `
          const can = { good: ['flip', 'dance', 'party'], bad: ['sad'], joke: ['happy'] }[mood].filter(name => !off.includes(` ${name} `))
          const emote = can[Math.floor(Math.random() * can.length)]
          if (emote !== undefined) {
            moodAt = await $.clock.now()
            await play($, emote)
            tell($, { emote, nonce: told.nonce + 1 })
          }
        }
      } catch {
        // He misses it; the prompt never waits for him.
      }
    }

    return next(e)
  })

  on('turn.start', async ($, e, next) => {
    if (e.agentId === undefined) {
      tools = 0
      await doing($, 'think')
      await rested($)
      // A prompt was sent: a short stretch first, then the three dots.
      // After praise or blame he shows how he feels instead.
      if (e.text.trim() !== '' && !(await isMoved($))) {
        await play($, 'stretch')
        tell($, { wait: null, working: true, work: 'think', codeSince: 0, emote: 'stretch', nonce: told.nonce + 1 })
      } else tell($, { wait: null, working: true, work: 'think', codeSince: 0 })
    }

    return next(e)
  })

  on('tool.call', async ($, e, next) => {
    tools += 1
    // The laptop is for code and commands alone; any other tool changes nothing.
    const tool = String(e.tool)
    const work = CODES.test(tool) ? 'code' : SEARCHES.test(tool) ? 'search' : told.work
    await doing($, work)
    const codeSince = work === 'code' ? await coding($) : told.codeSince
    if (told.work !== work || told.codeSince !== codeSince) tell($, { work, codeSince })

    return next(e)
  })

  // A question shows in Claude and at Clawd on the desktop; the first answer counts.
  on('tool.call', { tool: 'AskUserQuestion' }, async ($, e, next) => {
    await listen($)
    const id = e.tool_use_id
    let stop = () => {}
    const atDesk = new Promise<Record<string, string>>(resolve => {
      let isLooking = false
      const timer = $.clock.every(400, async () => {
        if (isLooking) return
        isLooking = true
        const answers = await take($, id).catch(() => undefined)
        isLooking = false
        if (answers !== undefined) resolve(answers)
      })
      stop = () => timer.cancel()
    })
    tell($, { ask: { id, questions: e.questions } })
    try {
      const inClaude = next(e)
      const first = await Promise.race([inClaude.then(ran => ({ ran })), atDesk.then(answers => ({ answers }))])
      if ('ran' in first) return first.ran
      inClaude.catch(() => undefined)

      return { result: { questions: e.questions, answers: first.answers } }
    } finally {
      stop()
      if (told.ask?.id === id) tell($, { ask: null })
    }
  })

  // A permission is given in Claude alone: Clawd only says that one is due.
  on('session.state', ($, e, next) => {
    const permission = e.status === 'waiting' && e.waitingFor === 'permission prompt'
    if (permission !== told.permission) tell($, { permission })

    return next(e)
  })

  on('session.end', async ($, e, next) => {
    await writing
    if (file !== undefined) await $.fs.remove(file).catch(() => undefined)
    // After a /clear the session goes on under a new id.
    file = undefined
    told.wait = null

    return next(e)
  })

  // A task done is confetti, a plain answer a little hop.
  on('turn.complete', async ($, e, next) => {
    if (e.agentId === undefined) {
      const isTask = tools > 0 || e.durationMs > 60_000
      // Blamed, he is glad once it is put right, and a mere answer changes nothing.
      const glad = isTask && !isScolded ? 'party' : 'happy'
      const emote = { answer: glad, aborted: 'startle', refusal: 'sad', error: 'sad' }[e.reason]
      // A quick answer does not dry his tears at once.
      const isStill = e.reason === 'answer' && ((isScolded && !isTask) || (await isMoved($)))
      isScolded = false
      if (!isStill) await play($, emote)
      await rested($)
      const text = e.reason === 'answer' ? questionIn(e.answer) : ''
      const wait = text === '' ? null : { text, at: await $.clock.now() }
      tell($, { codeSince: 0, ...(isStill ? {} : { emote, nonce: told.nonce + 1 }), working: false, permission: false, ask: null, wait })
    }

    return next(e)
  })

  on('ui.render', { component: 'BesidePrompt' }, async ($, e, next) => {
    // The terminal places whole cells only, too coarse for his pixels.
    if (e.surface !== 'desktop') {
      return next(e)
    }
    const columns = Math.min(80, Math.floor(e.props.floatColumns))
    const rows = Math.min(14, Math.floor(e.props.floatRows))
    if (columns < 20 || rows < 6) {
      return next(e)
    }
    const { emote, nonce, activity, work, codeSince, isAway, isOwn, color, wear, off, friends, figure, lively, fps, isBirthday } = await read($, show)
    if (isAway) {
      return next(e)
    }
    const { Box, Client } = $.ui.resolve(e)

    return (
      <Box width={0} height={1}>
        <Box position="absolute" anchor="above" right={0} width={columns} height={rows}>
          <Client
            key="clawd"
            module="./clawd.js"
            width={columns}
            height={rows}
            props={{
              emote,
              nonce,
              activity,
              work,
              codeSince: codeSince ?? 0,
              isOwn: isOwn ?? false,
              skin: skin(color),
              wear: wear ?? '',
              off: off ?? '',
              friends: friends ?? '',
              figure: figure ?? '',
              lively: lively ?? '',
              fps: fps ?? 60,
              isBirthday: isBirthday ?? false,
              isWorking: e.props.isWorking,
              sleepAfter,
              ratio,
              columns,
              rows,
            }}
          />
        </Box>
      </Box>
    )
  })

  // The room beside the prompt is gone while Claude asks, so he moves up onto
  // the question itself. The answer stays the engine's own dialog.
  on('ui.render', { component: 'AskUserQuestion' }, async ($, e, next) => {
    if (e.surface !== 'desktop') {
      return next(e)
    }
    const { isAway, color, wear } = await read($, show)
    if (isAway) {
      return next(e)
    }
    const { Box, Svg, Text } = $.ui.resolve(e)
    const count = e.props.questions.length
    const say = TEXTS[language]
    const asks = asking(skin(color), (wear ?? '').split(' ').filter(id => id in WEAR))

    return (
      <Box flexDirection="column">
        <Box flexDirection="row" alignItems="center" gap={1}>
          <Svg source={asks.source} alt={say.alt} width={84} height={asks.height} />
          <Box flexDirection="column" borderStyle="round" borderColor="#D97757" paddingX={1}>
            <Text bold>{count > 1 ? say.many.replace('{0}', String(count)) : say.one}</Text>
            <Text dimColor>{say.pick}</Text>
          </Box>
        </Box>
        {await next(e)}
      </Box>
    )
  })
}
