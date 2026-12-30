# Start in Cocos Creator

You need Cocos Creator 3.8 (made and tested with 3.8.8).

## Try the demo

1. Open the `cocos` folder with Cocos Dashboard.
2. Open a scene in `assets/demo` and press Preview.

## Add SlotKit to your own project

1. Copy the folder `cocos/assets/slotkit` **and** the file `slotkit.meta` next to it into the `assets` folder of your project.
2. Copy the folder `cocos/extensions/slotkit-tools` into the `extensions` folder of your project.
3. Open the project. If there is no **SlotKit** menu, switch on `slotkit-tools` in **Extension > Extension Manager**.
4. In **Project > Project Settings**, set the design size to 1920 x 1080 and tick both *Fit Width* and *Fit Height*.

Keep the `.meta` files. Cocos uses them to connect the scripts to the prefabs.

## Make a machine

1. Choose **SlotKit > New Slot Machine...**
2. Type a name, choose a machine to start from, and tick *3D Reels* if you want them.
3. Press **Create**.
4. Drag the new prefab from `assets/slot-machines/<your name>` onto the **Canvas** of your scene.

The machine file (`.json`) is next to the prefab. See [The machine file](machine-file.md).

To use your own pictures, select the node **Symbol Art** and drag your sprite frames into its list. A picture must have the same name as its symbol: `seven.png` is the picture of the symbol `seven`.

You can also drag a ready-made machine from `assets/slotkit/prefabs` onto the Canvas.

## Check it

**SlotKit > Check Machine Files** lists the mistakes in all your machine files. When a machine cannot start, the Console says why.

## 3D reels need a perspective camera

The demo scene *Fruit 5x3 Bonus 3D* is set up already. In your own scene:

1. On the **Canvas**, untick *Align Canvas With Screen*.
2. On its **Camera**, set *Projection* to `PERSPECTIVE`, *Fov* to `30`, *Far* to `3000`, and the Z position to `2015`.
3. On the node **Payline** of the machine, drag that camera into *Perspective Camera*.
