using LevelEditorPlugin.Library;

namespace LevelEditorPlugin.Entities.GW1
{
	[EntityBinding(DataType = "SupplySphereComponentData")]
	public class SupplySphereComponent : GameComponent
	{
		public new dynamic Data => data;
		public override string DisplayName => "SupplySphereComponent";

		public SupplySphereComponent(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

