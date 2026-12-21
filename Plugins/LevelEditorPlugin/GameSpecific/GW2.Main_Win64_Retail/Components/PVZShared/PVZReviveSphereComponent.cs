using LevelEditorPlugin.Library;

namespace LevelEditorPlugin.Entities.GW2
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

