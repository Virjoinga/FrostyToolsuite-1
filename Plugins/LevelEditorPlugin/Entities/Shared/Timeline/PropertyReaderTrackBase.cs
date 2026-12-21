using LevelEditorPlugin.Library;

namespace LevelEditorPlugin.Entities
{
	[ExcludeGames(GW1 = true, GW2 = true)]
	[EntityBinding(DataType = "PropertyReaderTrackBaseData")]
	public class PropertyReaderTrackBase : SchematicPinTrack
	{
		public new dynamic Data => data;
		public override string DisplayName => "PropertyReaderTrackBase";

		public PropertyReaderTrackBase(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}
