using LevelEditorPlugin.Library;

namespace LevelEditorPlugin.Entities.GW2
{
	[EntityBinding(DataType = "StanceFilterComponentData")]
	public class StanceFilterComponent : GameComponent
	{
		public new dynamic Data => data;
		public override string DisplayName => "StanceFilterComponent";

		public StanceFilterComponent(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

