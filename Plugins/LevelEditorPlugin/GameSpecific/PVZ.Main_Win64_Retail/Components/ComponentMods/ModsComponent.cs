using LevelEditorPlugin.Library;

namespace LevelEditorPlugin.Entities.GW1
{
	[EntityBinding(DataType = "ModsComponentData")]
	public class ModsComponent : GameComponent
	{
		public new dynamic Data => data;
		public override string DisplayName => "ModsComponent";

		public ModsComponent(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

