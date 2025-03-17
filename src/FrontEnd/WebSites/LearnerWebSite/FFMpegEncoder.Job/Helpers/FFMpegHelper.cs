// <copyright file="FFMpegHelper.cs" company="Microsoft Corporation">
// Copyright (c) Microsoft Corporation. All rights reserved.
// </copyright>

using FFMpegCore;
using FFMpegCore.Exceptions;
using FFMpegEncoder.Job.Models;
using Instances;

namespace FFMpegEncoder.Job.Helpers
{
    /// <summary>
    /// FFMpegHelper class. Used to interact with FFMpeg.
    /// </summary>
    public class FFMpegHelper
    {
        /// <summary>
        /// Gets the FFMpeg version.
        /// </summary>
        /// <param name="ffOptions"> FFMpeg options</param>
        /// <returns> FFMpeg version </returns>
        public static string GetVersion(FFOptions? ffOptions = null)
        {
            var options = ffOptions ?? GlobalFFOptions.Current;
            var result = Instance.Finish(GlobalFFOptions.GetFFProbeBinaryPath(options), MediaEncodingConstants.FFMpegProbeVersionArgument);
            var success = result.ExitCode == 0;
            if (!success)
            {
                throw new FFMpegException(FFMpegExceptionType.Process, string.Format("Could not get FFMpeg version. Details: {0}", string.Join("\n", result.ErrorData)));
            }

            return string.Join("\n", result.OutputData);
        }
    }
}
