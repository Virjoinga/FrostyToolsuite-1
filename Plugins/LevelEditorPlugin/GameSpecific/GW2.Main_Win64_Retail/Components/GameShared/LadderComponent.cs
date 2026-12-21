using LevelEditorPlugin.Library;

namespace LevelEditorPlugin.Entities.GW2
{
	[EntityBinding(DataType = "LadderComponentData")]
	public class LadderComponent : GameComponent
	{
		public new dynamic Data => data;
		public override string DisplayName => "LadderComponent";

		public LadderComponent(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

