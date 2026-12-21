using LevelEditorPlugin.Library;

namespace LevelEditorPlugin.Entities.GW1
{
	[EntityBinding(DataType = "ModsInputRestrictionComponentData")]
	public class ModsInputRestrictionComponent : ModsComponent
	{
		public new dynamic Data => data;
		public override string DisplayName => "ModsInputRestrictionComponent";

		public ModsInputRestrictionComponent(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

