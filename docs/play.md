# Experiment 02 · Living Island

Open `Assets/Scenes/SampleScene.unity` in Unity 2022.3.62f1 and press **Play**. Double-click the Game tab to maximize it. The scene creates the game on entering Play Mode.

## A first expedition

1. Check the island's export specialty and choose a background. Merchants get seven overseas slots instead of five. Prospectors save three coins per site. Artisans save five per workshop. Settlers bring two extra workers per town.
2. Select a starting hex. Each town works its own resource for free. Grain feeds the population. Timber, grey ore, dark coal and purple flax support different industries. A plus marks an extra lot per harvest. Choose **Found free port here**.
3. Start with 68 coins and six workers before bonuses. Select a free hex within two steps and **Claim** it. A site belongs to the nearest eligible town. Check the name before buying. Try two or three complementary sites and keep coins for wages. A town of six eats two grain a month.
4. Choose **Industry** to compare inputs and margins. Try a mill near grain, linen near flax, or iron near ore and coal. Build one workshop. Click **End month** to see a full cycle, then open **Accounts** for sales and expenses.
5. In **Exchange**, select the good requested by the Crown. Choose **Hold** to keep stock locally. Deliver from the selected town before orders refresh. Import missing lots at the port if the standing is worth the expense.
6. Found a second town at least three hexes from all others. Use the arrows above the map to inspect each town. If a road clogs, mark one good for wagon priority or pave the road. Use **Routes** to see connections.

## Controls and time

- Click land to inspect it. Scroll to zoom, hold the right mouse button and drag to pan. **Fit** recenters the island.
- **Space** pauses or resumes at 2x. **N** settles the remaining month and pauses. A month takes 25 two-second steps at 1x. The 48-month charter takes 40 unpaused minutes at 1x or five at 8x.
- Step 1 starts rival investment. Harvest runs on step 5, workshops on 12, wagon dispatch on 16 and settlement on 25. Cargo moves throughout the month.
- Every four months brings a new order, an export boom, a slump and a rich discovery if available. Toggle order pauses in the bottom bar. Negative cash also pauses at close.
- **Save** replaces one local slot, LivingIsland.json in Unity's persistent data directory. **Load** during play opens the confirmation menu. Loaded games start paused. **Menu** also offers same-chart replay and a fresh island. No rewards carry between runs.

## Why did production stop?

Each working site or workshop batch takes one worker. Harvest has priority. Pause sites to free staff. A warehouse holds 12 lots per good including inbound cargo. If a whole harvest cannot fit, that site waits. A second site upgrade level adds one lot. Tools can boost harvests on alternating months and machinery every third month. Hold those goods to protect them for orders.

Each town pays one coin per active worker by default. Raise wages to two to attract migrants. Provisions feed up to three and encourage growth. Residents buy furniture and clothing on alternating months. Emergency grain imports cost money and drive residents away. A town supports two to ten workers.

Each workshop uses the inputs shown for one batch. Smelters prefer charcoal when available. Buildings process in list order. The displayed margin uses current island prices and wages. Actual returns depend on customers, freight and warehouse space. Two workshops add one rent. Town rent is one, with an additional coin for a paved road. Port rent is two.

## Following a lot

| Exchange column | Meaning |
| --- | --- |
| Store | Available in the selected town |
| Firm | All company stores plus wagons |
| Local | Indicative value adjusted by local shortage or surplus |
| Island | Price used to match different companies at settlement |
| Sea | Overseas reference before spread and export pressure |
| Offer / Need | Available supply and requested lots at the last close |

Automatic wagons connect each town to its port. Three lots share the route each month, or seven on a paved road. Resupply takes precedence over surplus exports. Priority loads one good first within each pass. Moving goods internally earns no money.

At close, towns offer surplus above their reserves. Competitors pay the island quote for matched goods and the seller receives the proceeds. Residents then consume goods. Ports sell remaining surplus abroad within their ship slots, taking turns for first access. Overseas sales depress subsequent bids that month. Manual port trades use the same slots. **Hold** blocks automatic outbound wagons and sales. Workers and workshops can still consume local grain and inputs.

## Victory

- **Economic** — lead valuation at expiry. Cash less debt, developed assets and one third of baseline warehouse value count. Cargo in transit is excluded.
- **Political** — deliver six orders for 12 standing and lead rivals at expiry. Takes precedence over economic victory.
- **Acquisition** — buy the last active rival before month 35. Acquired towns join your network. Review their wage bill and roads.
- **Independence** — after 24 months reach 40% of cumulative output with three towns, no emergency grain at the last close and three provisions plus two tools in port. Click **Declare independence**. Extraction counts per lot and crafting counts twice per batch.

Only a strict lead wins at expiry. Cash below −12 at close ends the expedition. Charters offers an 18-coin loan repayable as 23 in six months.

## Reproduce checks

With the Editor closed, run from project root using the installed Editor executable.

```sh
"$UNITY" -batchmode -nographics -projectPath "$PWD" -executeMethod ExpeditionChecks.Smoke -logFile -
```

The check enters Play Mode, starts freight and compares a JSON round trip against uninterrupted settlement. Compile Assets/Expedition.cs, Assets/Economy.cs and Checks/Campaigns.cs together as a console executable with Unity's bundled Mono compiler. The console check covers trade settlement, wagon priority, inventory limits and seven scripted policies across 60 seeds. The policies measure reachability, not human win rates.
