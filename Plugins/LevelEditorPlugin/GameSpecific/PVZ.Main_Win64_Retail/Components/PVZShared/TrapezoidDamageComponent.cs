using LevelEditorPlugin.Library;

namespace LevelEditorPlugin.Entities.GW1
{
	[EntityBinding(DataType = "TrapezoidDamageComponentData")]
	public class TrapezoidDamageComponent : GameComponent
	{
		public new dynamic Data => data;
		public override string DisplayName => "TrapezoidDamageComponent";

		public TrapezoidDamageComponent(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

