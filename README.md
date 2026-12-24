# Dalgıç (Oxygen Diver)

## The game

A small 3D underwater game seen from the side. You control a diver with the arrow keys (or WASD). The diver's oxygen runs out slowly, so you collect **air bubbles** to refill it and avoid **fish**, which take oxygen away. **Treasure** chests and bubbles give points. Reach **100 points** to win; if oxygen reaches **0** you lose. Press **R** to play again.

## OOP MAP

### 1. All fields private, at least 2 properties with a guard in the setter

| File | Class | Where | Concept |
|---|---|---|---|
| `Assets/Scripts/Diver.cs` | `Diver` | `private float oxygen` + property `Oxygen` with `private set` that keeps the value between 0 and `maxOxygen` | Encapsulation, property with a guard |
| `Assets/Scripts/ScoreBoard.cs` | `ScoreBoard` | `private int points` + property `Points` with `private set` that keeps the value between 0 and `maxPoints` | Encapsulation, property with a guard |
| `Assets/Scripts/Diver.cs` | `Diver` | `IsDrowning` (get only, calculated from `oxygen`), `Score` (get only) | Calculated (read-only) property |
| All scripts in `Assets/Scripts/` (the only scripts in the project) | All classes | Every field is `private`, `protected` or `[SerializeField] private`. No public fields. | Encapsulation, access modifiers |

### 2. At least 1 normal C# class with a constructor with parameters, used in the game

| File | Class | Where | Concept |
|---|---|---|---|
| `Assets/Scripts/ScoreBoard.cs` | `ScoreBoard` | Constructor `ScoreBoard(int maxPoints)`. Created with `new` in `Diver.Start()`. | Class and object, constructor with parameters |
| `Assets/Scripts/AirBubble.cs` | `AirBubble` | Constructor `AirBubble(string name, float oxygenAmount)`. Created with `new` in `Bubble.Awake()`. | Data class (not a MonoBehaviour), constructor with parameters |

### 3. 1 base class and at least 3 child classes

| File | Class | Where | Concept |
|---|---|---|---|
| `Assets/Scripts/SeaObject.cs` | `SeaObject` | Base class. The touch code (`OnTriggerEnter`, `GetComponent`, `Destroy`) is written only here. `protected float amount` is shared with the children. | Inheritance, base class, `protected` |
| `Assets/Scripts/Bubble.cs` | `Bubble : SeaObject` | Gives oxygen and points | Child class |
| `Assets/Scripts/Fish.cs` | `Fish : SeaObject` | Takes oxygen | Child class |
| `Assets/Scripts/Treasure.cs` | `Treasure : SeaObject` | Gives points | Child class |

### 4. At least 1 virtual / override method, called through a list or array of the base type

| File | Class | Where | Concept |
|---|---|---|---|
| `Assets/Scripts/SeaObject.cs` | `SeaObject` | `public virtual void Move(float deltaTime)` (empty by default) and `protected virtual void Apply(Diver diver)` | `virtual` method |
| `Assets/Scripts/Bubble.cs`, `Fish.cs`, `Treasure.cs` | `Bubble`, `Fish`, `Treasure` | `override Move`: fish swim, bubbles rise. `Treasure` does not override it and stays still. All three `override Apply` and call `base.Apply(diver)` first. | `override`, `base` |
| `Assets/Scripts/GameManager.cs` | `GameManager` | `List<SeaObject> seaObjects`. In `Update()` it calls `seaObjects[i].Move(Time.deltaTime)` on every object. Each object runs its own version. | Polymorphism through a base-type list |

### 5. Abstract base class with at least 1 abstract method, and 1 interface used in at least 2 classes

| File | Class | Where | Concept |
|---|---|---|---|
| `Assets/Scripts/SeaObject.cs` | `SeaObject` | `public abstract class SeaObject` with `public abstract string Describe();` | Abstract class, abstract method |
| `Assets/Scripts/Bubble.cs`, `Fish.cs`, `Treasure.cs` | `Bubble`, `Fish`, `Treasure` | Each one must `override Describe()` with its own text. `GameManager.Start()` calls it through the same list. | Overriding an abstract method |
| `Assets/Scripts/IScoreable.cs` | `IScoreable` | `interface IScoreable { int ScoreValue { get; } }` | Interface |
| `Assets/Scripts/Bubble.cs`, `Treasure.cs` | `Bubble : SeaObject, IScoreable`, `Treasure : SeaObject, IScoreable` | Both implement `ScoreValue` and pass themselves with `diver.AddScore(this)`. `Fish` does not implement it. | Implementing an interface in 2 classes |
| `Assets/Scripts/Diver.cs` | `Diver` | `AddScore(IScoreable item)` takes the interface type and reads `item.ScoreValue`, so it works for any class that is `IScoreable`. | Using an interface as a type |

### 6. At least 6 of your own classes, no single class that does everything

| File | Class | Its one job | Concept |
|---|---|---|---|
| `Assets/Scripts/Diver.cs` | `Diver` | Movement and oxygen of the main character | Single responsibility |
| `Assets/Scripts/ScoreBoard.cs` | `ScoreBoard` | Keeps the score | Single responsibility |
| `Assets/Scripts/AirBubble.cs` | `AirBubble` | Data of one bubble | Data class |
| `Assets/Scripts/SeaObject.cs` | `SeaObject` | Shared touch code of all sea objects | Base class |
| `Assets/Scripts/Bubble.cs` | `Bubble` | Bubble effect and rising | Child class |
| `Assets/Scripts/Fish.cs` | `Fish` | Fish effect and swimming | Child class |
| `Assets/Scripts/Treasure.cs` | `Treasure` | Treasure effect | Child class |
| `Assets/Scripts/GameManager.cs` | `GameManager` | Moves the objects, checks win / lose, shows the HUD | Single responsibility |
| `Assets/Scripts/IScoreable.cs` | `IScoreable` | Contract for things that give points | Interface |

8 classes and 1 interface in total.
