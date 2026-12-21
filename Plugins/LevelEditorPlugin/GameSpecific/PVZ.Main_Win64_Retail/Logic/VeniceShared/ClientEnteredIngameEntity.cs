using LevelEditorPlugin.Library;
using System.Collections.Generic;

namespace LevelEditorPlugin.Entities.GW1
{
	[EntityBinding(DataType = "ClientEnteredIngameEntityData")]
	public class ClientEnteredIngameEntity : LogicEntity
	{
		public new dynamic Data => data;
		public override string DisplayName => "ClientEnteredIngame";

		public ClientEnteredIngameEntity(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

