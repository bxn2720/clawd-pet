// Whether an answer ends with a question to the person: "Shall I upload it?". Claude asks
// that way more often than with a dialog, and Clawd on the desktop would miss it.
// Read right here: no model is asked and nothing is sent.

const LIST = /^\s*([-*+•]|\d+[.)])\s/
const ASKS = /[?？]["'“”»«)\]*_`~\s\p{Extended_Pictographic}\u{fe0f}\u{200d}]*$/u

/** The question an answer ends with, plain and short; '' where it ends without one. */
export const questionIn = (answer: string) => {
  // What stands in code is not said to anyone.
  const lines = answer.replace(/```[\s\S]*?(```|$)/g, '\n').split('\n').map(line => line.trim()).filter(line => line !== '')
  // Its choices may stand below it as a list.
  let last = lines.length - 1
  if (last >= 0 && !ASKS.test(lines[last]!)) while (last >= 0 && LIST.test(lines[last]!)) last--
  const line = lines[last]
  if (line === undefined || !ASKS.test(line)) return ''
  const said = line
    .replace(LIST, '')
    .replace(/^[#>\s]+/, '')
    .replace(/!?\[([^\]]*)\]\([^)]*\)/g, '$1')
    .replace(/[*`]+/g, '')
    .trim()
  // Of a long paragraph the last sentence is the question.
  const short = said.length > 220 ? (said.split(/(?<=[.!?:])\s+/).pop() ?? said) : said

  return short.length > 220 ? `${short.slice(0, 219)}…` : short
}
