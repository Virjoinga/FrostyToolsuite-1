using LevelEditorPlugin.Library;

namespace LevelEditorPlugin.Entities.GW2
{
	[EntityBinding(DataType = "EntryComponentData")]
	public class EntryComponent : GameComponent
	{
		public new dynamic Data => data;
		public override string DisplayName => "EntryComponent";

		public EntryComponent(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

