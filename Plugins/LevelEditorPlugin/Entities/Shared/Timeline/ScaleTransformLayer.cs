using LevelEditorPlugin.Library;
using System.Numerics;
using Frosty.Core.Extensions;

namespace LevelEditorPlugin.Entities
{
	[EntityBinding(DataType = "ScaleTransformLayerData")]
	public class ScaleTransformLayer : TransformLayer
	{
		public new dynamic Data => data;
		public override string DisplayName => "Scale Layer";

		protected FloatTrack scaleX;
		protected FloatTrack scaleY;
		protected FloatTrack scaleZ;

		public ScaleTransformLayer(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
			AddTrack(Data.ScaleX, out scaleX);
			AddTrack(Data.ScaleY, out scaleY);
			AddTrack(Data.ScaleZ, out scaleZ);
		}

		public override void Update(float elapsedTime)
		{
			foreach (TimelineTrack track in tracks)
			{
				track.Update(elapsedTime);
			}

			currentValue = Matrix4x4.CreateScale((float)scaleX.CurrentValue, (float)scaleY.CurrentValue, (float)scaleZ.CurrentValue);
		}
	}
}

