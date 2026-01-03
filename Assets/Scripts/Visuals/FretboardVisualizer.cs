using UnityEngine;
using UnityEngine.UIElements;
using FretAi.Core;
using FretAi.Core.Data;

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

            // Render initial state
            RenderFretboardBackground();
            RenderOverlay();
        }

        private void RenderFretboardBackground()
        {
            if (fretboardContainer == null) return;
            
            // Clear but preserve overlay container if it exists (it's a child)
            // Actually, best to rebuild everything.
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
                // Logic: visualIndex 0 (Top) to 5 (Bottom).
                // Thickness increases with i.
                float y = TopMargin + i * StringSpacing;
                float yPercent = y / SvgHeight * 100f;
                
                var str = new VisualElement();
                str.AddToClassList("string-line");
                str.style.top = new Length(yPercent, LengthUnit.Percent);
                str.style.height = 1 + (i * 0.5f); // Progressive thickness
                str.style.backgroundColor = new StyleColor(new Color(0.7f, 0.7f, 0.7f)); // Silver
                fretboardContainer.Add(str);
            }
            
            // Ensure overlay is on top (re-add or set z-index)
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


        private void OnDisable()
        {
            if (root != null)
            {
                var toggleBtn = root.Q<Button>("ToggleLabelModeBtn");
                if (toggleBtn != null) toggleBtn.clicked -= OnToggleLabelMode;
            }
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

        [ContextMenu("Force Render")]
        public void RenderOverlay()
        {
            if (overlayContainer == null)
            {
                // Try finding it again
                if (root != null) overlayContainer = root.Q<VisualElement>("NoteOverlayContainer");
                if (overlayContainer == null) return;
            }

            overlayContainer.Clear();

            if (currentTuning == null || currentScale == null) return;

            int stringCount = currentTuning.StringMidiPitches.Length;
            
            // Loop Strings
            for (int s = 0; s < stringCount; s++)
            {
                int openPitch = currentTuning.StringMidiPitches[s];
                float yPercent = GetStringYPercent(s);

                // Loop Frets (0 to 12)
                for (int f = 0; f <= 12; f++)
                {
                    if (f == 0 && !showOpenStrings) continue;

                    int notePitch = MusicalMath.GetNoteAtFret(openPitch, f);

                    if (MusicalMath.IsNoteInScale(notePitch, rootNote, currentScale))
                    {
                        CreateNoteVisual(f, notePitch, yPercent);
                    }
                }
            }
        }

        private void CreateNoteVisual(int fretIndex, int notePitch, float yPercent)
        {
            var noteMarker = new VisualElement();
            noteMarker.AddToClassList("note-marker");

            float xPercent = GetFretXPercent(fretIndex);

            noteMarker.style.left = new Length(xPercent, LengthUnit.Percent);
            noteMarker.style.top = new Length(yPercent, LengthUnit.Percent);

            // Label
            if (labelMode != LabelMode.None)
            {
                var label = new Label();
                label.AddToClassList("note-text");
                if (labelMode == LabelMode.NoteName)
                    label.text = MusicalMath.GetNoteName(notePitch);
                else
                    label.text = (MusicalMath.GetIntervalIndex(notePitch, rootNote, currentScale) + 1).ToString();
                noteMarker.Add(label);
            }

            overlayContainer.Add(noteMarker);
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
