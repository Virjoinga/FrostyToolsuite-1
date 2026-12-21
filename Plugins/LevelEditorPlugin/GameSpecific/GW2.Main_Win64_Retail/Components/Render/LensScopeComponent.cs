using LevelEditorPlugin.Library;

namespace LevelEditorPlugin.Entities.GW2
{
	[EntityBinding(DataType = "LensScopeComponentData")]
	public class LensScopeComponent : VisualEnvironmentComponent
	{
		public new dynamic Data => data;
		public override string DisplayName => "LensScopeComponent";

		public LensScopeComponent(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

