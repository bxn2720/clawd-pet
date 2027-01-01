# Clawd Pet

A small pixel crab that keeps you company while you use Claude Code: in the Claude app, on your Windows desktop, or both. He uses no tokens.

*Unofficial fan project. Clawd and Claude belong to Anthropic; this project is not made or endorsed by them.*

**[Install](#install)** · **[Use](#use)** · **[Privacy](#privacy)** · **[Deutsch](#deutsch)**

## Clawd lives on your computer

![Clawd on a desktop: he walks in, works along with Claude, brings a question, celebrates, lifts weights, dances, watches a film and falls asleep](docs/desktop.gif)

- **Works along** when Claude thinks, searches or codes, and throws confetti when a task is done
- **Brings you Claude's questions**, and you answer them right at Clawd
- **Shows your recent sessions** and how far Claude is
- **Dances** to your music, **watches films** with you and **plays along** when you play
- **Listens, if you want:** say "Claude", pick a chat and speak
- **Updates himself** and speaks nine languages

## More than 100 emotes

![Clawd's first 33 animations](docs/clawd.gif)

![Sixteen of the newer animations, among them a disco, a rollercoaster, a dino ride, a submarine, skiing, a magic carpet, a portal, diamonds and a melting Clawd](docs/emotes.gif)

## Dress him up

![Clawd in twelve hats, with glasses, a moustache, a bow tie and a scarf](docs/clothes.gif)

![41 more hats, from a hard hat to a burger, and a beard, 3D glasses, a tie and more](docs/hats.png)

53 hats, glasses, ties, a beard and more, and any colour you like:

![Clawd in ten colours](docs/colors.gif)

## Bring friends, or yourself

![Clawd with a small Minecraft figure that stands, walks and throws up its arms](docs/skin.png)

Sixteen little companions can follow him, up to three at a time. One of them can be **you**: drop the PNG of your Minecraft skin on Clawd.

## Throw him

![Clawd is dropped from high up and floats down under a red and white parachute](docs/parachute.gif)

He bounces off the edges, sits on your windows, and opens a parachute when he falls from high up.

<details>
<summary><b>More pictures: his window, settings and voice</b></summary>

<br>

| | |
|---|---|
| <img src="docs/menu.png" width="400" alt="Clawd's window in three sets of colours"><br>His window, in your colours | <img src="docs/companions.png" width="400" alt="The page Companions, with your Minecraft skin at the bottom"><br>Companions and your skin |
| <img src="docs/progress.png" width="400" alt="Claude's list of steps with 2 of 4 done, and a question with a Back button"><br>How far Claude is, and its questions | <img src="docs/behaviour.png" width="400" alt="How lively he is, frames per second, jumping around, sitting on windows and full screen"><br>How lively he is, up to 240 FPS |
| <img src="docs/call.png" width="400" alt="Which chat? Pick one and speak"><br>Say "Claude" and pick a chat | <img src="docs/talk.png" width="400" alt="The two voice buttons in the prompt box"><br>Dictate, or talk with Claude |
| <img src="docs/settings.png" width="400" alt="Where he is, start with the PC, updates and size"><br>Updates, size and start with the PC | <img src="docs/stage.png" width="400" alt="A little stage of his own, with the emotes below"><br>A little stage of his own |

</details>

## Install

**In Claude Code**, type at the prompt in a terminal:

```
/plugin install clawd --marketplace bxn2720/clawd-pet
```

In the Claude app: **+** next to the prompt box, Plugins, Add marketplace, `bxn2720/clawd-pet`, then Add plugin.

**On the Windows desktop**, download [Clawd.exe](https://github.com/bxn2720/clawd-pet/releases/latest/download/Clawd.exe) and start it, or type `/clawd both` in Claude. It is not signed, so Windows may warn you.

<details>
<summary>Update the plugin, or build Clawd.exe yourself</summary>

<br>

The desktop Clawd updates himself. The one in Claude Code is updated like this:

```
claude plugin marketplace update clawd-pet
claude plugin update clawd@clawd-pet
```

Build, with the compiler that comes with Windows:

```
powershell -NoProfile -ExecutionPolicy Bypass -File desktop/build.ps1
```

Test with `claude plugin test .`. `hooks/more.js` is made from `desktop/Emotes.cs` and `desktop/Friends.cs`: after a change there, run `perl twin.pl . ../hooks/more.js` in `desktop`.

</details>

## Use

| On the desktop | |
|---|---|
| Press the mouse wheel | His window, with everything you can set |
| Drag | Carry, drop or throw him |
| Click | Backflip |
| Right click | Emotes, clothes, size, language, quit |

| In Claude | |
|---|---|
| `/clawd app`, `desktop` or `both` | Where he lives |
| `/clawd breakdance` | An emote; `/clawd ?` lists them all |
| `/clawd crown`, `blue`, `ladybug`, `skin` | Clothes, colour, companions |

## Privacy

Clawd collects nothing about you and has no server of his own.

- **Internet:** the desktop Clawd asks GitHub for new versions and downloads them. GitHub sees your IP address, as with any visit. You can switch this off.
- **Microphone:** used only after you press a voice button, or all the time once you switch on "Listens for 'Claude'" (off at first). Listening for the name stays on your PC. What you say after pressing a voice button goes to the speech service of Microsoft; dictation in the Claude app works as it always does there.
- **On your PC only:** he reads your Claude sessions to show them and to count useless facts, looks for praise and blame in what you send, and checks which programs and windows are open. His settings, birthdays, your skin and Claude's last question are in `~/.claude/clawd`.
- **Changes to Windows:** an entry in the Start menu, and one to start with the PC if you switch that on. He makes the window of Minecraft for Java one pixel taller, so that he stays in view.

## Contributors

Thank you to [bxn2720](https://github.com/bxn2720), [TheTaptup](https://github.com/TheTaptup) and [ItsNiklasZockt](https://github.com/ItsNiklasZockt).

## License

[MIT](LICENSE) for the code. Clawd and Claude themselves belong to Anthropic.

## Deutsch

Clawd ist eine kleine Pixel-Krabbe für die Claude-App und den Windows-Desktop. Lade [Clawd.exe](https://github.com/bxn2720/clawd-pet/releases/latest/download/Clawd.exe) herunter und starte sie, oder installiere das Plugin wie oben und tippe `/clawd both`. Er spricht automatisch Deutsch und aktualisiert sich selbst.

Mausrad auf Clawd öffnet sein Fenster: Emotes, Hüte, Farben, Begleiter und Einstellungen. Zieh die PNG deines Minecraft-Skins auf ihn, und deine Figur läuft mit.
