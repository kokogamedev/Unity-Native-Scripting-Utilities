using UnityEngine;

namespace PsigenVision.Utilities.Math
{
    public static class MathHelper
    {
        /// <summary>
        /// Returns the specified value with its sign adjusted to match the sign of another value.
        /// </summary>
        /// <param name="valueToAlign">The value whose sign should be aligned.</param>
        /// <param name="alignWith">The value whose sign should be used for alignment.</param>
        /// <returns>The aligned value, or the original value when no sign adjustment is needed.</returns>
        public static float AlignSigns(float valueToAlign, float alignWith)
        {
            if (Mathf.Sign(valueToAlign) == 0) return valueToAlign;

            switch (Mathf.Sign(alignWith))
            {
                case -1:
                    return valueToAlign > 0f ? -valueToAlign : valueToAlign;
                case 0:
                    return valueToAlign;
                case 1:
                    return valueToAlign < 0f ? -valueToAlign : valueToAlign;
                default: return valueToAlign;
            }
        }

        /// <summary>
        /// Returns this value with its sign changed, if needed, to match the sign of the specified value.
        /// </summary>
        /// <param name="valueToAlign">The value whose sign should be matched to another value.</param>
        /// <param name="alignWith">The value whose sign determines the resulting sign.</param>
        /// <returns>The value with a matching sign, or the original value when no sign change is required.</returns>
        public static float MatchSign(this float valueToAlign, float alignWith)
        {
            if (Mathf.Sign(valueToAlign) == 0) return valueToAlign;

            switch (Mathf.Sign(alignWith))
            {
                case -1:
                    return valueToAlign > 0f ? -valueToAlign : valueToAlign;
                case 0:
                    return valueToAlign;
                case 1:
                    return valueToAlign < 0f ? -valueToAlign : valueToAlign;
                default: return valueToAlign;
            }
        }
    }
}