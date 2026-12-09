using UnityEditor;
using UnityEngine;

namespace PsigenVision.Utilities.Editor
{
    public class AnimationCurveUtility
    {
        /// <summary>
        /// Generates an approximate inverse of a given AnimationCurve. 
        /// The returned curve maps the original curve's y-values back to x-values,
        /// allowing you to "invert" curve-space progress.
        /// 
        /// For example, if you have an easing curve that maps linear 0..1 to eased 0..1,
        /// this lets you recover the corresponding linear t given an eased t.
        /// </summary>
        /// <param name="curve">The original AnimationCurve to invert. Must be monotonic for meaningful results.</param>
        /// <param name="resolution">
        /// Number of samples used to approximate the inverse mapping. Higher values
        /// give smoother results but increase memory and evaluation cost slightly.
        /// Typical values: 128–512.
        /// </param>
        /// <returns>
        /// A new AnimationCurve such that approximately:
        ///     invertedCurve.Evaluate(curve.Evaluate(t)) ≈ t
        /// </returns>
        public static AnimationCurve InvertCurve(AnimationCurve curve, int resolution = 256)
        {
            if (curve == null || curve.length == 0)
                return new AnimationCurve(new Keyframe(0, 0), new Keyframe(1, 1));

            resolution = Mathf.Max(2, resolution);
            Keyframe[] keys = new Keyframe[resolution];

            // Sample original curve at evenly spaced t in [0,1]
            for (int i = 0; i < resolution; i++)
            {
                float t = i / (float)(resolution - 1); // normalized 0..1
                float y = Mathf.Clamp01(curve.Evaluate(t)); // curve output (may not be strictly [0,1])

                // Inverse mapping: swapped (x,y)
                keys[i] = new Keyframe(y, t);
            }

            // Build inverse curve with linear tangents (approximate monotonicity)
            AnimationCurve inverse = new AnimationCurve(keys);
            for (int i = 0; i < keys.Length; i++)
            {
                AnimationUtility.SetKeyLeftTangentMode(inverse, i, AnimationUtility.TangentMode.Linear);
                AnimationUtility.SetKeyRightTangentMode(inverse, i, AnimationUtility.TangentMode.Linear);
            }

            return inverse;
        }
    }
}