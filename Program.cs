using System.Diagnostics;
using System.Text;

// CHANGE THESE VALUES AS YOU LIKE
const int LIFE_PROBABILITY_PERCENTAGE = 20;
const int FPS = 30;
const int HEIGHT = 30; 
const int WIDTH = 100;
const char CELL = '@';


// Code starts here
const double FrameTime = 1000 / FPS;
bool[,] _world = generateWorld(HEIGHT, WIDTH);

Stopwatch stopwatch = new Stopwatch();

while (true)
{ 
    stopwatch.Restart();

    _world = GetNextWorldState(_world, out string worldString);

    Console.Clear();
    Console.Write(worldString);

    var delay = FrameTime - stopwatch.ElapsedMilliseconds;
    await Task.Delay((int)delay);
}

// Methods
bool[,] GetNextWorldState(bool[,] world, out string worldString)
{
    bool[,] newWorldState = new bool[world.GetLength(0), world.GetLength(1)];
    var sb = new StringBuilder();

    for (int i = 0; i < world.GetLength(0); i++)
    {
        for (int j = 0; j < world.GetLength(1); j++)
        {
            var neighbors = GetNeighborsOfCell(i, j);
            var oldCellState = world[i, j];
            var newCellState = getNewCellState(oldCellState, neighbors);

            newWorldState[i, j] = newCellState;
            var val = newCellState ? CELL : ' ';
            sb.Append(val);
        }
        sb.AppendLine();
    }

    worldString = sb.ToString();
    return newWorldState;

    bool getNewCellState(bool currentCellState, int neighborCount) =>
        neighborCount switch
        {
            2 => currentCellState,
            3 => true,
            _ => false
        };
    int GetNeighborsOfCell(int x, int y)
    {
        int[] tranformationValues = [-1, 0, 1];
        var allPossibleTranformationsExceptCenter = tranformationValues.SelectMany(x => tranformationValues.Select(y => (x, y))).Where(pair => pair.x != 0 || pair.y != 0);
        var realCellCoordinates = allPossibleTranformationsExceptCenter.Select(pair => (x: pair.x + x, y: pair.y + y));
        var validCellCoordinates = realCellCoordinates.Where(pair => isValidXValue(pair.x) && isValidYValue(pair.y));
        return validCellCoordinates.Count(pair => world[pair.x, pair.y]);
    
        bool isValidXValue(int xValue) => IsInRange(xValue, 0, world.GetLength(0));
        bool isValidYValue(int yValue) => IsInRange(yValue, 0, world.GetLength(1));
        bool IsInRange(int value, int min, int max) => value >= min && value < max;
    }
}

bool[,] generateWorld(int max_rows, int max_cols)
{
    var world = new bool[max_rows, max_cols];
    Random random = new Random();

    for (int i = 0; i < world.GetLength(0); i++)
    {
        for (int j = 0; j < world.GetLength(1); j++)
        {
            world[i, j] = randomBool();
        }
    }

    return world;
    bool randomBool() => random.Next(100) < LIFE_PROBABILITY_PERCENTAGE;
}