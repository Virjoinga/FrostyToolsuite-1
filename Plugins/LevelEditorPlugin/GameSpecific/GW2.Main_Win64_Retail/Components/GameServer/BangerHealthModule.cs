using LevelEditorPlugin.Library;

namespace LevelEditorPlugin.Entities.GW2
{
	[EntityBinding(DataType = "BangerHealthModuleData")]
	public class BangerHealthModule : GameComponent
	{
		public new dynamic Data => data;
		public override string DisplayName => "BangerHealthModule";

		public BangerHealthModule(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

