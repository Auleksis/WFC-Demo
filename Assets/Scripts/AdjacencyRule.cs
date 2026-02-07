using System.Collections.Generic;

public class AdjacencyRule
{
    public enum Direction : int
    {
        UP = 0,
        RIGHT = 1,
        DOWN = 2,
        LEFT = 3,
    }

    private Dictionary<Direction, HashSet<Slice>> rules = new Dictionary<Direction, HashSet<Slice>>();

    private Slice slice;

    public AdjacencyRule(Slice slice)
    {
        this.slice = slice;
        rules[Direction.UP] = new HashSet<Slice>();
        rules[Direction.RIGHT] = new HashSet<Slice>();
        rules[Direction.DOWN] = new HashSet<Slice>();
        rules[Direction.LEFT] = new HashSet<Slice>();
    }

    public void AddRule(Direction direction, Slice anotherSlice)
    {
        rules[direction].Add(anotherSlice);
    }

    public Dictionary<Direction, HashSet<Slice>> DirectionalRules
    {
        get => rules;
    }
}
