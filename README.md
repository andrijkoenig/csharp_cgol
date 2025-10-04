# 🧬 Conways Game of Life 

My own simple and minimalist implementation of [**Conway's Game of Life**](https://en.wikipedia.org/wiki/Conway%27s_Game_of_Life). 
Built using C# and .NET, it uses character-based animation to simulate cellular life based on simple rules of survival, birth, and death.

---

## How to run it

- Use a Monospace Font in your Terminal as it wont render properly otherwise
- Type `dotnet run` to start
- Press `Ctrl + C` to stop  

---

## Configuration

Change these values at the top of the file to tweak the simulation:

```csharp
const int LIFE_PROBABILITY_PERCENTAGE = 20; // % chance a cell is alive at start (0 - 100)
const int FPS = 30;                         // Frames per second
const int HEIGHT = 30;                      // Grid height
const int WIDTH = 100;                      // Grid width
const char CELL = '@';                      // The char that represents an alive cell
```