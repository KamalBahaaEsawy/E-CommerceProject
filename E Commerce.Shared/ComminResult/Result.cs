using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;

namespace E_Commerce.Shared.ComminResult
{
    public class Result
    {
        private readonly List<Error> errors=[];
        public bool IsSuccess => errors.Count()==0;
        public bool IsFailure => !IsSuccess;
        public IReadOnlyList<Error> Errors => errors;
        protected Result() { }
        protected Result (Error error)
        {
            errors.Add(error);
        }

        protected Result (List<Error> errors)
        {
            this.errors.AddRange( errors);
        }
        public static Result Ok()
        {
           return new Result();
        }

        public static Result Faild (Error error)
        {
            return new Result(error);
        }

        public static Result Faild(List <Error> errors)
        {
            return new Result (errors);
        }
    }

    public class Result<T> : Result
    {
        private T value;
        public T _Value => (IsSuccess) ? value : throw new InvalidOperationException();

        private Result(T value) : base ()
        {
            this.value = value;
        }

        private Result (Error error)
        {
            value =default!;
        }
        private Result (List<Error> errors)
        {
            value = default!;
        }
        public  static Result <T> Ok (T value)
        {
           return new Result<T>(value);
        }
        public new static Result <T> Faild (Error error)
        {
           return new Result<T>(error);
        }

        public new static Result<T> Faild (List <Error> errors)
        {
            return new Result<T>(errors);
        }

        public static implicit operator Result<T>(T Value) => Ok(Value); 
        public static implicit operator Result<T> (Error error) => Faild(error);
        public static implicit operator Result <T> (List <Error> errors) => Faild(errors);
    } 

}

