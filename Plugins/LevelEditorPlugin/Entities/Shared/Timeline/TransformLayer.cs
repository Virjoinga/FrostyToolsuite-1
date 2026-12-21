using LevelEditorPlugin.Library;
using LevelEditorPlugin.Editors;
using System.Collections.Generic;
using System.Numerics;
using Frosty.Core.Extensions;

namespace LevelEditorPlugin.Entities
{
	[EntityBinding(DataType = "TransformLayerData")]
	public class TransformLayer : TimelineTrack
	{
		public new dynamic Data => data;
		public override string DisplayName => "TransformLayer";
		public override string Icon => "Images/Tracks/LayerTrack.png";
		public Matrix4x4 CurrentValue => currentValue;

		protected Matrix4x4 currentValue;

		public TransformLayer(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
			AddTrack(Data.Weight);
		}
	}
}

