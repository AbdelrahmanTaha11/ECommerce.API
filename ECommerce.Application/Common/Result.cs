using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ECommerce.Application.Common
{
    public class Result
    {
        public bool IsSuccess { get; }

        public IReadOnlyList<Error> Errors { get; set; }

        public Result(bool isSuccess, IReadOnlyList<Error> errors)
        {
            IsSuccess = isSuccess;
            Errors = errors;
        }

        public static Result Ok() => new(true, Array.Empty<Error>());

        public static Result Fail(Error error) => new(false, new[] { error });

        public static Result Fail(IReadOnlyList<Error> errors) => new(false, errors);

        // تحويل ضمني من Result إلى bool
        public static implicit operator bool(Result result) => result.IsSuccess;

    }

    public class Result<TValue> : Result
    {
        private readonly TValue _value;

        public TValue data => IsSuccess ? _value : throw new InvalidOperationException("Falid To Get Data !");

        private Result(TValue value) : base(true, Array.Empty<Error>())
        {
            _value = value!;

        }

        private Result(Error error) : base(false, new[] { error })
        {
            _value = default!;

        }

        private Result(IReadOnlyList<Error> errors) : base(false, errors)
        {

            _value = default!;

        }

        public static Result<TValue> Ok(TValue value) => new Result<TValue>(value);

        public static Result<TValue> Fail(Error error) => new Result<TValue>(error);

        public static Result<TValue> Fail(IReadOnlyList<Error> errors) => new Result<TValue>(errors);

       
        public static implicit operator Result<TValue>(TValue value) => Ok(value);

      
        public static implicit operator Result<TValue>(Error error) => Fail(error);

       
        public static implicit operator Result<TValue>(List<Error> errors) => Fail(errors);

    }

}