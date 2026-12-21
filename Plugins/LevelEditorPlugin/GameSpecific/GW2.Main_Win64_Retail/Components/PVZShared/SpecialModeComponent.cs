using LevelEditorPlugin.Library;

namespace LevelEditorPlugin.Entities.GW2
{
	[EntityBinding(DataType = "SpecialModeComponentData")]
	public class SpecialModeComponent : GameComponent
	{
		public new dynamic Data => data;
		public override string DisplayName => "SpecialModeComponent";

		public SpecialModeComponent(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

