using System;

namespace Bank_Lib.Commands
{
    public abstract class CommandDecorator : ICommand
    {
        protected readonly ICommand _decoratedCommand;

        protected CommandDecorator(ICommand decoratedCommand)
        {
            _decoratedCommand = decoratedCommand ?? throw new ArgumentNullException(nameof(decoratedCommand));
        }

        public virtual string Description => _decoratedCommand.Description;

        public virtual void Execute()
        {
            _decoratedCommand.Execute();
        }

        public virtual void Undo()
        {
            _decoratedCommand.Undo();
        }
    }
}