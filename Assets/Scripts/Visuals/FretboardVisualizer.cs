using UnityEngine;
using UnityEngine.UIElements;
using FretAi.Core;
using FretAi.Core.Data;
using System.Collections;
using System.Collections.Generic;
using System.Linq;

namespace FretAi.Visuals
{
    public enum LabelMode
    {
        None,
        NoteName,
        Interval
    }

    [RequireComponent(typeof(UIDocument))]
    public class FretboardVisualizer : MonoBehaviour
    {
        [Header("Musical Data")]
        [SerializeField] private Tuning currentTuning;
        [SerializeField] private FretAi.Core.Data.Scale currentScale;
        [SerializeField] private int rootNote = 0; // C = 0

        [Header("Visualization Settings")]
        [SerializeField] private bool showOpenStrings = true;
        [SerializeField] private LabelMode labelMode = LabelMode.NoteName;

        private VisualElement root;
        private VisualElement fretboardContainer;
        private VisualElement overlayContainer;
        
        // State
        private List<(int pitch, int interval, VisualElement element)> activeNotes = new List<(int, int, VisualElement)>();
        private Coroutine currentAnimation;

        // SVG Geometry Constants (Must match Python generation script)
        private const float SvgWidth = 1100.0f;
        private const float SvgHeight = 250.0f;
        private const float ScaleLength = 2000.0f;
        private const float OffsetX = 20.0f;
        private const float TopMargin = 50.0f;
        private const float StringSpacing = 30.0f;

        private void OnEnable()
        {
            var uiDocument = GetComponent<UIDocument>();
            if (uiDocument == null) return;

            root = uiDocument.rootVisualElement;
            if (root == null) return;

            fretboardContainer = root.Q<VisualElement>("FretboardContainer");
            overlayContainer = root.Q<VisualElement>("NoteOverlayContainer");

            // Setup Button
            var toggleBtn = root.Q<Button>("ToggleLabelModeBtn");
            if (toggleBtn != null) toggleBtn.clicked += OnToggleLabelMode;
            
            var playBtn = root.Q<Button>("PlayScaleBtn");
            if (playBtn != null) playBtn.clicked += OnPlayScale;

            // Render initial state
            RenderFretboardBackground();
            RenderOverlay();
        }

        private void OnDisable()
        {
            if (root != null)
            {
                var toggleBtn = root.Q<Button>("ToggleLabelModeBtn");
                if (toggleBtn != null) toggleBtn.clicked -= OnToggleLabelMode;
                
                var playBtn = root.Q<Button>("PlayScaleBtn");
                if (playBtn != null) playBtn.clicked -= OnPlayScale;
            }
        }

        private void OnPlayScale()
        {
            if (currentAnimation != null) StopCoroutine(currentAnimation);
            currentAnimation = StartCoroutine(PlayScaleRoutine());
        }

        private IEnumerator PlayScaleRoutine()
        {
            // Dim all
            foreach (var n in activeNotes)
            {
                n.element.style.opacity = 0.2f;
                n.element.style.scale = new StyleScale(new UnityEngine.UIElements.Scale(Vector3.one * 0.8f));
            }

            // Iterate 0 (Root) to 7 (Octave/7th) depending on scale length
            // Scale Intervals usually define steps. 
            // C Major: C D E F G A B (7 notes).
            int steps = currentScale.Intervals.Length; 
            
            for (int i = 0; i < steps; i++) // 0 to 6 for heptatonic
            {
                // i is the 0-based interval index (0=Root, 1=2nd...)
                // Highlight all notes with this interval
                var intervalNotes = activeNotes.Where(x => x.interval == i).ToList();
                
                foreach (var n in intervalNotes)
                {
                    n.element.style.opacity = 1f;
                    n.element.style.scale = new StyleScale(new UnityEngine.UIElements.Scale(Vector3.one * 1.3f));
                }

                yield return new WaitForSeconds(0.5f);

                // Dim again
                foreach (var n in intervalNotes)
                {
                    n.element.style.opacity = 0.2f;
                    n.element.style.scale = new StyleScale(new UnityEngine.UIElements.Scale(Vector3.one * 0.8f));
                }
            }

            // Restore all
            foreach (var n in activeNotes)
            {
                n.element.style.opacity = 1f;
                n.element.style.scale = new StyleScale(new UnityEngine.UIElements.Scale(Vector3.one));
            }
            
            currentAnimation = null;
        }

        private void OnToggleLabelMode()
        {
            switch (labelMode)
            {
                case LabelMode.NoteName: labelMode = LabelMode.Interval; break;
                case LabelMode.Interval: labelMode = LabelMode.None; break;
                case LabelMode.None: labelMode = LabelMode.NoteName; break;
            }

            var toggleBtn = root.Q<Button>("ToggleLabelModeBtn");
            if (toggleBtn != null) toggleBtn.text = $"Toggle Labels: {labelMode}";

            RenderOverlay();
        }

        private void RenderFretboardBackground()
        {
            if (fretboardContainer == null) return;
            
            fretboardContainer.Clear();
            
            // Re-create Overlay Container
            overlayContainer = new VisualElement();
            overlayContainer.name = "NoteOverlayContainer";
            overlayContainer.style.position = Position.Absolute;
            overlayContainer.style.left = 0;
            overlayContainer.style.top = 0;
            overlayContainer.style.right = 0;
            overlayContainer.style.bottom = 0;
            fretboardContainer.Add(overlayContainer);

            // 1. Render Nut
            var nut = new VisualElement();
            nut.AddToClassList("fret-line");
            nut.style.width = 8;
            nut.style.backgroundColor = new StyleColor(new Color(0.8f, 0.8f, 0.8f)); // Light Grey
            float nutX = (OffsetX - 4) / SvgWidth * 100f; // Centered on OffsetX
            nut.style.left = new Length(nutX, LengthUnit.Percent);
            fretboardContainer.Add(nut);

            // 2. Render Frets
            for (int i = 1; i <= 13; i++) // Show up to 13
            {
                float pos = ScaleLength - (ScaleLength / Mathf.Pow(2f, i / 12f));
                float x = OffsetX + pos;
                float xPercent = x / SvgWidth * 100f;

                var fret = new VisualElement();
                fret.AddToClassList("fret-line");
                fret.style.left = new Length(xPercent, LengthUnit.Percent);
                fretboardContainer.Add(fret);
            }

            // 3. Render Inlays
            int[] singleInlays = { 3, 5, 7, 9 };
            foreach (int f in singleInlays)
            {
                CreateInlay(f, false);
            }
            CreateInlay(12, true);

            // 4. Render Strings
            int stringCount = currentTuning != null ? currentTuning.StringMidiPitches.Length : 6;
            for (int i = 0; i < stringCount; i++)
            {
                float y = TopMargin + i * StringSpacing;
                float yPercent = y / SvgHeight * 100f;
                
                var str = new VisualElement();
                str.AddToClassList("string-line");
                str.style.top = new Length(yPercent, LengthUnit.Percent);
                str.style.height = 1 + (i * 0.5f); // Progressive thickness
                str.style.backgroundColor = new StyleColor(new Color(0.7f, 0.7f, 0.7f)); // Silver
                fretboardContainer.Add(str);
            }
            
            fretboardContainer.BringToFront(overlayContainer);
        }

        private void CreateInlay(int fretIndex, bool doubleDot)
        {
            float posCurrent = ScaleLength - (ScaleLength / Mathf.Pow(2f, fretIndex / 12f));
            float posPrev = ScaleLength - (ScaleLength / Mathf.Pow(2f, (fretIndex - 1) / 12f));
            float centerX = OffsetX + (posCurrent + posPrev) / 2f;
            float xPercent = centerX / SvgWidth * 100f;

            if (doubleDot)
            {
                CreateDot(xPercent, (SvgHeight / 2f - 40) / SvgHeight * 100f);
                CreateDot(xPercent, (SvgHeight / 2f + 40) / SvgHeight * 100f);
            }
            else
            {
                CreateDot(xPercent, 50f); // Center
            }
        }

        private void CreateDot(float xPercent, float yPercent)
        {
            var dot = new VisualElement();
            dot.AddToClassList("inlay-dot");
            dot.style.left = new Length(xPercent, LengthUnit.Percent);
            dot.style.top = new Length(yPercent, LengthUnit.Percent);
            fretboardContainer.Add(dot);
        }

        [ContextMenu("Force Render")]
        public void RenderOverlay()
        {
            if (overlayContainer == null)
            {
                if (root != null) overlayContainer = root.Q<VisualElement>("NoteOverlayContainer");
                if (overlayContainer == null) return;
            }

            overlayContainer.Clear();
            activeNotes.Clear();
            if (currentAnimation != null) StopCoroutine(currentAnimation);

            if (currentTuning == null || currentScale == null) return;

            var noteElements = new List<(int pitch, VisualElement element)>();
            int stringCount = currentTuning.StringMidiPitches.Length;
            
            // Loop Strings
            for (int s = 0; s < stringCount; s++)
            {
                int openPitch = currentTuning.StringMidiPitches[s];
                float yPercent = GetStringYPercent(s);

                for (int f = 0; f <= 12; f++)
                {
                    if (f == 0 && !showOpenStrings) continue;

                    int notePitch = MusicalMath.GetNoteAtFret(openPitch, f);

                    if (MusicalMath.IsNoteInScale(notePitch, rootNote, currentScale))
                    {
                        var el = CreateNoteVisual(f, notePitch, yPercent);
                        // Hide initially
                        el.AddToClassList("note-hidden");
                        noteElements.Add((notePitch, el));
                        
                        // Store in activeNotes for playback
                        int interval = MusicalMath.GetIntervalIndex(notePitch, rootNote, currentScale);
                        activeNotes.Add((notePitch, interval, el));
                    }
                }
            }

            // Start Animation
            if (Application.isPlaying)
            {
                currentAnimation = StartCoroutine(AnimateEntrance(noteElements));
            }
            else
            {
                // In Editor, just show them
                foreach(var item in noteElements) item.element.RemoveFromClassList("note-hidden");
            }
        }

        private IEnumerator AnimateEntrance(List<(int pitch, VisualElement element)> notes)
        {
            // Sort by pitch (low to high)
            var sortedNotes = notes.OrderBy(x => x.pitch).ToList();

            foreach (var item in sortedNotes)
            {
                item.element.RemoveFromClassList("note-hidden");
                // Small delay for cascade effect
                yield return new WaitForSeconds(0.03f);
            }
        }

        private VisualElement CreateNoteVisual(int fretIndex, int notePitch, float yPercent)
        {
            var noteMarker = new VisualElement();
            noteMarker.AddToClassList("note-marker");

            float xPercent = GetFretXPercent(fretIndex);

            noteMarker.style.left = new Length(xPercent, LengthUnit.Percent);
            noteMarker.style.top = new Length(yPercent, LengthUnit.Percent);

            // Check if Root
            int intervalIdx = MusicalMath.GetIntervalIndex(notePitch, rootNote, currentScale);
            if (intervalIdx == 0)
            {
                noteMarker.AddToClassList("root-note");
            }

            // Label
            if (labelMode != LabelMode.None)
            {
                var label = new Label();
                label.AddToClassList("note-text");
                if (labelMode == LabelMode.NoteName)
                    label.text = MusicalMath.GetNoteName(notePitch);
                else
                    label.text = (intervalIdx + 1).ToString();
                noteMarker.Add(label);
            }

            overlayContainer.Add(noteMarker);
            return noteMarker;
        }

        // --- Geometry Helpers ---

        private float GetStringYPercent(int stringIndex)
        {
            // Note: In SVG, string 0 (High E usually) or Low E depending on generation order.
            // My Python script: `for i in range(strings):`
            // Tuning.cs: 40, 45, 50... (Low to High).
            // Usually Index 0 = Low E (Bottom string visually? Or Top?).
            // In Tablature: Top line is High E.
            // In Python script: y increases (goes down).
            // If Tuning[0] is Low E (40), and we want Standard Orientation (Low E at Bottom of screen? Or Top?)
            // Screenshot: Usually Low E is at the BOTTOM (Thick string).
            // My Python script generates lines of increasing thickness.
            // `thickness = 1 + (i * 0.4)`. i=0 is thin. i=5 is thick.
            // So Python: i=0 (Top) is THIN (High E). i=5 (Bottom) is THICK (Low E).
            
            // But Tuning.cs has [0] = 40 (Low E).
            // So we need to reverse the index mapping if we want Low E at the bottom (Thick).
            // If Tuning[0] is Low E, it should map to SVG Index 5 (Bottom).
            
            // Let's assuming Tuning is Standard (Low E to High E).
            // Visualizer (i=0 is Top). 
            // We want High E at Top.
            // So Tuning[Last] should be at SVG[0].
            
            // Let's keep it simple: Map Tuning[s] to SVG[s] directly for now,
            // but check if the visual thickness matches.
            // If Tuning[0] is Low E (40), and SVG[0] is Thin (Top), that's inverted physics but maybe okay for tabs?
            // Actually, usually Low E is Thick.
            // So if SVG[0] is Thin, it should be High E (64).
            // Tuning: 40, 45, 50, 55, 59, 64.
            // We need to iterate Tuning in REVERSE to match SVG 0..5 (Thin..Thick).
            
            // Wait, Python script: `thickness = 1 + (i * 0.4)`.
            // i=0: 1.0 (Thin) -> Top
            // i=5: 3.0 (Thick) -> Bottom
            
            // So SVG Top = Thin String. SVG Bottom = Thick String.
            // Guitar: Top string (physically closest to chin) is Thick (Low E).
            // Tablature: Top line is High E (Thin).
            
            // If we want "Tablature View":
            // Top Line (Thin) = High E (64).
            // Tuning array: [Low E ... High E].
            // So Tuning[5] maps to SVG Line 0.
            
            // Let's invert the index for Y position calculation.
            // stringIndex is index in Tuning array (0=Low E).
            // Visual Index (0=Top) should be (Total - 1 - stringIndex).
            
            int visualIndex = (currentTuning.StringMidiPitches.Length - 1) - stringIndex;
            float yPixels = TopMargin + visualIndex * StringSpacing;
            return (yPixels / SvgHeight) * 100.0f;
        }

        private float GetFretXPercent(int fretIndex)
        {
            if (fretIndex == 0)
            {
                // Nut position is OffsetX.
                // Open notes usually placed left of nut.
                // Let's say centered at OffsetX/2.
                return ((OffsetX / 2.0f) / SvgWidth) * 100.0f;
            }

            // Calculate pos for fret i and i-1
            float posI = ScaleLength - (ScaleLength / Mathf.Pow(2.0f, fretIndex / 12.0f));
            float posPrev = ScaleLength - (ScaleLength / Mathf.Pow(2.0f, (fretIndex - 1) / 12.0f));
            
            float xI = OffsetX + posI;
            float xPrev = OffsetX + posPrev;
            
            float centerPixels = (xI + xPrev) / 2.0f;
            return (centerPixels / SvgWidth) * 100.0f;
        }
    }
}
