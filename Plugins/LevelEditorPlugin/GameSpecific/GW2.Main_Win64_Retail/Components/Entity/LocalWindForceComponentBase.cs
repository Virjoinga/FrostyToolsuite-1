using LevelEditorPlugin.Library;

namespace LevelEditorPlugin.Entities.GW2
{
	[EntityBinding(DataType = "LocalWindForceComponentBaseData")]
	public class LocalWindForceComponentBase : GameComponent
	{
		public new dynamic Data => data;
		public override string DisplayName => "LocalWindForceComponentBase";

		public LocalWindForceComponentBase(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

