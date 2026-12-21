using LevelEditorPlugin.Library;

namespace LevelEditorPlugin.Entities.GW2
{
	[EntityBinding(DataType = "LocatorComponentData")]
	public class LocatorComponent : GameComponent
	{
		public new dynamic Data => data;
		public override string DisplayName => "LocatorComponent";

		public LocatorComponent(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

