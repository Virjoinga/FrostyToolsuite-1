using LevelEditorPlugin.Library;

namespace LevelEditorPlugin.Entities.GW1
{
	[EntityBinding(DataType = "PVZReviveSphereComponentData")]
	public class PVZReviveSphereComponent : GameComponent
	{
		public new dynamic Data => data;
		public override string DisplayName => "PVZReviveSphereComponent";

		public PVZReviveSphereComponent(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

