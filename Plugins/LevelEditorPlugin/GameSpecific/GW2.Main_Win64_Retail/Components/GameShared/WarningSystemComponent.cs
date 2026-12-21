using LevelEditorPlugin.Library;

namespace LevelEditorPlugin.Entities.GW2
{
	[EntityBinding(DataType = "WarningSystemComponentData")]
	public class WarningSystemComponent : GameComponent
	{
		public new dynamic Data => data;
		public override string DisplayName => "WarningSystemComponent";

		public WarningSystemComponent(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

