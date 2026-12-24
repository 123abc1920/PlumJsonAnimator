using PlumJsonAnimator.Models.Resources;
using PlumJsonAnimator.Services;

namespace PlumJsonAnimator.Common.Factories;

public class ResFactory
{
    private readonly ProjectFilesManager _projectFilesManager;

    public ResFactory(ProjectFilesManager projectFilesManager)
    {
        _projectFilesManager = projectFilesManager;
    }

    public Res? CreateRes(ResTypes resType, ResDTO? resDTO = null)
    {
        switch (resType)
        {
            case ResTypes.IMAGE:
                if (resDTO is not null)
                {
                    return new ImageRes(_projectFilesManager, resDTO);
                }
                else
                {
                    return new ImageRes(_projectFilesManager);
                }
        }

        return null;
    }
}
