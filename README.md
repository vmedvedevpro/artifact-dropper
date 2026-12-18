# Artifact Dropper
![.NET](https://img.shields.io/badge/.NET-10-512BD4?logo=dotnet)
![PostgreSQL](https://img.shields.io/badge/PostgreSQL-17-4169E1?logo=postgresql)
![CI](https://github.com/vmedvedevpro/artifact-dropper/actions/workflows/ci.yml/badge.svg)

A Telegram bot that gives a bonus — a guide, a checklist, a Notion page, any link — to people who subscribe to a
channel. It is the lead magnet the bot builders sell by the month, as a small service you run yourself: no limit on
messages a day, and the base of people who came stays with you.

One bot serves any number of channels. The admin of a channel adds it in the chat with the bot, in two steps, and gets
a link to hand out; nothing about a channel lives in the configuration. What does — every text and every button — is a
setting, so a fork changes a file and not a line of code.

## How it works

**An admin of a channel**

1. Sends `/add` (it is in the menu of the chat) and presses the button under the answer. Telegram's own picker lists
   the channels the person administers; picking one makes the bot an administrator of it, with the one right of
   inviting people. A command cannot open the picker by itself, so the button stands for this one step and goes away
   after it.
2. Sends the link of the bonus. The bot answers with the card of the drop: the channel, the bonus and the link for
   subscribers, `t.me/<bot>?start=<code>`, with a «Delete» button under it.

`/list` shows the drops the admin added. A channel may have several drops, one per bonus; any admin of the channel
sees them when picking it, and may delete them.

**A subscriber**

1. Opens the link of a drop.
2. Already in the channel: the bonus arrives straight away.
3. Not yet: the welcome comes with a button to the channel and an «I subscribed» button. The press asks Telegram again:
   subscribed — the bonus arrives; not yet — a pop-up says so, and nothing new appears in the chat.

## What is stored

| Table | A row is |
|---|---|
| `users` | Everybody who wrote to the bot or pressed its button, admins and subscribers alike: the Telegram id, the username, the names, the first and the last visit. |
| `drops` | A channel and its bonus: the channel's id, title and username, the link of the bonus, who added it and when. A deleted drop stays with the time it was deleted, so what it brought can still be counted. |
| `leads` | A person who opened a drop: when they came first, and when they got the bonus first. |

## Running it

Create a bot in [@BotFather](https://t.me/BotFather) (`/newbot`) and take its token. Docker and Docker Compose are
all the rest takes; the .NET SDK is not needed.

```bash
cp .env.example .env   # the token and a password for the database
docker compose up -d --build
docker compose logs -f bot
```

To run the published image instead of building one, take `docker-compose.yml` and `.env.example` alone and run
`docker compose pull && docker compose up -d`. The base lives in the `postgres_data` volume; migrations are applied as
the bot starts.

### On Railway

Add PostgreSQL to the project, then a service from this repository (it builds `src/ArtifactDropper.Bot/Dockerfile`)
or from the image `ghcr.io/vmedvedevpro/artifact-dropper`, with two variables:

```
TelegramOptions__BotToken=<token>
ConnectionStrings__Database=Host=${{Postgres.PGHOST}};Port=${{Postgres.PGPORT}};Database=${{Postgres.PGDATABASE}};Username=${{Postgres.PGUSER}};Password=${{Postgres.PGPASSWORD}}
```

The bot needs no domain and no port: it polls Telegram. Run one replica — two would take each other's updates.

## Settings

Every setting is a key of [`appsettings.json`](src/ArtifactDropper.Bot/appsettings.json). In a container it is set by
an environment variable where a colon becomes a double underscore: `DropOptions:BonusText` is
`DropOptions__BonusText`. What is not set keeps the value of the file.

| Setting | Required | Meaning |
|---|---|---|
| `TelegramOptions:BotToken` | yes | The token from @BotFather. |
| `ConnectionStrings:Database` | yes | The PostgreSQL connection string; docker compose builds it from `POSTGRES_*`. |
| `DropOptions:IntroText` | has a default | The answer to a plain `/start` and to anything unexpected, HTML. |
| `DropOptions:AddCommandDescription` | has a default | The caption of `/add` in the menu of the chat; the bot sets the menu on every start. |
| `DropOptions:ListCommandDescription` | has a default | The caption of `/list` in the menu. |
| `DropOptions:PickChannelText` | has a default | The answer to `/add`, HTML. |
| `DropOptions:PickChannelButtonText` | has a default | The button that opens the picker of channels. |
| `DropOptions:AskBonusUrlText` | has a default | The question for the link of the bonus. |
| `DropOptions:InvalidBonusUrlText` | has a default | The answer to a text that is no http(s) link. |
| `DropOptions:NotChannelAdminText` | has a default | The refusal to somebody who is not an admin of the channel, plain, up to 200 characters. |
| `DropOptions:DropCardText` | has a default | The card of a drop, HTML, with `{channel}`, `{bonus}` and `{link}`. |
| `DropOptions:DeleteButtonText` | has a default | The button under a card. |
| `DropOptions:DropDeletedText` | has a default | What a deleted card turns into, with `{channel}`. |
| `DropOptions:NoDropsText` | has a default | The answer to `/list` with no drops. |
| `DropOptions:UnknownDropText` | has a default | The answer to the link of a deleted drop, plain, up to 200 characters. |
| `DropOptions:WelcomeText` | has a default | The welcome of a subscriber, HTML, with `{channel}`. |
| `DropOptions:ChannelButtonText` | has a default | The button to the channel. |
| `DropOptions:CheckButtonText` | has a default | The «I subscribed» button. |
| `DropOptions:NotSubscribedText` | has a default | The pop-up when no subscription is found, plain, up to 200 characters. |
| `DropOptions:BonusText` | has a default | The message the bonus comes in, HTML. |
| `DropOptions:BonusButtonText` | has a default | The button that opens the bonus. |
| `DropOptions:FailureText` | has a default | What a person is told when something broke, plain, up to 200 characters. |

The texts in HTML take what the Bot API's [HTML style](https://core.telegram.org/bots/api#html-style) does: `<b>`,
`<i>`, `<a href="…">`, `<blockquote>` and so on. The values put in place of the placeholders are escaped. In `.env`, a
text in double quotes takes `\n` for a line break.

## Reading the base

```bash
docker compose exec postgres psql -U artifact_dropper -d artifact_dropper
```

```sql
-- Leads and bonuses per channel.
select d.channel_title, count(l.*) as leads, count(l.bonus_received_at) as bonuses
from drops d left join leads l on l.drop_code = d.code
group by d.channel_title order by leads desc;

-- The admins who added a channel.
select distinct u.* from users u join drops d on d.added_by = u.id;
```

## Tech stack

.NET 10 worker, [Telegram.Bot](https://github.com/TelegramBots/Telegram.Bot) with long polling (no public address or
webhook needed), EF Core over PostgreSQL, xUnit + FluentAssertions + NSubstitute.

## Project layout

```
src/ArtifactDropper.Bot
├── Configuration     # the texts and their checks
├── Drops             # the drop, its card and keyboards, the checks asked of Telegram, the bonus
├── Leads             # a person who opened a drop
├── Users             # everybody who wrote to the bot
├── Persistence       # the database context, its configuration and migrations
└── Updates           # long polling, routing of an update to its handler, the handlers
tests/ArtifactDropper.Bot.Tests
```

## Working on the code

Prerequisites: the .NET 10 SDK and Docker for the database.

```bash
docker compose up -d postgres   # with POSTGRES_PASSWORD in .env
dotnet user-secrets set "ConnectionStrings:Database" "Host=localhost;Database=artifact_dropper;Username=artifact_dropper;Password=<password>" --project src/ArtifactDropper.Bot
dotnet user-secrets set "TelegramOptions:BotToken" "<token>" --project src/ArtifactDropper.Bot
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
