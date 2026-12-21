using LevelEditorPlugin.Library;

namespace LevelEditorPlugin.Entities.GW1
{
	[EntityBinding(DataType = "PVZShieldComponentData")]
	public class PVZShieldComponent : GameComponent
	{
		public new dynamic Data => data;
		public override string DisplayName => "PVZShieldComponent";

		public PVZShieldComponent(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

