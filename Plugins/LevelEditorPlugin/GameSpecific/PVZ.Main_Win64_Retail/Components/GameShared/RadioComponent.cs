using LevelEditorPlugin.Library;

namespace LevelEditorPlugin.Entities.GW1
{
	[EntityBinding(DataType = "RadioComponentData")]
	public class RadioComponent : GameComponent
	{
		public new dynamic Data => data;
		public override string DisplayName => "RadioComponent";

		public RadioComponent(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

