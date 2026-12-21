using LevelEditorPlugin.Library;
using System.Collections.Generic;

namespace LevelEditorPlugin.Entities.GW2
{
	[EntityBinding(DataType = "PadRumbleEntityData")]
	public class PadRumbleEntity : LogicEntity
	{
		public new dynamic Data => data;
		public override string DisplayName => "PadRumble";

		public PadRumbleEntity(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

