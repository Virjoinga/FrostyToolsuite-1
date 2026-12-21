using LevelEditorPlugin.Library;

namespace LevelEditorPlugin.Entities.GW2
{
	[EntityBinding(DataType = "RootingComponentData")]
	public class RootingComponent : GameComponent
	{
		public new dynamic Data => data;
		public override string DisplayName => "RootingComponent";

		public RootingComponent(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

