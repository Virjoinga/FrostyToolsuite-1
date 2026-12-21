using LevelEditorPlugin.Library;

namespace LevelEditorPlugin.Entities.GW1
{
	[EntityBinding(DataType = "RotorComponentData")]
	public class RotorComponent : GameComponent
	{
		public new dynamic Data => data;
		public override string DisplayName => "RotorComponent";

		public RotorComponent(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

