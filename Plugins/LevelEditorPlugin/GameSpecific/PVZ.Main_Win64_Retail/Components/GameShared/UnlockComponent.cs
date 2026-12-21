using LevelEditorPlugin.Library;

namespace LevelEditorPlugin.Entities.GW1
{
	[EntityBinding(DataType = "UnlockComponentData")]
	public class UnlockComponent : GameComponent
	{
		public new dynamic Data => data;
		public override string DisplayName => "UnlockComponent";

		public UnlockComponent(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

