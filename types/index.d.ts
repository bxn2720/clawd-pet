export type Work = 'think' | 'code' | 'search'

/** What the hooks tell Clawd: each new `nonce` plays `emote`, each new `activity` wakes him. */
export type Show = {
  emote: string
  nonce: number
  activity: number
  work: Work
  /** True where the person wants him on the desktop alone. */
  isAway?: boolean
  /** His colour as "#D97757"; none is his own orange. */
  color?: string
  /** The emotes switched off, as "code sad". */
  off?: string
}

declare module 'claude-code' {
  interface PluginState {
    clawd: { show: Show }
  }
}
