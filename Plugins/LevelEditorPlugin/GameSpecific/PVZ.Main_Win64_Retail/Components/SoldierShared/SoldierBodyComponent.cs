using LevelEditorPlugin.Library;

namespace LevelEditorPlugin.Entities.GW1
{
	[EntityBinding(DataType = "SoldierBodyComponentData")]
	public class SoldierBodyComponent : GameComponent
	{
		public new dynamic Data => data;
		public override string DisplayName => "SoldierBodyComponent";

		public SoldierBodyComponent(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

