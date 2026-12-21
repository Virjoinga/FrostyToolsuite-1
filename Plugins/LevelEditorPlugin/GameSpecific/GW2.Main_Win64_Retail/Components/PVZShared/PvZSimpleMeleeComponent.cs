using LevelEditorPlugin.Library;

namespace LevelEditorPlugin.Entities.GW2
{
	[EntityBinding(DataType = "PvZSimpleMeleeComponentData")]
	public class PvZSimpleMeleeComponent : SimpleMeleeComponent
	{
		public new dynamic Data => data;
		public override string DisplayName => "PvZSimpleMeleeComponent";

		public PvZSimpleMeleeComponent(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

