using LevelEditorPlugin.Library;

namespace LevelEditorPlugin.Entities.GW1
{
	[EntityBinding(DataType = "TrapezoidDamageReceiverComponentData")]
	public class TrapezoidDamageReceiverComponent : GameComponent
	{
		public new dynamic Data => data;
		public override string DisplayName => "TrapezoidDamageReceiverComponent";

		public TrapezoidDamageReceiverComponent(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

