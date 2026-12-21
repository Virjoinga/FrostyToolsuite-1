using LevelEditorPlugin.Library;
using FrostySdk;
using LevelEditorPlugin.Editors;
using System.Collections.Generic;
using FrostySdk.Ebx;
using System.Numerics;
using Frosty.Core.Extensions;

namespace LevelEditorPlugin.Entities
{
	[EntityBinding(DataType = "LayeredTransformTrackData")]
	public class LayeredTransformTrack : PropertyTrackBase
	{
		public new dynamic Data => data;
		public override string DisplayName => "LayeredTransformTrack";
		public override string Icon => "Images/Tracks/TransformTrack.png";
		public override object CurrentValue => currentValue;

		protected Matrix4x4 currentValue;

		protected Property<dynamic> sourceProperty;
		protected Property<dynamic> targetProperty;

		public LayeredTransformTrack(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
			foreach (PointerRef objPointer in Data.LayerTracks)
			{
				dynamic objectData = LevelEditorPlugin.Editors.Utils.GetObjectAs(objPointer, "TransformLayerData");
				Entity track = CreateEntity(objectData);

				if (track != null)
				{
					tracks.Add(track as TimelineTrack);
				}
			}

			if (Data.ExposePins)
			{
				if (Data.SourcePinId != 0)
				{
					sourceProperty = new Property<dynamic>(owningTimeline, Data.SourcePinId, EbxHelper.Create("LinearTransform")).WithEbxType("LinearTransform");
				}
				if (Data.TargetPinId != 0)
				{
					targetProperty = new Property<dynamic>(owningTimeline, Data.TargetPinId, EbxHelper.Create("LinearTransform")).WithEbxType("LinearTransform");
				}
			}
		}

        public override void Update(float elapsedTime)
        {
			currentValue = Matrix4x4.Identity;
            foreach (TimelineTrack track in tracks)
            {
				track.Update(elapsedTime);
				currentValue = currentValue * (track as TransformLayer).CurrentValue;
            }

			if (sourceProperty != null)
			{
				sourceProperty.Value = MakeLinearTransform(currentValue);
			}
		}
	}
}

