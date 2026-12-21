using LevelEditorPlugin.Library;

namespace LevelEditorPlugin.Entities.GW2
{
	[EntityBinding(DataType = "DynamicModelHealthComponentData")]
	public class DynamicModelHealthComponent : GameHealthComponent
	{
		public new dynamic Data => data;
		public override string DisplayName => "DynamicModelHealthComponent";

		public DynamicModelHealthComponent(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

