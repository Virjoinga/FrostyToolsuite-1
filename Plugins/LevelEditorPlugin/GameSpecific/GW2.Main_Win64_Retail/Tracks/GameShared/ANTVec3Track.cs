using LevelEditorPlugin.Library;

namespace LevelEditorPlugin.Entities.GW2
{
	[EntityBinding(DataType = "ANTVec3TrackData")]
	public class ANTVec3Track : Vec3Track
	{
		public new dynamic Data => data;
		public override string DisplayName => "ANTVec3Track";

		public ANTVec3Track(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

