# Working in this repository

## Conventions

The code follows the conventions of [vmedvedevpro/relay](https://github.com/vmedvedevpro/relay), its
`docs/dotnet-patterns.md`, cut down to what a single small host needs: no Domain/Application/Infrastructure split and
no MediatR, because there is no business logic to put in them. When something is not covered here, mirror relay rather
than inventing a new pattern.

## Nothing hard-coded

The repository is public and meant to be forked: anything a deployment may want differently — a channel, a text, a
caption, a link — is a setting of `appsettings.json`, checked at the start, never a constant in the code.

## Scope

Write what the task needs today, not what it might need. An abstraction for a second case that has not appeared, or a
fallback for a failure nobody has seen, is weight to maintain against a demand that may never arrive.

## Language

Code, comments, commit messages, pull requests and documentation are in English. The default texts the bot sends are
in Russian: they are settings, not code.

## Formatting and inspection on every commit

The solution is kept at zero ReSharper warnings and formatted to `.editorconfig`. Every commit goes through
`.githooks/pre-commit`: it formats the staged `.cs` files with `Built-in: Reformat Code`, inspects the whole solution and
refuses the commit while a warning is reported. Set it up once per clone: `git config core.hooksPath .githooks`.

Never commit with `--no-verify`. A warning that is wrong — a member reached only through reflection — is suppressed at
the spot with `// ReSharper disable once <Id>` and the reason, not left in the list.

## Checking a change on live Telegram

A change to a text, a button or the flow is checked on a real bot and a real channel before it is called done: what a
Telegram client draws is what the tests cannot show.
