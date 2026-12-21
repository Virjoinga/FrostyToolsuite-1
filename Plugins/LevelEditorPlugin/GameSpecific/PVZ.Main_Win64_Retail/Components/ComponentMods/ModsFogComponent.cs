using LevelEditorPlugin.Library;

namespace LevelEditorPlugin.Entities.GW1
{
	[EntityBinding(DataType = "ModsFogComponentData")]
	public class ModsFogComponent : ModsComponent
	{
		public new dynamic Data => data;
		public override string DisplayName => "ModsFogComponent";

		public ModsFogComponent(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

