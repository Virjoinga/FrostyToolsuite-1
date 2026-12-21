using LevelEditorPlugin.Library;

namespace LevelEditorPlugin.Entities.GW1
{
	[EntityBinding(DataType = "TeamComponentData")]
	public class TeamComponent : GameComponent
	{
		public new dynamic Data => data;
		public override string DisplayName => "TeamComponent";

		public TeamComponent(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

