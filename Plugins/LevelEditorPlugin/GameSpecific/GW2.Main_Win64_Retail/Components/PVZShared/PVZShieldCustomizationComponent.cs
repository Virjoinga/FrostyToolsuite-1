using LevelEditorPlugin.Library;

namespace LevelEditorPlugin.Entities.GW2
{
	[EntityBinding(DataType = "PVZShieldCustomizationComponentData")]
	public class PVZShieldCustomizationComponent : GameComponent
	{
		public new dynamic Data => data;
		public override string DisplayName => "PVZShieldCustomizationComponent";

		public PVZShieldCustomizationComponent(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

