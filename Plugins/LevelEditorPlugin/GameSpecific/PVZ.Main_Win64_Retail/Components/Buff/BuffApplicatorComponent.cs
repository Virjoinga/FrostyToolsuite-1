using LevelEditorPlugin.Library;

namespace LevelEditorPlugin.Entities.GW1
{
	[EntityBinding(DataType = "BuffApplicatorComponentData")]
	public class BuffApplicatorComponent : GameComponent
	{
		public new dynamic Data => data;
		public override string DisplayName => "BuffApplicatorComponent";

		public BuffApplicatorComponent(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

