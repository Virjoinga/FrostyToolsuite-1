using LevelEditorPlugin.Library;

namespace LevelEditorPlugin.Entities.GW2
{
	[EntityBinding(DataType = "StaticModelHealthComponentData")]
	public class StaticModelHealthComponent : GameHealthComponent
	{
		public new dynamic Data => data;
		public override string DisplayName => "StaticModelHealthComponent";

		public StaticModelHealthComponent(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

