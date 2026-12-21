using LevelEditorPlugin.Library;
using System.Collections.Generic;

namespace LevelEditorPlugin.Entities.GW1
{
	[EntityBinding(DataType = "VoiceOverGameStateWriterEntityData")]
	public class VoiceOverGameStateWriterEntity : LogicEntity
	{
		public new dynamic Data => data;
		public override string DisplayName => "VoiceOverGameStateWriter";

		public VoiceOverGameStateWriterEntity(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

