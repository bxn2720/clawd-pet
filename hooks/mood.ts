// Whether a message praises Claude or scolds it. Plain word patterns, looked up
// right here: no model is asked, nothing is sent and nothing is added to the prompt.

export type Mood = 'good' | 'bad'

/** Lower case, no accents; German umlauts written out, so that "schön" is not "schon". */
const fold = (text: string) =>
  text
    .normalize('NFC')
    .toLowerCase()
    .replaceAll('ä', 'ae')
    .replaceAll('ö', 'oe')
    .replaceAll('ü', 'ue')
    .replaceAll('ß', 'ss')
    .replaceAll('ł', 'l')
    .replaceAll('ı', 'i')
    .replaceAll('œ', 'oe')
    .normalize('NFD')
    .replace(/[\u0300-\u036f]/g, '')

// `~2` stands for up to two words of any kind between the others.
const patterns = (lines: string) =>
  lines
    .trim()
    .split('\n')
    .map(line => new RegExp(`\\b(?:${fold(line.trim()).replace(/~(\d) /g, '(?:[a-z0-9]+ ){0,$1}')})\\b`, 'g'))

const GOOD = patterns(`
(gut|super|toll|klasse|perfekt|geil|prima|nice|spitze|schön|stark|hammer|genial|cool|mega|krass|sauber|ordentlich) (gemacht|hinbekommen|hingekriegt|gelöst|umgesetzt|gebaut|programmiert)
(gute|super|tolle|klasse|starke|geile|saubere) (arbeit|leistung)|(guter|super|toller) job
gefällt mir|ich (liebe|feier|feiere) (es|das|dich|ihn)|du bist ~3 (beste|bester|super|toll|klasse|genial|geil|cool|spitze|schlau|krass|gut)
(das|es|jetzt|alles|sieht) (ist|sieht|funktioniert|klappt|läuft) ~2 (gut|super|toll|klasse|perfekt|geil|prima|nice|spitze|schön|stark|hammer|genial|cool|mega|krass)
(sieht|funktioniert|klappt|läuft) ~2 (super|toll|klasse|perfekt|geil|prima|spitze|genial|mega)( aus)?
(good|great|nice|excellent|awesome|amazing|perfect|fantastic|brilliant) (job|work|one)|well done
you ~1 (did|do|made) ~3 (well|great|good|perfectly|perfect|amazing)
(that|this|it|you|looks|works)( is| are| s| re| looks| look| works| work)? ~2 (great|perfect|perfectly|awesome|amazing|excellent|good|nice|the best|brilliant|fantastic|beautiful)
i (really |just )?love (it|this|that|you)|i like (it|this)
(buen|excelente|gran|perfecto) trabajo|bien hecho|(has|hiciste) ~3 (bien|genial|perfecto)|me (gusta|encanta)
(está|es|queda|quedó|funciona) ~1 (genial|perfecto|excelente|muy bien|increíble)
bien (joué|fait)|(bon|beau|excellent) travail|(tu as|t as) ~2 (bien|super bien|parfaitement) (fait|travaillé|géré)|j adore|(ça|cela) me plaît
c est ~2 (super|parfait|génial|excellent|top|très bien)|c est (vraiment )?pas mal
ben fatto|(ottimo|bel|buon) lavoro|hai ~3 (bene|benissimo)|mi piace|lo adoro|(è|funziona) ~1 (perfetto|ottimo|fantastico|benissimo|perfettamente)
bem feito|(bom|ótimo|excelente) trabalho|(fez|fizeste) ~3 (bem|ótimo|perfeito)|(gostei|adorei|amei)|(está|ficou) ~1 (perfeito|ótimo|excelente|incrível|muito bom)
(goed|super|top|netjes) (gedaan|gewerkt|gemaakt)|goed werk|bevalt me|(dat|dit|het) (is|ziet|werkt) ~2 (perfect|geweldig|super|top|mooi|heel goed)
(dobra|świetna) robota|(dobrze|świetnie) (to )?zrobi[a-z]+|zrobi[a-z]+ (to )?(dobrze|świetnie)|podoba mi się|jest ~1 (super|świetne|świetnie|idealne|idealnie|doskonałe)
(iyi|güzel|harika|mükemmel|süper) (iş|yaptın|yapmışsın|olmuş|oldu|çalışıyor)|aferin|beğendim|bayıldım|çok (güzel|iyi)
`)

const BAD = patterns(`
(falsch|schlecht|mies|scheiße|kacke|blöd|dumm|schlimm|kaputt|hässlich|unsauber) (gemacht|hinbekommen|gelöst|umgesetzt|gebaut|programmiert)
fehler gemacht|(mist|scheiße|müll|quatsch|blödsinn) (gebaut|gemacht)|enttäuscht
(das|es|alles|ist|sieht) (ist|war|sieht) ~3 (falsch|schlecht|mies|scheiße|kacke|blöd|dumm|schlimm|kaputt|hässlich|müll|mist|schrecklich|furchtbar|grottig|enttäuschend)
du bist ~2 (falsch|schlecht|mies|scheiße|kacke|blöd|dumm|nutzlos|unfähig)|ich hasse (es|das|dich)
you ~1 (did|do|made|got) ~3 (wrong|badly|poorly|a mistake|mistakes|terribly)
(that|this|it|you)( is| are| s| re| was| looks| look)? ~2 (wrong|bad|terrible|awful|broken|horrible|ugly|useless|stupid|garbage|trash)
(bad|terrible|awful|poor|horrible) (job|work)|messed (it |this |that )?up|i hate (it|this|that|you)
mal hecho|(has|hiciste) ~3 (mal|un error|errores)|(está|es) ~1 (mal|horrible|fatal|roto|incorrecto)
(mal|mauvais) (fait|travail)|(tu as|t as) ~2 (fait )?~2 (faux|une erreur|des erreurs)|c est ~1 (faux|nul|mauvais|mal|horrible|cassé|moche)
hai ~3 (male|sbagliato|un errore|errori)|è ~1 (sbagliato|orribile|brutto|rotto)|pessimo lavoro
mal feito|(fez|fizeste) ~3 (errado|mal|um erro|erros|besteira)|(está|ficou) ~1 (errado|ruim|horrível|péssimo|quebrado)
(fout|verkeerd|slecht) (gedaan|gemaakt)|(dat|dit|het) (is|ziet) ~2 (fout|slecht|verkeerd|lelijk|kapot)
źle (to )?zrobi[a-z]+|zrobi[a-z]+ ~2 (źle|błąd)|to (jest )?(źle|okropne|brzydkie)
(yanlış|hata|kötü) (yaptın|yaptınız|yapmışsın|olmuş|oldu)|kötü iş
`)

/** These say no themselves. */
const BROKEN = patterns(`
(funktioniert|klappt|geht|stimmt) ~3 nicht( mehr)?$
gefällt mir ~2 nicht
(doesn t|does not|didn t|did not|don t) work|not working|(don t|do not|didn t|did not) ~1 like
no funciona|(marche|fonctionne) (toujours )?pas|non funziona|não funciona|werkt ~1 niet$|nie działa|çalışmıyor|beğenmedim
`)

const set = (words: string) => new Set(fold(words.trim()).split(/\s+/))
/** Enough as the whole message. */
const GOOD_WORDS = set(`super toll klasse perfekt geil prima nice spitze genial cool mega krass hammer stark bravo wow
  great perfect awesome amazing excellent brilliant fantastic genial perfecto excelente increíble parfait génial perfetto ottimo
  fantastico perfeito ótimo incrível geweldig świetnie super idealnie harika mükemmel süper aferin top`)
const BAD_WORDS = set(`falsch schlecht mies scheiße kacke mist müll schrecklich furchtbar wrong bad terrible awful horrible
  faux nul sbagliato errado péssimo ruim fout slecht verkeerd źle okropne yanlış kötü incorrecto`)
/** These only with a "very", or with a "not": alone they are a yes. */
const GOOD_WEAK = set('gut schön good bien bene bem goed mooi dobrze iyi güzel')
const VERY = set('sehr richtig echt voll total wirklich mega so ganz very really so muy très vraiment molto davvero muito heel erg bardzo çok')
const FILL = set(`ok okay ja jo yes yeah oh boah wow danke dir vielen dank thanks thank you claude clawd das ist war es alter bro
  digga nein no nope non nee nie hayır that this it is s was gracias merci grazie obrigado bedankt dzięki teşekkürler c est`)
const NOT = /\b(nicht|nichts|nie|kein|keine|keinen|not|t|never|nothing|no|nada|pas|rien|non|niente|nao|niet|niets|geen|nie|nic|degil)\b/

/** Said about something that may be, or about the person: no judgement of Claude. */
const MAYBE = /\b(wenn|falls|ob|sobald|if|whether|when|unless|cuando|quand|se|quando|als|jesli|jezeli|gdy|eger)\b/
const SELF = /^(aber |und |but |and )?(ich|wir|i|we) (hab|habe|haben|have|ve|did|made|messed|got) /
/** A question judges nothing, but "why did you do that wrong?" does. */
const WHY = /^(\w+ )?(warum|wieso|weshalb|why|por que|pourquoi|perche|waarom|dlaczego|neden)\b/

const judge = (clause: string): Mood | undefined => {
  let at = -1
  let mood: Mood | undefined
  const look = (list: RegExp[], says: Mood, turns: boolean) => {
    for (const pattern of list) {
      for (const hit of clause.matchAll(pattern)) {
        const end = hit.index! + hit[0].length
        // "Not" in it, or up to two words before: it says the opposite.
        const near = clause.slice(0, hit.index).trim().split(' ').slice(-2).join(' ')
        const isTurned = turns && NOT.test(`${near} ${hit[0]}`) && !/^c est (vraiment )?pas mal/.test(hit[0])
        if (end > at) [at, mood] = [end, isTurned ? (says === 'good' ? 'bad' : 'good') : says]
      }
    }
  }
  look(GOOD, 'good', true)
  look(BAD, 'bad', true)
  look(BROKEN, 'bad', false)
  if (mood !== undefined) return mood

  // A word or three, and nothing else in it.
  const words = clause.split(' ')
  const isNot = NOT.test(clause.replace(/^(no|non|nie|nein|nope|nee) /, ''))
  const isVery = words.some(word => VERY.has(word))
  const good = words.filter(word => GOOD_WORDS.has(word) || (GOOD_WEAK.has(word) && (isVery || isNot))).length
  const bad = words.filter(word => BAD_WORDS.has(word)).length
  const rest = words.filter(word => ![GOOD_WORDS, GOOD_WEAK, BAD_WORDS, VERY, FILL].some(known => known.has(word)) && !NOT.test(word))
  if (words.length > 6 || rest.length > 0 || good > 0 === bad > 0) return undefined

  return good > 0 !== isNot ? 'good' : 'bad'
}

export const moodOf = (message: string): Mood | undefined => {
  // What is quoted, pasted or code was not said to Claude.
  const said = message
    .slice(0, 4000)
    .replace(/```[\s\S]*?(```|$)/g, '\n')
    .replace(/<(\w+)[^>]*>[\s\S]*?<\/\1>/g, '\n')
    .replace(/`[^`\n]*`|https?:\/\/\S+|"[^"\n]*"|„[^“”"\n]*[“”"]|“[^”\n]*”|«[^»\n]*»/g, ' x ')
    .replace(/^\s*>.*$/gm, '')
  const parts = (said.match(/[^.!?;:,\n]+[.!?;:,\n]*/g) ?? []).flatMap(part => part.split(/\s(?=(?:aber|but|pero|mais|ma|mas|maar|ale|ama)\s)/i))
  // A long message is work to do: only how it begins says how the last one went.
  const isLong = said.split(/\s+/).length > 45
  let mood: Mood | undefined
  let words = 0
  for (const part of parts) {
    words += part.trim().split(/\s+/).length
    if (isLong && words > 15) break
    const clause = fold(part).replace(/[^a-z0-9]+/g, ' ').trim()
    if (clause === '' || MAYBE.test(clause) || SELF.test(clause) || (part.includes('?') && !WHY.test(clause))) continue
    mood = judge(clause) ?? mood
  }
  if (mood !== undefined || isLong) return mood
  if (/[👎😡🤬😠]/u.test(said)) return 'bad'

  return /[👍👏🎉🥳😍🤩🔥💯]|❤/u.test(said) ? 'good' : undefined
}
