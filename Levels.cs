public static class Levels
{
    public static readonly string[] MapRows =
    {
        "##########",   // y = 0
        "#..#.....#",   // y = 1
        "#..#.##.##",   // y = 2
        "#.....#..#",   // y = 3
        "#.##.##.##",   // y = 4
        "#.#.T#...#",   // y = 5  (Тролль на позиции 4, 5)
        "#.#.##.#.#",   // y = 6
        "#...#..#.#",   // y = 7
        "#.#...$#>#",   // y = 8
        "##########",   // y = 9
    };

    public const int StartX = 1;
    public const int StartY = 1;

    public static Monster[] CreateMonsters()
    {
        return new Monster[]
        {
            Catalog.Rat(3, 3),
            Catalog.Goblin(6, 1),
            Catalog.Skeleton(8, 7),
            Catalog.Troll(4, 5),
        };
    }

    public static FloorItem[] CreateLoot()
    {
        return new FloorItem[]
        {
            new FloorItem(Catalog.SmallPotion(), 2, 2),
            new FloorItem(Catalog.SmallPotion(), 5, 7),
            new FloorItem(Catalog.Key(), 8, 1),
        };
    }

    public static Item[] CreateGoods()
    {
        return new Item[]
        {
            Catalog.SmallPotion(),
            Catalog.Sword(),
            Catalog.BigPotion(),
        };
    }
}