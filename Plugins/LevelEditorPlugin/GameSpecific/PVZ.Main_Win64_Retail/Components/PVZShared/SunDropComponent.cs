using LevelEditorPlugin.Library;

namespace LevelEditorPlugin.Entities.GW1
{
	[EntityBinding(DataType = "SunDropComponentData")]
	public class SunDropComponent : GameComponent
	{
		public new dynamic Data => data;
		public override string DisplayName => "SunDropComponent";

		public SunDropComponent(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

