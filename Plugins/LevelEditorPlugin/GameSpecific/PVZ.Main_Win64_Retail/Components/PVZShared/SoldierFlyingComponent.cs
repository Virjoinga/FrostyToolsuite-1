using LevelEditorPlugin.Library;

namespace LevelEditorPlugin.Entities.GW1
{
	[EntityBinding(DataType = "SoldierFlyingComponentData")]
	public class SoldierFlyingComponent : GameComponent
	{
		public new dynamic Data => data;
		public override string DisplayName => "SoldierFlyingComponent";

		public SoldierFlyingComponent(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

