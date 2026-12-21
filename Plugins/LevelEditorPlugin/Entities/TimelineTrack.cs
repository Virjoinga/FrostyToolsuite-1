using LevelEditorPlugin.Library;
using LevelEditorPlugin.Editors;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using FrostySdk.Ebx;

namespace LevelEditorPlugin.Entities
{
    [EntityBinding(DataType = "TimelineTrackData")]
    public class TimelineTrack : Entity, ITimelineTrackEntity, IContainerOfEntities
    {
        public dynamic Data => data;
        public virtual string Icon => "";
        public TimelineEntity Timeline => owningTimeline;
        public IEnumerable<TimelineTrack> Tracks => tracks;
        public virtual IEnumerable<ConnectionDesc> Events => new List<ConnectionDesc>();
        public virtual IEnumerable<ConnectionDesc> Properties => new List<ConnectionDesc>();

        protected List<TimelineTrack> tracks = new List<TimelineTrack>();
        protected TimelineEntity owningTimeline;

        public TimelineTrack(dynamic inData, Entity inParent)
            : base((object)inData, inParent)
        {
            owningTimeline = FindAncestor<TimelineEntity>();
        }

        public void AddEntity(Entity inEntity)
        {
        }

        public void RemoveEntity(Entity inEntity)
        {
        }

        public override void Destroy()
        {
                base.Destroy();
        }

        public virtual void Initialize(ReferenceObject inLayer)
        {
        }

        public Entity FindEntity(Guid instanceGuid)
        {
            foreach (TimelineTrack track in tracks)
            {
                if (track.InstanceGuid == instanceGuid)
                    return track;
                
                Entity entity = track.FindEntity(instanceGuid);
                if (entity != null)
                    return entity;
            }

            return null;
        }

        public virtual void InitializeForSchematics(TimelineEntity owningTimeline)
        {
        }

        public virtual void Update(float elapsedTime)
        {
        }

        protected void AddTrack(FrostySdk.Ebx.PointerRef pr)
        {
            TimelineTrack trackEntity = CreateEntityFromRef(pr);
            if (trackEntity == null)
                return;
            tracks.Add(trackEntity);
        }

        protected void AddTrack<T>(FrostySdk.Ebx.PointerRef pr, out T outTrack) where T : TimelineTrack
        {
            TimelineTrack trackEntity = CreateEntityFromRef(pr);
            if (trackEntity == null)
            {
                outTrack = default(T);
                return;
            }

            tracks.Add(trackEntity);
            outTrack = trackEntity as T;
        }

        protected TimelineTrack CreateEntityFromRef(FrostySdk.Ebx.PointerRef pr)
        {
            dynamic objectData = LevelEditorPlugin.Editors.Utils.GetObjectAs(pr, "TimelineTrackData");
            return CreateEntity(objectData) as TimelineTrack;
        }
    }
}
