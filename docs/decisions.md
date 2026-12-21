# Decisions

This file records durable project decisions. It should stay lightweight and should not become a full design document.

## Accepted

### 2026-07-14 — Unity project

- **Decision:** Frontier Company is being developed in Unity.
- **Rationale:** The project has been described as a Unity strategy game and the repository contains Unity project settings and packages.
- **Consequences:** Repository guidance should preserve standard Unity project structure and avoid unnecessary non-Unity assumptions.
- **Related docs:** `README.md`, `docs/current-state.md`


### 2026-07-14 — Real-Time with Pause time model

- **Decision:** Frontier Company should use Real-Time with Pause (RTWP), operating on a simultaneous tick-based system.
- **Rationale:** The game needs a time model that supports systemic interaction while allowing the player to pause, inspect, and make contextual strategic decisions.
- **Consequences:** Documentation should describe pause as part of the RTWP time model rather than as a loose central identity label. Future representative gameplay implementation should account for simultaneous tick resolution, but detailed timing, tick length, scheduling, and simulation architecture remain undecided. The earliest interaction prototype does not need to implement this time model.
- **Related docs:** `docs/vision.md`, `docs/current-state.md`, `AGENTS.md`

### 2026-07-14 — Solo-developer scope

- **Decision:** The project foundation should stay suitable for a solo developer.
- **Rationale:** The game is being developed by a solo developer and should remain finishable.
- **Consequences:** Avoid heavy production process, large-team workflows, and architecture that only pays off at large scale.
- **Related docs:** `docs/vision.md`, `docs/milestones.md`

### 2026-07-14 — Source-of-truth core docs

- **Decision:** Core documentation should act as source-of-truth constraints for Codex implementation work.
- **Rationale:** Codex needs durable project context to avoid inventing systems or drifting from the intended direction.
- **Consequences:** `docs/vision.md`, `docs/current-state.md`, `docs/decisions.md`, and `docs/milestones.md` should remain clear, current, and constraint-oriented.
- **Related docs:** `AGENTS.md`, `README.md`

### 2026-07-14 — Living notes can feed decisions later

- **Decision:** Living notes may be added later as rough inputs, but they are not source-of-truth until promoted into the core docs.
- **Rationale:** The project benefits from free-form thinking while still giving Codex stable constraints.
- **Consequences:** Future notes should be short, clearly provisional, and periodically summarized into accepted, open, or rejected decisions.
- **Related docs:** `AGENTS.md`

### 2026-07-14 — Playable-chunk milestones

- **Decision:** Milestones should be organized around free-flowing playable chunks rather than rigid production phases.
- **Rationale:** Playable validation fits the project's emphasis on early testability and compact solo development.
- **Consequences:** Milestones should describe goals, inclusions, exclusions, and verification instead of detailed sprint plans.
- **Related docs:** `docs/milestones.md`

### 2026-07-14 — Testing strategy deferred

- **Decision:** Testing strategy is currently undecided.
- **Rationale:** The project is still establishing its foundation, and testing should be revisited after early Unity/project structure decisions are clearer.
- **Consequences:** Do not introduce a testing framework or mandate a test workflow yet.
- **Related docs:** `AGENTS.md`, `docs/current-state.md`

### 2026-10-18 — Validate a basic interaction before a gameplay loop

- **Decision:** The first implementation target should be a basic interaction proof rather than a representative gameplay loop.
- **Rationale:** Starting with a real-time, tick-event-driven loop reaches too early into unresolved gameplay and architecture decisions. A smaller proof can validate the project's basic player-input and feedback path with less cost and fewer assumptions.
- **Consequences:** The current milestone should contain one choice, one immediate visible state change, and a reset path. RTWP, simultaneous ticks, event-driven simulation, regional systems, and durable gameplay architecture are deferred until a smaller interaction works and is easy to change.
- **Related docs:** `docs/current-state.md`, `docs/milestones.md`, `docs/vision.md`

### 2026-11-02 — Bounded economic strategy inspirations

- **Decision:** Use Offworld Trading Company's economic competition and Victoria 3's evolving economic systems and systemic interactions as inspirations for Frontier Company's economic strategy direction.
- **Rationale:** Economic depth can support company identity and meaningful choices when players have compelling reasons to engage, consequences extend beyond profit, and cause and effect remain understandable. Meaningful competition can come from independent companies and an evolving world without requiring PvP.
- **Consequences:** Evaluate future economic prototypes against four lessons: purposeful economic depth; competition that does not depend on PvP; systemic consequences beyond profit; and feedback that explains what happened, why, available responses, and lessons learned. Preserve compact solo scope, RTWP with simultaneous ticks, bounded campaigns, and the existing basic interaction proof as the immediate target. Specific economic mechanics, competitor behavior, and simulation architecture remain undecided. This does not commit the project to reproducing either reference game or establish factual claims about why either game's audience was limited.
- **Source:** [Shared conversation handoff summary](https://chatgpt.com/s/t_6ae89976ba3c8191b99cac57f01a14e2), applied to this project at the user's request.
- **Related docs:** `docs/vision.md`, `docs/current-state.md`, `docs/milestones.md`

### Feature implementation after initial setup

The repository foundation is complete. Approval for the first structural changes applied to initial setup. Agents can now implement and test requested features across files without seeking approval for each edit. This keeps solo development moving while preserving the planning guidance and specific approval requirements in `AGENTS.md`.

### 2026-12-21 — Short economic campaigns

The player owns a chartered company that can gradually gain governmental powers. Sub-companies and the needs and influence of residents can challenge the owner's plans in a mixed economy. Keep the focus on economic decisions that matter within one short, replayable run. The fictional setting spans medieval craft through early mechanization, with steam as the ceiling.

### 2026-12-21 — Hex island and production

Basic resources occur on island hexes. Rich and special deposits can spawn randomly or through events, changing the value of locations between and during runs. Players can extract and use raw goods or refine them for greater value, practical use or both.

### 2026-12-21 — Four markets and accessible logistics

Each outpost has a local market. Each faction aggregates its outposts. The island aggregates the player and AI factions. The external market represents the wider world. Keep local availability distinct from aggregate supply so geography matters.

Prefer physical transport and outpost storage. Ease of use takes priority over simulation detail. Players should be able to diagnose shortages and act without managing each delivery. See the [vision](vision.md) for the scope of each market.

### 2026-12-21 — One expedition with four paths to victory

An external authority grants provisional charters. Several companies can earn permanent operating rights. Only one can win the governing charter. Independence challenges the authority itself. Charter standing is one political path, so other strategies need no conversion into standing points.

| Path | Victory aim |
| --- | --- |
| Economic | Hold the highest company valuation at the end of the game. |
| Political | Earn the governing charter through standing with the external authority. Reward meaningful achievements across trade, industry and public welfare. |
| Acquisition | Buy every rival company's charter before competitors consolidate. |
| Independence | Dominate the island economy and secure independence from the external authority. This is the hardest path. |

Target 60–90 minutes including typical pauses. Provide a visible deadline, meaningful rival competition, changing markets and opportunities to recover from setbacks. Bankruptcy follows exhausted recovery options. Expiry closes outstanding objectives and triggers final evaluation. Ordinary renewal alone does not settle victory.

### 2026-12-21 — Future effects between islands

Plan for an expedition's outcome to influence the next island. Defer design and implementation of carryover until the standalone loop is enjoyable across repeated runs with no persistent rewards. Geography, markets, competitors and events should sustain replayability first.

## Accepted for Experiment 02

Keep working quantities small to support scarcity and mental arithmetic. Settlements employ single-digit crews at the start. Sites feed local stores. Timed shipments connect towns to their port. Test competing companies, resident needs, variable export specialties, local saves and four victory routes before considering persistent progression. Exact prices and thresholds remain experimental.

## Open

How often does the island specialty change a profitable opening? Can players identify the buyer behind a price change and tell when a road upgrade is worth its cost?

### Experimental campaign

The [Living Island experiment](play.md) tries specific timing, prices, AI and victory rules on an isolated branch. Which choices should survive playtesting? The experiment changes no accepted production architecture or main-branch prototype order.

### Campaign resolution

- How should assets, debt and temporary price spikes affect valuation? How are ties and competing victory claims resolved, including claims on the same tick?
- What standing earns political victory? Which routes end play early? Can a rival win before expiry?
- What defines consolidation, buyout eligibility and charter prices? How does an acquisition affect the acquired company's operations?
- What demonstrates economic dominance and successful independence? Can serious breaches lead to charter revocation?
- Which investments pay off in time for players to enjoy the returns? See [campaign playtest notes](notes/campaign.md).

### Economic design questions for later playable chunks

- Which powers can the company gain, and how do sub-companies and residents influence its choices?
- Which deposits, discovery methods and recipes create meaningful alternatives within that time?
- How do local prices and trades relate to aggregate markets? What can players see about rivals and overseas demand?
- How much physical movement, storage detail and automation makes delivery problems easiest to understand?

These questions can wait until a playable chunk needs them. [Island economy experiments](notes/island-economy.md) suggests ways to investigate them.

### Basic interaction content

- **Question:** What concrete choice and visible state change should the basic interaction proof use?
- **Options:** To be chosen for clarity and implementation simplicity; it does not need to represent the final game loop.
- **Needed before:** Implementing the basic interaction proof.

### Unity import state

- **Question:** What project setup details should be documented after Unity Hub and Unity have completed their required actions?
- **Options:** To be determined after import.
- **Needed before:** Expanding setup instructions in `README.md`.

### Gameplay architecture

- **Question:** What architecture should production gameplay systems use?
- **Options:** To be determined after the basic interaction proof and a later small decision loop reveal what structure is actually needed.
- **Needed before:** Implementing durable production gameplay systems.

## Rejected

### 2026-07-14 — Heavy upfront production process

- **Rejected:** Establishing heavyweight project management, large-team production workflows, or extensive templates at the foundation stage.
- **Reason:** The project is solo-developed and should stay compact, flexible, and finishable.

### 2026-07-14 — Inventing detailed systems before validation

- **Rejected:** Defining detailed gameplay systems, balance values, content taxonomies, or simulation rules before they are needed for a playable chunk.
- **Reason:** Premature detail could constrain discovery and create false source-of-truth assumptions.

### 2026-10-18 — Tick-driven simulation as the first prototype boundary

- **Rejected:** Requiring the first prototype to establish real-time ticking, a gameplay event system, or representative simulation architecture.
- **Reason:** Those concerns are deeper than the immediate need to prove that one player action can produce a clear, inspectable result. This rejection concerns prototype order, not the accepted RTWP direction for the game.
