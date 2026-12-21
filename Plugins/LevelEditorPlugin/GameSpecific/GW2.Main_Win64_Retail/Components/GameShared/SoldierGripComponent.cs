using LevelEditorPlugin.Library;

namespace LevelEditorPlugin.Entities.GW2
{
	[EntityBinding(DataType = "SoldierGripComponentData")]
	public class SoldierGripComponent : GameComponent
	{
		public new dynamic Data => data;
		public override string DisplayName => "SoldierGripComponent";

		public SoldierGripComponent(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

