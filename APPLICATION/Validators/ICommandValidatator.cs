

using APPLICATION.Abstractions;

namespace APPLICATION.Validators
{
    public interface ICommandValidatator<TCommand> where TCommand :ICommand
    {
        ValidationResponse Validate(TCommand command);
    }


    public class ValidationResponse {

        public bool Success { get; }

        public List<String>? Errors { get;  }

        public ValidationResponse(bool success, List<string>? errors = null)
        {
            Success = success;
            Errors = errors ?? new List<string>();
        }

    }

}
