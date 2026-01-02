# Specification - Fretboard Core Visualization

## Goal
The goal of this track is to implement a functional, interactive fretboard for Android that can dynamically display the C Major scale and toggle interval labels.

## Requirements
- **Interactive Fretboard:** A visual representation of a 6-string guitar fretboard (22 frets).
- **Musical Logic:** A system to calculate note positions based on standard tuning (E2 A2 D3 G3 B3 E4).
- **Scale Overlay:** Dynamic rendering of the C Major scale across the entire fretboard.
- **Interval Toggling:** UI toggle to switch between showing note names (C, D, E...) and interval labels (R, 2, 3...).
- **Performance:** Maintain 60 FPS on Android during interactions.

## Technical Approach
- **Unity UI Toolkit:** Used for the main interface and fretboard container.
- **ScriptableObjects:** To define scale formulas and tuning data.
- **C# Logic:** A `FretboardManager` to coordinate between musical data and the visual representation.
