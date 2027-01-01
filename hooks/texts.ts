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
  /** What `/clawd crown` answers the second time. */
  bare: string
  noSkin: string
  /** What `/clawd app`, `/clawd desktop` and `/clawd both` answer. */
  app: string
  desktop: string
  both: string
}

export const TEXTS: Record<Language, Texts> = {
  de: { noSkin: 'Zieh zuerst die PNG deines Minecraft-Skins auf Clawd auf dem Desktop', bare: 'Ausgezogen', lost: "Sein Programm finde ich auf diesem PC aber nicht. Lade Clawd.exe herunter und starte sie", off: "Ausgeschaltet, im Mausrad-Fenster am Desktop geht es wieder an", about: 'Lässt Clawd etwas vorführen', desk: 'Clawd auf dem Desktop', unknown: 'Das kennt Clawd nicht. Er kann', deskOnly: 'Nur auf dem Desktop', alt: 'Clawd meldet sich mit erhobenem Arm', one: 'Claude hat eine Frage an dich!', many: 'Claude hat {0} Fragen an dich!', pick: 'Such dir unten eine Antwort aus.', app: 'Clawd ist jetzt nur in der Claude-App.', desktop: 'Clawd ist jetzt nur auf dem Desktop.', both: 'Clawd ist jetzt in der App und auf dem Desktop.' },
  en: { noSkin: 'First drop the PNG of your Minecraft skin on Clawd on the desktop', bare: 'Taken off', lost: "But I cannot find his program on this PC. Download Clawd.exe and start it", off: "Switched off; Clawd's window on the desktop brings it back", about: 'Has Clawd perform something', desk: 'Clawd on the desktop', unknown: "Clawd doesn't know that. He can do", deskOnly: 'Only on the desktop', alt: 'Clawd raises his arm', one: 'Claude has a question for you!', many: 'Claude has {0} questions for you!', pick: 'Pick an answer below.', app: 'Clawd is now only in the Claude app.', desktop: 'Clawd is now only on the desktop.', both: 'Clawd is now in the app and on the desktop.' },
  es: { noSkin: 'Primero arrastra el PNG de tu skin de Minecraft sobre Clawd en el escritorio', bare: 'Quitado', lost: "Pero no encuentro su programa en este PC. Descarga Clawd.exe y ábrelo", off: "Desactivado; se activa de nuevo en la ventana de Clawd en el escritorio", about: 'Hace que Clawd muestre algo', desk: 'Clawd en el escritorio', unknown: 'Clawd no conoce eso. Sabe hacer', deskOnly: 'Solo en el escritorio', alt: 'Clawd levanta el brazo', one: '¡Claude tiene una pregunta para ti!', many: '¡Claude tiene {0} preguntas para ti!', pick: 'Elige una respuesta abajo.', app: 'Clawd está ahora solo en la app de Claude.', desktop: 'Clawd está ahora solo en el escritorio.', both: 'Clawd está ahora en la app y en el escritorio.' },
  fr: { noSkin: 'Dépose d’abord le PNG de ton skin Minecraft sur Clawd sur le bureau', bare: 'Enlevé', lost: "Mais je ne trouve pas son programme sur ce PC. Télécharge Clawd.exe et lance-le", off: "Désactivé, à réactiver dans la fenêtre de Clawd sur le bureau", about: 'Fait faire quelque chose à Clawd', desk: 'Clawd sur le bureau', unknown: 'Clawd ne connaît pas ça. Il sait faire', deskOnly: 'Seulement sur le bureau', alt: 'Clawd lève le bras', one: 'Claude a une question pour toi !', many: 'Claude a {0} questions pour toi !', pick: 'Choisis une réponse ci-dessous.', app: 'Clawd est maintenant seulement dans l’app Claude.', desktop: 'Clawd est maintenant seulement sur le bureau.', both: 'Clawd est maintenant dans l’app et sur le bureau.' },
  it: { noSkin: 'Prima trascina il PNG della tua skin di Minecraft su Clawd sul desktop', bare: 'Tolto', lost: "Ma non trovo il suo programma su questo PC. Scarica Clawd.exe e avvialo", off: "Disattivato, si riattiva nella finestra di Clawd sul desktop", about: 'Fa esibire Clawd', desk: 'Clawd sul desktop', unknown: 'Clawd non lo conosce. Sa fare', deskOnly: 'Solo sul desktop', alt: 'Clawd alza il braccio', one: 'Claude ha una domanda per te!', many: 'Claude ha {0} domande per te!', pick: 'Scegli una risposta qui sotto.', app: 'Ora Clawd è solo nell’app Claude.', desktop: 'Ora Clawd è solo sul desktop.', both: 'Ora Clawd è nell’app e sul desktop.' },
  pt: { noSkin: 'Primeiro arraste o PNG da sua skin do Minecraft para o Clawd na área de trabalho', bare: 'Tirado', lost: "Mas não encontro o programa dele neste PC. Baixe o Clawd.exe e abra-o", off: "Desativado; reative na janela do Clawd na área de trabalho", about: 'Faz o Clawd mostrar algo', desk: 'Clawd na área de trabalho', unknown: 'O Clawd não conhece isso. Ele sabe', deskOnly: 'Só na área de trabalho', alt: 'Clawd levanta o braço', one: 'O Claude tem uma pergunta para você!', many: 'O Claude tem {0} perguntas para você!', pick: 'Escolha uma resposta abaixo.', app: 'Agora o Clawd está só no app do Claude.', desktop: 'Agora o Clawd está só na área de trabalho.', both: 'Agora o Clawd está no app e na área de trabalho.' },
  nl: { noSkin: 'Sleep eerst de PNG van je Minecraft-skin op Clawd op het bureaublad', bare: 'Uitgetrokken', lost: "Maar ik vind zijn programma niet op deze pc. Download Clawd.exe en start het", off: "Uitgeschakeld, in het venster van Clawd op het bureaublad gaat het weer aan", about: 'Laat Clawd iets voordoen', desk: 'Clawd op het bureaublad', unknown: 'Dat kent Clawd niet. Hij kan', deskOnly: 'Alleen op het bureaublad', alt: 'Clawd steekt zijn arm op', one: 'Claude heeft een vraag voor je!', many: 'Claude heeft {0} vragen voor je!', pick: 'Kies hieronder een antwoord.', app: 'Clawd is nu alleen in de Claude-app.', desktop: 'Clawd is nu alleen op het bureaublad.', both: 'Clawd is nu in de app en op het bureaublad.' },
  pl: { noSkin: 'Najpierw przeciągnij PNG swojego skina z Minecrafta na Clawda na pulpicie', bare: 'Zdjęte', lost: "Ale nie znajduję jego programu na tym komputerze. Pobierz Clawd.exe i uruchom", off: "Wyłączone; włączysz w oknie Clawda na pulpicie", about: 'Clawd coś pokazuje', desk: 'Clawd na pulpicie', unknown: 'Clawd tego nie zna. Umie', deskOnly: 'Tylko na pulpicie', alt: 'Clawd podnosi rękę', one: 'Claude ma do ciebie pytanie!', many: 'Pytania od Claude dla ciebie: {0}', pick: 'Wybierz odpowiedź poniżej.', app: 'Clawd jest teraz tylko w aplikacji Claude.', desktop: 'Clawd jest teraz tylko na pulpicie.', both: 'Clawd jest teraz w aplikacji i na pulpicie.' },
  tr: { noSkin: 'Önce Minecraft skininin PNG dosyasını masaüstündeki Clawd’ın üzerine bırak', bare: 'Çıkarıldı', lost: "Ama programını bu bilgisayarda bulamıyorum. Clawd.exe’yi indir ve başlat", off: "Kapalı, masaüstündeki Clawd penceresinden açılır", about: "Clawd'a bir şey yaptırır", desk: 'Clawd masaüstünde', unknown: 'Clawd bunu bilmiyor. Şunları yapabilir', deskOnly: 'Yalnızca masaüstünde', alt: 'Clawd kolunu kaldırıyor', one: "Claude'un sana bir sorusu var!", many: "Claude'un sana {0} sorusu var!", pick: 'Aşağıdan bir yanıt seç.', app: 'Clawd artık yalnızca Claude uygulamasında.', desktop: 'Clawd artık yalnızca masaüstünde.', both: 'Clawd artık hem uygulamada hem masaüstünde.' },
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
  guitar: 'gitarre guitar guitarra guitare chitarra guitarra gitaar gitara gitar',
  skate: 'skateboard skate monopatín planche skateboard skate skaten deskorolka kaykay',
  jetpack: 'jetpack jetpack jetpack jetpack jetpack jetpack jetpack jetpack jetpack',
  magic: 'zaubern magic magia magie magia mágica goochelen czaruj sihir',
  juggle: 'jonglieren juggle malabares jongler giocoliere malabarismo jongleren żongluj jonglör',
  paint: 'malen paint pintar peindre dipingi pintar schilderen maluj boya',
  gum: 'kaugummi gum chicle chewinggum gomma chiclete kauwgom guma sakız',
  pizza: 'pizza pizza pizza pizza pizza pizza pizza pizza pizza',
  stack: 'stapeln stack apilar empiler impila empilhar stapelen wieża üstüste',
  twins: 'zwillinge twins gemelos jumeaux gemelli gêmeos tweeling bliźniaki ikizler',
  ghost: 'gespenst ghost fantasma fantôme fantasma fantasma spook duch hayalet',
  laugh: 'lachen laugh reír rire ridere rir lachen śmiech kahkaha',
  sneeze: 'niesen sneeze estornudar éternuer starnutire espirrar niezen kichnąć hapşır',
  dizzy: 'schwindlig dizzy mareado étourdi stordito tonto duizelig zawroty başdönmesi',
  robot: 'roboter robot robot robot robot robô robot robot robot',
  giant: 'riese giant gigante géant gigante gigante reus olbrzym dev',
  tornado: 'wirbelsturm tornado tornado tornade tornado tornado tornado tornado kasırga',
  sing: 'singen sing cantar chanter cantare cantar zingen śpiewać şarkı-söyle',
  drums: 'schlagzeug drums batería batterie batteria bateria drummen perkusja davul',
  dj: 'dj dj dj dj dj dj dj dj dj',
  piano: 'klavier piano piano piano pianoforte piano piano pianino piyano',
  conga: 'polonäse conga-line conga farandole trenino trenzinho polonaise wężyk konga',
  soccer: 'fußball football fútbol football calcio futebol voetbal piłka-nożna futbol',
  basket: 'basketball basketball baloncesto basket pallacanestro basquete basketbal koszykówka basketbol',
  boxing: 'boxen boxing boxeo boxe pugilato boxe boksen boks boks',
  rope: 'seilspringen skipping saltar-a-la-comba corde-à-sauter saltare-la-corda pular-corda touwtjespringen skakanka ip-atla',
  hoop: 'hula-hoop hula-hoop hula-hoop hula-hoop hula-hoop bambolê hoelahoep hula-hoop hulahop',
  trampoline: 'trampolin trampoline cama-elástica trampoline trampolino trampolim trampoline trampolina trambolin',
  surf: 'surfen surf surf surf surf surfe surfen surfing sörf',
  yoga: 'yoga yoga yoga yoga yoga ioga yoga joga yoga',
  swing: 'schaukeln swing columpio balançoire altalena balanço schommelen huśtawka salıncak',
  fish: 'angeln fishing pescar pêche pescare pescar vissen wędkowanie balık-tut',
  race: 'rennauto race-car coche-de-carreras voiture-de-course auto-da-corsa carro-de-corrida raceauto wyścigówka yarış-arabası',
  coaster: 'achterbahn rollercoaster montaña-rusa montagnes-russes montagne-russe montanha-russa achtbaan kolejka-górska lunapark-treni',
  firework: 'feuerwerk fireworks fuegos-artificiales feu-dartifice fuochi-dartificio fogos-de-artifício vuurwerk fajerwerki havai-fişek',
  rocket: 'raketenwerfer rocket-launcher lanzacohetes lance-roquettes lanciarazzi lança-foguetes raketwerper wyrzutnia-rakiet roketatar',
  moon: 'mondlandung moon-landing alunizaje alunissage allunaggio pouso-na-lua maanlanding lądowanie-na-księżycu aya-iniş',
  ufo: 'ufo ufo ovni ovni ufo óvni ufo ufo ufo',
  balloon: 'luftballons balloons globos ballons palloncini balões ballonnen baloniki balonlar',
  cannon: 'kanone cannon cañón canon cannone canhão kanon armata top',
  hero: 'superheld superhero superhéroe super-héros supereroe super-herói superheld superbohater süper-kahraman',
  treasure: 'schatzsuche treasure-hunt tesoro trésor caccia-al-tesoro tesouro schat-zoeken skarb hazine',
  ninja: 'ninja ninja ninja ninja ninja ninja ninja ninja ninja',
  saber: 'lichtschwert lightsaber sable-láser sabre-laser spada-laser sabre-de-luz lichtzwaard miecz-świetlny işın-kılıcı',
  campfire: 'lagerfeuer campfire hoguera feu-de-camp falò fogueira kampvuur ognisko kamp-ateşi',
  rain: 'regenschirm umbrella paraguas parapluie ombrello guarda-chuva paraplu parasol şemsiye',
  snowman: 'schneemann snowman muñeco-de-nieve bonhomme-de-neige pupazzo-di-neve boneco-de-neve sneeuwpop bałwan kardan-adam',
  garden: 'blume-gießen water-a-flower regar-una-flor arroser-une-fleur annaffiare-un-fiore regar-uma-flor bloem-water-geven podlać-kwiatek çiçek-sula',
  kite: 'drachen kite cometa cerf-volant aquilone pipa vlieger latawiec uçurtma',
  bubbles: 'seifenblasen bubbles burbujas bulles-de-savon bolle-di-sapone bolhas-de-sabão bellen-blazen bańki-mydlane baloncuk',
  selfie: 'selfie selfie selfi selfie selfie selfie selfie selfie özçekim',
  gift: 'geschenk gift regalo cadeau regalo presente cadeau prezent hediye',
  cake: 'torte cake tarta gâteau torta bolo taart tort pasta',
  icecream: 'eis icecream helado glace gelato sorvete ijsje lody dondurma',
  read: 'lesen read leer lire leggi ler lezen czytaj oku',
  stars: 'sterne stars estrellas étoiles stelle estrelas sterren gwiazdy yıldızlar',
  sax: 'saxofon saxophone saxofón saxophone sassofono saxofone saxofoon saksofon saksafon',
  disco: 'discokugel disco discoteca boule-à-facettes palla-da-discoteca globo-de-espelhos discobal dyskoteka disko',
  charmer: 'schlange snake serpiente serpent serpente cobra slang wąż yılan',
  bowling: 'bowling bowling bolos bowling bowling boliche bowlen kręgle bovling',
  golf: 'golf golf golf golf golf golfe golfen golf golf',
  ski: 'skifahren skiing esquiar skier sciare esqui skiën narty kayak',
  archer: 'bogenschießen archery tiro-con-arco tir-à-larc tiro-con-larco arco-e-flecha boogschieten łucznictwo okçuluk',
  unicycle: 'einrad unicycle monociclo monocycle monociclo monociclo eenwieler monocykl tek-teker',
  pogo: 'pogo pogo-stick saltador bâton-sauteur pogostick pula-pula springstok pogo zıpzıp',
  mine: 'diamant diamond diamante miner scavare minerar hakken diament elmas',
  carpet: 'teppich carpet alfombra tapis-volant tappeto tapete tapijt dywan halı',
  submarine: 'u-boot submarine submarino sous-marin sottomarino submarino duikboot łódź-podwodna denizaltı',
  portal: 'portal portal portal portail portale portal portaal portal portal',
  dino: 'dino dino dino dino dino dino dino dinozaur dinozor',
  bath: 'baden bath bañarse bain bagno banho badderen kąpiel banyo',
  hammock: 'hängematte hammock hamaca hamac amaca rede hangmat hamak hamak',
  sandcastle: 'sandburg sandcastle castillo-de-arena château-de-sable castello-di-sabbia castelo-de-areia zandkasteel zamek-z-piasku kumdan-kale',
  popcorn: 'popcorn popcorn palomitas pop-corn popcorn pipoca popcorn prażona-kukurydza patlamış-mısır',
  banana: 'banane banana plátano banane banana banana banaan banan muz',
  pie: 'tortenwurf pie tartazo tarte-à-la-crème torta-in-faccia torta-na-cara taartgooien tort-w-twarz yüze-pasta',
  melt: 'schmelzen melt derretirse fondre sciogliersi derreter smelten topnieć eri',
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

/** What he can put on, as on the page of the desktop's window; one thing of each kind at a time. */
export const WEAR: Record<string, string> = {
  tophat: 'zylinder tophat chistera hautdeforme cilindro cartola hogehoed cylinder silindir',
  cap: 'cap cap gorra casquette cappellino boné pet daszek kep',
  crown: 'krone crown corona couronne corona coroa kroon korona taç',
  cowboy: 'cowboy cowboy vaquero cowboy cowboy caubói cowboy kowboj kovboy',
  wizard: 'zauberhut wizard mago magicien mago feiticeiro tovenaar czarodziej büyücü',
  partyhat: 'partyhut partyhat gorrofiesta chapeaufête cappellofesta chapéufesta feesthoed czapeczka partişapkası',
  beanie: 'mütze beanie gorro bonnet berretto gorro muts czapka bere',
  santa: 'nikolaus santa navidad noël natale natal kerstman mikołaj noelbaba',
  pirate: 'pirat pirate pirata pirate pirata pirata piraat pirat korsan',
  viking: 'wikinger viking vikingo viking vichingo viking viking wiking viking',
  phones: 'kopfhörer headphones cascos casque cuffie fones koptelefoon słuchawki kulaklık',
  halo: 'heiligenschein halo aureola auréole aureola auréola halo aureola hale',
  helmet: 'bauhelm hardhat casco casquechantier cascoprotettivo capacete bouwhelm kask baret',
  catears: 'katzenohren catears orejasgato oreillesdechat orecchiegatto orelhasgato kattenoren koteczek kedikulağı',
  bobble: 'bommelmütze bobblehat gorropompón bonnetpompon berrettopompon gorropompom pomponmuts czapkapompon ponpon',
  chef: 'kochmütze chefhat gorrochef toque cappellochef chapéuchef koksmuts kucharz aşçı',
  bunny: 'hasenohren bunny conejo lapin coniglio coelho konijn królik tavşan',
  cone: 'pylon cone conotráfico cône conostradale conetrânsito verkeerskegel pachołek koni',
  egg: 'spiegelei friedegg huevo oeuf uovo ovo spiegeleitje jajko yumurta',
  beret: 'barett beret boina béret basco boinafrancesa alpinopet berecik ressam',
  flowers: 'blumenkranz flowercrown flores fleurs fiori coroaflores bloemenkrans wianek çiçektacı',
  cheese: 'käse cheese queso fromage formaggio queijo kaas ser peynir',
  bucket: 'eimer bucket cubo seau secchio balde emmer wiadro kova',
  berry: 'erdbeere strawberry fresa fraise fragola morango aardbei truskawka çilek',
  fez: 'fez fez fez fez fez fez fez fez fes',
  fishhat: 'fischhut fishhat sombreropez chapeaupoisson cappellopesce chapéupeixe vishoed rybka balıkşapka',
  pumpkin: 'kürbis pumpkin calabaza citrouille zucca abóbora pompoen dynia balkabağı',
  froghat: 'froschmütze froghat gorrorana bonnetgrenouille cappellorana chapéusapo kikkermuts żabka kurbağaşapka',
  cupcake: 'cupcake cupcake cupcake cupcake cupcake cupcake cupcake babeczka kapkek',
  sombrero: 'strohhut strawhat mexicano chapeaupaille cappellopaglia chapéupalha strohoed słomkowy hasırşapka',
  cactus: 'kaktus cactus cactus cactus cactus cacto cactus kaktus kaktüs',
  avocado: 'avocado avocado aguacate avocat avocado abacate avocado awokado avokado',
  mushroom: 'pilz mushroom seta champignon fungo cogumelo paddenstoel grzyb mantar',
  radish: 'radieschen radish rábano radis ravanello rabanete radijs rzodkiewka turp',
  feelers: 'fühler feelers antenas antennes antenne anteninhas voelsprieten czułki anten',
  sushi: 'sushi sushi sushi sushi sushi sushi sushi sushi suşi',
  captain: 'kapitän captain capitán capitaine capitano capitão kapitein kapitan kaptan',
  graduate: 'doktorhut graduate birrete diplômé laurea formando afstudeerhoed absolwent mezun',
  propeller: 'propeller propeller hélice hélice elica hélice propeller śmigło pervane',
  unicorn: 'einhorn unicorn unicornio licorne unicorno unicórnio eenhoorn jednorożec tekboynuz',
  sprout: 'keimling sprout brote pousse germoglio broto kiemplant kiełek filiz',
  duckhat: 'ente duck pato canard papera pato eend kaczka ördek',
  burger: 'burger burger hamburguesa burger burger hambúrguer burger burger burger',
  donut: 'donut donut dónut donut ciambella rosquinha donut pączek donut',
  jester: 'narr jester bufón bouffon giullare bobo nar błazen soytarı',
  bearears: 'bär bear oso ours orso urso beer miś ayı',
  sharkfin: 'hai shark tiburón requin squalo tubarão haai rekin köpekbalığı',
  antlers: 'geweih antlers cuernos bois corna chifres gewei poroże boynuz',
  grassblock: 'grasblock grassblock bloquehierba blocherbe bloccoerba blocograma grasblok bloktrawy çimenblok',
  pineapple: 'ananas pineapple piña ananas ananas abacaxi ananas ananas ananas',
  octopus: 'krake octopus pulpo pieuvre polpo polvo inktvis ośmiornica ahtapot',
  ribbon: 'schleife bow lazo nœud fiocco laço strik kokarda kurdele',
  candle: 'kerze candle vela bougie candela vela kaars świeca mum',
  shades: 'sonnenbrille shades gafasdesol lunettesdesoleil occhialidasole óculosdesol zonnebril okularysłoneczne güneşgözlüğü',
  glasses: 'brille glasses gafas lunettes occhiali óculos bril okulary gözlük',
  stache: 'schnurrbart moustache bigote moustache baffi bigode snor wąsy bıyık',
  eyepatch: 'augenklappe eyepatch parche cacheœil benda tapaolho ooglap opaska gözbandı',
  monocle: 'monokel monocle monóculo monocle monocolo monóculo monocle monokl tekgözlük',
  clownnose: 'clownsnase clownnose narizpayaso nezdeclown nasoclown narizpalhaço clownsneus nosklauna palyaço',
  beard: 'vollbart beard barba barbe barba barba baard broda sakal',
  hearts: 'herzbrille heartglasses gafascorazón lunettescœur occhialicuore óculoscoração hartjesbril okularyserca kalpgözlük',
  threed: '3dbrille 3dglasses gafas3d lunettes3d occhiali3d óculos3d 3dbril okulary3d 3bgözlük',
  bowtie: 'fliege bowtie pajarita papillon papillon gravata strikje muszka papyon',
  scarf: 'schal scarf bufanda écharpe sciarpa cachecol sjaal szalik atkı',
  necktie: 'krawatte necktie corbata cravate cravatta gravatalonga stropdas krawat kravat',
  medal: 'medaille medal medalla médaille medaglia medalha medaille medal madalya',
  bell: 'glöckchen bell cascabel grelot campanella guizo belletje dzwoneczek çan',
  lei: 'blumenkette garland collarflores collierfleurs collanafiori colarflores bloemenslinger naszyjnik çiçekkolye',
  bandana: 'halstuch bandana pañuelo bandana bandana bandana halsdoek bandana bandana',
  undress: 'ausziehen undress desvestir déshabiller spogliati despir uitkleden rozbierz soyun',
}
/** Of each kind he wears one; what is in neither list is a hat. */
const KINDS = [['shades', 'glasses', 'stache', 'eyepatch', 'monocle', 'clownnose', 'beard', 'hearts', 'threed'], ['bowtie', 'scarf', 'necktie', 'medal', 'bell', 'lei', 'bandana']]
const kindOf = (id: string) => KINDS.findIndex(kind => kind.includes(id))
/** What he wears once `id` is put on, or taken off where he has it on. */
export const dressed = (worn: readonly string[], id: string) =>
  id === 'undress' ? [] : worn.includes(id) ? worn.filter(one => one !== id) : [...worn.filter(one => kindOf(one) !== kindOf(id)), id]

/** His small companions; up to three come along. */
export const FRIENDS: Record<string, string> = {
  ladybug: 'marienkäfer ladybug mariquita coccinelle coccinella joaninha lieveheersbeestje biedronka uğurböceği',
  beetle: 'käfer beetle escarabajo scarabée scarabeo besouro kever żuk böcek',
  bee: 'biene bee abeja abeille ape abelha bij pszczoła arı',
  butterfly: 'schmetterling butterfly mariposa papillonnette farfalla borboleta vlinder motyl kelebek',
  firefly: 'glühwürmchen firefly luciérnaga luciole lucciola vagalume vuurvliegje świetlik ateşböceği',
  snail: 'schnecke snail caracol escargot lumaca caracol slak ślimak salyangoz',
  caterpillar: 'raupe caterpillar oruga chenille bruco lagarta rups gąsienica tırtıl',
  frog: 'frosch frog rana grenouille rana sapo kikker żaba kurbağa',
  chick: 'küken chick pollito poussin pulcino pintinho kuiken kurczaczek civciv',
  cat: 'katze cat gato chat gatto gato kat kot kedi',
  hedgehog: 'igel hedgehog erizo hérisson riccio ouriço egel jeż kirpi',
  penguin: 'pinguin penguin pingüino pingouin pinguino pinguim pinguïn pingwin penguen',
  mouse: 'maus mouse ratón souris topo rato muis mysz fare',
  slime: 'schleim slime slime slime slime slime slijm szlam balçık',
  bat: 'fledermaus bat murciélago chauve-souris pipistrello morcego vleermuis nietoperz yarasa',
  mini: 'mini mini mini mini mini mini mini mini mini',
  skin: 'skin skin skin skin skin skin skin skin skin',
}
/** Who comes along once `id` is called, or sent home where it is with him. */
export const joined = (now: readonly string[], id: string) => (now.includes(id) ? now.filter(one => one !== id) : [...now, id].slice(-3))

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

/** What he says on a birthday; {0} is a name. */
export const WISHES: Record<Language, { you: string; clawd: string; name: string }> = {
  de: { you: "Alles Gute zum Geburtstag! Clawd hat dir eine Torte gebacken. Lass dich heute richtig feiern!", clawd: "Clawd hat heute Geburtstag und freut sich über jeden Klick.", name: "{0} hat heute Geburtstag. Vergiss nicht zu gratulieren!" },
  en: { you: "Happy birthday! Clawd baked you a cake. Have a wonderful day!", clawd: "It is Clawd's birthday today, and every click makes him happy.", name: "It is {0}'s birthday today. Don't forget to congratulate!" },
  es: { you: "¡Feliz cumpleaños! Clawd te ha hecho una tarta. ¡Que tengas un día genial!", clawd: "Hoy es el cumpleaños de Clawd y cada clic lo alegra.", name: "Hoy es el cumpleaños de {0}. ¡No olvides felicitar!" },
  fr: { you: "Joyeux anniversaire ! Clawd t'a fait un gâteau. Passe une super journée !", clawd: "C'est l'anniversaire de Clawd, et chaque clic lui fait plaisir.", name: "C'est l'anniversaire de {0}. N'oublie pas de le souhaiter !" },
  it: { you: "Buon compleanno! Clawd ti ha fatto una torta. Passa una splendida giornata!", clawd: "Oggi è il compleanno di Clawd e ogni clic lo rende felice.", name: "Oggi è il compleanno di {0}. Non dimenticare gli auguri!" },
  pt: { you: "Feliz aniversário! O Clawd fez um bolo para você. Tenha um ótimo dia!", clawd: "Hoje é aniversário do Clawd, e cada clique o deixa feliz.", name: "Hoje é aniversário de {0}. Não se esqueça de dar os parabéns!" },
  nl: { you: "Gefeliciteerd met je verjaardag! Clawd heeft een taart voor je gebakken. Maak er een mooie dag van!", clawd: "Clawd is vandaag jarig en is blij met elke klik.", name: "{0} is vandaag jarig. Vergeet niet te feliciteren!" },
  pl: { you: "Wszystkiego najlepszego! Clawd upiekł ci tort. Miłego świętowania!", clawd: "Clawd ma dziś urodziny i cieszy się z każdego kliknięcia.", name: "{0} ma dziś urodziny. Nie zapomnij o życzeniach!" },
  tr: { you: "Doğum günün kutlu olsun! Clawd sana pasta yaptı. Harika bir gün geçir!", clawd: "Bugün Clawd'ın doğum günü, her tıklama onu sevindirir.", name: "Bugün {0} için doğum günü. Kutlamayı unutma!" },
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
