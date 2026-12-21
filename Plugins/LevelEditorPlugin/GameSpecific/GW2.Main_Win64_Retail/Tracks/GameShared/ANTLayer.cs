using LevelEditorPlugin.Library;

namespace LevelEditorPlugin.Entities.GW2
{
	[EntityBinding(DataType = "ANTLayerData")]
	public class ANTLayer : TimelineTrack
	{
		public new dynamic Data => data;
		public override string DisplayName => "ANTLayer";

		public ANTLayer(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

