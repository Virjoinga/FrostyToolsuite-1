using LevelEditorPlugin.Library;
using System.Collections.Generic;

namespace LevelEditorPlugin.Entities.GW2
{
	[EntityBinding(DataType = "PVZUIGetLegalDocEntityData")]
	public class PVZUIGetLegalDocEntity : LogicEntity
	{
		public new dynamic Data => data;
		public override string DisplayName => "PVZUIGetLegalDoc";

		public PVZUIGetLegalDocEntity(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

