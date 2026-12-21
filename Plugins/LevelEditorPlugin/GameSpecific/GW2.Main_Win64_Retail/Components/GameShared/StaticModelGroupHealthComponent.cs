using LevelEditorPlugin.Library;

namespace LevelEditorPlugin.Entities.GW2
{
	[EntityBinding(DataType = "StaticModelGroupHealthComponentData")]
	public class StaticModelGroupHealthComponent : GameHealthComponent
	{
		public new dynamic Data => data;
		public override string DisplayName => "StaticModelGroupHealthComponent";

		public StaticModelGroupHealthComponent(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

