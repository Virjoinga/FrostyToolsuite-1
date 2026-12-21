using LevelEditorPlugin.Library;

namespace LevelEditorPlugin.Entities.GW2
{
	[EntityBinding(DataType = "PVZCharacterBodyComponentData")]
	public class PVZCharacterBodyComponent : GameComponent
	{
		public new dynamic Data => data;
		public override string DisplayName => "PVZCharacterBodyComponent";

		public PVZCharacterBodyComponent(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

