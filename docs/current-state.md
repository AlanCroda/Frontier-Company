# Experiment 02 · Living Island

The experimental branch runs a 48-month island campaign in Unity 2022.3.62f1. Open SampleScene and press Play. See [the play guide](play.md). Experiment 01 remains available at commit 088dccd.

- Expedition.cs owns seeded geography, towns, company state, time, charters and victory checks.
- Economy.cs covers recipes, market clearing, resident demand, freight, foreign prices and rival investment.
- FrontierGame.cs controls Play Mode, time and a local save. IslandMap.cs and Ledgers.cs draw the interactive map and company panels.
- Editor/ExpeditionChecks.cs runs the batch Play Mode check. Checks/Campaigns.cs runs without Unity.

The experimental values are provisional. Town populations represent workers in aggregate. Company reserves replace internal currency transfers. Local quotes signal scarcity, island transactions settle instantly and overseas buyers use a reference price and shipping limit. Wagons travel direct links. Rivals invest under different policies, gain standing through profitable supply and can go bankrupt. They do not buy other charters or declare independence. Independent subsidiaries, persistent rewards and individual households remain deferred.
