using LevelEditorPlugin.Library;

namespace LevelEditorPlugin.Entities.GW2
{
	[EntityBinding(DataType = "GroupComponentData")]
	public class GroupComponent : GameComponent
	{
		public new dynamic Data => data;
		public override string DisplayName => "GroupComponent";

		public GroupComponent(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

