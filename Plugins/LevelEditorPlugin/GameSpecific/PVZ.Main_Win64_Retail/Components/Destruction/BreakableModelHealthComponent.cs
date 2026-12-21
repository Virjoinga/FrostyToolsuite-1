using LevelEditorPlugin.Library;

namespace LevelEditorPlugin.Entities.GW1
{
	[EntityBinding(DataType = "BreakableModelHealthComponentData")]
	public class BreakableModelHealthComponent : GameHealthComponent
	{
		public new dynamic Data => data;
		public override string DisplayName => "BreakableModelHealthComponent";

		public BreakableModelHealthComponent(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

