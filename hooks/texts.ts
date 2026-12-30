// What Clawd says in Claude, and the words `/clawd` knows, in each language.

export const LANGUAGES = ['de', 'en', 'es', 'fr', 'it', 'pt', 'nl', 'pl', 'tr'] as const
export type Language = (typeof LANGUAGES)[number]

type Texts = {
  about: string
  desk: string
  unknown: string
  deskOnly: string
  alt: string
  one: string
  many: string
  pick: string
  /** Before the name of an emote switched off on the desktop. */
  off: string
  /** Where the program for the desktop is not to be found; the address follows. */
  lost: string
  /** What `/clawd app`, `/clawd desktop` and `/clawd both` answer. */
  app: string
  desktop: string
  both: string
}

export const TEXTS: Record<Language, Texts> = {
  de: { lost: "Sein Programm finde ich auf diesem PC aber nicht. Lade Clawd.exe herunter und starte sie", off: "Ausgeschaltet, im Mausrad-Fenster am Desktop geht es wieder an", about: 'Lässt Clawd etwas vorführen', desk: 'Clawd auf dem Desktop', unknown: 'Das kennt Clawd nicht. Er kann', deskOnly: 'Nur auf dem Desktop', alt: 'Clawd meldet sich mit erhobenem Arm', one: 'Claude hat eine Frage an dich!', many: 'Claude hat {0} Fragen an dich!', pick: 'Such dir unten eine Antwort aus.', app: 'Clawd ist jetzt nur in der Claude-App.', desktop: 'Clawd ist jetzt nur auf dem Desktop.', both: 'Clawd ist jetzt in der App und auf dem Desktop.' },
  en: { lost: "But I cannot find his program on this PC. Download Clawd.exe and start it", off: "Switched off; Clawd's window on the desktop brings it back", about: 'Has Clawd perform something', desk: 'Clawd on the desktop', unknown: "Clawd doesn't know that. He can do", deskOnly: 'Only on the desktop', alt: 'Clawd raises his arm', one: 'Claude has a question for you!', many: 'Claude has {0} questions for you!', pick: 'Pick an answer below.', app: 'Clawd is now only in the Claude app.', desktop: 'Clawd is now only on the desktop.', both: 'Clawd is now in the app and on the desktop.' },
  es: { lost: "Pero no encuentro su programa en este PC. Descarga Clawd.exe y ábrelo", off: "Desactivado; se activa de nuevo en la ventana de Clawd en el escritorio", about: 'Hace que Clawd muestre algo', desk: 'Clawd en el escritorio', unknown: 'Clawd no conoce eso. Sabe hacer', deskOnly: 'Solo en el escritorio', alt: 'Clawd levanta el brazo', one: '¡Claude tiene una pregunta para ti!', many: '¡Claude tiene {0} preguntas para ti!', pick: 'Elige una respuesta abajo.', app: 'Clawd está ahora solo en la app de Claude.', desktop: 'Clawd está ahora solo en el escritorio.', both: 'Clawd está ahora en la app y en el escritorio.' },
  fr: { lost: "Mais je ne trouve pas son programme sur ce PC. Télécharge Clawd.exe et lance-le", off: "Désactivé, à réactiver dans la fenêtre de Clawd sur le bureau", about: 'Fait faire quelque chose à Clawd', desk: 'Clawd sur le bureau', unknown: 'Clawd ne connaît pas ça. Il sait faire', deskOnly: 'Seulement sur le bureau', alt: 'Clawd lève le bras', one: 'Claude a une question pour toi !', many: 'Claude a {0} questions pour toi !', pick: 'Choisis une réponse ci-dessous.', app: 'Clawd est maintenant seulement dans l’app Claude.', desktop: 'Clawd est maintenant seulement sur le bureau.', both: 'Clawd est maintenant dans l’app et sur le bureau.' },
  it: { lost: "Ma non trovo il suo programma su questo PC. Scarica Clawd.exe e avvialo", off: "Disattivato, si riattiva nella finestra di Clawd sul desktop", about: 'Fa esibire Clawd', desk: 'Clawd sul desktop', unknown: 'Clawd non lo conosce. Sa fare', deskOnly: 'Solo sul desktop', alt: 'Clawd alza il braccio', one: 'Claude ha una domanda per te!', many: 'Claude ha {0} domande per te!', pick: 'Scegli una risposta qui sotto.', app: 'Ora Clawd è solo nell’app Claude.', desktop: 'Ora Clawd è solo sul desktop.', both: 'Ora Clawd è nell’app e sul desktop.' },
  pt: { lost: "Mas não encontro o programa dele neste PC. Baixe o Clawd.exe e abra-o", off: "Desativado; reative na janela do Clawd na área de trabalho", about: 'Faz o Clawd mostrar algo', desk: 'Clawd na área de trabalho', unknown: 'O Clawd não conhece isso. Ele sabe', deskOnly: 'Só na área de trabalho', alt: 'Clawd levanta o braço', one: 'O Claude tem uma pergunta para você!', many: 'O Claude tem {0} perguntas para você!', pick: 'Escolha uma resposta abaixo.', app: 'Agora o Clawd está só no app do Claude.', desktop: 'Agora o Clawd está só na área de trabalho.', both: 'Agora o Clawd está no app e na área de trabalho.' },
  nl: { lost: "Maar ik vind zijn programma niet op deze pc. Download Clawd.exe en start het", off: "Uitgeschakeld, in het venster van Clawd op het bureaublad gaat het weer aan", about: 'Laat Clawd iets voordoen', desk: 'Clawd op het bureaublad', unknown: 'Dat kent Clawd niet. Hij kan', deskOnly: 'Alleen op het bureaublad', alt: 'Clawd steekt zijn arm op', one: 'Claude heeft een vraag voor je!', many: 'Claude heeft {0} vragen voor je!', pick: 'Kies hieronder een antwoord.', app: 'Clawd is nu alleen in de Claude-app.', desktop: 'Clawd is nu alleen op het bureaublad.', both: 'Clawd is nu in de app en op het bureaublad.' },
  pl: { lost: "Ale nie znajduję jego programu na tym komputerze. Pobierz Clawd.exe i uruchom", off: "Wyłączone; włączysz w oknie Clawda na pulpicie", about: 'Clawd coś pokazuje', desk: 'Clawd na pulpicie', unknown: 'Clawd tego nie zna. Umie', deskOnly: 'Tylko na pulpicie', alt: 'Clawd podnosi rękę', one: 'Claude ma do ciebie pytanie!', many: 'Pytania od Claude dla ciebie: {0}', pick: 'Wybierz odpowiedź poniżej.', app: 'Clawd jest teraz tylko w aplikacji Claude.', desktop: 'Clawd jest teraz tylko na pulpicie.', both: 'Clawd jest teraz w aplikacji i na pulpicie.' },
  tr: { lost: "Ama programını bu bilgisayarda bulamıyorum. Clawd.exe’yi indir ve başlat", off: "Kapalı, masaüstündeki Clawd penceresinden açılır", about: "Clawd'a bir şey yaptırır", desk: 'Clawd masaüstünde', unknown: 'Clawd bunu bilmiyor. Şunları yapabilir', deskOnly: 'Yalnızca masaüstünde', alt: 'Clawd kolunu kaldırıyor', one: "Claude'un sana bir sorusu var!", many: "Claude'un sana {0} sorusu var!", pick: 'Aşağıdan bir yanıt seç.', app: 'Clawd artık yalnızca Claude uygulamasında.', desktop: 'Clawd artık yalnızca masaüstünde.', both: 'Clawd artık hem uygulamada hem masaüstünde.' },
}

/** One word an emote for each of LANGUAGES, in that order. */
export const EMOTES: Record<string, string> = {
  flip: 'backflip backflip voltereta salto capriola mortal salto salto takla',
  party: 'konfetti confetti confeti confettis coriandoli confete confetti konfetti konfeti',
  happy: 'freuen happy alegre content felice feliz blij radość sevin',
  wave: 'winken wave saludar coucou saluta acenar zwaaien machaj selam',
  dance: 'tanzen dance bailar danser balla dançar dansen taniec dans',
  breakdance: 'breakdance breakdance breakdance breakdance breakdance breakdance breakdance breakdance breakdans',
  sleep: 'schlafen sleep dormir dormir dormi dormir slapen spać uyu',
  sad: 'traurig sad triste triste triste triste verdrietig smutny üzgün',
  love: 'herz love corazón cœur cuore coração hart serce kalp',
  matrix: 'matrix matrix matrix matrix matrix matrix matrix matrix matrix',
  startle: 'schreck startle susto sursaut spavento susto schrik strach irkil',
}
/** The same for what only Clawd on the desktop can do. */
export const DESK: Record<string, string> = {
  stretch: 'strecken stretch estirar étirer stiracchia esticar uitrekken rozciągnij gerin',
  crab: 'krabbeln crab cangrejo crabe granchio caranguejo krab krab yengeç',
  walk: 'laufen walk caminar marcher cammina andar lopen spacer yürü',
  hula: 'hula hula hula hula hula hula hula hula hula',
  cocoa: 'kakao cocoa cacao chocolat cioccolata chocolate chocolademelk kakao kakao',
  hat: 'hut hat sombrero chapeau cappello chapéu hoed kapelusz şapka',
  train: 'trainieren train entrenar entraîner allena treinar trainen trenuj antrenman',
  watch: 'film movie película film film filme film film film',
  game: 'spielen game jugar jouer gioca jogar gamen graj oyna',
  cook: 'kochen cook cocinar cuisiner cucina cozinhar koken gotuj pişir',
  pc: 'computer computer ordenador ordinateur computer computador computer komputer bilgisayar',
  code: 'laptop laptop portátil portable portatile notebook laptop laptop dizüstü',
  type: 'tippen type teclear taper digita digitar typen pisz yaz',
  search: 'suchen search buscar chercher cerca procurar zoeken szukaj ara',
  think: 'denken think pensar réfléchir pensa pensar denken myśl düşün',
  carry: 'datei file archivo fichier file arquivo bestand plik dosya',
  look: 'umschauen look mirar regarder guarda olhar rondkijken rozejrzyj bak',
}

/** Where he shows himself. */
export const PLACES: Record<string, string> = {
  app: 'app app app app app app app aplikacja uygulama',
  desktop: 'desktop desktop escritorio bureau desktop desktop bureaublad pulpit masaüstü',
  both: 'beides both ambos deux entrambi ambos beide oba ikisi',
}

/** His colours, as the desktop's window shows them. */
export const COLORS: Record<string, string> = {
  '#D97757': 'orange orange naranja orange arancione laranja oranje pomarańczowy turuncu',
  '#D64545': 'rot red rojo rouge rosso vermelho rood czerwony kırmızı',
  '#E87FB0': 'rosa pink rosa rose rosa rosa roze różowy pembe',
  '#9B7BE0': 'lila purple morado violet viola roxo paars fioletowy mor',
  '#5B8DEF': 'blau blue azul bleu blu azul blauw niebieski mavi',
  '#3FB8AF': 'türkis teal turquesa turquoise turchese turquesa turkoois turkusowy turkuaz',
  '#6BB35A': 'grün green verde vert verde verde groen zielony yeşil',
  '#E9B93F': 'gelb yellow amarillo jaune giallo amarelo geel żółty sarı',
  '#9A9A98': 'grau gray gris gris grigio cinza grijs szary gri',
  '#3A3A3D': 'schwarz black negro noir nero preto zwart czarny siyah',
}

/** A word as it is compared: small, and without its accents. */
export const plain = (word: string) =>
  word
    .trim()
    .toLowerCase()
    .normalize('NFD')
    .replace(/[\u0300-\u036f]/g, '')
    .replaceAll('ł', 'l')
    .replaceAll('ı', 'i')
    .replaceAll('œ', 'oe')

/** The emote a word stands for, in whichever language it is. */
export const emoteOf = (list: Record<string, string>, word: string): string | undefined =>
  Object.keys(list).find(id => id === plain(word) || list[id]!.split(' ').some(known => plain(known) === plain(word)))

/** The words of one language. */
export const wordsIn = (list: Record<string, string>, language: Language) =>
  Object.values(list)
    .map(words => words.split(' ')[LANGUAGES.indexOf(language)])
    .join(', ')
