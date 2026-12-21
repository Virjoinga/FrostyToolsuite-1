using LevelEditorPlugin.Library;

namespace LevelEditorPlugin.Entities.GW1
{
	[EntityBinding(DataType = "BurningComponentData")]
	public class BurningComponent : Component
	{
		public new dynamic Data => data;
		public override string DisplayName => "BurningComponent";

		public BurningComponent(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

