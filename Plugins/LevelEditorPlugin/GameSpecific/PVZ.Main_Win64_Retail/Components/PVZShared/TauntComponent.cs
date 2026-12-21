using LevelEditorPlugin.Library;

namespace LevelEditorPlugin.Entities.GW1
{
	[EntityBinding(DataType = "TauntComponentData")]
	public class TauntComponent : GameComponent
	{
		public new dynamic Data => data;
		public override string DisplayName => "TauntComponent";

		public TauntComponent(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

