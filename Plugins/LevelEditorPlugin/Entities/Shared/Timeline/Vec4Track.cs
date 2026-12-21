using LevelEditorPlugin.Library;

namespace LevelEditorPlugin.Entities
{
	[EntityBinding(DataType = "Vec4TrackData")]
	public class Vec4Track : PropertyTrackBase
	{
		public new dynamic Data => data;
		public override string DisplayName => "Vec4Track";
		public override string Icon => "Images/Tracks/Vec4Track.png";

		public Vec4Track(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
			AddTrack(Data.X);
			AddTrack(Data.Y);
			AddTrack(Data.Z);
			AddTrack(Data.W);
		}
	}
}

