using LevelEditorPlugin.Library;

namespace LevelEditorPlugin.Entities.GW1
{
	[EntityBinding(DataType = "ControllableHealthComponentData")]
	public class ControllableHealthComponent : GameHealthComponent
	{
		public new dynamic Data => data;
		public override string DisplayName => "ControllableHealthComponent";

		public ControllableHealthComponent(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

