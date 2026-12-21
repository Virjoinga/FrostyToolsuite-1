using LevelEditorPlugin.Library;

namespace LevelEditorPlugin.Entities
{
	[EntityBinding(DataType = "Vec3TrackData")]
	public class Vec3Track : PropertyTrackBase
	{
		public new dynamic Data => data;
		public override string DisplayName => "Vec3Track";
        public override string Icon => "Images/Tracks/Vec3Track.png";

        public Vec3Track(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
			AddTrack(Data.X);
			AddTrack(Data.Y);
			AddTrack(Data.Z);
		}
	}
}

