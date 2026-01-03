using UnityEngine;
using UnityEngine.UIElements;
using FretAi.Core.Data;

namespace FretAi.Visuals
{
    [RequireComponent(typeof(UIDocument))]
    public class FretboardRenderer : MonoBehaviour
    {
        [Header("Musical Data")]
        [SerializeField] private Tuning currentTuning;

        [Header("Visualization Settings")]
        [SerializeField] private int fretCount = 12;

        private VisualElement root;
        private VisualElement fretboardContainer;

        private void OnEnable()
        {
            var uiDocument = GetComponent<UIDocument>();
            if (uiDocument == null) return;

            root = uiDocument.rootVisualElement;
            if (root == null) return;

            fretboardContainer = root.Q<VisualElement>("FretboardContainer");

            if (fretboardContainer != null)
            {
                // Wait for layout to ensure dimensions are valid if needed, 
                // but for percentage-based layout, immediate is often fine.
                // However, registering to geometry changed is safer for responsive resizing.
                fretboardContainer.RegisterCallback<GeometryChangedEvent>(OnGeometryChanged);
            }
        }

        private void OnDisable()
        {
            if (fretboardContainer != null)
            {
                fretboardContainer.UnregisterCallback<GeometryChangedEvent>(OnGeometryChanged);
            }
        }

        private void OnGeometryChanged(GeometryChangedEvent evt)
        {
            RenderFretboard();
        }

        [ContextMenu("Force Render")]
        public void RenderFretboard()
        {
            if (fretboardContainer == null) 
            {
                Debug.LogWarning("FretboardRenderer: Container not found.");
                return;
            }

            fretboardContainer.Clear();
            Debug.Log($"FretboardRenderer: Rendering {fretCount} frets and {(currentTuning != null ? currentTuning.StringMidiPitches.Length : 0)} strings.");

            // 1. Render Frets
            // Logic for fret spacing: Position = 1 - (1/2)^(n/12)
            // Normalized to the range of frets we are showing.
            float maxPos = 1f - Mathf.Pow(2f, -fretCount / 12f);
            
            // Fret 0 is the nut (left edge).
            for (int i = 0; i <= fretCount; i++)
            {
                float pos = 1f - Mathf.Pow(2f, -i / 12f);
                float normalizedPos = pos / maxPos; // 0 to 1

                var fretLine = new VisualElement();
                fretLine.AddToClassList("fret-line");
                fretLine.style.left = new Length(normalizedPos * 100f, LengthUnit.Percent);
                
                fretboardContainer.Add(fretLine);
            }

            // 2. Render Strings
            if (currentTuning != null && currentTuning.StringMidiPitches != null && currentTuning.StringMidiPitches.Length > 0)
            {
                int stringCount = currentTuning.StringMidiPitches.Length;
                for (int i = 0; i < stringCount; i++)
                {
                    var stringLine = new VisualElement();
                    stringLine.AddToClassList("string-line");
                    
                    // Space them out evenly vertically
                    // 0% is top, 100% is bottom.
                    float vPos = 0f;
                    if (stringCount > 1)
                    {
                         vPos = (float)i / (stringCount - 1);
                    }
                    else 
                    {
                        vPos = 0.5f;
                    }

                    stringLine.style.top = new Length(vPos * 100f, LengthUnit.Percent);
                    
                    fretboardContainer.Add(stringLine);
                }
            }
        }
    }
}
