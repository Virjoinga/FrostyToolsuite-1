using LevelEditorPlugin.Library;
using System.Collections.Generic;

namespace LevelEditorPlugin.Entities.GW2
{
	[EntityBinding(DataType = "UnlockListInfoEntityData")]
	public class UnlockListInfoEntity : LogicEntity
	{
		public new dynamic Data => data;
		public override string DisplayName => "UnlockListInfo";

		public UnlockListInfoEntity(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

