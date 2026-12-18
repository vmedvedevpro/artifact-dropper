# Artifact Dropper
![.NET](https://img.shields.io/badge/.NET-10-512BD4?logo=dotnet)
![SQLite](https://img.shields.io/badge/SQLite-3-003B57?logo=sqlite)
![CI](https://github.com/vmedvedevpro/artifact-dropper/actions/workflows/ci.yml/badge.svg)

A Telegram bot that gives a bonus — a guide, a checklist, a Notion page, any link — to people who subscribe to your
channel. It is the lead magnet the bot builders sell by the month, as a small service you run yourself: no limit on
messages a day, and the base of people who came stays with you.

Nothing is hard-coded. The channels, every text and button and the bonus come from configuration, so a fork changes a
file of settings and not a line of code.

## How it works

1. A person opens the bot, by a plain link `t.me/<bot>` or by one that names the source: `t.me/<bot>?start=<source>`.
2. Already subscribed to every channel: the bot sends the bonus straight away.
3. Not yet: the bot sends the welcome with a button per channel and an «I subscribed» button.
4. «I subscribed» asks Telegram again. Subscribed — the bonus arrives. Not yet — a pop-up says so, and nothing new
   appears in the chat.

Every person who opens the bot is stored: the Telegram id, the username, the first name, the source of the first
visit, when they came and when they got the bonus.

## Setting up Telegram

Done once, by hand:

1. Create a bot in [@BotFather](https://t.me/BotFather) (`/newbot`) and take its token.
2. Add the bot to every channel as an **administrator**: Telegram tells only an administrator who is in a channel. The
   bot uses no right, so leave it one harmless right such as *Invite users* and turn the rest off — an administrator
   with every right off is no administrator at all. The bot refuses to start while it is not one, and the log names the
   channel.
3. Take the id of the channel: the `@username` of a public one, or the numeric id (`-100…`) of a private one — open
   the channel in [Telegram Web](https://web.telegram.org/a/), the address ends with it. A private channel also needs
   its invite link for the button.

## Running it

Docker and Docker Compose are all it takes; the .NET SDK is not needed.

```bash
cp .env.example .env   # the token, the channel, the link of the bonus, and the texts if you want your own
docker compose up -d --build
docker compose logs -f bot
```

To run the published image instead of building one, take `docker-compose.yml` and `.env.example` alone and run
`docker compose pull && docker compose up -d`. The leads live in the `leads` volume, in
`/app/data/artifact-dropper.db`; migrations are applied as the bot starts.

## Settings

Every setting is a key of [`appsettings.json`](src/ArtifactDropper.Bot/appsettings.json). In a container it is set by
an environment variable where a colon becomes a double underscore and an item of a list is its index:
`DropOptions:Channels:0:ChatId` is `DropOptions__Channels__0__ChatId`. What is not set keeps the value of the file.

| Setting | Required | Meaning |
|---|---|---|
| `TelegramOptions:BotToken` | yes | The token from @BotFather. |
| `DropOptions:Channels:<n>:ChatId` | yes | `@username` of a public channel, or the numeric id of any. Every channel listed is required. |
| `DropOptions:Channels:<n>:Url` | private channels | Where the button leads; a public channel defaults to `https://t.me/<username>`. An invite link lets Telegram count who joined through it. |
| `DropOptions:Channels:<n>:ButtonText` | has a default | The caption of the button of the channel. |
| `DropOptions:WelcomeText` | has a default | The welcome, HTML. |
| `DropOptions:CheckButtonText` | has a default | The caption of the «I subscribed» button. |
| `DropOptions:NotSubscribedText` | has a default | The pop-up when no subscription is found, plain text, up to 200 characters. |
| `DropOptions:BonusText` | has a default | The message the bonus comes in, HTML. |
| `DropOptions:BonusButtonText` | has a default | The caption of the button that opens the bonus. |
| `DropOptions:BonusUrl` | yes | The bonus itself. |
| `DropOptions:FailureText` | has a default | What a person is told when something broke, plain text, up to 200 characters. |
| `ConnectionStrings:Database` | has a default | The SQLite file; `/app/data/artifact-dropper.db` in the image. |

The texts in HTML take what the Bot API's [HTML style](https://core.telegram.org/bots/api#html-style) does: `<b>`,
`<i>`, `<a href="…">`, `<blockquote>` and so on. In `.env`, a text in double quotes takes `\n` for a line break.

## Sources and the base

Give every post or ad its own link — `t.me/<bot>?start=post_12`, `t.me/<bot>?start=ads_channel_x` (letters, digits,
`_` and `-`, up to 64 characters) — and the base tells which one brought whom. The first link a person came by is the
one kept.

```bash
docker compose cp bot:/app/data/. ./leads   # the database together with its write-ahead log
sqlite3 leads/artifact-dropper.db "select source, count(*), count(bonus_received_at) from leads group by source order by 2 desc"
```

## Tech stack

.NET 10 worker, [Telegram.Bot](https://github.com/TelegramBots/Telegram.Bot) with long polling (no public address or
webhook needed), EF Core over SQLite, xUnit + FluentAssertions + NSubstitute.

## Project layout

```
src/ArtifactDropper.Bot
├── Configuration     # the settings and their checks
├── Drop              # the check of the subscription, the bonus, the keyboards, the guard of the channels
├── Leads             # the person who opened the bot
├── Persistence       # the database context, its configuration and migrations
└── Updates           # long polling, routing of an update to its handler, the handlers
tests/ArtifactDropper.Bot.Tests
```

## Working on the code

Prerequisites: the .NET 10 SDK.

```bash
dotnet user-secrets set "TelegramOptions:BotToken" "<token>" --project src/ArtifactDropper.Bot
dotnet user-secrets set "DropOptions:Channels:0:ChatId" "@your_channel" --project src/ArtifactDropper.Bot
dotnet user-secrets set "DropOptions:BonusUrl" "https://…" --project src/ArtifactDropper.Bot
dotnet run --project src/ArtifactDropper.Bot
```

| Command | What it does |
|---|---|
| `dotnet test ArtifactDropper.slnx` | Runs the tests. |
| `dotnet tool restore` | Installs `dotnet-ef` pinned in `.config/dotnet-tools.json`. |
| `dotnet ef migrations add <Name> --project src/ArtifactDropper.Bot --output-dir Persistence/Migrations` | Adds a migration after a change of the model. |
| `git config core.hooksPath .githooks` | Turns on the hook that formats and inspects every commit (see `CLAUDE.md`). |

## Releases

A tag `vX.Y.Z` runs the tests and publishes `ghcr.io/vmedvedevpro/artifact-dropper:X.Y.Z`, and `:latest` for a stable
version. Update a deployment with `docker compose pull && docker compose up -d`.

## License

[MIT](LICENSE)
