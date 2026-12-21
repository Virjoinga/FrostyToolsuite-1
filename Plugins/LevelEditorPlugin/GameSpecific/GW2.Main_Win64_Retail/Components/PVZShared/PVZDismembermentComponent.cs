using LevelEditorPlugin.Library;

namespace LevelEditorPlugin.Entities.GW2
{
	[EntityBinding(DataType = "PVZDismembermentComponentData")]
	public class PVZDismembermentComponent : GameComponent
	{
		public new dynamic Data => data;
		public override string DisplayName => "PVZDismembermentComponent";

		public PVZDismembermentComponent(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

