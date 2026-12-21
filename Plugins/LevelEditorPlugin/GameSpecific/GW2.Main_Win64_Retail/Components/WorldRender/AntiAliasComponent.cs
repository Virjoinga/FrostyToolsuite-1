using LevelEditorPlugin.Library;

namespace LevelEditorPlugin.Entities.GW2
{
	[EntityBinding(DataType = "AntiAliasComponentData")]
	public class AntiAliasComponent : VisualEnvironmentComponent
	{
		public new dynamic Data => data;
		public override string DisplayName => "AntiAliasComponent";

		public AntiAliasComponent(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

