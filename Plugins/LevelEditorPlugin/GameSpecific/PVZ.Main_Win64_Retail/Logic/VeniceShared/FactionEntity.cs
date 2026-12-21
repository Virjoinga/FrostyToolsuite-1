using LevelEditorPlugin.Library;
using System.Collections.Generic;

namespace LevelEditorPlugin.Entities.GW1
{
	[EntityBinding(DataType = "FactionEntityData")]
	public class FactionEntity : LogicEntity
	{
		public new dynamic Data => data;
		public override string DisplayName => "Faction";
		public override dynamic Realm => Data.Realm;

		public FactionEntity(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

