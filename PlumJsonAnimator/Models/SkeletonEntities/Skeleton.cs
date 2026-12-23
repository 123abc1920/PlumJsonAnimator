using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using Avalonia.Media;
using Newtonsoft.Json;
using PlumJsonAnimator.Common.Constants;
using PlumJsonAnimator.Common.Interfaces;
using PlumJsonAnimator.Common.States;
using PlumJsonAnimator.Services;

namespace PlumJsonAnimator.Models.SkeletonEntities
{
    /// <summary>
    /// Provides methods for work with skeleton
    /// </summary>
    public class Skeleton : INotifyable
    {
        public ObservableCollection<Bone> Bones { get; set; } = new ObservableCollection<Bone>();
        public ObservableCollection<Bone> RootBones { get; set; } =
            new ObservableCollection<Bone>();

        private int _last_bone_id = 0;

        public Skeleton(ProgramState programState)
        {
            var root = new Bone(programState);
            Bones.Add(root);
            RootBones.Add(root);

            _last_bone_id++;
        }

        /// <summary>
        /// Adds new bone into skeleton. Binds it with existing parent bone
        /// </summary>
        /// <param name="parentId">Parent bone id</param>
        public Bone AddBoneToParent(ProgramState programState, Bone parent)
        {
            Bone newBone = new Bone(programState, parent);
            Bones.Add(newBone);
            parent.AddChildren(newBone);

            return newBone;
        }

        /// <summary>
        /// Adds new bone into skeleton
        /// </summary>
        /// <param name="b">New bone</param>
        public void AddBone(Bone b)
        {
            Bones.Add(b);
            b._id = _last_bone_id;
            _last_bone_id++;
        }

        public Bone? GetBoneById(int id)
        {
            foreach (Bone b in Bones)
            {
                if (b._id == id)
                {
                    return b;
                }
            }
            return null;
        }

        public Bone? GetBoneByName(string? name)
        {
            foreach (Bone b in Bones)
            {
                if (b.Name == name)
                {
                    return b;
                }
            }
            return null;
        }

        public void DrawSkeleton(DrawingContext context)
        {
            RootBones[0].DrawBone(context);
        }

        public void RecalculateBones()
        {
            RootBones[0].UpdateTransform();
        }

        public List<BoneData> GenerateJSONData()
        {
            List<BoneData> result = new List<BoneData>();

            foreach (Bone bone in Bones)
            {
                result.Add(bone.GenerateJSONData());
            }

            return result;
        }

        public String GenerateCode()
        {
            return JsonConvert.SerializeObject(GenerateJSONData(), Consts.JsonSettings);
        }
    }

    /// <summary>
    /// Skeleton JSON data
    /// </summary>
    public class SkeletonData
    {
        [JsonProperty("bones")]
        public List<BoneData> Bones { get; set; } = new List<BoneData>();
    }
}
