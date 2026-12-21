using LevelEditorPlugin.Library;

namespace LevelEditorPlugin.Entities.GW2
{
	[EntityBinding(DataType = "PVZShieldComponent2Data")]
	public class PVZShieldComponent2 : GameComponent
	{
		public new dynamic Data => data;
		public override string DisplayName => "PVZShieldComponent2";

		public PVZShieldComponent2(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

