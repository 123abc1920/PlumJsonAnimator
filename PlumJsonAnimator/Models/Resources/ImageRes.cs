using PlumJsonAnimator.Common.States;
using PlumJsonAnimator.Services;

namespace PlumJsonAnimator.Models.Resources;

/// <summary>
/// Image resources, which are uploaded by user
/// </summary>
public class ImageRes : Res
{
    public ImageRes(ProjectFilesManager projectManager)
        : base(projectManager) { }

    public ImageRes(ProjectFilesManager projectManager, string path, string name, string ext)
        : base(projectManager)
    {
        Name = name;
        Ext = ext;
        Path = path;
    }

    public ImageRes(ProjectFilesManager projectManager, ResDTO resDTO)
        : base(projectManager)
    {
        Name = resDTO.ImageName!;
        Ext = resDTO.ImageExt!;
        Path = resDTO.ImagePath!;
    }
}
