# Vision

## Project identity

Frontier Company is a compact economic strategy game built in Unity by a solo developer. It uses Real-Time with Pause (RTWP) and simultaneous ticks. In each short, replayable campaign, the player owns a small chartered company that can gradually acquire governmental powers on a changing island.

The fictional setting blends medieval crafts and early mechanization. Steam power is the upper limit. The setting borrows from human eras without following a historical timeline.

Three references guide different parts of play. *Victoria 3* inspires interdependent production and markets. *Offworld Trading Company* inspires competition over resources and the timing of trades. *Against the Storm* sets the ambition for a compact run where changing conditions reward a different plan next time.

## The island economy

Establish outposts on a hexagonal island, extract basic resources and decide what to use, sell or refine. Processing can increase sale value, supply the company's own operations or do both. Rich and special deposits can appear through random placement or events. A new find should give the player reason to reconsider an investment while there is still time to act.

The economy is mixed. The player directs the parent company. Sub-companies can pursue interests of their own, and residents' needs and influence can put pressure on company decisions. Gaining public authority should deepen those choices within the same short campaign.

| Market | Scope | Player question |
| --- | --- | --- |
| Local | One outpost, its stored goods, production and demand | What can I use here now? |
| Faction | All outposts belonging to one faction | Where do I have a surplus or shortage across my company? |
| Island | All factions together, including AI rivals | Who else can supply this good or compete for it? |
| External | The world beyond the island | Is importing or exporting worthwhile? |

Prefer physical shipments between outpost stores. A faction surplus can coexist with a local shortage. The player should be able to see why, when relief is expected and what they can change. Abstract routine transport whenever more detail would make those answers harder to find or demand repetitive management.

## One expedition per island

Aim for 60–90 minutes including typical pauses. Establish a foothold, expand, specialize and consolidate while competitors pursue their own interests. A visible charter deadline gives investments a time horizon. Pausing stops the clock. Market changes, residents' needs and rival decisions should create pressure and opportunities.

The shared objective is to determine the island's economic future. Compete through end-of-run valuation, political standing, buying all rival charters before consolidation or the harder pursuit of independence through economic dominance. Several companies can retain permanent charters, but only one can hold the superior governing charter.

Each island must be worth replaying on its own. Defer effects from previous expeditions until that holds.

## Design pillars

- **Accessible complexity:** make the immediate choice and its consequences easy to read. Let players inspect the underlying causes on demand.
- **Ownership:** the player should feel responsible for the organization they build and the consequences it creates.
- **Company identity:** the organization should develop a recognizable character through player choices and constraints.
- **Meaningful risk:** choices should involve tradeoffs, exposure, and consequences rather than guaranteed optimization.
- **Systemic interaction:** important outcomes should emerge from interacting systems, not isolated one-off mechanics.
- **Contextual strategy:** good decisions should depend on the current regional situation and company state.
- **Emergent consequences:** the game should support surprising but understandable outcomes.
- **Bounded campaigns:** play should have finishable campaign arcs rather than endless sprawl.
- **Finishable scope:** the project should stay compact enough for solo development.
- **Early testability:** core assumptions should become playable and testable early.

## Economic strategy direction

Frontier Company takes inspiration from Offworld Trading Company's economic competition and Victoria 3's evolving economic systems and systemic interactions. These references guide design questions; the project is not intended to become a smaller version of either game or inherit their scope or complexity.

- **Economic depth needs purpose:** players should have compelling reasons to engage with economic decisions, connected to their company, its commitments, and the surrounding world.
- **Competition need not depend on PvP:** independent companies and an evolving world can provide meaningful competitive pressure. Their specific implementation remains undecided.
- **Consequences extend beyond profit:** economic decisions should affect the wider situation and future choices, supporting the existing pillars of systemic interaction and emergent consequences.
- **Complexity must be understandable:** players should be able to understand what happened, why it happened, what they can do, and what they can learn. Readability should support depth rather than remove it.

The intent is to preserve compelling economic strategy while learning from potential barriers to its audience, without treating claims about either reference game's commercial performance as established facts. These lessons remain bounded by compact solo development, RTWP, finishable campaigns, and early playable validation. They do not define an economy model or expand the first interaction proof.

## Scope principles

- Prefer depth from interaction over breadth from content volume.
- Prefer compact systems that can be observed, tuned, and explained.
- Prefer playable validation chunks over large speculative design documents.
- Validate the basic input-state-feedback chain before building a complete gameplay loop or simulation framework.
- Keep campaign scope bounded.
- Make consequences readable enough that the player can learn from them.
- Avoid committing to detailed mechanics before they are needed for a playable chunk.

## Non-goals

- Frontier Company is not intended to be an endless grand strategy game.
- Frontier Company is not intended to be a maximalist tycoon simulation.
- Frontier Company is not intended to rely on a large authored content library.
- Frontier Company is not multiplayer-first.
- Frontier Company should not require large-team production processes.

## Deliberately undecided

The following areas are intentionally not specified yet:

- exact economy model;
- exact regional simulation model;
- company roles, jobs, units, or staff structure;
- specific goods, recipes, deposit properties and discovery rules;
- pricing, trade, transport detail and market information visibility;
- island size, generation rules and outpost placement;
- forms of public authority, sub-company autonomy and population influence;
- exact pacing, victory thresholds, competing claims and future carryover effects;
- tick length, timing values, and simulation scheduling details;
- user interface layout;
- balance values;
- testing framework.
