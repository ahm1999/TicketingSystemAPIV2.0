using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace APPLICATION.Abstractions
{
    public interface ICommand { }
    public interface ICommand<TResult>:ICommand
    {
    }


    public interface ICommandHandler<TCommand, TResult> where TCommand : ICommand<TResult> {

        Task<TResult> Handle(TCommand command, CancellationToken token);
    
    }
}
