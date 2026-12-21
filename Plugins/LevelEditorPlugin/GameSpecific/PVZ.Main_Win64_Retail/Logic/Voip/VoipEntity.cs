using LevelEditorPlugin.Library;
using System.Collections.Generic;

namespace LevelEditorPlugin.Entities.GW1
{
	[EntityBinding(DataType = "VoipEntityData")]
	public class VoipEntity : LogicEntity
	{
		public new dynamic Data => data;
		public override string DisplayName => "Voip";

		public VoipEntity(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

