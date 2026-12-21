using LevelEditorPlugin.Library;

namespace LevelEditorPlugin.Entities.GW1
{
	[EntityBinding(DataType = "PVZModsSpeedComponentData")]
	public class PVZModsSpeedComponent : ModsSpeedComponent
	{
		public new dynamic Data => data;
		public override string DisplayName => "PVZModsSpeedComponent";

		public PVZModsSpeedComponent(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

