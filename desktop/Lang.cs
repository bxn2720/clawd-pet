// Everything Clawd says, in each language he speaks.
using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;

static class L
{
    public static readonly string[] Codes = { "de", "en", "es", "fr", "it", "pt", "nl", "pl", "tr" };
    public static readonly string[] Names = { "Deutsch", "English", "Español", "Français", "Italiano", "Português", "Nederlands", "Polski", "Türkçe" };

    // key | one text for each of Codes, in that order
    const string Table = @"
hide|Hier ausblenden|Hide here|Ocultar aquí|Masquer ici|Nascondi qui|Ocultar aqui|Hier verbergen|Ukryj tutaj|Burada gizle
waiting|Claude wartet auf dich|Claude is waiting for you|Claude te está esperando|Claude t'attend|Claude ti sta aspettando|O Claude está esperando por você|Claude wacht op je|Claude czeka na ciebie|Claude seni bekliyor
permission|Claude braucht deine Erlaubnis, um weiterzumachen.|Claude needs your permission to continue.|Claude necesita tu permiso para continuar.|Claude a besoin de ton autorisation pour continuer.|Claude ha bisogno del tuo permesso per continuare.|O Claude precisa da sua permissão para continuar.|Claude heeft je toestemming nodig om verder te gaan.|Claude potrzebuje twojej zgody, aby kontynuować.|Claude'un devam etmek için iznine ihtiyacı var.
switch|Zu Claude wechseln|Switch to Claude|Ir a Claude|Aller à Claude|Vai a Claude|Ir para o Claude|Naar Claude gaan|Przejdź do Claude|Claude'a geç
question|Claude hat eine Frage|Claude has a question|Claude tiene una pregunta|Claude a une question|Claude ha una domanda|O Claude tem uma pergunta|Claude heeft een vraag|Claude ma pytanie|Claude'un bir sorusu var
of|{0} von {1}|{0} of {1}|{0} de {1}|{0} sur {1}|{0} di {1}|{0} de {1}|{0} van {1}|{0} z {1}|{0}/{1}
own|Eigene Antwort|Your own answer|Tu propia respuesta|Ta propre réponse|La tua risposta|Sua própria resposta|Je eigen antwoord|Własna odpowiedź|Kendi yanıtın
orown|Oder eigene Antwort:|Or your own answer:|O tu propia respuesta:|Ou ta propre réponse :|Oppure la tua risposta:|Ou sua própria resposta:|Of je eigen antwoord:|Lub własna odpowiedź:|Ya da kendi yanıtın:
done|Fertig|Done|Listo|Terminé|Fatto|Pronto|Klaar|Gotowe|Tamam
send|Senden|Send|Enviar|Envoyer|Invia|Enviar|Versturen|Wyślij|Gönder
emotes|Emotes|Emotes|Emotes|Emotes|Emote|Emotes|Emotes|Emotki|İfadeler
flip|Backflip|Backflip|Voltereta|Salto arrière|Salto all'indietro|Mortal para trás|Achterwaartse salto|Salto w tył|Ters takla
party|Konfetti|Confetti|Confeti|Confettis|Coriandoli|Confete|Confetti|Konfetti|Konfeti
wave|Winken|Wave|Saludar|Faire coucou|Salutare|Acenar|Zwaaien|Pomachać|El salla
dance|Tanzen|Dance|Bailar|Danser|Ballare|Dançar|Dansen|Tańczyć|Dans et
breakdance|Breakdance|Breakdance|Breakdance|Breakdance|Breakdance|Breakdance|Breakdance|Breakdance|Breakdans
hula|Hula|Hula|Hula|Hula|Hula|Hula|Hula|Hula|Hula
happy|Freuen|Be happy|Alegrarse|Se réjouir|Essere felice|Ficar feliz|Blij zijn|Cieszyć się|Sevin
love|Herzchen|Hearts|Corazones|Cœurs|Cuoricini|Corações|Hartjes|Serduszka|Kalpler
train|Hanteltraining|Lift weights|Levantar pesas|Soulever des haltères|Sollevare pesi|Levantar pesos|Gewichtheffen|Podnosić ciężary|Ağırlık kaldır
watch|Film gucken|Watch a film|Ver una película|Regarder un film|Guardare un film|Ver um filme|Film kijken|Oglądać film|Film izle
game|Mitspielen|Play along|Jugar contigo|Jouer avec toi|Giocare con te|Jogar com você|Meespelen|Grać z tobą|Birlikte oyna
hat|Hut ziehen|Tip his hat|Quitarse el sombrero|Tirer son chapeau|Togliersi il cappello|Tirar o chapéu|Hoed afnemen|Uchylić kapelusza|Şapka çıkar
cocoa|Kakao trinken|Drink cocoa|Beber cacao|Boire un chocolat|Bere una cioccolata|Beber chocolate|Chocolademelk drinken|Wypić kakao|Kakao iç
sad|Traurig|Sad|Triste|Triste|Triste|Triste|Verdrietig|Smutek|Üzgün
startle|Erschrecken|Get startled|Asustarse|Sursauter|Spaventarsi|Levar um susto|Schrikken|Przestraszyć się|İrkil
hobby|Freizeit|Free time|Tiempo libre|Loisirs|Tempo libero|Lazer|Vrije tijd|Czas wolny|Boş zaman
guitar|E-Gitarre spielen|Play the guitar|Tocar la guitarra|Jouer de la guitare|Suonare la chitarra|Tocar guitarra|Gitaar spelen|Grać na gitarze|Gitar çal
skate|Skateboard fahren|Skateboard|Montar en monopatín|Faire du skate|Andare in skateboard|Andar de skate|Skateboarden|Jeździć na deskorolce|Kaykay yap
jetpack|Mit Jetpack fliegen|Fly a jetpack|Volar con jetpack|Voler en jetpack|Volare col jetpack|Voar de jetpack|Vliegen met jetpack|Latać z jetpackiem|Jetpack ile uç
magic|Zaubern|Do magic|Hacer magia|Faire de la magie|Fare magie|Fazer mágica|Goochelen|Czarować|Sihir yap
juggle|Jonglieren|Juggle|Hacer malabares|Jongler|Fare il giocoliere|Fazer malabarismo|Jongleren|Żonglować|Jonglörlük yap
paint|Malen|Paint|Pintar|Peindre|Dipingere|Pintar|Schilderen|Malować|Resim yap
gum|Kaugummi kauen|Blow bubble gum|Hacer un globo de chicle|Faire une bulle de chewing-gum|Fare una bolla di gomma|Fazer bola de chiclete|Kauwgombel blazen|Dmuchać balon z gumy|Sakız patlat
pizza|Pizza essen|Eat pizza|Comer pizza|Manger une pizza|Mangiare la pizza|Comer pizza|Pizza eten|Jeść pizzę|Pizza ye
clothes|Kleidung|Clothes|Ropa|Vêtements|Vestiti|Roupas|Kleding|Ubrania|Giysiler
undress|Alles ausziehen|Take it all off|Quitar todo|Tout enlever|Togli tutto|Tirar tudo|Alles uittrekken|Zdejmij wszystko|Hepsini çıkar
hats|Hüte|Hats|Sombreros|Chapeaux|Cappelli|Chapéus|Hoeden|Nakrycia głowy|Şapkalar
face|Gesicht|Face|Cara|Visage|Viso|Rosto|Gezicht|Twarz|Yüz
neck|Hals|Neck|Cuello|Cou|Collo|Pescoço|Hals|Szyja|Boyun
tophat|Zylinder|Top hat|Chistera|Haut-de-forme|Cilindro|Cartola|Hoge hoed|Cylinder|Silindir
cap|Cap|Cap|Gorra|Casquette|Cappellino|Boné|Pet|Czapka z daszkiem|Kep
crown|Krone|Crown|Corona|Couronne|Corona|Coroa|Kroon|Korona|Taç
cowboy|Cowboy|Cowboy|Vaquero|Cow-boy|Cowboy|Caubói|Cowboy|Kowboj|Kovboy
wizard|Zauberer|Wizard|Mago|Magicien|Mago|Mago|Tovenaar|Czarodziej|Büyücü
partyhat|Partyhut|Party hat|Fiesta|Fête|Festa|Festa|Feesthoed|Impreza|Parti
beanie|Mütze|Beanie|Gorro|Bonnet|Berretto|Gorro|Muts|Czapka|Bere
santa|Nikolaus|Santa|Navidad|Noël|Natale|Natal|Kerstman|Mikołaj|Noel Baba
pirate|Pirat|Pirate|Pirata|Pirate|Pirata|Pirata|Piraat|Pirat|Korsan
viking|Wikinger|Viking|Vikingo|Viking|Vichingo|Viking|Viking|Wiking|Viking
phones|Kopf­hörer|Head­phones|Cascos|Casque|Cuffie|Fones|Kop­telefoon|Słuchawki|Kulaklık
halo|Heiligen­schein|Halo|Aureola|Auréole|Aureola|Auréola|Halo|Aureola|Hale
helmet|Bauhelm|Hard hat|Casco|Casque|Casco|Capacete|Bouwhelm|Kask|Baret
catears|Katze|Cat|Gato|Chat|Gatto|Gato|Kat|Kot|Kedi
bobble|Bommel|Bobble|Pompón|Pompon|Pompon|Pompom|Pompon|Pompon|Ponpon
chef|Koch|Chef|Chef|Toque|Chef|Chef|Kok|Kucharz|Aşçı
bunny|Hase|Bunny|Conejo|Lapin|Coniglio|Coelho|Konijn|Królik|Tavşan
cone|Pylon|Cone|Cono|Cône|Cono|Cone|Pylon|Pachołek|Koni
egg|Spiegelei|Egg|Huevo|Œuf|Uovo|Ovo|Ei|Jajko|Yumurta
beret|Barett|Beret|Boina|Béret|Basco|Boina|Alpino|Beret|Ressam
flowers|Blumen|Flowers|Flores|Fleurs|Fiori|Flores|Bloemen|Kwiaty|Çiçek
cheese|Käse|Cheese|Queso|Fromage|Formaggio|Queijo|Kaas|Ser|Peynir
bucket|Eimer|Bucket|Cubo|Seau|Secchio|Balde|Emmer|Wiadro|Kova
berry|Erdbeere|Straw­berry|Fresa|Fraise|Fragola|Morango|Aardbei|Truskawka|Çilek
fez|Fez|Fez|Fez|Fez|Fez|Fez|Fez|Fez|Fes
fishhat|Fisch|Fish|Pez|Poisson|Pesce|Peixe|Vis|Ryba|Balık
pumpkin|Kürbis|Pumpkin|Calabaza|Citrouille|Zucca|Abóbora|Pompoen|Dynia|Balkabağı
froghat|Frosch|Frog|Rana|Grenouille|Rana|Sapo|Kikker|Żaba|Kurbağa
cupcake|Cupcake|Cupcake|Cupcake|Cupcake|Cupcake|Cupcake|Cupcake|Babeczka|Kapkek
sombrero|Sombrero|Sombrero|Mexicano|Sombrero|Sombrero|Sombrero|Sombrero|Sombrero|Meksika
cactus|Kaktus|Cactus|Cactus|Cactus|Cactus|Cacto|Cactus|Kaktus|Kaktüs
avocado|Avocado|Avocado|Aguacate|Avocat|Avocado|Abacate|Avocado|Awokado|Avokado
mushroom|Pilz|Mushroom|Seta|Cham­pignon|Fungo|Cogumelo|Padden­stoel|Grzyb|Mantar
radish|Radies­chen|Radish|Rábano|Radis|Ravanello|Rabanete|Radijs|Rzodkiew|Turp
feelers|Fühler|Feelers|Antenas|Antennes|Antenne|Antenas|Voelspriet|Czułki|Anten
sushi|Sushi|Sushi|Sushi|Sushi|Sushi|Sushi|Sushi|Sushi|Suşi
captain|Kapitän|Captain|Capitán|Capitaine|Capitano|Capitão|Kapitein|Kapitan|Kaptan
graduate|Doktor­hut|Gra­duate|Birrete|Diplômé|Laurea|Formando|Afstu­deerhoed|Absol­went|Kep
propeller|Propeller|Propeller|Hélice|Hélice|Elica|Hélice|Propeller|Śmigło|Pervane
unicorn|Einhorn|Unicorn|Unicornio|Licorne|Unicorno|Unicórnio|Een­hoorn|Jedno­rożec|Tek boynuz
sprout|Keimling|Sprout|Brote|Pousse|Germo­glio|Broto|Kiem­plant|Kiełek|Filiz
duckhat|Ente|Duck|Pato|Canard|Papera|Pato|Eend|Kaczka|Ördek
burger|Burger|Burger|Hambur­guesa|Burger|Burger|Hambúr­guer|Burger|Burger|Burger
donut|Donut|Donut|Dónut|Donut|Ciam­bella|Rosqui­nha|Donut|Pączek|Donut
jester|Narr|Jester|Bufón|Bouffon|Giullare|Bobo|Nar|Błazen|Soytarı
bearears|Bär|Bear|Oso|Ours|Orso|Urso|Beer|Miś|Ayı
sharkfin|Hai|Shark|Tiburón|Requin|Squalo|Tubarão|Haai|Rekin|Köpek­balığı
antlers|Geweih|Antlers|Cuernos|Bois|Corna|Chifres|Gewei|Poroże|Boynuz
grassblock|Gras­block|Grass block|Bloque de hierba|Bloc d'herbe|Blocco d'erba|Bloco de grama|Gras­blok|Blok trawy|Çimen blok
pineapple|Ananas|Pine­apple|Piña|Ananas|Ananas|Abacaxi|Ananas|Ananas|Ananas
octopus|Krake|Octopus|Pulpo|Pieuvre|Polpo|Polvo|Octopus|Ośmior­nica|Ahtapot
ribbon|Schleife|Bow|Lazo|Nœud|Fiocco|Laço|Strik|Kokarda|Kurdele
candle|Kerze|Candle|Vela|Bougie|Candela|Vela|Kaars|Świeca|Mum
shades|Sonnen­brille|Shades|Gafas de sol|Lunettes de soleil|Occhiali da sole|Óculos de sol|Zonnebril|Okulary słoneczne|Güneş gözlüğü
glasses|Brille|Glasses|Gafas|Lunettes|Occhiali|Óculos|Bril|Okulary|Gözlük
stache|Schnurr­bart|Mous­tache|Bigote|Mous­tache|Baffi|Bigode|Snor|Wąsy|Bıyık
eyepatch|Augen­klappe|Eye patch|Parche|Cache-œil|Benda|Tapa-olho|Ooglap|Opaska|Göz bandı
monocle|Monokel|Monocle|Monóculo|Monocle|Monocolo|Monóculo|Monocle|Monokl|Monokl
clownnose|Clowns­nase|Clown nose|Nariz de payaso|Nez de clown|Naso da clown|Nariz de palhaço|Clowns­neus|Nos klauna|Palyaço burnu
beard|Vollbart|Beard|Barba|Barbe|Barba|Barba|Baard|Broda|Sakal
hearts|Herz­brille|Heart glasses|Gafas corazón|Lunettes cœur|Occhiali a cuore|Óculos coração|Hartjes­bril|Okulary serca|Kalp gözlük
threed|3D-Brille|3D glasses|Gafas 3D|Lunettes 3D|Occhiali 3D|Óculos 3D|3D-bril|Okulary 3D|3B gözlük
bowtie|Fliege|Bow tie|Pajarita|Nœud papillon|Papillon|Gravata-borboleta|Strikje|Muszka|Papyon
scarf|Schal|Scarf|Bufanda|Écharpe|Sciarpa|Cachecol|Sjaal|Szalik|Atkı
necktie|Krawatte|Necktie|Corbata|Cravate|Cravatta|Gravata|Strop­das|Krawat|Kravat
medal|Medaille|Medal|Medalla|Médaille|Medaglia|Medalha|Medaille|Medal|Madalya
bell|Glöck­chen|Bell|Cascabel|Grelot|Campa­nella|Guizo|Belletje|Dzwo­neczek|Çan
lei|Blumen­kette|Flower garland|Collar de flores|Collier de fleurs|Collana di fiori|Colar de flores|Bloemen­slinger|Naszyjnik z kwiatów|Çiçek kolye
bandana|Hals­tuch|Bandana|Pañuelo|Bandana|Bandana|Bandana|Hals­doek|Bandana|Bandana
menucolors|Menüfarben|Menu colours|Colores del menú|Couleurs du menu|Colori del menu|Cores do menu|Menukleuren|Kolory menu|Menü renkleri
buttons|Knöpfe und Rand|Buttons and edge|Botones y borde|Boutons et bord|Pulsanti e bordo|Botões e borda|Knoppen en rand|Przyciski i ramka|Düğmeler ve kenar
ground|Hintergrund|Background|Fondo|Fond|Sfondo|Fundo|Achtergrond|Tło|Arka plan
usual|Wie am Anfang|As at the start|Como al principio|Comme au début|Come all'inizio|Como no começo|Zoals in het begin|Jak na początku|Baştaki gibi
music|Musik|Music|Música|Musique|Musica|Música|Muziek|Muzyka|Müzik
sing|Singen|Sing|Cantar|Chanter|Cantare|Cantar|Zingen|Śpiewać|Şarkı söyle
drums|Schlagzeug|Drums|Batería|Batterie|Batteria|Bateria|Drummen|Perkusja|Davul
dj|DJ|DJ|DJ|DJ|DJ|DJ|DJ|DJ|DJ
piano|Klavier|Piano|Piano|Piano|Pianoforte|Piano|Piano|Pianino|Piyano
conga|Polonäse|Conga line|Conga|Farandole|Trenino|Trenzinho|Polonaise|Wężyk|Konga
robot|Roboter|Robot|Robot|Robot|Robot|Robô|Robot|Robot|Robot
sport|Sport|Sport|Deporte|Sport|Sport|Esporte|Sport|Sport|Spor
soccer|Fußball|Football|Fútbol|Football|Calcio|Futebol|Voetbal|Piłka nożna|Futbol
basket|Basketball|Basketball|Baloncesto|Basket|Pallacanestro|Basquete|Basketbal|Koszykówka|Basketbol
boxing|Boxen|Boxing|Boxeo|Boxe|Pugilato|Boxe|Boksen|Boks|Boks
rope|Seilspringen|Skipping|Saltar a la comba|Corde à sauter|Saltare la corda|Pular corda|Touwtjespringen|Skakanka|İp atla
hoop|Hula-Hoop|Hula hoop|Hula-hoop|Hula-hoop|Hula-hoop|Bambolê|Hoelahoep|Hula-hoop|Hulahop
trampoline|Trampolin|Trampoline|Cama elástica|Trampoline|Trampolino|Trampolim|Trampoline|Trampolina|Trambolin
surf|Surfen|Surf|Surf|Surf|Surf|Surfe|Surfen|Surfing|Sörf
yoga|Yoga|Yoga|Yoga|Yoga|Yoga|Ioga|Yoga|Joga|Yoga
swing|Schaukeln|Swing|Columpio|Balançoire|Altalena|Balanço|Schommelen|Huśtawka|Salıncak
fish|Angeln|Fishing|Pescar|Pêche|Pescare|Pescar|Vissen|Wędkowanie|Balık tut
race|Rennauto|Race car|Coche de carreras|Voiture de course|Auto da corsa|Carro de corrida|Raceauto|Wyścigówka|Yarış arabası
adventure|Abenteuer|Adventure|Aventura|Aventure|Avventura|Aventura|Avontuur|Przygoda|Macera
coaster|Achterbahn|Rollercoaster|Montaña rusa|Montagnes russes|Montagne russe|Montanha-russa|Achtbaan|Kolejka górska|Lunapark treni
firework|Feuerwerk|Fireworks|Fuegos artificiales|Feu d'artifice|Fuochi d'artificio|Fogos de artifício|Vuurwerk|Fajerwerki|Havai fişek
rocket|Raketenwerfer|Rocket launcher|Lanzacohetes|Lance-roquettes|Lanciarazzi|Lança-foguetes|Raketwerper|Wyrzutnia rakiet|Roketatar
moon|Mondlandung|Moon landing|Alunizaje|Alunissage|Allunaggio|Pouso na Lua|Maanlanding|Lądowanie na Księżycu|Ay'a iniş
ufo|UFO|UFO|Ovni|Ovni|UFO|Óvni|Ufo|Ufo|Ufo
balloon|Luftballons|Balloons|Globos|Ballons|Palloncini|Balões|Ballonnen|Baloniki|Balonlar
cannon|Kanone|Cannon|Cañón|Canon|Cannone|Canhão|Kanon|Armata|Top
hero|Superheld|Superhero|Superhéroe|Super-héros|Supereroe|Super-herói|Superheld|Superbohater|Süper kahraman
treasure|Schatzsuche|Treasure hunt|Tesoro|Trésor|Caccia al tesoro|Tesouro|Schat zoeken|Skarb|Hazine
ninja|Ninja|Ninja|Ninja|Ninja|Ninja|Ninja|Ninja|Ninja|Ninja
saber|Lichtschwert|Lightsaber|Sable láser|Sabre laser|Spada laser|Sabre de luz|Lichtzwaard|Miecz świetlny|Işın kılıcı
tornado|Wirbelsturm|Tornado|Tornado|Tornade|Tornado|Tornado|Tornado|Tornado|Kasırga
cosy|Gemütlich|Cosy|A gusto|Tranquille|Relax|Aconchego|Gezellig|Przytulnie|Keyifli
campfire|Lagerfeuer|Campfire|Hoguera|Feu de camp|Falò|Fogueira|Kampvuur|Ognisko|Kamp ateşi
rain|Regenschirm|Umbrella|Paraguas|Parapluie|Ombrello|Guarda-chuva|Paraplu|Parasol|Şemsiye
snowman|Schneemann|Snowman|Muñeco de nieve|Bonhomme de neige|Pupazzo di neve|Boneco de neve|Sneeuwpop|Bałwan|Kardan adam
garden|Blume gießen|Water a flower|Regar una flor|Arroser une fleur|Annaffiare un fiore|Regar uma flor|Bloem water geven|Podlać kwiatek|Çiçek sula
kite|Drachen|Kite|Cometa|Cerf-volant|Aquilone|Pipa|Vlieger|Latawiec|Uçurtma
bubbles|Seifenblasen|Bubbles|Burbujas|Bulles de savon|Bolle di sapone|Bolhas de sabão|Bellen blazen|Bańki mydlane|Baloncuk
selfie|Selfie|Selfie|Selfi|Selfie|Selfie|Selfie|Selfie|Selfie|Özçekim
gift|Geschenk|Gift|Regalo|Cadeau|Regalo|Presente|Cadeau|Prezent|Hediye
cake|Geburtstagstorte|Birthday cake|Tarta|Gâteau|Torta|Bolo|Taart|Tort|Doğum günü pastası
icecream|Eis essen|Ice cream|Helado|Glace|Gelato|Sorvete|IJsje|Lody|Dondurma
read|Buch lesen|Read a book|Leer un libro|Lire un livre|Leggere un libro|Ler um livro|Boek lezen|Czytać książkę|Kitap oku
stars|Sterne gucken|Stargazing|Mirar las estrellas|Regarder les étoiles|Guardare le stelle|Ver as estrelas|Sterren kijken|Oglądać gwiazdy|Yıldızlara bak
silly|Quatsch|Silly|Tonterías|Bêtises|Sciocchezze|Bobagens|Onzin|Wygłupy|Şaka
stack|Stapeln|Stack up|Apilarse|S'empiler|Impilarsi|Empilhar|Stapelen|Wieża|Üst üste
twins|Zwillinge|Twins|Gemelos|Jumeaux|Gemelli|Gêmeos|Tweeling|Bliźniaki|İkizler
ghost|Gespenst|Ghost|Fantasma|Fantôme|Fantasma|Fantasma|Spook|Duch|Hayalet
giant|Riese|Giant|Gigante|Géant|Gigante|Gigante|Reus|Olbrzym|Dev
laugh|Lachen|Laugh|Reír|Rire|Ridere|Rir|Lachen|Śmiech|Kahkaha
sneeze|Niesen|Sneeze|Estornudar|Éternuer|Starnutire|Espirrar|Niezen|Kichnąć|Hapşır
dizzy|Schwindlig|Dizzy|Mareado|Étourdi|Stordito|Tonto|Duizelig|Zawroty głowy|Başı dönüyor
sax|Saxofon|Saxophone|Saxofón|Saxophone|Sassofono|Saxofone|Saxofoon|Saksofon|Saksofon
disco|Discokugel|Disco|Discoteca|Disco|Discoteca|Discoteca|Disco|Dyskoteka|Disko
charmer|Schlange beschwören|Charm a snake|Encantar serpientes|Charmer un serpent|Incantare un serpente|Encantar serpentes|Slangen bezweren|Zaklinacz węży|Yılan oynat
bowling|Bowling|Bowling|Bolos|Bowling|Bowling|Boliche|Bowlen|Kręgle|Bowling
golf|Golf|Golf|Golf|Golf|Golf|Golfe|Golfen|Golf|Golf
ski|Skifahren|Skiing|Esquiar|Skier|Sciare|Esquiar|Skiën|Narty|Kayak
archer|Bogenschießen|Archery|Tiro con arco|Tir à l'arc|Tiro con l'arco|Arco e flecha|Boogschieten|Łucznictwo|Okçuluk
unicycle|Einrad|Unicycle|Monociclo|Monocycle|Monociclo|Monociclo|Eenwieler|Monocykl|Tek teker
pogo|Pogo-Stick|Pogo stick|Saltador pogo|Bâton sauteur|Pogo stick|Pula-pula|Pogostick|Pogo|Zıpzıp
mine|Diamanten abbauen|Mine diamonds|Picar diamantes|Miner des diamants|Scavare diamanti|Minerar diamantes|Diamanten hakken|Kopać diamenty|Elmas kaz
carpet|Fliegender Teppich|Magic carpet|Alfombra mágica|Tapis volant|Tappeto volante|Tapete voador|Vliegend tapijt|Latający dywan|Uçan halı
submarine|U-Boot|Submarine|Submarino|Sous-marin|Sottomarino|Submarino|Duikboot|Łódź podwodna|Denizaltı
portal|Portal|Portal|Portal|Portail|Portale|Portal|Portaal|Portal|Portal
dino|Dino reiten|Ride a dino|Montar un dino|Monter un dino|Cavalcare un dino|Montar num dino|Op een dino rijden|Jazda na dinozaurze|Dinozora bin
bath|Baden|Take a bath|Bañarse|Prendre un bain|Fare il bagno|Tomar banho|In bad gaan|Kąpiel|Banyo yap
hammock|Hängematte|Hammock|Hamaca|Hamac|Amaca|Rede|Hangmat|Hamak|Hamak
sandcastle|Sandburg bauen|Sandcastle|Castillo de arena|Château de sable|Castello di sabbia|Castelo de areia|Zandkasteel|Zamek z piasku|Kumdan kale
popcorn|Popcorn|Popcorn|Palomitas|Pop-corn|Popcorn|Pipoca|Popcorn|Popcorn|Patlamış mısır
banana|Bananenschale|Banana peel|Piel de plátano|Peau de banane|Buccia di banana|Casca de banana|Bananenschil|Skórka od banana|Muz kabuğu
pie|Torte ins Gesicht|Pie in the face|Tartazo en la cara|Tarte à la crème|Torta in faccia|Torta na cara|Taart in het gezicht|Tort w twarz|Yüze pasta
melt|Schmelzen|Melt|Derretirse|Fondre|Sciogliersi|Derreter|Smelten|Topnieć|Eri
companions|Begleiter|Companions|Compañeros|Compagnons|Compagni|Companheiros|Metgezellen|Towarzysze|Yoldaşlar
ladybug|Marienkäfer|Ladybug|Mariquita|Coccinelle|Coccinella|Joaninha|Lieveheersbeestje|Biedronka|Uğur böceği
beetle|Käfer|Beetle|Escarabajo|Scarabée|Scarabeo|Besouro|Kever|Żuk|Böcek
bee|Biene|Bee|Abeja|Abeille|Ape|Abelha|Bij|Pszczoła|Arı
butterfly|Schmetter­ling|Butterfly|Mariposa|Papillon|Farfalla|Borboleta|Vlinder|Motyl|Kelebek
firefly|Glüh­würmchen|Firefly|Luciérnaga|Luciole|Lucciola|Vaga-lume|Vuurvliegje|Świetlik|Ateş böceği
snail|Schnecke|Snail|Caracol|Escargot|Lumaca|Caracol|Slak|Ślimak|Salyangoz
caterpillar|Raupe|Caterpillar|Oruga|Chenille|Bruco|Lagarta|Rups|Gąsienica|Tırtıl
frog|Frosch|Frog|Rana|Grenouille|Rana|Sapo|Kikker|Żaba|Kurbağa
chick|Küken|Chick|Pollito|Poussin|Pulcino|Pintinho|Kuiken|Kurczaczek|Civciv
cat|Katze|Cat|Gato|Chat|Gatto|Gato|Kat|Kot|Kedi
hedgehog|Igel|Hedgehog|Erizo|Hérisson|Riccio|Ouriço|Egel|Jeż|Kirpi
penguin|Pinguin|Penguin|Pingüino|Pingouin|Pinguino|Pinguim|Pinguïn|Pingwin|Penguen
mouse|Maus|Mouse|Ratón|Souris|Topo|Rato|Muis|Mysz|Fare
slime|Schleim|Slime|Slime|Slime|Slime|Slime|Slijm|Szlam|Balçık
bat|Fleder­maus|Bat|Murcié­lago|Chauve-souris|Pipi­strello|Morcego|Vleer­muis|Nietoperz|Yarasa
mini|Mini-Clawd|Mini Clawd|Mini-Clawd|Mini-Clawd|Mini Clawd|Mini-Clawd|Mini-Clawd|Mini-Clawd|Mini Clawd
companionhint|Bis zu drei kommen mit. Sie laufen ihm nach, auf dem Desktop und in der App.|Up to three come along. They follow him, on the desktop and in the app.|Hasta tres lo acompañan. Lo siguen en el escritorio y en la app.|Jusqu'à trois l'accompagnent. Ils le suivent, sur le bureau et dans l'app.|Fino a tre lo accompagnano. Lo seguono sul desktop e nell'app.|Até três vão junto. Eles o seguem na área de trabalho e no app.|Er kunnen er drie mee. Ze volgen hem, op het bureaublad en in de app.|Może ich być troje. Idą za nim na pulpicie i w aplikacji.|En fazla üçü gelir. Onu masaüstünde ve uygulamada izlerler.
skin|Mein Skin|My skin|Mi skin|Mon skin|La mia skin|Minha skin|Mijn skin|Mój skin|Skinim
skintitle|Dein Minecraft-Skin|Your Minecraft skin|Tu skin de Minecraft|Ton skin Minecraft|La tua skin di Minecraft|Sua skin do Minecraft|Je Minecraft-skin|Twój skin z Minecrafta|Minecraft skinin
skinhint|Zieh die PNG deines Skins hier rein oder füg sie mit Strg+V ein. Dann läuft deine Figur mit.|Drop the PNG of your skin here or paste it with Ctrl+V. Then your figure comes along.|Arrastra aquí el PNG de tu skin o pégalo con Ctrl+V. Tu figura lo acompañará.|Dépose ici le PNG de ton skin ou colle-le avec Ctrl+V. Ton personnage l'accompagnera.|Trascina qui il PNG della tua skin o incollalo con Ctrl+V. Il tuo personaggio verrà con lui.|Arraste o PNG da sua skin para cá ou cole com Ctrl+V. Seu personagem vai junto.|Sleep de PNG van je skin hierheen of plak hem met Ctrl+V. Dan loopt je poppetje mee.|Przeciągnij tu PNG swojego skina albo wklej go przez Ctrl+V. Twoja postać pójdzie z nim.|Skininin PNG dosyasını buraya sürükle ya da Ctrl+V ile yapıştır. Karakterin onunla gelir.
skinpick|PNG auswählen|Choose a PNG|Elegir PNG|Choisir un PNG|Scegli PNG|Escolher PNG|PNG kiezen|Wybierz PNG|PNG seç
skinother|Anderer Skin|Another skin|Otra skin|Autre skin|Altra skin|Outra skin|Andere skin|Inny skin|Başka skin
skinforget|Entfernen|Remove|Quitar|Retirer|Rimuovi|Remover|Verwijderen|Usuń|Kaldır
noskin|Das ist kein Minecraft-Skin. Er muss eine PNG mit 64 × 64 Pixeln sein.|That is not a Minecraft skin. It has to be a PNG of 64 × 64 pixels.|Eso no es una skin de Minecraft. Debe ser un PNG de 64 × 64 píxeles.|Ce n'est pas un skin Minecraft. Il faut un PNG de 64 × 64 pixels.|Non è una skin di Minecraft. Deve essere un PNG di 64 × 64 pixel.|Isso não é uma skin do Minecraft. Precisa ser um PNG de 64 × 64 pixels.|Dat is geen Minecraft-skin. Het moet een PNG van 64 × 64 pixels zijn.|To nie jest skin z Minecrafta. Musi to być PNG 64 × 64 piksele.|Bu bir Minecraft skini değil. 64 × 64 piksellik bir PNG olmalı.
nocompanion|Alle nach Hause schicken|Send them all home|Mandarlos a casa|Les renvoyer chez eux|Mandali tutti a casa|Mandar todos para casa|Allemaal naar huis sturen|Odeślij wszystkich do domu|Hepsini eve gönder
tabchats|Chats|Chats|Chats|Chats|Chat|Chats|Chats|Czaty|Sohbetler
tablook|Aussehen|Look|Aspecto|Apparence|Aspetto|Aparência|Uiterlijk|Wygląd|Görünüm
tabfun|Spaß|Fun|Diversión|Plaisir|Svago|Diversão|Plezier|Zabawa|Eğlence
tabset|Einstellungen|Settings|Ajustes|Réglages|Impostazioni|Ajustes|Instellingen|Ustawienia|Ayarlar
show|Vorführen|Show|Mostrar|Montrer|Mostra|Mostrar|Laten zien|Pokaż|Göster
onoff|Ein- und ausschalten|Switch on and off|Activar y desactivar|Activer ou désactiver|Attiva e disattiva|Ligar e desligar|Aan- en uitzetten|Włącz i wyłącz|Aç ve kapat
showhint|Klick auf ein Emote, und er macht es sofort.|Click an emote and he does it at once.|Haz clic en un emote y lo hará al momento.|Clique sur un emote et il le fait aussitôt.|Fai clic su un'emote e la fa subito.|Clique em um emote e ele faz na hora.|Klik op een emote en hij doet het meteen.|Kliknij emotkę, a od razu ją pokaże.|Bir ifadeye tıkla, hemen yapsın.
surprise|Überrasch mich|Surprise me|Sorpréndeme|Surprends-moi|Sorprendimi|Me surpreenda|Verras me|Zaskocz mnie|Beni şaşırt
colors|Farben|Colours|Colores|Couleurs|Colori|Cores|Kleuren|Kolory|Renkler
parachute|Fallschirm|Parachute|Paracaídas|Parachute|Paracadute|Paraquedas|Parachute|Spadochron|Paraşüt
firstcolor|Erste Farbe|First colour|Primer color|Première couleur|Primo colore|Primeira cor|Eerste kleur|Pierwszy kolor|Birinci renk
secondcolor|Zweite Farbe|Second colour|Segundo color|Deuxième couleur|Secondo colore|Segunda cor|Tweede kleur|Drugi kolor|İkinci renk
chutehint|Er geht auf, wenn du Clawd von weit oben fallen lässt.|It opens when you drop Clawd from high up.|Se abre cuando sueltas a Clawd desde muy arriba.|Il s'ouvre quand tu lâches Clawd de très haut.|Si apre quando lasci cadere Clawd dall'alto.|Ele abre quando você solta o Clawd lá do alto.|Hij gaat open als je Clawd van hoog laat vallen.|Otwiera się, gdy upuścisz Clawda z wysoka.|Clawd'ı yüksekten bırakınca açılır.
facts|Unnützes Wissen|Useless facts|Datos inútiles|Savoir inutile|Curiosità inutili|Fatos inúteis|Nutteloze weetjes|Zbędna wiedza|Gereksiz bilgiler
birthdays|Geburtstage|Birthdays|Cumpleaños|Anniversaires|Compleanni|Aniversários|Verjaardagen|Urodziny|Doğum günleri
behaviour|Verhalten|Behaviour|Comportamiento|Comportement|Comportamento|Comportamento|Gedrag|Zachowanie|Davranış
general|Allgemein|General|General|Général|Generale|Geral|Algemeen|Ogólne|Genel
howlively|Wie lebhaft ist er?|How lively is he?|¿Qué tan animado es?|Est-il remuant ?|Quanto è vivace?|Quão animado ele é?|Hoe levendig is hij?|Jak bardzo jest żywy?|Ne kadar hareketli?
never|Nie|Never|Nunca|Jamais|Mai|Nunca|Nooit|Nigdy|Asla
calm|Ruhig|Calm|Tranquilo|Calme|Calmo|Calmo|Rustig|Spokojny|Sakin
usualpace|Normal|Normal|Normal|Normal|Normale|Normal|Normaal|Normalny|Normal
lively|Lebhaft|Lively|Animado|Vif|Vivace|Animado|Levendig|Żywy|Hareketli
verylively|Sehr lebhaft|Very lively|Muy animado|Très vif|Molto vivace|Muito animado|Heel levendig|Bardzo żywy|Çok hareketli
everyso|Er macht von selbst alle {0} bis {1} ein Emote.|He does an emote of his own every {0} to {1}.|Hace un emote por su cuenta cada {0} a {1}.|Il fait de lui-même un emote toutes les {0} à {1}.|Fa un'emote da solo ogni {0}-{1}.|Ele faz um emote sozinho a cada {0} a {1}.|Hij doet uit zichzelf elke {0} tot {1} een emote.|Sam robi emotkę co {0} do {1}.|Kendiliğinden {0} ile {1} arasında bir ifade yapar.
neverso|Von selbst macht er kein Emote.|He does no emotes of his own.|No hace emotes por su cuenta.|Il ne fait aucun emote de lui-même.|Da solo non fa emote.|Ele não faz emotes sozinho.|Uit zichzelf doet hij geen emotes.|Sam nie robi emotek.|Kendiliğinden ifade yapmaz.
earliest|Frühestens nach|At the earliest after|Como pronto tras|Au plus tôt après|Al più presto dopo|No mínimo após|Op zijn vroegst na|Najwcześniej po|En erken
latest|Spätestens nach|At the latest after|Como tarde tras|Au plus tard après|Al più tardi dopo|No máximo após|Op zijn laatst na|Najpóźniej po|En geç
seconds|{0} Sek.|{0} s|{0} s|{0} s|{0} s|{0} s|{0} sec.|{0} s|{0} sn
mins|{0} Min.|{0} min|{0} min|{0} min|{0} min|{0} min|{0} min.|{0} min|{0} dk
fps|Bilder pro Sekunde (FPS)|Frames per second (FPS)|Imágenes por segundo (FPS)|Images par seconde (FPS)|Fotogrammi al secondo (FPS)|Quadros por segundo (FPS)|Beelden per seconde (FPS)|Klatki na sekundę (FPS)|Saniyedeki kare (FPS)
fpshint|Mehr ist flüssiger, kostet aber Leistung. Dein Bildschirm zeigt höchstens {0}.|More is smoother but takes more power. Your screen shows {0} at most.|Más es más fluido, pero consume más. Tu pantalla muestra {0} como máximo.|Plus, c'est plus fluide, mais plus gourmand. Ton écran en affiche {0} au plus.|Di più è più fluido ma consuma di più. Il tuo schermo ne mostra al massimo {0}.|Mais é mais fluido, mas consome mais. Sua tela mostra no máximo {0}.|Meer is vloeiender, maar kost meer kracht. Je scherm toont er hoogstens {0}.|Więcej to płynniej, ale kosztuje moc. Twój ekran pokazuje najwyżej {0}.|Fazlası daha akıcıdır ama güç harcar. Ekranın en çok {0} gösterir.
hops|Springt herum und prallt ab|Jumps and bounces around|Salta y rebota por ahí|Saute et rebondit partout|Salta e rimbalza in giro|Pula e quica por aí|Springt en stuitert rond|Skacze i odbija się|Zıplar ve sekerek gezer
sits|Setzt sich auf Fenster|Sits on windows|Se sienta en las ventanas|S'assoit sur les fenêtres|Si siede sulle finestre|Senta nas janelas|Gaat op vensters zitten|Siada na oknach|Pencerelerin üstüne oturur
climb|Auf ein Fenster springen|Jump onto a window|Saltar a una ventana|Sauter sur une fenêtre|Saltare su una finestra|Pular numa janela|Op een venster springen|Wskocz na okno|Bir pencereye atla
bdyou|Dein Geburtstag|Your birthday|Tu cumpleaños|Ton anniversaire|Il tuo compleanno|Seu aniversário|Jouw verjaardag|Twoje urodziny|Doğum günün
bdclawd|Clawds Geburtstag|Clawd's birthday|Cumpleaños de Clawd|Anniversaire de Clawd|Compleanno di Clawd|Aniversário do Clawd|Clawds verjaardag|Urodziny Clawda|Clawd'ın doğum günü
bdother|Jemand anderes|Someone else|Otra persona|Quelqu'un d'autre|Qualcun altro|Outra pessoa|Iemand anders|Ktoś inny|Başka biri
bdname|Wie heißt die Person?|What is their name?|¿Cómo se llama?|Comment s'appelle cette personne ?|Come si chiama?|Como a pessoa se chama?|Hoe heet die persoon?|Jak ma na imię?|Adı ne?
bdmonth|In welchem Monat?|In which month?|¿En qué mes?|En quel mois ?|In che mese?|Em que mês?|In welke maand?|W którym miesiącu?|Hangi ayda?
bdday|An welchem Tag?|On which day?|¿Qué día?|Quel jour ?|In che giorno?|Em que dia?|Op welke dag?|Którego dnia?|Hangi gün?
bdenter|Eintragen|Enter|Añadir|Ajouter|Aggiungi|Adicionar|Invoeren|Wpisz|Ekle
bdchange|Ändern|Change|Cambiar|Modifier|Cambia|Alterar|Wijzigen|Zmień|Değiştir
bdremove|Löschen|Delete|Borrar|Supprimer|Elimina|Excluir|Verwijderen|Usuń|Sil
bdnone|Noch nicht eingetragen|Not entered yet|Aún sin añadir|Pas encore indiqué|Non ancora inserito|Ainda não informado|Nog niet ingevuld|Jeszcze nie wpisano|Henüz girilmedi
bdtoday|heute!|today!|¡hoy!|aujourd'hui !|oggi!|hoje!|vandaag!|dzisiaj!|bugün!
bdtomorrow|morgen|tomorrow|mañana|demain|domani|amanhã|morgen|jutro|yarın
bdin|in {0} Tagen|in {0} days|en {0} días|dans {0} jours|tra {0} giorni|em {0} dias|over {0} dagen|za {0} dni|{0} gün sonra
bdhint|An dem Tag trägt Clawd einen Partyhut, backt Torte und gratuliert.|On that day Clawd wears a party hat, bakes a cake and congratulates.|Ese día Clawd lleva gorro de fiesta, hace una tarta y felicita.|Ce jour-là, Clawd met un chapeau de fête, fait un gâteau et félicite.|Quel giorno Clawd mette il cappellino, fa la torta e gli auguri.|Nesse dia o Clawd usa chapéu de festa, faz um bolo e dá os parabéns.|Op die dag draagt Clawd een feesthoed, bakt hij taart en feliciteert hij.|Tego dnia Clawd zakłada czapeczkę, piecze tort i składa życzenia.|O gün Clawd parti şapkası takar, pasta yapar ve kutlar.
bdhappy|Alles Gute zum Geburtstag!|Happy birthday!|¡Feliz cumpleaños!|Joyeux anniversaire !|Buon compleanno!|Feliz aniversário!|Gefeliciteerd met je verjaardag!|Wszystkiego najlepszego!|Doğum günün kutlu olsun!
bdyoutext|Clawd hat dir eine Torte gebacken. Lass dich heute richtig feiern!|Clawd baked you a cake. Have a wonderful day!|Clawd te ha hecho una tarta. ¡Que tengas un día genial!|Clawd t'a fait un gâteau. Passe une super journée !|Clawd ti ha fatto una torta. Passa una splendida giornata!|O Clawd fez um bolo para você. Tenha um ótimo dia!|Clawd heeft een taart voor je gebakken. Maak er een mooie dag van!|Clawd upiekł ci tort. Miłego świętowania!|Clawd sana pasta yaptı. Harika bir gün geçir!
bdclawdtext|Clawd hat heute Geburtstag und freut sich über jeden Klick.|It is Clawd's birthday today, and every click makes him happy.|Hoy es el cumpleaños de Clawd y cada clic lo alegra.|C'est l'anniversaire de Clawd, et chaque clic lui fait plaisir.|Oggi è il compleanno di Clawd e ogni clic lo rende felice.|Hoje é aniversário do Clawd, e cada clique o deixa feliz.|Clawd is vandaag jarig en is blij met elke klik.|Clawd ma dziś urodziny i cieszy się z każdego kliknięcia.|Bugün Clawd'ın doğum günü, her tıklama onu sevindirir.
bdnametext|{0} hat heute Geburtstag. Vergiss nicht zu gratulieren!|It is {0}'s birthday today. Don't forget to congratulate!|Hoy es el cumpleaños de {0}. ¡No olvides felicitar!|C'est l'anniversaire de {0}. N'oublie pas de le souhaiter !|Oggi è il compleanno di {0}. Non dimenticare gli auguri!|Hoje é aniversário de {0}. Não se esqueça de dar os parabéns!|{0} is vandaag jarig. Vergeet niet te feliciteren!|{0} ma dziś urodziny. Nie zapomnij o życzeniach!|Bugün {0} için doğum günü. Kutlamayı unutma!
bdsoon|Morgen hat {0} Geburtstag.|It is {0}'s birthday tomorrow.|Mañana es el cumpleaños de {0}.|Demain, c'est l'anniversaire de {0}.|Domani è il compleanno di {0}.|Amanhã é aniversário de {0}.|Morgen is {0} jarig.|Jutro {0} ma urodziny.|Yarın {0} için doğum günü.
thanks|Danke, Clawd!|Thanks, Clawd!|¡Gracias, Clawd!|Merci, Clawd !|Grazie, Clawd!|Valeu, Clawd!|Dank je, Clawd!|Dzięki, Clawd!|Teşekkürler Clawd!
another|Noch eins|Another one|Otro|Encore un|Un altro|Mais um|Nog een|Jeszcze jedno|Bir tane daha
factwait|Clawd zählt noch …|Clawd is still counting …|Clawd sigue contando …|Clawd compte encore …|Clawd sta ancora contando …|O Clawd ainda está contando …|Clawd is nog aan het tellen …|Clawd jeszcze liczy …|Clawd hâlâ sayıyor …
factnone|Clawd weiß noch nichts. Mach erst ein bisschen was mit Claude.|Clawd knows nothing yet. Do a little with Claude first.|Clawd aún no sabe nada. Haz primero algo con Claude.|Clawd ne sait encore rien. Fais d'abord un peu de choses avec Claude.|Clawd non sa ancora nulla. Prima fai qualcosa con Claude.|O Clawd ainda não sabe nada. Faça algo com o Claude primeiro.|Clawd weet nog niets. Doe eerst iets met Claude.|Clawd jeszcze nic nie wie. Zrób najpierw coś z Claude.|Clawd henüz bir şey bilmiyor. Önce Claude ile biraz çalış.
factlocal|Clawd zählt das auf diesem PC aus deinen Claude-Sitzungen. Nichts davon verlässt ihn.|Clawd counts this on this PC from your Claude sessions. None of it leaves it.|Clawd lo cuenta en este PC a partir de tus sesiones de Claude. Nada sale de él.|Clawd compte cela sur ce PC dans tes sessions Claude. Rien n'en sort.|Clawd lo conta su questo PC dalle tue sessioni di Claude. Nulla ne esce.|O Clawd conta isso neste PC, nas suas sessões do Claude. Nada sai dele.|Clawd telt dit op deze pc uit je Claude-sessies. Niets ervan verlaat hem.|Clawd liczy to na tym komputerze z twoich sesji Claude. Nic go nie opuszcza.|Clawd bunu bu bilgisayarda Claude oturumlarından sayar. Hiçbiri dışarı çıkmaz.
ownwindow|Clawds Fenster|Clawd's window|La ventana de Clawd|La fenêtre de Clawd|La finestra di Clawd|A janela do Clawd|Clawds venster|Okno Clawda|Clawd'ın penceresi
openwindow|Eigenes Fenster öffnen|Open his own window|Abrir su propia ventana|Ouvrir sa propre fenêtre|Apri la sua finestra|Abrir a janela dele|Zijn eigen venster openen|Otwórz jego okno|Kendi penceresini aç
windowhint|Dort hat er eine kleine Bühne: Du kannst ihn packen und herumwerfen und alles ausprobieren.|There he has a little stage: you can grab him, throw him around and try everything.|Allí tiene un pequeño escenario: puedes agarrarlo, lanzarlo y probarlo todo.|Il y a une petite scène : tu peux l'attraper, le lancer et tout essayer.|Lì ha un piccolo palco: puoi prenderlo, lanciarlo e provare tutto.|Lá ele tem um pequeno palco: você pode pegá-lo, jogá-lo e testar tudo.|Daar heeft hij een klein podium: je kunt hem pakken, gooien en alles proberen.|Ma tam małą scenę: możesz go chwytać, rzucać i wszystko wypróbować.|Orada küçük bir sahnesi var: onu tutup fırlatabilir, her şeyi deneyebilirsin.
f_prompts|Du hast Claude schon {0} Nachrichten geschrieben.|You have written Claude {0} messages so far.|Ya le has escrito {0} mensajes a Claude.|Tu as déjà écrit {0} messages à Claude.|Hai già scritto {0} messaggi a Claude.|Você já escreveu {0} mensagens ao Claude.|Je hebt Claude al {0} berichten geschreven.|Liczba twoich wiadomości do Claude: {0}.|Claude'a şimdiye kadar {0} mesaj yazdın.
f_answers|Claude hat dir {0}-mal geantwortet. Gemeckert hat er dabei nie.|Claude has answered you {0} times. Never once did it complain.|Claude te ha respondido {0} veces. Nunca se ha quejado.|Claude t'a répondu {0} fois. Sans jamais râler.|Claude ti ha risposto {0} volte. Senza mai lamentarsi.|O Claude respondeu a você {0} vezes. Nunca reclamou.|Claude heeft je {0} keer geantwoord. Zonder ooit te klagen.|Liczba odpowiedzi Claude: {0}. Ani jednej skargi.|Claude sana {0} kez yanıt verdi. Hiç şikâyet etmedi.
f_commands|Claude hat auf diesem PC {0} Befehle ausgeführt.|Claude has run {0} commands on this PC.|Claude ha ejecutado {0} comandos en este PC.|Claude a exécuté {0} commandes sur ce PC.|Claude ha eseguito {0} comandi su questo PC.|O Claude executou {0} comandos neste PC.|Claude heeft op deze pc {0} opdrachten uitgevoerd.|Liczba poleceń wykonanych przez Claude na tym komputerze: {0}.|Claude bu bilgisayarda {0} komut çalıştırdı.
f_lines|Claude hat {0} Zeilen für dich geschrieben. Ausgedruckt wären das {1} Seiten.|Claude has written {0} lines for you. Printed, that would be {1} pages.|Claude ha escrito {0} líneas para ti. Impresas serían {1} páginas.|Claude a écrit {0} lignes pour toi. Imprimées, cela ferait {1} pages.|Claude ha scritto {0} righe per te. Stampate sarebbero {1} pagine.|O Claude escreveu {0} linhas para você. Impressas, seriam {1} páginas.|Claude heeft {0} regels voor je geschreven. Geprint zijn dat {1} pagina's.|Liczba wierszy napisanych przez Claude: {0}. W druku: {1} stron.|Claude senin için {0} satır yazdı. Yazdırılsa {1} sayfa olurdu.
f_paper|Alle Zeilen von Claude untereinander wären {0} Meter lang.|All of Claude's lines one below the other would be {0} metres long.|Todas las líneas de Claude, una bajo otra, medirían {0} metros.|Toutes les lignes de Claude mises bout à bout feraient {0} mètres.|Tutte le righe di Claude una sotto l'altra sarebbero lunghe {0} metri.|Todas as linhas do Claude, uma abaixo da outra, teriam {0} metros.|Alle regels van Claude onder elkaar zijn {0} meter lang.|Wszystkie wiersze Claude jeden pod drugim miałyby {0} m długości.|Claude'un tüm satırları alt alta {0} metre ederdi.
f_words|Claude hat dir {0} Wörter geschrieben. Ein dicker Roman hat ungefähr 100.000.|Claude has written you {0} words. A thick novel has about 100,000.|Claude te ha escrito {0} palabras. Una novela gruesa tiene unas 100.000.|Claude t'a écrit {0} mots. Un gros roman en compte environ 100 000.|Claude ti ha scritto {0} parole. Un grosso romanzo ne ha circa 100.000.|O Claude escreveu {0} palavras para você. Um romance grosso tem umas 100.000.|Claude heeft je {0} woorden geschreven. Een dikke roman heeft er zo'n 100.000.|Liczba słów, które napisał ci Claude: {0}. Gruba powieść ma ich około 100 000.|Claude sana {0} sözcük yazdı. Kalın bir romanda yaklaşık 100.000 vardır.
f_aloud|Wollte Clawd dir alles vorlesen, was Claude geschrieben hat, bräuchte er {0} Stunden.|If Clawd read you everything Claude wrote, it would take him {0} hours.|Si Clawd te leyera todo lo que escribió Claude, tardaría {0} horas.|Si Clawd te lisait tout ce que Claude a écrit, il lui faudrait {0} heures.|Se Clawd ti leggesse tutto ciò che Claude ha scritto, ci metterebbe {0} ore.|Se o Clawd lesse tudo o que o Claude escreveu, levaria {0} horas.|Als Clawd alles zou voorlezen wat Claude schreef, duurde dat {0} uur.|Przeczytanie na głos wszystkiego, co napisał Claude, zajęłoby Clawdowi {0} godz.|Clawd, Claude'un yazdığı her şeyi okusaydı {0} saat sürerdi.
f_files|Claude hat {0} verschiedene Dateien für dich bearbeitet.|Claude has worked on {0} different files for you.|Claude ha trabajado en {0} archivos distintos para ti.|Claude a travaillé sur {0} fichiers différents pour toi.|Claude ha lavorato su {0} file diversi per te.|O Claude mexeu em {0} arquivos diferentes para você.|Claude heeft {0} verschillende bestanden voor je bewerkt.|Liczba plików, nad którymi pracował Claude: {0}.|Claude senin için {0} farklı dosya üzerinde çalıştı.
f_reads|Claude hat {0}-mal in eine Datei geschaut.|Claude has looked into a file {0} times.|Claude ha mirado un archivo {0} veces.|Claude a regardé dans un fichier {0} fois.|Claude ha guardato in un file {0} volte.|O Claude olhou um arquivo {0} vezes.|Claude heeft {0} keer in een bestand gekeken.|Ile razy Claude zajrzał do pliku: {0}.|Claude {0} kez bir dosyaya baktı.
f_web|Claude hat {0}-mal für dich im Internet nachgesehen.|Claude has looked something up online for you {0} times.|Claude ha buscado algo en internet por ti {0} veces.|Claude a cherché {0} fois quelque chose en ligne pour toi.|Claude ha cercato qualcosa online per te {0} volte.|O Claude pesquisou na internet para você {0} vezes.|Claude heeft {0} keer iets voor je opgezocht op internet.|Ile razy Claude szukał czegoś dla ciebie w internecie: {0}.|Claude senin için {0} kez internete baktı.
f_hour|Am liebsten schreibst du Claude gegen {0} Uhr.|Your favourite time to write to Claude is around {0}:00.|Tu hora favorita para escribir a Claude es sobre las {0}:00.|Ton heure préférée pour écrire à Claude : vers {0} h.|La tua ora preferita per scrivere a Claude è verso le {0}.|Seu horário favorito para escrever ao Claude é por volta das {0}h.|Het liefst schrijf je Claude rond {0} uur.|Najchętniej piszesz do Claude około {0}:00.|Claude'a en çok saat {0} civarında yazıyorsun.
f_night|{0} Nachrichten kamen zwischen Mitternacht und 5 Uhr. Schläfst du eigentlich?|{0} messages came between midnight and 5 am. Do you ever sleep?|{0} mensajes llegaron entre medianoche y las 5. ¿Tú duermes?|{0} messages sont arrivés entre minuit et 5 h. Tu dors, parfois ?|{0} messaggi sono arrivati tra mezzanotte e le 5. Ma dormi?|{0} mensagens chegaram entre meia-noite e 5h. Você dorme?|{0} berichten kwamen tussen middernacht en 5 uur. Slaap je wel?|Wiadomości między północą a 5 rano: {0}. Czy ty w ogóle śpisz?|{0} mesaj gece yarısı ile 05.00 arasında geldi. Hiç uyuyor musun?
f_streak|Deine längste Serie: {0} Tage hintereinander mit Claude.|Your longest streak: {0} days in a row with Claude.|Tu racha más larga: {0} días seguidos con Claude.|Ta plus longue série : {0} jours d'affilée avec Claude.|La tua serie più lunga: {0} giorni di fila con Claude.|Sua maior sequência: {0} dias seguidos com o Claude.|Je langste reeks: {0} dagen achter elkaar met Claude.|Twoja najdłuższa seria z Claude, w dniach: {0}.|En uzun serin: Claude ile art arda {0} gün.
f_days|An {0} Tagen hast du etwas mit Claude gemacht, zum ersten Mal am {1}.|You did something with Claude on {0} days, first on {1}.|Has hecho algo con Claude en {0} días, el primero el {1}.|Tu as fait quelque chose avec Claude {0} jours, la première fois le {1}.|Hai fatto qualcosa con Claude in {0} giorni, la prima volta il {1}.|Você fez algo com o Claude em {0} dias, o primeiro em {1}.|Op {0} dagen heb je iets met Claude gedaan, voor het eerst op {1}.|Liczba dni z Claude: {0}, pierwszy raz {1}.|Claude ile {0} gün bir şeyler yaptın, ilki {1}.
f_busiest|Dein fleißigster Tag war der {0}: {1} Nachrichten.|Your busiest day was {0}: {1} messages.|Tu día más activo fue el {0}: {1} mensajes.|Ta journée la plus active : le {0}, avec {1} messages.|Il tuo giorno più intenso è stato il {0}: {1} messaggi.|Seu dia mais ativo foi {0}: {1} mensagens.|Je drukste dag was {0}: {1} berichten.|Twój najbardziej pracowity dzień: {0}, wiadomości: {1}.|En yoğun günün {0}: {1} mesaj.
f_please|Du hast {0}-mal Bitte oder Danke gesagt. Das merkt sich Clawd.|You said please or thank you {0} times. Clawd remembers that.|Has dicho por favor o gracias {0} veces. Clawd lo recuerda.|Tu as dit merci ou s'il te plaît {0} fois. Clawd s'en souvient.|Hai detto per favore o grazie {0} volte. Clawd se lo ricorda.|Você disse por favor ou obrigado {0} vezes. O Clawd se lembra.|Je zei {0} keer alsjeblieft of bedankt. Clawd onthoudt dat.|Ile razy padło proszę lub dziękuję: {0}. Clawd to pamięta.|{0} kez lütfen ya da teşekkürler dedin. Clawd bunu unutmaz.
f_longest|Deine längste Nachricht an Claude hatte {0} Wörter.|Your longest message to Claude had {0} words.|Tu mensaje más largo a Claude tenía {0} palabras.|Ton plus long message à Claude comptait {0} mots.|Il tuo messaggio più lungo a Claude aveva {0} parole.|Sua mensagem mais longa ao Claude tinha {0} palavras.|Je langste bericht aan Claude had {0} woorden.|Twoja najdłuższa wiadomość do Claude, w słowach: {0}.|Claude'a en uzun mesajın {0} sözcüktü.
f_tokens|Claude hat für dich {0} Tokens geschrieben. Ein Token ist ein Stückchen Wort.|Claude has written {0} tokens for you. A token is a little piece of a word.|Claude ha escrito {0} tokens para ti. Un token es un trocito de palabra.|Claude a écrit {0} tokens pour toi. Un token est un petit bout de mot.|Claude ha scritto {0} token per te. Un token è un pezzetto di parola.|O Claude escreveu {0} tokens para você. Um token é um pedacinho de palavra.|Claude heeft {0} tokens voor je geschreven. Een token is een stukje woord.|Liczba tokenów napisanych przez Claude: {0}. Token to kawałek słowa.|Claude senin için {0} token yazdı. Token, sözcüğün küçük bir parçasıdır.
f_sessions|Ihr hattet schon {0} Sitzungen zusammen.|You have had {0} sessions together.|Ya habéis tenido {0} sesiones juntos.|Vous avez déjà eu {0} sessions ensemble.|Avete già avuto {0} sessioni insieme.|Vocês já tiveram {0} sessões juntos.|Jullie hadden al {0} sessies samen.|Liczba waszych wspólnych sesji: {0}.|Birlikte {0} oturumunuz oldu.
f_tools|Claude hat {0}-mal zu einem Werkzeug gegriffen. Einen Hammer hatte er nie dabei.|Claude has reached for a tool {0} times. It was never a hammer.|Claude ha usado una herramienta {0} veces. Nunca fue un martillo.|Claude a pris un outil {0} fois. Ce n'était jamais un marteau.|Claude ha usato uno strumento {0} volte. Mai un martello.|O Claude usou uma ferramenta {0} vezes. Nunca foi um martelo.|Claude pakte {0} keer een gereedschap. Het was nooit een hamer.|Ile razy Claude sięgnął po narzędzie: {0}. Nigdy nie był to młotek.|Claude {0} kez bir alete uzandı. Hiçbiri çekiç değildi.
f_thrown|Du hast Clawd schon {0}-mal geworfen. Ihm ist immer noch ein bisschen schwindlig.|You have thrown Clawd {0} times. He is still a little dizzy.|Has lanzado a Clawd {0} veces. Sigue un poco mareado.|Tu as lancé Clawd {0} fois. Il a encore un peu le tournis.|Hai lanciato Clawd {0} volte. Gli gira ancora un po' la testa.|Você já jogou o Clawd {0} vezes. Ele ainda está meio tonto.|Je hebt Clawd al {0} keer gegooid. Hij is nog een beetje duizelig.|Ile razy Clawd latał: {0}. Wciąż kręci mu się w głowie.|Clawd'ı {0} kez fırlattın. Başı hâlâ biraz dönüyor.
move|Bewegen|Move|Moverse|Bouger|Muoversi|Mover-se|Bewegen|Ruch|Hareket
walk|Laufen|Walk|Caminar|Marcher|Camminare|Andar|Lopen|Spacerować|Yürü
crab|Krabbengang|Crab walk|Andar como cangrejo|Marcher en crabe|Camminare come un granchio|Andar de lado|Krabbenloop|Krabi chód|Yengeç yürüyüşü
stretch|Strecken|Stretch|Estirarse|S'étirer|Stiracchiarsi|Espreguiçar-se|Uitrekken|Przeciągnąć się|Gerin
look|Umschauen|Look around|Mirar alrededor|Regarder autour|Guardarsi intorno|Olhar em volta|Rondkijken|Rozejrzeć się|Etrafa bak
yawn|Gähnen und schlafen|Yawn and sleep|Bostezar y dormir|Bâiller et dormir|Sbadigliare e dormire|Bocejar e dormir|Gapen en slapen|Ziewnąć i spać|Esne ve uyu
sleep|Sofort schlafen|Sleep right away|Dormir ya|Dormir tout de suite|Dormire subito|Dormir já|Meteen slapen|Spać od razu|Hemen uyu
work|Arbeiten|Work|Trabajar|Travailler|Lavorare|Trabalhar|Werken|Praca|Çalış
code|Laptop|Laptop|Portátil|Ordinateur portable|Portatile|Notebook|Laptop|Laptop|Dizüstü
matrix|Grüner Code|Green code|Código verde|Code vert|Codice verde|Código verde|Groene code|Zielony kod|Yeşil kod
pc|Computer|Computer|Ordenador|Ordinateur|Computer|Computador|Computer|Komputer|Bilgisayar
think|Nachdenken|Think|Pensar|Réfléchir|Pensare|Pensar|Nadenken|Myśleć|Düşün
search|Suchen|Search|Buscar|Chercher|Cercare|Procurar|Zoeken|Szukać|Ara
cook|Kochen|Cook|Cocinar|Cuisiner|Cucinare|Cozinhar|Koken|Gotować|Yemek yap
type|Laptop rausholen|Get the laptop out|Sacar el portátil|Sortir le portable|Tirare fuori il portatile|Pegar o notebook|Laptop pakken|Wyjąć laptopa|Laptopu çıkar
carry|Datei tragen|Carry a file|Llevar un archivo|Porter un fichier|Portare un file|Carregar um arquivo|Bestand dragen|Nieść plik|Dosya taşı
menusessions|Sitzungen (Mausrad drücken)|Sessions (press the mouse wheel)|Sesiones (pulsa la rueda del ratón)|Sessions (clic sur la molette)|Sessioni (premi la rotellina)|Sessões (clique na roda do mouse)|Sessies (klik op het muiswiel)|Sesje (kliknij kółkiem myszy)|Oturumlar (fare tekerleğine bas)
size|Größe|Size|Tamaño|Taille|Dimensione|Tamanho|Grootte|Rozmiar|Boyut
small|Klein|Small|Pequeño|Petit|Piccolo|Pequeno|Klein|Mały|Küçük
normal|Normal|Normal|Normal|Normal|Normale|Normal|Normaal|Normalny|Normal
big|Groß|Large|Grande|Grand|Grande|Grande|Groot|Duży|Büyük
place|Wo ist Clawd?|Where is Clawd?|¿Dónde está Clawd?|Où est Clawd ?|Dov'è Clawd?|Onde está o Clawd?|Waar is Clawd?|Gdzie jest Clawd?|Clawd nerede?
winsize|Fenstergröße (oder am Rand ziehen)|Window size (or pull its edge)|Tamaño de la ventana (o arrastra el borde)|Taille de la fenêtre (ou tire le bord)|Dimensione finestra (o trascina il bordo)|Tamanho da janela (ou arraste a borda)|Venstergrootte (of sleep de rand)|Rozmiar okna (lub pociągnij krawędź)|Pencere boyutu (ya da kenarı çek)
somemuted|{0} aus|{0} off|{0} desactivados|{0} désactivés|{0} disattivati|{0} desativados|{0} uit|Wyłączone: {0}|{0} kapalı
mutehint|Klick auf ein Emote schaltet es aus. Durchgestrichene kommen nicht mehr vor, weder in der App noch auf dem Desktop.|Click an emote to switch it off. The crossed-out ones no longer appear, neither in the app nor on the desktop.|Haz clic en un emote para desactivarlo. Los tachados ya no aparecen, ni en la app ni en el escritorio.|Clique sur une emote pour la désactiver. Celles qui sont barrées n'apparaissent plus, ni dans l'app ni sur le bureau.|Fai clic su un'emote per disattivarla. Quelle barrate non compaiono più, né nell'app né sul desktop.|Clique em um emote para desativá-lo. Os riscados não aparecem mais, nem no app nem na área de trabalho.|Klik op een emote om hem uit te zetten. Doorgestreepte komen niet meer voor, niet in de app en niet op het bureaublad.|Kliknij emotkę, aby ją wyłączyć. Przekreślone już się nie pojawią ani w aplikacji, ani na pulpicie.|Kapatmak için bir ifadeye tıkla. Üstü çizili olanlar artık ne uygulamada ne de masaüstünde görünür.
allon|Alle wieder an|All on again|Activar todos|Tout réactiver|Riattiva tutti|Ativar todos|Alles weer aan|Włącz wszystkie|Hepsini aç
color|Farbe|Colour|Color|Couleur|Colore|Cor|Kleur|Kolor|Renk
owncolor|Eigene Farbe|Your own colour|Tu propio color|Ta propre couleur|Un colore tuo|Sua própria cor|Eigen kleur|Własny kolor|Kendi rengin
autoupdate|Automatisch aktualisieren|Update automatically|Actualizar automáticamente|Mettre à jour automatiquement|Aggiornare automaticamente|Atualizar automaticamente|Automatisch bijwerken|Aktualizuj automatycznie|Otomatik güncelle
instep|Codet in App und auf Desktop gleich|Codes the same in the app and on the desktop|Programa igual en la app y en el escritorio|Code pareil dans l’app et sur le bureau|Programma uguale nell’app e sul desktop|Programa igual no app e na área de trabalho|Codeert hetzelfde in de app en op het bureaublad|Koduje tak samo w aplikacji i na pulpicie|Uygulamada ve masaüstünde aynı kodlasın
call|Hört auf „Claude“ (Mikrofon bleibt an)|Listens for “Claude” (microphone stays on)|Escucha «Claude» (micrófono siempre activo)|Écoute « Claude » (micro toujours actif)|Ascolta «Claude» (microfono sempre attivo)|Escuta “Claude” (microfone sempre ligado)|Luistert naar ‘Claude’ (microfoon blijft aan)|Reaguje na „Claude” (mikrofon stale włączony)|“Claude” sözünü dinler (mikrofon açık kalır)
calldictate|Danach gleich in der Claude-App diktieren|Then dictate in the Claude app at once|Después, dictar directamente en la app de Claude|Ensuite, dicter aussitôt dans l’app Claude|Poi detta subito nell’app Claude|Depois, ditar logo no app do Claude|Daarna meteen dicteren in de Claude-app|Potem od razu dyktuj w aplikacji Claude|Sonra hemen Claude uygulamasında dikte et
alsoasleep|auch beim Einschlafen|also when he falls asleep|también al dormirse|aussi quand il s’endort|anche quando si addormenta|também ao adormecer|ook als hij in slaap valt|także gdy zasypia|uykuya dalınca da
hours|{0} Std.|{0} h|{0} h|{0} h|{0} h|{0} h|{0} uur|{0} godz.|{0} sa
onlyasleep|Nur im Schlaf|Only asleep|Solo dormido|Seulement endormi|Solo quando dorme|Só dormindo|Alleen in slaap|Tylko we śnie|Yalnızca uykuda
autostart|Mit dem PC starten|Start with the PC|Iniciar con el PC|Démarrer avec le PC|Avviare con il PC|Iniciar com o PC|Met de pc opstarten|Uruchamiaj z komputerem|Bilgisayarla birlikte başlat
on|An|On|Sí|Oui|Sì|Sim|Aan|Tak|Açık
off|Aus|Off|No|Non|No|Não|Uit|Nie|Kapalı
fullscreen|Bei Videos und Spielen im Vollbild|Videos and games in full screen|Vídeos y juegos a pantalla completa|Vidéos et jeux en plein écran|Video e giochi a schermo intero|Vídeos e jogos em tela cheia|Video's en games op volledig scherm|Filmy i gry na pełnym ekranie|Tam ekran video ve oyunlarda
front|Vordergrund|In front|Delante|Devant|Davanti|Na frente|Vooraan|Z przodu|Önde
behind|Hintergrund|Behind|Detrás|Derrière|Dietro|Atrás|Achteraan|Z tyłu|Arkada
askfull|Dort bei Fragen nach vorne kommen|Come forward there with questions|Salir ahí con preguntas|Y venir devant pour les questions|Lì venire avanti per le domande|Vir à frente com perguntas|Daar naar voren komen bij vragen|Wychodzić tam z pytaniami|Orada sorularda öne gel
yes|Ja|Yes|Sí|Oui|Sì|Sim|Ja|Tak|Evet
no|Nein|No|No|Non|No|Não|Nee|Nie|Hayır
both|App und Desktop|App and desktop|App y escritorio|App et bureau|App e desktop|App e área de trabalho|App en bureaublad|Aplikacja i pulpit|Uygulama ve masaüstü
apponly|Nur in der Claude-App|Only in the Claude app|Solo en la app de Claude|Seulement dans l'app Claude|Solo nell'app Claude|Só no app do Claude|Alleen in de Claude-app|Tylko w aplikacji Claude|Yalnızca Claude uygulamasında
deskonly|Nur auf dem Desktop|Only on the desktop|Solo en el escritorio|Seulement sur le bureau|Solo sul desktop|Só na área de trabalho|Alleen op het bureaublad|Tylko na pulpicie|Yalnızca masaüstünde
comeback|Versteckt? /clawd desktop in Claude holt ihn zurück, oder starte Clawd.exe.|Hidden? /clawd desktop in Claude brings him back, or start Clawd.exe.|¿Oculto? /clawd desktop en Claude lo trae de vuelta, o inicia Clawd.exe.|Caché ? /clawd desktop dans Claude le fait revenir, ou lance Clawd.exe.|Nascosto? /clawd desktop in Claude lo riporta qui, oppure avvia Clawd.exe.|Escondido? /clawd desktop no Claude o traz de volta, ou inicie o Clawd.exe.|Verborgen? /clawd desktop in Claude haalt hem terug, of start Clawd.exe.|Ukryty? /clawd desktop w Claude przywróci go, albo uruchom Clawd.exe.|Gizli mi? Claude'da /clawd desktop onu geri getirir ya da Clawd.exe'yi başlat.
language|Sprache|Language|Idioma|Langue|Lingua|Idioma|Taal|Język|Dil
auto|Automatisch (Windows)|Automatic (Windows)|Automático (Windows)|Automatique (Windows)|Automatica (Windows)|Automático (Windows)|Automatisch (Windows)|Automatycznie (Windows)|Otomatik (Windows)
quit|Beenden|Quit|Salir|Quitter|Esci|Sair|Afsluiten|Zakończ|Çıkış
last|Deine letzten Sitzungen|Your recent sessions|Tus últimas sesiones|Tes dernières sessions|Le tue ultime sessioni|Suas últimas sessões|Je laatste sessies|Twoje ostatnie sesje|Son oturumların
sessions|Sitzungen|Sessions|Sesiones|Sessions|Sessioni|Sessões|Sessies|Sesje|Oturumlar
projects|Projekte|Projects|Proyectos|Projets|Progetti|Projetos|Projecten|Projekty|Projeler
back|Zurück|Back|Atrás|Retour|Indietro|Voltar|Terug|Wstecz|Geri
moment|Einen Moment …|One moment …|Un momento …|Un instant …|Un momento …|Um momento …|Een moment …|Chwileczkę …|Bir saniye …
nofolder|Ohne Ordner|No folder|Sin carpeta|Sans dossier|Senza cartella|Sem pasta|Zonder map|Bez folderu|Klasörsüz
newfree|Neue Sitzung ohne Projekt|New session without a project|Nueva sesión sin proyecto|Nouvelle session sans projet|Nuova sessione senza progetto|Nova sessão sem projeto|Nieuwe sessie zonder project|Nowa sesja bez projektu|Projesiz yeni oturum
linked|verbunden|connected|conectada|connectée|collegata|conectada|verbonden|połączona|bağlı
nosessions|Ich finde hier noch keine Claude-Sitzungen.|I can't find any Claude sessions here yet.|Aún no encuentro sesiones de Claude aquí.|Je ne trouve pas encore de sessions Claude ici.|Non trovo ancora sessioni di Claude qui.|Ainda não encontrei sessões do Claude aqui.|Ik vind hier nog geen Claude-sessies.|Nie widzę tu jeszcze żadnych sesji Claude.|Burada henüz Claude oturumu bulamadım.
startnew|Neue Sitzung hier starten:|Start a new session here:|Empezar una nueva sesión aquí:|Démarrer une nouvelle session ici :|Avvia una nuova sessione qui:|Iniciar uma nova sessão aqui:|Start hier een nieuwe sessie:|Rozpocznij tu nową sesję:|Burada yeni oturum başlat:
open|In Claude öffnen|Open in Claude|Abrir en Claude|Ouvrir dans Claude|Apri in Claude|Abrir no Claude|Openen in Claude|Otwórz w Claude|Claude'da aç
empty|Hier steht noch nichts.|Nothing here yet.|Aún no hay nada aquí.|Rien ici pour l'instant.|Qui non c'è ancora nulla.|Ainda não há nada aqui.|Hier staat nog niets.|Nic tu jeszcze nie ma.|Burada henüz bir şey yok.
prompt|Prompt an diese Sitzung:|Prompt for this session:|Prompt para esta sesión:|Prompt pour cette session :|Prompt per questa sessione:|Prompt para esta sessão:|Prompt voor deze sessie:|Prompt do tej sesji:|Bu oturuma istem:
promptcopy|Prompt an diese Sitzung (wird kopiert, dann in Claude mit Strg+V einfügen):|Prompt for this session (it is copied, then paste it in Claude with Ctrl+V):|Prompt para esta sesión (se copia; pégalo en Claude con Ctrl+V):|Prompt pour cette session (il est copié, colle-le dans Claude avec Ctrl+V) :|Prompt per questa sessione (viene copiato, poi incollalo in Claude con Ctrl+V):|Prompt para esta sessão (será copiado; cole no Claude com Ctrl+V):|Prompt voor deze sessie (wordt gekopieerd, plak hem in Claude met Ctrl+V):|Prompt do tej sesji (zostanie skopiowany, wklej go w Claude przez Ctrl+V):|Bu oturuma istem (kopyalanır, Claude'da Ctrl+V ile yapıştır):
copyopen|Kopieren und öffnen|Copy and open|Copiar y abrir|Copier et ouvrir|Copia e apri|Copiar e abrir|Kopiëren en openen|Kopiuj i otwórz|Kopyala ve aç
dictate|Diktieren|Dictate|Dictar|Dicter|Detta|Ditar|Dicteren|Dyktuj|Dikte et
talk|Mit Claude sprechen|Talk with Claude|Hablar con Claude|Parler avec Claude|Parla con Claude|Falar com o Claude|Praten met Claude|Rozmawiaj z Claude|Claude ile konuş
hearing|Ich höre zu …|Listening …|Te escucho …|Je t’écoute …|Ti ascolto …|Estou ouvindo …|Ik luister …|Słucham …|Dinliyorum …
claudeworks|Claude arbeitet …|Claude is working …|Claude está trabajando …|Claude travaille …|Claude sta lavorando …|O Claude está trabalhando …|Claude is bezig …|Claude pracuje …|Claude çalışıyor …
claudeasks|Claude wartet auf dich: Antworte ihm bitte in Claude oder bei Clawd.|Claude is waiting for you: please answer in Claude or at Clawd.|Claude te espera: responde en Claude o en Clawd.|Claude t’attend : réponds dans Claude ou chez Clawd.|Claude ti aspetta: rispondi in Claude o da Clawd.|O Claude espera por você: responda no Claude ou no Clawd.|Claude wacht op je: antwoord in Claude of bij Clawd.|Claude czeka na ciebie: odpowiedz w Claude albo u Clawda.|Claude seni bekliyor: Claude’da ya da Clawd’da yanıtla.
reads|Clawd liest vor …|Clawd is reading aloud …|Clawd lee en voz alta …|Clawd lit à voix haute …|Clawd legge ad alta voce …|O Clawd está lendo em voz alta …|Clawd leest voor …|Clawd czyta na głos …|Clawd sesli okuyor …
talkend|Gespräch beendet.|Talk ended.|Conversación terminada.|Conversation terminée.|Conversazione terminata.|Conversa encerrada.|Gesprek beëindigd.|Rozmowa zakończona.|Konuşma bitti.
needlive|Sprechen geht nur mit verbundenen Sitzungen. Öffne diese einmal in Claude.|Talking needs a connected session. Open this one in Claude once.|Para hablar hace falta una sesión conectada. Ábrela una vez en Claude.|Pour parler, il faut une session connectée. Ouvre-la une fois dans Claude.|Per parlare serve una sessione connessa. Aprila una volta in Claude.|Para falar é preciso uma sessão conectada. Abra-a uma vez no Claude.|Praten kan alleen met een verbonden sessie. Open deze een keer in Claude.|Rozmowa wymaga połączonej sesji. Otwórz ją raz w Claude.|Konuşmak için bağlı bir oturum gerekir. Bunu Claude’da bir kez aç.
needspeech|Windows muss dafür einmal die Online-Spracherkennung erlauben.|Windows has to allow online speech recognition once for this.|Windows debe permitir una vez el reconocimiento de voz en línea.|Windows doit autoriser une fois la reconnaissance vocale en ligne.|Windows deve consentire una volta il riconoscimento vocale online.|O Windows precisa permitir uma vez o reconhecimento de fala online.|Windows moet hiervoor eenmalig online spraakherkenning toestaan.|Windows musi raz zezwolić na rozpoznawanie mowy online.|Windows’un bunun için çevrimiçi konuşma tanımaya bir kez izin vermesi gerekir.
needmic|Clawd kommt nicht an das Mikrofon.|Clawd cannot use the microphone.|Clawd no puede usar el micrófono.|Clawd n’a pas accès au micro.|Clawd non può usare il microfono.|O Clawd não consegue usar o microfone.|Clawd kan de microfoon niet gebruiken.|Clawd nie ma dostępu do mikrofonu.|Clawd mikrofonu kullanamıyor.
needpack|Windows fehlt dafür das Sprachpaket mit Spracherkennung.|Windows lacks the language pack with speech recognition for this.|A Windows le falta el paquete de idioma con reconocimiento de voz.|Il manque à Windows le module linguistique avec reconnaissance vocale.|A Windows manca il pacchetto della lingua con riconoscimento vocale.|Falta ao Windows o pacote de idioma com reconhecimento de fala.|Windows mist hiervoor het taalpakket met spraakherkenning.|W systemie Windows brakuje pakietu językowego z rozpoznawaniem mowy.|Windows’ta bunun için konuşma tanımalı dil paketi eksik.
whichchat|Welcher Chat? Auswählen und lossprechen|Which chat? Pick one and speak|¿Qué chat? Elige uno y habla|Quel chat ? Choisis-en un et parle|Quale chat? Scegline una e parla|Qual chat? Escolha um e fale|Welke chat? Kies er een en spreek|Który czat? Wybierz i mów|Hangi sohbet? Birini seç ve konuş
nospeech|Die Spracherkennung von Windows antwortet gerade nicht.|The speech recognition of Windows does not answer right now.|El reconocimiento de voz de Windows no responde ahora.|La reconnaissance vocale de Windows ne répond pas pour l’instant.|Il riconoscimento vocale di Windows ora non risponde.|O reconhecimento de fala do Windows não responde agora.|De spraakherkenning van Windows reageert nu niet.|Rozpoznawanie mowy Windows teraz nie odpowiada.|Windows konuşma tanıma şu anda yanıt vermiyor.
opensetting|Einstellung öffnen|Open the setting|Abrir el ajuste|Ouvrir le réglage|Apri l’impostazione|Abrir a configuração|Instelling openen|Otwórz ustawienie|Ayarı aç
sending|Wird gesendet …|Sending …|Enviando …|Envoi en cours …|Invio in corso …|Enviando …|Wordt verstuurd …|Wysyłanie …|Gönderiliyor …
steps|Aufgaben|Steps|Tareas|Tâches|Attività|Tarefas|Taken|Zadania|Görevler
stepsdone|{0} von {1} fertig|{0} of {1} done|{0} de {1} listas|{0} sur {1} terminées|{0} di {1} completate|{0} de {1} prontas|{0} van {1} klaar|Gotowe: {0} z {1}|{0}/{1} tamam
sent|Gesendet. Claude legt los, sobald die Sitzung frei ist.|Sent. Claude starts as soon as the session is free.|Enviado. Claude empezará en cuanto la sesión esté libre.|Envoyé. Claude commence dès que la session est libre.|Inviato. Claude inizia appena la sessione è libera.|Enviado. O Claude começa assim que a sessão estiver livre.|Verstuurd. Claude begint zodra de sessie vrij is.|Wysłano. Claude zacznie, gdy tylko sesja będzie wolna.|Gönderildi. Oturum boşalınca Claude başlayacak.
failed|Das hat nicht geklappt: {0}|That did not work: {0}|No ha funcionado: {0}|Ça n'a pas marché : {0}|Non ha funzionato: {0}|Não deu certo: {0}|Dat is niet gelukt: {0}|Nie udało się: {0}|Olmadı: {0}
untitled|Ohne Titel|Untitled|Sin título|Sans titre|Senza titolo|Sem título|Zonder titel|Bez tytułu|Başlıksız
justnow|gerade eben|just now|ahora mismo|à l'instant|proprio ora|agora mesmo|zojuist|przed chwilą|az önce
minutes|vor {0} Min.|{0} min ago|hace {0} min|il y a {0} min|{0} min fa|há {0} min|{0} min geleden|{0} min temu|{0} dk önce
today|heute, {0}|today, {0}|hoy, {0}|aujourd'hui, {0}|oggi, {0}|hoje, {0}|vandaag, {0}|dziś, {0}|bugün, {0}
yesterday|gestern, {0}|yesterday, {0}|ayer, {0}|hier, {0}|ieri, {0}|ontem, {0}|gisteren, {0}|wczoraj, {0}|dün, {0}
";

    public static readonly Dictionary<string, string[]> Texts = Table.Split('\n').Select(l => l.Trim().Split('|')).Where(l => l.Length > 1).ToDictionary(l => l[0], l => l.Skip(1).ToArray());

    static string file;
    public static bool Auto = true;
    public static string Code = OfWindows();

    /// The language Windows is shown in, or English if he does not speak it.
    public static string OfWindows()
    {
        string c = CultureInfo.CurrentUICulture.TwoLetterISOLanguageName;
        return Codes.Contains(c) ? c : "en";
    }

    /// `sprache.txt`: the language, after "auto" where Windows chose it. The mod reads it too.
    public static void Load(string dir)
    {
        file = Path.Combine(dir, "sprache.txt");
        string was = "";
        try { was = File.ReadAllText(file).Trim(); } catch (Exception) { }
        Set(Codes.Contains(was) ? was : "");
    }

    /// "" follows Windows.
    public static void Set(string code)
    {
        Auto = code == "";
        Code = Auto ? OfWindows() : code;
        if (file != null) try { File.WriteAllText(file, (Auto ? "auto " : "") + Code); } catch (Exception) { }
    }

    public static string T(string key, params object[] with)
    {
        string t = Texts[key][Array.IndexOf(Codes, Code)];
        return with.Length == 0 ? t : string.Format(t, with);
    }

    /// For times and dates: your own country's way where it speaks the language.
    public static CultureInfo Culture
    {
        get { var c = CultureInfo.CurrentCulture; return c.TwoLetterISOLanguageName == Code ? c : CultureInfo.CreateSpecificCulture(Code); }
    }
}
