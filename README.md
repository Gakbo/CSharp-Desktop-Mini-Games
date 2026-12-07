# C# Desktop Mini Games

![.NET](https://img.shields.io/badge/.NET-10.0-512BD4?logo=dotnet&logoColor=white)
![C#](https://img.shields.io/badge/C%23-239120?logo=csharp&logoColor=white)
![Windows Forms](https://img.shields.io/badge/Windows%20Forms-desktop-0078D4?logo=windows&logoColor=white)
![WPF](https://img.shields.io/badge/WPF-desktop-68217A?logo=windows&logoColor=white)
[![License: MIT](https://img.shields.io/badge/License-MIT-yellow.svg)](LICENSE)

Two small desktop games written in C#, in one Visual Studio solution:

| Game | UI framework | Idea |
|---|---|---|
| **[Snake Game](SnakeGame)** | Windows Forms | Steer the snake with the arrow keys, eat the red food to grow, don't hit a wall or yourself |
| **[Simple Game](SimpleGame)** | WPF | Move the blue square with the arrow keys without touching the red obstacles |

Both target **.NET 10** (`net10.0-windows`).

---

## 📸 Screenshots

| Snake Game | Snake Game: game over |
|:---:|:---:|
| <img src="docs/screenshots/01-snake-running.png" width="420"> | <img src="docs/screenshots/02-snake-game-over.png" width="420"> |
| **Simple Game** | **Simple Game: game over** |
| <img src="docs/screenshots/03-simple-game.png" width="260"> | <img src="docs/screenshots/04-simple-game-over.png" width="330"> |

---

## 🎮 Controls

| Key | Snake Game | Simple Game |
|---|---|---|
| ← ↑ → ↓ | Change the snake's direction (it can't turn straight back) | Move the square 5 px every 20 ms while the key is held |

---

## 🐍 Snake Game (Windows Forms)

`SnakeGame/SnakeGameForm.cs`

- A 40 × 20 grid of 20-pixel cells (an 800 × 400 window)
- A `System.Windows.Forms.Timer` moves the snake one cell every 100 ms
- The snake is a `List<Point>`: each step adds a new head and removes the tail, unless the head is on the food
- The food is placed at a random cell that isn't part of the snake
- Hitting a wall or the snake's own body ends the game
- Closing the window asks "Are you sure you want to exit?"
- Everything is drawn in `OnPaint` with `FillRectangle` and `FillEllipse`, with `DoubleBuffered` on to prevent flicker

## 🟦 Simple Game (WPF)

`SimpleGame/MainWindow.xaml.cs`

- A 400 × 400 `Canvas` with a blue player square and 10 red obstacles at random positions
- A `DispatcherTimer` runs the game loop every 20 ms. It reads the arrow keys with `Keyboard.IsKeyDown`, so holding a key moves the square smoothly
- The player can't leave the canvas
- Collisions are found with `Rect.IntersectsWith`; touching an obstacle shows "Game Over!"

---

## 📂 Project Structure

```
.
├── CSharpDesktopMiniGames.sln
├── SnakeGame/
│   ├── SnakeGame.csproj          # .NET 10 Windows Forms
│   └── SnakeGameForm.cs          # The whole game, including Main()
├── SimpleGame/
│   ├── SimpleGame.csproj         # .NET 10 WPF
│   ├── App.xaml(.cs)             # Starts MainWindow
│   ├── MainWindow.xaml           # Window with the 400 × 400 canvas "MyCanvas"
│   └── MainWindow.xaml.cs        # The game
└── docs/screenshots/
```

---

## 🚀 Getting Started

### Requirements

- Windows 10 or 11
- **Visual Studio 2026** with the **.NET desktop development** workload, or the **.NET 10 SDK**

### Run in Visual Studio

1. Clone the repository:
   ```bash
   git clone https://github.com/Gakbo/CSharp-Desktop-Mini-Games.git
   ```
2. Open `CSharpDesktopMiniGames.sln`.
3. Right-click **SnakeGame** or **SimpleGame** → **Set as Startup Project**, then press **F5**.

### Run from the command line

```bash
dotnet run --project SnakeGame
dotnet run --project SimpleGame
```

---

## 🔧 What Was Needed to Make Them Run

The game code is unchanged. Only the project files were added:

- **Snake Game** was a single `.cs` file. It compiles as-is with the .NET Framework `csc` compiler. In a new .NET project, *implicit usings* add `System.Threading`, which also has a `Timer` class, and the build fails with `'Timer' is an ambiguous reference`. The project turns implicit usings off, so `Timer` means the Windows Forms timer as intended.
- **Simple Game** was only the code-behind (`MainWindow.xaml.cs`) of a WPF window. The window's XAML (with the `Canvas` named `MyCanvas`) and the `App` files were missing, so it couldn't build. They were added; the canvas is 400 × 400 because the code keeps the player between 0 and 380 px and places obstacles up to 380 px.

---

## ✅ Testing

Both games were run on Windows 11 with .NET 10:

| # | Game | Test | Result |
|---|---|---|:---:|
| 1 | Both | Build the solution | ✅ 0 errors, 0 warnings |
| 2 | Snake | Start the game with no input | ✅ The snake moves right and the game ends at the wall with "Game Over! Press Enter to restart." |
| 3 | Snake | Eat food | ✅ The snake grows by one cell |
| 4 | Snake | Press ← while moving → | ✅ Ignored (can't turn straight back) |
| 5 | Snake | Close the window | ✅ Asks "Are you sure you want to exit?" |
| 6 | Simple | Start the game | ✅ Blue square and 10 red obstacles |
| 7 | Simple | Hold → | ✅ The square moves right |
| 8 | Simple | Move into an obstacle | ✅ "Game Over!" |

---

## ⚠️ Known Issues

The games were kept exactly as written, so these behaviors are still there:

**Snake Game**
- The message says "Press Enter to restart", but Enter does nothing; the game can't be restarted without closing it
- Pressing two arrow keys within one step (for example ↑ then ← while moving →) can turn the snake back into itself
- The game keeps running behind the "Are you sure you want to exit?" question, so a "Game Over" box can pop up on top of it
- Moving into the cell the tail is just leaving counts as a crash
- There is no score

**Simple Game**
- Obstacles can appear on top of the player, so about 1 game in 9 is over before you press a key
- Touching an obstacle's edge, without overlapping it, counts as a hit
- After "Game Over!" there is no way to restart, and there is no goal or score

---

## 📚 About

| | |
|---|---|
| **Author** | [Gakbo](https://github.com/Gakbo) |

---

## 📄 License

This project is licensed under the [MIT License](LICENSE).
