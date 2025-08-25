using FluentValidation;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UserControl.Application.Shared;

namespace UserControl.Application.Behaviors
{
    public class ValidationBehavior<TRequest, TResponse> : IPipelineBehavior<TRequest, TResponse>
         where TRequest : IRequest<TResponse>
    {
        private readonly IEnumerable<IValidator<TRequest>> _validators;

        public ValidationBehavior(IEnumerable<IValidator<TRequest>> validators)
        {
            _validators = validators;
        }

        public async Task<TResponse> Handle(TRequest request, RequestHandlerDelegate<TResponse> next, CancellationToken cancellationToken)
        {
            if (_validators.Any())
            {
                var context = new ValidationContext<TRequest>(request);

                var validationResults = await Task.WhenAll(
                    _validators.Select(v => v.ValidateAsync(context, cancellationToken))
                );

                var failures = validationResults.SelectMany(r => r.Errors)
                                                .Where(f => f != null)
                                                .ToList();

                if (failures.Count != 0)
                {
                    var errorMessages = string.Join(" | ", failures.Select(f => f.ErrorMessage));

                    var responseGenericType = typeof(TResponse); 
                    var resultDataType = responseGenericType.GetGenericArguments().First(); 

                    var resultType = typeof(ResultResponse<>).MakeGenericType(resultDataType);
                    
                    var failureMethod = resultType.GetMethod("Failure", new[] { typeof(ErrorCodes), typeof(string) });
                    if (failureMethod == null)
                        throw new InvalidOperationException($"Result type {resultType.Name} does not have the expected Failure method.");

                    var failureResult = failureMethod.Invoke(null, new object[] { ErrorCodes.ValidationError, errorMessages });
                    return (TResponse)failureResult!;


                }
            }

            return await next();
        }
    }
}
