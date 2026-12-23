# Peaceful Mathematics

A calm-themed maths game for primary school children, written in C# with Windows Forms. It is a second version of [Math Adventure](https://github.com/furkanturkarslan/math-adventure) with a new theme and settings that are saved between sessions. The interface is in Turkish.

![Background art](PeacefulMathematics/Images/Designs/Background.jpg)

## Features

- 6 timed levels with 20 questions each
- Addition, subtraction, multiplication and division, each of which can be switched on or off
- Subtraction never gives a negative result, and division always gives a whole number
- Skipped questions come back at the end of the level
- Star rating, saved progress and a top 10 scoreboard stored as JSON

## Built with

C#, .NET Framework 4.8, Windows Forms, Newtonsoft.Json

## Run it

1. Clone the repository on Windows.
2. Open `PeacefulMathematics/MatematikOyunu.sln` with Visual Studio.
3. Restore the NuGet packages, then press `F5`.

## Code overview

| File | What it does |
| --- | --- |
| `Form1.cs` | Game loop: questions, timer, scoring and levels |
| `MathProblem.cs` | Builds a question and its answer |
| `GameSettings.cs` | Loads and saves the selected operations |
| `ScoreRecord.cs`, `ScoreboardForm.cs` | Score data and the scoreboard |
| `FormResizer.cs` | Scales the interface with the window |
