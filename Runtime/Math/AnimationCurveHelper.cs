using UnityEngine;

namespace PsigenVision.Utilities.Math
{
    public static class AnimationCurveHelper
    {


        /// <summary>
        /// Checks whether an AnimationCurve is approximately linear from (0,0) to (1,1).
        /// Useful for detecting when a curve does not meaningfully alter interpolation,
        /// so you can bypass it for performance.
        /// </summary>
        /// <param name="curve">The curve to test.</param>
        /// <param name="tolerance">
        /// Maximum allowed deviation from linear at any sample point.
        /// A smaller value is stricter (e.g. 0.001f), a larger value is looser (e.g. 0.05f).
        /// </param>
        /// <returns>True if the curve is essentially linear, false otherwise.</returns>
        public static bool IsCurveApproximatelyLinear(AnimationCurve curve, float tolerance = 0.01f)
        {
            if (curve == null || curve.length == 0)
                return true; // Treat null/empty as linear fallback

            int resolution = 32; // Number of points to check between 0..1
            for (int i = 0; i < resolution; i++)
            {
                float t = i / (float)(resolution - 1);
                float expected = t; // Perfect linear
                float actual = curve.Evaluate(t);

                if (Mathf.Abs(expected - actual) > tolerance)
                    return false;
            }

            return true;
        }
        
        /// <summary>
        /// Runtime-safe inverse curve generator.
        /// Does not use AnimationUtility (Editor-only).
        /// </summary>
        public static AnimationCurve InvertCurve(AnimationCurve curve, int resolution = 256)
        {
            if (curve == null || curve.length == 0)
                return new AnimationCurve(new Keyframe(0, 0), new Keyframe(1, 1));

            resolution = Mathf.Max(2, resolution);
            Keyframe[] keys = new Keyframe[resolution];

            for (int i = 0; i < resolution; i++)
            {
                float t = i / (float)(resolution - 1);
                float y = Mathf.Clamp01(curve.Evaluate(t));
                keys[i] = new Keyframe(y, t);
            }

            // Unity will auto-generate tangents at runtime.
            return new AnimationCurve(keys);
        }
    }
}