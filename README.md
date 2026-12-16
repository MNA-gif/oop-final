# Dalgıç (Oxygen Diver)

A 3D underwater game in side view: the diver moves with the arrow keys (or WASD) and must collect air bubbles to keep its oxygen up while avoiding fish, which take oxygen away. Oxygen also runs out slowly over time.

## Roles

- **Main character:** `Diver` (`Assets/Scripts/Diver.cs`), the diver the player controls.
- **Protected value:** `Oxygen` in `Diver`, kept between 0 and `maxOxygen` by the setter. `IsDrowning` is a calculated property (get only).
- **Decreases it:** `Fish` (`Assets/Scripts/Fish.cs`), and the time drain in `Diver`.
- **Increases it:** `Bubble` (`Assets/Scripts/Bubble.cs`), an air bubble pickup.
- **Data class:** `AirBubble` (`Assets/Scripts/AirBubble.cs`), a plain C# class with a constructor `AirBubble(name, oxygenAmount)`. `Bubble` creates one with `new`.

## Step 2: Inheritance

- **Base class:** `SeaObject` (`Assets/Scripts/SeaObject.cs`), inherits from `MonoBehaviour`. The touch code (`OnTriggerEnter`, `GetComponent`, `Destroy`) is written only here. It has a `protected float amount` field and a `protected virtual void Apply(Diver diver)` method.
- **Child classes:** `Bubble : SeaObject` overrides `Apply` to refill oxygen. `Fish : SeaObject` overrides `Apply` to take oxygen away.
- **base.Apply():** both children call `base.Apply(diver)` first (it logs the touch), then add their own effect.
