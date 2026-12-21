using LevelEditorPlugin.Library;

namespace LevelEditorPlugin.Entities
{
	[EntityBinding(DataType = "Vec2TrackData")]
	public class Vec2Track : PropertyTrackBase
	{
		public new dynamic Data => data;
		public override string DisplayName => "Vec2Track";
		public override string Icon => "Images/Tracks/Vec2Track.png";

		public Vec2Track(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
			AddTrack(Data.X);
			AddTrack(Data.Y);
		}
	}
}

