# Pacman Cherry Chase

A small Pac-Man-style game in C# Windows Forms (.NET Framework 4.7.2). Steer Pacman with the arrow keys and eat the cherry: every cherry is one point, and a new one appears at a random spot. Pacman wraps around the edges of the window.

It was my first game in C#, built while following the MOO ICT Windows Forms game tutorials.

## How it works

- A `Timer` ticks every 20 ms and moves Pacman by a fixed speed in the held direction.
- The sprite changes with the direction (`Resources/Up.gif`, `down.gif`, `left.gif`, `right.gif`).
- Collision with the cherry is a `Bounds.IntersectsWith` check; the cherry then respawns inside the window.

## Build and run

Open `WindowsFormsApp1.sln` in Visual Studio and press F5, or from a Developer prompt:

```
msbuild WindowsFormsApp1.sln /p:Configuration=Release
WindowsFormsApp1\bin\Release\WindowsFormsApp1.exe
```

## Author

Armando Kumani, Department of Informatics, University of Piraeus.
