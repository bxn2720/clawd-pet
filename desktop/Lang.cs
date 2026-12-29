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
hula|Hula|Hula|Hula|Hula|Hula|Hula|Hula|Hula|Hula
happy|Freuen|Be happy|Alegrarse|Se réjouir|Essere felice|Ficar feliz|Blij zijn|Cieszyć się|Sevin
love|Herzchen|Hearts|Corazones|Cœurs|Cuoricini|Corações|Hartjes|Serduszka|Kalpler
train|Hanteltraining|Lift weights|Levantar pesas|Soulever des haltères|Sollevare pesi|Levantar pesos|Gewichtheffen|Podnosić ciężary|Ağırlık kaldır
watch|Film gucken|Watch a film|Ver una película|Regarder un film|Guardare un film|Ver um filme|Film kijken|Oglądać film|Film izle
hat|Hut ziehen|Tip his hat|Quitarse el sombrero|Tirer son chapeau|Togliersi il cappello|Tirar o chapéu|Hoed afnemen|Uchylić kapelusza|Şapka çıkar
cocoa|Kakao trinken|Drink cocoa|Beber cacao|Boire un chocolat|Bere una cioccolata|Beber chocolate|Chocolademelk drinken|Wypić kakao|Kakao iç
sad|Traurig|Sad|Triste|Triste|Triste|Triste|Verdrietig|Smutek|Üzgün
startle|Erschrecken|Get startled|Asustarse|Sursauter|Spaventarsi|Levar um susto|Schrikken|Przestraszyć się|İrkil
move|Bewegen|Move|Moverse|Bouger|Muoversi|Mover-se|Bewegen|Ruch|Hareket
walk|Laufen|Walk|Caminar|Marcher|Camminare|Andar|Lopen|Spacerować|Yürü
crab|Krabbengang|Crab walk|Andar como cangrejo|Marcher en crabe|Camminare come un granchio|Andar de lado|Krabbenloop|Krabi chód|Yengeç yürüyüşü
stretch|Strecken|Stretch|Estirarse|S'étirer|Stiracchiarsi|Espreguiçar-se|Uitrekken|Przeciągnąć się|Gerin
look|Umschauen|Look around|Mirar alrededor|Regarder autour|Guardarsi intorno|Olhar em volta|Rondkijken|Rozejrzeć się|Etrafa bak
yawn|Gähnen und schlafen|Yawn and sleep|Bostezar y dormir|Bâiller et dormir|Sbadigliare e dormire|Bocejar e dormir|Gapen en slapen|Ziewnąć i spać|Esne ve uyu
sleep|Sofort schlafen|Sleep right away|Dormir ya|Dormir tout de suite|Dormire subito|Dormir já|Meteen slapen|Spać od razu|Hemen uyu
work|Arbeiten|Work|Trabajar|Travailler|Lavorare|Trabalhar|Werken|Praca|Çalış
code|Laptop|Laptop|Portátil|Ordinateur portable|Portatile|Notebook|Laptop|Laptop|Dizüstü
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
choose|Auswählen|Choose|Elegir|Choisir|Scegli|Escolher|Kiezen|Wybierz|Seç
somemuted|{0} aus|{0} off|{0} desactivados|{0} désactivés|{0} disattivati|{0} desativados|{0} uit|Wyłączone: {0}|{0} kapalı
mutehint|Klick auf ein Emote schaltet es aus. Durchgestrichene kommen nicht mehr vor, weder in der App noch auf dem Desktop.|Click an emote to switch it off. The crossed-out ones no longer appear, neither in the app nor on the desktop.|Haz clic en un emote para desactivarlo. Los tachados ya no aparecen, ni en la app ni en el escritorio.|Clique sur une emote pour la désactiver. Celles qui sont barrées n'apparaissent plus, ni dans l'app ni sur le bureau.|Fai clic su un'emote per disattivarla. Quelle barrate non compaiono più, né nell'app né sul desktop.|Clique em um emote para desativá-lo. Os riscados não aparecem mais, nem no app nem na área de trabalho.|Klik op een emote om hem uit te zetten. Doorgestreepte komen niet meer voor, niet in de app en niet op het bureaublad.|Kliknij emotkę, aby ją wyłączyć. Przekreślone już się nie pojawią ani w aplikacji, ani na pulpicie.|Kapatmak için bir ifadeye tıkla. Üstü çizili olanlar artık ne uygulamada ne de masaüstünde görünür.
allon|Alle wieder an|All on again|Activar todos|Tout réactiver|Riattiva tutti|Ativar todos|Alles weer aan|Włącz wszystkie|Hepsini aç
color|Farbe|Colour|Color|Couleur|Colore|Cor|Kleur|Kolor|Renk
owncolor|Eigene Farbe|Your own colour|Tu propio color|Ta propre couleur|Un colore tuo|Sua própria cor|Eigen kleur|Własny kolor|Kendi rengin
autoupdate|Automatisch aktualisieren|Update automatically|Actualizar automáticamente|Mettre à jour automatiquement|Aggiornare automaticamente|Atualizar automaticamente|Automatisch bijwerken|Aktualizuj automatycznie|Otomatik güncelle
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
sending|Wird gesendet …|Sending …|Enviando …|Envoi en cours …|Invio in corso …|Enviando …|Wordt verstuurd …|Wysyłanie …|Gönderiliyor …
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
