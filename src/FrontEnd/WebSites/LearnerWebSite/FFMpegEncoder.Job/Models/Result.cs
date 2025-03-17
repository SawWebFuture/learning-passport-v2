// <copyright file="Result.cs" company="Microsoft Corporation">
// Copyright (c) Microsoft Corporation. All rights reserved.
// </copyright>

using System.Diagnostics.CodeAnalysis;

namespace FFMpegEncoder.Job.Models
{
    /// <summary>
    /// Result class. Used to wrap methods results.
    /// </summary>
    /// <typeparam name="TResult"> TResult value</typeparam>
    /// <typeparam name="TException"> TException value</typeparam>
    public class Result<TResult, TException>
        where TException : Exception
    {
        /// <summary>
        /// Indicates if the result is successful.
        /// </summary>
        public bool IsSuccess { get; }

        /// <summary>
        /// Value of the result. 
        /// </summary>
        [MemberNotNullWhen(true, nameof(IsSuccess))]
        public TResult? Value { get; }

        /// <summary>
        /// Value of the exception.
        /// </summary>
        [MemberNotNullWhen(false, nameof(IsSuccess))]
        public TException? Exception { get; }

        /// <summary>
        /// Error message if the result is not successful.
        /// </summary>
        public string Error => IsSuccess ? string.Empty : Exception?.Message ?? string.Empty;

        /// <summary>
        /// Result constuctor.
        /// </summary>
        /// <param name="isSuccess"> bool that indicates if the result is success. </param>
        /// <param name="value"> TResult value of the reuslt. </param>
        /// <param name="exception"> exception. </param>
        protected Result(bool isSuccess, TResult? value, TException? exception)
        {
            IsSuccess = isSuccess;
            Value = value;
            Exception = exception;
        }

        /// <summary>
        /// Creates a successful result.
        /// </summary>
        /// <param name="value"> TResult value of the result. </param>
        /// <returns> Result<TResult> </returns>
        public static Result<TResult, TException> Success(TResult value)
        {
            return new Result<TResult, TException>(true, value, null);
        }

        /// <summary>
        /// Creates a successful result.
        /// </summary>
        /// <param name="value"> None value of the result. </param>
        /// <returns> Result<TResult> </returns>
        public static Result<None, TException> Success()
        {
            return new Result<None, TException>(true, None.Value, null);
        }

        /// <summary>
        /// Creates a failure result.
        /// </summary>
        /// <param name="ex"> exception. </param>
        /// <returns> Result<TResult> </returns>
        public static Result<TResult, TException> Failure(TException ex)
        {
            return new Result<TResult, TException>(false, default, ex);
        }
    }

    /// <summary>
    /// Result class. Used to wrap methods results.
    /// </summary>
    /// <typeparam name="TResult"> TResult value</typeparam>
    public class Result<TResult> : Result<TResult, Exception>
    {
        /// <summary>
        /// Result constructor.
        /// </summary>
        /// <param name="isSuccess"> bool that indicates if the result is success. </param>
        /// <param name="value"> TResult value of the reuslt. </param>
        /// <param name="exception"> exception. </param>
        protected Result(bool isSuccess, TResult? value, Exception? error)
            : base(isSuccess, value, error)
        {
        }

        /// <summary>
        /// Creates a successful result.
        /// </summary>
        /// <param name="value"> TResult value of the result. </param>
        /// <returns> Result<TResult> </returns>
        public static new Result<TResult> Success(TResult value)
        {
            return new Result<TResult>(true, value, null);
        }

        /// <summary>
        /// Creates a failure result.
        /// </summary>
        /// <param name="ex"> exception. </param>
        /// <returns> Result<TResult> </returns>
        public static new Result<TResult> Failure(Exception ex)
        {
            return new Result<TResult>(false, default, ex);
        }
    }

    /// <summary>
    /// Result class. Used to wrap methods results.
    /// </summary>
    public class Result : Result<None, Exception>
    {
        /// <summary>
        /// Result constructor.
        /// </summary>
        /// <param name="isSuccess"> bool that indicates if the result is success. </param>
        /// <param name="value"> TResult value of the reuslt. </param>
        /// <param name="exception"> exception. </param>
        protected Result(bool isSuccess, None value, Exception? error)
            : base(isSuccess, value, error)
        {
        }

        /// <summary>
        /// Creates a successful result.
        /// </summary>
        /// <returns> Result </returns>
        public static Result Success()
        {
            return new Result(true, None.Value, null);
        }

        /// <summary>
        /// Creates a failure result.
        /// </summary>
        /// <param name="ex"> exception. </param>
        /// <returns> Result<TResult> </returns>
        public static new Result Failure(Exception ex)
        {
            return new Result(false, None.Value, ex);
        }
    }

    /// <summary>
    /// Struct used to represent a None value.
    /// </summary>
    public struct None
    {
        /// <summary>
        /// None value.
        /// </summary>
        public static readonly None Value = new ();
    }
}
