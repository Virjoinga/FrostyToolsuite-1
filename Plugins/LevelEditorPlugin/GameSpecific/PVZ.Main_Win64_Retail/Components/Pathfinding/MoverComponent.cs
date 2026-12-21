using LevelEditorPlugin.Library;

namespace LevelEditorPlugin.Entities.GW1
{
	[EntityBinding(DataType = "MoverComponentData")]
	public class MoverComponent : GameComponent
	{
		public new dynamic Data => data;
		public override string DisplayName => "MoverComponent";

		public MoverComponent(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

