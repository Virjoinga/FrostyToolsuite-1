using LevelEditorPlugin.Library;

namespace LevelEditorPlugin.Entities.GW2
{
	[EntityBinding(DataType = "PA2TargetComponentData")]
	public class PA2TargetComponent : GameComponent
	{
		public new dynamic Data => data;
		public override string DisplayName => "PA2TargetComponent";

		public PA2TargetComponent(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

