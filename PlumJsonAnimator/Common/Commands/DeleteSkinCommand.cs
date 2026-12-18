using PlumJsonAnimator.Models.SkeletonEntities;
using PlumJsonAnimator.Common.Interfaces;
using PlumJsonAnimator.Models.AppEntities;

namespace PlumJsonAnimator.Common.Commands;

class DeleteSkinCommand : IPlumCommand
{
    private readonly Skin _skin;
    private readonly Project _project;

    public DeleteSkinCommand(Project project, Skin skin)
    {
        _project = project;
        _skin = skin;
    }

    public void Execute()
    {
        _project?.DeleteSkin(_skin);
    }

    public void Undo()
    {
        _project?.RestoreSkin(_skin);
    }
}
