# Experimental branch state

Unity 2022.3.62f1 loads the playable Meridian expedition in SampleScene through a runtime initializer. See the [play guide](play.md) for scope, controls and verification.

- Assets/Expedition.cs contains the seeded economy, rival decisions and simultaneous settlement phases.
- Assets/FrontierGame.cs supplies the map, time controls and game interface.
- Assets/Editor/ExpeditionChecks.cs runs a batch Play Mode smoke check.
- Checks/Campaigns.cs exercises the simulation independently of the Editor.

The branch tests an end-to-end loop under explicit experimental authorization. Implementation choices here remain provisional. The original interaction proof remains the baseline plan on main.
