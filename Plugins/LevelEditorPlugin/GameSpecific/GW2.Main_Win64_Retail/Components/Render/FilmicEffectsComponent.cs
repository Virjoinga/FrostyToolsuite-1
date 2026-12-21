using LevelEditorPlugin.Library;

namespace LevelEditorPlugin.Entities.GW2
{
	[EntityBinding(DataType = "FilmicEffectsComponentData")]
	public class FilmicEffectsComponent : VisualEnvironmentComponent
	{
		public new dynamic Data => data;
		public override string DisplayName => "FilmicEffectsComponent";

		public FilmicEffectsComponent(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

