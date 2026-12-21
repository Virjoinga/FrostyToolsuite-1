using LevelEditorPlugin.Library;

namespace LevelEditorPlugin.Entities.GW1
{
	[EntityBinding(DataType = "PVZSupplySphereComponentData")]
	public class PVZSupplySphereComponent : GameComponent
	{
		public new dynamic Data => data;
		public override string DisplayName => "PVZSupplySphereComponent";

		public PVZSupplySphereComponent(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

