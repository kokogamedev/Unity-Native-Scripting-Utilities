using UnityEngine;

namespace PsigenVision.Utilities.Interpolation
{
	public static class Interpolate
	{
		/// <summary>
		/// Use for frame-independent smoothing based on exponential decay. Higher decay values make the result approach the target more quickly, while lower values produce slower smoothing. 
		/// Computes an exponentially decayed interpolation from a starting value toward a target value over the specified time interval. 
		/// </summary>
		/// <remarks>
		/// This is the preferred method for creating smooth transitions in a truly frame-independent manner over lerp smoothing. 
		/// See Freya Holmer's presentation on lerping for more information (https://youtu.be/LSNQuFEDOyQ).
		/// </remarks>
		/// <param name="a">The starting value.</param>
		/// <param name="b">The target value approached by the decay.</param>
		/// <param name="decay">The decay rate controlling how quickly the value approaches the target. Useful values range from 1 to 25, from slow to fast</param>
		/// <param name="deltaTime">The elapsed time over which to apply the decay.</param>
		/// <returns>The interpolated value after applying exponential decay.</returns>
		public static float Decay(float a, float b, float decay, float deltaTime) =>
			b + (a - b) * Mathf.Exp(-decay * deltaTime);

		/// <summary>
		/// Performs frame-independent exponential smoothing from a starting value toward a target value, using a desired completion duration instead of a direct decay rate.
		/// Calculates the decay rate needed for the value to reach the specified remaining error threshold after the given duration, then applies that decay over the current time step.
		/// </summary>
		/// <remarks>
		/// This is the preferred method for creating smooth transitions in a truly frame-independent manner over lerp smoothing. 
		/// See Freya Holmer's presentation on lerping for more information (https://youtu.be/LSNQuFEDOyQ).
		/// </remarks>
		/// <param name="a">The starting value.</param>
		/// <param name="b">The target value approached by the decay.</param>
		/// <param name="duration">The time over which the value should reach the specified completion threshold. If less than or equal to zero, the target value is returned.</param>
		/// <param name="deltaTime">The elapsed time over which to apply the decay.</param>
		/// <param name="epsilon">The normalized remaining distance expected after the duration has elapsed. Smaller values make the result approach the target more closely within the duration.</param>
		/// <returns>The interpolated value after applying duration-based exponential decay.</returns>
		public static float DecayOverDuration(float a, float b, float duration, float deltaTime,
			float epsilon = 0.01f)
		{
			/*
			 * Frame-independent exponential decay is
			 *
			 * a = Lerp(a, b, 1 - Mathf.Exp(-decay * deltaTime))
			 *
			 * where
			 *
			 * a = current value
			 * b = target value
			 * decay = decay constant (rate of convergence)
			 * deltaTime = frame delta time (Time.deltaTime)
			 *
			 * After elapsed time T the remaining normalized distance is
			 *
			 * epsilon = Mathf.Exp(-decay * T)
			 *
			 * To reached a certain percentage of completion (e.g. epsilon = 0.01f for 99% completion) over a specified duration, we solve for decay:
			 *
			 * decay = - ln(epsilon)/T
			 */

			if (duration <= 0f) return b;
			
			//Calculate the decay constant reflecting the normalized completion error epsilon
			float decay = -Mathf.Log(epsilon)/duration;
			return Mathf.Lerp(a, b, 1 - Mathf.Exp(-decay * deltaTime));
		}
		
		/// <summary>
		/// Use for frame-independent smoothing based on exponential decay. Higher decay values make the result approach the target more quickly, while lower values produce slower smoothing. 
		/// Applies frame-rate independent exponential decay interpolation from one vector toward another over the specified time interval.
		/// </summary>
		/// <remarks>
		/// Higher decay values make the result approach the target more quickly, while lower values produce slower smoothing. 
		/// See Freya Holmer's presentation on lerping for more information (https://youtu.be/LSNQuFEDOyQ).
		/// </remarks>
		/// <param name="a">The initial vector value.</param>
		/// <param name="b">The target vector value to approach.</param>
		/// <param name="decay">The decay rate that determines how quickly the value moves toward the target.</param>
		/// <param name="deltaTime">The elapsed time used to advance the decay calculation.</param>
		/// <returns>The resulting vector after applying exponential decay interpolation.</returns>
		public static Vector3 Decay(Vector3 a, Vector3 b, float decay, float deltaTime) =>
			b + (a - b) * Mathf.Exp(-decay * deltaTime);
		
				/// <summary>
		/// Performs frame-independent exponential smoothing from a starting value toward a target value, using a desired completion duration instead of a direct decay rate.
		/// Calculates the decay rate needed for the value to reach the specified remaining error threshold after the given duration, then applies that decay over the current time step.
		/// </summary>
		/// <remarks>
		/// This is the preferred method for creating smooth transitions in a truly frame-independent manner over lerp smoothing. 
		/// See Freya Holmer's presentation on lerping for more information (https://youtu.be/LSNQuFEDOyQ).
		/// </remarks>
		/// <param name="a">The starting value.</param>
		/// <param name="b">The target value approached by the decay.</param>
		/// <param name="duration">The time over which the value should reach the specified completion threshold. If less than or equal to zero, the target value is returned.</param>
		/// <param name="deltaTime">The elapsed time over which to apply the decay.</param>
		/// <param name="epsilon">The normalized remaining distance expected after the duration has elapsed. Smaller values make the result approach the target more closely within the duration.</param>
		/// <returns>The interpolated value after applying duration-based exponential decay.</returns>
		public static Vector3 DecayOverDuration(Vector3 a, Vector3 b, float duration, float deltaTime,
			float epsilon = 0.01f)
		{
			/*
			 * Frame-independent exponential decay is
			 *
			 * a = Lerp(a, b, 1 - Mathf.Exp(-decay * deltaTime))
			 *
			 * where
			 *
			 * a = current value
			 * b = target value
			 * decay = decay constant (rate of convergence)
			 * deltaTime = frame delta time (Time.deltaTime)
			 *
			 * After elapsed time T the remaining normalized distance is
			 *
			 * epsilon = Mathf.Exp(-decay * T)
			 *
			 * To reached a certain percentage of completion (e.g. epsilon = 0.01f for 99% completion) over a specified duration, we solve for decay:
			 *
			 * decay = - ln(epsilon)/T
			 */

			if (duration <= 0f) return b;
			
			//Calculate the decay constant reflecting the normalized completion error epsilon
			float decay = -Mathf.Log(epsilon)/duration;
			return Vector3.Lerp(a, b, 1 - Mathf.Exp(-decay * deltaTime));
		} 
				
		public static bool IsComplete(float current, float target, float epsilon = 0.01f)
		{
			return Mathf.Approximately(current, target*(1 - epsilon));
		}
	}
}

