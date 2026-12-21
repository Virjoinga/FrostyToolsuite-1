using LevelEditorPlugin.Library;
using System.Collections.Generic;

namespace LevelEditorPlugin.Entities.GW2
{
	[EntityBinding(DataType = "PVZUIAudioSettingsEntityData")]
	public class PVZUIAudioSettingsEntity : LogicEntity
	{
		public new dynamic Data => data;
		public override string DisplayName => "PVZUIAudioSettings";

		public PVZUIAudioSettingsEntity(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

