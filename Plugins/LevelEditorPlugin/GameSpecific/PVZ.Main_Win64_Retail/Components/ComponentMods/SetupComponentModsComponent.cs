using LevelEditorPlugin.Library;

namespace LevelEditorPlugin.Entities.GW1
{
	[EntityBinding(DataType = "SetupComponentModsComponentData")]
	public class SetupComponentModsComponent : GameComponent
	{
		public new dynamic Data => data;
		public override string DisplayName => "SetupComponentModsComponent";

		public SetupComponentModsComponent(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

