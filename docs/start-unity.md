# Start in Unity

You need Unity 6000.3 or newer.

## Try the demo

1. Open the `unity` folder with Unity Hub.
2. Open a scene in `Assets/Demo/Scenes` and press Play.

## Add SlotKit to your own project

1. Copy the folder `unity/Packages/com.abhinandan.slotkit` into the `Packages` folder of your project.
2. Choose **Window > TextMeshPro > Import TMP Essential Resources**, if you have not done that before.

## Make a machine

1. Choose **Tools > SlotKit > New Slot Machine...**
2. Type a name, choose a machine to start from, and choose flat or 3D reels.
3. Press **Create**, then Play.

You now have two files in `Assets/SlotMachines/<your name>`:

- the **machine file** (`.json`) with the reels, pays and bets. See [The machine file](machine-file.md).
- the **Symbol Art** with the picture of each symbol. Drag in your own sprites. For 3D reels you can also drag in 3D models.

You can also drag a ready-made machine from `Packages/SlotKit/Content/Prefabs` into a scene.

## Check it

Click your machine. The Slot Machine component shows what is wrong, or *Everything is set up correctly*.
**Measure Payout** plays 300,000 spins and shows how much the machine pays back.

## Good to know

- Everything under the machine is an ordinary object. Move it, restyle it or delete it.
- The 3D version has its own camera, which draws on top of your scene's main camera.
- The layout is made for landscape screens.
