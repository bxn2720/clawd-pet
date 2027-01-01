export type Work = 'think' | 'code' | 'search'

/** What the hooks tell Clawd: each new `nonce` plays `emote`, each new `activity` wakes him. */
export type Show = {
  emote: string
  nonce: number
  activity: number
  work: Work
  /** When Claude began to code in this turn, or 0. */
  codeSince?: number
  /** True where he shall not do the same as the one on the desktop while coding. */
  isOwn?: boolean
  /** True where the person wants him on the desktop alone. */
  isAway?: boolean
  /** His colour as "#D97757"; none is his own orange. */
  color?: string
  /** What he wears, as "crown shades". */
  wear?: string
  /** The emotes switched off, as "code sad". */
  off?: string
  /** Who comes along with him, as "ladybug bee". */
  friends?: string
  /** The person's own Minecraft figure, as desktop/Steve.cs wrote it: four pictures, a line each. */
  figure?: string
  /** How many seconds lie between two emotes of his own, as "60 295"; "0 0" is never. */
  lively?: string
  /** How many pictures a second he moves with. */
  fps?: number
  /** True on his birthday and on the person's: he wears a party hat. */
  isBirthday?: boolean
}

declare module 'claude-code' {
  interface PluginState {
    clawd: { show: Show }
  }
}
