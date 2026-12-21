using LevelEditorPlugin.Library;

namespace LevelEditorPlugin.Entities.GW2
{
	[EntityBinding(DataType = "ForceComponentData")]
	public class ForceComponent : Component
	{
		public new dynamic Data => data;
		public override string DisplayName => "ForceComponent";

		public ForceComponent(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

