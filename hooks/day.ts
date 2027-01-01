// Whose birthday it is. The desktop's window writes the days down, one a line: "03-09 you",
// "06-24 clawd" and "12-01 name Anna".

export type Birthday = { who: 'you' | 'clawd' | 'name'; name: string }

/** Who has birthday on `date`, the person first; who was born on a leap day has it on the 28th in other years. */
export const birthdays = (text: string, date: Date): Birthday[] => {
  const year = date.getFullYear()
  const isLeap = new Date(year, 1, 29).getMonth() === 1
  const order = ['you', 'clawd', 'name']

  return text
    .split('\n')
    .map(line => /^(\d\d)-(\d\d) (you|clawd|name (.{1,40}))$/.exec(line.trim()))
    .filter(found => found !== null)
    .filter(([, month, day]) => Number(month) === date.getMonth() + 1 && (Number(day) === date.getDate() || (!isLeap && month === '02' && day === '29' && date.getDate() === 28)))
    .map(([, , , who, name]): Birthday => ({ who: name === undefined ? (who as 'you' | 'clawd') : 'name', name: name?.trim() ?? '' }))
    .sort((a, b) => order.indexOf(a.who) - order.indexOf(b.who))
}
