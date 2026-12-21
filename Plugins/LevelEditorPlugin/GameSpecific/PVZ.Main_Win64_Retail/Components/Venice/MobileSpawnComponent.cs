using LevelEditorPlugin.Library;

namespace LevelEditorPlugin.Entities.GW1
{
	[EntityBinding(DataType = "MobileSpawnComponentData")]
	public class MobileSpawnComponent : GameComponent
	{
		public new dynamic Data => data;
		public override string DisplayName => "MobileSpawnComponent";

		public MobileSpawnComponent(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

