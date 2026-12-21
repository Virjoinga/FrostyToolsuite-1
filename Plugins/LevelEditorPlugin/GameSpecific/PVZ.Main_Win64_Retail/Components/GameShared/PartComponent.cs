using LevelEditorPlugin.Library;

namespace LevelEditorPlugin.Entities.GW1
{
	[EntityBinding(DataType = "PartComponentData")]
	public class PartComponent : GameComponent
	{
		public new dynamic Data => data;
		public override string DisplayName => "PartComponent";

		public PartComponent(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

