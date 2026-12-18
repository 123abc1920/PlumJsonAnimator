using System.Collections.Generic;
using PlumJsonAnimator.Common.Interfaces;

namespace PlumJsonAnimator.Common.Histories;

class DoneHistory : IHistory
{
    public IReadOnlyCollection<ICommand> GetAll()
    {
        return _commands;
    }
}
