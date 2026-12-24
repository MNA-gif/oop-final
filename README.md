# Dalgıç (Oxygen Diver)

A 3D underwater game in side view: the diver moves with the arrow keys (or WASD), collects treasure and air bubbles for points and avoids fish, which take oxygen away. Oxygen also runs out slowly over time. Reach 100 points to win; if oxygen reaches 0 you lose. Press R to play again.

## Classes

| Class | Kind | Job |
|---|---|---|
| `Diver` | MonoBehaviour | Main character: keyboard movement and the guarded `Oxygen` value. |
| `ScoreBoard` | Normal C# class | Keeps the score. Guarded `Points` property, constructor `ScoreBoard(maxPoints)`. |
| `AirBubble` | Normal C# class | Data for a bubble. Constructor `AirBubble(name, oxygenAmount)`. |
| `SeaObject` | Abstract base class (MonoBehaviour) | Shared touch code for everything in the sea. |
| `Bubble` | Child of `SeaObject`, `IScoreable` | Gives oxygen and points, rises. |
| `Fish` | Child of `SeaObject` | Takes oxygen, swims left and right. |
| `Treasure` | Child of `SeaObject`, `IScoreable` | Gives a lot of points, stays still. |
| `GameManager` | MonoBehaviour | Moves all sea objects, checks win / lose, shows the HUD. |
| `IScoreable` | Interface | Anything that gives points (`ScoreValue`). |

## Roles (Step 1)

- **Main character:** `Diver`.
- **Protected value:** `Oxygen` in `Diver`, kept between 0 and `maxOxygen` by the setter. `IsDrowning` is a calculated property (get only).
- **Decreases it:** `Fish`, and the time drain in `Diver`.
- **Increases it:** `Bubble`.
- **Data class:** `AirBubble`, created with `new` in `Bubble`.

## Inheritance (Step 2)

- **Base class:** `SeaObject`. The touch code (`OnTriggerEnter`, `GetComponent`, `Destroy`) is written only here. It has a `protected float amount` field and a `protected virtual void Apply(Diver diver)` method.
- **Child classes:** `Bubble`, `Fish` and `Treasure` override `Apply`. Each calls `base.Apply(diver)` first, then adds its own effect.

## Final requirements

1. **Private fields, 2 guarded properties:** all fields are `private`, `protected` or `[SerializeField] private`. Guards: `Diver.Oxygen` and `ScoreBoard.Points`.
2. **Normal C# class with a constructor:** `ScoreBoard(maxPoints)` (created in `Diver.Start`) and `AirBubble(name, oxygenAmount)` (created in `Bubble.Awake`).
3. **1 base class, 3 children:** `SeaObject` with `Bubble`, `Fish` and `Treasure`.
4. **virtual / override through a base-type list:** `GameManager` keeps a `List<SeaObject>` and calls the virtual `Move()` on each one every frame. Fish swim, bubbles rise, treasure uses the base version and stays still.
5. **Abstract and interface:** `SeaObject` is `abstract` with the abstract method `Describe()`, which every child writes. `GameManager` calls it through the same list at the start. The interface `IScoreable` is used by `Bubble` and `Treasure`.
6. **At least 6 classes:** 8 classes and 1 interface, each with one job.
