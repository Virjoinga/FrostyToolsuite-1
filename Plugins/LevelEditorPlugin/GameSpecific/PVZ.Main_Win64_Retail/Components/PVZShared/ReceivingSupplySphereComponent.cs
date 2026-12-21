using LevelEditorPlugin.Library;

namespace LevelEditorPlugin.Entities.GW1
{
	[EntityBinding(DataType = "ReceivingSupplySphereComponentData")]
	public class ReceivingSupplySphereComponent : GameComponent
	{
		public new dynamic Data => data;
		public override string DisplayName => "ReceivingSupplySphereComponent";

		public ReceivingSupplySphereComponent(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

