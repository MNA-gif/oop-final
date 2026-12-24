// INTERFACE: a promise that a class gives points when the diver collects it.
// Bubble and Treasure implement it. Fish does not, because it gives no points.
public interface IScoreable
{
    int ScoreValue { get; }
}
