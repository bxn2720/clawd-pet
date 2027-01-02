// Whether a message praises Claude or scolds it. Plain word patterns, looked up
// right here: no model is asked, nothing is sent and nothing is added to the prompt.

/** `joke`: it was not meant like that, so he may be glad again. */
export type Mood = 'good' | 'bad' | 'joke'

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
(gut|super|toll|klasse|perfekt|geil|prima|nice|spitze|schön|stark|hammer|genial|cool|mega|krass|sauber|ordentlich|richtig|korrekt) (gemacht|hinbekommen|hingekriegt|gelöst|umgesetzt|gebaut|programmiert)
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
du ~3 falsch verstanden|^(nein |nee |ne |no |nope )?(falsch|wrong) (das|es|die|der|du|it|that|the) |du liegst ~2 falsch|du irrst dich|du hast dich ~2 (geirrt|vertan|verrechnet|verguckt)|du hast ~4 (vergessen|übersehen)
(das|es|da) (ist|is|war) ~2 (ein|dein) ~1 fehler
(du hast|das ist|das war|das sind) ~3 falsche[nrs]?|^(die |der |das |den )?falsche[nrs]? [a-z]+$
you (forgot|missed|misunderstood|re mistaken)|you ~3 the wrong|^(the )?wrong [a-z]+$|(that|this|it)( is| s| was) ~1 (a|your) (mistake|bug|error)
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

/** The same of anything there is: "the time was wrong", "die Farben sind super". */
const GOOD_ABOUT = patterns(`
(ist|is|war|sind|waren|sieht|sehen|wirkt|klingt) ~3 (super|toll|klasse|perfekt|geil|prima|nice|spitze|genial|cool|mega|krass|korrekt)
(ist|is|war|sind|waren) ~3 richtig( so| jetzt)?$|(genau|so|jetzt) richtig( so| jetzt)?$|[a-z0-9]+ stimmt( es| das| alles)?( jetzt| so| genau| wieder)?$|hat ~2 (funktioniert|geklappt)$|du hast ~2 recht$
(is|are|was|were|s|re|looks|look) ~2 (right( now| this time)?$|correct|perfect|awesome|amazing|excellent|great|brilliant|fantastic)
(es|está|son|están|era) ~1 (correcto|correcta|correctos|correctas|perfecto|perfecta|genial|excelente)
(est|sont|était) ~2 (correct|correcte|corrects|correctes|juste|parfait|parfaite|parfaits|parfaites|super|génial|géniale)
(è|sono|era) ~1 (corretto|corretta|corretti|corrette|giusto|giusta|giusti|giuste|perfetto|perfetta)
(é|está|estão|são|ficou|era) ~1 (certo|certa|certos|certas|correto|correta|corretos|corretas|perfeito|perfeita)
(is|was|zijn|waren) ~2 (juist|correct|perfect|geweldig)|[a-z0-9]+ klopt( nu| weer)?$
(jest|są|był|była|było) ~1 (poprawne|poprawna|poprawny|dobre|dobra|dobry|idealne|idealna|idealny)
[a-z0-9]+ (doğru|mükemmel|harika)( oldu| olmuş)?$
`)
const BAD_ABOUT = patterns(`
(ist|is|war|sind|waren|bleibt|sieht|sehen|wirkt|klingt) ~3 (falsch|inkorrekt|schlecht|mies|scheiße|kacke|blöd|dumm|kaputt|hässlich|müll|mist|schrecklich|furchtbar|grottig|enttäuschend)
(is|are|was|were|s|re|looks|look) ~2 (wrong|incorrect|terrible|awful|broken|horrible|ugly|useless|garbage)
(es|está|son|están|era) ~1 (incorrecto|incorrecta|incorrectos|incorrectas|horrible|horribles|fatal|roto|rota|falso|falsa)|(está|están) ~1 mal
(est|sont|était) ~2 (faux|fausse|fausses|incorrect|incorrecte|nul|nulle|horrible|cassé|cassée|moche)
(è|sono|era) ~1 (sbagliato|sbagliata|sbagliati|sbagliate|scorretto|scorretta|orribile|brutto|brutta|rotto|rotta)
(é|está|estão|são|ficou|era) ~1 (errado|errada|errados|erradas|incorreto|incorreta|ruim|horrível|péssimo|péssima)
(is|was|zijn|waren) ~2 (fout|verkeerd|onjuist|slecht|lelijk|kapot)
(jest|są|był|była|było) ~1 (błędne|błędna|błędny|zły|zła|złe|niepoprawne|niepoprawna|niepoprawny|okropne|brzydkie)
[a-z0-9]+ (yanlış|hatalı)( oldu| olmuş)?$
`)
/** Asked, ordered, or said of the person's own things: nothing about Claude's work. */
const OTHER = new RegExp(
  fold(`^(was|welche[rsmn]?|wer|wo|wie|what|which|who|how|where|qué|cuál|que|quoi|quel|quelle|cosa|quale|qual|wat|welke|co|który|hangi|weil|dass|damit|so dass|because|so that
    |(und |and |dann |then |bitte |please )?(zeig|zeige|schreib|schreibe|sag|sage|mach|mache|bau|baue|füg|füge|gib|nenn|lass|setz|setze|show|write|say|print|add|make|put|let|set|muestra|escribe|affiche|écris|mostra|scrivi|escreve|toon|schrijf|pokaż|napisz))\\b
    |\\b(mein|meine|meiner|meinem|meinen|unser|unsere|my|our|mis|mio|mia|mon|mes|meu|minha|mijn|moj|moja|moje|benim|wir|we|bin|am)\\b`).replace(/\n\s*/g, ''),
)

/** "Only joking", and nothing else. */
const JOKE = new RegExp(
  fold(`^((nein|nee|ne|no|nope|haha|hahaha|lol|ok|das|es|war|ist|nur|doch|bloß|ein|kleiner|kleines|ich mach|ich mache|was|just|only|it|that|s|a|i|m|im|es|era|una|c|est|était|une|je|è|uno|stavo|foi|uma|estou|tô|was|maar|een|to|był|tylko) )*
    (spaß|spässle|späßchen|scherz|witz|joke|joking|kidding|broma|bromeando|blague|rigole|plaisante|scherzo|scherzando|scherzavo|brincadeira|brincando|grapje|geintje|żart|żartuję|żartowałem|şaka|şakaydı)( gemacht| gewesen| war das| wirklich)?$`).replace(/\n\s*/g, ''),
)

/** These say no themselves. */
const BROKEN = patterns(`
(funktioniert|klappt|geht|stimmt|stimmen|passt) ~3 nicht( mehr| richtig| ganz| so| wirklich| gut)*$
nicht ~3 (was|wie|so wie) ich ~3 (wollte|will|meinte|meine|gesagt|gemeint)|^(das|so|es) ~1 war ~2 nicht (so )?(gemeint|gewollt)$|^das (ist|is|war) (nicht das|nichts|nix)$
du hast ~3 nicht verstanden|du verstehst ~3 nicht$
not what i (wanted|meant|asked|said|need)
gefällt mir ~2 nicht
(doesn t|does not|didn t|did not|don t) work|not working|(don t|do not|didn t|did not) ~1 like
no funciona|(marche|fonctionne) (toujours )?pas|non funziona|não funciona|(werkt|klopt) ~2 niet( meer| goed)?$|nie działa|çalışmıyor|beğenmedim|(doğru|iyi|güzel) değil
`)

const set = (words: string) => new Set(fold(words.trim()).split(/\s+/))
/** Enough as the whole message. */
const GOOD_WORDS = set(`super toll klasse perfekt geil prima nice spitze genial cool mega krass hammer stark bravo wow
  great perfect awesome amazing excellent brilliant fantastic genial perfecto excelente increíble parfait génial perfetto ottimo
  fantastico perfeito ótimo incrível geweldig świetnie super idealnie harika mükemmel süper aferin top
  korrekt correct correcto corretto correto poprawnie doğru`)
const BAD_WORDS = set(`falsch schlecht mies scheiße kacke mist müll schrecklich furchtbar wrong bad terrible awful horrible
  faux nul sbagliato errado péssimo ruim fout slecht verkeerd źle okropne yanlış kötü incorrecto
  kaputt inkorrekt blöd dumm hässlich enttäuschend quatsch blödsinn unsinn incorrect broken ugly useless garbage`)
/** These only with a "very", or with a "not": alone they are a yes. */
const GOOD_WEAK = set('gut schön good bien bene bem goed mooi dobrze iyi güzel right')
const VERY = set('sehr richtig echt voll total wirklich mega so ganz very really so muy très vraiment molto davvero muito heel erg bardzo çok')
const FILL = set(`ok okay ja jo yes yeah oh boah wow danke dir vielen dank thanks thank you claude clawd das ist war es alter bro
  digga nein no nope non nee nie hayır that this it is s was gracias merci grazie obrigado bedankt dzięki teşekkürler c est
  is des war immer noch schon wieder leider komplett absolut einfach halt jetzt aber auch ziemlich doch genau find finde ich still again completely totally just sorry`)
const NOT = /\b(nicht|nichts|nie|kein|keine|keinen|not|t|never|nothing|no|nada|pas|rien|non|niente|nao|niet|niets|geen|nie|nic|degil)\b/

/** Said about something that may be, or about the person: no judgement of Claude. */
const MAYBE = /\b(wenn|falls|ob|sobald|if|whether|when|unless|cuando|quand|se|quando|als|jesli|jezeli|gdy|eger)\b/
const SELF = /^(aber |und |but |and )?(ich|wir|i|we) (hab|habe|haben|have|ve|did|made|messed|got) /
/** A question judges nothing, but "why did you do that wrong?" does. */
const WHY = /^(\w+ )?(warum|wieso|weshalb|why|por que|pourquoi|perche|waarom|dlaczego|neden)\b/

const judge = (clause: string): Mood | undefined => {
  if (JOKE.test(clause)) return 'joke'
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
  if (!OTHER.test(clause)) {
    look(GOOD_ABOUT, 'good', true)
    look(BAD_ABOUT, 'bad', true)
  }
  look(BROKEN, 'bad', false)
  if (mood !== undefined) return mood

  // A word or three, and nothing else in it.
  if (/^(was|wie|wo|wer) (ist|is|war)\b/.test(clause)) return undefined
  const words = clause.split(' ')
  if (/^(nicht |genau |ganz |ja |sehr )*richtig$/.test(clause)) return /nicht/.test(clause) ? 'bad' : 'good'
  const isNot = NOT.test(clause.replace(/^(no|non|nie|nein|nope|nee) /, ''))
  const isVery = words.some(word => VERY.has(word))
  const good = words.filter(word => GOOD_WORDS.has(word) || (GOOD_WEAK.has(word) && (isVery || isNot))).length
  const bad = words.filter(word => BAD_WORDS.has(word)).length
  const rest = words.filter(word => ![GOOD_WORDS, GOOD_WEAK, BAD_WORDS, VERY, FILL].some(known => known.has(word)) && !NOT.test(word))
  if (words.length > 6 || rest.length > 0 || good > 0 === bad > 0) return undefined

  return good > 0 !== isNot ? 'good' : 'bad'
}

/** The bare words of a clause: no name called out, no "faaalsch", no slip of the finger. */
const plain = (part: string) =>
  fold(part)
    .replace(/([a-z])\1{2,}/g, '$1')
    .replace(/[^a-z0-9]+/g, ' ')
    .trim()
    .replace(/^(?:(?:hey|claude|clawd|bro|digga|alter|mann|man) )+/, '')
    .replace(/(?: (?:claude|clawd|bro|digga|alter|mann|man|haha|lol))+$/, '')
    .replace(/\b(flasch|falch|fasch|falsh|falschh)\b/g, 'falsch')
    .replace(/\b(pefekt|perfeckt|perfek)\b/g, 'perfekt')
    // "No, that is wrong" without its comma: this no denies nothing.
    .replace(/^(?:no|nope|non|nie|nee|nein) (?=(?:that|this|it|the|you|thats|eso|esto|la|el|c est|l|le|les|tu|questo|to|ta|ten) )/, '')

export const moodOf = (message: string): Mood | undefined => {
  // What is quoted, pasted or code was not said to Claude.
  const said = message
    .slice(0, 4000)
    .replace(/```[\s\S]*?(```|$)/g, '\n')
    .replace(/<([\w-]+)[^>]*>[\s\S]*?<\/\1>/g, '\n')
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
    const clause = plain(part)
    if (clause === '' || MAYBE.test(clause) || SELF.test(clause) || (part.includes('?') && !WHY.test(clause))) continue
    mood = judge(clause) ?? mood
  }
  if (mood !== undefined || isLong) return mood
  if (/[👎😡🤬😠]/u.test(said)) return 'bad'

  return /[👍👏🎉🥳😍🤩🔥💯]|❤/u.test(said) ? 'good' : undefined
}
