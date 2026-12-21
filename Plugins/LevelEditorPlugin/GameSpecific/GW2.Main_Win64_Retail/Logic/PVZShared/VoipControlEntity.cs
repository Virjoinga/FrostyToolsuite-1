using LevelEditorPlugin.Library;
using System.Collections.Generic;

namespace LevelEditorPlugin.Entities.GW2
{
	[EntityBinding(DataType = "VoipControlEntityData")]
	public class VoipControlEntity : LogicEntity
	{
		public new dynamic Data => data;
		public override string DisplayName => "VoipControl";

		public VoipControlEntity(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

