using LevelEditorPlugin.Library;

namespace LevelEditorPlugin.Entities.GW1
{
	[EntityBinding(DataType = "BangerHealthComponentData")]
	public class BangerHealthComponent : GameHealthComponent
	{
		public new dynamic Data => data;
		public override string DisplayName => "BangerHealthComponent";

		public BangerHealthComponent(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

