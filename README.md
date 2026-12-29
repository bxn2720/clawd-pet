# Clawd Pet

A small pixel crab that keeps you company while you use Claude Code: on the prompt box in the Claude app, on your Windows desktop, or both.

*Unofficial fan project. Clawd and Claude belong to Anthropic; this project is not made or endorsed by them.*

## Clawd lives on your computer

![Clawd on a desktop: he walks in, works along with Claude, brings a question, celebrates, lifts weights, dances, watches a film and falls asleep](docs/desktop.gif)

He stands on your taskbar and gets on with his own life. Most of the time he just stands there and blinks; every one to five minutes he finds something to do, such as cooking, lifting weights or drinking cocoa. When you give Claude something to do, he works along; when Claude needs you, he raises his arm. You can pick him up, drop him somewhere else, or send him to the app if you want your desktop to yourself.

### Everything he can do

![Clawd's 25 animations](docs/clawd.gif)

## Pick his colour

![Clawd in ten colours](docs/colors.gif)

Press the mouse wheel on Clawd and choose one of the ten, or press **+** for any other colour. In Claude, `/clawd blue` or `/clawd #12ab9f` does the same. He wears it in the app and on the desktop.

## What he does

- **Shows what Claude is doing:** he stretches when you send a prompt, thinks, searches, and opens his laptop when Claude writes code or runs commands. A finished task is confetti.
- **Brings you Claude's questions:** a pop-up at Clawd on the desktop, answered right there.
- **Takes praise and blame to heart:** write "well done" and he does a backflip, dances or throws confetti; write "that is wrong" and he cries. He looks for such words on your own PC, in all nine languages, so it costs no tokens.
- **Codes along:** while Claude writes code, he sits at his PC, types on the laptop before him, or gets one out from behind his back with a wink. Which one is chance, and in a long task he changes over.
- **Watches films with you:** while a film or a video plays, in the browser, Netflix, Apple TV and other players, he sits down in a cinema seat with red and blue glasses and popcorn. He stays for full screen, and keeps his seat while you pause for up to two minutes.
- **Sleeps** in his nightcap when you are away.
- **Dances** most of the time while music plays, in Spotify and other players.
- **Opens your recent sessions:** press the mouse wheel on him to look into them and to write a prompt.
- **Says hello** when he starts.
- **Keeps you company in games:** he stays in view over games in full screen, too. If you would rather have him behind games and films, switch that in his window, and choose whether a question brings him forward there. Otherwise he only hides while you give a presentation, and from games in exclusive full screen, which a window above them would disturb.
- **Wears your colour:** ten to choose from or any other, in his window or with `/clawd blue` and `/clawd #12ab9f`. The app and the desktop share it.
- **Leaves out what you do not like:** switch single emotes off in his window, and they no longer appear, neither on the desktop nor in the app. Without the laptop before him, say, he codes at his PC or on the one at his side.
- **Comes down by parachute** when you drop him from more than half the height of the screen.
- **Fits your screen:** small, normal and large follow the resolution, so he is as large on a 4K screen as on a Full HD one, and changes when you carry him from one to the other.
- **Speaks nine languages:** German, English, Spanish, French, Italian, Portuguese, Dutch, Polish and Turkish.

## Install

There are two parts. Each works alone; together, the desktop Clawd knows what Claude is doing.

### 1. The mod, for Claude Code

At the prompt of a terminal session:

```
/plugin install clawd --marketplace bxn2720/clawd-pet
```

From a shell:

```
claude plugin install clawd --marketplace bxn2720/clawd-pet
```

Answer `y` to add the marketplace, then choose the user scope: installed once, Clawd is in every chat. A chat that was already open gets him with `/reload-plugins`. In the desktop app, where `/plugin` does not run: click + next to the prompt box, then Plugins, Add marketplace with `bxn2720/clawd-pet`, then Add plugin.

To get a newer version later:

```
claude plugin marketplace update clawd-pet
claude plugin update clawd@clawd-pet
```

### 2. Clawd on the desktop, for Windows

With the mod installed, type `/clawd both` in Claude: he comes along with it and starts. Without the mod, download [`desktop/Clawd.exe`](desktop/Clawd.exe) and start it. It is not signed, so Windows may warn you. From then on he keeps himself up to date: when a new release is out, he fetches it from this repository and takes over where he stands. You can switch that off in his window. (A `Clawd.exe` from before he learned this has to be downloaded once more.)

Quit him by right click whenever you like. To get him back, type `/clawd both`, or type "Clawd" in the Windows search: he puts himself in the Start menu. Started from the folder Claude keeps its plugins in, he moves to `~/.claude/clawd` first, where he can keep himself up to date.

If you would rather build it yourself, the compiler that comes with Windows is enough:

```
powershell -NoProfile -ExecutionPolicy Bypass -File desktop/build.ps1
```

## Use

| On the desktop | |
|---|---|
| Click | Backflip |
| Drag | Carry him around, and drop him |
| Mouse wheel press | Recent sessions, projects, where Clawd is, his colour, his emotes, in front of or behind full screen, and whether he starts with the PC and updates himself. Pull the edges of the window to resize it, or press − and + to make all of it smaller or larger |
| Right click | Emotes, size, language, quit |

| In Claude | |
|---|---|
| `/clawd app` | Only in the app |
| `/clawd desktop` | Only on the desktop; starts him if he is not running |
| `/clawd both` | In both places; starts him if he is not running |
| `/clawd dance` | An emote; `/clawd ?` lists them all |

Where he lives counts for all chats: choose it in one, and the others follow.

A prompt goes straight into sessions marked "connected", the ones the mod runs in. For any other session Clawd copies it and opens the session, and you paste it.

## Privacy

The desktop program asks GitHub for the latest release of this repository when it starts and every six hours, and downloads it when it is newer. It sends nothing about you; GitHub sees your IP address, as with any visit. With "Update automatically" off it makes no connection, and the mod never makes one of its own. To notice praise and blame, the mod compares what you send with a list of words on your PC; it neither keeps nor passes on any of it, and Claude gets your prompt just as you wrote it. The desktop program reads the list of your Claude sessions and their conversations from your own disk to show them to you, and shares small files with the mod in `~/.claude/clawd`. If you switch on "Start with the PC", he adds himself to the programs Windows starts for you; switching it off removes him again. He also makes an entry in your Start menu, and notes in that folder where his program lies, so that `/clawd both` can start it.

## Contributors

Thanks to everyone who helps with Clawd:

- [bxn2720](https://github.com/bxn2720)
- [TheTaptup](https://github.com/TheTaptup)

## Tests

```
claude plugin test .
```

## License

[MIT](LICENSE) for the code of this project. Clawd and Claude themselves belong to Anthropic.

---

**Deutsch:** Clawd ist eine kleine Pixel-Krabbe für Claude Code, in der Claude-App und auf dem Windows-Desktop. Mod installieren wie oben, dann in Claude `/clawd both` eingeben, und er startet auch auf dem Desktop (oder `desktop/Clawd.exe` herunterladen und starten). Beendet? `/clawd both` oder "Clawd" in der Windows-Suche holt ihn zurück. Einmal installiert, ist er in allen Chats. Er spricht automatisch die Sprache von Windows und aktualisiert sich selbst.
