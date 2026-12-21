# Frontier Company

Frontier Company is a compact economic strategy game in development by a solo developer using Unity. In short, replayable campaigns, you run a chartered company on a fictional hexagonal island. Build outposts, refine resources and trade with rivals and the outside world as your company gains public authority. The intended game uses Real-Time with Pause (RTWP) and simultaneous ticks.

This repository has a lightweight production foundation and an otherwise minimal Unity scaffold. The current priority is a basic interaction proof: one player choice, one immediate visible result, and a quick reset. This deliberately comes before a full gameplay loop, RTWP behavior, tick processing, or durable gameplay architecture.

## Project posture

Frontier Company prioritizes:

- ownership and company identity;
- accessible complexity;
- meaningful risk;
- systemic interaction;
- contextual strategy;
- emergent consequences;
- bounded campaigns;
- finishable scope;
- early testability.

## Core documentation

- `AGENTS.md` — working instructions for Codex and future agents.
- `docs/vision.md` — stable project identity, design pillars, scope principles, and non-goals.
- `docs/current-state.md` — factual snapshot of what currently exists.
- `docs/decisions.md` — accepted, open, and rejected project decisions.
- `docs/milestones.md` — lightweight playable-chunk milestone direction.

## Provisional design notes

- [Island economy experiments](docs/notes/island-economy.md)
- [Goods and prices proof of concept](docs/notes/goods-and-prices.md)
- [Campaign pacing and victory playtests](docs/notes/campaign.md)

## Development status

The repository contains an early Unity project scaffold with Unity's sample scene and no gameplay scripts. The intended game still uses RTWP with simultaneous ticks, but that time model is not a requirement for the first prototype target. See `docs/milestones.md` for the current scaled-down validation target.

## How to start

1. Read `docs/vision.md` for the project constraints.
2. Read `docs/current-state.md` for the current factual state.
3. Check `docs/decisions.md` before making design or architecture assumptions.
4. Check `docs/milestones.md` for the current playable-chunk direction.
5. Follow `AGENTS.md` when using Codex or another agent in this repository.
