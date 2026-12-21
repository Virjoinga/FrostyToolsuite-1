using LevelEditorPlugin.Library;

namespace LevelEditorPlugin.Entities.GW1
{
	[EntityBinding(DataType = "InputRestrictionStateComponentData")]
	public class InputRestrictionStateComponent : GameComponent
	{
		public new dynamic Data => data;
		public override string DisplayName => "InputRestrictionStateComponent";

		public InputRestrictionStateComponent(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

