# Meridian expedition

Use Unity 2022.3.62f1. Open Assets/Scenes/SampleScene.unity and press Play. The scene looks empty in Edit Mode. The game creates its interface on entering Play Mode. Maximize the Game tab for a clear view. Runs are held in memory only.

## First sailing

1. Choose a gold field, green forest or grey ore deposit. A plus means three lots per tick instead of two. Click **Found Meridian port here**. A rich forest near grain and ore is a good start.
2. Select nearby unclaimed land and establish outposts. Secure food early. Workers eat one grain per tick plus one per three sites. Emergency imports cover shortages at the buy price plus three.
3. Press **N** or **Step**. A gold marker represents goods in transit. Select the source to see its local stock, shipment and arrival time. Each dispatch costs one coin per tick of travel. Sites pay four per tick. The company pays an extra fee equal to the square of the number of sites beyond eight.
4. Open **Trade**. Port stock is available immediately. Firm stock includes local stores and transit. The two market quotes reflect island trade pressure and overseas demand. Executable buy and sell buttons show the total for the selected lot count, including spreads. Auto sells above Keep at settlement. Switch to Hold for an order or independence.
5. On **Estate**, build a smelter once timber and ore arrive. Add a smithy when you can spare a second timber. Each processes one batch per tick and costs two even when idle. Smelters run first, so fresh iron can feed a smithy immediately.

Space toggles pause and 5x. The speed buttons include 1x (50 seconds per tick) and 25x (two seconds). Every six ticks the game pauses for a new Crown order, demand swing and possible rich discovery. Deliver before the refresh. Reset opens a confirmation with same-seed replay and a fresh island.

## Win the charter

- **Economic** — beat each active rival's value at tick 72. Value includes cash less debt, developed assets and 75% of baseline inventory value, including cargo.
- **Political** — complete eight or more orders and lead standing at tick 72. This takes precedence when both final conditions hold.
- **Acquisition** — buy both rivals before tick 48. Their sites and goods join your network. Watch the network fee after the first purchase. Close excess sites for partial refunds.
- **Independence** — from tick 36, hold at least half the cumulative output, 12 grain and six tools at port and declare on Charters. Extraction and smelting batches count once, tools twice.

Early wins require action before final settlement. Cash below minus 100 at settlement ends the run. Borrow on Charters before insolvency if repayment in eight ticks looks feasible. A tie alone cannot win.

## Scope of this experiment

Rivals expand and sell into the shared price system. Their political progress is simulated from food security. They cannot buy you out. Trade uses abstract counterparties, instant port transactions and common quotes. Outposts have physical inventories and automated shipments, with local demand concentrated at the port. Independent sub-companies, separate outpost order books, saves and persistent progression remain outside this build.

## Reproduce checks

With the Editor closed, run the Unity executable with these arguments from the project root. The check exits the Editor itself.

```sh
-batchmode -nographics -projectPath "$PWD" -executeMethod ExpeditionChecks.Smoke -logFile -
```

For simulation checks compile Assets/Expedition.cs and Checks/Campaigns.cs together as a console executable with Unity's bundled Mono C# compiler, then run with Mono. Modes 0–5 cover inactivity, rapid expansion, orders, acquisitions, independence and industry across seeds 0–99. These scripted policies test reachability and sensitivity to strategy. Their outcomes do not predict human win rates.
