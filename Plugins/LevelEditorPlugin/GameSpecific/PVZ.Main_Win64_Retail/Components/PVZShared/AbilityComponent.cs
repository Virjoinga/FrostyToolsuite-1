using LevelEditorPlugin.Library;

namespace LevelEditorPlugin.Entities.GW1
{
	[EntityBinding(DataType = "AbilityComponentData")]
	public class AbilityComponent : GameComponent
	{
		public new dynamic Data => data;
		public override string DisplayName => "AbilityComponent";

		public AbilityComponent(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

