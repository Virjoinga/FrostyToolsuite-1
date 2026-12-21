using LevelEditorPlugin.Library;

namespace LevelEditorPlugin.Entities.GW1
{
	[EntityBinding(DataType = "ModsKnockBackComponentData")]
	public class ModsKnockBackComponent : ModsComponent
	{
		public new dynamic Data => data;
		public override string DisplayName => "ModsKnockBackComponent";

		public ModsKnockBackComponent(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

