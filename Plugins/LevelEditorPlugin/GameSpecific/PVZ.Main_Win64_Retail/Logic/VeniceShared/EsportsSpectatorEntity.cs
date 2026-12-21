using LevelEditorPlugin.Library;
using System.Collections.Generic;

namespace LevelEditorPlugin.Entities.GW1
{
	[EntityBinding(DataType = "EsportsSpectatorEntityData")]
	public class EsportsSpectatorEntity : SpectatorEntity
	{
		public new dynamic Data => data;
		public override string DisplayName => "EsportsSpectator";

		public EsportsSpectatorEntity(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

