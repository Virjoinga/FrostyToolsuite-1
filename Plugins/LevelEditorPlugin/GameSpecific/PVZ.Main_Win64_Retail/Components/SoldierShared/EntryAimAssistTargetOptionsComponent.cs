using LevelEditorPlugin.Library;

namespace LevelEditorPlugin.Entities.GW1
{
	[EntityBinding(DataType = "EntryAimAssistTargetOptionsComponentData")]
	public class EntryAimAssistTargetOptionsComponent : GameComponent
	{
		public new dynamic Data => data;
		public override string DisplayName => "EntryAimAssistTargetOptionsComponent";

		public EntryAimAssistTargetOptionsComponent(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

