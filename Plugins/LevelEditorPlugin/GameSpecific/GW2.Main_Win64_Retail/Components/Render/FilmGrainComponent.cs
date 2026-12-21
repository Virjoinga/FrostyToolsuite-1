using LevelEditorPlugin.Library;

namespace LevelEditorPlugin.Entities.GW2
{
	[EntityBinding(DataType = "FilmGrainComponentData")]
	public class FilmGrainComponent : VisualEnvironmentComponent
	{
		public new dynamic Data => data;
		public override string DisplayName => "FilmGrainComponent";

		public FilmGrainComponent(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

