// <copyright file="ResultHelper.cs" company="Microsoft Corporation">
// Copyright (c) Microsoft Corporation. All rights reserved.
// </copyright>

using FFMpegEncoder.Job.Models;

namespace FFMpegEncoder.Job.Helpers
{
    /// <summary>
    /// ResultHelper class. Used to help with result handling.
    /// </summary>
    public class ResultHelper
    {
        /// <summary>
        /// Executes an action and returns a result.
        /// </summary>
        /// <typeparam name="T"> TResult value. </typeparam>
        /// <param name="action"> action to be executed. </param>
        /// <param name="handleError"> error action to be executed when error. </param>
        /// <returns> Result<TResult> </returns>
        public static Result<T> Execute<T>(Func<T> action, Action<Exception>? handleError = null)
        {
            try
            {
                var result = action();
                return Result<T>.Success(result);
            }
            catch (Exception ex)
            {
                handleError?.Invoke(ex);
                return Result<T>.Failure(ex);
            }
        }

        /// <summary>
        /// Executes an action and returns a result.
        /// </summary>
        /// <typeparam name="T"> TResult value. </typeparam>
        /// <param name="action"> action to be executed. </param>
        /// <param name="handleError"> error action to be executed when error. </param>
        /// <returns> Result<TResult> </returns>
        public static async Task<Result<T>> ExecuteAsync<T>(Func<Task<T>> action, Func<Exception, Task>? handleError = null)
        {
            try
            {
                var result = await action();
                return Result<T>.Success(result);
            }
            catch (Exception ex)
            {
                if (handleError != null)
                {
                    await handleError(ex);
                }

                return Result<T>.Failure(ex);
            }
        }
    }
}
